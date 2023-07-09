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
        [SerializeField] private TMP_FontStyleBinder.FontStyleOverrides _fontStyles;
        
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
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 0, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.B) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 1, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.I) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 2, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.U) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 6, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.S) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 3, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.ab) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 4, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.AB) != 0);
            fontStyles = KBitmaskUtility.ToggleBit(fontStyles, 5, (_fontStyles & TMP_FontStyleBinder.FontStyleOverrides.SC) != 0);
            
            component.fontStyle = (FontStyles) fontStyles;
            component.font = _font;
            component.color = _color;
        }
        
        protected override void OnUnbind(TextMeshProUGUI component)
        {
        }
    }
}