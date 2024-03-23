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

        public void SetLabelText(string text)
        {
            SetEnableLabel(!string.IsNullOrEmpty(text));
            
            if (_label) _label.SetText(text);
        }
        
        public void SetEnableContent(bool enable = true)
        {
            if (_content)
            {
                _content.gameObject.SetActive(enable);
            }
            
            if (_fallbackContent)
            {
                _fallbackContent.gameObject.SetActive(!enable);
            }
        }

        public void SetEnableFallbackContent(bool enable = true, string message = null)
        {
            if (_content)
            {
                _content.gameObject.SetActive(!enable);
            }

            if (_fallbackContent)
            {
                _fallbackContent.gameObject.SetActive(enable);
            }

            if (_fallbackMessage)
            {
                _fallbackMessage.SetText(message ?? string.Empty);
            }
        }
        
        public void SetEnableResponsiveRect(bool enable = true)
        {
            if (_responsiveRectTransform)
            {
                _responsiveRectTransform.enabled = enable;
            }
        }

        public void SetEnableLabel(bool enable = true)
        {
            if (!_label) return;
            
            _label.gameObject.SetActive(enable);

            SetEnableResponsiveRect(enable);
            
            if (!enable)
            {
                if (_content)
                {
                    _content.SetAnchor(AnchorPresets.StretchAll);
                    _content.anchoredPosition = Vector2.zero;
                    _content.sizeDelta = Vector2.zero;
                }

                if (_fallbackContent)
                {
                    _fallbackContent.SetAnchor(AnchorPresets.StretchAll);
                    _fallbackContent.anchoredPosition = Vector2.zero;
                    _fallbackContent.sizeDelta = Vector2.zero;
                }
            }
        }
    }
}