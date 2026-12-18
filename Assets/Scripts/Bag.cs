using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class Bag : MonoBehaviour
    {
        [SerializeField, Min(1)] private int capacity = 3;

        public int Capacity => Mathf.Max(1, capacity);
        public int Count { get; private set; }
        public long Cabbages { get; private set; }
        public int RepairKits { get; private set; }
        public long RepairPower { get; private set; }

        public bool TryAdd(ItemDefinition item)
        {
            if (!item || Count >= Capacity)
                return false;

            if (item.Kind == ItemKind.Cabbage)
                Cabbages += item.Amount;
            else
            {
                RepairKits++;
                RepairPower += item.Amount;
            }

            Count++;
            return true;
        }

        public void Clear()
        {
            Count = 0;
            Cabbages = 0;
            RepairKits = 0;
            RepairPower = 0;
        }
    }
}
