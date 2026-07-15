using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.Application.Infrastructure.Revit.FailuresPreprocessors ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;

public sealed class StairsRunBuilder(
    ITransactionManagerFactory transactionManagerFactory,
    IResourceHelper resourceHelper) : IStairsRunBuilder
{
    public StairsRun Create(Document document,
        StairPickSnapshot snapshot,
        PickedLinesStairGeneratorRequest request)
    {
        var levelBottom = snapshot.LevelBottom
                          ?? throw new InvalidOperationException(
                              resourceHelper.GetString("MessageLevelBottomRequired")) ;
        var levelTop = snapshot.LevelTop
                       ?? throw new InvalidOperationException(resourceHelper.GetString("MessageLevelTopRequired")) ;

        var boundaryCurves = snapshot.InnerBoundaryCurves
            .Concat(snapshot.OuterBoundaryCurves)
            .ToList() ;

        using var stairsEditScope = new StairsEditScope(document,
            resourceHelper.GetString("TransactionNewStairs")) ;
        var stairsElementId = stairsEditScope.Start(levelBottom.Id,
            levelTop.Id) ;

        using var transaction = transactionManagerFactory.Create(resourceHelper.GetString("TransactionCreateStair"),
            [FailurePreprocessorType.SuppressWarnings]) ;
        transaction.Start() ;
        var stairsRun = StairsRun.CreateSketchedRun(document,
            stairsElementId,
            levelBottom.Elevation,
            boundaryCurves,
            snapshot.RiserCurves.ToList(),
            snapshot.WalkingPathCurves.ToList()) ;

        transaction.Commit() ;

        stairsEditScope.Commit(new SuppressWarningsPreprocessor()) ;

        transaction.Start() ;

        if (document.GetElement(stairsRun.GetTypeId()) is StairsRunType stairsRunType) {
            stairsRunType.StructuralDepth = request.SlabThickness ;
        }

        stairsRun.ExtensionBelowRiserBase = request.GroundFloorClearance ;

        transaction.Commit() ;

        return stairsRun ;
    }
}
