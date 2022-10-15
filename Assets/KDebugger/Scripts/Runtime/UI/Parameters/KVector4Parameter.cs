using System.Globalization;
using KDebugger.UI.Components;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KVector4Parameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;
        [SerializeField] private KValueDragField _valueDragFieldW;

        public override void Setup(object defaultValue)
        {
            switch (defaultValue)
            {
                case Vector4 value:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldW.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    
                    _valueDragFieldX.Setup(value.x.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    _valueDragFieldY.Setup(value.y.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    _valueDragFieldZ.Setup(value.z.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    _valueDragFieldW.Setup(value.z.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    break;
                default:
                    _valueDragFieldX.Setup("0.0");
                    _valueDragFieldY.Setup("0.0");
                    _valueDragFieldZ.Setup("0.0");
                    _valueDragFieldW.Setup("0.0");
                    break;
            }
        }

        public override object GetValue()
        {
            return new Vector4(
                float.Parse(_valueDragFieldX.Value, NumberStyles.Any),
                float.Parse(_valueDragFieldY.Value, NumberStyles.Any),
                float.Parse(_valueDragFieldZ.Value, NumberStyles.Any),
                float.Parse(_valueDragFieldW.Value, NumberStyles.Any));
        }
    }
}