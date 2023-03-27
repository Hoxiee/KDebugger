using System;
using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd.Base;
using KDebugger.Systems.ParameterSystem.Parameters.Base;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.View.Commands.Cmd
{
    public sealed class KVector2Cmd : KDataBoundCmd
    {
        [Header("Parameters")]
        [SerializeField] private KParameterBase _parameterX;
        [SerializeField] private KParameterBase _parameterY;

        private bool _isVectorInt;
        private Vector2 _prevValue;

        public override bool CanBind(Type type)
        {
            return type == typeof(Vector2) || type == typeof(Vector2Int);
        }

        protected override void OnBind(Type type)
        {
            _isVectorInt = Property.GetValue() is Vector2Int;

            var value = _isVectorInt ? (Vector2Int) Property.GetValue() : (Vector2) Property.GetValue();
            var parameterType = _isVectorInt ? typeof(int) : typeof(float);

            Context.AddParameter(ref _parameterX, value.x, parameterType, "X");
            Context.AddParameter(ref _parameterY, value.y, parameterType, "Y");

            _parameterX.ValueChanged += UpdateValue;
            _parameterY.ValueChanged += UpdateValue;

            _prevValue = value;
        }

        protected override void OnValueChanged(object newValue)
        {
            var value = (Vector2)newValue;
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            _parameterX.SetValue(value.x);
            _parameterY.SetValue(value.y);
        }

        private void UpdateValue(object newValue)
        {
            var value = GetVectorValueFromParameters();
            
            if (value.ToString() == _prevValue.ToString()) return;
            
            SetValue(value);
            
            _prevValue = value;
        }

        private Vector2 GetVectorValueFromParameters()
        {
            var x = Convert.ToSingle(_parameterX.GetValue());
            var y = Convert.ToSingle(_parameterY.GetValue());
            
            return new Vector2(x, y);
        }
    }
}