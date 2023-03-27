using KDebugger.Packages.Essentials.Tabs.Commands.View.Commands;
using UnityEngine;

namespace KDebugger.Packages.Essentials.Tabs.Commands.Examples
{
    public sealed class KDataCmdExamples : KExample
    {
        private const string DataGroup = "Example - Data";
        private const int DataSortOrder = 999;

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
                OnValueUpdated("Bool", value);
            }
        }

        public byte KByte
        {
            get => _byte;
            set
            {
                _byte = value;
                OnValueUpdated("Byte", value);
            }
        }

        private int KInt
        {
            get => _int;
            set
            {
                _int = value;
                OnValueUpdated("Int", value);
            }
        }

        private float KFloat
        {
            get => _float;
            set
            {
                _float = value;
                OnValueUpdated("Float", value);
            }
        }

        private string KString
        {
            get => _string;
            set
            {
                _string = value;
                OnValueUpdated("String", value);
            }
        }

        private Vector2 KVector2
        {
            get => _vector2;
            set
            {
                _vector2 = value;
                OnValueUpdated("Vector2", value);
            }
        }

        private Vector3 KVector3
        {
            get => _vector3;
            set
            {
                _vector3 = value;
                OnValueUpdated("Vector3", value);
            }
        }

        private Vector4 KVector4
        {
            get => _vector4;
            set
            {
                _vector4 = value;
                OnValueUpdated("Vector4", value);
            }
        }

        private Color KColor
        {
            get => _color;
            set
            {
                _color = value;
                OnValueUpdated("Color", value);
            }
        }

        private FullScreenMode KEnumFullScreen
        {
            get => _enumFullScreen;
            set
            {
                _enumFullScreen = value;
                OnValueUpdated("Enum FullScreen", value);
            }
        }

        public override void Initialize()
        {
            var cmdBool = 
                KCmdEntry.FromProperty("Bool", () => KBool, v => KBool = v, DataGroup, DataSortOrder);
            
            var cmdByte = 
                KCmdEntry.FromProperty("Byte", this, nameof(KByte), DataGroup, DataSortOrder);
            
            var cmdInt = 
                KCmdEntry.FromProperty("Int", this, nameof(KInt), DataGroup, DataSortOrder);
            
            var cmdULong =
                KCmdEntry.FromProperty("ULong", this, nameof(_ulong), DataGroup, DataSortOrder);
            
            var cmdShowUlongValue =
                KCmdEntry.FromMethod("Show ULong Value", () => OnValueUpdated("ULong", _ulong), DataGroup, DataSortOrder);
            
            var cmdFloat = 
                KCmdEntry.FromProperty("Float", () => KFloat, v => KFloat = v, DataGroup, DataSortOrder);
            
            var cmdString = 
                KCmdEntry.FromProperty("String", () => KString, v => KString = v, DataGroup, DataSortOrder);
            
            var cmdVector2 = 
                KCmdEntry.FromProperty("Vector 2", () => KVector2, v => KVector2 = v, DataGroup, DataSortOrder);
            
            var cmdVector3 = 
                KCmdEntry.FromProperty("Vector 3", () => KVector3, v => KVector3 = v, DataGroup, DataSortOrder);
            
            var cmdVector4 = 
                KCmdEntry.FromProperty("Vector 4", () => KVector4, v => KVector4 = v, DataGroup, DataSortOrder);
            
            var cmdQuaternion = 
                KCmdEntry.FromProperty("Quaternion", () => _quaternion, v => { _quaternion = v; OnValueUpdated("Quaternion", _quaternion); }, DataGroup, DataSortOrder);
            
            var cmdColor = 
                KCmdEntry.FromProperty("Color", () => KColor, v => KColor = v, DataGroup, DataSortOrder);
            
            var cmdEnumFullScreen = 
                KCmdEntry.FromProperty("Enum", () => KEnumFullScreen, v => KEnumFullScreen = v, DataGroup, DataSortOrder);
            
            var cmdWithLongTitle =
                KCmdEntry.FromProperty("Action with very very very very very very very very very very very very very long title", () => KVector4, v => KVector4 = v, DataGroup, DataSortOrder);
            
            KDebug.Tabs.GetCommands().AddCmd(cmdBool);
            KDebug.Tabs.GetCommands().AddCmd(cmdByte);
            KDebug.Tabs.GetCommands().AddCmd(cmdInt);
            KDebug.Tabs.GetCommands().AddCmd(cmdULong);
            KDebug.Tabs.GetCommands().AddCmd(cmdShowUlongValue);
            KDebug.Tabs.GetCommands().AddCmd(cmdFloat);
            KDebug.Tabs.GetCommands().AddCmd(cmdString);
            KDebug.Tabs.GetCommands().AddCmd(cmdVector2);
            KDebug.Tabs.GetCommands().AddCmd(cmdVector3);
            KDebug.Tabs.GetCommands().AddCmd(cmdVector4);
            KDebug.Tabs.GetCommands().AddCmd(cmdQuaternion);
            KDebug.Tabs.GetCommands().AddCmd(cmdColor);
            KDebug.Tabs.GetCommands().AddCmd(cmdEnumFullScreen);
            KDebug.Tabs.GetCommands().AddCmd(cmdWithLongTitle);
        }
        
        private static void OnValueUpdated(string title, object value)
        {
            Debug.Log($"[KDebugger][Example][Commands] \"{title}\" value changed: {value}");
        }
    }
}