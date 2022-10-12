using System;
using System.Collections.Generic;

#if UNITY_STANDALONE_OSX
using System.Globalization;
using System.IO;
using KDebugger.Tabs.PlayerPrefs.Accessor.Utility;
using UnityEngine;
#endif

namespace KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecificAccessors
{
    public sealed class MacOsPlayerPrefsAccessor : PlayerPrefsAccessorBase
    {
        public override List<PlayerPrefsEntry> Retrieve()
        {
#if UNITY_STANDALONE_OSX
            var path = Path.Combine(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "Library/Preferences"), 
                $"unity.{Application.companyName}.{Application.productName}.plist");

            var parsed = Plist.readPlist(path) as Dictionary<string, object>;

            if (parsed == null) return null;

            var playerPrefsEntries = new List<PlayerPrefsEntry>(parsed.Count);

            foreach (var pair in parsed)
            {
                switch (pair.Value)
                {
                    case double value:
                    {
                        playerPrefsEntries.Add(
                            new PlayerPrefsEntry(PlayerPrefsType.Float, pair.Key, 
                                ((float) value).ToString(CultureInfo.CreateSpecificCulture("es-ES"))));
                        
                        break;
                    }
                    default:
                    {
                        playerPrefsEntries.Add(
                            new PlayerPrefsEntry(PlayerPrefsType.Float, pair.Key, pair.Value.ToString()));
                        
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