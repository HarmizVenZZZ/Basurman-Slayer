using System.Collections.Generic;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    public static List<Interactable> interactables = new List<Interactable>();
    public void Enable()
    {
        interactables.Add(this);
        OnInteractEnable();
        if (interactables.Count == 1)
        {
            UI.InteractText.Show();
        }
    }
    public void Disable()
    {
        OnInteractDisable();
        interactables.Remove(this);
        if (interactables.Count == 0)
        {
            UI.InteractText.Hide();
        }
    }
    public virtual void Interact()
    { 
        
    }
    public static void TryInteract()
    {
        if (interactables.Count > 0)
        {
            interactables[0].Interact();
        }
    }
    public virtual void OnInteractDisable() { }
    public virtual void OnInteractEnable() { }
    private void OnDestroy()
    {
        Disable();
    }
}
