using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MoveState : BaseBuildState
{
    Transform grabbed;
    Collider[] grabbedColliders;

    public override void EnterState(GameManager manager)
    {
        grabbed = null;

    }

    public override void UpdateState(GameManager manager)
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            manager.PlaySfx(manager.BackSound);
            manager.SwitchState(manager.IdleState);
            return;
        }

        var ray = manager.MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        // 1. Agarrar: al pulsar el clic sobre un mueble
        if (grabbed == null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject())
        {
            if (Physics.Raycast(ray, out var hit, 200f) &&
                !hit.collider.CompareTag("Indestructible"))
            {
                grabbed = hit.collider.transform.root;

                // Sin colliders mientras se arrastra, para que el raycast
                // al suelo no golpee al propio objeto agarrado
                grabbedColliders = grabbed.GetComponentsInChildren<Collider>();
                foreach (var c in grabbedColliders) c.enabled = false;
            }
        }

        // 2. Arrastrar: mientras se mantiene pulsado
        if (grabbed != null && Mouse.current.leftButton.isPressed)
        {
            if (Physics.Raycast(ray, out var groundHit, 200f, manager.GroundMask))
                grabbed.position = groundHit.point;
        }

        // 3. Soltar: al levantar el clic
        if (grabbed != null && Mouse.current.leftButton.wasReleasedThisFrame)
            Release();
            
            
    }

    public override void ExitState(GameManager manager)
    {
        Release();   // por si sales (Back, Escape) con algo agarrado
    }

    void Release()
    {
        if (grabbed != null && grabbedColliders != null)
        {
            foreach (var c in grabbedColliders)
                if (c != null) c.enabled = true;
        }
        grabbed = null;
        grabbedColliders = null;
    }
}