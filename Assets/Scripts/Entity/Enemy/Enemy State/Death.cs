using UnityEngine;

namespace EnemyStates
{
    public class Death : EnemyState
    {
        public override void OnApply()
        {
            host.animator.SetAnimation(EnemyAnimator.State.Death);
            host.healthbar.Hide();
            host.sounds.soundsDeath.Play();
            host.physMask.gameObject.SetActive(false);
            host.agent.enabled = false;
            PlayerStats.Instance.xp.AddXp(host.stats.rewardXp);
            LootBag bag = LootBag.TryToCreateDrop(host);
            if (bag)
            {
                bag.dropSound.Play();
            }
        }
        public Death(EnemyController host) : base(host) { }
    }
}