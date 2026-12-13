using UnityEngine;

public class AreaEffector : MonoBehaviour
{
    public PhysMaskArea physMask;
    public string effectId;
    private void Start()
    {
        physMask.onUnitEnter.AddListener(OnUnitEnter);
        physMask.onUnitLeave.AddListener(OnUnitLeave);
    }
    void OnUnitEnter(IPhysUnit unit)
    {
        if (unit is PlayerController)
        { 
            PlayerController player = (PlayerController)unit;
            player.stats.effects.Add(effectId);
            return;
        }
        if (unit is EnemyController)
        { 
            EnemyController enemy = (EnemyController)unit;
            enemy.stats.effects.Add(effectId);
            return;
        }
    }
    void OnUnitLeave(IPhysUnit unit)
    {
        if (unit is PlayerController)
        {
            PlayerController player = (PlayerController)unit;
            player.stats.effects.Remove(effectId);
            return;
        }
        if (unit is EnemyController)
        {
            EnemyController enemy = (EnemyController)unit;
            enemy.stats.effects.Remove(effectId);
            return;
        }
    }
}
