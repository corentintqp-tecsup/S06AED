using UnityEngine;
using Sirenix.OdinInspector;
using TMPro;

public class GameManager : MonoBehaviour
{
    public DataBaseItems dataBaseItems;

    [Button]
    public void printRandomItem()
    {
        Debug.Log(dataBaseItems.getRandomItem(ItemQuality.Common).EntityName);
    }
}
