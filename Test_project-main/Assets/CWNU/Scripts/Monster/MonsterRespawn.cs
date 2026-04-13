using System.Collections;
using UnityEngine;

// MonsterRespawnManager 오브젝트에 부착.
// 맵 최대 몬스터 1마리 유지.
// 스폰 트리거: SpawnPointTrigger.cs (각 스폰 포인트에 부착)
// 끝방 리스폰: EndRoomTrigger.cs → TriggerRespawn() 호출
public class MonsterRespawn : MonoBehaviour
{
    public static MonsterRespawn Instance { get; private set; }

    [Header("Spawn Settings")]
    public Transform[] spawnPoints;     // Inspector에서 스폰 포인트 3개 연결
    public GameObject monsterPrefab;    // 몬스터 프리팹 연결
    public float respawnDelay = 10f;    // 끝방 진입 후 리스폰까지 대기 시간
    public int maxMonsters = 2;         // 맵 최대 몬스터 수

    private GameObject currentMonster;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        // 씬에 미리 배치된 몬스터를 currentMonster로 등록
        MonsterAI existing = FindObjectOfType<MonsterAI>(true);
        if (existing != null)
            currentMonster = existing.gameObject;
    }

    // SpawnPointTrigger에서 호출 — 랜덤 스폰 포인트에서 생성
    public void SpawnAtRandom()
    {
        if (monsterPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[MonsterRespawn] monsterPrefab 또는 spawnPoints 미설정!");
            return;
        }

        // 활성 몬스터 수가 최대치 이상이면 스폰 취소
        int activeCount = FindObjectsByType<MonsterAI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length;
        if (activeCount >= maxMonsters)
        {
            Debug.Log($"[MonsterRespawn] 몬스터 {activeCount}/{maxMonsters} 최대치. 스폰 취소.");
            return;
        }

        int idx = Random.Range(0, spawnPoints.Length);
        currentMonster = Instantiate(monsterPrefab, spawnPoints[idx].position, spawnPoints[idx].rotation);
        Debug.Log($"[MonsterRespawn] Monster spawned at spawnPoint[{idx}]");
    }

    // EndRoomTrigger에서 호출 — 10초 후 랜덤 포인트에 리스폰
    public void TriggerRespawn()
    {
        StartCoroutine(RespawnCoroutine());
    }

    IEnumerator RespawnCoroutine()
    {
        Debug.Log($"[MonsterRespawn] {respawnDelay}초 후 리스폰...");
        yield return new WaitForSeconds(respawnDelay);

        if (monsterPrefab == null || spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("[MonsterRespawn] monsterPrefab 또는 spawnPoints 미설정!");
            yield break;
        }

        if (currentMonster != null)
            Destroy(currentMonster);

        int idx = Random.Range(0, spawnPoints.Length);
        currentMonster = Instantiate(monsterPrefab, spawnPoints[idx].position, spawnPoints[idx].rotation);
        Debug.Log($"[MonsterRespawn] Monster respawned at spawnPoint[{idx}]");
    }
}
