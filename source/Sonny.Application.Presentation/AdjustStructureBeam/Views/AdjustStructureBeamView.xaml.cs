using Sonny.Application.Presentation.AdjustStructureBeam.ViewModels ;
using Sonny.Application.Presentation.Extensions ;

namespace Sonny.Application.Presentation.AdjustStructureBeam.Views ;

public partial class AdjustStructureBeamView
{
    public AdjustStructureBeamView(AdjustStructureBeamViewModel viewModel)
    {
        InitializeComponent() ;
        this.SetOwnerByRevit() ;
        DataContext = viewModel ;
        viewModel.Window = this ;
    }
}
