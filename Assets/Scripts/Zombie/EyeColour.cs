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
        if (rend == null) return;

        // Get the eye material (element 1)
        Material eyeMaterial = rend.materials[1];

        // Determine the new eye colour
        Color newColour = Color.white;

        switch (colour)
        {
            case 1:
                newColour = Color.green;
                break;

            case 2:
                newColour = new Color(1f, 0.5f, 0f);
                break;

            case 3:
                newColour = Color.red;
                break;
        }

        // Apply the new colour to the URP/Lit Base Color
        eyeMaterial.SetColor("_BaseColor", newColour);

        // Debug the applied colour
        Debug.Log("Applied eye colour: " + eyeMaterial.GetColor("_BaseColor"));
    }
}