# 진행 상황

> 새 세션은 `CLAUDE.md`(규칙) 다음에 이 파일을 읽는다. 재개에 필요한 사실이 바뀔 때 갱신한다.
> 2026-12-08 정리: 옛 "지금 상태"·"다음 할 일"·"확인 필요"와 2026-11-23 이전 로그는 [`docs/log-archive.md`](docs/log-archive.md)로 옮겼다.

## 지금 상태 (2026-12-09)

- **게임 한 바퀴가 돈다** — 타이틀 → 로비(7탭) → 챕터·스테이지 선택 → 사냥 → 결과 → 로비. 챕터 보스 → 다음 챕터, 시간 회귀 → 시간의 파편 → 유물 뽑기.
  캐릭터 3종(마법사·메카닉·살수), 각자 두 갈래 1~5층. 챕터 5 × (스테이지 5 + 보스) 구조는 [`docs/chapter-stage-spec.md`](docs/chapter-stage-spec.md).
- **지금 작업: 렉 최적화**(2026-12-09 사용자 지시 — 항목마다 고치고 GPT 검사). 원인 지도 [`docs/performance/lag-causes.md`](docs/performance/lag-causes.md), 위험 지점 47개 [`docs/performance/lag-audit.md`](docs/performance/lag-audit.md)(번호순으로 진행, 처리한 항목은 ✅). 살수 VFX 축 작업([`HANDOFF.md`](HANDOFF.md), 축 1~3 끝·다음 축 4)은 그 뒤.
- **브랜치**: `feature/relics`(유물 작업 + 살수 VFX 축 1~3). `origin/main` 위에 있고 아직 `main`에 안 올렸다(푸시도 안 함).
- **테스트**: 전체 PlayMode 703 중 700 통과(2026-12-08, `feature/relics`) — 실패 3건은 아래 "확인 필요"의 알려진 실패.
- 조작: ←/→ 이동 · C 점프 · ↓ 발판 아래로 · Z 공격 · X 전문화 스킬 · ESC 일시정지. 에디터 Play는 어느 씬을 열어 두든 `00_Persistent`부터 시작한다.

## 다음 할 일

1. 렉 최적화 — `docs/performance/lag-audit.md` 다음 번호부터(코드로 고칠 것은 끝. 40~43은 사냥터 영상 비교 뒤 사용자 결정 — 41만 반영. 35·38·39·44는 빌드 프로파일 대기).
2. 살수 VFX 축 4 — 칼날폭풍 단계(`HANDOFF.md` 절차대로: 캡처 → GPT 진단 → 인게임 후보 3개 → 사용자 선택 → 정식 구현).
3. `feature/relics` → `main` 병합(사용자 OK를 받고).
4. 병합된 브랜치 정리(지울 목록을 사용자에게 확인받고).
5. (별도 과제, 시기 미정) 맵을 Tilemap·프리팹으로 옮길지 검토 — 지금은 씬에 발판 콜라이더를 두고 `World/StageVisuals`가 실행 중에 타일을 한 장씩 만들어 깐다(에디터에서 맵 모양을 보며 고칠 수 없다).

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

- **2026-12-09 (196)** — **[사용자 세션] 렉 최적화 시작 — 조사 문서 + 1·2번**. 렉 원인 조사 4차(1~3차 GPT, 4차 Claude)를 `docs/performance/`에 정리(`lag-causes.md` 원인 지도, `research-rounds.md` 원문, `lag-audit.md` 우리 코드 위험 지점 47개).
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

