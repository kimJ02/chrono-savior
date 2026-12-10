# 진행 상황

> 새 세션은 `CLAUDE.md`(규칙) 다음에 이 파일을 읽는다. 재개에 필요한 사실이 바뀔 때 갱신한다.
> 2026-12-08 정리: 옛 "지금 상태"·"다음 할 일"·"확인 필요"와 2026-11-23 이전 로그는 [`docs/log-archive.md`](docs/log-archive.md)로 옮겼다.

## 지금 상태 (2026-12-10)

- **게임 한 바퀴가 돈다** — 타이틀 → 로비(7탭) → 챕터·스테이지 선택 → 사냥 → 결과 → 로비. 챕터 보스 → 다음 챕터, 시간 회귀 → 시간의 파편 → 유물 뽑기.
  캐릭터 3종(마법사·메카닉·살수), 각자 두 갈래 1~5층. 챕터 5 × (스테이지 5 + 보스) 구조는 [`docs/chapter-stage-spec.md`](docs/chapter-stage-spec.md).
- **지금 작업: 렉 최적화**(2026-12-09 사용자 지시 — 항목마다 고치고 GPT 검사). 원인 지도 [`docs/performance/lag-causes.md`](docs/performance/lag-causes.md), 위험 지점 47개 [`docs/performance/lag-audit.md`](docs/performance/lag-audit.md)(번호순으로 진행, 처리한 항목은 ✅). 살수 VFX 축 작업([`HANDOFF.md`](HANDOFF.md), 축 1~3 끝·다음 축 4)은 그 뒤.
- **브랜치**: 이 파일은 `Exhibition_mode`(전시 체험 빌드, `main`에 합치지 않음 — `HANDOFF.md` 맨 위). `main`(`e5bd1c3`, 살수 집중·렉 최적화 포함)을 받아 둔 상태.
- **테스트**: 전체 PlayMode 745 중 738 통과(2026-12-10, 마법사 손 차지 색 수정 뒤) — 실패 3건은 아래 "확인 필요"의 알려진 실패(+ 미판정 1건, VFX 팩 누락).
- 조작: ←/→ 이동 · C 점프 · ↓ 발판 아래로 · Z 공격 · X 전문화 스킬 · ESC 일시정지. 에디터 Play는 어느 씬을 열어 두든 `00_Persistent`부터 시작한다.

## 다음 할 일

1. 렉 최적화 — `docs/performance/lag-audit.md` 다음 번호부터(코드로 고칠 것은 끝. 40~43은 사냥터 영상 비교 뒤 사용자 결정 — 41만 반영. 35·38·39·44는 빌드 프로파일 대기).
2. 살수 VFX 축 4 — 칼날폭풍 단계(`HANDOFF.md` 절차대로: 캡처 → GPT 진단 → 인게임 후보 3개 → 사용자 선택 → 정식 구현).
3. 병합된 브랜치 정리(`feature/relics`는 2026-12-10 `main`에 병합됨 — 지울 목록을 사용자에게 확인받고).

## 확인 필요

- **알려진 PlayMode 실패 3건** — ① `BlobLordBossTests.Catalog_Region1UsesBlobLord_OthersKeepCommonBoss`(기대 800, 실제 932) ② `GameBootTests.BossAndShrine_GetTheirStatsAndSizes`(기대 85, 실제 91): 보스 수치가 바뀌었는데 테스트 기대값이 옛 값 — 어느 쪽에 맞출지 수치를 바꾼 사람이 정한다. ③ `VfxTests.InstalledFrames_AreImportedForPixelArt`: mage/dash_breath — VFX 팩을 다시 가져와야 한다.
- **묶음 순서 의존 실패(2026-12-09 확인)** — `-testFilter "Gravity|Mage"`로 돌리면 `EnemyHealthTests.MageProjectile_DamagesInsteadOfInstantKill`·`MageChargeVfxTests.GravityX_WithoutBlackHole_DoesNothing_AndKeepsCooldown`이 실패한다(단독·다른 묶음에선 통과, 오늘 최적화 전 커밋 af75a2a에서도 같음). 앞 테스트가 남긴 장판·폭발 이펙트가 원인으로 보인다 — 미조사.
- `HitFeelTests.Camera_SnapRequest_AppliesOnlyToItsOwnTarget`이 넓은 묶음(Blade|Mage|…|Boss, 422개)으로 돌릴 때 한 번 실패(18 기대, 14.25) — 단독·전체 실행에선 통과. 순서 의존으로 보임, 원인 미조사(2026-12-09).
- `BladeCombatTests.SpinAttack_HealsPlayerByLifestealRatio_OfTotalDamageDealt`가 넓은 묶음(290개)에서 두 번 1 차이로 실패(기대 52·53, 실제 51·52) — 단독·좁은 묶음에선 매번 통과. 흡혈 계산 경로는 바뀌지 않았다. 느린 프레임에 붙어 있는 적의 접촉 공격이 플레이어 체력을 깎는 것으로 추정, 미확인(2026-12-09).
- **불안정한 테스트** — `BladeCombatTests.SpinAttack_HitsEnemyInRadius…`(전체 실행에서만 가끔 실패, 순서 의존 의심), `AttackMoveLockTests.Mage_LocksWhileChargingAndFirePose_ThenReleases`(한 프레임 길이에 의존).
- **화면에 아직 "섬영"**(지금 이름은 "살수") — 유물 설명 "섬영 전용"(`Core/ItemDatabase.OwnerName`), 업적 "섬영 빌드 5층 완성"(`Core/Achievements` blade5), 에디터 툴팁 `CharacterArtSet`.
- **스테이지 선택 칸 고르기·들어가기 방식이 어색하다**(마우스를 올리면 바로 선택, 키보드는 확인 → 원정 떠나기 두 번) — 사용자가 방식을 정하면 고친다.
- **도트 표준 팀 결정 대기** — 팀원 규칙(Transform 배율 1, `docs/pixel-standard.md` 5절) vs 도트 배율 2(`Core.DotScale`). 캐릭터 0.75유닛은 사용자 결정(2026-11-17).
- **메카닉 설치기 VFX** — 팀 회의 결과가 나올 때까지 손대지 않는다.
- 정리 거리: 쓰지 않게 된 `VfxKeys.AssassinHeartbeat` 가져오기 항목, 로컬 `main`이 11-07에 멈춰 있음(`git fetch` 후 `origin/main` 기준으로 볼 것).


## 작업 재개 방법 (인수인계)

```bash
git clone https://github.com/kimJ02/chrono-savior && cd chrono-savior
git checkout main            # 지금 작업 브랜치는 HANDOFF.md 맨 위
```

읽는 순서: `CLAUDE.md`(규칙) → 이 파일 → `HANDOFF.md`(지금 작업).

**배치 검증 명령** (Unity 에디터를 반드시 닫고 실행 — 열려 있으면 프로젝트가 잠겨 크래시한다):

```bash
# 컴파일 + 씬 구성 검사(씬은 고치지 않는다 — 문제가 있으면 종료 코드 1)
"/c/Program Files/Unity/Hub/Editor/6000.0.75f1/Editor/Unity.exe" -batchmode -nographics \
  -projectPath "C:\dev\chrono-savior" -executeMethod ChronoSavior.Editor.SceneSetupValidator.RunBatch \
  -logFile "C:\dev\chrono-savior\build.log"
```

```bash
# PlayMode 테스트 전체
"/c/Program Files/Unity/Hub/Editor/6000.0.75f1/Editor/Unity.exe" -batchmode -nographics \
  -projectPath "C:\dev\chrono-savior" -runTests -testPlatform PlayMode \
  -testResults "C:\dev\chrono-savior\test_results.xml" -logFile "C:\dev\chrono-savior\test.log"
```

`-executeMethod`는 **네임스페이스 전체 경로**가 필요하다(`ChronoSavior.Editor.SceneSetupValidator.RunBatch`).
결과 파일명은 `.gitignore`에 걸리는 패턴(`*.log`, `*results*.xml`)을 쓸 것.

## 로그 (최신이 위 — 2026-11-24 이후, 그 전은 `docs/log-archive.md`)

- **2026-12-10 (224)** — **[사용자 세션] 전시 브랜치에도: 유물 표를 구글 시트로**(사용자 "유물을 실제 DB로 관리" → 구글 시트 → 게임으로 결정, 브랜치 `feature/relic-sheet`). 코드 안 표(`ItemDatabase.All` 48종)를 `Assets/Resources/Relics/RelicTable.csv`로 옮기고 게임은 그 파일을 읽는다(`Core/RelicSheet` — 머리글 이름으로 열 찾기, 한글 주인·갈래·등급, 값은 `4 / 3 / 3`처럼 띄어 써 시트가 날짜로 안 바꾸게). 옮기기 전 임시 테스트로 CSV 48종이 옛 코드 표와 이름·설명·수치까지 같음을 확인.
  - 메뉴 `ChronoSavior/유물 표/구글 시트에서 받기`(주소는 `Assets/Editor/RelicSheetUrl.txt` — **아직 비어 있음, 팀 시트를 만들어 링크를 넣어야 함**)·`CSV 파일에서 가져오기`·`검사`. 잘못된 줄이 있으면 아무것도 안 바꾸고 이유를 보이며, 빠지는 유물은 한 번 더 묻는다.
  - 테스트 `RelicSheetTests` 5개(배포 표 오류 없음·코드가 부르는 유물 id가 표에 다 있음·따옴표 칸/태그/값 읽기·잘못된 줄 거르기·열 빠짐). 전체 PlayMode 750 중 743, 실패 3은 알려진 것. 구글 시트 받기 자체는 미검증(시트 없음).
- **2026-12-10 (223)** — **[사용자 세션] 전시 브랜치에도: 캐릭터 도트 1 → 2, 화면 전체 도트 2로**(사용자 "몬스터랑 캐릭터 도트 크기가 다르다" → "다 2로 맞춰"). 11-18 `92771f1`(팀원 "배경·포탈만 2, 나머지 1")로 캐릭터만 도트 1(높이 0.375)이 남아 있었다 — 몹·타일·배경은 2. `CharacterArtSet.heights` 마법사·메카닉·살수 0.375 → 0.75, 메뉴 캐릭터 애니메이션 연결로 발 기준점 다시(0.667 → 0.333, 11-17 값), `DotScaleTests.CharacterDot` = 2. 판정(`PlayerHeight` 0.5)은 그대로. 사냥터 캡처로 1·2지역 확인. 전체 PlayMode 750 중 743, 실패 3은 알려진 것. 통(Barrel, 큰 몹)은 일부러 도트 4라 그대로 둠.
- **2026-12-10 (222)** — **[사용자 세션] 전시 브랜치만: 살수 집중을 이전 버전으로**(사용자 "살수 집중만 이전 버전으로, 최적화는 건들지 말고"). VFX 축3 '집중 단계'(`6adf2ff` — 칼선 위 몹 정지·파열 7배·베이퍼 콘·돌진 자세, `BladeFocusVfx`·`IStasisable`)를 되돌려 축3 이전의 집중 그림(`BladeVfx` — 궤적 점·하트비트·잔상)으로. 축1·2(기본 베기 초승달·적중 스파크)는 그대로.
  - 최적화 유지: 궤적 접촉 판정 쿼리 한 번(10·11번)은 파열에 그대로 쓰고 정지 몹 건너뛰기만 뺌, `TargetParts`의 정지 부품 칸만 뺌. 24·25·26번(새 집중 그림 전용)은 그 코드가 없어져 같이 빠짐.
  - 전체 PlayMode 750 중 743 통과, 실패 3은 알려진 것. `main`엔 새 집중 버전이 그대로다.
- **2026-12-10 (221)** — **[사용자 세션] `main`(`e5bd1c3`) → `Exhibition_mode` 병합**(사용자 "main에 있는 살수 집중 버전이랑 최적화 한 거 전시 브랜치에 적용"). 들어온 것: 살수 VFX 축 1~3(집중 단계)·렉 최적화(lag-audit 처리분, 41 플레이어 물리 보간)·마법사 손 차지 색·문서 정리.
  - 충돌: 포탈 수정은 양쪽에 같은 내용이 따로 들어가 있어 전시 쪽(체험 분기 포함)을 남김 — `CombatDirector`·`GameFlow`·`CombatHud`. `00_Persistent`는 양쪽이 각자 `Bgm`(BgmPlayer) 오브젝트를 만들어 둬서 전시 쪽 하나만 남김(둘 다 남기면 BGM 이중). `OriginalFidelityTests` 목록은 양쪽 다. `HANDOFF.md`는 전시 안내 + main의 살수 VFX 작업. 전체 PlayMode 758 중 750 통과 — 실패 4는 알려진 3건 + 불안정 `AttackMoveLockTests`(단독 9/9 통과).
- **2026-12-10 (220)** — **[사용자 세션] 마법사 손 차지 색 = 발사되는 탄 색**(사용자 "기본 공격할 때 손에 빨간색이 생기는데 발사되는 공격은 파란색 — 업글하면 빨강이 맞지만 파란 공격일 땐 파랑이 차징돼야"). 손 오브·일렁임이 갈래만 보고 중력=보라, 그 밖=빨강이라 0차(파란 기본탄)도 빨강이었다.
  - 파란 사본 `Character_Mage_Attack_{OrbEffect,KiEffect}Basic_*.png` 17장 — 빨강 원본의 색을 0차 탄(`mage/basic_projectile`) 팔레트로 1:1 바꿈(보라 사본과 같은 방식). 묶음 `Flipbook_Mage_OrbBasic`/`KiBasic`(메뉴 캐릭터 애니메이션 연결 표에 추가 → `20_Combat` Player 칸 연결, 씬 diff 2줄).
  - `MageChargeVfx.ColorFor(branch, tier)`: 중력탄이면 보라, 폭발탄이면 빨강, 그 밖(0차·갈래만 고르고 0층)은 파랑 — 탄 그림 키와 같은 판정(`MageSpecConfig.IsGravityOrb`/`BowExplosive`). `OrbFrames`/`KiFrames`가 층도 받는다. 씬 검증이 파란 칸도 본다.
  - 테스트 `OrbAndKi_GravityBranchUsesVioletFrames`를 7가지(갈래 × 층)로 넓혀 탄 색 판정과 대조. 전체 PlayMode 745 중 738, 실패 3은 알려진 것. 사냥터 캡처로 0차 파랑·폭발 빨강·중력 보라 확인.

- **2026-12-09 (219)** — **[사용자 세션] `origin/main`(29커밋, `1937191`까지) → `feature/relics` 병합**(사용자 "받아서 충돌 풀고 테스트"). 들어온 것: 포탈 규칙(1~5 모두 이번 판 100마리, 1~4는 다음 스테이지로 새로 입장, `GameState.Enter`) · 들판/폐허 타일·배경 4레이어·결과창 막대 · 전투 맵 프리팹 · 몹 타격 판정 분리 · 무기 수치 SO(마법사·메카닉) · 몹 피해 숫자·시체 페이드·추적 방향 전환 지연.
  - 코드 충돌은 `EnemyHealth` 한 곳 — 피해 숫자(main)와 칼선 정지 몹 흰 깜빡임 생략(우리)을 둘 다 살림. `CombatDirector`·`EnemyRewards`·`CombatHud`·`EnemyMove`는 자동 병합.
  - 문서: `CLAUDE.md`는 12-08 정리본을 기준으로 main의 새 내용(무기 수치 에셋 위치·전투 맵 프리팹 규칙)만 넣고, 정렬 순서 추가분은 `docs/render-order.md`로. `docs/original-parity.md`는 12-08 결정대로 지운 채. main이 `HANDOFF.md` 맨 위에 덧붙인 작업 스펙은 `docs/sprints/11-main-side-work.md`로 옮김.
  - 로그 번호가 겹쳐서(양쪽 (192)~) main 쪽 (192)~(213)은 그대로 두고 우리 쪽을 (214)~(218)로 다시 매김.
  - 전체 PlayMode 745 중 738 통과, 실패 3건은 알려진 것. 포탈로 다음 스테이지 넘어가기(100마리 → F → 1-2, 처치 0·90초·체력 가득)·새 타일 화면은 테스트 사본 사냥터 캡처로 확인함(1-5 → 중간 보스 길은 미검증).
