using UnityEngine;

public class DoorSensor : MonoBehaviour
{
    public DoorController doorController;

    [Header("このセンサーは内側？")]
    public bool isInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        doorController.SetPlayerInRange(true, isInside);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        doorController.SetPlayerInRange(false, isInside);
    }
}