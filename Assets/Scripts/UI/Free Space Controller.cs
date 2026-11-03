using UnityEngine;

namespace UI
{
    public class FreeSpaceController : MonoBehaviour
    {
        public static FreeSpaceController inst;
        public GUIClickController clicker;
        public bool mouseOn = false;
        private void Awake()
        {
            inst = this;
            clicker.onEnter.AddListener(MouseEnter);
            clicker.onLeave.AddListener(MouseLeave);
            clicker.onLeftPressed.AddListener(MouseLeftClick);
        }
        private void Update()
        {
            LeftClickControl();
        }
        private void MouseEnter()
        {
            mouseOn = true;
        }
        private void MouseLeave()
        {
            mouseOn = false;
        }
        // Left Click on < Free Screen Space >
        bool _mouseLeftClicked = false;
        public bool mouseLeftClicked => _mouseLeftClicked;
        void MouseLeftClick()
        {
            _mouseLeftClicked = true;
        }
        void LeftClickControl()
        {
            if (!Input.GetMouseButton(0))
            {
                _mouseLeftClicked = false;
            }
        }
        public void LeftClickZeroing()
            => _mouseLeftClicked = false;
    }
}