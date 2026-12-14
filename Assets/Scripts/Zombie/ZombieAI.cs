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
    [SerializeField] public float attackDamage = 10;
    //[SerializeField] private float attackCooldown = 1;

    [Header("Movement")]
    [SerializeField] private float walkRadius = 8;
    [SerializeField] private float walkInterval = 4;

    [Header("Investigation")]
    [SerializeField] private float investigationTime = 5;

    [Header("Animations")]
    [SerializeField] private AnimationClip deathClip;
    [SerializeField] private AnimationClip attackClip;

    private PlayerHealth playerHealth;
    private SpawnManager spawnManager;
    private ZombieHearing hearing;
    private ZombieFOV fieldOfView;
    private Animator animator;
    public NavMeshAgent agent;
    private StatsManager stats;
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
        // Reference to navmesh agent
        agent = GetComponent<NavMeshAgent>();

        // Reference to animator
        animator = GetComponent<Animator>();

        // Stop the enemy from moving when its close to the player, so it can attack
        agent.stoppingDistance = attackRange * 0.7f;
        // Make the zombie slow down when it gets close to the player
        agent.autoBraking = true;

        // Reference to the hearing script
        hearing = GetComponent<ZombieHearing>();
        // Reference to the field of view script
        fieldOfView = GetComponent<ZombieFOV>();
        // Find the spawn manager
        spawnManager = FindAnyObjectByType<SpawnManager>();
        // Find the stats manager
        stats = FindAnyObjectByType<StatsManager>();

        // Create the behavior tree
        BuildBehaviourTree();
    }

    private void Update()
    {
        // Stop updating the enemy if its dead
        if (isDead)
        {
            return;
        }

        // Update the behavior tree to decide what the zombie should do
        behaviourTree.Tick();

        // Update the animations based on the zombies movement
        UpdateAnimations();
    }

    // Setting up the behavior tree structure
    private void BuildBehaviourTree()
    {
        // Attack sequence checks if the player is in the attack range before attacking the player
        Node attackSequence = new Sequence(new List<Node>
            {
                new ActionNode(IsPlayerInAttackRange),
                new ActionNode(AttackPlayer)
            });

        // Chase sequence checks if the player is detected before chasing the player
        Node chaseSequence = new Sequence(new List<Node>
            {
                new ActionNode(IsPlayerDetected),
                new ActionNode(ChasePlayer)
            });

        // Individual action nodes for walking and investigating sound, these are used when the player is not being attacked or chased
        Node walkingAction = new ActionNode(Walk);
        Node investigationAction = new ActionNode(Investigate);

        // The selector checks each behavior in order. Attack first, then chase, investigate and then walk if the player is not detected
        behaviourTree = new Selector(new List<Node>
            {
                attackSequence,
                chaseSequence,
                investigationAction,
                walkingAction
            });
    }

    // Check if the player is visible or in a close enoough radius
    private NodeState IsPlayerDetected()
    {
        // Calculate the distance between the zombie and the player
        float distance = Vector3.Distance(transform.position, player.position);

        // The player is detected if theyre close to the zombie or in its fov
        if (fieldOfView.canSeePlayer || distance <= closeDetectRadius)
        {
            // Update the zombies state text to show that the player is detected
            stateText.text = "Player is detected";
            return NodeState.Success;
        }

        // Return failure if the player is not detected
        return NodeState.Failure;
    }

    // Check if the player is close enough to attack
    private NodeState IsPlayerInAttackRange()
    {
        // Calculate the distance between the zombie and the player
        float distance = Vector3.Distance(transform.position, player.position);

        // Check if the player is in the attack range of the zombie
        if (distance <= attackRange)
        {
            // Update the zombies state text to show that the player is in attack range
            stateText.text = "Player is in attacking range";
            return NodeState.Success;
        }

        // Return failure if the player is too far away
        return NodeState.Failure;
    }

    // Move towards the players position
    private NodeState ChasePlayer()
    {
        // Allow the zombie to move
        agent.isStopped = false;

        // Set the destination of the zombie to the players position
        agent.SetDestination(player.position);

        // Rotate the zombie to face the player
        FacePlayer();

        // Update the zombies state text to show that it is chasing the player
        stateText.text = "Chasing Player";

        // Return running so the zombie continues to chase the player until another behavior takes over
        return NodeState.Running;
    }

    // Attack the player
    private NodeState AttackPlayer()
    {
        // Stop the zombie from moving while attacking
        agent.isStopped = true;

        // Make the zombie face the player
        FacePlayer();

        // Check if the attack cooldown has finished
        if (Time.time >= nextAttackTime)
        {
            // Play the attack animation
            animator.SetTrigger("IsAttacking");

            // Deal damage to the player
            playerHealth.TakeDamage(attackDamage);

            // Set the next time the zombie is allowed to attack to the length of the animation
            nextAttackTime = Time.time + attackClip.length;

            // Update the zombies state text to show that it is attacking the player
            stateText.text = "Attacking player";
        }
        // Return running to allow the zombie to continue attacking the player until another behavior takes over
        return NodeState.Running;
    }

    // Walk to random points when the player is not detected
    private NodeState Walk()
    {
        // Allow the zombie to move
        agent.isStopped = false;

        // Check if the walking interval has not finished and if the zombie is still moving to its current destination
        if (Time.time < nextWalkTime && (agent.pathPending || agent.remainingDistance > agent.stoppingDistance))
        {
            // Update the zombies state text to show that it is walking
            stateText.text = "Walking";
            // Return running to allow the zombie to continue walking until another behavior takes over
            return NodeState.Running;
        }

        // Choose a random point within the walk radius to walk to
        Vector3 randomPoint = transform.position + Random.insideUnitSphere * walkRadius;

        // Store the closest point on the navmesh to the random point
        NavMeshHit hit;

        // Check if the random point is valid on the navmesh
        if (NavMesh.SamplePosition(randomPoint, out hit, walkRadius, NavMesh.AllAreas))
        {
            // Set the valid random point as the destination for the zombie to walk to
            agent.SetDestination(hit.position);
        }

        // Set the next time the zombie is allowed to walk to a new random point
        nextWalkTime = Time.time + walkInterval;

        // Keep the zombie walking until another behavior takes over
        return NodeState.Running;
    }

    // Handle what happens when the zombie dies
    public void Die()
    {
        // If the zombie is already dead, do nothing
        if (isDead)
        {
            return;
        }

        // Set the zombie as dead
        isDead = true;

        // Update the zombies state text to show that it is dead
        stateText.text = "Dead";

        // Tell the spawn manager that a zombie has been killed so the zombie count can be updated
        spawnManager.ZombiesKilled();

        // Update the amount of zombies killed in the stats
        stats.TotalZombiesKilled();

        // Check if the navmesh agent is enabled before trying to stop it
        if (agent.enabled)
        {
            // Check if the agent is on the navmesh
            if (agent.isOnNavMesh)
            {
                // Stop the zombie from moving and reset its path
                agent.isStopped = true;
                agent.ResetPath();
            }

            // Disable the navmesh agent so it cannot move anymore
            agent.enabled = false;
        }

        // Play the death animation
        animator.SetBool("IsDead", true);

        // Destroy the zombies game object once the death animation has finished
        Destroy(gameObject, deathClip.length);
    }

    // Set the player target for the zombie
    public void SetPlayer(Transform target)
    {
        // Store the players position so the zombie can detect, chase, and attack the player
        player = target;

        // Reference to the player health script
        playerHealth = player.GetComponentInParent<PlayerHealth>();

        // Set the player game object for the field of view script so it can detect the player
        fieldOfView.player = target.gameObject;
    }

    private void FacePlayer()
    {
        // Calculate the direction from the zombie to the player
        Vector3 direction = player.position - transform.position;
        // Ignore the y axis to prevent the zombie from tilting up or down when facing the player
        direction.y = 0;

        // If the direction is not zero, rotate the zombie to face the player
        if (direction != Vector3.zero)
        {
            // Calculate the roation needed to face the player
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            // Smoothly rotate the zombie towards the player over time
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10 * Time.deltaTime);
        }
    }

    // Make the zombie move towards the last position where it heard a sound
    private NodeState Investigate()
    {
        // Check if the zombie has heard a noise
        if (!hearing.HasHeardNoise)
        {
            // Return failure so walking can continue
            return NodeState.Failure;
        }

        // If the zombie is not already investigating or if the investigation position has changed, set the investigation position and end time
        if (!isInvestigating || investigationPosition != hearing.LastHeardPosition)
        {
            // Store the position of the last heard noise
            investigationPosition = hearing.LastHeardPosition;

            // Set the time when the investigation is finished
            investigationEndTime = Time.time + investigationTime;

            // Set the zombie as currently investigating
            isInvestigating = true;
        }

        // Allow the zombie to move towards the noise
        agent.isStopped = false;
        // Set the position of the noise as the zombies next destination
        agent.SetDestination(investigationPosition);

        // Check if the zombie has reached the investigation position
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            // Stop the zombie once it reaches the position of the noise
            agent.isStopped = true;

            // Check if the investigation time has finished
            if (Time.time >= investigationEndTime)
            {
                // Set the zombies as no longer investigating
                isInvestigating = false;
                // Clear the stored noise so it no longer thinks theres a noise to investigate
                hearing.ResetNoise();
                // Allow the zombie to move again
                agent.isStopped = false;
                // Signal that the investigation has finished
                return NodeState.Success;
            }
        }
        // Update the zombies state text to show that its investigating a sound
        stateText.text = "Investigating sound";
        // Return running as the zombies still investigating
        return NodeState.Running;
    }

    // Update the zombies animations based on its movement speed
    private void UpdateAnimations()
    {
        // Get the zombies movement speed
        float speed = agent.velocity.magnitude;
        // Pass the movement speed to the animator
        animator.SetFloat("Speed", speed);
    }
}
