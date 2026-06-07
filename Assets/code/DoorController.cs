using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class DoorController : MonoBehaviour
{
    [Header("扉")]
    [SerializeField] private Transform door;

    [Header("扉コライダー")]
    [SerializeField] private Collider doorCollider;

    [Header("UI")]
    [SerializeField] private GameObject interactUI;

    [SerializeField] private Text interactText;

    [Header("設定")]
    [SerializeField] private float openAngle = 90f;

    [SerializeField] private float openSpeed = 5f;

    // 回転終了判定
    [SerializeField] private float rotationThreshold = 1f;

    private bool isOpen = false;

    private bool playerInRange = false;

    // 内側にいるか
    private bool playerIsInside = false;

    // 稼働中か
    private bool isMoving = false;

    private Quaternion closedRotation;
    private Quaternion targetRotation;

    void Start()
    {
        closedRotation = door.localRotation;
        targetRotation = closedRotation;

        if (interactUI != null)
        {
            interactUI.SetActive(false);
        }
    }

    void Update()
    {
        //================ UI =================

        if (interactUI != null)
        {
            interactUI.SetActive(playerInRange);
        }

        if (playerInRange && interactText != null)
        {
            interactText.text =
                isOpen ? "E : 閉じる" : "E : 開く";
        }

        //================ 入力 =================

        if (playerInRange &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            ToggleDoor();
        }

        //================ ドア回転 =================

        door.localRotation = Quaternion.Slerp(
            door.localRotation,
            targetRotation,
            openSpeed * Time.deltaTime
        );

        //================ 稼働判定 =================

        float angleDifference =
            Quaternion.Angle(
                door.localRotation,
                targetRotation
            );

        // 動いてる
        if (angleDifference > rotationThreshold)
        {
            isMoving = true;

            //  稼働中はコライダーOFF
            if (doorCollider != null)
            {
                doorCollider.enabled = false;
            }
        }
        else
        {
            // 停止
            if (isMoving)
            {
                isMoving = false;

                //  停止したらコライダーON
                if (doorCollider != null)
                {
                    doorCollider.enabled = true;
                }
            }
        }
    }

    //================ センサーから呼ばれる =================

    public void SetPlayerInRange(bool value, bool isInside)
    {
        playerInRange = value;
        playerIsInside = isInside;
    }

    //================ 開閉 =================

    void ToggleDoor()
    {
        isOpen = !isOpen;

        float angle;

        // 内側/外側で開く方向変更
        if (playerIsInside)
        {
            angle = -openAngle;
        }
        else
        {
            angle = openAngle;
        }

        targetRotation = isOpen
            ? closedRotation * Quaternion.Euler(0, angle, 0)
            : closedRotation;
    }
}