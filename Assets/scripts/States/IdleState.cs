using UnityEngine;

public class IdleState : BaseBuildState
{
    public override void EnterState(GameManager manager)
    {
        Debug.Log("Idle");
    }
    public override void UpdateState(GameManager manager) { }
    public override void ExitState(GameManager manager)
    {
        manager.PlaySfx(manager.ClickSound);
    }
}
