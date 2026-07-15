using Sonny.Application.Commands ;
using Sonny.EasyRibbon.UIAttributeBase ;

namespace Sonny.Application.Ribbon ;

/// <summary>
///     Main ribbon tab for Sonny application
/// </summary>
[Tab("Sonny")]
public class SonnyTab
{
    /// <summary>
    ///     Panel for application settings
    /// </summary>
    [Panel("Settings")]
    public class SettingsPanel
    {
        /// <summary>
        ///     Button for application settings
        /// </summary>
        [Button("Settings",
            typeof( SettingsCommand ),
            Image = "/Sonny.Application;component/Resources/Icons/SettingsCommand16.png",
            LargeImage = "/Sonny.Application;component/Resources/Icons/SettingsCommand32.png",
            ToolTip = "Open application settings",
            LongDescription = "Configure application preferences including display units")]
        public class SettingsButton ;
    }

    [Panel("Test SD SOFTWARE")]
    public class TestPanel
    {
        /// <summary>
        ///     Button for auto column dimension feature
        /// </summary>
        [Button("Adjust Structure Beam",
            typeof( AdjustStructureBeamCommand ),
            Image = "/Sonny.Application;component/Resources/Icons/AdjustStructureBeam16.png",
            LargeImage = "/Sonny.Application;component/Resources/Icons/AdjustStructureBeam32.png")]
        public class AdjustStructureBeamButton ;

        [Button("Picked Lines Stair Generator",
            typeof( PickedLinesStairGeneratorCommand ),
            Image = "/Sonny.Application;component/Resources/Icons/PickedLinesStairGenerator16.png",
            LargeImage = "/Sonny.Application;component/Resources/Icons/PickedLinesStairGenerator32.png")]
        public class PickedLinesStairGeneratorButton ;
    }
}
