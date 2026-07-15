using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;

namespace Sonny.Application.UseCases.PickedLinesStairGenerator.Services ;

/// <summary>
///     Interactor for building stairs from picked 2D lines.
/// </summary>
public interface IPickedLinesStairGeneratorInteractor
{
    /// <summary>
    ///     Pick walking path lines drawn in the walking direction.
    /// </summary>
    /// <returns>Number of picked lines.</returns>
    int PickWalkingPath() ;

    /// <summary>
    ///     Pick riser lines including bottom and top floor edges.
    /// </summary>
    /// <returns>Number of picked lines.</returns>
    int PickRiserLines() ;

    /// <summary>
    ///     Pick inner boundary lines.
    /// </summary>
    /// <returns>Number of picked lines.</returns>
    int PickInnerBoundary() ;

    /// <summary>
    ///     Pick outer boundary lines.
    /// </summary>
    /// <returns>Number of picked lines.</returns>
    int PickOuterBoundary() ;

    /// <summary>
    ///     Build stair from current picks and request parameters.
    /// </summary>
    /// <param name="request">Stair parameters in Revit internal unit (feet).</param>
    void Execute(PickedLinesStairGeneratorRequest request) ;
}
