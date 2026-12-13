using UnityEngine;

public class InteractableLootChest : Interactable
{
    public SpriteRenderer spriteRenderer;
    public Sprite spriteOpen;
    public AudioSource soundOpen;
    public PhysMaskInteractable physMask;
    public LootBag lootbag;
    public string itemKeyId;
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
        ItemData data = ItemData.GetById(itemKeyId);

        if (data != null)
        {
            Item item = PlayerInventory.inst.inventory.FindItemByData(data);
            canBeOpened = false;
            if (item == null)
            {
                UI.WarningText.ShowMessage("Need a <"+data.name+">!");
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
