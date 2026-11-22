using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI
{
    public class TransitionController : MonoBehaviour
    {
        public static TransitionController Instance { get; private set; }
        public static UnityEvent onTransitionEnd = new UnityEvent();
        public enum Mode
        { 
            Idle,
            TransitionStart,
            TransitionEnd
            
        }
        public Mode mode = Mode.Idle;
        public Image imgTransition;
        void Start()
        { 
            Instance = this;
        }
        public float time = 0;
        public float timeMax = 1;
        void WorkByMode()
        {
            if (mode == Mode.Idle) return;
            time += Time.deltaTime;
            
            float a = time / timeMax;
            if (mode == Mode.TransitionEnd)
            {
                a = 1f - a;
            }
            SetAlpha(a);
            if (time >= timeMax)
            {
                time = 0;
                mode = Mode.Idle;
                onTransitionEnd.Invoke();
            }
        }
        void Update()
        {
            WorkByMode();
        }
        public static void SetAlpha(float a) {
            Instance.imgTransition.color = Utils.ChangeAlpha(Instance.imgTransition.color, a);
        }
        public static void SetMode(Mode mode, float time, float timeMax)
        {
            if (!Instance) return;
            if (mode == Instance.mode) return;
            Instance.mode = mode;
            Instance.time = time;
            Instance.timeMax = timeMax;
        }
    }
}