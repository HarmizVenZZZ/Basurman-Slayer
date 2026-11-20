using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class TransitionController : MonoBehaviour
    {
        public static TransitionController Instance { get; private set; }
        public Image imgTransition;
        void Start()
        { 
            Instance = this;
        }
        public static void SetAlpha(float a) {
            Instance.imgTransition.color = Utils.ChangeAlpha(Instance.imgTransition.color, a);
        }
    }
}