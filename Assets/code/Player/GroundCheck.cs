using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;

    public int ContactCount { get; private set; }

    private void OnTriggerEnter(Collider other)
    {
        if (IsGround(other))
        {
            ContactCount++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (IsGround(other))
        {
            ContactCount--;
        }
    }

    private bool IsGround(Collider other)
    {
        return ((1 << other.gameObject.layer) & groundMask) != 0;
    }
}