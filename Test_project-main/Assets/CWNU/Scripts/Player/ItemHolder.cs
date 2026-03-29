using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착.
// 2키→슬롯0 / 3키→슬롯1 / 4키→슬롯2 아이템을 오른손에 들거나 내려놓는다.
// handTransform : 오른손 위치 Empty 오브젝트 (RightHand 본 자식으로 배치 권장)
public class ItemHolder : MonoBehaviour
{
    [Header("오른손 위치")]
    public Transform handTransform;         // 아이템이 붙을 오른손 포인트

    [Header("손에 들 때 설정")]
    public Vector3 holdOffset   = Vector3.zero;
    public Vector3 holdRotation = Vector3.zero;
    public float   holdScale    = 0.25f;

    private int        _heldSlot   = -1;
    private GameObject _heldObject;

    private void Start()
    {
        // 드롭 이벤트 구독 — 드롭된 슬롯을 들고 있으면 손에서 제거
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnItemDropped += OnSlotCleared;
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnItemDropped -= OnSlotCleared;
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if      (Keyboard.current.digit2Key.wasPressedThisFrame) TryHold(0);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame) TryHold(1);
        else if (Keyboard.current.digit4Key.wasPressedThisFrame) TryHold(2);
    }

    private void TryHold(int slotIndex)
    {
        if (InventoryManager.Instance == null) return;
        if (InventoryManager.Instance.GetItem(slotIndex) == null) return;

        // 같은 슬롯 다시 누르면 내려놓기
        if (_heldSlot == slotIndex)
        {
            PutDown();
            return;
        }

        // 다른 슬롯 교체
        if (_heldObject != null) PutDown();

        GameObject obj = InventoryManager.Instance.GetSlotObject(slotIndex);
        if (obj == null) return;

        _heldSlot   = slotIndex;
        _heldObject = obj;

        obj.transform.SetParent(handTransform);
        obj.transform.localPosition = holdOffset;
        obj.transform.localRotation = Quaternion.Euler(holdRotation);
        obj.transform.localScale    = Vector3.one * holdScale;
    }

    // 슬롯 위치로 복귀
    private void PutDown()
    {
        if (_heldObject == null) return;

        Transform slotDisplay = InventoryManager.Instance?.GetSlotDisplayTransform(_heldSlot);
        if (slotDisplay != null)
        {
            _heldObject.transform.SetParent(slotDisplay);
            _heldObject.transform.localPosition = Vector3.zero;
            _heldObject.transform.localRotation = Quaternion.identity;
            _heldObject.transform.localScale    = Vector3.one * (InventoryManager.Instance?.displayScale ?? 0.08f);
        }

        _heldObject = null;
        _heldSlot   = -1;
    }

    // 드롭/판매로 슬롯이 비워지면 손에서도 제거
    private void OnSlotCleared(int slotIndex)
    {
        if (_heldSlot == slotIndex)
        {
            _heldObject = null;
            _heldSlot   = -1;
        }
    }

    // EquipmentSystem에서 흡입기 장착 시 호출
    public void ForcePutDown() => PutDown();
}
