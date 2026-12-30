using UnityEngine;

public class EnemyAnimator : MonoBehaviour
{
    public enum State
    {
        Noone,
        Idle,
        Walk,
        Attack,
        Death,
        Dead
    }
    public Animator animator;
    public AnimationEventCollector events;
    public State state;
    public void SetAnimation(State state)
    {
        if (state != this.state)
        {
            this.state = state;
            animator.Play(GetAnimationStateString(state), 0, EnemyParameteres.inst.animNormTime);
        }
    }
    public static string GetAnimationStateString(State state)
    {
        switch (state)
        {
            case State.Attack:
                return "Attack";
            case State.Idle:
                return "Idle";
            case State.Walk:
                return "Walk";
            case State.Death:
                return "Death";
            case State.Dead:
                return "Dead";
            case State.Noone:
                break;
        }
        return "";
    }
    public void PlayCustom(string stateName)
    {
        state = State.Noone;          // чтобы следующий SetAnimation точно сработал
        animator.Play(stateName, 0, 0f);
    }
}
