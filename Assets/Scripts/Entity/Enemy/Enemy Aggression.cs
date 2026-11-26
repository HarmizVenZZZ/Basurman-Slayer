using TMPro;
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
    public bool isAgressiveNow = false;
    // Slot
    private int mySlotIndex = -1;
    private float slotCheckCooldown = 0.25f;
    private float lastSlotCheckTime;
    public void RequestSlot()
    {
        if (mySlotIndex == -1)
        {
            float outerRingRadius = enemyController.combatAI.stats.attackDistanceStart + 1.2f;
            int chaserIndex = EnemyAttackManager.inst.GetChaserIndex(enemyController);
            if (chaserIndex == -1) chaserIndex = 0;
        }

        lastSlotCheckTime = Time.time;
        mySlotIndex = EnemyAttackManager.inst.RequestSlot(enemyController);
    }
    public Vector3 GetSlotPosition()
    { 
        return EnemyAttackManager.inst.GetSlotWorldPosition(
                    PlayerController.GetPosition(),
                    mySlotIndex,
                    EnemyAttackManager.DIST_RING
                );
    }
    public bool SlotTimeIsUp()
    {
        return mySlotIndex == -1 || Time.time - lastSlotCheckTime > slotCheckCooldown;
    }
    //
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
        if (isAgressiveNow) return;
        //
        enemyController.ChangeState(new EnemyStates.FollowPlayer(enemyController));
        EnemyAttackManager.inst.RegisterChaser(enemyController);
        RequestSlot();
        isAgressiveNow = true;
    }
    public void StopAgression()
    {
        if (!isAgressiveNow) return;
        isAgressiveNow = false;
        enemyController.ChangeState(new EnemyStates.Idle(enemyController));
        EnemyAttackManager.inst.ReleaseSlot(enemyController);
        EnemyAttackManager.inst.UnregisterChaser(enemyController);
    }
    public bool IsAgressive()
    {
        return enemyController
            && isAgressiveNow;
    }
}
