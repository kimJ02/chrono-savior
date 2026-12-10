# Chrono Savior (Unity) — 작업 규칙

이 파일은 이 저장소에서 작업하는 모든 클로드 세션이 시작할 때 읽는 규칙이다. **규칙만 담는다** — 지금 상태·수치·다음 할 일은 `PROGRESS.md`·`HANDOFF.md`에 있다.
(2026-12-08 정리: 원본 HTML 제거, 끝난 일의 지시·사고 경위·중복 상태를 걷어 냈다. 옛 전문은 git 기록에.)

## 시작할 때 읽을 것

1. **`PROGRESS.md`** — 지금 상태 · 다음 할 일 · 확인 필요 · 배치 검증 명령.
2. **`HANDOFF.md`** — 지금 작업의 범위·확정 수치.
3. 필요할 때만: `docs/worksplit.md`(분업·공유 계약), `docs/chapter-stage-spec.md`(챕터·스테이지 구조), 그 밖의 `docs/`.

## 기준

- **기준은 팀 기획과 사용자 결정이다.** 예전 원본 HTML 시제품(`reference/project_test.html`)은 2026-12-08 사용자 결정으로 저장소에서 뺐다 — 다시 찾아 읽거나 "원본과 다르다"고 짚지 않는다.
  코드 주석·옛 문서의 `project_test.html:NNNN` 인용은 옛 출처 표기일 뿐이다(필요하면 git 기록에서 볼 수 있다). 새로 쓰지 않는다.
- **`HANDOFF.md`·사용자 지시 범위 밖의 시스템은 임의로 만들지 않는다.** 애매하면 넓히지 말고 `PROGRESS.md` "확인 필요"에 남긴다.
- 대충 굴러가게만 만들지 않는다 — 정한 동작은 엣지케이스까지 맞추고 테스트로 증명한다.
- 2026-09-10에 지운 임시방편(R키 부활 · Tab 캐릭터 전환 · 숫자키 강화/빌드 선택)은 되살리지 않는다 — 정식 자리는 로비 탭, 죽으면 결과 화면 → 로비.

## 커밋 · 브랜치

- **커밋은 리뷰·되돌리기가 가능한 작업 단위로.** 기능이 눈에 보이게 동작하면 커밋한다(하루치를 몰아서 하지 않는다).
- **`PROGRESS.md`는 재개에 필요한 사실이 바뀌는 커밋에서 갱신한다** — 무엇이 됐나(로그 한 항목, 짧게) · 지금 상태 · 다음 할 일 · 확인 필요. 문서만 고치는 따라잡기 커밋은 만들지 않는다(다음 작업 커밋에 같이).
- **브랜치는 필요할 때만 판다** — 두 세션 이상이 동시에 작업할 때, 씬·공용 프리팹을 고칠 때, 큰 구조 변경일 때. 혼자 이어서 하는 작업은 지금 작업 브랜치에 이어 커밋한다(화면·기능 하나마다 새 브랜치를 파지 않는다).
  브랜치 이름은 내용과 맞게, **병합되면 로컬·원격 모두 지운다.**
- `main`에는 병합으로만 올린다(혼자 고치는 작은 후속 수정은 예외). 병합 전 `origin/main`을 받아 그 위에 얹는다.
- 병합 때 `PROGRESS.md` 충돌: 로그는 양쪽을 다 남기고, 지금 상태·다음 할 일·확인 필요는 병합 후 사실에 맞게 새로 쓴다.
- 커밋 메시지는 무엇을 했는지 + (필요하면) 왜.

## 협업 (여러 세션·팀원)