- **2026-12-09 (218)** — **[사용자 세션] 렉 최적화 시작 — 조사 문서 + 1·2번**. 렉 원인 조사 4차(1~3차 GPT, 4차 Claude)를 `docs/performance/`에 정리(`lag-causes.md` 원인 지도, `research-rounds.md` 원문, `lag-audit.md` 우리 코드 위험 지점 47개).
  - 1번 "몹끼리 물리 충돌"은 오판 — `EnemyMove.Awake`가 이미 몸마다 `excludeLayers`로 끈다. 측정(겹친 몸 30/90/200, 물리 300스텝)에서 충돌표로 끄는 것과 차이 없음 → 변경 없음(GPT 검토).
  - 2번: `EnemySkinAnimator`가 전역 `CombatEvents.EnemyDamaged`를 몹마다 구독해 한 대 맞을 때마다 몹 전원이 불리던 것 → 맞은 몹의 `EnemyHealth`가 `NotifyHit()`으로 직접 알림(애니메이터가 꺼져 있으면 무시 — 예전 구독 해제와 같게). 전역 이벤트는 다른 구독자 때문에 그대로. `EnemySkinTests` 피격 테스트를 실제 피해 경로로 바꾸고 틱 무시·전역 알림 유지·꺼진 애니메이터 검증 추가, `OriginalFidelityTests` 목록에 `NotifyHit`. 관련 묶음 26/26(GPT 검토 반영).
  - 3번: `EnemyMove`가 매 프레임 하던 플레이어 `GetComponent<Collider2D>`·`<IDamageable>`을 대상이 바뀔 때만(`CacheTarget`). 4번(발판 끝 Transform 쓰기)은 비용이 작고 떨림 방지 동작을 바꿀 위험이 있어 보류(GPT 동의). 적 묶음 91 중 90(실패 1은 알려진 BlobLord 수치).
  - 5번: 웨이브를 프레임당 4마리씩 나눠 세움(`EnemySpawner.SpawnsPerFrame`, 측정 28마리 한 번에 ≈3.8ms). 풀링·첫 생성 예열(새 런 7종 첫 생성 15.9ms, 에디터)은 빌드 프로파일 뒤로 보류. GPT 검토 2회 반영. 관련 127 중 125(실패 2는 알려진 보스 수치).
  - 7·8번: 화상 점·흰 깜빡임을 `EnemyHealth.Start`에서 꺼진 채 미리 만들고 켜고 끄기만(화상 점은 `VfxDots.Restart`로 재사용). 88마리 한 프레임 화상 13.4→1.4ms, 첫 피격 5.4→0.65ms(에디터). 6번(엘리트 부품 실행 중 생성)은 마리당 0.025ms라 보류. 관련 76 중 75, 실패 0(1은 라이선스 이펙트 없는 사본 Inconclusive).
  - 9번: 처치마다 하던 보스·성소·엘리트 `GetComponent` 판별을 `EnemyHealth.IsElite`·`IsShrine`(부품이 붙을 때 `MarkElite`/`MarkShrine`)으로. 실제 판에서 70마리 처치 ≈7ms 중 대부분은 처치 발동 유물(13·27·29번에서). 관련 95 중 94.
  - 10·11번: 살수 궤적 판정(정지·틱·파열)을 점 240개마다 `OverlapCircleAll` → AABB 쿼리 한 번 + 몹별 거리 계산(`CollectTrailTouches`). 88마리 정지 판정 매 프레임 3.4→0.31ms. 예전 판정과 대조 테스트 추가. 12번(궤적 앞 지우기)은 ⚪ 그대로. 살수 관련 148 전부 통과.
  - 13번: `OverlapCircleAll` → 공용 빌림 목록 `Combat/PhysicsQuery`(RelicFx 방식 공용화, 재진입 안전) 11곳. 14번(레이어 마스크)은 테스트 몹이 태그만 달고 레이어가 달라 보류. 관련 236 중 235, 실패 0.
  - 15번: 블랙홀 매 프레임 몹마다 인터페이스 GetComponent 5번 → 새 `Combat/TargetParts` 부품 캐시(부품 수 변화·파괴 감지), 틱 대상 목록 재사용. 88마리 0.69→0.18ms.
  - 16·17번: `GunnerTargets.Query` 빌린 목록·`TargetParts`(설치기 호출부는 재설계 대기라 그대로), 유도탄은 표적 없으면 0.05초마다 재검색. 거너·유물 71 전부 통과.
  - 18번: 레이저 그림이 판정 틱 결과를 같이 쓰고, 닿는 동안엔 0.05초마다만 재확인(안 닿을 땐 매 프레임 — 들어온 프레임에 빔). 19번 설치기 장판은 팀 재설계 대기로 보류. 거너·레이저·유물 85 통과.
  - 21~23번: 공격 루프 51곳의 인터페이스 `GetComponent`를 `TargetParts`로(대시·불길 장판의 범위 검사는 13번에서 이미). 전체 PlayMode 711 중 704 통과 — 실패는 알려진 2건 + 이 사본에 VFX 팩(`mage/dash_breath`)이 없어서 생긴 `VfxTests.InstalledFrames…`.
  - 24번: 살수 집중 그림 풀 정리를 프레임당 1번으로 — 조각 600개 5.61→0.11ms(합성 측정).
  - 25·26번: 살수 집중 칼선 찢어짐의 1px 줄을 정렬 순서별 메시 한 장에 — 오브젝트 624~1452개 → 메시 4장 이하, 옛 방식과 화소 차이 0(그래픽 배치 비교). 살수 등 85 통과.
  - 27번: 처치 흰 폭발 조각 스프라이트를 몹 그림마다 한 번만 만들어 재사용(예전엔 폭발마다 6~8개 누수).
  - 28번은 13번에서 이미 처리. 29번: 일회용 이펙트 풀 `VfxPlayer.Fire` — 그 자리에서만 만지는 32곳(참조를 들고 있는 곳·설치기는 `Spawn` 그대로). 25번 때문에 깨졌던 `MechanicAssassinVfxTests` 칼선 2건은 메시도 세게 고침.
  - 30번 투사체 풀링은 측정 후 보류(만들기 0.07~0.125ms × 초당 20발 안팎 = 프레임당 약 0.04ms). 32번: 키트 버프 글자를 보이는 정수 값이 바뀔 때만 다시 만든다.
  - 33번: 쿨다운 글자는 미리 만든 문자열, 스택 글자는 값이 바뀔 때만 — 예전 표기와 경계값까지 대조해 차이 0.
  - 34·37번은 확인 결과 이미 괜찮음, 35번은 빌드 프로파일 대기. 36번: 전투 씬이 켜질 때 그 캐릭터 이펙트 그림을 미리 읽는다(`VfxFrames.Preload`, 첫 사용 키당 최대 26~56ms였다).
  - 40~43번: 테스트 사본에서 사냥터 비교 영상을 찍어 사용자 결정. 41번만 반영 — 플레이어 물리 보간 켬(`CharacterMover2D.Awake`, 60Hz에서 6프레임마다 뒤로 튀던 떨림 3.6px→1.5px). 40(히트스톱)·42(최대 시간 간격)·43(HDR, 화소 차이 0)은 그대로.

- **2026-12-08 (217)** — **[사용자 세션] 인수인계 문서 정리 — 원본 HTML 제거·규칙 간소화**(사용자 "원본 필요없어 이제", 나머지는 Claude·GPT 합의안대로). `reference/project_test.html`·`docs/original-parity.md` 삭제(읽는 코드 없음 확인, 코드 주석의 줄 인용은 옛 출처로 둠). `CLAUDE.md` 292→101줄: 원본 기준 규칙 삭제, 커밋은 작업 단위·PROGRESS는 재개 사실이 바뀔 때만, 브랜치는 동시 작업·씬/공용 프리팹·큰 구조 변경일 때만(병합되면 삭제), 분업 양식 간소화, 끝난 일의 지시·사고 경위 삭제, 정렬 순서 표는 `docs/render-order.md`로. `HANDOFF.md`는 보스 강화 + (이전) 절을 `docs/sprints/10-boss-level.md`로 옮기고 지금 작업(살수 VFX 축)으로 새로 씀. `PROGRESS.md` 3145→약 230줄: 지금 상태·다음 할 일·확인 필요를 현재 사실로 다시 쓰고, 옛 상태 절과 11-23 이전 로그는 `docs/log-archive.md`로. `AGENTS.md`·`docs/worksplit.md`도 맞춤. 코드 변경 없음.
- **2026-12-08 (216)** — **[사용자 세션] 살수 VFX 축3 '집중 단계' — 정지·파열·베이퍼 콘·돌진 자세(16~21차 후보 비교, 사용자 "이걸로 가자")**. 후보는 테스트 사본에서 인게임으로 찍어 고르고(보드 `살수_축3_집중단계_16차…21차.html`), GPT와 도트 규격을 정했다.
  - 판정(`BladeCombat`, 사용자 수정 허용): 칼선(궤적) 위 몹은 **정지**(`Core/IStasisable` — `EnemyMove`가 구현: 이동·넉백·물리 멈춤, `EnemySkinAnimator`는 그림 고정, 보스·`ICrowdControlImmune`·스폰 보호 몹은 제외). 4층+ **파열 때 정지 몹은 회전베기 7회분(공격력×0.42×속도 배율×7)을 한 번** 맞고 풀린다, 죽으면 `StasisShattered`. **집중 돌진 중엔 Z(평타)가 막힌다.** 정지 몹은 피격 흰 번쩍임을 안 한다(`EnemyHealth`).
  - 그림(새 `Characters/BladeFocusVfx` — `BladeVfx`가 가지고 매 프레임 부름, 즉시 그리기 풀): 칼선(흰 선+어두운 테두리, 층마다 굵기) · 파열(칼선이 부풀고 → 순백 섬광 → 쐐기 조각이 튀며 사라짐, 칼끝 네모 없음) · 정지 몹 처치 흰 폭발(흰 실루엣→십자 섬광→맥동+8마디 고리→조각) · **베이퍼 콘**(같은 방향 전속 0.35초 뒤 0.2초에 걸쳐, 몸 앞 16도트, 달린 시간에 따라 약·중·강, 돌아서거나 감속하면 바로 꺼짐) · **돌진 자세 B**(달리기 대신 공격 그림, 적을 지나칠 때 그림 4→5→6 + 붉은 칼자국 시트 + 히트스톱 1프레임·흔들림 1px, 지나친 몹 흰 번쩍임은 집중 한 번에 몹마다 한 번). 자세는 `CharacterFlipbook.FrameOverride`로 넣는다(LateUpdate 순서 문제 없음).
  - 뺀 것(사용자): 하트비트·펄스 고리, 옛 집중 파란 잔상·속도선·궤적 점·흰 잔상 파열. `BladeVfx`는 칼날폭풍 잔상만 남았다.
  - 시트 두 장은 우리가 만든 그림이라 git 안: `Assets/Resources/Art/Effects/Blade/blade_vapor_cone.png`(72×36 × 6 × 3단계)·`blade_slash_mark.png`(32×18 × 13). `PixelArtImporter`가 `Art/Effects/`도 도트 설정으로 가져온다. **칸 자르기는 `sprite.rect`로** — `textureRect`는 투명 여백을 잘라 베이퍼가 18칸이 아니라 10칸이 돼 콘이 안 나왔다(인게임 캡처에서 발견, `BladeFocusTests.Sheets_SliceIntoAllFrames…`가 막는다).
  - > **의도적 편차 —** 원본(`project_test.html`) 섬영 집중엔 없는 것: 칼선 위 몹 정지(보스 제외), 4층+ 파열 때 정지 몹 회전베기 7회분 피해 후 해제, 집중 돌진 중 Z 막힘(2026-12-08 사용자 결정, VFX 축3에서 GPT와 합의한 손맛 개선).
  - 테스트: 새 `BladeFocusTests` 5개(정지·보스 면역·7배 피해·해제 / 처치 폭발 / 베이퍼 켜짐·꺼짐 / 돌진 자세·칼자국·번쩍임 한 번 / 시트 칸 수), `MechanicAssassinVfxTests`의 하트비트·잔상·궤적 점 테스트를 새 동작으로 교체, `CreationOwnershipTests`에 `BladeFocusVfx`. 전체 PlayMode 703 중 700 통과 — 실패 3건은 (192)와 같은 기존 실패. 시트 자르기 수정 뒤 관련 묶음(BladeFocus·MechanicAssassinVfx·CreationOwnership·OriginalFidelity) 32/32. 인게임 캡처(테스트 사본 `TmpBladeVfxCapture.WF`, 후보 없이 정식 코드만)로 확인.
  - 다음 축: 4 칼날폭풍 단계 → 5 두 갈래 문법 → 6 대비·밀도. 정리할 것: 쓰지 않게 된 `VfxKeys.AssassinHeartbeat` 가져오기 항목.
- **2026-12-08 (215)** — **[사용자 세션] 살수 VFX 축2 '적중·연속 베기 피드백' — 적중 스파크(A안, 사용자 선택)**. 후보 3개(GPT 제안: A 미니 스파크·B 몹 위 베기 자국·C 무리 머리 위 펄스 선)를 사본에 넣어 촬영 — 1차(8~14px·0.1초 안팎)는 사용자 "셋 다 잘 안 보인다"로 약 2배로 키워 다시 찍음 → GPT·Claude A 추천(18px는 연타 때 뭉쳐 사이 값). `BladeSlashVfx`: `CombatEvents.EnemyDamaged`로 맞은 몹(맞은 순간 몸통 가운데)을 모아 두고 `LateUpdate`에서 이번 프레임에 벴으면(쿨다운이 다시 참) 몹마다 `assassin/burst_spark` 15px·0.13초(60%부터 흐려짐)를 붙인다 — 같은 몹엔 하나만(다시 맞으면 새로 시작), 넉백으로 밀려도 따라감, 베지 않은 프레임의 피해·집중·칼날폭풍 중엔 안 나옴. 새 컴포넌트 없이 기존 베기 효과에 넣어 씬은 안 건드림. 테스트 `BladeSlashVfxTests.SwingHit_PutsOneSparkPerEnemy_OnlyOnSwingFrames`. 전체 PlayMode 772 통과 · 실패 3건은 (192)와 같은 기존 실패. 보드 `살수_축2_적중피드백.html`. 다음 축: 집중 단계 성장.
- **2026-12-08 (214)** — **[사용자 세션] 살수 VFX 축1 '속도와 이동 궤적' — 연속 초승달(B안, 사용자 선택)**. 빌드별 VFX 절차(기준 7상태 캡처 → GPT 진단·축 순서 → 인게임 후보 3개 A 잔영 행렬·B 연속 초승달·C 지면 스침선 → GPT 비평 B 추천 → 사용자 B). `BladeSlashVfx`: 갈래 없는 기본 상태에서 휘두를 때마다 그 자리에 베기 가운데 프레임을 작게(0.75→0.64배, 연청 0.55→0) 0.25초 남기고(따라오지 않음), 지금 베기는 1.25배(`CurrentScaleMul` — 도트 배율 2×1.25라 정수 배율이 아님, 도트 정리 때 다시 볼 것). 집중·칼날폭풍 중엔 그쪽 효과가 있어 꺼짐. 테스트 `BladeSlashVfxTests.Swing_LeavesStampBehind_ThatStaysPut_ThenFades`. 다음 축: 적중·연속 베기 피드백 → 집중 단계 → 폭풍 단계 → 두 갈래 문법 → 검은 바탕 정리(보드 `살수_VFX_진단.html`). 전체 PlayMode: 실패 3건은 이 변경 전에도 실패(보스 수치 `BlobLordBossTests.Catalog…`·`GameBootTests.BossAndShrine…`, `VfxTests.InstalledFrames…` mage/dash_breath 팩 재가져오기 필요), `BladeCombatTests.SpinAttack…`는 전체 실행에서만 한 번 실패·단독 재실행 통과(순서 의존 의심).
- **2026-12-09 (213)** — **[사용자 세션] 전시 브랜치에서 고친 일반 버그 두 개를 `main`에 옮김**(사용자 "메인으로 돌아갈 테니 버그 고친 거 적용"). 전시 체험 자체(`Exhibition_mode`, 로그 (207)~(212))는 `main`에 안 합친다 — 이 항목은 그중 일반 게임 부분만 골라 옮긴 것.
  - **포탈이 N-5에서만 생기던 것**(사용자 "1-1에도 100마리 잡으면 포탈 → 1-2 → 1-3"): `RunState.StagePortalOpen`(일반 모드 + **이번 판** 처치 ≥ 100, 입장마다 0부터) 새로, `EnemyRewards`가 100에 닿는 순간 `RunEvents.RaiseStagePortalOpened`. `BossPortal`은 1~5 모두에서 보이고 이 값으로 열린다. `CombatDirector`: 5면 중간 보스(예전 그대로), 1~4면 `RunEvents.RequestNextStage` → `GameFlow.GoNextStage` → `StartStage(챕터, 스테이지+1, spendDay:false)`(**새로 입장** — 맵·90초·체력 새로, 날짜 안 씀). 알림·HUD 포탈 안내("F — 1-2(으)로 가기"), HUD 토벌 수는 이번 판 처치. 사용자 결정: 이번 판 100마리, 다음 스테이지는 새로 입장.
  - **포탈로 넘어간 다음 판에 보스·웨이브가 안 나오던 것**: 새 판 시작이 `GameState.Set(Run)`이라 사냥 중(이미 Run)엔 알림이 안 가 새 전투 씬의 `EnemySpawner`·BGM이 새 판을 몰랐다 → `GameState.Enter(scene)`(같은 화면이어도 알림) 새로, `GameFlow.StartRunAt`가 사용.
  - 테스트 `World/BossPortalTests` 다시 씀(새 판엔 다시 잠김, 1~5에서 보이고 보스 스테이지엔 없음, 1스테이지 포탈 → 1-2·처치 0·날짜 그대로, `GameState.Enter`, 사냥 → 사냥 새 판 알림).
  - **BGM이 안 들리던 것**: `BgmPlayer`가 `00_Persistent`에 안 붙어 있었다 — 씬은 에디터에서 `Audio` › `Bgm` 오브젝트에 `BgmPlayer`를 붙이고 저장(사용자가 에디터에서).
  - 전시 브랜치에서 에디터로 확인(사용자 "괜찮은 것 같아"). **`main`에서는 미검증** — 전체 PlayMode를 돌려 볼 것.

