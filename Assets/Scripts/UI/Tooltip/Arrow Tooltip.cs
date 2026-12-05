using UnityEngine;

namespace UI
{
    public class ArrowTooltip : MonoBehaviour
    {
        public SpriteRenderer sprite;
        public float timeMax = 1;
        float time = 0;
        public Vector3 offset = Vector3.zero;
        public Vector3 range = Vector3.up;
        public Vector3 size = Vector3.one;
        public float sizeAdd = -0.2f;
        // Update is called once per frame
        void Update()
        {
            time = Mathf.Repeat(time + Time.deltaTime, timeMax);
            float prop = Mathf.Sin(time / timeMax * Mathf.PI);
            sprite.transform.position = transform.position + offset + range * prop;
            sprite.transform.localScale = size + prop * new Vector3(sizeAdd, sizeAdd, sizeAdd);
        }
    }
}
