using TMPro;
using UnityEngine;

namespace UI
{
    public class FloatText : MonoBehaviour
    {
        public TextMeshProUGUI text;
        public RectTransform rectTransform;
        public float lifeTime = 0;
        public float lifeTimeMax = 0;
        static FloatText prefab;
        private void Update()
        {
            lifeTime -= Time.deltaTime;
            text.color = Utils.ChangeAlpha(text.color, lifeTime / lifeTimeMax);
            if (lifeTime <= 0) Destroy(gameObject);
        }
        public static FloatText Create()
        {
            if (!prefab) prefab = Resources.Load<FloatText>("Prefabs/UI/Float Text");
            FloatText text = Instantiate<FloatText>(prefab);
            text.transform.SetParent(CanvasManager.inst.transform);
            text.transform.localScale = new Vector3(1, 1, 1);
            return text;
        }
    }
}