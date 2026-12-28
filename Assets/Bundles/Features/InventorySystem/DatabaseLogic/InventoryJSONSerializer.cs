using System.IO;
using System.Text;
using System.Text.Json;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using InventoryDatabase;
using System;

namespace InventoryDatabase
{

    [InitializeOnLoad]
    static class InventoryJSONSerializer
    {
        static InventoryJSONSerializer()
        {
            serializeOptions.WriteIndented = true;
        }
        
        public static JsonSerializerOptions serializeOptions = new();
        public static string filePath = Application.dataPath + "";
        public static string fileName = "DatabaseData.json";
        public static string lastExportedJSONData { get; private set; }

        public static void ExportDBToJSON(InventoryDatabaseData db)
        {
            string serializedDBData = JsonSerializer.Serialize<InventoryDatabaseData>(db, serializeOptions);
            byte[] serializedDBDataBytes = UTF8Encoding.UTF8.GetBytes(serializedDBData);
            // ! We should handle file errors
            string endFileName = filePath[filePath.Length - 1] == '\\' ? filePath + fileName : filePath + "\\" + fileName;

            FileStream jsonFile = File.Create(endFileName);

            jsonFile.Write(serializedDBDataBytes, 0, serializedDBDataBytes.Length);
            lastExportedJSONData = serializedDBData;
            Debug.Log("File Created at path: " + jsonFile.Position + " Name: " + jsonFile.Name + "\n" +
                serializedDBData);
            jsonFile.Close();
        }

        public static InventoryDatabaseData ImportDBFromJSON()
        {


            return default;
        }
    }

}

/// <summary>
/// ? Marshalls the serialization between database data and its json representation 
/// </summary>
public class InventoryDatabaseDataConverter : JsonConverter<InventoryDatabaseData>
{
    public override InventoryDatabaseData Read(
    ref Utf8JsonReader reader,
    Type typeToConvert,
    JsonSerializerOptions options)
    {
        while(reader.Read())
        {
            
            // switch(reader.TokenType)
            // {
            //     case JsonTokenType.StartObject:
            //     break;

            //     //case jsontoken

            //     case JsonTokenType.Comment:
            //     break;
            // }
        }

        return default;
    }

    void ValidateIDProperty()
    {
        // ! If empty, throw error
        // ! If has characters that are not used by the token generator throw error
    }

    void ValidateImageProperty()
    {
        
    }

    



    public override void Write(
        Utf8JsonWriter writer,
        InventoryDatabaseData database,
        JsonSerializerOptions options)
    {
        // ? I think they are initialized by the pipeline according to the options passed during serialization 
        //JsonWriterOptions writerOptions = new();
        //writerOptions.Indented = true;
        
        Debug.Log("Starting serialization: " + database.data.Count); 
        writer.WriteStartObject();
        writer.WriteStartArray("DatabaseItems");
        foreach(ItemData itemData in database.data.Values)
        {
            writer.WriteStartObject();
            writer.WriteString("ID", itemData.ID);
            writer.WriteString("ItemName", "" + itemData.name);
            writer.WriteString("ItemDisplayName", "" + itemData.displayName);
            writer.WriteEndObject(); 
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }
}

