using UnityEngine;
using System;
using UnityEditor;
using System.Collections.Generic;
using UnityEngine.Events;
using System.Text.Json;
using EditorAttributes;
using System.IO;
using System.Text;

namespace InventoryDatabase
{

    /// <summary>
    /// * This class stores every ScriptableObject derived from ItemData making them accessible everytime
    /// * Also provides save/export functions to prevent  
    /// </summary>
    [InitializeOnLoad, UnityEditor.FilePath("Assets/InventoryDatabase.asset", UnityEditor.FilePathAttribute.Location.ProjectFolder)]
    public class InventoryDatabase : ScriptableSingleton<InventoryDatabase>
    {
        public static string SOMenuPath = "Inventory Database/";

        // ? I think it must be serilized in order to prevent Session-based classes to lose their subscription !TODO
        [SerializeField]
        UnityEvent onItemAddedToDB = new();

        [NonSerialized]
        // * Data Persistency problem: Even if i remove the NonSerialized tag it doesn't persists between domain reloads,
        // * since Unity can't serialize dictionaries
        //private Dictionary<ItemID, ItemData> database = new();
        private InventoryDatabaseData database = new();

        // ? Since dictionary can't be serialized between each domain reload we need to reconstruct the dictionary each time.
        // ? It is way better than reading from a file each time, we read one time from the file and then reconstruct the dictionary from list persistent data.
        [SerializeField]
        private List<ItemID> itemID = new();

        [SerializeField]
        private List<ItemData> itemData = new();




        public ItemData GetItemDataFromDB(ItemID itemID)
        {
            if (itemID == null)
            {
                Debug.LogWarning("You are trying to retrieve with a null ItemID value");
                return default;
            }

            ItemData retrievedItem;
            Debug.Log("ID To get " + itemID.value);

            if (!database.data.TryGetValue(itemID, out retrievedItem))
            {
                Debug.LogWarning("No found ItemData with this ItemID");
                return default;
            }

            return retrievedItem;
        }

        /// <summary>
        /// ? Dictionary variable can't be preserved between each domain reload, since Unity can't serialize it, this means that it needs
        /// ? to be constructed each time the domain reloads.
        /// </summary>
        public static void ReconstructDB()
        {
            if (instance.itemID.Count != instance.itemData.Count)
            {
                Debug.LogError("Critical error encountered, list counts are different");
            }
            for (int i = 0; i < instance.itemID.Count; i++)
            {
                instance.database.data.Add(instance.itemID[i], instance.itemData[i]);
            }
            Debug.Log("Reconstructed " + instance.GetDBPrintableCounts());
        }

        InventoryDatabase()
        {
            AssemblyReloadEvents.afterAssemblyReload += ReconstructDB;
        }

        private void AddToListAndDB(ItemID id, ItemData data)
        {
            itemID.Add(id);
            itemData.Add(data);
            database.data.Add(id, data);

            Debug.Log("Item added to database: " + database.data[id].GetPrintableData());
            PrintDBCounts();
        }

        /// <summary>
        /// ? Prints both lists and dictionary counts
        /// </summary>
        public void PrintDBCounts()
        {
            Debug.Log("itemID Count: " + instance.itemID.Count + " | itemData Count: " + instance.itemData.Count + " | DB Count: " + instance.database.data.Count);
        }

        public string GetDBPrintableCounts() => "itemID Count: " + instance.itemID.Count + " | itemData Count: " + instance.itemData.Count + " | DB Count: " + instance.database.data.Count;

        [MenuItem("InventoryDatabase/Print DB Counts")]
        public static void PrintDBCountsStatic()
        {
            Debug.Log("itemID Count: " + instance.itemID.Count + " | itemData Count: " + instance.itemData.Count + " | DB Count: " + instance.database.data.Count);
        }



        /// <summary>
        /// ? Automatically constructs an ID for the given ItemData passed
        /// </summary>
        /// <param name="dataToAdd">Data that will get added to DB, which will receive an ID</param>
        /// <returns>ID Created</returns>
        public ItemID AddItemDataToDB(ItemData dataToAdd)
        {
            // * Impossibile che succeda ma bisogna essere previdenti
            if (itemID.Count != itemData.Count)
            {
                Debug.LogError("Critical error encountered, list counts are different");
            }

            ItemID newItemID = IDTokenGenerator.GenerateItemID();

            AddToListAndDB(newItemID, dataToAdd);

            return newItemID;
        }

        public ItemData AddItemDataToDB(
            string name,
            string displayName,
            int weight = 0,
            uint amount = 0)
        {
            // * Impossibile che succeda ma bisogna essere previdenti
            if (itemID.Count != itemData.Count)
            {
                Debug.LogError("Critical error encountered, list counts are different");
            }

            ItemData newItemData = CreateInstance<ItemData>();
            newItemData.name = name;
            newItemData.displayName = displayName;
            newItemData.weight = weight;

            ItemID newItemID = IDTokenGenerator.GenerateItemID();

            AddToListAndDB(newItemID, newItemData);

            return newItemData;
        }




        /// <summary>
        /// ? Import database from a json file
        /// </summary>
        public void ImportDataFromJSON()
        {

        }

        [MenuItem("InventoryDatabase/Export DB to JSON")]
        public static void ExportDataToJSON()
        {
            InventoryJSONSerializer.ExportDBToJSON(instance.database);

        }

        [MenuItem("InventoryDatabase/Init DB with Apple")]
        public static void InitWithApple()
        {
            ItemData itemData = ScriptableObject.CreateInstance<ItemData>();
            itemData.name = "Apple";
            itemData.displayName = "Apple DisplayName";
            itemData.weight = 0;
            instance.AddItemDataToDB(itemData);
        }

        [MenuItem("InventoryDatabase/PrintDB")]
        public static void PrintDB()
        {
            if (instance.database.data.Values.Count == 0)
            {
                Debug.Log("Database is empty!");
            }

            int i = 0;
            foreach (ItemData itemData in InventoryDatabase.instance.database.data.Values)
            {
                string str = "Item #" + i + "\n" +
                itemData.GetPrintableData();
                Debug.Log(str);
                i++;
            }
        }

        [MenuItem("InventoryDatabase/Print persistent lists")]
        public static void PrintLists()
        {
            if (instance.itemID.Count != instance.itemData.Count)
            {
                Debug.Log("Critical error encountered, list counts are different" + " " + instance.itemID.Count + " " + instance.itemData.Count);
            }

            if (instance.itemID.Count == 0 || instance.itemData.Count == 0)
            {
                Debug.Log("Lists are empty");
            }

            for (int i = 0; i < instance.itemID.Count; i++)
            {
                string str = "Item #" + i + "with ID: " + instance.itemID[i] + "\n" +
                instance.itemData[i].GetPrintableData();
                Debug.Log(str);
            }
        }

        [MenuItem("InventoryDatabase/Erase DB")]
        public static void EraseDB()
        {
            Debug.Log("Erasing Database | " + "itemID Count: " + instance.itemID.Count + " | itemData Count: " + instance.itemData.Count + " | DB Count: " + instance.database.data.Count);
            instance.itemID.Clear();
            instance.itemData.Clear();
            instance.database.data.Clear();
        }

    }
}
