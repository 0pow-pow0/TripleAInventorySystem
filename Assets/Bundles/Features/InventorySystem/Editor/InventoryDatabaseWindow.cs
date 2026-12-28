using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEditorInternal.VersionControl;
using UnityEngine;
using UnityEngine.UIElements;

public class InventoryDatabaseWindow : EditorWindow
{
    [MenuItem("InventoryDatabase/Show Inventory Database")]
    public static void ShowExample()
    {
        InventoryDatabaseWindow wnd = GetWindow<InventoryDatabaseWindow>();
        wnd.titleContent = new GUIContent("Inventory Database");
    }

    // ? Finds all entry that inherit from ItemData
    private List<string> FindItems()
    {
        // var foundItems = TypeCache.GetTypesDerivedFrom<ItemData>().ToList();

        // if(foundItems.Count == 0)
        //     Debug.Log("No found items");

        // foreach(var I in foundItems)
        // {
        //     Debug.Log(foundItems);
        // }

        List<string> foundItemSO = AssetDatabase.FindAssets("t:ItemData").ToList();

        if (foundItemSO.Count == 0)
            Debug.Log("No found items");

        foreach (var I in foundItemSO)
        {
            string result = "GUID: " + I + " | File: " + AssetDatabase.GUIDToAssetPath(I); 
            Debug.Log(result);
        }

        return foundItemSO;
    }

    private VisualElement CreateListViewItemDataEntry()
    {
        VisualElement entryContainer = new();
        Image entryContainerImage = new();
        Label entryContainerText = new();
        entryContainerText.text = "Default unedited text";

        entryContainer.Add(entryContainerImage);
        entryContainer.Add(entryContainerText);

        return entryContainer; 
    }

    private void BindListViewItemDataEntry(VisualElement item, int index)
    {
        Image entryImage = item.ElementAt(0) as Image;
        Label entryText = item.ElementAt(1) as Label;
        Debug.Log(entryImage + " " + entryText);

        Debug.Log(allSOs.Count);
        string assetPath = AssetDatabase.GUIDToAssetPath(allSOs[index]);
        Debug.Log("Loading: " + assetPath);
        ItemData loadedItemData = AssetDatabase.LoadAssetAtPath<ItemData>(assetPath);

        Debug.Log(loadedItemData.name);
        Debug.Log(entryImage.parent.name + " " + loadedItemData.PopupImg.texture);
        entryImage.image = loadedItemData.PopupImg.texture;
        entryImage.StretchToParentSize();
        Debug.Log(entryImage.contentRect);
        entryText.text = "Name: " + loadedItemData.name;

        

        foreach(var i in item.GetClasses())
        {
            Debug.Log("Class: " + i);
        }

        Debug.Log("Called binding!");
    }

    List<string> allSOs = new();

    public void CreateGUI()
    {
        // Each editor window contains a root VisualElement object
        VisualElement root = rootVisualElement;

        var twoPanelSplitView = new TwoPaneSplitView(0, 250, TwoPaneSplitViewOrientation.Horizontal);
        root.Add(twoPanelSplitView);

        VisualElement leftPanel = new();
        VisualElement rightPanel = new();
        twoPanelSplitView.Add(leftPanel);
        twoPanelSplitView.Add(rightPanel);

        allSOs = FindItems();

        ListView listedItems = new();
        listedItems.makeItem = CreateListViewItemDataEntry;
        listedItems.bindItem = BindListViewItemDataEntry; 
        listedItems.itemsSource = allSOs;

        leftPanel.Add(listedItems);

        // VisualElements objects can contain other VisualElement following a tree hierarchy.
        VisualElement label = new Label("Hello World! From C#");
        leftPanel.Add(label);
    }
}
