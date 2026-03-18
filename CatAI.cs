
using System.Net;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAiTutorial : MonoBehaviour
{
    public Animator animator;

    private NavMeshAgent agent;
    public Transform player;
    public Transform debugPositionMarker;

    public LayerMask whatIsGround, whatIsPlayer;

    private float health = 100;

    // Sight
    public Transform sightPoint; // Point to draw sight rays from
    private Vector3 lastSawPlayerPosition;

    //Patroling
    private Vector3 walkPoint;
    private bool walkPointSet;
    public float walkPointRange, patrolingTime, restTime, searchTime;

    //Attacking
    public float timeBetweenAttacks;
    private bool alreadyAttacked;
    public GameObject deathScreen;

    //States
    public float sightRange, attackRange;
    private bool playerInSightRange, playerInAttackRange;
    private float patrolTimer, searchTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        patrolTimer = 0;
        searchTimer = 0;
    }

    private void Update()
    {
        //Check for sight and attack range
        bool oldInSight = playerInSightRange;
        playerInSightRange = IsPlayerInSight();
        if (oldInSight && !playerInSightRange) // Just lost sight of player
        {
            searchTimer = searchTime; // Reset search timer
        }
        playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);
        patrolTimer -= Time.deltaTime;

        if (!playerInSightRange && !playerInAttackRange)
        {
            if (searchTimer > 0) // If search timer is on, we are currently looking for player
            {
                
                searchTimer -= Time.deltaTime;
            }
            else if (patrolTimer > 0)
            {
                Patroling();
            }
            else if (patrolTimer > -restTime)
            {
                Rest();
            }
            else
            {
                patrolTimer = patrolingTime;
            }
        }
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInAttackRange && playerInSightRange) AttackPlayer();
    }

    private void Patroling()
    {
        animator.SetBool("isWalking", true);
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkPoint);

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }

    private void Rest()
    {
        animator.SetBool("isWalking", false);
        agent.SetDestination(agent.transform.position);
    }
    private void SearchWalkPoint()
    {
        //Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);
        NavMeshHit hit;

        Vector3 randomPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (NavMesh.SamplePosition(randomPoint, out hit, walkPointRange, NavMesh.AllAreas))
        {
            walkPoint = hit.position;
            debugPositionMarker.position = walkPoint;
            walkPointSet = true;
        }
    }

    private bool IsPlayerInSight()
    {
        RaycastHit hit;
        Vector3 direction = player.position - sightPoint.position;

        if (Physics.Raycast(sightPoint.position, direction, out hit, sightRange))
        {
            Debug.Log("Object " + hit.collider.name + " is between the two points.");
            if (hit.collider.name == "Player")
            {
                lastSawPlayerPosition = player.position;
                return true;
            }
        }
        return false;
    }

    private void ChasePlayer()
    {
        agent.SetDestination(player.position);
        animator.SetBool("isWalking", true);
    }

    private void AttackPlayer()
    {
        //Make sure enemy doesn't move
        agent.SetDestination(transform.position);

        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            deathScreen.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            // Time.timeScale = 0f;

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void SearchPlayerLocation()
    {
        agent.SetDestination(lastSawPlayerPosition);

        Vector3 distanceToPosition = transform.position - lastSawPlayerPosition;

        //Walkpoint reached
        if (distanceToPosition.magnitude < 1f)
            searchTimer = 0;
    }
    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0) Invoke(nameof(DestroyEnemy), 0.5f);
    }
    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }
}