- **2026-12-09 (212)** — **[사용자 세션] 포탈로 넘어간 다음 판에 보스(·웨이브)가 안 나오던 버그**(사용자 "1-5 다음 1-보스로 갔는데 보스가 안 나옴"). 원인: 새 판 시작(`GameFlow.StartRunAt`)이 `GameState.Set(Run)`을 쓰는데, 사냥 중 포탈로 넘어가면 이미 Run이라 `Set`이 조용히 끝나 **새 전투 씬의 `EnemySpawner.HandleSceneChanged`가 안 불렸다**(보스 세우기·웨이브/성소 타이머 초기화) — BGM도 새 판을 몰랐다. 로비·결과 화면에서 들어갈 땐 화면이 바뀌어 문제없었다.
  고침: `Core/GameState.Enter(scene)` 새로(같은 화면이어도 `Changed`를 알림, `Set`은 그대로), `StartRunAt`가 `Enter(Run)`. (208)의 1~4스테이지 다음 스테이지 포탈도 같은 길이라 같이 고쳐짐 — **`main`에 포탈을 옮길 때 이것도 같이**. 테스트 `BossPortalTests.GameStateEnter_NotifiesEvenWhenAlreadyInThatScene`·`RunToRun_NewStageStillAnnouncesRun`. **미검증**.

- **2026-12-09 (211)** — **[사용자 세션] 전시 체험: 로비를 먼저 보여 주고, 던전에 들어가면 1-5부터**(사용자 "전시 목적이라 로비도 보여줘야 해서 로비를 찍고 거기서 던전 아무거나 입장하면 그때 1-5~ 시작"). (210)은 체험 시작 → 바로 1-5였다.
  `ExhibitionRun.Begin`은 slot_8에 쓰고 `GameFlow.EnterSlot(8)`로 로비에(`WaitingInLobby`). `StageSelectScreen.TryEnter` 맨 앞에서 `ExhibitionRun.ShouldStartFromLobby`(체험 중 + 로비 대기 + 지금 슬롯이 8)면 고른 칸 대신 `StartFromLobby` → 1-5. 이후 순서·결과 버튼·재도전·포탈은 (210) 그대로. 체험 창 안내 글자 "로비 → 던전 입장 → 1-5 → …". 테스트 `LobbyHook_OnlyWhileWaitingInExhibitionLobby`. **미검증**.

- **2026-12-09 (210)** — **[사용자 세션] 전시 체험을 고정 순서로: 1-5 → 1-보스 → 2-5 → 2-보스, 브랜치 `Exhibition_mode`**(사용자 "1-5하고 1스테이지 보스 하고 2-5하고 2스테이지 보스하고 끝, 5분 정도" → 중간 보스 빼고 지역 보스로 · 자동으로 이어감 · 보스는 한 번만 재도전). (208)·(209)의 "로비에서 고르기"를 바꿈.
  - `ExhibitionRun` 다시 순서형: `Steps` = 1-5 → 1-보스 → 2-5 → 2-보스, `Begin`(slot_8에 쓰고 `SelectSlot` → `StartStage(1,5)` 날짜 안 씀), 새 `PortalToBoss`(사냥 단계 포탈 → 다음 단계 = 챕터 보스), `ResultButtons`·`Do`·`End`는 (207)과 같은 규칙.
  - 5스테이지 포탈: `CombatDirector`가 체험 중엔 중간 보스로 안 가고 `RunEvents.RequestNextStage` → `GameFlow.GoNextStage`가 체험 중이면 `ExhibitionRun.PortalToBoss`. 알림 "보스 포탈이 열렸다! (F)", HUD "F — 1-보스(으)로 가기".
  - `RunResultScreen`·`PauseMenu`의 체험 분기를 (207) 그대로 되살림. 체험 창 안내 글자 "1-5 → 1-보스 → 2-5 → 2-보스". `ExhibitionRunTests`에 순서·버튼 규칙·`PortalToBoss` 추가, `OriginalFidelityTests.DefinedApis`에 `ResultButtons`·`PortalToBoss`.
  - 예상 시간: 사냥 90초 ×2 + 보스 최대 180초 ×2(재도전 포함 더) — 보통 5~7분. **미검증** — Unity를 못 돌렸다.

- **2026-12-09 (209)** — **[사용자 세션] 전시 체험: 어느 지역이든 1스테이지부터, 브랜치 `Exhibition_mode`**(사용자 "어딜 들어가던 처음에 한 것처럼 1스테이지부터 시작"). (208)은 1·2챕터의 모든 스테이지·보스를 열었는데, 이제 `exhibitionUnlock`은 **챕터만** 연다(`IsRegionOpen`) — `IsStageOpen`은 평소 규칙(1스테이지만, 다음은 포탈·클리어로, 보스는 1~5 클리어 뒤). 날짜 안 쓰는 것은 그대로. 체험 창 안내 글자·`ExhibitionRunTests`(1스테이지만 열림, 보스 닫힘) 맞춤. 사용자 확인: BGM은 `BgmPlayer`를 붙여 잘 나온다. **미검증** — Unity를 못 돌렸다.

- **2026-12-09 (208)** — **[사용자 세션] 포탈 수정 + 전시 체험 흐름을 로비로, 브랜치 `Exhibition_mode`**(사용자 "1-1에도 100마리 잡으면 포탈 → 1-2 → 1-3", "체험 시작하면 일단 로비로", "초반 중반 후반", "1스테이지 브금이 안 들림").
  - **포탈(일반 버그 — `main`에도 옮길 것)**: `RunState.StagePortalOpen`(일반 모드 + 이번 판 처치 ≥ `ChapterConfig.StageKillTarget`) 새로. `EnemyRewards`가 처치 100에 닿는 순간 `RunEvents.RaiseStagePortalOpened`.
    `BossPortal`은 1~5 스테이지 모두에서 보이고 `StagePortalOpen`으로 열린다. `CombatDirector`가 포탈 요청 시 5면 중간 보스(예전 그대로), 1~4면 `RunEvents.RequestNextStage` → `GameFlow.GoNextStage`(`StartStage(챕터, 스테이지+1, spendDay:false)` — 새로 입장, 사용자 결정). 알림 글자·HUD 포탈 안내("F — 1-2(으)로 가기")도. 사용자 결정: 이번 판 100마리(입장마다 0부터), 다음 스테이지는 새로 입장.
    테스트 `World/BossPortalTests` 다시 씀(새 판엔 다시 잠김, 1~5에서 보이고 보스 스테이지엔 없음, 1스테이지 포탈 → 2스테이지·처치 0·날짜 그대로).
  - **전시 체험(207을 바꿈)**: 순서형(1-1→1-보스→2-1→2-보스)·결과 화면/일시정지 체험 버튼을 **없애고**(`RunResultScreen`·`PauseMenu`는 `main`과 같게 되돌림, `ExhibitionRun`의 `Steps`·`ResultButtons`·`Do`·`End` 삭제), `Begin`은 slot_8에 쓰고 `GameFlow.EnterSlot(8)`로 로비에.
    `PlayerProfile.exhibitionUnlock` 새로 — 켜지면 `IsRegionOpen`(들어갈 수 있는 챕터)·`IsStageOpen`이 늘 참, `CanEnterStage` 참, `SpendDay`는 아무것도 안 한다. 깬 기록은 안 넣는다(사용자 "잠금만 해제"). `SavePresets.BuildExhibition`이 모든 육성 상태에 켜고, 후반은 `BuildClassTest`에서 챕터 정복만 뺀 `BuildFinalGear`(직업 테스트 결과는 그대로).
    육성 이름 "초반·중반·후반". 테스트 `ExhibitionRunTests` 다시 씀(이름, 육성별 프로필, 잠금 해제·깬 기록 없음, 날짜 안 씀, 평소 프로필 잠금 그대로). `OriginalFidelityTests.DefinedApis`에서 `ResultButtons` 뺌.
  - **BGM이 안 들리던 원인**: `BgmPlayer`가 `00_Persistent` 씬에 **붙어 있지 않다**(코드만 있고 씬에 없음 — `main`도 같음). 에디터에서 `00_Persistent › Audio` 아래 `Bgm` 오브젝트에 `BgmPlayer`를 붙이고 저장해야 한다(씬 파일은 손으로 안 고침).
    같이 볼 것: 사용자 PC의 `00_Persistent`는 카메라 Viewport Rect가 잘린 값으로 저장돼 있다(`PixelPerfectCamera` — CLAUDE.md 테스트 절 주의) → 저장 전에 (0,0,1,1)로 되돌리고 메뉴 `ChronoSavior/씬 구성 검증`.
  - **미검증** — Unity를 못 돌렸다. 확인할 것: 컴파일, `BossPortalTests`·`ExhibitionRunTests`·전체 PlayMode, 직접 1-1에서 100마리 → 포탈 → 1-2, 체험 시작 → 로비 → 2-보스 바로 입장.

- **2026-12-09 (207)** — **[사용자 세션] 전시회 체험 빌드, 브랜치 `Exhibition_mode`(`main`에 합치지 말 것)**(사용자 "내일 전시회, 체험용 5~10분 빌드" → "캐릭터 선택 → 빌드 선택 → 육성 상태 선택 → 1스테 → 1보스 → 2스테 → 2보스", 유물 켜고).
  - 새 `Systems/ExhibitionRun`(정적): 순서 `Steps` = 1-1 → 1-보스 → 2-1 → 2-보스, `Begin`(프로필을 slot_8.json에 쓰고 불러와 1-1로 — `GameFlow.StartStage`를 바로 불러 스테이지 잠금·멸망 날짜를 건너뜀), `ResultButtons`(결과 화면 두 버튼: 오른쪽 = 다음 단계 / 마지막이면 "체험 끝", 왼쪽 = 보스에서 졌고 아직 안 썼으면 "다시 도전", 아니면 "처음으로"), `Do`, `End`(타이틀). 스위치 `Enabled = true`(테스트는 끔).
  - 새 `UI/Screens/ExhibitionScreen`(모달, 타이틀 위): 캐릭터 3 · 빌드 2 · 육성 상태 3 + 뒤로/체험 시작, 고른 것은 노란 글자, 아래에 요약·순서·조작키. **코드로 짓는다(프리팹 없음)** — 세이브 슬롯 창의 직업 테스트 줄과 같은 방식, 같은 창 그림·자리. 전시 뒤에도 쓰면 프리팹으로 옮길 것. `PxScreens.All`에 추가.
  - `SavePresets.BuildExhibition(캐릭터, 갈래, 육성)` — 초반 Lv.6(2층) / 성장 Lv.16(5층) / 풀세팅 = `BuildClassTest`.
  - `TitleMenu` 첫 메뉴 글자 "체험 시작" → 체험 설정 창(불러오기 = 세이브 슬롯은 운영용으로 그대로). `RunResultScreen` 버튼이 체험 중엔 `ExhibitionRun` 규칙. `PauseMenu` 나가기는 체험 중이면 체험 끝 → 타이틀. `Relics.Enabled = true`(이 브랜치만).
  - 테스트 `Systems/ExhibitionRunTests`(순서·버튼 규칙·육성별 프로필). `TestSaveSandbox`가 체험 모드를 끄고 돈다. `OriginalFidelityTests.DefinedApis`에 `BuildExhibition`·`ResultButtons`.
  - **에디터에서 할 일**: 메뉴 **"Chrono Savior/판에 빠진 화면 붙이기"**로 `00_Persistent`의 판에 `ExhibitionScreen`을 붙이고 저장(안 붙이면 "체험 시작"이 경고만 띄운다, 씬 구성 검증도 이걸 잡는다).
  - **미검증** — Unity를 못 돌렸다. 각 캐릭터·육성 상태로 한 바퀴씩 돌려 볼 것(특히 초반 Lv.6으로 2지역 보스가 너무 어렵지 않은지).

- **2026-12-08 (206)** — **[사용자 세션] `feature/meadow-tileset`(204) + `feature/ui-refactor-result-bar`(205) → `main` 병합**(사용자 "테스트 후 합쳐"). 충돌은 `PROGRESS.md` 로그뿐(양쪽 다 남김). 병합된 `main`에서 전체 PlayMode(에디터): 702개 중 696 통과·실패 3(원래 실패 그대로 — `BlobLordBossTests.Catalog_Region1UsesBlobLord_OthersKeepCommonBoss`·`GameBootTests.BossAndShrine_GetTheirStatsAndSizes`·`RelicEffectTests.Circle_Gunner_HitsSpreadOutwardWithZaps`)·건너뜀 3(+ VFX 팩 미설치로 생략).
- **2026-12-08 (205)** — **[사용자 세션] 결과창 토벌 막대 채움이 틀 밖으로 삐져나오던 것, 브랜치 `feature/ui-refactor-result-bar`**(사용자 캡처 "결과창 왜 저렇게 나오냐").
  원인: `UI/Result/bar_fill.png`가 182×16px로 틀·바탕(180×16)보다 2px 넓고 1px 왼쪽에 놓여 양 끝 1px씩 파란 픽셀이 틀 밖으로 보였다(Figma 마스크가 빠진 채 뽑힌 듯). 사용자가 준 180×16 채움 그림으로 교체하고 `BarFill0`을 틀과 같은 자리·폭(341,−242 / 180×16)으로 — 프리팹은 `LoadPrefabContents`로, 처음 모양 코드(`RunResultScreenView.CreateFromCode`)도 같이. 검증: `UiFigmaUpdateTests` 등 55개 통과, 프리팹을 띄워 캡처해 양 끝이 틀 안에 있는 것 확인. 전체 PlayMode는 안 돌림(병합 전에 돌릴 것).
