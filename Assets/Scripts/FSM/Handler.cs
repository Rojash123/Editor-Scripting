using UnityEngine;

public class Handler : MonoBehaviour
{
    public StateMachine stateMachine;

    public IdleState idleState;
    public MovingState movingState;

    private void Awake()
    {
        stateMachine = new StateMachine();
        idleState = new IdleState(this, stateMachine);
        movingState = new MovingState(this, stateMachine);
    }

    private void Start()
    {
        stateMachine.InitializeState(idleState);
    }

    private void Update()
    {
        stateMachine.currentState.Update();
    }
}
