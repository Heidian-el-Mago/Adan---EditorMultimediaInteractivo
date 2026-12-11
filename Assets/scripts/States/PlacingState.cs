using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlacingState : BaseBuildState
{
    GameObject ghost;

    public override void EnterState(GameManager manager)
    {
        Debug.Log("1. Entré en PlacingState");
    ghost = null;
    var data = manager.SelectedPlaceable;
    Debug.Log("2. SelectedPlaceable: " + (data == null ? "NULL" : data.name));
    if (data == null) return;

    ghost = Object.Instantiate(data.prefab);
    Debug.Log("3. Fantasma creado: " + ghost.name);

        // Sin colliders, para que el raycast no golpee al propio fantasma
        foreach (var c in ghost.GetComponentsInChildren<Collider>())
            c.enabled = false;
    }

    public override void UpdateState(GameManager manager)
    {
        // Cancelar con Escape
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            manager.SwitchState(manager.IdleState);
            return;
        }

        if (ghost == null) return;

        var ray = manager.MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        bool overUI = EventSystem.current.IsPointerOverGameObject();

        Debug.Log("overUI: " + overUI);

        if (!overUI && Physics.Raycast(ray, out var hit, 200f, manager.GroundMask))
        {
            ghost.SetActive(true);
            ghost.transform.position = hit.point;

            // Colocar con clic izquierdo
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
               Object.Instantiate
               (manager.SelectedPlaceable.prefab,
                ghost.transform.position,
                ghost.transform.rotation);

                manager.SwitchState(manager.BuildState);
                return; //esto te devuelve al modo build tras colocar cada objeto
            }
        }
        else
        {
            ghost.SetActive(false);   // cursor fuera del plano o sobre la UI
        }
    }

    public override void ExitState(GameManager manager)
    {
        if (ghost != null) Object.Destroy(ghost);
        ghost = null;
    }

    Vector3 Snap(Vector3 p, float cell) => new Vector3(
        Mathf.Round(p.x / cell) * cell,
        p.y,
        Mathf.Round(p.z / cell) * cell);
}