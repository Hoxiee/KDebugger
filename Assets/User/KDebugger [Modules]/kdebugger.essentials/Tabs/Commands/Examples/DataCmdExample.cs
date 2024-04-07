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

        #region Cmd Props

#if KDBG__PLAYERPREFS_EDITOR
        private DebugCmdData _cmdPrefsTest;
#endif
        
        private DebugCmdData _cmdBool;
        private DebugCmdData _cmdByte;
        private DebugCmdData _cmdInt;
        private DebugCmdData _cmdUlong;
        private DebugCmdData _cmdShowUlongValue;
        private DebugCmdData _cmdFloat;
        private DebugCmdData _cmdString;
        private DebugCmdData _cmdVector2;
        private DebugCmdData _cmdVector3;
        private DebugCmdData _cmdVector4;
        private DebugCmdData _cmdQuaternion;
        private DebugCmdData _cmdColor;
        private DebugCmdData _cmdEnumFullScreen;
        private DebugCmdData _cmdWithLongTitle;
        
        #endregion
        
        public override void Setup()
        {
#if KDBG__PLAYERPREFS_EDITOR
            if (KDebug.Tabs.PlayerPrefs.Available)
            {
                _cmdPrefsTest = DebugCmdData.FromProperty("PlayerPrefs Test", 
                    () => UnityEngine.PlayerPrefs.GetInt("prefstest") == 0 ? false : true,
                    v => UnityEngine.PlayerPrefs.SetInt("prefstest", v ? 1 : 0), 
                    DATA_GROUP, DATA_SORT_ORDER);
            }
#endif
            
            _cmdBool = 
                DebugCmdData.FromProperty("Bool", () => KBool, v => KBool = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdByte = 
                DebugCmdData.FromProperty("Byte", this, nameof(KByte), DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdInt = 
                DebugCmdData.FromProperty("Int", this, nameof(KInt), DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdUlong =
                DebugCmdData.FromProperty("ULong", this, nameof(_ulong), DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdShowUlongValue =
                DebugCmdData.FromMethod("Show ULong Value", () => LogValueChanged("ULong", _ulong), DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdFloat = 
                DebugCmdData.FromProperty("Float", () => KFloat, v => KFloat = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdString = 
                DebugCmdData.FromProperty("String", () => KString, v => KString = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdVector2 = 
                DebugCmdData.FromProperty("Vector 2", () => KVector2, v => KVector2 = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdVector3 = 
                DebugCmdData.FromProperty("Vector 3", () => KVector3, v => KVector3 = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdVector4 = 
                DebugCmdData.FromProperty("Vector 4", () => KVector4, v => KVector4 = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdQuaternion = 
                DebugCmdData.FromProperty("Quaternion", () => _quaternion, v =>
                {
                    _quaternion = v; LogValueChanged("Quaternion", _quaternion);
                }, DATA_GROUP, DATA_SORT_ORDER);
            
            _cmdColor = 
                DebugCmdData.FromProperty("Color", () => KColor, v => KColor = v, DATA_GROUP, 
                    DATA_SORT_ORDER);
            
            _cmdEnumFullScreen = 
                DebugCmdData.FromProperty("Enum", () => KEnumFullScreen, v => KEnumFullScreen = v, 
                    DATA_GROUP, DATA_SORT_ORDER);
            
            _cmdWithLongTitle =
                DebugCmdData.FromProperty(
                    "Action with a very very very very very very very very very very very very very very very very very very very long title", 
                    () => KVector4, v => KVector4 = v, DATA_GROUP, DATA_SORT_ORDER);

#if KDBG__PLAYERPREFS_EDITOR
            if (KDebug.Tabs.PlayerPrefs.Available)
            {
                KDebug.Tabs.Commands.Cmd.Add(_cmdPrefsTest);
            }
#endif
            
            KDebug.Tabs.Commands.Cmd.Add(_cmdBool);
            KDebug.Tabs.Commands.Cmd.Add(_cmdByte);
            KDebug.Tabs.Commands.Cmd.Add(_cmdInt);
            KDebug.Tabs.Commands.Cmd.Add(_cmdUlong);
            KDebug.Tabs.Commands.Cmd.Add(_cmdShowUlongValue);
            KDebug.Tabs.Commands.Cmd.Add(_cmdFloat);
            KDebug.Tabs.Commands.Cmd.Add(_cmdString);
            KDebug.Tabs.Commands.Cmd.Add(_cmdVector2);
            KDebug.Tabs.Commands.Cmd.Add(_cmdVector3);
            KDebug.Tabs.Commands.Cmd.Add(_cmdVector4);
            KDebug.Tabs.Commands.Cmd.Add(_cmdQuaternion);
            KDebug.Tabs.Commands.Cmd.Add(_cmdColor);
            KDebug.Tabs.Commands.Cmd.Add(_cmdEnumFullScreen);
            KDebug.Tabs.Commands.Cmd.Add(_cmdWithLongTitle);
        }
        
        public override void Dispose()
        {
            KDebug.Tabs.Commands.Groups.Remove(DATA_GROUP);
        }
        
        private static void LogValueChanged(string title, object value)
        {
            KDebug.Log($"\"{title}\" value changed: {value}", "Example", "Commands");
        }
    }
}