using UnityEngine;
using UnityEngine.AI;

// NavMeshAgent 필수. 몬스터 오브젝트에 부착.
// Player Tag: "Player" 설정 필요.
// Collider IsTrigger 체크 필요 (MonsterAttack.cs와 공유 가능).
[RequireComponent(typeof(NavMeshAgent))]
public class MonsterAI : MonoBehaviour
{
    public enum State { Idle, Detected, Chasing, Stunned }

    [Header("Detection")]
    public float detectionRange = 10f;
    public float detectionDelay = 2f;   // 시야 진입 후 추격 시작까지 대기 시간
    public float lostSightTimeout = 2f; // 시야 이탈 후 추격 포기까지 시간

    [Header("Stun")]
    public float stunDuration = 3f;     // 충돌 후 경직 시간

    [Header("Wander")]
    public float wanderRadius = 10f;    // 배회 반경
    public float wanderInterval = 3f;   // 다음 목적지까지 대기 시간

    public State CurrentState => currentState;

    private State currentState = State.Idle;
    private NavMeshAgent agent;
    private Transform player;
    private Camera playerCamera;
    private float detectionTimer = 0f;
    private float stunTimer = 0f;
    private float wanderTimer = 0f;
    private float lostSightTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log("[MonsterAI] Player found: " + playerObj.name);
        }
        else
        {
            Debug.LogWarning("[MonsterAI] Player not found. Tag 'Player' 확인 필요.");
        }

        playerCamera = Camera.main;
        if (playerCamera != null)
            Debug.Log("[MonsterAI] Camera found: " + playerCamera.name);
        else
            Debug.LogWarning("[MonsterAI] Camera.main not found. Camera Tag 'MainCamera' 확인 필요.");
    }

    void Update()
    {
        switch (currentState)
        {
            case State.Idle:     UpdateIdle();     break;
            case State.Detected: UpdateDetected(); break;
            case State.Chasing:  UpdateChasing();  break;
            case State.Stunned:  UpdateStunned();  break;
        }
    }

    void UpdateIdle()
    {
        if (IsInPlayerView())
        {
            currentState = State.Detected;
            detectionTimer = 0f;
            agent.isStopped = false;
            Debug.Log("[MonsterAI] Player detected - 2초 후 추격 시작");
            return;
        }

        wanderTimer += Time.deltaTime;
        if (wanderTimer >= wanderInterval || !agent.isOnNavMesh || agent.remainingDistance < 0.5f)
        {
            wanderTimer = 0f;
            SetRandomWanderDestination();
        }
    }

    void SetRandomWanderDestination()
    {
        if (!agent.isOnNavMesh) return;

        Vector3 randomDir = Random.insideUnitSphere * wanderRadius;
        randomDir += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDir, out hit, wanderRadius, NavMesh.AllAreas))
        {
            agent.isStopped = false;
            agent.SetDestination(hit.position);
        }
    }

    void UpdateDetected()
    {
        detectionTimer += Time.deltaTime;
        if (detectionTimer >= detectionDelay)
        {
            currentState = State.Chasing;
            Debug.Log("[MonsterAI] Chase started!");
        }
    }

    void UpdateChasing()
    {
        if (player != null && agent.isOnNavMesh)
            agent.SetDestination(player.position);

        if (IsInPlayerView())
        {
            lostSightTimer = 0f;
        }
        else
        {
            lostSightTimer += Time.deltaTime;
            if (lostSightTimer >= lostSightTimeout)
            {
                lostSightTimer = 0f;
                wanderTimer = wanderInterval; // 즉시 새 목적지 탐색
                currentState = State.Idle;
                Debug.Log("[MonsterAI] Player lost - 배회 재개");
            }
        }
    }

    void UpdateStunned()
    {
        stunTimer += Time.deltaTime;
        if (stunTimer >= stunDuration)
        {
            if (agent.isOnNavMesh) agent.isStopped = false;
            currentState = State.Idle;
            Debug.Log("[MonsterAI] Stun ended - AI restarted (Idle)");
        }
    }

    // 플레이어 카메라 시야(Viewport) 기준으로 감지 + 장애물 레이캐스트 체크
    bool IsInPlayerView()
    {
        if (player == null || playerCamera == null) return false;

        float dist = Vector3.Distance(transform.position, player.position);
        if (dist > detectionRange) return false;

        // 카메라 뷰포트 안에 있는지 확인
        Vector3 viewport = playerCamera.WorldToViewportPoint(transform.position);
        if (!(viewport.z > 0f
            && viewport.x >= 0f && viewport.x <= 1f
            && viewport.y >= 0f && viewport.y <= 1f))
            return false;

        // 카메라→몬스터 사이 장애물 체크 (트리거 콜라이더 무시)
        Vector3 toMonster = transform.position - playerCamera.transform.position;
        if (Physics.Raycast(playerCamera.transform.position, toMonster.normalized,
            out RaycastHit hit, toMonster.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            // 레이가 몬스터 이외의 것에 먼저 맞으면 시야 차단 (벽, 장애물)
            if (hit.transform != transform && !hit.transform.IsChildOf(transform))
                return false;
        }

        return true;
    }

    // MonsterAI 충돌 시 호출 (외부에서도 호출 가능)
    public void GetStunned()
    {
        if (currentState == State.Stunned) return;
        currentState = State.Stunned;
        stunTimer = 0f;
        agent.isStopped = true;
        Debug.Log("[MonsterAI] Monster stunned for 3s");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && currentState == State.Chasing)
        {
            Debug.Log("[MonsterAI] Collision with player!");
            PlayerStats.Instance?.TakeHit();    // 데미지 먼저
            GetStunned();                        // 그 다음 경직

            PlayerController pc = other.GetComponent<PlayerController>();
            pc?.GetStunned(1f);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
