// using System.Linq;
// using KDebugger.Systems.ParameterSystem.Parameters;
// using UnityEngine;
// using UnityEngine.UI;
//
// #if UNITY_STANDALONE
//
// #else
//
// #endif
//
// namespace KDebugger.DebugPanel.ControlBar.Settings.Groups
// {
//     public sealed class KExSettingsUnity : KMonoBehaviour
//     {
//         [Header("Settings")]
//         [SerializeField] private bool _useCustomResolutionSelector;
//         
//         [Header("Toolbar")]
//         [SerializeField] private Button _saveButton;
//         
//         [Header("[[[ General ]]]")]
//         [SerializeField] private KNumberParameter _targetFrameRate;
//         [SerializeField] private KNumberParameter _timeScale;
//         
//         [Header("[[[ Screen ]]]")]
//         [SerializeField] private KDropdownParameter _resolution;
//         [SerializeField] private KVector2Parameter _customResolution;
//         [SerializeField] private KEnumParameter _fullscreenMode;
//         
//         [Header("[[[ Physics 2D ]]]")]
//         [SerializeField] private KVector2Parameter _gravity2d;
//         
//         [Header("[[[ Physics 3D ]]]")]
//         [SerializeField] private KVector3Parameter _gravity3d;
//
//         #region Unity
//         
//         private void Start()
//         {
//             Setup();
//         }
//
//         private void OnEnable()
//         {
//             _saveButton.onClick.AddListener(Save);
//         }
//
//         private void OnDisable()
//         {
//             _saveButton.onClick.RemoveListener(Save);
//         }
//         
//         #endregion
//
//         private void Setup()
//         {
//             Setup_General();
//             Setup_Screen();
//             Setup_Physics2D();
//             Setup_Physics3D();
//         }
//
//         private void Save()
//         {
//             Save_General();
//             Save_Screen();
//             Save_Physics2D();
//             Save_Physics3D();
//         }
//
//         #region General
//         
//         private void Setup_General()
//         {
//             _targetFrameRate.Setup(Application.targetFrameRate, typeof(sbyte));
//             
//             _timeScale.Setup(Time.timeScale, typeof(float));
//         }
//
//         private void Save_General()
//         {
//             Application.targetFrameRate = (int) _targetFrameRate.GetValue() <= -1 ? -1 : (int) _targetFrameRate.GetValue();
//             Time.timeScale = (float) _timeScale.GetValue() <= 0 ? 0 : (float) _timeScale.GetValue();
//         }
//         
//         #endregion
//
//         #region Screen
//
//         private void Setup_Screen()
//         {
// #if UNITY_STANDALONE
//             _customResolution.transform.parent.gameObject.SetActive(_useCustomResolutionSelector);
//             _resolution.transform.parent.gameObject.SetActive(!_useCustomResolutionSelector);
//             
//             if (_useCustomResolutionSelector)
//             {
//                 _customResolution.Setup(
//                     new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height), 
//                     typeof(Vector2Int));
//             }
//             else
//             {
//                 _resolution.SetOptions(Screen.resolutions.Reverse()
//                     .Select(t => $"{t.width}x{t.height}@{t.refreshRate}")
//                     .ToList());
//                 _resolution.Setup($"{Screen.currentResolution.width}x{Screen.currentResolution.height}");
//             }
//             
//             _fullscreenMode.SetEnum<FullScreenMode>();
//             _fullscreenMode.Setup(Screen.fullScreenMode, typeof(FullScreenMode));
// #else
//             Destroy(_resolution.transform.parent.gameObject);
//             Destroy(_customResolution.transform.parent.gameObject);
//             Destroy(_fullscreenMode.transform.parent.gameObject);
// #endif
//         }
//
//         private void Save_Screen()
//         {
// #if UNITY_STANDALONE
//             Resolution resolution;
//             if (_useCustomResolutionSelector)
//             {
//                 var value = (Vector2Int) _customResolution.GetValue();
//                 resolution = new Resolution
//                 {
//                     width = value.x,
//                     height = value.y,
//                     refreshRate =  60,
//                 };
//             }
//             else
//             {
//                 var value = _resolution.GetValue().ToString().Split('x', '@');
//                 resolution = new Resolution
//                 {
//                     width = value.Length > 0 ? int.Parse(value[0]) : 1920,
//                     height = value.Length > 1 ? int.Parse(value[1]) : 1080,
//                     refreshRate = value.Length > 2 ? int.Parse(value[2]) : 60,
//                 };
//             }
//             
//             Screen.SetResolution(resolution.width, resolution.height, (FullScreenMode) _fullscreenMode.GetValue());
// #endif
//         }
//
//         #endregion
//
//         #region Physics2D
//
//         private void Setup_Physics2D()
//         {
//             _gravity2d.Setup(Physics2D.gravity, typeof(Vector2));
//         }
//
//         private void Save_Physics2D()
//         {
//             Physics2D.gravity = (Vector2) _gravity2d.GetValue();
//         }
//
//         #endregion
//
//         #region Physics3D
//
//         private void Setup_Physics3D()
//         {
//             _gravity3d.Setup(Physics.gravity, typeof(Vector3));
//         }
//
//         private void Save_Physics3D()
//         {
//             Physics.gravity = (Vector3) _gravity3d.GetValue();
//         }
//
//         #endregion
//     }
// }