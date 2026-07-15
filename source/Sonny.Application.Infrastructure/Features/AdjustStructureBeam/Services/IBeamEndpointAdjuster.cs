using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

/// <summary>
///     Adjusts a beam endpoint location relative to its support edge.
/// </summary>
public interface IBeamEndpointAdjuster
{
    /// <summary>
    ///     Moves the supported beam endpoint by the given clearance from the support edge.
    /// </summary>
    /// <param name="info">Beam endpoint support information.</param>
    /// <param name="clearance">Clearance distance from the support edge.</param>
    void Adjust(BeamEndpointSupportInfo info,
        double clearance) ;
}
