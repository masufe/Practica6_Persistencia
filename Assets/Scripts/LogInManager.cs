using System;
using UnityEngine;
using TMPro;
using Unity.Services.Authentication;

public class LoginManager : MonoBehaviour
{
    [Header("Campos de inicio de sesión")]
    [SerializeField] private TMP_InputField inputUsuario;
    [SerializeField] private TMP_InputField inputContrasena;

    [Header("Referencias")]
    [SerializeField] private PanelManager panelManager;
    [SerializeField] private PerfilManager perfilManager;

    private bool iniciandoSesion = false;

    public async void IniciarSesion()
    {
        if (iniciandoSesion)
            return;

        if (inputUsuario == null ||
            inputContrasena == null ||
            panelManager == null ||
            perfilManager == null)
        {
            Debug.LogError("Faltan referencias en LoginManager.");
            return;
        }

        string usuario = inputUsuario.text.Trim();
        string contrasena = inputContrasena.text;

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(contrasena))
        {
            panelManager.MostrarError(
                "Introduce tu usuario y contraseña."
            );
            return;
        }

        iniciandoSesion = true;
        bool sesionIniciada = false;

        try
        {
            await PersistenciaManager.Instance.InicializarServicios();

            if (AuthenticationService.Instance.IsSignedIn)
            {
                AuthenticationService.Instance.SignOut();
            }

            await AuthenticationService.Instance
                .SignInWithUsernamePasswordAsync(usuario, contrasena);

            sesionIniciada = true;

            Debug.Log("Inicio de sesión correcto.");

            DatosJugador datos =
                await PersistenciaManager.Instance.CargarDatosJugador();

            perfilManager.MostrarDatos(usuario, datos);

            panelManager.MostrarPerfil();
        }
        catch (Exception e)
        {
            Debug.LogError("Error al iniciar sesión: " + e);

            if (sesionIniciada)
            {
                panelManager.MostrarError(
                    "Has iniciado sesión, pero no se pudieron recuperar " +
                    "los datos del jugador."
                );
            }
            else
            {
                panelManager.MostrarError(
                    "No se pudo iniciar sesión. Comprueba tu usuario " +
                    "y contraseña."
                );
            }
        }
        finally
        {
            iniciandoSesion = false;
        }
    }
}
