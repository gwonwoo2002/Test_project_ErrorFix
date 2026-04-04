using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public const int SlotCount = 4;          // 슬롯 4개
    public const int WeaponSlot = 0;          // 0번 = 무기 전용 (고정)
    public const int ItemSlotStart = 1;        // 일반 아이템은 1번부터

    private ItemData[] slots = new ItemData[SlotCount];
    private GameObject[] slotObjects = new GameObject[SlotCount];

    [Header("슬롯 표시 위치 (Inspector에서 Empty 오브젝트 4개 연결)")]
    public Transform[] slotDisplayTransforms;  // 4개 — HUD 위치의 Empty
    public float displayScale = 0.08f;

    public event System.Action OnInventoryChanged;
    public event System.Action<int> OnItemDropped;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start() { PrintInventory(); }

    // ── 무기 슬롯 전용 등록 (WeaponHolder 등에서 호출) ──────────
    public void RegisterWeapon(ItemData item, GameObject obj)
    {
        slots[WeaponSlot] = item;
        slotObjects[WeaponSlot] = obj;

        if (obj != null
            && slotDisplayTransforms != null
            && slotDisplayTransforms[WeaponSlot] != null)
        {
            obj.transform.SetParent(slotDisplayTransforms[WeaponSlot]);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one * displayScale;
            obj.SetActive(true);
        }

        OnInventoryChanged?.Invoke();
        PrintInventory();
    }

    // ── 일반 아이템 추가 (index 1~3만 사용) ────────────────────
    public bool AddItem(ItemData item, GameObject source)
    {
        for (int i = ItemSlotStart; i < SlotCount; i++)   // 0번 건너뜀
        {
            if (slots[i] != null) continue;

            slots[i] = item;
            slotObjects[i] = source;

            if (source != null
                && slotDisplayTransforms != null
                && i < slotDisplayTransforms.Length
                && slotDisplayTransforms[i] != null)
            {
                source.transform.SetParent(slotDisplayTransforms[i]);
                source.transform.localPosition = Vector3.zero;
                source.transform.localRotation = Quaternion.identity;
                source.transform.localScale = Vector3.one * displayScale;
                source.SetActive(true);
            }

            OnInventoryChanged?.Invoke();
            PrintInventory();
            return true;
        }
        Debug.Log("[Inventory] 인벤토리가 가득 찼습니다.");
        return false;
    }

    // ── 아이템 드롭 (무기 슬롯 보호) ───────────────────────────
    public void DropItem(int slotIndex, Vector3 dropPosition)
    {
        if (slotIndex == WeaponSlot)
        {
            Debug.Log("[Inventory] 무기 슬롯은 드롭할 수 없습니다.");
            return;
        }
        if (slots[slotIndex] == null) return;

        GameObject obj = slotObjects[slotIndex];
        if (obj != null)
        {
            obj.transform.SetParent(null);
            obj.transform.position = dropPosition;

            var absorbable = obj.GetComponent<AbsorbableItem>();
            obj.transform.localScale = (absorbable != null && absorbable.OriginalScale != Vector3.zero)
                ? absorbable.OriginalScale
                : Vector3.one;

            absorbable?.RestoreFromDrop();
            obj.SetActive(true);
        }

        slots[slotIndex] = null;
        slotObjects[slotIndex] = null;
        OnInventoryChanged?.Invoke();
        OnItemDropped?.Invoke(slotIndex);
        PrintInventory();
    }

    // ── 판매 (무기 슬롯 보호) ───────────────────────────────────
    public void SellItem(int slotIndex)
    {
        if (slotIndex == WeaponSlot)
        {
            Debug.Log("[Inventory] 무기 슬롯은 판매할 수 없습니다.");
            return;
        }
        if (slots[slotIndex] == null) return;

        if (slotObjects[slotIndex] != null)
            Destroy(slotObjects[slotIndex]);

        slots[slotIndex] = null;
        slotObjects[slotIndex] = null;
        OnInventoryChanged?.Invoke();
        OnItemDropped?.Invoke(slotIndex);
        PrintInventory();
    }

    // ── 조회 ────────────────────────────────────────────────────
    public ItemData GetItem(int slotIndex) => slots[slotIndex];
    public GameObject GetSlotObject(int slotIndex) => slotObjects[slotIndex];
    public Transform GetSlotDisplayTransform(int index) =>
        (slotDisplayTransforms != null && index < slotDisplayTransforms.Length)
            ? slotDisplayTransforms[index]
            : null;

    private void PrintInventory()
    {
        string log = "[Inventory]";
        for (int i = 0; i < SlotCount; i++)
        {
            string name = slots[i] != null ? slots[i].itemName : "비어있음";
            string label = i == WeaponSlot ? "🔫무기" : $"{i}";
            log += $" [{label}:{name}]";
        }
        Debug.Log(log);
    }
}
