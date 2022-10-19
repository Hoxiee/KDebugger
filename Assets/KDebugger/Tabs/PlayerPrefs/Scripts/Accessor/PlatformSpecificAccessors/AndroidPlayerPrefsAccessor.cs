using System.Collections.Generic;

#if UNITY_ANDROID
using System.IO;
using System.Globalization;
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
                Debug.Log(node.Name);
                Debug.LogError(key);

                switch (node.Name)
                {
                    case "string":
                        var stringValue = UnityEngine.PlayerPrefs.GetString(key);
                        
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.String, key, stringValue));
                        break;
                    case "float":
                        var floatValue = UnityEngine.PlayerPrefs.GetFloat(key).ToString(new CultureInfo("fr-FR"));
                        
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Float, key, floatValue));
                        break;
                    case "int":
                        var intValue = UnityEngine.PlayerPrefs.GetInt(key).ToString();
                        
                        playerPrefsEntries.Add(new PlayerPrefsEntry(PlayerPrefsType.Int, key, intValue));
                        break;
                }
            }

            return playerPrefsEntries;
#else
            throw new NotSupportedException("This accessor is not supported on the current platform");
#endif
        }
    }
}