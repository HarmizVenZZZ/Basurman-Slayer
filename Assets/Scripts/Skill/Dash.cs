using UnityEngine;

namespace SkillActions
{
    public class Dash : SkillAction
    {
        public override SkillAction Construct()
        => new Dash();
        float distance;
        float speed;
        public override void Action()
        {
            Vector3 pos = PlayerController.GetPosition();
            Vector3 dir = Utils.Vector3WithoutY( MouseController.position) - pos;
            PlayerController.Instance.agent.Move(dir.normalized * distance);
        }
        public Dash()
        { 
            name = "Dash"; 
        }
        public override void Configure()
        {
            distance = argsFloat[0];
            speed = argsFloat[1];
        }
    }
}