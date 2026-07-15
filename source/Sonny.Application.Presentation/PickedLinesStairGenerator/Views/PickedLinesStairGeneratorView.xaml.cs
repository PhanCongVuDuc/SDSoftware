using Sonny.Application.Presentation.Extensions ;
using Sonny.Application.Presentation.PickedLinesStairGenerator.ViewModels ;

namespace Sonny.Application.Presentation.PickedLinesStairGenerator.Views ;

public partial class PickedLinesStairGeneratorView
{
    public PickedLinesStairGeneratorView(PickedLinesStairGeneratorViewModel viewModel)
    {
        InitializeComponent() ;
        this.SetOwnerByRevit() ;
        DataContext = viewModel ;
        viewModel.Window = this ;
    }
}
