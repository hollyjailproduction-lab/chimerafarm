using UnityEngine;
using FarmingEngine;

[CreateAssetMenu(fileName = "Action", menuName = "FarmingEngine/Actions/FillProvider", order = 50)]
public class ActionFillProvider : MAction
{
    public ItemData filled_item;

    public override void DoAction(PlayerCharacter character, ItemSlot slot, Selectable select)
    {
        if (!select.HasGroup(merge_target)) return;

        ItemProvider provider = select.GetComponent<ItemProvider>();
        ItemData trigger_item = slot.GetItem();
        if (provider == null || trigger_item == null || filled_item == null) return;
        if (!provider.HasItem()) return;

        // 1. Cek EquipData dulu
        InventoryItemData equipped = character.EquipData.GetEquippedItem(EquipSlot.Hand);
        if (equipped != null && equipped.item_id == trigger_item.id)
        {
            provider.RemoveItem();
            provider.PlayTakeSound();
            character.EquipData.UnequipItem(EquipSlot.Hand);
            character.EquipData.EquipItem(EquipSlot.Hand, filled_item.id, equipped.durability, equipped.uid);
            return;
        }

        // 2. Fallback inventory
        InventoryData inventory = slot.GetInventory();
        InventoryItemData inv_item = slot.GetInventoryItem();

        if (inventory != null && inv_item != null && inv_item.item_id == trigger_item.id)
        {
            provider.RemoveItem();
            provider.PlayTakeSound();
            inventory.RemoveItemAt(slot.index, 1);
            character.Inventory.GainItem(inventory, filled_item, 1);
        }
    }

    public override bool CanDoAction(PlayerCharacter character, ItemSlot slot, Selectable select)
    {
        ItemProvider provider = select != null ? select.GetComponent<ItemProvider>() : null;
        return provider != null && provider.HasItem();
    }
}