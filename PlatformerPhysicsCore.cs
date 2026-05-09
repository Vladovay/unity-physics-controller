using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float accelerationGround = 50f;
    [SerializeField] private float decelerationGround = 40f;

    [Header("Air Physics")]
    [SerializeField] private float maxSpeedInAir = 1.2f;
    [SerializeField] private float apexThreshold = 2f;
    [SerializeField] private float apexBonus = 0.5f;

    [Header("Timers")]
    [SerializeField] private float coyoteTime = 0.15f;
    [SerializeField] private float jumpBufferTime = 0.1f;

    private Rigidbody2D rb;
    private float moveInput;
    private bool isGround;
    private float coyoteCounter;
    private float jumpBufferCounter;

    private void Awake() => rb = GetComponent<Rigidbody2D>();

    private void Update()
    {
        // 1. Сбор ввода (в обычном Update)
        moveInput = Input.GetAxisRaw("Horizontal");
        
        // Обновление таймеров
        coyoteCounter = isGround ? coyoteTime : Mathf.Max(0, coyoteCounter - Time.deltaTime);
        jumpBufferCounter = Input.GetKeyDown(KeyCode.Space) ? jumpBufferTime : Mathf.Max(0, jumpBufferCounter - Time.deltaTime);
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void ApplyMovement()
    {
        // 2. Расчет формул (твоя логика)
        float apexPoint = Mathf.InverseLerp(apexThreshold, 0f, Mathf.Abs(rb.linearVelocity.y));
        float controlMultiplier = 1f + apexPoint * apexBonus;
        
        // Ускорение (Shift)
        float currentBaseSpeed = Input.GetKey(KeyCode.LeftShift) ? moveSpeed : moveSpeed / 2;
        
        // Итоговая макс. скорость
        float maxSpeed = isGround ? currentBaseSpeed : currentBaseSpeed * maxSpeedInAir * controlMultiplier;
        float targetSpeed = moveInput * maxSpeed;

        // Выбор между ускорением и торможением
        float acceleration = Mathf.Abs(moveInput) > 0.01f ? accelerationGround : decelerationGround;

        // 3. Плавное изменение скорости
        float newXSpeed = Mathf.MoveTowards(rb.linearVelocity.x, targetSpeed, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(newXSpeed, rb.linearVelocity.y);
    }
}
