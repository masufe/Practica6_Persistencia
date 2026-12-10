using UnityEngine;
using TMPro;

public class MenuSalasManager : MonoBehaviour
{
    [Header("Campos del menú")]
    [SerializeField] private TMP_InputField inputNombreJugador;
    [SerializeField] private TMP_InputField inputNombreSala;

    public void CrearSala()
    {
        if (!ComprobarCampos())
            return;

        FusionConnector.Instance.LocalPlayerName =
            inputNombreJugador.text.Trim();

        FusionConnector.Instance.LocalRoomName =
            inputNombreSala.text.Trim();

        FusionConnector.Instance.StartGame(false);
    }

    public void UnirseASalaAleatoria()
    {
        if (!ComprobarCampos())
            return;

        FusionConnector.Instance.LocalPlayerName =
            inputNombreJugador.text.Trim();

        FusionConnector.Instance.StartGame(true);
    }

    private bool ComprobarCampos()
    {
        if (FusionConnector.Instance == null)
        {
            Debug.LogError("No se ha encontrado FusionConnector.");
            return false;
        }

        if (inputNombreJugador == null || inputNombreSala == null)
        {
            Debug.LogError("Faltan referencias en MenuSalasManager.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(inputNombreJugador.text))
        {
            Debug.LogWarning("Introduce un nombre de jugador.");
            return false;
        }

        return true;
    }
}
