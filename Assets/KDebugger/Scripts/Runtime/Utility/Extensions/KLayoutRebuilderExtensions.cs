using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Kato.KDebugger.Runtime.Utility.Extensions
{
    public static class KLayoutRebuilderExtensions
    {
        public static void RebuildLayout(this MonoBehaviour obj, int layoutNesting = 1)
        {
            obj.StartCoroutine(RebuildLayout(obj.transform as RectTransform, layoutNesting));
        }

        public static void Refresh(this ContentSizeFitter sizeFitter)
        {
            var horizontalFit = sizeFitter.horizontalFit;
            var verticalFit = sizeFitter.verticalFit;
                
            sizeFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            sizeFitter.verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            
            sizeFitter.horizontalFit = horizontalFit;
            sizeFitter.verticalFit = verticalFit;
        }

        private static IEnumerator RebuildLayout(RectTransform rectTransform, int iterations)
        {
            for (var i = 0; i < iterations; i++)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            }

            yield return new WaitForEndOfFrame();

            for (var i = 0; i < iterations; i++)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            }
        }
    }
}