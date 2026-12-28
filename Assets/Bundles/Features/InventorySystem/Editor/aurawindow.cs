using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class aurawindow : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [MenuItem("Window/UI Toolkit/aurawindow")]
    public static void ShowExample()
    {
        aurawindow wnd = GetWindow<aurawindow>();
        wnd.titleContent = new GUIContent("aurawindow");
    }

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        // VisualElements objects can contain other VisualElement following a tree hierarchy.

        // Instantiate UXML
        VisualElement labelFromUXML = m_VisualTreeAsset.Instantiate();

        for(int i = 0; i < labelFromUXML.childCount; i++)
        {
            Debug.Log("Item " + i + " " + labelFromUXML.hierarchy[i].name);
        }
        root.Add(labelFromUXML);
        VisualElement label = new Label("Hello World! From C#");
        root.Add(label);
    }
}
