using System.Collections.Generic;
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
    Dictionary<string, float> clipLengths;

    public float GetClipLength(string stateName)
    {
        if (string.IsNullOrEmpty(stateName)) return 0f;

        if (clipLengths == null) clipLengths = new Dictionary<string, float>();
        float cached;
        if (clipLengths.TryGetValue(stateName, out cached)) return cached;

        float len = 0f;

        // Override Controller: индексатор берёт имя БАЗОВОГО клипа
        AnimatorOverrideController aoc = animator.runtimeAnimatorController as AnimatorOverrideController;
        if (aoc != null)
        {
            AnimationClip c = aoc[stateName];
            if (c != null) len = c.length;
        }

        if (len <= 0f)
        {
            var ctrl = animator.runtimeAnimatorController;
            if (ctrl != null)
                foreach (AnimationClip c in ctrl.animationClips)
                    if (c.name == stateName) { len = c.length; break; }
        }

        clipLengths[stateName] = len;
        return len;
    }

    public bool HasCastState(string stateName)
        => !string.IsNullOrEmpty(stateName)
        && animator.HasState(0, Animator.StringToHash(stateName));

    public string ResolveState(string want, string fallback)
        => HasCastState(want) ? want : fallback;
    static readonly int CastSpeedId = Animator.StringToHash("CastSpeed");

    public void PlayCustom(string stateName)
        => PlayCustom(stateName, 0f);

    public void PlayCustom(string stateName, float duration)
    {
        if (string.IsNullOrEmpty(stateName)) return;

        float len = GetClipLength(stateName);
        float speed = (duration > 0.001f && len > 0.001f) ? len / duration : 1f;

        animator.SetFloat(CastSpeedId, speed);
        state = State.Noone;
        animator.Play(stateName, 0, 0f);
    }
}
