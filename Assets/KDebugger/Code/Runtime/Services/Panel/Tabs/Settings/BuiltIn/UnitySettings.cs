using System;
using System.Text.RegularExpressions;
using KDebugger.Services.VisualParameters.Parameters;
using UnityEngine;

namespace KDebugger.Services.Panel.Tabs.Settings.BuiltIn
{
    internal static class UnitySettings
    {
        public static void Install_Application(SettingsTab.TabAPI tabAPI)
        {
            var (_, targetFrameRate) = tabAPI.AddVisualParameter<int, double>("Application", "Target Frame Rate", 
                () => Application.targetFrameRate, 
                value =>
                {
                    Application.targetFrameRate = value <= -1 ? -1 : value;
                });

            var (_, timeScale) = tabAPI.AddVisualParameter<float, double>("Application", "Time Scale", 
                () => Time.timeScale, 
                value =>
                {
                    Time.timeScale = value;
                });
        }
        
        public static void Install_Screen(SettingsTab.TabAPI tabAPI)
        {
            var (_, resolution) = tabAPI.AddSpecificVisualParameter<DropdownVisualParameter, string>("Screen", "Resolution",
                () => $"{Screen.currentResolution.width.ToString()} x {Screen.currentResolution.height.ToString()}",
                value =>
                {
                    if (!Regex.IsMatch(value, @"[0-9]+ x [0-9]+")) return;
                    
                    var resolution = value.Split(new[] {" x "}, StringSplitOptions.None);
                    
                    var width = int.Parse(resolution[0]);
                    var height = int.Parse(resolution[1]);
                    
                    Screen.SetResolution(width, height, Screen.fullScreenMode);
                },
                parameter =>
                {
                    var resolutions = new string[Screen.resolutions.Length];
                    
                    for (var j = resolutions.Length - 1; j >= 0; j--)
                    {
                        resolutions[j] = $"{Screen.resolutions[j].width.ToString()} x {Screen.resolutions[j].height.ToString()}";
                    }
                    
                    parameter.SetSource(resolutions);
                });
        }
        
        public static void Install_Physics2D(SettingsTab.TabAPI tabAPI)
        {
            var (_, gravity) = tabAPI.AddVisualParameter("Physics 2D", "Gravity",
                () => Physics2D.gravity,
                value =>
                {
                    Physics2D.gravity = value;
                });
        }
        
        public static void Install_Physics3D(SettingsTab.TabAPI tabAPI)
        {
            var (_, gravity) = tabAPI.AddVisualParameter("Physics 3D", "Gravity",
                () => Physics.gravity,
                value =>
                {
                    Physics.gravity = value;
                });
        }
    }
}