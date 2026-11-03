using UnityEngine;

public class Projectile : MonoBehaviour
{

    [Header("Components")]
    public SpriteRenderer sprite;
    public PhysMaskProjectile physMask;


    [Header("Stats")]
    public float speed;
    public float lifeTime;
    public float damage = 1f;


    [Header("State")]
    public Vector3 direction;
    public bool hasHit = false;

    private const float SPAWN_HEIGHT_OFFSET = 0.5f;
    private const float FLOAT_TEXT_HEIGHT_OFFSET = 0.4f;
    private const float SPRITE_ROTATION_TILT_X = 30f;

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

        bool targetIsAlive = true;

        switch (targetPhys.host)
        {
            case EnemyController enemy:
                if (enemy.state is EnemyStates.Death)
                {
                    targetIsAlive = false;
                }
                else
                {
                    enemy.animator.animator.Play("Hited");
                    enemy.sounds.PlayImpact();

                    if (!enemy.aggression.IsAgressive())
                    {
                        enemy.aggression.BecomeAggressive();
                    }

                    enemy.stats.DealDamage(damage);
                }
                break;

            case PlayerController player:
                player.sounds.PlayImpact();
                player.animator.Play("Hited");
                PlayerStats.Instance.DealDamage(damage);
                break;

            default:
                // Если попали в нечто другое (например, декорацию), можно добавить логику здесь
                break;
        }

        if (targetIsAlive)
        {
            hasHit = true;
            ShowDamageText(targetPhys.transform.position);
            Destroy(gameObject);
        }
    }
    public void UpdateSpriteRotation()
    {
        Vector2 dir2D = Utils.Vector2FromVector3(direction);
        Quaternion targetRotation = Quaternion.FromToRotation(Vector3.right, dir2D);
        Vector3 euler = targetRotation.eulerAngles;

        sprite.transform.rotation = Quaternion.Euler(SPRITE_ROTATION_TILT_X, euler.y, euler.z);

    }
    public static Projectile Create(Vector3 position, float speed, float dist, Vector3 direction, PhysMaskType physTarget, ProjectileID id)
    {
        Projectile prj = Instantiate(DataLoader.inst.projectiles[(int)id]);
        prj.transform.position = Utils.Vector3WithoutY(position) + new Vector3(0, SPAWN_HEIGHT_OFFSET, 0);
        prj.speed = speed;
        prj.lifeTime = dist / speed;
        prj.direction = direction.normalized;
        prj.UpdateSpriteRotation();
        prj.physMask.physTarget = physTarget;
        return prj;
    }
    private void ShowDamageText(Vector3 targetPosition)
    {
        var ep = EnemyParameteres.inst;
        Vector3 textPos = targetPosition + new Vector3(0f, FLOAT_TEXT_HEIGHT_OFFSET, 0f);

        FloatText.Create(
            textPos,
            ep.fTextSpeed,
            ep.fTextTime,
            ep.fTextSizeAdd,
            $"- {damage}" // Интерполяция строк чище, чем конкатенация
        );
    }
}