- **2026-12-08 (204)** — **[사용자 세션] 1지역 땅·발판 타일을 들판 타일셋으로 교체, 브랜치 `feature/meadow-tileset`**(사용자 "타일셋이 어울리지 않음 — 들판에 어울리게 스킬로 하나 찍어줘").
  SpriteCook `generate_tileset`(횡스크롤 `autotile-16-set`, 32px, 에셋 id `e095abab-fed8-4c6a-bf01-3f97446b5d9e`)으로 4×4 시트를 만들고 가운데 칸만 잘라 **`Assets/Resources/Art/Figma/Stage1/` 세 PNG를 덮어씀**(`.meta`·GUID 그대로라 `StageArt_Forest.asset`은 안 고침): 땅 윗면 32×32, 흙 32×32, 발판 **32×16**(예전 16×16 — 반 칸만 자르면 이음새가 생겨 너비 32로, `StageVisualsTests.FigmaArt_IsImportedPixelExact` 기대 크기 0.125→0.25×0.125). 메뉴 `타일 다시 굽기`를 배치로 실행해 `Map_Forest.prefab` 다시 구움(발판 타일 수가 절반이라 diff가 큼).
  검증(배치): 전체 PlayMode 723개 중 695 통과·실패 3(원래 실패 그대로 — (203)과 같은 3개)·건너뜀 3. 씬 구성 검사 문제 1건은 원래 있던 `BgmPlayer` 없음. **에디터에서 눈으로 본 건 아직** — 타일을 나란히 놓은 합성 그림으로만 이음새 확인.
  **같은 날 후속(사용자 피드백 3건)** — 위 32px 판은 대체됨:
  1. "위(배경)랑 아래(타일) 도트 크기가 다르다" → **타일을 도트 2로**: SpriteCook 16px 타일셋(에셋 id `0d345ea8-6f84-4ae0-a56e-9ef7f69bf9bf`, 따뜻한 흙·돌·풀)으로 다시 만들고 `FigmaArtImporter`가 `ground_*`·`platform_*` 이름을 **PPU 64**로(버전 9). 11-18 "타일은 도트 1(PPU 128)" 결정을 뒤집음 — `docs/pixel-standard.md`는 원래 64라 문서와 다시 맞음. 테스트(`DotScaleTests`·`StageVisualsTests`) 기대값 64.
  2. "떠 있는 발판은 참고 그림처럼(밑이 둥근 떠 있는 섬)" → `StageArtSet`에 발판 끝·아랫줄 칸(`platformLeft/Right`, `platformUnderLeft/Under/UnderRight`)을 더하고 `StageVisuals.BuildPlatform`이 `Tiles/Top`(풀, 양 끝 마감)+`Tiles/Under`(흙덩이) 두 줄을 깐다(0.5유닛 — 판정 0.15보다 길게 아래로). 아랫줄 양 끝 조각은 시트 조각을 둥근 사선으로 깎아 만든 것(스크립트로 가공, 원본 시트엔 없음). 폭이 픽셀 배수가 아닐 때(2.8유닛=179.2px) 오른쪽 끝에 0.2px 틈이 보여 가운데가 끝나는 픽셀에 붙임. 칸을 비우면 예전처럼 한 줄.
  3. "풀 때문에 캐릭터가 떠 있다" → 타일 맨 위 2줄이 듬성한 풀잎이라 `StageArtSet.surfaceInsetPx`(숲 3px)만큼 땅·발판 그림을 판정 위로 올림(`SurfaceLift`) — 판정은 그대로, 테스트의 "그림 윗면 = 밟는 높이"에 이 값을 더함.
  4. "떠 있는 발판이 너무 뚱뚱 — 절반으로" → 발판을 **한 줄(0.25유닛)**로: 각 칸 = 윗줄 조각의 위 8줄(풀) + 흙덩이의 아래 8줄(밑면), 양 끝은 둥글게 깎음. 아랫줄 칸(`platformUnder*`)·그림·코드는 지움(발판은 다시 `Tiles` 한 줄, 끝 마감 `L`·`R`이 그 안에). 전체 PlayMode(에디터) 695/701 통과, 실패 3은 원래 것.
  5. 사용자가 보낸 어두운 이끼·자줏빛 흙 느낌 → **색만 바꿔 적용**(모양 그대로, 풀은 올리브 5단·흙은 자줏빛 5단 팔레트로 밝기별 대응 — 스크립트로 가공). 참고 그림의 둥근 돌덩이 무늬까지는 SpriteCook 재생성 필요(크레딧 4, 부족). 그림만 바뀌어 테스트는 안 다시 돌림 — 에디터 Play 캡처로 확인.
  6. 사용자 배경 그림 4장(하늘·먼 산·가까운 산·들판, 각 640×360) → **들판 사냥·홈(로비) 배경으로**: 사냥은 네 장을 합친 한 장으로 `Stage1/bg_forest.png` 교체(크기 같음, 풀밭 높이 `backgroundGrassYPx` 340→300). 로비는 `Lobby/bg_sky`·`bg_mountains_far`·`bg_mountains_near`를 새 그림 2배(1280×720)로 바꾸고 들판 레이어 `bg_field`를 더함(`LobbyWorld.FieldOrder` −96, 가운데에 두면 땅 타일에 가려져 `FieldLift` 0.375유닛 올림). 에디터 Play로 사냥·로비 캡처 확인. 전체 PlayMode 695/701, 실패 3은 원래 것.
  7. "배경이랑 어울리게 바닥 타일" → 5번의 어두운 색을 버리고, 어둡게 하기 전 밝은 판(`5ef2f36`)을 **배경 들판 그림에서 뽑은 초록 5단 + 그에 맞춘 따뜻한 흙 5단**으로 다시 칠함(모양 그대로, 스크립트 가공). 사냥·로비 캡처 확인. 그림만 바뀌어 테스트는 재실행 안 함.
  8. "파괴된 도시 배경(예전 `bg_forest`)에 어울리는 타일셋" → 같은 밝은 원본을 그 배경의 청록 실루엣 톤(이끼 풀 5단 + 잿빛 돌무더기 흙 5단)으로 칠해 **`Assets/Resources/Art/Figma/Ruins/`에 저장만** 함(`ground_top`·`ground_dirt`·`platform_left/tile/right`, PPU 64 자동). **아직 어느 스테이지에도 연결 안 함** — 그 배경을 쓰는 스테이지·`StageArtSet`이 없다(지역별 그림 묶음은 지역이 늘 때 만든다는 규칙). 배경 위 합성 미리보기로만 확인.
  9. "2지역에 넣어줘" → `StageArt_Ruins.asset`(폐허 타일 + 원래 `bg_forest` 원본을 `Ruins/bg_ruins.png`로, 풀밭 높이 340·포탈은 숲과 같음)을 만들고, `StageVisuals`에 지역별 묶음 `regionArt`(맵 프리팹: 1=숲, 2=폐허)를 둠. **사냥 씬이 먼저 뜨고 지역은 그 뒤에 정해져서**(`GameFlow.StartRunAt` → `RunState.Begin`) 처음엔 Start에서만 봤다가 2지역에서도 숲이 나왔다 → `LateUpdate`가 지역이 바뀌면 구운 타일·배경을 지우고 그 묶음으로 다시 깐다(`UseRegion`). 굽기 메뉴의 타일 지우기는 `StageVisuals.ClearMapArt`로 합침. 테스트 `MapPrefabTests.Region2_RebuildsWithItsOwnArt`(실제 순서: 1지역으로 뜬 뒤 2지역 시작). 에디터 Play에서 `StartRun(2)`로 2-1 캡처 확인. 전체 PlayMode 696/702, 실패 3은 원래 것.
  확인: 에디터 Play 사냥 화면 캡처 — 도트 굵기 같음, 발판 밑 둥근 섬, 발이 풀 면에 닿음. 전체 PlayMode(에디터, 701개): 694 통과·실패 4 — 원래 실패 3 + `DamageNumberTests.Hit_PopsWhiteNumber_OfDamageActuallyDealt_AboveHead`(적이 한 프레임 걸어 x 3.015, 혼자 다시 돌리면 통과 — 타이밍 의존, 타일과 무관). `ProjectSettings/*`는 에디터가 바꾼 것이라 커밋 안 함. 남은 크레딧 4.

- **2026-12-08 (203)** — **[사용자 세션] `feature/ui-drive-assets` → `main` 병합**(사용자 "테스트 후 합쳐"). 쌓인 브랜치 `feature/damage-numbers`·`weapon-data`·`ui-hud-kills-pos`가 다 들어감(fast-forward). 병합 전 전체 PlayMode(복사본): 723개 중 695 통과·실패 3(원래 실패 그대로 — BlobLord 카탈로그·GameBoot 보스/성소 크기·RelicEffect Circle_Gunner)·VFX 팩 없음 22 inconclusive·건너뜀 3.
- **2026-12-08 (202)** — **[사용자 세션] 드라이브 UI 에셋과 대조, 브랜치 `feature/ui-drive-assets`**(사용자 "드라이브랑 다른 거 있으면 바꿔줘").
  드라이브 zip 11개의 PNG 155장 중 146장은 프로젝트와 픽셀까지 같음. 다른 9장 중 실제로 바꾼 것: 팝업 창 틀 `Common/window_tall.png`·`Settings/window.png` ← 드라이브 `팝업백그라운드`/`결과백그라운드`(위쪽 모서리 6픽셀). 공용 팝업 캡처로 확인.
  스테이지 화살표: 프로젝트는 같은 그림을 코드가 뒤집어 썼는데(`Mirror`), 사용자 결정으로 드라이브처럼 왼/오른 그림을 따로 두고(`arrow_left`·`boss_arrow_right` 교체) 뒤집기 코드를 지움 — 화면은 같다(캡처로 일반·보스 모두 `< >` 확인). 안 바꾼 것: `progress_fill`은 팀원이 나중에 고친 쪽이라 유지, `선택된 스킬`·`보스 아이콘`·`스테이지 배경`·`progress_back`은 화면에서 차이 없음.
- **2026-12-08 (201)** — **[사용자 세션] 전투 HUD 가운데 — 남은 초 숫자가 토벌 글씨를 덮던 것, 브랜치 `feature/ui-hud-kills-pos`**(사용자 스크린샷 "가운데 텍스트 위치가 이상함" → A안).
  원인: 팀원 `617ab152`(11/29 UI_FIX)가 `CombatHudView.prefab`의 `Timer`만 (280,−20)→(287,−27)로 내려 세로 27~53이 됐는데 `Kills`(220,−47, 높이 12)는 그대로라 6도트 겹침. **`Kills`를 (227,−54)로** — 숫자 바로 밑, 가로 가운데도 숫자와 맞춤(둘 다 327). 팀원이 옮긴 숫자 자리는 그대로.
  프리팹은 손으로 안 고치고 복제본에서 Unity 배치(`LoadPrefabContents`→`SaveAsPrefabAsset`)로 저장 — diff는 그 한 줄뿐. **확인(같은 날, Unity MCP 다시 연결 뒤)**: 에디터 Play로 사냥 화면 캡처 — 숫자 `90` 밑에 "1-1 토벌 0/100"이 겹치지 않고 가운데 정렬. 같은 Play에서 콘솔 경고·오류 0건, `MageSpecConfig.Data`·`GunnerSpecConfig.Data`가 `Resources/Weapons` 에셋을 불러옴(로그 (200)의 에셋 경고 해소). 코드 대체 모양(`CombatHudView.CreateFromCode`의 `TimerBox`·`KillsBox`)은 팀원 수정 전 값 그대로 — 프리팹이 원본이라 안 맞춤.

- **2026-12-08 (200)** — **[사용자 세션] 무기 수치 SO 전환 — 마법사·메카닉, 브랜치 `feature/weapon-data`**(사용자 "무기 수치부터" — CLAUDE.md "2번째 무기 전에 SO 전환" 규칙의 밀린 숙제).
  `Combat/MageSpecConfig`·`Characters/GunnerSpecConfig`의 숫자를 `MageSpecData`·`GunnerSpecData`(`Assets/Resources/Weapons/Weapon_Mage.asset`·`Weapon_Gunner.asset`)로 옮겼다. 공식 모양·층 문턱·차지 문턱·총구 위치(그림 기준)·빔 곡선 분할 수는 코드에 남김. 예전 `const`는 같은 이름의 정적 속성이 되어 부르는 쪽은 그대로.
  에셋은 `*SpecConfig.Data`가 처음 읽을 때 `Resources`에서 불러오고, 없으면 경고 + 코드 기본값(= 원본 값). 메뉴 `ChronoSavior/무기 수치/에셋 만들기`(있으면 안 덮음). **게임 수치 변화 없음** — `WeaponSpecDataTests`가 전환 직전 공식을 그대로 들고 전 층·갈래·차지·중첩에서 비교.
  검증: 에디터가 열려 있어 레포 복제본에서 배치 PlayMode 723개 — 통과 695, 실패 3(기존 3건 그대로: BlobLord 800/932·GameBoot 85/91·RelicEffect Circle_Gunner), VFX 팩이 없는 PC라 22개 생략(이 PC 원본 폴더도 팩 없음). 남은 것: 살수(`BladeCombat` 안 상수 약 50개)는 아직 코드.

- **2026-12-08 (199)** — **[사용자 세션] `main`(맵 프리팹 (197)·몹 타격 판정 분리 (198)) → `feature/damage-numbers` 병합**(사용자 "현재 브랜치에 수정했던 거 다시 넣기").
  코드는 자동 병합(`EnemyMove`·`EnemySetup`·`CreationOwnershipTests`), 충돌은 이 파일 로그뿐 — 내 12-08 항목이 이 브랜치의 (192)~(196)과 번호가 겹쳐 (197)·(198)로 고쳤다(다른 문서의 참조도 같이). 검증(MCP 에디터): 컴파일 오류 없음, PlayMode **691 통과 / 3 실패 / 3 건너뜀**(697) — 실패 3건은 (197)과 같은 기존 건.

- **2026-12-08 (198)** — **[사용자 세션] 몹의 때리는 판정을 맞는 판정과 분리(사용자 A안), 브랜치 `feature/enemy-contact-box`**(사용자 "몬스터의 피격과 타격이 같은 콜리전인데 2개 분리").
  - 새 `Enemies/EnemyContactBox`(`IEnemyContactArea`) — 몸통 접촉 피해 상자(월드 유닛 크기·위치, x는 보는 쪽이 +, 씬 뷰에서 몹 고르면 빨간 상자). **비워 두면(크기 0) 예전 몸 원 그대로**라 지금 게임 체감은 안 바뀐다.
  - 잡몹 값은 종류 데이터 `EnemyData.contactSize`·`contactOffset`(엘리트 ×1.35, `EnemySetup.ApplySize`가 넣음), 보스·성소는 프리팹 인스펙터. `Enemy_Base`에 붙여 변형 전부가 받고, 부서진 여신상은 자기 몸 모양이 있어 변형에서 뺐다. `EnemyMove`는 종류 전용 모양 > 공용 상자 > 몸 원 순으로 고른다.
  - 맞는 판정(몸 `CircleCollider2D`·`colliderRadius`)과 공격 코드는 그대로(B안 — 피격 콜라이더까지 분리 — 은 안 함).
  > **의도적 편차 —** 원본은 맞는 판정과 때리는 판정이 같은 사각형(`e.w`·`e.h`, `project_test.html:3290`·`:4148`). 둘을 따로 조절할 수 있게 나눴다(사용자 2026-12-08). 실제 종류별 값은 아직 0(사용자가 플레이 보고 정함).
  - 새 테스트 `Enemies/EnemyContactBoxTests` 5개. 검증(MCP 에디터): PlayMode **677 통과 / 3 실패 / 3 건너뜀**(683) — 실패 3건은 로그 (197)과 같은 기존 건.

