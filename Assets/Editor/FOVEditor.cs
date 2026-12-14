using UnityEngine;
using UnityEditor;

// Allows the zombies FOV to be visualised in the scene view
[CustomEditor(typeof(ZombieFOV))]
public class FOVEditor : Editor
{
    // Call automaticly by Unity when the scene view is running
    private void OnSceneGUI()
    {
        // Reference to the zombie fov component
        ZombieFOV fov = (ZombieFOV)target;
        // Set the drawning colour to white
        Handles.color = Color.white;
        // Draw a 360' wire arc around the zombie to represent the zombies detection radius
        Handles.DrawWireArc(fov.transform.position, Vector3.up, Vector3.forward, 360, fov.radius);
        
        // Calculate the direction of the left edge of the zombies fov using half of the fov angle in the negative direction
        Vector3 viewAngle1 = DirectionFromAngle(fov.transform.eulerAngles.y, -fov.angle / 2);
        // Calculate the direction of the right edge of the zombies fov using half of the fov angle in the positive direction
        Vector3 viewAngle2 = DirectionFromAngle(fov.transform.eulerAngles.y, fov.angle / 2);

        // Set the drawning colour to yellow
        Handles.color = Color.yellow;
        // Draw a line from the zombie towards the left edge of its fov
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle1 * fov.radius);
        // Draw a line from the zombie towards the right edge of its fov
        Handles.DrawLine(fov.transform.position, fov.transform.position + viewAngle2 * fov.radius);

        // Check if the zombie can currently see the player
        if (fov.canSeePlayer)
        {
            // Change the drawing colour to green
            Handles.color = Color.green;
            // Draw a line to the player from the zombie to show its been detected 
            Handles.DrawLine(fov.transform.position, fov.player.transform.position);
        }
    }

    // Calculate a direction vector based on the zombies rotation and given angle
    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        // Add the zombies yaxis rotation to the specified viewing angle
        angleInDegrees += eulerY;

        // Convert the angle from degrees to radians and calculate the direction vector. Sin determins the x direction and cos determins the z direction
        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
}
