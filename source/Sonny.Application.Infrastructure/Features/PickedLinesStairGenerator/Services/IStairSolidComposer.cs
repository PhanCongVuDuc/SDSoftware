using Autodesk.Revit.DB.Architecture ;
using Sonny.Application.Domain.Services ;

namespace Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;

/// <summary>
///     Composes stair solids (boolean union) and creates DirectShape elements.
/// </summary>
public interface IStairSolidComposer
{
    /// <summary>
    ///     Unions the given solids with operand-order retry on failure.
    /// </summary>
    /// <param name="stairSolids">Cloned stairs run solids.</param>
    /// <param name="endConnectionSolid">End connection extrusion solid.</param>
    /// <returns>United solid, or null when union fails.</returns>
    Solid? Union(IReadOnlyList<Solid> stairSolids,
        Solid endConnectionSolid) ;

    /// <summary>
    ///     Creates a DirectShape from a united solid.
    /// </summary>
    /// <param name="document">Active Revit document.</param>
    /// <param name="unitedSolid">Solid to assign to the DirectShape.</param>
    void CreateDirectShape(Document document,
        Solid unitedSolid) ;

    /// <summary>
    ///     Rolls back the transaction group and creates a DirectShape from the stairs run solids.
    /// </summary>
    /// <param name="document">Active Revit document.</param>
    /// <param name="stairsRun">Stairs run whose solids are used as fallback geometry.</param>
    /// <param name="transactionGroup">Active transaction group to roll back.</param>
    void CreateFallback(Document document,
        StairsRun stairsRun,
        ITransactionGroupManager transactionGroup) ;
}
