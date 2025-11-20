using UnityEngine;

public class IdleState : State
{
    public IdleState(Handler handler, StateMachine machine) : base(handler, machine)
    {

    }
    public override void EnterState()
    {
        base.EnterState();
        handler.stateMachine.ChangeState(handler.movingState);
    }

    public override void ExitState() 
    {
        base.ExitState();
    }

    public override void Update()
    {
        base.Update();
    }
}
