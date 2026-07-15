using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Models ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;

/// <summary>
///     Picks and stores stair sketch curves (walking path, risers, boundaries) and captured levels.
/// </summary>
public interface IStairCurvePicker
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
    ///     Returns a snapshot of the current pick state for stair generation.
    /// </summary>
    StairPickSnapshot GetSnapshot() ;
}
