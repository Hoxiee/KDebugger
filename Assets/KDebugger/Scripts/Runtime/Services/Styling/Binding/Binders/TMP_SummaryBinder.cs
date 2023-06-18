using System;
using KDebugger.Plugins.TriInspector;
using KDebugger.Utilities;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.Styling.Binding
{
    [DeclareHorizontalGroup("Hor", Sizes = new float[] { 120 })]
    [Serializable]
    public sealed class TMP_SummaryBinder : BinderBaseWith<TextMeshProUGUI>
    {
        [HideLabel]
        [EnumToggleButtons]
        [SerializeField] private FontStyleOverrides _fontStyles;
        
        [GroupNext("Hor")]
        [HideLabel]
        [AssetsOnly]
        [SerializeField] private TMP_FontAsset _font;
        
        [HideLabel]
        [SerializeField] private Color _color = Color.white;
        
        protected override void OnInit()
        {
        }
        
        protected override void OnDispose()
        {
        }
        
        protected override void OnBind(TextMeshProUGUI component)
        {
            if (!component) return;
            
            var fontStyles = (uint) component.fontStyle;
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 0, (_fontStyles & FontStyleOverrides.B) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 1, (_fontStyles & FontStyleOverrides.I) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 2, (_fontStyles & FontStyleOverrides.U) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 6, (_fontStyles & FontStyleOverrides.S) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 3, (_fontStyles & FontStyleOverrides.ab) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 4, (_fontStyles & FontStyleOverrides.AB) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 5, (_fontStyles & FontStyleOverrides.SC) != 0);
            
            component.fontStyle = (FontStyles) fontStyles;
            component.font = _font;
            component.color = _color;
        }
        
        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
        
        [Flags]
        private enum FontStyleOverrides
        {
            B = 1 << 0,
            I = 1 << 1,
            U = 1 << 2,
            S = 1 << 6,
            ab = 1 << 3,
            AB = 1 << 4,
            SC = 1 << 5,
        }
    }
}