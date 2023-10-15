using System;
using System.Text.RegularExpressions;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class UnitySettings
    {
        public const string APPLICATION_GROUP = "Application";
        public const string RENDERING_GROUP = "Rendering";
        public const string SCREEN_GROUP = "Screen";
        public const string PHYSICS_2D_GROUP = "Physics 2D";
        public const string PHYSICS_3D_GROUP = "Physics 3D";
        
        public static void Install_Application(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.AddNumber(APPLICATION_GROUP, "Time Scale",
                () => Time.timeScale,
                value => Time.timeScale = value,
                0, 100_000);
        }
        
        public static void Install_Rendering(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.AddNumber(RENDERING_GROUP, "Target Frame Rate", 
                () => Application.targetFrameRate,
                value => Application.targetFrameRate = value,
                -1, 100_000);
            
#if UNITY_STANDALONE
            tabAPI.Parameters.Add(RENDERING_GROUP, "VSync", 
                () => QualitySettings.vSyncCount > 0,
                value => QualitySettings.vSyncCount = value ? 1 : 0);
#endif
        }
        
        public static void Install_Screen(SettingsTab.TabAPI tabAPI)
        {
#if UNITY_STANDALONE
            var resolution = tabAPI.Parameters.AddDropdown(SCREEN_GROUP, "Resolution",
                () => $"{Screen.currentResolution.width.ToString()} x {Screen.currentResolution.height.ToString()}",
                value =>
                {
                    if (!Regex.IsMatch(value, @"[0-9]+ x [0-9]+")) return;
                    
                    var res = value.Split(new[] {" x "}, StringSplitOptions.None);
                    
                    var width = int.Parse(res[0]);
                    var height = int.Parse(res[1]);
                    
                    Screen.SetResolution(width, height, Screen.fullScreenMode);
                },
                () =>
                {
                    var resolutions = new string[Screen.resolutions.Length];
                    
                    for (var i = 0; i < resolutions.Length; i++)
                    {
                        var index = resolutions.Length - 1 - i;
                        
                        resolutions[i] = 
                            $"{Screen.resolutions[index].width.ToString()} x {Screen.resolutions[index].height.ToString()}";
                    }
                    
                    return resolutions;
                });
            
            tabAPI.Parameters.AddEnum(SCREEN_GROUP, "Fullscreen Mode",
                () => Screen.fullScreenMode,
                value =>
                {
                    Screen.fullScreenMode = value;

                    if (Screen.fullScreenMode == FullScreenMode.Windowed)
                    {
                        resolution.Parameter.MakeEditable();
                    }
                    else
                    {
                        resolution.Parameter.MakeReadOnly();
                    }
                });
#endif
        }
        
        public static void Install_Physics2D(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.Add(PHYSICS_2D_GROUP, "Gravity",
                () => Physics2D.gravity,
                value => Physics2D.gravity = value);

            tabAPI.CollapseGroup(PHYSICS_2D_GROUP);
        }
        
        public static void Install_Physics3D(SettingsTab.TabAPI tabAPI)
        {
            tabAPI.Parameters.Add(PHYSICS_3D_GROUP, "Gravity",
                () => Physics.gravity,
                value => Physics.gravity = value);

            tabAPI.CollapseGroup(PHYSICS_3D_GROUP);
        }
    }
}