- **같은 씬(`.unity`)을 동시에 편집하지 않는다.** 이미 있는 프리팹도 한 번에 한 세션만. 새 공용 폴더는 각자 만들지 말고 `main`에 폴더만 먼저 올린다(폴더 `.meta` GUID 충돌).
- **팀원 담당 파일**(`docs/worksplit.md`)은 확인하고 건드린다.
- 여러 세션이 나눠 하는 작업은 `docs/worksplit.md`에 적는다: 담당 · 건드릴/건드리면 안 될 파일 · 공유 계약(타입·시그니처를 코드 블록으로) · 완료 기준 · 범위 밖. 혼자 하는 작업은 적지 않아도 된다.
- 다른 세션이 "고쳤다"고 적어 둔 브랜치는 실제 diff(`git show <branch>:<path>`)로 확인하고 받는다.
- **Unity 에디터가 열린 프로젝트에는 배치모드를 돌리지 않는다**(프로젝트가 잠겨 크래시) — 닫아 달라고 하거나 다른 폴더의 사본에서 돌린다.

## 코드 구조

`Assets/Scripts/`는 일곱 폴더 = 일곱 네임스페이스(`ChronoSavior.<폴더>`) = 일곱 asmdef. Editor는 `ChronoSavior.Editor`, 테스트는 `ChronoSavior.Tests.PlayMode`(`Assets/Tests/PlayMode/<도메인>/`).

| 층 | asmdef | 참조 가능 | 들어가는 것 |
|---|---|---|---|
| 0 | `Core` | 없음 | 공용 계약·인터페이스·이벤트(`GameState`·`CombatEvents`·`IDamageable`·`ISpawnProtectable`·`IStasisable`…), `GameInput`, `PlayerProfile`, 데이터 SO 기본 타입 |
| 1 | `World` · `Combat` | 0 | 필드·카메라·발판 · 투사체·피해 판정 공용 인프라 |
| 2 | `Characters` · `Enemies` | 0~1 | 플레이어·캐릭터별 무기 · 몬스터 AI |
| 3 | `Systems` | 0~2 | 스포너·가챠·세이브 등 오케스트레이션 |
| 4 | `UI` | 0~3 | HUD·로비·결과 화면 |

- **같은 층끼리 참조 금지**(특히 `Characters` ↔ `Enemies`) — 태그(`Enemy`)와 `Core` 인터페이스로만 주고받는다. 낮은 층이 높은 층의 일을 요청해야 하면 `Core` 이벤트로 뒤집는다(예: `EnemySpawnRequestBus` — 구독은 `OnEnable`/`OnDisable`에서 짝 맞춰).
- 공격은 `Destroy()`를 직접 부르지 않고 `IDamageable.TakeDamage()`(지속 피해는 `TakeTickDamage()`)를 거친다.
- 키 입력은 `GameInput`으로만 읽는다(`Input.GetKey` 직접 호출 금지).
- **설정 데이터(모두 같은 값, 기획 튜닝)는 ScriptableObject, 세이브 데이터(플레이어마다·런타임에 바뀜)는 `PlayerProfile`(직렬화 클래스, SO 아님)** — 파일 입출력은 `Systems`. 프로필 쓰기는 의미 있는 메서드로.
- SO는 수치만. 종류마다 **행동**이 다르면 전용 스크립트를 따로 만든다(`EnemyMove`에 분기를 쌓지 않는다).
- 데이터 에셋 위치: `Assets/Data/Enemies/`(`EnemyData`·`MonsterCatalog`), `Assets/Data/Characters/`(`CharacterArtSet`), `Assets/Data/Stages/`(`StageArtSet`). 무기 수치: 마법사·메카닉 스킬트리는 `Assets/Resources/Weapons/Weapon_Mage.asset`·`Weapon_Gunner.asset`(`MageSpecData`·`GunnerSpecData`, 2026-12-08) — 공식과 층 문턱은 `*SpecConfig`에 남고 세기만 에셋(정적 공식이 씬 없이 읽어야 해서 `Resources`, `*SpecConfig.Data`). 살수(`BladeCombat` 안 상수)는 아직 코드. **유물 표는 팀 구글 시트가 원본**(2026-12-10) → 메뉴 `ChronoSavior/유물 표/구글 시트에서 받기`로 `Assets/Resources/Relics/RelicTable.csv`에 받아 커밋(`Core/RelicSheet`). 발동 동작은 코드, 표와는 `id`로 잇는다 — 코드에 새 유물 id를 쓰면 시트에도 넣는다(`RelicSheetTests`).
- 용어는 `Enemy`(옛 `Monster` 쓰지 않음). 에셋 이름은 `<도메인>_<이름>`(`Enemy_Base.prefab`).
- **정의만 하고 호출부를 안 만드는 실수**를 조심한다 — 정의와 사용처가 다른 파일인 공개 API는 `OriginalFidelityTests.DefinedApis_AreActuallyCalledSomewhere` 목록에 넣는다.

