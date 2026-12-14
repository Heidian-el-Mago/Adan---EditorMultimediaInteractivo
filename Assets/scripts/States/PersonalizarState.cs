using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PersonalizarState : BaseBuildState
{
    public Material redMaterial;
    public Material blueMaterial;
    public Material greenMaterial;
    public Material yellowMaterial;

    public GameObject objetoSeleccionado;


    public override void EnterState(GameManager manager)
    {
        Debug.Log("Personalizar");
    }

    public override void UpdateState(GameManager manager)
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            manager.PlaySfx(manager.BackSound);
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
            {
                manager.ChangeColorClick(objetoSeleccionado = hit.collider.transform.root.gameObject);
                manager.PlaySfx(manager.RotateSound);
            }
        }
    }

    public override void ExitState(GameManager manager) 
    {

    }
}