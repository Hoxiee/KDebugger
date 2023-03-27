using System;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using KDebugger.UI.Components.UI;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KQuaternionCmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;
        [SerializeField] private KParameterBase _parameterZ;
        [SerializeField] private KParameterBase _parameterW;

        [Header("Components")]
        [SerializeField] private KSwitch _eulerSwitch;

        private Quaternion _prevValue;

        private bool IsEuler => _eulerSwitch.IsOn;

        public override bool CanBind(Type type)
        {
            return type == typeof(Quaternion);
        }

        protected override void OnBind(Type type)
        {
            var value = (Quaternion) Property.GetValue();
            var parameterType = typeof(double);
            
            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value.z, parameterType, "Z");
            Context.AddParameter(ref _parameterW, value.w, parameterType, "W");
            
            _eulerSwitch.SetValue(true, true, true);
            UpdateVisualizationType();
            
            _parameterX.ValueChanged += UpdateValue;
            _parameterY.ValueChanged += UpdateValue;
            _parameterZ.ValueChanged += UpdateValue;
            _parameterW.ValueChanged += UpdateValue;

            _eulerSwitch.OnValueChanged += _ => UpdateVisualizationType(true);
            
            _prevValue = value;
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = (Quaternion)newValue;
            
            if (value.ToString() == _prevValue.ToString()) return;

            SetValueForParameters(value);
        }

        private void UpdateValue(object newValue)
        {
            var value = GetValueFromParameters();
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            SetValue(value);
            
            _prevValue = value;
        }

        private Quaternion GetValueFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            var z = Convert.ToSingle(_parameterZ.GetValue());

            if (IsEuler)
            {
                return Quaternion.Euler(x, y, z);
            }
            
            var w = Convert.ToSingle(_parameterW.GetValue());
            
            return new Quaternion(x, y, z, w);
        }
        
        private Quaternion GetQuaternionFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            var z = Convert.ToSingle(_parameterZ.GetValue());
            var w = Convert.ToSingle(_parameterW.GetValue());
            
            return new Quaternion(x, y, z, w);
        }
        
        private Vector3 GetEulerFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            var z = Convert.ToSingle(_parameterZ.GetValue());

            return new Vector3(x, y, z);
        }
        
        private void SetValueForParameters(Quaternion value, bool silent = false)
        {
            if (IsEuler)
            {
                _parameterX.SetValue(value.eulerAngles.x, silent);
                _parameterY.SetValue(value.eulerAngles.y, silent);
                _parameterZ.SetValue(value.eulerAngles.z, silent);
            }
            else
            {
                _parameterX.SetValue(value.x, silent);
                _parameterY.SetValue(value.y, silent);
                _parameterZ.SetValue(value.z, silent);
                _parameterW.SetValue(value.w, silent);
            }
        }
        
        private void SetValueForParameters(Vector3 value, bool silent = false)
        {
            SetValueForParameters(Quaternion.Euler(value.x, value.y, value.z), silent);
        }
        
        private void UpdateVisualizationType(bool silent = false)
        {
            if (IsEuler)
            {
                _parameterW.gameObject.SetActive(false);
                
                SetValueForParameters(GetQuaternionFromParameters(), silent);
            }
            else
            {
                _parameterW.gameObject.SetActive(true);
                
                SetValueForParameters(GetEulerFromParameters(), silent);
            }
        }
    }
}