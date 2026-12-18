using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class Chest : InteractionTarget
    {
        [SerializeField] private Animator lid;
        [SerializeField] private GameObject cabbage;
        [SerializeField] private GameObject toolbox;

        private ItemDefinition item;
        private bool isOpen;

        public void Fill(ItemDefinition content) => item = content;

        public override void Interact(Bag bag)
        {
            isOpen = !isOpen;
            if (lid)
                lid.SetBool("Open", isOpen);

            if (item && bag && bag.TryAdd(item))
                item = null;

            if (cabbage)
                cabbage.SetActive(isOpen && item && item.Kind == ItemKind.Cabbage);
            if (toolbox)
                toolbox.SetActive(isOpen && item && item.Kind == ItemKind.Repair);
        }
    }
}
