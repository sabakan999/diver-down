using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class RespawnManager : MonoBehaviour
{
    public static RespawnManager Instance;

    [Header("フェード")]
    [SerializeField] private Image fadeImage;

    [SerializeField] private float fadeSpeed = 2f;

    // リスポーン中フラグ
    private bool isRespawning = false;

    private void Awake()
    {
        Instance = this;
    }

    public void RespawnPlayer(
        Transform player,
        CharacterController controller,
        Vector3 respawnPoint
    )
    {
        // 多重実行防止
        if (isRespawning)
            return;

        StartCoroutine(
            RespawnCoroutine(
                player,
                controller,
                respawnPoint
            )
        );
    }

    IEnumerator RespawnCoroutine(
        Transform player,
        CharacterController controller,
        Vector3 respawnPoint
    )
    {
        isRespawning = true;

        //================ プレイヤー操作停止 =================

        PlayerController3D moveController =
            player.GetComponent<PlayerController3D>();

        if (moveController != null)
        {
            moveController.SetControlEnabled(false);
        }

        //================ フェーズ解除 =================

        PhaseController phaseController =
            player.GetComponent<PhaseController>();

        if (phaseController != null)
        {
            phaseController.ForceCancelPhase();
        }

        //================ フェードアウト =================

        yield return StartCoroutine(Fade(1f));

        //================ テレポート =================

        if (controller != null)
            controller.enabled = false;

        player.position = respawnPoint;

        Physics.SyncTransforms();

        if (controller != null)
            controller.enabled = true;

        //================ 少し待機 =================

        yield return new WaitForSeconds(0.1f);

        //================ フェードイン =================

        yield return StartCoroutine(Fade(0f));

        //================ プレイヤー操作再開 =================

        if (moveController != null)
        {
            moveController.SetControlEnabled(true);
        }

        isRespawning = false;
    }

    IEnumerator Fade(float targetAlpha)
    {
        Color color = fadeImage.color;

        while (Mathf.Abs(color.a - targetAlpha) > 0.01f)
        {
            color.a = Mathf.Lerp(
                color.a,
                targetAlpha,
                Time.deltaTime * fadeSpeed
            );

            fadeImage.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        fadeImage.color = color;
    }
}