using System.Collections;
using UnityEngine;

namespace EnemyAbilities
{
    public class Dash : EnemyAbility
    {
        public float dashSpeed = 12f;
        public float dashDistance = 6f;
        public float hitRadius = 0.8f;
        public float damageMultiplier = 1.5f;

        public override string GetNameForContainer() => "Dash";
        protected override EnemyAbility Create() => new Dash();

        public override void Configure(AbilityContainer c)
        {
            base.Configure(c);
            float[] a = c.arguments ?? new float[0];
            if (a.Length > 6) dashSpeed = a[6];
            if (a.Length > 7) dashDistance = a[7];
            if (a.Length > 8) damageMultiplier = a[8];
        }

        public override IEnumerator Execute()
        {
            Vector3 dir = (PlayerController.GetPosition() - host.GetPosition()).normalized;
            host.animator.PlayCustom("DashFly");
            host.agent.ResetPath();
            host.agent.isStopped = false;

            var stats = host.combatAI.stats;
            bool hit = false;
            float t = 0f, flight = dashDistance / Mathf.Max(0.1f, dashSpeed);

            while (t < flight)
            {
                if (!Alive()) yield break;
                t += Time.deltaTime;
                host.agent.Move(dir * dashSpeed * Time.deltaTime);

                if (!hit && host.IsCloseEnoughTo(PlayerController.GetPosition(), hitRadius))
                {
                    hit = true;
                    int raw = Mathf.Max(Random.Range(stats.damageMin, stats.damageMax + 1), 1);
                    raw = Mathf.RoundToInt(raw * damageMultiplier);
                    float dealt = CombatResolver.Hit(host.stats, PlayerStats.Instance, raw);
                    FloatText.CreateDamageText(PlayerController.GetPosition(), dealt);
                    PlayerController.Instance.sounds.PlayImpact();
                    PlayerController.Instance.animator.Play("Hited");
                }
                yield return null;
            }
            host.agent.ResetPath();
        }
    }
}