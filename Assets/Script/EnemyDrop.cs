using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [Header("Puntos al recoger")]
    public int pointsToAdd = 10;

    [Header("Partícula al generarse (opcional)")]
    public ParticleSystem spawnParticlesPrefab;
    public Vector3 particleOffset = Vector3.zero;
    public float particleDestroyDelay = 3f;

    [Header("Sonido al recoger")]
    public AudioClip pickupClip;
    [Range(0f, 1f)] public float pickupVolume = 1f;

    private bool collected = false;

    private void Start()
    {
        if (spawnParticlesPrefab != null)
        {
            Vector3 spawnPos = transform.position + particleOffset;
            ParticleSystem particles = Instantiate(spawnParticlesPrefab, spawnPos, Quaternion.identity);
            particles.transform.SetParent(transform);
            particles.Play();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            Collect(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collected) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Collect(collision.gameObject);
        }
    }

    private void Collect(GameObject playerObj)
    {
        collected = true;

        // Intenta sumar puntos si existe un gestor de puntaje en la escena o en el jugador
        PlayerManager playerManager = playerObj.GetComponent<PlayerManager>();
        if (playerManager == null)
            playerManager = FindFirstObjectByType<PlayerManager>();

        if (playerManager != null)
        {
            playerManager.SendMessage("AddScore", pointsToAdd, SendMessageOptions.DontRequireReceiver);
            playerManager.SendMessage("AddPoints", pointsToAdd, SendMessageOptions.DontRequireReceiver);
        }

        if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, transform.position, pickupVolume);
        }

        Destroy(gameObject);
    }
}

