using System;
using UnityEngine;
using TMPro;
using Unity.Services.Authentication;

public class SesionManager : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private PanelManager panelManager;
    [SerializeField] private TMP_InputField inputUsuario;
    [SerializeField] private TMP_InputField inputContrasena;

    public void CerrarSesion()
    {
        try
        {
            if (AuthenticationService.Instance.IsSignedIn)
            {
                // Cerrar sesión y borrar el token guardado en el dispositivo.
                AuthenticationService.Instance.SignOut(true);
            }

            // Limpiar los campos de acceso.
            inputUsuario.text = "";
            inputContrasena.text = "";

            // Volver a la pantalla de acceso.
            panelManager.MostrarAcceso();

            Debug.Log("Sesión cerrada correctamente.");
        }
        catch (Exception e)
        {
            Debug.LogError("Error al cerrar sesión: " + e.Message);

            panelManager.MostrarError(
                "No se pudo cerrar la sesión correctamente."
            );
        }
    }
}
