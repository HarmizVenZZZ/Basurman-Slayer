using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBrain : MonoBehaviour
{
    public EnemyController host;
    public bool interruptBasicAttack = true;

    EnemyAbility[] abilities = new EnemyAbility[0];
    Coroutine running;

    void Awake()
    {
        if (host == null) host = GetComponent<EnemyController>();
    }

    void Start()
    {
        if (host.data != null) SetLoadout(host.data.abilitiesJson);
    }

    public void SetLoadout(AbilityContainer[] set)
    {
        Interrupt();
        abilities = EnemyAbility.Build(set, host);
    }

    public void Interrupt()
    {
        if (running != null) { StopCoroutine(running); running = null; }
    }

    void Update()
    {
        if (host == null || host.state is EnemyStates.Death) return;

        for (int i = 0; i < abilities.Length; i++)
            abilities[i].cooldownLeft = Mathf.Max(0f, abilities[i].cooldownLeft - Time.deltaTime);

        if (host.state is EnemyStates.Cast) return;
        if (!interruptBasicAttack && host.state is EnemyStates.Attack) return;
        if (host.aggression == null || !host.aggression.IsAgressive()) return;

        EnemyAbility pick = Pick();
        if (pick == null) return;

        host.ChangeState(new EnemyStates.Cast(host));
        running = StartCoroutine(CastRoutine(pick));
    }

    EnemyAbility Pick()
    {
        float total = 0f;
        for (int i = 0; i < abilities.Length; i++)
            if (abilities[i].CanCast()) total += Mathf.Max(0f, abilities[i].weight);
        if (total <= 0f) return null;

        float roll = Random.value * total;
        for (int i = 0; i < abilities.Length; i++)
        {
            EnemyAbility a = abilities[i];
            if (!a.CanCast()) continue;
            roll -= Mathf.Max(0f, a.weight);
            if (roll <= 0f) return a;
        }
        return null;
    }

    IEnumerator CastRoutine(EnemyAbility a)
    {
        yield return a.Run();
        running = null;
        if (host.state is EnemyStates.Cast)
            host.ChangeState(new EnemyStates.FollowPlayer(host));
    }
}