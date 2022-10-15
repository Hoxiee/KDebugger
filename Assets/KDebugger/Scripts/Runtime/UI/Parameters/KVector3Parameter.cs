using System;
using System.Globalization;
using KDebugger.UI.Components;
using KDebugger.UI.Parameters.Base;
using KDebugger.Utility;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KVector3Parameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;

        private Type _vectorType;
        
        public override void Setup(object defaultValue)
        {
            _vectorType = defaultValue.GetType();
            
            switch (defaultValue)
            {
                case Vector3 floatValue:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    
                    _valueDragFieldX.Setup(floatValue.x.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    _valueDragFieldY.Setup(floatValue.y.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    _valueDragFieldZ.Setup(floatValue.z.ToString(CultureInfo.CreateSpecificCulture("es-ES")));
                    break;
                case Vector3Int intValue:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.IntegerNumber;
                    
                    _valueDragFieldX.Setup(intValue.x.ToString());
                    _valueDragFieldY.Setup(intValue.y.ToString());
                    _valueDragFieldZ.Setup(intValue.z.ToString());
                    break;
                default:
                    _valueDragFieldX.Setup("0.0");
                    _valueDragFieldY.Setup("0.0");
                    _valueDragFieldZ.Setup("0.0");
                    break;
            }
        }

        public override object GetValue()
        {
            if (KNumberTypesUtility.IsInteger(_vectorType))
            {
                return new Vector3Int(
                    int.Parse(_valueDragFieldX.Value), 
                    int.Parse(_valueDragFieldX.Value),
                    int.Parse(_valueDragFieldX.Value));
            }
            
            if (KNumberTypesUtility.IsDecimal(_vectorType))
            {
                return new Vector3(
                    float.Parse(_valueDragFieldX.Value, NumberStyles.Any),
                    float.Parse(_valueDragFieldY.Value, NumberStyles.Any),
                    float.Parse(_valueDragFieldZ.Value, NumberStyles.Any));
            }

            return Vector3.zero;
        }
    }
}