using UnityEngine;

// 몬스터 오브젝트에 부착. Collider는 IsTrigger 체크 필요.
// Player 오브젝트에 Tag: "Player" 설정 필요.
public class MonsterAttack : MonoBehaviour
{
    public float damage     = 50f;  // 1회 데미지 (기본 100HP → 2회 사망)
    public float attackCooldown = 1.5f; // 같은 플레이어에 재공격 대기 시간

    private float _cooldownTimer;

    void Update()
    {
        if (_cooldownTimer > 0f)
            _cooldownTimer -= Time.deltaTime;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (_cooldownTimer > 0f) return;

        MonsterAI ai = GetComponent<MonsterAI>();
        if (ai == null || ai.CurrentState != MonsterAI.State.Chasing) return;

        PlayerStats.Instance?.TakeHit();
        _cooldownTimer = attackCooldown;
    }
}
