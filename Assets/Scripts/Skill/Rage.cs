using UnityEngine;

namespace SkillActions
{
    public class Rage : SkillAction
    {
        public override SkillAction Construct()
        => new Rage();
        public override void Action()
        {
            Debug.Log("Rage Action");
        }
        public Rage()
        {
            name = "Rage";
        }
    }
}