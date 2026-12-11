using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    BaseBuildState currentState;
    public IdleState IdleState = new IdleState();
    public BuildState BuildState = new BuildState();
    public DeleteState DeleteState = new DeleteState();
    public MoveState MoveState = new MoveState();
    public PlacingState PlacingState = new PlacingState();
    public RotateState RotateState = new RotateState();

    [Header("Colocación")]
    [SerializeField] Camera mainCamera;
    [SerializeField] LayerMask groundMask;
    [SerializeField] Transform placedParent;   // opcional: carpeta donde cuelgan los objetos colocados

    public Camera MainCamera => mainCamera;
    public LayerMask GroundMask => groundMask;
    public PlaceableData SelectedPlaceable { get; set; }

    public event Action<BaseBuildState> StateChanged;

    void Start()
    {
        currentState = IdleState;
        currentState.EnterState(this);
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    public void SwitchState(BaseBuildState state)
    {
        Debug.Log("SwitchState -> " + state.GetType().Name);
        currentState?.ExitState(this);
        currentState = state;
        state.EnterState(this);
        StateChanged?.Invoke(state);
    }
}