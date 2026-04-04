using UnityEngine;
using UnityEngine.Events;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance { get; private set; }

    [Header("Health")]
    public float maxHP = 100f;
    public float currentHP;

    [Header("Invincibility")]
    public float invincibilityDuration = 1f;    // 피격 후 무적 시간 (초)

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainRate    = 25f;     // 달리기 중 초당 감소
    public float staminaRecoveryRate = 15f;     // 회복 시 초당 증가
    public float staminaRecoveryDelay = 2f;     // Shift 뗀 후 회복 시작 대기

    [Header("Money")]
    public float goalMoney    = 100f;
    public float currentMoney = 0f;

    // ── C# 이벤트 (UI 구독용) ──────────────────
    public event System.Action<float, float> OnHealthChanged;   // (current, max)
    public event System.Action<float, float> OnStaminaChanged;  // (current, max)
    public event System.Action<float, float> OnMoneyChanged;    // (current, goal)

    public UnityEvent onPlayerDeath;

    private float _staminaRecoveryTimer;
    private float _invincibilityTimer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        currentHP      = maxHP;
        currentStamina = maxStamina;
    }

    void Update()
    {
        if (_invincibilityTimer > 0f)
            _invincibilityTimer -= Time.deltaTime;
    }

    // ── 데미지 ────────────────────────────────
    public void TakeDamage(float amount)
    {
        if (_invincibilityTimer > 0f) return;   // 무적 중 무시

        currentHP = Mathf.Max(currentHP - amount, 0f);
        _invincibilityTimer = invincibilityDuration;

        OnHealthChanged?.Invoke(currentHP, maxHP);
        Debug.Log($"[PlayerStats] HP: {currentHP}/{maxHP}");

        if (currentHP <= 0f) Die();
    }

    void Die()
    {
        Debug.Log("[PlayerStats] Player Dead");
        onPlayerDeath?.Invoke();
        gameObject.SetActive(false);
    }

    // ── 스태미나 (PlayerController에서 매 프레임 호출) ──
    public void UpdateStamina(bool isSprinting)
    {
        if (isSprinting && currentStamina > 0f)
        {
            currentStamina = Mathf.Max(currentStamina - staminaDrainRate * Time.deltaTime, 0f);
            _staminaRecoveryTimer = 0f;
        }
        else if (!isSprinting)
        {
            _staminaRecoveryTimer += Time.deltaTime;
            if (_staminaRecoveryTimer >= staminaRecoveryDelay)
                currentStamina = Mathf.Min(currentStamina + staminaRecoveryRate * Time.deltaTime, maxStamina);
        }

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }

    public bool CanSprint() => currentStamina > 0f;

    // ── 돈 ───────────────────────────────────
    public void AddMoney(float amount)
    {
        currentMoney += amount;
        OnMoneyChanged?.Invoke(currentMoney, goalMoney);
        Debug.Log($"[PlayerStats] Money: {currentMoney} / {goalMoney}");
    }
}
