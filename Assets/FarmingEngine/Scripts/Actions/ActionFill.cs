using UnityEngine;
using FarmingEngine;

[CreateAssetMenu(fileName = "Action", menuName = "FarmingEngine/Actions/Fill", order = 50)]
public class ActionFill : MAction
{
    public ItemData filled_item;

    public override void DoAction(PlayerCharacter character, ItemSlot slot, Selectable select)
    {
        if (!select.HasGroup(merge_target)) return;

        ItemData trigger_item = slot.GetItem();
        if (trigger_item == null || filled_item == null) return;

        // 1. Cek dulu: apakah item ini sedang di-equip di tangan?
        InventoryItemData equipped = character.EquipData.GetEquippedItem(EquipSlot.Hand);
        if (equipped != null && equipped.item_id == trigger_item.id)
        {
            character.EquipData.UnequipItem(EquipSlot.Hand);
            character.EquipData.EquipItem(EquipSlot.Hand, filled_item.id, equipped.durability, equipped.uid);
            return;
        }

        // 2. Kalau tidak di-equip, baru ambil dari inventory slot
        InventoryData inventory = slot.GetInventory();
        InventoryItemData inv_item = slot.GetInventoryItem();

        // Pastikan item fisik di slot benar-benar sama dengan item yang memicu aksi (bukan item lain akibat desync)
        if (inventory != null && inv_item != null && inv_item.item_id == trigger_item.id)
        {
            inventory.RemoveItemAt(slot.index, 1);
            character.Inventory.GainItem(inventory, filled_item, 1);
        }
    }
}