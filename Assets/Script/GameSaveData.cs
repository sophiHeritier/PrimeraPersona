using UnityEngine;

public class GameSaveData : MonoBehaviour
{
    public static GameSaveData Instance { get; private set; }

    // Claves constantes para evitar errores por mayúsculas o tipeos
    private const string KEY_COINS = "TotalCoins";
    private const string KEY_HIGH_SCORE = "HighScore";
    private const string KEY_LAST_SCORE = "LastScore";
    private const string KEY_KILLS = "TotalKills";

    [Header("Valores cargados / actuales")]
    public int totalCoins = 0;
    public int highScore = 0;
    public int lastScore = 0;
    public int totalKills = 0;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadData();
    }

    // 1. LEER datos guardados (con valor por defecto si aún no existen)
    public void LoadData()
    {
        totalCoins = PlayerPrefs.GetInt(KEY_COINS, 0);
        highScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        lastScore = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
        totalKills = PlayerPrefs.GetInt(KEY_KILLS, 0);
    }

    // 2. MODIFICAR y 3. GUARDAR en momentos clave (no en Update)
    public void SaveMatchData(int coinsCollected, int matchScore, int matchKills)
    {
        totalCoins += coinsCollected;
        totalKills += matchKills;
        lastScore = matchScore;

        if (matchScore > highScore)
        {
            highScore = matchScore;
        }

        PlayerPrefs.SetInt(KEY_COINS, totalCoins);
        PlayerPrefs.SetInt(KEY_LAST_SCORE, lastScore);
        PlayerPrefs.SetInt(KEY_HIGH_SCORE, highScore);
        PlayerPrefs.SetInt(KEY_KILLS, totalKills);

        PlayerPrefs.Save();
    }

    // Respaldo al salir o pausar la aplicación
    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    // Borra solo las claves de este sistema sin borrar otras preferencias
    public void ResetGameData()
    {
        PlayerPrefs.DeleteKey(KEY_COINS);
        PlayerPrefs.DeleteKey(KEY_HIGH_SCORE);
        PlayerPrefs.DeleteKey(KEY_LAST_SCORE);
        PlayerPrefs.DeleteKey(KEY_KILLS);

        totalCoins = 0;
        highScore = 0;
        lastScore = 0;
        totalKills = 0;

        PlayerPrefs.Save();
    }
}

