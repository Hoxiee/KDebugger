using System;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector3Cmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;
        [SerializeField] private KParameterBase _parameterZ;
        
        private bool _isVectorInt;
        private Vector3 _prevValue;

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector3) || type == typeof(Vector3Int);
        }

        protected override void OnBind(Type type)
        {
            _isVectorInt = Property.GetValue() is Vector2Int;

            var value = _isVectorInt ? (Vector3Int) Property.GetValue() : (Vector3) Property.GetValue();
            var parameterType = _isVectorInt ? typeof(int) : typeof(float);

            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");
            Context.AddParameter(ref _parameterZ, value.z, parameterType, "Z");

            _parameterX.ValueChanged += UpdateValue;
            _parameterY.ValueChanged += UpdateValue;
            _parameterZ.ValueChanged += UpdateValue;

            _prevValue = value;
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = (Vector3)newValue;
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterX.SetValue(value.x);
            _parameterY.SetValue(value.y);
            _parameterZ.SetValue(value.z);
        }

        private void UpdateValue(object newValue)
        {
            var value = GetVectorValueFromParameters();
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            SetValue(value);
            
            _prevValue = value;
        }

        private Vector3 GetVectorValueFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            var z = Convert.ToSingle(_parameterZ.GetValue());
            
            return new Vector3(x, y, z);
        }
    }
}