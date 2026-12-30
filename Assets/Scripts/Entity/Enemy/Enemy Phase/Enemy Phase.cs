using System;
using UnityEngine;

[Serializable] 
public class EnemyPhase
{
    public string name;
    [Range(0f, 1f)] public float healthBelow = 1f;
    public AbilityContainer[] abilities;
    public string[] effectsOnEnter;
    public float moveSpeedMultiplier = 1f;
}