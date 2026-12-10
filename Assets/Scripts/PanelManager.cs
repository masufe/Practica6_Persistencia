using UnityEngine;
using TMPro;

public class PanelManager : MonoBehaviour
{
    [Header("Paneles principales")]
    [SerializeField] private GameObject panelAcceso;
    [SerializeField] private GameObject panelPerfil;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject mainGamePanel;

    [Header("Panel de errores")]
    [SerializeField] private GameObject errorPanel;
    [SerializeField] private TMP_Text errorText;

    private void Start()
    {
        MostrarAcceso();
        OcultarError();
    }

    // Pantalla inicial: login y registro.
    public void MostrarAcceso()
    {
        panelAcceso.SetActive(true);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(false);
    }

    // Mostrar el perfil después de autenticarse.
    public void MostrarPerfil()
    {
        panelAcceso.SetActive(false);
        panelPerfil.SetActive(true);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(false);
    }

    // Mostrar el menú para crear o unirse a una sala.
    public void MostrarMenuPrincipal()
    {
        panelAcceso.SetActive(false);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(true);
        mainGamePanel.SetActive(false);
    }

    // Mostrar la partida cuando FusionConnector
    // confirme que el jugador ha entrado correctamente.
    public void MostrarPartida()
    {
        panelAcceso.SetActive(false);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(true);
    }

    // Mostrar errores de autenticación o persistencia.
    public void MostrarError(string mensaje)
    {
        errorText.text = mensaje;
        errorPanel.SetActive(true);
    }

    public void OcultarError()
    {
        errorPanel.SetActive(false);
    }
}
