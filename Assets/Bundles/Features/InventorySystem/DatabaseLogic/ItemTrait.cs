using UnityEngine;
using UnityEngine.UI;
using EditorAttributes;
using System.Collections.Generic;
using System;
using UnityEditor;

public enum ItemTraitPropertyType
{
    INT,
    FLOAT,
    BOOL,
    COLOR
}

// ? A trait is a collection of ItemTraitProperties
[CreateAssetMenu(fileName = "Item Trait", menuName = "SOs/InventoryDatabase/Item Trait")]
public class ItemTrait : ScriptableObject
{
    [SerializeField]
    public List<ItemProperty> properties = new();
}


[Serializable]
public class ItemProperty
{
    [field: SerializeField]
    public string traitName { get; private set; }

    [field: SerializeField]
    public ItemTraitPropertyType traitType { get; private set; }

    [NonSerialized]
    ItemTraitPropertyInt intValue = new();

    [NonSerialized]
    ItemTraitPropertyFloat floatValue = new();
    
    [NonSerialized]
    ItemTraitPropertyBool boolValue = new();
    
    [NonSerialized]
    ItemTraitPropertyColor colorValue = new();

    public static string GetStringFromItemTraitPropertyType(ItemTraitPropertyType type)
    {
        switch (type)
        {
            case ItemTraitPropertyType.INT:
                return "int";

            case ItemTraitPropertyType.BOOL:
                return "bool";

            case ItemTraitPropertyType.COLOR:
                return "color";

            case ItemTraitPropertyType.FLOAT:
                return "float";

            default:
                Debug.LogError("Critical Error, unrecognized ItemTraitPropertyType.");
                return "";

        }
    }

    public T TrySetProperty<T>()
    {
        string typeStr = ItemProperty.GetStringFromItemTraitPropertyType(traitType);
        if (typeof(T).ToString() != typeStr)
        {
            Debug.LogError("ItemProperty type doesn't match the requested type passed to the function");
            return default;

        }

        return default;
    }

    public T TryGetProperty<T>()
    {
        string typeStr = ItemProperty.GetStringFromItemTraitPropertyType(traitType);
        if (typeof(T).ToString() != typeStr)
        {
            Debug.LogError("ItemProperty type doesn't match the requested type passed to the function");
            return default;

        }

        return default;
    }
}

// ? Each of these classes will be used to handle specific types the user can enter, we will need each of them in order to make
// ? the user able to choose
public class ItemTraitPropertyGeneric<T>
{
    T property;
}

public class ItemTraitPropertyInt : ItemTraitPropertyGeneric<int>
{

}
public class ItemTraitPropertyFloat : ItemTraitPropertyGeneric<float>
{

}

public class ItemTraitPropertyBool : ItemTraitPropertyGeneric<bool>
{

}


public class ItemTraitPropertyColor : ItemTraitPropertyGeneric<Color>
{

}