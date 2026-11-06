using System.Collections.Generic;
using UnityEngine;

public class PhysMaskArea : MonoBehaviour
{
    public PhysMaskType physTarget = PhysMaskType.Any;
    public List<PhysMaskUnit> units = new List<PhysMaskUnit>();
    public readonly EventUnit onUnitEnter = new EventUnit();
    public readonly EventUnit onUnitLeave = new EventUnit();
    private void OnCollisionEnter(Collision collision)
    {
        PhysMaskUnit phys = collision.collider.gameObject.GetComponent<PhysMaskUnit>();
        if (phys)
        {
            bool maskIsValid = false;
            switch (physTarget)
            {
                case PhysMaskType.Noone:
                    break;
                case PhysMaskType.Player:
                case PhysMaskType.Enemy:
                    maskIsValid = (physTarget == phys.physType);
                    break;
                case PhysMaskType.Any:
                    maskIsValid = true;
                    break;
            }
            if (maskIsValid)
            {
                Debug.Log("Enter");
                units.Add(phys);
                onUnitEnter.Invoke(phys.host);
            }
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        PhysMaskUnit phys = collision.collider.gameObject.GetComponent<PhysMaskUnit>();
        if (phys)
        {
            if (units.Remove(phys))
            {
                Debug.Log("Leave");
                onUnitLeave.Invoke(phys.host);
            }
        }
    }
}
