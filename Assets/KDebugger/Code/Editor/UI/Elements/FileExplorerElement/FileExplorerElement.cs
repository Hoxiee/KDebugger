using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;

namespace KDebugger.Editor.UI.Elements.FileExplorerElement
{
    public class FileExplorerElement : VisualElement
    {
        private string _labelValue;
        
        public string Label
        {
            get => _labelValue;
            set => _label.text = _labelValue = value;
        }
        
        private string Extension { get; set; }

        private readonly Label _label;
        private readonly Button _browseButton;
        
        public string value { get; private set; }

        public FileExplorerElement() : this(null)
        {
        }
        
        public FileExplorerElement(string label, string browseButtonText = null, string extension = null)
        {
            style.flexDirection = new StyleEnum<FlexDirection>(FlexDirection.Row);

            Extension = extension;
            
            _label = new Label
            {
                text = string.IsNullOrWhiteSpace(label) ? "Label" : label,
                style =
                {
                    minWidth = 120,
                    marginRight = 2,
                    paddingTop = 2,
                    paddingRight = 2,
                    paddingLeft = 1,
                }
            };
            
            _browseButton = new Button
            {
                text = string.IsNullOrWhiteSpace(browseButtonText) ? "Browse" : browseButtonText,
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    marginRight = 0,
                    marginLeft = 0
                }
            };
            
            _browseButton.clicked += OnBrowseButtonClick;
            
            Add(_label);
            Add(_browseButton);
        }
        
        private void OnBrowseButtonClick()
        {
            var filePath = EditorUtility.OpenFilePanel("Select File", "", Extension);

            value = filePath;

            SetButtonText(string.IsNullOrEmpty(filePath) 
                ? "Browse" 
                : filePath.Split('/', '\\').LastOrDefault());

            _browseButton.tooltip = string.IsNullOrEmpty(filePath) ? string.Empty : filePath;
        }
        
        public void SetButtonText(string text)
        {
            _browseButton.text = text;
        }
    }
}