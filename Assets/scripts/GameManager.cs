using UnityEngine;

public class GameManager : MonoBehaviour
{
    IGameState currentState;

    void Start()
    {
        ChangeState(new IdleState());
    }

    void Update()
    {
        currentState?.Execute(this);
    }

    public void ChangeState(IGameState newState)
    {
        currentState?.Exit(this);
        currentState = newState;
        currentState.Enter(this);
    }
}