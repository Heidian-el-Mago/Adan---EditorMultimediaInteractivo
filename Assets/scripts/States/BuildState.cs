using UnityEngine;

public class BuildState : BaseBuildState
{
    public override void EnterState(GameManager manager)
    {
        Debug.Log("Build");
        
    }
    public override void UpdateState(GameManager manager) { }
    public override void ExitState(GameManager manager) { }
}