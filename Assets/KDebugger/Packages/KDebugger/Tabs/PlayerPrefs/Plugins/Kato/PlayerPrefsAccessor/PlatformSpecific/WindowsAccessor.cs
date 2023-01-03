using System.Collections.Generic;
using KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.View.PrefsView;
using UnityEngine;

#if (UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN) && !(NET_STANDARD || NET_STANDARD_2_0 || NET_STANDARD_2_1)

#else
using System;
#endif

namespace KDebugger.Packages.KDebugger.Tabs.PlayerPrefs.Plugins.Kato.PlayerPrefsAccessor.PlatformSpecific
{
    public sealed class WindowsAccessor : PPrefsAccessorBase
    {
        public override List<PlayerPrefsEntry> Retrieve()
        {
#if (UNITY_EDITOR_WIN || UNITY_STANDALONE_WIN) && !(NET_STANDARD || NET_STANDARD_2_0 || NET_STANDARD_2_1)

#if UNITY_EDITOR_WIN
            var registryKey = Microsoft.Win32.Registry.CurrentUser
                .OpenSubKey($"Software\\Unity\\UnityEditor\\{Application.companyName}\\{Application.productName}", true);
#else
            var registryKey = Microsoft.Win32.Registry.CurrentUser
                .OpenSubKey($"Software\\{Application.companyName}\\{Application.productName}", true);
#endif

            if (registryKey == null) return null;

            var valueNames = registryKey.GetValueNames();

            var playerPrefsEntries = new List<PlayerPrefsEntry>();

            foreach (var key in valueNames)
            {
                var index = key.LastIndexOf('_');
                var keyName = index == -1 ? key : key.Remove(index, key.Length - index);

                switch (registryKey.GetValue(key))
                {
                    case int _:
                    case long _:
                    {
                        if (UnityEngine.PlayerPrefs.GetInt(keyName, -1) == -1 && UnityEngine.PlayerPrefs.GetInt(keyName, 0) == 0)
                        {
                            var value = UnityEngine.PlayerPrefs.GetFloat(keyName).ToString();
                            
                            playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Float, keyName, value));
                        }
                        else if (UnityEngine.PlayerPrefs.GetFloat(keyName, -1) == -1 && UnityEngine.PlayerPrefs.GetFloat(keyName, 0) == 0)
                        {
                            var value = UnityEngine.PlayerPrefs.GetInt(keyName).ToString();
                            
                            playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Int, keyName, value));
                        }

                        break;
                    }
                    case byte[] _:
                    {
                        var value = UnityEngine.PlayerPrefs.GetString(keyName);
                        
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.String, keyName, value));

                        break;
                    }
                }
            }

            return playerPrefsEntries;
#else
            throw new NotSupportedException("This accessor is not supported on the current platform");
#endif
        }
    }
}