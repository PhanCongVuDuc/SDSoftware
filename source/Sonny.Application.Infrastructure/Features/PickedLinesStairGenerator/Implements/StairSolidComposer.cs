using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.RevitExtensions.Extensions.Elements ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;

public sealed class StairSolidComposer(
    ITransactionManagerFactory transactionManagerFactory,
    IMessageService messageService,
    IResourceHelper resourceHelper) : IStairSolidComposer
{
    public Solid? Union(IReadOnlyList<Solid> stairSolids,
        Solid endConnectionSolid)
    {
        var solidsToUnion = stairSolids.ToList() ;
        solidsToUnion.Add(endConnectionSolid) ;

        var unitedSolid = endConnectionSolid ;
        foreach (var solid in solidsToUnion) {
            try {
                unitedSolid = BooleanOperationsUtils.ExecuteBooleanOperation(unitedSolid,
                    solid,
                    BooleanOperationsType.Union) ;
            }
            catch {
                // Retry with reversed operand order when union fails
                unitedSolid = BooleanOperationsUtils.ExecuteBooleanOperation(solid,
                    unitedSolid,
                    BooleanOperationsType.Union) ;
            }
        }

        return unitedSolid ;
    }

    public void CreateDirectShape(Document document,
        Solid unitedSolid)
    {
        using var transaction = transactionManagerFactory.Create(resourceHelper.GetString("TransactionCreateStair"),
            [FailurePreprocessorType.SuppressWarnings]) ;
        transaction.Start() ;
        var stairDirectShape = DirectShape.CreateElement(document,
            new ElementId(BuiltInCategory.OST_Stairs)) ;

        stairDirectShape.SetShape([unitedSolid]) ;
        transaction.Commit() ;
    }

    public void CreateFallback(Document document,
        StairsRun stairsRun,
        ITransactionGroupManager transactionGroup)
    {
        var stairSolids = stairsRun.GetSolids()
            .Select(x => x.Clone())
            .OfType<GeometryObject>()
            .ToList() ;

        transactionGroup.RollBack() ;

        using var transaction = transactionManagerFactory.Create(resourceHelper.GetString("TransactionCreateStair"),
            [FailurePreprocessorType.SuppressWarnings]) ;
        transaction.Start() ;
        var stairDirectShape = DirectShape.CreateElement(document,
            new ElementId(BuiltInCategory.OST_Stairs)) ;

        stairDirectShape.SetShape(stairSolids) ;
        transaction.Commit() ;
        messageService.ShowWarning(resourceHelper.GetString("MessageFloorHeightTooSmall")) ;
    }
}
