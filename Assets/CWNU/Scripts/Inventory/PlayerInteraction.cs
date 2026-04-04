using UnityEngine;
using TMPro;

// Player 오브젝트에 부착.
// 화면 중앙 Raycast로 조준한 아이템 이름/가격을 UI에 표시.
// 픽업은 흡입기(AbsorberController)로만 가능.
public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public float pickupRange = 5f;
    public LayerMask itemLayer;

    [Header("UI")]
    public TextMeshProUGUI itemInfoText;

    private Camera _cam;

    private void Awake()
    {
        _cam = Camera.main;
    }

    private void Update()
    {
        ItemPickup target = FindTargetedItem();

        if (itemInfoText != null)
        {
            itemInfoText.gameObject.SetActive(target != null);
            if (target != null && target.itemData != null)
                itemInfoText.text = $"{target.itemData.itemName}  ${target.itemData.price}";
        }
    }

    private ItemPickup FindTargetedItem()
    {
        if (_cam == null) return null;

        Ray ray = new Ray(_cam.transform.position, _cam.transform.forward);

        if (!Physics.Raycast(ray, out RaycastHit hit, pickupRange, itemLayer))
            return null;

        var pickup = hit.collider.GetComponent<ItemPickup>();
        if (pickup == null) return null;

        var abs = hit.collider.GetComponent<AbsorbableItem>();
        if (abs != null && abs.IsAbsorbed) return null;

        return pickup;
    }

    private void OnDrawGizmosSelected()
    {
        if (_cam == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(_cam.transform.position, _cam.transform.forward * pickupRange);
    }
}
