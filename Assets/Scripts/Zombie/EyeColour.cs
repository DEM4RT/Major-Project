using UnityEngine;

public class EyeColour : MonoBehaviour
{
    private Renderer rend;

    private void Awake()
    {
        // Find the Skinned Mesh Renderer in the zombie's children
        rend = GetComponentInChildren<Renderer>();
    }

    public void SetColour(int colour)
    {
        // Get the eye material (element 1)
        Material eyeMaterial = rend.materials[1];

        // Determine the new eye colour
        Color newColour = Color.white;

        switch (colour)
        {
            case 1:
                // Green
                newColour = Color.green;
                break;

            case 2:
                // Orange
                newColour = Color.orange;
                break;

            case 3:
                // Red
                newColour = Color.red;
                break;
        }

        // Apply the new colour to the URP/Lit Base Color
        eyeMaterial.SetColor("_BaseColor", newColour);
    }
}