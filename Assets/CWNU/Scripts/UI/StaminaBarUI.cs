using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StaminaBarUI : MonoBehaviour
{
    [Header("References")]
    public TextMeshProUGUI staminaText;
    public Image fillImage;         // 선택: Image.fillAmount 방식

    void Start()
    {
        if (PlayerStats.Instance == null) return;

        PlayerStats.Instance.OnStaminaChanged += UpdateUI;
        UpdateUI(PlayerStats.Instance.currentStamina, PlayerStats.Instance.maxStamina);
    }

    void OnDestroy()
    {
        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnStaminaChanged -= UpdateUI;
    }

    void UpdateUI(float current, float max)
    {
        if (staminaText != null)
            staminaText.text = $"{(int)current} / {(int)max}";

        if (fillImage != null)
            fillImage.fillAmount = max > 0f ? current / max : 0f;
    }
}
