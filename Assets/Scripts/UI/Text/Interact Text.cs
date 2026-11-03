using TMPro;
using UnityEngine;

namespace UI
{
    public class InteractText : MonoBehaviour
    {
        public TextMeshProUGUI text;
        public static InteractText inst;
        private void Awake()
        {
            inst = this;
            text.gameObject.SetActive(true);
            text.color = Utils.ChangeAlpha(text.color, 0);
        }
        public float timeMaxShow = 1;
        public float timeMaxHide = 1;
        public enum Mode
        { 
            Hide,
            HideAnimation,
            Show,
            ShowAnimation
        }
        public float time = 0;
        public Mode mode;
        private void Update()
        {
            switch (mode)
            {
                case Mode.HideAnimation:
                    time += Time.deltaTime;
                    if (inst.time >= timeMaxHide)
                    {
                        mode = Mode.Hide;
                        text.color = Utils.ChangeAlpha(text.color, 0);
                    }
                    else
                    {
                        text.color = Utils.ChangeAlpha(text.color, 1 - time / timeMaxHide);
                    }
                    break;
                case Mode.ShowAnimation:
                    time += Time.deltaTime;
                    if (inst.time >= timeMaxShow)
                    {
                        mode = Mode.Show;
                        text.color = Utils.ChangeAlpha(text.color, 1);
                    }
                    else
                    {
                        text.color = Utils.ChangeAlpha(text.color, time / timeMaxShow);
                    }
                    break;
            }
        }
        public static void Show()
        {
            if (inst)
            {
                switch (inst.mode)
                {
                    case Mode.Hide:
                        inst.mode = Mode.ShowAnimation;
                        inst.time = 0;
                        break;
                    case Mode.HideAnimation:
                        inst.mode = Mode.ShowAnimation;
                        inst.time = 0;
                        break;
                    case Mode.Show:
                        // already visible
                        break;
                    case Mode.ShowAnimation:
                        // already visible
                        break;
                }
            }
        }
        public static void Hide()
        {
            if (inst)
            {
                switch (inst.mode)
                {
                    case Mode.Hide:
                        // already invisible
                        break;
                    case Mode.HideAnimation:
                        // already invisible
                        break;
                    case Mode.Show:
                        inst.mode = Mode.HideAnimation;
                        inst.time = 0;
                        break;
                    case Mode.ShowAnimation:
                        inst.mode = Mode.HideAnimation;
                        inst.time = 0;
                        break;
                }
            }
        }
    }
}