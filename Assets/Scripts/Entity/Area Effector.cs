using UnityEngine;

public class AreaEffector : MonoBehaviour
{
    public PhysMaskArea physMask;
    public StatusEffectID effect;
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
            player.stats.effects.Add(effect);
            return;
        }
        if (unit is EnemyController)
        { 
            EnemyController enemy = (EnemyController)unit;
            enemy.stats.effects.Add(effect);
            return;
        }
    }
    void OnUnitLeave(IPhysUnit unit)
    {
        if (unit is PlayerController)
        {
            PlayerController player = (PlayerController)unit;
            player.stats.effects.Remove(effect);
            return;
        }
        if (unit is EnemyController)
        {
            EnemyController enemy = (EnemyController)unit;
            enemy.stats.effects.Remove(effect);
            return;
        }
    }
}