- **2026-12-08 (195)** — **[사용자 세션] 인수인계 문서 정리 — 원본 HTML 제거·규칙 간소화**(사용자 "원본 필요없어 이제", 나머지는 Claude·GPT 합의안대로). `reference/project_test.html`·`docs/original-parity.md` 삭제(읽는 코드 없음 확인, 코드 주석의 줄 인용은 옛 출처로 둠). `CLAUDE.md` 292→101줄: 원본 기준 규칙 삭제, 커밋은 작업 단위·PROGRESS는 재개 사실이 바뀔 때만, 브랜치는 동시 작업·씬/공용 프리팹·큰 구조 변경일 때만(병합되면 삭제), 분업 양식 간소화, 끝난 일의 지시·사고 경위 삭제, 정렬 순서 표는 `docs/render-order.md`로. `HANDOFF.md`는 보스 강화 + (이전) 절을 `docs/sprints/10-boss-level.md`로 옮기고 지금 작업(살수 VFX 축)으로 새로 씀. `PROGRESS.md` 3145→약 230줄: 지금 상태·다음 할 일·확인 필요를 현재 사실로 다시 쓰고, 옛 상태 절과 11-23 이전 로그는 `docs/log-archive.md`로. `AGENTS.md`·`docs/worksplit.md`도 맞춤. 코드 변경 없음.
- **2026-12-08 (194)** — **[사용자 세션] 살수 VFX 축3 '집중 단계' — 정지·파열·베이퍼 콘·돌진 자세(16~21차 후보 비교, 사용자 "이걸로 가자")**. 후보는 테스트 사본에서 인게임으로 찍어 고르고(보드 `살수_축3_집중단계_16차…21차.html`), GPT와 도트 규격을 정했다.
  - 판정(`BladeCombat`, 사용자 수정 허용): 칼선(궤적) 위 몹은 **정지**(`Core/IStasisable` — `EnemyMove`가 구현: 이동·넉백·물리 멈춤, `EnemySkinAnimator`는 그림 고정, 보스·`ICrowdControlImmune`·스폰 보호 몹은 제외). 4층+ **파열 때 정지 몹은 회전베기 7회분(공격력×0.42×속도 배율×7)을 한 번** 맞고 풀린다, 죽으면 `StasisShattered`. **집중 돌진 중엔 Z(평타)가 막힌다.** 정지 몹은 피격 흰 번쩍임을 안 한다(`EnemyHealth`).
  - 그림(새 `Characters/BladeFocusVfx` — `BladeVfx`가 가지고 매 프레임 부름, 즉시 그리기 풀): 칼선(흰 선+어두운 테두리, 층마다 굵기) · 파열(칼선이 부풀고 → 순백 섬광 → 쐐기 조각이 튀며 사라짐, 칼끝 네모 없음) · 정지 몹 처치 흰 폭발(흰 실루엣→십자 섬광→맥동+8마디 고리→조각) · **베이퍼 콘**(같은 방향 전속 0.35초 뒤 0.2초에 걸쳐, 몸 앞 16도트, 달린 시간에 따라 약·중·강, 돌아서거나 감속하면 바로 꺼짐) · **돌진 자세 B**(달리기 대신 공격 그림, 적을 지나칠 때 그림 4→5→6 + 붉은 칼자국 시트 + 히트스톱 1프레임·흔들림 1px, 지나친 몹 흰 번쩍임은 집중 한 번에 몹마다 한 번). 자세는 `CharacterFlipbook.FrameOverride`로 넣는다(LateUpdate 순서 문제 없음).
  - 뺀 것(사용자): 하트비트·펄스 고리, 옛 집중 파란 잔상·속도선·궤적 점·흰 잔상 파열. `BladeVfx`는 칼날폭풍 잔상만 남았다.
  - 시트 두 장은 우리가 만든 그림이라 git 안: `Assets/Resources/Art/Effects/Blade/blade_vapor_cone.png`(72×36 × 6 × 3단계)·`blade_slash_mark.png`(32×18 × 13). `PixelArtImporter`가 `Art/Effects/`도 도트 설정으로 가져온다. **칸 자르기는 `sprite.rect`로** — `textureRect`는 투명 여백을 잘라 베이퍼가 18칸이 아니라 10칸이 돼 콘이 안 나왔다(인게임 캡처에서 발견, `BladeFocusTests.Sheets_SliceIntoAllFrames…`가 막는다).
  - > **의도적 편차 —** 원본(`project_test.html`) 섬영 집중엔 없는 것: 칼선 위 몹 정지(보스 제외), 4층+ 파열 때 정지 몹 회전베기 7회분 피해 후 해제, 집중 돌진 중 Z 막힘(2026-12-08 사용자 결정, VFX 축3에서 GPT와 합의한 손맛 개선).
  - 테스트: 새 `BladeFocusTests` 5개(정지·보스 면역·7배 피해·해제 / 처치 폭발 / 베이퍼 켜짐·꺼짐 / 돌진 자세·칼자국·번쩍임 한 번 / 시트 칸 수), `MechanicAssassinVfxTests`의 하트비트·잔상·궤적 점 테스트를 새 동작으로 교체, `CreationOwnershipTests`에 `BladeFocusVfx`. 전체 PlayMode 703 중 700 통과 — 실패 3건은 (192)와 같은 기존 실패. 시트 자르기 수정 뒤 관련 묶음(BladeFocus·MechanicAssassinVfx·CreationOwnership·OriginalFidelity) 32/32. 인게임 캡처(테스트 사본 `TmpBladeVfxCapture.WF`, 후보 없이 정식 코드만)로 확인.
  - 다음 축: 4 칼날폭풍 단계 → 5 두 갈래 문법 → 6 대비·밀도. 정리할 것: 쓰지 않게 된 `VfxKeys.AssassinHeartbeat` 가져오기 항목.
