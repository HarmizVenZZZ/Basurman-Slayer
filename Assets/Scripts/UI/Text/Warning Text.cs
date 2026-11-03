using TMPro;
using UnityEngine;

namespace UI
{
    public class WarningText : MonoBehaviour
    {
        public static WarningText inst;
        public TextMeshProUGUI text;
        public float timer = 0;
        public float animMulti = 1;
        public Color colorOn = Color.red;
        public Color colorOff = Color.clear;
        public State state = 0;
        public enum State
        { 
            Off,
            Flash,
            Ending
        }
        public float[] stateTimer = new float[]
            { 
                0,
                1,
                1
            };
        private void Start()
        {
            inst = this;
            text.gameObject.SetActive(true);
            text.color = colorOff;
        }
        private void Update()
        {
            if (state != State.Off)
            {
                timer += Time.deltaTime;
                float timerMax = stateTimer[(int)state];
                Color color = Color.clear;
                switch (state)
                {
                    case State.Flash:
                        color = Color.Lerp(Color.Lerp( colorOff, colorOn, 0.5f), colorOn, Mathf.Sin((1 - timer / timerMax) * animMulti * Mathf.PI));
                        break;
                    case State.Ending:
                        color = Color.Lerp(colorOff, colorOn, 1 - timer / timerMax);
                        break;
                }
                text.color = color;
                if (timer > timerMax)
                {
                    switch (state)
                    {
                        case State.Flash:
                            state = State.Ending;
                            break;
                        case State.Ending:
                            state = State.Off;
                            break;
                    }
                    timer = 0;
                }
            }
        }
        public static void ShowMessage(string message)
        {
            inst.text.text = message;
            inst.timer = 0;
            inst.state = State.Flash;
            Sound.Play("Sounds/UI/Error", 1);
        }
    }
}