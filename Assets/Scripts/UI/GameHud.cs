using UnityEngine;
using UnityEngine.UI;

namespace CabbageOnTheLine
{
    public sealed class GameHud : MonoBehaviour
    {
        [SerializeField] private GameUi ui;
        [SerializeField] private Round round;
        [SerializeField] private Cart cart;
        [SerializeField] private Bag bag;
        [SerializeField] private Text health;
        [SerializeField] private Image healthFill;
        [SerializeField] private Text delivered;
        [SerializeField] private Text cargo;
        [SerializeField] private Text cabbages;
        [SerializeField] private Text repairs;

        private int lastHealth = -1;
        private int lastCount = -1;

        private void LateUpdate()
        {
            if (lastHealth != cart.Health)
            {
                lastHealth = cart.Health;
                health.text = ui.Localize("health", cart.Health, cart.MaxHealth);
                healthFill.rectTransform.anchorMax = new Vector2((float)cart.Health / cart.MaxHealth, 1f);
            }

            if (lastCount == bag.Count)
                return;

            lastCount = bag.Count;
            bool full = bag.Count == bag.Capacity;
            cargo.text = full ? ui.Localize("cargo_full") : ui.Localize("cargo", bag.Count, bag.Capacity);
            cargo.fontStyle = full ? FontStyle.Bold : FontStyle.Normal;
            cabbages.text = bag.Cabbages.ToString();
            repairs.text = bag.RepairKits.ToString();
            delivered.text = ui.Localize("delivered", round.Delivered, round.Goal);
        }
    }
}
