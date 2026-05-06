using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "DataBaseItems", menuName = "Scriptable Objects/DataBaseItems")]
public class DataBaseItems : SerializedScriptableObject
{
    public Dictionary<ItemQuality, List<ItemData>> databaseItems = new();

    public ItemData getRandomItem(ItemQuality quality)
    {
        if (databaseItems.TryGetValue(quality, out List<ItemData> items))
            return items[Random.Range(0, items.Count)];
        else
            throw new System.Exception("ItemQuality not found in database");
    }
}
