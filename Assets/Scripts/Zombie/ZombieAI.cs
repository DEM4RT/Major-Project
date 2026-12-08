using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Detection")]
    [SerializeField] private float closeDetectRadius = 4;

    [Header("Combat")]
    [SerializeField] private float attackRange = 3;
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float attackCooldown = 1;

    [Header("Movement")]
    [SerializeField] private float walkRadius = 8;
    [SerializeField] private float walkInterval = 4;

    [Header("Investigation")]
    [SerializeField] private float investigationTime = 5;

    [Header("Death")]
    [SerializeField] private AnimationClip deathclip;

    private SpawnManager spawnManager;
    private ZombieHearing hearing;
    private ZombieFOV fieldOfView;
    private Animator animator;
    private NavMeshAgent agent;
    private Vector3 investigationPosition;
    private float investigationEndTime;
    private bool isInvestigating;
    private Node behaviourTree;
    private float nextAttackTime;
    private float nextWalkTime;
    private bool isDead;
    public TextMeshProUGUI stateText;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        agent.stoppingDistance = attackRange * 0.7f;
        agent.autoBraking = true;

        hearing = GetComponent<ZombieHearing>();
        fieldOfView = GetComponent<ZombieFOV>();
        spawnManager = FindAnyObjectByType<SpawnManager>();

        BuildBehaviourTree();
    }

    private void Update()
    {
        if (isDead)
        {
            return;
        }

        behaviourTree.Tick();

        UpdateAnimations();

        stateText.text = stateText.text;
    }

    // Setting up the behavior tree structure
    private void BuildBehaviourTree()
    {
        Node attackSequence = new Sequence(new List<Node>
            {
                new ActionNode(IsPlayerInAttackRange),
                new ActionNode(AttackPlayer)
            });

        Node chaseSequence = new Sequence(new List<Node>
            {
                new ActionNode(IsPlayerDetected),
                new ActionNode(ChasePlayer)
            });

        Node walkingAction = new ActionNode(Walk);
        Node investigationAction = new ActionNode(Investigate);

        // Attack first, then chase, investigate and then walk if the player is not detected
        behaviourTree = new Selector(new List<Node>
            {
                attackSequence,
                chaseSequence,
                investigationAction,
                walkingAction
            });
    }

    // Check if the player is close enoough to chase
    private NodeState IsPlayerDetected()
    {
        if (player == null || fieldOfView == null)
        {
            return NodeState.Failure;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (fieldOfView.canSeePlayer || distance <= closeDetectRadius)
        {
            stateText.text = "Player is detected";
            return NodeState.Success;
        }

        return NodeState.Failure;
    }

    // Check if the player is close enough to attack
    private NodeState IsPlayerInAttackRange()
    {
        if (player == null)
        {
            return NodeState.Failure;
        }

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            stateText.text = "Player is in attacking range";
            return NodeState.Success;
        }

        return NodeState.Failure;
    }

    // Move towards the player
    private NodeState ChasePlayer()
    {
        agent.isStopped = false;

        agent.SetDestination(player.position);

        FacePlayer();

        stateText.text = "Chasing Player";

        return NodeState.Running;
    }

    // Attack the player
    private NodeState AttackPlayer()
    {
        if (player == null)
        {
            return NodeState.Failure;
        }

        // Stop the zombie from moving while attacking
        agent.isStopped = true;
        //agent.ResetPath();
        //agent.velocity = Vector3.zero;

        FacePlayer();

        // Attack when the cooldown has finished
        if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            if (animator != null)
            {
                animator.SetTrigger("IsAttacking");
            }

            PlayerHealth playerHealth = player.GetComponentInParent<PlayerHealth>();

            if (playerHealth != null)
            {
                stateText.text = "Attacking player";
                playerHealth.TakeDamage(attackDamage);
            }
        }

        return NodeState.Running;
    }

    // Walk to random points when the player is not detected
    private NodeState Walk()
    {
        agent.isStopped = false;

        // Wait until its time to choose another direction
        if (Time.time < nextWalkTime && (agent.pathPending || agent.remainingDistance > agent.stoppingDistance))
        {
            stateText.text = "Walking";
            return NodeState.Running;
        }

        Vector3 randomPoint = transform.position + Random.insideUnitSphere * walkRadius;

        NavMeshHit hit;

        // Only walk to a point on the NavMesh
        if (NavMesh.SamplePosition(randomPoint, out hit, walkRadius, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }

        nextWalkTime = Time.time + walkInterval;

        return NodeState.Running;
    }

    // Stop the zombie from moving and attacking when it dies
    public void Die()
    {
        // If the zombie is already dead, do nothing
        if (isDead)
        {
            return;
        }

        // Set the zombie as dead
        isDead = true;

        stateText.text = "Dead";

        // Tell the spawn manager that a zombie has been killed 
        spawnManager.ZombiesKilled();

        // Stop the zombie from moving and attacking
        if (agent != null && agent.enabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            agent.enabled = false;
        }

        // Play the death animation
        animator.SetBool("IsDead", true);
        Debug.Log("Death triggered: " + animator.GetBool("IsDead"));

        // Destroy the zombie after the death animation has finished
        Destroy(gameObject, deathclip.length);
    }

    // Set the player target for the zombie
    public void SetPlayer(Transform target)
    {
        player = target;

        if (fieldOfView != null)
        {
            fieldOfView.player = target.gameObject;
        }
    }

    private void FacePlayer()
    {
        // Turn to face the player
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.deltaTime);
        }
    }

    private NodeState Investigate()
    {
        // Check if the zombie has heard a noise
        if (hearing == null || !hearing.HasHeardNoise)
        {
            return NodeState.Failure;
        }

        // If the zombie is not already investigating or if the investigation position has changed, set the investigation position and end time
        if (!isInvestigating || investigationPosition != hearing.LastHeardPosition)
        {
            
            investigationPosition = hearing.LastHeardPosition;
            investigationEndTime = Time.time + investigationTime;
            isInvestigating = true;
        }

        agent.isStopped = false;
        agent.SetDestination(investigationPosition);

        // Check if the zombie has reached the investigation position
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.isStopped = true;

            // If the zombie has reached the investigation position, wait for the investigation time
            if (Time.time >= investigationEndTime)
            {
                isInvestigating = false;
                hearing.ResetNoise();
                agent.isStopped = false;
                return NodeState.Success;
            }
        }
        stateText.text = "Investigating sound";
        return NodeState.Running;
    }

    private void UpdateAnimations()
    {
        if (animator == null || agent == null)
        {
            return;
        }

        float speed = agent.velocity.magnitude;

        animator.SetFloat("Speed", speed);
    }
}
