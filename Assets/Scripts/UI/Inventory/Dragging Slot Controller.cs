using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class DraggingSlotController : MonoBehaviour
    {
        public static DraggingSlotController Instance { get; private set; }

        [Header("UI References")]
        public Image iconItem;

        [Header("State")]
        public SlotBase activeInventorySlot;
        public ShopSlot activeShopSlot;
        private bool dragFromBag = false; private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Clear();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }
        private void Update()
        {
            // Обрабатываем только отпускание кнопки мыши (конец перетаскивания)
            if (Input.GetMouseButton(0)) return;

            if (activeShopSlot != null)
            {
                HandleShopDragRelease();
            }
            else if (activeInventorySlot != null)
            {
                HandleInventoryDragRelease();
            }
        }

        #region Shop Logic
        private void HandleShopDragRelease()
        {
            if (SlotBase.MouseSlot == null)
            {
                activeShopSlot.DisableDragging();
                return;
            }

            SlotBase targetSlot = SlotBase.MouseSlot;
            bool isSlotValid = IsValidTargetForShopItem(targetSlot, activeShopSlot.slot.item);

            if (isSlotValid)
            {
                if (activeShopSlot.GetCost() <= PlayerInventory.inst.gold)
                {
                    TransferItemToInventory(targetSlot, activeShopSlot.slot.item);
                    activeShopSlot.TakeCost();
                    activeShopSlot.slot.item.data.PlaySoundPlace();
                    ShopController.PlaySoundBuy();
                    UpdateShopSlotAfterTransaction();
                }
                else
                {
                    ShopController.ShowMessageGold();
                }
            }
            else
            {
                ShopController.ShowMessageSlot();
            }

            activeShopSlot.DisableDragging();
        }

        private bool IsValidTargetForShopItem(SlotBase target, Item item)
        {
            if (target.slot.item == null) return true;

            if (item is ItemConsumable consumable && target.slot.item is ItemConsumable)
            {
                return target.slot.HaveSpaceForStacks(1);
            }

            return false;
        }

        private void TransferItemToInventory(SlotBase targetSlot, Item shopItem)
        {
            if (targetSlot.slot.item == null)
            {
                targetSlot.slot.item = Item.Create(shopItem.data);
            }
            else
            {
                targetSlot.slot.item.amount++;
            }
        }

        private void UpdateShopSlotAfterTransaction()
        {
            if (activeShopSlot is not ShopSlotSell) return;

            if (activeShopSlot.slot.item is ItemConsumable)
            {
                activeShopSlot.slot.item.amount--;
            }
            else
            {
                activeShopSlot.slot.item = null;
            }

            if (activeShopSlot.slot.item == null)
            {
                ShopController.inst.SortSellInventory();
            }
        }
        #endregion

        #region Inventory Logic
        private void HandleInventoryDragRelease()
        {
            SlotBase oldSlot = activeInventorySlot;

            if (SlotBase.MouseSlot != null)
            {
                HandleInventoryToInventorySwap(oldSlot, SlotBase.MouseSlot);
            }
            else if (FreeSpaceController.inst.mouseOn)
            {
                HandleDropToLootBag(oldSlot);
            }
            else if (ShopSlot.MouseSlot is ShopSlotSell)
            {
                HandleSellToShop(oldSlot);
            }

            oldSlot.DisableDragging();
        }
        private void HandleInventoryToInventorySwap(SlotBase fromSlotBase, SlotBase toSlotBase)
        {
            // 1. Страховка: если вдруг перетаскиваем пустоту, просто выходим
            if (fromSlotBase?.slot?.item == null) return;

            ItemSlot slotFrom = fromSlotBase.slot;
            ItemSlot slotTo = toSlotBase.slot;

            // 2. СОХРАНЯЕМ данные предмета ДО любых изменений. 
            // Это гарантирует, что у нас есть данные для звука, даже если предмет уйдет из слота.
            ItemData itemData = slotFrom.item.data;

            // 3. Логика стакинга расходников
            if (itemData.itemType == ItemType.Consumable &&
                slotTo.item != null &&
                itemData == slotTo.item.data)
            {
                slotTo.StackConsumable(slotFrom.item as ItemConsumable);
                itemData.PlaySoundPlace();
            }
            else
            {
                // 4. Проверка совместимости слотов экипировки и обмен
                if (CanSwapEquipSlots(fromSlotBase, toSlotBase, slotFrom, slotTo))
                {
                    slotFrom.SwapItems(slotTo);

                    // 5. Безопасно играем звук, используя сохраненные данные
                    itemData.PlaySoundPlace();
                }
            }

            // 6. Обновляем тултип для того слота, на котором теперь находится мышь
            toSlotBase.OnEnterMouse();
        }

        private bool CanSwapEquipSlots(SlotBase fromBase, SlotBase toBase, ItemSlot from, ItemSlot to)
        {
            bool isToEquip = toBase is SlotEquip;
            bool isFromEquip = fromBase is SlotEquip;

            if (isToEquip)
            {
                if (from.item.data is not ItemDataEquip fromEquipData ||
                    toBase is not SlotEquip toEquip ||
                    fromEquipData.equipType != toEquip.equipType)
                {
                    return false;
                }
            }

            if (isFromEquip && to.item != null)
            {
                if (to.item.data is not ItemDataEquip toEquipData ||
                    from.item.data is not ItemDataEquip fromEquipData ||
                    toEquipData.equipType != fromEquipData.equipType)
                {
                    return false;
                }
            }

            return true;
        }

        private void HandleDropToLootBag(SlotBase sourceSlot)
        {
            ItemSlot targetLootSlot = null;
            bool foundSpace = false;

            if (LootController.bags.Count > 0)
            {
                targetLootSlot = LootController.inst.GetCurrentBag().inventory.FindSlotForItem(sourceSlot.slot.item);

                if (targetLootSlot == null)
                {
                    foreach (LootBag bag in LootController.bags)
                    {
                        targetLootSlot = bag.inventory.FindSlotForItem(sourceSlot.slot.item);
                        if (targetLootSlot != null)
                        {
                            foundSpace = true;
                            break;
                        }
                    }
                }
                else
                {
                    foundSpace = true;
                }
            }

            if (foundSpace && targetLootSlot != null)
            {
                targetLootSlot.SwapItems(sourceSlot.slot);
            }
            else
            {
                // Создаем новый мешок, если места нет
                Vector3 newPos = Utils.ChangeY(PlayerController.GetPosition(), 0);
                LootBag newBag = LootBag.Create(newPos);
                newBag.inventory.FindSlotForItem(sourceSlot.slot.item).SwapItems(sourceSlot.slot);
                Sound.Play("Sounds/Item/Key 0", 0.25f);
            }
        }
        private void HandleSellToShop(SlotBase sourceSlot)
        {
            Item sourceItem = sourceSlot.slot.item;
            if (sourceItem == null) return;

            // Для расходников продаем по 1 штуке за перетаскивание
            // Для нестекаемых предметов продаем 1 предмет (независимо от amount)
            int amountToSell = 1;

            // Создаем временный предмет для передачи в магазин
            Item itemToSell = Item.Create(sourceItem.data);
            itemToSell.amount = amountToSell;

            // Добавляем в инвентарь продажи
            ShopController.inst.inventorySell.AddItemToSellInventory(itemToSell);

            // Начисляем золото за 1 предмет
            PlayerInventory.inst.gold += sourceItem.data.costGoldSell;

            // Обрабатываем исходный предмет
            if (sourceItem is ItemConsumable)
            {
                // Для расходников уменьшаем количество
                sourceItem.amount -= 1;
                if (sourceItem.amount <= 0)
                {
                    sourceSlot.slot.item = null;
                }
            }
            else
            {
                // Для нестекаемых предметов просто убираем из слота
                sourceSlot.slot.item = null;
            }

            // Воспроизводим звук
            Sound.Play(sourceItem.data.soundPlace, sourceItem.data.soundPlaceVolume);
            ShopController.PlaySoundBuy();
        }
        #endregion

        #region Public API & Helpers
        public static void SetItemSlot(SlotBase slot)
        {
            if (Instance == null) return;

            Instance.activeInventorySlot = slot;
            Instance.iconItem.gameObject.SetActive(true);
            Instance.iconItem.sprite = slot.slot.item.data.GetIcon();

            if (slot is SlotLoot)
            {
                LootController.inst.onCurrentUpdate.AddListener(Instance.OnBagUpdate);
                Instance.dragFromBag = true;
            }
        }

        public static void SetItemSlot(ShopSlot slot)
        {
            if (Instance == null) return;

            Instance.activeShopSlot = slot;
            Instance.iconItem.gameObject.SetActive(true);
            Instance.iconItem.sprite = slot.slot.item.data.GetIcon();
        }

        public static void Clear()
        {
            if (Instance == null) return;

            if (Instance.dragFromBag)
            {
                LootController.inst.onCurrentUpdate.RemoveListener(Instance.OnBagUpdate);
                Instance.dragFromBag = false;
            }

            Instance.activeShopSlot = null;
            Instance.activeInventorySlot = null;
            Instance.iconItem.gameObject.SetActive(false);
        }

        private void OnBagUpdate()
        {
            if (activeInventorySlot != null)
            {
                activeInventorySlot.black.gameObject.SetActive(false);
            }
            Clear();
        }
        #endregion
    }
}