using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class ShopSlot : MonoBehaviour
    {
        public static ShopSlot MouseSlot { get; private set; }

        [Header("UI Elements")]
        public TextMeshProUGUI textTier;
        public TextMeshProUGUI textAmount;
        public TextMeshProUGUI textAmountMax;
        public Image itemIcon;
        public Image black;
        public Image imgCoin;
        public TextMeshProUGUI txtCost;

        [Header("Data & Events")]
        public ItemSlot slot;
        public GUIClickController clicker;

        private Item itemAmountTrack;

        private void Start()
        {
            if (clicker == null)
            {
                Debug.LogWarning($"GUIClickController не назначен на {gameObject.name}", this);
                return;
            }

            clicker.onEnter.AddListener(ShowTooltip);
            clicker.onLeave.AddListener(HideTooltip);
            clicker.onLeftPressed.AddListener(OnLeftPressed);
            clicker.onRightPressed.AddListener(OnRightPressed);
        }

        #region Mouse Interaction

        private void OnLeftPressed()
        {
            if (slot?.item == null) return;

            // Shift + ЛКМ = быстрое действие (аналог ПКМ)
            if (Input.GetKey(KeyCode.LeftShift))
            {
                OnRightPressed();
                return;
            }

            MouseSlot = this;
            SetUIElementsActive(black, true);
            Sound.Play("Sounds/Item/Touch 1", 1f);
            DraggingSlotController.SetItemSlot(this);
        }
        public virtual void OnRightPressed()
        {
            if (slot?.item == null) return;

            bool success = false;
            ItemData data = slot.item.data;
            // Четкое разделение: Игрок выкупает свой предмет или покупает новый?
            if (this is ShopSlotSell)
            {
                success = ProcessBuyBackFromVendor();
            }
            else
            {
                success = ProcessBuyFromVendor();
            }

            if (success)
            {
                PlayTransactionSound(data);
                ShopController.inst.SortSellInventory();
            }
        }

        // --- ПОКУПКА из обычной вкладки (Бесконечный запас) ---
        private bool ProcessBuyFromVendor()
        {
            if (slot?.item == null) return false;
            // Не хватает золота
            if (PlayerInventory.inst.gold < GetCost())
            {
                ShopController.ShowMessageGold();
                return false; 
            }

            Inventory playerInv = PlayerInventory.inst.inventory;
            bool success = false;

            if (slot.item is ItemConsumable consumable)
            {
                ItemSlot playerStack = playerInv.FindSlotForConsumeStacks(consumable);
                if (playerStack != null)
                {
                    playerStack.item.amount++;
                    success = true;
                }
            }

            if (!success)
            {
                ItemSlot emptySlot = playerInv.FindSlotForItem(slot.item);
                if (emptySlot != null)
                {
                    // Создаем КОПИЮ. Предмет в магазине остается нетронутым.
                    emptySlot.item = Item.Create(slot.item.data);
                    success = true;
                }
            }

            if (success)
            {
                PlayerInventory.inst.gold -= GetCost(); // Игрок тратит золото
                return true;
            }
            return false;
        }

        // --- ВЫКУП из вкладки Sell (Конечный запас, предмет забирается) ---
        private bool ProcessBuyBackFromVendor()
        {
            if (slot?.item == null) return false;
            // Не хватает золота
            if (PlayerInventory.inst.gold < GetCost())
            {
                ShopController.ShowMessageGold();
                return false;
            }

            Inventory playerInv = PlayerInventory.inst.inventory;
            bool success = false;

            if (slot.item is ItemConsumable consumable)
            {
                ItemSlot playerStack = playerInv.FindSlotForConsumeStacks(consumable);
                if (playerStack != null)
                {
                    playerStack.item.amount++;
                    success = true;
                }
            }

            if (!success)
            {
                ItemSlot emptySlot = playerInv.FindSlotForItem(slot.item);
                if (emptySlot != null)
                {
                    emptySlot.item = Item.Create(slot.item.data);
                    success = true;
                }
            }

            if (success)
            {
                PlayerInventory.inst.gold -= GetCost(); // Игрок тратит золото на выкуп

                // Уменьшаем запас в магазине
                if (slot.item is ItemConsumable)
                {
                    slot.item.amount--;
                }
                else
                {
                    slot.item = null;
                }

                return true;
            }
            return false;
        }

        private void ShowTooltip()
        {
            MouseSlot = this;
            if (slot?.item != null)
            {
                TooltipController.ShowTooltipItem(slot);
            }
        }

        private void HideTooltip()
        {
            if (MouseSlot == this)
            {
                MouseSlot = null;
            }
            TooltipController.HideTooltips();
        }

        #endregion

        #region Transaction Logic
       
        private void PlayTransactionSound(ItemData data)
        {
            if (data != null)
            {
                Sound.Play(data.soundPlace, data.soundPlaceVolume);
            }
            ShopController.PlaySoundBuy();
        }

        #endregion

        #region Cost Management

        public void TakeCost()
        {
            if (PlayerInventory.inst != null)
            {
                PlayerInventory.inst.gold -= GetCost();
            }
        }

        public virtual int GetCost()
        {
            return slot?.item?.data?.costGoldBuy ?? 0;
        }

        public int GetSellCost()
        {
            return slot?.item?.data?.costGoldSell ?? 0;
        }

        #endregion

        #region Dragging

        public void DisableDragging()
        {
            SetUIElementsActive(black, false);
            DraggingSlotController.Clear();
        }

        #endregion

        #region Slot Tracking & UI Updates

        public void StartListenSlot(ItemSlot target)
        {
            StopListenSlot();

            slot = target;
            slot.onChange.AddListener(UpdateInformation);

            if (slot.item != null)
            {
                itemAmountTrack = slot.item;
                itemAmountTrack.onAmountUpdate.AddListener(OnAmountUpdate);
            }

            UpdateInformation();
        }

        public void StopListenSlot()
        {
            if (slot != null)
            {
                slot.onChange.RemoveListener(UpdateInformation);

                if (itemAmountTrack != null)
                {
                    itemAmountTrack.onAmountUpdate.RemoveListener(OnAmountUpdate);
                    itemAmountTrack = null;
                }

                slot = null;
            }
        }

        private void OnDestroy()
        {
            StopListenSlot();
        }

        public void UpdateInformation()
        {
            if (itemAmountTrack != null)
            {
                itemAmountTrack.onAmountUpdate.RemoveListener(OnAmountUpdate);
                itemAmountTrack = null;
            }

            if (slot?.item == null)
            {
                SetUIElementsActive(itemIcon, false);
                SetUIElementsActive(textAmount, false);
                SetUIElementsActive(textTier, false);
                SetUIElementsActive(imgCoin, false);
            }
            else
            {
                SetUIElementsActive(itemIcon, true);
                itemIcon.sprite = slot.item.data.GetIcon();

                SetUIElementsActive(textTier, true);
                textTier.text = slot.item.data.tier;

                SetUIElementsActive(imgCoin, true);
                txtCost.text = GetCost().ToString();//slot.item.data.costGoldBuy.ToString();

                itemAmountTrack = slot.item;
                itemAmountTrack.onAmountUpdate.AddListener(OnAmountUpdate);
            }

            OnAmountUpdate();
            OnInfoUpdate();
        }

        public virtual void OnInfoUpdate() { }

        private void OnAmountUpdate()
        {
            if (slot?.item != null && slot.item.amount > 1 && slot.item is ItemConsumable consumable)
            {
                SetUIElementsActive(textAmount, true);
                textAmount.text = consumable.amount.ToString();

                SetUIElementsActive(textAmountMax, true);
                textAmountMax.text = "/ " + consumable.data.amountMax.ToString();
            }
            else
            {
                SetUIElementsActive(textAmount, false);
                SetUIElementsActive(textAmountMax, false);
            }
        }

        private void SetUIElementsActive(Component uiElement, bool isActive)
        {
            if (uiElement != null && uiElement.gameObject.activeSelf != isActive)
            {
                uiElement.gameObject.SetActive(isActive);
            }
        }

        #endregion
    }
}