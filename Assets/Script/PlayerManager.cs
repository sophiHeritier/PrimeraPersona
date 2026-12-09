
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    //vida pj
    [Header("Vida")]
    public int maxHealth = 200;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    //moneda

    [Header("Monedas / Puntuación")]
    public int coins = 0;
    public TextMeshProUGUI coinsText;
    public bool usarVictoriaPorMonedas = false;

    [Header("Barra y Niveles (LVL)")]
    public Image xpBar;

    //muestra el nivel actual y la cantidad de enemigos derrotados, los que faltan = nivel de experiencia
    public TextMeshProUGUI xpText;                  
    public int nivelActual = 1; //xp actual
    public bool contarEnemigosAutomatico = true; // Toma la cantidad inicial de enemigos en escena necesarioas para subir de nivel
    public int xpNecesariaManual = 5; // 2da opcion ingreso manual de xp para subir de nivel
    public int incrementoXpPorNivel = 0; // Determina cuánto aumenta el requisito de experiencia al subir de nivel.

    private int xpActual = 0;
    private int xpTotalNivel = 0;

    [Header("Sonido en cada golpe de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    //sonido al tocar la coin
    [Header("Sonido al recoger moneda")]
    public AudioSource coinAudioSource;
    public AudioClip coinPickupClip;

    //contador de kills
    [Header("Kills de la partida")]
    public int kills = 0;

    public void AddKill(int amount = 1)
    {
        kills += amount;
    }

    void Start()
    {
        currentHealth = maxHealth;

        if (xpText == null)
        {
            CrearTextoContadorAutomatico();
        }
        //xp para subir de nivel
        if (contarEnemigosAutomatico)
        {
            receiveDamage[] enemigosEnEscena = FindObjectsByType<receiveDamage>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            xpTotalNivel = Mathf.Max(1, enemigosEnEscena.Length);
        }
        else//desactiva
        {
            xpTotalNivel = Mathf.Max(1, xpNecesariaManual);
        }

        UpdateUI();
    }

    // Barra de Experiencia 
    private void CrearTextoContadorAutomatico()
    {
        // Busca un Canvas en la escena para crear el texto
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        // Busca un objeto padre para el texto, si existe un panel de HUD
        Transform padreUI = canvas.transform.Find("HUDpanel");
        if (padreUI == null) padreUI = canvas.transform;

        // Crea un nuevo GameObject para el texto y lo configura
        GameObject textObj = new GameObject("ContadorNivelTMP", typeof(RectTransform));
        textObj.transform.SetParent(padreUI, false);

        // Edita el componente TextMeshProUGUI para mostrar el nivel y la experiencia
        xpText = textObj.AddComponent<TextMeshProUGUI>();
        xpText.fontSize = 32;
        xpText.color = Color.white;
        xpText.alignment = TextAlignmentOptions.Left;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 1f);
        rt.anchoredPosition = new Vector2(30f, -150f);
        rt.sizeDelta = new Vector2(380f, 50f);
    }

    public void RegistrarNuevoEnemigo()
    {
        if (contarEnemigosAutomatico && nivelActual == 1)
        {
            xpTotalNivel++;
            UpdateUI();
        }
    }

    // Recibir daño
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        // Vida 0, osea no valores negtivos
        if (currentHealth < 0) currentHealth = 0;

        PlayEnemyCollisionSound();
        UpdateUI();

        // Verifica si la salud del jugador ha llegado a cero y activa la derrota
        if (currentHealth <= 0)
        {
            GameManager.Instance.TriggerDefeat();
        }
    }

    // Sumar monedas
    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();

        // Victoria
        if (usarVictoriaPorMonedas && coins >= 5)
        {
            GameManager.Instance.TriggerVictory();
        }
    }

   
    public void AddExperience(int amount)
    {
        xpActual += contarEnemigosAutomatico ? 1 : amount; // +1 enemy cada vez que se mata
        bool subioNivel = false;

        // Verifica si el jugador ha alcanzado la experiencia necesaria para subir de nivel
        if (xpActual >= xpTotalNivel)
        {
            nivelActual++;
            xpTotalNivel = Mathf.Max(1, xpTotalNivel + incrementoXpPorNivel);  // Garantiza que xpTotalNivel nunca sea menor que 1

            // Mantiene la barra llena en el nuevo nivel 
            xpActual = xpTotalNivel;
            subioNivel = true;
        }

        UpdateUI();

        if (subioNivel && GameSaveData.Instance != null)
        {
            GameSaveData.Instance.SaveLevel(nivelActual);
        }
    }

    // Actualiza la UI del jugador
    void UpdateUI()
    {
        // Vida
        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;
        if (healthText != null) healthText.text = currentHealth.ToString();
        if (healthBar != null)
        {
            healthBar.fillAmount = healthRatio;
            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }

        // Monedas
        if (coinsText != null) coinsText.text = coins.ToString();

        // Barra de Experiencia y Texto de Nivel
        float xpRatio = (xpTotalNivel > 0) ? (float)xpActual / xpTotalNivel : 0f;
        if (xpBar != null)
        {
            xpBar.fillAmount = xpRatio;
        }
        if (xpText != null)
        {
            xpText.text = $"LVL {nivelActual}  ({xpActual} / {xpTotalNivel})";
        }
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }

    // Audio al recoger monedas
    public void PlayCoinSound()
    {
        if (coinAudioSource != null && coinPickupClip != null)
        {
            coinAudioSource.PlayOneShot(coinPickupClip);
        }
    }
}