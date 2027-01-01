using System.Collections.Generic;

namespace StatusActions
{
    public class SummonLink : StatusActionApply
    {
        readonly List<EnemyController> minions = new List<EnemyController>();

        public override string GetNameForContainer() => "Summon Link";
        public override StatusAction Construct() => new SummonLink();
        public override string GetDescription() => "";

        public int Living
        {
            get
            {
                for (int i = minions.Count - 1; i >= 0; i--)
                    if (minions[i] == null || minions[i].state is EnemyStates.Death)
                        minions.RemoveAt(i);
                return minions.Count;
            }
        }

        public void Register(EnemyController m)
        {
            if (m != null && !minions.Contains(m)) minions.Add(m);
        }

        public override void Apply() { }
        public override void Cancel() => KillAll();
        public override void OnHostDeath() => KillAll();

        void KillAll()
        {
            for (int i = 0; i < minions.Count; i++)
            {
                EnemyController m = minions[i];
                if (m != null && m.state is not EnemyStates.Death)
                    m.stats.DealDamage(99999f, true);
            }
            minions.Clear();
        }
    }
}