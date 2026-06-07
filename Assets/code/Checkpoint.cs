using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player =
            other.GetComponent<PlayerHealth>();

        if (player != null)
        {
            player.SetCheckpoint(transform.position);
        }
    }
}