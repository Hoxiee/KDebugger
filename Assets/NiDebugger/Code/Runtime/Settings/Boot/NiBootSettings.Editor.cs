using System;
using UnityEngine;

namespace NiDebugger
{
#if UNITY_EDITOR
    internal sealed partial class NiBootSettings
    {
        [SerializeField, HideInInspector] private string _projectID;
        
        /// <remarks>Property only for Editor!</remarks>
        internal static string ProjectID
        {
            get => Instance._projectID;
            set
            {
                if (!string.IsNullOrEmpty(Instance._projectID))
                {
                    if (!string.Equals(Instance._projectID, value, StringComparison.OrdinalIgnoreCase))
                    {
                        Instance._projectID = value;
                    }
                    
                    return;
                }
                
                Instance._projectID = value;
            }
        }
    }
#endif
}