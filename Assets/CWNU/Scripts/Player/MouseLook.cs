using UnityEngine;
using UnityEngine.InputSystem;

// 카메라 오브젝트에 부착.
// playerBody: 플레이어 루트 Transform (좌우 회전 담당)
// 카메라 자체는 위아래 회전만 담당.
//
// 씬 설정:
//   Player (CharacterController)
//   └─ CameraHolder  ← 이 스크립트 부착, playerBody = Player 연결
//        └─ Main Camera
public class MouseLook : MonoBehaviour
{
    [Header("References")]
    public Transform playerBody;    // 좌우 회전할 플레이어 루트

    [Header("Settings")]
    public float sensitivity = 0.15f;           // 마우스 감도
    public float verticalClamp = 80f;           // 위아래 최대 각도 (±)
    public bool invertY = false;

    private float _xRotation = 0f;             // 현재 수직 회전값 누적

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible   = false;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        float mouseX = delta.x * sensitivity;
        float mouseY = delta.y * sensitivity * (invertY ? 1f : -1f);

        // 수직 회전 누적 후 클램프
        _xRotation = Mathf.Clamp(_xRotation + mouseY, -verticalClamp, verticalClamp);

        // 카메라: 위아래만
        transform.localRotation = Quaternion.Euler(_xRotation, 0f, 0f);

        // 플레이어 몸체: 좌우만
        if (playerBody != null)
            playerBody.Rotate(Vector3.up, mouseX);
    }

    // 외부에서 수직 회전 강제 리셋 (텔레포트 등)
    public void ResetVertical()
    {
        _xRotation = 0f;
        transform.localRotation = Quaternion.identity;
    }
}
 