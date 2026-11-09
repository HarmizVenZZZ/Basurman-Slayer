using CartoonFX;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class LevelUpNotification : MonoBehaviour
    {
        /*
            Цветов должно быть трое:
            1. прозрачный при начале анимации
            2. полноцветный, в который должны окрашиваться элементы для появления.
            3. опять прозрачный.
         */
        public static LevelUpNotification inst;
        public const int STATE_APPEAR = 0;
        public const int STATE_DISAPPEAR = 1;
        public bool animate = false;
        public int currentState = 0;
        public Color[] colorsText;
        public Color[] colorsImage;
        public float[] sizesText;
        public float[] sizesImage;
        public float time = 0;
        public float[] timeMax;
        public AudioSource sound;
        public TextMeshProUGUI text;
        public Image image;
        public RectTransform anchor;
        private void Start()
        {
            inst = this;
            Hide();
        }
        private void Update()
        {
            if (animate)
            {
                Animate();
            }
        }
        public void StartAnimation()
        {
            animate = true;
            Show();
            text.color = colorsText[0];
            text.rectTransform.localScale = new Vector2(sizesText[0], sizesText[0]);
            image.color = colorsImage[0];
            image.rectTransform.localScale = new Vector2(sizesText[0], sizesText[0]);
            time = 0;
            sound.Play();
            currentState = 0;
            PlayerController.Instance.particlesLevel.gameObject.SetActive(true);
            PlayerController.Instance.particlesLevel.Play();
        }
        public Vector2 GetSizeOfTextByState(int state)
        {
            return new Vector2(sizesText[state], sizesText[state]);
        }
        public Vector2 GetSizeOfImageByState(int state)
        {
            return new Vector2(sizesImage[state], sizesImage[state]);
        }
        void Animate()
        {
            time += Time.deltaTime;
            float prop = time / timeMax[currentState];
            text.color = Color.Lerp(colorsText[currentState], colorsText[currentState+1], prop);
            image.color = Color.Lerp(colorsImage[currentState], colorsImage[currentState + 1], prop);
            text.rectTransform.localScale =
                Vector2.Lerp(
                    GetSizeOfTextByState(currentState),
                    GetSizeOfTextByState(currentState + 1),
                    prop
                    );
            image.rectTransform.localScale =
                Vector2.Lerp(
                    GetSizeOfImageByState(currentState),
                    GetSizeOfImageByState(currentState + 1),
                    prop
                    );
            if (time >= timeMax[currentState])
            {
                time = 0;
                currentState++;
                if (currentState == 2)
                {
                    PlayerController.Instance.particlesLevel.Stop();
                    animate = false;
                }
                else
                { 
                    
                }
            }
        }
        public void Hide()
        {
            anchor.gameObject.SetActive(false);
        }
        public void Show()
        {
            anchor.gameObject.SetActive(true);
        }
    }
}