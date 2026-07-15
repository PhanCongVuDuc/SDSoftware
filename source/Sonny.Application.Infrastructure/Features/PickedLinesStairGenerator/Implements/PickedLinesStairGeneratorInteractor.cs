using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.Application.Infrastructure.Revit.Services ;
using Sonny.Application.UseCases.PickedLinesStairGenerator.Services ;
using Sonny.RevitExtensions.Extensions.Elements ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;

public class PickedLinesStairGeneratorInteractor(
    IUIDocumentProvider uiDocumentProvider,
    IMessageService messageService,
    ITransactionManagerFactory transactionManagerFactory,
    IStairCurvePicker stairCurvePicker,
    IStairsRunBuilder stairsRunBuilder,
    IStairEndConnectionBuilder stairEndConnectionBuilder,
    IStairSolidComposer stairSolidComposer,
    IResourceHelper resourceHelper) : IPickedLinesStairGeneratorInteractor
{
    public int PickWalkingPath() => stairCurvePicker.PickWalkingPath() ;

    public int PickRiserLines() => stairCurvePicker.PickRiserLines() ;

    public int PickInnerBoundary() => stairCurvePicker.PickInnerBoundary() ;

    public int PickOuterBoundary() => stairCurvePicker.PickOuterBoundary() ;

    public void Execute(PickedLinesStairGeneratorRequest request)
    {
        var snapshot = stairCurvePicker.GetSnapshot() ;

        if (snapshot.WalkingPathCurves.Count == 0) {
            messageService.ShowWarning(resourceHelper.GetString("MessagePleasePickWalkingPath")) ;
            return ;
        }

        if (snapshot.RiserCurves.Count == 0) {
            messageService.ShowWarning(resourceHelper.GetString("MessagePleasePickRiserLines")) ;
            return ;
        }

        if (snapshot.InnerBoundaryCurves.Count == 0) {
            messageService.ShowWarning(resourceHelper.GetString("MessagePleasePickInnerBoundary")) ;
            return ;
        }

        if (snapshot.OuterBoundaryCurves.Count == 0) {
            messageService.ShowWarning(resourceHelper.GetString("MessagePleasePickOuterBoundary")) ;
            return ;
        }

        if (snapshot.LevelBottom is null
            || snapshot.LevelTop is null) {
            messageService.ShowWarning(resourceHelper.GetString("MessagePleaseRepickWalkingPathForLevels")) ;
            return ;
        }

        var document = uiDocumentProvider.GetUIDocument()
            .Document ;

        using var transactionGroup =
            transactionManagerFactory.CreateGroup(resourceHelper.GetString("TransactionCreateStair")) ;
        transactionGroup.Start() ;

        var stairsRun = stairsRunBuilder.Create(document,
            snapshot,
            request) ;

        var endConnectionResult = stairEndConnectionBuilder.TryBuild(stairsRun,
            request) ;

        if (endConnectionResult.Status == EndConnectionBuildStatus.NeedsFallback
            || endConnectionResult.Solid is null) {
            stairSolidComposer.CreateFallback(document,
                stairsRun,
                transactionGroup) ;
            return ;
        }

        var stairSolids = stairsRun.GetSolids()
            .Select(x => x.Clone())
            .ToList() ;

        var unitedSolid = stairSolidComposer.Union(stairSolids,
            endConnectionResult.Solid) ;

        if (unitedSolid is null) {
            stairSolidComposer.CreateFallback(document,
                stairsRun,
                transactionGroup) ;
            return ;
        }

        transactionGroup.RollBack() ;

        stairSolidComposer.CreateDirectShape(document,
            unitedSolid) ;
    }
}
