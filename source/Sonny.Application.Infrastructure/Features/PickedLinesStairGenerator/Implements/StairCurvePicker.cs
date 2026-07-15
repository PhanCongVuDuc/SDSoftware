using Autodesk.Revit.UI.Selection ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.Application.Infrastructure.Revit.SelectionFilters ;
using Sonny.Application.Infrastructure.Revit.Services ;
using Sonny.RevitExtensions.Extensions ;
using OperationCanceledException = Autodesk.Revit.Exceptions.OperationCanceledException ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;

public sealed class StairCurvePicker(
    IUIDocumentProvider uiDocumentProvider,
    IMessageService messageService,
    IResourceHelper resourceHelper) : IStairCurvePicker
{
    private readonly CurveElementSelectionFilter _curveFilter = new() ;

    private List<Curve> _walkingPathCurves = [] ;
    private List<Curve> _riserCurves = [] ;
    private List<Curve> _innerBoundaryCurves = [] ;
    private List<Curve> _outerBoundaryCurves = [] ;
    private Level? _levelBottom ;
    private Level? _levelTop ;

    public int PickWalkingPath() =>
        PickAndStore(_walkingPathCurves,
            curves =>
            {
                _walkingPathCurves = curves ;
                CaptureLevels() ;
            },
            resourceHelper.GetString("PickPromptWalkingPath")) ;

    public int PickRiserLines() =>
        PickAndStore(_riserCurves,
            curves => _riserCurves = curves,
            resourceHelper.GetString("PickPromptRiserLines")) ;

    public int PickInnerBoundary() =>
        PickAndStore(_innerBoundaryCurves,
            curves => _innerBoundaryCurves = curves,
            resourceHelper.GetString("PickPromptInnerBoundary")) ;

    public int PickOuterBoundary() =>
        PickAndStore(_outerBoundaryCurves,
            curves => _outerBoundaryCurves = curves,
            resourceHelper.GetString("PickPromptOuterBoundary")) ;

    public StairPickSnapshot GetSnapshot() =>
        new()
        {
            WalkingPathCurves = _walkingPathCurves,
            RiserCurves = _riserCurves,
            InnerBoundaryCurves = _innerBoundaryCurves,
            OuterBoundaryCurves = _outerBoundaryCurves,
            LevelBottom = _levelBottom,
            LevelTop = _levelTop
        } ;

    private void CaptureLevels()
    {
        var uiDocument = uiDocumentProvider.GetUIDocument() ;
        if (uiDocument.ActiveView is not ViewPlan viewPlan) {
            _levelBottom = null ;
            _levelTop = null ;
            messageService.ShowWarning(resourceHelper.GetString("MessageActiveViewMustBeFloorPlan")) ;
            return ;
        }

        _levelBottom = viewPlan.GenLevel ;
        _levelTop = uiDocument.Document
            .GetAllElements<Level>()
            .Where(level => level.Elevation > _levelBottom.Elevation)
            .OrderBy(level => level.Elevation)
            .FirstOrDefault() ;

        if (_levelTop == null) {
            messageService.ShowWarning(resourceHelper.GetString("MessageNoLevelAboveFloorPlan")) ;
        }
    }

    private int PickAndStore(List<Curve> existingCurves,
        Action<List<Curve>> setCurves,
        string prompt)
    {
        var uiDocument = uiDocumentProvider.GetUIDocument() ;
        var document = uiDocument.Document ;

        IList<Reference> references ;
        try {
            references = uiDocument.Selection.PickObjects(ObjectType.Element,
                _curveFilter,
                prompt) ;
        }
        catch (OperationCanceledException) {
            return existingCurves.Count ;
        }

        var curves = references.Select(reference => document.GetElement(reference))
            .OfType<CurveElement>()
            .Select(curveElement => curveElement.GeometryCurve.Clone())
            .ToList() ;

        setCurves(curves) ;
        return curves.Count ;
    }
}
