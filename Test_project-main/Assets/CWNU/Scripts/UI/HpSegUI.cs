using UnityEngine;
using UnityEngine.UI;

public class HpSegUI : MonoBehaviour
{
    public GameObject seg1; // HP 1칸 (1/4)
    public GameObject seg2; // HP 2칸 (2/4)
    public GameObject seg3; // HP 3칸 (3/4)
    public GameObject seg4; // HP 4칸 (4/4)

    void Update()
    {
        if (PlayerStats.Instance == null) return;

        int seg = PlayerStats.Instance.currentSegments;

        seg1.SetActive(seg >= 1);
        seg2.SetActive(seg >= 2);
        seg3.SetActive(seg >= 3);
        seg4.SetActive(seg >= 4);
    }
}
