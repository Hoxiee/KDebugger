using KDebugger.UI.Parameters;
using UnityEngine;
using UnityEngine.UI;

namespace KDebugger.Tabs._Extra.Settings.Scripts.Groups
{
    public sealed class KExSettingsUnity: MonoBehaviour
    {
        [Header("Toolbar")]
        [SerializeField] private Button _saveButton;
        
        [Header("General")]
        [SerializeField] private KNumberParameter _targetFrameRate;
        [SerializeField] private KNumberParameter _timeScale;
        
        [Header("Screen")]
        [SerializeField] private KEnumParameter _resolution;
        [SerializeField] private KEnumParameter _fullscreenMode;
        
        [Header("Physics 2D")]
        [SerializeField] private KVector2Parameter _gravity2d;
        
        [Header("Physics 3D")]
        [SerializeField] private KVector3Parameter _gravity3d;

        private void Start()
        {
            Setup_General();
            Setup_Screen();
            Setup_Physics2D();
            Setup_Physics3D();
        }

        private void OnEnable()
        {
            _saveButton.onClick.AddListener(Save);
        }

        private void OnDisable()
        {
            _saveButton.onClick.RemoveListener(Save);
        }

        private void Setup_General()
        {
            _targetFrameRate.Setup(Application.targetFrameRate);
            _timeScale.Setup(Time.timeScale);
        }

        private void Setup_Screen()
        {
            _resolution.Setup(Screen.currentResolution);
            _fullscreenMode.Setup(Screen.fullScreenMode);
        }

        private void Setup_Physics2D()
        {
            _gravity2d.Setup(Physics2D.gravity);
        }

        private void Setup_Physics3D()
        {
            _gravity3d.Setup(Physics.gravity);
        }

        private void Save()
        {
            Application.targetFrameRate = (int) _targetFrameRate.GetValue() <= -1 ? -1 : (int) _targetFrameRate.GetValue();
            Time.timeScale = (float) _timeScale.GetValue() <= 0 ? 0 : (float) _timeScale.GetValue();

            var resolution = (Resolution) _resolution.GetValue();
            Screen.SetResolution(resolution.width, resolution.height, (FullScreenMode) _fullscreenMode.GetValue());

            Physics2D.gravity = (Vector2) _gravity2d.GetValue();
            
            Physics.gravity = (Vector3) _gravity3d.GetValue();
        }
    }
}