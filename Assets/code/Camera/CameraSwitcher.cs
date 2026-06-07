using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraSwitcher : MonoBehaviour
{
    public CinemachineCamera tutorialCam;
    public CinemachineCamera gameCam;

    public CinemachineSplineDolly dolly; // レール

    public float speed = 0.2f;
    float t = 0;

    void Start()
    {
        tutorialCam.Priority = 20;
        gameCam.Priority = 10;
    }

    void Update()
    {
        // 演出カメラが有効なときだけ動かす
        if (tutorialCam.Priority > gameCam.Priority)
        {
            t += Time.deltaTime * speed;
            dolly.CameraPosition = t;
        }
    }

    // Input Actions用
    public void OnSwitchCamera(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            SwitchToGameCamera();
        }
    }

    // UIボタンから呼ぶ用
    public void SwitchToGameCamera()
    {
        tutorialCam.Priority = 5;
        gameCam.Priority = 20;

        Debug.Log("カメラ切り替え！");
    }
}