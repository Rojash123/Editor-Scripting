using UnityEngine;

public class StateMachine
{
    public State currentState;

    public void InitializeState(State state)
    {
        currentState = state;
        currentState.EnterState();
    }

    public void ChangeState(State state)
    {
        currentState.ExitState();
        currentState = state;
        currentState.EnterState();
    }
}
