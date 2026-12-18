using System.Collections.Generic;
using UnityEngine;

namespace CabbageOnTheLine
{
    [RequireComponent(typeof(Bag))]
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Round round;

        private readonly List<InteractionTarget> nearby = new();
        private Bag bag;

        private void Awake() => bag = GetComponent<Bag>();

        private void OnTriggerEnter(Collider other)
        {
            if (other.isTrigger && other.TryGetComponent(out InteractionTarget target))
                nearby.Add(target);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.isTrigger && other.TryGetComponent(out InteractionTarget target))
                nearby.Remove(target);
        }

        private void OnDisable() => nearby.Clear();

        private void Update()
        {
            if (!round || !round.IsPlaying || !Input.GetKeyDown(KeyCode.E))
                return;

            var target = FindNearest();
            if (target)
                target.Interact(bag);
        }

        private InteractionTarget FindNearest()
        {
            InteractionTarget closest = null;
            float closestDistance = float.PositiveInfinity;

            foreach (var target in nearby)
            {
                if (!target || !target.isActiveAndEnabled)
                    continue;

                float distance = Vector3.Distance(transform.position, target.transform.position);
                if (distance < closestDistance)
                {
                    closest = target;
                    closestDistance = distance;
                }
            }

            return closest;
        }
    }
}
