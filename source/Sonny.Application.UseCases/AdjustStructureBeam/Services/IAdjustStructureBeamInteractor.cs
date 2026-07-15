using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;

namespace Sonny.Application.UseCases.AdjustStructureBeam.Services ;

/// <summary>
///     Interactor for adjusting structure beams based on selected columns and beams
/// </summary>
public interface IAdjustStructureBeamInteractor
{
    /// <summary>
    ///     Executes the adjust structure beam workflow
    /// </summary>
    /// <param name="request">Adjustment parameters in Revit internal unit (feet)</param>
    /// <returns>The execution result</returns>
    void Execute(AdjustStructureBeamRequest request) ;
}
