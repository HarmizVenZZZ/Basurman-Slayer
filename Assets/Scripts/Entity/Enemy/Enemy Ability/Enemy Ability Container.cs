using System;

[Serializable]
public class AbilityContainer
{
    public string name;
    public int castSlot;          // 0..4
    public float[] arguments;
    public string[] texts;
}