using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

namespace UI
{
    /// <summary>
    /// Базовый класс для любого слота в интерфейсе.
    /// Задачи: отображение иконки, отслеживание изменений, показ подсказок, обработка ввода.
    /// </summary>
    public class SlotBase : MonoBehaviour
    {
        // Безопасное статическое свойство вместо публичного поля
        public static SlotBase MouseSlot { get; private set; }

        [Header("UI Elements")]
        public TextMeshProUGUI textTier;
        public TextMeshProUGUI textAmount;
        public TextMeshProUGUI textAmountMax;
        public Image itemIcon;
        public Image black;
        public Image slotTypeIcon;

        [Header("Data")]
        public ItemSlot slot;

        [Header("Events")]
        public GUIClickController clicker;

        private Item itemAmountTrack;

        private void Awake()
        {
            if (clicker == null)
            {
                Debug.LogWarning($"GUIClickController не назначен на {gameObject.name}", this);
                return;
            }

            clicker.onEnter.AddListener(OnEnterMouse);
            clicker.onLeave.AddListener(OnLeaveMouse);
            clicker.onLeftPressed.AddListener(OnLeftPressed);
            clicker.onLeftReleased.AddListener(OnLeftReleased);
            clicker.onRightPressed.AddListener(OnRightPressed);
        }

        #region Mouse Interaction

        public virtual void OnEnterMouse()
        {
            MouseSlot = this;
            if (slot?.item != null)
            {
                TooltipController.ShowTooltipItem(slot);
            }
        }

        public virtual void OnLeaveMouse()
        {
            // Сбрасываем MouseSlot только если он указывает на этот слот
            if (MouseSlot == this)
            {
                MouseSlot = null;
            }

            if (slot?.item != null)
            {
                TooltipController.HideTooltips();
            }
        }

        private void OnLeftPressed()
        {
            // Guard Clause: если ничего не тащим и в слоте что-то есть
            if (DraggingSlotController.Instance != null && DraggingSlotController.Instance.activeInventorySlot != null)
                return;

            if (slot?.item == null) return;

            if (Input.GetKey(KeyCode.LeftShift))
            {
                HandleShiftClickTransfer();
            }
            else
            {
                EnableDragging();
                Sound.Play("Sounds/Item/Touch 1", 1f);
            }
        }

        private void OnLeftReleased()
        {
            // Оставлено для будущей логики или наследников
        }

        public virtual void OnRightPressed()
        {
            if (slot?.item == null) return;

            ItemData data = slot.item.data;

            if (data is ItemDataEquip)
            {
                Sound.Play(data.soundPlace, data.soundPlaceVolume);
            }
            else if (data is ItemDataUsable usableData && data.IsUsable())
            {
                Sound.Play(usableData.soundInteract, usableData.soundInteractVolume);
            }

            slot.InteractItem();
        }

        #endregion

        #region Shift-Click Logic

        private void HandleShiftClickTransfer()
        {
            Inventory targetInventory = GetTargetInventoryForShiftClick();
            if (targetInventory == null) return;

            ItemData itemData = slot.item.data;
            bool actionTaken = false;

            // 1. Попытка сложить расходники в стаки
            if (slot.item is ItemConsumable consumable)
            {
                while (consumable.amount > 0)
                {
                    ItemSlot stackSlot = targetInventory.FindSlotForConsumeStacks(consumable);
                    if (stackSlot != null)
                    {
                        stackSlot.StackConsumable(consumable);
                        actionTaken = true;
                    }
                    else
                    {
                        break; // Больше нет места для стакинга
                    }
                }
            }

            // 2. Если предмет остался (не расходник или не влез в стаки), ищем свободный слот
            if (actionTaken == false && slot.item != null)
            {
                ItemSlot swapSlot = targetInventory.FindSlotForItem(slot.item);
                if (swapSlot != null)
                {
                    slot.SwapItems(swapSlot);
                    actionTaken = true;
                }
            }

            // 3. Воспроизводим звук только если действие успешно совершено
            if (actionTaken)
            {
                Sound.Play(itemData.soundPlace, itemData.soundPlaceVolume);
            }
        }

        private Inventory GetTargetInventoryForShiftClick()
        {
            if (this is SlotLoot)
            {
                return PlayerInventory.inst?.inventory;
            }

            if (this is SlotBackpack)
            {
                return LootController.inst?.GetCurrentBag()?.inventory;
            }

            return null;
        }

        #endregion

        #region Dragging

        public void EnableDragging()
        {
            if (black != null) black.gameObject.SetActive(true);
            DraggingSlotController.SetItemSlot(this);
        }

        public void DisableDragging()
        {
            if (black != null) black.gameObject.SetActive(false);
            DraggingSlotController.Clear();
        }

        #endregion

        #region Slot Tracking & UI Updates

        public virtual void StartTrackSlot(ItemSlot target)
        {
            StopTrackSlot(); // Гарантируем чистое состояние перед новой привязкой

            slot = target;
            slot.onChange.AddListener(OnSlotUpdate);

            // Подписываемся на изменение количества у предмета
            if (slot.item != null)
            {
                itemAmountTrack = slot.item;
                itemAmountTrack.onAmountUpdate.AddListener(OnAmountUpdate);
            }

            UpdateInformation();
        }

        public virtual void StopTrackSlot()
        {
            if (slot != null)
            {
                slot.onChange.RemoveListener(OnSlotUpdate);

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
            StopTrackSlot();
        }

        public virtual void OnSlotUpdate()
        {
            // При смене предмета в слоте, переподписываемся на события нового предмета
            if (itemAmountTrack != null)
            {
                itemAmountTrack.onAmountUpdate.RemoveListener(OnAmountUpdate);
                itemAmountTrack = null;
            }

            UpdateInformation();

            if (slot?.item != null)
            {
                itemAmountTrack = slot.item;
                itemAmountTrack.onAmountUpdate.AddListener(OnAmountUpdate);
            }
        }

        private void UpdateInformation()
        {
            if (slot?.item == null)
            {
                // Слот пуст
                SetUIElementsActive(itemIcon, false);
                SetUIElementsActive(textAmount, false);
                SetUIElementsActive(textTier, false);
                SetUIElementsActive(slotTypeIcon, true);
            }
            else
            {
                // Слот занят
                SetUIElementsActive(slotTypeIcon, false);
                SetUIElementsActive(itemIcon, true);
                itemIcon.sprite = slot.item.data.GetIcon();

                SetUIElementsActive(textTier, true);
                textTier.text = slot.item.data.tier;
                textTier.color = ItemTooltip.GetRarityColor( ItemTooltip.GetEffectiveRarity(slot.item));

                OnAmountUpdate(); // Обновляем текст количества сразу
            }
        }

        private void OnAmountUpdate()
        {
            if (slot?.item == null) return;

            if (slot.item.amount > 1 && slot.item is ItemConsumable consumable)
            {
                SetUIElementsActive(textAmount, true);
                textAmount.text = consumable.amount.ToString();

                SetUIElementsActive(textAmountMax, true);
                textAmountMax.text = "/ " + slot.item.data.amountMax.ToString();
            }
            else
            {
                SetUIElementsActive(textAmount, false);
                SetUIElementsActive(textAmountMax, false);
            }
        }

        // Вспомогательный метод для безопасного включения/выключения UI элементов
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