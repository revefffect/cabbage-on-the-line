using UnityEngine;

namespace CabbageOnTheLine
{
    public abstract class InteractionTarget : MonoBehaviour
    {
        public abstract void Interact(Bag bag);
    }
}
