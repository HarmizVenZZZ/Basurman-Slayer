using UnityEngine;

public class InteractableLootChest : Interactable
{
    public SpriteRenderer spriteRenderer;
    public Sprite spriteOpen;
    public AudioSource soundOpen;
    public PhysMaskInteractable physMask;
    public LootBag lootbag;
    public ItemID itemKey = ItemID.Null;
    private void Start()
    {
        lootbag.onDestroy.AddListener(OnLootBagDestroy);
    }
    void OnLootBagDestroy()
    {
        Destroy(gameObject);
    }
    public override void Interact()
    {
        bool canBeOpened = true;
        if (itemKey != ItemID.Null)
        {
            Item item = PlayerInventory.inst.inventory.FindItem(itemKey);
            canBeOpened = false;
            if (item == null)
            {
                UI.WarningText.ShowMessage("Need a <"+ItemData.GetById(itemKey).name+">!");
            }
            else
            {
                canBeOpened = true;
                item.amount--;
            }
        }
        if (canBeOpened)
        {
            spriteRenderer.sprite = spriteOpen;
            soundOpen.Play();
            physMask.gameObject.SetActive(false);
            Disable();
            lootbag.gameObject.SetActive(true);
        }
    }
}
