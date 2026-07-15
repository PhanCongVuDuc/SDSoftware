using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;

/// <summary>
///     Builds the end-tread connection solid attached to a stairs run.
/// </summary>
public interface IStairEndConnectionBuilder
{
    /// <summary>
    ///     Attempts to build the end connection extrusion solid from the stairs run geometry.
    /// </summary>
    /// <param name="stairsRun">Created stairs run.</param>
    /// <param name="request">Stair parameters in Revit internal unit (feet).</param>
    /// <returns>
    ///     Success with solid, NeedsFallback when floor height is invalid / geometry insufficient,
    ///     or Aborted when required stair path geometry is missing.
    /// </returns>
    EndConnectionBuildResult TryBuild(StairsRun stairsRun,
        PickedLinesStairGeneratorRequest request) ;
}
