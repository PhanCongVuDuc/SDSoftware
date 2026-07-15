using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

/// <summary>
///     Resolves the support adjust strategy for a support element type.
/// </summary>
public interface ISupportAdjustStrategyFactory
{
    /// <summary>
    ///     Gets the strategy that handles the given support type.
    /// </summary>
    /// <param name="supportType">Support element type.</param>
    /// <returns>Matching strategy.</returns>
    ISupportAdjustStrategy GetStrategy(SupportElementType supportType) ;
}
