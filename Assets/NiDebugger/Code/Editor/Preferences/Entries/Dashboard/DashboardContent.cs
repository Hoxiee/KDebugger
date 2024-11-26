using System;
using NiGames.EditorPreferencesWindow;
using NiGames.Essentials.Editor;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using HelpBox = NiGames.Essentials.Editor.UI.HelpBox;

namespace NiDebugger.Editor.Preferences.Entries
{
    [Serializable]
    internal sealed class DashboardContent : IEditorPreferencesContent
    {
        private const string USS_PATH = "DashboardContent.uss";
        private const string UXML_PATH = "DashboardContent.uxml";
        
        private SerializedObject _serializedObject;
        
        public VisualElement CreateGUI()
        {
            _serializedObject ??= new SerializedObject(NiBootSettings.Instance);
            
            var element = new VisualElement();
            element.AddStyleSheet(USS_PATH);
            element.AddUxml(UXML_PATH);
            
            element.Bind(_serializedObject);
            
            // var element = new VisualElement();
            // element.AddStyleSheet(USS_PATH);
            //
            // var scrollView = new ScrollView();
            // scrollView.AddToClassList("dbg-epw-dashboard__scroll-view");
            //
            // var bottomBar = new VisualElement();
            //
            // var helpBox = new HelpBox(
            //     "All code sections that use Debugger must be wrapped in the \n`<b>#if NI_DEBUGGER</b>` compilation directive.", 
            //     HelpBoxMessageType.Info, TextAnchor.UpperCenter)
            // {
            //     style =
            //     {
            //         marginLeft = 0,
            //         marginRight = 0,
            //         marginBottom = 4
            //     }
            // };
            // bottomBar.Add(helpBox);
            //
            // var disabledButton = new Button { text = "Disable Debugger" };
            // disabledButton.AddToClassList("dbg-epw__button");
            // disabledButton.AddToClassList("dbg-epw-dashboard__disable-button");
            // bottomBar.Add(disabledButton);
            //
            // scrollView.contentContainer.AddUxml(UXML_PATH);
            //
            // element.Add(scrollView);
            // element.Add(bottomBar);
            //
            // element.Bind(_serializedObject);
            
            return element;
        }
    }
}