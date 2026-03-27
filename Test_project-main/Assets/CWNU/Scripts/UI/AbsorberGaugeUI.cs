using UnityEngine;
using UnityEngine.UI;

// Canvas UI 오브젝트에 부착.
// AbsorberController의 GaugeProgress를 읽어 흡입 게이지를 화면에 표시한다.
public class AbsorberGaugeUI : MonoBehaviour
{
    [Header("References")]
    public AbsorberController absorberController;

    [Header("UI")]
    public GameObject gaugeRoot;   // 게이지 전체 부모 (활성/비활성 토글)
    public Image gaugeImage;       // Fill Amount 방식 Image

    private void Update()
    {
        if (absorberController == null) return;

        float progress = absorberController.GaugeProgress;

        gaugeRoot.SetActive(progress > 0f);
        gaugeImage.fillAmount = progress;
    }
}
