using System.Collections.ObjectModel ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Domain.Entities.Settings ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Presentation.Bases ;
using Sonny.Application.Presentation.Services ;
using Sonny.Application.UseCases.PickedLinesStairGenerator.Services ;

namespace Sonny.Application.Presentation.PickedLinesStairGenerator.ViewModels ;

public partial class PickedLinesStairGeneratorViewModel : BaseViewModelWithSettings<PickedLinesStairGeneratorSettings>
{
    private readonly IPickedLinesStairGeneratorInteractor _interactor ;
    private readonly IRevitTaskRunner _revitTaskRunner ;

    public PickedLinesStairGeneratorViewModel(ICommonServices commonServices,
        IDisplayUnitProvider displayUnitProvider,
        IPickedLinesStairGeneratorInteractor interactor,
        IRevitTaskRunner revitTaskRunner,
        IViewModelSettingsService<PickedLinesStairGeneratorSettings> settingsService) : base(commonServices,
        displayUnitProvider,
        settingsService)
    {
        _interactor = interactor ;
        _revitTaskRunner = revitTaskRunner ;

        InitializeWithSettings() ;
    }

    [ObservableProperty]
    private double _floorHeightDisplay = 3000 ;

    [ObservableProperty]
    private double _slabThicknessDisplay = 160 ;

    [ObservableProperty]
    private double _verticalOffsetDisplay = 110 ;

    [ObservableProperty]
    private double _horizontalOffsetDisplay = 120 ;

    [ObservableProperty]
    private double _startTreadConnectionDepthDisplay = 245 ;

    [ObservableProperty]
    private double _endTreadConnectionDepthDisplay = 245 ;

    [ObservableProperty]
    private double _noseDisplay = 30 ;

    [ObservableProperty]
    private double _filletDisplay = 15 ;

