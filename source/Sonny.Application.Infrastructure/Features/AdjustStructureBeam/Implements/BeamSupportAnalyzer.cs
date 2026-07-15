using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.RevitExtensions ;
using Sonny.RevitExtensions.Extensions.Elements ;
using Sonny.RevitExtensions.Extensions.XYZs ;
using Sonny.RevitExtensions.RevitWrapper ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;

public sealed class BeamSupportAnalyzer : IBeamSupportAnalyzer
{
    public IReadOnlyList<BeamSupportAnalysis> Collect(IEnumerable<FamilyInstance> beams,
        HashSet<ElementId> elementIds)
    {
        var analyses = new List<BeamSupportAnalysis>() ;

        foreach (var beam in beams) {
            try {
                if (beam.Location is not LocationCurve { Curve: Line line }) {
                    continue ;
                }

                var beamWrapper = new FamilyInstanceWrapperBase(beam) ;
                var transformBeam = beamWrapper.Transform ;
                var startSupport = FindEndpointSupport(beamWrapper,
                    line.GetEndPoint(0),
                    BeamEndpoint.Start,
                    transformBeam,
                    elementIds) ;
                var endSupport = FindEndpointSupport(beamWrapper,
                    line.GetEndPoint(1),
                    BeamEndpoint.End,
                    transformBeam,
                    elementIds) ;

                if (startSupport == null
                    && endSupport == null) {
                    continue ;
                }

                analyses.Add(new BeamSupportAnalysis(startSupport,
                    endSupport)) ;
            }
            catch (Exception) {
                // ignored
            }
        }

        return analyses ;
    }

    private static BeamEndpointSupportInfo? FindEndpointSupport(FamilyInstanceWrapperBase beamWrapper,
        XYZ endpoint,
        BeamEndpoint beamEndpoint,
        Transform transformBeam,
        HashSet<ElementId> elementIds)
    {
        var transformViewInverse = CreateBeamViewInverseTransform(transformBeam) ;
        var endpointLocal = transformViewInverse.OfPoint(endpoint) ;
        var beamDirection = transformBeam.BasisX ;
        var beam = beamWrapper.FamilyInstance ;
        var elementIntersect = beam.GetIntersectingElements(beam.Document,
            elementIds) ;

        BeamEndpointSupportInfo? bestMatch = null ;
        var bestPriority = int.MaxValue ;

        foreach (var intersection in elementIntersect) {
            var supportInfo = TryCreateEndpointSupport(beamWrapper,
                intersection,
                endpoint,
                endpointLocal,
                beamEndpoint,
                transformViewInverse,
                beamDirection,
                elementIds) ;

            if (supportInfo == null) {
                continue ;
            }

            var priority = (int)supportInfo.SupportType ;
            if (priority >= bestPriority) {
                continue ;
            }

            bestPriority = priority ;
            bestMatch = supportInfo ;
        }

        return bestMatch ;
    }

    private static BeamEndpointSupportInfo? TryCreateEndpointSupport(FamilyInstanceWrapperBase beamWrapper,
        Element intersection,
        XYZ endpoint,
        XYZ endpointLocal,
        BeamEndpoint beamEndpoint,
        Transform transformViewInverse,
        XYZ beamDirection,
        HashSet<ElementId> elementIds)
    {
        var beam = beamWrapper.FamilyInstance ;
        SupportElementType? supportType = null ;
        ElementWrapperBase? supportWrapper = null ;
        var useCenterEdge = false ;

        if (intersection is Wall wall) {
            supportType = SupportElementType.Wall ;
            supportWrapper = new WallWrapperBase(wall) ;
        }
        else if (intersection.IsBuiltInCategory(BuiltInCategory.OST_StructuralFraming)) {
            if (intersection is FamilyInstance intersectBeam
                && ! intersectBeam.HandOrientation.IsPerpendicular(beam.HandOrientation)) {
                return null ;
            }

            if (intersection is not FamilyInstance framingInstance) {
                return null ;
            }

            supportType = SupportElementType.PerpendicularBeam ;
            supportWrapper = new FamilyInstanceWrapperBase(framingInstance) ;
        }
        else if (intersection.IsBuiltInCategory(BuiltInCategory.OST_StructuralColumns)) {
            if (intersection is not FamilyInstance columnInstance) {
                return null ;
            }

            var elementIntersectOfColumn = intersection.GetIntersectingElements(beam.Document,
                    elementIds)
                .OfType<FamilyInstance>() ;
            if (elementIntersectOfColumn.Any(x =>
                    x.UniqueId != beam.UniqueId
                    && x.IsBuiltInCategory(BuiltInCategory.OST_StructuralFraming)
                    && ! x.HandOrientation.IsPerpendicular(beam.HandOrientation))) {
                useCenterEdge = true ;
            }

            supportType = SupportElementType.Column ;
            supportWrapper = new ColumnWrapperBase(columnInstance) ;
        }

        if (supportType == null
            || supportWrapper == null) {
            return null ;
        }

        var transformedPoints = supportWrapper switch
        {
            FamilyInstanceWrapperBase familyInstanceWrapper => familyInstanceWrapper.Points
                .Select(transformViewInverse.OfPoint)
                .ToList(),
            _ => supportWrapper.Element
                .GetXyzs()
                .Select(transformViewInverse.OfPoint)
                .ToList()
        } ;

        var xRange = TryGetLocalIntersectXRange(endpointLocal,
            transformedPoints) ;
        if (xRange == null) {
            return null ;
        }

        var edgeX = useCenterEdge
            ? (xRange.Value.MinX + xRange.Value.MaxX) / 2
            : beamEndpoint == BeamEndpoint.Start
                ? xRange.Value.MinX
                : xRange.Value.MaxX ;

        var edgeLocal = new XYZ(edgeX,
            endpointLocal.Y,
            endpointLocal.Z) ;

        var edgePoint = transformViewInverse.Inverse.OfPoint(edgeLocal) ;

        return new BeamEndpointSupportInfo(beamWrapper,
            beamEndpoint,
            endpoint,
            beamDirection,
            supportWrapper,
            supportType.Value,
            xRange.Value.MinX,
            xRange.Value.MaxX,
            edgePoint,
            transformViewInverse) ;
    }

    private static Transform CreateBeamViewInverseTransform(Transform transformBeam)
    {
        var transform = Transform.Identity ;
        transform.Origin = transformBeam.Origin ;
        transform.BasisX = transformBeam.BasisX ;
        transform.BasisY = XYZ.BasisZ ;
        transform.BasisZ = transformBeam.BasisX.CrossProduct(XYZ.BasisZ) ;

        return transform.Inverse ;
    }

    private static (double MinX, double MaxX)? TryGetLocalIntersectXRange(XYZ localPoint,
        IReadOnlyCollection<XYZ> localPoints,
        double tolerance = ToleranceConstants.GeneralTolerance)
    {
        if (localPoints.Count == 0) {
            return null ;
        }

        var minX = localPoints.Min(point => point.X) ;
        var maxX = localPoints.Max(point => point.X) ;

        var isWithinRange = localPoint.X >= minX - tolerance && localPoint.X <= maxX + tolerance ;
        return ! isWithinRange ? null : (minX, maxX) ;
    }
}
