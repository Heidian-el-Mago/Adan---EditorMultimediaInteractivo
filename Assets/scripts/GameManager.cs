using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    BaseBuildState currentState;
    public IdleState IdleState = new IdleState();
    public BuildState BuildState = new BuildState();
    public DeleteState DeleteState = new DeleteState();
    public MoveState MoveState = new MoveState();
    public PlacingState PlacingState = new PlacingState();
    public RotateState RotateState = new RotateState();

    public event Action<BaseBuildState> StateChanged;

    void Start()
    {
        currentState = IdleState;
        currentState.EnterState(this);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(BaseBuildState state)
    {
        currentState?.ExitState(this);
        currentState = state;
        state.EnterState(this);
        StateChanged?.Invoke(state);
    }
}