using Microsoft.Extensions.DependencyInjection ;
using Serilog ;
using Sonny.Application.Domain.Config.Logging ;
using Sonny.Application.Domain.Entities.AdjustStructureBeam.Models ;
using Sonny.Application.Domain.Entities.PickedLinesStairGenerator.Models ;
using Sonny.Application.Domain.Implements ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Implements ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Services ;
using Sonny.Application.Infrastructure.Features.AdjustStructureBeam.Strategies ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Implements ;
using Sonny.Application.Infrastructure.Features.PickedLinesStairGenerator.Services ;
using Sonny.Application.Infrastructure.Resource.Implements ;
using Sonny.Application.Infrastructure.Revit.Implements ;
using Sonny.Application.Infrastructure.Revit.Managers.Transactions ;
using Sonny.Application.Infrastructure.Revit.Services ;
using Sonny.Application.Presentation ;
using Sonny.Application.Presentation.Implements ;
using Sonny.Application.Presentation.Services ;
using Sonny.Application.UseCases.AdjustStructureBeam.Services ;
using Sonny.Application.UseCases.PickedLinesStairGenerator.Services ;

namespace Sonny.Application ;

/// <summary>
///     Provides a host for the application's services and manages their lifetimes
/// </summary>
public static class Host
{
    private static IServiceProvider? s_serviceProvider ;
    private static readonly object s_lock = new() ;

    /// <summary>
    ///     Starts the host and configures the application's services
    /// </summary>
    public static void Start()
    {
        if (s_serviceProvider != null) {
            return ; // Already initialized
        }

        lock (s_lock) {
            if (s_serviceProvider != null) {
                return ; // Double-check locking
            }

            var services = new ServiceCollection() ;

            // Logging
            services.AddSerilogConfiguration() ;
            services.AddSingleton<IResourceHelper, ResourceHelper>() ;
            services.AddSingleton<ITransactionManagerFactory, TransactionManagerFactory>() ;
            services.AddSingleton<IFailurePreprocessorFactory, FailurePreprocessorFactory>() ;
            services.AddSingleton<IPoint3DConverter, Point3DConverter>() ;

            // Common services
            services.AddSingleton<IMessageService, MessageService>() ;
            services.AddSingleton<IUnitConverter, UnitConverter>() ;
            services.AddSingleton<ISettingsService, SettingsService>() ;

            // Resources initializer (must be registered after ISettingsService)
            services.AddSingleton<ResourcesInitializer>() ;

            // Language change handler (must be registered after ISettingsService)
            services.AddSingleton<LanguageChangeHandler>() ;

            // UIDocument Provider (Singleton - stores current UIDocument)
            services.AddSingleton<IUIDocumentProvider, UIDocumentProvider>() ;

            // RevitDocument (Singleton - gets UIDocument from provider each time, no caching)
            services.AddTransient<IRevitDocument, RevitDocument>() ;

            // DisplayUnitProvider (depends on IRevitDocument)
            services.AddTransient<IDisplayUnitProvider, DisplayUnitProvider>() ;

            // ViewScaleProvider (depends on IRevitDocument)
            services.AddTransient<IViewScaleProvider, ViewScaleProvider>() ;

            // CommonServices (Singleton - gets fresh UIDocument from provider via IRevitDocument)
            services.AddTransient<ICommonServices, CommonServices>() ;

            // RevitTaskRunner (for async Revit API execution)
            services.AddSingleton<IRevitTaskRunner, RevitTaskRunner>() ;

            // AdjustStructureBeam
            services.AddTransient<IBeamSupportAnalyzer, BeamSupportAnalyzer>() ;
            services.AddTransient<IBeamEndpointAdjuster, BeamEndpointAdjuster>() ;
            services.AddTransient<IBeamOpeningService, BeamOpeningService>() ;
            services.AddTransient<ISupportAdjustStrategy, WallSupportAdjustStrategy>() ;
            services.AddTransient<ISupportAdjustStrategy, PerpendicularBeamSupportAdjustStrategy>() ;
            services.AddTransient<ISupportAdjustStrategy, ColumnSupportAdjustStrategy>() ;
            services.AddTransient<ISupportAdjustStrategyFactory, SupportAdjustStrategyFactory>() ;
            services.AddTransient<IAdjustStructureBeamInteractor, AdjustStructureBeamInteractor>() ;
            services.AddTransient<IViewModelSettingsService<AdjustStructureBeamSettings>>(_ =>
                new ViewModelSettingsService<AdjustStructureBeamSettings>()) ;

            // PickedLinesStairGenerator
            services.AddTransient<IStairCurvePicker, StairCurvePicker>() ;
            services.AddTransient<IStairsRunBuilder, StairsRunBuilder>() ;
            services.AddTransient<IStairEndConnectionBuilder, StairEndConnectionBuilder>() ;
            services.AddTransient<IStairSolidComposer, StairSolidComposer>() ;
            services.AddTransient<IPickedLinesStairGeneratorInteractor, PickedLinesStairGeneratorInteractor>() ;
            services.AddTransient<IViewModelSettingsService<PickedLinesStairGeneratorSettings>>(_ =>
                new ViewModelSettingsService<PickedLinesStairGeneratorSettings>()) ;

            services.AddPresentationsServices() ; // Presentation services (Views)

            s_serviceProvider = services.BuildServiceProvider() ;

            // Initialize LanguageChangeHandler to subscribe to language change events
            _ = s_serviceProvider.GetRequiredService<LanguageChangeHandler>() ;

            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException ;
        }
    }

    /// <summary>
    ///     Ensures the host is initialized (lazy initialization for Addin Manager debugging)
    /// </summary>
    private static void EnsureInitialized()
    {
        if (s_serviceProvider == null) {
            Start() ;
        }
    }

    /// <summary>
    ///     Get service of type <typeparamref name="T" />
    /// </summary>
    /// <typeparam name="T">The type of service object to get</typeparam>
    /// <exception cref="System.InvalidOperationException">There is no service of type <typeparamref name="T" /></exception>
    public static T GetService<T>() where T : class
    {
        EnsureInitialized() ;
        return s_serviceProvider!.GetRequiredService<T>() ;
    }

    private static void OnUnhandledException(object sender,
        UnhandledExceptionEventArgs args)
    {
        var exception = (Exception)args.ExceptionObject ;
        var logger = GetService<ILogger>() ;
        logger.Fatal(exception,
            "Domain unhandled exception") ;
    }
}
