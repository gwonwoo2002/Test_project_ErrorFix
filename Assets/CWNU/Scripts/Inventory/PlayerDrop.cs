using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착.
// 2~4키를 0.7초 홀드하면 해당 인벤토리 슬롯(0~2) 아이템을 바닥에 드롭.
public class PlayerDrop : MonoBehaviour
{
    public float dropDistance = 1.5f;

    // 0번(무기 슬롯)은 드롭 불가. 2키→슬롯1, 3키→슬롯2, 4키→슬롯3
    private readonly Key[] _keys      = { Key.Digit2, Key.Digit3, Key.Digit4 };
    private readonly float[] _holdTimes = new float[3];

    private ItemHolder _itemHolder;

    private void Awake()
    {
        _itemHolder = GetComponent<ItemHolder>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        for (int i = 0; i < 3; i++)
        {
            if (Keyboard.current[_keys[i]].isPressed)
            {
                _holdTimes[i] += Time.deltaTime;
                if (_holdTimes[i] >= 0.7f)
                {
                    Vector3 dropPos = GetFloorDropPosition();
                    InventoryManager.Instance.DropItem(i + 1, dropPos);
                    _holdTimes[i] = 0f;
                }
            }
            else
            {
                _holdTimes[i] = 0f;
            }
        }
    }

    private Vector3 GetFloorDropPosition()
    {
        Vector3 dropPoint = transform.position + transform.forward * dropDistance;

        if (Physics.Raycast(dropPoint + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 10f))
            return hit.point + Vector3.up * 0.1f;

        return dropPoint;
    }
}
