using System.Collections.Generic;

#if UNITY_ANDROID
using System.IO;
using System.Net;
using System.Xml;
using UnityEngine;
#else
using System;
#endif

namespace KDebugger.Tabs.PlayerPrefs.Accessor.PlatformSpecificAccessors
{
    public sealed class AndroidPlayerPrefsAccessor : PlayerPrefsAccessorBase
    {
        public override List<PlayerPrefsEntry> Retrieve()
        {
#if UNITY_ANDROID
            var playerPrefsEntries = new List<PlayerPrefsEntry>();

            var path = $"/data/data/{Application.identifier}/shared_prefs/{Application.identifier}.v2.playerprefs.xml";

            var xmlDoc = new XmlDocument();
            var xmlText = string.Empty;

            using (var file = File.Open(path, FileMode.Open))
            {
                using (var reader = new StreamReader(file))
                {
                    string line = null;
                    
                    do
                    {
                        line = reader.ReadLine();
                        xmlText += line + "\n";
                    } while (line != null);
                }
            }
            
            xmlDoc.LoadXml(xmlText);
            var baseNode = xmlDoc.DocumentElement;

            if (baseNode == null) return playerPrefsEntries;

            foreach (XmlNode node in baseNode.ChildNodes)
            {
                var key = WebUtility.UrlDecode(node.Attributes?["name"].Value);
                Debug.LogError(key);
                
                if (key != null)
                {
                    if (UnityEngine.PlayerPrefs.GetInt(key, -1) == -1 && UnityEngine.PlayerPrefs.GetInt(key, 0) == 0)
                    {
                        var value = UnityEngine.PlayerPrefs.GetFloat(key).ToString();
                            
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Float, key, value));
                    }
                    else if (UnityEngine.PlayerPrefs.GetFloat(key, -1) == -1 && UnityEngine.PlayerPrefs.GetFloat(key, 0) == 0)
                    {
                        var value = UnityEngine.PlayerPrefs.GetInt(key).ToString();
                            
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Int, key, value));
                    }
                    else
                    {
                        var value = UnityEngine.PlayerPrefs.GetString(key);
                                                
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.String, key, value));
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