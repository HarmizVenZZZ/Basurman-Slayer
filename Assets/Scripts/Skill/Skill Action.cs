using UnityEngine;
using System;
[Serializable]
public class SkillAction
{
    public static SkillAction[] constructors = new SkillAction[] {
        new SkillActions.Wave(),
        new SkillActions.Dash(),
        new SkillActions.Rage(),
        new SkillActions.Shield()
    };
    public enum Id
    { 
        Wave,
        Dash,
        Rage,
        Shield
    }
    public int id;
    public virtual SkillAction Construct() => null;
    public float[] argsFloat;
    public string[] argsString;
    public string name;
    public virtual void Configure() { }
    public static SkillAction Create(int id)
    {
        return constructors[id].Construct();
    }
    public static SkillAction TryCreateFromString(string str)
    {
        foreach (SkillAction constructor in constructors)
        {
            if (constructor.name == str)
            {
                return constructor.Construct();
            }
        }
        Debug.Log($"Error while constructing Skill Action named as: <{str}>");
        return null;
    }
    public static SkillAction GetFromConstructor(SkillAction action)
    {
        SkillAction result = TryCreateFromString(action.name);
        result.argsFloat = action.argsFloat;
        result.argsString = action.argsString;
        result.Configure();
        return result;
    }
    public virtual void Action() { Debug.Log("Action: " + this); }
}
