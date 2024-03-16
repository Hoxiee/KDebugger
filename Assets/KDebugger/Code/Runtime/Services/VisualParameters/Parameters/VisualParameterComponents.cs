using KDebugger.Plugins.ShizoGames.ShizoExtensions;
using KDebugger.Plugins.ShizoGames.UGUIExtended.Responsive;
using KDebugger.Workflow;
using TMPro;
using UnityEngine;

namespace KDebugger.Services.VisualParameters.Parameters
{
    [DisallowMultipleComponent]
    public class VisualParameterComponents : DebugBehaviour
    {
        [SerializeField] private TextMeshProUGUI _label;
        [SerializeField] private RectTransform _content;
        
        [Space]
        [SerializeField] private RectTransform _fallbackContent;
        [SerializeField] private TextMeshProUGUI _fallbackMessage;
        
        [Space]
        [SerializeField] private ResponsiveRectTransform _responsiveRectTransform;

        public TextMeshProUGUI Label => _label;
        public RectTransform Content => _content;

        public RectTransform FallbackContent => _fallbackContent;
        public TextMeshProUGUI FallbackMessage => _fallbackMessage;

        public void SetEnableContent(bool enable = true)
        {
            _content.gameObject.SetActive(enable);
            
            _fallbackContent.gameObject.SetActive(!enable);
        }

        public void SetEnableFallbackContent(bool enable = true, string message = null)
        {
            _fallbackContent.gameObject.SetActive(enable);
            _fallbackMessage.SetText(message ?? string.Empty);
            
            _content.gameObject.SetActive(!enable);
        }
        
        public void SetEnableResponsiveRect(bool enable = true)
        {
            _responsiveRectTransform.enabled = enable;
        }

        public void SetEnableLabel(bool enable = true)
        {
            Label.gameObject.SetActive(enable);
            
            SetEnableResponsiveRect(enable);
            
            if (!enable)
            {
                Content.SetAnchor(AnchorPresets.StretchAll);
                FallbackContent.SetAnchor(AnchorPresets.StretchAll);
            }
        }
    }
}