using UnityEngine;

public class InteractableWell : Interactable
{
    public SpriteRenderer spriteRenderer;
    public Sprite spriteEmpty;
    public PhysMaskInteractable physMask;
    public AudioSource audioInteract;
    public float healthAdd = 0;
    public float manaAdd = 0;
    public override void Interact()
    {
        if (healthAdd > 0 || manaAdd > 0)
        {
            if (healthAdd > 0) PlayerStats.Instance.health += healthAdd;
            healthAdd = 0;
            if (manaAdd > 0) PlayerStats.Instance.mana += manaAdd;
            manaAdd = 0;
            audioInteract.Play();
        }
        // Deactivate
        spriteRenderer.sprite = spriteEmpty;
        physMask.gameObject.SetActive(false);
        Disable();
    }
}
