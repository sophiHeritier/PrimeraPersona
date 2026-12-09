
using UnityEngine;

public class EnemyDrop : MonoBehaviour
{
    [Header("Experiencia al recoger")]
    public int experienceToAdd = 1;
    public float radioRecoleccion = 1.8f; // Distancia automática para recogerlo con CharacterController

    [Header("Partícula al generarse (opcional)")]
    public ParticleSystem spawnParticlesPrefab;
    public Vector3 particleOffset = Vector3.zero;
    public float particleDestroyDelay = 3f; // Tiempo en segundos antes de destruir la partícula generada

    [Header("Sonido al recoger")]
    public AudioClip pickupClip;
    [Range(0f, 1f)] public float pickupVolume = 1f;

    private bool collected = false;
    private Transform playerTransform;
    private PlayerManager playerManager;

    private void Start()
    {
        // Particulas asignadas
        if (spawnParticlesPrefab != null)
        {
            Vector3 spawnPos = transform.position + particleOffset; // Aparece al medio
            ParticleSystem particles = Instantiate(spawnParticlesPrefab, spawnPos, Quaternion.identity);
            particles.transform.SetParent(transform);
            particles.Play(true);
            Destroy(particles.gameObject, particleDestroyDelay);
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player"); // Busca el objeto del jugador automáticamente
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerManager = playerObj.GetComponent<PlayerManager>();
        }

        if (playerManager == null)
        {
            playerManager = FindFirstObjectByType<PlayerManager>();
        }
    }

    private void Update()
    {
        if (collected || playerTransform == null) return; // Si ya fue recogido o no hay jugador, no hace nada

        // Comprueba la distancia horizontal para que CharacterController lo agarre siempre al pasar cerca
        Vector3 posDrop = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 posPlayer = new Vector3(playerTransform.position.x, 0f, playerTransform.position.z);

        // Distancia horizontal entre el drop y el jugador
        if (Vector3.Distance(posDrop, posPlayer) <= radioRecoleccion)
        {
            Collect();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (collected) return;
        collected = true;

        if (playerManager != null)
        {
            playerManager.AddExperience(experienceToAdd);
        }

        if (pickupClip != null)
        {
            AudioSource.PlayClipAtPoint(pickupClip, transform.position, pickupVolume);
        }

        Destroy(gameObject);
    }
}