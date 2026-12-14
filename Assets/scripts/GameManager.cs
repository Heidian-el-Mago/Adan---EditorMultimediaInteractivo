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
    public PersonalizarState PersonalizarState = new PersonalizarState();

    [Header("Colocación")]
    [SerializeField] Camera mainCamera;
    [SerializeField] LayerMask groundMask;

    [Header("Audio")]
[SerializeField] AudioSource sfxSource;
[SerializeField] AudioClip placeSound;
[SerializeField] AudioClip pickSound;
[SerializeField] AudioClip dropSound;
[SerializeField] AudioClip deleteSound;
[SerializeField] AudioClip rotateSound;
[SerializeField] AudioClip selectSound;
[SerializeField] AudioClip clickSound;
[SerializeField] AudioClip backSound;

public void PlaySfx(AudioClip clip)
{
    if (clip != null) sfxSource.PlayOneShot(clip);
}

public AudioClip PlaceSound => placeSound;
public AudioClip PickSound => pickSound;
public AudioClip DropSound => dropSound;
public AudioClip DeleteSound => deleteSound;
public AudioClip RotateSound => rotateSound;
public AudioClip SelectSound => selectSound;
public AudioClip ClickSound => clickSound;
public AudioClip BackSound => backSound;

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