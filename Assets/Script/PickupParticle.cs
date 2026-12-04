//using UnityEngine;

//public class PickupParticle : MonoBehaviour
//{
//    [Header("Partícula que genera el objeto")]
//    public ParticleSystem spawnParticlesPrefab;
//    public Vector3 particleOffset = Vector3.zero;
//    public float particleDestroyDelay = 3f;
//    public bool attachParticleToObject = true;

//    [Header("Sonido al tocar el objeto")]
//    public AudioClip pickupClip;
//    [Range(0f, 1f)] public float pickupVolume = 1f;

//    private bool collected = false;

//    private void Start()
//    {
//        SpawnParticle();
//    }

//    private void SpawnParticle()
//    {
//        if (spawnParticlesPrefab == null) return;

//        Vector3 spawnPos = transform.position + particleOffset;
//        ParticleSystem particles = Instantiate(spawnParticlesPrefab, spawnPos, Quaternion.identity);

//        if (attachParticleToObject)
//        {
//            particles.transform.SetParent(transform);
//        }
//        else if (particleDestroyDelay > 0f)
//        {
//            Destroy(particles.gameObject, particleDestroyDelay);
//        }

//        particles.Play();
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (collected) return;

//        if (other.CompareTag("Player"))
//        {
//            Collect();
//        }
//    }

//    private void OnCollisionEnter(Collision collision)
//    {
//        if (collected) return;

//        if (collision.gameObject.CompareTag("Player"))
//        {
//            Collect();
//        }
//    }

//    private void Collect()
//    {
//        collected = true;

//        if (pickupClip != null)
//        {
//            AudioSource.PlayClipAtPoint(pickupClip, transform.position, pickupVolume);
//        }

//        Destroy(gameObject);
//    }
//}