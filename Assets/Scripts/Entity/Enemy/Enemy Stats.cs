using UnityEngine;
using UnityEngine.Events;

public class EnemyStats : EntityStats
{
    public int rewardXp = 1;
    private void Start()
    {
        health = healthMax;
        effects.host = this;
    }
    private void Update()
    {
        
    }
    public void Process()
    {
        effects.ProcessEffects();
        HandleRegeneration();
    }
}
