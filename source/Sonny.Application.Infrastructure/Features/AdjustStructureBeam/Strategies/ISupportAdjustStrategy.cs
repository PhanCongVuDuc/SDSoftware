using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;

/// <summary>
///     Adjusts beams that share the same support element type.
/// </summary>
public interface ISupportAdjustStrategy
{
    /// <summary>
    ///     Support element type handled by this strategy.
    /// </summary>
    SupportElementType SupportType { get ; }

    /// <summary>
    ///     Adjusts all beam endpoints that share the same support element.
    /// </summary>
    /// <param name="infos">Beam endpoint infos grouped by one support.</param>
    /// <param name="request">User request settings.</param>
    void Adjust(IReadOnlyList<BeamEndpointSupportInfo> infos,
        AdjustStructureBeamRequest request) ;
}
