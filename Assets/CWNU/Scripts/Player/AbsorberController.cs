using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착.
// 흡입기 장착 중 카메라 Raycast로 아이템을 탐지하고,
// 마우스 좌클릭 홀드 게이지가 완료되면 아이템을 흡입한다.
public class AbsorberController : MonoBehaviour
{
    [Header("References")]
    public Camera playerCamera;
    public EquipmentSystem equipmentSystem;

    [Header("Settings")]
    public float absorbRange = 5f;
    public float absorbTime = 1.5f;

    // AbsorberGaugeUI에서 읽는 진행도 (0 ~ 1)
    public float GaugeProgress { get; private set; }

    private float _holdTimer;
    private ItemPickup _currentTarget;

    private void Awake()
    {
        if (equipmentSystem == null)
            equipmentSystem = GetComponent<EquipmentSystem>();
    }

    private void Update()
    {
        // 흡입기 미장착 시 즉시 리셋
        if (equipmentSystem == null || !equipmentSystem.IsEquipped)
        {
            ResetGauge();
            return;
        }

        ItemPickup target = GetTargetInSight();

        // 유효한 타겟이 없거나 바뀐 경우 게이지 리셋
        if (target == null || target != _currentTarget)
        {
            ResetGauge();
            _currentTarget = target;
        }

        if (_currentTarget == null) return;

        // 마우스 좌클릭 홀드 중
        if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            _holdTimer += Time.deltaTime;
            GaugeProgress = Mathf.Clamp01(_holdTimer / absorbTime);

            if (_holdTimer >= absorbTime)
            {
                AbsorbItem(_currentTarget);
                ResetGauge();
                _currentTarget = null;
            }
        }
        else
        {
            // 클릭 해제 시 게이지 리셋
            ResetGauge();
        }
    }

    // 카메라 전방 Raycast로 흡입 가능한 아이템 반환
    private ItemPickup GetTargetInSight()
    {
        if (playerCamera == null) return null;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, absorbRange)) return null;

        var pickup = hit.collider.GetComponent<ItemPickup>();
        if (pickup == null) return null;

        // 이미 흡입된 아이템은 제외
        var absorbable = hit.collider.GetComponent<AbsorbableItem>();
        if (absorbable != null && absorbable.IsAbsorbed) return null;

        return pickup;
    }

    private void AbsorbItem(ItemPickup pickup)
    {
        // AbsorbableItem이 없으면 자동 추가
        var absorbable = pickup.GetComponent<AbsorbableItem>();
        if (absorbable == null)
            absorbable = pickup.gameObject.AddComponent<AbsorbableItem>();

        // 시각 변환 + Collider 비활성화
        absorbable.SetAbsorbed();

        // 인벤토리 등록 실패 시 롤백
        bool success = InventoryManager.Instance.AddItem(pickup.itemData, pickup.gameObject);
        if (!success)
        {
            absorbable.RestoreFromDrop();
            Debug.Log("[Absorber] 인벤토리가 가득 차 흡입 실패.");
        }
        else
        {
            Debug.Log($"[Absorber] {pickup.itemData?.itemName} 흡입 완료.");
        }
    }

    private void ResetGauge()
    {
        _holdTimer = 0f;
        GaugeProgress = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        if (playerCamera == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(playerCamera.transform.position,
                       playerCamera.transform.forward * absorbRange);
    }
}
