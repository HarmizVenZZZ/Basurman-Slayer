using UnityEngine;

public class PhysMaskInteractable : MonoBehaviour
{
    public Interactable interactable;
    private void OnCollisionEnter(Collision collision)
    {
        PhysMaskPlayer phys = collision.collider.gameObject.GetComponent<PhysMaskPlayer>();
        if (phys)
        {
            interactable.Enable();
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        PhysMaskPlayer phys = collision.collider.gameObject.GetComponent<PhysMaskPlayer>();
        if (phys)
        {
            interactable.Disable();
        }
    }
}
