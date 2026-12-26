using UnityEngine;

public class LightCollider : MonoBehaviour
{
    Light flashlightsLight;
    WolfScript wolfHitByLight;
    SheepScript sheepHitByLight;


    void Awake()
    {
        if (GetComponentInParent<Light>() != null)
        {
            flashlightsLight = GetComponentInParent<Light>();
        }
        else
        {
            Debug.Log("No light here, bro.");
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (flashlightsLight.enabled)
        {
            if (other.CompareTag("Wolf"))
            {
                wolfHitByLight = other.GetComponent<WolfScript>();
                if (wolfHitByLight != null)
                {
                    wolfHitByLight.wasLitByFlashlight = true;
                    Debug.Log($" {other.name} was lit, revealing the wolf!");
                }
            }
            else if (other.CompareTag("Sheep"))
            {
                sheepHitByLight = other.GetComponent<SheepScript>();
                sheepHitByLight.isLitByFlashlight = true; 
                Debug.Log($" {other.name} was lit.");
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sheep"))
        {
            sheepHitByLight = other.GetComponent<SheepScript>();
            sheepHitByLight.isLitByFlashlight = false; // Signal the sheep that it's no longer lit

            sheepHitByLight.OnFlashlightTurnOff(); // Trigger fade logic
            Debug.Log($" {other.name} is no longer lit.");
        }
    }

}