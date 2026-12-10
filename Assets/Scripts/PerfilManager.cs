using UnityEngine;
using TMPro;

public class PerfilManager : MonoBehaviour
{
    [Header("Datos del jugador")]
    [SerializeField] private TMP_Text textUsuario;
    [SerializeField] private TMP_Text textNivelJugador;
    [SerializeField] private TMP_Text textExperienciaJugador;
    [SerializeField] private TMP_Text textVictoriasJugador;

    public void MostrarDatos(string usuario, DatosJugador datos)
    {
        if (datos == null)
        {
            Debug.LogError("No se han recibido datos del jugador.");
            return;
        }

        textUsuario.text = usuario;
        textNivelJugador.text = datos.nivel.ToString();
        textExperienciaJugador.text = datos.experiencia.ToString();
        textVictoriasJugador.text = datos.victorias.ToString();
    }
}