## 씬 · 에셋 · UI 안전

- **씬 3개**: `00_Persistent`(빌드 0, 늘 떠 있음 — 부팅·흐름·UI 판·카메라·소리) + `10_Lobby` + `20_Combat`. 월드 씬은 `GameFlow`가 불러오고 내린다. 씬 파일이 유일한 원본이고, 고친 뒤엔 메뉴 `ChronoSavior/씬 구성 검증`.
- **전투 맵은 프리팹(2026-12-08)**: `20_Combat`의 땅·발판·포탈은 `Assets/Prefabs/Maps/Map_Forest.prefab`(루트 `StageVisuals`) 안에 있고 타일 그림이 구워져 있다. 맵은 **프리팹에서** 고치고(씬 인스턴스에 오브젝트를 더하지 말 것), 판정 크기·그림을 바꾸면 메뉴 `ChronoSavior/맵 프리팹/타일 다시 굽기`. 발판 좌표는 아직 `FieldLayout`에도 있어 둘을 같이 고친다(`MapPrefabTests`).
- 씬끼리는 직렬화 참조가 안 된다 — 등록으로 잇는다. 같은 씬은 `[SerializeField]`, 실행 중 생기는 것은 만드는 쪽이 넘긴다. **실행 코드에서 씬 찾기(`Find*`·`FindWithTag`·`Camera.main`) 금지**(`WorldLookupTests`).
- 실행 중 `new GameObject`를 만드는 코드는 `CreationOwnershipTests` 목록에 이유를 적어야 통과한다. 전투 물체·몹 종류는 프리팹(`Assets/Prefabs/`).
- **`.meta`를 임의로 삭제·재생성·편집하지 않는다**(옮길 땐 에셋과 같이 `git mv`). **`.unity`/`.prefab` YAML은 손으로 고치지 않는다.** `MonoBehaviour` 클래스·파일 이름을 바꾸지 않고, 직렬화 필드 이름을 바꾸면 `[FormerlySerializedAs]`. 의도하지 않은 `.meta` 변화가 보이면 멈추고 보고한다.
- **UI 모양은 프리팹이 원본**(`Resources/UI/Views/<화면>View.prefab`, 화면 코드는 `LoadView<T>`로 붙여 동작만 잇는다). 프리팹은 메뉴 `ChronoSavior/UI 프리팹/…`로 처음 짓고, 이미 있으면 덮어쓰지 않는다(에디터에서 고친 배치가 사라진다). 화면 교체·직렬화 구조 변경 같은 큰 UI 작업은 분석 → 사용자 승인 → 실행, 작은 수정은 바로 한다. 기존 화면·버튼·키 조작을 없애야 하면 먼저 묻는다. 절차: `.claude/skills/unity-ui-refactor/SKILL.md`.
- **라이선스 이펙트 그림은 git 밖**(`Assets/Resources/Vfx/`, 키로 불러온다 — 메뉴 `ChronoSavior/VFX 팩 가져오기`). 우리가 만든 그림은 git 안(`Assets/Resources/Art/`).
- **도트 크기**: 월드 그림·이펙트는 도트 배율 2(`Core.DotScale`), 캐릭터 그림 높이 0.75유닛. 판정에 맞춰 그림을 늘리지 않는다. PPU는 "보이는 크기 == 콜라이더 크기"가 되게 정한다(일괄 100으로 바꾸지 않는다). 상세: `docs/pixel-standard.md`.
- 렌더 정렬 순서는 [`docs/render-order.md`](docs/render-order.md) — 새 값을 쓰기 전에 거기 적는다.

