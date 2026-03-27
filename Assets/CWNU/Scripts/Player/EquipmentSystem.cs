using UnityEngine;
using UnityEngine.InputSystem;

// Player 오브젝트에 부착.
// 1키: 흡입기 장착  /  G키: 장착 해제
// 장착 시 손에 들고 있던 아이템을 슬롯으로 복귀시킴
public class EquipmentSystem : MonoBehaviour
{
    [Header("References")]
    public GameObject absorberModel;    // 흡입기 모델 (선택)

    public bool IsEquipped { get; private set; }

    private ItemHolder _itemHolder;

    private void Awake()
    {
        _itemHolder = GetComponent<ItemHolder>();
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            _itemHolder?.ForcePutDown();    // 들고 있던 아이템 내려놓기
            SetEquipped(true);
        }
        else if (Keyboard.current.gKey.wasPressedThisFrame)
        {
            SetEquipped(false);
        }
    }

    public void SetEquipped(bool equipped)
    {
        IsEquipped = equipped;
        if (absorberModel != null)
            absorberModel.SetActive(IsEquipped);
    }
}
