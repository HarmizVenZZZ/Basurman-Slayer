using UnityEngine;

public class InteractController : MonoBehaviour
{
    private void Update()
    {
        if (!PlayerController.isControllable) return;
        if (Input.GetKeyDown(KeyCode.E))
        {
            Interactable.TryInteract();
        }
    }
}
