using System;
using System.Globalization;
using KDebugger.UI.Components.UI;
using KDebugger.UI.Parameters.Base;
using TMPro;
using UnityEngine;

namespace KDebugger.UI.Parameters
{
    public sealed class KQuaternionParameter : KBaseParameter
    {
        [Header("Components")]
        [SerializeField] private KValueDragField _valueDragFieldX;
        [SerializeField] private KValueDragField _valueDragFieldY;
        [SerializeField] private KValueDragField _valueDragFieldZ;
        [SerializeField] private KValueDragField _valueDragFieldW;

        public override event Action<object> ValueChanged;

        /// <summary>
        /// Setup parameter with default value
        /// <remarks>Value must be a <b>Quaternion</b></remarks>
        /// </summary>
        /// <param name="defaultValue"></param>
        public override void Setup(object defaultValue)
        {
            switch (defaultValue)
            {
                case Quaternion value:
                    _valueDragFieldX.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldY.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldZ.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;
                    _valueDragFieldW.InputField.contentType = TMP_InputField.ContentType.DecimalNumber;

                    _valueDragFieldX.Setup(value.x.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(value.y.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(value.z.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldW.Setup(value.z.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
                default:
                    _valueDragFieldX.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldY.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldZ.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    _valueDragFieldW.Setup(0.00f.ToString("0.00", CultureInfo.CurrentCulture));
                    break;
            }
            
            ValueChanged?.Invoke(GetValue());
        }

        /// <summary>
        /// Quaternion <b>GetValue()</b> implementation
        /// </summary>
        /// <returns>Object with the <b>Quaternion</b> type</returns>
        public override object GetValue()
        {
            return (object) new Quaternion(float.Parse(_valueDragFieldX.Value), float.Parse(_valueDragFieldY.Value),
                float.Parse(_valueDragFieldZ.Value), float.Parse(_valueDragFieldW.Value));
        }

        /// <summary>
        /// Set Quaternion value
        /// </summary>
        /// <param name="value"></param>
        public void SetValue(Quaternion value)
        {
            _valueDragFieldX.Value = value.x.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldY.Value = value.y.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldZ.Value = value.z.ToString("0.00", CultureInfo.CurrentCulture);
            _valueDragFieldW.Value = value.w.ToString("0.00", CultureInfo.CurrentCulture);
            
            ValueChanged?.Invoke(GetValue());
        } 
    }
}