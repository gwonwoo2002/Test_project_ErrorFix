using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBarUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI hpText;
    public Image fillImage;         // 선택: Image.fillAmount 방식 (연결하면 바 형태로 표시)

    void Start()
    {
        if (PlayerStats.Instance == null) return;

        PlayerStats.Instance.OnHealthChanged += UpdateUI;
        UpdateUI(PlayerStats.Instance.currentHP, PlayerStats.Instance.maxHP);
    }

    void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnHealthChanged -= UpdateUI;
    }

    void UpdateUI(float current, float max)
    {
        if (hpText != null)
            hpText.text = $"{(int)current} / {(int)max}";

        if (fillImage != null)
            fillImage.fillAmount = max > 0f ? current / max : 0f;
    }
}
