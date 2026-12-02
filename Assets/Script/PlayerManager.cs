
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    [Header("Vida")]
    public int maxHealth = 100;
    public int currentHealth;
    public TextMeshProUGUI healthText;
    public Image healthBar;

    [Header("Daño de enemigos")]
    public float damageCooldown = 0.6f; 
    private float nextDamageTime = 0f;

    [Header("Monedas / Puntuación")]
    public int coins = 0;
    public TextMeshProUGUI coinsText;

    //musica

    [Header("Sonido en cada colisión de enemigos")]
    public AudioSource deathAudioSource;
    public AudioClip deathClip;

    void Start()
    {
        currentHealth = maxHealth;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateUI();

        if (currentHealth <= 0)
        {
            GameManager.Instance.TriggerDefeat();
        }
    }

    public void AddCoins(int amount)
    {
        coins += amount;
        UpdateUI();

        if (coins >= 5)
        {
            GameManager.Instance.TriggerVictory();
        }
    }

    void UpdateUI()
    {
        float healthRatio = (maxHealth > 0) ? (float)currentHealth / maxHealth : 0f;

        if (healthText != null) healthText.text = currentHealth.ToString();

        if (healthBar != null)
        {
            healthBar.fillAmount = healthRatio;
            // Cambia progresivamente de rojo (0) a verde (1)
            healthBar.color = Color.Lerp(Color.red, Color.green, healthRatio);
        }

        if (coinsText != null) coinsText.text = coins.ToString();
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Time.time < nextDamageTime) return;

        if (hit.gameObject.CompareTag("Enemy"))
        {
            nextDamageTime = Time.time + damageCooldown;
            PlayEnemyCollisionSound();
            TakeDamage(10);
        }
        else if (hit.gameObject.CompareTag("EnemyFast"))
        {
            nextDamageTime = Time.time + damageCooldown;
            PlayEnemyCollisionSound();
            TakeDamage(8);
        }
        else if (hit.gameObject.CompareTag("EnemyTank"))
        {
            nextDamageTime = Time.time + damageCooldown;
            PlayEnemyCollisionSound();
            TakeDamage(20);
        }
    }

    private void PlayEnemyCollisionSound()
    {
        if (deathAudioSource != null && deathClip != null)
        {
            deathAudioSource.PlayOneShot(deathClip);
        }
    }
}