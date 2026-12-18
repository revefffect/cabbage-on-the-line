using System;
using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class Round : MonoBehaviour
    {
        [SerializeField] private Cart cart;
        [SerializeField] private ChestSpawner spawner;
        [SerializeField, Min(1)] private int cabbageGoal = 5;

        private const string RecordKey = "FastestDeliveryMs";

        public float Elapsed { get; private set; }
        public bool IsPlaying { get; private set; }
        public bool Ready { get; private set; }
        public int Goal => Mathf.Max(1, cabbageGoal);
        public long Delivered { get; private set; }
        public int RecordMs { get; private set; }

        public event Action<bool> Finished;

        private void Start()
        {
            RecordMs = PlayerPrefs.GetInt(RecordKey, 0);
            if (cart)
                cart.ResetHealth();

            Ready = cart && spawner && spawner.Spawn(Goal);
            if (!Ready)
                Debug.LogWarning("Проверь ссылки на тележку, сундук и предметы, а также число точек для сундуков.", this);
        }

        public void Begin() => IsPlaying = Ready;

        private void Update()
        {
            if (!IsPlaying)
                return;

            Elapsed += Time.deltaTime;
            cart.Tick(Time.deltaTime);
            if (cart.Health == 0)
                End(false);
        }

        public void Deliver(long count)
        {
            if (!IsPlaying)
                return;

            Delivered += count;
            if (Delivered >= Goal)
                End(true);
        }

        private void End(bool won)
        {
            IsPlaying = false;
            Ready = false;
            if (won)
                SaveBestTime();

            Finished?.Invoke(won);
        }

        private void SaveBestTime()
        {
            int timeMs = Mathf.Max(1, Mathf.RoundToInt(Elapsed * 1000f));
            if (RecordMs > 0 && timeMs >= RecordMs)
                return;

            RecordMs = timeMs;
            PlayerPrefs.SetInt(RecordKey, RecordMs);
            PlayerPrefs.Save();
        }
    }
}
