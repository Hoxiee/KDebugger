using System;
using JetBrains.Annotations;
using NiGames.Essentials;
using UnityEngine;

namespace NiDebugger
{
    [PublicAPI]
    [CreateAssetMenu(
        menuName = Constants.Menu.ROOT + "Settings Profile", 
        fileName = "New Settings", 
        order = Constants.Menu.Order.SETTINGS)]
    internal sealed partial class NiSettings : ScriptableObject
    {
        private static NiSettings _current;
        public static NiSettings Current => _current ??= NiBootSettings.Instance.GetCurrentSettingsProfile();
        
        [SerializeField] private ProjectSettings _project = new();
        [SerializeField] private FeatureSettings _features = new();
        [SerializeField] private ShortcutSettings _shortcuts = new();
        [SerializeField] private UISettings _ui = new();
        
        [SerializeReference, Reference] private ISettingsProvider[] _providers = Array.Empty<ISettingsProvider>();
        
        public ProjectSettings Project => _project;
        public FeatureSettings Features => _features;
        public ShortcutSettings Shortcuts => _shortcuts;
        public UISettings UI => _ui;
    }
}