namespace Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;

/// <summary>
///     Execution request for building stairs from picked lines.
///     All dimensional values are in Revit internal unit (feet).
/// </summary>
public class PickedLinesStairGeneratorRequest
{
    public double FloorHeight { get ; set ; }

    public double SlabThickness { get ; set ; }

    public double VerticalOffset { get ; set ; }

    public double HorizontalOffset { get ; set ; }

    public double StartTreadConnectionDepth { get ; set ; }

    public double EndTreadConnectionDepth { get ; set ; }

    public double Nose { get ; set ; }

    public double Fillet { get ; set ; }

    public BeginConnectionType BeginConnectionType { get ; set ; }

    public double GroundFloorClearance { get ; set ; }

    public double FoundationBlockLength { get ; set ; }

    public double FoundationBlockDepth { get ; set ; }
}
