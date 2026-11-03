using UnityEngine;

namespace UI
{
    public class CanvasManager : MonoBehaviour
    {
        public static CanvasManager inst;
        public Canvas canvas;
        public RectTransform rectTransform;
        private void Awake()
        {
            inst = this;
        }
    }
}