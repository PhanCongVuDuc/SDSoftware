using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.RevitExtensions.RevitWrapper ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

/// <summary>
///     Creates beam openings for column-related adjust scenarios.
/// </summary>
public interface IBeamOpeningService
{
    /// <summary>
    ///     Cuts an opening on a single slanted beam around a column.
    /// </summary>
    /// <param name="beamEndpointSupportInfo">Beam endpoint support information.</param>
    /// <param name="beamInlineGap">Inline gap clearance.</param>
    /// <param name="groupDirection">Opening depth direction.</param>
    /// <param name="lateralDirection">Opening lateral direction.</param>
    void ApplyOpeningCut(BeamEndpointSupportInfo beamEndpointSupportInfo,
        double beamInlineGap,
        XYZ groupDirection,
        XYZ lateralDirection) ;

    /// <summary>
    ///     Cuts openings on a guide beam and its paired aligned beams around a column.
    /// </summary>
    /// <param name="guideBeamInfo">Guide (slanted) beam endpoint info.</param>
    /// <param name="column">Column wrapper.</param>
    /// <param name="openingDepthDirection">Opening depth direction.</param>
    /// <param name="openingLateralDirection">Opening lateral direction.</param>
    /// <param name="pairedBeamInfos">Paired aligned beam infos.</param>
    /// <param name="isDepthAlongBasisY">True when opening depth follows column BasisY.</param>
    /// <param name="beamInlineGap">Inline gap clearance.</param>
    void ApplyGuideAndPairedBeamOpenings(BeamEndpointSupportInfo guideBeamInfo,
        ColumnWrapperBase column,
        XYZ openingDepthDirection,
        XYZ openingLateralDirection,
        IReadOnlyList<BeamEndpointSupportInfo> pairedBeamInfos,
        bool isDepthAlongBasisY,
        double beamInlineGap) ;
}
