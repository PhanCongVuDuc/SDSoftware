using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;

/// <summary>
///     Creates a sketched Revit stairs run from picked curves and request parameters.
/// </summary>
public interface IStairsRunBuilder
{
    /// <summary>
    ///     Creates a sketched stairs run inside a StairsEditScope and applies slab/clearance settings.
    /// </summary>
    /// <param name="document">Active Revit document.</param>
    /// <param name="snapshot">Picked curves and levels.</param>
    /// <param name="request">Stair parameters in Revit internal unit (feet).</param>
    /// <returns>The created stairs run.</returns>
    StairsRun Create(Document document,
        StairPickSnapshot snapshot,
        PickedLinesStairGeneratorRequest request) ;
}
