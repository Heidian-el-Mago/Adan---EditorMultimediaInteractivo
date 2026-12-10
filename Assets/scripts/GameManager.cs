using UnityEngine;

public class GameManager : MonoBehaviour
{
    BaseBuildState currentState;
    public IdleState Idle = new IdleState();
    public BuildState Build = new BuildState();
    public DeleteState Delete = new DeleteState();
    public MoveState Move = new MoveState();
    public PlacingState Placing = new PlacingState();
    public RotateState Rotate = new RotateState();

    void Start()
    {
        currentState = Idle;
        currentState.EnterState(this);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(BaseBuildState state)
    {
        currentState = state;
        state.EnterState(this);
    }
}