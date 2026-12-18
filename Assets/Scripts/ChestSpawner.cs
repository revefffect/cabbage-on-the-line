using System.Collections.Generic;
using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class ChestSpawner : MonoBehaviour
    {
        [SerializeField] private Chest prefab;
        [SerializeField] private Transform spawnPoints;
        [SerializeField, Min(1)] private int count = 9;
        [SerializeField] private ItemDefinition cabbage;
        [SerializeField] private ItemDefinition repair;

        public bool Spawn(int goal)
        {
            if (!prefab || !spawnPoints || !cabbage || !repair)
                return false;

            if (cabbage.Kind != ItemKind.Cabbage || repair.Kind != ItemKind.Repair)
                return false;

            var points = new List<Transform>();
            foreach (Transform point in spawnPoints)
            {
                if (point.gameObject.activeInHierarchy)
                    points.Add(point);
            }

            // Если в сундуке два кочана, для цели в пять понадобятся три сундука.
            int cabbageChests = 1 + (goal - 1) / cabbage.Amount;
            if (cabbageChests > points.Count)
                return false;

            int total = Mathf.Clamp(count, cabbageChests, points.Count);
            for (int i = 0; i < total; i++)
            {
                int index = Random.Range(0, points.Count);
                var point = points[index];
                points.RemoveAt(index);

                var chest = Instantiate(prefab, point.position, point.rotation, transform);
                chest.Fill(i < cabbageChests ? cabbage : repair);
            }

            return true;
        }
    }
}
