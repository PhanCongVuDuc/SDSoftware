using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Models ;

namespace Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;

/// <summary>
///     Analyzes beam endpoints and finds intersecting support elements.
/// </summary>
public interface IBeamSupportAnalyzer
{
    /// <summary>
    ///     Collects start/end support analyses for the given structural framing beams.
    /// </summary>
    /// <param name="beams">Structural framing family instances.</param>
    /// <param name="elementIds">Selected element ids used as intersection candidates.</param>
    /// <returns>Analyses that have at least one endpoint support.</returns>
    IReadOnlyList<BeamSupportAnalysis> Collect(IEnumerable<FamilyInstance> beams,
        HashSet<ElementId> elementIds) ;
}
