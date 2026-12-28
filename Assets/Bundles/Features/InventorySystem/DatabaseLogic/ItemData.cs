using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using InventoryDatabase;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ItemData", menuName = "Inventory Database/Create Item")]
public class ItemData : ScriptableObject
{
    // Must be unique, non editable by the inspector
    [field: ReadOnly, SerializeField, Header("General Properties")]
    public string ID { get; private set; } = null;

    [field: SerializeField]
    new public string name { get; set; } = null; // We will get it from Object.name

    [field: SerializeField]
    public string displayName { get; set; } = null;
    [field: SerializeField]
    public string tooltipHoverDropped { get; set; } = null; // In-game text when hovered with mouse when dropped
    // ? Prefab when the object needs to be placed inside the world, EG: when dropped out of the inventory
    public GameObject InWorldPrefab = null;


    public float weight = 0;

    //    [field: SerializeField]

    // ? Each item can have a collection of traits that are by definition interchangable, and custom properties that are contained only within its data.
    // ? Custom properties are also inherited by their children. 
    List<ItemTrait> traits = new();

    List<ItemProperty> traitProperties = new();

    public void CreateSelfTraitProperty()
    {

    }
    [field: Header("UI"), SerializeField]
    public Sprite PopupImg { get; protected set; } = null;

    [field: SerializeField]
    public Sprite AllSizeViewImg { get; protected set; } = null;


    public void PrintData()
    {
        string itemDataToPrint =
            GetPrintableData();

        Debug.Log(itemDataToPrint);
    }

    public string GetPrintableData()
    {
        string itemDataToPrint =
            "Item name: " + name + "\n" +
            "Item display name: " + displayName + "\n" +
            "Item weight: " + weight + "\n";

        return itemDataToPrint;
    }

    // public abstract void Construct();
    // public abstract void OnPickup();
}


[CreateAssetMenu(fileName = "SwordData", menuName = "Inventory Database/Create Sword")]
public class SwordData : ItemData
{
    public int palle;
}