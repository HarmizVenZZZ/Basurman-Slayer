using UnityEngine;

public class PhysMaskProjectile : MonoBehaviour
{
    public Projectile projectile;
    public PhysMaskUnit physMaskHost;
    public PhysMaskType physTarget;
    private void OnCollisionEnter(Collision collision)
    {
        PhysMaskUnit phys = collision.collider.gameObject.GetComponent<PhysMaskUnit>();
        if (phys
            && phys.physType == physTarget)
        {
            projectile.OnHitTarget(phys);
        }
    }
}
