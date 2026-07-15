namespace Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;

public class AdjustStructureBeamSettings
{
    public double BeamWallClearanceDisplay { get ; set ; } = 20 ;

    public double BeamPillarClearanceDisplay { get ; set ; } = 20 ;

    public double BeamInlineGapDisplay { get ; set ; } = 20 ;

    public double BeamPerpendicularGapDisplay { get ; set ; } = 20 ;

    public string SelectedBeamCornerAtPillar { get ; set ; } = "Default" ;

    public bool ExtendCornerTShapeAtPillar { get ; set ; } = true ;

    public bool ExtendCornerAtWall { get ; set ; } = true ;
}
