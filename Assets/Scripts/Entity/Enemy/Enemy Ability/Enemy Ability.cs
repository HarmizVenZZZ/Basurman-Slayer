using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class EnemyAbility
{
    public const int CAST_SLOTS = 5;

    public EnemyController host;
    public int castSlot;

    [Header("Timing")]
    public float windup = 0.5f;
    public float recover = 0.3f;
    public float cooldown = 5f;

    [Header("Selection")]
    public float weight = 100f;
    public float minRange = 0f;
    public float maxRange = 8f;
    public bool stopMoving = true;

    public float cooldownLeft;
    protected float windupResolved;

    public string WindupState => "CastWindup" + castSlot;
    public string ExecuteState => "CastExecute" + castSlot;
    public string RecoverState => "CastRecover" + castSlot;

    // --- фабрика ---
    static readonly List<EnemyAbility> prototypes = new List<EnemyAbility>
    {
        new EnemyAbilities.Dash(),
        new EnemyAbilities.Summon(),
    };

    public abstract string GetNameForContainer();
    protected abstract EnemyAbility Create();
    public abstract IEnumerator Execute();

    public virtual void Configure(AbilityContainer c)
    {
        castSlot = Mathf.Clamp(c.castSlot, 0, CAST_SLOTS - 1);

        float[] a = c.arguments ?? new float[0];
        if (a.Length > 0) cooldown = a[0];
        if (a.Length > 1) windup = a[1];
        if (a.Length > 2) recover = a[2];
        if (a.Length > 3) minRange = a[3];
        if (a.Length > 4) maxRange = a[4];
        if (a.Length > 5) weight = a[5];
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

    // --- условия ---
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
    public virtual bool requiresAggression => true;
    protected IEnumerator WaitClip(string stateName)
        => Wait(host.animator.GetClipLength(stateName));

    protected virtual void OnWindup() { }
    protected virtual void OnRecover() { }

    // --- таймлайн ---
    public IEnumerator Run()
    {
        cooldownLeft = cooldown;
        if (stopMoving) host.moveAI.StopMoving();
        host.moveAI.FlipToPosition(PlayerController.GetPosition());

        string w = host.animator.ResolveState(WindupState, "Attack");
        string e = host.animator.ResolveState(ExecuteState, w);
        string r = host.animator.ResolveState(RecoverState, "");

        // 1. Подготовка
        windupResolved = windup > 0f ? windup : host.animator.GetClipLength(w);
        host.animator.PlayCustom(w, windupResolved);
        OnWindup();
        yield return Wait(windupResolved);
        if (!Alive()) yield break;

        // 2. Каст
        host.animator.PlayCustom(e, ExecuteDuration);
        yield return Execute();
        if (!Alive()) yield break;

        // 3. Завершение
        OnRecover();
        float rec = recover;
        if (!string.IsNullOrEmpty(r))
        {
            if (rec <= 0f) rec = host.animator.GetClipLength(r);
            host.animator.PlayCustom(r, rec);
        }
        else
        {
            host.animator.SetAnimation(EnemyAnimator.State.Idle);
        }
        yield return Wait(rec);
    }
    protected virtual float ExecuteDuration => 0f;
}