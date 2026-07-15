using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.RevitExtensions.Extensions.Elements ;
using Sonny.RevitExtensions.Extensions.XYZs ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;

public sealed class StairEndConnectionBuilder : IStairEndConnectionBuilder
{
    public EndConnectionBuildResult TryBuild(StairsRun stairsRun,
        PickedLinesStairGeneratorRequest request)
    {
        if (stairsRun.GetStairsPath()
                .LastOrDefault() is not Line lastStairPath
            || stairsRun.GetFootprintBoundary()
                .LastOrDefault() is not Line lastRiser) {
            return EndConnectionBuildResult.NeedsFallback() ;
        }

        var planarFaces = stairsRun.GetPlanarFaces()
            .Where(x => x.FaceNormal.IsParallel(XYZ.BasisZ))
            .ToList() ;

        if (planarFaces.Count <= 2) {
            return EndConnectionBuildResult.NeedsFallback() ;
        }

        var facesByElevation = planarFaces.OrderBy(x => x.Origin.Z)
            .ToList() ;
        var topPlanarFace = facesByElevation.Last() ;
        var bottomPlanarFace = facesByElevation.First() ;
        var actualStairHeight = topPlanarFace.Origin.Z - bottomPlanarFace.Origin.Z ;

        var connectionHeight = request.FloorHeight - actualStairHeight - request.GroundFloorClearance ;
        if (connectionHeight < 0) {
            return EndConnectionBuildResult.NeedsFallback() ;
        }

        var startPoint = lastRiser.GetEndPoint(0)
            .SetZ(topPlanarFace.Origin.Z) ;

        var pathDirection = lastStairPath.Direction ;
        var offsetStart = startPoint - pathDirection * (request.EndTreadConnectionDepth - request.HorizontalOffset) ;
        var connectionTopStart = offsetStart + XYZ.BasisZ * connectionHeight ;
        var connectionTopEnd = connectionTopStart + pathDirection * request.EndTreadConnectionDepth ;
        var notchTop = connectionTopEnd - XYZ.BasisZ * request.VerticalOffset ;
        var notchEnd = notchTop - pathDirection * request.HorizontalOffset ;

        var endConnectionProfile = new CurveLoop() ;
        endConnectionProfile.Append(Line.CreateBound(startPoint,
            offsetStart)) ;
        endConnectionProfile.Append(Line.CreateBound(offsetStart,
            connectionTopStart)) ;
        endConnectionProfile.Append(Line.CreateBound(connectionTopStart,
            connectionTopEnd)) ;
        endConnectionProfile.Append(Line.CreateBound(connectionTopEnd,
            notchTop)) ;
        endConnectionProfile.Append(Line.CreateBound(notchTop,
            notchEnd)) ;
        endConnectionProfile.Append(Line.CreateBound(notchEnd,
            startPoint)) ;

        var extrusionProfiles = new List<CurveLoop> { endConnectionProfile } ;

        var endConnectionSolid = GeometryCreationUtilities.CreateExtrusionGeometry(extrusionProfiles,
            lastRiser.Direction,
            lastRiser.Length) ;

        return EndConnectionBuildResult.Success(endConnectionSolid) ;
    }
}
