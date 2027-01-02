using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class EnemyController : Entity, IPhysUnit
{
    public EnemyEvent onDeath = new EnemyEvent();
    public static Vector3 scaleFlipLeft = new Vector3(-1, 1, 1);
    public static Vector3 scaleFlipRight = new Vector3(1, 1, 1);
    public string debugStateName;
    public Vector3 startPosition;
    public SpriteSortContainer spriteSortContainer;
    public SpriteSortContainer GetSpriteSortContainer() => spriteSortContainer;
    public PhysMaskUnit physMask;
    public SoundCollector sounds;
    public Transform flipTargetTransform;
    public EnemyHealthbar healthbar;
    public EnemyAnimator animator;
    public EnemyAggression aggression;
    public NavMeshAgent agent;
    // Data
    [System.NonSerialized] public EnemyAI.EnemyCombatAI combatAI;
    [System.NonSerialized] public EnemyAI.EnemyMoveAI moveAI;
    [System.NonSerialized] public EnemyData data;
    //
    public string enemyDataId;
    public EnemyStats stats;
    // Abilities
    EnemyAbility[] abilities = new EnemyAbility[0];
    Coroutine castRoutine;
    void TickAbilities()
    {
        if (state is EnemyStates.Death) return;

        for (int i = 0; i < abilities.Length; i++)
            abilities[i].cooldownLeft = Mathf.Max(0f, abilities[i].cooldownLeft - Time.deltaTime);

        if (state is EnemyStates.Cast) return;
        if (state is EnemyStates.Attack) return;   // не перебиваем обычную атаку

        EnemyAbility pick = PickAbility();
        if (pick == null) return;

        ChangeState(new EnemyStates.Cast(this));
        castRoutine = StartCoroutine(CastRoutine(pick));
    }

    EnemyAbility PickAbility()
    {
        float total = 0f;
        for (int i = 0; i < abilities.Length; i++)
            if (Usable(abilities[i])) total += Mathf.Max(0f, abilities[i].weight);
        if (total <= 0f) return null;

        float roll = Random.value * total;
        for (int i = 0; i < abilities.Length; i++)
        {
            EnemyAbility a = abilities[i];
            if (!Usable(a)) continue;
            roll -= Mathf.Max(0f, a.weight);
            if (roll <= 0f) return a;
        }
        return null;
    }

    bool Usable(EnemyAbility a)
    {
        if (!a.CanCast()) return false;
        if (a.requiresAggression && (aggression == null || !aggression.IsAgressive()))
            return false;
        return true;
    }

    IEnumerator CastRoutine(EnemyAbility a)
    {
        yield return a.Run();
        castRoutine = null;
        if (state is EnemyStates.Cast)
            ChangeState(new EnemyStates.FollowPlayer(this));
    }

    public void InterruptCast()
    {
        if (castRoutine != null) 
        { 
            StopCoroutine(castRoutine); 
            castRoutine = null; 
        }
    }
    //
    public void Start()
    {
        ChangeState(new EnemyStates.Idle(this));
        startPosition = transform.position;
        physMask.host = this;
        stats.onHealthZero.AddListener(Kill);
        stats.host = this;
        EnemyData.ApplyToEnemy(this, enemyDataId);
        //
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }
    void Update()
    {
        state.Process();
        TickAbilities();
        if (state is not EnemyStates.Death)
        {
            stats.Process();
        }
    }
    // AI State
    public EnemyState state;
    public void ChangeState(EnemyState state)
    {
        if (this.state == state) return;
        //
        debugStateName = state.ToString();
        if (this.state != null)
        {
            this.state.OnRemove();
        }
        this.state = state;
        state.OnApply();
    }
    public void Kill()
    {
        if (state is EnemyStates.Death) return;
        aggression.StopAgression();
        ChangeState(new EnemyStates.Death(this));
        onDeath.Invoke(this);
    }
    // Utils
    public bool IsCloseEnoughTo(Transform transform, float dist)
        => IsCloseEnoughTo(transform.position, dist);
    public bool IsCloseEnoughTo(Vector3 position, float dist)
        => Vector3.Distance(position, GetPosition()) <= dist;
    public Vector3 GetPosition()
        => transform.position;
    public float GetDistanceToPlayer()
        => Vector3.Distance(PlayerController.GetPosition(), GetPosition());
    public static EnemyController Spawn(Vector3 position, string enemyId)
    {
        EnemyData data = EnemyData.GetById(enemyId);
        if (data == null)
        {
            Debug.Log($"Spawn error! Enemy ID: [{enemyId}]");
            return null;
        }
        EnemyController enemy = Instantiate<EnemyController>(DataLoader.inst.enemies[enemyId]); 
        enemy.abilities = EnemyAbility.Build(data != null ? data.abilitiesJson : null, enemy);

        enemy.transform.position = position;
        if (RoomController.Instance.roomActive) enemy.transform.SetParent(RoomController.Instance.roomActive.transform);
        return enemy;
    }
    public static EnemyController Spawn(Vector2 position, string enemyId)
        => Spawn(
            Utils.Vector3FromVector2(position),
            enemyId
            );
}