    [ObservableProperty]
    private ObservableCollection<BeginConnectionType> _beginConnectionTypeOptions = [] ;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof( IsGroundFloorConnection ))]
    private BeginConnectionType _selectedBeginConnectionType = BeginConnectionType.GroundFloor ;

    [ObservableProperty]
    private double _groundFloorClearanceDisplay = 20 ;

    [ObservableProperty]
    private double _foundationBlockLengthDisplay = 200 ;

    [ObservableProperty]
    private double _foundationBlockDepthDisplay = 300 ;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof( WalkingPathStatus ))]
    private int _walkingPathCount ;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof( RiserLinesStatus ))]
    private int _riserLinesCount ;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof( InnerBoundaryStatus ))]
    private int _innerBoundaryCount ;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof( OuterBoundaryStatus ))]
    private int _outerBoundaryCount ;

    public bool IsGroundFloorConnection => SelectedBeginConnectionType == BeginConnectionType.GroundFloor ;

    public string WalkingPathStatus =>
        ResourceHelper.GetString("StatusPickedCount",
            WalkingPathCount) ;

    public string RiserLinesStatus =>
        ResourceHelper.GetString("StatusPickedCount",
            RiserLinesCount) ;

    public string InnerBoundaryStatus =>
        ResourceHelper.GetString("StatusPickedCount",
            InnerBoundaryCount) ;

    public string OuterBoundaryStatus =>
        ResourceHelper.GetString("StatusPickedCount",
            OuterBoundaryCount) ;

    public double FloorHeightInternal =>
        UnitConverter.ToInternalUnit(FloorHeightDisplay,
            DisplayUnit) ;

    public double SlabThicknessInternal =>
        UnitConverter.ToInternalUnit(SlabThicknessDisplay,
            DisplayUnit) ;

    public double VerticalOffsetInternal =>
        UnitConverter.ToInternalUnit(VerticalOffsetDisplay,
            DisplayUnit) ;

    public double HorizontalOffsetInternal =>
        UnitConverter.ToInternalUnit(HorizontalOffsetDisplay,
            DisplayUnit) ;

    public double StartTreadConnectionDepthInternal =>
        UnitConverter.ToInternalUnit(StartTreadConnectionDepthDisplay,
            DisplayUnit) ;

    public double EndTreadConnectionDepthInternal =>
        UnitConverter.ToInternalUnit(EndTreadConnectionDepthDisplay,
            DisplayUnit) ;

    public double NoseInternal =>
        UnitConverter.ToInternalUnit(NoseDisplay,
            DisplayUnit) ;

    public double FilletInternal =>
        UnitConverter.ToInternalUnit(FilletDisplay,
            DisplayUnit) ;

    public double GroundFloorClearanceInternal =>
        UnitConverter.ToInternalUnit(GroundFloorClearanceDisplay,
            DisplayUnit) ;

    public double FoundationBlockLengthInternal =>
        UnitConverter.ToInternalUnit(FoundationBlockLengthDisplay,
            DisplayUnit) ;

    public double FoundationBlockDepthInternal =>
        UnitConverter.ToInternalUnit(FoundationBlockDepthDisplay,
            DisplayUnit) ;

    protected override void OnDataInitialized()
    {
        BeginConnectionTypeOptions = new ObservableCollection<BeginConnectionType>(
            (BeginConnectionType[])Enum.GetValues(typeof( BeginConnectionType ))) ;
        SelectedBeginConnectionType = BeginConnectionType.GroundFloor ;
    }

    protected override void ApplySettings(PickedLinesStairGeneratorSettings settings)
    {
        FloorHeightDisplay = settings.FloorHeightDisplay ;
        SlabThicknessDisplay = settings.SlabThicknessDisplay ;
        VerticalOffsetDisplay = settings.VerticalOffsetDisplay ;
        HorizontalOffsetDisplay = settings.HorizontalOffsetDisplay ;
        StartTreadConnectionDepthDisplay = settings.StartTreadConnectionDepthDisplay ;
        EndTreadConnectionDepthDisplay = settings.EndTreadConnectionDepthDisplay ;
        NoseDisplay = settings.NoseDisplay ;
        FilletDisplay = settings.FilletDisplay ;
        SelectedBeginConnectionType = settings.BeginConnectionType ;
        GroundFloorClearanceDisplay = settings.GroundFloorClearanceDisplay ;
        FoundationBlockLengthDisplay = settings.FoundationBlockLengthDisplay ;
        FoundationBlockDepthDisplay = settings.FoundationBlockDepthDisplay ;
    }

    protected override PickedLinesStairGeneratorSettings CreateSettings() =>
        new()
        {
            FloorHeightDisplay = FloorHeightDisplay,
            SlabThicknessDisplay = SlabThicknessDisplay,
            VerticalOffsetDisplay = VerticalOffsetDisplay,
            HorizontalOffsetDisplay = HorizontalOffsetDisplay,
            StartTreadConnectionDepthDisplay = StartTreadConnectionDepthDisplay,
            EndTreadConnectionDepthDisplay = EndTreadConnectionDepthDisplay,
            NoseDisplay = NoseDisplay,
            FilletDisplay = FilletDisplay,
            BeginConnectionType = SelectedBeginConnectionType,
            GroundFloorClearanceDisplay = GroundFloorClearanceDisplay,
            FoundationBlockLengthDisplay = FoundationBlockLengthDisplay,
            FoundationBlockDepthDisplay = FoundationBlockDepthDisplay
        } ;

    protected override void OnDisplayUnitChanged(AppDisplayUnit oldUnit,
        AppDisplayUnit newUnit)
    {
        FloorHeightDisplay = ConvertDisplay(FloorHeightDisplay,
            oldUnit,
            newUnit) ;
        SlabThicknessDisplay = ConvertDisplay(SlabThicknessDisplay,
            oldUnit,
            newUnit) ;
        VerticalOffsetDisplay = ConvertDisplay(VerticalOffsetDisplay,
            oldUnit,
            newUnit) ;
        HorizontalOffsetDisplay = ConvertDisplay(HorizontalOffsetDisplay,
            oldUnit,
            newUnit) ;
        StartTreadConnectionDepthDisplay = ConvertDisplay(StartTreadConnectionDepthDisplay,
            oldUnit,
            newUnit) ;
        EndTreadConnectionDepthDisplay = ConvertDisplay(EndTreadConnectionDepthDisplay,
            oldUnit,
            newUnit) ;
        NoseDisplay = ConvertDisplay(NoseDisplay,
            oldUnit,
            newUnit) ;
        FilletDisplay = ConvertDisplay(FilletDisplay,
            oldUnit,
            newUnit) ;
        GroundFloorClearanceDisplay = ConvertDisplay(GroundFloorClearanceDisplay,
            oldUnit,
            newUnit) ;
        FoundationBlockLengthDisplay = ConvertDisplay(FoundationBlockLengthDisplay,
            oldUnit,
            newUnit) ;
        FoundationBlockDepthDisplay = ConvertDisplay(FoundationBlockDepthDisplay,
            oldUnit,
            newUnit) ;
    }

    private double ConvertDisplay(double value,
        AppDisplayUnit oldUnit,
        AppDisplayUnit newUnit) =>
        UnitConverter.FromInternalUnit(UnitConverter.ToInternalUnit(value,
                oldUnit),
            newUnit) ;

    [RelayCommand]
    private async Task PickWalkingPath()
    {
        try {
            WalkingPathCount = await _revitTaskRunner.RunAsync(() => _interactor.PickWalkingPath()) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }

    [RelayCommand]
    private async Task PickRiserLines()
    {
        try {
            RiserLinesCount = await _revitTaskRunner.RunAsync(() => _interactor.PickRiserLines()) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }

    [RelayCommand]
    private async Task PickInnerBoundary()
    {
        try {
            InnerBoundaryCount = await _revitTaskRunner.RunAsync(() => _interactor.PickInnerBoundary()) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }

    [RelayCommand]
    private async Task PickOuterBoundary()
    {
        try {
            OuterBoundaryCount = await _revitTaskRunner.RunAsync(() => _interactor.PickOuterBoundary()) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }

    [RelayCommand]
    private async Task BuildStair()
    {
        try {
            SaveSettings() ;

            var request = new PickedLinesStairGeneratorRequest
            {
                FloorHeight = FloorHeightInternal,
                SlabThickness = SlabThicknessInternal,
                VerticalOffset = VerticalOffsetInternal,
                HorizontalOffset = HorizontalOffsetInternal,
                StartTreadConnectionDepth = StartTreadConnectionDepthInternal,
                EndTreadConnectionDepth = EndTreadConnectionDepthInternal,
                Nose = NoseInternal,
                Fillet = FilletInternal,
                BeginConnectionType = SelectedBeginConnectionType,
                GroundFloorClearance = GroundFloorClearanceInternal,
                FoundationBlockLength = FoundationBlockLengthInternal,
                FoundationBlockDepth = FoundationBlockDepthInternal
            } ;

            await _revitTaskRunner.RunAsync(() => _interactor.Execute(request)) ;
        }
        catch (Exception e) {
            MessageService.ShowError(e.Message) ;
        }
    }
}
