using UnityEngine;
using UnityEngine.Rendering;

// ItemPickup과 같은 오브젝트에 부착.
// 흡입 시 시각 변환 및 Collider 비활성화, 드롭 시 원상 복원을 담당.
public class AbsorbableItem : MonoBehaviour
{
    public bool IsAbsorbed { get; private set; }

    private Renderer[] _renderers;
    private Material[][] _originalMaterials;

    public void SetAbsorbed()
    {
        if (IsAbsorbed) return;

        // 모든 Renderer 수집 및 원본 Material 저장
        _renderers = GetComponentsInChildren<Renderer>();
        _originalMaterials = new Material[_renderers.Length][];

        for (int i = 0; i < _renderers.Length; i++)
        {
            _originalMaterials[i] = _renderers[i].sharedMaterials;

            // 원본을 복사해 새 인스턴스 생성 후 반투명 회색으로 변경
            Material[] ghostMats = new Material[_originalMaterials[i].Length];
            for (int j = 0; j < ghostMats.Length; j++)
            {
                ghostMats[j] = new Material(_originalMaterials[i][j]);
                ApplyGhostMaterial(ghostMats[j]);
            }

            _renderers[i].materials = ghostMats;
        }

        // 모든 Collider 비활성화 (재흡입 방지)
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        IsAbsorbed = true;
    }

    public void RestoreFromDrop()
    {
        if (!IsAbsorbed || _renderers == null) return;

        // 원본 Material 복원
        for (int i = 0; i < _renderers.Length; i++)
        {
            if (_renderers[i] != null)
                _renderers[i].sharedMaterials = _originalMaterials[i];
        }

        // 모든 Collider 재활성화
        foreach (var col in GetComponentsInChildren<Collider>())
            col.enabled = true;

        IsAbsorbed = false;
    }

    // URP 기준 반투명 회색 처리
    private void ApplyGhostMaterial(Material mat)
    {
        // Surface Type → Transparent
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", 0f);
        mat.SetInt("_SrcBlend", (int)BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = 3000;

        // 색상: 회색 + alpha 0.3
        Color ghost = new Color(0.5f, 0.5f, 0.5f, 0.3f);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", ghost);
        else if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", ghost);
    }
}
