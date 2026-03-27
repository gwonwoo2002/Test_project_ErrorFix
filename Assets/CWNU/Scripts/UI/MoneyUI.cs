using UnityEngine;
using TMPro;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI moneyText;

    void Start()
    {
        if (PlayerStats.Instance == null) return;

        PlayerStats.Instance.OnMoneyChanged += UpdateUI;
        UpdateUI(PlayerStats.Instance.currentMoney, PlayerStats.Instance.goalMoney);
    }

    void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnMoneyChanged -= UpdateUI;
    }

    void UpdateUI(float current, float goal)
    {
        if (moneyText != null)
            moneyText.text = $"${(int)current} / {(int)goal}";
    }
}