- **2026-12-08 (197)** — **[사용자 세션] 전투 맵을 프리팹으로 — 1단계, 브랜치 `feature/map-prefab`**(사용자 "전투에 들어가면 맵을 직접 그리는 게 아니라 미리 준비된 프리팹을 불러오는 게 좋겠다").
  - 전엔 판정(땅·발판·포탈)은 `20_Combat`에 놓여 있었지만 **그림은 Play 때마다 `StageVisuals`가 타일 1천여 장을 새로 깔았다** — 에디터에선 선만 보였다.
  - 새 `Assets/Prefabs/Maps/Map_Forest.prefab`: 루트 `StageVisuals` 아래 `Ground`·`Platforms_Normal`·`Platforms_Boss`·`BossPortal` + **구운 타일**(`GroundTiles`, 발판마다 `Tiles`) + 포탈 그림. 폭이 타일 배수가 아닌 발판의 잘린 마지막 장은 `Map_Forest_PartialTiles.asset`에.
    `20_Combat`엔 그 프리팹 인스턴스 하나(씬 오버라이드는 `BossPortal.player` 참조뿐). 실행 중엔 이미 깔린 타일을 건너뛰고 배경만 붙인다.
  - 굽기: 메뉴 **`ChronoSavior/맵 프리팹/타일 다시 굽기`**(`Editor/BakeMapPrefabs`) — 실행 중과 같은 코드(`StageVisuals.BuildMapArt`)로 깔아 프리팹에 저장. 판정 크기·그림 묶음을 바꾸면 돌릴 것.
  - 쓰이지 않던 발판·땅의 꺼진 선(LineRenderer 18개)과 씬에 박혀 있던 머티리얼 18개를 지웠다(`20_Combat.unity` −4900줄). 로비(`10_Lobby`)는 그대로 실행 중에 땅 타일을 깐다.
  - 씬 검증: 맵이 `Prefabs/Maps` 프리팹 인스턴스인지·타일이 구워졌는지·땅/발판/포탈이 그 안에 있는지 추가. 새 테스트 `World/MapPrefabTests`(프리팹 발판·땅·포탈 = `FieldLayout`, 타일 구움·판정 일치).
  - **발판 좌표는 아직 두 곳**(프리팹 + `FieldLayout` 숫자 표) — 어긋나면 `MapPrefabTests`가 잡는다. 프리팹 하나를 원본으로 만드는 건 2단계(아래 "다음 할 일").
  - 검증(MCP, 에디터): 씬 검증 문제 1건 — `00_Persistent에 BgmPlayer이 정확히 하나여야 한다`(이 작업 전부터, `add_bgm` 커밋의 검증 항목인데 씬에 없음). PlayMode **672 통과 / 3 실패 / 3 건너뜀**(678) — 실패는 맵과 무관: `BlobLordBossTests.Catalog_Region1UsesBlobLord_OthersKeepCommonBoss`(체력 800 기대·932), `GameBootTests.BossAndShrine_GetTheirStatsAndSizes`(85 기대·91), `RelicEffectTests.Circle_Gunner_HitsSpreadOutwardWithZaps`(유물 끔 이후로 보임) — `main`에서 따로 돌려 확인하진 않았다. Play로 맵 확인(타일 중복 없음·배경·포탈 정상, 캡처).

- **2026-12-07 (196)** — **[기획자 세션] 팀원 main(1f5d5a0 X 돌진 앞으로만·12047ce 배경음·여신상 접촉 (185)~(191)) 병합 → push 준비(브랜치 `feature/damage-numbers`)**. 코드는 자동 병합(`EnemyMove`: 팀원 `IEnemyContactArea` 접촉 판정 ↔ 내 `ChaseTurnDelay`는 다른 자리), 충돌은 문서만 — `CLAUDE.md` 정렬 표(-1 줄은 팀원 것, 0 줄은 내 시체 설명), 로그 번호가 겹쳐 내 것을 (192)~(195)로.
  - 병합 뒤 `EnemyDeathVfxTests.Kill_…` 이 시체 위치 4.02≠4.00으로 실패 — 테스트 몹이 죽기 전 한 프레임 배회한 만큼이라 프레임 길이에 따라 흔들렸다. 죽기 직전 위치와 비교하게 고침(동작 변화 없음).
  - **검증(배치, 임시 복사본)**: PlayMode **703 통과 / 4 실패 / 711** → 위 수정 뒤 관련 12/12 통과. 남은 실패 3건은 무관: 보스 수치 2건(예전부터), `VfxTests.InstalledFrames…` `mage/dash_breath`(팀원이 새로 쓴 VFX 그림 — 복사본엔 팩을 다시 안 가져와서).

- **2026-12-02 (195)** — *(번호: 브랜치에선 (185)~(188)이었는데 팀원 main의 (185)~(191)과 겹쳐 2026-12-07 병합 때 (192)~(195)로 고쳤다)* — **[기획자 세션] 비행 몹 추적 높이를 원본대로 — 0.065 낮아짐(같은 브랜치 `feature/damage-numbers`)**(기획자 "비행몹이 플레이어를 추적하는 중심이 왜 이렇게 위에 있지?" → A안 '원본대로만'). 원본 `targetY = player.y - 42`(:4049)는 원본 y가 둘 다 발(아랫면)이라 **플레이어 발 → 박쥐 아랫면 0.42**인데, `EnemyFlyerMotion`이 몸 가운데끼리 0.42로 옮겨 원본보다 0.065 높았다(박쥐 반지름 0.185·플레이어 판정 키 0.5 기준 — 이제 가운데끼리 0.355). 사용자에게 알린 적 없는 차이라 원본대로 고침.
  - `EnemyFlyerMotion.ChaseTargetY` 신설: 플레이어 콜라이더 아랫면 + `chaseHeightOffset`(0.42, 프리팹 값 그대로 — 뜻만 "발→아랫면") + 내 콜라이더 반높이. 엘리트(×1.35)는 아랫면 높이가 같고 가운데만 위(원본도 아랫면 기준).
  - 플레이어 판정 키를 0.56→0.5로 줄인 의도적 편차 때문에 몸 대비로는 여전히 원본보다 살짝 높게 보일 수 있다 — 더 낮추는 건(B안, 몸 가운데 쪽) 난이도가 바뀌는 의도적 편차라 플레이 뒤 기획자 결정.
  - 테스트: **새** `Enemies/FlyerChaseHeightTests`(발+0.42+반높이, 가운데끼리 0.355, 엘리트). **검증(배치, 임시 복사본)**: PlayMode **692 통과 / 3 실패 / 699** — 실패 3건은 (192)와 같은 무관한 것. **미검증**: 실제 플레이 화면.

- **2026-12-02 (194)** — **[기획자 세션] 몹이 플레이어와 x가 겹칠 때 좌우로 떠는 것 → 돌아서기 전 0.35초 반응 지연(같은 브랜치 `feature/damage-numbers`)**(기획자 "실시간으로 처리하느라 좌우로 요동 — 의도적으로 처리를 늦춰서 좀 더 크게 좌우로"). 수치는 `HANDOFF.md` "몹 추적 방향 전환 지연".
  - **새** `Enemies/ChaseTurnDelay`(작은 구조체): 플레이어와 x 1.2유닛 안에서 반대쪽으로 가고 싶은 상태가 0.35초 이어져야 돈다, 멀리선 바로. **의도적 편차**(원본 `sign(dx)` 즉시).
  - `EnemyMove.UpdateDirection`(지상 기본 보행)·`EnemyFlyerMotion.GetHorizontalSpeed`(비행 — 예전엔 겹치면 막을 장치가 아예 없었다)가 쓴다. 멧돼지·해골 궁수는 그대로.
  - **2026-11-23 (164)의 `FacingDeadZoneX`(x 0.1 안이면 제자리에 섬)를 없애고 이것으로 바꿨다** — 기획자는 "서 있기"보다 "크게 왔다 갔다"를 원했다. 팀원이 그 결정을 기억하면 알려 줄 것.
  - 테스트: `EnemySpawnAndMoveTests.EnemyMove_OverlappingPlayerX_DoesNotJitter` → `…_SwingsWideInsteadOfJitter`(2초 동안 몇 번만 돌고, 돌아선 사이가 지연 이상, 플레이어를 0.1 넘게 지나쳤다 1.2 안에서 돌아옴), **새** `Enemies/ChaseTurnDelayTests`(3 — 지연·멀리선 즉시·기다림 초기화·비행 몹).
  - **검증(배치, 임시 복사본, 팀원 main 병합 뒤)**: PlayMode **691 통과 / 3 실패 / 698** — 실패 3건은 (192)와 같은 무관한 것. 병합 직후(이 변경 전)는 688/695, 같은 3건.
  - **미검증**: 실제 플레이에서 0.35초·1.2유닛이 보기 좋은지 — 기획자가 직접 볼 것(`ChaseTurnDelay` 상수 둘).

- **2026-12-02 (193)** — **[기획자 세션] 몹이 죽을 때 천천히 사라짐 + 원본 영혼 입자(같은 브랜치 `feature/damage-numbers`)**(기획자 "죽자마자 뿅 사라지는 게 아니라 좀 더 천천히" → Claude 추천안 "원본 입자 + 0.4초 페이드" 채택). 수치는 `HANDOFF.md` "몹이 죽을 때 천천히 사라짐".
  - **새** `Combat/EnemyDeathVfx`(그림만): 원본 `killEnemy` 입자(:1845 영혼 12·보스 40, :1846 흰 파편 6)를 원본 움직임(:1599·:1611)·그리기(:5404)대로 + 몸 그림을 복사한 시체가 0.4초 동안 흐려짐(흰빛이 처음에 덮였다 빠짐 — **의도적 편차**). 몹 오브젝트는 예전처럼 바로 지운다 — 판정·보상·몹 수·기존 테스트가 그대로라서 시체를 따로 두는 쪽을 골랐다.
  - `Enemies/EnemyHealth.Die`가 부른다 — 자기 사망 그림이 있는 1·2지역 보스(`IDeathAnimated`)는 입자만. 영혼 색 `SoulColor`(원본 `ENEMY_COLORS` :3923 — 박쥐 하늘·오우거 연보라·나머지 연분홍, 성소·보스 따로)는 `Systems/EnemySetup`이 스폰 때 넣는다.
  - 정렬: 시체는 몸과 같은 값(흰빛 +1), 입자는 4 — `CLAUDE.md` 정렬 표에 적음. 생성 담당 목록(`CreationOwnershipTests`)에 `EnemyDeathVfx`, 연결 검사 목록에 `SetSoulColor`.
  - 테스트: **새** `Enemies/EnemyDeathVfxTests`(4 — 몹은 바로 지워지고 시체는 반쯤 흐려졌다 다 사라짐·영혼/파편 개수와 색·보스형은 시체 없음·종류별 색).
  - **검증(배치, 임시 복사본)**: PlayMode **683 통과 / 3 실패 / 690**, 새 테스트 4개 통과. 실패 3건은 (192)와 같은 무관한 것(예전 실패 2 + 복사본 VFX 임포트 1). 지난번 불안정했던 섬영 테스트는 이번엔 통과.
  - **미검증**: 실제 플레이 화면에서 0.4초가 적당한지·입자 크기 — 기획자가 직접 볼 것(`EnemyDeathVfx.FadeTime` 하나로 조정).

- **2026-12-02 (192)** — **[기획자 세션] 몹 피해 숫자 — 맞을 때마다 머리 위에 숫자가 떠오른다(브랜치 `feature/damage-numbers`)**(기획자 "여러 공격으로 적을 적중할 때마다 데미지가 숫자로 뜨게, 메이플처럼" → Claude 추천안 "1차는 몹이 받는 피해만, 원본 `popDmg` 모양 그대로" 채택). 범위·수치·원본과 다른 점은 `HANDOFF.md` "몹 피해 숫자".
  - 원본에 있던 기능이다(`dealDamage` :1680 → `popDmg` :1588). 월드 팝업 통로(`CombatEvents.RaisePopup` → `CombatHud`)는 11-09부터 있었는데(블랙홀 "중첩", 스테이지 클리어 글씨) 피해 숫자만 안 이어져 있었다.
  - `Enemies/EnemyHealth`: 피해가 실제로 들어가면(무적이면 안 뜸) 깎인 값을 판정 맨 위 + 0.06에 띄워 달라고 알린다 — 일반 흰 10, 치명타 주황 14, 화상 틱 초록 8(원본 19·27·14 ÷2, 화상만 7→8 의도적 편차).
  - 치명타 색: 공격 21곳이 치명타 여부를 버리고 굴린 값만 넘겨서, `Combat/DamageCalculator.Roll`이 이 프레임에 치명타로 굴린 값을 기억하고 맞는 쪽이 **같은 값**을 받으면 치명타로 본다(`ConsumeCrit`, 한 번 쓰면 지움). 굴린 뒤 값을 더 곱하는 드론 탄은 흰색으로 남는다.
  - `UI/Screens/CombatHud`: 팝업 움직임을 원본대로 — 0.75초, 0.9유닛/초로 떠올라 감속, 불투명도 1−(t/0.75)², 옆으로 ±0.1 흩음, 최대 90개(넘치면 오래된 것부터), 글자 크기를 요청마다(`RaisePopup`에 `size` 추가, 0이면 기본 10). 예전 움직임(0.8초 직선 상승·뒤 절반 흐려짐)은 원본과 달랐다 — 중첩·스테이지 클리어 글씨도 같이 원본 움직임이 된다.
  - **새** `Core/NumberFormat.Short`(원본 `fmtNum` — 1만부터 K·M·B…).
  - 테스트: **새** `Enemies/DamageNumberTests`(5 — 일반/치명타/화상 틱/무적/표기), `PixelUiTests.CombatHud_DamagePopup_SizeMotionAndCap`, `MageVfxTests` 중첩 글씨 테스트는 같은 통로에 피해 숫자도 오니 중첩 글씨만 보게, `OriginalFidelityTests` 목록에 `ConsumeCrit`.
  - **검증(배치, 에디터가 열려 있어 임시 복사본에서)**: PlayMode **678 통과 / 4 실패 / 1 미결 / 3 건너뜀**, 새 테스트 7개 모두 통과. 실패 4건은 이 변경과 무관 — `BlobLordBossTests.Catalog…`(932≠800)·`GameBootTests.BossAndShrine…`(91≠85)는 "확인 필요"의 예전 실패, `VfxTests.InstalledFrames…`는 변경 전 코드로도 실패(복사본에 VFX 팩을 파일로만 옮겨 임포트 설정이 다름), `BladeSkillTreeTests.Focus_Tier4_RipTrail…`은 따로 두 번 돌리면 48/48 통과(전체 실행 때만 깨지는 불안정 테스트).
  - **미검증**: 실제 플레이 화면에서 숫자가 보기 좋은지(크기·위치·겹침) — 기획자가 직접 확인할 것. 다음 후보: 스킬별 숫자 색(원본 `tickColor`), 플레이어 피격·회복·골드 숫자, 메이플식 연출.

- **2026-12-05 (191)** — **[사용자 세션] 부서진 여신상 접촉 판정을 보이는 몸에 맞춤**(사용자 "접촉 범위가 좀 이상하다"). 원인: 접촉은 `EnemyMove.OverlapsTarget`이 원형 콜라이더(반지름 0.75, 그림 가운데)로 쟀는데, 서 있는 그림(80×64)에서 몸은 25~68px로 뒤쪽에 치우쳐 있어 **앞쪽은 보이는 몸보다 0.4유닛 먼 허공에서 맞았다**(뒤는 거의 맞음).
  - 새 `Enemies/IEnemyContactArea`(`ContactOverlaps(대상 가운데, 대상 반폭·반높이)`) — 있으면 `EnemyMove`가 원 대신 이걸 쓴다(다른 몹은 그대로). 여신상은 몸 사각형: 앞 `ContactFront` 15px(0.35)·뒤 `ContactBack` 28px(0.66)·위 30px·아래 32px, 보는 방향(`body.flipX`)으로 뒤집음. 물리 콜라이더(땅 딛기)는 안 바꿨다.
  - 참고: 휘두르기·잡기 그림(100×64)에선 몸이 더 뒤(앞 끝 6px)라 그 동안은 앞쪽 0.2유닛쯤 넉넉하다 — 서 있는 그림 기준으로 정했다.
  - 테스트 `BrokenGoddessBossTests.ContactArea_MatchesVisibleBody_FrontIsShorterThanBack` 추가. 미검증.
- **2026-12-05 (190)** — **[사용자 세션] 부서진 여신상 몸통 접촉 피해 6%**(사용자 "2스테이지 보스 여신상이 접촉 피해가 없어 너무 쉽다 — 6% 정도"). 11-24엔 "접촉 피해 없이 더 빠르게"였다.
  - `BrokenGoddessBoss.ContactDamagePct = 0.06`, `ContactDamageMultiplier` = 대상 최대 체력 × 6% ÷ `attackPower`(덩어리 지배자 8%와 같은 방식, 마지막 대상은 `GetHorizontalSpeed`에서 기억). 잡기 끌어당기기·붙잡아 둠·잡기 후딜엔 0(들린 플레이어가 몸과 겹쳐 잡기 20%에 덧붙지 않게). 돌진·휘두르기 중엔 있다.
  - 테스트 `BrokenGoddessBossTests.Contact_IsPercentOfTargetMaxHp_ButNotWhileGrabbing` 추가. `HANDOFF.md` 보스 표에 한 줄. 미검증.
