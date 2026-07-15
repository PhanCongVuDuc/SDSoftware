namespace Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;

public class PickedLinesStairGeneratorSettings
{
    public double FloorHeightDisplay { get ; set ; } = 2934 ;

    public double SlabThicknessDisplay { get ; set ; } = 160 ;

    public double VerticalOffsetDisplay { get ; set ; } = 110 ;

    public double HorizontalOffsetDisplay { get ; set ; } = 120 ;

    public double StartTreadConnectionDepthDisplay { get ; set ; } = 245 ;

    public double EndTreadConnectionDepthDisplay { get ; set ; } = 245 ;

    public double NoseDisplay { get ; set ; } = 30 ;

    public double FilletDisplay { get ; set ; } = 15 ;

    public BeginConnectionType BeginConnectionType { get ; set ; } = BeginConnectionType.GroundFloor ;

    public double GroundFloorClearanceDisplay { get ; set ; } = 20 ;

    public double FoundationBlockLengthDisplay { get ; set ; } = 200 ;

    public double FoundationBlockDepthDisplay { get ; set ; } = 300 ;
}
