
using UnityEngine;

public class EnemyPhases : MonoBehaviour
{
    public EnemyController host;
    //public EnemyBrain brain;
    public EnemyPhase[] phases;

    int current = -1;
    float appliedSpeedDelta;

    void Awake()
    {
        if (host == null) host = GetComponent<EnemyController>();
        //if (brain == null) brain = GetComponent<EnemyBrain>();
    }

    void Update()
    {
        if (host == null || host.state is EnemyStates.Death) return;
        if (phases == null || phases.Length == 0) return;

        float ratio = host.stats.health / Mathf.Max(1f, host.stats.healthMax);
        int want = 0;
        for (int i = 0; i < phases.Length; i++)
            if (ratio <= phases[i].healthBelow) want = i;

        if (want == current) return;
        Enter(want);
    }

    void Enter(int index)
    {
        current = index;
        EnemyPhase p = phases[index];

        //if (brain != null)
        {
            //brain.Interrupt();
            //brain.SetLoadout(p.abilities);
        }

        host.stats.moveSpeed.modifier -= appliedSpeedDelta;
        appliedSpeedDelta = p.moveSpeedMultiplier - 1f;
        host.stats.moveSpeed.modifier += appliedSpeedDelta;

        if (p.effectsOnEnter != null)
            foreach (string id in p.effectsOnEnter)
                if (!string.IsNullOrEmpty(id)) host.stats.effects.Add(id);

        if (host.state is EnemyStates.Cast)
            host.ChangeState(new EnemyStates.FollowPlayer(host));
    }
}