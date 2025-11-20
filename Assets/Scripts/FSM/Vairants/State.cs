using UnityEngine;

public class State
{
    protected Handler handler;
    protected StateMachine machine;

    public State(Handler handler,StateMachine machine)
    {
        this.handler = handler;
        this.machine = machine;
    }
    public virtual void EnterState() { }
    public virtual void ExitState() { }
    public virtual void Update() { }


}
