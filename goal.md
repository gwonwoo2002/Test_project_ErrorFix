# 프로젝트 목표 (Goal)

## 1. 특별 아이템 룸 씬 (최우선과제) ✅ 완료
- `SpecialItemRoom` 씬 생성
- `SpecialItemRoom.cs` : 씬 입장 시 spawnPoints에 특별 아이템 프리팹 스폰, 타이머/아이템 수거 완료 시 MainStage 복귀
- `GameManager.GoToSpecialRoom()` / `StageManager.LoadSpecialRoom()` 으로 씬 전환 연결
- Build Settings에 씬 등록 필요

---

## 2. 게임 종료 조건
- **플레이어 사망** → `PlayerStats.onPlayerDeath` 이벤트 → `GameManager.OnPlayerDied()` → GameOver
- **할당량 달성** → Maze2 씬의 `StageManager`가 매 Update에서 `currentMoney >= stage2Quota` 체크 → `GameManager.TriggerQuotaGameOver()` → GameOver
- GameOver 시 `GameOverUI` 활성화, BGM 전환 (`SoundManager.BGMType.GameOver`)

---

## 3. 시장(Market) 판매 시스템 ✅ 완료 (UI 배치 마무리 필요)
- `MarketUI.cs` 전면 재작성 — 행 클릭 선택/해제, 모두 선택, 판매 버튼
- `MarketItemRowUI.cs` 별도 파일 생성 — 동적 ItemRow 생성
- `InventoryManager.GetTotalInventoryValue()` 추가
- `MoneyUI.cs` 수정 — 인벤토리 총 가치 표시 (`소지품 가치\n$0 / $500`)
- UI 구조:
  ```
  Canvas (Sort Order 10)
  └─ MarketPanel (Image, MarketUI.cs)
     ├─ LeftPanel (Upgrade/Sell/Close 버튼)
     ├─ MainPanel
     │    ├─ MoneyText
     │    ├─ HeaderRow (이름/가격)
     │    ├─ Divider
     │    ├─ ItemList (VerticalLayoutGroup, Spacing 60)
     │    └─ BottomButtons (SelectAll/Sell)
     └─ SummaryPanel (합계/CountText/TotalPriceText)
  ```
- ⚠️ **미완료**: ItemRow 내 NameText/PriceText Anchor Y를 0~1 Stretch로 수정 필요 → RowDivider 위치 정상화

---

## 4. 컴퓨터 NPC (판매 Entity) ✅ 완료
- Cube 오브젝트에 `ComputerNPC.cs` Add — E키로 MarketUI 열기/닫기 정상 동작
- 범위 이탈 시 자동으로 MarketUI 닫힘
- MarketUI 열릴 때 PlayerInventoryHUD 자동 숨김 처리

---

## 5. 스테이지 흐름 및 게임오버 조건

```
MainMenu
  └─> MainStage
        ├─> [SpecialItemRoom] (선택)
        └─> Maze1 (1Stage)
              └─> MainStage
                    └─> Maze2 (2Stage)
                          └─> 게임오버 (할당량 달성 or 사망)
```

### 할당량 설정 (`GameManager` Inspector)
| 변수 | 기본값 | 설명 |
|------|--------|------|
| `stage1Quota` | 500 | Maze1 권장 달성 금액 |
| `stage2Quota` | 1000 | Maze2까지 총 목표 금액 (게임오버 조건) |

### 씬 이름 (Build Settings 등록 필수)
| 씬 변수 | 기본 씬 이름 |
|---------|------------|
| `mainMenuScene` | MainMenu |
| `mainStageScene` | MainStage |
| `maze1Scene` | Maze1 |
| `maze2Scene` | Maze2 |
| `specialItemScene` | SpecialItemRoom |

---

## 잔여 작업 체크리스트
- [ ] ItemRow — NameText/PriceText Anchor Y: 0~1 Stretch 수정 (RowDivider 위치 정상화)
- [ ] SpecialItemRoom 씬에 spawnPoints, 아이템 프리팹 실제 연결
- [ ] Maze1 / Maze2 씬에 `StageManager` 컴포넌트 배치 및 `stageType` 설정
- [ ] MainStage 씬에 `ComputerNPC` + `MarketUI` Canvas 배치
- [ ] `GameOverUI` 씬 연결 (사망/할당량 달성 결과 표시)
- [ ] Build Settings에 전체 씬 순서 등록
- [ ] NotoSansKR SDF 폰트 전체 TMP 오브젝트에 적용