**물리 레이어·태그** (`ProjectSettings/TagManager.asset`, 새 번호는 먼저 이 표에 예약)

| 번호 | 이름 | 용도 |
|---|---|---|
| 6 | Player | 플레이어 — Enemy와의 물리 충돌만 끔(서로 밀어내지 않게), Ground와는 충돌 |
| 7 | Enemy | 적 전체(태그도 `Enemy` — 공격 판정이 이 태그로 대상을 고른다) |
| 8 | Ground | 바닥·발판(접지 판정) |

## 테스트 · 검증

- 물리(`Rigidbody2D`/`Collider2D`)가 얽힌 로직은 PlayMode 테스트로 증명한다. EditMode 배치에서 Physics2D 쿼리를 믿지 않는다.
- 작업 중에는 영향받는 테스트를, **`main` 병합 전에는 전체 PlayMode**를 돌린다. 결과가 그때그때 다른 테스트·이미 알려진 실패는 `PROGRESS.md` "확인 필요"에 적어 두고 새 실패와 구분한다.
- 테스트는 진짜 세이브를 못 건드린다(`TestSaveSandbox`) — 자기 경로가 필요하면 끝날 때 `SaveService.PathOverride = TestSaveSandbox.Path`로 되돌린다.
- 배치로 씬을 열어 저장하면 `PixelPerfectCamera`가 Viewport Rect를 바꿔 저장할 수 있다 — 저장 뒤 씬 diff를 확인한다.
- **검증 못 한 것은 "미검증"으로 적는다**(커밋 메시지·`PROGRESS.md`). 그림·연출은 캡처로 확인하고 보여 준다.
- 배치 명령은 `PROGRESS.md` "작업 재개 방법". `-executeMethod`는 네임스페이스 전체 경로가 필요하다. 결과 파일 이름은 `.gitignore`에 걸리는 패턴(`*.log`, `*results*.xml`).

## 문서 — 하나가 하나만 소유한다

| 문서 | 소유 | 갱신 |
|---|---|---|
| `CLAUDE.md` | 작업 규칙 | 규칙이 바뀔 때 |
| `PROGRESS.md` | 지금 상태 · 다음 할 일 · 확인 필요 · 재개 방법 · 최근 로그 | 재개에 필요한 사실이 바뀔 때 |
| `HANDOFF.md` | 지금 작업 하나의 범위·확정 수치·완료 기준 | 작업이 바뀔 때 통째로 교체 |
| `docs/worksplit.md` | 분업·공유 계약 | 분업을 정할 때 |
| `docs/sprints/NN-*.md` | 끝난(또는 보류된) 작업 스펙 아카이브 | 추가만 |
| `docs/log-archive.md` | 오래된 로그·옛 상태 기록 | 로그가 길어지면 옮김 |

- 같은 내용을 두 문서에 쓰지 않는다 — 다른 문서는 링크로.
- 작업이 끝나면 `HANDOFF.md`를 `docs/sprints/NN-<이름>.md`로 옮기고(맨 위에 "⚠️ 완료된 기록, 현재 스펙 아님" + 나중에 뒤집힌 결정 표) 새 작업으로 교체한다. 코드 주석은 `HANDOFF.md`가 아니라 아카이브 경로를 인용한다.
- `PROGRESS.md` 로그가 길어지면(대략 300줄 넘게) 오래된 항목을 `docs/log-archive.md`로 옮긴다.
- 기획을 바꾼 결정은 `> **기획 변경 —` 콜아웃으로 남겨 grep으로 찾을 수 있게 한다.
