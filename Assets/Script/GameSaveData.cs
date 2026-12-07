
//using UnityEngine;

//public class GameSaveData : MonoBehaviour
//{
//    public static GameSaveData Instance { get; private set; }

//    // Claves constantes para evitar errores por mayúsculas o tipeos
//    private const string KEY_BEST_COINS = "BestCoins";
//    private const string KEY_HIGH_SCORE = "HighScore";
//    private const string KEY_LAST_SCORE = "LastScore";
//    private const string KEY_BEST_KILLS = "BestKills";
//    private const string KEY_HIGHEST_LEVEL = "HighestLevel";
//    private const string KEY_BEST_TIME_TEXT = "BestTimeFormatted";
//    private const string KEY_BEST_TIME_SEC = "BestTimeSeconds";

//    [Header("Mejores estadísticas guardadas")]
//    public int bestCoins = 0;
//    public int highScore = 0;
//    public int lastScore = 0;
//    public int bestKills = 0;
//    public int highestLevel = 1;
//    public string bestTimeFormatted = "0s";
//    public float bestTimeSeconds = 0f;

//    void Awake()
//    {
//        if (Instance != null && Instance != this)
//        {
//            Destroy(gameObject);
//            return;
//        }

//        Instance = this;
//        LoadData();
//    }

//    // 1. LEER datos guardados (con valores por defecto)
//    public void LoadData()
//    {
//        bestCoins = PlayerPrefs.GetInt(KEY_BEST_COINS, 0);
//        highScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
//        lastScore = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
//        bestKills = PlayerPrefs.GetInt(KEY_BEST_KILLS, 0);
//        highestLevel = PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
//        bestTimeFormatted = PlayerPrefs.GetString(KEY_BEST_TIME_TEXT, "0s");
//        bestTimeSeconds = PlayerPrefs.GetFloat(KEY_BEST_TIME_SEC, 0f);
//    }

//    // Guarda SOLO el nivel máximo alcanzado al subir de nivel
//    public void SaveLevel(int currentLevel)
//    {
//        if (currentLevel > highestLevel)
//        {
//            highestLevel = currentLevel;
//            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, highestLevel);
//            PlayerPrefs.Save();
//        }
//    }

//    // 2. MODIFICAR (quedándose con lo mejor) y 3. GUARDAR al terminar el nivel/partida
//    public void SaveMatchData(int matchCoins, int matchScore, int matchKills, int currentLevel = 1, float timeSeconds = 0f, string timeFormatted = "0s")
//    {
//        lastScore = matchScore;
//        PlayerPrefs.SetInt(KEY_LAST_SCORE, lastScore);

//        if (matchCoins > bestCoins)
//        {
//            bestCoins = matchCoins;
//            PlayerPrefs.SetInt(KEY_BEST_COINS, bestCoins);
//        }

//        if (matchScore > highScore)
//        {
//            highScore = matchScore;
//            PlayerPrefs.SetInt(KEY_HIGH_SCORE, highScore);
//        }

//        if (matchKills > bestKills)
//        {
//            bestKills = matchKills;
//            PlayerPrefs.SetInt(KEY_BEST_KILLS, bestKills);
//        }

//        if (currentLevel > highestLevel)
//        {
//            highestLevel = currentLevel;
//            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, highestLevel);
//        }

//        // Guarda el tiempo de esta partida/nivel (o si quieres el mayor/menor tiempo, cámbialo aquí)
//        bestTimeSeconds = timeSeconds;
//        bestTimeFormatted = string.IsNullOrEmpty(timeFormatted) ? "0s" : timeFormatted;
//        PlayerPrefs.SetFloat(KEY_BEST_TIME_SEC, bestTimeSeconds);
//        PlayerPrefs.SetString(KEY_BEST_TIME_TEXT, bestTimeFormatted);

//        PlayerPrefs.Save();
//    }

//    private void OnApplicationQuit()
//    {
//        PlayerPrefs.Save();
//    }

//    public void ResetGameData()
//    {
//        PlayerPrefs.DeleteKey(KEY_BEST_COINS);
//        PlayerPrefs.DeleteKey(KEY_HIGH_SCORE);
//        PlayerPrefs.DeleteKey(KEY_LAST_SCORE);
//        PlayerPrefs.DeleteKey(KEY_BEST_KILLS);
//        PlayerPrefs.DeleteKey(KEY_HIGHEST_LEVEL);
//        PlayerPrefs.DeleteKey(KEY_BEST_TIME_TEXT);
//        PlayerPrefs.DeleteKey(KEY_BEST_TIME_SEC);

//        bestCoins = 0;
//        highScore = 0;
//        lastScore = 0;
//        bestKills = 0;
//        highestLevel = 1;
//        bestTimeFormatted = "0s";
//        bestTimeSeconds = 0f;

