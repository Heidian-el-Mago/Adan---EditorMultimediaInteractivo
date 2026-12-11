using UnityEngine;

public class RotateState : BaseBuildState
{
    public override void EnterState(GameManager manager)
    {
        Debug.Log("Rotate");
    }
    public override void UpdateState(GameManager manager) { }
    public override void ExitState(GameManager manager) { }
}
