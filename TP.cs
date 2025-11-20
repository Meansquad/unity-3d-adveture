
using UnityEngine;

public class TeleportOnTouch : MonoBehaviour
{
    [Header("Waar moet de speler naartoe teleporteren?")]
    public Transform teleportTarget;

    [Header("Tag van het blok dat teleport activeert")]
    public string triggerTag = "TeleportBlock";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(triggerTag))
        {
            // Teleport speler naar doel
            transform.position = teleportTarget.position;
        }
    }
}