- **2026-12-05 (189)** — **[사용자 세션] 사망 배경음 잠시 끔 — 사망 땐 예전 효과음만**(사용자 "사망 브금을 잠시 빼두자, 예전 꺼가 더 괜찮다"). 죽으면 사망 곡 `dead`와 예전 사망 효과음 `maybe_can_use_player_dead`(`GameplaySfx`)가 겹쳐 울렸다.
  - `BgmPlan.PlayDeathTrack = false`(static readonly) — 꺼져 있으면 `BgmPlayer.OnPlayerDied`가 사망 곡 대신 배경음을 0.6초에 줄여 끄고 새 판·로비 전까지 조용히 둔다. 다시 켜려면 true로(`dead.mp3`·.meta는 그대로).
  - 테스트 `BgmPlayerTests.Player_PlayerDied_PlaysDead_ReleasedByLobby`가 설정값에 따라 기대값을 고른다(꺼짐 = 조용히). 미검증.
  - 로그 번호: 같은 날 두 세션이 (187)을 겹쳐 써서, 배경음 정정 항목을 (188)로 고쳤다.
- **2026-12-05 (188)** — **[사용자 세션] 배경음 정정 — `2stage_bgm`은 사냥 곡이 아니라 타이틀 곡이었다**(사용자 "파일 제목을 잘못 적었다"). (186)의 곡 배치를 고쳤다.
  - 파일 `stage_2.mp3` → **`title.mp3`**(새 .meta, 스트리밍 설정 그대로). 타이틀은 `title`, 로비는 `lobby`로 갈라졌다(타이틀→로비에서 곡이 바뀐다 — 예전엔 로비 곡을 같이 써서 이어졌다).
  - 사냥 곡은 지금 **1챕터 것(`stage_1`)뿐**이다 → 2챕터 사냥도 `stage_1`을 쓴다(없는 챕터는 그 종류의 마지막 곡). `BgmPlan.MaxChapterWithMusic`을 종류별 `MaxStageChapter`=1·`MaxBossChapter`=2·`MaxClearChapter`=2로 쪼갰다 — 2챕터 사냥 곡이 오면 `stage_2.mp3`를 넣고 `MaxStageChapter`만 2로.
  - ⚠ 사용자가 지울 것: `Assets/Resources/Audio/Bgm/stage_2.mp3`와 `stage_2.mp3.meta`(이 세션은 지울 수 없다 — 안 지워도 동작은 같지만 5MB가 헛 들어간다). 
  - 테스트: `BgmPlayerTests`를 위 배치에 맞춰 고쳤다(타이틀 곡·2챕터 사냥 곡 대체·파일 존재 검사에 `title` 포함). 문서: `docs/asset-swap-points.md`. 에디터 실행은 아직.

- **2026-12-05 (187)** — **[사용자 세션] 경고 정리 — `RelicDirector.LineEffectsOff`를 `const` → `static readonly`**. `const true`라 꺼 둔 선 공격 코드(:90 등)가 CS0162 "도달할 수 없는 코드" 경고였다. 값·동작은 같다(여전히 꺼짐). 미검증(Unity 컴파일만 확인하면 됨).
- **2026-12-05 (186)** — **[사용자 세션] 배경음 적용 — 사운드팩 BGM 8곡을 화면·판 상태에 맞춰 재생**(사용자 "bgm항목들 추가했는데 적용가능할까"). 소리 파일은 `D:\sound pack`에서 `Assets/Resources/Audio/Bgm/`으로 복사(이름 `lobby`·`stage_1`·`stage_2`·`boss_1`·`boss_2`·`clear_1`·`clear_2`·`dead`). **Unity 에디터에서 아직 안 돌려 봤다 — 씬에 컴포넌트 하나를 놓아야 소리가 난다(아래).**
  - 새 `UI/BgmPlan`(상태 없는 표): 타이틀·로비 `lobby`(타이틀 전용 곡이 없어 로비 곡을 같이 쓴다 — 끊김 없이 이어짐) / 사냥·일시정지 `stage_N`, 챕터 보스 스테이지(N-6)만 `boss_N` / 결과 화면 조용히. N = 챕터, 곡이 있는 건 2챕터까지(3~5는 2챕터 곡을 그대로 — `MaxChapterWithMusic`).
  - 새 `UI/BgmPlayer`: `GameState.Changed`·`RunEvents.BossFieldEntered/BossDefeated`·`CombatEvents.PlayerDied`를 구독(OnDisable 해제). 곡이 바뀌면 이전 곡을 0.6초 줄이고 새 곡을 1초 키운다(**`unscaledDeltaTime`** — 로비·일시정지는 timeScale 0). 일시정지 땐 곡은 그대로 두고 음량만 35%로. 음량 = 0.6 × 곡별 보정 × `GameSettings.BgmScale`(배경음×마스터). 소리 장치는 `RequireComponent`(생성 책임 규칙대로 코드로 오브젝트를 만들지 않는다).
  - 징글: 보스 격파(`BossDefeated`) → 반복 곡을 0.25초에 끄고 `clear_N` 한 번, 사망(`PlayerDied`) → `dead` 한 번. 징글은 결과 화면이 떠도 끝까지 들리고(격파 1.6초 뒤 결과), 로비·타이틀로 가거나 결과에서 새 판으로 들어가면 놓는다(일시정지→재개는 새 판이 아님).
  - **정한 것(바꾸려면 `BgmPlan`·`BgmPlayer` 한 곳)**: ① 중간 보스(N-5 포탈)는 곡이 안 바뀐다 — 보스 곡은 N-6만. 단 중간 보스를 잡아도 `BossDefeated`가 나므로 그 챕터 격파 징글은 난다. ② 사망 곡은 다른 곡보다 4~5 LU 작아(LUFS −19.7 vs 다른 곡 −15~−16) ×1.6 보정. ③ 사망 곡이 이미 있는 옛 사망 효과음(`maybe_can_use_player_dead`, `GameplaySfx`가 `PlayerDied`에 재생)과 **겹쳐 울린다** — 거슬리면 `GameplaySfx.OnEnable`의 그 구독 한 줄을 빼면 된다(아직 안 건드림).
  - 곡 길이: 반복 곡 3~3.6분, 격파 8·9.6초, 사망 5.5초. .meta는 반복 곡 Streaming/Vorbis 70%/`loadInBackground`, 징글은 Decompress On Load — 큰 곡 5개를 통째로 메모리에 올리지 않게. 반복 곡의 끝↔처음이 이어지는지는 귀로 확인 필요(AI 곡이라 끝에 정적/페이드가 있을 수 있다).
  - **씬 작업(사용자)**: 00_Persistent › `Audio` 아래에 빈 자식 `Bgm`을 만들고 `BgmPlayer`를 추가(AudioSource 자동, Play On Awake 끔·Spatial Blend 0). `GameplaySfx`·`HitSound`와 같은 오브젝트에 두면 안 된다. `SceneSetupValidator`에 이 점검을 넣었으니 씬을 고치기 전엔 "씬 구성 검증"이 이것 하나로 실패한다.
  - 테스트: 새 `Tests/PlayMode/UI/BgmPlayerTests` 10(곡 고르는 표 4·파일이 Resources에 실제로 있는지·화면 따라가기·격파 징글 유지/새 판에서 놓기·사망 징글/로비에서 놓기·징글 중 일시정지·페이드 후 전환과 음량 설정). 배치 실행 못 함(이 세션은 파일만 씀) — 에디터에서 돌려 확인할 것. 오디오 장치가 없는 배치 환경에선 징글 재생 종료 판정(`isPlaying`)이 즉시 끝날 수 있어 테스트는 `WantedKey`·`StingerHold`만 본다.
  - 문서: `docs/asset-swap-points.md`에 배경음 줄 추가.

- **2026-12-02 (185)** — **[사용자 세션] 폭발 X 돌진 — 몸 뒤 불 제거, 앞으로만 뿜는다**(사용자 "x누르면 캐릭터 뒤에 생성되는 불줄기는 없애고 캐릭터 앞에만"). `FireDashVfx`에서 몸 뒤 분사(화염탄 혜성)·출발 때 뒤로 뿜던 분출(`mage/dash_puff` 키·가져오기 줄도 삭제)을 뺐다. 앞 불줄기 + 앞끝 불덩이(나안)·도착 화염 폭발·흔들림은 그대로. 테스트 `MageVfxTests.FireDash_NoFireBehindBody_LandsWithExplosion`(관련 39/39 통과), 인게임 재촬영으로 확인.
- **2026-12-02 (184)** — **[사용자 세션] 1·2챕터 몬스터 구성 = 팀 스테이지 기획서(스산한 들판·파괴된 마을) + 스테이지별 조합(사용자 확정)**.
  > **의도적 편차 —** 1·2챕터는 원본 지역 확률표(`rollSpawnType`, `EnemySpawnTable`) 대신 챕터 몬스터 구성에서 뽑는다: 챕터마다 ①②③④, 1스테이지 ①②, 2스테이지 ③④, 3·4·5스테이지 ①②③ / ①②④ / ①③④, 그 스테이지 몹끼리 균등. 2챕터 오우거 10% 예외도 구성으로 대신(통 = ③). 3챕터부터는 원래 확률표 그대로.
  - 1챕터 ①슬라임(걸어옴 Grunt) ②민들레(떠다님 Flyer) ③새싹(Grunt) ④멧돼지(돌진 Charger) / 2챕터 ①쥐(Grunt) ②까마귀(Flyer) ③통(큰 몹 Brute, 도트 4) ④상자(Charger). 그림 → 행동은 GPT 상의(수정 없음 — 1스테이지에서 걷기·비행을 익히고 2스테이지에서 돌진).
  - 코드: `MonsterCatalog.rosters`·`RosterOf(챕터, 스테이지)`, `EnemySpawner.PickEnemyData`가 구성이 있으면 거기서 뽑고 그 몹 그림을 `EnemySetup.Apply(…, skinOverride)`로 입힌다(중간 보스도). 스테이지 선택 카드(몹 칸 3개)는 그 스테이지에 나오는 몹을 보인다. 꼬마 슬라임·부하는 그대로(종류 그림).
  - 데이터는 `Editor/BuildEnemySkins`(메뉴 `ChronoSavior/몬스터 지역 그림 연결`)의 `Rosters`·`StageMix`가 원본 — 손으로 고치지 말고 여기를 고쳐 다시 돌린다. 슬라임·새싹·상자 그림에 발 기준점이 들어갔다(.meta 기준점만 바뀜, 도구가 씀).
  - 테스트: 새 `ChapterRosterTests` 3(스테이지 조합·그림/행동·입힌 그림과 발 위치), `StageSelectShowcaseTests.Cards_ShowThatStagesRosterMonsters`. 전체 PlayMode 678 통과, 실패 4 중 3은 기존(보스 수치 2·사본 전용 임시 파일 1), 1은 테스트 오류였고 고친 뒤 관련 11/11 통과. 인게임 캡처로 1-1·1-2·1-5·2-1·2-2·2-4 몹 그림 집계가 구성과 일치.
  - 덧붙여 `MageOriginalBehaviorTests.Dash_BurnsEveryMonsterTypeInTheCatalog` — 몬스터 목록 7종 모두 X 돌진 길에서 화염 피해·화상.

- **2026-12-02 (183)** — **[사용자 세션] 폭발 마법사 X 돌진 = 몸 앞으로 불을 뿜는다(사용자 '나'안)**(사용자 "불을 뿜으면서 돌진하는 VFX는 보완"). 인게임 3안(가 불줄기 / 나 불줄기+앞끝 불덩이 / 다 불줄기+맞은 몹 불기둥) 비교 — GPT·Claude는 다 추천, 사용자 나 선택.
  - `FireDashVfx`: 돌진 동안 몸 앞에 굵은 불줄기(`mage/dash_breath` = 기가팩 directional_fire_burst_001 large orange)와 그 앞끝 불덩이(`mage/dash_breath_head` = _002 large orange)를 진행 방향으로 눕혀 붙이고 몸을 따라간다(도착 자리에서 마저 타고 사라짐). 앞 3장은 작은 씨앗이라 건너뜀. 정렬 4(몸 앞). 몸 뒤 분사·출발 분출·도착 폭발은 그대로.
  - **팀원은 VFX 팩 가져오기를 다시 돌려야 새 그림이 보인다**(메뉴 `ChronoSavior/VFX 팩 가져오기`). 테스트 `MageVfxTests.FireDash_BreathesFireForward`.
  - 남은 것: 돌진 시간 0.2초 vs 0.28초 인게임 비교(GPT 권장, 사용자 결정 전).
- **2026-12-02 (182)** — **[사용자 세션] 폭발 마법사 X = 불을 뿜으며 돌진, 지나간 길의 몹만 화염 피해**(사용자 "바닥 불길을 남기는 게 아니라 지나간 자리의 몬스터만 화염 데미지"). 바닥 불길(`FireTrailZone`)은 더 안 깐다.
  - `MageAttack.DashBurn`: 돌진 한 프레임마다 이동 구간(선분) 둘레 `DashHitRadius` 0.65 안의 적을 한 번씩만 — 피해 공격력×`DashDamageMult(단계)`(0.30+0.72×단계), 화상 1중첩(5단계 2), 히트스톱 0.04. 위아래로 떨어진 몹은 안 맞는다.
  - 테스트: `MageOriginalBehaviorTests` — `Teleport_Sideways_MovesOriginalDistance_AndLeavesNoFlames`, `Dash_BurnsOnlyEnemiesOnThePath_Once`. 돌진 그림 보강은 다음 작업(인게임 후보).
- **2026-12-02 (181)** — **[사용자 세션] 유물 효과 전부 끔 + 전투 HUD의 적용 유물 띠 숨김, 유물 뽑기는 그대로**(사용자 "다 유물 빼 UI도 빼버리고" → "뽑기는 놔둬야지, UI는 어떤 유물이 적용됐는지 보여주는 UI"). 나중에 빌드에 맞는 VFX로 바꿀 예정.
  - `Relics.Enabled`(기본 false): `Rank`·`CharacterSetCount`·`TagCount` 0, `ItemInventory.Add/Pow` 0·`Mul` 1(능력치 유물도 끔). `CombatHud`는 꺼져 있으면 `RelicHudStrip`을 붙이지 않고 숨김. 로비 뽑기·보유 목록은 그대로.
  - 테스트 전체는 `TestSaveSandbox`가 켠 채로 돈다(유물 테스트 유지). `RelicsOffTests`가 끈 상태를 확인. 복사본 관련 묶음 90/90.
- **2026-11-25 (180)** — **[사용자 세션] 보스 무대 위층 가운데 발판 제거**(사용자 "2층 플랫폼에 올라가면 보스한테도 안 맞고 피통이 플레이어를 가린다"). 의도적 편차 — 원본 `BOSS_PLATFORMS` 3개 중 `{x:740,y:360,w:300}`을 뺌.
  - `FieldLayout.BossPlatforms` 3 → 2개(아래층 좌우만), `20_Combat` 씬 `Platforms_Boss/Platform_2`(8.90, 2.70)와 그 선 재질을 지움(복사본에서 에디터로 지운 뒤 삭제분만 옮김 — 다른 줄은 그대로). 테스트 개수 3 → 2.
  - 테스트(복사본 PlayMode): 보스 무대·발판·부팅·미니맵·덩어리 지배자 67개 중 65 통과. 실패 2개(`Catalog_Region1UsesBlobLord_OthersKeepCommonBoss` 체력 800 기대 932, `BossAndShrine_GetTheirStatsAndSizes` 85 기대 91)는 보스 체력·크기 수치 검사라 발판과 무관.
- **2026-11-25 (179)** — **[사용자 세션] 직업 테스트 세팅에 공용 유물 다시 넣음**(사용자 "공용 유물 다시 적용", (173) 되돌림). `SavePresets.BuildClassTest`: 그 직업 전용 + 공용 유물 전부 각성, 다른 직업 전용만 뺀다. 공용 유물은 (170)대에 맵 전체 피해를 낮추고 흰 전기 파동 그림을 단 상태 그대로.
  - 테스트: `SaveSlotTests` 5/5 통과(복사본 PlayMode). `ClassTest_ReachesFinalTier_ForEveryBuild`가 공용 = 각성, 다른 직업 전용 = 0을 확인.
