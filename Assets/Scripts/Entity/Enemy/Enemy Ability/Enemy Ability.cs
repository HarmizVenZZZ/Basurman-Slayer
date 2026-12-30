using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyAbility
{
    public EnemyController host;

    public string animation = "Attack";
    public float windup = 0.5f;
    public float recover = 0.3f;
    public float cooldown = 5f;
    public float weight = 100f;
    public float minRange = 0f;
    public float maxRange = 8f;
    public bool stopMoving = true;

    public float cooldownLeft;

    // --- фабрика, тот же паттерн, что у StatusAction ---
    static readonly List<EnemyAbility> prototypes = new List<EnemyAbility>
    {
        new EnemyAbilities.Dash(),
        // new EnemyAbilities.Summon(),
        // new EnemyAbilities.PoolThrow(),
        // new EnemyAbilities.Nova(),
    };

    public abstract string GetNameForContainer();
    protected abstract EnemyAbility Create();
    public abstract IEnumerator Execute();

    public virtual void Configure(AbilityContainer c)
    {
        float[] a = c.arguments ?? new float[0];
        if (a.Length > 0) cooldown = a[0];
        if (a.Length > 1) windup = a[1];
        if (a.Length > 2) recover = a[2];
        if (a.Length > 3) minRange = a[3];
        if (a.Length > 4) maxRange = a[4];
        if (a.Length > 5) weight = a[5];
        if (c.texts != null && c.texts.Length > 0) animation = c.texts[0];
    }

    public EnemyAbility TryConstruct(AbilityContainer c)
    {
        if (c == null || c.name != GetNameForContainer()) return null;
        EnemyAbility a = Create();
        a.Configure(c);
        return a;
    }

    public static EnemyAbility[] Build(AbilityContainer[] containers, EnemyController host)
    {
        if (containers == null) return new EnemyAbility[0];
        List<EnemyAbility> result = new List<EnemyAbility>();
        foreach (AbilityContainer c in containers)
        {
            EnemyAbility made = null;
            foreach (EnemyAbility p in prototypes)
            {
                made = p.TryConstruct(c);
                if (made != null) break;
            }
            if (made == null) { Debug.Log($"<EnemyAbility>: Fail! Name: {c?.name}"); continue; }
            made.host = host;
            result.Add(made);
        }
        return result.ToArray();
    }

    // --- условия и таймлайн ---
    public virtual bool CanCast()
    {
        if (cooldownLeft > 0f) return false;
        if (!PlayerController.IsExists()) return false;
        float d = host.GetDistanceToPlayer();
        return d >= minRange && d <= maxRange;
    }

    protected bool Alive()
        => host != null && host.state is EnemyStates.Cast && host.stats.IsAlive();

    protected IEnumerator Wait(float t)
    {
        while (t > 0f)
        {
            if (!Alive()) yield break;
            t -= Time.deltaTime;
            yield return null;
        }
    }

    public IEnumerator Run()
    {
        cooldownLeft = cooldown;
        if (stopMoving) host.moveAI.StopMoving();
        host.moveAI.FlipToPosition(PlayerController.GetPosition());
        host.animator.PlayCustom(animation);

        yield return Wait(windup);
        if (!Alive()) yield break;

        yield return Execute();
        if (!Alive()) yield break;

        host.animator.SetAnimation(EnemyAnimator.State.Idle);
        yield return Wait(recover);
    }
}