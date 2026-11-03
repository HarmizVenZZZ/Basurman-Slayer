using UnityEngine;

public class CursorController : MonoBehaviour
{
    public static CursorController inst;
    private void Awake()
    {
        inst = this;
    }
    public Canvas parentCanvas;
    public RectTransform rectTransform;
    void LateUpdate()
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentCanvas.transform as RectTransform,
            Input.mousePosition,
            parentCanvas.worldCamera, 
            out localPoint
        );
        rectTransform.anchoredPosition = localPoint;
    }
}
