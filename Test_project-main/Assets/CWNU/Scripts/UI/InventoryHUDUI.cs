using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Canvas > InventoryHUD 오브젝트에 부착.
// InventoryManager.OnInventoryChanged 이벤트로 슬롯 2~4 자동 갱신.
//
// [Scene 설정]
//   slots 배열 크기 = 3  (슬롯 2~4, index 1~3)
//   slots[0] → 2번칸 UI, slots[1] → 3번칸, slots[2] → 4번칸
public class InventoryHUDUI : MonoBehaviour
{
    [System.Serializable]
    public class SlotUI
    {
        public Image           iconImage;
        public TextMeshProUGUI itemNameText;   // 선택
    }

    [Header("슬롯 2~4 UI (순서대로 연결)")]
    public SlotUI[] slots = new SlotUI[3];

    [Header("빈 슬롯 색상")]
    public Color emptyColor = new Color(1f, 1f, 1f, 0.15f);

    private void Start()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += Refresh;

        Refresh();
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    private void Refresh()
    {
        if (InventoryManager.Instance == null) return;

        for (int i = 0; i < slots.Length; i++)
        {
            int inventoryIndex = i + 1;   // 슬롯0은 Scanner 고정 → 1번부터
            ItemData item = InventoryManager.Instance.GetItem(inventoryIndex);
            SlotUI slot = slots[i];

            if (slot.iconImage != null)
            {
                bool hasIcon = item != null && item.icon != null;
                slot.iconImage.sprite = hasIcon ? item.icon : null;
                slot.iconImage.color  = Color.white;
            }

            if (slot.itemNameText != null)
                slot.itemNameText.text = item != null ? item.itemName : "";
        }
    }
}
