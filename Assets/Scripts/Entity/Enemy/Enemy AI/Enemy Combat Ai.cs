using System;
using UnityEngine;

namespace EnemyAI
{
    public class EnemyCombatAI
    {
        public EnemyController host;
        public EnemyCombatContainer stats;
        public static EnemyCombatAI CreateByType(EnemyCombatType type)
        {
            switch (type)
            {
                case EnemyCombatType.Melee:
                    return new Combat.Melee();
                case EnemyCombatType.Range:
                    return new Combat.Range();
                case EnemyCombatType.Noone:
                case EnemyCombatType.MeleeDash:
                case EnemyCombatType.MeleeShield:
                case EnemyCombatType.Jump:
                    break;

            }
            return new EnemyCombatAI();
        }
        public static EnemyCombatAI CreateByContainer(EnemyCombatContainer container)
        {
            EnemyCombatAI combat = CreateByType(container.combatType);
            //
            combat.stats = container;
            //
            return combat;
        }
        public float attackClipLength;
        public void UpdateAttackClipLength()
        {
            if (host.animator.animator.runtimeAnimatorController is AnimatorOverrideController)
            {
                AnimatorOverrideController overrideController = host.animator.animator.runtimeAnimatorController as AnimatorOverrideController;
                AnimationClip currentClip = overrideController["Attack"];
                attackClipLength = currentClip.length;
            }
            else
            {
                AnimationClip[] clips = host.animator.animator.runtimeAnimatorController.animationClips;
                for (int i = 0; i < clips.Length; i++)
                {
                    if (clips[i].name == "Attack")
                    {
                        attackClipLength = clips[i].length;
                    }
                }
            }
        }
        public virtual void ApplyOnEnemy(EnemyController enemy)
        { 
            
        }
        public virtual void RemoveFromEnemy(EnemyController enemy)
        { 
            
        }
    }
}