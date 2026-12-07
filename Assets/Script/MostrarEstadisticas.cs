//using UnityEngine;
//using TMPro;

//public class MostrarEstadisticasMenu : MonoBehaviour
//{
//    [Header("Texto en el Menú Principal")]
//    public TextMeshProUGUI textoEstadisticas;

//    private const string KEY_BEST_COINS = "BestCoins";
//    private const string KEY_HIGH_SCORE = "HighScore";
//    private const string KEY_LAST_SCORE = "LastScore";
//    private const string KEY_BEST_KILLS = "BestKills";
//    private const string KEY_HIGHEST_LEVEL = "HighestLevel";
//    private const string KEY_BEST_TIME_TEXT = "BestTimeFormatted";

//    private void OnEnable()
//    {
//        ActualizarTextoMenu();
//    }

//    public void ActualizarTextoMenu()
//    {
//        if (textoEstadisticas == null) return;

//        int mejorMonedas = PlayerPrefs.GetInt(KEY_BEST_COINS, 0);
//        int record = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
//        int ultimoPuntaje = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
//        int mejoresKills = PlayerPrefs.GetInt(KEY_BEST_KILLS, 0);
//        int nivelMax = PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
//        string tiempo = PlayerPrefs.GetString(KEY_BEST_TIME_TEXT, "0s");

//        textoEstadisticas.text =
//            $"RÉCORD: {record}\n" +
//            $"ÚLTIMO PUNTAJE: {ultimoPuntaje}\n" +
//            $"TIEMPO: {tiempo}\n" +
//            $"MEJORES MONEDAS: {mejorMonedas}\n" +
//            $"MEJORES KILLS: {mejoresKills}\n" +
//            $"EXPERIENCIA: {nivelMax}";
//    }
//}
using UnityEngine;
using TMPro;

public class MostrarEstadisticasMenu : MonoBehaviour
{
    [Header("Texto en el Menú Principal")]
    public TextMeshProUGUI textoEstadisticas;

    private const string KEY_BEST_COINS = "BestCoins";
    private const string KEY_HIGH_SCORE = "HighScore";
    private const string KEY_LAST_SCORE = "LastScore";
    private const string KEY_BEST_KILLS = "BestKills";
    private const string KEY_HIGHEST_LEVEL = "HighestLevel";
    private const string KEY_BEST_TIME_TEXT = "BestTimeFormatted";

    private void OnEnable()
    {
        ActualizarTextoMenu();
    }

    public void ActualizarTextoMenu()
    {
        if (textoEstadisticas == null) return;

        int mejorMonedas = PlayerPrefs.GetInt(KEY_BEST_COINS, 0);
        int record = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        int ultimoPuntaje = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
        int mejoresKills = PlayerPrefs.GetInt(KEY_BEST_KILLS, 0);
        int nivelMax = PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
        string mejorTiempo = PlayerPrefs.GetString(KEY_BEST_TIME_TEXT, "--:--");

        textoEstadisticas.text =
            $"RÉCORD: {record}\n" +
            $"ÚLTIMO PUNTAJE: {ultimoPuntaje}\n" +
            $"MEJOR TIEMPO: {mejorTiempo}\n" +
            $"MEJORES MONEDAS: {mejorMonedas}\n" +
            $"MEJORES KILLS: {mejoresKills}\n" +
            $"EXPERIENCIA: {nivelMax}";
    }
}