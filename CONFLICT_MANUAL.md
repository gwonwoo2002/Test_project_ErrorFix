# Unity Git 충돌 해결 매뉴얼

## 1. 충돌 예방 규칙

| 규칙 | 이유 |
|------|------|
| 작업 전 항상 `git pull` 먼저 | 최신 상태에서 작업 시작 |
| `git push --force` 절대 금지 | 동료 커밋 삭제 위험 |
| 같은 Scene / Prefab 동시 편집 금지 | YAML 충돌 주원인 |
| 커밋을 작게 자주 | 충돌 범위 축소 |

---

## 2. 충돌 발생 시 기본 흐름

```
git pull
  ↓
CONFLICT 발생
  ↓
git status 로 충돌 파일 확인
  ↓
파일 종류에 따라 아래 방법으로 해결
  ↓
git add .
git commit
git push
```

---

## 3. 파일 종류별 해결 방법

### .cs (C# 스크립트)

충돌 마커를 직접 편집합니다.

```
<<<<<<< HEAD
// 내 코드
int hp = 100;
=======
// 동료 코드
int hp = 200;
>>>>>>> origin/main
```

위 마커를 모두 지우고 최종 코드로 정리:

```csharp
int hp = 200; // 동료 코드가 맞다면 이렇게 정리
```

---

### .unity / .prefab / .asset (Scene, Prefab)

**방법 A: UnityYAMLMerge 자동 병합 (권장)**

`.gitattributes`에 SmartMerge 설정이 되어 있으면 `git pull` 시 자동 시도됩니다.
자동 병합 실패 시 방법 B로 이동합니다.

**방법 B: 둘 중 하나 선택**

내 버전 유지:
```bash
git checkout --ours Assets/Scenes/SampleScene.unity
git add Assets/Scenes/SampleScene.unity
```

동료 버전 채택:
```bash
git checkout --theirs Assets/Scenes/SampleScene.unity
git add Assets/Scenes/SampleScene.unity
```

---

### .meta 파일

`.meta`는 삭제하거나 충돌 시 **동료 버전을 채택**하는 것이 일반적으로 안전합니다.

```bash
git checkout --theirs Assets/어떤파일.meta
git add Assets/어떤파일.meta
```

> .meta 파일을 지우면 Unity에서 GUID가 깨져 참조가 끊길 수 있으니 주의

---

### .md 파일

텍스트 파일이므로 직접 편집해서 충돌 마커 제거 후 저장합니다.

---

## 4. 충돌 상태 확인 명령어

```bash
# 충돌 난 파일 목록 확인
git status

# 충돌 마커가 있는 파일 검색
git diff --check

# 충돌 해결 후 스테이징
git add .

# 병합 커밋 생성
git commit

# 푸시
git push
```

---

## 5. 병합 자체를 취소하고 싶을 때

```bash
git merge --abort
```

pull 전 상태로 되돌아갑니다.

---

## 6. GitHub Desktop 사용 시

1. **Fetch origin** → **Pull origin** 순서로 진행
2. 충돌 발생 시 상단에 충돌 파일 목록 표시됨
3. `Open in Visual Studio Code` 버튼으로 충돌 마커 편집
4. 해결 후 `Mark as resolved` 클릭
5. `Commit merge` → `Push origin`

---

## 7. 긴급 상황 - 내 작업을 임시 보관하고 pull 받기

```bash
# 내 변경사항 임시 저장
git stash

# 최신 코드 받기
git pull

# 내 작업 복원
git stash pop
```

`stash pop` 시 충돌이 나면 3번 항목 방법으로 해결합니다.
