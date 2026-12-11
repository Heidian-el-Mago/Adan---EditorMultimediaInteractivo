using UnityEngine;

public class MoveState : BaseBuildState
{
    public override void EnterState(GameManager manager)
    {
        Debug.Log("Move");
    }
    public override void UpdateState(GameManager manager) { }
    public override void ExitState(GameManager manager) { }
}