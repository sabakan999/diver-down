using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PhaseController : MonoBehaviour
{
    [Header("すり抜け対象レイヤー")]
    [SerializeField] private LayerMask phaseTargetLayers;

    [Header("トリガーコライダー")]
    [SerializeField] private Collider triggerCollider;

    [Header("Cinemachine")]
    [SerializeField] private CinemachineDecollider decollider;

    [SerializeField] private CinemachineOrbitalFollow orbitalFollow;

    [Header("カメラ復帰速度")]
    [SerializeField] private float cameraReturnSpeed = 5f;

    [Header("押し戻し速度")]
    [SerializeField] private float moveBackSpeed = 5f;

    [Header("安全地点更新距離")]
    [SerializeField] private float safePointUpdateDistance = 0.3f;

    //================ 透視 =================

    [Header("透視対象ルート")]
    [SerializeField] private Transform seeThroughRoot;

    [Header("透明マテリアル")]
    [SerializeField] private Material transparentMaterial;

    private Renderer[] seeRenderers;
    private Material[][] originalMaterials;

    //======================================

    private int playerLayer;

    private bool isPhasing = false;

    private bool isReturning = false;

    //================ 操作制御 =================

    private bool controlEnabled = true;

    //==========================================

    private CharacterController controller;

    private Collider currentInsideObject = null;

    // 最後の安全地点
    private Vector3 lastSafePosition;

    // 前回チェック位置
    private Vector3 previousSafeCheckPosition;

    // 「侵入した瞬間」の地点
    private Vector3 enterPosition;

    //================ カメラ保存 =================

    private float topHeight;
    private float topRadius;

    private float centerHeight;
    private float centerRadius;

    private float bottomHeight;
    private float bottomRadius;

    private Coroutine cameraRoutine;

    void Awake()
    {
        playerLayer = gameObject.layer;

        controller = GetComponent<CharacterController>();

        lastSafePosition = transform.position;

        previousSafeCheckPosition = transform.position;

        enterPosition = transform.position;
    }

    void Start()
    {
        //================ カメラ初期値保存 =================

        if (orbitalFollow != null)
        {
            topHeight = orbitalFollow.Orbits.Top.Height;
            topRadius = orbitalFollow.Orbits.Top.Radius;

            centerHeight = orbitalFollow.Orbits.Center.Height;
            centerRadius = orbitalFollow.Orbits.Center.Radius;

            bottomHeight = orbitalFollow.Orbits.Bottom.Height;
            bottomRadius = orbitalFollow.Orbits.Bottom.Radius;
        }

        //================ 透視対象取得 =================

        if (seeThroughRoot != null)
        {
            seeRenderers =
                seeThroughRoot.GetComponentsInChildren<Renderer>();

            originalMaterials =
                new Material[seeRenderers.Length][];

            for (int i = 0; i < seeRenderers.Length; i++)
            {
                originalMaterials[i] =
                    seeRenderers[i].materials;
            }
        }
    }

    void Update()
    {
        //================ 操作停止 =================

        if (!controlEnabled)
        {
            // 死亡中は透過解除
            if (isPhasing)
            {
                ForceEndPhase();
            }

            return;
        }

        //========================================

        if (!isPhasing || triggerCollider == null || isReturning)
            return;

        CheckInside();

        //================ 安全地点更新 =================

        if (currentInsideObject == null)
        {
            float dist =
                Vector3.Distance(
                    previousSafeCheckPosition,
                    transform.position
                );

            if (dist >= safePointUpdateDistance)
            {
                lastSafePosition = transform.position;
                previousSafeCheckPosition = transform.position;
            }
        }
    }

    //================ 入力 =================

    public void OnPhase(InputAction.CallbackContext context)
    {
        if (!controlEnabled)
            return;

        if (context.started)
            StartPhase();

        if (context.canceled)
            EndPhase();
    }

    //================ フェーズ開始 =================

    void StartPhase()
    {
        if (isPhasing || isReturning)
            return;

        Debug.Log("フェーズ開始");

        isPhasing = true;

        // カメラ衝突無効
        if (decollider != null)
        {
            decollider.enabled = false;
        }

        // 衝突無効
        SetCollisionIgnore(true);

        // 透視ON
        SetSeeThrough(true);
    }

    //================ フェーズ終了 =================

    void EndPhase()
    {
        if (!isPhasing || isReturning)
            return;

        Debug.Log("フェーズ終了");

        CheckInside();

        // 壁内なら押し戻し
        if (currentInsideObject != null)
        {
            Debug.Log("押し戻し開始");

            StartCoroutine(MoveBackToEnterPoint());
        }
        else
        {
            FinishPhase();
        }
    }

    //================ 外部強制解除 =================

    public void ForceCancelPhase()
    {
        ForceEndPhase();
    }

    //================ 強制終了 =================

    void ForceEndPhase()
    {
        StopAllCoroutines();

        isPhasing = false;
        isReturning = false;

        currentInsideObject = null;

        // 衝突復帰
        SetCollisionIgnore(false);

        // 透視OFF
        SetSeeThrough(false);

        // カメラ衝突復帰
        if (decollider != null)
        {
            decollider.enabled = true;
        }

        // カメラ戻す
        if (orbitalFollow != null)
        {
            var orbits = orbitalFollow.Orbits;

            orbits.Top.Height = topHeight;
            orbits.Top.Radius = topRadius;

            orbits.Center.Height = centerHeight;
            orbits.Center.Radius = centerRadius;

            orbits.Bottom.Height = bottomHeight;
            orbits.Bottom.Radius = bottomRadius;

            orbitalFollow.Orbits = orbits;
        }
    }

    //================ 押し戻し =================

    IEnumerator MoveBackToEnterPoint()
    {
        isReturning = true;

        // フェーズ維持
        SetCollisionIgnore(true);

        while (true)
        {
            CheckInside();

            if (currentInsideObject == null)
            {
                break;
            }

            Vector3 nextPos =
                Vector3.MoveTowards(
                    transform.position,
                    enterPosition,
                    moveBackSpeed * Time.deltaTime
                );

            if (controller != null)
                controller.enabled = false;

            transform.position = nextPos;

            Physics.SyncTransforms();

            if (controller != null)
                controller.enabled = true;

            yield return null;
        }

        isReturning = false;

        FinishPhase();
    }

    //================ 完全終了 =================

    void FinishPhase()
    {
        isPhasing = false;

        currentInsideObject = null;

        // 衝突復帰
        SetCollisionIgnore(false);

        // 透視OFF
        SetSeeThrough(false);

        //================ カメラ密着 =================

        if (orbitalFollow != null)
        {
            var orbits = orbitalFollow.Orbits;

            orbits.Top.Height = 0f;
            orbits.Top.Radius = 0.05f;

            orbits.Center.Height = 0f;
            orbits.Center.Radius = 0.05f;

            orbits.Bottom.Height = 0f;
            orbits.Bottom.Radius = 0.05f;

            orbitalFollow.Orbits = orbits;
        }

        // Decollider復活
        if (decollider != null)
        {
            decollider.enabled = true;
        }

        // カメラ復帰
        if (cameraRoutine != null)
        {
            StopCoroutine(cameraRoutine);
        }

        cameraRoutine = StartCoroutine(ReturnCamera());
    }

    //================ 衝突切替 =================

    void SetCollisionIgnore(bool value)
    {
        for (int i = 0; i < 32; i++)
        {
            if ((phaseTargetLayers.value & (1 << i)) != 0)
            {
                Physics.IgnoreLayerCollision(
                    playerLayer,
                    i,
                    value
                );
            }
        }
    }

    //================ カメラ復帰 =================

    IEnumerator ReturnCamera()
    {
        if (orbitalFollow == null)
            yield break;

        while (true)
        {
            var orbits = orbitalFollow.Orbits;

            orbits.Top.Height = Mathf.Lerp(
                orbits.Top.Height,
                topHeight,
                Time.deltaTime * cameraReturnSpeed
            );

            orbits.Top.Radius = Mathf.Lerp(
                orbits.Top.Radius,
                topRadius,
                Time.deltaTime * cameraReturnSpeed
            );

            orbits.Center.Height = Mathf.Lerp(
                orbits.Center.Height,
                centerHeight,
                Time.deltaTime * cameraReturnSpeed
            );

            orbits.Center.Radius = Mathf.Lerp(
                orbits.Center.Radius,
                centerRadius,
                Time.deltaTime * cameraReturnSpeed
            );

            orbits.Bottom.Height = Mathf.Lerp(
                orbits.Bottom.Height,
                bottomHeight,
                Time.deltaTime * cameraReturnSpeed
            );

            orbits.Bottom.Radius = Mathf.Lerp(
                orbits.Bottom.Radius,
                bottomRadius,
                Time.deltaTime * cameraReturnSpeed
            );

            orbitalFollow.Orbits = orbits;

            yield return null;
        }
    }

    //================ 透視切替 =================

    void SetSeeThrough(bool value)
    {
        if (seeRenderers == null)
            return;

        for (int i = 0; i < seeRenderers.Length; i++)
        {
            Renderer rend = seeRenderers[i];

            if (rend == null)
                continue;

            if (value)
            {
                Material[] mats =
                    new Material[rend.materials.Length];

                for (int j = 0; j < mats.Length; j++)
                {
                    mats[j] = transparentMaterial;
                }

                rend.materials = mats;
            }
            else
            {
                rend.materials = originalMaterials[i];
            }
        }
    }

    //================ 判定 =================

    void CheckInside()
    {
        Collider[] hits = Physics.OverlapBox(
            triggerCollider.bounds.center,
            triggerCollider.bounds.extents * 0.9f,
            triggerCollider.transform.rotation,
            phaseTargetLayers
        );

        Collider target = null;

        foreach (Collider hit in hits)
        {
            if (hit.transform.root == transform.root)
                continue;

            target = hit;
            break;
        }

        //================ 新規侵入 =================

        if (currentInsideObject == null && target != null)
        {
            enterPosition = lastSafePosition;

            Debug.Log("侵入位置記録: " + enterPosition);
        }

        currentInsideObject = target;
    }

    //================ 操作ON/OFF =================

    public void SetControlEnabled(bool value)
    {
        controlEnabled = value;

        // 死亡時は即透過解除
        if (!value)
        {
            ForceEndPhase();
        }
    }
}