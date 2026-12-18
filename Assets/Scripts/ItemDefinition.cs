using UnityEngine;

namespace CabbageOnTheLine
{
    public enum ItemKind { Cabbage, Repair }

    [CreateAssetMenu(menuName = "Cabbage on the Line/Item")]
    public sealed class ItemDefinition : ScriptableObject
    {
        [SerializeField] private string displayName;
        [SerializeField] private ItemKind kind;
        [SerializeField, Min(1)] private int amount = 1;

        public ItemKind Kind => kind;
        public int Amount => Mathf.Max(1, amount);

        public void SetData(string itemName, ItemKind itemKind, int itemAmount)
        {
            displayName = itemName;
            kind = itemKind;
            amount = itemAmount;
        }
    }
}
