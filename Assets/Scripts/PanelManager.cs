using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine;
using TMPro;

public class PanelUIManager : MonoBehaviour
{
    [Header("Paneles principales")]
    [SerializeField] private GameObject panelLogin;
    [SerializeField] private GameObject panelRegistrar;
    [SerializeField] private GameObject panelPerfil;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject mainGamePanel;

    [Header("Panel de errores")]
    [SerializeField] private GameObject errorPanel;
    [SerializeField] private TMP_Text errorText;

    private void Start()
    {
        MostrarLogin();
        OcultarError();
    }

    public void MostrarLogin()
    {
        panelLogin.SetActive(true);
        panelRegistrar.SetActive(false);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(false);
    }

    public void MostrarRegistro()
    {
        panelLogin.SetActive(false);
        panelRegistrar.SetActive(true);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(false);
    }

    public void MostrarPerfil()
    {
        panelLogin.SetActive(false);
        panelRegistrar.SetActive(false);
        panelPerfil.SetActive(true);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(false);
    }

    public void MostrarMenuPrincipal()
    {
        panelLogin.SetActive(false);
        panelRegistrar.SetActive(false);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(true);
        mainGamePanel.SetActive(false);
    }

    // Llamar cuando el sistema multijugador confirme
    // que el jugador ha entrado correctamente en una partida.
    public void MostrarPartida()
    {
        panelLogin.SetActive(false);
        panelRegistrar.SetActive(false);
        panelPerfil.SetActive(false);
        mainMenuPanel.SetActive(false);
        mainGamePanel.SetActive(true);
    }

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
