using System.Runtime.CompilerServices;
using KDebugger.Core;
using UnityEngine;

// ReSharper disable once CheckNamespace
namespace KDebugger.Tabs.Examples
{
    internal sealed class DataCmdExample : KExample
    {
        private const string DATA_GROUP = "Example - Data";
        private const int DATA_SORT_ORDER = 999;
        
        #region Props
        
        private bool _bool = true;
        private byte _byte;
        private int _int = 32;
        private ulong _ulong;
        private float _float;
        private string _string;
        private Vector2 _vector2 = new Vector2(12512.56f, -3333);
        private Vector3 _vector3 = Vector3.forward * 1337;
        private Vector4 _vector4 = new Vector4(1.5f, 779f, -26.65f, 0.02f);
        private Quaternion _quaternion = Quaternion.Euler(0, 90f, 0);
        private Color _color = Color.cyan;
        private FullScreenMode _enumFullScreen = FullScreenMode.MaximizedWindow;

        public bool KBool
        {
            get => _bool;
            set
            {
                _bool = value;
                LogValueChanged("Bool", value);
            }
        }

        public byte KByte
        {
            get => _byte;
            set
            {
                _byte = value;
                LogValueChanged("Byte", value);
            }
        }

        private int KInt
        {
            get => _int;
            set
            {
                _int = value;
                LogValueChanged("Int", value);
            }
        }

        private float KFloat
        {
            get => _float;
            set
            {
                _float = value;
                LogValueChanged("Float", value);
            }
        }

        private string KString
        {
            get => _string;
            set
            {
                _string = value;
                LogValueChanged("String", value);
            }
        }

        private Vector2 KVector2
        {
            get => _vector2;
            set
            {
                _vector2 = value;
                LogValueChanged("Vector2", value);
            }
        }

        private Vector3 KVector3
        {
            get => _vector3;
            set
            {
                _vector3 = value;
                LogValueChanged("Vector3", value);
            }
        }

        private Vector4 KVector4
        {
            get => _vector4;
            set
            {
                _vector4 = value;
                LogValueChanged("Vector4", value);
            }
        }

        private Color KColor
        {
            get => _color;
            set
            {
                _color = value;
                LogValueChanged("Color", value);
            }
        }

        private FullScreenMode KEnumFullScreen
        {
            get => _enumFullScreen;
            set
            {
                _enumFullScreen = value;
                LogValueChanged("Enum FullScreen", value);
            }
        }

        #endregion
        
        public override void Setup()
        {
            var cmdBool = 
                DebugCmdData.FromProperty("Bool", () => KBool, v => KBool = v, DATA_GROUP, DATA_SORT_ORDER);
            
            var cmdByte = 
                DebugCmdData.FromProperty("Byte", this, nameof(KByte), DATA_GROUP, DATA_SORT_ORDER);
            
            var cmdInt = 
                DebugCmdData.FromProperty("Int", this, nameof(KInt), DATA_GROUP, DATA_SORT_ORDER);
            
            KDebug.Tabs.Commands.Cmd.Add(cmdBool);
            KDebug.Tabs.Commands.Cmd.Add(cmdByte);
            KDebug.Tabs.Commands.Cmd.Add(cmdInt);
        }

        public override void Dispose()
        {
            
        }
        
        [MethodImpl(256)]
        private static void LogValueChanged(string title, object value)
        {
            KDebug.Log($"\"{title}\" value changed: {value}", "Example", "Commands");
        }
    }
}