using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Model Settings")]
    public Transform visualModel;
    public Vector3 modelOffset = Vector3.zero;

    [Header("Движение")]
    public float Speed = 5f;
    public float JumpForce = 300f;
    public bool rotatePlayerWithMovement = true;
    public float rotationSpeed = 5f;

    [Header("8-направленный поворот")]
    public bool use8DirectionRotation = true;

    [Header("Настройки анимации")]
    public bool useAnimationRotation = true;
    public float animationRotationSpeed = 2f;

    [Header("Настройки заземления")]
    public float groundCheckDistance = 1.1f;
    public LayerMask groundLayer = -1;

    [Header("Ледяные платформы")]
    public float iceSpeedMultiplier = 1.5f;
    public float iceJumpMultiplier = 0.8f;
    public bool isOnIce = false;

    [Header("Health System")]
    public HealthSystem healthSystem;

    [Header("Wall Run System - Advanced")]
    public LayerMask whatIsWall = -1;
    public float wallRunForce = 20f;
    public float wallClimbSpeed = 4f;
    public float maxWallRunTime = 3f;
    public float wallCheckDistance = 0.7f;
    public float minJumpHeight = 1.5f;
    public float wallJumpUpForce = 12f;
    public float wallJumpSideForce = 8f;
    public float cameraTiltAngle = 10f;
    public float tiltSmoothSpeed = 8f;
    public Transform playerCamera;
    public Transform orientation;

    [Header("Wall Run Input")]
    public KeyCode upwardsRunKey = KeyCode.LeftShift;
    public KeyCode downwardsRunKey = KeyCode.LeftControl;

    private Rigidbody rb;
    private bool isDead = false;
    private float originalSpeed;
    private float originalJumpForce;
    private Animator animator;

    // WallRun переменные (новая система)
    private bool wallrunning = false;
    private bool wallLeft = false;
    private bool wallRight = false;
    private float wallRunTimer = 0f;
    private RaycastHit leftWallHit;
    private RaycastHit rightWallHit;
    private bool upwardsRunning;
    private bool downwardsRunning;
    private float horizontalInput;
    private float verticalInput;
    private float originalCameraTilt = 0f;

    // Переменные заземления
    private bool isGrounded = false;
    private float lastGroundedTime = 0f;

    // 8-направленный поворот
    private Vector3 currentMoveDirection;
    private float currentMoveAngle;

    // Модель
    private Vector3 modelOriginalLocalPosition;
    private Quaternion modelOriginalLocalRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ | RigidbodyConstraints.FreezeRotationY;

        SetupVisualModel();

        originalSpeed = Speed;
        originalJumpForce = JumpForce;

        if (healthSystem == null)
            healthSystem = GetComponent<HealthSystem>();

        if (playerCamera == null)
            playerCamera = Camera.main.transform;

        if (orientation == null)
            orientation = transform;

        if (healthSystem != null)
        {
            healthSystem.OnPlayerDeath.AddListener(OnPlayerDeath);
        }
    }

    void SetupVisualModel()
    {
        if (visualModel == null)
        {
            foreach (Transform child in transform)
            {
                if (child.GetComponent<Animator>() != null)
                {
                    visualModel = child;
                    break;
                }
            }
            if (visualModel == null)
                visualModel = transform;
        }

        animator = visualModel.GetComponent<Animator>();

        Animator parentAnimator = GetComponent<Animator>();
        if (parentAnimator != null && parentAnimator != animator)
            parentAnimator.enabled = false;

        modelOriginalLocalPosition = visualModel.localPosition + modelOffset;
        modelOriginalLocalRotation = visualModel.localRotation;

        if (visualModel != transform)
        {
            Rigidbody modelRb = visualModel.GetComponent<Rigidbody>();
            if (modelRb != null)
                modelRb.isKinematic = true;

            Collider modelCollider = visualModel.GetComponent<Collider>();
            if (modelCollider != null)
                modelCollider.enabled = false;
        }
    }

    void Update()
    {
        if (isDead) return;

        // Получаем ввод
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        upwardsRunning = Input.GetKey(upwardsRunKey);
        downwardsRunning = Input.GetKey(downwardsRunKey);

        UpdateGroundedState();
        CheckForWall();
        WallRunStateMachine();
        HandleCameraTilt();

        // Обычное движение (только если не в WallRun)
        if (!wallrunning)
        {
            HandleNormalMovement();
        }

        UpdateMovementAnimation(horizontalInput, verticalInput);

        // Обработка прыжка
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (wallrunning)
            {
                WallJump();
            }
            else if (IsGrounded())
            {
                NormalJump();
            }
        }
    }

    void FixedUpdate()
    {
        if (wallrunning)
            WallRunningMovement();
    }

    void LateUpdate()
    {
        if (visualModel != null)
        {
            visualModel.localPosition = modelOriginalLocalPosition;

            if (!useAnimationRotation || wallrunning)
            {
                visualModel.localRotation = modelOriginalLocalRotation;
            }

            if (Vector3.Distance(visualModel.position, transform.position) > 2f)
            {
                visualModel.position = transform.position + modelOffset;
                visualModel.rotation = transform.rotation;
            }
        }
    }

    void HandleNormalMovement()
    {
        float currentSpeed = isOnIce ? Speed * iceSpeedMultiplier : Speed;

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 movement = (forward * verticalInput + right * horizontalInput) * currentSpeed * Time.deltaTime;
        transform.Translate(movement, Space.World);

        HandleCharacterRotation(horizontalInput, verticalInput, forward, right);
    }

    void NormalJump()
    {
        float currentJumpForce = isOnIce ? JumpForce * iceJumpMultiplier : JumpForce;
        rb.AddForce(Vector3.up * currentJumpForce);

        if (animator != null)
        {
            animator.SetTrigger("Jump");
        }
    }

    void HandleCharacterRotation(float horizontal, float vertical, Vector3 cameraForward, Vector3 cameraRight)
    {
        if (!rotatePlayerWithMovement) return;

        currentMoveDirection = (cameraForward * vertical + cameraRight * horizontal).normalized;

        if (currentMoveDirection.magnitude > 0.1f)
        {
            if (use8DirectionRotation)
            {
                Apply8DirectionRotation(currentMoveDirection);
            }
            else if (!useAnimationRotation)
            {
                Quaternion targetRotation = Quaternion.LookRotation(currentMoveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
    }

    void Apply8DirectionRotation(Vector3 moveDirection)
    {
        currentMoveAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
        float snappedAngle = SnapTo8Directions(currentMoveAngle);
        Quaternion targetRotation = Quaternion.Euler(0, snappedAngle, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    float SnapTo8Directions(float angle)
    {
        angle = (angle + 360) % 360;
        if (angle >= 337.5f || angle < 22.5f) return 0f;
        if (angle >= 22.5f && angle < 67.5f) return 45f;
        if (angle >= 67.5f && angle < 112.5f) return 90f;
        if (angle >= 112.5f && angle < 157.5f) return 135f;
        if (angle >= 157.5f && angle < 202.5f) return 180f;
        if (angle >= 202.5f && angle < 247.5f) return 225f;
        if (angle >= 247.5f && angle < 292.5f) return 270f;
        if (angle >= 292.5f && angle < 337.5f) return 315f;
        return angle;
    }

    // ========== WALL RUN SYSTEM ==========

    void CheckForWall()
    {
        wallRight = Physics.Raycast(transform.position, orientation.right, out rightWallHit, wallCheckDistance, whatIsWall);
        wallLeft = Physics.Raycast(transform.position, -orientation.right, out leftWallHit, wallCheckDistance, whatIsWall);
    }

    bool AboveGround()
    {
        return !Physics.Raycast(transform.position, Vector3.down, minJumpHeight, groundLayer);
    }

    void WallRunStateMachine()
    {
        // State 1 - Wallrunning
        if ((wallLeft || wallRight) && verticalInput > 0 && AboveGround() && !isGrounded)
        {
            if (!wallrunning)
                StartWallRun();

            // Обновляем таймер
            if (wallrunning)
            {
                wallRunTimer += Time.deltaTime;
                if (wallRunTimer > maxWallRunTime)
                    StopWallRun();
            }
        }
        // State 2 - None
        else
        {
            if (wallrunning)
                StopWallRun();
        }
    }

    void StartWallRun()
    {
        wallrunning = true;
        wallRunTimer = 0f;

        // Активируем анимацию WallRun
        if (animator != null)
        {
            animator.SetBool("IsWallRunning", true);
            animator.SetInteger("WallRunSide", wallLeft ? -1 : 1);
        }

        Debug.Log("Начало бега по стене");
    }

    void WallRunningMovement()
    {
        rb.useGravity = false;

        // Сохраняем горизонтальную скорость, но сбрасываем вертикальную
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;
        Vector3 wallForward = Vector3.Cross(wallNormal, transform.up);

        // Выбираем правильное направление вдоль стены
        if ((orientation.forward - wallForward).magnitude > (orientation.forward - -wallForward).magnitude)
            wallForward = -wallForward;

        // Сила движения вперед вдоль стены
        rb.AddForce(wallForward * wallRunForce, ForceMode.Force);

        // Вверх/вниз по стене
        if (upwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, wallClimbSpeed, rb.linearVelocity.z);
        if (downwardsRunning)
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, -wallClimbSpeed, rb.linearVelocity.z);

        // Легкое прижимание к стене
        if (!(wallLeft && horizontalInput > 0) && !(wallRight && horizontalInput < 0))
            rb.AddForce(-wallNormal * 50, ForceMode.Force);

        // Поворачиваем игрока в направлении движения по стене
        if (wallForward.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(wallForward);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    void WallJump()
    {
        // Определяем нормаль стены и направление прыжка
        Vector3 wallNormal = wallRight ? rightWallHit.normal : leftWallHit.normal;

        // Вычисляем направление прыжка (от стены + вверх)
        Vector3 jumpDirection = (wallNormal * wallJumpSideForce + Vector3.up * wallJumpUpForce).normalized;

        // Сбрасываем скорость и применяем прыжок
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(jumpDirection * (wallJumpUpForce + wallJumpSideForce), ForceMode.Impulse);

        // Анимация прыжка от стены
        if (animator != null)
        {
            animator.SetTrigger("WallJump");
        }

        StopWallRun();

        Debug.Log("Прыжок от стены! Направление: " + jumpDirection);
    }

    void StopWallRun()
    {
        wallrunning = false;
        wallRunTimer = 0f;
        rb.useGravity = true;

        // Отключаем анимацию WallRun
        if (animator != null)
        {
            animator.SetBool("IsWallRunning", false);
            animator.SetInteger("WallRunSide", 0);
        }
    }

    void HandleCameraTilt()
    {
        if (playerCamera == null) return;

        float targetTilt = 0f;

        if (wallrunning)
        {
            if (wallLeft)
                targetTilt = cameraTiltAngle;
            else if (wallRight)
                targetTilt = -cameraTiltAngle;
        }

        originalCameraTilt = Mathf.Lerp(originalCameraTilt, targetTilt, tiltSmoothSpeed * Time.deltaTime);

        Vector3 eulerAngles = playerCamera.eulerAngles;
        eulerAngles.z = originalCameraTilt;
        playerCamera.eulerAngles = eulerAngles;
    }

    void UpdateGroundedState()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        if (isGrounded)
        {
            lastGroundedTime = Time.time;
            // Автоматически прекращаем WallRun при приземлении
            if (wallrunning)
                StopWallRun();
        }
    }

    bool IsGrounded()
    {
        return isGrounded || (Time.time - lastGroundedTime < 0.15f);
    }

    void UpdateMovementAnimation(float horizontal, float vertical)
    {
        if (animator == null) return;

        if (!wallrunning)
        {
            float speed = Mathf.Sqrt(horizontal * horizontal + vertical * vertical);
            animator.SetFloat("Speed", speed);

            if (use8DirectionRotation)
            {
                animator.SetInteger("Direction", GetCurrentDirection());
            }
            else
            {
                animator.SetFloat("Horizontal", horizontal);
                animator.SetFloat("Vertical", vertical);
            }
        }
        else
        {
            // Во время WallRun передаем скорость движения по стене
            animator.SetFloat("WallRunSpeed", Mathf.Clamp01(rb.linearVelocity.magnitude / wallRunForce));
        }

        animator.SetBool("IsGrounded", IsGrounded());
        animator.SetBool("IsWallRunning", wallrunning);
    }

    public int GetCurrentDirection()
    {
        float angle = transform.eulerAngles.y;
        angle = (angle + 360) % 360;
        if (angle >= 337.5f || angle < 22.5f) return 0;
        if (angle >= 22.5f && angle < 67.5f) return 1;
        if (angle >= 67.5f && angle < 112.5f) return 2;
        if (angle >= 112.5f && angle < 157.5f) return 3;
        if (angle >= 157.5f && angle < 202.5f) return 4;
        if (angle >= 202.5f && angle < 247.5f) return 5;
        if (angle >= 247.5f && angle < 292.5f) return 6;
        if (angle >= 292.5f && angle < 337.5f) return 7;
        return 0;
    }

    void OnDrawGizmosSelected()
    {
        // Визуализация проверки стен
        Gizmos.color = Color.blue;
        if (orientation != null)
        {
            Gizmos.DrawRay(transform.position, orientation.right * wallCheckDistance);
            Gizmos.DrawRay(transform.position, -orientation.right * wallCheckDistance);
        }

        // Визуализация минимальной высоты для WallRun
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, Vector3.down * minJumpHeight);

        // Визуализация проверки земли
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, Vector3.down * groundCheckDistance);
    }

    private void OnPlayerDeath()
    {
        isDead = true;
        if (rb != null)
            rb.linearVelocity = Vector3.zero;

        if (wallrunning)
            StopWallRun();

        if (animator != null)
        {
            animator.SetBool("IsWallRunning", false);
            animator.SetFloat("Speed", 0f);
        }
    }

    private void OnDestroy()
    {
        if (healthSystem != null)
            healthSystem.OnPlayerDeath.RemoveListener(OnPlayerDeath);
    }

    // Геттеры для внешнего доступа
    public void SetOnIce(bool onIce) => isOnIce = onIce;
    public bool IsOnIce() => isOnIce;
    public float GetCurrentSpeed() => isOnIce ? Speed * iceSpeedMultiplier : Speed;
    public float GetCurrentJumpForce() => isOnIce ? JumpForce * iceJumpMultiplier : JumpForce;
    public bool IsWallRunning() => wallrunning;
}