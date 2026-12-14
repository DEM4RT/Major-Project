using System.Collections;
using UnityEngine;

public class ZombieFOV : MonoBehaviour
{
    // Max distance the zombie can see the player
    public float radius;
    // Angle of zombies FOV. Changeable between 0 and 360 degrees
    [Range(0, 360)]
    public float angle;
    // Reference to the player
    public GameObject player;
    // Layermask used to identify the player
    public LayerMask targetMask;
    // Layermask used to identify objects that block the zombies vision
    public LayerMask obstructionMask;
    // Trigger if the zombie can currently see the player
    public bool canSeePlayer;

    void Start()
    {
        // If no players assigned, find the player with the tag
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        // Start a coroutine that constantly checks the zombies fov
        StartCoroutine(FOVRoutine());
    }

    private IEnumerator FOVRoutine()
    {
        // Create a delay between each check
        WaitForSeconds wait = new WaitForSeconds(0.2f);
        
        // Continuously check if the player is visible
        while (true)
        {
            // Wait for the delay before checking again
            yield return wait;

            // Run the FOV check
            FOVCheck();
        }
    }

    private void FOVCheck()
    {
        // Detect all colliders in the zombies detection radius that belong to a target layer
        Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, targetMask);

        // Check if any target objects have been detected within the radius
        if (rangeChecks.Length != 0)
        {
            // Get the transform of the first detected target
            Transform target = rangeChecks[0].transform;
            // Calculate the direction from the zombie towards the target
            Vector3 directionToTarget = (target.position - transform.position).normalized;

            // Check if the target is inside of the zombies FOV angle
            if (Vector3.Angle(transform.forward, directionToTarget) < angle / 2)
            {
                // Calculate the distance between the zombie and the target
                float distanceToTarget = Vector3.Distance(transform.position, target.position);

                // Cast a ray towards the taget to check if an obsticle is blocking the view
                if (!Physics.Raycast(transform.position, directionToTarget, distanceToTarget, obstructionMask))
                {
                    // If no obsticle, the player can be seen
                    canSeePlayer = true;
                }
                else
                {
                    // If there is an obsticle, the player cant be seen
                    canSeePlayer = false;
                }
            }
            else
            {
                // If the target is outside the fov angle, the zombie cant see it
                canSeePlayer = false;
            }
        }

        // If no targets are in the radius but the zombie previously could see the player, update the visibility status
        else if (canSeePlayer)
        {
            canSeePlayer = false;
        }
    }
}
