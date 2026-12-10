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
    [SerializeField] GameManager manager;

    [SerializeField] Button buildButton;
    [SerializeField] Button deleteButton;
    [SerializeField] Button moveButton;
    [SerializeField] Button rotateButton;
    [SerializeField] Button backButton; //te devuelve al menu inicial (idle)
    

void OnEnable() //OnEnable en vez de Start para poder usar la funcion setActive para hacer los menus en el futuro
{
    manager.StateChanged += OnStateChanged; // el += OnStateChanged para poder oir el evento del manager

    idlePanel.anchoredPosition = new Vector2(0, 0); //lo coloca donde deberia estar

    buildPanel.anchoredPosition = new Vector2(0, -600); 
    placingPanel.anchoredPosition = new Vector2(0, 1000);
    deletePanel.anchoredPosition = new Vector2(0, 1000);
    movePanel.anchoredPosition = new Vector2(0, 1000);
    rotatePanel.anchoredPosition = new Vector2(0, 1000);
    //todos estos Canvas salen fuera de la interfaz, se iran colocando y apareciendo cuandos sean llamados
    //falta comprobar si 1000 lo oculta correctamente
     

    buildButton.onClick.AddListener(() => manager.SwitchState(manager.BuildState));
    deleteButton.onClick.AddListener(() => manager.SwitchState(manager.DeleteState));
    moveButton.onClick.AddListener(() => manager.SwitchState(manager.MoveState));
    rotateButton.onClick.AddListener(() => manager.SwitchState(manager.RotateState));
    backButton.onClick.AddListener(() => manager.SwitchState(manager.IdleState));
    //en función del boton presionado pide al manager cambiar el estado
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
}

void OnStateChanged(BaseBuildState state) //regula las transiciones de la UI cuando un estado cambia
{
    if (state == manager.IdleState)
    {
        LeanTween.moveY(idlePanel, 0, 0.2f);

        if (placingPanel.anchoredPosition != new Vector2(0, 1000))
            {
                LeanTween.moveY(placingPanel, 300, 0.2f);
            }
        if (movePanel.anchoredPosition != new Vector2(0, 1000))
            {
                LeanTween.moveY(movePanel, 300, 0.2f);
            }
        if (deletePanel.anchoredPosition != new Vector2(0, 1000))
            {
                LeanTween.moveY(deletePanel, 300, 0.2f);
            }
        if (rotatePanel.anchoredPosition != new Vector2(0, 1000))
            {
                LeanTween.moveY(rotatePanel, 300, 0.2f);
            }
        if (buildPanel.anchoredPosition != new Vector2(0, -600))
            {
                LeanTween.moveY(buildPanel, -600, 0.2f);
            }
        //todos estos "if" revisan si estan bajados los paneles para subirlos nuevamente al volver a idle

    }
    if (state == manager.BuildState)
    {
        LeanTween.moveY(idlePanel, -300, 0.2f);
        LeanTween.moveY(buildPanel, -10, 0.2f);
    }
    if (state == manager.PlacingState)
    {
        LeanTween.moveY(idlePanel, -300, 0.2f);
        LeanTween.moveY(placingPanel, -300, 0.2f);
    }
    if (state == manager.DeleteState)
    {
        LeanTween.moveY(idlePanel, -300, 0.2f);
        LeanTween.moveY(deletePanel, -300, 0.2f);
    }
        if (state == manager.MoveState)
    {
        LeanTween.moveY(idlePanel, -300, 0.2f);
        LeanTween.moveY(movePanel, -300, 0.2f);
    }
        if (state == manager.RotateState)
    {
        LeanTween.moveY(idlePanel, -300, 0.2f);
        LeanTween.moveY(rotatePanel, -300, 0.2f);
    }

}
}