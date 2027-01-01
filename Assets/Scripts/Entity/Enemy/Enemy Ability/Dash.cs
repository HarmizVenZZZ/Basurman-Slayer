using System.Collections;
using UnityEngine;

namespace EnemyAbilities
{
    public class Dash : EnemyAbility
    {
        public float dashSpeed = 14f;
        public float dashDistance = 6f;
        public float damageMultiplier = 1.6f;
        public float hitRadius = 0.7f;
        public bool stopOnHit = false;
        public bool showTelegraph = true;
        public string sound;
        protected override float ExecuteDuration
    => dashDistance / Mathf.Max(0.1f, dashSpeed);
        Vector3 aimDir;

        public override string GetNameForContainer() => "Dash";
        protected override EnemyAbility Create() => new Dash();

        public override void Configure(AbilityContainer c)
        {
            base.Configure(c);

            float[] a = c.arguments ?? new float[0];
            if (a.Length > 6) dashSpeed = a[6];
            if (a.Length > 7) dashDistance = a[7];
            if (a.Length > 8) damageMultiplier = a[8];
            if (a.Length > 9) hitRadius = a[9];
            if (a.Length > 10) stopOnHit = a[10] > 0.5f;
            if (a.Length > 11) showTelegraph = a[11] > 0.5f;

            if (c.texts != null && c.texts.Length > 0) sound = c.texts[0];
        }

        protected override void OnWindup()
        {
            aimDir = PlayerController.GetPosition() - host.GetPosition();
            aimDir.y = 0f;
            aimDir = aimDir.sqrMagnitude > 0.001f ? aimDir.normalized : Vector3.forward;

            //if (showTelegraph)
            //    CastTelegraph.Line(
            //        host.GetPosition(), aimDir, dashDistance, hitRadius * 2f,
            //        windupResolved, new Color(1f, 0.35f, 0.2f, 0.65f));
        }

        public override IEnumerator Execute()
        {
            if (!string.IsNullOrEmpty(sound))
                Sound.Play3D(sound, 0.5f, host.GetPosition());

            host.moveAI.FlipToPosition(host.GetPosition() + aimDir);
            host.agent.ResetPath();
            host.agent.isStopped = false;

            var stats = host.combatAI != null ? host.combatAI.stats : null;
            bool hit = false;
            float flight = dashDistance / Mathf.Max(0.1f, dashSpeed);
            float t = 0f, stuck = 0f;

            while (t < flight)
            {
                if (!Alive()) yield break;
                t += Time.deltaTime;

                Vector3 before = host.GetPosition();
                host.agent.Move(aimDir * dashSpeed * Time.deltaTime);
                float moved = (host.GetPosition() - before).magnitude;

                if (moved < dashSpeed * Time.deltaTime * 0.25f) stuck += Time.deltaTime;
                else stuck = 0f;
                if (stuck > 0.12f) break;

                if (!hit && host.IsCloseEnoughTo(PlayerController.GetPosition(), hitRadius))
                {
                    hit = true;

                    int raw = stats != null
                        ? Mathf.Max(Random.Range(stats.damageMin, stats.damageMax + 1), 1)
                        : 1;
                    raw = Mathf.Max(1, Mathf.RoundToInt(raw * damageMultiplier));

                    float dealt = CombatResolver.Hit(host.stats, PlayerStats.Instance, raw);
                    FloatText.CreateDamageText(PlayerController.GetPosition(), dealt);
                    PlayerController.Instance.sounds.PlayImpact();
                    PlayerController.Instance.animator.Play("Hited");

                    if (stopOnHit) break;
                }
                yield return null;
            }

            host.agent.ResetPath();
        }
    }
}