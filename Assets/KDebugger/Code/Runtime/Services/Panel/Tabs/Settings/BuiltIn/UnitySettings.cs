using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class UnitySettings
    {
        public const string APPLICATION_GROUP = "Application";
        public const string SCREEN_GROUP = "Screen";
        public const string AUDIO_GROUP = "Audio";
        public const string QUALITY_GROUP = "Quality";
        public const string PHYSICS_GROUP = "Physics";
        
        public static void Install_Application(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.AddNumber(APPLICATION_GROUP, "Time Scale",
                () => Time.timeScale,
                value => Time.timeScale = value,
                0, 100_000);
            
            // TODO: Change logic on mobile platforms
#if UNITY_STANDALONE
            tabAPI.Parameters.AddNumber(APPLICATION_GROUP, "Target Frame Rate", 
                () => Application.targetFrameRate,
                value => Application.targetFrameRate = value,
                -1, 100_000);
            
            tabAPI.Parameters.Add(APPLICATION_GROUP, "VSync", 
                () => QualitySettings.vSyncCount > 0,
                value => QualitySettings.vSyncCount = value ? 1 : 0);
#else
            
#endif
        }
        
        public static void Install_Screen(SettingsTab.TabAPI tabAPI)
        {
#if UNITY_STANDALONE
            var resolution = tabAPI.Parameters.Add(SCREEN_GROUP, "Resolution",
                () => Screen.currentResolution,
                value =>
                {
#if UNITY_2021_2_OR_NEWER
                    Screen.SetResolution(value.width, value.height, Screen.fullScreenMode, value.refreshRateRatio);
#else
                    Screen.SetResolution(value.width, value.height, Screen.fullScreenMode, value.refreshRate);
#endif
                });
            
            // var resolution = tabAPI.Parameters.AddDropdown(SCREEN_GROUP, "Resolution",
            //     () => $"{Screen.currentResolution.width.ToString()} x {Screen.currentResolution.height.ToString()}",
            //     value =>
            //     {
            //         if (!Regex.IsMatch(value, @"[0-9]+ x [0-9]+")) return;
            //         
            //         var res = value.Split(new[] {" x "}, StringSplitOptions.None);
            //         
            //         var width = int.Parse(res[0]);
            //         var height = int.Parse(res[1]);
            //         // var refreshRate = int.Parse(res[2]);
            //         
            //         Screen.SetResolution(width, height, Screen.fullScreenMode);
            //     },
            //     () =>
            //     {
            //         var resolutions = Screen.resolutions;
            //         var resolutionStrings = new List<string>();
            //         
            //         foreach (var res in resolutions.Reverse())
            //         {
            //             var resolutionString = $"{res.width.ToString()} x {res.height.ToString()}";
            //             
            //             if (resolutionStrings.Contains(resolutionString)) continue;
            //             
            //             resolutionStrings.Add(resolutionString);
            //         }
            //
            //         return resolutionStrings;
            //     });
            
            tabAPI.Parameters.AddEnum(SCREEN_GROUP, "Fullscreen Mode",
                () => Screen.fullScreenMode,
                value =>
                {
                    Screen.fullScreenMode = value;

                    if (value == FullScreenMode.Windowed)
                    {
                        resolution.Parameter.MakeEditable();
                    }
                    else
                    {
                        resolution.Parameter.MakeReadOnly();
                    }
                });
            
            tabAPI.CollapseGroup(SCREEN_GROUP);
#endif
        }
        
        public static void Install_Audio(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.AddNumber(AUDIO_GROUP, "Global Volume",
                () => AudioListener.volume,
                value => AudioListener.volume = value,
                0, 1);

            tabAPI.Parameters.AddEnum(AUDIO_GROUP, "Default Speaker Mode",
                () => AudioSettings.speakerMode,
                value =>
                {
                    var config = AudioSettings.GetConfiguration();

                    config.speakerMode = value;

                    AudioSettings.Reset(config);
                });
            
            tabAPI.CollapseGroup(AUDIO_GROUP);
        }
        
        public static void Install_Quality(SettingsTab.TabAPI tabAPI)
        {
            var qualityTiers = QualitySettings.names;
            
            tabAPI.Parameters.AddDropdown(QUALITY_GROUP, "Quality Level", 
                () => qualityTiers[QualitySettings.GetQualityLevel()],
                value => QualitySettings.SetQualityLevel(Array.IndexOf(qualityTiers, value)),
                qualityTiers);
            
            tabAPI.Parameters.AddTitle(QUALITY_GROUP, "[ RENDERING ]");
            
            tabAPI.Parameters.AddEnum(QUALITY_GROUP, "Anti-Aliasing", 
                () => (AntiAliasing)QualitySettings.antiAliasing,
                value => QualitySettings.antiAliasing = (int)value);
            
            tabAPI.Parameters.AddEnum(QUALITY_GROUP, "Anisotropic Filtering",
                () => QualitySettings.anisotropicFiltering,
                value => QualitySettings.anisotropicFiltering = value);

            tabAPI.Parameters.AddTitle(QUALITY_GROUP, "[ SHADOWS ]");
            
            tabAPI.Parameters.AddEnum(QUALITY_GROUP, "Type",
                () => QualitySettings.shadows,
                value => QualitySettings.shadows = value);
            
            tabAPI.Parameters.AddEnum(QUALITY_GROUP, "Resolution",
                () => QualitySettings.shadowResolution,
                value => QualitySettings.shadowResolution = value);
            
            tabAPI.Parameters.AddNumber(QUALITY_GROUP, "Distance", 
                () => QualitySettings.shadowDistance,
                value => QualitySettings.shadowDistance = value,
                0);
            
            tabAPI.CollapseGroup(QUALITY_GROUP);
        }
        
        public static void Install_Physics(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.Add(PHYSICS_GROUP, "Gravity 2D",
                () => Physics2D.gravity,
                value => Physics2D.gravity = value);
            
            tabAPI.Parameters.Add(PHYSICS_GROUP, "Gravity 3D",
                () => Physics.gravity,
                value => Physics.gravity = value);

            tabAPI.CollapseGroup(PHYSICS_GROUP);
        }
        
        private enum AntiAliasing
        {
            Disabled,
            [EnumMember(Value = "MSAAx2")]
            MSAA2 = 2,
            [EnumMember(Value = "MSAAx4")]
            MSAA4 = 4,
            [EnumMember(Value = "MSAAx8")]
            MSAA8 = 8,
        }
    }
}