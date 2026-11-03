using UnityEngine;
using static Unity.VisualScripting.Member;

public static class Utils
{
    public static Vector3 Vector3WithoutY(Vector3 vector)
    {
        return new Vector3(vector.x, 0, vector.z);
    }
    public static Vector3 Vector3FromVector2(Vector2 vector)
    {
        return new Vector3(vector.x, 0, vector.y);
    }
    public static Vector2 Vector2FromVector3(Vector3 vector)
    {
        return new Vector2(vector.x, vector.z);
    }
    public static int CycleValue(int value, int max)
    {
        while (value >= max) value -= max;
        return value;
    }
    public static Vector3 GetVector3FromAngle(float angle)
    {
        return new Vector3(Mathf.Sin( angle), 0, Mathf.Cos(angle));
    }
    public static Color ChangeAlpha(Color color, float alpha)
    {
        return new Color(color.r, color.g, color.b, alpha);
    }
    public static string GetColoredString(string text, Color color)
    {
        return "<color=#"+ColorUtility.ToHtmlStringRGBA(color)+">" + text + "</color>";
    }
    public static Vector2 ChangeX(Vector2 source, float x)
    {
        return new Vector2(x, source.y);
    }
    public static Vector3 ChangeX(Vector3 source, float x)
    {
        return new Vector3(x, source.y, source.z);
    }
    public static Vector2 ChangeY(Vector2 source, float y)
    {
        return new Vector2(source.x, y);
    }
    public static Vector3 ChangeY(Vector3 source, float y)
    {
        return new Vector3(source.x, y, source.z);
    }
    public static Vector3 ChangeZ(Vector3 source, float z)
    {
        return new Vector3(source.x, source.y, z);
    }
}