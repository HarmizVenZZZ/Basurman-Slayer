using UnityEngine;

public class InteractableAltar : Interactable
{
    public SpriteRenderer spriteBuff;
    public PhysMaskInteractable physMask;
    public AudioSource audioInteract;
    public ParticleSystem particles;
    public string statusEffectId;
    public override void Interact()
    {
        particles.gameObject.SetActive(true);
        particles.Play();
        audioInteract.Play();
        PlayerStats.Instance.effects.Add(StatusEffect.Create(statusEffectId));
        // Deactivate
        spriteBuff.gameObject.SetActive(false);
        physMask.gameObject.SetActive(false);
        Disable();
    }
}
