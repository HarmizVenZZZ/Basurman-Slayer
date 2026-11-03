using UnityEngine;

public class PhysMaskLoot : MonoBehaviour
{
    public LootBag lootBag;
    public void OnCollisionEnter(Collision collision)
    {
        PhysMaskPlayer phys = collision.collider.gameObject.GetComponent<PhysMaskPlayer>();
        if (phys)
        {
            UI.LootController.AddBag(lootBag);
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        PhysMaskPlayer phys = collision.collider.gameObject.GetComponent<PhysMaskPlayer>();
        if (phys)
        {
            UI.LootController.RemoveBag(lootBag);
        }
    }
}
