using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerHealth : MonoBehaviour
{
    private CharacterController controller;

    private Vector3 currentCheckpoint;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        // 初期位置をチェックポイント
        currentCheckpoint = transform.position;
    }

    public void SetCheckpoint(Vector3 point)
    {
        currentCheckpoint = point;

        Debug.Log("チェックポイント更新");
    }

    public void TakeDamage()
    {
        Debug.Log("ダメージ");

        RespawnManager.Instance.RespawnPlayer(
            transform,
            controller,
            currentCheckpoint
        );
    }
}