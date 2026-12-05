using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class InteractText : MonoBehaviour
    {
        public TextMeshProUGUI text;
        public static InteractText inst;
        public Image[] imgBack = new Image[0];
        public float alphaBack = 0.8f;
        private void Awake()
        {
            inst = this;
            text.gameObject.SetActive(true);
            SetAlpha(0);
        }
        public void SetAlpha(float a)
        {
            text.color = Utils.ChangeAlpha(text.color, a);
            foreach (Image img in imgBack)
            {
                img.color = Utils.ChangeAlpha(img.color, a * alphaBack);
            }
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
                        SetAlpha(0);
                    }
                    else
                    {
                        SetAlpha(1 - time / timeMaxHide);
                    }
                    break;
                case Mode.ShowAnimation:
                    time += Time.deltaTime;
                    if (inst.time >= timeMaxShow)
                    {
                        mode = Mode.Show;
                        SetAlpha(1);
                        text.color = Utils.ChangeAlpha(text.color, 1);
                    }
                    else
                    {
                        SetAlpha(time / timeMaxShow);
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