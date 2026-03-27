using UnityEngine;

// 몬스터 오브젝트에 부착. Collider는 IsTrigger 체크 필요.
// Player 오브젝트에 Tag: "Player" 설정 필요.
public class MonsterAttack : MonoBehaviour
{
    // TakeHit()은 MonsterAI.OnTriggerEnter에서 호출
    void OnTriggerEnter(Collider other) { }
}
