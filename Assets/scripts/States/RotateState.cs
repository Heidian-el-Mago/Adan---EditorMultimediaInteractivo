using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RotateState : BaseBuildState
{
    Transform selected;

    public override void EnterState(GameManager manager)
    {
        selected = null;
    }

    public override void UpdateState(GameManager manager)
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            manager.SwitchState(manager.IdleState);
            return;
        }

        // Si el objeto seleccionado fue destruido, limpiar
        if (selected == null) selected = null;

        // Clic izquierdo: seleccionar / deseleccionar
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            !EventSystem.current.IsPointerOverGameObject())
        {
            var ray = manager.MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Transform clicked = null;

            if (Physics.Raycast(ray, out var hit, 200f) &&
                !hit.collider.CompareTag("Indestructible"))
            {
                clicked = hit.collider.transform.root;
            }

            // Mismo objeto, o clic en el suelo -> deseleccionar. Otro objeto -> seleccionarlo.
            selected = (clicked == selected) ? null : clicked;
        }

        // Clic derecho: girar 90 grados el seleccionado
        if (selected != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            selected.Rotate(0f, 90f, 0f, Space.World);   // eje vertical
            // Si de verdad quieres el eje Z: selected.Rotate(0f, 0f, 90f, Space.World);
        }
    }

    public override void ExitState(GameManager manager)
    {
        selected = null;
    }
}