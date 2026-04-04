using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Door 오브젝트에 부착.
// Box Collider A (IsTrigger ON)  — 플레이어 감지 범위
// Box Collider B (IsTrigger OFF) — Raycast 조준 감지
// teleportTarget: 이 문을 통과했을 때 도착할 위치 (반대편 문 앞 Empty)
// pressEText: Canvas의 HoldFText TMP 연결.
public class DoorInteraction : MonoBehaviour
{
    [Header("Teleport")]
    public Transform teleportTarget;        // 이 문 전용 목적지

    [Header("UI")]
    public TextMeshProUGUI pressEText;

    [Header("감지 범위")]
    public float interactDistance = 3f;

    private const float HoldTime     = 2f;
    private const float CooldownTime = 3f;

    // DoorProgressUI에서 폴링용
    public float HoldProgress      => HoldTime > 0f ? holdTimer / HoldTime : 0f;
    public bool CanInteract         => canInteract && cooldownTimer <= 0f;
    public static bool IsHoldingDoor { get; private set; }

    private bool playerInRange = false;
    private bool canInteract   = false;
    private Collider triggerCollider;

    // 모든 Door 인스턴스가 공유하는 쿨다운
    private static float cooldownTimer = 0f;
    private Transform playerTransform;
    private CharacterController playerController;
    private float holdTimer = 0f;

    void Start()
    {
        // Trigger용 Box Collider 캐싱
        foreach (Collider col in GetComponents<Collider>())
        {
            if (col.isTrigger) { triggerCollider = col; break; }
        }

        if (pressEText != null)
            pressEText.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        playerTransform = other.transform;
        playerController = other.GetComponent<CharacterController>();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        playerTransform = null;
        playerController = null;
        holdTimer = 0f;

        if (pressEText != null)
            pressEText.gameObject.SetActive(false);
    }

    void Update()
    {
        // 조건 1: Trigger 범위 내
        // 조건 2: 명시적 거리 체크 (interactDistance 이내)
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        canInteract = false;
        if (playerInRange && Camera.main != null)
        {
            // pivot 기준이 아닌 Collider 표면 최근접점 기준으로 거리 측정
            Vector3 camPos = Camera.main.transform.position;
            Vector3 closest = triggerCollider != null
                ? triggerCollider.ClosestPoint(camPos)
                : transform.position;
            float dist = Vector3.Distance(camPos, closest);
            canInteract = dist <= interactDistance;
        }

        bool lookingAtDoor = canInteract && cooldownTimer <= 0f;

        if (pressEText != null)
        {
            pressEText.gameObject.SetActive(lookingAtDoor);
            if (lookingAtDoor) pressEText.text = "Hold F";
        }

        if (!lookingAtDoor)
        {
            holdTimer = 0f;
            return;
        }

        if (Keyboard.current == null) return;

        if (Keyboard.current.fKey.isPressed)
        {
            IsHoldingDoor = true;
            holdTimer += Time.deltaTime;
            if (holdTimer >= HoldTime)
            {
                IsHoldingDoor = false;
                holdTimer = 0f;
                TeleportPlayer();
            }
        }
        else
        {
            IsHoldingDoor = false;
            holdTimer = 0f;
        }
    }

    void TeleportPlayer()
    {
        if (teleportTarget == null)
        {
            Debug.LogWarning("[DoorInteraction] teleportTarget 미설정!");
            return;
        }

        if (playerController != null) playerController.enabled = false;
        playerTransform.position = teleportTarget.position;
        if (playerController != null) playerController.enabled = true;

        cooldownTimer = CooldownTime;

        if (pressEText != null)
            pressEText.gameObject.SetActive(false);

        Debug.Log($"[DoorInteraction] Player teleported to {teleportTarget.position}");
    }
}
