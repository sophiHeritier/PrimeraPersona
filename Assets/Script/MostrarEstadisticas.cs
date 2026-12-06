using UnityEngine;
using TMPro;

public class MostrarEstadisticasMenu : MonoBehaviour
{
    [Header("Texto en el Menú Principal")]
    public TextMeshProUGUI textoEstadisticas;

    // Claves constantes iguales a las de GameSaveData
    private const string KEY_COINS = "TotalCoins";
    private const string KEY_HIGH_SCORE = "HighScore";
    private const string KEY_LAST_SCORE = "LastScore";
    private const string KEY_KILLS = "TotalKills";

    private void OnEnable()
    {
        ActualizarTextoMenu();
    }

    public void ActualizarTextoMenu()
    {
        if (textoEstadisticas == null) return;

        int monedas = PlayerPrefs.GetInt(KEY_COINS, 0);
        int record = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        int ultimoPuntaje = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
        int kills = PlayerPrefs.GetInt(KEY_KILLS, 0);

        textoEstadisticas.text =
            $"RÉCORD: {record}\n" +
            $"ÚLTIMO PUNTAJE: {ultimoPuntaje}\n" +
            $"MONEDAS: {monedas}\n" +
            $"KILLS: {kills}";
    }
}
