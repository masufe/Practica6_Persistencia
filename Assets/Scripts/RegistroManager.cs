using System;
using UnityEngine;
using TMPro;
using Unity.Services.Authentication;

public class RegistroManager : MonoBehaviour
{
    [Header("Campos de registro")]
    [SerializeField] private TMP_InputField inputUsuario;
    [SerializeField] private TMP_InputField inputContrasena;

    [Header("Referencias")]
    [SerializeField] private PanelManager panelUIManager;
    [SerializeField] private PerfilManager perfilUIManager;

    private bool registrando = false;

    public async void RegistrarUsuario()
    {
        if (registrando)
            return;

        if (inputUsuario == null ||
            inputContrasena == null ||
            panelUIManager == null ||
            perfilUIManager == null)
        {
            Debug.LogError("Faltan referencias en RegistroManager.");
            return;
        }

        string usuario = inputUsuario.text.Trim();
        string contrasena = inputContrasena.text;

        if (string.IsNullOrWhiteSpace(usuario) ||
            string.IsNullOrWhiteSpace(contrasena))
        {
            panelUIManager.MostrarError(
                "Introduce un nombre de usuario y una contraseña."
            );
            return;
        }

        if (usuario.Length < 3 || usuario.Length > 20)
        {
            panelUIManager.MostrarError(
                "El usuario debe tener entre 3 y 20 caracteres."
            );
            return;
        }

        if (!ContrasenaValida(contrasena))
        {
            panelUIManager.MostrarError(
                "La contraseña debe tener entre 8 y 30 caracteres, " +
                "con mayúscula, minúscula, número y símbolo."
            );
            return;
        }

        registrando = true;
        bool cuentaCreada = false;

        try
        {
            await PersistenciaManager.Instance.InicializarServicios();

            await AuthenticationService.Instance
                .SignUpWithUsernamePasswordAsync(usuario, contrasena);

            cuentaCreada = true;

            Debug.Log("Usuario registrado correctamente.");

            DatosJugador nuevoJugador = new DatosJugador();

            await PersistenciaManager.Instance
                .GuardarDatosJugador(nuevoJugador);

            Debug.Log("Datos iniciales guardados correctamente.");

            perfilUIManager.MostrarDatos(usuario, nuevoJugador);
            panelUIManager.MostrarPerfil();
        }
        catch (Exception e)
        {
            Debug.LogError("Error durante el registro: " + e);

            if (cuentaCreada)
            {
                panelUIManager.MostrarError(
                    "La cuenta se ha creado, pero no se pudieron guardar " +
                    "los datos iniciales."
                );
            }
            else
            {
                panelUIManager.MostrarError(
                    "No se pudo crear la cuenta. Comprueba los datos " +
                    "y la conexión."
                );
            }
        }
        finally
        {
            registrando = false;
        }
    }

    private bool ContrasenaValida(string contrasena)
    {
        if (contrasena.Length < 8 || contrasena.Length > 30)
            return false;

        bool tieneMayuscula = false;
        bool tieneMinuscula = false;
        bool tieneNumero = false;
        bool tieneSimbolo = false;

        foreach (char caracter in contrasena)
        {
            if (char.IsUpper(caracter))
                tieneMayuscula = true;
            else if (char.IsLower(caracter))
                tieneMinuscula = true;
            else if (char.IsDigit(caracter))
                tieneNumero = true;
            else
                tieneSimbolo = true;
        }

        return tieneMayuscula &&
               tieneMinuscula &&
               tieneNumero &&
               tieneSimbolo;
    }
}
