#if UNITY_2019_3_OR_NEWER
using System;
using System.Diagnostics;
using UnityEngine;

namespace KDebugger.Core
{
    /// <summary>
    /// Attribute to specify the type of the field serialized by the SerializeReference attribute in the inspector.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    internal sealed class RefAttribute : PropertyAttribute 
    {
	    
    }
}
#endif