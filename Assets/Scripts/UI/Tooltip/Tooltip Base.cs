using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TooltipBase : MonoBehaviour
    {
        public RectTransform rectTransform;
        public bool isVisible = false;
        public void Hide()
        {
            isVisible = false;
            gameObject.SetActive(false);
        }
        public void Show()
        {
            isVisible = true;
            gameObject.SetActive(true);
        }

    }
}