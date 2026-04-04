using UnityEngine;
using UnityEngine.UI;

// Canvas 자식 오브젝트에 부착.
// DoorProgressUI와 동일한 원형(Radial 360) 방식으로 흡입 게이지 표시.
//
// Inspector 설정:
//   absorberController : AbsorberController 연결
//   progressRing       : Image (Filled / Radial360 / Top / Clockwise)
//   backgroundRing     : 배경 링 Image (선택)
public class AbsorberGaugeUI : MonoBehaviour
{
    [Header("References")]
    public AbsorberController absorberController;
    public Image progressRing;
    public Image backgroundRing;

    [Header("색상 (0% → 50% → 100%)")]
    public Color colorStart = Color.white;
    public Color colorMid   = new Color(0f, 0.85f, 1f);    // 하늘색
    public Color colorEnd   = Color.cyan;

    private CanvasGroup _cg;

    void Start()
    {
        _cg = GetComponent<CanvasGroup>();
        if (_cg == null) _cg = gameObject.AddComponent<CanvasGroup>();

        if (progressRing != null)
        {
            progressRing.type          = Image.Type.Filled;
            progressRing.fillMethod    = Image.FillMethod.Radial360;
            progressRing.fillOrigin    = (int)Image.Origin360.Top;
            progressRing.fillClockwise = true;
            progressRing.fillAmount    = 0f;
        }

        SetVisible(false);
    }

    void Update()
    {
        if (absorberController == null) { SetVisible(false); return; }

        float progress = absorberController.GaugeProgress;
        bool  show     = progress > 0f;
        SetVisible(show);

        if (show) ApplyFill(progress);
    }

    void ApplyFill(float t)
    {
        if (progressRing == null) return;

        progressRing.fillAmount = t;

        Color c = t <= 0.5f
            ? Color.Lerp(colorStart, colorMid,  t * 2f)
            : Color.Lerp(colorMid,   colorEnd, (t - 0.5f) * 2f);
        progressRing.color = c;
    }

    void SetVisible(bool show)
    {
        if (_cg == null) return;
        _cg.alpha          = show ? 1f : 0f;
        _cg.blocksRaycasts = show;
    }
}
