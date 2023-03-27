using System;
using KDebugger.Plugins.UnityTweens2;
using KDebugger.Utility.Extensions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace KDebugger.Utility
{
    public static class KRectTransformUtility
    {
        public static GameObject CreateBlocker(Canvas rootCanvas, RectTransform content, 
            Action onClickBlocker = null, Color color = default, float colorTransitionTime = 0.15f)
        {
            var blocker = new GameObject("Blocker");
            
            var blockerRectTransform = blocker.AddComponent<RectTransform>();
            blockerRectTransform.SetParent(rootCanvas.transform, false);
            blockerRectTransform.SetAnchor(AnchorPresets.StretchAll);
            blockerRectTransform.sizeDelta = Vector2.zero;
            
            var blockerCanvas = blocker.AddComponent<Canvas>();
            var contentCanvas = content.GetComponent<Canvas>();
            blockerCanvas.overrideSorting = true;
            blockerCanvas.sortingLayerID = contentCanvas.sortingLayerID;
            blockerCanvas.sortingOrder = contentCanvas.sortingOrder - 1;
            
            var parentCanvas = content.parent.GetComponentInParent<Canvas>();
            if (parentCanvas)
            {
                var components = parentCanvas.GetComponents<BaseRaycaster>();
                for (var i = 0; i < components.Length; i++)
                {
                    blocker.GetOrAddComponent(components[i].GetType());
                }
            }
            else
            {
                blocker.GetOrAddComponent<GraphicRaycaster>();
            }
            
            var blockerImage = blocker.AddComponent<Image>();
            blockerImage.color = Color.clear;
            if (color != Color.clear)
            {
                if (colorTransitionTime > 0)
                {
                    blockerImage.TweenGraphicColor(color, colorTransitionTime);
                }
                else
                {
                    blockerImage.color = color;
                }
            }
            
            var blockerButton = blocker.AddComponent<Button>();
            blockerButton.onClick.AddListener(() => onClickBlocker?.Invoke());
            
            return blocker;
        }

        public static void DestroyBlocker(GameObject blocker, float colorTransitionTime = 0)
        {
            if (!blocker) return;

            if (colorTransitionTime > 0)
            {
                if (blocker.TryGetComponent<Image>(out var image))
                {
                    image.TweenGraphicColor(Color.clear, colorTransitionTime)
                        .SetOnComplete(() => Object.Destroy(blocker))
                        .SetUseUnscaledTime(true);
                }
            }
            else
            {
                Object.Destroy(blocker);
            }
        }
    }
}