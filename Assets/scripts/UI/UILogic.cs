using System.Drawing;
using UnityEngine;
using UnityEngine.UI;

public class UILogic : MonoBehaviour
{
    [SerializeField] RectTransform idlePanel;
    [SerializeField] RectTransform buildPanel;
    [SerializeField] RectTransform placingPanel;
    [SerializeField] RectTransform deletePanel;
    [SerializeField] RectTransform movePanel;
    [SerializeField] RectTransform rotatePanel;
    [SerializeField] RectTransform backPanel;
    [SerializeField] RectTransform personalizarPanel;

    [SerializeField] GameManager manager;

    [SerializeField] Button buildButton;
    [SerializeField] Button deleteButton;
    [SerializeField] Button moveButton;
    [SerializeField] Button rotateButton;
    [SerializeField] Button personalizarButton;
    [SerializeField] Button redButton;
    [SerializeField] Button blueButton;
    [SerializeField] Button greenButton;
    [SerializeField] Button yellowButton;
    [SerializeField] Button backButton; //te devuelve al menu inicial (idle)
    

    [Header("Audio")]
[SerializeField] AudioSource audioSource;
[SerializeField] AudioClip backSound;
void PlaySound(AudioClip clip)
{
    if (clip != null)
        audioSource.PlayOneShot(clip);
}


    [Header("Catálogo")]
    [SerializeField] Button[] catalogButtons; // los 8 botones blancos
    [SerializeField] PlaceableData[] catalogItems; // los 8 assets, en el mismo orden
    

void OnEnable() //OnEnable en vez de Start para poder usar la funcion setActive para hacer los menus en el futuro
{
    manager.StateChanged += OnStateChanged; // el += OnStateChanged para poder oir el evento del manager

    idlePanel.anchoredPosition = new Vector2(0, 0); //lo coloca donde deberia estar

    buildPanel.anchoredPosition = new Vector2(0, -1200); 
    placingPanel.anchoredPosition = new Vector2(0, 600);
    deletePanel.anchoredPosition = new Vector2(0, 600);
    movePanel.anchoredPosition = new Vector2(0, 600);
    personalizarPanel.anchoredPosition = new Vector2(0, -1200);
    rotatePanel.anchoredPosition = new Vector2(0, 600);
    backPanel.anchoredPosition = new Vector2(-600, 0);
    //todos estos Canvas salen fuera de la interfaz, se iran colocando y apareciendo cuandos sean llamados
     

    buildButton.onClick.AddListener(() => manager.SwitchState(manager.BuildState));
    deleteButton.onClick.AddListener(() => manager.SwitchState(manager.DeleteState));
    moveButton.onClick.AddListener(() => manager.SwitchState(manager.MoveState));
    rotateButton.onClick.AddListener(() => manager.SwitchState(manager.RotateState));
    backButton.onClick.AddListener(() =>
{
    PlaySound(backSound);
    manager.SwitchState(manager.IdleState);
});
    personalizarButton.onClick.AddListener(() => manager.SwitchState(manager.PersonalizarState));
    redButton.onClick.AddListener(() => OnColorClicked("red"));
    blueButton.onClick.AddListener(() => OnColorClicked("blue"));
    greenButton.onClick.AddListener(() => OnColorClicked("green"));
    yellowButton.onClick.AddListener(() => OnColorClicked("yellow"));
        //en función del boton presionado pide al manager cambiar el estado

        for (int i = 0; i < catalogButtons.Length; i++)
{
    PlaceableData item = catalogItems[i];   // copia local, imprescindible
    catalogButtons[i].onClick.AddListener(() => OnCatalogItemClicked(item));
}
    //el codigo superior esta ligado a la fase de seleccion de mesh a colocar

}

void OnDisable()
{
    manager.StateChanged -= OnStateChanged;

    buildButton.onClick.RemoveAllListeners();
    deleteButton.onClick.RemoveAllListeners();
    moveButton.onClick.RemoveAllListeners();
    rotateButton.onClick.RemoveAllListeners();
    backButton.onClick.RemoveAllListeners();
    //para desactivar la interaccion con los botones

    foreach (var b in catalogButtons)
    b.onClick.RemoveAllListeners();
    //y esto para desactivar el codigo vinculado a los botones especificos de la interfaz de Build
}

void OnStateChanged(BaseBuildState state) //regula las transiciones de la UI cuando un estado cambia
{
    if (state == manager.IdleState)
    {
        LeanTween.moveY(idlePanel, 0, 0.2f);
        LeanTween.moveX(backPanel, -600, 0.2f); //el boton back desaparece en el estado idle

        if (placingPanel.anchoredPosition != new Vector2(0, 600))
            {
                LeanTween.moveY(placingPanel, 600, 0.2f);
            }
        if (movePanel.anchoredPosition != new Vector2(0, 600))
            {
                LeanTween.moveY(movePanel, 600, 0.2f);
            }
        if (personalizarPanel.anchoredPosition != new Vector2(0, -1200))
            {
                LeanTween.moveY(personalizarPanel, -1200, 0.2f);
            }
        if (deletePanel.anchoredPosition != new Vector2(0, 600))
            {
                LeanTween.moveY(deletePanel, 600, 0.2f);
            }
        if (rotatePanel.anchoredPosition != new Vector2(0, 600))
            {
                LeanTween.moveY(rotatePanel, 600, 0.2f);
            }
        if (buildPanel.anchoredPosition != new Vector2(0, -1200))
            {
                LeanTween.moveY(buildPanel, -1200, 0.2f);
            }
        //todos estos "if" revisan si estan bajados los paneles para subirlos nuevamente al volver a idle
        //tambien hay que revisar si funcionan los de 1000

    }
    if (state == manager.BuildState)
    {
        LeanTween.moveY(idlePanel, -600, 0.2f);
        LeanTween.moveY(buildPanel, 50, 0.2f);
        LeanTween.moveY(placingPanel, 600, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
    if (state == manager.PlacingState)
    {
        LeanTween.moveY(buildPanel, -1200, 0.2f);
        LeanTween.moveY(placingPanel, 50, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
    if (state == manager.DeleteState)
    {
        LeanTween.moveY(idlePanel, -600, 0.2f);
        LeanTween.moveY(deletePanel, 50, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
        if (state == manager.MoveState)
    {
        LeanTween.moveY(idlePanel, -600, 0.2f);
        LeanTween.moveY(movePanel, 50, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
        if (state == manager.RotateState)
    {
        LeanTween.moveY(idlePanel, -600, 0.2f);
        LeanTween.moveY(rotatePanel, 50, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
        if (state == manager.PersonalizarState)
    {
        LeanTween.moveY(idlePanel, -600, 0.2f);
        LeanTween.moveY(personalizarPanel, 50, 0.2f);
        LeanTween.moveX(backPanel, 0, 0.2f);
    }
        // hay que revisar si los valores "800" en los paneles de delete, placing, move, etc... funcionan

    }

void OnCatalogItemClicked(PlaceableData data)
{
    manager.SelectedPlaceable = data; //primero se envia el dato del TIPO seleccionado
    manager.SwitchState(manager.PlacingState); //luego sigue el flujo normalito de cambio de estado
}
void OnColorClicked(string color)
    {
        manager.ChangeColor(color);
    }
}