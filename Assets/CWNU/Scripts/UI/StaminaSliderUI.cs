using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Stamina 가로 바 UI — 하단 중앙 배치
///
/// [Scene 설정]
/// Canvas 하위:
///   StaminaBarRoot (Empty) ← 이 스크립트 부착
///     ├── StaminaBg   (Image) 흰색 → Color 진회색  Width:300 Height:16
///     └── StaminaFill (Image) 노란색, Filled / Horizontal / Left
///         Width:300 Height:16  (StaminaBg와 동일 위치)
///
/// StaminaBarRoot Anchor: Bottom Center
/// Pos Y: 40 (화면 하단에서 40px 위)
/// </summary>
public class StaminaSliderUI : MonoBehaviour
{
    [Header("References")]
    public Image staminaFill;

    [Header("Colors")]
    public Color fullColor  = new Color(1f, 0.92f, 0.1f, 1f);   // 노랑
    public Color lowColor   = new Color(1f, 0.35f, 0.0f, 1f);   // 주황 (25% 이하)

    private PlayerStats _stats;

    void Start()
    {
        _stats = PlayerStats.Instance;

        if (staminaFill != null)
        {
            staminaFill.type          = Image.Type.Filled;
            staminaFill.fillMethod    = Image.FillMethod.Radial180;
            staminaFill.fillOrigin    = 2; // Top
            staminaFill.fillClockwise = false;
        }
    }

    void Update()
    {
        if (_stats == null) { _stats = PlayerStats.Instance; return; }
        if (staminaFill == null) return;

        float ratio = Mathf.Clamp01(_stats.currentStamina / _stats.maxStamina);
        staminaFill.fillAmount = ratio;

        // 25% 이하 → 주황 깜빡임
        if (ratio < 0.25f)
        {
            float blink = Mathf.Abs(Mathf.Sin(Time.time * 5f));
            staminaFill.color = Color.Lerp(lowColor, fullColor * 0.5f, blink);
        }
        else
        {
            staminaFill.color = Color.Lerp(lowColor, fullColor, (ratio - 0.25f) / 0.75f);
        }
    }
}
