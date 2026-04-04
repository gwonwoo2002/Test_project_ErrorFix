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
    }

    void OnDisable()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.OnInventoryChanged -= Refresh;
    }

    void Start() => Refresh();

    void Refresh()
    {
        if (moneyText == null || InventoryManager.Instance == null) return;
        float value = InventoryManager.Instance.GetTotalInventoryValue();
        float goal = PlayerStats.Instance != null ? PlayerStats.Instance.goalMoney : 0f;
        moneyText.text = $"소지품 가치\n${(int)value} / ${(int)goal}";
    }
}
