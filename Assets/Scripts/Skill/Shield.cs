using UnityEngine;

namespace SkillActions
{
    public class Shield : SkillAction
    {
        public override SkillAction Construct()
        => new Shield();
        public override void Action()
        {
            Debug.Log("Shield action");
        }
        public Shield()
        {
            name = "Shield";
        }
    }
}