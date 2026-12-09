using UnityEngine;
using UnityEngine.AI;

public class EnemyNavigation : MonoBehaviour
{
    // Define los posibles estados del enemigo
    public enum EnemyState
    {
        Idle,
        Chasing,
        Attacking,
        Dead
    }

    [Header("Estado actual")]
    public EnemyState currentState = EnemyState.Idle;

    [Header("Detección y persecución")]
    public float chaseRange = 18f;      // Distancia a la que empiezan a perseguirte
    public float loseTargetRange = 24f; // Distancia a la que dejan de seguirte si te alejas

    public NavMeshAgent agent;
    public Transform target;
    public Animator enemyAnimator;
    public bool isDead = false;

    [Header("Sonido al caminar")]
    public AudioSource audioSource;
    public AudioClip walkClip;
    public float stepInterval = 0.45f;
    private float nextStepTime = 0f;

    void Start()
    {
        // Inicializa componentes y busca al jugador automáticamente
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            target = playerObj.transform;

        if (enemyAnimator == null)
            enemyAnimator = GetComponentInChildren<Animator>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        // Según el tipo de enemigo
        if (CompareTag("EnemyFast"))
        {
            stepInterval = 0.25f; // Pasos más rápidos
        }
        else if (CompareTag("EnemyTank"))
        {
            stepInterval = 0.75f; // Pasos más lentos y pesados
        }
        else
        {
            stepInterval = 0.45f; // Ritmo normal 
        }

        ChangeState(EnemyState.Idle);
        InvokeRepeating("UpdateTarget", 0.5f, 0.5f);
    }

    void Update()
    {

        // Si el enemigo está muerto

        if (isDead || currentState == EnemyState.Dead)
        {
            HandleDeadState();
            return;
        }

        // Si no hay objetivo, vuelve al estado Idle

        if (target == null)
        {
            ChangeState(EnemyState.Idle);
            HandleIdleState();
            return;
        }
        
        float distancia = GetHorizontalDistanceToTarget();

        if (currentState == EnemyState.Idle && distancia <= chaseRange)
        {
            ChangeState(EnemyState.Chasing);
        }
        else if (currentState == EnemyState.Chasing && distancia > loseTargetRange)
        {
            ChangeState(EnemyState.Idle);
        }

        // Maneja el comportamiento según el estado actual

        switch (currentState)
        {
          
            case EnemyState.Idle:
                HandleIdleState();
                break;

            case EnemyState.Chasing:
                HandleChasingState();
                break;

            case EnemyState.Attacking:
                HandleAttackingState();
                break;

            case EnemyState.Dead:
                HandleDeadState();
                break;
        }
    }

    // Calcula la distancia horizontal al objetivo 
    private float GetHorizontalDistanceToTarget()
    {
        Vector3 posEnemigo = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 posJugador = new Vector3(target.position.x, 0f, target.position.z);
        return Vector3.Distance(posEnemigo, posJugador);
    }

    // Cambia el estado del enemigo y ajusta el comportamiento según el nuevo estado
    public void ChangeState(EnemyState newState)
    {
        if (currentState == EnemyState.Dead && newState != EnemyState.Dead)
            return;

        if (currentState == newState)
            return;

        currentState = newState;

        switch (currentState)
        {
            case EnemyState.Idle:
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = true;
                    agent.ResetPath();
                }

                if (enemyAnimator != null)
                    enemyAnimator.SetBool("IsMoving", false);
                break;

            case EnemyState.Chasing:
                if (agent != null && agent.isOnNavMesh)
                {
                    agent.isStopped = false;
                    agent.destination = target.position;
                }
                break;

            case EnemyState.Attacking:
                if (agent != null && agent.isOnNavMesh)
                    agent.isStopped = true;

                if (enemyAnimator != null)
                    enemyAnimator.SetBool("IsMoving", false);
                break;

            case EnemyState.Dead:
                isDead = true;
                if (agent != null && agent.isOnNavMesh)
                    agent.isStopped = true;

                if (enemyAnimator != null)
                {
                    enemyAnimator.SetBool("IsMoving", false);
                    enemyAnimator.SetTrigger("Die");
                }
                break;
        }
    }

    private void HandleIdleState() 
    {
        if (agent != null && agent.isOnNavMesh && !agent.isStopped) 
            agent.isStopped = true;

        if (enemyAnimator != null) 
            enemyAnimator.SetBool("IsMoving", false);
    }

    private void HandleChasingState()
    {
        if (agent != null && agent.isOnNavMesh && agent.isStopped)
            agent.isStopped = false;

        bool isMoving = agent != null && agent.isOnNavMesh && agent.velocity.magnitude > 0.1f;

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", isMoving);

        if (isMoving && audioSource != null && walkClip != null && Time.time >= nextStepTime)
        {
            audioSource.PlayOneShot(walkClip);
            nextStepTime = Time.time + stepInterval;
        }
    }

    private void HandleAttackingState()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", false);

        if (target != null)
        {
            Vector3 lookPos = new Vector3(target.position.x, transform.position.y, target.position.z);
            transform.LookAt(lookPos);
        }
    }

    private void HandleDeadState()
    {
        if (agent != null && agent.isOnNavMesh)
            agent.isStopped = true;

        if (enemyAnimator != null)
            enemyAnimator.SetBool("IsMoving", false);
    }

    // Actualiza el destino                   
    private void UpdateTarget()
    {
        if (isDead || currentState != EnemyState.Chasing || target == null)
            return;
 
        if (agent != null && agent.isOnNavMesh)
        {
            agent.destination = target.position;
        }
    }

    public void Die()
    {
        if (currentState == EnemyState.Dead)
            return;

        Debug.Log("Enemy has died!");
        ChangeState(EnemyState.Dead);
    }
}