- **2026-12-08 (193)** — **[사용자 세션] 살수 VFX 축2 '적중·연속 베기 피드백' — 적중 스파크(A안, 사용자 선택)**. 후보 3개(GPT 제안: A 미니 스파크·B 몹 위 베기 자국·C 무리 머리 위 펄스 선)를 사본에 넣어 촬영 — 1차(8~14px·0.1초 안팎)는 사용자 "셋 다 잘 안 보인다"로 약 2배로 키워 다시 찍음 → GPT·Claude A 추천(18px는 연타 때 뭉쳐 사이 값). `BladeSlashVfx`: `CombatEvents.EnemyDamaged`로 맞은 몹(맞은 순간 몸통 가운데)을 모아 두고 `LateUpdate`에서 이번 프레임에 벴으면(쿨다운이 다시 참) 몹마다 `assassin/burst_spark` 15px·0.13초(60%부터 흐려짐)를 붙인다 — 같은 몹엔 하나만(다시 맞으면 새로 시작), 넉백으로 밀려도 따라감, 베지 않은 프레임의 피해·집중·칼날폭풍 중엔 안 나옴. 새 컴포넌트 없이 기존 베기 효과에 넣어 씬은 안 건드림. 테스트 `BladeSlashVfxTests.SwingHit_PutsOneSparkPerEnemy_OnlyOnSwingFrames`. 전체 PlayMode 772 통과 · 실패 3건은 (192)와 같은 기존 실패. 보드 `살수_축2_적중피드백.html`. 다음 축: 집중 단계 성장.
- **2026-12-08 (192)** — **[사용자 세션] 살수 VFX 축1 '속도와 이동 궤적' — 연속 초승달(B안, 사용자 선택)**. 빌드별 VFX 절차(기준 7상태 캡처 → GPT 진단·축 순서 → 인게임 후보 3개 A 잔영 행렬·B 연속 초승달·C 지면 스침선 → GPT 비평 B 추천 → 사용자 B). `BladeSlashVfx`: 갈래 없는 기본 상태에서 휘두를 때마다 그 자리에 베기 가운데 프레임을 작게(0.75→0.64배, 연청 0.55→0) 0.25초 남기고(따라오지 않음), 지금 베기는 1.25배(`CurrentScaleMul` — 도트 배율 2×1.25라 정수 배율이 아님, 도트 정리 때 다시 볼 것). 집중·칼날폭풍 중엔 그쪽 효과가 있어 꺼짐. 테스트 `BladeSlashVfxTests.Swing_LeavesStampBehind_ThatStaysPut_ThenFades`. 다음 축: 적중·연속 베기 피드백 → 집중 단계 → 폭풍 단계 → 두 갈래 문법 → 검은 바탕 정리(보드 `살수_VFX_진단.html`). 전체 PlayMode: 실패 3건은 이 변경 전에도 실패(보스 수치 `BlobLordBossTests.Catalog…`·`GameBootTests.BossAndShrine…`, `VfxTests.InstalledFrames…` mage/dash_breath 팩 재가져오기 필요), `BladeCombatTests.SpinAttack…`는 전체 실행에서만 한 번 실패·단독 재실행 통과(순서 의존 의심).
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
