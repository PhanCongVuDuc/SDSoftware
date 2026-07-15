namespace Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;

/// <summary>
///     Execution request for adjusting structure beams. All clearance values are in Revit internal unit (feet).
/// </summary>
public class AdjustStructureBeamRequest
{
    public double BeamWallClearance { get ; set ; }

    public double BeamPillarClearance { get ; set ; }

    public double BeamInlineGap { get ; set ; }

    public double BeamPerpendicularGap { get ; set ; }

    public string SelectedBeamCornerAtPillar { get ; set ; } = "Default" ;

    public bool ExtendCornerTShapeAtPillar { get ; set ; }

    public bool ExtendCornerAtWall { get ; set ; }
}
