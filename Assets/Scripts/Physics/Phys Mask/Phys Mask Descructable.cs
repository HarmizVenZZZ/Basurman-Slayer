using UnityEngine;

public class PhysMaskDescructable : MonoBehaviour
{
    public Destructable host;
    private void OnCollisionEnter(Collision collision)
    {
        PhysMaskProjectile phys = collision.collider.gameObject.GetComponent<PhysMaskProjectile>();
        if (phys
            && phys.physTarget == PhysMaskType.Enemy
            && !phys.projectile.hasHit)
        {
            phys.projectile.hasHit = true;
            host.Destruct();
            Destroy(phys.projectile.gameObject);
        }
    }
}
