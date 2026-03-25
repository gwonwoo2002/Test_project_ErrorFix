using UnityEngine;

// Player 오브젝트에 부착.
// Animator가 걷기 애니메이션으로 머리를 흔든 뒤,
// LateUpdate에서 머리 본 회전을 마우스 시선으로 덮어씌움.
//
// headBone  : Animator의 머리 본 Transform (Hierarchy에서 직접 연결)
// mouseLook : CameraHolder에 붙은 MouseLook 컴포넌트
public class HeadLook : MonoBehaviour
{
    [Header("References")]
    public Transform headBone;
    public MouseLook mouseLook;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float verticalWeight = 0.6f;  // 머리가 수직 시선을 따라가는 비율
                                         // 0 = 수평 고정, 1 = 카메라와 동일하게 움직임

    void LateUpdate()
    {
        if (headBone == null || mouseLook == null) return;

        // Animator가 이 프레임에 설정한 머리 회전을 덮어씀.
        // - 수직(pitch): 마우스 상하 각도 × weight
        // - 수평(yaw)  : 플레이어 몸체가 이미 회전하므로 로컬 0으로 고정
        //                (걷기 애니메이션의 좌우 흔들림도 함께 제거됨)
        float pitch = mouseLook.VerticalAngle * verticalWeight;
        headBone.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
 