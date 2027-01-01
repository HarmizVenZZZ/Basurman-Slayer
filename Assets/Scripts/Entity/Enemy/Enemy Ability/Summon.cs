using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace EnemyAbilities
{
    public class Summon : EnemyAbility
    {
        public string minionId;
        public string linkEffectId = "eff.summon.link";
        public int maxMinions = 2;
        public int maxPerCast = 2;
        public float spawnRadius = 1.8f;
        public float betweenSpawns = 0.25f;
        public bool showTelegraph = true;
        public string sound;

        static readonly Color MarkColor = new Color(0.78f, 0.80f, 0.88f, 0.55f);

        readonly List<Vector3> points = new List<Vector3>();
        //readonly List<CastTelegraph> marks = new List<CastTelegraph>();
        int pending;

        public override string GetNameForContainer() => "Summon";
        protected override EnemyAbility Create() => new Summon();

        public override void Configure(AbilityContainer c)
        {
            base.Configure(c);
            float[] a = c.arguments ?? new float[0];
            if (a.Length > 6) maxMinions = Mathf.Max(1, (int)a[6]);
            if (a.Length > 7) spawnRadius = a[7];
            if (a.Length > 8) betweenSpawns = a[8];
            if (a.Length > 9) maxPerCast = Mathf.Max(1, (int)a[9]);
            if (a.Length > 10) showTelegraph = a[10] > 0.5f;

            if (c.texts != null && c.texts.Length > 0) minionId = c.texts[0];
            if (c.texts != null && c.texts.Length > 1) sound = c.texts[1];
            if (c.texts != null && c.texts.Length > 2) linkEffectId = c.texts[2];
        }

        StatusActions.SummonLink Link()
        {
            if (host == null) return null;
            StatusEffectContainer c = host.stats.effects;
            for (int i = 0; i < c.Count; i++)
            {
                StatusEffect e = c.Get(i);
                if (e == null || e.data.id != linkEffectId) continue;
                if (e.actionsApply == null) continue;
                foreach (StatusActionApply a in e.actionsApply)
                    if (a is StatusActions.SummonLink link) return link;
            }
            return null;
        }

        StatusActions.SummonLink EnsureLink()
        {
            StatusActions.SummonLink l = Link();
            if (l != null) return l;
            host.stats.effects.Add(linkEffectId);
            return Link();
        }

        public override bool CanCast()
        {
            if (cooldownLeft > 0f) return false;
            if (host == null || !host.stats.IsAlive()) return false;
            StatusActions.SummonLink l = Link();
            return l == null || l.Living < maxMinions;
        }
        public override bool requiresAggression => false;
        protected override float ExecuteDuration
            => Mathf.Max(0.1f, pending * betweenSpawns);

        protected override void OnWindup()
        {
            points.Clear();
            ClearMarks();

            StatusActions.SummonLink l = EnsureLink();
            int missing = l != null ? maxMinions - l.Living : maxMinions;
            pending = Mathf.Clamp(missing, 0, maxPerCast);

            for (int i = 0; i < pending; i++)
            {
                Vector3 p = PickPoint(i, pending);
                points.Add(p);
                if (showTelegraph)
                {
                    //CastTelegraph t = CastTelegraph.Circle(p, 0.55f, windupResolved, MarkColor);
                    //if (t != null) marks.Add(t);
                }
            }
        }

        Vector3 PickPoint(int index, int count)
        {
            float step = 360f / Mathf.Max(1, count);
            float angle = step * index + Random.Range(-25f, 25f);
            Vector3 dir = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
            Vector3 raw = host.GetPosition() + dir * spawnRadius;

            NavMeshHit hit;
            return NavMesh.SamplePosition(raw, out hit, 2f, NavMesh.AllAreas)
                ? hit.position : host.GetPosition();
        }

        public override IEnumerator Execute()
        {
            ClearMarks();
            if (!string.IsNullOrEmpty(sound))
                Sound.Play3D(sound, 0.5f, host.GetPosition());

            StatusActions.SummonLink l = Link(); 
            for (int i = 0; i < points.Count; i++)
            {
                if (!Alive()) yield break;
                if (l.Living >= maxMinions) break;

                EnemyController m = EnemyController.Spawn(points[i], minionId);
                if (m != null) l.Register(m);
                else Debug.Log($"<Summon>: не удалось создать [{minionId}]");

                yield return null;                       // кадр на Start() и привязку ссылок

                if (!Alive()) yield break;
                if (m != null && m.aggression != null && m.state is not EnemyStates.Death)
                    m.aggression.BecomeAggressive();

                yield return Wait(betweenSpawns);
            }
            points.Clear();
        }

        void ClearMarks()
        {
            //for (int i = 0; i < marks.Count; i++)
            //    if (marks[i] != null) marks[i].Cancel();
            //marks.Clear();
        }
    }
}