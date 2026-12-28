using UnityEngine;

namespace SevenFloorsHorror.UI
{
    public enum QuickSlotItem
    {
        Sword,
        Flashlight,
        Phone,
        Elixir
    }

    /// <summary>
    /// Ergonomic thumb-arc mobile controls (Free Fire style):
    /// - Attack (Ordinary Sword)
    /// - Size Toggle (Normal -> Ant -> 5m -> Normal)
    /// - Interact / Break Window
    /// - Phone Toggle
    /// - Quick-switch slots (Sword, Flashlight, Phone, Elixir)
    /// </summary>
    public class TouchControlsUI : MonoBehaviour
    {
        public Player.PlayerController Player;
        public Player.SizeManipulation SizeSystem;
        public Player.OrdinarySword Sword;
        public Light Flashlight;
        public GameHUDController Hud;

        private int _sizeCycleIndex; // 0: Normal, 1: Ant, 2: 5m

        public void OnSwordAttackButton()
        {
            if (Sword != null) Sword.TryAttack();
        }

        public void OnCycleSizeButton()
        {
            if (SizeSystem == null) return;
            _sizeCycleIndex = (_sizeCycleIndex + 1) % 3;
            switch (_sizeCycleIndex)
            {
                case 0:
                    SizeSystem.ResetToNormal();
                    break;
                case 1:
                    SizeSystem.ShrinkToAnt();
                    break;
                case 2:
                    SizeSystem.GrowToMax();
                    break;
            }
        }

        public void OnInteractButton()
        {
            if (Player == null) return;
            Vector3 origin = Player.transform.position + Vector3.up * 1.1f;

            // Try breaking a nearby sealed window first
            if (Physics.SphereCast(origin, 0.8f, Player.transform.forward, out RaycastHit hit, 3.0f))
            {
                var window = hit.collider.GetComponent<World.BreakableWindow>();
                if (window != null)
                {
                    window.BreakWindow();
                    return;
                }

                var door = hit.collider.GetComponent<World.SurrealDoor>();
                if (door != null)
                {
                    door.EnterDoor(Player.transform);
                    return;
                }
            }

            Core.GameManager.Instance?.Notify("لا يوجد باب أو نافذة قريبة للتفاعل.");
        }

        public void OnQuickSlotSelected(int slotIndex)
        {
            var item = (QuickSlotItem)Mathf.Clamp(slotIndex, 0, 3);
            switch (item)
            {
                case QuickSlotItem.Sword:
                    if (Sword != null) Sword.TryAttack();
                    break;

                case QuickSlotItem.Flashlight:
                    if (Flashlight != null)
                        Flashlight.enabled = !Flashlight.enabled;
                    break;

                case QuickSlotItem.Phone:
                    Hud?.TogglePhonePanel();
                    break;

                case QuickSlotItem.Elixir:
                    Hud?.ToggleElixirShop();
                    break;
            }
            Hud?.HighlightQuickSlot(slotIndex);
        }
    }
}
