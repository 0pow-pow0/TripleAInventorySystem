// using UnityEngine;
// using System;
// using System.Collections;
// using UnityEditor;
// using System.Security.Cryptography;
// using System.Collections.Generic;
// using UnityEngine.UIElements;


// public class SOSingleton : ScriptableSingleton<SOSingleton>
// {
//     [SerializeField]
//     public Dictionary<string, int> database = new();

// }

// [InitializeOnLoad]
// public static class Test
// {
//     [MenuItem("InventoryDatabase/Test")]
//     static public void GetFromDB()
//     {

//     }

//     [MenuItem("InventoryDatabase/Test Set")]

//     static public void AddToDB()
//     {
//         SOSingleton.instance.database["Ciao"] = 40; 
//         Debug.Log(SOSingleton.instance.database["Ciao"] = 40);
//     }

//     [MenuItem("InventoryDatabase/Test Print")]
//     static public void PrintDB()
//     {
//         if (SOSingleton.instance.database.Values.Count == 0)
//         {
//             Debug.Log("Database is empty!");
//         }

//         int i = 0;
//         foreach (int itemData in SOSingleton.instance.database.Values)
//         {

//             Debug.Log("Item #" + i + "\n");
//             Debug.Log(itemData);
//             i++;
//         }
//     }
// }