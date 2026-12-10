using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;

public class PersistenciaManager : MonoBehaviour
{
    public static PersistenciaManager Instance { get; private set; }

    private const string KEY_NIVEL = "nivel";
    private const string KEY_EXPERIENCIA = "experiencia";
    private const string KEY_VICTORIAS = "victorias";

    private bool serviciosInicializados = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public async Task InicializarServicios()
    {
        if (serviciosInicializados)
            return;

        try
        {
            await UnityServices.InitializeAsync();
            serviciosInicializados = true;

            Debug.Log("Unity Services inicializados correctamente.");
        }
        catch (Exception e)
        {
            Debug.LogError("Error al inicializar Unity Services: " + e.Message);
            throw;
        }
    }

    private void ComprobarSesion()
    {
        if (!serviciosInicializados)
            throw new Exception("Los servicios todavía no están inicializados.");

        if (!AuthenticationService.Instance.IsSignedIn)
            throw new Exception("No hay ningún usuario con sesión iniciada.");
    }

    public async Task GuardarDatosJugador(DatosJugador datos)
    {
        try
        {
            ComprobarSesion();

            var datosAGuardar = new Dictionary<string, object>
            {
                { KEY_NIVEL, datos.nivel },
                { KEY_EXPERIENCIA, datos.experiencia },
                { KEY_VICTORIAS, datos.victorias }
            };

            await CloudSaveService.Instance.Data.Player.SaveAsync(datosAGuardar);

            Debug.Log("Datos del jugador guardados correctamente.");
        }
        catch (Exception e)
        {
            Debug.LogError("Error al guardar los datos: " + e.Message);
            throw;
        }
    }

    public async Task<DatosJugador> CargarDatosJugador()
    {
        try
        {
            ComprobarSesion();

            var claves = new HashSet<string>
            {
                KEY_NIVEL,
                KEY_EXPERIENCIA,
                KEY_VICTORIAS
            };

            var datosRecuperados =
                await CloudSaveService.Instance.Data.Player.LoadAsync(claves);

            DatosJugador datos = new DatosJugador();

            if (datosRecuperados.TryGetValue(KEY_NIVEL, out var nivel))
                datos.nivel = nivel.Value.GetAs<int>();

            if (datosRecuperados.TryGetValue(KEY_EXPERIENCIA, out var experiencia))
                datos.experiencia = experiencia.Value.GetAs<int>();

            if (datosRecuperados.TryGetValue(KEY_VICTORIAS, out var victorias))
                datos.victorias = victorias.Value.GetAs<int>();

            Debug.Log("Datos del jugador recuperados correctamente.");

            return datos;
        }
        catch (Exception e)
        {
            Debug.LogError("Error al recuperar los datos: " + e.Message);
            throw;
        }
    }
    public async Task RegistrarResultadoPartida(int puntosGanados, bool victoria)
    {
        // Recuperamos las estadísticas actuales de la cuenta.
        DatosJugador datos = await CargarDatosJugador();

        // Sumamos los puntos conseguidos como experiencia.
        datos.experiencia += Mathf.Max(0, puntosGanados);

        // Sumamos una victoria si el jugador ha quedado primero.
        if (victoria)
        {
            datos.victorias++;
        }

        // Cada 100 puntos de experiencia se sube un nivel.
        datos.nivel = (datos.experiencia / 100) + 1;

        // Guardamos las estadísticas actualizadas en Cloud Save.
        await GuardarDatosJugador(datos);

        Debug.Log("Estadísticas de la partida guardadas correctamente.");
    }
}
