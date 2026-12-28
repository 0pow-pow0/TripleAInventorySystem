using System.Collections.Generic;
using System.Text.Json.Serialization;


namespace InventoryDatabase
{
    /// <summary>
    /// ? Useful for referencing the whole database without addressing the whole dictionary
    /// </summary>
    [JsonConverter(typeof(InventoryDatabaseDataConverter))]
    public class InventoryDatabaseData
    {
        public Dictionary<ItemID, ItemData> data = new();
    }
}
