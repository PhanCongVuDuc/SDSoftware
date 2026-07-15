using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;

public sealed class PerpendicularBeamSupportAdjustStrategy(IBeamEndpointAdjuster beamEndpointAdjuster)
    : ISupportAdjustStrategy
{
    public SupportElementType SupportType => SupportElementType.PerpendicularBeam ;

    public void Adjust(IReadOnlyList<BeamEndpointSupportInfo> infos,
        AdjustStructureBeamRequest request)
    {
        foreach (var info in infos) {
            beamEndpointAdjuster.Adjust(info,
                request.BeamPerpendicularGap) ;
        }
    }
}
