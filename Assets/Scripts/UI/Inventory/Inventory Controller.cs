using UnityEngine;

namespace UI
{
    public class InventoryController : MonoBehaviour
    {
        public const int SLOT_WEAPON = 0;
        public const int SLOT_ARMOR = 1;
        public const int SLOT_SKILL = 2;
        public const int SLOT_RING = 3;
        public static InventoryController inst;
        public SlotBackpack[] slotsBackpack;
        public SlotEquip[] slotsEquip;
        public SlotLoot[] slotsLoot;
        public KeyCode[] slotHotkeys = new KeyCode[]
            {
                KeyCode.Alpha1,
                KeyCode.Alpha2,
                KeyCode.Alpha3,
                KeyCode.Alpha4,
                KeyCode.Alpha5,
                KeyCode.Alpha6,
                KeyCode.Alpha7,
                KeyCode.Alpha8,
            };
        private void Start()
        {
            inst = this;
            for (int i = 0; i < PlayerInventory.inst.inventory.size; i++)
            {
                slotsBackpack[i].StartTrackSlot(PlayerInventory.inst.inventory.slots[i]);
            }
            slotsEquip[SLOT_WEAPON].StartTrackSlot(PlayerInventory.inst.slotWeapon);
            slotsEquip[SLOT_ARMOR].StartTrackSlot(PlayerInventory.inst.slotArmor);
            slotsEquip[SLOT_SKILL].StartTrackSlot(PlayerInventory.inst.slotSkill);
            slotsEquip[SLOT_RING].StartTrackSlot(PlayerInventory.inst.slotRing);
        }
        LootBag bag;
        public void StartTrackLootBag(LootBag bag)
        {
            StopTrackLootBag();
            for (int i = 0; i < slotsLoot.Length; i++)
            {
                slotsLoot[i].StartTrackSlot(bag.inventory.slots[i]);
            }
            this.bag = bag;
        }
        public void StopTrackLootBag()
        {
            if (bag != null)
            {
                for (int i = 0; i < slotsLoot.Length; i++)
                {
                    slotsLoot[i].StopTrackSlot();
                }
                bag = null;
            }
        }
        private void Update()
        {
            for (int i = 0; i < slotHotkeys.Length; i++)
            {
                if (Input.GetKeyDown(slotHotkeys[i])
                    && slotsBackpack[i].slot.item != null)
                {
                    ItemSlot slot = slotsBackpack[i].slot;
                    if (slot.item.data is ItemDataEquip)
                    {
                        Sound.Play(slot.item.data.soundPlace, slot.item.data.soundPlaceVolume);
                    }

                    if (slot.item.data.IsUsable())
                    {
                        ItemDataUsable itemData = slot.item.data as ItemDataUsable;
                        Sound.Play(itemData.soundInteract, itemData.soundInteractVolume);
                    }
                    slot.InteractItem();
                }
            }
        }
    }
}