using UnityEngine;
using UnityEngine.Events;
namespace UI
{
    public class ShopController : MonoBehaviour
    {
        public static ShopController inst;
        public UnityEvent onShopClose = new UnityEvent();
        public UnityEvent onShopOpen = new UnityEvent();
        public GameObject objShop;
        public AudioSource soundOpen;
        public AudioSource soundClose;
        public ShopSlotBuy[] slotsBuy;
        public ShopSlotSell[] slotsSell;
        private void Start()
        {
            inst = this;
            HideWithoutSound();
        }
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Hide();
            }
        }
        //
        public Inventory inventoryBuy;
        public Inventory inventorySell;
        //
        public static void SetInventory(Inventory invBuy, Inventory invSell)
        {
            inst.inventoryBuy = invBuy;
            inst.inventorySell = invSell;

            inst.Clear();
            for (int i = 0; i < inst.inventoryBuy.size; i++)
            {
                inst.slotsBuy[i].StartListenSlot(invBuy.slots[i]);
                inst.slotsSell[i].StartListenSlot(invSell.slots[i]);
            }
        }
        public void SortSellInventory()
        {
            for (int i = 0; i < inventorySell.size - 1; i++)
            {
                if (inventorySell.slots[i].item == null)
                {
                    if (i < inventorySell.size + 1
                        && inventorySell.slots[i + 1].item != null)
                    {
                        inventorySell.slots[i].SwapItems(inventorySell.slots[i + 1]);
                    }
                }
            }
        }
        public void Clear()
        {
            foreach (ShopSlotSell slot in slotsSell)
            {
                slot.StopListenSlot();
            }
            foreach (ShopSlotBuy slot in slotsBuy)
            {
                slot.StopListenSlot();
            }
        }
        public static void Show()
        {
            PlayerController.isControllable = false;
            inst.soundOpen.Play();
            inst.objShop.SetActive(true);
            inst.onShopOpen.Invoke();
        }
        public static void Hide()
        {
            PlayerController.isControllable = true;
            if (DraggingSlotController.Instance.activeShopSlot != null)
            {
                DraggingSlotController.Instance.activeShopSlot.DisableDragging();
            }
            inst.soundClose.Play();
            HideWithoutSound();
        }
        public void Close()
        {
            Hide();
        }
        public static void HideWithoutSound()
        {
            inst.objShop.SetActive(false);
            inst.onShopClose.Invoke();
        }
        public static void PlaySoundBuy()
        {
            Sound.Play(
                "Sounds/Item/Buy",
                0.5f);
        }
        public static void ShowMessage(string text)
        {
            Sound.Play("Sounds/UI/Error", 1);
            FloatText txt = FloatText.Create();
            txt.text.text = text;
            txt.text.color = Color.red;
            txt.rectTransform.anchoredPosition = CursorController.inst.rectTransform.anchoredPosition;
            txt.lifeTime = 0.5f;
            txt.lifeTimeMax = 0.5f;
        }
        public static void ShowMessageGold()
        {
            ShowMessage("Not enough gold !");
        }
        public static void ShowMessageSlot()
        {
            ShowMessage("Slot is not valid !");
        }
    }
}