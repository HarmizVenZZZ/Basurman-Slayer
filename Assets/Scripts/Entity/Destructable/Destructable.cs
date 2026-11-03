using CartoonFX;
using UnityEngine;

// Objects which can be destroyed by projectiles of player

public class Destructable : MonoBehaviour
{
    public ParticleSystem particle;
    public AudioSource soundDestroy;
    public PhysMaskDescructable physMask;
    public SpriteRenderer spriteRenderer;
    public Sprite spriteDestroyed;
    public virtual void Destruct()
    {
        spriteRenderer.sprite = spriteDestroyed;
        physMask.gameObject.SetActive(false);
        soundDestroy.Play();
        particle.gameObject.SetActive(true);
    }
}
