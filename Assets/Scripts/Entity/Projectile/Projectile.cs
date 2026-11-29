using TMPro;
using UnityEngine;

public class Projectile : MonoBehaviour
{

    [Header("Components")]
    public ProjectileAnimator animator;
    public PhysMaskProjectile physMask;


    [Header("Stats")]
    public float speed;
    public float lifeTime;
    public float damage = 1f;


    [Header("State")]
    public Vector3 direction;
    public bool hasHit = false;

    private const float SPAWN_HEIGHT_OFFSET = 0.5f;
    private const float SPRITE_ROTATION_TILT_X = 45f;

    private void Update()
    {
        lifeTime -= Time.deltaTime;
        if (lifeTime <= 0f)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += direction * speed * Time.deltaTime;
    }
    public void OnHitTarget(PhysMaskUnit targetPhys)
    {
        if (hasHit || targetPhys?.host == null) return;
        hasHit = true;
        //
        switch (targetPhys.host)
        {
            case EnemyController enemy:
                if (enemy.state is not EnemyStates.Death)
                {
                    enemy.animator.animator.Play("Hited");
                    enemy.sounds.PlayImpact();

                    if (!enemy.aggression.IsAgressive())
                    {
                        enemy.aggression.BecomeAggressive();
                    }
                    enemy.stats.DealDamage(damage);
                    if (enemy.stats.IsAlive())
                    {
                        FloatText.CreateDamageText(enemy.transform.position, damage);
                    }
                    else
                    {
                        FloatText.CreateXpText(enemy.transform.position, enemy.stats.rewardXp);
                    }
                }
                break;

            case PlayerController player:
                player.sounds.PlayImpact();
                player.animator.Play("Hited");
                PlayerStats.Instance.DealDamage(damage);
                FloatText.CreateDamageText(player.transform.position, damage);
                break;

            default:
                // Если попали в нечто другое (например, декорацию), можно добавить логику здесь
                break;
        }

        Destroy(gameObject);
    }
    public static Projectile Create(Vector3 position, float speed, float dist, Vector3 direction, PhysMaskType physTarget, ProjectileID id)
    {
        Projectile prj = Instantiate(DataLoader.inst.projectiles[(int)id]);
        prj.transform.position = Utils.Vector3WithoutY(position) + new Vector3(0, SPAWN_HEIGHT_OFFSET, 0);
        prj.speed = speed;
        prj.lifeTime = dist / speed;
        prj.direction = direction.normalized;
        prj.animator.Rotate(prj.direction);
        prj.physMask.physTarget = physTarget;
        return prj;
    }
}
