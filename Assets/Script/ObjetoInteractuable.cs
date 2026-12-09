using UnityEngine;
using UnityEngine.Events;

public class ObjetoInteractuable : MonoBehaviour
{
    [Header("Configuración del Ítem")]
    public string mensajePrompt = "Recoger ítem";

    [Header("Efectos al recoger")]
    public int monedasQueDa = 0;

    public AudioClip sonidoRecoger;

    [Header("Evento Extra (Opcional)")]
    public UnityEvent alRecoger;

    public void Interactuar()
    {
        if (sonidoRecoger != null)
        {
            AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position);
        }

        alRecoger?.Invoke();

        
        PlayerManager player = FindFirstObjectByType<PlayerManager>();
        if (player != null)
        {
            if (monedasQueDa > 0)
            {
                player.AddCoins(monedasQueDa);
            }
        }

        Destroy(gameObject);
    }
}