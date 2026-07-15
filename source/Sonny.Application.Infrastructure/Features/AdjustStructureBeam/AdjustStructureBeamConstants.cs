namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam ;

internal static class AdjustStructureBeamConstants
{
    /// <summary>
    ///     Angular tolerance (degrees) when classifying beams as parallel to a column axis.
    /// </summary>
    public const double ParallelAngleToleranceDegrees = 3 ;

    /// <summary>
    ///     Minimum beam endpoints on one column that require multi-beam column adjust logic.
    /// </summary>
    public const int MinimumBeamsForColumnGroupLogic = 2 ;

    /// <summary>
    ///     Minimum number of axis-aligned beams required to form a paired-opening guide case.
    /// </summary>
    public const int MinimumPairedAlignedBeamCount = 2 ;

    /// <summary>
    ///     Number of guide (T-stem) beams required for the paired-opening case.
    ///     The guide may be orthogonal on the other column axis or slightly slanted.
    /// </summary>
    public const int RequiredGuideBeamCount = 1 ;

    /// <summary>
    ///     Ratio of column width used as inset from column center when starting an opening.
    /// </summary>
    public const double OpeningStartInsetRatio = 0.3 ;
}
