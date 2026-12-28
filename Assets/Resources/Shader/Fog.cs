using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class AtmosphereFog : MonoBehaviour
{
    public Camera cam;
    public float height = 0.05f;
    public Vector2 scrollSpeed = new Vector2(0.012f, 0.007f);
    public float worldScale = 0.15f;
    [Range(0f, 1f)] public float density = 0.5f;
    public Color tint = new Color(0.72f, 0.76f, 0.82f, 0.35f);
    [Range(0.02f, 0.49f)] public float edgeFade = 0.22f;

    [Tooltip("Насколько квад больше видимого пятна обзора")]
    public float margin = 0.6f;
    public float maxDistance = 200f;

    public int sortingOrder = 5000;
    public string sortingLayer = "Default";

    Material mat;
    static readonly Vector2[] Corners =
    {
        new Vector2(0f, 0f), new Vector2(1f, 0f),
        new Vector2(0f, 1f), new Vector2(1f, 1f)
    };

    static readonly int TintId = Shader.PropertyToID("_Tint");
    static readonly int SpeedId = Shader.PropertyToID("_Speed");
    static readonly int ScaleId = Shader.PropertyToID("_Scale");
    static readonly int DensityId = Shader.PropertyToID("_Density");
    static readonly int EdgeId = Shader.PropertyToID("_EdgeFade");

    void Awake()
    {
        if (cam == null) cam = Camera.main;

        MeshRenderer r = GetComponent<MeshRenderer>();
        mat = new Material(r.sharedMaterial);
        r.material = mat;
        r.sortingLayerName = sortingLayer;
        r.sortingOrder = sortingOrder;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
    }

    void LateUpdate()
    {
        if (cam == null) return;

        transform.rotation = Quaternion.Euler(90f, 0f, 0f);

        float limit = Mathf.Min(maxDistance, cam.farClipPlane * 0.9f);
        Plane plane = new Plane(Vector3.up, new Vector3(0f, height, 0f));

        Vector3 min = new Vector3(float.MaxValue, height, float.MaxValue);
        Vector3 max = new Vector3(float.MinValue, height, float.MinValue);

        for (int i = 0; i < Corners.Length; i++)
        {
            Ray ray = cam.ViewportPointToRay(new Vector3(Corners[i].x, Corners[i].y, 0f));
            Vector3 p;
            if (plane.Raycast(ray, out float dist) && dist > 0f && dist < limit)
            {
                p = ray.GetPoint(dist);
            }
            else
            {
                p = ray.GetPoint(limit);
                p.y = height;
            }
            min = Vector3.Min(min, p);
            max = Vector3.Max(max, p);
        }

        Vector3 center = (min + max) * 0.5f;
        Vector3 size = max - min;

        float w = Mathf.Max(size.x, 1f) * (1f + margin);
        float d = Mathf.Max(size.z, 1f) * (1f + margin);

        transform.position = new Vector3(center.x, height, center.z);
        transform.localScale = new Vector3(w, d, 1f);

        mat.SetColor(TintId, tint);
        mat.SetVector(SpeedId, new Vector4(scrollSpeed.x, scrollSpeed.y, 0f, 0f));
        mat.SetFloat(ScaleId, worldScale);
        mat.SetFloat(DensityId, density);
        mat.SetFloat(EdgeId, edgeFade);
    }

    void OnDestroy()
    {
        if (mat != null) Destroy(mat);
    }
}