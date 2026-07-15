using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.RevitExtensions.Extensions.XYZs ;
using Sonny.RevitExtensions.RevitWrapper ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;

public sealed class ColumnSupportAdjustStrategy(
    IBeamEndpointAdjuster beamEndpointAdjuster,
    IBeamOpeningService beamOpeningService) : ISupportAdjustStrategy
{
    public SupportElementType SupportType => SupportElementType.Column ;

    public void Adjust(IReadOnlyList<BeamEndpointSupportInfo> infos,
        AdjustStructureBeamRequest request)
    {
        if (! RequiresMultiBeamColumnLogic(infos)) {
            beamEndpointAdjuster.Adjust(infos[0],
                request.BeamPillarClearance) ;

            return ;
        }

        var column = (ColumnWrapperBase)infos[0].Support ;
        var columnTransform = column.Transform ;
        var basisXDirection = columnTransform.BasisX ;
        var basisYDirection = columnTransform.BasisY ;

        var basisXAlignedInfos = infos.Where(x => x.BeamDirection.IsParallel(basisXDirection,
                AdjustStructureBeamConstants.ParallelAngleToleranceDegrees))
            .ToList() ;

        var basisYAlignedInfos = infos.Where(x => x.BeamDirection.IsParallel(basisYDirection,
                AdjustStructureBeamConstants.ParallelAngleToleranceDegrees))
            .ToList() ;

        var remainingInfos = infos.Except(basisXAlignedInfos)
            .Except(basisYAlignedInfos)
            .ToList() ;

        var teeScenario = TryResolveTeeScenario(basisXDirection,
            basisYDirection,
            basisXAlignedInfos,
            basisYAlignedInfos,
            remainingInfos) ;

        var inlineAdjustInfos = teeScenario is null
            ? basisXAlignedInfos.Concat(basisYAlignedInfos)
            : basisXAlignedInfos.Concat(basisYAlignedInfos)
                .Where(x => ! ReferenceEquals(x,
                    teeScenario.GuideBeamInfo)) ;

        foreach (var beamEndpointSupportInfo in inlineAdjustInfos) {
            var edgeX = (beamEndpointSupportInfo.RangeMin + beamEndpointSupportInfo.RangeMax) / 2 ;
            var endpointLocal =
                beamEndpointSupportInfo.TransformViewInverse.OfPoint(beamEndpointSupportInfo.BeamPoint) ;
            var edgeLocal = new XYZ(edgeX,
                endpointLocal.Y,
                endpointLocal.Z) ;
            beamEndpointSupportInfo.EdgePoint =
                beamEndpointSupportInfo.TransformViewInverse.Inverse.OfPoint(edgeLocal) ;

            beamEndpointAdjuster.Adjust(beamEndpointSupportInfo,
                request.BeamInlineGap) ;
        }

        if (teeScenario is not null) {
            ApplyGuideAndPairedOpenings(teeScenario.GuideBeamInfo,
                column,
                teeScenario.OpeningDepthDirection,
                teeScenario.OpeningLateralDirection,
                teeScenario.PairedBeamInfos,
                teeScenario.IsDepthAlongBasisY,
                request.BeamInlineGap) ;
            return ;
        }

        ApplySlantedOpeningCuts(remainingInfos,
            basisXDirection,
            basisYDirection,
            request.BeamInlineGap) ;
    }

    private void ApplyGuideAndPairedOpenings(BeamEndpointSupportInfo guideBeamInfo,
        ColumnWrapperBase column,
        XYZ openingDepthDirection,
        XYZ openingLateralDirection,
        IReadOnlyList<BeamEndpointSupportInfo> pairedBeamInfos,
        bool isDepthAlongBasisY,
        double beamInlineGap)
    {
        var depthDir = openingDepthDirection ;
        if (depthDir.DotProduct(guideBeamInfo.Direction) < 0) {
            depthDir = depthDir.Negate() ;
        }

        beamOpeningService.ApplyGuideAndPairedBeamOpenings(guideBeamInfo,
            column,
            depthDir,
            openingLateralDirection,
            pairedBeamInfos,
            isDepthAlongBasisY,
            beamInlineGap) ;
    }

    private void ApplySlantedOpeningCuts(IReadOnlyList<BeamEndpointSupportInfo> remainingInfos,
        XYZ basisXDirection,
        XYZ basisYDirection,
        double beamInlineGap)
    {
        var basisXGroup = new List<BeamEndpointSupportInfo>() ;
        var basisYGroup = new List<BeamEndpointSupportInfo>() ;
        foreach (var beamEndpointSupportInfo in remainingInfos) {
            var basisXAngle = GetAcuteAngle(beamEndpointSupportInfo.BeamDirection,
                basisXDirection) ;
            var basisYAngle = GetAcuteAngle(beamEndpointSupportInfo.BeamDirection,
                basisYDirection) ;
            if (basisXAngle <= basisYAngle) {
                basisXGroup.Add(beamEndpointSupportInfo) ;
            }
            else {
                basisYGroup.Add(beamEndpointSupportInfo) ;
            }
        }

        foreach (var slantedBeam in basisXGroup) {
            beamOpeningService.ApplyOpeningCut(slantedBeam,
                beamInlineGap,
                basisXDirection,
                basisYDirection) ;
        }

        foreach (var slantedBeam in basisYGroup) {
            beamOpeningService.ApplyOpeningCut(slantedBeam,
                beamInlineGap,
                basisYDirection,
                basisXDirection) ;
        }
    }

    private static TeeScenario? TryResolveTeeScenario(XYZ basisXDirection,
        XYZ basisYDirection,
        IReadOnlyList<BeamEndpointSupportInfo> basisXAlignedInfos,
        IReadOnlyList<BeamEndpointSupportInfo> basisYAlignedInfos,
        IReadOnlyList<BeamEndpointSupportInfo> remainingInfos)
    {
        // Orthogonal T: paired on X, single stem on Y
        if (IsPairedAlignedGroup(basisXAlignedInfos)
            && IsSingleGuideGroup(basisYAlignedInfos)) {
            return new TeeScenario(basisYAlignedInfos[0],
                basisXAlignedInfos,
                basisYDirection,
                basisXDirection,
                true) ;
        }

        // Orthogonal T: paired on Y, single stem on X
        if (IsPairedAlignedGroup(basisYAlignedInfos)
            && IsSingleGuideGroup(basisXAlignedInfos)) {
            return new TeeScenario(basisXAlignedInfos[0],
                basisYAlignedInfos,
                basisXDirection,
                basisYDirection,
                false) ;
        }

        // Slanted T: paired on one axis, single non-aligned guide stem
        if (! IsSingleGuideGroup(remainingInfos)) {
            return null ;
        }

        if (IsPairedAlignedGroup(basisXAlignedInfos)) {
            return new TeeScenario(remainingInfos[0],
                basisXAlignedInfos,
                basisYDirection,
                basisXDirection,
                true) ;
        }

        if (IsPairedAlignedGroup(basisYAlignedInfos)) {
            return new TeeScenario(remainingInfos[0],
                basisYAlignedInfos,
                basisXDirection,
                basisYDirection,
                false) ;
        }

        return null ;
    }

    private static bool RequiresMultiBeamColumnLogic(IReadOnlyCollection<BeamEndpointSupportInfo> infos) =>
        infos.Count >= AdjustStructureBeamConstants.MinimumBeamsForColumnGroupLogic ;

    private static bool IsSingleGuideGroup(IReadOnlyCollection<BeamEndpointSupportInfo> infos) =>
        infos.Count == AdjustStructureBeamConstants.RequiredGuideBeamCount ;

    private static bool IsPairedAlignedGroup(IReadOnlyCollection<BeamEndpointSupportInfo> alignedInfos) =>
        alignedInfos.Count >= AdjustStructureBeamConstants.MinimumPairedAlignedBeamCount ;

    private static double GetAcuteAngle(XYZ a,
        XYZ b)
    {
        var angle = a.AngleTo(b) ;
        return Math.Min(angle,
            Math.PI - angle) ;
    }
}
