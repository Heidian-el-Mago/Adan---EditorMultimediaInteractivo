using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DeleteState : BaseBuildState
{
    public override void EnterState(GameManager manager) { }

    public override void UpdateState(GameManager manager)
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            manager.SwitchState(manager.IdleState);
            return;
        }

        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        if (EventSystem.current.IsPointerOverGameObject()) return;

        var ray = manager.MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out var hit, 200f))
        {
            Debug.Log("Golpeo: " + hit.collider.name + " | tag: " + hit.collider.tag);            
            if (!hit.collider.CompareTag("Indestructible"))
                Object.Destroy(hit.collider.transform.root.gameObject);
        }
    }

    public override void ExitState(GameManager manager) { }
}