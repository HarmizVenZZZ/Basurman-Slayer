namespace EnemyStates
{
    public class Cast : EnemyState
    {
        public Cast(EnemyController host) : base(host) { }
        public override void OnApply() { }
        public override void Process() { }
        public override void OnRemove()
        {
            host.moveAI.StopMoving();
        }
    }
}