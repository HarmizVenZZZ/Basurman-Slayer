using System.Collections.Generic;
using UnityEngine;

public class VendorController : Interactable
{
    public PhysMaskInteractable physMask;
    public Animator animator;
    [Header("Audio")]
    public AudioSource audioInteract;
    public AudioSource audioEnable;
    public AudioSource audioDisable;
    public AudioSource audioBuyExit;
    List<AudioSource> sounds;

    [Header("Inventory")]
    public Inventory inventoryBuy = new Inventory(14);
    public Inventory inventorySell = new Inventory(14);
    public string[] itemsBuyInit = new string[0];
    private void Start()
    {
        sounds = new List<AudioSource> { 
            audioInteract,
            audioEnable,
            audioDisable,
            audioBuyExit
        };
        foreach (string id in itemsBuyInit)
        {
            inventoryBuy.AddItem(Item.Create(id));
        }
    }
    void StopAllSounds()
    {
        foreach (AudioSource sound in sounds)
        {
            sound.Stop();
        }
    }
    public override void OnInteractEnable()
    {
        StopAllSounds();
        audioEnable.Play();
        animator.Play("Come In", 0);
    }
    public override void OnInteractDisable()
    {
        StopAllSounds();
        audioDisable.Play();
        animator.Play("Come Out", 0);
    }
    public override void Interact()
    {
        StopAllSounds();
        audioInteract.Play();
        UI.ShopController.inst.onShopClose.AddListener(OnShopClose);
        UI.ShopController.SetInventory(inventoryBuy, inventorySell);
        UI.ShopController.Show();
    }
    void OnShopClose()
    {
        StopAllSounds();
        audioBuyExit.Play();
        UI.ShopController.inst.onShopClose.RemoveListener(OnShopClose);
    }
}
