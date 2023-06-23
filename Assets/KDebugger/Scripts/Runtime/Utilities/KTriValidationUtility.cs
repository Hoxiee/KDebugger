#if UNITY_EDITOR
using KDebugger.Plugins.TriInspector;
using KDebugger.Services.Settings;

namespace KDebugger.Utilities
{
    internal static class KTriValidationUtility
    {
        public static bool ValidateBootSettings(out TriValidationResult result, out KBootSettings bootSettings)
        {
            if (!KBootSettings.TryGetInstance(out bootSettings))
            {
                result = TriValidationResult.Error("BootSettings was not found");
                
                return false;
            }
            
            result = TriValidationResult.Valid;

            return true;
        }

        public static bool ValidateCurrentSettings(out TriValidationResult result, out KSettings settings)
        {
            settings = null;
            
            if (!KBootSettings.TryGetInstance(out var bootSettings))
            {
                result = TriValidationResult.Error("BootSettings was not found");

                return false;
            }
            
            var currentSettings = bootSettings.CurrentSettings;
            
            if (!currentSettings)
            {
                result = TriValidationResult.Error("Current Settings is not set in BootSettings");

                return false;
            }
            
            result = TriValidationResult.Valid;
            settings = currentSettings;

            return true;
        }

        public static bool ValidateCurrentSettings(out TriValidationResult result, out KBootSettings bootSettings, out KSettings settings)
        {
            settings = null;
            
            if (!KBootSettings.TryGetInstance(out bootSettings))
            {
                result = TriValidationResult.Error("BootSettings was not found");

                return false;
            }
            
            var currentSettings = bootSettings.CurrentSettings;
            
            if (!currentSettings)
            {
                result = TriValidationResult.Error("Current Settings is not set in BootSettings");

                return false;
            }
            
            result = TriValidationResult.Valid;
            settings = currentSettings;

            return true;
        }
    }
}
#endif