//        PlayerPrefs.Save();
//    }
//}
using UnityEngine;

public class GameSaveData : MonoBehaviour
{
    public static GameSaveData Instance { get; private set; }

    // Claves constantes para evitar errores por mayúsculas o tipeos
    private const string KEY_BEST_COINS = "BestCoins";
    private const string KEY_HIGH_SCORE = "HighScore";
    private const string KEY_LAST_SCORE = "LastScore";
    private const string KEY_BEST_KILLS = "BestKills";
    private const string KEY_HIGHEST_LEVEL = "HighestLevel";
    private const string KEY_BEST_TIME_TEXT = "BestTimeFormatted";
    private const string KEY_BEST_TIME_SEC = "BestTimeSeconds";

    [Header("Mejores estadísticas guardadas")]
    public int bestCoins = 0;
    public int highScore = 0;
    public int lastScore = 0;
    public int bestKills = 0;
    public int highestLevel = 1;
    public string bestTimeFormatted = "--:--";
    public float bestTimeSeconds = float.MaxValue;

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

    // 1. LEER datos guardados (con valores por defecto)
    public void LoadData()
    {
        bestCoins = PlayerPrefs.GetInt(KEY_BEST_COINS, 0);
        highScore = PlayerPrefs.GetInt(KEY_HIGH_SCORE, 0);
        lastScore = PlayerPrefs.GetInt(KEY_LAST_SCORE, 0);
        bestKills = PlayerPrefs.GetInt(KEY_BEST_KILLS, 0);
        highestLevel = PlayerPrefs.GetInt(KEY_HIGHEST_LEVEL, 1);
        bestTimeFormatted = PlayerPrefs.GetString(KEY_BEST_TIME_TEXT, "--:--");
        bestTimeSeconds = PlayerPrefs.GetFloat(KEY_BEST_TIME_SEC, float.MaxValue);
    }

    // Guarda SOLO el nivel máximo alcanzado al subir de nivel
    public void SaveLevel(int currentLevel)
    {
        if (currentLevel > highestLevel)
        {
            highestLevel = currentLevel;
            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, highestLevel);
            PlayerPrefs.Save();
        }
    }

    // 2. MODIFICAR (quedándose con lo mejor) y 3. GUARDAR al terminar el nivel/partida
    public void SaveMatchData(int matchCoins, int matchScore, int matchKills, int currentLevel = 1, float timeSeconds = 0f, string timeFormatted = "0s", bool esVictoria = true)
    {
        lastScore = matchScore;
        PlayerPrefs.SetInt(KEY_LAST_SCORE, lastScore);

        if (matchCoins > bestCoins)
        {
            bestCoins = matchCoins;
            PlayerPrefs.SetInt(KEY_BEST_COINS, bestCoins);
        }

        if (matchScore > highScore)
        {
            highScore = matchScore;
            PlayerPrefs.SetInt(KEY_HIGH_SCORE, highScore);
        }

        if (matchKills > bestKills)
        {
            bestKills = matchKills;
            PlayerPrefs.SetInt(KEY_BEST_KILLS, bestKills);
        }

        if (currentLevel > highestLevel)
        {
            highestLevel = currentLevel;
            PlayerPrefs.SetInt(KEY_HIGHEST_LEVEL, highestLevel);
        }

        // Solo registra el mejor tiempo si ganó (opcional) y el tiempo es válido y menor al récord actual
        if (esVictoria && timeSeconds > 0f && timeSeconds < bestTimeSeconds)
        {
            bestTimeSeconds = timeSeconds;
            bestTimeFormatted = string.IsNullOrEmpty(timeFormatted) ? "0s" : timeFormatted;

            PlayerPrefs.SetFloat(KEY_BEST_TIME_SEC, bestTimeSeconds);
            PlayerPrefs.SetString(KEY_BEST_TIME_TEXT, bestTimeFormatted);
        }

        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }

    public void ResetGameData()
    {
        PlayerPrefs.DeleteKey(KEY_BEST_COINS);
        PlayerPrefs.DeleteKey(KEY_HIGH_SCORE);
        PlayerPrefs.DeleteKey(KEY_LAST_SCORE);
        PlayerPrefs.DeleteKey(KEY_BEST_KILLS);
        PlayerPrefs.DeleteKey(KEY_HIGHEST_LEVEL);
        PlayerPrefs.DeleteKey(KEY_BEST_TIME_TEXT);
        PlayerPrefs.DeleteKey(KEY_BEST_TIME_SEC);

        bestCoins = 0;
        highScore = 0;
        lastScore = 0;
        bestKills = 0;
        highestLevel = 1;
        bestTimeFormatted = "--:--";
        bestTimeSeconds = float.MaxValue;

        PlayerPrefs.Save();
    }
}