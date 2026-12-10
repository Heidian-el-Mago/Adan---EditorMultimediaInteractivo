using UnityEngine;

public abstract class BaseBuildState
{
    public abstract void EnterState(GameManager manager);
    public abstract void UpdateState(GameManager manager);
    public abstract void ExitState(GameManager manager);
}