- **2026-11-24 (178)** — **[사용자 세션] 편지 발동 = 레이저 광선·드론 탄 처치 8/6/5번마다 + 자율 포좌 탄 금색**
  - 사용자 "발동이 잘 안 된다": 예전 조건(레이저 광선의 연쇄 처치 — 0.8초 안 3마리째부터)은 5층 광선이 한 마리씩 따라가 거의 안 터졌고 드론 처치는 안 셌다. GPT 후보 3개 중 추천안 —
    `GunnerRelics.OnLaserKill`(광선 처치 `GunnerLaserBeam`·드론 탄 처치 `GunnerBullet`에서 부름) 8/6/5번마다 그 자리에서 배달, 0.8초 제한 없음. 유물 피해 처치는 안 셈.
    `RelicDirector` 연쇄 처치의 편지·`Relics.LaserLetter` 연결점 제거, 각성 상수는 `Relics.AwakenDelay/AwakenPower`(Core)로. 유물 값 `V(8,6,5)` 추가(인덱스 0 = 간격, 1 = 편지 수, 2 = 피해).
  - 자율 포좌 추가 탄: 파랑 펠렛에 금색을 곱해 초록으로 보이던 것 → 같은 펠렛의 노랑 그림(`mechanic/pellet_gold`, energy_pellet small yellow) 틴트 없이(86b72b5).
  - 검사: 유물·메카닉·유물 목록 65/65(편지 테스트 2개를 처치 8번으로 고침).

- **2026-11-24 (177)** — **[사용자 세션] 편지: 표식 단 적이 먼저 죽으면 폭발 취소** — 사용자 "적 몬스터가 이미 죽었는데도 발동". 예전엔 적이 없으면 마지막 자리에서 그대로 전기 기둥·피해.
  `GunnerRelics.Alive`(체력 0인 죽는 연출 중도 죽은 것으로) — 폭발 직전·각성 추가 폭발 직전에 확인해 죽었으면 취소, 머리 위 표식도 죽는 즉시 치움(`WatchMark`, 0.1초마다).
  테스트 `RelicEffectTests.Letter_TargetDiesBeforeFuse_NoExplosion`. 유물·메카닉 42/42.
- **2026-11-24 (178)** — **[사용자 세션] 경험치 구슬 — 머리 위 허공이 아니라 몸에 닿을 때 먹힌다**.
  - 사용자: "구슬이 캐릭터에 닿지 않고 머리 위에 닿을 때 먹어진다". 원인 둘: ① 노리는 자리 `PlayerCenterOffset` 0.4 — 원본 `player.y - 40`의 `p.y`는 **발**인데 우리 `player.position`은 **몸 가운데**(발 + 0.25)라 0.4를 또 더해 발 + 0.65(키 0.375 그림의 머리 위 0.27)를 노렸다. ② 획득 거리 0.44(원본 44px, 키 56px 기준)가 우리 작은 캐릭터엔 커서 몸 가운데에서 재도 머리 꼭대기 0.3 위에서 먹혔다.
  - `ExpOrb.PlayerCenterOffset` 0.4 → **0**(원본과 같은 "키의 71%"를 우리 그림에 대면 +0.02 — 사실상 몸 가운데).
  - > **의도적 편차 —** `ExpOrb.CollectRange` 0.44 → **0.29**(원본 44/56 × 우리 키 0.375 — 구슬이 머리에 닿을 즈음 먹힌다). 자석 범위 1.5·끌려오는 속도는 그대로.
  - 테스트: `ExpOrbTests.Orb_IsCollectedAtTheBody_NotAboveTheHead` 추가(머리 위 0.27에선 안 먹히고 끌려와 몸 근처에서 먹힘), `OriginalFidelityTests.CollectOneOrb` 플레이어 자리를 구슬 나오는 자리로(예전 배치는 옛 0.4 보정에 기대고 있었다).
  - **검증(2026-11-24)**: Unity를 못 돌려 **미검증**.

- **2026-11-24 (177)** — **[사용자 세션] 메카닉 총구 — 총알·레이저가 그림의 총구 끝에서 나가게**.
  - 사용자: "메카닉 레이저랑 총알 둘 다 총구에서 안 나간다". 원인: 원본 숫자 그대로 총알 (발 + 앞 0.30·위 0.38), 빔 (앞 0.26·위 0.38)이었는데 우리 캐릭터 그림 키가 0.375라 **발에서 0.38 = 머리 꼭대기 위**였다.
  - > **의도적 편차 —** 총구 자리를 원본 숫자 대신 그림에서 잰다: `Character_Gunner_Attack_01·05`(70×48, 기준점 (0.65, 0.667), 왼쪽을 봄)의 총구 끝 = 왼쪽 첫 열 16px·세로 가운데 28.5px → 기준점에서 앞 29.5px·아래 12.5px(128px = 1유닛). `GunnerSpecConfig.MuzzleForward`/`MuzzleAbovePivot`(옛 `BeamOriginForward/Height`·`GunnerAttack.MuzzleForward/Height` 삭제). 총알·빔이 같은 총구.
  - `GunnerAttack.MuzzlePosition(facing)` = 오브젝트 자리(그림 기준점) + 위 값 × 캐릭터 배율(`lossyScale` — `PlayerRig`가 그림 높이로 정함, 그림을 키워도 따라감). `Fire()`·`GunnerLaserBeam`·`Editor/CaptureUiPreview`가 이걸 쓴다. `OriginalFidelityTests.DefinedApis`에 추가.
  - 테스트: `GunnerSkillTreeTests` 레이저 1·3·5층 적 자리를 `MuzzlePosition` 기준으로(예전엔 0.38 하드코딩), 새 `Muzzle_BulletAndBeamStartAtTheGunTip`(좌우·배율·빔 같은 자리). `GunnerAttackTests` 주석.
  - 손 확인할 것: 발사 순간 그림(공격 2·3장은 반동으로 총구가 3~7px 위)과 맞는지, 오른쪽을 볼 때도 총구에 붙는지.
  - **검증(2026-11-24)**: Unity를 못 돌려 **미검증**.

- **2026-11-24 (176)** — **[사용자 세션] 병합으로 빠진 feature/relics UI 기능 3개를 팀원 프리팹 UI 위에 다시 얹음**(사용자 "다시 내가 업데이트한 걸로"). 프리팹 파일은 고치지 않고 화면 코드가 열릴 때 프리팹 자리를 기준으로 맞춘다.
  1. **로비 ESC 메뉴**: `PauseMenu` 로비 모드(계속·설정·타이틀로 — 저장 후 확인창). 제목·조작키 글자는 프리팹의 "Title"·"Keys"를 로비일 때만 바꾼다. `LobbyMenuTests` 되살림.
  2. **로비 캐릭터 버튼 뺌**: `LobbyHud.HideCharacterButton` — 첫 칸(캐릭터)을 숨기고 업적·설정을 한 칸씩 당긴다(캐릭터는 새 원정·환생 때만, `OpenForRun`).
  3. **스테이지 선택** `ReapplyFeedback`: 보스 쪽 띠·판·보스 칸을 일반 쪽 띠에 맞춤, 챕터 판 화살표 판 +8·+85 대칭 + 반대 보던 그림 뒤집기, 권장/내 전투력 줄(일반·보스), 키보드 ←/→ 1~5 · ↑/↓ 챕터·보스 · 확인 = 출발(`OnKeys`),
     보스에서 ◀로 오면 1-5(`PixelUiTests.StageSelect_ButtonsKeepOrderAndPages` 기대값 3 → 5).
  - 검사: 전체 670 중 664 통과(실패 2 = 보스 수치 원래, 1 = 위 기대값 — 고친 뒤 UI 36/36), 건너뜀 3 = 수동 전용. 화면 캡처(`CaptureUiPreview.Run`)로 스테이지 선택·보스·로비 확인.

- **2026-11-24 (175)** — **[사용자 세션] 팀원 main(UI 프리팹 1~14호·보스 레벨링·화상/비행 몹 수정, f9b07e6) → feature/relics 병합**. main에는 안 올림.
  - 사용자 결정: "UI 바꾼 건 그냥 팀원이 업데이트한 대로" → 충돌 4개(`LobbyHud`·`PauseMenu`·`StageSelectScreen`·`CharacterSelectTests`)는 **팀원 버전**. 진행 기록은 양쪽 로그 다 남김
    (**번호가 겹친다** — 이 아래 151~174는 feature/relics, 그 밑 151~167은 팀원 main. 날짜·브랜치 표기로 구분).
  - 그 결과 **빠진 feature/relics UI 기능**(사용자에게 보고, 다시 얹을지 결정 대기): 로비 ESC 메뉴(계속·설정·타이틀로 — `LobbyMenuTests` 삭제), 로비의 캐릭터 선택 버튼 제거(팀원 판엔 다시 있음 — "이번 회차 캐릭터 변경 불가"와 부딪힐 수 있음),
    스테이지 선택의 권장 전투력 표시·←/→ 1~5 / ↑/↓ 챕터·보스 키 조작·화살표 대칭.
  - 맞춘 것: `SaveSlotScreen`의 에디터 전용 직업 테스트 버튼이 없어진 `Gold` 상수를 써서 같은 색 값으로. 캐릭터 선택 확인창("이번 회차 변경 불가")은 남기고 팀원 `CharacterSelectTests` 2개에 확인 누르기 추가.
  - 검사(복사본 Unity 배치): 전체 668 중 660 통과 + 캐릭터 선택 5/5 재통과 — 남은 실패 3 = 보스 수치 2(원래)·순서 의존 회전베기(164), 건너뜀 3 = 수동 전용(성능 2·설치 캡처 1).

- **2026-11-24 (174)** — **[사용자 세션] 발판 끝에서 몬스터가 떨던 것 고침 + 슬롯 3 되돌림**
  - `EnemyMove.TryTurnBackAtPlatformEdge`: 플레이어를 쫓다(추적 범위 안) 발판 끝에 닿으면 돌아서지 않고 끝에서 플레이어 쪽을 보고 선다(`chasing` + `holdX`). 배회 중이면 예전처럼 돌아선다.
    원인: 추적이 바깥으로, 끝 반전이 안쪽으로 매 프레임 번갈아 방향을 돌렸다. **의도적 편차**(원본도 끝에서 매번 반전). 테스트 `EnemyMove_ChasingAtPlatformEdge_StandsStill_NoJitter`, 적 이동 관련 66/67(실패 1 = 보스 수치, 원래).
  - 슬롯 3(중력 법사 풀세팅)이 살수로 바뀐 건 오늘 플레이 중 **시간 회귀 1번 → 캐릭터 선택에서 살수**가 저장된 것(코드 문제 아님). 사용자 요청으로 슬롯 파일을 프리셋으로 다시 만들었다(이전 파일은 작업 메모 폴더에 백업).

- **2026-11-24 (173)** — **[사용자 세션] 직업 테스트 세팅에서 공용 유물 뺌** — 메카닉으로 플레이하던 사용자 "적들이 갑자기 한 곳에 이끌리다 죽는다(종이새 떼) — 왜 자꾸 이상한 게 들어가냐".
  원인: 직업 테스트 세팅이 유물 48종을 전부 각성으로 넣어 공용 29종이 같이 돌았고, 그 상당수는 마법사·섬영 그림이라 메카닉에선 그림을 빼서 효과만 보였다.
  `SavePresets.BuildClassTest`: 그 직업 전용 유물만 전부 각성. `SaveSlotTests` 기대값 갱신(5/5 통과). 공용 유물의 메카닉 적합성 점검은 따로(사용자 결정 대기).

- **2026-11-24 (172)** — **[사용자 세션] 설치 유물 전류 = 전기 아크(사용자 B안)** — 실제 게임 캡처(`Tests/PlayMode/Perf/InstallerArrivalCapture`, 수동 전용 — 설치 갈래 테스트 세팅으로 2-1에서 X를 실제로 누르며 1/30초 고정으로 카메라를 찍는다)로
  설치 장면을 보여 주니 굵은 노란 선(직접 그린 `RelicLine`, 교차 전류·공성 연결망 각성 색)이 보였다 → 후보 3종(휘는 광선+하얀 번개 / 설치기 전기 아크 / 하얀 번개만)을 같은 장치로 찍어 B 선택.
  `GunnerRelics.ChainFrom`: 앞에서 이 적까지 설치기 전기 아크(`GunnerZap.At`, 승인 I-B) + 적 자리 전기, 한 마리씩 0.06초 간격. 노란·하늘색 직선 없음. 교차 전류·공성 연결망·잔탄 포켓(설치 쪽) 공통.
  - 편집 화면 캡처용 `RelicDelayed.TickForCapture` 추가(실제 게임 캡처로 바꿔 지금은 안 씀). 설치·유물 테스트 60/60 통과.

- **2026-11-24 (171)** — **[사용자 세션] 메카닉 공용 범위 유물 그림 = 퍼지는 하얀 번개(사용자 A안)** — `RelicFx.Circle`: 메카닉이고 따로 띄울 그림이 없으면(다른 직업 그림은 메카닉에서 뺌) 범위 안 적마다 하얀 번개(승인 D, `mechanic/relay_aura`)가
  가운데부터 바깥으로 퍼지며 친다 — 피해도 같이 거리 ÷ 14초 뒤(화면 전체도 끝까지 1초). 등불·유리 서약·종이새 끝·문턱의 시계·정예 사냥종·종언의 종·시간선 재기동·연쇄 세트 2·플레이어 펄스·월하의 별똥 착탄에 한 번에 적용.
  편지(전기 기둥)는 제외(`gunnerZaps: false`). 후보 캡처 `CaptureUiPreview.RunCommonRelicGunnerCandidates`(A / B 가운데 전기 기둥 추가).
  - 테스트 `RelicEffectTests.Circle_Gunner_HitsSpreadOutwardWithZaps`. 전체 631 중 626 통과 — 실패 3 = 보스 수치 2(원래) + 순서 의존 회전베기(164 참고), 2 = 수동 전용.

- **2026-11-24 (170)** — **[사용자 세션] 맵 전체 피해 유물 하향 + 다른 직업 그림은 메카닉에서만 뺌** — 사용자 "맵 전체 피해가 너무 세서 스킬 쓰는 의미가 없다", "공용 유물이 VFX가 안 된 것 같다".
  - GPT와 정한 수치(목표: 화면 전체는 잡몹을 깎아 주는 보조, 혼자서는 거의 못 죽임): 종언의 종 180/220/260% → **40/55/70%**, 간격 40/30/20 → **40/30/25**처치 · 시간선 재기동 150/200% → **80/100%** · 문턱의 시계 40/50/60% → **30/40/50%**.
  - 160·161의 `MageOnly`/`BladeOnly`(그 직업일 때만 그림)가 최종 완성된 **마법사의 공용 유물 그림까지 지웠다**(등불·유리 서약·종이새·문턱의 시계 등) → `RelicFx.HideForGunner`(메카닉일 때만 그림을 뺌)로 바꿔 마법사·섬영은 원래 화면으로.
  - 남은 것: 메카닉의 공용 유물 그림(지금 피해만 있고 그림 없음) — 후보 캡처로 채운다. 설치 갈래 유물 피해 대상 제한(설치망에 맞은 적만)은 사용자 답 대기.

- **2026-11-24 (169)** — **[사용자 세션] 편지 = 메카닉 레이저 전용 유물** — 사용자 "블랙홀·폭발 마법사는 최종 작업까지 끝난 상태, 편지라는 건 레이저만 해당". 공용(`C`, Any) → 메카닉(`G`) 레이저 갈래(`RelicBranch.Laser`).
  예전 공용 편지(작은 표식 + 1초 뒤 마법사 불꽃 폭발)는 지웠다 — 설치 갈래에서 "어디선가 폭발"하던 원인. 유물 수: 공용 30 → **29**, 메카닉 전용 6 → **7**(6/7/6) — `ItemAndGachaTests` 기대값 갱신, `docs/relic-report.md` 갱신.
  - 경험치 구슬 키 이름이 VFX 키 규칙(`<캐릭터>/<효과>`)에 안 맞았다(165에서 전체 테스트를 안 돌려 놓침) → `common/orb_pellet`·`common/orb_comet`·`common/orb_pickup`, 규칙에 공용 `common/` 추가(`VfxTests`).
  - 전체 630 중 625 통과 + 이름 규칙 고친 뒤 관련 81/81 — 남은 실패 2 = 보스 수치(원래 실패), 2 = 수동 전용 건너뜀.

