using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;

public sealed class SupportAdjustStrategyFactory(IEnumerable<ISupportAdjustStrategy> strategies)
    : ISupportAdjustStrategyFactory
{
    private readonly Dictionary<SupportElementType, ISupportAdjustStrategy> _strategies =
        strategies.ToDictionary(x => x.SupportType) ;

    public ISupportAdjustStrategy GetStrategy(SupportElementType supportType)
    {
        if (! _strategies.TryGetValue(supportType,
                out var strategy)) {
            throw new InvalidOperationException($"No adjust strategy registered for {supportType}.") ;
        }

        return strategy ;
    }
}
