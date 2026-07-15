using Autodesk.Revit.Creation ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.RevitExtensions.Extensions ;
using Sonny.RevitExtensions.Extensions.XYZs ;
using Sonny.RevitExtensions.RevitWrapper ;
using Sonny.RevitExtensions.Utilities ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;

public sealed class BeamOpeningService(
    ITransactionManagerFactory transactionManagerFactory,
    IResourceHelper resourceHelper) : IBeamOpeningService
{
    public void ApplyOpeningCut(BeamEndpointSupportInfo beamEndpointSupportInfo,
        double beamInlineGap,
        XYZ groupDirection,
        XYZ lateralDirection)
    {
        var beamWrapper = beamEndpointSupportInfo.Beam ;
        var beamTransform = beamWrapper.Transform ;

        var depthDir = groupDirection.Normalize() ;
        if (depthDir.DotProduct(beamEndpointSupportInfo.Direction) < 0) {
            depthDir = depthDir.Negate() ;
        }

        var column = (ColumnWrapperBase)beamEndpointSupportInfo.Support ;
        var columnTransform = column.Transform ;
        var openingFrame = Transform.Identity ;
        openingFrame.Origin = columnTransform.Origin ;
        openingFrame.BasisX = depthDir ;
        openingFrame.BasisY = lateralDirection ;
        openingFrame.BasisZ = depthDir.CrossProduct(lateralDirection) ;

        var startPoint = columnTransform.Origin + depthDir * beamInlineGap ;

        var intersectionsAtColumn = beamWrapper.Points
            .Select(x => GeometryUtils.FindLineAndPlaneIntersection(beamTransform.BasisX,
                x,
                openingFrame.BasisX,
                startPoint))
            .NonNull() ;

        var localIntersectionPoints = intersectionsAtColumn.Select(x => openingFrame.Inverse.OfPoint(x))
            .ToList() ;
        var maxY = localIntersectionPoints.Max(x => x.Y) ;
        var minY = localIntersectionPoints.Min(x => x.Y) ;

        var localBeamPoints = beamWrapper.Points.Select(x => openingFrame.Inverse.OfPoint(x)) ;
        var pointsByDepth = localBeamPoints.OrderBy(x => x.X) ;
        var nearLocalPoint = pointsByDepth.First() ;
        var nearWorldPoint = openingFrame.OfPoint(nearLocalPoint) ;

        var corner1 = startPoint + openingFrame.BasisY * (maxY + beamInlineGap) ;
        var corner2 = startPoint + openingFrame.BasisY * (minY - beamInlineGap) ;
        var corner3 = GeometryUtils.FindLineAndPlaneIntersection(beamTransform.BasisX,
            corner2,
            openingFrame.BasisX,
            nearWorldPoint) ;
        var corner4 = GeometryUtils.FindLineAndPlaneIntersection(beamTransform.BasisX,
            corner1,
            openingFrame.BasisX,
            nearWorldPoint) ;

        if (corner3 == null) {
            return ;
        }

        if (corner4 == null) {
            return ;
        }

        var curveArray = CreateRectangularProfile(corner1,
            corner2,
            corner3,
            corner4) ;

        CreateBeamOpening(beamWrapper.FamilyInstance,
            curveArray) ;
    }

    public void ApplyGuideAndPairedBeamOpenings(BeamEndpointSupportInfo guideBeamInfo,
        ColumnWrapperBase column,
        XYZ openingDepthDirection,
        XYZ openingLateralDirection,
        IReadOnlyList<BeamEndpointSupportInfo> pairedBeamInfos,
        bool isDepthAlongBasisY,
        double beamInlineGap)
    {
        var columnTransform = column.Transform ;
        var openingFrame = Transform.Identity ;
        openingFrame.Origin = columnTransform.Origin ;
        openingFrame.BasisX = openingDepthDirection ;
        openingFrame.BasisY = openingLateralDirection ;
        openingFrame.BasisZ = openingDepthDirection.CrossProduct(openingLateralDirection) ;

        var pairedBeamPoints = pairedBeamInfos.SelectMany(x => x.Beam.Points) ;
        var localPairedPoints = pairedBeamPoints.Select(openingFrame.Inverse.OfPoint)
            .ToList() ;
        var pairedPointsByDepth = localPairedPoints.OrderBy(x => x.X)
            .ToList() ;
        var pairedFarLocalPoint = pairedPointsByDepth.Last() ;
        var pairedFarWorldPoint = openingFrame.OfPoint(pairedFarLocalPoint) ;

        var columnCenter = GetColumnCenter(column) ;
        var columnWidth = isDepthAlongBasisY ? column.BasisYWidth : column.BasisXWidth ;
        var startInsetFromColumnCenter = columnWidth * AdjustStructureBeamConstants.OpeningStartInsetRatio ;
        var openingNearColumnPoint = columnCenter + openingDepthDirection * startInsetFromColumnCenter ;

        var beamWrapper = guideBeamInfo.Beam ;
        var intersectionsAtColumn = beamWrapper.Points.Select(x => GeometryUtils.FindLineAndPlaneIntersection(
            beamWrapper.Transform.BasisX,
            x,
            openingDepthDirection,
            openingNearColumnPoint)) ;

        var intersectionsAtFarExtent = beamWrapper.Points.Select(x => GeometryUtils.FindLineAndPlaneIntersection(
            beamWrapper.Transform.BasisX,
            x,
            openingDepthDirection,
            pairedFarWorldPoint)) ;
        var profilePoints = intersectionsAtColumn.Concat(intersectionsAtFarExtent)
            .NonNull()
            .DistinctXYZ() ;

        var localProfilePoints = profilePoints.Select(x => openingFrame.Inverse.OfPoint(x))
            .ToList() ;

        var lateralMax = localProfilePoints.Max(point => point.Y) + beamInlineGap ;
        var lateralMin = localProfilePoints.Min(point => point.Y) - beamInlineGap ;

        var openingDepth = pairedFarLocalPoint.X
                           - openingFrame.Inverse.OfPoint(openingNearColumnPoint)
                               .X ;

        var pairedNearMax = openingNearColumnPoint + openingLateralDirection * lateralMax ;
        var pairedNearMin = openingNearColumnPoint + openingLateralDirection * lateralMin ;
        var pairedFarMin = pairedNearMin + openingDepthDirection * openingDepth ;
        var pairedFarMax = pairedNearMax + openingDepthDirection * openingDepth ;
        var pairedBeamsOpeningProfile = CreateRectangularProfile(pairedNearMax,
            pairedNearMin,
            pairedFarMin,
            pairedFarMax) ;

        var guideBeamLocalPoints = beamWrapper.Points
            .Select(openingFrame.Inverse.OfPoint)
            .ToList() ;
        var guidePointsByDepth = guideBeamLocalPoints.OrderBy(x => x.X)
            .ToList() ;

        var guideNearLocalPoint = guidePointsByDepth.First() ;
        var guideNearWorldPoint = openingFrame.OfPoint(guideNearLocalPoint) ;

        var guideStartMax = openingNearColumnPoint
                            + openingDepthDirection * beamInlineGap
                            + openingLateralDirection * lateralMax ;
        var guideStartMin = openingNearColumnPoint
                            + openingDepthDirection * beamInlineGap
                            + openingLateralDirection * lateralMin ;

        var guideEndMin = GeometryUtils.FindLineAndPlaneIntersection(beamWrapper.Transform.BasisX,
            guideStartMin,
            openingDepthDirection,
            guideNearWorldPoint) ;
        var guideEndMax = GeometryUtils.FindLineAndPlaneIntersection(beamWrapper.Transform.BasisX,
            guideStartMax,
            openingDepthDirection,
            guideNearWorldPoint) ;
        if (guideEndMin == null) {
            return ;
        }

        if (guideEndMax == null) {
            return ;
        }

        var guideBeamOpeningProfile = CreateRectangularProfile(guideStartMax,
            guideStartMin,
            guideEndMin,
            guideEndMax) ;

        foreach (var pairedBeamInfo in pairedBeamInfos) {
            CreateBeamOpening(pairedBeamInfo.Beam.FamilyInstance,
                pairedBeamsOpeningProfile) ;
        }

        CreateBeamOpening(guideBeamInfo.Beam.FamilyInstance,
            guideBeamOpeningProfile) ;
    }

    private void CreateBeamOpening(Element beam,
        CurveArray profile)
    {
        using var transaction = transactionManagerFactory.Create(resourceHelper.GetString("TransactionAdjustBeam"),
            [FailurePreprocessorType.SuppressWarnings]) ;
        transaction.Start() ;
        beam.Document.Create.NewOpening(beam,
            profile,
            eRefFace.CenterZ) ;
        transaction.Commit() ;
    }

    private static CurveArray CreateRectangularProfile(XYZ corner1,
        XYZ corner2,
        XYZ corner3,
        XYZ corner4)
    {
        var curveArray = new CurveArray() ;
        curveArray.Append(Line.CreateBound(corner1,
            corner2)) ;
        curveArray.Append(Line.CreateBound(corner2,
            corner3)) ;
        curveArray.Append(Line.CreateBound(corner3,
            corner4)) ;
        curveArray.Append(Line.CreateBound(corner4,
            corner1)) ;
        return curveArray ;
    }

    private static XYZ GetColumnCenter(ColumnWrapperBase column)
    {
        if (column.FamilyInstance.Location is LocationPoint locationPoint) {
            return locationPoint.Point ;
        }

        var points = column.Points ;
        if (points.Count == 0) {
            return XYZ.Zero ;
        }

        return new XYZ(points.Average(point => point.X),
            points.Average(point => point.Y),
            points.Average(point => point.Z)) ;
    }
}
