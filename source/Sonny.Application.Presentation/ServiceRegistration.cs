// Licensed to the.NET Foundation under one or more agreements.
// The.NET Foundation licenses this file to you under the MIT license.

using Microsoft.Extensions.DependencyInjection ;
using Sonny.Application.Domain.Services ;
using Sonny.Application.Presentation.AdjustStructureBeam.ViewModels ;
using Sonny.Application.Presentation.AdjustStructureBeam.Views ;
using Sonny.Application.Presentation.PickedLinesStairGenerator.ViewModels ;
using Sonny.Application.Presentation.PickedLinesStairGenerator.Views ;
using Sonny.Application.Presentation.Implements ;
using Sonny.Application.Presentation.Settings.ViewModels ;
using Sonny.Application.Presentation.Settings.Views ;
using Sonny.Application.Presentation.Views ;

namespace Sonny.Application.Presentation ;

/// <summary>
///     Service registration for Sonny.Application.Presentation Layer
/// </summary>
public static class ServiceRegistration
{
    /// <summary>
    ///     Adds Sonny.Application.Presentation Layer services to the service collection
    /// </summary>
    /// <param name="services">The service collection</param>
    public static void AddPresentationsServices(this IServiceCollection services)
    {
        services.AddTransient<ProgressView>() ;
        services.AddTransient<IProgressReporter, ProgressReporter>() ;

        // Settings services
        services.AddTransient<SettingsViewModel>() ;
        services.AddTransient<SettingsView>() ;

        services.AddTransient<AdjustStructureBeamViewModel>() ;
        services.AddTransient<AdjustStructureBeamView>() ;

        services.AddTransient<PickedLinesStairGeneratorViewModel>() ;
        services.AddTransient<PickedLinesStairGeneratorView>() ;
    }
}
