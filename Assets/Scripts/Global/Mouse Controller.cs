using UnityEngine;

public class MouseController : MonoBehaviour
{
    public static MouseController inst;
    public LayerMask layer;
    public static Vector3 position;
    public Vector3 add = Vector3.zero;
    private void Awake()
    {
        inst = this;
    }
    private void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, float.MaxValue, layer))
        {
            position = hit.point;
            position.z += position.y;
            position += add;
        }
        else Debug.Log("Mouse Controller: WARNING! No mouse raycast!!!");
        transform.position = position;
    }
}
