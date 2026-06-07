using UnityEngine;
using UnityEngine.InputSystem;


public class Camnera : MonoBehaviour
{
  public Transform cameraTransform;

    void Update()
    {
        Vector3 forward = cameraTransform.forward;
        forward.y = 0f; 

        if (forward.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(forward);
        }
    }
}
