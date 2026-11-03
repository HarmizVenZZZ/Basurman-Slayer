using UnityEngine;

public class EnemyAggression : MonoBehaviour
{
    public SpriteRenderer spriteAggro;
    public SpriteRenderer spriteCancel;
    public float distanceAggro = 1;
    public float distanceCancel = 1;
    public float timer;
    public bool canBeAggressive = true;
    public bool canCancelAggroByRange = true;
    public EnemyController enemyController;
    private void OnValidate()
    {
        spriteAggro.gameObject.SetActive(canBeAggressive);
        spriteCancel.gameObject.SetActive(canBeAggressive && canCancelAggroByRange);
        spriteAggro.transform.localScale = new Vector3(distanceAggro, distanceAggro, distanceAggro) * 2f;
        spriteCancel.transform.localScale = new Vector3(distanceCancel, distanceCancel, distanceCancel) * 2f;
    }
    public bool TestAggro()
    {
        if (canBeAggressive
            && PlayerController.IsExists()
            && enemyController.GetDistanceToPlayer() < distanceAggro)
        {
            timer += Time.deltaTime;
            if (timer >= EnemyParameteres.inst.aggroTimerMax)
            {
                timer = 0;
                return true;
            }
        }
        else
        {
            timer = 0;
        }
        return false;
    }
    public void BecomeAggressive()
    {
        enemyController.ChangeState(new EnemyStates.FollowPlayer(enemyController));
    }
    public bool IsAgressive()
    {
        return enemyController
            && enemyController.stats.IsAlive()
            && (enemyController.state is EnemyStates.FollowPlayer
            || enemyController.state is EnemyStates.Attack);
    }
}
