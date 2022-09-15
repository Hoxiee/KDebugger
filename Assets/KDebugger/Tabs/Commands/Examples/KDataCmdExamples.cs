using Kato.KDebugger.Runtime;
using UnityEngine;

namespace Kato.KDebugger.Tabs.Commands.Examples
{
    public sealed class KDataCmdExamples : KExample
    {
        private const string DataCategory = "Example Data";
        private const int DataSortOrder = 999;

        private bool _bool = true;
        private byte _byte;
        private int _int = 32;
        private ulong _ulong;
        private float _float;
        private string _string;
        private Vector2 _vector2;
        private Vector3 _vector3;
        private Vector4 _vector4;
        private Color _color = Color.cyan;
        private FullScreenMode _enumFullScreen;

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
            var cmdDataBool = 
                KCmdEntry.FromProperty("Bool", () => KBool, v => KBool = v, DataCategory, DataSortOrder);
            var cmdDataByte = 
                KCmdEntry.FromProperty("Byte", this, nameof(KByte), DataCategory, DataSortOrder);
            var cmdDataInt = 
                KCmdEntry.FromProperty("Int", this, nameof(KInt), DataCategory, DataSortOrder);
            var cmdDataFloat = 
                KCmdEntry.FromProperty("Float", () => KFloat, v => KFloat = v, DataCategory, DataSortOrder);
            var cmdDataString = 
                KCmdEntry.FromProperty("String", () => KString, v => KString = v, DataCategory, DataSortOrder);
            var cmdDataVector2 = 
                KCmdEntry.FromProperty("Vector 2", () => KVector2, v => KVector2 = v, DataCategory, DataSortOrder);
            var cmdDataVector3 = 
                KCmdEntry.FromProperty("Vector 3", () => KVector3, v => KVector3 = v, DataCategory, DataSortOrder);
            var cmdDataVector4 = 
                KCmdEntry.FromProperty("Vector 4", () => KVector4, v => KVector4 = v, DataCategory, DataSortOrder);
            var cmdColor = 
                KCmdEntry.FromProperty("Color", () => KColor, v => KColor = v, DataCategory, DataSortOrder);
            var enumFullScreen = 
                KCmdEntry.FromProperty("Enum", () => KEnumFullScreen, v => KEnumFullScreen = v, DataCategory, DataSortOrder);
            
            KDebug.Instance.Commands().AddCmdEntry(cmdDataBool);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataByte);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataInt);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataFloat);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataString);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataVector2);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataVector3);
            KDebug.Instance.Commands().AddCmdEntry(cmdDataVector4);
            KDebug.Instance.Commands().AddCmdEntry(cmdColor);
            KDebug.Instance.Commands().AddCmdEntry(enumFullScreen);
        }
        
        private static void OnValueUpdated(string title, object value)
        {
            Debug.Log($"[KDebugger][Commands][Example] \"{title}\" value changed: {value}");
        }
    }
}