using UnityEngine;
using TMPro;

/// <summary>
/// HUD MoneyText — 현재 인벤토리 아이템들의 총 가치 표시.
/// (판매로 얻은 돈은 MarketUI의 MoneyText에서 별도 표시)
/// </summary>
public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    void OnEnable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    void Start()
    {
        // OnEnable 시점에 Instance가 없었을 경우 대비해 재구독
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
            InventoryManager.Instance.OnInventoryChanged += Refresh;
        }
        Refresh();
    }

    void Refresh()
    {
        if (moneyText == null || InventoryManager.Instance == null) return;
        float value = InventoryManager.Instance.GetTotalInventoryValue();
        float goal = PlayerStats.Instance != null ? PlayerStats.Instance.goalMoney : 0f;
        moneyText.text = $"Item Value\n${(int)value} / ${(int)goal}";
    }
}