- **2026-11-24 (168)** — **[사용자 세션] 삼각 방전: X 한 번에 하나만 설치** — "한 번 설치할 때 3개 한번에 말고 하나만": X 때 중계기를 더 놓던 효과(`GunnerRelics.ExtraRelays`)를 뺐다. 삼각 방전은 설치 한도 +1/2/3만.
  - 확인 필요: 설치 갈래에서 "어디선가 폭발"하던 건 **편지** — 레이저 갈래만 새 편지(광선 배달·구슬·전기 기둥)이고, 설치 갈래는 예전 편지(작은 표식 + 1초 뒤 마법사 불꽃 폭발 `mage/fire_explosion`)라 중계기와 무관하게 터져 보였다. 어떻게 바꿀지 사용자 결정 대기.
  - 메카닉·유물 테스트 48/48 통과.

- **2026-11-24 (167)** — **[사용자 세션] 메카닉 설치 — 설치하는 순간을 화려·타격감 있게(사용자 D안, GPT와 정함)** — 설치 방식(Z 적중 → 부품 → X로 발밑 설치)·반경·한도·링크·장판은 그대로.
  - 피드백 과정: GPT 1차(부품을 X에서 떼기·층 관통·조준 설치)는 사용자 "스킬 셋은 그대로", 2차(시간당 부품·반경 확대)는 "설치 방식 그대로, 6초마다 부품 안 됨, 범위 말고 화려·타격감 — 설치 순간을 꼬아서" → 3차 아이디어 5개 중 1번 낙하 착탄 + 5번 전력 인입을 캡처(`CaptureUiPreview.RunInstallerPlaceCandidates`)로 보여 D(둘 다) 선택.
  - `GunnerTurret.PlayArrival`: X로 놓으면 위에서 에너지가 떨어져(편지 전기 기둥, 36fps) 0.11초 뒤 꽂힌다 — 그때까지 그림만 숨김(판정은 바로). 꽂히는 순간 **첫 공격 틱을 바로**(맞은 적마다 파란 적중 불꽃) + 화면 흔들림(원본 X 순간 흔들림을 꽂히는 순간으로 옮김).
    이어 링크 거리 안의 기존 설치기마다 머리에서 새 머리로 광선(승인된 연쇄 광선, 번쩍임 없이) → 닿는 순간 **선 위 적에게 피해**(`GunnerSpecConfig.PowerSurgeDamageMult` = 링크 장판 한 틱의 2배, 1층 0.70·3층 0.90·5층 1.10배, 설치 시그니처) + 새 머리 번쩍. 삼각 방전의 추가 중계기도 같은 연출(흔들림만 한 번).
    > **의도적 편차 — 원본엔 설치 순간 피해가 없다**(첫 틱 즉시·전력 인입 광선 피해, 사용자 "광선이 공격처럼 보이면 공격으로 만들어").
  - 테스트 `GunnerSkillTreeTests.Turret_Arrival_HitsAtOnce_AndPowerBeamDamagesEnemyOnTheLine`. 메카닉 관련 77/77 통과.
  - 다음: 부품 Z 적중 10→5회로 줄일지(사용자 "바뀔 수는 있다"), 유물 쪽 3번 장판 완성 대방전·4번 과부하 퇴장(·2번 링크 방전)로 설치 유물 3종 다시 짜기, 설치기 몸체·유물 전류선 그림(직접 그린 것) 교체.

- **2026-11-24 (166)** — **[사용자 세션] 편지 전기 기둥의 물결 번개 지움(사용자 (가)안, GPT와 정함)** — "지금 느낌은 좋은데 번개 모양이 싫다".
  `VfxPackImporter.StripWarpWaves`: scifi_warp_003의 5번 장(0부터)부터 나오는 꼬불꼬불한 번개만 지우고 떨어지는 기둥·물보라·진파랑 고리는 남긴다(팔레트가 같아 색으로 못 나눔 → 장마다 남길 영역 + 4픽셀 미만 조각 정리 + 9장부터 가장 큰 덩어리(고리)만).
  새로 그린 픽셀 없음. 가져오기(배치)로 만든 결과가 Python 시험본과 12장 모두 픽셀까지 같음을 확인. 후보 (나) 뾰족 번개(lightning_burst_002) 합성은 미선택.
  - 다른 폴더(clone)는 `ChronoSavior/VFX 팩 가져오기`를 다시 돌려야 반영(이 작업 폴더엔 반영해 둠).

- **2026-11-24 (167)** — **[사용자 세션] 여신상 잡기 — 손에 들린 모습 — `boss-level`**.
  - 사용자: "잡기인데 캐릭터가 끌려가서 여신상 앞에 서 있기만 하고 손에 들려 있지 않다". 원인: 예전 끌어당기기는 높이를 그대로 두고 보스 앞 0.7유닛 땅(`GrabAnchorOffset`)으로 x만 옮겼다 — 그림의 주먹 자리와 무관.
  - **`BrokenGoddessBoss`**: 잡기 그림(100×64)에서 주먹 가운데를 재서 `GrabReachHand`(앞 30px·아래 13px, 그림 4·5번)·`GrabHeldHand`(앞 7px·위 7px, 그림 6·7번), 1px = `GrabArtPixel`(1.5/64). `HandPoint(보스 위치, 방향, 손)`(맵 안으로 자름). `PullPoint`: 끌어당기기 앞 2/3 처음 자리→뻗은 주먹, 마지막 1/3 뻗은 주먹→들어 올린 주먹(위로 0.15 휘는 길) — 그림이 바뀌는 3등분과 맞춤. `HoldGrabbed`는 들어 올린 주먹 + 좌우 버둥댐 `GrabHoldShake` 0.02. `GrabHoldTime` 0.2→0.4→**0.8**(사용자 "붙잡아두는 시간을 0.8초로"). `GrabAnchorOffset`·`grabStartX/grabHeldY/grabAnchorX` 삭제(→ `grabStart`). 돌진 잡기도 같은 `TryGrab`이라 같이 바뀜.
  - 테스트: `BrokenGoddessBossTests.Grab_SuccessPullsAndDamagesOncePercentOfMaxHp`에 붙잡아둠 동안 들어 올린 주먹 자리(x는 버둥댐 허용)·보스 가운데보다 위·여신상 정렬 확인 추가. `HANDOFF.md` 3차 조정 표.
  - 이어서 사용자: "손 위로 캐릭터 머리가 다 보이게, 보이는 건 여신상 손이 우선 — 손과 머리만 보이게". 손 위치를 **주먹 윗변 + 캐릭터 턱 높이**(`GrabChinBelowPivot` 5/128 — 캐릭터 그림 32×48에서 기준점 16px·턱 ≈21px)로: 뻗은 주먹 앞 30·아래 8px, 들어 올린 주먹 앞 7·위 12px(+턱). 들어 올린 주먹 ≈10×10px(0.23유닛)이라 턱 아래 몸(0.22 높이·0.23 폭)이 거의 꼭 가려진다. 잡는 동안(끌어당기기·붙잡아둠) 여신상 몸 `sortingOrder` +`GrabFrontOrder`(2) — 캐릭터(0)·피격 깜빡임(+1) 앞, `ReleaseGrabbedTarget`에서 원래대로(보스 피격 깜빡임은 몸 정렬+1을 매번 다시 읽어 같이 따라간다). 버둥댐 0.02→0.01. 테스트에 정렬 2 → 놓은 뒤 0 확인 추가.
  - 손 확인할 것: 머리가 주먹 위로 딱 맞게 나오는지(캐릭터마다 턱 높이가 조금 다를 수 있음 — 그림 기준점이 같으니 대체로 맞을 것), 몸이 주먹 아래·옆으로 삐져나오는지.
  - **검증(2026-11-24)**: Unity를 못 돌려 **미검증** — 사용자 에디터에서 PlayMode 전체(예상 652 통과 / 실패 3) → 2지역 보스 잡기 눈으로 확인.
- **2026-11-24 (166)** — **[사용자 세션] 보스 강화 2차 조정(플레이 피드백) — `boss-level`**.
  - 사용자: "1지역은 낙하 직전까지 쫓아와 피하기 어렵다 → 0.5초 전쯤 추적 멈춤 / 돌던지기는 너무 쉽다 → 보스 근처에 개수를 늘려 시간차로 생성·발사 / 2지역은 사거리 끝자락에서 공격해 피하기 쉽다 → 안쪽에 있어야 공격 / 휘두르기·잡기 반복이라 예측이 쉽다 → 변주". 질문으로 확정: 돌 3개·0.4초(분노 5개, 돌마다 10%), 시작 거리 60%, 변주 = 연계 공격 + 같은 패턴 연속 허용.
  - **`BlobLordBoss`**: `LockBeforeImpact` 0.3→**0.5**. 투척을 **연속 투척**으로 — `ThrowPrep` 뒤 `ThrowWarn` 상태가 투척 전체(길이 (n−1)×0.4+0.6): 돌 i는 i×`VolleyInterval`에 보스 둘레(`StonePosition`, 가로 `VolleySpread` 0.55)에 생겨 그 순간 플레이어 발밑(근거리 보정 포함)을 노리고 경고·경로 선을 띄운 뒤 `ThrowWarn`초에 날아감(유도 없음). `VolleyCount` 3 · `VolleyCountEnraged` 5 · `BoulderDamagePct` 0.14→**0.10**. 0번 돌은 프리팹의 `heldBoulder`·`throwPathLine`·`throwWarning`, 나머지는 `Awake`에서 복제(`BuildVolleyParts`). 공개 `VolleySize`, `ThrowTarget`은 첫 돌 끝점. 옛 `BeginThrowWarn`/`Throw`/`ShowHeld`는 `BeginVolley`/`UpdateVolley`/`AimStone`/`ThrowStone`/`ShowHeldStone`/`HideVolley`로.
  - **`BrokenGoddessBoss`**: `EngageRatio` 0.6 — `GrabEngage`·`SweepEngage` 1.8 안이어야 시작, 접근은 그 거리까지(판정 3은 그대로, 돌진은 여전히 3~8) · `MaxConsecutive` 1→**2** · **연계 공격** `TryComboGrab`: 휘두르기 판정이 끝날 때 `ComboChance` 0.4(테스트용 `ComboChanceRuntime`)로 후딜 없이 잡기(`ComboGrabPrep` 0.25 — `GrabPrep`이 이제 `stateDur`로 끝을 본다), 잡기 쿨이 돌았고 사거리 3 안일 때만.
  - 테스트: `BlobLordBossTests` 투척 둘 갱신(서 있는 대상은 돌 3개 다 맞음 / 첫 돌만 유도 없음 확인) + 새 2(3개 시간차·보스 근처 출발 / 분노 5개) · `BrokenGoddessBossTests` 휘두르기 테스트에 연계 0 + 새 2(시작 거리 안까지 걸어 들어옴 / 연계 휘두르기→잡기) · `CreationOwnershipTests`(덩어리 지배자 생성 이유 갱신) · `HANDOFF.md` 2차 조정 표.
  - **검증(2026-11-24)**: 이 세션은 Unity를 못 돌려 **미검증** — 사용자 에디터에서 PlayMode 전체(예상 652 통과 / 실패 3 — 기존 2 + 마법사 타이밍) → 1·2지역 보스전 손 확인.
- **2026-11-24 (165)** — **[사용자 세션] 1·2지역 보스 강화 — 브랜치 `boss-level`**(새 PC의 클론 `D:\그냥 과제 파일들\yokai_unity-main\yokai_unity`에서 작업, 원래 데스크탑으로 옮길 예정).
  - 사용자 결정(2026-11-24, 질문 3번으로 확정): 대상 = 1지역 덩어리 지배자·2지역 부서진 여신상, 방향 = "너무 쉽다 → 강화", 패턴은 제안을 받아 고름.
  - **1지역 `BlobLordBoss`**: ① 몸통 접촉 피해 = 대상 최대 체력 `ContactDamagePct` 8%(공중에 뜬 동안 0) — `EnemyMove.TryAttack`이 `attackPower × 배수`를 주므로 배수를 `최대 체력×8%÷attackPower`로 돌려준다(예전엔 늘 0). ② 체력 `EnrageRatio` 50% 이하에서 추적 점프 강하가 **연속 점프 강하 3번**(`ChainJumps`) — 사이 `ChainGap` 0.35초(땅, 맞는다)·추적 `ChainTrack` 0.6초·1·2번째 착지 `ChainImpactDamagePct` 12%·마지막 20%·후딜은 마지막 뒤에만. 새 상태 `State.ChainGap`, 공개 `IsEnraged`·`JumpsLeft`.
  - **2지역 `BrokenGoddessBoss`**: 접촉 피해는 그대로 없음, 대신 ① 접근 `ApproachSpeed` 1.35(공통 보스 0.9의 1.5배) ② 준비 ×0.8(잡기 0.6→0.48·휘두르기 0.5→0.4)·후딜 ×0.7(1.2→0.84·1.0→0.7)·쿨 ×0.75(5→3.75·4→3), 경고 시간은 그대로(피할 수는 있게). ③ 새 패턴 **돌진 잡기**(`Pattern.DashGrab`, 상태 `DashPrep/DashWarn/DashRun/DashRecover`): 거리 3~8이면 방향 고정 0.5 → 바닥 직선 경고 0.5 → 초당 8로 최대 6 미끄러짐 → 몸 앞 1유닛 안이면 기존 잡기(끌어당김·붙잡아 둠·피해 20%) → 빗나가면 후딜 1.2, 쿨 6. 그림은 잡기 그림을 빌린다(준비 0·경고 1·돌진 2).
  - 파일: `Enemies/BlobLordBoss.cs` · `Enemies/BrokenGoddessBoss.cs` · 테스트 `BlobLordBossTests`(+3: 접촉 % / 분노 3연속 / 평소 1번, 기존 "접촉 0" 검사를 "땅에선 접촉 피해 있음"으로) · `BrokenGoddessBossTests`(+3: 접근 속도 / 돌진 잡기 성공 / 돌진 잡기 회피) · `HANDOFF.md`(새 스프린트 절) · `CLAUDE.md`(지금 상태).
  - **1차 검증(2026-11-24, 사용자 에디터 — 새 PC)**: 실패 6건. 내 변경 탓 3건 → 고침:
    `Jump_ImpactHitsOnceForPercentOfMaxHp`(1 기대, 3 — 이제 땅에선 몸통 접촉 피해가 있어 무적 없는 가짜 대상에 착지 뒤 접촉이 쌓였다 → 착지 순간(`Impacted`)의 값으로 내려찍기 몫만 센다) ·
    `Approach_IsFasterThanCommonBoss`(1.35±0.2 기대, 1.14 — 바닥 마찰·출발 프레임 → 상수 1.35 확인 + 실제 걸음은 0.2초 뒤부터 재서 공통 보스 ×1.2보다 빠른지만) ·
    `DashGrab_FromMidRange…`(경고 검사 — 이 테스트의 보스는 프리팹 없이 세워 경고 프리팹이 없다 → 그 검사만 뺌).
    나머지 3건은 이번 변경과 무관: `Catalog_Region1…`(800 vs 932)·`Relic_Layout…`(55% vs 70%)는 `main`에서 넘어온 기존 실패, `Mage_LocksWhileChargingAndFirePose_ThenReleases`(발사 자세 0.1초를 한 프레임 뒤에 보는 테스트 — 프레임이 0.1초보다 길면 실패, 새 PC 첫 실행 렉으로 보임 → "확인 필요"). 반대로 기존 실패였던 `BossAndShrine…`는 이번엔 안 나왔다.
  - **2차 검증(2026-11-24, 사용자 에디터)**: PlayMode **648 통과 / 3 실패 / 0 건너뜀** — 실패는 기존 2건 + 마법사 잠금 테스트(타이밍, "확인 필요"). 이어서 플레이 피드백 → 로그 (166).
