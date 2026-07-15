using System.Collections.ObjectModel ;
using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Domain.Entities.Settings ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Presentation.Bases ;
using Sonny.Application.Presentation.Services ;
using Sonny.Application.UseCases.AdjustStructureBeam.Services ;

namespace Sonny.Application.Presentation.AdjustStructureBeam.ViewModels ;

public partial class AdjustStructureBeamViewModel : BaseViewModelWithSettings<AdjustStructureBeamSettings>
{
    private readonly IAdjustStructureBeamInteractor _interactor ;
    private readonly IRevitTaskRunner _revitTaskRunner ;

    public AdjustStructureBeamViewModel(ICommonServices commonServices,
        IDisplayUnitProvider displayUnitProvider,
        IAdjustStructureBeamInteractor interactor,
        IRevitTaskRunner revitTaskRunner,
        IViewModelSettingsService<AdjustStructureBeamSettings> settingsService) : base(commonServices,
        displayUnitProvider,
        settingsService)
    {
        _interactor = interactor ;
        _revitTaskRunner = revitTaskRunner ;

        InitializeWithSettings() ;
    }

    [ObservableProperty]
    private double _beamWallClearanceDisplay = 20 ;

    [ObservableProperty]
    private double _beamPillarClearanceDisplay = 20 ;

    [ObservableProperty]
    private double _beamInlineGapDisplay = 20 ;

    [ObservableProperty]
    private double _beamPerpendicularGapDisplay = 20 ;

    [ObservableProperty]
    private ObservableCollection<string> _beamCornerAtPillarOptions = [] ;

    [ObservableProperty]
    private string _selectedBeamCornerAtPillar = "Default" ;

    [ObservableProperty]
    private bool _extendCornerTShapeAtPillar = true ;

    [ObservableProperty]
    private bool _extendCornerAtWall = true ;

    public double BeamWallClearanceInternal =>
        UnitConverter.ToInternalUnit(BeamWallClearanceDisplay,
            DisplayUnit) ;

    public double BeamPillarClearanceInternal =>
        UnitConverter.ToInternalUnit(BeamPillarClearanceDisplay,
            DisplayUnit) ;

    public double BeamInlineGapInternal =>
        UnitConverter.ToInternalUnit(BeamInlineGapDisplay,
            DisplayUnit) ;

    public double BeamPerpendicularGapInternal =>
        UnitConverter.ToInternalUnit(BeamPerpendicularGapDisplay,
            DisplayUnit) ;

    protected override void OnDataInitialized()
    {
        BeamCornerAtPillarOptions = ["Default"] ;
        SelectedBeamCornerAtPillar = "Default" ;
    }

    protected override void ApplySettings(AdjustStructureBeamSettings settings)
    {
        BeamWallClearanceDisplay = settings.BeamWallClearanceDisplay ;
        BeamPillarClearanceDisplay = settings.BeamPillarClearanceDisplay ;
        BeamInlineGapDisplay = settings.BeamInlineGapDisplay ;
        BeamPerpendicularGapDisplay = settings.BeamPerpendicularGapDisplay ;

        if (BeamCornerAtPillarOptions.Contains(settings.SelectedBeamCornerAtPillar)) {
            SelectedBeamCornerAtPillar = settings.SelectedBeamCornerAtPillar ;
        }

        ExtendCornerTShapeAtPillar = settings.ExtendCornerTShapeAtPillar ;
        ExtendCornerAtWall = settings.ExtendCornerAtWall ;
    }

    protected override AdjustStructureBeamSettings CreateSettings() =>
        new()
        {
            BeamWallClearanceDisplay = BeamWallClearanceDisplay,
            BeamPillarClearanceDisplay = BeamPillarClearanceDisplay,
            BeamInlineGapDisplay = BeamInlineGapDisplay,
            BeamPerpendicularGapDisplay = BeamPerpendicularGapDisplay,
            SelectedBeamCornerAtPillar = SelectedBeamCornerAtPillar,
            ExtendCornerTShapeAtPillar = ExtendCornerTShapeAtPillar,
            ExtendCornerAtWall = ExtendCornerAtWall
        } ;

    protected override void OnDisplayUnitChanged(AppDisplayUnit oldUnit,
        AppDisplayUnit newUnit)
    {
        BeamWallClearanceDisplay = UnitConverter.FromInternalUnit(UnitConverter.ToInternalUnit(BeamWallClearanceDisplay,
                oldUnit),
            newUnit) ;

        BeamPillarClearanceDisplay = UnitConverter.FromInternalUnit(UnitConverter.ToInternalUnit(
                BeamPillarClearanceDisplay,
                oldUnit),
            newUnit) ;

        BeamInlineGapDisplay = UnitConverter.FromInternalUnit(UnitConverter.ToInternalUnit(BeamInlineGapDisplay,
                oldUnit),
            newUnit) ;

        BeamPerpendicularGapDisplay = UnitConverter.FromInternalUnit(UnitConverter.ToInternalUnit(
                BeamPerpendicularGapDisplay,
                oldUnit),
            newUnit) ;
    }

    [RelayCommand]
    private async Task Adjust()
    {
        try {
            SaveSettings() ;

            var request = new AdjustStructureBeamRequest
            {
                BeamWallClearance = BeamWallClearanceInternal,
                BeamPillarClearance = BeamPillarClearanceInternal,
                BeamInlineGap = BeamInlineGapInternal,
                BeamPerpendicularGap = BeamPerpendicularGapInternal,
                SelectedBeamCornerAtPillar = SelectedBeamCornerAtPillar,
                ExtendCornerTShapeAtPillar = ExtendCornerTShapeAtPillar,
                ExtendCornerAtWall = ExtendCornerAtWall
            } ;

            await _revitTaskRunner.RunAsync(() => _interactor.Execute(request)) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }
}
