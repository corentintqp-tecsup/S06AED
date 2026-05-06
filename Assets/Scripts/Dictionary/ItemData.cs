using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
[InlineEditor]
public class ItemData : ScriptableObject
{
    [FoldoutGroup("Settings")]
    public int ID;
    [FoldoutGroup("Settings")]
    public string EntityName;
    [FoldoutGroup("Settings/References")][PreviewField(150)]
    public GameObject Prefab;
    [FoldoutGroup("Settings/References")][PreviewField(150)]
    public Sprite Icon;
    [FoldoutGroup("Settings")][TextArea(3, 6)]
    public string Description;
}
