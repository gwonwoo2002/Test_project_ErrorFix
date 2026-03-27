using UnityEngine;

// ══════════════════════════════════════════════
//  WeaponHolder - 총기를 카메라 시점에 고정
//
//  씬 설정:
//    Player
//    └─ CameraHolder  (MouseLook 부착)
//         └─ Main Camera
//    Pistol  ← 이 스크립트 부착
//             cameraTransform = Main Camera 연결
//             playerBody      = Player 루트 연결
// ══════════════════════════════════════════════
public class WeaponHolder : MonoBehaviour
{
    [Header("References")]
    public Transform cameraTransform;   // Main Camera를 연결
    public Transform playerBody;        // Player 루트를 연결 (좌우 회전 기준)

    [Header("인벤토리 연동")]
    public ItemData weaponItemData;          // Inspector에서 총 ItemData 연결
    public GameObject weaponDisplayObject;   // HUD 슬롯1에 보여줄 총 모델

    [Header("위치 오프셋 (수평 기준 — 위아래 봐도 위치 고정)")]
    public Vector3 positionOffset = new Vector3(0.15f, -0.15f, 0.35f);

    [Header("수직 움직임 설정")]
    [Range(0f, 1f)]
    public float verticalFollowRatio = 0.3f;  // 0: 상하 고정 / 1: 카메라와 완전히 동일
    public float verticalAngleLimit = 20f;   // 수직 최대 각도 (±도)

    [Header("회전 오프셋 (모델 방향 보정)")]
    public Vector3 rotationOffset = Vector3.zero;

    void Start()
    {
        // 총 항상 활성화 상태로 시작
        gameObject.SetActive(true);

        // HUD 슬롯 0번에 총 등록
        if (InventoryManager.Instance != null && weaponItemData != null)
        {
            InventoryManager.Instance.RegisterWeapon(weaponItemData, weaponDisplayObject);
        }
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        // ── 1. 카메라 수직 각도(pitch) 추출 ──────────────────────
        float pitch = cameraTransform.localEulerAngles.x;
        if (pitch > 180f) pitch -= 360f;          // 0~360 → -180~180

        // 비율 적용 + 범위 제한
        float limitedPitch = Mathf.Clamp(
            pitch * verticalFollowRatio,
            -verticalAngleLimit,
             verticalAngleLimit
        );

        // ── 2. 수평 회전 (플레이어 몸체 Y축) ─────────────────────
        float yaw = playerBody != null
            ? playerBody.eulerAngles.y
            : cameraTransform.eulerAngles.y;

        Quaternion horizontalRot = Quaternion.Euler(0f, yaw, 0f);

        // ── 3. 위치: 수평 회전만으로 오프셋 계산 ─────────────────
        //    → 위아래를 봐도 총 위치가 흔들리지 않음
        transform.position = cameraTransform.position
                           + horizontalRot * positionOffset;

        // ── 4. 회전: 수평 + 제한된 수직 + 보정 ──────────────────
        transform.rotation = horizontalRot
                           * Quaternion.Euler(limitedPitch, 0f, 0f)
                           * Quaternion.Euler(rotationOffset);
    }
}