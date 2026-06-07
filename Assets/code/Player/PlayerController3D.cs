using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController3D : MonoBehaviour
{
    [Header("移動")]
    public float moveSpeed = 5f;

    [Header("ジャンプ")]
    public float jumpForce = 1.5f;
    public float gravity = -9.81f;

    [Header("接地判定")]
    [SerializeField] private GroundCheck groundCheck;

    public Transform cameraTransform;

    [SerializeField] float rotationSpeed = 10f;

    private CharacterController controller;
    private Animator animator;

    private Vector3 velocity;

    private bool isGrounded;      // 物理用
    private bool animGrounded;    // アニメ用

    private Vector2 moveInput;
    private bool jumpInput;

    // ジャンプ中フラグ
    private bool isJumping = false;

    // 空中時間
    private float airTime = 0f;

    // ジャンプ開始からの時間
    private float jumpTime = 0f;

    //================ 操作制御 =================

    private bool controlEnabled = true;

    //==========================================

    [SerializeField] private float groundDelay = 0.2f;
    [SerializeField] private float jumpEndDelay = 0.2f;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        //================ 操作停止 =================

        if (!controlEnabled)
        {
            moveInput = Vector2.zero;
            jumpInput = false;

            UpdateAnimation();

            return;
        }

        //========================================

        // 物理接地
        isGrounded = groundCheck != null && groundCheck.ContactCount > 0;

        // 空中時間
        if (!isGrounded)
        {
            airTime += Time.deltaTime;
        }
        else
        {
            airTime = 0f;
        }

        // ジャンプ中の時間計測
        if (isJumping)
        {
            jumpTime += Time.deltaTime;
        }

        // ジャンプ終了条件
        if (isJumping && isGrounded && jumpTime > jumpEndDelay)
        {
            isJumping = false;
            jumpTime = 0f;
        }

        // アニメ用接地（段差対策）
        animGrounded = airTime < groundDelay;

        HandleJump();
        ApplyGravity();
        Move();

        UpdateAnimation();
    }

    //================ 入力 =================

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            jumpInput = true;
        }
    }

    //================ 移動 =================

    void Move()
    {
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 move = forward * moveInput.y + right * moveInput.x;

        controller.Move(move * moveSpeed * Time.deltaTime);

        if (move.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(move);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    //================ ジャンプ =================

    void HandleJump()
    {
        if (jumpInput && isGrounded && !isJumping)
        {
            velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);

            isJumping = true;
            jumpTime = 0f;
        }

        jumpInput = false;
    }

    //================ 重力 =================

    void ApplyGravity()
    {
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    //================ アニメーション =================

    void UpdateAnimation()
    {
        bool isMoving = moveInput.magnitude > 0.1f;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isGrounded", animGrounded);
        animator.SetBool("isJumping", isJumping);
    }

    //================ 操作ON/OFF =================

    public void SetControlEnabled(bool value)
    {
        controlEnabled = value;

        if (!value)
        {
            moveInput = Vector2.zero;
            jumpInput = false;

            velocity = Vector3.zero;
        }
    }
}