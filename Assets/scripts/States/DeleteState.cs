using UnityEngine;

public class DeleteState : BaseBuildState
{
    public override void EnterState(GameManager manager)
    {
        Debug.Log("Delete");
    }
    public override void UpdateState(GameManager manager) { }
    public override void ExitState(GameManager manager) { }
}
