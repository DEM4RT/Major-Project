using UnityEngine;

public class ZombieHearing : MonoBehaviour
{
    [Header("Hearing Settings")]
    [SerializeField] private float hearingRange = 15;
    
    private Vector3 lastHeardPosition;
    private bool hasHeardNoise;

    public Vector3 LastHeardPosition => lastHeardPosition;
    public bool HasHeardNoise => hasHeardNoise;

    // Check wether the zombie has heard a sound and if it is within range
    public void HeardSound(Vector3 noisePosition, float noiseRange)
    {
        // Calculate the distance between the zombie and the noise
        float distance = Vector3.Distance(transform.position, noisePosition);

        // Check if the noice is in both hearing range and the noises range
        if (distance <= hearingRange && distance <= noiseRange)
        {
            // Store the position where the noise was made
            lastHeardPosition = noisePosition;
            // Indicate that the zombie has heard the noise
            hasHeardNoise = true;
            Debug.Log("Zombie heard a noise!");
        }
        // If not the noise is outside the hearing range
        else
        {
            Debug.Log("Noise is too far away!");
        }

        //Debug.Log("Distance to noise: " + distance);
        //Debug.Log("Hearing range: " + hearingRange);
        //Debug.Log("Noise range: " + noiseRange);
    }

    // Forget the last heard sound
    public void ResetNoise()
    {
        hasHeardNoise = false;
    }
}
