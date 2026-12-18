using UnityEngine;

namespace CabbageOnTheLine
{
    public sealed class Cart : InteractionTarget
    {
        [SerializeField] private Round round;
        [SerializeField, Min(1)] private int maxHealth = 100;
        [SerializeField, Min(1)] private int damagePerTick = 2;
        [SerializeField, Min(0.1f)] private float tickSeconds = 1f;

        private float timeToTick;

        public int MaxHealth => maxHealth;
        public int Health { get; private set; }

        public void ResetHealth()
        {
            Health = MaxHealth;
            timeToTick = tickSeconds;
        }

        public void Tick(float seconds)
        {
            timeToTick -= seconds;
            while (timeToTick <= 0f && Health > 0)
            {
                Health = Mathf.Max(0, Health - damagePerTick);
                timeToTick += Mathf.Max(0.1f, tickSeconds);
            }
        }

        public override void Interact(Bag bag)
        {
            if (!round || !round.IsPlaying || Health <= 0 || !bag || bag.Count == 0)
                return;

            long cabbages = bag.Cabbages;
            Health = (int)System.Math.Min(MaxHealth, Health + bag.RepairPower);
            bag.Clear();
            round.Deliver(cabbages);
        }
    }
}
