namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;

internal sealed record TeeScenario(
    BeamEndpointSupportInfo GuideBeamInfo,
    IReadOnlyList<BeamEndpointSupportInfo> PairedBeamInfos,
    XYZ OpeningDepthDirection,
    XYZ OpeningLateralDirection,
    bool IsDepthAlongBasisY) ;
