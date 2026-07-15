using Autodesk.Revit.UI.Selection ;

namespace Sonny.Application.Infrastructure.Revit.SelectionFilters ;

public sealed class CurveElementSelectionFilter : ISelectionFilter
{
    public bool AllowElement(Element element) => element is CurveElement ;

    public bool AllowReference(Reference reference,
        XYZ position) =>
        false ;
}
