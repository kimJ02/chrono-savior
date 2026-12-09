# 진행 상황

> 새 세션은 이 파일부터 읽고 이어서 작업할 것. 작업할 때마다 여기를 갱신한다.


## 지금 상태 (2026-11-05)

> **지금(2026-11-24~) — 1·2지역 보스 강화 스프린트, 브랜치 `boss-level`**(사용자 "보스가 너무 쉽다"). 범위·수치는 [`HANDOFF.md`](HANDOFF.md) 맨 위, 기록은 로그 (165).
> **`main` 병합 완료(2026-12-08, 로그 (206)) — 들판 타일·섬 발판·배경 4레이어·2지역 폐허 그림 (204) + 결과창 막대 (205).**
> **그 전 병합(2026-12-08, 로그 (203)) — 몹 피해 숫자**(기획자 요청, 로그 (192)~(195)) + 무기 수치 에셋 (200) + HUD 토벌 글씨 (201) + 드라이브 UI 그림 (202): 맞으면 머리 위에 피해 숫자(일반·치명타·화상 틱), 죽으면 영혼 입자 + 몸이 0.4초 동안 흐려짐, 플레이어 근처에서 돌아서기 전 0.35초 지연(좌우로 떨지 않고 크게 왔다 갔다), 비행 몹 추적 높이를 원본대로(0.065 낮게).
> 1지역 덩어리 지배자: 몸통 접촉 피해(최대 체력 8%) + 체력 50% 이하 연속 점프 강하 3번 + 착지 0.5초 전 고정 + 조약돌 연속 투척(3개·분노 5개). 2지역 부서진 여신상: 접촉 피해 없이 더 빠르게(접근 1.5배·템포) + 돌진 잡기 + 사거리 60% 안에서 공격 + 연계(휘두르기→잡기)·같은 패턴 2연속.

> **최종 목표가 바뀌었다(2026-09-30)**: 원본을 그대로 옮기는 게 아니라, **원본을 기준으로 팀 회의에서 정한 개선을 반영한다.**
> 기본값은 여전히 원본 동작이고, 원본과 다른 점을 발견하면 사용자에게 짚는다(`CLAUDE.md` 작업 규칙 첫 항목).

**지금은 구조 정리 스프린트(2026-11-04~, [`HANDOFF.md`](HANDOFF.md))** — 성능이 아니라 '처음부터 깔끔한 코드·씬 구조'(교수님 리뷰 기준).
게임 이름 Chrono Savior(네임스페이스 `ChronoSavior.*`), 씬 분할 1차 ✅(상주 `00_Persistent` + 전투 `20_Combat`), **2차 단계 0(세이브 교체 경계)·1(`CombatDirector`)·2a(캐릭터·몬스터 그림을 데이터로)·2b(연결 규칙·`WorldView`)·3(`10_Lobby` 분리 + 씬 전환 — 씬 3개, 월드는 `GameFlow`가 불러오고 내림)·4(마감 — 전환 중 화면 입력 잠금·로비 timeScale 0 유지·상태 소유권 검사·정리·캡처 도구) ✅ — 씬 분할 끝** —
**정리 순서 2(생성 책임) ✅**(2026-11-06 — 부품은 씬에, 몹 종류·전투 물체는 프리팹, 생성 담당 목록 `CreationOwnershipTests`). **정리 순서 3.5(에셋 교체 경계) ✅**(2026-11-06 — `docs/asset-swap-points.md`·`docs/pixel-standard.md`). **정리 순서 4(상태 소유권) ✅**(2026-11-06 — `docs/state-ownership.md`, 프로필 쓰기는 의미 있는 메서드로, 왕복 수명 테스트). **정리 순서 5(책임별 분리) ✅**(2026-11-07 — 스포너에서 몹 완성·처치 보상·스폰 자리를, HUD에서 미니맵을 떼어 냄, `BladeCombat`은 구역 정리). PlayMode 485/485. 구조 정리 1~5 끝 — 남은 건 VFX가 오면 도트 재작업(`HANDOFF.md` 순서 5). 아래 "게임 한 바퀴"는 10/24까지의 기능 현황이다.

**게임 한 바퀴가 전부 돈다.** 전투 코어 · 마법사 5차 스킬트리 · **메카닉 5층 스킬트리(신규)** · 섬영 0차 ·
몬스터 7종 · 성소 · 보스 · 런 사이클 · 로비 7탭 · 세이브 · 전투 배수 체인 · 경험치 구슬 · 지역 진행 ·
시간 회귀 · 아이템/가챠 · 업적 · 전투 HUD 스킬 슬롯까지 `main`에 병합·검증 완료(`main` 기준 PlayMode 256/256).
**2026-09-30 병합: `feature/gunner-tiers`** — 메카닉 스킬트리(로비에서 습득까지) + 플레이어 크기 0.5·공격 높이 발 기준
+ 캐릭터 선택이 프로필과 어긋나던 버그·보스 격파가 다음 사냥에 새던 버그 수정 + 메카닉 테스트용 에디터 메뉴
+ 전투 HUD 스킬 슬롯(Z·X·C 쿨다운, Figma 그림) + 문서를 노션 일정표 기준으로 정리(아래 로그 09-28 (5)~09-30 (2)).
**2026-10-14 병합 → `main`**: 섬영 집중·칼날폭풍 1~5층 + 캐릭터·고블린·박쥐 아트(팀원) + 캐릭터별 레벨·경험치·SP·
SP +1 테스트 버튼·마법사 버그 5건·경험치 넘침 멈춤·대붕괴 폭발 고리(나) + 로비 섬영 전문화 탭·섬영 업적(나, 병합 때). 로그 10-14 (1).
**2026-10-24 병합 → `main`**: Figma 1스테이지 화면 1단계 — C안 카메라(960×540px를 정수배로, Y도 따라감) + 배경·땅·발판·캐릭터·
보스 포탈(1.5배) Figma 원본 그림 + 타격감 원본 값(공격별 히트스톱·피격 플래시 버그·화면 흔들림·붉어짐·무적 깜빡임) +
실제 맵 발판 검사·캐릭터 발 높이(나). `main` 기준 PlayMode 357/357. 로그 10-24 (1)~(3).
(드루이드는 기획에서 제외되어 앞으로도 안 만든다.)

**성장 고리가 닫혔다**: 사냥 → 지역 100마리 토벌 → 보스 → 다음 지역 → (지수 입장료 벽) →
**시간 회귀** → 시간의 파편 → **뽑기** → 아이템(영구) → 더 깊은 지역.

`Assets/Scenes/00_Persistent.unity`(또는 `20_Combat`)를 열고 Play하면 **타이틀**부터 시작한다 — 에디터 Play는 어느 씬을 열어 두든
`00_Persistent`부터(`Editor/PlayFromPersistent`). 타이틀 → 새 원정(세이브 삭제)/불러오기 → 로비.

- **로비 탭 7개** — 캐릭터 선택 / 스테이지 / 강화 / 전문화 / 시간 회귀 / 기원 / 업적.
- **사냥 중** — ←/→ 이동, **C** 점프(원본은 C+Space지만 **의도적 편차로 C만**), **↓** 발판 관통 낙하,
  **Z** 공격, **X** 전문화 스킬(빌드를 1층 이상 찍어야 나간다). **ESC**로 일시정지 → 로비.
- 90초가 끝나거나 죽으면 결과 화면 → 로비. **진행은 저장된다**(타이틀 "새 원정"이 지운다).
- **전투 배수가 붙는다** — 콤보(피해 +1.2%/콤보) · 살기(+0.8%/처치) · 연쇄 처치 골드 보너스.
  **내 레벨이 몹보다 낮으면 레벨당 -5%**(하한 25%, 보스는 50%)라 상위 지역은 강화만으로 안 뚫린다.

몹은 3.6초마다 웨이브 스폰되고, **지역별 해금표**(원본 `rollSpawnType`)에 따라 종류가 정해진다 —
1지역은 박쥐·고블린만, 지역이 오르면 멧돼지→해골 궁수→슬라임이 차례로 추가되고 2지역부터 오우거도 섞인다.
8% 확률로 **엘리트**(체력×4·피해×1.5·크기×1.35·보상×5)가 섞인다.

### 다음 할 일

**몹 때리는 판정 값 정하기(2026-12-08, 로그 (198))** — `EnemyData.contactSize`가 전부 0(= 예전 몸 원)이다. 사용자가 플레이해 보고 종류별 상자 크기를 정하면 `Assets/Data/Enemies/*.asset`에 넣는다.

**맵 프리팹 2단계(2026-12-08 제안, 사용자 결정 대기)** — 지금은 발판 좌표가 맵 프리팹과 `World/FieldLayout` 숫자 표 두 곳에 있다(`MapPrefabTests`가 일치를 본다).
프리팹을 유일한 원본으로 만들려면 `FieldLayout.Platforms`를 읽는 14곳(스폰·착지·카메라·미니맵 등)이 불러온 맵에서 읽게 바꾸고, 지역마다 맵 프리팹을 고를 수 있게 한다.
`feature/damage-numbers`가 `main`에 병합됐으니(2026-12-08 (203)) 이제 착수 가능. 로그 (197).

**바로 다음(2026-11-18) — 아래 로그 (123)~(126) 다섯 가지를 에디터에서 직접 눈으로 확인할 것** — 이 세션은 디바이스
브리지로 파일만 썼을 뿐 Unity 에디터를 못 열어서 다섯 다 실제로 돌려본 적이 없다:
1. ~~`ChronoSavior/캐릭터 애니메이션 만들기` 메뉴를 돌려서 `Charge` 상태가 재생성 후에도 살아있는지~~ →
   **더는 할 일 아님**(2026-11-18 병합으로 확인) — 그 메뉴·Animator 자체가 로그 (132)에서 삭제되고
   코드 플립북(`ChronoSavior/캐릭터 애니메이션 연결`)으로 통째로 바뀌었다.
2. 1스테이지 전투 배경(새 합성 그림)이 실제 플레이 화면에서 **상하 범위·좌우 팬 느낌이 어색하지 않은지**
   — `backgroundGrassYPx`(340)·`backgroundTopPx`(0)는 계산으로 추정한 값이라 에디터로 확인 전엔 확정이 아니다.
3. **카메라 상하 프레이밍 보간 수정**((124)) — PlayMode 전체(특히 `StageVisualsTests.cs`)가 통과하는지,
   그리고 1층·맨 위 발판에서 실제로 플레이해보고 체감이 맞는지. 커밋 직후 `LobbyWorld.cs`의 참조 누락을
   컴파일 에러로 잡은 적이 있어 — 컴파일 자체는 전수 검색으로 재확인했지만 실행/플레이 확인은 아직 없음.
4. **발판 옆 공중 뜨는 버그 수정**((125), `PlatformEffector2D.surfaceArc` 180→120) — **에디터를 열어서
   가장 먼저 `20_Combat.unity`가 깨짐 없이 로드되는지부터 확인할 것**(씬 파일을 에디터 없이 텍스트로
   직접 고쳤다). 로드가 되면 발판 옆에 점프해서 붙어보고 실제로 떨어지는지 확인.
5. **로비 점프 추가**((126)) — 로비에서 C를 누르면 캐릭터가 떴다가 내려오는지, JumpFall 애니메이션이
   자연스러운지, 건물 진입(F/↑)이 점프 중에도 그대로 되는지.
6. ~~(127) `main`에 새로 깨진 테스트 4개 확인~~ → **2026-11-18 병합으로 해결 확인** — 그 뒤 애니메이션이
   Animator → 코드 플립북으로 통째로 바뀌면서(로그 (132)) 깨졌던 `CreationOwnershipTests`·`GameBootTests`·
   `LobbySceneTests`가 다시 "그 캐릭터 자세 묶음을 입었나"로 바뀌어 통과한다고 로그 (133)·(134)에 적혀
   있다(전체 566/566). 이 세션은 에디터로 직접 돌려본 적은 없으니 다음에 에디터 열면 그 숫자만 한 번 더 확인.
7. **(135, 신규) 2지역 보스 "부서진 여신상" — 코드·프리팹·카탈로그 등록 전부 끝났고 에디터 확인만 남았다** —
   아래 로그 (135)와 "2026-11-18 추가 3" 전체 참고. ① **2026-11-18 사용자가 실제로 돌려서 6개 실패를 찾아줬고
   (CreationOwnershipTests 1 + BrokenGoddessBossTests 5, 둘 다 원인 파악·수정 완료) 사용자가 재실행해 "오류없이
   잘되네"로 확인함** — 전체 재실행 숫자(몇/몇)는 다음에 에디터 연 사람이 한 번 더 적어둘 것.
   ② ~~프리팹 `Enemy_BrokenGoddess` 생성~~ → **2026-11-18 완료** — `Enemy_BlobLord.prefab`(1지역 보스)의
   PrefabInstance YAML 구조를 그대로 본떠 `Enemy_Base.prefab` 변형으로 손으로 작성(`m_Name`·`isBoss=1` 오버라이드 +
   `BrokenGoddessBoss` MonoBehaviour 추가, `warningPrefab`은 공용 `GroundWarning` 프리팹 그대로 재사용). **이 세션은
   에디터를 열어본 적이 없으니, 다음에 에디터를 연 사람이 인스펙터에서 정상인지 반드시 확인할 것**(스크립트 연결
   여부, 필드 값, Enemy 레이어/태그가 `Enemy_Base` 그대로 상속됐는지). ③ ~~`MonsterCatalog.regionBosses`에 2지역
   항목 등록~~ → **2026-11-18 완료** — `Assets/Data/Enemies/MonsterCatalog.asset`에 `region: 2` 항목을 1지역 항목과
   같은 형식(`{fileID: <새 프리팹의 stripped 루트 GameObject fileID>, guid: <새 prefab.meta의 guid>, type: 3}`)으로
   직접 추가. ④ 실제 플레이로 잡기·휘두르기 둘 다 눈으로 확인(경고 모양·플레이어 붙잡힘·보스 중간 파괴 시
   영구 미해제 버그 여부) — **아직 미완료, 이 세션은 플레이 자체를 할 수 없음.** ⑤ **(2026-11-18 "여신상
   완성" — 그림/애니메이션·보스 체력바·타격감, 로그 "추가 7") 메뉴 `ChronoSavior/보스 그림 연결/부서진
   여신상`을 돌려서 그림을 실제로 연결할 것** → **사용자가 돌리고 Play도 재시작했는데 여전히 세모로
   보이는 별도 버그가 있었다 — 2026-11-18 "추가 8"에서 진단·수정 완료.** 원인은 메뉴가 아니라
   `MonsterCatalog.asset`의 `region: 2` 항목이 가리키는 `prefab.fileID`가 (추가 3·4에서 손으로 쓴
   값이 실제 프리팹의 stripped 루트 id와 어긋나 있어서) 깨진 참조였던 것 — 수정해서 커밋 완료.
   ⑥ **다음에 에디터를 연 사람이 가장 먼저 확인할 것**: `ChronoSavior/보스전 테스트/2지역 보스전
   바로 입장`으로 들어가 이제 진짜 그림이 보이는지(세모가 아닌지), 자세마다 그림이 바뀌는지·체력바에
   "부서진 여신상" 이름이 뜨는지·잡기·휘두르기 흔들림이 느껴지는지 확인.

8. **(137, 신규) 캐릭터 그림 0.375 + 땅·발판 타일 도트 1** — 플레이로 타일·캐릭터 크기 확인, 실패 예상 테스트 정리. 상세는 로그 (137).

**스펙: [`HANDOFF.md`](HANDOFF.md) / 일정표·분업·계약: [`docs/worksplit.md`](docs/worksplit.md) / 원본 대조: [`docs/original-parity.md`](docs/original-parity.md)**

> **✅ 2026-11-17 캐릭터 애니메이션은 코드 플립북이다(Animator 없음)** — 몸 그림은 `Characters/CharacterFlipbook`(씬의 Player·로비 아바타에 배치)이 넘기고,
> 자세는 게임 코드가 정한다(루프: `PlayerRig`·`LobbyAvatar`, 공격·피격: `MageAttack` 발사·`GunnerAttack` 사격/레이저·`BladeSlashVfx` 베기·`PlayerHealth` 피격).
> 그림·순서·fps·기준점은 메뉴 **`ChronoSavior/캐릭터 애니메이션 연결`**(`Editor/BuildCharacterFlipbooks`의 표가 원본 — 에셋을 손으로 고치지 말 것). 경위·계약: [`docs/animation-flipbook-proposal.md`](docs/animation-flipbook-proposal.md).
> 보스 세 가지(그림 에셋 연결·그림 갱신을 `LateUpdate`로·사망 연출 중 콜라이더 끔)도 이 브랜치에서 했다(로그 133) — **팀원이 보스를 만지는 중이면 `BlobLordBoss.cs`·`Enemy_BlobLord.prefab`이 겹칠 수 있다**, 합치기 전에 확인.
> 이펙트가 안 보이면 코드가 아니라 팩을 안 가져온 것 — 메뉴 `ChronoSavior/VFX 팩 가져오기`(2026-11-16 이전에 가져왔으면 한 번 더).

**순서·날짜는 노션 일정표(2026-09-23)가 정본이다** — 옮겨 적은 표는 [`docs/worksplit.md`](docs/worksplit.md) 1절.
예전 "단계 1/2/3"(9/9 회의)은 더 쓰지 않는다(2026-09-30 정리 — 일정표의 "2단계"와 이름이 겹쳐 헷갈렸다).
옛 단계 1(모든 캐릭터 0차 + 모든 몬스터)은 2026-09-28에 끝났다 — 섬영 0차 병합, 드루이드는 기획 제외.

**지금: 다음 스프린트 미정(2026-11-10)** — **VFX 적용 + 도트 재작업 스프린트는 끝나 `main`에 병합됐다**(2026-11-10, 기록 [`docs/sprints/09-vfx-dot.md`](docs/sprints/09-vfx-dot.md), 로그 (75)~(98)). 세 캐릭터 이펙트는 사용자가 예시 그림으로 고른 안으로 확정(마법사는 그대로 두기로). **팀 확인 필요**: `docs/pixel-standard.md` 5절의 팀원 규칙(Transform 배율 1·해상도로 크기)과 이번 도트 배율 2의 충돌 — [`HANDOFF.md`](HANDOFF.md).
아래 1~8은 **이전(10/14 프로토타입·10/24 Figma 1단계까지)에 정한 기능 작업** — 구조 정리가 끝나면 이어 간다.

**(이전) 10/14 프로토타입 마감일** — ① 직업별 스킬은 마법사·메카닉·섬영 5층 전부 `main`(10/14).

1. **[팀원] 섬영 tier1+ (집중·칼날폭풍) — 완료.** 단계 2 몫. **1~5층 전부 PlayMode 264/264
   검증 완료(2026-09-30, `feature/blade-tier1` 브랜치) — ✅ 2026-10-14 `main` 병합(아래 4번
   참고). 소유권 밖 예외 2건은 팀장 확인 필요(아래 "확인 필요" 참고).** 254(1~4층) + 신규 10(5층),
   회귀 없음. 집중은 2층부터 가속 배율이 한 번 더 곱해지고(`accelMul2`) 3층부터 궤적 지속·피해·반경이
   각각 `t3Life`(1.45)·`t3Dmg`(1.8)·`t3R`(1.3)배로 커지고, 4층부터는 시전 즉시 가속(근사 — 아래 참고) +
   궤적이 끝날 때 남은 궤적 위 적을 한 번 더 베는 "궤적 파열" 폭발이 붙고, **5층부터는 궤적이 아직
   안 끝났어도 재시전하면 새 궤적을 깔기 전에 남은 궤적을 먼저 찢고, 최고 속도로 적을 스칠 때마다
   (적당 0.5초 간격) 집중 쿨타임을 0.55초씩 깎는다("패스 틱", 갈래 공통 아님 — 집중 전용).** 칼날폭풍은
   2층부터 착지 시 광역 낙하 충격(`bladeStormLand`), 3층부터 맵 가장자리에서 종료 대신 반대 방향으로
   반사, 4층부터 스치는 적을 붙잡아 끌고 다니다(최대 6명) 종료 시 낙하시켜 착지 피해를 주고, **5층부터는
   활공 중 점프키로 종료 대신 위로 튀어 오르며("곡예비행") 칼날폭풍 쿨타임을 즉시 돌려준다** — 이걸로
   섬영 두 갈래 모두 1~5차 스킬트리가 기능적으로는 끝났다("차례대로" 진행 완료, 로비 갈래 선택 UI는
   별개 — 아래 참고). 최고 속도 충돌 무적(`bladeCrashImmune`, "집중 2층 또는 칼날폭풍 3층")도 칼날폭풍
   쪽 절반까지 실제로 걸린다(칼날폭풍 중엔 물리 속도를 일부러 0으로 비워서 `ComputeSpeedRatio()`를
   못 쓰길래, `UpdateStorm`이 매 프레임 따로 계산해 둔 속도 비율을 `Update()`가 다음 프레임에 읽는
   식으로 연결). **4층 "즉시 최고 속도" 가속은 근사다**: `CharacterMover2D.inertialVx`가
   private이라 속도를 못 박지 못해서, 대신 다음 물리 스텝 한 번만 `AccelMultiplier`를 2000배로
   올려 사실상 즉시 최고 속도에 도달하게 했다 — 단, 이동 방향키를 누른 채로 캐스팅할 때만 걸리고
   무입력/반대 입력 중엔 원본처럼은 안 걸린다(`BladeCombat.cs`의 `UpdateFocus` 주석 참고). **로비 섬영
   전문화 탭은 ✅ 2026-10-14(나, 병합 때 추가)** — 섬영 칸의 SP로 찍는다.
2. **[나] 메카닉 5층 — 끝났다(2026-09-30 `main` 병합)** — 레이저 빔·드론, 설치기·링크·내부 장판, 충전
   스택·부품, X 쿨다운까지 원본대로. 빌드는 `PlayerProfile.gunnerBranch/gunnerTier`에 저장되고 로비 전문화 탭에서
   SP로 배운다. HUD 스킬 슬롯·충전/부품 표시도 붙었다(09-29 (1)). **남은 것**: "부품 필요" 같은 X 실패 안내
   문구(원본 `showSkillMsg`). 수동 테스트: 에디터 메뉴 **`ChronoSavior/메카닉 테스트/…`**(Play 중).
3. ✅ **[나] 전문화 탭 "SP +1" 테스트 버튼** — 에디터에서만 보인다. 누르면 지금 캐릭터 레벨 +1(= SP +1). ✅ 10/14 `main`.
4. ✅ **섬영 + 내 브랜치 `main` 병합(2026-10-14)** — 팀원이 10/14 아침 섬영 1~5층·아트를 `main`에 올렸고, 내가
   `fix/mage-original-behavior`를 합쳤다(로그 10-14 (1)).
5. ✅ **[나] 캐릭터별 레벨·경험치·SP — 원본대로**(09-30, 10/14 `main`). 골드·골드 강화·파편·유물은 공용.
   섬영도 섬영 칸을 쓴다(10/14 병합 때 `bladeSpUsed`를 섬영 칸으로 옮김).
6. **[팀 전체] ②·③ 주에 무엇을 할지** — 몬스터·전투·플랫폼은 원본 이식본이 이미 있다(아래 "확인 필요").
7. **[나] 원본 대조로 정한 고칠 범위**(10/03 전 직업 대조, 사용자 확정 — 차이 목록은 `docs/original-parity.md` 8-1):
   - ✅ **묶음 1 마법사 동작 버그 5건**(10/03, `fix/mage-original-behavior`) — 로그 10-03 (1).
   - ✅ **묶음 2 맞을 때 멈춤 규칙**(10/24) — 피해 함수에 "멈춤 길이" 칸 + 마법사·메카닉·처치·성소·연쇄 처치를 원본 값으로
     (로그 10-24 (2)). **남은 것**: 섬영(팀원 파일 `BladeCombat` — 원본 값은 `docs/original-parity.md` 8-1,
     팀원에게 부탁할지 내가 고칠지 사용자 결정 대기). 곁가지로 균열의 각인이 틱 피해에도 걸리게.
   - **묶음 3 스킬 안내 문구**(원본 `showSkillMsg`) — 짧게 뜨는 안내 칸 + 마법사·메카닉 문구. 섬영은 계약만.
   - **묶음 4 HUD에서 빠진 것** — 보스 체력바(② 몬스터 주간에 추천), 결과 화면 지역 토벌 진행도, 버프 줄 조건부 표시.
   - **묶음 5 아직 없는 원본 게임플레이** — 연쇄 처치 슬로모(③), 조건부 특수 아이템 11종(⑦ 유물 주간), 섬영 1층~(팀원).
   - **묶음 6 그림·연출** — **시기 미정(사용자 결정)**. 화염 폭발·불길·~~순간이동 잔상~~(✅ 10/24 잔상)·중력점 고리·대붕괴, 레이저 3겹·
     드론·설치기 모양·연결선/장판, 회전베기, 공통(피해 숫자·불티·효과음 — 화면 흔들림은 ✅ 10/24).
   - 추천 순서: 묶음 1 → 4(보스 체력바) → 3.
8. **[나] Figma 화면 적용**(사용자 지시 10/23 "Figma에 나온 대로", 게임 이름 CHRONO SAVIOR) — ✅ 1단계(카메라·배경·땅·발판·
   캐릭터·포탈) 10/24 `main`. 다음: 2단계 HUD → 3단계 몹 11종 그림 → 나머지 창(타이틀·일시정지·스테이지 선택·설정 등).
   **10/24 Figma 13페이지 전부 확인**(정리 그림 `claude작업물/chrono_preview/Figma_UI_전체.png`) — 640×360 도트 8개(HUD·타이틀·
   일시정지·공용 팝업·회귀 결과·각성창·스테이지 선택·유물 개방), 뼈대만 5개(캐릭터 선택·원정 강화·원정 기록·전투 패배·로비).
   사용자 "다 넣을거야". 640판으로 정해진 것: 일시정지는 정보 없이 아이콘 3개, 스테이지 선택엔 보스 도전 버튼이 없다(포탈 유지),
   회귀 결과 라벨은 "최고 스테이지·최고 레벨". 640판 HUD엔 경험치 바가 없다(숨긴 옛 1920판엔 맨 아래 경험치 바·체력 숫자) —
   사용자 "체력·경험치도 넣어야" → 자리는 답 대기. 그 밖에 답 대기: 폰트 파일, 로비(걸어 다니는 로비로?), 스테이지 ↻ 버튼 뜻.

## 작업 재개 방법 (인수인계)

```bash
git clone https://github.com/kimJ02/chrono-savior && cd chrono-savior
git checkout main            # 2026-11-05: 구조 정리 진행 중 — 끝난 단계는 전부 main
```

읽는 순서: `CLAUDE.md`(작업 규칙) → 이 파일 → `HANDOFF.md`(지금 스프린트) → `docs/worksplit.md`(일정표·분업).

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

## 확인 필요 / 막힌 것

- **[2026-11-24] `AttackMoveLockTests.Mage_LocksWhileChargingAndFirePose_ThenReleases`가 새 PC에서 실패**("발사 자세 동안은 아직 제자리", None) — 발사 자세 0.1초를 `yield return null` 한 프레임 뒤에 확인해서 그 프레임이 0.1초보다 길면 실패하는 타이밍 의존 테스트. 이번 보스 작업과 무관(Characters는 안 건드림). 다시 돌려도 나오면 고칠 것.
- **[2026-11-23, 사용자 확인] 화면에 보이는 캐릭터 이름은 "살수"(예전 "섬영")** — 세이브 슬롯 요약은 로그 (163)에서 고쳤다. 아직 "섬영"으로 보이는 곳 둘: 유물 설명 상자 "섬영 전용"(`Core/ItemDatabase.OwnerName`), 업적 설명 "섬영 빌드 5층 완성"(`Core/Achievements` blade5). 에디터 툴팁 `CharacterArtSet`도 "섬영". 작은 글자 수정이라 `main` 후속 커밋으로 고치면 된다(코드 주석·테스트 메시지의 "섬영"은 개발용이라 그대로).
- **[2026-11-23, 사용자] 스테이지 선택의 스테이지 칸 고르기·들어가기 방식이 원래부터 어색하다 — 나중에 고친다**(프리팹 8호 전부터 있던 동작, 이번엔 안 바꿈).
  스테이지 칸에 마우스를 올리면 그 칸이 바로 "고른 스테이지"가 되어 숫자가 노랗게 바뀌고(`OnNavChanged`가 `stage`를 바꿈), 키보드로 칸을 지정한 뒤 확인 → "원정 떠나기"로 넘어가 한 번 더 눌러야 들어간다(`PickStage`).
  어떻게 바꿀지(마우스 올림 = 미리보기만? 확인 한 번에 출발?)는 사용자가 정한다.
- **[2026-11-23 발견, `main` 150 병합에서 넘어옴] PlayMode 실패 4건 — 코드 수치가 바뀌었는데 테스트 기대값이 옛 값.** 프리팹 UI 브랜치와 무관(그 브랜치에선 안 고침).
  테스트를 새 값에 맞출지, 코드를 되돌릴지는 수치를 바꾼 사람이 정할 것:
  · `UiFigmaUpdateTests.Relic_Layout_30SlotsPerPage_TwoPages_UnownedIsDarkWithLock` — 노말 확률 기대 "55%", 실제 "70%"(`Core/ItemDatabase.Weight` Common=70)
  · `BlobLordBossTests.Catalog_Region1UsesBlobLord_OthersKeepCommonBoss` — 기대 800, 실제 932
  · `BossAndShrine_GetTheirStatsAndSizes` — 기대 85, 실제 91
  · `BladeCombatTests.SpinAttack_HitsEnemyInRadius_SkipsSpawnProtectedAndOutOfRange` — "반경 밖의 적이 맞았다(오탐)", 기대 38, 실제 29 — **11-23 재실행에선 통과: 결과가 그때그때 다른(불안정한) 테스트로 보인다**

- **[팀원, 소유권 밖 수정 — 10/14 병합됨] `Assets/Editor/BuildEnemyData.cs`에 `SpriteEnabledTypes`
  조건 추가(2026-10-07) — 팀장 확인 필요.** 고블린·박쥐만 정식 아트(사용자 제공)를 쓰도록 1줄
  조건부 변경, 나머지 5종은 그대로 도형. `Enemies/`는 팀장 담당 영역이라 동작엔 문제없지만 병합 전
  확인 바람. 자세한 경위·새로 만든 `ApplyCharacterArt.cs`(캐릭터 그림 적용 메뉴)는 아래 로그
  10-07 (1) 참고.

- **[팀원, 소유권 밖 수정 — 10/14 병합됨] `Core/PlayerProfile.cs`에 섬영 전용 필드 추가(2026-09-29,
  `feature/blade-tier1`) — 팀장 확인 필요.** `docs/worksplit.md`/`HANDOFF.md`는 "캐릭터별 SP/
  branch/tier 일반화는 단계2에서 메카닉 스킬트리와 같이 처리한다"고 정해 뒀고 `Core/`는 팀원에게
  "읽기만"인데, 사용자 확인("내가 PlayerProfile에 섬영 전용 필드 추가")으로 최소 침습(마법사 필드
  안 건드림, 섬영 전용 SP 풀 분리)으로 먼저 추가했다. 팀장이 실제 일반화 작업을 할 때 이 필드들이
  그 구조로 흡수/정리될 걸 전제로 한 임시 형태 — 병합 전에 팀장이 봐 줘야 한다. 자세한 경위는 아래
  로그 09-29 (2) 참고.
  - **2026-10-07 추가**: `feature/gunner-tiers`가 같은 파일에 거의 같은 구조(`GunnerBranch`/
    `gunnerBranch`/`gunnerTier`)를 먼저 `main`에 넣어서, 섬영 브랜치를 `main`에 합치는 과정에서
    이 파일이 실제로 충돌했다 — 거너·블레이드 둘 다 살려서 풀었다(기계적 병합만, 설계 재검토는
    아님). 이 과정에서 드러난 것: **거너는 SP를 `spUsed`로 마법사와 공유하는데 섬영은
    `bladeSpUsed`로 따로 쓴다** — 서로 다른 날짜에 독립적으로 추가되며 정책이 갈렸다. 팀장이
    캐릭터별 `PlayerProfile` 일반화를 할 때 이 불일치도 같이 정리해야 한다. 병합 자체(충돌 해결)와
    이 설계 리뷰(팀장 확인)는 별개다 — 전자는 끝났고 후자는 여전히 열려 있다.
- **[팀원, 소유권 밖 수정 — 10/14 병합됨] `Core/IGrabExempt.cs`(신규) + `Enemies/Boss.cs`·
  `Enemies/Shrine.cs`에 한 줄씩(2026-09-30, `feature/blade-tier1`) — 팀장 확인 필요.** 섬영
  칼날폭풍 4층 "강제 연행"(붙잡기)이 보스·성소는 못 붙잡아야 하는데(원본 `e.boss || e.shrine`
  제외, project_test.html:2694) `Characters`는 asmdef 계층 규칙상 `Enemies`의 `Boss`/`Shrine`
  타입을 직접 볼 수 없다. 3가지 방안(Core 마커 인터페이스 / 제외 없이 진행 / 칼날폭풍 4층 붙잡기
  자체를 보류)을 물어봤고 **"Core에 마커 인터페이스 추가(추천)"**로 확정 — `Core/IGrabExempt.cs`에
  멤버 없는 빈 인터페이스 하나를 추가하고, `Boss`/`Shrine`가 그걸 구현하도록 클래스 선언에 한 줄씩만
  보탰다(`Boss`/`Shrine`의 기존 로직·필드는 전혀 안 건드림). `IDamageable`/`ISpawnProtectable`과
  같은 자리·같은 이유(Core는 두 도메인이 공통으로 참조하는 계층)다. 자세한 경위는 아래
  로그 09-30 (4) 참고. **2026-10-07 추가**: `main`에서 이 두 파일은 건드려진 적이 없어 충돌 없이
  그대로 합쳐졌다 — 설계 리뷰(팀장 확인)만 남았다.
- **일정표와 저장소가 안 맞는다 — 팀 확인 필요 (2026-09-30)**
  - **② 몬스터(10/3~10/8) · ③ 전투+플랫폼(10/9~10/14)**: 원본 이식본이 이미 있다(몹 7종·엘리트·보스·성소·스폰표,
    전투 코어·넉백·무적·히트스톱·배수 체인, 발판·아래키 낙하·보스 포탈). 이 두 주에 할 일 — 확인·보완만 할지,
    팀 설계로 다시 만들지 — 을 정해야 한다.
  - **⑥~⑧ 스탯+강화 · 유물 · 가챠**도 원본 이식본이 있다. Figma(시공 유물 25종, 확률 노말 70·레어 27·에픽 2·
    레전드 1%)는 원본(아이템 35종, 천장 20)과 다르다 — 원본을 유지할지 팀 설계로 바꿀지.
  - 옛 단계 3(밸런스, 기획자 상윤)은 일정표에 자리가 없다. 9/28에 권한 "10/12~14 통합·버그 수정" 행은 노션에
    들어갔는지 모른다.
  - 팀원 파일 두 곳이 `HANDOFF.md`를 가리킨다(`Characters/BladeCombat.cs:16`, `Tests/PlayMode/Characters/BladeCombatTests.cs:153`).
    둘 다 0차 정의·수치 얘기인데 그 내용은 `docs/worksplit.md` 1·4절에 그대로 있고, 옛 스펙은
    `docs/sprints/05-all-characters-tier0.md`로 갔다 — 팀원이 다음에 그 파일을 고칠 때 경로만 바꾸면 된다.

- **메카닉 스킬트리 — 2026-09-30 `main` 병합. 남은 편차·주의** (2026-09-28)
  - ~~SP를 마법사와 같이 쓴다~~ → ✅ 09-30 캐릭터별 레벨·경험치·SP(원본대로, `feature/char-progress`).
  - **총알 적중 히트스톱이 원본과 다르다(0차부터 있던 편차)**: 원본 총알·드론 탄은 `noHitstop`인데,
    `IDamageable`에 "넉백은 있고 히트스톱은 없는" 경로가 없어 `TakeDamageWithKnockback`이 적중마다
    0.045초 히트스톱을 건다. 빔·설치기·장판 틱은 `TakeTickDamage`라 원본대로 히트스톱이 없다.
    고치려면 `Core/IDamageable`+`Enemies/EnemyHealth`를 바꿔야 해서 이번엔 손대지 않았다.
  - **표시는 최소한만**: 빔·링크는 얇은 막대, 드론·설치기는 작은 원. 장판 내부 채우기·명중 이펙트는 없다.
  - `GunnerSpecConfig`의 공개 함수는 `OriginalFidelityTests`의 호출부 검사 목록에 안 넣었다(공용 테스트
    파일이라 병렬 작업 중 충돌 방지) — 대신 `GunnerSkillTreeTests`가 수치가 아니라 **실제 적중**으로 확인한다.

- **HUD 스킬 슬롯 (2026-09-29) — 화면은 배치로 못 본다(IMGUI), 에디터에서 눈으로 확인할 것**
  - **섬영 칸엔 쿨다운이 안 뜬다**: `BladeCombat`은 팀원 파일이고 1차(집중·칼날폭풍)를 작업 중이라 손대지 않았다.
    팀원이 `ISkillSlotSource`만 구현하면 바로 뜬다(`docs/worksplit.md` 공용 계약 표 참고).
  - **아이콘은 Figma 기본 3종(칼·마법진·화살표)을 모든 캐릭터가 같이 쓴다** — 원본은 캐릭터·갈래마다 이모지가
    다르다(`WEAPONS[무기].icon`, `BRANCH_ICONS`). 캐릭터별 그림이 나오면 `UiTextures`에 칸을 늘리면 된다.
  - **원본과 다르게 둔 것(Figma 그림 때문)**: 키 글자(Z·X·C)를 칸 **밑**에 뒀다(원본은 칸 안 아래). 현재 무기
    칸의 하늘색 테두리(`.slot.cur`)는 안 그렸다 — Figma 틀은 세 칸이 똑같다.
  - 부품 0개(`noStack`)일 때 원본은 아이콘 **글자색**을 회색으로 바꾸는데(이모지라 실제로는 거의 안 바뀐다),
    우리는 쿨다운 때처럼 아이콘을 흐리게 한다.
- **눈으로 봐야만 잡히는 것들이 계속 나온다 — 이 항목을 섣불리 지우지 말 것.**
  지금까지 원본과 다른 점은 **거의 전부 사용자가 직접 플레이해보고 발견**했다(스폰 위치·이동/점프
  디테일·공격 판정·카메라·물리 밀어내기·체력 표시·R키 부활·**로비 가독성**·**성소 크기**).
  자동 테스트로는 못 잡는 종류다.
- **배치 모드는 `-nographics`라 IMGUI가 렌더링되지 않는다.** UI 작업(로비·결과·HUD 테마, 2026-09-10)은
  **컴파일과 테스트만 확인했고 화면은 못 봤다.** 특히 로비 탭 7개가 가로로 넘치는지, HUD 콤보가
  우상단에서 잘리는지는 계산으로 확인이 안 된다.
- **원격에 stale 브랜치 4개** — `feature/kill-rewards` · `monster-combat` · `player-field` ·
  `run-cycle`. **전부 `main` 대비 고유 커밋 0개**(2026-09-12 재확인). 네 개 다 **팀원이 올린
  브랜치**라, 로컬에 같은 이름으로 작업 중일 수 있어 임의로 지우지 않았다 —
  팀원 확인 후 한 줄로 정리:
  `git push origin --delete feature/kill-rewards feature/monster-combat feature/player-field feature/run-cycle`
  *(2026-09-12: 내가 만든 `feature/run-cycle-impl`은 삭제 완료. 브랜치가 많아 보기 힘들다는
  팀원 의견에 따라 정리했다 — 내용은 `main`에 전부 들어가 있어 잃은 것은 없다.)*
- **캐릭터 컨트롤러는 자체 구현이다.** 초기 스펙은 에셋스토어 컨트롤러 재사용을 전제했지만 배치 환경에서
  인증 없이 받을 수 없어 `Characters/CharacterMover2D.cs`를 직접 짰다. 나중에 실제 에셋으로 바꾸기로 하면
  이 파일 하나만 교체하면 되도록 다른 스크립트와 결합시키지 않았다.
- **섬영 0차 + 소유권 밖 파일 3건(`PlayerHealth.Heal`·`Combat/MageSkillEffects.cs` 중력장 버그 수정·
  `Assets/Editor/BuildPartAScene.cs` 씬 부착) — 팀장 확인 거쳐 `main` 병합 완료(2026-09-28).**
  세 파일 다 `docs/worksplit.md`상 팀원 담당 목록 밖이라 병합 전 팀장 확인을 거쳤다(사용자가
  직접 확인하고 옴). 병합 후 배치로 PlayMode 다시 돌려 **217/217 유지 확인됨.** 자세한 경위는
  아래 로그 09-28 (1)~(3) 참고.
- **몹 여러 마리가 연달아 죽을 때 화면이 잠깐 멎는 게 "렉"처럼 느껴진다(사용자 플레이 중 발견,
  2026-09-28) — 버그 아니고 의도된 히트스톱.** `RunController.Hitstop()`이 처치마다 0.085초
  `Time.timeScale=0`으로 멈추는데 `Mathf.Max`로 겹치는 방식이라(원본 `state.freeze=Math.max(...)`
  그대로), 완전히 동시가 아니라 몇 프레임에 걸쳐 연달아 죽으면 죽을 때마다 갱신되며 체감 정지
  시간이 길어진다. **당장은 조정하지 않기로 함**(사용자 결정) — 나중에 필요하면 "짧은 시간 안의
  연쇄 처치는 한 번만 걸리게" 하는 식으로 손볼 여지는 있다(원본에 없는 변경이라 디자인 판단 필요).
- **[나, 2026-11-15] "워리어" 캐릭터 애니메이션 그림 — 로스터 매핑 팀 확인 필요.** 사용자가 올린
  캐릭터 애니메이션 프레임 72장(공격 4종 + 공용 이동/피격, 로그 (104) 참고) 중 "워리어 공격" 11장이
  코드의 `CharacterId{Mage,Gunner,Blade,Druid}` 어디에도 안 맞는다. 엔지니어→Gunner(메카닉),
  암살자→Blade(섬영)는 이름만 다를 뿐 그대로 대응되는데, 워리어는 드루이드(기획 제외) 자리를
  대신하는 건지, 로스터에 없던 5번째 캐릭터인지, 다른 클래스의 리네임인지 불명. 지금은
  `Assets/Resources/Art/Characters/Warrior_Unmapped/`로 분리만 해 두고 매핑·사용 여부는 보류
  (사용자 확인). ~~추가로: Animator 기반 구조로 바꿔야 함~~ → **로그 (107)에서 끝남**(워리어 매핑
  자체는 여전히 미정).
- **[나, 2026-11-16] `pj4_energy_blast_A_large_red` 폴더명 추정 — 가져오기 확인 필요.** (116)에서 마법사
  화염탄 완충(차지 50%↑) 그림으로 `VfxKeys.MageFireProjectileLarge`를 추가했는데, 팩 zip 내부를 직접
  못 봐서 폴더명을 `pj4_dark_matter_small/large_violet`(기존 중력탄 쌍)과 같은 규칙으로 그냥 추정해
  `VfxPackImporter.cs`에 적었다. 실제 이름이 다르면 메뉴 `ChronoSavior/VFX 팩 가져오기`가 조용히
  안 넘어가고 오류로 알려준다(기존 정책) — 그 오류 메시지가 보여주는 실제 경로를 알려주면 바로
  고친다. 중력 갈래 쪽(`MageGravityOrbLarge`)은 2026-11-07부터 이미 있던 키를 탄에 재사용만 한
  거라 이 문제 없음.
  - **2026-11-16 추가**: 같은 이유로 `MageBasicProjectile`/`Large`(`pj4_energy_blast_B_small/large_blue`,
    0차 기본탄)도 추정이다 — 이번엔 사용자가 "에너지 블래스트 B 블루"라고 폴더 계열까지 직접
    짚어 줘서 `_A_`보다는 확실하지만, `_large_blue` 쪽 폴더가 실제로 있는지는 여전히 가져오기를
    돌려봐야 안다.
- **[나, 2026-11-16] Animator 전이 우선순위·Unity 컴파일 — 둘 다 아직 에디터에서 눈으로 확인 못 함.**
  로그 (107)에서 `PlayerRig`/`LobbyAvatar`/`CharacterArtSet`에 Animator 연결 코드를 넣었는데, 이번
  세션은 디바이스 브리지로 파일만 넣었을 뿐 Unity 에디터를 직접 열 수 없어 **컴파일 에러 여부를
  못 봤다** — 다음에 에디터 켜면 콘솔부터 확인 필요. 전이 우선순위(AnyState에서 Hit/Attack이
  Grounded 전이보다 먼저인지, 공격 중 피격이 끼어드는 느낌 등)도 `CharacterBase.controller`를
  에디터가 직접 만든 1차 기본값 그대로라 Play 모드에서 실제로 돌려보고 다듬어야 한다(로그 (106)에서
  이미 짚었던 항목, 아직 그대로).

## 로그 (최신이 위)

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

- **2026-11-23 (165)** — **[사용자 세션] 경험치 구슬 그림(사용자 후보 B)** — 보라 원 → 받은 팩 그림: 떠 있을 땐 빙글 도는 보라 에너지 조각(`common/orb_pellet`, energy_pellet small 보라 16px),
  끌려올 땐 혜성(`common/orb_comet`, energy_blast_B small 보라)을 날아오는 쪽으로, 먹으면 플레이어 자리 보라 반짝임(`common/orb_pickup`, round_sparkle_burst small 파랑 +60도). 도트 배율 2.
  그림이 없으면(가져오기 전) 예전 보라 원. 후보 캡처 도구 `CaptureUiPreview.RunExpOrbCandidates`(A 지금/B 작은/C 큰).
  - 다른 폴더(clone)는 메뉴 `ChronoSavior/VFX 팩 가져오기` 한 번(이 작업 폴더엔 풀어 둠). 테스트 `ExpOrbTests.Orb_UsesPelletArt_OrOriginalPurpleCircle` 등 23/23 통과.

- **2026-11-23 (164)** — **[사용자 세션] 플레이어와 x가 겹치면 몬스터가 도리도리하던 것 고침** — `EnemyMove`: 플레이어와 x 차이가 `FacingDeadZoneX`(0.1) 안이면 방향을 그대로 두고 제자리에 선다(기본 보행만, 종류 전용 이동은 그대로).
  원인: 매 프레임 `sign(dx)`로 돌아, 한 걸음에 플레이어를 지나치면 다음 프레임에 반대로 돌았다. **의도적 편차**(원본도 sign(dx)) — 코드 주석에 콜아웃.
  - 테스트 `EnemySpawnAndMoveTests.EnemyMove_OverlappingPlayerX_DoesNotJitter`. 전체 629 중 624 통과 — 실패 3 = 보스 수치 2(원래 실패) + `BladeCombatTests.SpinAttack_HitsEnemyInRadius_SkipsSpawnProtectedAndOutOfRange`.
    이 회전베기 테스트는 혼자 돌리면 통과, 앞 테스트(Achievement~AttackMoveLock)와 같이 돌리면 실패 — **4eb2c62 코드로 되돌려도 같이 실패**해 이번 변경과 무관한 순서 의존 문제(확인 필요).

- **2026-11-23 (163)** — **[사용자 세션] 튕기는 레이저 2배 빠르게** — "튕기는 레이저가 너무 느려": `GunnerChainBeamVfx.EdgeFps` 30→60(한 번 뻗는 데 0.17→0.08초, 거둬들이기도), 프리즘 구경 연쇄의 다음 튀기 간격 0.04→0.02초.
  맞은 그림(하얀 번개)은 승인 속도(30fps) 그대로. 편지 배달 광선도 같이 빨라짐. 4번 튀기 끝까지 약 0.8→0.4초.
  - 보류(사용자 "일단 그냥 두고"): 유물 효과가 겹칠 때 — 튕기는 레이저에 맞으면 편지, 처음 맞은 적에서 1번만 튕기기.

- **2026-11-23 (162)** — **[사용자 세션] 편지 폭발을 1차 B(구슬 표식 → 위에서 떨어지는 전기 기둥)로 되돌림** — 161의 하늘 레이저는 게임에서 보니 "그냥 하늘에서 레이저 떨어지는 느낌이라 별로".
  사용자: 배달 광선 + 머리 위 돌아가는 구슬 + 낙뢰 같은 것(=B)이 좋았다. `GunnerRelics`·`GunnerChainBeamVfx`·`VfxKeys`·`VfxPackImporter`를 4eb2c62(159)로, `mechanic/warp` 그림 다시 풀었다(git 밖).
  참고: 이전에 사용자가 "구리다"고 한 캡처(물결 번개)는 이 전기 기둥의 뒷부분 — 필요하면 뒷부분을 줄이는 쪽으로.

- **2026-11-23 (161)** — **[사용자 세션] 편지 폭발 = 하늘에서 레이저(사용자 2차 A) + 살수 그림은 섬영만**
  - 편지(메카닉 레이저): 표식 1초가 끝날 때 **하늘에서 레이저가 내리꽂혀** 머리에 닿는 순간 하얀 번개(승인 D)와 반경 1.3 피해(`GunnerRelics.SkyStrike` — 뻗는 시간 `GunnerChainBeamVfx.ExtendSeconds`만큼 먼저 쏜다). 각성은 한 번 더.
    그림은 전부 이미 승인된 레이저 그림. 전기 기둥(`VfxKeys.MechanicWarp`)·가져오기 항목은 뺐다. 반려·미선택 후보 그림 폴더(git 밖)도 정리.
  - "5,6도 일단 빼" → 살수 착지 고리(`assassin/land_ring`: 연쇄 세트 2·플레이어 펄스·문턱의 시계·정예 사냥종)·살수 반짝임(`assassin/burst_spark`: 등불·유리 서약·종이새 끝)은 **섬영일 때만**(`RelicFx.BladeOnly`).
    → 메카닉에선 이 유물들이 지금 그림 없이 피해만 준다. 하나씩 메카닉 그림 후보로 채울 것.
  - 검사: RelicEffectTests·CreationOwnershipTests·OriginalFidelityTests 25/25 통과.

- **2026-11-23 (160)** — **[사용자 세션] 플레이 피드백: 유물 범위 고리 전부 끔 + 마법사 그림은 마법사만**
  - "원 테두리 나오는거 다 없애" → `RelicFx.Circle` 범위 고리 기본 꺼짐(`showRing` 기본 false), `RelicPullZone`도 고리 안 그림. (마법사 스킬·보스의 판정 고리는 그대로 — 유물만)
  - "왜 나오는지 모르겠으니 빼" → 종언의 종·시간선 재기동의 보라 붕괴(`mage/collapse_critical`), 월하의 별똥 착탄의 분홍 중력 폭발(`mage/gravity_explosion`)은 **마법사일 때만**(`RelicFx.MageOnly`).
  - 편지 전기 기둥(159)은 "구리다, 빛·전기처럼" → 2차 후보 캡처(A 하늘에서 레이저 + 하얀 번개 / B 전기 폭발 lightning_burst_003을 레이저 색 205도로 / C 둘 다) — 사용자 선택 대기, 아직 게임은 전기 기둥.
  - 아직 남은 것: 살수 반짝임(`assassin/burst_spark` — 등불·유리 서약·종이새 끝)·살수 착지 고리(`assassin/land_ring` — 연쇄 세트 2·플레이어 펄스·문턱의 시계·정예 사냥종)가 메카닉에 안 어울림 → 하나씩 후보로.

- **2026-11-23 (159)** — **[사용자 세션] 편지(공용 유물) 메카닉 레이저 — 레이저가 편지를 배달 + 전기 기둥 폭발(사용자 후보 B)**
  - 앞 커밋(aafd40b): 레이저 연쇄가 가장 가까운 적으로 튀게(연쇄 자신은 닿음 제한을 풀고 닿은 것으로 침), 종이새 떼 심장 박동 그림 뺌.
  - 공용 유물을 메카닉 색으로 한꺼번에 바꾼 안은 **반려**(폭발 그림을 6~12개 흩뿌려 정신없고, 도트 2배·3배를 섞어 깨져 보였다). 앞으로 효과 하나씩, 도트 배율 2 하나, 그림 최대 2개(표식+폭발), 후보는 실제 화면 캡처로 고르고 고른 것만 넣는다.
    반려안 때 Python으로 푼 그림 폴더 4개(`mechanic/burst`·`burst_small`·`sparkle`·`aura_large`, git 밖)에 프레임을 이어 붙인 시트 이미지가 마지막 장으로 섞여 있었다 — 지웠다(쓰는 키 없음).
  - **문제**: 5층 레이저는 목표 하나만 따라가 "레이저가 닿은 적"이 사실상 지금 목표뿐 → 처치 순간 근처에 닿은 적이 없어 편지가 거의 안 붙었다(죽은 유물).
  - **해결(GPT 합의)** `GunnerRelics.LetterByLaser`: 처치 자리에서 가까운 적 n마리로 광선 연쇄(승인된 그림, 닿을 때 번쩍임 없이 — `GunnerChainBeamVfx.Play(hitSpark:false)`)가 동시에 →
    닿는 순간 레이저가 닿은 적 + 머리 위 파란 에너지 구슬 표식(따라다님, 마지막 0.3초 2.5배 빠르게) → 1초 뒤 위에서 에너지가 떨어져 발밑에서 전기 기둥(`VfxKeys.MechanicWarp`, 기가팩 scifi_warp_003 large 파랑, 24fps),
    그림이 바닥에 닿는 4번째 장에 반경 1.3 피해(적마다 0.06초 시차). 광선은 피해 없음, 범위 고리 없음(`RelicFx.Circle(showRing:false)`). 각성은 같은 자리 한 번 더(옅게, 위력 35%).
    Systems는 Characters를 모르므로 `Relics.LaserLetter`(Core)에 메카닉이 넣고 `RelicDirector`가 부른다. 다른 캐릭터·설치 갈래 편지는 그대로.
  - 후보 캡처 도구 `CaptureUiPreview.RunLetterCandidates`(5층 레이저로 처치 → 배달 → 폭발, 후보 A 폭탄+충격파 / B 구슬+전기 기둥 / C 릴레이+번개).
  - **다른 폴더(clone)에서 할 일**: 메뉴 `ChronoSavior/VFX 팩 가져오기`를 한 번 돌려야 `mechanic/warp` 그림이 생긴다(git 밖 — 이 작업 폴더엔 이미 풀어 둠).
  - 테스트: `RelicEffectTests.Letter_LaserBranch_BeamDeliversThenExplodes`. **검사: 전체 628 중 624 통과**(실패 2 = 덩어리 지배자·보스 수치, 원래 실패하던 것 / 2 = 수동 전용 SlotPerfProbe 건너뜀).
  - 남은 것: 실제 전투(적 많고 유물 여러 개)에서 편지가 산만하지 않은지 사용자 확인. 그다음 공용 유물 하나씩 같은 방식으로.

- **2026-11-23 (158)** — **[사용자 세션] 레이저 연쇄 그림 확정(D) + 실제 연쇄에 연결** — 사용자가 맞은 효과 후보 4개(실제 화면 캡처) 중 **D "하얀 번개 찌릿"**(팩 relay_aura, 맞은 적 가운데) 선택.
  - `GunnerRelics.LaserChain`: 레이저 갈래 연쇄(프리즘 구경, 잔탄 포켓의 레이저 쪽)가 **한 마리씩 차례로** 튄다 — 앞 적 몸 가장자리 → 다음 적 몸 가장자리, 피해는 광선이 닿는 순간,
    다음 튀기는 닿은 뒤 0.04초, 번갈아 휜다. 그림은 `GunnerChainBeamVfx`(본 레이저와 같은 셰이더·그림). 임의로 그린 선(`RelicLine`)은 레이저 쪽에서 안 쓴다.
  - 각성(프리즘 구경)은 메아리(두 번 튀기) 대신 위력 +35% — 광선이 두 번 겹치면 어지럽다.
  - 설치 갈래 연쇄(잔탄 포켓 설치 쪽·교차 전류·공성 연결망)는 아직 예전 선 그림 — 레이저 다음에 같은 방식(받은 VFX 후보 → 검사)으로.
  - **발판 옆면 처리 다시 짬**: 151의 "발 높이로 미리 정하기"가 실제 발판 착지를 깨뜨렸다(PlatformLayoutTests 2개 실패) → 실제 접촉 법선이 위가 아니면(옆·아래) 그 발판만 잠깐 무시, 떨어지면 다시 켠다.
  - 테스트 정리: 생성 담당 목록에 GunnerChainBeamVfx, 캐릭터 선택 테스트는 공용 팝업의 확인을 누른다, 유물 화면 노말 확률 기대값은 지금 가중치(70)로.
  - **검사: 전체 627 중 623 통과**(남은 실패 2개 = 덩어리 지배자·보스 수치, 팀원 main에서 원래 실패하던 것).

- **2026-11-23 (157)** — **[사용자 세션] 레이저 연쇄 그림 미리보기(적용 전, 승인 대기)** — 사용자: 파이썬 합성 미리보기가 "끊겨 보이고 부자연스럽다" → GPT와 정함.
  - `Characters/GunnerChainBeamVfx`: 본 레이저와 같은 머티리얼·셰이더(LaserBeamSlice)·팩 laser center 조각으로 선 하나를 살짝 휜 곡선으로(계단 깨짐·이음매 없음),
    몸체 8줄(본 레이저보다 얇게), 적 몸 가장자리에서 뻗기(start 30fps) → 닿으면 팩 hit_spark → 0.08초 유지 → 꼬리부터 거둬들이기(end 30fps), 다음 튀기는 닿은 뒤 0.04초.
  - 캡처: `CaptureUiPreview.RunChainBeam`(실제 전투 화면에 적 3마리, 1/30초마다) — Unity가 열려 있어 프로젝트 복사본에서 찍었다.
  - **아직 유물에 연결하지 않았다**(사용자 규칙: 그림은 검사받고 적용). 승인되면 프리즘 구경·잔탄 포켓 연쇄의 임의 선(`RelicLine`)을 이걸로 바꾼다.

- **2026-11-23 (156)** — **[사용자 세션] 메카닉 레이저: 레이저가 닿기 전엔 유물로 안 죽게 + 가로 선 효과 끔**(사용자 지적: "범위를 한꺼번에 하니 대충 한다 — 레이저부터") — dotnet 컴파일 확인.
  - 사용자: "레이저가 닿기 전에 죽는 적은 없었으면 — 내가 죽인지도 모르겠다". 레이저 갈래에선 유물 공격(공용·전용)이 **레이저 광선이 한 번이라도 닿은 적만** 고른다
    (`Relics.MarkLaserTouched`/`RelicCanHit`, `RelicFx.IsTarget`이 거른다). 드론(X)은 그대로(사용자 선택).
  - 사용자: "횡 범위로 파란·주황 이펙트 없애자" — 칠일의 모래·연쇄 모래시계(바닥 파동), 콤보 종착역·일곱째 날의 왕관(화면 베기), 연쇄 세트 4(칼날 줄)를 **효과째 끔**
    (`RelicDirector.LineEffectsOff`). 이 선들은 받은 VFX가 아니라 LineRenderer로 임의로 그린 것이었다.
  - **규칙(사용자)**: 효과 그림은 받은 VFX 파일만 쓰고, 어떻게 보이는지 미리보기로 검사받은 뒤 적용한다. 레이저 연쇄 그림 후보 4개(GIF)를 보여 드림 — 승인 대기.

- **2026-11-23 (155)** — **[사용자 세션] 메카닉·섬영 유물 재설계 2차 — 버튼별 특별한 효과**(사용자 플레이 후 방향 결정, GPT 설계·검토) — dotnet 컴파일 확인, Unity 배치 테스트는 아직.
  - 사용자: "섬영은 X가 아니라 기본공격에 특별한 효과 / 메카닉 레이저는 Z·X에 골고루 / 메카닉 설치는 X에". 수치 증가가 아니라 플레이가 달라지는 효과로.
  - 메카닉: 잔탄 포켓(Z 적중 → 잔탄, X 때 전기 연쇄), 프리즘 구경(광선 처치 → 광선 갈라져 연쇄), 자율 포좌(드론 n발마다 추가 유도탄),
    삼각 방전(설치 한도 + X 한 번에 중계기 추가 설치), 교차 전류(설치 순간 전류 방출), 공성 연결망(장판 적중 → 적에서 적으로 전류).
  - 섬영(전부 Z 회전베기): 잔영 칼끝(맞은 적 끌어당김), 집중의 심장(집중 중 흡혈 초승달), 질주 찢개(집중 중 Z n번 → 궤적 즉시 찢기),
    잔영 추격(집중 중 처치 → 유도 초승달), 폭풍 칼집(Z·칼날폭풍 처치 → 부채꼴), 무한 검무(Z 적중 → 검령, 칼날폭풍 끝에 발사).
  - 세트: 메카닉 3 = X 뒤 첫 시그니처 적중 ×2(드론 탄 포함), 5 = 5초 과부하. 섬영 3 = 회전베기 세 번마다 초승달, 5 = 집중·칼날폭풍 중 적중을 모아 끝에 방출.
  - 공용 처치 유물: 마법사·섬영 = 모든 처치, 메카닉 = 시그니처(레이저 광선·드론 탄 / 설치기·장판)만.
  - GPT 검토 반영: 연쇄가 첫 적을 다시 때리던 것, 궤적 없을 때 찢개 카운트 소모, 잔영 추격 연발(0.25초 제한), 드론 탄 세트 적용, 중계기 겹침.

- **2026-11-22 (154)** — **[사용자 세션] 메카닉·섬영 유물 재설계 — 시그니처가 주력이 되게 + 전용 6/6/6**(사용자 플레이 피드백, GPT 설계·검토) — dotnet 컴파일 확인, Unity 배치 테스트는 아직.
  - 사용자: "레이저를 안 썼는데 다 죽는다 / 설치기가 사기가 돼야지 왜 기본공격으로 / 섬영은 이펙트도 구리다". GPT 진단: 드론+자율 포좌, Z 유물(잔탄 포켓·잔영 칼끝·집중의 심장), 공용 처치 유물이 어떤 처치든 센 것.
  - 메카닉 6: 잔탄 포켓(Z 적중 → 드론 충전·부품, 피해 없음), 프리즘 구경(광선 사거리·굵기·틱 피해), 자율 포좌(광선 처치만 → 광선 전이), 삼각 방전(설치 한도 +1~3),
    교차 전류(연결 거리·선 굵기·장판 피해·틱), **공성 연결망**(새, 장판 일제 사격). 수치는 `GunnerSpecConfig`의 레이저·설치 함수가 `GunnerRelics`를 더해 읽는다.
  - 섬영 6: 잔영 칼끝(X 쿨감), 집중의 심장(궤적 강화 + 집중 중 흡혈 초승달), 질주 찢개(집중 끝 즉시 찢기·찢기 강화), **잔영 추격**(새, 궤적 처치 초승달),
    폭풍 칼집(칼날폭풍 처치만), 무한 검무. 그림은 초승달·번개 베기(흰색) — 금색 고리·선 제거.
  - 세트: 메카닉 3 = X 뒤 다음 시그니처 적중 틱 ×2, 5 = 5초 과부하. 섬영 3 = 궤적·칼날폭풍 강화, 5 = 찢기 ×1.5 / 칼날폭풍 끝 처치 수만큼 초승달.
  - **공용 처치·연쇄 유물은 메카닉·섬영의 시그니처 처치만 센다**(`Relics.Signature`·`KillCountsForCommon`) — 마법사는 그대로.
  - 테스트 갱신: 유물 48종(전용 6/6/6), 메카닉·섬영 유물 효과, 시그니처 처치 조건.
  - **사용자 확인 대기**: GPT가 Z 자체 약화(설치 Z 0.82→0.40, 섬영 비시그니처 Z ×0.25)도 제안 — 킷 감각을 바꾸는 일이라 이번엔 안 함, 플레이 후 결정.

- **2026-11-22 (153)** — **[사용자 세션] 직업 테스트 세팅(에디터 전용)** — 사용자가 직업마다 "최종 빌드 + 유물" 플레이 후 부족한 점을 알려 주기로(그 뒤 전용 유물 6/6/6 맞춤).
  - 세이브 슬롯 창 아래 "직업 테스트(에디터)" 줄에 버튼 6개(법사 폭발·중력, 메카 레이저·설치, 섬영 집중·폭풍). 누르면 `SavePresets.BuildClassTest`
    (레벨 30, 그 갈래 5층, 강화 15씩, 유물 전부 각성, 챕터 1~2 정복, 몬스터 배율 2)를 **slot_9.json**에 써서 바로 로비로 — 슬롯 1~3은 안 건드린다. 빌드엔 없다(#if UNITY_EDITOR).
  - 테스트 `SaveSlotTests.ClassTest_ReachesFinalTier_ForEveryBuild`.

- **2026-11-22 (152)** — **[사용자 세션] 공용 유물 30종 + 유물 문제 점검(GPT와)** — dotnet 컴파일 확인, Unity 배치 테스트는 아직.
  - 공용 능력치 유물 13종 추가 + 향로를 같은 id(`censer`)로 능력치 유물 "멸망 전의 잔불"(공격력)로 전환(성소를 꺼 발동 불가였다) → 공용 30종, 전체 46종(N20/R16/E6/L4).
    능력치 유물 = `ItemKind.Stat`(`ItemDatabase.S`) — `ItemInventory.Add`·`PlayerStatCalculator`가 이미 읽어 실제 스탯·`CombatPower`에 들어간다.
  - 전투 화면 유물 칸은 발동형만(능력치 유물은 유물 화면에서) — 마법사 발동형 6 + 공용 발동형 16 = 22칸에 딱 맞음.
  - 보고서 `docs/relic-report.md` 갱신. 테스트: 유물 수·등급 분포, `StatRelics_RaiseRealStats_ByRank`.
  - **사용자 확인 대기**(GPT 제안, 예전 사용자 결정과 겹침): ① 파편 획득 — 보스 처치 즉시 8/12개 + 첫 처치 +5 + 시작 20개(지금은 회귀 때만 1·2개), ② 메카닉·섬영 전용 유물 1종씩 추가(6/6/6).

- **2026-11-22 (151)** — **[사용자 세션] 플레이 피드백 11건 반영**(사용자 목록, 설계는 GPT와) — dotnet 컴파일 확인, **Unity 배치 테스트는 아직**(에디터 열림).
  1. 새(비행형)가 뒤로 날아오던 것: 비행 이동이 바라보는 방향을 안 알려 줬다 → `EnemyMove`가 자기 이동 속도 부호로 방향을 맞춘다.
  2. > **의도적 편차 — 성소 끔**(사용자): `EnemySpawner.ShrinesInGame = false`(코드·테스트는 남김, 타이머 테스트만 켠다).
  3. 발판 옆으로 박으면 걸림: `CharacterMover2D.UpdateOneWayPlatforms` — "떨어지는 중이고 발이 윗면 위일 때만" 발판과 충돌(원본 규칙), 아니면 그 발판과 충돌을 끈다.
  4. 캐릭터 선택: 로비 "캐릭터" 버튼 삭제. 새 원정·환생 직후에 `CharacterSelectScreen.OpenForRun()`(Esc로 못 닫음), 고르면 "이번 회차에서는 캐릭터를 바꿀 수 없다" 확인창.
  5. 환산 전투력·권장 전투력: `Core/CombatPower`(GPT 설계를 다듬음 — 1-5에 중간 보스 배율을 넣지 않음, 스탯은 게임 계산 재사용, 사냥 중 버프 제외). 스테이지 선택 오른쪽 판에 "권장 전투력 · 내 전투력"(초록 ≥100%, 노랑 ≥70%, 빨강).
     권장: 1-1 10,000 · 1-5 약 18,450 · 1-보스 약 25,070 · 2-1 21,500 · 2-5 약 39,670 · 2-보스 약 53,900.
  6. 스테이지 선택 화살표: 원본 그림 `arrow_left`가 ▶, `boss_arrow_right`가 ◀였다(Figma는 뒤집어 씀) → 좌우 뒤집어 그린다(1:1). 보스 쪽 아래 띠를 일반 쪽 자리(32,303)로 맞춤(Figma 두 화면이 2·4도트 어긋나 넘길 때 띠가 튀었다).
  7. 스테이지 선택 키보드: ←→ = 스테이지 1~5만, ↑ = 다음(챕터 n 스테이지 → n 보스 → n+1), ↓ = 이전, 확인 = 출발(`PxScreen.OwnsNavKeys` 새로).
  8. 타이틀로: 처음엔 로비 버튼으로 넣었다가 사용자 선택으로 **로비 ESC 메뉴**로 바꿈 — 일시정지 메뉴(`PauseMenu`)를 로비 모드로 재사용("메뉴": 계속 · 설정 · 타이틀로[저장 후 확인창]). 새 화면을 만들면 씬의 판(PixelUI)을 고쳐야 해서 재사용. 로비 버튼은 뺐다. 테스트 `LobbyMenuTests`.
  9. 중간 보스 체력바: `EnemySpawner.ActiveMidBoss`를 전투 HUD 보스 막대가 읽는다(이름 줄 "1-5 중간 보스"). 중간 보스엔 isBoss를 안 단다(레벨 보정·보상 규칙 때문).
  10. 마법사 공격 그림: 차지가 준비 동작(1~3번)을 이미 보여 줘서 발사 땐 5번부터, 다음 발사 전에 끝나게 빨리, 발사마다 처음부터(`CharacterFlipbook.PlayAttackSynced`). 예전엔 1번부터 0.58초라 시전(6번)이 탄보다 0.4초 늦었다.
  11. 마법사 차지 중엔 공중에서도 좌우 이동 0(`AttackMoveLock.Root` 새로, 떨어지는 건 그대로).
  - 테스트: `CombatPowerTests` 3개, 캐릭터 선택(확인창·Esc 불가), 플립북 동기 재생, 공격 잠금 Root, 성소 타이머 테스트 갱신.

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
- **2026-11-23 (164)** — **[사용자 세션] 프리팹 UI 14호(마지막): 전투 HUD(`CombatHud`) — `feature/ui-prefab-combathud`**(1~13호와 같은 방식, 범위는 사용자 결정 **"틀만 프리팹"**).
  - 모양(피격 붉은 막·플레이어 판(체력 빨강·막대·숫자·골드)·남은 초/토벌/버프 줄/COMBO/포탈 안내 글자·스킬 칸 셋(아이콘·흐림 3조각·덮개 3조각·틀·쿨다운/키/스택 글자)·미니맵 판·보스 판(잔상·빨강·막대·이름·해골)·경험치 바·팝업 글씨 견본, 색 6가지)은 프리팹 `Resources/UI/Views/CombatHudView`.
    값 읽기(전투 창구 `WorldView.Combat`·프로필)·글자·막대 폭·쿨다운 덮개·보스 등장/잔상 연출·해골 자리·팝업 띄우기·버프 줄·가짜 값(`Preview`)은 그대로 코드(`CombatHud`).
  - **개수가 실행 중에 바뀌는 부분은 코드가 프리팹의 자리 안에 짓는다**(사용자 2026-11-23 선택): 보유 유물 칸(`RelicHudStrip` — 새 `RelicHudStrip.Attach(자리)`)·미니맵 점/발판 선(`CombatMinimapView` — 새 생성자 `CombatMinimapView(자리)`). 자리(`RelicStrip`·`Minimap`)를 옮기면 따라간다. 예전 생성자는 그대로 둠(최소 공용 변경).
  - 막대 100% 폭 = **처음 프리팹 폭**(체력 `HpFill` 156·보스 `BossBar/Fill` 394·경험치 `ExpBack` 638 — 예전 코드 상수와 같다). 쿨다운 덮개는 같은 번호 `Dim` 자리 안에서 아래부터 차오른다(예전 상수 `SlotInner`와 같은 범위). 해골은 세로·크기는 프리팹, 가로만 이름 길이로.
  - 팝업 글씨는 견본(`PopupTemplate`, 꺼 둔 채)을 복제(예전엔 `Px.Text`로 새로 지음 — 보이는 결과는 같다).
  - 조금 달라진 것: 유물 칸 설명 상자가 이제 판의 맨 위(마지막 자식)에 그려진다(예전엔 스킬 칸·보스 판보다 아래) — 겹칠 일은 거의 없고 겹쳐도 설명이 위라 더 낫다.
  - 테스트가 읽는 공개 API(`HpFillAmount`·`HpLabel`·`GoldLabel`·`TimerLabel`·`BuffsLabel`·`ExpFillWidth`·`ComboShown`·`BossBarShown`·`BossFillWidth`·`BossTrailWidth`·`BossBarRect`·`BossNameLabel`·`MinimapLineCount`·`ActivePopups`·`Preview`·`BuffLine`·`Camera`·`PopupLife/Rise/Size`·`BossIntroTime/TrailTime`)는 그대로. `SkillSlotTests`가 소스에서 찾는 `.PlayerKit`·`.AttackSlot`·`.SkillSlot`·`.BuffText`도 그대로(`Live()`의 지역 변수만 `view` → `world`로 — 필드 `view`(화면 모양)와 헷갈리지 않게).
  - 파일별: `UI/Screens/CombatHud.cs`(Build가 프리팹을 불러 연결·막대 폭 재기, `UsesViewPrefab`, 좌표·색 상수는 뷰로) · **새** `UI/Screens/CombatHudView.cs`(모양, `SlotRef`, 예전 좌표는 `CreateFromCode`로) · `UI/Screens/RelicHudStrip.cs`(+`Attach`) · `UI/Screens/CombatMinimapView.cs`(+자리 받는 생성자) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/전투 HUD 만들기`) · 테스트 `PixelUiTests`(+2: 프리팹·유물 칸/미니맵이 자리 안에 / 팝업 견본 복제·쿨다운 덮개가 Dim 안) · `CreationOwnershipTests`(`CombatHud.cs` 이유 갱신 + `CombatHudView.cs`) · `OriginalFidelityTests`(`RelicHudStrip.Attach`).
  - ⚠️ 이름 그대로 둘 것: `RelicStrip`·`Minimap`(자리)·`PopupTemplate`(꺼 둔 채)·스킬 칸 `Dim0~2`/`Veil0~2`(같은 번호끼리 짝)·`BossBar` 안 `Fill`/`Trail`/`Name`/`SkullLeft`/`SkullRight`. 스킬 칸 순서 = Z·X·C.
  - 프리팹(`Assets/Resources/UI/Views/CombatHudView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **640 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것. 손 검증: 사냥 HUD 확인.
  - **프리팹 UI 전환 14개 화면 전부 끝(1~14호, 로그 (151)~(164))** — 화면 모양은 `Assets/Resources/UI/Views/*View.prefab`, 메뉴 `ChronoSavior/UI 프리팹/…`로 처음 모양을 짓는다. 실행 중 만든 그림은 `PxSlicedArt`(9-슬라이스)·`PxWhiteArt`(흰 그림)로 복원.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (163)** — **[사용자 세션] 프리팹 UI 13호: 세이브 슬롯 창(`SaveSlotScreen`) — `feature/ui-prefab-saveslot`**(1~12호와 같은 방식).
  - 모양(어두운 막·창 테두리·제목판·닫기, 슬롯 칸 셋 — 묶음 `Slot1~3` 안에 칸 바탕 `Card`·`Title`·`Info`·`Time`·`Continue`·`Reset`)은 프리팹 `Resources/UI/Views/SaveSlotScreenView`.
    칸마다 시나리오 이름·진행 요약·마지막 저장 시각 글자, [이어하기]/[초기화]/닫기 동작, 키보드 순서(1번 이어하기 → 1번 초기화 → 2번 …, 2열 격자)는 그대로 코드(`SaveSlotScreen`).
  - 슬롯 칸은 이제 묶음 하나(`Slot1`…) — 묶음을 옮기면 칸 전체가 같이 움직인다. 칸 안 이름이 짧아졌다(예전 `SlotTitle1`·`Continue1` → `Slot1/Title`·`Slot1/Continue`, 이 이름을 읽는 코드·테스트는 없었다).
  - 슬롯 요약의 캐릭터 이름 "섬영" → **"살수"**(`SaveSlotScreen.Summary`, 2026-11-23 사용자 확인: "살수가 맞는 이름"). 화면에 보이는 "섬영"이 두 곳 더 남아 있다 — 유물 설명 상자의 "섬영 전용"(`Core/ItemDatabase.OwnerName`)·업적 설명 "섬영 빌드 5층 완성"(`Core/Achievements`). 이번 브랜치 범위(세이브 슬롯 창) 밖이라 안 고쳤다 → "확인 필요".
  - ⚠️ 원래부터 있던 것(이번엔 안 바꿈): 요약은 보이는 동안 매 프레임 세이브 파일을 읽는다(`Refresh` → `SaveService.Peek`).
  - 파일별: `UI/Screens/SaveSlotScreen.cs`(Build가 프리팹을 불러 연결, `UsesViewPrefab`, 좌표·색 상수는 뷰로) · **새** `UI/Screens/SaveSlotScreenView.cs`(모양, `ButtonRef.Wire`·`SlotRef`, 예전 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/세이브 슬롯 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹·슬롯 칸 3·제목 / [초기화]는 확인 팝업·닫기) · `CreationOwnershipTests`(`SaveSlotScreenView.cs`).
  - 프리팹(`Assets/Resources/UI/Views/SaveSlotScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **638 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (162)** — **[사용자 세션] 프리팹 UI 12호: 각성창(`AwakenScreen`) — `feature/ui-prefab-awaken`**(1~11호와 같은 방식).
  - 모양(바탕·전신 그림·위 패널, 위 패널 두 얼굴 `SkillDetail`(큰 아이콘·설명·상태·SP·배우기·에디터 전용 SP +1)/`StatDetail`(스탯 5줄), [각성]·[스탯] 탭, 아래 창, 아래 창 두 얼굴 `Tree`(스킬 칸 2줄×5)/`Upgrades`(강화 목록 5줄+가림막·스크롤 나눔선·표시·강화 상세·구매 단위 셋·강화하기), 닫기, 금색·흐린 색)은 프리팹 `Resources/UI/Views/AwakenScreenView`.
    캐릭터별 스킬트리 데이터·칸 틀 그림(배움/열림/막힘)·아이콘·설명·상태·스탯 값·강화 목록/상세·고른 줄/구매 단위 그림·탭 전환·키보드 순서(탭마다 다시 짬)·배우기/구매/SP +1 동작은 그대로 코드(`AwakenScreen`).
  - 강화 목록 줄 간격(`rowStep` 28)·보이는 줄 수(`rowsVisible` 3)·스크롤 표시 범위(`scrollTrackY` 230·`scrollTrackHeight` 108)는 프리팹 값 — 목록 줄 세로 자리와 스크롤 표시 세로 자리는 코드가 이 값으로 정한다(`SetScroll`, 가로·크기는 프리팹 그대로).
  - 에디터 전용 "SP +1"은 9-슬라이스라 `PxSlicedArt`로 복원, 프리팹엔 늘 있고 빌드한 게임에선 화면 코드가 끈다(11호 테스트 버튼과 같다).
  - 테스트가 읽는 공개 API(`NodeFrameName`·`ShowTabForTest`·`StatValueText`·`PickUpgradeForTest`·`BuyForTest`·`BuyEnabled`·`BuyText`·`DetailNameText`·`Before/AfterLevelText`·`ClickNodeForTest`·`ScrollListForTest`·`ListTop`)와 칸 이름(`Node{줄}{층}`·`Icon`·`Row0~4`)은 그대로.
  - 파일별: `UI/Screens/AwakenScreen.cs`(Build가 프리팹을 불러 연결, `UsesViewPrefab`, 좌표·색 상수는 뷰로) · **새** `UI/Screens/AwakenScreenView.cs`(모양, `ButtonRef.Wire/Label`·`NodeRef`·`UpgradeRowRef`·`SetScroll`, 예전 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/각성창 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹·칸 수·SP +1 그림 / 탭 버튼·스크롤 표시·닫기) · `CreationOwnershipTests`(생성 담당 `AwakenScreen.cs` → `AwakenScreenView.cs`, 가림막 포함) · `OriginalFidelityTests`(`SetScroll`).
  - ⚠️ 스킬 칸 순서(`nodes` = 줄 × 5 + 층 − 1)·강화 줄 순서(체력·공격력·이동속도·공격속도·치명타)·스탯 줄 순서(레벨·최대체력·공격력·이동속도·공격속도)는 코드와 짝. `SkillDetail`/`StatDetail`/`Tree`/`Upgrades` 이름·묶음 그대로(코드가 켜고 끈다). 강화 줄은 `Upgrades/List`(가림막) 안에.
  - 프리팹(`Assets/Resources/UI/Views/AwakenScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **636 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것. 손 검증: 로비 "훈련소" 화면 확인.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (161)** — **[사용자 세션] 프리팹 UI 11호: 유물 소환(`RelicScreen`) — 목록형 — `feature/ui-prefab-relic`**(견본 복제는 7호 업적 창, 실행 중 그림 복원은 10호 `PxSlicedArt`와 같은 방식).
  - 모양(바탕·큰 창·제목판·닫기·칸 격자(`Slots` + 견본 칸 `Template`, 열 수 5·간격 37)·쪽 넘김·파편/유물 수 막대·확률 판 4줄·[1]·[10]·에디터 전용 "유물 전부 각성")은 프리팹 `Resources/UI/Views/RelicScreenView`.
    한 쪽 칸 수(30)·칸마다 유물/개수/자물쇠/밝은·어두운 칸·쪽 번호·파편/유물 수·**확률 판의 등급 이름·색·값(데이터 `ItemDatabase`)**·버튼 동작·키보드 격자(칸 0~29 → [1] → [10], 열 수는 프리팹)·설명 상자·소환은 그대로 코드(`RelicScreen`).
  - 등급 ◆는 커서 그림을 흰색으로 칠한 그림(`PxArt.Derive`)인데 이것도 **실행 중 만든 그림이라 프리팹에 안 남는다**(10호 흰 네모와 같은 문제) — **새** `UI/Pixel/PxWhiteArt.cs`(경로만 남겨 불러올 때 다시 만듦) + `PxArt.White(path)`(같은 "white" 캐시를 쓰는 짧은 길). 쪽 넘김·테스트 버튼·확률 이름표의 9-슬라이스는 `PxSlicedArt`.
  - 칸 모양은 **새** `UI/Screens/RelicSlotView.cs`(버튼·◆ 테두리·◆·자물쇠·개수, `Wire`가 흰 그림 복원 후 버튼 연결).
  - 에디터 전용 "유물 전부 각성" 버튼은 프리팹엔 늘 있고, 빌드한 게임에선 화면 코드가 끈다(예전엔 빌드에서 아예 안 지었다 — 보이는 결과는 같다).
  - 테스트가 읽는 공개 API(`PageForTest`·`VisibleSlotCount`·`OwnedCountText`·`ShardText`·`Open`·`Close`·`IsOpen`)와 칸 이름(`Slot0~29`)·`Lock`·`RateValue0`은 그대로.
  - 파일별: `UI/Screens/RelicScreen.cs`(Build가 프리팹을 불러 복제·연결, `UsesViewPrefab`, 좌표·색 상수는 뷰로, `NavColumns`는 프리팹 열 수) · **새** `UI/Screens/RelicScreenView.cs`(모양, `BuildSlots`·`SlotRect`·`RectOf`, 예전 좌표는 `CreateFromCode`로) · **새** `UI/Screens/RelicSlotView.cs` · **새** `UI/Pixel/PxWhiteArt.cs` · `UI/Pixel/PxArt.cs`(+`White`, 최소 공용 변경) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/유물 소환 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹·견본 30칸 복제·실행 중 그림 복원·확률 판 데이터 / 쪽 넘김·칸 설명 상자·닫기) · `CreationOwnershipTests`(`RelicScreenView.cs`) · `OriginalFidelityTests`(`BuildSlots`·`RelicScreenView.RectOf`·`PxArt.White`).
  - ⚠️ 견본 칸 이름은 `Template`(**"Slot"으로 시작하면 안 됨** — 기존 테스트가 "Slot"으로 시작하는 버튼을 30개로 센다), 꺼 둔 채. `Slots`·버튼은 판(Board)의 직접 자식, 왼쪽 위 기준(설명 상자 자리 계산). 확률 줄 순서 = 노말·레어·에픽·레전드.
  - ⚠️ 기존 실패 `Relic_Layout_…`(노말 확률 기대 55%, 실제 70%)는 이번 변경과 무관하게 그대로 실패한다("확인 필요" 참고).
  - 프리팹(`Assets/Resources/UI/Views/RelicScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **634 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것. 손 검증: 로비 "가챠" 화면 확인.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (160)** — **[사용자 세션] 프리팹 UI 10호: 로비 HUD(`LobbyHud`) — `feature/ui-prefab-lobbyhud`**(1~9호와 같은 방식, 견본 복제는 7호 업적 창과 같은 방식).
  - 모양(멸망 판·캐릭터 정보 판·빠른 버튼 셋·미니맵·건물 앞 안내·건물 글씨 견본·경험치 바)은 프리팹 `Resources/UI/Views/LobbyHudView`.
    글자 내용(남은 기간·다음 원정·캐릭터·돈)·경험치 비율·미니맵 건물/캐릭터 점 가로 자리·건물 글씨 자리(매 프레임 월드 따라감)·빠른 버튼 동작은 그대로 코드(`LobbyHud`).
  - 미니맵은 묶음 `Minimap`(판·땅 선·건물 견본 `BuildingTemplate`·캐릭터 점 `Player`, 안쪽 좌표는 미니맵 왼쪽 위 기준) — 묶음을 옮기면 통째로 움직인다. 건물 칸은 견본을 건물 수만큼 복제하고 **가로만** 코드가 정한다(세로·크기는 견본). 가로 범위 = 미니맵 폭 − 여백(`minimapInset`, 2)×2.
  - 건물 이름·"F / ↑" 글씨는 견본(`BuildingNameTemplate`·`BuildingDoorTemplate`, 꺼 둔 채)을 건물 수만큼 복제해 견본 바로 뒤에 둔다(그리는 순서 유지). 자리는 매 프레임 코드가 월드 위치로 옮기므로 견본은 크기·글꼴·색만 쓰인다.
  - 경험치 채움 폭 = 비율 × 바탕(`ExpBack`) 폭(예전엔 638 고정 — 폭을 안 바꾸면 같다).
  - 테스트가 리플렉션으로 읽는 `playerDot`(`WorldViewTests`)·`Camera` 속성은 그대로.
  - 파일별: `UI/Screens/LobbyHud.cs`(Build가 프리팹을 불러 연결·복제, `UsesViewPrefab`, 좌표·색 상수는 뷰로 이동) · **새** `UI/Screens/LobbyHudView.cs`(모양, `ButtonRef.Wire`·`Clone`·`MinimapX`·`SetExp`, 예전 좌표는 `CreateFromCode`로) · **새** `UI/Pixel/PxSlicedArt.cs`(9-슬라이스 그림을 프리팹에서 다시 만들기, 아래 1차 검증) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/로비 HUD 만들기`, 색만 칠한 칸 9개) · 테스트 `PixelUiTests`(+2: 프리팹·건물 수만큼 복제·견본 꺼짐·빠른 버튼 셋이 창을 엶 / 경험치 바 = 바탕 폭 × 비율·미니맵 건물 칸이 미니맵 안) · `CreationOwnershipTests`(`LobbyHudView.cs`, 복제 포함) · `OriginalFidelityTests`(`LobbyHudView.Clone`·`MinimapX`·`SetExp`).
  - ⚠️ 견본 셋은 **꺼 둔 채**, 이름 그대로(`BuildingTemplate`·`BuildingNameTemplate`·`BuildingDoorTemplate`). 글씨 견본은 판(Board)의 직접 자식으로(월드 위치 계산이 판 좌표). 빠른 버튼 순서(캐릭터·업적·설정)는 코드와 짝.
  - **1차 검증(2026-11-23, 사용자 에디터)**: PlayMode 632 / 3 / 2 통과, 창은 열리는데 **빠른 버튼 셋이 흰 네모**로 보였다.
    원인: 버튼 그림이 9-슬라이스(`PxArt.Sliced`)인데 이건 **실행 중에 만든 그림**이라 프리팹에 저장되지 않는다(저장하면 그림 칸이 비어 흰 네모). 그림 확인(`CheckArt`)은 저장 전 그림을 봐서 못 잡았다.
    고침: **새** `UI/Pixel/PxSlicedArt.cs` — 프리팹엔 그림 경로·테두리만 남기고, 불러올 때(Awake, 그리고 뷰의 `Wire`가 버튼 연결 직전에 한 번 더) 9-슬라이스 그림을 다시 만들어 넣는다. 에디터(플레이 전)에선 저장 안 되는 `overrideSprite`로 미리 보여 줘 프리팹 파일은 안 바뀐다.
    `LobbyHudView.CreateFromCode`가 빠른 버튼에 이걸 붙인다 → **프리팹을 메뉴로 다시 만들어야(덮어쓰기) 반영된다.** 테스트도 빠른 버튼 그림이 비지 않았는지·9-슬라이스인지 본다.
    ⚠️ 뒤 순서의 `RelicScreen`(페이지 버튼·확률 판·테스트 버튼)·`AwakenScreen`(SP +1 테스트 버튼)도 `PxArt.Sliced`를 쓴다 — 옮길 때 같은 방식으로.
  - **2차 검증(2026-11-23, 사용자 에디터)**: 프리팹을 메뉴로 다시 만들고(덮어쓰기, `Assets/Resources/UI/Views/LobbyHudView.prefab` + `.meta`, YAML 손작성 없음) 컴파일 통과 · PlayMode **632 통과 / 3 실패 / 2 건너뜀**(실패 3은 `main`에서 넘어온 것, 건너뜀 2는 성능 측정) · 로비 빠른 버튼 그림·동작 손 확인.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (159)** — **[사용자 세션] 프리팹 UI 9호: 캐릭터 선택(`CharacterSelectScreen`) — `feature/ui-prefab-character`**(1~8호와 같은 방식).
  - 모양(먹색 바탕·직업 일러스트 배경·왼쪽 위 틀/아이콘/이름/"준비 중"·계열 칸 둘·선택칸 넷과 이름·"선택" 버튼·계열 설명 창, 금색·잠긴 이름 불투명도)은 프리팹 `Resources/UI/Views/CharacterSelectScreenView`.
    캐릭터 표(이름·그림 키·계열)·고른 캐릭터에 따라 배경/아이콘/이름/계열/설명 바꾸기·버튼 동작·키보드 순서(선택칸 1~4 → 선택)·고르기(세이브 저장)는 그대로 코드(`CharacterSelectScreen`).
  - 계열 칸은 이제 묶음 `Type0`·`Type1`(틀·아이콘·이름·마우스 올림 자리 `Hover`) — 묶음을 옮기면 안쪽이 같이 움직이고, 없는 캐릭터(히어로)를 볼 땐 묶음째 숨긴다(예전엔 네 조각을 따로 숨김 — 보이는 결과는 같다).
  - 선택칸의 아이콘·이름은 처음 모양에 박히고 실행 중엔 안 바꾼다(예전과 같다). 처음 모양은 캐릭터 표를 `CharacterSelectScreen.CardCount`·`CardLook`으로 읽어 짓는다(표가 한 곳에만 있게).
  - 계열 칸의 마우스 올림 알림(`HoverArea`)은 화면 안쪽 클래스라 프리팹에 저장할 수 없어 **실행 중에 붙인다**(`CreationOwnershipTests`에 `CharacterSelectScreen.cs` 이유 갱신).
  - 공개 API(`Open`·`Close`·`IsOpen`·`Selectable`)와 테스트가 리플렉션으로 부르는 `Pick`은 그대로.
  - 파일별: `UI/Screens/CharacterSelectScreen.cs`(Build가 프리팹을 불러 연결, `UsesViewPrefab`·`CardCount`·`CardLook`, 좌표·색 상수는 뷰로 이동) · **새** `UI/Screens/CharacterSelectScreenView.cs`(모양, `ButtonRef.Wire`·`TypeRef`, 예전 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/캐릭터 선택 만들기`, 그림 없는 칸 `Background`·`Hover`) · 테스트 `CharacterSelectTests`(+2: 프리팹·선택칸 순서·계열 칸 마우스 올림 설명 창 / 한 번 누르면 보기만·잠긴 히어로 칸은 마우스로 안 눌림·선택 버튼이 고르고 닫음, 둘 다 포인터 이벤트 끔) · `CreationOwnershipTests` · `OriginalFidelityTests`(`CardLook`).
  - ⚠️ `Type0`·`Type1` 안의 `Hover`는 이름 그대로(마우스 올림 자리). `Tooltip`은 판(Board)의 마지막 자식으로 둬야 다른 칸 위에 그려진다. 선택칸 순서를 바꾸지 말 것(코드의 캐릭터 표 순서와 짝).
  - 프리팹(`Assets/Resources/UI/Views/CharacterSelectScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **630 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것. 손 검증: 로비 "캐릭터" 화면 동작 확인.
    사용자 관찰(예전부터 같은 동작, 이번엔 안 바꿈): 마우스로 선택칸을 누르면 바로 그 캐릭터로 바뀐다 — 마우스를 올리는 순간 그 칸이 "보는 칸"이 되므로(`OnNavChanged`) 첫 클릭이 곧 고르기다.
    방향키로 움직이면 고른 칸 음영만 바뀌고, 노란 이름은 **지금 캐릭터** 표시라 고정이다. 바꿀지는 사용자가 정한다(아래 "확인 필요"의 스테이지 칸 항목과 같은 묶음으로 다룰 수 있음).
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (158)** — **[사용자 세션] 프리팹 UI 8호: 스테이지 선택(`StageSelectScreen`) — `feature/ui-prefab-stage`**(1~7호와 같은 방식).
  - 모양(배경·지도·챕터 리본 5개·▼·일반 쪽 `Normal` 전부·보스 쪽 `Boss` 전부, 리본 글자·고른 칸·잠긴 칸·진행 점 색, ▼ 자리 보정 `markerOffset`(24,-19))은 프리팹 `Resources/UI/Views/StageSelectScreenView`.
    무엇을 보여 줄지(챕터·스테이지 글자, 몬스터·보스 그림, 진행도, 잠김 문구), 일반/보스 쪽 켜기, 버튼 동작, 키보드 순서(◀ · 1~5 · ▶ · 원정 / 보스 ◀ · 보스 · ▶ · 원정)는 그대로 코드(`StageSelectScreen`).
  - ▼는 이제 **프리팹의 리본 자리 + `markerOffset`**에서 계산한다(예전엔 코드의 좌표 표) — 에디터에서 리본을 옮기면 ▼도 따라간다. 진행도 막대는 **채움 칸 폭**을 도트 단위로 나눠 채운다(예전엔 200 고정 — 크기를 안 바꾸면 같다).
  - 리본의 마우스 내림 알림(`RelicCellHover`)은 그 클래스가 `RelicHudStrip.cs` 안에 있어 프리팹에 저장할 수 없으므로 **실행 중에 붙인다**(그래서 `CreationOwnershipTests`에 `StageSelectScreen.cs`가 이유를 바꿔 남는다).
  - 공개 API(`Open`·`Close`·`IsOpen`·`Catalog`·`NextPlay`·`MonstersOf`·`TryEnter` 두 개)와 테스트가 리플렉션으로 읽는 비공개 필드(`mobs`·`frames`·`stage`·`bossPortrait`·`Step`)는 이름·타입 그대로.
  - 파일별: `UI/Screens/StageSelectScreen.cs`(Build가 프리팹을 불러 연결, `UsesViewPrefab`, Figma 좌표·색 상수는 뷰로 이동) · **새** `UI/Screens/StageSelectScreenView.cs`(모양, `ButtonRef.Wire`·`MarkerPositionFor`·`SetProgress`, 예전 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/스테이지 선택 만들기`, 그림 없는 칸 `Letterbox`·`Mob0~2`·`Portrait`) · 테스트 `PixelUiTests`(+2: 프리팹에서 모양·▼가 마우스 올린 리본을 따라감 / 버튼·키보드 순서·▶ 보스 쪽·◀ 되돌아옴, 둘 다 포인터 이벤트 끔) · `CreationOwnershipTests`(`StageSelectScreen.cs` 이유 갱신 + `StageSelectScreenView.cs`) · `OriginalFidelityTests`(`MarkerPositionFor`).
  - ⚠️ 리본(`Chapter1~5`)과 `Marker`는 판(Board)의 직접 자식·왼쪽 위 기준으로 둘 것(▼ 계산이 같은 부모의 anchoredPosition을 쓴다). `Normal`/`Boss`는 이름 그대로(코드가 켜고 끈다). 몬스터·보스 그림 칸은 그림 없이 두는 게 정상(실행 중 채움).
  - 프리팹(`Assets/Resources/UI/Views/StageSelectScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **628 통과 / 3 실패 / 2 건너뜀**(건너뜀 2 = 성능 측정 `Slot3_*`) — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요"). 손 검증: 로비 "던전" 화면 동작 확인.
    마우스 올리면 숫자가 노래지는 것·키보드로 칸 지정 후 들어가는 방식은 원래부터 어색한 동작이라 나중에 고치기로(위 "확인 필요").
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-23 (157)** — **[사용자 세션] 프리팹 UI 7호: 업적 창(`AchievementsScreen`) — 첫 목록형 — `feature/ui-prefab-achievements`**.
  - **목록형 방식(이후 목록 화면들의 기준)**: 창 프리팹 `Resources/UI/Views/AchievementsScreenView` 안에 목록 자리 `List`와 **견본 줄 `List/RowTemplate`(꺼 둔 채, `AchievementRowView`)**을 둔다. 실행하면 견본을 **업적 수만큼 복제**해(`BuildRows`) `List` 왼쪽 위부터 격자(열 수·칸 크기는 프리팹 칸)로 놓는다.
    견본 하나를 고치면 모든 줄이 바뀌고, 업적이 늘어도 프리팹을 안 고쳐도 된다. 줄을 따로 프리팹 파일로 빼지 않은 건 창 하나 안에서 같이 보고 고치기 쉬워서(필요해지면 나눈다).
  - 모양(막·창 틀·제목·요약 줄·닫기·목록 자리·견본 줄, 줄 글자 색 두 가지, 열 수·칸 크기·설명 상자 폭)은 프리팹. 글자 내용(★/☆ 이름·달성 수·누적 기록)·색칠·키보드 격자·설명 상자 띄우기·닫기 동작은 코드(`AchievementsScreen`).
  - 파일별: `UI/Screens/AchievementsScreen.cs`(Build가 프리팹 불러 줄 복제·연결, `UsesViewPrefab`·`RowCount`) · **새** `UI/Screens/AchievementsScreenView.cs`(창 모양, `BuildRows`·`TooltipAnchor`·`WireClose`, 예전 좌표는 `CreateFromCode`로) · **새** `UI/Screens/AchievementRowView.cs`(줄 하나 — 버튼·글자 참조, `Wire`·`Show`) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/업적 창 만들기`) · 테스트 `PixelUiTests`(+2: 프리팹·견본에서 업적 수만큼 줄 / 2열 격자·설명 상자·닫기) · `CreationOwnershipTests`(생성 담당 `AchievementsScreen.cs` → `AchievementsScreenView.cs`, 견본 복제 포함) · `OriginalFidelityTests`(`BuildRows`·`TooltipAnchor`).
  - ⚠️ `List`는 판(Board)의 직접 자식·왼쪽 위 기준으로, 견본 줄 이름 `RowTemplate`·닫기 이름 `Close`는 바꾸지 말 것. 견본 줄은 **꺼 둔 채** 둔다(켜 두면 빈 줄 하나가 더 보인다).
  - 프리팹(`Assets/Resources/UI/Views/AchievementsScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음). 견본 줄은 꺼진 채, 좌표 전부 정수, 값은 처음 모양 그대로.
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **628 통과 / 3 실패 / 0 건너뜀**(이번엔 성능 측정 `Slot3_*` 둘도 돌아 통과) — 새 테스트 2개와 포인터 끈 6개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 로비 "업적" 창의 모양·줄·방향키 격자·설명 상자·마우스·닫기/ESC, 견본 줄 편집이 모든 줄에 반영되는 것 확인.
  - 테스트 고침(2026-11-23): `Result_ButtonsKeepOrder`가 "처음엔 마을로 Expected 1 But was 0"으로 실패 — 실제 마우스가 Game 창 버튼 위에 있어 EventSystem이 마우스 올림을 보낸 것(11-22 타이틀 테스트와 같은 원인). 1~7호에서 "처음 고른 칸"·마우스 올림 순서를 보는 새 테스트 6개(`PauseMenu_ButtonsKeepOrderAndActions`·`Title_MenusKeepOrderAndActions_CursorFollows`·`Popup_TextsAndNavOrderKept`·`Regression_ButtonsKeepOrderAndActions`·`Result_ButtonsKeepOrder`·`Achievements_RowsInGrid_TooltipOnSelect_CloseWorks`)는 시작할 때 포인터 이벤트를 끈다.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-23 (156)** — **[사용자 세션] 프리팹 UI 6호: 사냥 결과 창(`RunResultScreen`) — `feature/ui-prefab-result`**(1~5호(151~155)와 같은 방식).
  - 모양(어두운 막·창 틀·띠·제목/스테이지/시간 자리·붕괴 원인 줄·칸 셋·통계 이름표/나눔선/상자·진행 막대(바탕·채움·틀·글자)·진행도 이름표·버튼 둘, 제목 색 두 가지(쓰러짐 붉음·평소 흰색))은 프리팹 `Resources/UI/Views/RunResultScreenView`.
    글자 내용(끝난 이유에 따라 제목·칸 순서·버튼 글자가 바뀐다)·막대 채움(채움 칸 폭을 정수 도트로)·버튼 동작(다시 입장 = 같은 스테이지, 마을로 = 로비)·←/→ 순서는 코드(`RunResultScreen`). 이름은 예전과 똑같이 둬서(`Title`·`Cause`·`CellLabel0~2`·`StatLabel0~2`·`BarText0`·`Retry`·`Ok`) 기존 테스트 그대로.
    > 이번엔 창 안 요소를 묶지 않았다(판 기준 좌표 그대로) — 예전 테스트가 찾는 이름·구조를 바꾸지 않으려고. 창째 옮기려면 나중에 따로.
  - 파일별: `UI/Screens/RunResultScreen.cs`(Build가 프리팹 불러 연결, `UsesViewPrefab`) · **새** `UI/Screens/RunResultScreenView.cs`(글자·막대·버튼 참조, 색 칸, `WireResultButton`·`SetProgress`, Figma 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/결과 창 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹에서 한 벌만 / 버튼 순서) · `CreationOwnershipTests`·`OriginalFidelityTests`(`RunResultScreenView`·`WireResultButton`·`SetProgress`).
  - 프리팹(`Assets/Resources/UI/Views/RunResultScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **624 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 사냥을 끝내 띄운 결과 창의 모양·글자·진행 막대·←/→·Enter/Z·마우스, 프리팹 편집 반영 확인(사용자 "다 됨").
  - **모양 변경(사용자, 2026-11-23, 프리팹에서 직접)**: 진행 막대 묶음을 옮겼다 — 막대(`BarBack0`·`BarFrame0`·`BarText0`) (340,223)→(353,248), 채움 `BarFill0` (339,223)→(352,248), 이름표(`ProgressPlate`·`ProgressLabel`) (335,203)→(352,220)(판 왼쪽 위 기준, y는 아래로).
    드래그로 생긴 소수 좌표를 정수로 맞췄다 — **프리팹 좌표·크기는 정수로**(도트가 흐려지지 않게). 코드의 `CreateFromCode` 좌표는 처음 모양 그대로(프리팹이 원본).
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-23 (155)** — **[사용자 세션] 프리팹 UI 5호: 설정 창(`SettingsWindow`) — `feature/ui-prefab-settings`**(1~4호(151~154)와 같은 방식).
  - 모양(어두운 막·창 틀·제목판·X·설정 줄 다섯·◀▶·음량 막대 셋(바탕·채움·손잡이·누르기 칸 `PxSlider`)·숫자칸·나눔선·적용, 줄 이름 색 두 가지)은 프리팹 `Resources/UI/Views/SettingsWindowView`.
    줄마다 `Row0`~`Row4`(480×32) 아래 줄 왼쪽 위 기준으로 놓아 **줄 하나를 통째로 옮길 수 있다**(예전엔 판 기준 좌표 — 화면상 위치는 같다). 음량 손잡이는 같은 줄 막대 바탕(`VolumeBack`)의 자리·폭을 읽어 놓으므로 막대를 옮겨도 따라간다.
    값(화면 모드·해상도·음량 숫자·채움·손잡이)·고른 줄 색칠·동작(X/적용 = 닫기, ◀▶ = 값 바꾸기, 막대 = 누르고 끌기)·키보드(↑/↓ 줄, ←/→ 값)는 코드(`SettingsWindow`). 공개 API(`Open`·`Close`·`IsOpen`·`VolumeShown`·테스트 창구) 그대로 — 단 `KnobXForTest`는 이제 **줄 안 좌표**(기존 테스트는 상대 비교라 영향 없음).
  - 파일별: `UI/Screens/SettingsWindow.cs`(Build가 프리팹 불러 연결, `UsesViewPrefab`) · **새** `UI/Screens/SettingsWindowView.cs`(줄 이름·값·◀▶·음량·X·적용 참조, 색 칸, `WireSettings`·`ShowVolume`, Figma 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/설정 창 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹에서 한 벌만 / 음량 막대·X 동작) · `CreationOwnershipTests`(생성 담당 `SettingsWindow.cs` → `SettingsWindowView.cs`) · `OriginalFidelityTests`(`WireSettings`).
  - ⚠️ 버튼 이름 `Apply`·`Close`는 바꾸지 말 것(테스트가 이름으로 찾는다).
  - 프리팹(`Assets/Resources/UI/Views/SettingsWindowView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **622 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 설정 창 모양·↑/↓(줄 색)·←/→·◀▶·음량 막대 끌기·X/적용/ESC 닫기, 프리팹 편집(줄 이동) 반영 확인.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-23 (154)** — **[사용자 세션] 프리팹 UI 4호: 시간 회귀 창(`RegressionScreen`) — `feature/ui-prefab-regression`**(1~3호(151~153)와 같은 방식).
  - 모양(어두운 막·창 틀·제목판·부제·큰 막대 둘·작은 막대 둘(아이콘)·취소/회귀 버튼)은 프리팹 `Resources/UI/Views/RegressionScreenView`. 창 안 요소는 전부 `Window`(512×304) 아래 창 왼쪽 위 기준으로 놓아 **`Window` 하나를 옮기면 창 전체가 움직인다**(예전엔 판 기준 좌표에 창 위치를 더해 놓았다 — 화면상 위치는 같다).
    값(이전 최고·회귀 후 스테이지·파편·최고 레벨·처치 수)·회귀 버튼 글자/눌림 가능·동작(취소 = 닫기, 회귀 = `DoRegression` + 저장 + 알림)·←/→ 순서(취소 → 회귀)는 코드(`RegressionScreen`). 공개 API(`Open`·`Close`·`IsOpen`·`ValueText`·`HighestClearedLabel` 등) 그대로.
  - 파일별: `UI/Screens/RegressionScreen.cs`(Build가 프리팹 불러 연결, `UsesViewPrefab`) · **새** `UI/Screens/RegressionScreenView.cs`(값 글자 5·버튼 2·회귀 글자 참조, `WireRegressionButton`, 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/시간 회귀 창 만들기`) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹에서 한 벌만 / 버튼 순서·글자·취소 동작) · `CreationOwnershipTests`·`OriginalFidelityTests`(`RegressionScreenView`·`WireRegressionButton`).
  - ⚠️ 버튼 이름 `Cancel`·`Ok`는 바꾸지 말 것(테스트가 이름으로 찾는다).
  - 프리팹(`Assets/Resources/UI/Views/RegressionScreenView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **620 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 로비 "환생" 건물로 연 창의 모양·값·←/→·Enter/Z·마우스·ESC/취소 닫기, 프리팹 편집(`Window` 이동) 반영 확인. 회귀 실행 자체는 진행을 바꾸므로 손으로 누르지 않았다(코드 경로는 그대로).
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-23 (153)** — **[사용자 세션] 프리팹 UI 3호: 타이틀(`TitleMenu`) — `feature/ui-prefab-title`**(1·2호(151·152)와 같은 방식).
  - 모양(검은 여백·배경·로고·메뉴 판 넷·◆ 커서, 메뉴 글자 색 두 가지·◆ 간격)은 프리팹 `Resources/UI/Views/TitleMenuView`. 메뉴 판 넷은 예전엔 for문으로 지었는데 이제 프리팹에 하나씩 놓여 따로 고칠 수 있다.
    동작(메뉴별 할 일 — 새 원정·불러오기는 세이브 슬롯 창, 설정, 나가기)·↑/↓ 순서·고른 메뉴 색칠·◆ 위치 계산은 코드(`TitleMenu`). ◆는 판 자리(앵커 왼쪽 위)와 글자 폭으로 계산하므로 판을 옮겨도 따라간다.
  - 파일별: `UI/Screens/TitleMenu.cs`(Build가 프리팹 불러 연결, `UsesViewPrefab`; 맨 위 설명에 "11-19부터 새 원정·불러오기는 슬롯 창" 덧붙임) · **새** `UI/Screens/TitleMenuView.cs`(메뉴 판·글자·◆ 참조, 글자 색·◆ 간격 칸, `WireTitleButton`·`PlaceCursor`, Figma 좌표는 `CreateFromCode`로) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/타이틀 화면 만들기`, 그림 없이 색만 칠하는 칸 목록을 화면별로) · 테스트 `PixelUiTests`(+2: 프리팹에서 한 벌만 / 메뉴 순서·글자·동작·◆ 따라감 — 좌표는 고정하지 않고 상대 위치만) · `CreationOwnershipTests`(생성 담당 `TitleMenu.cs` → `TitleMenuView.cs`) · `OriginalFidelityTests`(`WireTitleButton`·`PlaceCursor`).
  - ⚠️ 메뉴 판은 판(Board)의 직접 자식·왼쪽 위 기준(앵커·피벗 0,1)으로 둘 것, 이름 `Cursor`는 바꾸지 말 것(테스트가 찾는다).
  - 프리팹(`Assets/Resources/UI/Views/TitleMenuView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **618 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 타이틀 모양·↑/↓(◆·노란 글자 따라감)·Enter/Z·마우스로 메뉴 넷 동작, 프리팹 편집 반영 확인.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-23 (152)** — **[사용자 세션] 프리팹 UI 2호: 공용 팝업(`CommonPopup`) — `feature/ui-prefab-popup`**(일시정지 시범(151)과 같은 방식, 사용자 "다음 화면 CommonPopup").
  - 모양(반투명 막·창 틀·X·제목/내용 자리·버튼 셋)은 프리팹 `Resources/UI/Views/CommonPopupView`, 글자 채우기·묻기/알림에 따른 버튼 켜고 끄기·콜백 한 번만·X/ESC·키보드 순서(취소 → 큰 확인 → 확인, X는 순서 밖)는 코드(`CommonPopup`). 공개 API(`Confirm`·`Alert`·`AlertIfTransitionFails`)와 테스트 창구(`CancelShown`·`WideShown`·`OkShown`·`DismissForTest`) 그대로.
  - 파일별: `UI/Screens/CommonPopup.cs`(Build가 프리팹 불러 연결, `UsesViewPrefab`) · **새** `UI/Screens/CommonPopupView.cs`(글자 자리·버튼·버튼 글자 참조, `WirePopupButton`, Figma 좌표는 `CreateFromCode`로 옮김) · `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/공용 팝업 만들기` 추가, 화면 목록으로 정리 — 배치 `RunBatch`는 없는 것만 만든다) · 테스트 `UiFigmaUpdateTests`(+2: 프리팹에서 한 벌만 / 글자·키보드 순서) · `CreationOwnershipTests`·`OriginalFidelityTests`(`CommonPopupView`·`WirePopupButton` 등록).
  - ⚠️ 버튼 오브젝트 이름(`Close`·`Cancel`·`OkWide`·`Ok`)과 글자 이름(`Title`·`Body`)은 프리팹에서 바꾸지 말 것 — 기존 테스트가 이름으로 찾는다.
  - 프리팹(`Assets/Resources/UI/Views/CommonPopupView.prefab` + `.meta`)은 사용자가 에디터 메뉴로 만들었다(YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **616 통과 / 3 실패 / 2 건너뜀** — 새 테스트 2개 통과, 실패 3건은 `main`에서 넘어온 것(위 "확인 필요").
    손 검증: 묻기 팝업(세이브 슬롯 창 [초기화] → "슬롯 초기화")의 모양·←/→·Enter/Z·마우스·X/ESC 취소, 프리팹 편집 반영 확인.
    알림 팝업(가운데 큰 확인)은 손으로 띄울 계기가 마땅치 않아(잠긴 챕터는 버튼 위에 "안 열림"이 먼저 뜬다) 기존 테스트 `Popup_Alert_OneWideButton_XAlsoConfirms` 통과로 갈음.
    참고: 타이틀 "새 원정"은 11-19부터 세이브 슬롯 창을 연다(팝업 아님 — `TitleMenu` 맨 위 설명 주석의 "한 번 더 묻고"는 옛 내용).
  - 되돌리기: 프리팹을 지우면 예전 코드 모양(경고만). 통째로는 이 커밋을 `git revert`.

- **2026-11-22 (151)** — **[사용자 세션] 프리팹 UI 시범 1호: 일시정지 화면 — `feature/ui-prefab-pause`**(사용자 "UI 전체를 한 번에 말고, 기존 기능을 유지하며 점진적으로 Prefab 기반으로. 최종 목표는 UI 위치·크기·이미지·텍스트를 Unity Editor에서 직접 고치는 구조. 우선 PauseMenu 하나만").
  - 구조: 화면 컴포넌트(main 기준 14개 — SaveSlotScreen 포함)는 그대로 `00_Persistent/PixelUI`에 둔다(씬·`PxScreens.All`·`SceneSetupValidator` 안 바뀜). 화면의 **모양**만 프리팹으로 — `PxScreen.LoadView<T>(path)`가 `Resources/UI/Views/`에서 불러 `Root` 아래에 붙인다. 버튼 동작·키보드 순서·켜고 끄기는 코드(`PauseMenu`)가 연결한다.
  - 파일별: `UI/Pixel/PxScreen.cs`(+`LoadView`) · `UI/Screens/PauseMenu.cs`(Build가 프리팹 불러 버튼 연결, 프리팹 없으면 경고 + 예전 코드 모양, `UsesViewPrefab`) · **새** `UI/Screens/PauseMenuView.cs`(모양 컴포넌트 — 버튼 배열·`WireButton`, Figma 좌표는 `CreateFromCode`로 옮김) · **새** `Editor/BuildUiViewPrefabs.cs`(메뉴 `ChronoSavior/UI 프리팹/일시정지 화면 만들기`, 배치 `ChronoSavior.Editor.BuildUiViewPrefabs.RunBatch` — 에디터 API로 저장, 이미 있으면 안 덮어씀) · 테스트 `PixelUiTests`(+2: 프리팹에서 온다·한 벌뿐 / 버튼 순서·동작) · `CreationOwnershipTests`(PxScreen·PauseMenuView 생성 담당 추가, UiBuild 설명 갱신) · `OriginalFidelityTests`(`LoadView`·`WireButton` 호출 검사).
  - 프리팹(`Assets/Resources/UI/Views/PauseMenuView.prefab` + 폴더 `.meta`)은 사용자가 에디터 메뉴로 만들었다(2026-11-23, YAML 손작성 없음).
  - **검증(2026-11-23, 사용자 에디터)**: 컴파일 통과 · PlayMode **613 통과 / 4 실패 / 2 건너뜀** — 새 테스트 2개(`PauseMenu_LayoutComesFromViewPrefab`·`PauseMenu_ButtonsKeepOrderAndActions`)와 `CreationOwnershipTests`·`OriginalFidelityTests` 통과.
    실패 4건은 이 브랜치와 무관한 `main`(150 병합, 테스트 미실행) 쪽 — 아래 "확인 필요"에 정리. 건너뜀 2건은 성능 측정(`Perf/SlotPerfProbe` `Slot3_*`).
    손 검증(사용자, 2026-11-23)도 끝: 실제 플레이에서 ESC → ←/→·Enter/Z·마우스로 버튼 셋 동작, 겉모습, 프리팹을 에디터에서 고쳐 게임에 반영되는 것까지 확인.
  - **`main`에 병합(2026-11-23, fast-forward — `main`이 브랜치 시점 8629021에서 안 움직여 충돌 없음).** 사용자 결정: 실패 4건(`main`에서 넘어온 것, 위 "확인 필요")은 그대로 두고 합친다 — "병합 전 전체 테스트 통과" 규칙의 예외, 이 브랜치가 만든 실패는 0건.
  - 되돌리기: 프리팹을 지우면 예전 코드 모양으로 돌아간다(경고만). 통째로는 이 커밋을 `git revert`.
- **2026-11-22 (150)** — **[사용자 세션] feature/relics(유물·세이브 슬롯·챕터 구조·최적화) ↔ 팀원 main(144~149 드라이브 새 그림 창들) 병합.**
  - 충돌 정리: 전투 HUD는 팀원 새 배치(체력 막대·골드·보스 이름 줄) 위에 스테이지 표시("1-3 토벌 37/100", 중간 보스전 "1-5 중간 보스")와 값이 바뀔 때만 갱신을 얹었다.
    회귀창 큰 막대는 챕터 구조에 맞게 **왼쪽 = 가장 멀리 깬 스테이지(예: 2-보스), 오른쪽 = 회귀 뒤 이어서 할 스테이지(예: 3-1)** — 149의 "회귀 후 stage 1"은 이제 사실이 아니다(진행이 남는다).
    가챠창은 팀원 새 배치 + 유물 설명(전용·갈래·랭크·켜짐)과 에디터 전용 "유물 전부 각성" 버튼(자리는 새 배치와 겹치는지 눈으로 확인 필요).
    공격력 계산은 팀원이 나눈 `AtkAt`(강화 미리보기용) 밖에서 유리 서약 배수를 곱한다.
  - 검증: Unity 에디터가 열려 있어 배치 테스트를 못 돌렸다(사용자가 테스트 중) — **닫으면 전체 테스트를 돌려 확인할 것.**

- **2026-11-22 (149)** — **[나] 회귀창("회귀 결과") 재구성 — 드라이브 새 그림 + 사용자 스크린샷**(드라이브 대조 5번째 창. 좌표는 스크린샷에서 쟀다, 창 왼쪽 위 기준 ±1도트).
  - **그림**: 제목판은 기존 `Common/title_plate`와 같은 그림, 창 틀은 `Common/window_tall`(512×304). **새로**: `Regression/info_large`(400×48 큰 막대)·`info_small`(184×48 작은 막대)·`button`(96×32, 기존 `Common/button`과 30픽셀 다름). 옛 `Regression/frame.png`는 이제 안 쓴다(지우지 않음 — .meta 정리는 사용자 쪽).
  - **`RegressionScreen`**: 제목판 + "회귀 결과"(24) · 부제(13) · 큰 막대 둘(이전 최고 스테이지 ⟫ 회귀 후 스테이지 / 획득한 파편) · 작은 막대 둘(최고 레벨 · 총 처치 수, 왼쪽에 `Icons/star`·`Icons/skull` 32×32) · 아래 버튼 둘(취소 · 회귀). 동작(`DoRegression`·소프트락 방지·`HighestStage`/`HighestLevel` 정적 함수)은 그대로.
  - **테스트**: `Regression_ShowsStageBeforeAfter_Shards_Level_Kills`(새 프로필의 다섯 값). 컴파일·실행은 못 했다(사용자가 돌릴 것).
  - **확인 필요**: ① 스크린샷 오른쪽 큰 막대의 글자가 왼쪽과 같은 "이전 최고 스테이지"로 보여 의미를 알 수 없었다 → **"회귀 후 스테이지 stage 1"**(회귀하면 지역 진행이 비워지는 사실)로 넣었다. 디자이너 의도(예: 회귀 후 시작 스테이지가 달라지는가)를 확인. ② 막대 사이 화살표 그림은 그림 파일이 없어 글자 ">>>"로 대신. ③ 스테이지·파편 막대의 아이콘은 스크린샷에 없어 생략. ④ 버튼 글자는 스크린샷이 비어 있어 예전 문구 유지. ⑤ 글자 크기는 스크린샷에서 어림.
- **2026-11-22 (148)** — **[나] 가챠창(유물 소환) 재구성 — 드라이브 새 그림 + 사용자 스크린샷**(드라이브 대조 4번째 창. 좌표는 스크린샷에서 쟀다, 창 왼쪽 위 기준 ±1도트).
  - **그림**: 창 틀·제목판·닫기·닫기 X·자물쇠는 이미 있는 `Common/window_tall`(6도트 달라져 교체)·`title_plate`·`close_frame`·`Icons/close_x`·`Relic/lock`과 같은 그림이라 그대로 쓴다. `Relic/slot`을 새 유물칸으로 교체, **새로**: `slot_off`(유물칸 비활성화)·`grid_panel`(유물칸 백그라운드 220×236)·`info_bar`(유물 설명 240×32)·`rate_panel`(유물 확률 백그라운드 240×120)·`pull1`·`pull10`. 옛 `Relic/panel`(288×328)은 안 쓴다(남겨 둠, 정리는 사용자와).
  - **배치**(`RelicScreen` 전면 재작성): 창 (64,36) · 제목판 "유물 소환"(20) · 닫기(40×40) · 왼쪽 **6줄×5열 = 30칸**(칸 32·간격 5, 판 안 20/8 여백) · 오른쪽 막대 2개("보유 시간의 파편: N" 아이콘 16×16 + 글자 13 / "보유 유물 수: n/35") · 확률 판(노말/레어/에픽/레전드 + 큰 숫자 16, 줄 사이 가는 선, 위에 걸친 "유물 확률" 이름표) · [1]·[10] 버튼. 없는 유물 = 어두운 칸 + 자물쇠(예전 "?"→자물쇠 흐름 그대로), 있는 유물 = 밝은 칸 + 등급색 ◆ + 개수/MAX.
  - **스크린샷에 없어서 내가 정한 것**: ① 35종이라 30칸이 한 쪽에 안 들어가 **두 쪽** — 격자 밑 작은 `<` `>`와 **마우스 휠**로 넘긴다. ② 소환 결과(예전 "최근 결과" 글자)는 자리가 없어 **팝업**(같은 유물은 "이름 ×2"로 묶음). ③ 1회·10회 값·천장(예전 "1회 개방에 파편 N개 · 천장 a/b")은 버튼에 글자가 "1"/"10"뿐이라 **버튼을 고르면 뜨는 설명 상자**에.
  - **확인 필요**: ① 스크린샷은 "7/30"(30종 가정?) — 원본은 35종. ② 스크린샷 확률 70·27·2·1%는 Figma 옛 값 — 코드는 **원본 55·30·12·3%** 그대로(사용자 확인 전, 예전 주석과 같음). ③ 스크린샷 첫 칸 옆 떠 있는 자물쇠와 파랑 보석 칸은 시안 장식으로 보고 안 만들었다(보석은 우리 ◆). ④ 스크린샷의 [10] 버튼이 주황인 건 그림 그대로 — 선택 표시인지 원래 색인지 모름. ⑤ 옛 그림 상세 설명은 칸을 고르면 뜬다(이름·효과, 미획득은 "미확인 유물").
  - 테스트: `UiFigmaUpdateTests.Relic_Layout_30SlotsPerPage_TwoPages_UnownedIsDarkWithLock`(30칸·둘째 쪽 남은 수·보유 수/파편 글자·처음엔 전부 어두운 칸·노말 55%). 기존 `NewDotIcons_DrawnOneToOne`의 자물쇠 확인은 그대로 맞아야 한다. 이 세션은 컴파일·실행을 못 했다.

- **2026-11-22 (147)** — **[나] 각성창·스탯창 — 드라이브 새 그림 + 스탯 탭 재구성**(드라이브 대조 3번째 창. 배치는 사용자가 보낸 스탯 탭·각성 탭 스크린샷에서 쟀다 — Figma가 최신이 아니라서. ±1도트).
  - **그림**: `Resources/Art/Figma/UI/Awaken/`의 `stat_window`(공용 설명창)·`skill_window`(공용 강화창)·`desc_window`(스킬 설명창)·`sp_box`(소모 스킬 포인트)·`learn_button`(강화 버튼)·`node_open`(=드라이브 미획득)·`node_learned`(=획득)를 새 판으로 교체(모서리·테두리만 달라졌다), `node_locked`는 새 미획득 테두리를 ×0.7로 어둡게 만든 파생본, `node_cursor`(금테)는 드라이브 선택된 스킬 테두리와 같은 색이라 그대로. **새로 들어온 것**: `tab_button`(각성 & 스탯 버튼 64×64 — 예전엔 `Common/icon_frame`을 빌려 썼다), `stat_bar`(스탯 수치 바 360×24), `stat_value_box`(수치 전후 48×24), `stat_detail`(강화창 스탯 144×96), `row_on/row_off`(강화 선택/미선택 128×24), `mult_on/mult_off`(배율 36×16), `buy_button`(스탯 강화 버튼 120×16).
  - **[각성] 탭**: 배치는 스크린샷과 그대로 같아서(위 패널·큰 칸·설명·SP·배우기·칸 2줄×5, 칸 좌표 62 간격까지) 그림만 바뀌었다. 코드 변화: 설명 상자·SP 상자를 `skillDetail`로 옮겼다(스탯 탭에선 위 패널을 스탯 바가 쓰므로 같이 꺼져야 한다).
  - **[스탯] 탭**(스크린샷): 위 패널 = 스탯 바 5줄(x 226, y 36+29i; 글자 16 — 라벨 x 306, 값은 오른쪽 576 맞춤. "LV.N"·최대체력·공격력·이동속도 N%·공격속도 N%). 아래 창 머리띠 가운데 제목 "스탯 강화", 왼쪽 **강화 목록**(5종, x 300·y 234, 줄 28 간격, **세 줄만 온전히 보이고 네 번째는 반쯤 잘림** = `RectMask2D`, 고른 줄이 안 보이면 밀린다, 작은 스크롤 표시 + 가운데 세로선은 코드로 그림), 오른쪽 **강화 상세**(x 445·y 236): 이름 · [LV.n 값] >> [LV.n+k 값(노랑 #eeff00)] · ×1/×10/최대 · [G 가진 골드/값  강화하기].
  - **구매 규칙은 원본 그대로**(`previewGoldUpgrade` `:1269`·`buyGoldUpgrade` `:7042` — 원본 로비에 구매 단위 1/10/max가 이미 있었다): 1·10은 골드가 모자라도 그 수만큼 셈하고 못 누르게만, **최대**는 가진 골드로 살 수 있는 만큼(한 번 1만 단계 상한), 한 단계도 못 사면 한 단계 값을 보인다. 새 API: `GoldUpgradeConfig.Preview/BatchLimit/BuyMax`, `PlayerProfile.TryBuyUpgrades(stat, qty)`, `PlayerStatCalculator.StatAtUpgradeLevel`(지금 값 `Compute*`도 같은 식을 거치게 정리 — 미리보기와 실제가 어긋나지 않는다).
  - **키보드**(스탯 탭, 세로 한 줄): 목록 5줄 → ×1·×10·최대 → [강화하기] → 탭 두 개. 목록 줄을 고르면(마우스 올림·키보드·클릭) 그 강화가 상세에 뜬다. **마우스 휠로 목록을 한 줄씩 위아래로 민다**(`GameInput.MenuScroll`, 사용자 지적 — 반쯤 보이는 네 번째 줄에 마우스를 올리면 목록이 밀려 내려가 돌아올 방법이 없었다). 마우스 올림으로 고른 줄은 목록을 밀지 않고, 키보드·클릭으로 고른 줄만 보이게 민다. 고른 줄은 휠로 바뀌지 않는다.
  - 에디터 전용 "SP +1" 버튼은 [각성] 탭 쪽(`skillDetail`)으로 옮겼다(스탯 바 위를 안 덮게).
  - **확인 필요**: ① 스탯 바 왼쪽 24×24 아이콘 칸 — 스크린샷엔 이동속도(신발)만 그려져 있고 드라이브에 아이콘 그림이 없어 비워 뒀다. ② [각성] 탭 머리띠 가운데 빈 자리(스크린샷엔 떠다니는 아이콘 두 개만 있어 빈 채로) — 제목을 넣을지. ③ 글자 크기(바 글자 16·상세 11·전후 숫자 8)는 스크린샷 글자 높이로 짐작한 값이라 Unity에서 보고 다듬을 것. ④ 예전 상세는 골드를 "SP 상자" 자리에 보였는데 이제 [강화하기] 글자에 있다(`G 가진/값`). ⑤ 새 PNG `.meta`는 Unity가 만드니 커밋할 것.
  - 테스트: `UiFigmaUpdateTests.StatTab_BarsAndUpgradeDetail_FollowOriginalBuyRules`(스탯 바 값·×10 미리보기·최대 계산(골드 50 → 2단계)·산 뒤 값이 실제와 같음·×10 구매 합계), `StatTab_ListScrollsToKeepSelectionVisible`. 이 세션은 컴파일·실행을 못 했다.

- **2026-11-22 (146)** — **[나] 드라이브 새 스킬 아이콘 적용 — 살수·엔지니어**(드라이브 `스킬아이콘` 폴더 대조 2번째 창, 사용자 "위에서부터 하나씩").
  - `Assets/Resources/Art/Figma/UI/Skills/`에 30×30 PNG 18개 추가(마법사 10개와 같은 규격·같은 `FigmaArtImporter`): `blade_focus_1~5`(집중·예리한 감각·짙은 잔영·즉시 가속·무한 질주), `blade_storm_1·2·4·5`(칼날 폭풍·낙하 충격·강제 연행·곡예 비행), `gunner_laser_1~5`(레이저 코어·출력 증폭·보정 렌즈·드론 냉각 회로·오버클럭), `gunner_installer_1~5`(삼각 설치기·연결 증폭·광역제어망·확장 받침대·영구 과부하 망). 층 번호는 `SpecTexts`의 층 순서와 맞췄다. `.aseprite` 원본(삼각 설치기)은 가져오지 않았다.
  - `AwakenScreen.SpecOf` — 엔지니어(Gunner)·살수(Blade)의 `IconPrefix`를 `Skills/gunner_laser_`·`gunner_installer_`·`blade_focus_`·`blade_storm_`로(예전엔 빈 배열이라 층 번호만 보였다). 그림이 없는 칸은 기존대로 층 번호가 대신 보인다.
  - **확인 필요**: ① 칼날폭풍 3층 `벽 타기`는 드라이브 `살수/칼날`에 아이콘이 없다(4장뿐) — 디자이너에게 요청, 오기 전까지 숫자 "3" 표시. ② 드라이브는 "엔지니어", 코드는 Gunner(메카닉) — 화면 이름은 아직 코드 쪽 표기 그대로. ③ 새 PNG의 `.meta`는 Unity가 만드니 열어서 커밋할 것.
  - 테스트: `UiFigmaUpdateTests.SkillIcons_BladeAndGunner_DrawnOneToOne` — 18장이 30×30·점 필터·밉맵 없음, 각성창에 살수 9개·엔지니어 10개가 칸에 1:1로 보인다. 벽 타기 그림이 오면 9→10으로 고칠 것. 이 세션은 컴파일·실행을 못 했다.

- **2026-11-22 (145)** — **[나] 보스전에 잡몹이 안 나오게**(사용자 "보스전에 지금 잡몹이 스폰되는데 이거 스폰안되게 고치자").
  - `EnemySpawner`에 `spawnMinionsInBoss`(기본 **false**) 스위치 추가 — 보스전(`RunMode.Boss`)에서 웨이브 시간이 와도 잡몹을 안 낳는다. 타이머·상한(`minionInterval`·`minionWave`·`maxMinions`) 코드는 그대로 남겨 스위치를 켜면 원본대로(7초마다 2마리, 상한 4) 돌아온다. 새 필드라 씬에 저장된 값이 없어 코드 기본값(false)이 쓰인다.
  - > **의도적 편차 —** 원본 `project_test.html:4444~4445`는 보스전에도 `minionTimer`마다 `spawnWave(minionWave)`로 잡몹을 낳는다. 사용자 지시(2026-11-22)로 보스전엔 보스만 둔다. 보스가 부하를 부르는 요청(`EnemySpawnRequestBus`)은 따로라 안 건드렸다.
  - 테스트: `EnemySpawnAndMoveTests.BossFight_SpawnsNoMinions_UnlessTheSwitchIsOn` — 꺼진 채로는 0마리, 켜면 나온다(고장이 아니라 스위치임을 같이 확인).
  - 알아둘 것: 보스전 보상·경험치는 잡몹 처치에서도 들어왔으니 보스전 수입이 줄어든다(밸런스 확인). 이 세션은 컴파일·실행을 못 했다.

- **2026-11-22 (144)** — **[나] 1지역 보스(덩어리 지배자)가 공중에 떠 보이던 것 수정**(사용자 "스테이지 1보스 지금 공중에 떠있는 것처럼 보이는데").
  - 원인: 그림 캔버스 80×64의 **맨 아래 6도트가 투명 여백**인데(대기·피격·투척·사망 모두 6, 이동·튀어오르기는 3~6) 몸 중심을 표면 + 그림 세로 절반(`HalfHeight`)에 뒀다 → 슬라임 몸이 0.15유닛(15도트) 떠 있었다.
  - `BlobLordBoss`: `FootPaddingDots = 6`·`CanvasDots = 64`·`BodyCenterHeight = HalfHeight − 여백`을 추가해 서 있는 자리(`Start`)·착지 목표(`JumpFall`)·평소 높이 세 곳에 썼다. `HalfHeight` 자체는 그대로(들어 올린 돌 자리·투척 시작점이 머리 위 기준이라).
  - `BlobLordBossTests`: 발판 착지 높이 기대값을 `BodyCenterHeight`로.
  - 알아둘 것: 몸 중심이 0.15 내려가서 피격 원(반지름 0.78)도 같이 내려간다 — 그림 몸과는 더 잘 맞는다. 튀어오르기 그림(여백 3~6)은 공중 동작이라 무시했다. 2지역 보스(부서진 여신상)는 안 봤다 — 떠 보이면 알려 달라.
  - 이 세션은 컴파일·실행을 못 했다 — Unity에서 1지역 보스전을 열어 발이 땅에 닿는지 확인할 것.

- **2026-11-22 (143)** — **[나] HUD를 새 디자인으로 교체**(사용자 "위에서부터 하나씩" — Drive `UI/` 11개 zip과 지금 `Art/Figma/UI`를 픽셀로 대조해 HUD부터).
  - 대조 결과: 설정창·결과창·일시정지창·공용 팝업·마법사 스킬 아이콘은 이미 같음. **HUD·스테이지 입장창·살수/엔지니어 스킬 아이콘은 새 그림**, 각성창·가챠창·회귀창은 일부만 반영 — 다음 창들은 이 순서(스테이지 입장창 → …)로 하나씩.
  - 사용자 결정: **Figma는 zip을 만든 뒤 갱신이 안 돼 Figma 좌표를 못 쓴다** → 그림은 Drive zip, 배치는 사용자 스크린샷(약 0.93배 축소본)에서 잰다. 그래서 좌표가 ±1도트 틀릴 수 있다 — 게임에서 보고 어긋나면 `CombatHud` 상단 좌표 상수만 고칠 것.
  - **그림**(`Resources/Art/Figma/UI/Hud/`): 새로 `player_hp_bg`·`player_hp_bar`·`gold_bar`·`boss_hp_bg`·`boss_hp_bar`·`boss_skull`·`minimap_bg`, 같은 이름으로 교체 `icon_attack`·`icon_skill`·`icon_jump`·`slot_frame`(새 아이콘은 테두리 없는 안쪽 24×24, 새 `프레임`이 테두리라 구조는 그대로). **안 쓰게 된 옛 그림**(`status_frame`·`portrait`·`boss_bar`·`boss_bar_short`) 파일은 남겨 뒀다 — 이 세션은 파일을 못 지워서, 쓸 곳이 없는 걸 확인하고 지울 것. 새 PNG의 `.meta`는 Unity가 만들어 주니 함께 커밋.
  - **`CombatHud`**: 초상화 틀 → 왼쪽 위 판 하나(체력 막대 + **골드 막대**, 4+16+16+4). 빨강은 막대 그림 안쪽 칸(156×12)을 도트 단위로 채운다(옛 `fillAmount` 방식 → 폭 방식). 보스 체력바 → 가운데 위 판(408×40, 위 줄 해골·이름·해골 / 아래 막대 394×10 칸), 이름은 `kills` 글자가 아니라 보스 판 안 `bossName`. 스킬 칸 x 20 → 29(스크린샷), 미니맵 판 100×50 `(526,294)`, 버프 줄은 상태창이 짧아져 y 73 → 47.
  - **`CombatMinimapView`**: 땅·층 높이를 칸 높이에 비례하게(128×64에선 예전과 같은 58·8, 100×50에선 45·6.25).
  - 테스트: `PixelUiTests`의 HUD 두 개(체력 폭 0.5·골드 "12,345"·보스 판 좌표/칸 폭 394)와 그림 목록 갱신.
  - > **의도적 편차 —** 원본(`project_test.html`) HUD엔 없는 팀 UI 개편. 골드 막대는 **지금 프로필 골드(총량)**를 보여 준다 — 원본이 이번 사냥 수입을 보여 줬는지는 확인 못 함 **(확인 필요: 총 골드 vs 이번 사냥 획득)**. 스크린샷 맨 아래의 빈 `프레임` 3개(스킬 칸 위에 떠 있는 것)는 뜻을 몰라 넣지 않았다 **(확인 필요)**.
  - 이 세션은 컴파일·실행을 못 했다 — Unity에서 HUD를 띄워 위치를 스크린샷과 비교하고 전체 PlayMode를 돌릴 것.

- **2026-11-22 (142)** — **[나] PlayMode 실패 7건 정리**(사용자 캡처 두 번 — 1차 7건, 고친 뒤 3건).
  - **`UiFigmaUpdateTests.NewDotIcons_DrawnOneToOne`** — `Editor/FigmaArtImporter`가 머지 중 main 쪽 수정(Skills/ 30×30 도트 아이콘은 일러스트가 아니다)을 잃고 `IsIllustration`에 `Skills/`가 되돌아가 있었다(밉맵·쌍선형 필터). `Title/`만 일러스트로 복구, `GetVersion` 8. → 통과 확인.
  - **`DotScaleTests.Characters_AreDrawnAtDotScale`** — (137)에서 캐릭터를 도트 1(높이 0.375)로 줄였는데 테스트가 도트 2를 기대했다. `CharacterDot = 1` 추가, **애니메이션 묶음이 있는 정식 캐릭터(마법사·메카닉·살수)만 도트 1**, 임시 그림(드루이드 — 기획에서 빠짐, 높이 1)은 화면 기본 배율 그대로(1차 수정이 드루이드까지 도트 1로 보아 아직 1건 남았었다). `docs/pixel-standard.md` §0("도트는 하나, 배율 2")은 아직 안 고쳤다 — 팀장 결정 후.
  - **`BlobLordBossTests.Catalog_Region1UsesBlobLord_OthersKeepCommonBoss`·`GameBootTests.Spawner_BuildsEachKindFromItsPrefab`·`BossAndShrine_GetTheirStatsAndSizes`** — (135)에서 2지역 보스를 부서진 여신상으로 등록해 "2지역 = 공통 보스"가 더는 맞지 않는다. 공통 보스 검사는 **3지역**으로 옮기고, 2지역은 `BrokenGoddessBoss`가 서는지 검사. 앞의 둘은 통과, `BossAndShrine`은 아직 실패 — **실패 메시지가 필요하다**(소스만으론 못 정함).
  - **`GravityWellZoneTests.Pull_SkipsCrowdControlImmune...`** — 중력장 면역 코드는 맞았고 **테스트 위치가 틀렸다**: 보스를 x = -1에 뒀는데 필드는 `FieldBounds.MinX = 0`부터라 `EnemyMove`가 보스를 경계 안(≈0.22~0.29)으로 끌어다 놓았다(면역 검사와 무관, 값이 매번 달랐던 이유). 우물 (4,1) · 일반 몹 (5,1) · 보스 (3,1)로 옮겼다.
  - **`BladeCombatTests.SpinAttack_...`** — 1·3·4차에 반지름(1.05) 밖 적(x=6, 칼날 x=2)이 8~9 피해를 받는 실패가 **간헐적으로** 나온다(2차엔 통과). 스핀 판정 코드(`SpinHit`의 `OverlapCircleAll`)로는 4유닛 밖이 맞을 수 없어서, 앞선 테스트가 남긴 장판·꼬리 같은 효과가 섞인 순서 의존으로 의심한다 — **아직 원인 미확정**. 이 클래스만 단독으로 여러 번 돌려 보고, 단독에서도 나오면 `Update()`의 자동 공격 경로(:377)를, 단독에선 안 나오면 직전 테스트의 남은 오브젝트를 찾을 것. **(확인 필요)**
  - **`GravityWellZoneTests`(2차)** — 위치를 옮긴 뒤에도 "일반 몹은 끌려와야 한다"가 간헐 실패(5.0 그대로): 끌어당김은 `Rigidbody2D`를 움직여 Transform에 물리 스텝 뒤에야 보인다. 6프레임 고정 대기 대신 **x가 바뀔 때까지(최대 0.5초) 기다린 뒤 `WaitForFixedUpdate` 5번**으로 바꿨다.
  - **`PixelUiTests.Title_ShowsOnTitle_LoadNeedsSave_PopupConfirmRunsCallback`** — "처음엔 새 원정"에서 `Expected 0 / But was 2`. 코드 문제가 아니라 **진짜 마우스**: 에디터 Game 창의 '설정' 칸(2번) 위에 마우스가 있으면 `EventSystem`이 마우스 올림을 보내 `PxButton.OnHover → SelectNav`로 고른 칸이 바뀐다. 테스트 시작에 `EventSystem.current.enabled = false`로 포인터 이벤트를 꺼 사람 손이 섞이지 않게 했다. (같은 구조의 다른 NavIndex 검사 — 일시정지 `:103` — 도 마우스 위치에 따라 같은 식으로 흔들릴 수 있다.) → 전체 테스트 통과 확인(사용자, 11/22).
  - **`BossAndShrine_GetTheirStatsAndSizes`(3차)** — 마지막 실패는 `Expected 10354.4005 / But was 10354`: `EnemySetup.SetupBoss`가 보스 체력을 원본처럼 반올림(`Math.round`, :4159)하는데 테스트는 반올림 안 한 값을 기대했다. 두 곳(1지역 덩어리 지배자·3지역 공통 보스) 기대값을 `JsMath.Round(...)`로. 성소·공격력은 이미 반올림 기대였다.
  - ⚠️ **이 PROGRESS.md가 같은 세션에서 두 번 되돌려졌다**(내가 쓴 항목이 사라지고 그 앞 버전으로) — IDE에 열려 있던 낡은 PROGRESS.md가 저장되며 덮어쓴 것으로 의심된다. 그래서 이 항목은 다시 적었다. **IDE에서 PROGRESS.md 탭을 닫거나 디스크에서 다시 불러온 뒤** 작업할 것.
  - 이 세션은 컴파일·실행을 못 했다 — 사용자가 전체 PlayMode를 다시 돌려 확인.

- **2026-11-22 (141)** — **[나] 캐릭터 선택 화면을 Figma 새 디자인으로 교체 — 오른쪽 위 구역만**(사용자 "오른쪽 위 만 적용하면되는데", `iconfram 3`은 제외).
  - 그림은 디자이너가 드라이브 `capstone Pigeon/UI/캐릭터 선택창.zip`에 올린 것 그대로 19장 → `Resources/Art/Figma/UI/CharacterSelect/`(배경 4·직업 아이콘 4·직업 틀·계열 틀·직업 선택칸·선택 버튼·설명 창·계열 아이콘 6). Figma 주소가 이 세션 네트워크에서 막혀서 드라이브로 받았다.
  - `UI/Screens/CharacterSelectScreen` 새로 씀: 배경은 **고른 직업의 일러스트**(칸을 고르면 바뀜), 왼쪽 위 직업 아이콘·이름, 계열 칸 2개(마우스 올리면 설명 창 — 글은 예전과 같은 `SpecTexts` 1티어), 아래 직업 선택칸 4개 + 이름, 오른쪽 아래 "선택" 버튼. 좌표는 Figma 합성 판(640×360) 기준.
  - 사용자 결정(2026-11-22): 칸 순서 = **코드 순서**(마법사·메카닉·살수·히어로 — Figma는 히어로가 3번째), 닫기 = **ESC만**(뒤로가기 버튼 삭제), **레벨·SP·한 줄 설명 삭제**, 4번째 칸 이름은 "???" → **"히어로"**(Figma 이름, 아직 없는 캐릭터라 잠김·"준비 중" 표시).
  - > **의도적 편차 —** 원본(`project_test.html`)엔 없는 팀 UI 개편이라 원본 대조 대상 아님. 설명 창 자리(250,60)는 Figma에 견본뿐이라 내가 정했다(계열 칸·선택칸을 안 가리는 빈 자리). 살수 계열 아이콘은 집중 빌드 = 질주, 칼날폭풍 빌드 = 칼날로 이름만 보고 짝지음 — 틀리면 `Entries`의 `Icon1/Icon2`만 바꾸면 된다.
  - `CreationOwnershipTests` 이유 문구만 갱신(가림막 → HoverArea 마우스 올림 자리).
  - 이 세션은 에디터 접근이 없어 컴파일·재생을 못 봤다. Unity에서 그림이 들어오면 `CaptureUiPreview`(캐릭터선택 캡처)나 로비 > 캐릭터 선택으로 Figma 화면과 비교하고, 전체 PlayMode 테스트(특히 `CreationOwnershipTests`·씬 구성 검증)를 돌릴 것. 새 PNG의 `.meta`는 Unity가 만들어 주니 함께 커밋.

- **2026-11-22 (140)** — **[나] 씬 구성 검증이 2지역 보스(`Enemy_BrokenGoddess`)를 `BlobLordBoss`로만 찾던 오탐 수정**(사용자 캡처 "2지역 전용 보스 프리팹의 BlobLordBoss: 있어야 한다").
  - `Editor/SceneSetupValidator`: 보스 컴포넌트 목록에 `BrokenGoddessBoss` 추가, 지역 보스 프리팹이 여신상이면 `BrokenGoddessBoss`(+`warningPrefab` 연결)를 검사. 사용자가 다시 돌려 "문제 없음" 확인.
  - (이 항목은 앞서 한 번 적었는데 PROGRESS.md가 되돌려져 사라져서 다시 적는다.)

- **2026-11-22 (139)** — **[나] 몬스터 피격음 ↔ 플레이어 피격음 맞바꿈 — 팀 피드백**("몬스터 피격음이랑 플레이어 피격음이 바뀌면 좋겠다").
  - `UI/GameplaySfx.OnPlayerDamaged`: `player_attacked` → **`enemy_hit`**(플레이어가 맞으면 예전 몬스터 소리). `Resources.Load` 키라 확장자(.ogg)는 필요 없다.
  - `Scenes/00_Persistent.unity` `HitSound.clip`: `enemy_hit.ogg`(guid 72405fa9…) → **`player_attacked.mp3`**(guid 5f48ffaf…) — 한 줄(몬스터가 맞으면 예전 플레이어 소리). `UI/HitSound` 툴팁 갱신.
  - **파일 이름은 옛 용도 그대로다**(`enemy_hit.ogg`=지금 플레이어 피격, `player_attacked.mp3`=지금 몬스터 피격) — 파일 형식이 달라(ogg↔mp3) 내용을 맞바꿀 수 없고, 이름을 바꾸면 guid·참조가 흔들려서 연결만 맞바꿨다. 헷갈리면 이름을 정리하는 후속 작업을 따로.
  - 영향: 몬스터 피격은 `HitSound`(음량 0.7·음높이 0.92~1.08·최소 간격 0.12초), 플레이어 피격은 `GameplaySfx`(음량 0.8·음높이 고정). 새 몬스터 소리(`player_attacked.mp3` 35KB)가 길어서 연타에서 겹쳐 들릴 수 있다 — 플레이로 확인.
  - 이 세션은 에디터 접근이 없어 컴파일·재생을 못 봤다. 씬 한 줄을 텍스트로 고쳤으니 `00_Persistent`가 정상 로드되고 `ChronoSavior/씬 구성 검증`(HitSound 클립 있음)이 통과하는지 확인할 것.
- **2026-11-20 (143)** — **[사용자 세션] 최적화·버그 점검(GPT와 세 번) + 수정 + 스테이지 선택 몬스터 칸 그림** — 결과는 아래 "검사".
  - 몬스터 칸: 예전 기본 그림(분홍 도깨비불 등)을 줄여 찍던 것 → 그 챕터 지역 그림(움직임 첫 장) 32×32를 1:1. 보스 판 그림 = 보스 서 있기 첫 장에서 32×32 잘라 1:1.
    그림 칸을 빈 그림으로 만들면 `Px.Image`가 경고색(반투명 분홍)을 깔아 몹·보스 그림이 분홍으로 물들어 있었다 → 흰색으로 걷음. 캡처 도구가 몬스터 목록을 넣어 칸이 실제로 보인다.
    보스 칸도 누르면 고르기만(출발은 원정 떠나기).
    보스 칸 그림은 얼굴 가운데로 자른다(두꺼비 = 두 눈, 여신 = 머리 — `StageSelectScreen.BlobFace/GoddessFace`, 2026-11-20 사용자).
  - 렉 측정(`Tests/PlayMode/Perf/SlotPerfProbe`, [Explicit] — 평소 묶음에선 안 돈다): 슬롯 3·2-1·30초. 유물 전부 각성이면 시작 8초 안에 117~390ms 멈춤이 여러 번,
    유물 없으면 최대 25ms. 원인 ① 이펙트 그림을 처음 쓸 때 불러온다(`VfxFrames.Get` → `Resources.LoadAll`), ② 이펙트·범위 고리·유물 탄을 매번 만들고 지운다(초당 1,000~2,900개 vs 유물 없음 200~500개).
    **아직 안 고침**(사용자: 테스트 먼저) — 고칠 순서: 판 입장 때 이펙트 미리 불러오기 → 오브젝트 재사용.
  - 최적화(몬스터 4배·유물 전부 각성 기준): `ItemInventory` 조회 캐시(버전), `Relics` 랭크·세트·태그 캐시(프로필·보유·캐릭터·갈래가 바뀔 때만, `StateVersion`),
    전투 유물 칸은 상태가 바뀔 때만 다시 그림, 전투 HUD 글자는 값이 바뀔 때만, 유물 범위 질의 비할당(`RelicFx.QueryCircle/QueryBox` — 재진입이라 빌려 쓰고 돌려줌),
    유도탄 `NearestOne`, 지연 실행은 런마다 대기열 하나(`RelicDelayed`, `RunTransient.Generation`으로 정리 뒤 옛 것은 실행 안 함), 선 효과 재사용,
    중력 붕괴 2차 링 중복 확인 HashSet, 스포너 죽은 몹 정리는 웨이브 때만, 스테이지 선택이 만든 보스 얼굴 그림 정리.
  - 버그: 슬롯 2·3 프리셋이 "이번 생 보스 처치"를 남겨 보스 없이 회귀해도 파편이 나오던 것(`PlayerProfile.ForgetThisLifeBossKills`),
    스테이지 칸을 누르자마자 출발(하루 소모) → 고르기만(키보드 확인은 "원정 떠나기"로 선택 이동), 결과창 부제 "stage 2" → "stage 2-4",
    결과 막대 정수 칸, 파편 0개 회귀도 바로 저장, **중간 보스 포탈은 체력·런 자원 유지**(GPT 권고, 스펙 갱신).
  - 검사: `Core/LookupCacheTests` 4개(캐시가 보유·갈래·캐릭터·프로필 교체를 따라가는지, 프리셋 파편 0, 정리 직후 예약 유지), 스테이지 칸 클릭·중간 보스 체력 테스트 추가.
  - 하지 않은 것: 유물 탄 오브젝트 재사용(탄마다 효과 그림을 달고 있어 범위가 큼 — 실제로 느리면 그때).

- **2026-11-19 (142)** — **[사용자 세션] 챕터·스테이지 구조 + Figma 스테이지 선택 화면**(GPT와 같이 정함, 스펙 `docs/chapter-stage-spec.md`) — 전체 604 중 599 통과(실패 5개는 팀원 main 것).
  - 데이터: `Core/ChapterConfig`(챕터 5·스테이지 5+보스·플레이 가능 2·처치 100·이름·난이도 T·중간 보스·보스 한 단계), `PlayerProfile.stageKills/stageCleared/bossKilledThisLife`
    (`IsStageOpen`·`RegisterStageKill`·`IsMidBossReady`·`MarkStageCleared`). 챕터 번호 = 예전 지역 번호(출현표·보스·하늘·회귀 장벽 그대로). 챕터 보스 정복은 `regionBossCleared`.
  - 판: `RunState.Stage`·`IsMidBoss`, `GameFlow.StartStage(챕터, 스테이지)`(보스 스테이지도 하루). 처치 → 스테이지 누적(1~4는 100에 "스테이지 클리어" 알림, 판은 계속),
    5스테이지 100 → 포탈(5스테이지에만 보임) → 중간 보스(`EnemySpawner.SpawnMidBoss` — 그 스테이지 몹 ×2 크기·×20 체력·×5 공격력·보상 ×10, 잡으면 5스테이지 클리어 + 판 끝).
  - 환생: 진행·처치 수를 지우지 않는다. 파편은 이번 생 보스 처치(`MarkBossCleared`도 이번 생으로 센다)만, 정산하고 비운다.
  - 화면 `UI/Screens/StageSelectScreen` 새로(Figma 32:56): 세계 지도 + 챕터 리본 5개(1 숲·2 마을·3 왼쪽 위·4 설산·5 하늘 신전, 사용자 지정) + ▼(마우스 올림·◀▶),
    아래 띠 ◀ 챕터 ▶(챕터 n 스테이지 → n 보스 → n+1) + 스테이지 칸 5개, 오른쪽 판(일반: 이름·몬스터 3칸·진행도·원정 / 보스: 빨간 판·보스 정보·패턴 2칸). 
    **그림은 Figma 원본 이미지 그대로**(`Resources/Art/Figma/UI/StageMap/`, 1:1, 큰 리본·보스 아이콘만 정확히 2배) — 배경만 큰 일러스트라 원본 1672×941을 640×360으로 한 번 줄였다.
  - HUD "1-3 토벌 n/100"·"1-5 중간 보스", 결과창 막대·다시 입장(같은 스테이지), 로비 "다음 원정 2-1", 회귀 화면, 세이브 슬롯(2 = 챕터 1 클리어, 3 = 챕터 1~2 클리어).
  - 검사: `ChapterProgressTests` 6개 추가, 포탈·환생·보스 수치·스테이지 선택 테스트를 새 구조로. 캡처 `스테이지선택`·`스테이지선택_보스`.
  - **아직 안 한 것**: 실제 플레이로 중간 보스 등장·클리어 흐름 확인(테스트는 데이터·포탈·상태까지), 주요 패턴 칸 내용(Figma에도 빈 칸), 챕터 3~5 보스.

- **2026-11-19 (141)** — **[사용자 세션] 슬롯 3 몬스터 2배 더 + 블랙홀처럼 보이던 유물 그림 교체** — 전체 597 중 592 통과(실패 5개는 팀원 main 것).
  - "X 눌러도 블랙홀이 몇 개 남는다" 원인 = 중력 태엽 유물이 붕괴 자리에 남기는 작은 중력장이 블랙홀 그림이었다(진짜 중력점은 다 터짐). 보라 고리+불꽃으로.
    월하의 별똥 운석도 블랙홀 그림 → 파란 탄 그림.
  - `PlayerProfile.spawnScale`(기본 1) — 필드 상한·웨이브 크기에 곱한다. 슬롯 3만 2 → 유물 각성 2배와 곱해 원래의 약 4배(상한 88, 웨이브 28). 기존 슬롯 3 파일은 [초기화]해야 반영.

- **2026-11-19 (140)** — **[사용자 세션] 중력 X: 깔린 블랙홀 전부 붕괴 + 기본 쿨타임 줄임**(의도적 편차) — 전체 597 중 592 통과(실패 5개는 팀원 main 것).
  - 사용자 "X 눌러도 모든 블랙홀이 터지지 않는다" → 원본은 플레이어 주변(좌우 7.6·위아래 4.2) 안의 것만 터뜨렸다. 이제 거리 상관없이 전부(`MageSkillEffects.InCollapseRange`).
  - 사용자 "X 쿨타임 더 줄여줘" → 중력 X 비율 0.28 → 0.18(`MageSpecConfig.GravityUltCooldownShare`): 8.4초 → 5.4초, 4층부터 3.7초, 역행의 시계핵 각성이면 약 2초.

- **2026-11-19 (139)** — **[사용자 세션] 전투 화면 유물 칸 + 역행의 시계핵 + 슬롯 2 변경**(GPT와 정함) — 전체 597 중 592 통과(실패 5개는 팀원 main 것).
  - 유물 칸 `UI/Screens/RelicHudStrip`(Figma에 없음, 기존 HUD는 그대로 — 오른쪽 콤보 아래·미니맵 위 빈자리 (504,112) 2열×11줄): 켜진 유물만, 등급색 보석·이름 두 글자·랭크 점,
    각성 금테, 발동하면 흰 테 0.15초(`Relics.Proc`/`SinceProc` — 유물 발동 자리마다 호출), 마우스 올리면 설명 상자. 캡처 `전투HUD_유물`(슬롯 3 프로필).
    주의: 화면이 선형 색 공간이라 반투명 바탕은 테두리 색이 크게 비친다 — 칸 바탕은 불투명.
  - 역행의 시계핵(마법사 중력 전용, 레어): 중력 붕괴 X 쿨타임 -15/30/45%(GPT안 -8/14/20%는 테스트에서 체감이 안 될 것 같아 키움). 유물 33종(마법사 6).
  - 슬롯 2 "성장" = 중력 법사 Lv.16 · 스킬 5층 · 강화 0 · 유물 0 · 1~2지역 정복(사용자 "예전에 5차까지 찍었을 때만큼 강하게, 유물·강화 없이"). 슬롯 3과 차이 = 강화 + 유물.

- **2026-11-19 (138)** — **[사용자 세션] 세이브 슬롯 3개(교수님 지시 — 다음 주 수요일 플레이테스트) + 스폰 유물 2종** — 전체 597 중 592 통과(실패 5개는 팀원 main 것, 136 참고).
  - 슬롯 = 고정 시나리오(`Systems/SavePresets`): 1 새 출발(들어가면 캐릭터 선택) · 2 성장(중력 법사 Lv.8, 중력 2층, 골드 강화 각 4, 1지역 정복) ·
    3 중력 법사 풀세팅(Lv.25, 중력 5층, 강화 각 15, 유물 32종 전부 각성, 1~2지역 정복, 파편 200). 수치는 이 파일만 고치면 다음 초기화부터 반영.
  - 저장: 슬롯마다 `persistentDataPath/slot_N.json`(`SaveService.SelectSlot/ResetSlot/EnsureSlots/Peek`). 부팅은 슬롯 3개를 만들기만 하고 안 읽는다.
    예전 `profile.json`은 읽지도 지우지도 않는다. 깨진 슬롯은 시나리오 처음으로 되살린다.
  - 화면 `UI/Screens/SaveSlotScreen`(Figma에 없음 — GPT와 정함, 설정 창 그림 재사용): 슬롯마다 이름·캐릭터·레벨·스킬·유물·강화·정복·마지막 저장, [이어하기]·[초기화].
    타이틀 모양은 그대로, "새 원정"·"불러오기"가 이 창을 연다(사용자 "지금 있는 UI는 바꾸면 안 된다"). `00_Persistent` 판에 화면 컴포넌트 추가(`Editor/AddMissingScreens`).
  - 스폰 유물(사용자 추가 지시): 요기 응집석(N, 필드 상한·웨이브 크기 +30/60/100%)·황천의 문(R, 나오는 빈도 +30/60/100%) — 둘 다 각성이면 몬스터 2배. 유물 32종.
  - 테스트는 슬롯도 임시 폴더(`TestSaveSandbox.SlotDir`). 부팅 테스트를 "부팅은 안 읽고 슬롯을 고르면 읽는다"로 바꿈, `SaveSlotTests` 4개 추가.
  - 씬을 배치로 저장하면 카메라 Viewport가 (0,0.125,1,0.75)로 저장되는 문제가 또 나서 손으로 0,0,1,1로 되돌림.

- **2026-11-19 (137)** — **[사용자 세션] 유물 2·3단계: 공용 15종 효과 + 세트·각성** — 전체 593 중 588 통과(실패 5개는 팀원 main에서 원래 깨지는 것, 136 참고).
  - 공용(`Systems/RelicDirector`): 처치 n번마다 등불·월하의 별똥·종이새 떼·종언의 종(저주), 엘리트 처치 정예 사냥종, 성소 파괴 향로, 처치 강화 유리 서약(저주),
    연쇄 처치 편지·연쇄 모래시계·일곱째 날의 왕관(회귀 때 쓴 날짜 → `PlayerProfile.relicSeals`), 콤보 종착역(콤보 n마다 화면 베기),
    입장 칠일의 모래·문턱의 시계(적 이동 멈춤·둔화 `CombatModifiers.FreezeEnemies/SlowEnemies`), 회귀 엽서(회귀 뒤 스테이지 첫 엘리트 피격 메아리),
    시간선 재기동(`PlayerHealth` — 쓰러지면 체력 회복 + 화면 폭발, 사냥당 1번. 위치 되감기는 안 함). 훅: `CombatDirector`(처치·피격·매 프레임·입장)·`EnemyRewards`(연쇄 처치).
  - 세트(`Relics.CharacterSetCount`·`TagCount`, 같은 유물 중복은 1종): 캐릭터 3·5종(마법사 Z 메아리·후속 폭발, 메카닉 X 뒤 보조 사격·일제 광선, 섬영 X 끝 유령 베기·검령 부채꼴),
    연쇄 2·4(작은 충격파·칼날 2줄), 시간 2·4(입장 둔화·스테이지 첫 피격 되감기).
  - 각성(랭크 상한): 발동형은 0.2초 뒤 35% 메아리(금색), 일부(잔광 탄환·화염왕관·자율 포좌·집중의 심장·삼각 방전)는 위력 +35%.
  - **설계와 다른 점**(테스트 유물이라 단순화): 문턱의 시계 "첫 무리 멈춤" = 모든 적 이동 멈춤, 향로 불길 장판 = 끝에 한 번 터지는 장, 콤보 종착역 "다음 공격" = 문턱 넘는 순간 바로 발동,
    시간선 재기동 위치 되감기 없음. 화면 캡처 확인은 아직(다음: 세이브 슬롯 3종 → 실제 플레이 캡처).

- **2026-11-19 (136)** — **[사용자 세션] 유물 30종 교체(테스트 유물) 1단계: 캐릭터 전용 15종 효과 구현**. 원본 35종은 버림(사용자 "원본 유물은 신경 안 써도 된다 —
  팀원이 새로 기획 중, 테스트 유물을 넣어 두고 기획서가 오면 바꾼다"). GPT와 3차례 논의한 설계 `C:\dev\유물_테스트기획_초안.md`(레포 밖).
  - 구조: 캐릭터마다 5종(기본공격 1 + 갈래별 2, 전설 1) + 공용 15종. 보유 = 적용(장착 칸 없음), 중복 = 랭크(일반·희귀 3, 영웅·전설 2), 상한 = 각성(0.2초 뒤 35% 메아리 + 금색).
    뽑기 확률 Figma 70/27/2/1%. 정의 `Core/ItemDatabase.cs`(이름·주인·갈래·태그·랭크별 수치), 켜짐·랭크 조회 `Core/Relics.cs`.
  - 구현(캐릭터 전용 15): 마법사 잔광 탄환·불씨 장부·화염왕관·중력 태엽·압축 특이점(`MageAttack`·`MageSkillEffects`·`Systems/RelicDirector`),
    메카닉 잔탄 포켓·프리즘 구경·자율 포좌·삼각 방전·교차 전류(`Characters/GunnerRelics` + 총알·광선·설치 장 훅),
    섬영 잔영 칼끝·집중의 심장·질주 찢개·폭풍 칼집·무한 검무(`Characters/BladeRelics` + `BladeCombat` 훅). 공용 도구 `Combat/RelicFx`(범위·선 피해, 늦게 터뜨리기)·`RelicProjectile`(직선·유도·낙하·부메랑, 끌어당기는 장).
  - 유물 피해는 다른 유물을 다시 발동시키지 않는다(`Relics.Damaging()`). 유물 화면 설명에 전용 캐릭터·갈래·랭크·각성 표시, 에디터 전용 "유물 전부 각성" 버튼.
  - 원본 스탯 유물 훅(`items.Add/Mul/Pow`)은 남아 있지만 해당 유물이 없어 0 — 원본 아이템 테스트(ItemAndGacha 일부, OriginalFidelity 2개)는 지우고 새 유물 검사 `RelicEffectTests` 7개 추가.
  - **남은 것**: 공용 15종 효과 → 세트·각성 → 세이브 슬롯 3종(교수님 지시, 다음 주 수요일 테스트).
  - 같이 고침: 팀원 "pixel fix"(92771f1) 병합이 `FigmaArtImporter`의 Skills/ 일러스트 해제(2026-11-18)를 덮어써 새로 받는 컴퓨터에선 스킬 아이콘이 다시 흐려졌다 → v8로 복구.
  - **팀원 main(b471628)에서 원래 깨지는 테스트 5개**(내 변경 없이도 같음): BlobLord 카탈로그, 마법사 도트 배율 0.375, GameBoot 보스 2건, 중력장 보스 면역 끌어당김.

- **2026-11-18 (137)** — **[나] 캐릭터 그림 축소 + 땅·발판 타일 도트 1 — 사용자 직접 요청**("캐릭터 배율좀 줄이고싶은데" → "배경이랑 포탈만 2로 하고 나머지는 다 1로", 범위는 "땅·발판 타일만 1"로 확정).
  - **캐릭터**: `Assets/Data/Characters/CharacterArtSet.asset` `heights` 마법사·메카닉·섬영 0.75 → 0.375(그림 32×48px·PPU128 원본 크기 = 도트 1). 판정(`EntitySizeConfig.PlayerHeight` 0.5)은 그대로, 드루이드(1.0)는 기획 제외라 안 건드림. 발 기준점은 사용자가 `캐릭터 애니메이션 연결` 메뉴로 이미 맞췄다.
  - **타일**: `Resources/Art/Figma/Stage1/ground_top·ground_dirt·platform_tile.png.meta` `spritePixelsToUnits` 64 → 128(도트 2 → 1). 땅 타일 0.5→0.25유닛, 발판 타일 0.25→0.125유닛. `World/StageVisuals.GroundRows` 3 → 6(땅 깊이 1.5유닛 유지 — 안 늘리면 카메라 아래쪽에 빈 틈이 보인다). 배경·포탈은 그대로 도트 2(`StageArt_Forest.backgroundScale`·`portalScale` = 2).
  - **메타만 고쳐선 안 바뀌었다 — 진짜 원인은 `Editor/FigmaArtImporter.cs`**: 이 가져오기 후처리가 `ground_*`·`platform_*` 파일은 가져올 때마다 PPU를 64로 덮어썼다(.meta를 128로 써도 되돌아감). 128로 통일(UI만 100)하고 `GetVersion` 6→7로 올려 이미 들어온 그림도 다시 가져오게 했다. 사용자가 "타일 크기가 변한 게 없다"고 알려줘서 발견.
  - **테스트 수정**: `DotScaleTests.Stage_BackgroundPortalAndTiles_AreAtDotScale`(타일 PPU 128), `StageVisualsTests`(땅 한 줄 104장, `FigmaArt_IsImportedPixelExact` PPU 128·크기 0.25/0.125).
  - ⚠️ 다음에 에디터 연 사람이 할 것: ① `DotScaleTests.Characters_AreDrawnAtDotScale`·`CharacterSprite_FeetSitOnTheGround`는 캐릭터가 도트 1이라 **실패할 수 있다**(캐릭터만 도트 1 예외로 둘지 팀 확인 — `pixel-standard.md` 0절 "화면의 도트 크기는 하나(2)"와 어긋남). ② 타일이 절반 크기가 됐으니 플레이해서 발판 두께·땅 윗면 선이 어색하지 않은지 확인. ③ 이 세션은 에디터 접근이 없어 컴파일·테스트 실행 전부 못 했다.
  - **실수 기록**: (a) 이번 턴 앞부분에 낡은 캐시 파일만 보고 "높이가 아직 0.5고 플립북 전환도 안 됐다"고 잘못 보고했다가 기기에서 새로 받아 정정함 — **같은 파일을 쓰기 전엔 항상 `device_stage_files`로 새로 받을 것.** (b) 이 `PROGRESS.md`가 커밋한 직후 두 번이나 이전 내용으로 되돌아가 있었다(코드·에셋 변경은 남음 — 원인 미상, 에디터/IDE 버퍼 저장 가능성). 이 세션은 git commit을 못 하니 **사용자가 `git add -A && git commit`으로 지금 상태를 고정해 달라.**

- **2026-11-18 (136)** — **[나] 보스는 이동 제한 디버프(끌어당김·스턴 등)에 면역 — 사용자 직접 요청**
  ("보스들은 중력법사의 중력장같은 끌어오기나 스턴등의 이동이 제한되는 효과는 안받게 하고싶은데").
  - **새 파일 — `Core/ICrowdControlImmune.cs`**: 멤버 없는 마커 인터페이스, `Core/IGrabExempt.cs`와
    정확히 같은 자리·같은 이유(`Combat`(1층)이 `Enemies`(2층)의 구체 보스 타입을 몰라도 "이동 제한
    면역인가"만 물을 수 있게). **일부러 "중력장 면제"가 아니라 "이동 제한 전체" 면역으로 넓게 이름
    지었다** — 지금 실제로 막는 효과는 끌어당김 하나뿐이지만, 나중에 스턴/속박류가 생기면 그 효과도
    같은 인터페이스를 봐야 한다는 뜻을 이름에 남겨 두기 위해서다.
  - **수정 — `Enemies/Boss.cs`·`Enemies/BlobLordBoss.cs`·`Enemies/BrokenGoddessBoss.cs`**: 셋 다
    인터페이스 목록에 `ICrowdControlImmune` 추가(지금 있는 보스 전부 — 멤버 없는 마커라 추가 구현
    코드는 필요 없다).
  - **수정 — `Combat/GravityWellZone.cs`**: `Update()`의 끌어당김 적용부
    (`pullable.ApplyGravityWellPull(...)`) 앞에 `col.GetComponent<ICrowdControlImmune>() == null`
    검사를 추가 — **피해성 효과(틱 피해·중력 노출/취약)는 그대로 둔다**: 이동을 제한하는 게 아니라
    피해를 주는 효과라 사용자가 말한 범위("이동이 제한되는 효과") 밖이라고 판단했다. 기존 주석
    ("끌어당김·틱 피해와 달리... 보스 예외 없음")도 이제 끌어당김에 실제로 보스 예외가 생겨서 틀린
    말이 됐길래 같이 고쳤다.
  - **스턴 자체는 아직 게임에 없다** — 전체 검색으로 확인(2026-11-18). `ICrowdControlImmune`의 주석에
    "나중에 스턴/속박류가 생기면 반드시 이 인터페이스로 보스를 걸러야 한다"고 남겨 뒀다 — 지금 당장
    고칠 코드는 없다(원본 또한 이런 보스 면역 규칙이 명시돼 있던 건 아니라서 "확인 필요"로 `HANDOFF.md`에
    남김 — 팀장이 원본과 다르게 간 걸 알아야 한다는 `CLAUDE.md` 작업 규칙 첫 항목).
  - **새 테스트 — `Tests/PlayMode/Combat/GravityWellZoneTests.Pull_SkipsCrowdControlImmuneTargets_ButStillPullsNormalEnemies`**:
    중력점 하나를 세우고 일반 몹(`EnemyMove`만)과 면역 더미(`EnemyMove` + 테스트 전용 `ICrowdControlImmune`
    구현)를 같은 거리에 두고 몇 프레임 돌려서, **일반 몹은 끌려오고 면역 대상은 안 끌려오는지 둘 다**
    확인한다(필터가 전부를 막아 버리는 실수를 같이 잡기 위해 둘 다 검증). 테스트 대상의 `moveSpeed`를
    0으로 둬서 기본 배회 AI의 자체 이동과 끌어당김에 의한 이동이 섞이지 않게 분리했다. `EnemyMove`
    요구사항(`SetSpawnProtection`은 `Awake` 이후에 불러야 기본 2초 보호를 덮어쓸 수 있다는 점)은
    "추가 1"에서 찾은 `NewBoss` 헬퍼 함정과 같은 이유로 비활성 오브젝트에 전부 붙인 뒤 켜는 순서를 썼다.
  - 이 세션은 에디터 접근이 없어 **컴파일·새 테스트 실행·전체 재실행을 전혀 확인 못 했다** — 다음에
    에디터 연 사람이 확인할 것. 끌어당김 말고 넉백(피격 밀림)도 "이동 제한"으로 볼지는 사용자가
    언급하지 않아서 손대지 않았다 — 필요하면 알려달라고 할 것(`HANDOFF.md` "확인 필요" 참고).

> **병합 메모(2026-11-18, 번호 충돌 해결)**: 아래 (135)는 `labo3` 로컬에서는 (128)로 쓰여 있었으나, 그사이 `main`이
> (128)~(134)를 다른 내용(플립북 전환·몹 그림·공격 중 이동 잠금 등)으로 이미 채워 넣어서 **(135)로 재번호**했다 —
> 내용·날짜·작성자 표시는 그대로이며 번호만 바꿨다. 아래 "다음 할 일" 목록의 항목 7도 같이 (135)로 맞췄다.

- **2026-11-18 (135)** — **[나] 2지역 보스 "부서진 여신상" 신규 구현 — 잡기·휘두르기 2패턴**(사용자가 올린
  명세서 `부서진_여신상_스킬_구현_명세서.docx` + 별도 요청서 `message.txt`를 근거로, **요청서의 확정 단일값이
  명세서의 범위값보다 우선 적용된다**고 사용자가 직접 밝힘).
  - **범위**: 이번엔 **잡기·휘두르기 둘 뿐**이다. 애니메이션·보스 체력바 UI·사운드·카메라 흔들림·추가
    패턴(명세서에 더 있었더라도)은 사용자가 명시적으로 범위 밖이라고 선언해서 손대지 않았다. 애니메이션이
    빠진 자리는 지금 다른 보스와 같은 기본 도형 그림(임시) 그대로다.
  - **설계는 1지역 보스 `BlobLordBoss`의 틀을 그대로 따른다**(`CLAUDE.md`가 정한 "커스텀 보스" 패턴) —
    `IEnemyMotion` 구현, `Pattern`/`State` 두 enum, 패턴마다 Telegraph(경고)→Attack(판정)→Recovery(회복)
    상태머신, `VisualSize`/`HitRadius` static 필드, `Systems/EnemySetup.SetupBoss`에 타입 분기 추가.
  - **새 파일 — `Enemies/BrokenGoddessBoss.cs`(신규, ~470줄)**: 메인 보스 스크립트.
    - **잡기(Grab)**: 사각 경고(`DotShapes.Rect`, 새로 만든 모양) → 돌진 → 성공 시 플레이어를
      `Core.IGrabbable`로 붙잡아 보스 쪽으로 당겼다가(이즈아웃 보간) 잠깐 들고 있다 최대체력 20% 피해를
      1회만 주고 놓아준다. 범위를 벗어나면 그대로 실패(피해 없음).
    - **휘두르기(Sweep)**: 부채꼴 경고(`DotShapes.Wedge`, 새로 만든 모양) → 판정(최대체력 15% 피해, 1회) —
      판정은 거리뿐 아니라 **방향 고정 시점의 각도**(`Mathf.DeltaAngle`)까지 봐서, 경고가 뜬 뒤 대상이
      뒤로 돌아가면 맞지 않는다.
    - 패턴 선택은 `BlobLordBoss`처럼 각자 쿨다운 + "연속 같은 패턴 금지" 규칙, 둘 다 가능하면 50/50.
    - 공격 판정은 프로젝트 관례대로 `Physics2D.OverlapBox` 대신 **수동 AABB/각도 계산**
      (`InGrabBox`/`InSweepArea`, 둘 다 `public static`)으로 — 명세서가 OverlapBox를 "써도 된다"고만
      했고 강제하지 않아서, 기존 `Boss.DoSlam`/`BlobLordBoss.InImpactArea`와 같은 방식으로 맞췄다.
    - 몸통 접촉 피해는 `IEnemyContactDamageModifier.ContactDamageMultiplier => 0`(없음) — **확인 필요**:
      명세서·요청서 둘 다 몸통 접촉 피해를 요구하지 않아서 0으로 뒀는데, 팀장이 다르게 원하면 이 한
      줄만 고치면 된다.
    - `IGrabExempt`도 구현(보스 자신은 다른 보스의 "붙잡기 면제" 대상과 같은 식으로 처리해 둠 — 섬영
      칼날폭풍의 "끌고 다니기"에 잡기 보스가 끌려가지 않게 하는 기존 관례와 동일).
  - **새 파일 — `Core/IGrabbable.cs`**: `BeginGrab`/`MoveGrabbedTo`/`EndGrab`/`IsGrabbed` — 플레이어가
    어떤 보스에게도 똑같이 "붙잡히는" 인터페이스. `Core`에 둔 이유: `Enemies`(보스)가 `Characters`를
    직접 참조하면 계층 위반(둘 다 2층)이라, 낮은 층 인터페이스로 방향을 뒤집는 기존 패턴
    (`ISpawnProtectable`과 같은 자리) 그대로 따름.
  - **수정 — `Characters/CharacterMover2D.cs`**: `IGrabbable` 구현 추가. 잡혀 있는 동안 `Update`/
    `FixedUpdate`를 전부 건너뛰고(이동·점프 입력 무시), 중력을 0으로 꺼서 보스가 옮기는 위치에 그대로
    따라간다. `GameInput.PlayerGrabbed = true/false`를 같이 토글. `OnDisable`/`ResetForRun`에서도 잡힌
    상태를 반드시 풀어서(`EndGrab`) 런 재시작·캐릭터 전환 때 중력 0이 영구히 남는 버그를 막음.
  - **수정 — `Core/GameInput.cs`**: `public static bool PlayerGrabbed` 추가, `CombatKey`(공격/스킬 공용
    입력 문)가 `PlayerGrabbed`일 때도 꺼지게 — 잡혀 있는 동안 플레이어가 공격/스킬을 못 쓰게 막는다
    (명세서 취지상 당연한 처리로 판단, 별도 확인 문구는 없었음).
  - **수정 — `Enemies/GroundWarning.cs`**: 기존 `Show(point, radius)`(원형 경고)에 더해 **사각/부채꼴 같은
    임의 스프라이트**를 쓰는 `ShowCustom(point, sprite, scale)`을 추가 — 원형 전용이던 기존 경고 오브젝트를
    그대로 재사용하기 위함(새 경고 클래스를 안 만들고 1지역 보스와 같은 자원 재사용).
  - **수정 — `Combat/DotShapes.cs`**: `Rect(w,h)`·`Wedge(radius, halfAngle)` 두 모양 추가(기존
    `Ring`/`Ellipse`/`Arc` 캐시 패턴 그대로).
  - **수정 — `Systems/EnemySetup.cs`**: `SetupBoss`에 `BrokenGoddessBoss` 분기 추가(`BlobLordBoss` 분기
    바로 옆, 같은 `FitToWorldSize` 호출 패턴).
  - **수정 — `Tests/PlayMode/OriginalFidelityTests.cs`**: 이번에 새로 만든 cross-file 공개 API
    (`PlayerGrabbed`·`BeginGrab`/`MoveGrabbedTo`/`EndGrab`·`ShowCustom`·`DotShapes.Rect`/`Wedge`) 7개를
    `mustBeWired` 목록에 등록 — CLAUDE.md가 경고하는 "정의만 하고 호출부를 안 만드는" 부류 사고를 막기 위해.
  - **새 파일 — `Tests/PlayMode/Enemies/BrokenGoddessBossTests.cs`**(신규): `CLAUDE.md`의
    "Rigidbody2D/Collider2D가 얽힌 로직은 PlayMode 테스트 필수" 규칙에 따라, 프리팹이 아직 없어도
    `AddComponent`로 보스를 직접 구성해 테스트 7개(순수 판정 함수 2개 + 플레이 흐름 5개: 잡기 성공,
    잡기 실패(사거리 벗어남), 휘두르기 빗나감(방향 고정 후 대상이 뒤로 이동), 패턴 연속 선택 금지,
    보스 비활성화 시 즉시 풀려나는지)를 새로 작성.
  - **이 세션은 Unity 에디터에 접근할 수 없어서(디바이스 브리지로 파일만 씀) 아래는 전혀 실행해 본 적이
    없다 — 사용자가 에디터에서 직접 확인 필요**:
    1. 새 PlayMode 테스트 7개가 실제로 통과하는지(컴파일만 눈으로 확인했을 뿐 배치 실행을 못 했음).
       → **2026-11-18 사용자가 실제로 돌려 확인, 아래 "2026-11-18 추가"·"추가 2" 참고.**
    2. ~~프리팹 `Enemy_BrokenGoddess` 생성~~ → **2026-11-18 완료, 아래 "추가 3" 참고.**
    3. ~~`MonsterCatalog`의 `regionBosses`에 2지역 항목 등록~~ → **2026-11-18 완료, 아래 "추가 3" 참고.**
    4. 실제 플레이로 잡기/휘두르기 둘 다 눈으로 확인(경고 모양이 사각/부채꼴로 제대로 보이는지, 잡힌
       플레이어가 입력이 막힌 채 끌려오는지, 보스를 중간에 죽이거나 씬을 바꿔도 플레이어가 영구히
       안 풀리는 버그가 없는지). **아직 미완료 — 이 세션은 플레이 자체를 할 수 없음.**
  - **확인 필요(명세서의 "선택 적용" 두 가지, 이번엔 구현 안 함)**: (1) 회피 무적 중엔 잡기가 실패하게
    하는 선택 규칙 — `Characters`의 무적 판정을 더 들여다봐야 해서 범위를 넘는다고 판단해 보류.
    (2) 돌 조각이 흩날리는 비주얼 — 애니메이션/VFX라 이번 작업 범위(message.txt가 명시적으로 제외)
    밖이라 손대지 않음. 둘 다 사용자가 필요하다고 하면 다음 스프린트에서.
  - **2026-11-18 추가(사용자가 실제로 에디터에서 돌려 보고 잡은 것)**: `CreationOwnershipTests.OnlyListedOwners_CreateObjectsOrAttachComponents`
    실패 — `Enemies/BrokenGoddessBoss.cs`가 경고 2개를 `Instantiate`하는데 생성 담당 목록에 안 적어 둠. `BlobLordBoss.cs`와 같은
    칸으로 등록(이유 동일 — 경고 프리팹 재사용, 판정은 보스가). 그리고 `BrokenGoddessBossTests` 5개(순수 판정 2개 제외 전부)가
    전부 타임아웃으로 실패 — **원인은 테스트 쪽 `NewBoss` 헬퍼**: `new GameObject(name, typeof(EnemyMove), ..., typeof(BrokenGoddessBoss))`처럼
    활성 오브젝트에 한 번에 여러 타입을 붙이면 **타입마다 붙는 즉시 `Awake()`가 돈다** — 목록에서 `EnemyMove`가
    `BrokenGoddessBoss`보다 앞이라 `EnemyMove.Awake()`의 `GetComponent<IEnemyMotion>()`이 그 시점엔 아직 없는
    `BrokenGoddessBoss`를 찾다가 null로 캐시해서, 보스의 `GetHorizontalSpeed`가 한 번도 안 불리고 상태머신이 Idle에
    영원히 머물렀다(그래서 거기 의존하는 테스트 5개가 몽땅 타임아웃). **프리팹으로 세우는 실제 게임 경로는 문제없다**
    (인스턴스화 때 컴포넌트가 전부 먼저 붙고 나서 Awake가 돈다 — 운영 코드가 아니라 테스트 헬퍼만의 함정). 고치는 법:
    오브젝트를 비활성 상태로 만들어 두고 전부 `AddComponent`로 붙인 뒤 맨 마지막에 `SetActive(true)`(그때는 전부 이미
    붙어 있어 어느 쪽 `Awake`가 먼저 돌든 상관없다). `BrokenGoddessBossTests.cs`의 `NewBoss`를 이 방식으로 고침.
  - **2026-11-18 추가 2(사용자가 고친 뒤 다시 돌려서 또 잡은 것)**: 위 두 가지를 고치고 다시 돌리니
    `Grab_SuccessPullsAndDamagesOncePercentOfMaxHp`가 "한 번만 맞아야 한다 Expected: 1 But was: 2"로 깨짐 —
    **보스 코드 버그가 아니라 테스트 자체의 설계 결함**이었다. 테스트가 "처음 고른 패턴이 휘두르기면 건너뛰고
    잡기가 나올 때까지 한 번 더 기다린다"는 분기를 넣어 뒀는데, **그 먼저 나온 휘두르기도 사거리 안이라 실제로
    맞는다** — 그래서 더미의 `hits`가 그 휘두르기 몫 1 + 뒤이은 잡기 몫 1 = 2가 돼서 "한 번만"이 깨졌다
    (요청서가 틀려서가 아니라, 랜덤으로 휘두르기가 먼저 골리는 실행에서만 50%쯤 걸리는 테스트 설계 결함 —
    `Choose()`가 매번 `Random.value`로 고르니). `Grab_FailsWhenTargetLeavesRangeBeforeThrust_NoDamageNoPull`도
    같은 구멍이 있어서 같이 고쳤다(`Sweep_MissesWhenTargetMovesBehindAfterDirectionLocked`는 `NewTarget`을
    써서 애초에 `IGrabbable`이 없는 대상이라 잡기가 걸려도 안 맞으므로 이 문제가 없다 — 안 고침). 고치는 법:
    "이번 잡기 시도" 직전에 `damageable.hits`/`.taken`을 기준점으로 찍어 두고, 그 뒤로 **늘어난 양**만 비교하게
    바꿔서, 우연히 먼저 골린 휘두르기 몫은 범위 밖으로 뺐다. **함께 보고된 `SpinAttack_HitsEnemyInRadius_SkipsSpawnProtectedAndOutOfRange`
    (섬영 `BladeCombatTests`) 실패는 이 작업과 무관해 보인다** — 이 세션은 `BladeCombat.cs`·그 테스트 파일을 전혀
    안 건드렸고, 로그 (131)에 이미 "`BladeCombatTests.SpinAttack_HealsPlayer…`가 한 번 실패했다가 재실행에서
    통과(타이밍 불안정으로 보임)"로 같은 부류의 기존 불안정 테스트가 적혀 있다 — 한 번 더 돌려서 재현되는지
    볼 것(계속 깨지면 그건 별도로 봐야 할 기존 이슈).
  - **2026-11-18 추가 3(사용자가 "어 오류없이 잘되네"로 테스트 확인한 뒤, 남은 프리팹·카탈로그 등록도 요청)**:
    프리팹 `Enemy_BrokenGoddess.prefab`과 카탈로그 등록을 **에디터 없이 YAML을 손으로 작성해** 끝냈다 —
    `Enemy_BlobLord.prefab`(1지역 보스, `Enemy_Base.prefab`의 PrefabInstance 변형)을 그대로 읽어 구조를
    본떴다: `PrefabInstance.m_Modifications`로 `m_Name`→"Enemy_BrokenGoddess"·`isBoss`→1 오버라이드(둘 다
    `Enemy_Base.prefab`의 실제 fileID/guid를 `target`으로), `m_AddedComponents`로 `BrokenGoddessBoss`
    MonoBehaviour 하나 추가(스크립트 guid는 `BrokenGoddessBoss.cs.meta`에서 그대로 읽음), 그 필드
    `warningPrefab`은 BlobLord와 **같은 공용 `GroundWarning.prefab` 참조**(별도 경고 프리팹을 새로 만들
    필요 없음, `GroundWarning.ShowCustom`을 재사용하는 설계라 하나로 충분). BlobLord와 달리 추가 자식
    GameObject(들고 있는 돌·투척 경로선 등)가 없어서 `m_AddedGameObjects: []`로 그만큼 더 단순하다.
    새 fileID·새 guid는 무작위 생성(19자리 십진수 fileID, 32자리 16진 guid). `MonsterCatalog.asset`의
    `regionBosses`에는 1지역 항목과 **정확히 같은 참조 규칙**으로 `region: 2` 항목을 추가했다 —
    `prefab.guid`는 1지역처럼 "변형이 상속한 베이스의 guid"가 아니라 **그 변형 프리팹 자신의 `.meta` guid**,
    `prefab.fileID`는 그 변형이 새로 갖는 "stripped 루트 GameObject"의 fileID다(1지역 항목의 guid
    `b369f7be9380789499622d23edcd8d0b`가 실제로 `Enemy_BlobLord.prefab.meta`의 guid와 일치하는 걸 직접
    대조해서 확인한 규칙). **이 세션은 에디터를 한 번도 열어본 적이 없어 손으로 쓴 YAML이 실제로 Unity가
    읽을 때 깨지지 않는지 전혀 검증 못 했다** — 다음에 에디터를 연 사람이 가장 먼저 할 일은 (a) 콘솔에
    import 에러가 없는지, (b) 프리팹을 선택해 인스펙터에 `BrokenGoddessBoss` 컴포넌트와 `warningPrefab`
    필드가 정상으로 보이는지, (c) `MonsterCatalog` 에셋의 `regionBosses` 리스트 2번째 항목이 인스펙터에서
    이 프리팹을 정상으로 가리키는지 확인하는 것. 위 "다음 할 일" 7번 ④(실제 플레이 확인)는 여전히 남아있다.
  - **2026-11-18 추가 4(사용자가 에디터에서 열자마자 콘솔 오류로 잡은 것)**: `Worker2: Failed to convert
    9589630643815358719 to a signed 64 bit int in file 'Assets/Data/Enemies/MonsterCatalog.asset'` —
    바로 위 "추가 3"에서 무작위로 만든 stripped GameObject fileID(`9589630643815358719`, ≈9.59×10¹⁸)가
    **Unity의 fileID가 signed 64비트 정수(최댓값 `9223372036854775807`, ≈9.22×10¹⁸)로 파싱된다는 걸
    놓쳐서** 그 한도를 넘어버린 것 — 무작위 생성 때 자릿수(19자리)만 맞추고 실제 범위는 확인하지 않은
    실수. `MonsterCatalog.asset`의 region 2 `prefab.fileID`와 `Enemy_BrokenGoddess.prefab`의 stripped
    GameObject id(`--- !u!1 &9589630643815358719 stripped`)·`m_GameObject` 참조 두 곳 모두 같은 값을 써서
    같이 깨져 있었다. 범위 안의 새 값(`6017654334565820054`, int64 최댓값 미만)으로 두 파일 다 맞춰
    고쳤다. **다음부터 비슷한 fileID를 무작위 생성할 땐 `random.randint(10**18, 9223372036854775807)`처럼
    상한을 int64 최댓값으로 명시할 것** — 19자리 숫자라고 다 안전한 게 아니다.
  - **2026-11-18 추가 5(사용자가 실제 플레이로 발견 — "잡기에 데미지가 없나?")**: 잡기는 성공해서
    끌려오고 풀려나기까지 멀쩡해 보였지만, 끝날 때 줘야 할 피해(최대체력 20%)가 가끔 안 들어갔다 —
    **코드 버그가 아니라 설계상 빠진 부분**이었다. `PlayerHealth.TakeDamage`는 원본 그대로
    `if (p.invuln > 0) return;`(맞은 뒤 0.9초 무적, 연타 방지용)를 지키는데, 잡기는 끌어당기기(0.5초)
    +붙잡아둠(0.2초) = **0.7초**가 걸려서 그 0.9초 무적 창과 겹칠 수 있는 타이밍이다 — 근처 다른
    몹에게 막 맞아서 무적이 돌고 있는 채로 잡히면, `FinishGrab()`이 주는 피해가 그 무적에 조용히
    씹혔다(잡기 자체의 성공/실패와는 무관 — 붙잡기는 됐는데 피해만 안 들어가는 상태). 명세서·요청서
    둘 다 이 상호작용을 언급하지 않아서 처음엔 안 다뤘던 부분.
    - **고친 법**: `Core/IDamageable.cs`에 기본 구현이 있는 새 메서드 `TakeDamageIgnoringInvuln(amount, source)`
      추가(기존 `TakeTickDamage`와 같은 "기본은 `TakeDamage`로 위임, 필요한 구현체만 오버라이드" 패턴) —
      무적 개념이 없는 구현체(`EnemyHealth` 등)는 아무것도 안 바꿔도 된다. `Characters/PlayerHealth.cs`는
      기존 `TakeDamage`를 `ApplyDamage(amount, source, ignoreInvuln)` 공용 메서드로 쪼개고, 새 메서드가
      `ignoreInvuln: true`로 그 검사 한 줄만 건너뛰게 오버라이드(넉백·히트필·부활 등 나머지는 전부 동일).
      `Enemies/BrokenGoddessBoss.FinishGrab()`만 `TakeDamage` 대신 `TakeDamageIgnoringInvuln`을 부르도록
      바꿨다 — **휘두르기(Sweep)는 그대로 일반 `TakeDamage`**(판정 순간 즉시 1회라 이 문제가 없다,
      바꿀 이유 없음). `Tests/PlayMode/OriginalFidelityTests.cs`의 `mustBeWired`에도 등록(cross-file API).
    - **새 테스트 — `Grab_DamageIgnoresPlayerInvulnerability`**: `Dummy` 대신 실제 `PlayerHealth`를 붙여서
      잡기 시작 전에 `GrantInvuln(999f)`로 긴 무적을 미리 걸어 두고도 끝날 때 체력이 깎이는지 확인.
      원래 걸려 있던 무적 자체를 지우는 게 아니라 "이번 피해에서만 그 검사를 건너뛴다"는 것도 같이
      확인(`InvulnRemaining`이 여전히 0보다 큰지).
    - 이 세션은 에디터 접근이 없어 컴파일·테스트 실행을 직접 확인 못 했다 — **다음에 에디터 연 사람이
      새 테스트 포함 전체 재실행으로 확인할 것.**
  - **2026-11-18 추가 6(사용자 요청 — 기기 바꿔가며 git으로 동기화하는 중이라 매번 처음부터 플레이해서
    확인하기 번거롭다, 바로 위 수정을 직접 플레이로 확인하기 위함)**: 새 에디터 메뉴
    `Assets/Editor/BossFieldTestMenu.cs`(`ChronoSavior/보스전 테스트/…`) 추가 — 지역 토벌 100마리를
    매번 다시 하지 않고 Play 중 메뉴 클릭 한 번으로 **그 지역 보스전에 바로 입장**한다(1·2지역, 보스
    전용 스크립트가 있는 지역만). `Systems/EnemySpawner.cs`에 이미 "평소엔 안 타지만 `StartRun(region,
    RunMode.Boss)`로 바로 보스전을 여는 경로(테스트 등)를 쓸 수 있다"고 적혀 있던 경로를 그대로
    쓴 것 — `GameFlow.StartRun(region, RunMode.Boss, …, spendDay: false)`를 직접 부른다.
    - **세이브를 안 건드린다**: 토벌 수·보스 해금 여부는 `StageSelectScreen`(로비 UI) 쪽에만 있는
      검사라 `StartRun`/`CombatDirector.BeginField` 자체엔 아예 없다 — 그래서 진행 상태를 전혀 어지르지
      않고 곧바로 들어갔다 나올 수 있다. `spendDay: false`로 멸망까지 남은 날도 안 깎인다(에디터
      디버그 진입과 같은 값, `GameFlow.cs:101`).
    - `MechanicTestMenu.cs`와 똑같은 근거로 CLAUDE.md의 "원본에 없던 디버그 키 금지"에 해당하지
      않는다 — 그건 **게임 안 입력**(R 부활 등) 얘기고, 빌드에 안 들어가는 에디터 메뉴는 별개다.
    - 사용법: Play를 누른 뒤(타이틀·로비·결과 화면 등 아무 데서나) 메뉴에서 "2지역 보스전 바로 입장
      (부서진 여신상)"을 누르면 즉시 2지역 보스방으로 들어간다. 이걸로 위 "추가 5" 수정(잡기 무적
      버그)이 실제로 고쳐졌는지 눈으로 바로 확인할 수 있다.
    - 이 세션은 에디터 접근이 없어 메뉴가 실제로 Unity에서 뜨는지·눌렀을 때 정말 들어가는지 확인 못
      했다 — **다음에 에디터 연 사람이 먼저 한 번 눌러서 확인할 것.**
  - **2026-11-18 추가 7(사용자 "잘되네 이제 여신상 완성을 하고싶은데" — AskUserQuestion으로 범위 확정:
    그림/애니메이션 교체·보스 체력바 UI 연결·타격감(사운드+카메라 흔들림). 선택 안 한 2가지(회피
    무적 중 잡기 실패 처리, 돌 조각 디버그 VFX)는 이번에도 안 함)**: 사용자가 실제 스프라이트(대기 4·
    이동 4·잡기 7·휘두르기 5·피격 1·사망 8장, 전부 높이 64px — 대기/이동/피격/사망은 80px 폭, 잡기/
    휘두르기는 100px 폭)를 올려서 바로 `Enemies/BrokenGoddessBoss.cs`에 반영했다. 요청서 1절의
    "애니메이션 구현하지 마"는 **그때 정식 아트가 없던 시점의 범위 제한**이었다고 판단하고(그림이
    없는데 애니메이션을 만들 수 없었을 뿐, 지금 사용자가 "완성해달라" 요청과 함께 그림까지 올린
    것으로 그 제한은 해소됐다고 해석) 머리 주석에 그 경위를 그대로 남겼다 — 다르게 보일 경우를 위해
    여기 명시한다.
    - **그림/애니메이션**: 1지역 `BlobLordBoss`와 똑같은 패턴(Animator 미사용, 상태머신이 직접
      `SpriteRenderer.sprite`를 고른다) — `idleArt`/`moveArt`/`grabArt`/`sweepArt`/`hitArt`/`deathArt`
      6개 `SpriteFlipbook` 칸 + get/set 프로퍼티 추가. 대기·이동은 시간 기반 되풀이(`FrameAt`), 잡기·
      휘두르기는 BlobLord의 튀어오르기·투척처럼 **상태 진행도로 몇 번째 장인지 직접 계산**(fps 안 씀) —
      잡기 7장을 준비1·경고1·팔뻗기1·끌어당기기3·붙잡아둠1로, 휘두르기 5장을 준비1·경고2·판정2로
      나눴다(끌어당기기가 가장 길고 역동적인 구간이라 세 장을 줌 — 정확한 장면 배분은 "확인 필요",
      `HANDOFF.md`). 피격은 `CombatEvents.EnemyDamaged` 구독(BlobLord의 `HandleDamaged`와 동일)으로
      0.15초 최우선 표시. 사망은 `IDeathAnimated.PlayDeathAndDestroy()`를 새로 구현(BlobLord와 동일한
      코루틴 패턴) — 콜라이더를 끄고 붙잡은 대상을 풀어준 뒤 8장을 재생하고 Destroy.
    - **`VisualSize` 보정**: 그림 들어오기 전 임시 크기(1.30×1.50, 공통 보스 수치)는 세로는 그대로 두고
      가로만 실제 그림 비율(80:64 = 1.25)에 맞춰 1.875로 고쳤다(세로를 유지해 기존 공통 보스 체감 크기를
      거의 그대로 두면서 가로만 늘여 그림이 안 눌리게) — `HitRadius`도 같은 비율로 0.65→0.75.
    - **에셋 임포트는 에디터 메뉴에 맡겼다**: PNG 29장은 디바이스 브리지로 `Assets/Resources/Art/Enemies/
      BrokenGoddess/`에 이미 옮겨 놨지만(파일명 `Enemy_BrokenGoddess_<동작>_NN.png`), 이 세션은 Unity
      에디터가 없어 Sprite 임포트 설정(PPU·Point 필터)·`SpriteFlipbook` 에셋 생성·프리팹 필드 연결을
      직접 할 수 없다 — 새 파일 **`Assets/Editor/BuildBrokenGoddessArt.cs`**(메뉴 `ChronoSavior/보스
      그림 연결/부서진 여신상`, `Editor/BuildEnemySkins.BuildBossArt`와 같은 패턴)가 그걸 전부 한다.
      **다음에 에디터를 연 사람이 반드시 이 메뉴를 한 번 돌려야** 그림이 실제로 보인다 — 돌리기 전엔
      프리팹이 기본 도형 그림 그대로다.
    - **보스 체력바 UI**: 따로 만들 게 없었다 — `CombatHud`의 보스 체력바는 `EnemyHealth.isBoss`(이미
      이 프리팹에 1로 설정돼 있었다, 2026-11-17에 확인됨) 하나로 이미 범용으로 동작한다. 다만 이름
      표시(`RegionConfig.BossNameOf`)가 2지역엔 비어 있어 그냥 "보스"로만 뜨고 있던 것을 확인하고
      `RegionConfig.BossNames[1] = "부서진 여신상"`으로 채웠다(1지역 "덩어리 지배자"와 같은 방식).
    - **타격감**: 피해가 들어가는 매 순간은 이미 `PlayerHealth.ApplyDamage`가 `HitFeel.PlayerHurt()`
      (붉어짐 0.35+흔들림 7/0.22)와 사운드(`SfxEvents.RaisePlayerDamaged`)를 공통으로 걸고 있어서(잡기·
      휘두르기 둘 다 그 경로를 그대로 탄다) 보스별로 새로 만들 게 없었다 — `BlobLordBoss`도 같은 이유로
      `SfxEvents` 호출이 하나도 없다(전부 공통 경로). 대신 BlobLord의 착지 흔들림(12/0.3)·투척 흔들림
      (5/0.15)처럼, **그 순간을 더 강조하는 여분의 흔들림**만 추가했다 — 잡기 성공(스냇치) 순간
      `HitFeel.Shake(8f, 0.2f)`, 휘두르기 명중 순간 `HitFeel.Shake(6f, 0.18f)`(둘 다 PlayerHurt 기본값
      위로 덮어쓴다 — `HitFeel.Shake`는 기존·신규 중 큰 쪽을 택한다). **이 두 수치는 임의로 고른 값이다
      — "확인 필요"**(`HANDOFF.md`).
    - **테스트**: `Tests/PlayMode/Enemies/BrokenGoddessBossTests.cs`에 `BodyArt_IsWiredOnThePrefab`(BlobLord와
      같은 패턴 — **메뉴를 돌리기 전까진 실패하는 게 정상**, 프리팹 칸이 비어 있어서)·
      `Death_TurnsCollidersOff_WhileDeathArtPlays`·`Death_ReleasesGrabbedTargetImmediately`(둘 다 그림
      유무와 무관하게 지금 바로 통과해야 하는 로직) 3개 추가.
    - 이 세션은 에디터 접근이 없어 **컴파일·`BuildBrokenGoddessArt` 메뉴 실행·전체 테스트 재실행을 전부
      확인 못 했다** — 다음에 에디터 연 사람이: (a) 컴파일 에러 없는지, (b) 메뉴 `ChronoSavior/보스 그림
      연결/부서진 여신상` 실행, (c) 전체 PlayMode 재실행(`BodyArt_IsWiredOnThePrefab` 포함 전부 통과하는지),
      (d) `ChronoSavior/보스전 테스트/2지역 보스전 바로 입장`으로 직접 들어가서 그림이 자세마다 바뀌는지·
      보스 체력바에 "부서진 여신상" 이름이 뜨는지·잡기·휘두르기 흔들림이 느껴지는지 눈으로 확인할 것.
  - **2026-11-18 추가 8(사용자가 메뉴를 실제로 돌리고 Play도 재시작했는데 "보스 세모로 보이는데" —
    메뉴 실행 자체와 무관한 별도 버그를 발견·수정)**: `AskUserQuestion`으로 "메뉴를 실제로 돌렸는지"·
    "Play 재시작했는지"·"콘솔에 뜬 메시지"를 하나씩 확인해서 **메뉴 미실행·Play 세션이 오래됐을
    가능성을 먼저 배제**했다(사용자: "연결한건데", "네 Play를 멈추고 다시 시작함", "'그림 연결 끝'
    성공 메시지만 뜸" — 경고·에러 전혀 없음). 그래서 디바이스 브리지로 프리팹·플립북 에셋·카탈로그를
    직접 읽어 대조했다:
    - `Enemy_BrokenGoddess.prefab`을 읽어 보니 `BrokenGoddessBoss` 컴포넌트의 `idleArt`/`moveArt`/
      `grabArt`/`sweepArt`/`hitArt`/`deathArt` 6개와 `m_Sprite` 오버라이드 전부 **멀쩡히 연결돼 있었다**
      (guid가 실제 `Flipbook_BrokenGoddess_*.asset`·그 첫 프레임 스프라이트와 정확히 일치, `Enemy_BlobLord.prefab`과
      똑같은 `type: 2` 참조 패턴) — **메뉴는 제대로 일했다. 그림 연결 자체는 문제가 아니었다.**
    - 진짜 원인은 "추가 3"에서 **에디터 없이 손으로 쓴 `MonsterCatalog.asset`의 `regionBosses[region: 2].prefab`
      참조**였다 — `guid`는 맞는데(`Enemy_BrokenGoddess.prefab.meta`와 일치) **`fileID`가 틀렸다**
      (`9589630643815358719`, "추가 4"에서 int64 오버플로를 고치며 새로 지어낸 값인데, 그 값을 실제
      프리팹 파일의 stripped 루트 GameObject id(`8822927722436127948`)로 맞춰 쓰는 걸 빠뜨렸다). 1지역
      항목(`region: 1`)은 `Enemy_BlobLord.prefab`의 실제 stripped 루트 id(`7103290951828203443`)와
      정확히 일치해서 문제없었는데, 2지역 항목만 이 대조를 안 거친 상태로 남아 있었던 것 — **존재하지
      않는 fileID를 가리키는 참조라 Unity가 조용히 null로 처리**하고, 그 null을 쓰는 스폰 경로가 바로
      일반 보스 placeholder(`MonsterCatalog.bossPrefab`, 세모 도형)로 떨어진 것으로 보인다(에러·경고가
      안 뜨는 이유 — null 오브젝트 참조 자체는 예외가 아니라 조용한 폴백이라서). `BuildBrokenGoddessArt`
      메뉴는 프리팹 파일을 경로로 직접 여닫기 때문에 이 카탈로그 참조와 무관해 "메뉴는 성공, 그런데
      스폰은 다른 프리팹"이라는 모순이 생겼던 것.
    - **고친 법**: `MonsterCatalog.asset`의 `region: 2` 항목 `prefab.fileID`를 `9589630643815358719` →
      `8822927722436127948`(실제 프리팹의 stripped 루트)로 한 줄만 수정. `guid`는 원래부터 맞았으므로
      안 건드림.
    - 이 세션은 여전히 에디터 접근이 없어 **수정 후 실제로 2지역 보스가 제대로 뜨는지 직접 확인 못
      했다** — 다음에 사용자가 Play에서 `ChronoSavior/보스전 테스트/2지역 보스전 바로 입장`으로 들어가
      부서진 여신상 그림이 실제로 보이는지부터 확인할 것. 또한 **이번처럼 손으로 쓴 YAML에서 외부
      참조(다른 에셋이 가리키는 fileID)를 추가할 때는, 그 fileID가 참조 대상 파일 안에 실제로 존재하는
      그 값인지 대조하는 걸 앞으로 빠뜨리지 말 것** — guid만 맞고 fileID가 틀려도 Unity는 에러를 내지
      않고 조용히 null로 넘어가므로, 눈으로 보지 않으면 영원히 모를 수 있는 종류의 실수다.
  - **2026-11-18 추가 10(좌우 반전 수정을 커밋한 직후, 사용자가 컴파일 에러 스크린샷 — `BrokenGoddessBoss`에
    `IdleArt`/`MoveArt`/`GrabArt`/`SweepArt`/`HitArt`/`DeathArt`·`PlayDeathAndDestroy`가 없다는 CS1061
    7건)**: "Assets → Refresh"로도 안 없어진다고 해서 디바이스에서 `BrokenGoddessBoss.cs`를 다시 끌어와
    보니 — **"추가 7"(그림/애니메이션)과 "추가 9"(좌우 반전 수정) 두 커밋이 전부 사라지고 그 이전
    ("추가 6", 잡기 무적 버그 수정 직후) 상태로 돌아가 있었다.** 파일 크기(35728→25054바이트)·클래스
    인터페이스 목록(`IDeathAnimated` 빠짐)·`VisualSize`(임시값 1.30×1.50로 복귀)로 명백히 확인.
    `BrokenGoddessBossTests.cs`·`RegionConfig.cs`·`MonsterCatalog.asset`·프리팹은 전부 그대로였다 —
    **이 파일 하나만** 되돌아갔다(원인은 특정 못 함 — 유력한 설명: **이 세션의 모든 디바이스 브리지
    글쓰기는 git 커밋이 아니라 디스크에 바이트를 직접 쓰는 것뿐이라서**, 이 세션은 `device_bash`
    (기기 셸)가 없어 git add/commit을 한 번도 못 했다 — 그 상태에서 이 파일에 대해 git이 작업 트리를
    되돌리는 어떤 조작이든(`git checkout -- <파일>`, IDE의 "되돌리기", `git stash`, 브랜치 전환 등)
    일어났다면 커밋 안 된 수정은 조용히 사라지고 git에 실제로 들어 있던 예전 버전만 남는다 — 바로 그
    증상). **복구**: "추가 7"·"추가 9"의 변경을 처음부터 다시 적용했다 — 이번엔 단순 재현이 아니라
    `BlobLordBoss.cs`(완전한 실제 동작 코드, 지금 이 세션이 전체를 다시 읽을 수 있었다)를 그대로 본떠
    `UpdateBodySprite`/`GrabSprite`/`SweepSprite`/`At`/`PlayDeathAndDestroy`/`DeathSequence`/
    `OnEnable`·`OnDisable`(`CombatEvents.EnemyDamaged` 구독)/`LateUpdate`/`HandleDamaged`를 다시 짜고,
    좌우 반전 수정(`flipX = dir >= 0`)과 `HitFeel.Shake` 액센트 흔들림(잡기 8/0.2, 휘두르기 6/0.18)도
    같이 복원해 커밋했다. **다음에 에디터 연 사람이 꼭 확인할 것**: (a) 컴파일 에러가 진짜로 없는지
    (이번 복구는 BlobLord 패턴을 그대로 본떴지만 전체를 처음부터 다시 쓴 것이라 오탈자 위험이 전보다
    큼), (b) `BodyArt_IsWiredOnThePrefab`·`Death_TurnsCollidersOff_WhileDeathArtPlays`·
    `Death_ReleasesGrabbedTargetImmediately` 포함 전체 재실행. **더 중요한 것 — 재발 방지**: 이
    세션은 git 커밋을 할 수 없으니(`device_bash` 없음), **이 작업을 받는 사람이 지금 바로
    `git add -A && git commit`을 해야 한다** — 안 그러면 다음에 비슷한 git 조작(브랜치 전환·pull·
    IDE 되돌리기 등) 한 번에 오늘 복구한 것까지 통째로 다시 날아간다. `git status`로 지금 작업 트리에
    뭐가 커밋 안 돼 있는지부터 확인할 것(이 세션이 이번 대화에서 디스크에 쓴 파일 전부 — `BrokenGoddessBoss.cs`·
    `MonsterCatalog.asset`·`PROGRESS.md`·`HANDOFF.md` 등).
  - **2026-11-18 추가 9(위 수정 뒤 사용자가 "여신상 좌우가 반전된건같은데")**: 그림은 제대로 뜨는데
    방향이 거꾸로 — `IdleApproach`·`LockFacing`의 `body.flipX` 세 군데가 전부 `BlobLordBoss`의
    "그림은 오른쪽을 본다"(`flipX = dir < 0`) 관례를 그대로 복사해 썼는데, 실제 그림을 직접 열어
    확인하지 않고 복사한 게 원인이었다. `Enemy_BrokenGoddess_Grab_03.png`·`Enemy_BrokenGoddess_Sweep_03.png`
    (팔을 뻗고 휘두르는 중간 프레임, 방향이 가장 뚜렷하게 보임)를 디바이스 브리지로 직접 열어 보니
    **그림은 왼쪽을 본다** — BlobLord와 정반대 기준이었다. 세 `flipX` 대입의 부등호를 전부 뒤집었다
    (`dir < 0` → `dir >= 0` 등, `Enemies/BrokenGoddessBoss.cs`의 `IdleApproach` 두 곳 + `LockFacing`).
    **교훈**: 다른 보스 코드를 틀로 베낄 때 "그림이 어느 쪽을 보는가" 같은, 코드만 봐서는 안 드러나고
    그림을 직접 봐야 아는 전제는 그대로 복사하지 말고 매번 새로 확인할 것. 이 세션은 에디터가 없어
    **실제 플레이로 방향이 맞게 도는지 확인 못 함** — 다음에 에디터 연 사람이 `ChronoSavior/보스전
    테스트/2지역 보스전 바로 입장`에서 플레이어를 좌우로 오가며 보스가 그때그때 제대로 된 방향을
    보는지(접근·잡기·휘두르기 전부) 확인할 것.

- **2026-11-17 (134)** — **[사용자 세션] 캐릭터 그림 높이 0.5 → 0.75(도트 2) — 사용자 결정, 전체 566/566 통과**(사용자 "왜 이리 깨져 보이노" → 0.5는 48px 그림이 도트 1.33배라
  선이 들쭉날쭉 → 0.75 비교 캡처 → "0.75로 가자"). `CharacterArtSet.heights` 0.75(드루이드 칸은 64px 그림이라 1.0), 발 기준점은 `BuildCharacterFlipbooks`가 다시 계산(판정 반지름 0.25 = 16px),
  정지 그림 `chara_temp_01`도 같은 규칙으로 기준점. **판정(지름 0.5)·이동은 그대로, 그림만 1.5배.** 캡처 `CaptureUiPreview.RunEnemySkins`(플레이어도 실제 애니메이션 첫 장·높이로)·`RunCharacterPoses`.
  `DotScaleTests.Characters`가 드디어 통과 — 팀원 규칙(Transform 배율 1)과의 표준 결정 자체는 여전히 팀 확인(`HANDOFF.md`).

- **2026-11-17 (133)** — **[사용자 세션] 플립북 전환 목표 마저 — 전체 566 중 565 통과(남은 1 = 마법사 도트 0.5, 팀장 결정 대기)**(사용자 "목표 달성해봐, main 올리지 말고").
  - `UI/GameplaySfx`: 루프용 AudioSource를 코드로 붙이던 것(생성 책임 위반 — `CreationOwnershipTests` 실패의 마지막 원인) → 씬 `00_Persistent` › Audio › **SfxLoop** 자식에 배치하고 `[SerializeField] loopSource`로 연결
    (일회용 에디터 스크립트로 놓고 지움). 씬 구성 검증에 루프 소스 검사. ⚠️ 저장 때 PixelPerfectCamera가 카메라 Viewport Rect를 (0,0.125,1,0.75)로 바꿔 놓아 손으로 (0,0,1,1)로 되돌렸다(CLAUDE.md 경고 그대로).
  - **보스 '덩어리 지배자'**(제안서 트랙 B — 팀원이 보스를 만진다 해서 미뤘던 것, 사용자 지시로 이 브랜치에서): `BlobLordBoss` 그림을 경로 문자열 대신 프리팹 칸 `SpriteFlipbook`(튀어오르기 6·투척 4·이동 4·피격 1·사망 8,
    `Assets/Data/Enemies/Skins/Flipbook_BlobLord_*`, 메뉴 `ChronoSavior/몬스터 지역 그림 연결`이 채움 — 가져오기 설정은 팀원 것 그대로), 그림 갱신을 물리 콜백(`GetHorizontalSpeed`)에서 `LateUpdate`로,
    **사망 연출이 시작될 때 콜라이더를 끈다**(시체를 겨누지 않게). 이동·사망 fps는 에셋(10·8). 테스트 `BlobLordBossTests.BodyArt_IsWiredOnThePrefab`·`Death_TurnsCollidersOff_WhileDeathArtPlays`.
  - 96×48 재캔버스 대신 묶음별 기준점으로 한 것 — GPT 재확인 "유지"(사본은 프레임 픽셀을 다시 옮기지 않는 한 이점 없음).
  - 캡처 추가: `CaptureUiPreview.RunMageOrb`(빨강/보라 오브·일렁임이 손에, 좌우 반전 포함)·`RunBossArt`(보스 묶음이 프리팹에서 나온다).
  - **남은 것(결정 필요)**: 캐릭터가 깨져 보이는 건 높이 0.5유닛 = 도트 1.33배(정수 아님)라서 — 0.75(도트 2, 1.5배 커짐)로 갈지 팀장·사용자 결정(`DotScaleTests.Characters` 실패가 이것).

- **2026-11-17 (132)** — **[사용자 세션] 캐릭터 애니메이션 Animator → 코드 플립북 전환 완료**(`docs/animation-flipbook-proposal.md` 트랙 A + 마법사 차지 그림, GPT와 계획·결정).
  - `Characters/CharacterFlipbook`(씬 `20_Combat` Player·`10_Lobby` 아바타에 배치, 로비는 실제 시간): 우선순위 피격 > 공격(한 번, 재생 중 재공격은 재시작 안 함) > 유지(레이저 — 누르는 동안 공격 마지막 프레임) > 루프(차지 > 상승/하강 > 이동 > 서기).
    `PlayerRig.LoopPose`가 매 프레임 루프 자세를 정하고, 공격·피격은 일어난 곳에서 직접: `MageAttack` 발사(**갈래 무관 — 예전엔 효과음 이벤트 중 기본 공격 것만 들어서 불·블랙홀 법사는 공격 모션이 안 나왔다**), `GunnerAttack` 사격·레이저 유지/해제,
    `BladeSlashVfx` 베기(번갈이 숫자 원본), `PlayerHealth` 피격. `SfxEvents`는 다시 소리 전용.
  - `Editor/BuildCharacterFlipbooks`(메뉴 `ChronoSavior/캐릭터 애니메이션 연결`, 표가 원본): 프레임 가져오기 설정 + **묶음마다 기준점** — 가로는 머리 가운데(공격 그림 70px 캔버스는 몸이 오른쪽이라
    가운데 기준이면 공격할 때 몸이 10px 옆으로 튀었다), 세로는 "발 + 판정 반지름"(발이 판정 원 바닥, 몬스터와 같은 규칙). 마법사 오브·일렁임은 몸 공격 그림과 같은 캔버스라 같은 기준점.
    `Assets/Data/Characters/Anim/Flipbook_*`·`AnimSet_{Mage,Gunner,Blade}` 제자리 갱신, `CharacterArtSet.animSets`, 씬 배치·`MageChargeVfx` 칸까지 한 번에. 프레임·fps는 팀원 클립 그대로, 점프/하강 8장은 상승 3~5·하강 6~8.
    96×48 재캔버스는 안 했다 — 묶음별 기준점으로 같은 효과(원본 PNG 그대로).
  - `MageChargeVfx`: 오브·일렁임(빨강·보라)을 경로 문자열 로드 대신 직렬화 `SpriteFlipbook` 칸, 일렁임은 오브 앞(정렬 +2). `CharacterArtSet.animators` → `animSets`.
  - 삭제: `Assets/Data/Characters/Animations/`·`Animators/`(클립 8·컨트롤러 4), `Editor/BuildCharacterAnimations.cs`, 루트 `Claude outputs/` 사본.
  - 같은 브랜치에 `feature/attack-move-lock`(공격 중 이동 잠금, 로그 131) 병합 — 공격 신호를 붙이기 전에.
  - 테스트: `CharacterFlipbookTests` 6개(루프 이어 돌기·공격 재시작 안 함·피격이 끊음·레이저 유지·루프 자세 고르기·**불/블랙홀 법사 발사 → 공격 자세**), 그림 테스트 3개(`GameBootTests`×2·`LobbySceneTests`)는
    "그 캐릭터 자세 묶음을 입었나"로, `MageChargeVfxTests`는 직렬화 칸으로. 씬 구성 검증에 플립북·오브 칸 검사. **전체 564 중 562 통과** — 남은 실패 2:
    `CreationOwnershipTests`의 `UI/GameplaySfx.cs`(루프용 AudioSource를 코드로 붙임, 예전부터 — 씬 배치로 옮기면 해결)·`DotScaleTests.Characters`(마법사 0.5, 팀장 결정 대기). 씬 구성 검증 통과.
    캡처 `CaptureUiPreview.RunCharacterPoses`(세 캐릭터 × 자세 × 좌우)로 머리·발 정렬 확인.

- **2026-11-16 (131, 원래 브랜치 번호 107)** — **[사용자 세션] 공격 중 이동 잠금 — `feature/attack-move-lock`, 2026-11-17 `feature/anim-flipbook`에 병합**(사용자 "공격할 때 가만히 있는 모션인 거는 정지해서 공격하는 걸로", Codex와 설계·구현 검토 2회). 팀원 캐릭터 애니메이션(`labo3`)의 공격 그림이 제자리 자세라 달리며 쏘면 미끄러져 보이는 문제의 첫 단계. **땅**: 마법사 차지(누르는 동안) + 발사 자세(원본 `attackDur` 0.2÷공속), 메카닉 레이저(누르는 동안, 차징만 보여도) 동안 좌우 이동·점프 불가, 뒤돌기는 됨, 떼면 바로 이동. **공중**: 마법사 원본대로, 레이저는 새 좌우 입력만 무시·지금 가로 속도·중력 유지(다른 게임 사례 비교 후 사용자 결정). 메카닉 일반 사격·섬영 그대로, 워리어 미적용. `CharacterMover2D.AttackLock`(키트가 매 프레임, 땅 판정은 그 자리에서 다시 잼, 막힌 점프 입력은 버림, `ResetMotion`이 풀어 줌). 의도적 편차는 `docs/original-parity.md` 9절. 테스트 `AttackMoveLockTests` 9개(실제 바닥 위 미끄럼·점프 포함). PlayMode 546/548 — 실패 2건은 main에서 이미(위 (106)). 1차 실행에서 `BladeCombatTests.SpinAttack_HealsPlayer…`가 한 번 실패했다가 재실행에서 통과(섬영은 잠금을 안 씀 — 타이밍 불안정으로 보임). **에디터에서 직접 플레이해 손맛은 아직 안 봤다**. 다음: 애니메이션 연결(코드 프레임 넘기기, Codex 결정 — 그림 캔버스 공통 규격 재배치가 먼저, 팀원과 담당 정하기).

- **2026-11-17 (130)** — **[사용자 세션] 몬스터가 바닥에서 떠 보이던 것 — 발 기준점으로 해결(엘리트 포함)**(사용자 "몬스터들 바닥에서 뜨는 거 해결 안 되나?").
  원인 둘: 그림 아래 투명 줄(쥐 3px·멧돼지 5px·오크통 2px·슬라임 10px), 엘리트는 판정만 ×1.35(그림 그대로 — main에 원래 있던 현상). GPT 상의로 **P안**:
  `Editor/BuildEnemySkins`가 땅에 서는 종류의 그림 기준점을 "발(움직임 프레임 중 가장 낮은 불투명 줄) + 판정 반지름" 높이에 둔다 — 루트(= 판정 중심)는 그대로라
  `EnemyMove`의 지면·발판 Y 로직은 안 바뀌고 그림만 내려온다. 엘리트용 기준점(반지름 ×1.35)은 같은 텍스처의 둘째 그림(`_Elite`, 텍스처를 Multiple로)이고
  `RegionSkin.eliteMove`/`eliteHit` → `EnemySkinAnimator.Play(skin, elite)`. 까마귀(비행)·미배정 그림은 가운데 기준점. 오크통은 이제 도트 4에서도 묻히지 않고 정확히 닿는다.
  테스트 `EnemySkinTests.GroundedMonsters_FeetSitOnHitboxBottom_EliteToo`(쥐·멧돼지·오크통 × 일반/엘리트 — 발 = 판정 바닥). 전체 549 중 544 통과(실패 5는 애니메이터 쪽·마법사 도트, 무관).
  캡처 `CaptureUiPreview.RunEnemySkins`가 이제 물리가 쉬는 높이에 세우고 엘리트도 찍는다. **고블린·박쥐 옛 그림(지금 안 쓰임)과 다른 몹 종류(궁수·슬라임)는 그대로.**

- **2026-11-17 (129)** — **[사용자 세션] 몬스터 그림 적용 — 박쥐 자리 까마귀·고블린 자리 쥐·멧돼지·오우거 자리 오크통, 1지역부터**
  (팀원 요청 "2스테이지에 몬스터 적용" + 드라이브 `몬스터 모음.zip` 8종(32×32, 움직임 4 + 피격 1) → 사용자 "4종 배정" → "1스테이지도 바꿔라").
  - `Core/EnemyData.regionSkins`(`RegionSkin`: fromRegion·움직임 `SpriteFlipbook`·피격·왼쪽 그림 여부·도트 배율) + `SkinFor(region)`. 지금은 전부 1지역부터라 옛 `sprite`는 안 쓰인다
    (지역마다 다른 그림이 필요해지면 fromRegion이 큰 칸을 추가). `Systems/EnemySetup`이 스킨 첫 장을 꽂고 그 도트 높이로 크기를 잰다.
  - `Enemies/EnemySkinAnimator`(몹 공용 프리팹 `Enemy_Base`에 배치 — 종류별 프리팹이 물려받음): 게임 시간으로 4장 되풀이(시작점 흩음), 직접 타격마다 0.15초 피격 그림, 걷는 방향으로 좌우 반전.
  - `Editor/BuildEnemySkins`(메뉴 `ChronoSavior/몬스터 지역 그림 연결`): 가져오기 설정·움직임 에셋 제자리 갱신·배정표대로 연결·프리팹 부품. **배정표가 원본.**
    민들레·상자·새싹·슬라임은 그림·움직임 에셋만(배정 미정). 슬라임·오크통·쥐는 피격 파일이 따로 없어 5번째 장을 피격으로.
  - **오크통만 도트 4**(GPT 상의): 관례(그림 높이 = 판정 지름, 오우거 0.87)에 도트 2(0.5)면 0.19 떠 보여서 가장 가까운 정수 배율(1.0, 0.065 묻힘). `docs/pixel-standard.md`에 예외로.
    ~~남은 것: 발을 판정 바닥에 맞추기 + 엘리트 뜸~~ → (130)에서 발 기준점으로 해결.
  - 공용 타입 `Core/SpriteFlipbook`·`CharacterPose`·`CharacterAnimSet`(+`SpriteFlipbookTests`)도 이 커밋으로 main에 — 애니메이션 플립북 전환이 이어서 쓴다.
  - 테스트: `EnemySkinTests` 3개, `DotScaleTests.EnemiesWithRealArt`가 스킨 프레임(PPU 128·같은 크기·도트 배율)을 본다, `MageChargeVfxTests.Bolt_ShowsBranchArt` 기대값(0차도 그림·완충 큰 그림) 갱신.
    전체 548 중 543 통과 — 실패 5는 애니메이터 쪽(소유권 1·그림 3)과 마법사 도트 0.5(팀장 결정 대기), 이 작업과 무관. 캡처(`CaptureUiPreview.RunEnemySkins`)로 1·2지역 확인.

- **2026-11-17 (128)** — **[사용자 세션] 블랙홀(중력) 법사 차지 손 구체·일렁임을 보라로**(사용자 "블랙홀 법사가 손에서 불이 차징되는 게
  문제 — 빨간색을 다른 색으로" → 후보 3개(보라·속이 어두운 블랙홀·색상 회전) 미리보기 중 **A "중력탄 보라"** 선택).
  `Art/Characters/Mage/Character_Mage_Attack_OrbEffectGravity_01~11`·`…_KiEffectGravity_01~06` 17장 추가 — 원본 빨강 그림의 7색을
  중력탄(`mage/gravity_orb_small`, dark_matter 보라) 팔레트로 1:1 바꾼 사본(가져오기 설정은 원본 .meta 그대로, GUID만 새로).
  `MageChargeVfx`가 `mageBranch == Gravity`면 이 그림을, 폭발·0차는 빨강 원본을 쓴다(`FrameName`). 런타임 틴트는 빨강이 탁한 자주가 돼서
  그림을 따로 뒀다. 불러오는 방식(`Resources.Load` 경로)은 기존 코드 그대로 — 직렬화로 바꾸는 건 `docs/animation-flipbook-proposal.md` 트랙 B.
  테스트 `MageChargeVfxTests.OrbAndKi_GravityBranchUsesVioletFrames` 추가. 사용자가 에디터에서 직접 보고 확인.

- **2026-11-17 (127)** — **[사용자 세션] 캐릭터 애니메이션 방식 제안서 — Animator → 코드 플립북 통일(문서만, 코드 변경 없음).**
  > **병합 메모(2026-11-18, 번호 충돌 해결)**: 이 항목은 `main` 쪽 원래 번호가 **(122)**였으나, 같은 커밋(공통 조상)에서
  > 이미 (122)를 쓰고 있는 "2026-11-16 — 좌우반전 12프레임 폐기" 항목과 겹쳐서(아래 그대로 있음) **(127)로 재번호**했다 —
  > `labo3` 브랜치가 그사이 (122) 다음을 (123)~(126)까지 이미 순서대로 써 둔 상태라 그 다음 번호로 이어붙임.
  > 내용·날짜·작성자 표시는 원본 그대로이며 **번호만** 바꿨다.
  main `668231c`·`057c9c8`(팀원, 2026-11-16)을 Claude + GPT(Codex 학교 프로필, gpt-6-luna)로 리뷰. 2026-11-15에 사용자 세션이
  "코드 플립북 + 96×48 공통 캔버스"로 정해 놓고 문서에 안 남긴 게 원인 — 팀원 잘못 아님. 문제 11개(효과음 이벤트에 묶인 공격·피격 모션,
  생성 메뉴가 손으로 넣은 Charge 상태를 지움, 런타임 `AddComponent<Animator>`, 경로 문자열 그림 로드, 보스 그림 갱신이 물리 콜백 안,
  죽은 보스가 1초간 대상으로 남음 등)와 공유 계약·트랙 A/B 분업·결정 8개를 [`docs/animation-flipbook-proposal.md`](docs/animation-flipbook-proposal.md)에.
  **main 그대로 테스트(2026-11-17)**: 컴파일 OK, 539 중 516 통과·실패 5 — 새로 깨진 4개(`CreationOwnershipTests`에 PlayerRig·LobbyAvatar,
  `GameBootTests`×2·`LobbySceneTests`×1이 정지 그림 대신 Animator 프레임을 봄) + 예전부터의 `DotScaleTests`(마법사 0.5, 팀장 결정 대기).
  **"이펙트가 안 보인다"**: 코드 문제 아님 — `Assets/Resources/Vfx/`는 git 밖이라 각자 팩을 받아 메뉴 `ChronoSavior/VFX 팩 가져오기`를 돌려야 한다
  (팀원이 새로 쓴 `pj4_energy_blast_A_large_red`·`B_small_blue`·`B_large_blue` 폴더는 팩 안에 실제로 있음을 확인).

- **2026-11-18 (126)** — **[나] 로비에서 점프가 안 되던 걸 고침**(사용자 "로비에서 점프가 안되는데 점프할수있게 해줄래").
  - **진짜 원인(처음엔 몰랐던 것)**: `LobbyWorld`/`LobbyAvatar`엔 원래 "점프는 꾸밈일 뿐 로비엔 발판이 없다"는
    의도적 설계(코드 주석에 명시)가 있어서, 처음엔 "점프 자체를 새로 만들어야 하나"로 접근했다. 그런데 실제
    입력 경로를 보니 `GameInput.JumpDown`은 `CombatKey(0, true)`를 거치고, 그 함수는 **`GameState.IsRunning`
    (`Current == GameScene.Run`)이 아니면 무조건 꺼진다** — 2026-10-25에 "로비에서 Z(공격)가 새 나가는" 버그를
    막으려고 Jump·Attack·Ult 세 키를 한 문으로 묶어 "사냥 중에만" 읽게 한 게 원인이었다. 로비는 `GameScene.Lobby`라
    이 문에 걸려서 **C를 눌러도 `JumpDown`이 항상 false** — 점프가 "안 만들어진 게" 아니라 "입력부터 막혀 있던" 거였다.
  - **수정 1 — `Core/GameInput.cs`**: 공격·스킬은 계속 "사냥 중에만"으로 막아야 하므로(그 2026-10-25 버그가
    재현되면 안 됨) `JumpDown`은 그대로 두고, **점프만 따로** `LobbyJumpDown`(`GameState.Current ==
    GameScene.Lobby && !IsTransitioning && Input.GetKeyDown(KeyCode.C)`)을 새로 만들어 래칭 로직과 무관하게 읽게 했다.
  - **수정 2 — `UI/Lobby/LobbyWorld.cs`**: 로비는 물리(Rigidbody2D)도 발판도 없어서(의도적) 점프를 실제 물리로
    만들 수 없다 — 좌우 걷기가 이미 하던 방식(시간이 멈춘 채 `Time.unscaledDeltaTime`으로 `player.position`을
    직접 옮김)과 같은 자리에서, **직접 적분한 포물선**으로 꾸밈 점프를 추가했다(`UpdateJump`). 초기 속도는 전투
    `CharacterMover2D.jumpSpeed`와 같은 9.6(`JumpSpeed` 상수), 중력은 `Physics2D.gravity.y`(ProjectSettings
    값, 전투와 같은 자리에서 읽음 — 로비는 물리 시뮬레이션이 안 돌아서 직접 적분해야 함)를 그대로 썼다. 창이
    열려 있으면 좌우 걷기처럼 점프도 같이 멈춘다. `GroundStandY`(땅+반지름) 헬퍼로 `EnterLobby`의 기존 두 자리
    (카메라 기준점·캐릭터 시작 위치) 수식도 같이 정리(중복 제거).
  - **수정 3 — `UI/Lobby/LobbyAvatar.cs`**: `SetGrounded(bool)` 공개 메서드 추가 — `LobbyWorld`가 점프
    시작/종료 때 불러서 Animator의 `Grounded`를 끄고 켠다. 기존에 이미 있던 `JumpFall` 애니메이션 상태(전투와
    같은 `AnyState → JumpFall(Grounded==false)` 전이, `Editor/BuildCharacterAnimations.cs`)를 그대로 재사용할
    뿐, 애니메이션 쪽은 새로 만든 게 없다.
  - **발판이 없는 이유는 그대로 유지**: 점프해서 갈 수 있는 곳은 안 늘렸다(건물 진입 판정은 그대로 x좌표만
    본다) — "C를 누르면 반응은 한다"는 것만 고쳤을 뿐, 로비 지형 자체를 바꾸는 건 범위 밖이라고 판단.
  - **`Tests/PlayMode/OriginalFidelityTests.cs`에 `LobbyJumpDown`·`SetGrounded` 2개를
    `DefinedApis_AreActuallyCalledSomewhere` 목록에 추가** — 정의(`GameInput.cs`/`LobbyAvatar.cs`)와 호출부
    (`LobbyWorld.cs`)가 다른 파일이라, CLAUDE.md가 경고하는 "정의만 하고 호출부를 안 만드는" 부류에 해당해서
    등록해 둠.
  - **확인 필요**: 이 세션은 에디터에 접근할 수 없어 실제로 돌려본 적이 없다. 로비에서 C를 누르면 캐릭터가
    떴다가 바닥으로 돌아오는지, 그 사이 JumpFall 애니메이션이 자연스럽게 재생되는지(캐릭터별로 그림이 다
    있는 경우에만 — 정지그림 캐릭터는 `SetGrounded`가 무시되고 그대로다), 건물 진입 판정이 점프 중에도
    문제없이 동작하는지.

- **2026-11-17 (125)** — **[나] 발판 옆에 붙어 공중에 뜬 채 안 내려오는 버그 — `PlatformEffector2D.surfaceArc`를
  180→120으로(사용자가 직접 플레이해보고 발견, "플랫폼이 정확한 직사각형이 아니라서 점프해서 플랫폼 옆에
  붙으면 공중에 뜬채로 안 내려올 수 있다").**
  - **원인**: 발판은 실제로는 전부 정확한 직사각형(`BoxCollider2D`)이다 — 사용자의 추정("직사각형이 아니라서")은
    증상의 원인 추정이고 콜라이더 모양 자체는 문제가 아니었다. 진짜 원인은 `20_Combat.unity`의 발판 18개
    (`Platforms_Normal`의 `Platform_0~13`·`Platforms_Boss`의 `Platform_0~2`, 그리고 이름이 안 겹치는
    `Platform_14` 하나 — 총 18개, `FieldLayout`의 17개보다 하나 많다, 아래 "확인 필요" 참고) 전부에 붙은
    `PlatformEffector2D.m_SurfaceArc`가 **180(Unity 컴포넌트 기본값, 손대지 않은 채 남아 있었다)**이었던 것.
    SurfaceArc는 "이 각도 범위 안의 충돌 노멀만 원웨이 발판의 '바닥'으로 친다"는 설정인데, 180은 수직
    기준 ±90°, 즉 **완전히 수평인 충돌까지도 전부 '바닥에 착지'로 인정**한다는 뜻이다. 플레이어
    콜라이더(`CircleCollider2D`)가 발판 모서리에 옆으로 붙으면, 원이 모서리를 타고 도는 접촉 노멀 각도가
    0°(완전히 위)부터 거의 90°(완전히 옆)까지 연속적으로 나오는데, SurfaceArc 180은 그 전부를 "바닥"으로
    받아들여서 **옆에서 누르고 있어도 원웨이 이펙터가 떠받쳐 버린다** — 그게 "공중에 뜬 채 안 내려온다"는
    증상이다.
  - **수정**: 18개 전부의 `m_SurfaceArc: 180` → `120`(수직 기준 ±60°)으로 일괄 변경. 발판 위에 평평하게 서
    있을 때 접촉 노멀은 항상 거의 0°(수직)라 ±60° 안에 넉넉히 들어오므로 정상 착지엔 전혀 영향 없고,
    거의 수평(80~90°)인 모서리 옆구리 접촉만 "바닥 아님"으로 바뀌어 더는 안 떠받친다.
  - **어떻게 고쳤는지(주의)**: 이 세션은 Unity 에디터에 접근할 수 없어 `20_Combat.unity`를 **텍스트
    파일로 직접 읽고 `m_SurfaceArc: 180` 문자열만 일괄 치환**했다(다른 줄은 전혀 건드리지 않음, 치환 전후
    개수 18/0으로 확인). YAML 구조 자체를 건드리는 편집이 아니라 스칼라 값 하나만 바꾼 것이라 씬이 깨질
    위험은 낮다고 판단했지만, **에디터로 한 번 열어서 깨짐 없이 로드되는지, 그리고 Git diff가 이 18줄만인지
    확인이 필요하다**(`CLAUDE.md` "배치로 씬을 열어 저장할 때 주의" 항목과 같은 이유로 — 이번엔 배치
    실행도 아니고 아예 에디터를 거치지 않은 수정이라 더 조심해야 함).
  - **확인 필요**: (1) 실제로 발판 옆에 점프해서 붙어봤을 때 이제 바로 떨어지는지(위/아래 양쪽 모서리
    전부). (2) 발판이 18개인 이유 — `FieldLayout.NormalPlatforms`(14)+`BossPlatforms`(3)=17인데 씬엔
    `Platform_14`라는 이름의 객체가 하나 더 있다. 이번 수정과 무관하게 전부 SurfaceArc를 고쳤으니 동작엔
    문제없지만, 왜 하나가 더 있는지는 별도로 짚을 필요가 있다(테스트용 잔존 오브젝트일 가능성).

- **2026-11-17 (124)** — **[나] 카메라 상하 프레이밍을 발판 층에 따라 보간하도록 변경 — "1층에선 바닥이 화면을
  너무 차지하고 맨 위층에선 아래가 안 보인다"(사용자가 직접 플레이해보고 지적).**
  - **원인**: `StageArtConfig.GroundScreenFraction`(0.275, 고정값) 하나를 땅부터 맨 위 발판까지 어디서나
    똑같이 적용했다 — 1층(위로만 갈 수 있음)에서도, 맨 위 발판(아래로만 갈 수 있음)에서도 같은 비율로
    화면을 나눠서, "더 갈 수 있는 쪽"을 오히려 적게 보여주는 게 구조적 문제였다(값 튜닝으로는 못 고침).
  - **수정**: `StageArtConfig.cs`에 고정 상수 대신 `GroundScreenFractionAtFloor`(0.15, 땅)·
    `GroundScreenFractionAtTop`(0.65, 맨 위 발판) 둘 + `ScreenFractionAt(t)`/`CameraOffsetAt(t)`(t=0~1 보간)
    를 추가. `CameraFollow2D.cs`엔 `TopPlatformSurfaceY()`(발판 중 가장 높은 윗면, 없으면 땅)를 새로 공개하고
    `MinY`/`MaxY`/`DesiredY(feetY)`를 전부 이 t-보간 공식으로 바꿨다(`NextFollowY`의 공중 캐치업 로직은
    범위 밖이라 그대로 둠).
  - **참조 전부 갱신**: `StageVisuals.cs`(1곳, 배경 풀밭 높이 계산) · `Editor/CaptureStagePreview.cs`(1곳, 10/24
    일회성 비교 도구) · `Tests/PlayMode/World/StageVisualsTests.cs`(기존 3개 테스트 이름/기대값 변경 +
    맨 위 발판 케이스용 신규 테스트 1개 추가).
  - **커밋 직후 사용자가 실제 컴파일 에러로 알려줘서 잡은 누락**: `Assets/Scripts/UI/Lobby/LobbyWorld.cs:199`가
    같은 상수(`CameraYOffset`)를 쓰고 있었는데 이전 참조 검색(Tests/Editor/`CombatDirector`/
    `CombatMinimapView`만 확인)에서 안 걸렸다 — **UI/Lobby 폴더를 검색 범위에서 빼먹은 것**. 로비는 카메라가
    안 움직이니 항상 `t=0`(땅)이라 `StageArtConfig.CameraOffsetAt(0f)`로 교체.
  - **이 실수로 재검증**: `Assets/Scripts/`·`Assets/Editor/`·`Assets/Tests/PlayMode/` **전체(.cs 약 250개)**를
    디바이스에서 스테이징해 `CameraYOffset`/`GroundScreenFraction` 문자열을 전수 검색 — 남은 건 주석 2곳
    (`StageArtConfig.cs`의 "옛 상수" 설명, `LobbyWorld.cs`의 변경 이력 주석)뿐이고 실제 코드 참조는 없음을
    확인(`StageVisuals.cs`의 스테일 주석 1곳도 `GroundScreenFractionAtFloor`로 같이 고쳤다).
  - **확인 필요**(이 세션은 디바이스 브리지로 파일만 썼을 뿐 Unity 에디터·테스트 실행기에 접근할 수 없다):
    1. `Tests/PlayMode/World/StageVisualsTests.cs`를 포함한 전체 PlayMode가 실제로 통과하는지(컴파일만
       정적으로 확인했을 뿐 실행은 못 해봄).
    2. 1층·맨 위 발판 양쪽에서 실제로 플레이해보고 체감이 자연스러운지(0.15/0.65라는 값 자체는 추정치).

- **2026-11-17 (123)** — **[나] Charge 영구 보존 수정 재적용 + 1스테이지 전투 배경을 새 그림(5겹 합성)으로 교체**
  (사용자가 전날 discard로 같이 날아간 Charge 수정을 다시 해달라고 요청 + 새 전투 배경 그림 5장(`bg_.zip`)을
  올려줌 — "하는김에 폴더 이름 크로노세이비어로 바꿀수있나"는 오늘 작업 끝나고 마지막에 처리하기로 사용자와
  합의, 아직 안 함).
  - **세션 연결 폴더가 어제와 다름** — 어제는 `D:\chrono-savior`, 오늘은 `D:\그냥 과제 파일들\yokai_unity-main\
    yokai_unity`(다른 기기). 사용자 확인: "기기가 달라서 명칭이 다를뿐 어차피 똑같은 파일 넣어야하는 폴더임"
    — 실제로 `CLAUDE.md`/`PROGRESS.md`/코드 상태가 어제 끝낸 지점과 정확히 일치함을 직접 확인하고 진행.
  - **Charge 수정**: 로그 (122)에서 설명한 것과 완전히 같은 내용을 `BuildCharacterAnimations.cs`에 다시
    적용 — `Character_Mage_Charge.anim`을 `AssetDatabase.LoadAssetAtPath`로 불러와 `BuildBaseController`에
    넘기고, `Charging`(Bool) 파라미터 + `Charge` 상태 + `AnyState→Charge`(Hit·Attack과 같은 우선순위,
    Grounded 체크보다 먼저) + `Charge→Idle` 전이를 코드에 박아 넣음. 재적용 전에 이 기기의 `CharacterBase.
    controller`에 Charge 상태가 멀쩡히 있는 것도 확인(어제 discard로 되돌아간 그 버전과 동일).
  - **전투 배경 교체**: 사용자가 올린 `1.png~5.png`(640×360, 하늘→먼 산→먼 폐허→중간 폐허→가까운 폐허 순
    5겹)를 확인한 결과, 지금 `StageArtSet`/`StageVisuals`는 배경 그림 **1장만 쓰는 구조**(진짜 다중 레이어
    시차는 없음, 카메라 위치에 따라 큰 그림 안에서 보여줄 범위만 옮기는 방식)였다 — 사용자에게 "5장을 합쳐서
    기존 구조에 교체" vs "진짜 레이어별 시차로 구조 확장"을 물어서 **합치는 쪽으로 결정**(빠름·안전, 구조
    변경 없음).
    - PIL로 5→4→3→2→1 순서(뒤에서 앞으로, alpha_composite) 합성 — 전부 같은 640×360 캔버스라 리사이즈
      없이 그대로 겹침. 결과물은 완전 불투명(하늘이 맨 밑에 깔려 투명 구멍 없음), 육안으로도 이상 없음.
    - `Assets/Resources/Art/Figma/Stage1/bg_forest.png`를 이 합성 그림으로 **덮어쓰기**(같은 파일명·같은
      640×360 RGBA·같은 GUID 유지 — `StageArt_Forest.asset`의 `background` 참조·.meta 둘 다 안 건드려도 됨).
    - `StageArt_Forest.asset`의 `backgroundTopPx`(19→**0**, 옛 숲 그림의 바위 테두리가 없어져서)·
      `backgroundGrassYPx`(181.8→**340**, 새 그림엔 또렷한 풀밭 줄이 없어서 가장 가까운 폐허 실루엣이
      바닥에 닿는 높이로 근사 — 1.png 실루엣 상단 y가 x축마다 233~333px, 평균 304px라는 픽셀 분석 기반
      추정치)로 변경. `backgroundViewLeftPx`/`backgroundViewRightPx`(240/400)는 그대로 둠(새 그림이 가로로
      비슷한 패턴이 반복돼 특별히 바꿀 이유를 못 찾음).
    - 배경 그림 이름(`bg_forest`)과 내용(폐허)이 안 맞게 됐는데, 이번 요청 범위 밖이라 이름은 안 건드림 —
      사용자가 원하면 나중에 따로.
  - **확인 필요**(둘 다 에디터 접근 없이 코드/수치 추정만으로 처리함 — 위 "다음 할 일" 참고): Charge 상태가
    메뉴 재실행 후에도 실제로 살아있는지, 그리고 `backgroundGrassYPx`/`backgroundTopPx` 추정치가 실제 플레이
    화면에서 자연스러운지.

- **2026-11-16 (122)** — **[나] 바로 아래 (121)의 "좌우반전 12프레임" 작업 전체 폐기 — 되돌림(discard) + 07~12 프레임
  파일 삭제로 재커밋**(사용자가 실제로 플레이해보고 "좌우반전이 말 그대로 양쪽을 다 보여준다"고 지적 — 의도와
  다르다는 걸 사용자 본인이 다시 설명해줘서 확인).
  - **(121)이 왜 틀렸는지**: 사용자의 원래 의도는 "같은 방향을 계속 보면서 반대팔로 한 번 더 휘두르는 것"이었는데,
    그림 전체를 좌우반전하면 **팔만 바뀌는 게 아니라 몸 전체가 반대 방향을 보게 된다** — 평면 이미지를 기계적으로
    반전해서는 "몸은 그대로, 팔만 반대"를 만들 수 없다(팔이 겹치는 부분까지 다시 그려야 해서 사실상 새 그림이
    필요함). 게다가 `PlayerRig.UpdateFacing()`이 지금 어느 프레임이 떠 있든 매 프레임 `sr.flipX = mover.Facing > 0`를
    강제로 적용하는데, 07~12번은 이미 픽셀 자체가 반전된 그림이라 콤보 후반부에서 **반전이 두 번 겹쳐** 캐릭터가
    순간적으로 다시 반대 방향을 보는 것처럼 보이는 실제 버그였다(1~6번 정상 → 7~12번에서 홱 돌아가는 증상).
  - 이 와중에 사용자가 **별도로 보고한 "점프 모션이 이상해졌다"**도 원인을 못 찾고 있었는데(에디터 접근 없이
    `CharacterBase.controller`/`Character_JumpFall.anim`/오버라이드 컨트롤러를 직접 열어 대조해봐도 JumpFall
    쪽 배선 자체는 멀쩡했음), 타이밍상 **점프 중 공격(=위 이중반전 버그)을 "점프가 이상하다"로 체감했을
    가능성이 높다** — 원인 파일 자체가 사라졌으니 더 이상 재현해서 확정할 순 없지만, 다음에 다시 점프해보고도
    같은 증상이면 그건 진짜 별개 원인이니 다시 보고해달라고 안내함.
  - **처리**: GitHub Desktop "Discard changes"로 `BuildCharacterAnimations.cs`·`CharacterBase.controller`·
    `Character_Blade_Attack.anim`을 (121) 이전 커밋 상태로 되돌림(사용자가 "12프레임 작업하기 딱 전에
    커밋했다"고 확인) → 살수 공격 다시 6프레임, Charge 상태도 원래 손으로 고쳐뒀던 버전 그대로 복귀 확인.
  - **discard가 못 지운 것**: `Character_Blade_Attack_07~12.png`(+.meta) 12개는 새 파일이라 discard 시점에
    GitHub Desktop이 아직 "변경사항"으로 못 잡아서 디스크에 남아있었음 — 이 세션엔 기기 파일을 **삭제**하는
    도구가 없어서(쓰기/읽기만 가능) 사용자가 직접 Unity 프로젝트 창에서 지우고 재커밋함(확인 완료, 폴더에
    01~06만 남음).
  - **아직 안 끝난 것**: (122) 이전 로그에 있던 "`BuildCharacterAnimations.cs` 메뉴 재실행이 손으로 추가한
    Animator 상태를 날려버리는" 근본 버그에 대한 영구 수정(Charge 파라미터/상태를 스크립트에 박아 넣는 안)도
    discard로 같이 날아갔다 — **재발 방지 코드가 지금 없는 상태**다. 당장 메뉴를 다시 돌릴 계획이 없으면
    급하진 않지만, 다음에 그 메뉴를 또 돌릴 일이 생기면 똑같이 Charge가 지워질 수 있다는 걸 알고 있을 것
    (다시 고쳐서 커밋할지는 사용자 확인 필요).
  - **확인 필요**: 살수 공격(6프레임으로 복귀)과 차지 모션이 실제로 정상으로 보이는지, 그리고 점프를 다시
    테스트했을 때도 "이상하다"는 증상이 재현되는지(재현되면 위 이중반전 버그와 무관한 별개 원인).

- **2026-11-16 (121)** — **[나] 살수 공격 애니메이션 6장 → 좌우반전 6장(07~12) 추가해 12장으로 — 쌍칼이라 "다른 손으로
  한 번 더 베기" 콤보처럼 자연스럽게 이어짐**(사용자 "모션을 좌우반전해서 한번더 출력하면 1~12같은느낌으로
  쓸수있지않을까" → "1로가자"로 확정, 반전 결과물로 **새 PNG 6장을 실제로 생성**하는 방식 선택).
  - 먼저 그림을 확대해서 직접 확인 — 1~6번은 앞손(왼쪽) 칼이 크게 휘두르는 동작, 5~6번에서 등 뒤에 숨어있던
    **뒷손(오른쪽) 칼**이 드러나며 회수되는 구조였다. 처음엔 "한손 무기"로 잘못 보고 반전하면 무기가 손을
    순간이동한 것처럼 보일 거라고 답했는데, 사용자가 "쌍칼인데"로 바로잡아줘서 다시 확대해서 재확인 —
    쌍칼이 맞았고, 그러면 반전은 "같은 손이 반대쪽에서 다시"가 아니라 **"이번엔 다른 손으로 한 번 더"**로
    읽혀서 오히려 자연스럽다.
  - `Assets/Resources/Art/Characters/Blade/Character_Blade_Attack_01~06.png`를 PIL로 좌우반전해서
    `_07~12.png`로 저장(01→07, 02→08 … 06→12, 같은 순서 그대로 한 번 더) + 짝 맞춰 `.meta` 6개 수작업
    생성(원본 메타에서 `spritePivot`·가로세로(70×48)를 그대로 읽어와 썼다 — alignment 9·pivot
    (0.5, 0.546875)·PPU 128, `docs/pixel-standard.md` 캐릭터 규칙 그대로). 반전한 그림을 확대해서
    직접 다시 확인 — 칼 궤적이 거울상으로 자연스럽게 뒤집혀 있고 어색한 부분 없음.
  - **코드 수정 없음** — `Assets/Editor/BuildCharacterAnimations.cs`의 `LoadFrames()`가 폴더 안에서
    `Character_Blade_Attack_` 접두사가 붙은 스프라이트를 이름순(Ordinal)으로 전부 긁어모으는 구조라
    `_07~12`도 자동으로 잡힌다(`"06" < "07" < … < "12"` 문자열 비교로 순서도 정확히 맞음) — **다음에 메뉴
    `ChronoSavior/캐릭터 애니메이션 만들기`를 실행하면 `Character_Blade_Attack` 클립이 자동으로 12프레임이
    된다**(아직 그 메뉴 자체를 실행한 적이 없어서(로그 (106) 참고) 지금은 에셋만 준비된 상태).
  - **확인 필요**: 에디터로 아직 못 봄 — (106)의 "아직 실행도 안 했다" 애니메이션 생성 메뉴를 실제로
    돌려서 12프레임 클립이 의도대로(한 바퀴 재생에 시간이 2배로 늘어나는 게 맞는지, AttackFps 그대로 둬도
    되는지) 만들어지는지 확인 필요.

- **2026-11-16 (120)** — **[나] 보스 '이동' 그림, 걷기가 아니라 넉백 슬라이딩에 연결**(사용자가 (119)의 "이동은 안
  입혔다"는 보고에 "보스도 이동하잖아 그 이동에 넣으면 되는거아닌가"라고 반박 — 다시 코드를 확인해서 맞는 말이었다).
  - **재확인해서 알게 된 것**: "걷기(자기 의지로 방향키 누른 듯한 이동)"는 정말 없지만, **맞아서 밀리는 넉백
    슬라이딩은 있었다** — `EnemyMove.FixedUpdate`(`vx = frozen ? 0f : ownSpeed + knockbackX`)가 이 보스의
    own speed(땅에 있을 땐 늘 0)와 무관하게 `knockbackX`를 그냥 더하기 때문에, 지상에서 맞으면 실제로 옆으로
    미끄러진다. 이 보스는 `IsDamageProtected`가 공중에서만 켜져서(`IsAirborne`) 지상 상태 전부(대기·점프
    준비/후딜·투척 준비/조준/후딜)에서 맞을 수 있고, `Enemy_Base.prefab` 기준 `knockbackSpeed=2.4`·
    `knockbackMultiplier=1`·`knockbackDecay=9`로 보스도 기본값 그대로라 맞을 때마다 ~0.25~0.4초 정도
    실제로 슬라이딩한다. **처음에 "걷지 않는다"는 사실만 보고 이동 그림 전체가 쓸모없다고 결론 낸 게
    성급했다** — 걷기와 넉백 슬라이딩은 별개였다.
  - 받아 온 이동 그림 4장을 실제로 열어 확인 — 발 달린 걸음걸이가 아니라 몸 전체가 살짝 출렁이는 애니메이션
    (대기 그림과 포즈가 거의 같고 출렁임 폭만 큼) — 다리 없는 덩어리라 "걷는 모습"보다 "밀리는 동안의 흔들림"에
    오히려 더 잘 맞는 그림이었다.
  - `Assets/Resources/Art/Enemies/BlobLord/Enemy_BlobLord_Move_01~04` 신설(80×64, PPU 128, 같은 방식).
  - `Enemies/EnemyMove.cs`: `public float KnockbackMagnitude => Mathf.Abs(knockbackX);` 추가(기존
    `Direction` 공개 프로퍼티와 같은 자리·같은 이유 — 비공개 필드를 다른 스크립트가 읽어야 함).
  - `Enemies/BlobLordBoss.cs`: `UpdateBodySprite`에 **피격(최우선) 다음, 상태별 그림(튀어오르기·투척)보다 위**
    우선순위로 넉백 슬라이딩 분기 추가 — `mover.KnockbackMagnitude`가 문턱(`KnockbackSlideThreshold=0.05`)을
    넘는 동안 이동 4장을 10fps(`MoveFrameFps`)로 순환시키고(`moveCycleT`, 멎으면 0으로 리셋 — 다음 밀림은 처음
    프레임부터), 안 밀리면 기존 상태 분기로 그대로 넘어간다. 어느 상태에서 맞든(투척 준비 중이든 대기 중이든)
    적용된다 — 몸이 밀리는 동안은 그게 가장 눈에 띄는 동작이라 상태별 그림보다 우선했다.
  - `docs/asset-swap-points.md` 보스 줄 갱신(이동 그림도 이제 쓴다 — 걷기가 아니라 넉백 슬라이딩).
  - **확인 필요**: 역시 에디터로 못 봄 — 넉백 슬라이딩 지속 시간(~0.25~0.4초)에 10fps 4프레임이 자연스럽게
    맞물리는지, 멎을 때 기본 그림으로 바로 끊기듯 돌아가는 게 어색하지 않은지는 실제로 맞아 봐야 안다.

- **2026-11-16 (119)** — **[나] 보스 애니메이션 나머지 3종 연결(조약돌 투척·피격·사망) + 사망 그림을 위해 `EnemyHealth`에
  새 훅 추가 — 이동(4장)은 보류하고 사용자에게 물음**(사용자 "나머지도 연결해줘", (118)에서 대기·튀어오르기만
  입히고 남겨 둔 것).
  - `Assets/Resources/Art/Enemies/BlobLord/Enemy_BlobLord_Throw_01~04`·`_Hit_01`·`_Death_01~08` 신설(80×64,
    PPU 128, 피벗 0.5/0.5 — (118)과 같은 방식·같은 캔버스, `.meta` 13개 수작업 생성).
  - **조약돌 투척**: `BlobLordBoss.UpdateBodySprite`에 `State.ThrowPrep`(들어 올림, 1~2번째)·
    `State.ThrowWarn`(조준 고정, 3~4번째) 분기 추가 — 점프의 "123 올라갈 때/456 내려올 때" 분배와 같은 방식.
  - **피격**: `CombatEvents.EnemyDamaged`(적 전체가 같이 쓰는 전역 이벤트, `Core/CombatEvents.cs`)를
    `OnEnable`/`OnDisable`로 구독해 **`gameObject` 일치**로 걸러 받는다(`HandleDamaged`) — 맞으면 0.15초
    (`HitFlashDuration`) 동안 피격 그림 1장을 다른 모든 그림보다 우선해서 보여주고(`UpdateBodySprite` 맨 위에서
    검사), 흰 피격 깜빡임(`EnemyHealth.ShowFlash`, 알파 덧칠)과는 별개로 같이 겹쳐 보인다. 화상 등 지속 피해는
    `EnemyDamaged`를 안 올려서 자연히 제외.
  - **사망**: `EnemyHealth.Die()`가 지금까지 **모든 적**(고블린 포함)을 조건 없이 즉시 `Destroy`했는데, 그러면
    사망 그림 8장을 한 프레임도 못 보여준다. **`Core/IDeathAnimated.cs` 신설**(멤버 하나짜리 마커 인터페이스,
    `PlayDeathAndDestroy()`) — `Die()`가 `GetComponent<IDeathAnimated>()`를 찾으면 그쪽에 Destroy를 맡기고,
    없으면(고블린 등 보통 몹) 지금처럼 즉시 Destroy한다(동작 변화 없음). `BlobLordBoss`가 이걸 구현해서 죽는
    순간 들고 있던 돌·경고 표시를 바로 치우고 사망 그림 8장을 8fps(`DeathFrameFps`)로 재생한 뒤 스스로 Destroy.
    재생 중엔 `GetHorizontalSpeed`/`GetVerticalPosition`이 맨 위에서 `health.IsDead`를 보고 즉시 멈춰서(0 반환/
    현재 Y 유지) 상태머신이 계속 돌며 다음 패턴을 고르거나 `UpdateBodySprite`가 사망 그림을 매 프레임 덮어쓰는
    일이 없게 했다 — **`EnemyMove.FixedUpdate`는 `IsDead`를 안 보고 매 프레임 `GetHorizontalSpeed`를 계속
    부르므로** 이 가드가 없으면 죽은 채로 계속 움직이거나 다음 공격을 준비했을 것(코드로 확인, `EnemyMove.cs`
    224줄 근방). 뜬 자세로는 못 죽으므로(공중=무적, `IsDamageProtected`) 항상 지상에 서 있던 자리에서 멈춘다.
  - **이동(4장)은 이번에도 안 입혔다 — 사용자 확인 필요**. 이 보스는 애초에 걷지 않는다(명세 밖,
    "Codex 상의로 정한 것" 클래스 doc 콜아웃 — `State.Idle`이 수평 이동을 전혀 만들지 않고, 유일하게 X가
    바뀌는 건 공중 추적 점프뿐인데 그건 이미 튀어오르기 그림을 쓴다). 지상에서 걷는 상태 자체가 없어 자연스러운
    자리를 못 찾았다 — 억지로 아무 상태에나 끼워 넣기보다 사용자에게 물어서 정하는 쪽을 택함. 받아 온 그림
    6종 중 유일하게 미사용.
  - `docs/asset-swap-points.md` 보스 줄 갱신(투척·피격·사망도 입혔다고 반영, 이동만 미사용으로 남김).
  - **확인 필요**:
    1. **여전히 Unity 에디터로 못 봄** — 컴파일·Play 모드로 투척/피격/사망 전환이 실제로 매끄러운지,
       `EnemyHealth.Die()` 변경이 다른 적(고블린 등)의 사망 타이밍에 의도치 않은 영향을 주지 않는지(이론상
       `IDeathAnimated` 미구현이면 그대로 즉시 Destroy라 영향 없어야 하지만 확인 필요).
    2. **`이동` 애니메이션을 어디에 쓸지** — 위 설명대로 현재 상태머신에 걷는 상태가 없어서 그대로 두었다.
       사용자가 원하면 (a) 지금은 안 쓰고 남겨 둔다 (b) 다른 자리(예: 추적 점프 준비 중 몸을 좌우로 살짝
       흔드는 용도 등)로 재해석한다 (c) 그 밖의 용도 — 중 선택 필요.
    3. (118)의 "새 `.meta` 수작업 생성" 확인 필요가 이번 13개에도 똑같이 적용된다(GUID 충돌 가능성은
       낮음, 전부 새 랜덤값).

- **2026-11-16 (118)** — **[나] 1지역 보스 '덩어리 지배자' 실제 아트 적용 + 추적 점프 강하 패턴에 튀어오르기 그림**
  (사용자가 보스 애니메이션 zip을 올리고 "보스파일 받아왔는데 적용가능하니" → 이어서 "보스패턴중에 점프후
  낙하하는 패턴에서 튀어오르기 123을 올라갈때 내려올때 456으로 적용좀").
  - zip 안 폴더 6개(대기 4장·이동 4장·조약돌 투척 4장·튀어오르기 6장·피격 1장·사망 8장, 전부 80×64 캔버스)를
    확인 — 전부 `BlobLordBoss`(1지역 보스, 추적 점프 강하·대형 조약돌 투척 두 패턴)용. **이번엔 대기 1장(틀 그림
    교체용) + 튀어오르기 6장만 적용**, 나머지 넷은 zip에 받아 뒀지만 아직 안 입힘(아래 "확인 필요").
  - `Assets/Resources/Art/Enemies/BlobLord/Enemy_BlobLord_Idle_01~04`·`_Bounce_01~06` 신설(80×64, PPU 128,
    피벗 중앙 0.5/0.5 — 캐릭터 아트와 같은 방식, Resources.Load로 읽는 1인칭 자산이라 git에 들어간다. 외주
    VFX 팩과 다른 카테고리, (116) 때와 같은 구분). `Assets/Resources/Art/Enemies/`(신규) 폴더도 생겼다.
  - `Assets/Prefabs/Enemies/Enemy_BlobLord.prefab`: 몸 `SpriteRenderer`의 `m_Sprite` 오버라이드를 예전 기본
    도형(`Assets/Sprites/Pixel/BlobLord.png`)에서 `Enemy_BlobLord_Idle_01`로 교체.
  - `Enemies/BlobLordBoss.cs`: `Awake`에서 프리팹이 들고 있는 그 틀 그림을 `defaultSprite`로 캐시 + 새
    `UpdateBodySprite()`(매 물리 프레임, `GetHorizontalSpeed` 끝에서 호출) — **올라갈 때**(`State.JumpRise`)
    진행률로 튀어오르기 1~3번째, **정점에서 추적**(`State.JumpTrack`)은 3번째를 그대로 유지, **낙하**
    (`State.JumpFall`)는 진행률로 4~6번째, 그 밖(대기·준비·후딜·투척 전체)은 `defaultSprite`. 사용자가 말한
    "123/456"을 그대로: 123=올라갈 때, 456=내려올 때.
  - **크기 계산을 코드로 확인하고 맞췄다(눈으로 아직 못 봄)**: `EnemySetup.FitToWorldSize`가 스폰 **그 순간의
    스프라이트 크기**를 기준으로 `transform.localScale`을 **가로·세로 따로** 계산해 `BlobLordBoss.VisualSize`
    (2.0×1.625)에 맞춘다 — 한 번만 계산하고 그 뒤로는 안 바뀐다. 그래서 틀 그림(대기 01)과 튀어오르기가
    **같은 80×64 캔버스·같은 PPU(128)**가 아니면 튀어오르기로 바뀌는 순간 보스 크기가 눈에 보이게 틀어진다
    — 전부 같은 캔버스로 맞춰서 이 문제는 없을 것으로 계산했다(코드만 확인, 에디터로 직접 못 봄).
    `BlobLordBossTests.cs:111`("그림 크기")은 폭을 `VisualSize.x`와 비교하는데, 이 테스트는 **어느 그림을
    기준으로 스케일을 잡았든 결과가 항상 `VisualSize`와 같게 나오는 구조**(`FitToWorldSize`가 역산해서
    맞추므로)라 그대로 통과할 것으로 본다 — 역시 배치 실행으로 확인 못 함.
  - `docs/asset-swap-points.md` 보스 줄 갱신(실제 아트 적용 + "새 상태 그림을 추가할 땐 같은 캔버스로"
    경고 추가).
  - **확인 필요**:
    1. **Unity 에디터로 직접 못 봄** — 컴파일·Play 모드로 실제 크기·점프 모션이 맞는지 확인 필요.
    2. **나머지 네 상태(이동·조약돌 투척·피격·사망)는 그림만 받아 뒀고 코드에 아직 안 연결했다** — 다음에
       할지 사용자 의사 확인.
    3. 새 `.meta` 파일(GUID·internalID 등)을 전부 수작업으로 생성했다 — Unity가 임포트할 때 포맷을
       못 알아보거나 GUID 충돌이 나면(가능성 낮음, 전부 새 랜덤값) 알려 줄 것.

- **2026-11-16 (117)** — **[나] 0차(갈래 없음) 기본탄에도 그림 추가**(사용자 "지금 이펙트가 없는
  메이지 기본공격도 슈퍼픽셀 프로젝타일 팩 4에 에너지 블래스트 B 블루도 스몰 라지 적용가능?" —
  (116)에서 완충 여부로 small/large를 바꾼 걸 기본공격에도 똑같이 적용해 달라는 요청).
  - `MageAttack.FireAimed()`를 다시 보니 **0차도 `charged`(차지 50%↑) 값을 이미 계산해서
    `MageProjectile.Spawn`에 넘기고 있었다** — 그동안 `BoltKey`가 `gravityOrb`/`explosive`가 둘 다
    아니면 그냥 null을 줘서 프리팹의 원을 색칠하는 걸로 끝났을 뿐, 새 문턱을 만들 필요 없이 기존
    값을 그대로 쓸 수 있었다.
  - `Combat/VfxKeys`에 `MageBasicProjectile`/`MageBasicProjectileLarge`("mage/basic_projectile[_large]")
    신설, `Assets/Editor/VfxPackImporter.cs` Manifest에 `pj4_energy_blast_B_small/large_blue`로 추가
    (사용자가 "에너지 블래스트 B 블루"라고 직접 지정 — `_A_` 때보다 폴더명 확신도는 높지만 `_large_`
    쪽은 여전히 추정, 위 "확인 필요"에 추가).
  - `Characters/MageProjectile.BoltKey`가 `gravityOrb`도 `explosive`도 아닌 경우(=0차) `null` 대신
    `charged ? MageBasicProjectileLarge : MageBasicProjectile`을 돌려주게 끝 분기 하나만 바꿨다.
  - `ShowArt`를 부르는 회전 조건도 `explosive` 플래그 대신 `!gravityOrb`로 넓혔다 — 기본탄도
    energy_blast 계열(혜성 모양, 오른쪽을 향함)이라 화염탄과 똑같이 날아가는 방향으로 돌려야
    해서(보라 구체=중력 갈래만 원형이라 안 돈다).
  - `docs/asset-swap-points.md` 마법사 탄 그림 줄에 0차 기본탄 키 추가 반영.
  - **확인 못 함**: 역시 에디터로 가져오기 돌려서 두 폴더가 실제로 풀리는지 — 디바이스 브리지로는
    파일만 넣었다.

- **2026-11-16 (116)** — **[나] 마법사 탄 그림, 완충이면 큰 그림으로**(사용자 "발사체가 차지했을때랑
  안했을때랑 크기가 같으면 사용자가 알기 어렵지않을까 ... 차지했을때 발사체는 large에서 차지가
  덜되거나 안되었을때는 small에서 가져오는게 맞는것같은데" — 직전에 "판정 상자만 커지고 그림은
  차지와 무관하게 고정"이라고 답했던 것에 대한 개선 요청).
  - `Combat/VfxKeys`에 `MageFireProjectileLarge`("mage/fire_projectile_large") 신설. 중력 갈래는
    `MageGravityOrbSmall`/`Large` 둘 다 2026-11-07부터 있었는데 `Large`는 지금까지 `GravityVortexVfx`
    (중력장 구체, **중첩 수** 기준 전환)에서만 쓰고 탄 자체는 늘 `Small`만 썼다 — 이제 탄에도 같이
    쓴다(쓰는 기준이 서로 다르다는 걸 `docs/asset-swap-points.md`에 명시).
  - `Characters/MageProjectile.cs`: 새 `static string BoltKey(gravityOrb, explosive, charged)`가
    **완충**(`charged` — `chargeK >= 0.5`, 번 스택·착탄마다 폭발 여부에 이미 쓰던 기존 문턱 그대로
    재사용, 새 문턱 안 만듦) 여부로 small/large를 고른다. `ShowArt`의 혜성 그림 회전 조건을
    `key == MageFireProjectile` 문자열 비교에서 `explosive` 플래그 인자로 바꿔 large 키에서도
    똑같이 회전되게 함께 고쳤다.
  - `Assets/Editor/VfxPackImporter.cs` Manifest에 `MageFireProjectileLarge ← PNG/pj4_energy_blast_A_large_red`
    추가 — **폴더명은 dark_matter small/large 쌍과 같은 규칙으로 추정**(zip 안을 직접 못 봄). 확인
    필요 항목으로 위에 남김.
  - `docs/asset-swap-points.md`: 마법사 탄 그림 줄을 완충 기준으로 다시 썼고, 2026-11-07 스프린트 때
    적어 둔 "판정 폭에 가장 가까운 정수 배율(`VfxPlayer.WholeScale`)" 문장이 그 뒤 모든 그림이
    `DotScale` 고정으로 바뀌면서 틀린 채로 남아 있던 걸 사용자 질문에 답하다가 발견해 같이 고쳤다.
  - **확인 못 함**: Unity 에디터에서 `ChronoSavior/VFX 팩 가져오기`를 다시 돌려 `mage/fire_projectile_large`
    폴더가 실제로 풀리는지 — 디바이스 브리지로는 파일만 넣었고 에디터를 직접 못 열어 컴파일도
    아직 못 봤다.

- **2026-11-16 (115)** — **[나] (114) 오라 삭제로 터진 컴파일 에러 수정**(사용자 "컴파일 에러 떳는데 오라
  관련" — 스크린샷). (114)에서 `MageChargeVfx`의 `AuraKey`/`AuraFps`/`AuraSortingOrder`/`AuraTint`를
  지웠는데, **그걸 쓰는 다른 파일을 못 찾고 놓쳤다** — `Assets/Editor/CaptureUiPreview.cs`의
  `RunMageVfx()`(마법사 이펙트를 전투 화면 배율로 캡처하는 에디터 도구, `-executeMethod`로 배치 실행)가
  갈래별 오라를 찍던 블록(CS0117 5건, 167~171줄)에서 그 네 멤버를 그대로 참조하고 있었음. 로컬 grep이
  스테이징된 파일만 보는 한계라 전체 레포를 못 훑은 게 원인 — 다음엔 공개 API를 지울 때 에디터 스크립트까지
  훑을 것.
  수정: 그 블록을 **실제 씬의 Player에 이미 붙어 있는 `MageChargeVfx`/`MageAttack`을 그대로 써서** 차지율
  0.3·0.85·1.0 세 단계를 리플렉션으로 강제로 넣고 `Refresh()`를 불러 찍게 바꿨다(`mage_charge_orb_early`·
  `_orb_ki`·`_orb_full`) — 오브·일렁임이 실제로 뭘 그리는지 그대로 캡처된다. 찍고 나면 `charging=false`로
  되돌려 다음 캡처 블록에 안 남게.

- **2026-11-16 (114)** — **[나] KiEffect 용도 정정(발사 순간→차지 일렁임) + 차지 오라 삭제**
  (사용자 "KiEffect_01~06는 발사순간이 아니라 차지 9장쯤부터 오브 근처에 일렁이듯 반복되는 이펙트고
  원래 차지할때 캐릭터뒤에 오라같은거는 없애줄래 필요없다" — (112)에서 내가 "발사 순간용인가 보다"라고
  잘못 짐작했던 걸 사용자가 직접 정정).
  1. **KiEffect = 오브 일렁임**: `MageChargeVfx.UpdateKi()` 신설 — 오브가 9번째 프레임(0-based 인덱스 8,
     `KiEffectStartOrbFrame`)에 들어선 **이후부터** 오브와 같은 자리에 겹쳐서, 차지율이 아니라 **시간 기반**으로
     6장을 10fps 루프(`KiEffectFps`)로 돈다 — "일렁인다"는 표현상 정지된 프레임이 아니라 계속 움직여야
     자연스럽다고 판단. `Refresh()`가 `UpdateOrb()`의 반환값(지금 그린 오브 프레임 인덱스)을 그대로 넘겨 받아
     문턱을 판단한다.
  2. **차지 오라 삭제**: 2026-11-07 VFX 스프린트에서 넣었던 외주 팩 기반 오라(`scifi_charge_up_001`,
     `VfxKeys.MageChargeSmall`/`…Violet`, 몸 뒤)를 통째로 뺐다 — `UpdateAura()`·`aura` 필드·`AuraFps`·
     `AuraSortingOrder`·`AuraKey`·`AuraTint`·`FireTint`·`AuraVisible` 전부 삭제. 테스트도 같이 지움
     (`ChargeAura_ShowsOnlyWhileCharging_AtFixedWorldScale`·`ChargeAura_ColorPerBranch` → 대신
     `Orb_ShowsOnlyWhileCharging_MapsChargeRatioToFrame`·`Ki_ShowsOnlyOnceOrbReachesFrame9` 신설).
     `docs/asset-swap-points.md`도 갱신 — "마법사 차지 오라" 행 삭제, 대신 손 오브·일렁임을
     "바로 바꿀 수 있는 곳"(캐릭터 아트, 외주 팩 아님)에 새 행으로. `CreationOwnershipTests.cs`의
     `MageChargeVfx.cs` 설명 문구도 현행화.
  **아직 Play 확인 전** — 차지 9장 즈음부터 오브 주변이 일렁이는지, 캐릭터 뒤 오라가 완전히 사라졌는지.

- **2026-11-16 (113)** — **[나] 공격 사운드 추가로 -4dB 더 낮춤**(사용자 "공격 사운드들이 대체로
  너무 큰것같아" — (112)의 평균화 이후에도 여전히 크게 느껴진다는 지적). (112)는 28개를 **한 목표치**로
  평균화한 것뿐이라 공격음도 다른 효과음과 같은 레벨(~-21dB)이었는데, 공격음은 전투 중 **반복 재생
  빈도가 압도적으로 높아서** 같은 데시벨이라도 체감 피로도가 다른 효과음보다 훨씬 크다 — 이번엔
  평균치가 아니라 **"자주 울리는 소리는 따로 더 낮춘다"**는 별도 기준 적용.
  대상은 이름에 `_attack`이 붙은 것 중 **플레이어가 직접 쏘는 쪽만** 7개 — `assassin_attack1~3`,
  `mage_basic_attack`, `mechanic_basic_attack`, `fire_attack`(마법사 폭발 갈래), `gravity_attack`
  (마법사 중력 갈래). `player_attacked`(플레이어가 맞는 소리, 공격이 아니라 피격 피드백이라 범주가
  다름)는 그대로 뒀다 — 이것도 낮춰야 하면 말씀해주세요.
  (112)에서 만든 파일 위에 추가로 `volume=-4dB`만 걸어 재인코딩(192kbps 유지) — 결과 평균
  -25.5~-27.4dB로, 나머지 효과음(-21~-26dB대)보다 뚜렷하게 조용해짐. 스킬(`fire_skill`·`gravity_skill`·
  `assassin_spin`, 쿨다운이 길어 자주 안 울림)은 이번엔 안 건드림 — 이것도 같이 낮출지는 확인 필요.
  **아직 Play 확인 전.**

- **2026-11-16 (112)** — **[나] 차지 손 오브 추가 + 차지·점프 동시 발생 버그 수정 + SFX 음량 평균화**
  (사용자 세 가지 동시 지적 — "차지 애니메이션 보면 이펙트도 있잖아 이것도 추가해주고" / "차지중에 점프하면
  점프랑 차지랑 모션 둘다 출력되려고해서 되게 이상하게보이는데" / "사운드들 있잖아 ... 평균으로 맞춰주는것도
  되려나"). 세 건 다 (111)과 무관한 별개 버그·요청.
  1. **손 오브**: 차지 오라(`MageChargeVfx` 1번)와 헷갈려서 먼저 "그거 말고 다른 거냐"고 되물었더니
     "차지 애니메이션 폴더 보면 이펙트가 또 따로있음"이라고 확인받음 — `Character_Mage_Attack_OrbEffect_01~11.png`
     (몸 그림과 **똑같은 캔버스** 70×48·PPU128·피벗 0.5/0.546875, `.meta` 대조로 확인)가 안 쓰이고 있었음.
     차지율을 11장에 그대로 매핑(루프 아님, 0%=1번·100%=11번)해서 몸 바로 앞(sortingOrder+1)에 겹쳐 그리게
     `MageChargeVfx.UpdateOrb()` 신설. 같은 폴더의 `Character_Mage_Attack_KiEffect_01~06.png`(발사 순간 불꽃
     6장)도 안 쓰이고 있는데, 이건 차지가 아니라 **Attack 클립**(발사 순간) 쪽이라 범위가 달라서 안 건드림 —
     아래 "확인 필요"에 남김.
  2. **차지+점프 동시 깜빡임 버그**: `CharacterBase.controller`의 AnyState 우선순위가
     `[Hit, Attack, Charging→Charge, Grounded→JumpFall]` 순이었는데, 이미 Charge 상태에 있을 때
     `Can Transition To Self: 0`이 그 전이를 막으면(자기 자신으로는 못 감) Mecanim이 그냥 포기하는 게
     아니라 **우선순위상 다음 AnyState 전이(JumpFall)로 넘어가 버린다** — 공중에서 차지 중이면
     Charge↔JumpFall을 매 프레임 왕복하며 그림이 번갈아 바뀌어 "둘 다 나오려는" 것처럼 보였음. (110)에서
     JumpFall 자체는 맨 끝 우선순위라 막혀도 그냥 안 움직여서 괜찮았는데, Charge는 중간 순위라 막히면
     다음 걸로 새는 게 문제. 수정: JumpFall 전이 조건에 `Charging IfNot`을 추가해(`Grounded IfNot` AND
     `Charging IfNot`) 애초에 차지 중엔 이 전이 자체가 조건을 못 만족하게 — Charge가 자기 자신 전이로
     막혀도 JumpFall로 샐 길이 없어짐(차지가 끝나야 비로소 조건이 둘 다 맞아 JumpFall로 간다).
  3. **SFX 음량 평균화**: `Assets/Resources/Audio/Sfx/` 28개(.mp3 27·.ogg 1) 전부 ffmpeg `volumedetect`로
     평균 음량(mean_volume) 측정 — 가장 작은 게 -31.0dB(assassin_attack3), 가장 큰 게 -4.8dB
     (assassin_slowtime), 26dB 차이. 28개 평균(-21.3dB)을 목표로 각 파일에 게인을 적용하되, 피크가
     -1dB를 넘겨 클리핑(찢어짐)하지 않게 게인을 자동으로 깎았다(피크 여유가 없는 타격감 위주 효과음
     — both_mechanic_skill_ready·mechanic_drone_bullet류·ui_click 등 — 은 원래도 어택 타임이 짧아
     "평균=피크"에 가까워서 목표치까지 못 올리고 -23~-26dB에서 멈춤, 이게 한계). 결과 분포 -26.3~-21.0dB
     (5.3dB 차이)로 좁혀짐. mp3는 libmp3lame 192kbps, ogg는 libvorbis q6로 다시 인코딩(둘 다 원본 비트레이트와
     비슷하거나 더 낮아 용량은 안 늘었음). **원본 파일을 덮어썼다** — 되돌리려면 git 히스토리에서.
  **셋 다 아직 사용자 확인 전**(Play로 차지 오브가 손에 커지는지, 차지 중 점프해도 안 깜빡이는지, 사운드가
  귀로 들었을 때 고르게 느껴지는지).

- **2026-11-16 (111)** — **[나] 마법사 차지 모션 신설 — `Charge` 애니메이터 상태 추가**(사용자 "메이지 차지중 모션도
  있을텐데 적용이 안되어있는것같다" — 지적대로 **애초에 그런 상태 자체가 Animator에 없었다**, 버그가 아니라
  누락). `MageAttack.IsCharging`은 전부터 있었는데(`MageChargeVfx`의 깜빡임 표시가 읽음) 그림(Animator) 쪽엔
  아무 연결이 안 돼 있어서, Z를 눌러 차지하는 동안 캐릭터는 그냥 Idle/Move 그대로였음.
  - `Character_Mage_Attack_Body_01~03.png`(차지~시전 동작 중 앞부분, 직접 세 장 열어서 확인 — 01~03이 모아
    당기는 듯한 자세, 04~07이 더 역동적인 시전/반동 동작이라 01~03을 차지 루프로 골랐다) 3장을 6fps 루프로
    묶은 새 클립 `Data/Characters/Animations/Character_Mage_Charge.anim` 신설(손으로 YAML 작성 —
    `BuildCharacterAnimations.cs`는 손 안 댐, 기존 7장짜리 Attack 클립과도 별개).
  - `CharacterBase.controller`에 bool 파라미터 `Charging` + 상태 `Charge`(위 클립 재생) + 전이 2개 추가:
    `AnyState→Charge`(`Charging==true`, **`Can Transition To Self: 0`으로 처음부터 넣음** — (110)에서
    JumpFall이 당했던 것과 똑같은 함정이라 미리 막음) / `Charge→Idle`(`Charging==false`, 조건 불릴 때만).
    AnyState 우선순위는 `Hit > Attack > Charging > Grounded(JumpFall)` 순으로 넣음(차지 중 피격/발사는
    차지보다 먼저 보여야 하니 그대로 두고, 차지는 JumpFall보다 우선 — 공중에서 차지해도 차지 자세가 보임,
    이건 디자인 판단이라 팀 확인 필요 항목으로 아래 추가). 베이스 컨트롤러 하나만 고쳐서 메카닉/섬영
    override에도 `Charging` 파라미터가 생기지만, 그 둘은 아무도 이 값을 `true`로 안 보내니(차지 메커닉
    자체가 없음) Charge 상태엔 평생 안 들어감 — 안전.
  - `PlayerRig.UpdateAnimatorParams()`에서 `CurrentKit is MageAttack mage && mage.IsCharging`를 매 프레임
    읽어 `Charging` bool을 갱신(`Characters` 같은 층 안의 형제 클래스 직접 참조라 계층 규칙 위반 아님 —
    Gunner/Blade에도 "차지류" 동작이 생기면 그때 `ICharacterKit`에 공용 프로퍼티로 올릴지 고려).
  **아직 사용자가 Play로 확인 전** — Z를 눌러 차지하는 동안 실제로 그림이 바뀌는지, 발사 순간 Attack으로
  자연스럽게 넘어가는지 볼 것.

- **2026-11-16 (110)** — **[나] 점프 애니메이션이 첫 프레임에 고정 — `CharacterBase.controller`를 직접 고침(처음으로
  코드가 아니라 컨트롤러 자체를 수정)**(사용자 "점프가 제대로 적용이 안된것같은데"). 원인은 (108)의 공격 버그와
  **같은 종류인데 더 심하게 나는 경우** — `AnyState→JumpFall` 전이(`Grounded==false`일 때)가
  `m_CanTransitionToSelf: 1`로 되어 있어서, **공중에 떠 있는 동안 내내(Grounded가 계속 false) 매 프레임
  스스로를 재진입시켜 JumpFall 클립을 계속 0프레임부터 다시 틀었다.** Attack은 트리거라 공격이 하나 끝나야
  다음 트리거가 들어오니 "가끔" 끊겼지만, Grounded는 bool이라 **떠 있는 동안 조건이 한 번도 안 풀려서
  점프할 때마다 100% 재현**되는 차이 — 그래서 코드 가드(이미 Attack 상태인지 검사하는 식)로는 못 막고,
  bool 조건 자체가 매 프레임 참인 걸 또 트랜지션으로 인정하지 않게 **컨트롤러의 `m_CanTransitionToSelf`를
  직접 `0`으로 고쳐야 했다**(파일 안 fileID `-6969518924967145165`, `AnyState→JumpFall` 전이 하나만 — Hit·Attack
  전이는 그대로 둠, 그쪽은 재진입이 오히려 "맞을 때마다/칠 때마다 다시 번쩍"이는 의도된 연출일 수 있어서
  손 안 댐). 베이스 컨트롤러 하나만 고치면 되므로 Mage/Gunner/Blade override controller 세 개 전부 동시에
  적용됨(얘네는 Attack 클립만 따로 바꿔 끼우고 상태 머신 구조 자체는 베이스를 그대로 참조). **아직 사용자가
  Play로 재확인 전** — 점프 중에 JumpFall 프레임이 실제로 넘어가는지 볼 것.

- **2026-11-16 (109)** — **[나] 로비 애니메이션 안 돎 — `Animator.updateMode`가 기본값(Normal)이라 `timeScale 0`에
  멈춰있었음**(사용자 "전투에서는 잘나오는데 왜 로비에선 안나오지"). 원인: 로비는 설계상 시간이 멈춘 채
  (`timeScale 0`, `LobbyWorld`가 캐릭터 이동에 `Time.unscaledDeltaTime`을 쓰는 것도 이 때문) 캐릭터만 실제
  시간으로 움직이는 화면인데(`CLAUDE.md`/`LobbyWorld.cs` 머리 주석), `LobbyAvatar.Awake()`에서 붙인
  `Animator`는 기본 `AnimatorUpdateMode.Normal`을 써서 **`Time.timeScale`을 그대로 따라간다** — `timeScale 0`
  에선 Animator 내부 시계가 아예 안 돌아서 Idle/Move가 멈춘 프레임 그대로 보임. 전투는 `timeScale 1`이라 이
  문제가 안 드러났던 것. `LobbyAvatar.Awake()`에서 `anim.updateMode = AnimatorUpdateMode.UnscaledTime;`
  한 줄 추가로 수정(`PlayerRig`는 전투가 정상 시간으로 돌아서 그대로 둠 — 일시정지로 `timeScale 0`이 되면
  애니메이션도 같이 멈추는 게 오히려 맞는 동작이라 손 안 댐). Idle 프레임 6장 자체는 직접 PNG를 열어 확인
  — 서로 다르게 그려진 그림이라(미세한 흔들림 정도) 그림 자체 문제는 아니었음.
  **아직 사용자가 Play로 재확인 전.**

- **2026-11-16 (108)** — **[나] 애니메이션 버그 2건 수정 — 공격 연타 시 첫 프레임만 반복 / 좌우 반전 전혀 안 됨**
  (사용자가 Play로 직접 확인: "꾹눌러서 사용할텐데 그 경우 애니메이션 첫프레임만 반복적으로 나오네" / "오른쪽으로
  이동하려고하는데 캐릭터는 왼쪽을 바라보고 있거든"). 둘 다 `PlayerRig.cs`/`LobbyAvatar.cs`만 고치고
  `CharacterBase.controller`(로그 (106))는 안 건드림.
  1. **공격 반복 시 첫 프레임 고정** — 원인: 공격 속도(쿨다운)가 Attack 클립 재생 시간보다 빠르면 매 공격마다
     `anim.SetTrigger(Attack)`를 다시 넣게 되는데, `AnyState→Attack` 전이의 `Can Transition To Self`가 켜져 있어서
     **이미 Attack 상태로 재생 중이어도 다시 트리거가 들어오면 그 상태를 처음부터 다시 들여보낸다** — 그래서
     클립이 1프레임도 못 넘기고 계속 리셋되는 것처럼 보임. 고친 방법: `PlayerRig.FireAttack()`에서
     `anim.GetCurrentAnimatorStateInfo(0).IsName("Attack")`이면 새 트리거를 그냥 무시하고 지금 재생 중인
     모션을 끝까지 보여주게 함(실제 공격 판정·쿨다운 로직은 전투 스크립트가 그대로 처리하므로 게임플레이엔
     영향 없음, 그림만 담당하는 메서드라 안전). **컨트롤러 쪽 설정(Can Transition To Self 끄기 등)으로도 고칠 수
     있는 문제지만, 에디터를 직접 못 여는 세션이라 코드 쪽에서 막는 쪽을 택함** — 나중에 에디터에서 열어서
     전이 자체를 손보고 싶으면 이 코드 가드는 걷어내도 됨.
  2. **좌우 반전이 아예 없었음** — 원인: `CharacterMover2D.Facing`은 (106) 이전부터 있던 값인데 **공격 방향
     계산에만 쓰였고, 실제로 그림을 뒤집는 코드가 어디에도 없었다**(좌우 대칭인 임시 흰 네모 도형일 땐 안
     보이다가 실제 캐릭터 그림이 들어오며 드러남). 반입된 원본 프레임 기본값은 왼쪽을 보는 그림이라(실측),
     `PlayerRig.UpdateFacing()`(매 프레임) · `LobbyAvatar.UpdateMoving()`(걷는 방향 dx 부호)에서 오른쪽을
     볼 때만(`Facing > 0` / `dx > 0`) `SpriteRenderer.flipX`로 뒤집게 추가. `transform.localScale`은 안 건드림
     (콜라이더 반지름 계산이 그 값을 쓰므로, `ApplySprite` 참고) — `flipX`는 렌더링만 뒤집고 물리·판정엔
     영향 없음.
  **아직 사용자가 Play로 재확인 전** — 공격 연타해도 매끄럽게 재생되는지, 좌우 이동 둘 다 방향 맞게 뒤집히는지
  다음에 볼 것. 전이 우선순위(공격 중 피격 등) 세부 튜닝은 여전히 미뤄둔 상태 그대로(로그 (106)·(107) 참고).

- **2026-11-16 (107)** — **[나] Animator 런타임 연결 — `CharacterArtSet`/`PlayerRig`/`LobbyAvatar` 5개 파일**(사용자가
  (106)에서 만든 클립·컨트롤러를 유니티에서 직접 메뉴 실행해 확인("다 되어있음") → "하자"로 진행 확정). 로그 (106)이
  "다음 단계(별도 작업)"로 미뤄뒀던 바로 그 연결 코드.
  1. `Core/CharacterArtSet.cs` — `sprites`/`tints`/`heights`와 나란히 `animators: RuntimeAnimatorController[]` 배열 +
     `AnimatorOf(id)` 추가. 비어 있으면(드루이드) null — 기존 정지그림 폴백 그대로 유지.
  2. `Data/Characters/CharacterArtSet.asset` — 위 배열에 `CharacterAnim_Mage/Gunner/Blade.overrideController`를
     guid로 직접 꽂음(`b0b009b0…`/`7559f22d…`/`5564435…`, 전부 `mainObjectFileID: 22100000`). 드루이드는 `{fileID: 0}`.
  3. `Characters/PlayerRig.cs` — `Awake()`에서 `Animator` 없으면 `AddComponent`(프리팹을 따로 안 건드려도 되게). 선택
     캐릭터 바뀔 때(`ApplySelection`) `ApplySprite` 직후 `ApplyAnimator(id)`를 불러 `art.AnimatorOf(id)`가 있으면
     컨트롤러를 꽂고 켜고, 없으면 Animator를 꺼서 지금처럼 정지그림(`sr.sprite`)만 보이게 함. 공격/피격 트리거는
     **기존 공격 스크립트를 전혀 안 건드리고** `SfxEvents.MageBasicAttack`/`MechanicBasicAttack`/`AssassinBasicAttack`/
     `PlayerDamaged`(이미 사운드용으로 올라가고 있던 이벤트, `GameplaySfx`가 구독하는 것과 같은 지점)를 `OnEnable`에서
     구독해 `Attack`/`Hit` 트리거로 그대로 연결 — 플레이어가 하나뿐이고 안 쓰는 캐릭터 키트는 꺼져 있어 캐릭터별로
     걸러낼 필요가 없었음. `Update()`에 `UpdateAnimatorParams()`를 추가해 매 프레임 `Moving`(수평 속도 절대값 >0.05)·
     `Grounded`를 갱신.
  4. `Characters/CharacterMover2D.cs` — 기존 private `grounded` 필드를 `PlayerRig`가 읽을 수 있게 `public bool
     Grounded => grounded;` + `public Vector2 Velocity => rb?.linearVelocity ?? Vector2.zero;` 읽기 전용 프로퍼티만
     추가(기존 로직은 전혀 안 건드림).
  5. `UI/Lobby/LobbyAvatar.cs` — 전투와 같은 에셋을 보되 로비는 전투가 없으니 Idle/Move만(Attack/Hit 트리거 없음),
     `Grounded`는 항상 true(로비엔 점프가 없다). 로비는 물리가 아니라 `LobbyWorld`가 `transform.position`을 직접
     옮기므로(Rigidbody2D 속도를 못 읽음) `Moving`은 프레임 사이 x좌표 변화량으로 판정(`UpdateMoving`).
  **파라미터 이름은 `CharacterBase.controller`를 직접 읽어서 확인한 그대로**(`Moving`/`Grounded`는 bool, `Attack`/`Hit`은
  trigger — 짐작으로 안 넣음). 워리어 로스터 매핑은 여전히 보류 상태 그대로(별개 사안).
  **버그 발견·수정(같은 날, 사용자 Play 테스트)**: 컴파일은 에러 없이 끝났는데 Play해보니 Player/로비 아바타에
  Animator 컴포넌트는 코드대로 붙었지만 **Controller 칸이 "Missing"**으로 표시됨 — `CharacterArtSet.asset`에 손으로
  써넣은 `animators` 배열의 참조가 `{..., type: 3}`이었던 게 원인. 같은 파일 안에서 이미 멀쩡히 동작하던 `sprites`
  배열(TextureImporter가 만든 Sprite 참조, `type: 3`이 맞음)을 보고 그대로 베껴 썼는데, `AnimatorOverrideController`는
  `NativeFormatImporter`로 만들어지는 자산이라 **이 프로젝트의 기존 관례상 `type: 2`를 써야 한다**(씬 파일의
  `PlayerRig.art`/`LobbyAvatar.art` 참조가 실제로 `type: 2`로 저장돼 있는 걸 대조해서 확인). `{fileID: 22100000,
  guid: …, type: 3}` → `type: 2`로 세 줄(Mage/Gunner/Blade) 수정해서 다시 커밋. **아직 사용자가 Play로 재확인 전**
  — 다음에 Play해서 Controller 칸이 채워지고 실제로 Idle 애니메이션이 도는지 볼 것.

- **2026-11-16 (106)** — **[나] 캐릭터 애니메이션 — AnimationClip·AnimatorController를 에디터가 직접 생성(Editor 스크립트, 아직 실행 전)**(사용자 "애니메이션 삽입... 지금 하고싶다" → 손으로 쓴 YAML 대신 유니티가 직접 만들게 하는 방식(b) 선택). `Assets/Editor/BuildCharacterAnimations.cs` 신설, 메뉴 `ChronoSavior/캐릭터 애니메이션 만들기`. 실행하면: `Shared/`의 Idle(8fps·루프)·Move(12fps·루프)·JumpFall(10fps·루프)·Hit(12fps·1회) 공용 클립 4개 + `Mage/Gunner/Blade`의 Attack 클립 3개(각 폴더 `*_Attack_Body`/`*_Attack` 프레임만 — 마법사의 기/구체 이펙트는 몸 그림이 아니라 별도 VFX 레이어 몫이라 제외, 기존 `MageChargeVfx` 패턴처럼 나중에 따로)를 `Assets/Data/Characters/Animations/`에 생성. 베이스 `AnimatorController`(`Assets/Data/Characters/Animators/CharacterBase.controller`, 파라미터 `Moving`·`Grounded`(bool, 기본 true)·`Attack`·`Hit`(trigger), 상태 Idle/Move/JumpFall/Hit/Attack) + 캐릭터별 `AnimatorOverrideController` 3개(`CharacterAnim_Mage/Gunner/Blade` — Attack 클립만 교체)도 같이 생성. **전이 우선순위는 1차 기본값**: AnyState에서 Hit·Attack(트리거)을 Grounded==false보다 먼저 보게 해서 공중에서도 Hit/Attack이 씹히지 않게 했지만, 실제 느낌(공격 중 피격이 끼어들지 등)은 Animator 창에서 열어보고 다듬을 것. **PlayerRig.cs/PlayerBody.cs/LobbyAvatar.cs 읽어서 확인**: 지금은 `ApplySprite`/`Refresh`가 캐릭터 선택 시 1회 `transform.localScale`을 `EntitySizeConfig.ScaleToHeight(sprite, art.HeightOf(id))`로 고정하는 구조라, `CharacterArtSet.sprites[id]`(지금도 `chara_temp_01` 참조)를 그 스케일 기준으로 그대로 두고 **새 Animator는 별도 필드로 추가하는 설계**면 기존 동작을 안 깨고 끼울 수 있을 것으로 봄(아직 구현 전, 다음 로그에서 확정). **아직 실행도 안 했다** — 다음에 유니티에서 메뉴 눌러서 클립 7개·컨트롤러 4개가 에러 없이 만들어지는지 확인 필요. **다음 단계(별도 작업)**: `CharacterArtSet`에 오버라이드 컨트롤러 연결 필드 추가, `PlayerRig`·`LobbyAvatar`가 Animator를 붙이는 런타임 코드, `MageAttack`·`GunnerAttack`·`BladeCombat`·`PlayerHealth`에서 실제 공격/피격 시점에 `Attack`·`Hit` 트리거를 쏘는 코드 — 이건 기존 전투 코드를 건드리는 작업이라 에셋 생성과 분리.

- **2026-11-15 (105)** — **[나] 캐릭터 애니메이션 프레임 72장 — Sprite import 설정 완료(발판작업, Animator는 아직)**(사용자 "애니메이션 삽입을 위한 발판작업을 해야한다는거면 지금 하고싶다"). 로그 (104)로 반입한 원본 PNG 72장을 전부 PIL 알파 bbox로 확인한 결과 **공용 이동/피격(Shared) + 마법사·메카닉·섬영 공격은 캔버스 높이가 전부 48px로 같고, 발이 거의 전부 캔버스 바닥(y=48)까지 닿아 있다**(걷기/점프 중 발 든 몇 프레임만 몇 px 뜸 — 정상, 캔버스 규격 안 바뀜). `docs/pixel-standard.md` 5절의 기존 캐릭터 예외 피벗 `(0.5, 35/64=0.546875)`를 그대로 적용(비율이라 캔버스 높이가 달라도 "가운데보다 살짝 위" 효과가 똑같이 남), PPU 128·Point 필터·무압축(`BuildPrototypeSprites.cs` pixelArt 분기와 동일 기준) — 72개 `.png.meta`를 전부 손으로 써서 커밋(GUID 72개 전부 유니크 확인). **Unity 에디터로 직접 열어서 확인은 못 했다 — 다음에 에디터 켜면 import 설정이 의도대로 보이는지, 콘솔에 import 에러가 없는지부터 확인 필요.** 결정 경위는 `docs/pixel-standard.md` 4a절. **아직 안 한 것**: Animator Controller·AnimationClip 생성, `CharacterArtSet`/`PlayerRig`/`LobbyAvatar` 연결(지금도 정지 그림 한 장 구조 그대로) — 다음 단계로 이어서 할지는 사용자 확인 후 진행.

- **2026-11-15 (104)** — **[나] 캐릭터 애니메이션 원본 프레임 72장 반입(파일만, 미연결) — 매핑·스프린트 범위 둘 다 팀 확인 필요**(사용자가 압축파일로 제공, "게임 캐릭터관련 파일이 들어가있는데 적용가능할까" → 일단 파일만 정리해서 넣기로 합의). `Assets/Resources/Art/Characters/`에 `Shared/`(스탠딩 6·이동 9·점프/하강 8·피격 3 — 캐릭터 공용으로 보임)·`Mage/`(마법사 모션 7 + 기 이펙트 6 + 구체 이펙트 11)·`Gunner/`(엔지니어 공격 5)·`Blade/`(암살자 공격 6)·`Warrior_Unmapped/`(워리어 공격 11) 폴더로 원본 PNG 프레임만 정리해서 커밋 — **Animator·애니메이션 클립 연결은 전혀 안 했다.** 지금 `CharacterArtSet`은 캐릭터당 정지 그림 한 장뿐이라(이번 세션 초반 띄움버그 조사로 재확인) 실제로 쓰려면 Animator Controller·클립을 캐릭터마다 새로 만드는 작업이 필요하고, `HANDOFF.md`가 "다음 스프린트 미정"이라 지금 범위 밖이라 보류. import 설정(Texture Type/PPU/피벗)도 안 건드려서 Unity가 처음 열 때 기본값으로 잡힐 수 있음 — 실제 연결 전에 다시 설정해야 함. **막힌 것(아래 "확인 필요"에도 추가): "워리어" 그림이 코드의 `CharacterId{Mage,Gunner,Blade,Druid}` 어디에도 안 맞는다** — 엔지니어=메카닉(Gunner), 암살자=섬영(Blade)은 이름만 다르고 그대로 대응되지만, 워리어는 드루이드 자리로 볼지/새 캐릭터로 볼지/다른 클래스 리네임인지 불명. 사용자도 지금은 매핑을 보류하기로 해서 `Warrior_Unmapped/`로 분리만 해둠.

- **2026-11-11 (103)** — **[나] 캐릭터 띄움 버그 피벗으로 확정·수정 + 효과음 3종 보강(마법사·메카닉·살수) + UI 클릭/ESC 소리 신설 + 로비 땅 타일 `labo2` 동기화 + 중복 파일 컴파일 에러 수정**(사용자 "로비에서 캐릭터 땅에서 떠있는데" / "없는 사운드 뭐냐" / "ui 클릭음 하나로 통일할까" / "esc 사운드는 esc 눌렀을때 나오는 소리임" / "라보2 타일이랑 똑같이" / "play가 안되는데"). 띄움 버그: 처음엔 `StageVisuals`/`Ground`가 Combat 전용인데 `10_Lobby.unity`에 남아있다고 의심해 꺼봤다가("타일 자체가 사라졌는데" 피드백으로 바로 되돌림 — 그 오브젝트들은 `BuildGround()`로 땅을 실제로 그리는 정상 동작이었다). 재조사 끝에 실제 렌더되는 스프라이트를 `CharacterArtSet.asset`의 guid로 역추적(마법사/건너/블레이드 슬롯 guid `3e1d94c7...`)해 `char_blade.png`가 아니라 `chara_temp_01.png`임을 확인(파일명만 보고 짐작했던 이전 분석은 틀렸다). 이 스프라이트의 import 설정이 `alignment: 9`(Custom)/`spritePivot.y: 0.33333334`로 틀어져 있었음(이미지 자체는 투명 패딩 없이 꼭 맞게 잘려 있어 중앙 0.5가 맞다) → `alignment: 0`/`spritePivot: {0.5, 0.5}`로 수정. `EntitySizeConfig`/`PlayerRig`/`LobbyAvatar`가 전부 "스프라이트 피벗 = 시각적 중앙" 가정으로 접지 높이를 계산해서 이 한 줄 수정으로 로비·전투 양쪽 다 해결(스크린샷 픽셀 색 직접 샘플링으로 뜬 높이를 재서 피벗값으로 낸 예측치와 대조 확인, 오차 0.001유닛 이내). 사용자 확인 "오케이 고쳐졌다". 효과음: `GameplaySfx.cs`의 모든 `Play()` 호출을 `Resources/Audio/Sfx` 실제 파일과 대조해 음원 없는 3개(`mage_basic_attack`/`mechanic_basic_attack`/`assassin_spin`) 확인 → AI 생성 프롬프트를 리스닝 피드백으로 여러 차례 수정(살수 칼날베기: 총소리처럼 들리던 문제 → "rapid/flurry" 제거, 바람소리만 나던 문제 → 금속/커팅 키워드 보강, "katana"→"sword"로 어휘 교체, 연속 베기 키워드 추가)해 3개 다 생성·적용. UI 사운드: `SfxEvents`에 `UiClick`/`UiEsc` 이벤트 신설(버튼마다 다른 소리 대신 공용 클릭음 하나로 통일, ESC는 전용 소리로 분리). `PxButton.Click()`에서 `RaiseUiClick()`, `PxScreen.HandleKeys()`의 모달 ESC 처리와 `GameFlow.Update()`의 일시정지 토글 ESC 처리(ESC를 읽는 자리가 이 둘뿐)에서 각각 `RaiseUiEsc()` 호출, `GameplaySfx`에 `OnUiClick`/`OnUiEsc` 핸들러 추가(`ui_click`/`esc_sound` 재생) — `ui_click.mp3`/`esc_sound.mp3` 적용. 로비 땅 타일(`ground_top.png`/`ground_dirt.png`)을 `labo2` 브랜치 버전으로 교체(처음에 top/dirt를 반대로 넣어서 "타일 반대야" 피드백으로 한 번 더 바꿔 끼움). 마지막에 Play가 안 되던 컴파일 에러(CS0101/CS0111 다수)는 위 `SfxEvents`/`GameplaySfx` 수정과 무관하게 git 동기화 중 생긴 것으로 보이는 고아 복제 파일 `SfxEvents-1.cs`/`GameplaySfx-1.cs`(+`.meta`) 때문이었음 — 이번 세션은 디바이스 브리지만 쓰고 삭제 권한이 없어 파일 경로를 짚어주고 사용자가 직접 삭제, `Core`/`UI/Pixel`/`Systems`/`Resources/Audio/Sfx` 폴더는 추가 중복 없음 확인. 이번 세션은 에디터 직접 실행 권한이 없어 PlayMode 수치는 못 돌렸고, 전부 사용자의 Play 확인("오케이 고쳐졌다"/"괜찮아 진것같긴한데"/"오류는 고쳐졌는데 타일 반대야" → 수정 후 추가 이상 없음)으로 검증.

- **2026-11-10 (102)** — **[나] 캡처 도구 로비 장면 고침 + `main` 병합**(사용자 "Codex랑 상의해서 고치고 main에 올려"). 팀원 로비(`includeBackground` 꺼짐)엔 `Background` 자식이 없는데 `CaptureUiPreview`·`CaptureStagePreview`가 이름으로 찾아 옮기다 멈췄다 → Codex 권고대로 `StageVisuals.PlaceBackground(camX, camY)` 하나로 모음(배경 안 쓰는 무대는 건너뜀, 써야 하는데 없으면 원인 밝힌 예외). 캡처 34장 다 나옴. `feature/boss-blob-lord`(덩어리 지배자 (100)·보스 체력바 (101)·이것) → `main`. PlayMode 539/539, 씬 검증 문제 없음.

- **2026-11-10 (101)** — **[나] 보스 체력바를 화면 한가운데 → 상단 가운데로**(사용자 "중앙에 있으면 안 된다", 후보 A·B·C 목업 중 **A** 선택. Codex 조사: Dead Cells·Hades 상단, Blasphemous·Elden Ring 하단 — Codex 추천은 C(하단)였으나 사용자 A). 타이머 아래 '보스전' 글자 자리에 **보스 이름**(`RegionConfig.BossNameOf` — 1지역 '덩어리 지배자', 나머지는 아직 기획 없음 → '보스'), 그 아래 (200,60) 240폭 바. 그림은 Figma 560폭 막대의 왼쪽 절반+오른쪽 절반을 이은 `Hud/boss_bar_short.png`(테두리 무늬가 있어 늘이면 뭉개짐). 처음 0.25초 차오름 + 맞으면 연노랑 잔상 0.35초. `PixelUiTests` 1개 추가, 캡처 도구에 '전투HUD_보스전' 장면 추가(캡처 도구 로비 장면 실패는 (102)에서 고침). PlayMode 539/539.

- **2026-11-10 (100)** — **[나] 1지역 보스 '덩어리 지배자'(팀원 명세 `덩어리_지배자_스킬_구현_명세서.docx`, 브랜치 `feature/boss-blob-lord`).** 사용자 "1지역 보스만, 기존 보스는 신경 쓰지 말고, 기본 도형으로, Codex와 상의하며". 2지역부터는 원본 공통 보스(`Boss`) 그대로.
  패턴 2개 — **추적 점프 강하**(준비 0.6 → 도약 0.35 → 공중 추적 0.9, 착지 0.3초 전 경고 고정 → 낙하 0.2 → 반경 1.8 내려찍기, 플레이어 최대 체력 20% → 후딜 1.2, 쿨 5, **뜬 동안 무적**)와 **대형 조약돌 투척**(준비 0.7 → 조준 1회 + 날아갈 길 선·떨어질 자리 경고 0.6 → 직선 8u/s, 14% → 후딜 1.0, 쿨 4, 근거리 3.5 보정). 고르기: 같은 패턴 연속 금지 안에서 정지 1.5초 → 점프 / 체력 40% 이하 → 점프 / 6u 이상 → 투척 / 직전 반대.
  Codex(xhigh)와 정한 것: 범위 값은 위처럼, 몸통 접촉 피해·걷기·졸개 소환 없음, 경고·착지는 플레이어 발밑 **표면**(발판 위도 — 안전지대 안 됨), 피해는 최대 체력 %(`Core.IHealthView.MaxHp`), 무적은 새 `Core.IDamageProtection` → `EnemyMove.IsSpawnProtected`가 함께 봄(공격 10곳 무수정, 이동 정지·반투명은 스폰 타이머만).
  구조: `Enemies/BlobLordBoss`·`GroundWarning`·`BoulderProjectile`, 프리팹 `Prefabs/Enemies/Enemy_BlobLord`(Enemy_Base 변형)·`Prefabs/Combat/GroundWarning`·`BlobLordBoulder`, 그림 `Sprites/Pixel/BlobLord*.png`(기본 도형), `MonsterCatalog.regionBosses`(1지역 칸) + `BossPrefabFor(region)`. '보스인가' 판정 2곳(`CombatDirector` 처치 연출·`EnemySpawner` 처치 분기)은 `GetComponent<Boss>()` → `EnemyHealth.isBoss`. 씬 검증에 지역 전용 보스 검사 추가.
  캡처에서 고친 것: 보스가 발판 밑에 서면 돌이 머리 위 발판에 떨어짐 → 돌은 노린 발밑 표면까지 직선(발판 통과) / 돌이 맞히면 바닥 경고가 남음 → 끝나면 항상 지움. `BlobLordBossTests` 9개 + `GameBootTests` 2개 갱신(1지역 = 덩어리 지배자, 2지역 = 공통 보스 — 2지역 값은 반올림이 드러나 기대값도 `JsMath.Round`). PlayMode 538/538, 씬 검증 문제 없음.

- **2026-11-10 (99)** — **[나] VFX 스프린트 `main` 병합(사용자 "main에 업로드").** `origin/main`의 팀원 커밋(`labo2` — 로비 배경 3겹·건물 4종 그림, `StageVisuals.includeBackground`, `docs/pixel-standard.md` 5절 새 규칙)을 `feature/vfx`에 합침 — 충돌은 이 파일 로그뿐(양쪽 모두 남김). 합친 상태 PlayMode 529/529, 씬 검증 문제 없음. `HANDOFF.md` → `docs/sprints/09-vfx-dot.md`(완료 배너·뒤집힌 결정 표), 새 `HANDOFF.md`는 '다음 스프린트 미정'. **팀 확인 필요**: 팀원 규칙(Transform 배율 1·해상도로 크기)과 도트 배율 2의 충돌.
- **2026-11-10 (98)** — **[나] 살수 그림 다시 — 집중 'B 잔상 복제' + 칼날폭풍 '잔상 연쇄 파열 + 착지 폭발'(사용자: 현재 모습 캡처 → 다른 게임 사례(Katana Zero 네온 잔상·Megaman Zero 대시·Hollow Knight 사이클론·Hades 마무리) → Codex xhigh → 도트 격자 맞춘 예시 그림 여러 번(첫 안 "조잡", 폭풍 첫 재기획 "별로 — 속도감·화려하게", 안 3 "너무 천천히 떨어짐" → 실제 게임 움직임(30° 내리꽂기·가속)으로 다시, "착지 후 터지는 느낌" 추가) → 확정, PlayMode 527/527(간헐 실패 GravityCollapse 1건 재실행 통과)).** 집중: 남색 배경 어둡게 0.34, 켤 때만 청록 하트비트 + 고동 링 두 번, 0.1/0.2/0.3초 전 자리에 파란 잔상 3개 + 속도선, 궤적은 굵은 관 대신 옅은 1px 점(판정 자리 — 예시엔 없던 것), 4층 파열 = 길 따라 흰 잔상이 차례로 + 맞은 적 자리 파란 충격(새 이벤트 `BladeCombat.TrailRipHit`). 칼날폭풍: 판정 고리·연기 제거, 회전베기 틱마다 좌우 반전 + 큰 청록 초승달(`StormSpun`), 바로 뒤 잔상 3개(틱마다 먼 쪽부터 흰 번쩍), 진행 방향 속도선, 끌려가는 적 잔상, 지나온 길 0.05초마다 잔상 사슬 → 끝나고(`StormEnded`) 0.35초 맥동 후 먼 쪽부터 흰 번쩍 → 청록 번개 베기 + 반짝임, 2층+ 착지(`StormLanded`) = 흰 섬광 + 가시 충격 고리 + 청록 폭발 + 바닥 충격파(착지 판정 반경 2.1까지) + 파편 Particle System(`Prefabs/Combat/BladeLandDebris`) + 먼지 + 흔들림. 기존 원본 잔상(`PlayerAfterimages`)은 집중·폭풍 중엔 안 남김(중복). **숨은 버그 고침**: `SpriteFlash` 셰이더가 Unity 6 URP의 스프라이트 색·뒤집기(`unity_SpriteColor`·`UnityFlipSprite`)를 안 읽어 잔상이 늘 흰색·뒤집힌 그림이 안 뒤집혔다(마법사 잔상 색도 이제 원래 파랑). 새 키 8개(가져오기 다시 필요), 가져오기 도구에 '색상 띠만 바꾸기'(노랑만 청록). Codex 리뷰 반영(런 끝에 치워진 궤적 점·속도선 다시 만들기 + 테스트, 셰이더 테스트).
- **2026-11-10 (97)** — **[나] 설치기 적중 분기 아크(사용자 "전기 있는 데만 맞는 게 아니라 사이사이도 맞는데 안 보인다" — 판정 띠를 칠하는 3안은 "마음에 안 든다" → Codex xhigh와 방향을 바꿔 '맞는 순간 전기가 적까지 뻗는' 3안 예시 → 'A 적중 분기 아크' 적용, PlayMode 526/526+1).** 설치기 피해가 들어갈 때 적 자리 전기와 함께, 때린 곳에서 적 몸 가장자리까지 짧은 지그재그 전기(`GunnerZapArc`, LineRenderer 둘, 0.13초): 연결선에 맞았으면 가장 가까운 연결선 위 점, 닫힌 도형 안이면 가장 가까운 변, 중계기 원형 범위면 중계기 머리에서. 한 프레임 4개·동시 8개까지(넘으면 아크만 생략), 적마다 0.25초 제한은 전기와 같이. 선 머티리얼은 Player `GunnerFieldVfx` 칸에서 받는다. 판정은 그대로. 마법사는 사용자 결정으로 그대로 둔다(현재 모습 캡처·Codex 3안씩 예시까지 했으나 "만질 필요 없을 듯"). Codex 리뷰 반영(정적 머티리얼 초기화, 0.25초 제한 먼저 확인 후 출발점 계산, 테스트 격리).
- **2026-11-10 (96)** — **[나] 메카닉 드론·설치기 그림 다시(사용자 "다른 게임처럼, 유니티 기능으로" → 현재 모습 움직임 캡처·다른 게임 사례 조사(Factorio 테슬라 포탑·Rekindling·슈터 총구 섬광)·Codex xhigh 논의·움직이는 예시 그림 → 사용자가 드론 D-B '발사 강조형' + 설치기 I-B '전기 아크형' 고름, PlayMode 525/525).** 드론: 몸 둘레 빛 원·돌아가는 호 제거(거품처럼 보였다), 추진 배기 = 드론 프리팹 Particle System `Exhaust`(보는 반대쪽 아래, flipX가 자식을 안 뒤집어 코드로 자리·방향), 쏠 때 파란 총구 섬광(기가팩 muzzle_flash_003 재색), 탄 노랑 → 파랑 펠렛 + 꼬리(탄 프리팹 TrailRenderer `Trail`, 드론 탄만 켬, 0.06초), 적중 파란 불꽃(spark_burst 재색), 끝나기 1초 전 깜빡. 설치기: 늘 깔린 공격 범위 원·링크 사거리 점선 원·판정 폭 띠 제거(화면이 막혔다), 중계선 = 링크마다 LineRenderer 셋(판정 경로 그대로 희미한 1px 기준선 + 흔들리는 2px 주 아크 + 1px 보조 아크, 15fps·양 끝 고정·그림 px 격자 — Codex), 중계기 머리 전기 오라(lightning_aura_002), 맞는 순간 적 자리 파란 전기(`GunnerZap`, lightning_burst_001 재색, 적마다 0.25초에 한 번 — 중계기·링크·장판이 같이 때려도), 내부 칠 옅게·흰 점 6개. 판정·규칙은 그대로. 새 키 4개라 팩 다시 가져오기 필요. Codex 리뷰 반영(아크는 바뀔 때만 계산·할당 없는 해시, 전기 기록 정리·플레이 시작 때 비움, 머티리얼 없으면 선 안 그림).
- **2026-11-10 (95)** — **[나] 레이저 다시 — 얇게, 팩 B형 + 셰이더(사용자 "코드 말고 유니티 기능으로, 레이저가 두꺼워 어색하다" → 다른 게임 사례 조사·Codex xhigh 논의·예시 그림 → 사용자가 '팩 B형 + 개선 B' 고름, PlayMode 523/523).** 다른 게임: 또렷한 몸체 + 얇은 반투명 빛, 본체를 두껍게 그리는 게 흔한 실수. 예전 A형 몸통은 26줄(캐릭터 키의 54%). 이제 몸통은 직접 쓴 셰이더 `Assets/Shaders/LaserBeamSlice`(머티리얼 `Assets/Materials/LaserBeam`, Shader Graph JSON 손작성은 깨질 위험이라 Codex 권고로 .shader): 팩 B형 텍스처를 줄이지 않고 위아래 3줄 1:1·가운데만 잘라 층별 10/10/12/14/16줄 + 바깥 반투명 빛 2줄, 끝 0.75유닛 흐림도 셰이더(Tile UV 거리). 끝 빛 알갱이는 Particle System 프리팹 `Prefabs/Combat/LaserTipSparks`(직접 만든 C# 점 입자 대체, Player `GunnerAttack.laserTipPrefab`). 얇아진 몸통에 팩 총구(34줄)·목표 끝(58줄) 그림이 계속 붙으면 부풀어 보여 총구는 켜질 때 0.1초 섬광 + 총구 원형 빛(바깥 빛·가운데 밝은 원), 목표 끝은 닿을 때 0.15초만(Codex). 곡선은 점 간격 0.125유닛 이하. 키는 `mechanic/laser_b_*`(가져오기 다시 필요 — 메뉴 `ChronoSavior/VFX 팩 가져오기`), 설치기 중계선도 B형이라 조금 얇아짐. 60fps 캡처(1·3·5층)로 확인, Codex 리뷰 반영(머티리얼 합의값·단독 텍스처 테스트).
- **2026-11-09 (94)** — **[나] 레이저 빔 끝이 뚝 끊기지 않게(사용자 "빔이 갑자기 뚝 끊기면 안 돼", 예시 그림으로 고름: 부드럽게 + 빛 알갱이, Codex 합의·검토, PlayMode 522/522).** 조사(Projectiles Pack 4 readme: impact는 장애물에 닿을 때만·권장 15fps / Positech·Source 엔진: 빔 끝을 흐린다) → `GunnerBeamVfx`: ① 허공에서 끝나는 빔은 끝 0.75유닛 점점 투명(선 색 그라디언트 — 경로를 같은 간격으로 다시 찍어 정점 보간이 거리와 맞게), 목표에 닿아 끝 그림이 붙은 5층 곡선은 안 흐림(흐리면 끝 그림 앞에 희뿌연 판), ② 끝에서 앞으로 흩어지는 빛 알갱이(`VfxDots.Motion.Stream`, `KeepAlive`), ③ 떼면 end 프레임 15fps(약 0.33초) + 앞끝부터 총구로 빨려 들어감, ④ 맞을 적이 없어지면 0.35초 유지 뒤 빨려 들어가고 차징 모습으로 이어짐(예전엔 툭 바뀜). 폭 줄이기는 줄무늬 도트가 찌그러져 뺌. 60fps 움직임 캡처(1·5층: 빔→적 사라짐→빨려 들어감→차징→재등장→뗌)로 확인. Codex 리뷰 지적 중 '재획득 때 종료가 안 풀린다'는 코드가 이미 처리(오판), 매 프레임 정점·그라디언트 갱신은 정점 수십 개라 그대로.
- **2026-11-09 (93)** — **[나] 설치기 그림을 판정에 맞춤(사용자 "설치기 판정이 살짝 이상", Codex 합의, PlayMode 521/521).** 원본 대조: 판정 로직(설치 위치·원형 공격 hypot<range+몹폭/2·링크 폭·닫힌 도형 조건·평평한 삼각형 들기)은 원본과 줄 단위로 같다. 어긋난 건 그림: ① 공격 범위를 원본 그림처럼 납작한 타원으로 그려 위아래 몹이 '밖에서' 맞음 → 원(반지름 range), ② 안쪽 칠을 꼭짓점 3개면 늘 칠함 → 판정과 같은 '모든 변이 이어진 닫힌 도형'일 때만, ③ 링크선(0.4)보다 판정 폭(고블린 기준 0.85+0.06×층)이 넓어 '선에 안 닿았는데' 맞음 → 선 밑에 판정 폭 옅은 띠. 원본대로 둔 것: 평평한 삼각형 가운데 꼭짓점 1.2 들기, 몹 몸통 중심 기준 판정(사용자에게 설명).
- **2026-11-09 (92)** — **[나] 레이저 적중 효과·깜빡임 다시(사용자 실제 화면 "맞았을 때 효과가 이게 뭐야, 끊기는 것도 똑같고", Codex 합의, PlayMode 521/521).** 원인: ① 빔 끝 물보라(laser impact, 1유닛 높이)를 피해 틱(0.085~0.13초)마다 맞은 적마다 띄워 큰 덩어리로 겹침, ② 맞을 적이 들락날락·죽을 때 빔↔차징이 프레임마다 바뀌며 start 애니부터 다시 → 끊겨 보임. 고침: 적중 = 작은 파란 충격(`mechanic/hit_spark` 기가팩 directional_impact_001 파랑, 0.5유닛) **적마다 0.25초에 한 번**, 끝 물보라는 small만·5층 곡선이 목표에서 끝날 때만, 빔은 맞을 적이 없어져도 **0.35초 유지**(`BeamHoldTime`) 후 차징, 5층 곡선 그림은 목표 가장자리에서 끝(판정은 그대로 0.5 너머). **이번엔 움직이는 화면으로 확인했다** — 1·3·5층, 고블린 셋이 다가오는 장면을 0.05초 간격으로 찍어 봄(일회용 캡처, 커밋 안 함).
- **2026-11-09 (91)** — **[나] 레이저 차징·드론 탄 관통 1(사용자 피드백).** ① "Z를 누르고 있을 때 주변에 맞을 적이 없으면 레이저 차징 중인 것처럼" → 광선 위에 맞을 적이 없으면(피해 틱과 같은 기준 `GunnerLaserBeam.OnBeam`) 빔 대신 총구에 파란 차지(`mechanic/charge` — 기가팩 차지를 +150° 파랑), 적이 들어오면 start 프레임부터 빔. 판정은 그대로. ② "드론 총알은 1번 맞으면 바로 사라져야" → `DroneBulletPierce` = 1(원본 2·5층 3 — 의도적 편차). 직전 커밋(19d87c2 도형 캐시 안 지움)의 로그도 여기에: Codex 리뷰 — 캐시를 비우면 쓰는 중인 설치기 범위·엘리트 오라가 사라져서 지우지 않게(종류가 적고 정해져 있다).
- **2026-11-09 (90)** — **[나] 메카닉·살수 다시(사용자 "레이저가 중간에 뚝 끊기고 드론은 문서대로 안 돼 있다 — codex랑 의논해 레이저·설치·집중·칼날폭풍 다시", PlayMode 520/520).** Codex 합의. **레이저**: 조각 스프라이트(타일) → 선 하나(`GunnerBeamVfx`, LineRenderer 길이 방향 반복 — 레이저 몸통 텍스처 반복 설정 `wrapMode Repeat`)로 직선·곡선 끊김 없이, 켤 때 start·뗄 때 end 프레임, 끝 그림은 목표를 잡았을 때만, 맞은 적마다 작은 충격. 판정 코드(`GunnerLaserBeam`)에서 그림을 떼어 냄. 빔 머티리얼은 메카닉 키트 씬 연결 칸. **드론**: 문서의 '별도 에셋이 없으면 이걸로' 그림 = Projectiles Pack 4 `pj4_scrap_metal` 회색(사용자가 'vfx 파일 안에 있다'고 알려 줌) → 키 `mechanic/drone`(24px×2). 원본 그리기(:5351)의 빛 원·돌아가는 호·나타날 때/끝 페이드 옮김. **설치기**: 안테나 몸체는 우리가 그린 도트 그림(`Assets/Sprites/Pixel/mech_relay_body`, 가져오기 규칙 `Editor/PixelArtImporter`) 위에 plasma_ball 머리, 원본(:5322)의 공격 범위 타원(반투명·깜빡)과 링크 사거리 점선 원 — 예전 Unity엔 없었다. **살수**: 집중 어둡기 0.55→0.4, 칼날폭풍은 회전베기 그림(1.5)이 판정(2.4)보다 작아 판정 고리를 0.3초마다. 도트 도형(원·타원·점선·호)은 `Combat/DotShapes` 하나로(판정 고리·엘리트 오라도). ⚠ 전체 실행에서 `MageSkillTreeTests.GravityCollapse_DetonatesNearbyWells…`가 한 번 실패했다가 단독·전체 재실행에선 통과 — 타이밍에 따라 흔들리는 기존 테스트로 보임(확인 필요).
- **2026-11-09 (89)** — **[나] Codex 리뷰 반영(PlayMode 520/520 그림 설치 / 502+미설치 생략 18, 씬 검증 통과 둘 다).** ① 화염돌진 중 캐릭터를 바꾸거나 사냥을 벗어나면 돌진을 멈추고 장판도 안 깐다(`CancelDash`, 테스트 추가). ② 판정 고리 그림 캐시를 그림 4px 단위로 맞추고 32개 넘으면 비운다(차지에 따라 반경이 연속이라 늘어날 수 있었다). ③ 흰 점 그림은 `VfxDots.DotSprite` 하나로(내부 장판·화면 어둡게 판이 같이 씀). Codex가 짚은 '기본 흰 텍스처가 4×4보다 작을 수 있다'는 해당 없음(Unity 기본 흰 텍스처는 4×4).
- **2026-11-09 (88)** — **[나] 화면 도트 크기 통일 — 배율 2 (`feature/vfx`, PlayMode 519/519).** 사용자 "도트 크기가 다 같은 거지? 맞춰야 해" → 보고서상 0.3~13으로 제각각이었다. Codex와 1·2 비교 → 2(사용자 OK). `Core.DotScale`(=2) 기준: 땅·발판 타일 PPU 64(발판 1→2, `FigmaArtImporter` 규칙), 배경 3→2(+위 19px 테두리 숨김 `backgroundTopPx` — 풀밭이 지면보다 그림 33px 위), 포탈 1.5→2, 캐릭터 그림 0.5→0.75유닛(기준점 아래 1/3 — 발이 판정 원 바닥), 박쥐 0.37→0.5. **엘리트**: 그림은 도트 그대로·판정만 ×1.35, 원본 엘리트 보라 오라·금색 왕관(:4780)이 Unity에 빠져 있던 걸 옮김(`EnemyElite`). **이펙트 전부 배율 2**: 크기는 작은/큰 그림 고르기(중력 구체·대붕괴·레이저), 범위는 판정 고리 `RangeRing`(실행 중 도트 원, 화염 주황·중력 보라·임계 2차 흰색). `VfxPlayer.WholeScale`·`CollapseArtScale` 삭제, 도트 보고서는 이펙트 키마다 한 줄. 테스트 `DotScaleTests` 4개.
- **2026-11-09 (87)** — **[나] 마법사 수정안 다시(사용자 "codex랑 상의하면서 제대로 해", PlayMode 516/516, 씬 검증 통과).** Codex 합의안. **블랙홀 타격감**: 맞은 적마다 보라 충격(`directional_impact_003` violet, 바깥쪽으로)·맞혔을 때만 약한 흔들림(3px) / 중첩 때 구체 '쿵' 펄스 + 보라 반짝임 + "중첩 xN" 글씨(원본 `popDmg`(:2060) — `CombatEvents.PopupRequested` → `CombatHud`가 월드 위에 띄움, HUD 카메라는 `00_Persistent` 연결 칸) / 중력장 동안 보라 점이 가운데로 빨려 듦 / 대붕괴 적중 보라 충격(임계는 큰 것). 화면 전체 번쩍임은 과해서 뺌. **폭발 마법사**: 화상 불꽃(사용자가 그 전에 팩을 가져와 그림이 없었다) + 불씨 점. 바닥 불길은 장판(판정, 원본 자리·개수)과 그림을 나눔 — `PathFlame`이 지나간 바닥에 무작위 간격(0.16~0.3)으로 5종 모양·배율 1·2 불꽃을 지나가는 순서대로 점화(솟음)·사그라듦 + 가끔 연기. **X = 화염돌진**(의도적 편차 — 원본은 즉시 순간이동): 같은 도착점으로 0.2초 감속 돌진(위치 직접 지정, 무적은 시작부터), 출발 퍼프·몸 뒤 분사·불씨·잔상 2·도착 불꽃(`FireDashVfx`), 장판은 돌진 끝에. 그림 없는 점 입자 `VfxDots`(불씨·끌어당김·반짝임). 월드→화면 좌표는 `Px.PlaceAtWorld`로 합침(로비 건물 글씨와 같이).
- **2026-11-09 (86)** — **[나] 폭발 마법사 피드백 4건(사용자 실제 플레이).** ① "맞으면 적이 불타며 도트 피해" — 화상 피해는 원래 있었는데(원본 그대로) **안 보였다** → 불타는 동안 적 몸에 Pixel Fire 불꽃(`mage/burn`, 월드 배율 2) + 틱마다 주황 깜빡임(`EnemyHealth`). ② "공중에서 X 쓰면 불길이 남는 게 흉하다" → 발밑이 바닥·발판(0.12 이내)인 지점에만 불길 장판(의도적 편차 — 공중 지점의 장판 피해도 빠짐). ③ "불꽃이 너무 일정" → 큰·작은 불꽃 섞기, 시작 프레임·재생 속도(±25%)·좌우 뒤집기·옆 위치를 장판마다 흩음(`VfxPlayer.Skip` 추가). ④ "순간이동할 때 뒤에서 불을 뿜으며 날아가야" → 출발→도착 몸 높이에 혜성 그림 6조각(도착 쪽일수록 진하게, 0.3초에 흐려짐) — 순간이동 자체는 그대로. 테스트: 공중 불길 없음·위로 쓰면 출발 자리만, 화상 불꽃·틱 피해·꺼짐.
- **2026-11-09 (85)** — **[나] 대붕괴 폭발 그림 크기를 중첩 기준으로.** 사용자: "작은 블랙홀·큰 블랙홀 X 폭발 크기가 같은 거야?" — 판정 반경이 중첩당 0.18만 늘고 정수 반올림까지 겹쳐 거의 같았다(3차 4.5~6.0유닛, 중첩 2·3은 동일). 비교 그림(현재/구체×2/현재+중첩)을 보고 '2번 + 중첩 1·2·3은 더 작게'로 정함 → `MageSkillEffects.CollapseArtScale`: 중첩 1은 그 층 피해 범위보다 두 칸(1.5유닛) 작게 시작해 중첩마다 두 칸(3차 3.0·4.5·6.0·7.5·9.0유닛). 그림만, 피해 범위 그대로. 임계 큰 충격은 2차 고리 판정 지름 그대로.
- **2026-11-09 (84)** — **[나] 블랙홀(중력) 옛 그림 빼기 — 사용자 실제 플레이 후 피드백.** "블랙홀은 기존에 쓰이던 VFX는 안 쓰는 게 낫겠다" → 사용자 선택 '둘 다 빼기': (1) 중력 착탄의 보라 구체(10/25부터 쓰던 stylized_explosion_002) → 알갱이 고리 폭발(symmetrical_explosion_004를 보라로, +250° — 착탄 대체는 사용자가 Codex와 정하라고 해서 Codex가 d 추천), (2) 대붕괴의 원본 보라 원판·선 고리(`GravityBurstRing`) — 클래스·전용 수명 상수(`CollapseBurstLife`·`LifeStep`·`CriticalRingLife`)·테스트를 지웠다(의도적 편차 콜아웃, `docs/original-parity.md`). 대붕괴는 가시 충격 고리 + 임계 큰 충격만. 임계 겹침 테스트는 `MageVfxTests.CriticalCollapse_AddsBigShock`로 옮김. 에디터 처음 열면 빈 씬(Untitled)이 열려 파란 화면만 보였다 — `10_Lobby`를 열고 Play.
- **2026-11-08 (83)** — **[나] 세 캐릭터 VFX 일단 전부 적용 — 사용자 컨펌 대기 (`feature/vfx`, PlayMode 512/512 그림 설치 / 499+미설치 생략 13, 씬 검증 통과 둘 다).** 사용자 지시: 문서 다시 읽고 착탄 폭발·블랙홀 붕괴는 기가팩 폭발을 다양하게 적용해 어울리는 것 찾기, 모든 캐릭터 VFX 적용 후 컨펌. 사용자가 '적용이 안 됐다'고 한 건 에디터에서 main 폴더(`C:\dev\chrono-savior`)를 열어서였다(이펙트는 `chrono-savior_verify`에만). **마법사**: 화염탄 → 문서 예시의 혜성(`energy_blast_A_small_red`, 날아가는 방향으로 그림만 회전). 폭발 17종을 게임 배율로 비교(캡처) → 화염 = stylized_explosion_001, 중력 착탄 = stylized_002 violet 유지, 대붕괴 = symmetrical_impact_002 보라 파생, 임계 붕괴엔 symmetrical_impact_006 보라를 2차 고리 크기로 겹침(Codex 합의). **메카닉**: 레이저 = 총구·몸통(길이만큼 타일 — 가져오기 설정에 FullRect)·끝 그림, 1~2층 small·3~4층 large·5층 large×2. 드론 탄 = 에너지 펠렛. 설치기 위에 중계기 머리(plasma_ball blue). 링크·내부 장판 그림은 새 `GunnerFieldVfx`(Player에 놓임)로 떼어 냄 — 중계선 = 레이저 몸통 타일, 내부 = 푸른 반투명 메시 + 흰 점(예전엔 내부 그림이 없었다). **살수**: 화면 이름 '살수'(캐릭터 선택·로비). 새 `BladeVfx`(Player에 놓임) — 집중 = 배경만 어둡게(-50, 땅·적은 그대로 밝다)+하트비트, 궤적 = 원본 drawBladeTrail 그대로(**예전 Unity엔 궤적 그림이 없었다**), 4층 파열 = 섬광 + 스플래터 0.5유닛 간격, 칼날폭풍 = Slash Vol 2 업데이트 시트 17줄 회전베기 반복(시트의 불투명 갈색 바탕을 가져오기 도구가 뺀다) + 연기(사라질 때 투명). 선·메시 머티리얼은 씬 연결 칸(`Assets/Materials/VfxUnlit` — URP Sprite-Unlit, Codex 합의). `BladeCombat`은 읽기 전용 상태 + `TrailRipped` 알림만 내놓는다. 테스트 `MechanicAssassinVfxTests` 8개, 캡처 `CaptureUiPreview.RunMechanicAssassinVfx`. **컨펌 때 물을 것**: 차지 깜빡임(문서는 '차징 중 깜빡이다 최대면 멈춤', 지금은 2026-10-25 사용자 결정 '완충 순간 한 번'), 드론 몸체·중계기 몸체 그림은 팩에 없음, 레이저 start/end 애니는 아직(loop만).
- **2026-11-07 (82)** — **[나] Codex 리뷰 반영: 중력 차지 오라를 보라 파생 그림으로 (`feature/vfx`, PlayMode 504/504, 씬 검증 통과, 실세이브 md5 그대로).** Codex 리뷰(마법사 4커밋): 판정·수치 변화 없음·수명·정렬 통과, **단 보라 틴트(곱하기)가 노란 픽셀을 탁한 주황으로 만든다**(캡처로도 확인). 합의한 재색 규칙(틴트가 탁하면 가져오기 도구가 파생 PNG)대로 `VfxPackImporter`에 색상 회전(`HueShift`, 밝기·채도·투명도 유지) + 키 `mage/charge_large_violet`(노랑 +225°). `MageChargeVfx.AuraKey`(중력=보라 파생, 그 밖=노랑)·`AuraTint`(폭발만 주황). 다시 가져오기 36키. **팀원은 메뉴 'VFX 팩 가져오기'를 한 번 더 돌려야 중력 차지 오라가 보인다.**
- **2026-11-07 (81)** — **[나] VFX 3단계-3: 중력장 구체·착탄·대붕괴 폭발 — 마법사 이펙트 끝 (`feature/vfx`, PlayMode 504/504 그림 설치 / 497+미설치 생략 7, 씬 검증 통과 둘 다).** 중력장 그림 `GravityVortexVfx`를 `mage/gravity_orb_large`(암흑 구체) 반복으로 — 착탄 때 1배(투사체 크기)로 나타나 **배율 = 중첩 수**(1~5 정수)까지 부드럽게 커지고, 끝 0.5초 흐려짐, 정렬 -3(필드 효과, 캐릭터·불길 뒤). 끌어당기는 판정 반경과 그림 크기는 따로(Codex 합의 — 구체는 '핵', 늘 판정 지름보다 작다 — 테스트로 확인). 예전 그림(착탄 폭발 가운데 프레임 반복 + 빨려드는 톱니 크기)은 뺐다. `GravityImpactVfx`는 지우고 화염 폭발과 같은 `MageSkillEffects.ShowExplosion`(정수 배율, 정렬 4)으로 합침 — 대붕괴도 중력점마다 같은 보라 폭발을 붕괴 반경 크기로, 원본 고리(`GravityBurstRing`)는 그대로 위에. **발견**: 옛 `GravityImpactVfxTests`는 그림이 없으면 실패했다(b755c7a에서 그림을 git 밖으로 뺀 뒤 그림 없는 클론에서 깨질 상태) — 지우고 `MageVfxTests`에 '미설치로 생략' 검사로. 도트 보고서에 마법사 효과 8줄(전부 정수 — 화염탄 2~5·중력장 1~5·대붕괴 5~9 등), 캡처 도구는 `RunMageVfx` 하나로(옛 `RunGravityVfx` 삭제). 문서: 교체 지점·도트 기준·원본 대조·상태 소유권·크레딧.
- **2026-11-07 (80)** — **[나] VFX 3단계-2: 불길 장판 + 화염 폭발 그림 (`feature/vfx`, PlayMode 505/505).** 둘 다 예전엔 **그림이 아예 없었다**(판정·흔들림만). 불길: 장판마다 `mage/fire_trail`(32×48 × 2)을 되풀이, 밑동은 마법사 발 높이(장판 중심 − 0.28), 끝 0.3초 동안 흐려짐(`VfxPlayer.Alpha` — 수명은 장판이 든다). 정렬 -2(캐릭터 뒤 — 앞에 두면 0.75유닛 불꽃이 도착한 마법사를 가렸다, 캡처). 화염 폭발: `mage/fire_explosion` 한 번, 크기는 판정 지름에 가장 가까운 정수 배율(`VfxPlayer.WholeScale` — 탄 그림도 이걸로 합침, 3차 5배). 정렬 4. **CLAUDE.md 정렬 표를 실제 코드에 맞춰 고침**(표는 바닥 -1이라 적었지만 실제 땅은 -5·배경 -100) + 이번에 쓰는 값(-3 중력장·-2 불길·-1 차지 오라·4 폭발). 테스트 `Combat/MageVfxTests`(불꽃 정수 배율·발 높이·흐려짐·장판과 같이 사라짐 / 폭발 정수 배율·한 번 재생) + `VfxTests`(정수 배율·투명도 곱).
- **2026-11-07 (79)** — **[나] VFX 3단계-1: 마법사 차지 오라 + 갈래별 탄 그림 (`feature/vfx`, PlayMode 501/501, 씬 검증 통과).** Codex 합의(차지 담당은 기존 컴포넌트를 `MageChargeVfx`로 이름만 바꿔 넓힘 — GUID 유지라 씬 연결 그대로, 탄 그림은 정수 배율, 커밋은 차지+탄 / 불길+화염 폭발 / 중력 셋으로). 차지하는 동안 몸 중심에 `mage/charge_large`(×1, 크기 고정)가 돌고 갈래마다 색(없음 그대로·폭발 주황·중력 보라 틴트). **몸 뒤**(몸 정렬 −1, 잔상 자리) — 앞에 두면 가운데 빛이 얼굴을 가렸다(캡처). 탄: 폭발 갈래 `mage/fire_projectile`(plasma_ball red — 문서의 화염탄 그림은 무료판에 없어 대체), 중력 갈래 `mage/gravity_orb_small`, 배율은 판정 폭에 가장 가까운 정수(화염 2~5·중력 1~2), 판정 상자 그대로, 0차 탄·그림 없는 클론은 예전 원. 테스트 4개(오라 차지 중에만·월드 배율 1·갈래 색 / 정수 배율 / 탄 그림·판정 불변 — 그림 없으면 생략). 캡처 도구 `CaptureUiPreview.RunMageVfx`.
- **2026-11-07 (78)** — **[나] 공개 저장소에 있던 라이선스 이펙트 그림을 뺐다 (`feature/vfx`, PlayMode 497/497).** 2026-10-25부터 `Assets/Resources/Art/Figma/Vfx/`에 기가팩 중력 착탄 10장(+meta)과 Frostwindz 베기 9장(+meta)·약관 글이 커밋돼 있었다(공개 저장소 — unTied 약관 '내용물 공개 배포 금지'). 사용자 결정 '저장소에서 빼기만'(옛 커밋 기록엔 남는다 — 완전히 없애려면 저장소 비공개). `GravityImpactVfx`는 같은 그림을 키 `mage/gravity_explosion`으로, `BladeSlashVfx`는 씬 연결 대신 키 `assassin/slash_1~3`(Slash Vol 2 무속성 3종을 휘두를 때마다 번갈아 — 팀원 문서대로)으로. 씬(`20_Combat`)의 옛 프레임 연결 줄 삭제, 씬 검증·도트 보고서·실제 씬 테스트를 키 방식으로. 남은 외부 파일: Kenney 효과음(CC0)·DNF 비트비트 글꼴(고지 포함 번들 허용) — 문제 없음.
- **2026-11-07 (77)** — **[나] VFX 2단계 Codex 리뷰 반영 (PlayMode 497/497).** 가져오기 도구: 팩 이름에 맞는 zip이 정확히 하나일 때만·깨진 zip은 오류로, zip 안 경로는 구분자·대소문자 정규화, 시트는 줄 번호(위에서 0부터)·기대 프레임 수를 확인, **목록 전부를 먼저 읽고 검증한 뒤에만 쓴다**(하나라도 문제면 아무 키도 안 바꾼다). 재생기는 빈 프레임이면 곧바로 사라진다. 설치 검사는 모든 프레임의 가져오기 설정·크기를 본다. 테스트가 만든 텍스처 정리.
- **2026-11-07 (76)** — **[나] VFX 2단계: 가져오기 도구·키·재생기 (`feature/vfx`, PlayMode 496/496).** `Editor/VfxPackImporter`(쓰는 프레임 목록 = 원본, 원본 zip 폴더에서 그 프레임만 `Assets/Resources/Vfx/<키>/frame_000…`에 풀고 시트는 칸으로 자른다, 없거나 빈 원본은 오류로) + `VfxImportSettings`(Point·무압축·밉맵 없음·PPU 128), 실행 쪽 `Combat/VfxKeys`(키 상수 — 목록이 이걸 써서 어긋나면 컴파일 에러)·`VfxFrames.Get`(이름순·캐시, 없으면 빈 배열)·`VfxPlayer`(단순 재생기, 런 오브젝트). 지금 378프레임(그림은 git 밖). **그림 설치/미설치 둘 다 확인**: 설치 496/496, 폴더를 빼고 495 통과 + 1 '미설치로 생략'(Inconclusive), 씬 검증 통과. 테스트 `VfxTests` 5개, 생성 담당 목록에 `VfxPlayer`. 알게 된 것: 레이저 토막은 세로 그림(16×64)이라 돌려 써야 한다.
- **2026-11-07 (75)** — **[나] 새 스프린트 'VFX 적용 + 도트 재작업' 시작 (`feature/vfx`, 문서만).** 사용자가 팀원 문서 '이펙트와 연출'과 팩 6개(기가팩 무료판·투사체 팩4·Slash vol2·Pixel Fire)를 줌. 결정: 세 캐릭터만(히어로 제외), 섬영 화면 이름 '살수', **그림은 git 밖**(공개 저장소 — unTied 약관 재배포 금지). Codex 합의: 그림은 키로 불러오기(GUID 참조 안 함), 쓰는 프레임 목록은 코드(가져오기 도구), 없으면 임시 그림. 구조 정리 HANDOFF는 `docs/sprints/07-structure-cleanup.md`로 보관, 새 `HANDOFF.md`, `docs/vfx-credits.md`, `.gitignore`.
- **2026-11-08 (86)** — **[팀원] 로비 배경 2배로 재확정 + 건물이 땅에 떠 보이던 것 + "F/↑" 안내 위치 조정 (`labo2`, `LobbyWorld.cs`).**
  세 가지를 한 번에 — ① 사용자와 상의 끝에 **배경을 다시 2배(1280×720)로**(원본 640×360은 화면보다 작아서 (85)로 구버전 배경 fallback까지
  없어진 뒤로는 그냥 빈 화면이 보였다) — 땅 타일(배율 2)과는 도트가 맞고 건물(1)·캐릭터(1.33)보단 점이 굵어지는 트레이드오프는 사용자 확인·동의함.
  ② **"건물이 땅에 안 붙어있다"** — 건물 PNG 4장을 실측해보니 128×128 캔버스 밑에 투명 여백이 6~7px씩 있어서(그림마다 다름), 그림 테두리
  기준으로 반 칸만 올리면 실제 보이는 건물 밑동이 땅보다 살짝 떠 보였다. `Building`에 `BottomPadPx`(건물별 실측값: 환생6·가챠7·훈련소6·던전6)를
  추가해서 그만큼 더 내렸다 — 이제 보이는 밑동이 `GroundY`에 닿는다. ③ **"F / ↑" 안내가 너무 높아 가독성이 떨어진다"** — `DoorFromTop`을
  102(그림 중간쯤, 문 흉내)에서 **118**(바닥에서 10px 위)로 내렸다. 건물마다 문 위치가 달라 "문"에 맞추는 걸 포기하고, 아예 바닥 타일 가까이로
  통일해서 어느 건물이든 땅 쪽에 또렷하게 뜨게 했다. **Unity 미검증** — 세 가지 다 열어서 확인 필요.
- **2026-11-08 (85)** — **[팀원] 로비에 숨어 있던 '구버전 배경'(전투 숲 배경 배율 3) 제거 (`labo2`, `StageVisuals.cs`·`10_Lobby.unity`).**
  nameless 팀원이 "원래 640×360에서 만들고 배율하면 전부 커져야 하는데 배경만 커진다, 카메라 때문인 것 같다"고 지적 — 실제 원인은 카메라가
  아니라 **로비가 전투와 같은 `StageVisuals`·`StageArtSet`(숲 그림 묶음)을 땅·발판 타일 재사용 때문에 그대로 쓰고 있었는데, 그 묶음의
  `BuildBackground()`가 배경(전투 숲 그림, 배율 3)까지 같이 깔아버렸던 것**이었다 — `LobbyWorld`가 만드는 진짜 로비 배경(-99~-97)보다
  한 칸 더 뒤(-100)에 숨어 있어서 안 보이다가, 로비 배경을 화면보다 작은 원본 640×360으로 줄인 뒤로 그 틈 사이로 비쳐 보였던 것(사용자가
  "만약 3으로 되어있는게 있다면 그거 구버전 배경이니까 지워야" — 정확히 그거였음). **고침**: `StageVisuals`에 `includeBackground`(기본
  켜짐=전투와 동일) 직렬화 칸을 추가, 배경이 없어도 땅·발판은 그대로 깔리게 유효성 검사도 분리. `10_Lobby.unity`의 `StageVisuals` 컴포넌트에만
  `includeBackground: 0`을 추가해서 로비의 묶음 배경 생성을 껐다(`20_Combat.unity`는 필드가 없으면 코드 기본값 true를 그대로 쓰므로 안 건드림).
  ⚠️ **부작용**: 이제 로비 배경이 화면을 다 못 덮으면(지금 원본 640×360이라 그럴 가능성 있음, (80) 참고) 뒤에 비치던 숲 그림이 없어져서
  그냥 빈 화면(카메라 배경색)이 보일 것이다 — 로비 배경 크기를 화면에 맞게 키우는 작업이 이제 더 필요해졌다는 뜻. **Unity 미검증.**
- **2026-11-08 (84)** — **[팀원] 땅 타일 비교용으로 팀원 원본 그림 32×32(왼쪽 위 그대로 자름)도 올림 (`labo2`).** (83)의 생성 버전과 비교해보겠다는
  요청 — 색·패턴 다 손 안 대고 원본 192×64에서 **왼쪽 위 32×32(x0~31,y0~31)를 그대로** 잘라서 `ground_top`·`ground_dirt`(둘 다 같은 crop)로
  덮어썼다. 미리 보니(미리보기 이미지 같이 올림) 32px마다 세로 이음매가 살짝 보이고, 가로줄(원본 안 구분선)도 일정 간격으로 반복된다 — (83) 생성
  버전보다 이음새가 더 티 날 수 있음, 그래서 비교해보라고 보냄. **아직 어느 쪽으로 최종 결정했는지는 안 적음 — 팀 비교 후 다시 알려줄 것.**
- **2026-11-07 (83)** — **[팀원] 땅 타일을 32×32 직접 생성 벽돌로 교체 (`labo2`, 사용자가 올린 레퍼런스 목업 "이런 느낌" 요청).** (82)에서 원본
  타일셋을 64×64로 잘라 썼는데 땅 두께가 2배(1.5→3유닛)로 커지는 부작용이 있었고, 사용자가 팀 쪽 레퍼런스(캐릭터+사당 건물+벽돌 바닥 목업)를 보여주며
  "32×32에 이 느낌으로" 요청 — 원본 타일셋에서 뽑은 색 4개(벽돌면 `#657392`·그림자면 `#424c6e`·밝은 면`#92a1b9`·줄눈 `#2a2f4e`)로 러닝본드
  벽돌을 **코드로 새로 생성**해서 32×32에 맞췄다(16×8px 벽돌 2×4칸, 격자 자체가 수학적으로 딱 맞물리는 구조라 가로·세로 전부 이음새 없이 반복됨).
  `ground_top`·`ground_dirt`에 각각 다른 난수 시드를 써서 줄마다 살짝 다른 벽돌 배치(완전 똑같이 복붙된 느낌 방지). **32×32·PPU 64(기존 그대로)라
  땅 두께가 원래의 1.5유닛으로 되돌아왔다** — (82)의 두께 문제 자동 해결. ⚠️ 이건 팀원이 준 원본 그림 그대로가 아니라 **같은 색으로 제가 새로 그린
  패턴**이다 — 원본 그림의 디테일(개별 벽돌 질감 등)과는 다를 수 있음, 팀이 보고 원본 그대로를 더 원하면 다시 바꿀 것. **Unity 미검증.**
- **2026-11-06 (82)** — **[팀원] 땅 타일 벽돌 그림을 64×64로 다시 자름 (`labo2`, 팀 지적 "이음새 조잡해 보인다" → 팀 결정 "64×64로 잘라쓰라").**
  (81)에서 192×64 원본을 위/아래 32px씩 반으로 잘라 top/dirt로 썼더니, 원본 안에 있던 가로 구분선이 딱 그 자르는 위치(세로 중간)에 걸려서
  이어 붙였을 때 두꺼운 가로줄(이음새)로 도드라져 보였다 — 세로를 반으로 가른 게 원인. **이번엔 원본 높이(64px)를 그대로 살려서 가로만
  64px씩 잘랐다**(192÷64=3칸 중 첫 번째, x=0~63) — 그 구분선이 그림 안쪽에 온전히 들어가서 타일마다 같은 위치에 일정하게 반복되니 이음새가
  아니라 벽돌 줄 구분처럼 자연스럽게 보일 것으로 예상. **top·dirt 둘 다 같은 64×64 그림**을 썼다(원본에 잔디 같은 "윗줄 전용" 변형이 따로
  없어서 — 구분이 필요하면 192px 중 다른 1/3 조각을 dirt에 써서 살짝 다르게 할 수도 있음, 지금은 동일). ⚠️ **크기 변화 주의**: `ground_` 접두사라
  PPU는 그대로 64로 자동 적용되는데, 그림이 32×32→64×64로 **두 배 커져서** 타일 한 칸이 0.5유닛→**1유닛**으로 커졌다 — `StageVisuals.GroundRows`
  (3줄) 그대로면 땅 두께가 1.5유닛→**3유닛**으로 두 배 두꺼워진다. 코드는 안 건드렸으니 실제로 두꺼워 보이면: ① PPU를 128로(그림 쪽 설정, 두께는
  전과 같아지고 도트 배율도 1로 더 또렷해짐) ② `GroundRows`를 줄이기(코드 변경) 중 하나로 팀 결정 필요 — 일단 그림만 바꾸고 보고하는 걸로 둠.
- **2026-11-06 (81)** — **[팀원] 땅 타일을 팀원이 준 벽돌 타일셋으로 교체 (`labo2`, `Assets/Resources/Art/Figma/Stage1/ground_top.png`·`ground_dirt.png`).**
  팀원이 올려준 벽돌 느낌 타일셋(192×64px, 자리표시 색: 어두운 남색 벽돌)을 세로로 반(위 32px="top"·아래 32px="dirt")으로 잘라서
  **기존 파일을 그대로 덮어썼다** — `docs/asset-swap-points.md`의 "교체 = 그림 파일만 바꾸고 코드는 안 고친다" 규칙 그대로, `StageVisuals`·
  `TileStrip` 코드는 전혀 안 건드렸다. 이 두 파일은 전투(`20_Combat`)·로비(`10_Lobby`) **둘 다 같은 `StageArtSet`(`StageArt_Forest`)의
  `groundTop`/`groundDirt`를 가리키므로 한 번에 같이 바뀐다. 세로 32px는 기존 32×32 타일과 높이가 같아서(PPU 64 그대로, `ground_` 접두사라
  `FigmaArtImporter`가 자동으로 64 PPU 적용) **땅 두께(0.5유닛×3줄=1.5유닛)는 전과 똑같다** — 다만 가로는 192px(기존 32px의 6배)라서
  한 번 반복되는 폭이 넓어져 이음매가 덜 자주 보인다. **가로로 정확히 이어 붙는(seamless) 그림인지는 확인 못 했다** — 벽돌 줄이 불규칙한
  러닝본드라 32/64/96 등 어느 배수로 잘라도 픽셀 단위로 딱 맞물리는 반복 주기는 못 찾았음(그래서 가장 넓은 192px 통째로 썼다, 잘릴 때 생기는
  어색함을 최소화). **Unity 미검증** — 열어서 이음매·색감 확인 필요.
- **2026-11-06 (80)** — **[팀원] 로비 배경을 원본 640×360(배율 1)로 되돌림 (`labo2`, 팀 요청 "640×360로 해보라").** 바로 위 (79)에서 2배(1280×720)로
  줄였는데, 팀이 원본 그대로 써보라고 해서 되돌렸다. **주의**: 원본 640×360(=5×2.8125유닛)은 로비 화면(`StageArtConfig`: 7.5×4.22유닛)보다
  **작다** — 가장자리(좌우 약 1.25유닛, 위아래 약 0.7유닛)에 배경 그림이 없는 빈 틈이 생길 걸로 예상되고, 그 틈엔 `StageVisuals`가 재사용하는
  전투 숲 배경(-100, 로비 StageArtSet의 `ground`가 가리키는 묶음)이 뒤에 깔려 있어서 비쳐 보일 것이다. 배경 위치도 "화면보다 큰 그림" 전제의
  "바닥보다 2유닛 아래부터" 공식을 버리고 카메라 중심(`FieldBounds.GroundY + StageArtConfig.CameraYOffset`)에 맞춰 가운데로 두는 걸로 바꿨다.
  **Unity에서 실제로 틈이 보이는지 확인 필요** — 보이면 팀 쪽에 "화면보다 작아서 가장자리가 빈다"고 알리고 다시 키울지 결정할 것.
- **2026-11-06 (79)** — **[팀원] 로비 배경 캔버스 2배로 축소 (`labo2`, 팀 지적 "작업환경을 크게 잡은 거 아니냐").** (77)에서 배경을 **3배**(640×360→1920×1080)로
  올린 게 과했다 — 그 3배는 전투 배경(`StageArtConfig.BackgroundScale`)을 그대로 베낀 값인데, 전투는 **카메라가 가로로 훑고 지나가서** 양옆 여유가 필요해 3배를
  쓴 것이다. **로비 카메라는 한자리에 고정**(`EnterLobby`, `CameraFollow2D.Track(..., snap:true)`, 가로·세로 다 안 움직임)이라 그 여유가 필요 없는데, 3배를 그대로
  가져다 써서 그림이 실제로 덮어야 하는 화면(7.5×4.22유닛)보다 **가로·세로 다 2배 크게**(15×8.44유닛) 잡혀 있었다 — 팀이 짚은 "작업환경(그림이 덮는 화면 범위)을
  크게 잡았다"가 바로 이것. **2배**(640×360→1280×720, 10×5.625유닛)로 줄였다 — 화면보다 가로 1.25·세로 0.37~1.04유닛만 남는 선에서, 그러면서도 화면보다
  작아지면(1배) 가장자리가 비니 "화면을 덮는 가장 작은 정수 배율"로 골랐다(정수라야 도트가 고르다, `pixel-standard.md` 1절). 화면에 보이는 크기 자체는 전과
  같다(카메라가 고정이라 캔버스가 커도 작아도 화면엔 그 안쪽 일부만 보였을 뿐) — 바뀐 건 쓸데없이 크게 잡혔던 그림 해상도/캔버스 크기뿐. `LobbyWorld.cs` 주석도
  이유를 적어 갱신. **Unity 미검증** — 열어서 다시 확인 필요.
- **2026-11-06 (78)** — **[팀원] 규칙으로 정함: 같은 씬 그림은 PPU 통일·Scale 1 (`labo2`, `docs/pixel-standard.md` 5절).**
  바로 위 (77)에서 고친 걸 일반 규칙으로 적었다 — **같은 씬에 올라가는 그림은 PPU를 맞추고(월드 128), Transform·SpriteRenderer 배율은
  1로 둔다. 화면 크기가 달라야 하면 그림 쪽 해상도를 조절한다, Scale로 조정하지 않는다.** ⚠️ 1스테이지 `StageArt_Forest`(배경 배율 3·포탈
  배율 1.5·`ground_*` PPU 64)는 이 규칙 이전 값이라 이번엔 안 건드렸다 — 소급 적용 여부는 팀장 확인 필요.
- **2026-11-06 (77)** — **[팀원] 로비 그림 7장 규격 통일 (`labo2`, 팀 지적 반영).** 건물(UI 캔버스·100 PPU)과 배경(Transform 배율 3)이 서로 다른
  규격이었던 걸 전부 `SpriteRenderer`·128 PPU·**배율 1**로 통일 — 건물 그림을 `Art/Figma/UI/Lobby/`(UI)에서 `Art/Figma/Lobby/`(월드, 128 PPU)로
  옮기고 `PxArt`/UI 캔버스 대신 `Resources.Load`+`SpriteRenderer`로(가운데 피벗, `FieldBounds.GroundY + 0.5`). 배경 3장은 원본 640×360을
  **점 보간으로 1920×1080(3배 픽셀)**으로 미리 늘려서 Transform 배율 없이 128 PPU·배율 1로 화면을 덮게 했다 — 전과 화면에 보이는 크기는 같다(배율 3 →
  그림 자체가 3배 커진 것뿐), 다만 이제 `도트 배율 = 128 × 1 ÷ 128 = 1`로 정수·전체 그림 공통(`pixel-standard.md` 2절 표와 같은 계산).
  ⚠️ `Assets/Resources/Art/Figma/UI/Lobby/`(건물 그림 4장, 옛 위치)는 이제 안 쓴다 — Unity 밖이라 못 지웠음, 누가 폴더째 지워줄 것.
- **2026-11-06 (76)** — **[팀원] 로비 배경 그림 3겹 적용 (`labo2`).** 사용자가 올린 그림(하늘+구름 · 먼 산 · 가까운 산+숲, 640×360)을
  `Assets/Resources/Art/Figma/Lobby/`에 `bg_sky`·`bg_mountains_far`·`bg_mountains_near`로 넣고, `LobbyWorld.BuildBackground()`를 새로 만들어
  `StageVisuals`와 같은 배율(정수 3배, 128 PPU)로 겹쳐 깐다 — 로비 카메라는 고정이라(`EnterLobby`) 시차 계산 없이 한 번만 세운다.
  순서는 배경(-100, `StageVisuals`가 재사용하던 전투 숲 그림) 위 · 건물(-50) 아래로 -99/-98/-97. **3.5(에셋 교체 경계)의 `StageArtSet` 패턴은
  안 썼다** — 그 틀은 카메라가 움직이는 스테이지의 시차 배경 한 장짜리 구조라, 안 움직이는 로비에 3겹을 끼워 넣기엔 안 맞는다고 판단(팀장 확인 필요).
  산 밑동과 바닥 높이를 맞출 수평선 좌표가 없어 넉넉히 덮기만 했다(바닥보다 2유닛 아래부터). **Unity 미검증**(임포트·PlayMode) — 열어서 확인 필요.
- **2026-11-06 (75)** — **[팀원] 로비 건물 4종 그림 적용 (`labo2`).** 사용자가 올린 로비 장소 그림(환생=우주 성당 · 가챠=수정 분수 · 훈련소=과녁 사격장 · 던전=해골 게이트,
  128×128·128 PPU)을 `Assets/Resources/Art/Figma/UI/Lobby/`에 넣고 `LobbyWorld.Buildings`가 가리키게 바꿨다 — 틀+아이콘 자리표시(`BuildBuilding`의 9-슬라이스 프레임 + 아이콘
  오버레이)를 그림 한 장으로 교체. 건물 크기가 자리표시(96×104, 캐릭터 1.6배)보다 커졌다(128×128, 캐릭터 2배) — 줄여서 그리면 픽셀 밀도가 캐릭터·배경과 어긋나서
  (중력법사 스킬이펙트와 같은 문제) 원본 해상도 그대로 뒀다. 이름·"F / ↑" 글씨 자리는 96×104 비율을 128×128에 맞춰 옮겼을 뿐이라 그림마다 문 위치가 달라 완전히
  들어맞진 않을 수 있음. `docs/asset-swap-points.md` UI 표에 `Lobby/building_*` 4칸 추가 필요(팀원이 다음에 — 지금 급히 올리는 중).
  ⚠️ **main에서 커밋 안 하고 브랜치 스위치 → 자동 스태시 → 복원했는데 스태시가 비어 있던 사고가 있었다** — 원인 불명(pop 충돌 때 드랍된 듯), 팀원 세션이
  자체 작업 공간에 들고 있던 사본으로 복구해서 `labo2`(main 최신 기준 새 브랜치)에 다시 올림. **커밋 전엔 브랜치 스위치하지 말 것.**
- **2026-11-07 (74)** — **[나] 최종 점검 Codex 마지막 확인 반영 (PlayMode 491/491).** 굴린 피해(`DamageCalculator.Roll`)를 받는 건 적(`Enemy` 태그 → `EnemyHealth`)뿐임을 호출부 10곳 전부 확인(메카닉은 `GunnerTargets`의 태그 검사·`EnemyHealth.Active`) — `IDamageable.TakeDamageWithKnockback`의 '실제로 준 피해' 계약과 기본 구현의 한계를 주석에 명시. 테스트 네임스페이스 검사를 중괄호 깊이로(네임스페이스가 닫힌 뒤 선언된 형식도 잡는다).
- **2026-11-07 (73)** — **[나] 최종 점검 2차 — 원본과 다른 점 정리 (`feature/responsibility-split`, PlayMode 491/491).** 사용자가 원본 편차 결정을 맡김("코덱스랑 상의해서 합리적인 방향으로") — Codex xhigh와 원본 코드를 대조해 정했다. **원본대로 고친 것**(구조 정리 전부터 있던 것): 스폰 보호 중 행동 부품 갱신(궁수가 쏘던 것)·멈춘 시간 중 접촉 피해·히트스톱 중 누른 공격 키(누른 순간만 버림)·죽은 적에 탄 소모·몹/보스/성소 체력·공격 반올림·피해 두 번 반올림(이제 맞는 쪽에서 한 번, `IDamageable.TakeDamageWithKnockback`이 실제로 준 피해를 돌려줘 흡혈이 원본처럼)·처치 보상 반올림(.5 위로, `Core/JsMath`)·순간이동 때 아래 통과 해제. **그대로 둔 것**(`docs/original-parity.md` 8-1 '남은 것'): 땅에서 칼날폭풍 선입력, 폭풍 뒤 관성, 박쥐 x 동일 순간, 쓰지 않는 공개 메서드 8개(일괄 삭제 보류). 재확인 지적도 반영: 미룬 사냥 종료를 완료 알림보다 먼저, `SourceScan` 한계 명시, `timeScale %=`, 테스트 구독 해제, 네임스페이스 검사 강화(모든 선언이 그 이름·그 앞에 형식 없음), 에셋 문서 모순 정정. 테스트 3개 추가(`EnemyStoppedTimeTests` 2·`Damage_IsRoundedOnceAtTheEnd_AndAtLeastOne`).
- **2026-11-07 (72)** — **[나] 최종 점검(사용자 요청 — 1~5단계 전체를 Codex xhigh로 철저히) 1차 반영 (`feature/responsibility-split`, PlayMode 488/488).** 점검: 기계 점검(지운 이름 흔적·문서 경로·cref·구독 대칭·정적 상태·프로필 별칭 쓰기·meta·씬의 스크립트 참조·TODO·테스트 격리·쓰지 않는 공개 메서드) + 실행 점검(테스트·경고 0·씬 검증·캡처 21장 중 19장 기준과 동일, 나머지 2장은 뽑기 난수 확인) + Codex xhigh 영역별 5패스(현재 소스 전체를 붙여 각각 새 세션).
  고친 것(구조 정리 범위): ① 전환 마무리 중(이전 월드 내리는 동안) 들어온 사냥 종료를 버리지 않고 잠금이 풀린 뒤 적용 ② `GameState.Changed` 구독자 하나가 던져도 나머지·전환이 계속 ③ 날짜는 사냥에 들어간 뒤에만 써서 실패 롤백의 `doomDays` 직접 복원 제거 ④ `BladeSlashVfx`가 `BladeCombat`의 비공개 필드를 리플렉션으로 읽던 것을 공개 속성 `SpinCooldownLeft`로 ⑤ 에디터 도구 `BuildEnemyData`가 바꾼 그림 칸(`sprite`·`visualHeight`)을 덮어쓰던 것 — 새로 만들 때만 채우고, 프리팹이 없으면 아무것도 안 쓰고 멈춤 ⑥ 소스 검사 4종을 공용 `SourceScan.CodeOnly`(주석·문자열 제거, 여러 줄 호출도)로 — 제네릭 `Instantiate<T>`·`timeScale +=`·`Resources.FindObjectsOfTypeAll`도 잡는다, 모든 테스트 파일이 세이브 안전장치 네임스페이스에 있는지 검사 추가 ⑦ 테스트 격리(`HitFeel.Reset`), 보스 필드 진입 때 지워진 몹의 데이터 기억 정리, 효과음 음높이가 전투 난수를 쓰지 않게, 검증기·보고서의 빈 몬스터 목록 처리 ⑧ 낡은 주석(지운 `BuildPartAScene`·없는 cref·`IVulnerable`·`EnemyHealth`·`GameState` 계약·`RunEndReason.BossDead`)과 문서(`original-parity`의 옛 IMGUI·`RunController`, `worksplit` 옛 이름 대응표, `CLAUDE.md` 없는 폴더, `state-ownership` 빠진 정적 상태, `asset-swap-points` 빠진 교체 조건(궁수 화살·HUD 색 칸·진행도·베기 상수·드루이드 칸), `pixel-standard` 캐릭터 피벗 예외, HANDOFF 상단 표). 테스트 3개 추가.
  **사용자 결정 대기**: 점검에서 나온 원본과 다른 점(구조 정리 전부터 있던 것) — 다음 로그.
- **2026-11-07 (71)** — **[나] 정리 순서 5(책임별 분리) 완료 — Codex xhigh 종합 리뷰 '통과 — 병합 가능'**(PlayMode 485/485, 씬 검증 통과, UI 캡처 기준과 동일, 진짜 세이브 그대로). `HANDOFF.md` 5 ✅, `CLAUDE.md`·지금 상태 갱신.
- **2026-11-07 (70)** — **[나] 5단계 재확인 반영 (`feature/responsibility-split`, PlayMode 485/485, 건너뛴 것 0).** Codex 재확인이 짚은 테스트 격리 하나: `CombatMinimapViewTests`가 전역 월드 등록(`WorldView.Reset`)을 지우고 안 되돌렸다 → 지우지 않고, 전투 씬이 떠 있으면 그 경우만 건너뛰게(`Assume`).
- **2026-11-06 (69)** — **[나] 5단계 종합 리뷰(Codex xhigh) 반영 (`feature/responsibility-split`, PlayMode 485/485).** 리뷰 결과 '병합 보류' — 고친 것: ① 새 테스트 격리(시드를 고정하는 두 테스트가 `Random.state`·무대를 되돌리고 `try/finally`로 정리, 보스·성소 테스트는 씬째 내려가는 정리 경로를 주석으로) ② `DefinedApis`에 `EnemySetup.Apply` ③ 상태 표의 처치 보상 요청자를 `EnemyRewards`로 ④ HANDOFF '전부 정적' 문구에 미니맵(HUD 소유 인스턴스) 예외 ⑤ 스포너가 임시 도형 그림을 정식 그림이 없을 때만 구하고, 몹↔데이터 기억은 보상·구슬 뒤에 지운다(옮기기 전 순서) ⑥ `CombatHud.MinimapLineCount`가 만들기 전엔 0(예전 동작). 미니맵 움직임 테스트 `CombatMinimapViewTests`(포탈 점·몹 점 수·무대 바뀌면 다시 그리기·전투 씬 없으면 몹 점 지우기) 추가.
- **2026-11-06 (68)** — **[나] 5-5: `BladeCombat`은 나누지 않고 구역 정리 (`feature/responsibility-split`, PlayMode 483/483).** 메서드↔필드 의존 표(필드 77·메서드 35)로 Codex와 판정 — 집중·칼날폭풍 묶음은 보이지만 이동기·물리·회전베기·속도 배수·잡은 적 건너뛰기를 같이 써서, 클래스로 나누면 넘겨 주는 값만 는다(다른 캐릭터도 키트 하나 = 컴포넌트 하나). 그래서 **파일 안을 공통·집중·칼날폭풍 구역으로 재배치**(코드 줄 집합은 그대로 — 비교 스크립트로 0줄 차이 확인, 이름도 그대로라 리플렉션 테스트 무관)하고 클래스 주석에 지도. 낡은 '스킬트리 로비 UI 없음' 문단은 각성 화면을 가리키게 정정. 빠져 있던 수명 테스트 `BladeSkillTreeTests.ResetForRun_ClearsFocusAndStormState` 추가. 씬 검증 통과.
- **2026-11-06 (67)** — **[나] 5-4: 전투 HUD 미니맵을 `CombatMinimapView`로 (`feature/responsibility-split`, PlayMode 482/482).** 미니맵(땅·발판 선, 플레이어·몹·포탈 점, 무대가 바뀌면 다시 그리기, 0.15초마다 몹 위치 읽기)을 HUD가 만들어 소유하는 일반 클래스로(`CombatHud` 471→386줄). 포탈 점 자리(실제 포탈·캡처용 고정 자리·없음)는 HUD가 정해 넘긴다. **UI 캡처를 기준(`docs/baseline-2026-11-06/ui`)과 비교 — 전투 HUD 4장 모두 픽셀까지 같다**(다른 건 뽑기 난수로 매번 달라지는 각성·유물개방뿐). 씬 검증 통과.
- **2026-11-06 (66)** — **[나] 5-3: 스폰 자리 고르기를 `EnemySpawnPlacement`로 (`feature/responsibility-split`).** 원본 스폰 지점 21곳 중 고르고 흔들기 + 같은 웨이브 간격 검사(정적, 간격·재시도·몸 반지름은 스포너의 씬 설정을 넘긴다). `EnemySpawner` 496→420줄 — 이제 웨이브·보스전 부하·성소·보스 등장 타이밍과 처치 연결·구슬만. 배치는 기존 `EnemySpawnAndMoveTests`(필드 안·발판 착지 높이)에 같은 층 간격 테스트 `Placement_KeepsSpacingOnlyWithinTheSameLayer` 추가. PlayMode 482/482, 씬 검증 통과.
- **2026-11-06 (65)** — **[나] 5-1·5-2 Codex 리뷰 '통과' + 난수 순서 테스트 (`feature/responsibility-split`, PlayMode 481/481).** 권고대로 `RegionScalingAndRewardsTests.SetupAndRewards_UseRandomInTheSameOrder` — 같은 시드에서 몹 설정(엘리트→레벨→속도)과 처치 보상(골드 확률→양)이 옮기기 전 순서로 난수를 쓰는지.
- **2026-11-06 (64)** — **[나] 5-2: 처치 보상을 `EnemyRewards`로 (`feature/responsibility-split`).** 일반 몹(통계·런 집계·지역 토벌·EXP/골드·연쇄·업적)과 보스(보상·정복) 보상을 정적 클래스로(`EnemySpawner` 562→496줄). 스포너는 처치 이벤트를 듣고 몹↔데이터를 넘기며, 경험치 구슬(생성)과 보스 격파 알림은 그대로 갖는다. 난수 순서(골드 드랍 확률→양) 그대로. `DefinedApis` 목록에 분리한 공개 메서드. 보스 보상 금액·정복을 지키는 특성 테스트 `RegionScalingAndRewardsTests.BossKill_GrantsScaledFixedRewards_AndConquersTheRegion`(일반 처치 보상은 같은 파일의 기존 테스트가 덮는다). PlayMode 480/480, 씬 검증 통과.
- **2026-11-06 (63)** — **[나] 5-1: 몹 개체 설정을 `EnemySetup`으로 (`feature/responsibility-split`, PlayMode 479/479).** 데이터로 몹 한 마리를 완성하는 일(엘리트 승격·지역/회귀 장벽 스탯·레벨·그림·크기·종류별 값, 보스·성소 스탯과 크기)을 정적 클래스로 떼어 냈다(`EnemySpawner` 763→562줄). 스포너는 언제·어디·무엇을 세울지, 처치 연결(`Died` 구독), 몹↔데이터 기억만. 새 컴포넌트가 아니라 씬·프리팹 연결은 그대로, 난수 호출 순서(엘리트→레벨→속도, 성소 위치→레벨)도 그대로.
  옮긴 보스·성소 설정을 지키는 특성 테스트 `GameBootTests.BossAndShrine_GetTheirStatsAndSizes`(실제 씬·목록으로 체력·레벨·넉백·공격·속도·그림 크기·판정 반지름). 생성 담당 목록에 `EnemySetup`(엘리트 표식), 옛 위치를 가리키던 주석·문서 3곳 정정.
- **2026-11-06 (62)** — **[나] 정리 순서 5(책임별 분리) 시작 — 계획 (`feature/responsibility-split`, 문서만).** Codex와 상의: 처음 안(스포너는 배치 계산만)이 약해 코드를 읽고 다시 물어 **`EnemySpawner`를 개체 설정(`EnemySetup`)·처치 보상(`EnemyRewards`)·배치(`EnemySpawnPlacement`)로** 나누기로. `CombatHud`는 미니맵만, `BladeCombat`은 의존 표를 보고 판정. 새 컴포넌트 없이 정적 클래스 → 씬 연결 그대로. 계획은 `HANDOFF.md` 정리 순서 5 항목.
- **2026-11-06 (61)** — **[나] 4단계 재점검(사용자 요청 — '문제점을 다 짚었나') 반영 (`feature/state-ownership`, PlayMode 477/477).** Codex xhigh 재점검이 **병합 보류**로 짚은 것: ① 재도전 사냥 준비가 실패하면 결과 화면의 지난 원정 최고 콤보가 0이 됨(4-1이 만든 회귀 — 콤보 초기화가 준비보다 먼저, 되돌리기는 날짜·런 기록만) → 최고 콤보를 `RunState.MaxCombo`로 옮겨 `Begin`이 지우고 `Restore`가 되돌린다(`GameFlowTests.FieldSetupException_…`에 확인 추가). ② 지역 변수를 거친 프로필 통계 쓰기 2곳이 남아 있었음(처음 조사 정규식이 놓침) → `PlayerProfile.RecordCombo`·`RecordEnemyKill`. ③ 문서의 '직접 대입 예외가 전부'라는 문구·`EnemySpawner`의 옛 트랙 경계 주석 정정. 왕복 테스트는 몹 대기 10초, 카메라는 로비 씬의 기준점 객체로 비교.
  재확인에서 업적 기록(`Achievements.CheckNew`의 `achieved.Add`)도 직접 쓰기로 짚혀 `PlayerProfile.TryUnlockAchievement`로(테스트 `TryUnlockAchievement_RecordsOnce`, 478/478).
- **2026-11-06 (60)** — **[나] 정리 순서 4(상태 소유권) 완료 — Codex xhigh 종합 리뷰 '통과 — 병합 가능'**(PlayMode 477/477, 씬 검증 통과, 진짜 세이브 해시 그대로). `HANDOFF.md` 4 ✅, `CLAUDE.md`·지금 상태 갱신.
- **2026-11-06 (59)** — **[나] 4-5: 로비↔사냥 왕복 수명 테스트 (`feature/state-ownership`, PlayMode 477/477).** `GameBootTests.LobbyRunLobby_RoundTrip_LeavesOnlyLobbyState` — 진짜 3씬으로 로비 → 사냥(몹이 나올 때까지) → 로비 뒤, 로비 창구·카메라 기준점은 남고 전투 창구·담당 등록·몹/중력장/드론/포탑 목록·런 오브젝트는 비며, **정적 이벤트 구독자 수가 왕복 전과 같은지**(리플렉션, 사냥 중엔 달라야 검사가 살아 있다).
  `RunState`·`CombatModifiers` 변경 API는 검토 결과 바꿀 것 없음(전부 `private set` + 사건 이름 메서드).
  Codex xhigh 종합 리뷰 반영: 구독 검사에 `ProfileService.Replaced`·프로필 `LeveledUp`(전투 `PlayerHealth`가 구독) 추가, 상태 표에 `GameState.Version`·`RecordBossKill`→`MarkBossCleared` 보강. (뽑기 순서 지적은 확인 결과 `Roll` 전 파편 검사가 그대로 있어 해당 없음.)
- **2026-11-06 (58)** — **[나] 4-4: 프로필 쓰기를 의미 있는 메서드로 (`feature/state-ownership`, PlayMode 476/476).** `PlayerProfile.SetSelectedCharacter`(캐릭터 선택 화면·`PlayerRig` 되돌리기 — 고를 수 있는지·키트는 각자 본다), `RecordBossKill`(통계 + 정복), `RecordShrineBroken`, `TryPayForPull`(파편·뽑기 수, 모자라거나 0 이하면 아무것도 안 바꿈) + `ItemInventory.RecordPull`(아이템 + 천장). 동작 같음.
  직접 대입 예외(문서화): 세이브 이전, 사냥 시작 실패 롤백(`doomDays` 복원), 에디터 전용 'SP +1' 버튼, 테스트 준비. 직렬화 필드는 세이브 형식 때문에 public 유지. 테스트 3개 추가(`PayForPull_…`·`RecordPull_…`·`BossKillAndShrine_CountStats`), `DefinedApis` 목록에 새 메서드·`SetMaxX`.
- **2026-11-06 (57)** — **[나] 4-3: `FieldBounds`를 읽기 전용으로 (`feature/state-ownership`, PlayMode 473/473).** public 가변 필드였다 — 아무도 안 바꾸는 `MinX`·`GroundY`는 `const`, 무대마다 다른 `MaxX`는 읽기 전용 속성 + `SetMaxX`(부르는 곳은 `FieldLayout.SetBossArena` 하나, 직접 대입은 컴파일 에러). 동작 같음.
- **2026-11-06 (56)** — **[나] 4-2: 쓰이지 않는 `RunProgress` 삭제 (`feature/state-ownership`, PlayMode 473/473).** `TotalKills`는 세기만 하고 읽는 곳이 없었고 `RegionLv`는 `RunState.Region`의 별칭이었다 — `EnemySpawner`가 `RunState.Region`을 직접 읽는다(동작 같음). 테스트에서만 쓰던 `DifficultyScalingConfig.KillsPerRegionLevel`도 삭제.
  위임만 확인하던 `RegionLv_FollowsRunRegion_NotKillCount` 테스트 삭제(474→473), 처치 수 확인은 `RunState.Kills`로. 테스트 클래스 이름 `RunProgressAndRewardsTests` → `RegionScalingAndRewardsTests`.
- **2026-11-06 (55)** — **[나] 4-1: 결과 화면 '최대 콤보'를 원정마다 (`feature/state-ownership`, PlayMode 474/474).** `CombatModifiers.MaxCombo`를 `ResetForRun`이 지운다(예전엔 테스트용 `Reset`만 지워 결과 화면에 그 세션 전체 최고가 보였다).
  Figma가 추가한 '원정 통계'의 의미를 바로잡은 것(원본 결과 화면엔 콤보 표시 없음). 업적용 평생 최고는 프로필 `stats.maxCombo` 그대로. `CombatModifierTests.MaxCombo_IsPerExpedition_ButProfileKeepsTheLifetimeBest`.
- **2026-11-06 (54)** — **[나] 정리 순서 4(상태 소유권) 시작 — 4-0 상태 표 (`feature/state-ownership`, 문서만).** 실행 중 바뀌는 정적 상태를 전수 조사해 `docs/state-ownership.md`(분류·static·소유자·변경 요청자·수명·읽기·검증).
  Codex 합의 계획(`HANDOFF.md`): 상태가 자기 변경을 책임지고 사건 쪽이 의미 있는 메서드를 부른다(한 관리자에 몰지 않음). 찾은 것: 결과 화면 '최대 콤보'가 원정마다 안 지워짐, `RunProgress.TotalKills` 읽는 곳 없음, `FieldBounds` public 가변 필드, 프로필 직접 대입 몇 곳.
- **2026-11-06 (53)** — **[나] 정리 순서 3.5(에셋 교체 경계) 완료 — Codex xhigh 종합 리뷰 '통과 — 병합 가능'**(PlayMode 473/473, 씬 검증 통과, 기준 캡처 동일, 진짜 세이브 해시 그대로). `HANDOFF.md` 3.5 ✅, `CLAUDE.md`·지금 상태 갱신.
- **2026-11-06 (52)** — **[나] 3.5 재확인(xhigh) 반영 (`feature/asset-seams`, PlayMode 473/473).** 보고서의 임시 도형 수를 별도 표시로(중력 착탄 설명 행이 섞이던 것), 테스트용 섬영 베기 프레임은 **만든 그림**으로(특정 파일에 기대지 않게 — 옛 폴더 import 테스트 1개 삭제),
  씬에 연결된 프레임은 `GameBootTests`가 '비지 않음·이름순·Point 필터·같은 크기·PPU' 규칙으로 확인. `pixel-standard.md` 임시 도형 몹 줄 출처를 `visualHeight`로.
- **2026-11-06 (51)** — **[나] 3.5 종합 리뷰(Codex xhigh) 반영 (`feature/asset-seams`, PlayMode 474/474, 씬 검증 통과).** 막던 2건: `docs/pixel-standard.md`가 3.5-d 이전 출처를 가리키던 것 → 지금 출처(`StageArtSet`·`heights`·`visualHeight`·`bossSize`)로,
  도트 배율 보고서가 옛 파일 경로로 섬영 베기 프레임을 읽던 것 → Player에 **실제로 연결된** 프레임을 읽고, 경고 합계를 표와 같게(임시 도형 수 따로). 같이: 기준점(피벗)은 가운데 규칙을 문서에, 포탈 배율 0 이하 검증,
  섬영 베기 프레임은 '지금과 같은 크기·PPU일 때만 코드 수정 없이'라고 표에 명시, 씬 Player의 프레임이 이름순이고 테스트 프레임과 같은지·효과 머티리얼 연결을 `GameBootTests`가 확인.
- **2026-11-06 (50)** — **[나] 3.5-g: UI 그림 목록 + 교체 방식 결정 (`feature/asset-seams`, 문서만).** Codex 합의 — **경로 키 유지**(`PxArt.Get("키")` 한곳이라 같은 키로 덮어쓰면 코드 수정 없이 교체, UiArtSet은 원본이 둘이 되고 64곳을 고쳐 과함),
  화면 배치(Figma 좌표 `Build()`)는 그대로. `docs/asset-swap-points.md` UI 절: 파일 54개 전부 사용(변수로 고르는 아이콘 포함)·빠진 파일 0·9-슬라이스 테두리·글꼴, 제작 상태 칸은 팀원 확인 필요. **3.5 a~g 끝.**
- **2026-11-06 (49)** — **[나] 3.5-f: 도트 배율 보고서 (`feature/asset-seams`, 에디터 도구만).** `Editor/DotScaleReport`(메뉴 `ChronoSavior/도트 배율 보고서`, 배치 `RunBatch -reportOut`) — 그림 묶음·캐릭터·몹(엘리트 포함)·보스/성소·효과의
  도트 배율(`128 × 화면 크기 ÷ 그림 픽셀`)을 표로, 정수가 아니면 ⚠(지금은 경고만, 임시 도형은 따로 표시). 결과가 `docs/pixel-standard.md` 2절 표와 같다. 최종 그림이 오면 '정수가 아니면 실패'로 강화.
- **2026-11-06 (48)** — **[나] 3.5-e: 효과 에셋을 연결 칸으로 + 교체 지점 표 (`feature/asset-seams`, PlayMode 474/474, 씬 검증 통과, Codex 통과).** 씬·프리팹이 주인인 효과 — 피격(`EnemyHealth`, `Enemy_Base`)·차지(`MageChargeFlash`)·잔상(`PlayerAfterimages`) 머티리얼은
  공유 에셋 `Assets/Materials/SpriteFlash`(예전 `Resources.Load<Shader>` + 실행 중 `new Material`), 섬영 베기 프레임은 Player의 `BladeSlashVfx.frames`(예전 `Resources.LoadAll` 폴더). 비면 효과를 건너뛰고 검증기가 잡는다.
  정적 함수가 만드는 효과(중력 착탄·소용돌이·폭발 고리·레이저 구간)는 **`docs/asset-swap-points.md`**에 '실제 효과가 오면 효과 프리팹 + 쏘는 쪽이 넘김'으로. 이 표가 '무엇을 바꾸려면 어디를'의 한곳(UI는 팀원 제작 중이라 따로).
- **2026-11-06 (47)** — **[나] 3.5-d: 그림 크기와 판정 크기 분리 (`feature/asset-seams`, PlayMode 474/474, 씬 검증 통과, Codex 통과).** 그림의 화면 크기를 **월드 유닛으로 그림 데이터에** —
  `CharacterArtSet.heights`(지금 0.5)·`EnemyData.visualHeight`(지금 판정 지름 — `BuildEnemyData`, 비면 판정 지름)·`MonsterCatalog.bossSize/shrineSize`(1.3×1.5·0.64×0.96). 판정은 `EntitySizeConfig`·`colliderRadius` 그대로(콜라이더는 배율 역보정 유지).
  `PlayerRig.spriteHeight` 삭제. 지금 화면 크기 그대로(기준 캡처 바이트 동일). 테스트: 그림 높이·PPU를 바꿔도 판정 불변(플레이어·몹). 그림을 자식으로 떼는 구조 변경·VFX 크기는 보류(Codex: 지금은 불필요).
- **2026-11-06 (46)** — **[나] 3.5-c: 타격음 검증이 특정 파일을 요구하지 않게 (`feature/asset-seams`, PlayMode 472/472, 씬 검증 통과).** 검증기는 클립이 연결됐는지·소리 장치 설정만 본다. 테스트만 쓰던 `HitSound.ClipPath` 삭제 —
  테스트는 `AudioClip.Create`로 만든 짧은 소리를 넣는다(파일 존재 테스트 1개 삭제 → 472). 외주·구매 소리를 어디에 둬도 된다.
- **2026-11-06 (45)** — **[나] 3.5-b: 스테이지 그림 묶음 `StageArtSet` (`feature/asset-seams`, PlayMode 473/473, 씬 검증 통과, Codex 통과).** `World/StageArtSet`(땅 윗면·흙·발판·배경·포탈 + 그 그림에 딸린 숫자:
  배경 배율·보여 줄 범위·풀밭 높이·포탈 배율), `Assets/Data/Stages/StageArt_Forest`, `StageVisuals.art`(로비·전투) — `Resources` 경로 문자열·그림 전용 상수(640/360·190/450·181.8·BackgroundScale·BossPortal.ArtScale) 삭제.
  그림을 바꿀 땐 이 에셋만. 묶음 칸이 비면 오류(포탈은 포탈 있는 씬만), 검증기가 두 씬 확인. 기준 캡처와 바이트 비교 — 스테이지 3장 동일(각성·유물개방·업적은 캡처마다 뽑기가 달라 원래 매번 다름).
- **2026-11-06 (44)** — **[나] 3.5-a: 기준 캡처 + 현재 픽셀 기준 문서 (`feature/asset-seams`).** `docs/baseline-2026-11-06/`(스테이지 3장·UI 화면별 360 + 전투HUD·로비 1080), `docs/pixel-standard.md`
  (카메라 규격 확인 사실, 도트 배율 = `128 × 화면 크기 ÷ 그림 픽셀 수`, 지금 그림 전부의 배율 표, UI는 640×360 판 별도, 미정 항목, 제안은 '확정 아님'). 처음 말한 '몹 도트 4~7'은 잘못 읽은 것 — 실제 고블린 2.0·박쥐 1.48(나머지는 임시 도형).
- **2026-11-06 (43)** — **[나] 경험치 구슬 원본 보라색 복구 (`feature/asset-seams`, PlayMode 473/473, 씬 검증 통과).** 사용자 결정 — `Prefabs/Combat/ExpOrb`의 그림 색을 원본 `#c9a2ff`로(임시 흰 원이라 예전엔 흰색으로 보였다).
  `ExpOrbTests.Orb_IsOriginalPurple`. 코드는 사용자가 전부 총괄하므로 팀원 담당이던 코드도 확인 없이 진행(HANDOFF 반영). Codex는 평소 high, 종합 리뷰 때만 xhigh.
- **2026-11-06 (42)** — **[나] 결론·방향 재검토(Codex) + 사용자 결정 반영(`HANDOFF.md` '중간 점검과 남은 계획').** 사용자 결정: 경험치 구슬 보라색 복구 / UI는 팀원 제작 중(들어감·Figma만·제작 중 섞임) /
  외주 VFX 규격 미정 / **5단계까지 먼저, VFX 대비 사전 작업은 그동안, 도트 재작업은 VFX 납품 뒤**. Codex 수정: 도트 진단은 '현재 구성에 한정'해 전달, 4는 static 여부·쓰기 주체·수명을 따로 축으로, UI는 3.5에서 목록만·`CombatHud` 분리는 팀원과 먼저,
  규격 문서는 '현재 기술 기준'(확인된 사실과 미정 분리, 정수 배율은 제안). 순서: 구슬 → 3.5(a~g) → 4 → 5 → [VFX 납품 뒤] 시각 재작업.
- **2026-11-06 (41)** — **[나] 1~3 중간 점검 + 남은 계획 Codex 합의(`HANDOFF.md` '중간 점검과 남은 계획').** 사용자 새 기준: 그림·효과·소리는 외주/구매로 갈아끼운다 → **정리 순서 3.5 '에셋 교체 경계'** 신설
  (`StageVisuals` 경로 읽기 → `StageArtSet`, 타격음 검증의 경로 요구 제거, 효과·소리 교체 지점 표 — 미리 큰 틀은 안 만든다). 4는 '변경 권한·수명' 기준(ProfileService 쓰기만 소유 API로), 5는 책임 기준. 경험치 구슬 흰색(원본 보라)은 사용자 결정 대기.
- **2026-11-06 (40)** — **[나] 정리 순서 2(생성 책임) 완료 — Codex 종합 리뷰 '통과 — 병합 가능'** (PlayMode 472/472, 씬 검증 통과, UI 캡처 32장·스테이지 3장, 진짜 세이브 해시 그대로). `HANDOFF.md` 2 ✅, `CLAUDE.md`·이 파일 지금 상태 갱신.
- **2026-11-06 (39)** — **[나] 2-3c: 경험치 구슬 프리팹화 + 생성 담당 목록 확정 (`feature/creation-ownership`, PlayMode 472/472, 씬 검증 통과).** `Assets/Prefabs/Combat/ExpOrb`(그림 자식·RunTransient),
  `ExpOrb.Spawn(prefab, …)`, `EnemySpawner.orbPrefab`(`orbSprite` 대체). 장판 둘(`FireTrailZone`·`GravityWellZone`)은 코드 유지 — 구성이 루트+컴포넌트뿐이라 프리팹으로 얻는 게 없다(이유를 목록에).
  ⚠️ 확인: 씬의 구슬 그림이 흰 `Circle`이라 구슬이 **흰색**으로 보인다(원본은 보라 `#c9a2ff` — 예전 코드도 '그림이 있으면 흰색'이라 원래 그랬음, 이번에 바꾸지 않음). 사용자에게 짚기.
- **2026-11-06 (38)** — **[나] 2-3b: 메카닉 드론·포탑 프리팹화 (`feature/creation-ownership`, PlayMode 472/472, 씬 검증 통과, Codex 통과).** `Assets/Prefabs/Combat/GunnerDrone`·`GunnerTurret`(그림 자식·RunTransient),
  `GunnerDrone.Summon(prefab, …)`·`GunnerTurret.Spawn/Place(prefab, …)`, `GunnerAttack.dronePrefab`·`turretPrefab`(Player). 드론의 탄은 주인의 탄 프리팹. `bulletSprite`는 레이저 구간·연결선 그림(그림만 있는 효과)용으로만 남음.
- **2026-11-06 (37)** — **[나] 2-3a: 투사체 3종 프리팹화 (`feature/creation-ownership`, PlayMode 472/472, 씬 검증 통과, Codex 통과).** `Assets/Prefabs/Combat/GunnerBullet`·`MageBolt`·`EnemyBolt`
  (판정 상자·리지드바디·그림 자식·RunTransient를 프리팹에, 크기·색·속도는 쏠 때). `Spawn(prefab, …)`이 첫 인자로 프리팹을 받고(없으면 오류), 쏘는 쪽이 직렬화로 들고 넘긴다 —
  `GunnerAttack.bulletPrefab`(드론도 이걸로)·`MageAttack.boltPrefab`(Player, 20_Combat)·`EnemyShooterMotion`·`Boss.boltPrefab`(몹 프리팹). 그림 필드 `MageAttack.boltSprite`·`Boss.projectileSprite` 삭제.
  검증기가 탄 프리팹 연결·내부 참조·RunTransient를 본다. 테스트는 `TestPrefabs`(실제 프리팹을 읽음) + `.Equipped()`로 테스트 무기·몹에 실제 탄 프리팹을 끼운다.
- **2026-11-05 (36)** — **[나] 2-2b: 스포너를 종류별 프리팹으로 전환 (`feature/creation-ownership`, PlayMode 472/472, 씬 검증 통과, Codex 통과).** 스포너는 `PrefabOf(data)`(데이터 프리팹, 없으면 기본)로 세우고,
  성소·보스는 몬스터 목록의 프리팹(없으면 오류 — 부품 없는 보스를 조용히 세우지 않는다). 실행 중 `AddComponent`는 엘리트 표식만 남음. `EnemyMove.RefreshTypeBehaviour` 삭제(Awake에서 한 번 — '다시 불러야 하는' 순서 의존 없앰),
  데이터 값(박쥐 높이·궁수 탄 그림·색)은 `ConfigureTypeBehaviour`. 테스트: 꺼 둔 채 부품을 다 붙이고 켜는 방식(프리팹과 같게), 실제 전투 씬 스포너로 종류별 행동·보스·성소 구성 확인(`GameBootTests`). `docs/worksplit.md`의 옛 규칙 문구 갱신.
- **2026-11-05 (35)** — **[나] 2-2a: 몹 종류별 프리팹 + 데이터 연결 (`feature/creation-ownership`, PlayMode 471/471, 씬 검증 통과).** 몹 구성 방식은 Codex와 결정 — **종류별 프리팹 변형**
  (타입 행동 구성을 프리팹에 드러내고 스포너는 세우기·지역 스탯만, 엘리트 표식만 생성 담당 예외. 'Start에서 찾기'는 구성이 코드에 숨고 순서에 기대서 탈락).
  `Assets/Prefabs/Enemies/`(기본 `Enemy_Base`를 옮김 — GUID 유지) + 변형 `Enemy_Flyer`·`Charger`·`Shooter`·`Splitter`·`Shrine`(구조물·Kinematic·중력 0)·`Boss`(isBoss). `EnemyData.prefab`·`MonsterCatalog.bossPrefab/shrinePrefab`,
  `BuildEnemyData`가 종류별 프리팹을 이어 준다(`PrefabFor`). 검증기: 종류마다 그 행동 부품만 있는지·보스·성소 구성. **아직 스포너는 옛 방식**(다음 2-2b에서 전환·`RefreshTypeBehaviour` 삭제).
- **2026-11-05 (34)** — **[나] 2-1: 스스로 붙이던 부품을 씬 배치로 (`feature/creation-ownership`, PlayMode 471/471, 씬 검증 통과, Codex 통과).** `MageChargeFlash`는 20_Combat Player에(예전엔 `MageAttack.Awake`가 붙임),
  `HitSound`는 `[RequireComponent(AudioSource)]`+직렬화 클립 — 00_Persistent `Audio`에 소리 장치(자동 재생 끔·2D)와 클립 참조(`Resources.Load` 제거), 로비 `CameraAnchor`는 10_Lobby `LobbyWorld`의 자식(위치는 준비 때 계산).
  검증기가 셋 다 본다. **어느 씬에도 없던 옛 범용 근접 공격 `Combat/PlayerAttack`과 전용 테스트 삭제(사용자 승인)** — 스폰 무적 테스트는 `ISpawnProtectable` 상태로 다시 씀. 생성 담당 목록에서 C 분류 0곳.
- **2026-11-05 (33)** — **[나] 정리 순서 2(생성 책임) 시작 — 2-0 목록·정책 테스트 (`feature/creation-ownership`).** 실행 코드의 `AddComponent`·`new GameObject`·`Instantiate`를 전수 조사(34파일)해
  A~F로 분류, Codex와 진행 합의(`HANDOFF.md` '정리 순서 2'). `Tests/PlayMode/CreationOwnershipTests` — 생성 담당 목록(분류·이유)이 유일한 원본, 목록에 없는 새 담당·더는 안 만드는 담당 둘 다 실패.
  다음: 2-1 씬에 놓인 오브젝트가 스스로 붙이던 부품(`MageChargeFlash`·`LineRenderer`·`AudioSource`·로비 `CameraAnchor`)을 씬 배치로.
- **2026-11-05 (32)** — **[나] 씬 분할 2차 4단계(마감) 완료 — 전체 회귀·Codex 종합 리뷰 '통과 — 병합 가능'** (씬 검증 통과, PlayMode 473/473, UI 캡처 32장·스테이지 3장 눈 확인, 진짜 세이브 해시 그대로).
  `HANDOFF.md` 씬 분할 ✅·'4단계로 미룸' 문구 정리, `CLAUDE.md` 진행 상태 갱신.
- **2026-11-05 (31)** — **[나] 4-3: 캡처 도구 첫 장 잘림 수정 (`feature/scene-split-finish`, 에디터 도구만).** 원인: 씬을 열 때 PixelPerfectCamera가 배치 창 비율에 맞춰 카메라 Viewport Rect를 잘라 두어
  첫 렌더만 1920×810으로 잡혔다(로그로 확인 — 그 뒤 장은 첫 렌더 때 PPC가 다시 맞춤). `CaptureUiPreview.Render`·`CaptureStagePreview`가 렌더 전에 `cam.rect = (0,0,1,1)`. UI 캡처 32장·스테이지 3장 다시 찍어 확인, 씬 파일 변경 없음.
- **2026-11-05 (30)** — **[나] 4-2: 정리 (`feature/scene-split-finish`, PlayMode 473/473).** 호출부 없는 `GameFlow.StartRun()`(인자 없는 임시 진입점) 삭제, `defaultRegion` 설명을 지금 쓰임(에디터 전투 진입)으로,
  `UI/README.md`의 옛 이름(`RunController`)을 `GameFlow.StartRun(region, mode, done)`으로 고치고 화면 규칙 두 줄(월드는 `WorldView`로만, 상태·시간은 `GameFlow`에 요청), `LobbyWorld.OnDestroy`(자식 오브젝트 중복 파괴) 삭제.
- **2026-11-05 (29)** — **[나] 4-1: 로비 timeScale 0 유지 결정 + 상태 소유권 소스 검사 (`feature/scene-split-finish`, PlayMode 473/473).** 게임 시간을 쓰는 실행 코드를 전부 확인 —
  전투 씬 것·흐름·카메라 보간뿐이고 로비 씬엔 없다(물리 물체 없음, 걷기·화면은 실제 시간). 원본도 사냥이 아니면 dt = 0이라 그대로 둔다(근거: `GameFlow.EnterLobbyThen` 주석·`HANDOFF.md` 4단계).
  `StateOwnershipTests` — `GameState.Set`·`SetTransitioning`·`Time.timeScale` 대입이 `GameFlow` 밖(정의 `Core/GameState` 제외)에 있으면 실패(지금 0곳 — 규칙을 잠금).
- **2026-11-05 (28)** — **[나] 4-0: 화면을 옮기는 동안 화면 입력 잠금 (`feature/scene-split-finish`, PlayMode 472/472).** 4단계 진행은 Codex와 합의(4-0 입력 잠금 / 4-1 로비 timeScale 0 유지·근거 기록 / 4-2 정리 / 4-3 캡처 도구 첫 장 / 4-4 회귀·종합 리뷰).
  `PixelCanvas.AcceptsInput`(= 전환 중 아님) 하나를 키(`PxScreen.HandleKeys` — 설정 창 등 `OnKeys`도 이 안)와 마우스(판의 `GraphicRaycaster.enabled`)가 같이 본다 — 프로필을 직접 바꾸는 버튼(캐릭터 선택 등)까지 전환 중엔 안 눌린다.
  EventSystem 전체를 끄지 않는 이유: 포인터 상태·입력 재개까지 건드려 범위가 크다(Codex). 테스트: `PixelUiTests` 전환 중 입력 닫힘·재개, `GameBootTests`의 모든 전환 뒤(성공·실패) 클릭 다시 받음.
- **2026-11-05 (27)** — **[나] 씬 분할 2차 3단계 `main` 병합**(`feature/lobby-scene`, 3-0~3-5 + 종합 리뷰 반영, PlayMode 471/471, 사용자 OK). `HANDOFF.md` 3단계 ✅·'구현하며 정한 것', `CLAUDE.md` 씬 구성(3씬)·진행 상태 갱신.
  최종 점검에서 UI 캡처 도구를 다시 돌려 30장 정상 확인(첫 장 전투 HUD 1080만 UI가 밀려 찍힘 — 도구 문제로 보임, 4단계에서 확인).
- **2026-11-05 (26)** — **[나] 3단계 종합 리뷰 반영 (`feature/lobby-scene`, PlayMode 471/471, Codex '통과 — 병합 가능').** ① 사냥에 들어가다 필드 준비가 예외로 실패하면 날짜와
  **런 상태 전체**를 되돌린다(`RunState.Capture/Restore` 스냅샷 — 재도전 실패 시 결과 화면의 지난 런 기록 유지). ② 필드 정리는 **그 씬 것만**(`RunTransient.DestroyAll` → `DestroyAllIn(Scene)`) — 재도전 중 멈춰 둔 옛 전투 씬은
  새 씬의 필드 준비가 건드리지 않고, 씬이 내려갈 때 같이 사라진다. ③ ②를 하자 **숨어 있던 실제 버그**가 드러남: 전투 씬이 뜬 첫 프레임(흐름이 활성 씬을 정하기 전)에 스포너가 웨이브 타이머 초기값 0 때문에
  멈춘 시간에도 한 무리를 만들었고, 그게 이전 활성 씬(타이틀에서 들어가면 상주 씬)에 생겨 안 지워졌다(전역 정리가 가리고 있었음). 고침: 불러온 씬은 `sceneLoaded`에서 곧바로 활성 씬(`IWorldScenes.Load` 계약, 흐름의 새 월드 Activate 호출 삭제),
  `EnemySpawner.waveTimer` 초기값 = `FirstWaveDelay`. 낡은 주석(`LobbySceneTests`) 갱신. **4단계로 넘긴 것**: 전환 중 UI 버튼 입력 전체 잠금, 로비 timeScale 0 유지 판단.
- **2026-11-05 (25)** — **[나] 3-5: 에디터에서 연 씬으로 바로 진입 (`feature/lobby-scene`, PlayMode 469/469, Codex 리뷰 통과).** `Editor/PlayFromPersistent`가 Play 직전 열어 둔 게임 씬 이름을
  `SessionState`(`GameFlow.EditorEntryKey`)에 적고(게임 씬이 아니면·Play가 끝나면 지움), 상주 씬의 `GameFlow.Start`가 `#if UNITY_EDITOR`로 한 번 읽고 지운다 — `10_Lobby` → 로비, `20_Combat` → 사냥(`defaultRegion`, 날짜 안 씀), 그 밖 → 타이틀.
  테스트가 빈 씬에 만든 흐름은 읽지 않는다(`gameObject.scene`이 `00_Persistent`일 때만). `Systems/EditorEntryTests`(로비·사냥·없음·상주 씬 밖 무시). **3단계 구현 끝 — 다음: 3단계 전체 Codex 리뷰 → 사용자 확인 후 `main` 병합 → HANDOFF/CLAUDE 갱신.**
- **2026-11-05 (24)** — **[나] 3-4: 씬 전환 연결 (`feature/lobby-scene`, PlayMode 465/465, 씬 구성 검증 통과, Codex 리뷰 2회 반영).**
  리뷰 반영: 전환이 실패해 다시 켜진 전투 씬이 카메라를 다시 잡음(`CombatDirector.OnEnable`), 로더·활성화·멈추기·들어가기 예외도 실패로(잠금 해제·복구, 필드 준비 예외면 깎은 날짜 반환),
  복구 순서(시간·무대 값 → 활성 씬 → 이전 월드 켜기, 새 월드는 먼저 멈춤), 내리기는 실제로 내려간 뒤에만 로더가 잊고 못 내린 월드는 다음 전환에 다시 내림,
  화면 쪽 실패 알림 `CommonPopup.AlertIfTransitionFails`(타이틀 불러오기·새 원정(캐릭터 선택은 성공 뒤)·일시정지/결과 '로비로'·스테이지 입장). **보류**: 전환 중 UI 버튼 입력 전체 잠금(4단계 최종 점검 후보). `GameFlow`가 월드 씬을 불러오고 내린다 —
  타이틀(월드 없음) → `EnterLobby`/`StartNewExpedition`(`10_Lobby`) → `StartRun`(`20_Combat`, 재도전도 새로 불러옴) → 이전 월드 내림. 순서: 잠금(`GameState.IsTransitioning`) → 이전 월드 멈춤 →
  불러오기 → 활성 씬 → 들어가기(날짜 차감·`RunState.Begin`·`BeginField`·세이브 삭제는 **불러오기 성공 뒤에만**) → 이전 월드 내림. 실패하면 화면·시간·보스 무대 값·이전 월드(다시 켜고 활성 씬)로 되돌리고 `done(false)`.
  전환 중엔 시작·로비·타이틀·일시정지·재개·ESC·런 종료·히트스톱을 받지 않는다. `GameBoot`는 세이브만(월드 로드·`WorldScene` 삭제). `CombatDirector.ClearField`·`HidePlatforms` 삭제(전투 씬째 내려가 정리됨).
  `LobbyWorld`는 켜질 때 스스로 준비(`OnEnable` → `EnterLobby`, 건물·캐릭터 자리는 처음 한 번 — 흐름이 화면 층을 부르지 않게), 입력은 로비·전환 아님일 때만. `20_Combat`에서 `LobbyWorld` 제거(검증: `None<LobbyWorld>`).
  `StageSelectScreen.TryEnter(flow, s, entered)` — 성공한 뒤에만 닫고 실패면 공용 팝업. 테스트: `TestFlow`는 가짜 로더(`FakeWorldScenes`, `HoldNext`·`Release` 추가), `GameFlowTests` 실패 복구·새 원정 실패 시 세이브 유지·전환 중 잠금,
  `GameBootTests`를 진짜 전환 기준으로 다시 씀(부팅=타이틀·월드 없음, 타이틀→로비→사냥→결과→재도전→로비에서 월드 하나·활성 씬, 전투를 나가면 런 오브젝트 사라짐, 실제 로더로 실패 복구, 전투 씬 구성은 사냥에 들어가서). 다음: 3-5(에디터에서 연 씬으로 바로 진입).
- **2026-11-05 (23)** — **[나] 3-3: 씬 로더 계약 (`feature/lobby-scene`, PlayMode 454/454).** `Systems/WorldScenes` — `IWorldScenes`(불러오기·내리기·활성 씬·멈추기), 실제 구현 `SceneWorldScenes`
  (`sceneLoaded`로 받은 **그 Scene**을 핸들 번호에 묶음 — 재도전처럼 같은 이름 씬이 둘이어도 안 헷갈림, 멈출 때 켜져 있던 루트만 기억해 다시 켬, 빌드 목록에 없는 씬은 예외 없이 실패).
  테스트용 `FakeWorldScenes`(즉시 끝남·실패 지정). 아직 `GameFlow`에 안 이었다(3-4). `Systems/WorldScenesTests`(실제 씬: 같은 이름 둘·핸들별 내리기·활성 씬·멈춤 복구·없는 씬).
- **2026-11-05 (22)** — **[나] 3-2: `10_Lobby` 씬 만들기·검증 (`feature/lobby-scene`, PlayMode 451/451, 씬 구성 검증 '문제 없음').** 로비 월드·땅(판정 꺼 둠 — 땅 그림 크기 입력용)·스테이지 그림(땅·배경만)·
  그림만 있는 아바타. 빌드 목록 `[00_Persistent, 10_Lobby, 20_Combat]`. **아직 게임 흐름엔 안 이었다**(GameBoot는 여전히 20_Combat만 — 거기 로비 월드도 3-4까지 남는다).
  검증기: 세 씬·빌드 순서·로비 필수/금지 오브젝트. **캡처 도구 수리**: 2b 이후 새로 만든 빈 StageVisuals로 그리고 있었고(연결이 없어 땅·발판 그림이 안 깔림) 로비 캡처는 1차 분할 때부터
  판에서 LobbyWorld를 찾고 있었다(없음) → 씬에 놓인 StageVisuals, 로비는 10_Lobby에서. `UI/LobbySceneTests`(실제 씬 파일 불러와 구성·창구·내리면 비워짐).
- **2026-11-05 (21)** — **[나] 3-1: 로비 아바타 (`feature/lobby-scene`, PlayMode 447/447).** `UI/Lobby/LobbyAvatar` — 그림만 있는 로비 캐릭터(키트·체력·물리·Player 태그 없음), 세이브의 지금 캐릭터를 따라
  `CharacterArtSet`에서 그림·색을 입는다(캐릭터 선택 다음 프레임). 높이 맞추기는 `EntitySizeConfig.ScaleToHeight`로 빼서 `PlayerRig`와 같이 쓰고, 기본 이동 속도는 `Core/PlayerMoveConfig.BaseSpeed`
  하나로(원본 270÷100) — `CharacterMover2D.moveSpeed` 필드와 로비가 그걸 찾아 읽던 것 삭제. 아직 씬에 안 놓는다(3-2). `UI/LobbyAvatarTests`.
- **2026-11-05 (20)** — **[나] 3-0: 발판 무대 전환을 전투 담당으로 (`feature/lobby-scene`, PlayMode 445/445, 씬 구성 검증 '문제 없음').** `PlatformSet`의 정적 목록·`Activate`·`HideAll` 삭제 —
  재도전 때 옛·새 전투 씬이 겹치면 옛 씬 발판까지 다시 켰다(Codex 지적). `CombatDirector`가 같은 씬의 두 세트를 직렬화로 들고 `ShowArena`로 켜고 끈다(좌표 데이터 `FieldLayout`도 같이).
  `PlatformSet`은 표시 + 씬이 뜰 때 지금 무대에 맞춰 스스로 켜고 끄기만. 로비(아직 같은 씬)의 발판 숨기기는 `ClearField`로(3-4에서 함수째 사라짐). 테스트의 무대 되돌리기는 `FieldLayout.SetBossArena(false)`로.
- **2026-11-05 (19)** — **[나] 3단계 계획 재검토(문서만).** 사용자 "다시 확인". Claude가 코드와 대조해 10개 찾음 — 가장 큰 것: 계획대로면 `GameFlow`(Systems)가 `LobbyWorld`(UI)를 불러야 해서
  **컴파일이 안 된다**(→ 로비가 OnEnable에서 스스로 준비), 일시정지 메뉴 "로비로" 전환 중 ESC면 꺼진 월드에서 시간이 흐름(→ 잠금에 Pause·Resume·ESC·EndRun), 비동기 전환이면 기존 흐름 테스트
  7파일의 동기 단언이 다 깨짐(→ 즉시 끝난 로더면 yield 안 함). Codex가 동의하고 다듬음: 실패 복구 땐 아바타 위치 유지·보스 무대 값 복구, 시작 화면은 성공 때만 닫고 실패는 팝업. `HANDOFF.md` 3 "재검토로 고친 것".
- **2026-11-05 (18)** — **[나] 3단계 계획 합의(문서만).** Codex '수정 후 착수' — 내가 놓친 위험: 정적 발판 목록이 재도전 때 옛 씬 발판을 되살림(→ 0단계로 먼저 고침), 재도전은 씬 이름이 같아
  **씬 핸들**로 구분, 전환 실패 때 복구할 것 목록, '새 원정'은 로비 로드 성공 뒤 세이브 삭제, 로드 중 생성물의 씬 소속. 테스트는 씬 로더 계약(가짜 로더) + 실제 씬 통합 테스트로 나눈다.
  로비 timeScale은 3단계에선 0 유지. `HANDOFF.md` "씬 분할 2차" 3.
- **2026-11-05 (17)** — **[나] 2b 최종 Codex 리뷰 반영 (PlayMode 445/445, Codex "2b 통과").** 카메라 '바로 붙기' 요청이 다음 대상까지 남아 사냥 시작 때 플레이어에게
  순간 이동할 수 있던 것 → 요청을 그 대상에 묶음(다른 대상으로 바꾸거나 빼면 취소, `HitFeelTests.Camera_SnapRequest_AppliesOnlyToItsOwnTarget`). 소스 검사 설명을 실제 동작대로
  (줄 전체가 주석인 줄만 뺀다). **2b 끝** — 다음은 3단계(`10_Lobby` 분리 + 씬 전환).
- **2026-11-05 (16)** — **[나] 2b-4: 로비 카메라 기준점 + 런타임 전체 씬 찾기 금지 (`feature/world-links`, PlayMode 444/444, 씬 구성 검증 '문제 없음').**
  카메라 대상은 **지금 화면의 담당이 정한다** — 로비는 `LobbyWorld`의 가운데 기준점(`CameraAnchor`)에 바로 붙고(`Track(anchor, snap: true)`, 시간이 멈춘 화면이라),
  사냥은 `CombatDirector.BeginField`가 플레이어를 넘긴다(예전처럼 부드럽게). `CameraFollow2D`의 '지금 로비인지' 분기 2곳과 `PlayerRig`의 자기 등록을 지웠다.
  `LobbyWorld` → `UI/Lobby/`(`git mv`). 소스 검사를 `WorldLookupTests`로 바꿔 **`Assets/Scripts` 전체**에서 씬 찾기 금지 — 예외는 `PixelCanvas.EnsureEventSystem` 하나(이유 기록).
  **2b-3 Codex 리뷰 반영**: 전투 씬이 사라지면 HUD에 지난 포탈 점·적 점이 남던 것 비움, 로비 창구 붙이기·떼기와 로비 월드 없을 때 로비 HUD 안전 테스트.
- **2026-11-05 (15)** — **[나] 2b-3: 화면 창구 `WorldView` (`feature/world-links`, PlayMode 442/442, 씬 구성 검증 '문제 없음').** `Systems/WorldView` — 전투 씬 담당(`CombatDirector`)이
  `ICombatView`를, 로비 월드가 `ILobbyView`를 OnEnable/OnDisable로 꽂고 뺀다(중복이면 오류). 화면은 계약으로 **물을 때** 읽는다(복사 루프 없음):
  플레이어 체력·위치·키트, 포탈(일반 필드에서만), 보스 체력(`EnemyHealth.isBoss`), 살아 있는 적 위치(새 `EnemyHealth.Active` 등록 목록, 0.15초마다), 로비 근접 건물·캐릭터 위치.
  `CombatHud`·`LobbyHud`의 태그·타입 탐색과 `LobbyWorld.Instance`가 사라졌다. **계획과 달라진 것**: `Systems`는 `Characters`를 참조하지 않아서(기존 방식) 플레이어를 읽는 계약을
  `Core`에 — `IHealthView`(PlayerHealth)·`ISkillSlotHost`(PlayerRig), HUD 계약 `ISkillSlotSource`·`SkillSlotState`는 `Characters` → `Core`로 `git mv`.
  테스트: 새 `Systems/WorldViewTests`(창구 규칙, 담당이 내주는 값 = 예전 탐색 결과, 전투 씬 없을 때 HUD 안전), `GameBootTests`(실제 씬에서 창구), 월드 탐색 금지 대상에 HUD 둘.
- **2026-11-05 (14)** — **[나] 2b-2: 같은 씬은 직렬화, 생성물엔 스포너가 플레이어를 넣는다 (`feature/world-links`, PlayMode 438/438, 씬 구성 검증 '문제 없음').**
  씬 탐색을 걷어 냈다: `StageVisuals`(땅·발판 2·포탈 → 직렬화, 다른 씬 카메라는 `CameraFollow2D.CurrentCamera` 등록), `BossPortal`·`LobbyWorld`(Player 직렬화), `LobbyHud`(같은 씬 카메라 직렬화).
  실행 중 생기는 몹·경험치 구슬은 **스포너가 만들 때 Player를 넣는다**(`EnemySpawner.SpawnMonsterAt` — 잡몹·꼬마 슬라임·성소·보스가 다 지남, `ExpOrb.Spawn(…, player)`) — 몹이 Player 태그로 찾던 것 삭제.
  **테스트에서 발견**: 몹 추적 테스트가 대상 없이도 통과하고 있었다(배회 방향이 무작위라 50%로 플레이어 쪽) → 대상을 직접 넣게. 새 테스트 `SpawnedMonsters_AreGivenThePlayerToChase`.
  검증기: 새 직렬화 참조 전부(Player·Ground·발판 세트·포탈·카메라). 월드 탐색 금지 검사 대상에 2b 변경 파일 5개 추가.
- **2026-11-05 (13)** — **[나] 2b-1: 중력점 목록 읽기 전용 (`feature/world-links`, PlayMode 437/437).** `GravityWellZone.Active`(공개 가변 `List`) → `IReadOnlyList`,
  없애기는 `Vanish()`(목록에서 즉시 빼고 Destroy — 대붕괴가 목록을 직접 고치던 두 줄, 수명 끝, 개수 상한이 같이 씀). 이름을 `Collapse`로 하지 않은 건 스킬 '대붕괴'와 헷갈려서.
  `Combat/GravityWellZoneTests`(즉시 빠짐, 밖에 가변 List로 안 열림).
- **2026-11-05 (12)** — **[나] 2b 계획 합의(문서만).** 사용자 "2b 진행 방식 Codex랑 상의". 코드 전수(런타임 탐색 14곳)를 보고 짠 안 → Codex '수정 후 착수'.
  `WorldView`를 값 복사 루프 대신 **읽기 계약 창구**(Director·LobbyWorld가 꽂고, 화면은 물을 때 읽음)로 바꾸자는 Claude 제안을 Codex가 받음. Codex 보완: 미니맵은 스포너 목록이 아니라
  살아 있는 적 전부(지금 동작 유지 — `EnemyHealth` 활성 목록), 실행 중 생기는 몹·구슬도 스포너가 Player를 넣는다(태그 예외를 안 둠), 다른 씬 카메라는 `CameraFollow2D` 등록. `HANDOFF.md` "2b 연결".
- **2026-11-05 (11)** — **[나] 2a Codex 구현 리뷰 반영 (PlayMode 435/435, Codex "2a 통과").** ① 안전장치 검사가 `TestSaveSandbox.Path`만 보고 **지금 쓰는 경로**는 안 봤다 →
  `TestSaveSandboxTests`가 활성 경로를 보고, 테스트 순서에 기대지 않게 **소스 검사**(테스트 코드에 `PathOverride = null` 금지, 경로를 바꾸면 안전장치 경로로 되돌리기)를 더했다.
  ② 스테이지 카드 검사의 스폰 표본 0.001 → 0.0001 간격(원본 최소 구간 0.04). CLAUDE.md 테스트 규칙에 안전장치·배치 저장 함정을 남김.
- **2026-11-05 (10)** — **[나] 2차 단계 2a-3: 캐릭터 선택 = 프로필만 (`feature/data-art`, PlayMode 434/434, 씬 구성 검증 '문제 없음').** 로비 캐릭터 선택이 씬에서 `PlayerRig`를
  찾아 `Select`하던 것 → **세이브의 `character` 값만 바꾸고 저장**, 플레이어는 이미 있던 경로(`PlayerRig.Update`가 프로필을 따라감)로 바뀐다. 캐릭터를 바꾸는 길이 하나가 돼서
  `PlayerRig.Select`·`SelectNext`·`AvailableCharacters`를 지우고 `HasKit`은 내부로. 검증기: 캐릭터 선택에서 고를 수 있는 캐릭터(`CharacterSelectScreen.Selectable`)마다 Player에 키트.
  테스트: `UI/CharacterSelectTests`(고르면 프로필·저장·다음 프레임 키트 전환, 잠긴 카드 무시), 지운 API를 쓰던 테스트 3개는 프로필 경로로, 월드 탐색 금지 목록에 캐릭터 선택 추가.
- **2026-11-05 (9)** — **[나] 2차 단계 2a-2: 캐릭터 그림 에셋 (`feature/data-art`, PlayMode 432/432, 씬 구성 검증 '문제 없음').** `PlayerRig.characterSprites/characterColors`(씬 배열)
  → Core SO `CharacterArtSet`(`Assets/Data/Characters/CharacterArtSet.asset`, 씬의 지금 값 그대로 — 마법사·메카닉·섬영 `chara_temp_01`, 드루이드 `char_druid`, 색 흰색).
  로비 아바타(3단계)도 같은 에셋을 읽는다. 그림 적용 메뉴 두 개(`ApplyCharacterArt`·`ApplyTempCharacterArt`)는 **열린 씬 대신 에셋을 고치고 바로 저장**(`Editor/CharacterArtAsset`),
  캡처 도구 둘도 에셋을 읽는다. 검증기: 연결·배열 길이·키트 있는 캐릭터의 그림. 씬은 다시 저장해 코드에서 지운 옛 필드 값(스포너 3개·PlayerRig 2개)을 떨궜다.
  테스트: `Characters/CharacterArtTests`(읽기 규칙·갈아입기·그림 높이 = 콜라이더 지름), `GameBootTests`(실제 씬에서 저장된 캐릭터 그림으로 시작).
- **2026-11-05 (8)** — **[나] 2차 단계 2a-1: 몬스터 목록 에셋 + 테스트 세이브 안전장치 (`feature/data-art`, PlayMode 429/429, 씬 구성 검증 '문제 없음').**
  **몬스터 목록**: 스포너 씬 필드(`enemyTypes`·`bossSprite`·`shrineSprite`) → Core SO `MonsterCatalog`(`Assets/Data/Enemies/MonsterCatalog.asset`, 씬의 기존 값을 그대로 옮김 —
  7종·보스·성소 그림). 스포너(전투 씬)와 스테이지 선택 화면(상주 씬)이 같은 에셋을 본다 → **스테이지 선택이 더 이상 스포너를 찾지 않는다.**
  카드 목록(`MonstersOf`)은 스폰표 복사본이 아니라 표시 정책(칸 5개)으로 두고 `UI/StageSelectShowcaseTests`가 '보여 주는 건 실제로 나온다·칸이 남으면 다 보여 준다·순서'로 묶는다.
  `UI/UiWorldLookupTests`(옮긴 화면의 월드 탐색 금지 — 4단계에서 UI 전체로). 검증기: 두 씬이 같은 카탈로그·종류마다 하나.
  **테스트 세이브 안전장치**: `Tests/PlayMode/TestSaveSandbox`(NUnit `SetUpFixture`)가 테스트 전체 동안 세이브 경로를 임시 파일로 — `PixelUiTests`가 아직 진짜 세이브를
  백업·복원하고 있었고 2a는 저장을 부르는 화면 테스트가 늘어서. 안전장치가 꺼져 있으면 지우기 전에 멈춘다.
  **배치 저장 함정 발견**: 씬을 배치로 열어 저장하면 PixelPerfectCamera가 창 크기에 맞춰 잘라 낸 Viewport Rect(y 0.125·높이 0.75)가 같이 저장돼 실제 화면에 검은 띠가 생길
  뻔했다 → 되돌리고, 검증기가 **씬 파일의** Viewport Rect가 0,0,1,1인지 본다(메모리 값은 열 때마다 바뀌어서 파일을 읽는다).
- **2026-11-05 (7)** — **[나] 단계 1 자체 리뷰(사용자 "자세히 확인") — 코드 문제 없음, 문서 정리.** 확인한 것: `timeScale`·`GameState.Set` 대입은 `GameFlow`에만,
  히트스톱 요청 경로(0 이하 무시) 그대로, 시작 순서(날짜·`RunState.Begin` → 필드 → 사냥) 예전과 같음, 부팅 첫 프레임에 담당이 없어 타이틀 정리를 건너뛰는 건 정적 값이 새로 시작해
  무해, 일시정지·로비 복귀·재도전 경로, 새 파일 컴파일 경고 0. **고친 것**: `PROGRESS.md` "지금 상태"가 10/24에 멈춰 있었다(`CombatCore.unity`를 열면 로비부터 —
  씬 분할 1차 때 갱신 누락) → 지금 사실로, `CombatEvents` 주석(처치 멈춤 경로), `EnterBossField`가 공개인 이유, HANDOFF·CLAUDE 진행 상태.
  **원본과 다른 점 2개 발견(예전부터, 1단계와 무관 — 사용자 결정 대기)**: 원본은 보스 격파 뒤 1.6초를 실제 시간으로 재고(`setTimeout`) 그 순간 일시정지 중이면
  런을 아예 안 끝낸다(:4289 `if (state.scene === 'run')`) / 그 1.6초 동안 런 시간이 계속 흘러 시간 초과가 먼저 날 수 있다. 우리는 일시정지 동안 대기도 멈추고, 대기 중엔 런 시간을 안 흘린다.
  → **사용자 "지금대로"** — 의도적 편차로 `HANDOFF.md` 단계 1·`CombatDirector.HandleBossDefeated` 주석에 남김.
- **2026-11-05 (6)** — **[나] 씬 분할 2차 단계 1: `CombatDirector` 추출 (`feature/combat-director`, PlayMode 423/423, 씬 구성 검증 '문제 없음').**
  `GameFlow`(335줄)에서 전투 책임을 떼어 `Systems/CombatDirector`(전투 씬 `20_Combat`의 오브젝트, Player는 같은 씬 직렬화 참조)로:
  필드 준비·정리(`BeginField`·`ClearField`), 런 타이머·콤보·붉어짐 Tick, 보스 포털 판단·`EnterBossField`, 보스 격파 지연(1.6초), 처치 연출(`KillFeel`)·간격 둔 흔들림·성소 버프,
  사망·시간 초과·격파 → **`RunEvents.RunEndRequested`**(새로)로 종료 요청. `GameFlow`엔 화면 흐름·`GameState.Set`·timeScale·히트스톱 만료만 남았다(Player 태그 탐색도 사라짐).
  연결은 한 방향: `GameFlow`가 `CombatDirector.Current`를 부르고, 담당은 이벤트로만 알린다. 담당이 둘이면 뒤엣것은 오류를 남기고 꺼진다. 전투 씬 없이 `StartRun`하면 오류만 남기고 안 들어간다.
  **동작 변화(원본 쪽으로, 사용자에게 보고)**: 예전엔 보스 격파 지연 중 흐름이 히트스톱 만료까지 건너뛰어 **보스 처치 멈춤이 결과 화면까지 1.6초 내내 안 풀렸다** —
  이제 0.25초 뒤 풀리고 결과 화면까지 월드가 움직인다(원본 `state.freeze` :1847 → `setTimeout 1600` :4289와 같다).
  테스트: 새 `Systems/CombatDirectorTests`(등록·해제, 중복 거부, 꺼지면 사건 안 닿음, 전투 씬 없을 때, 격파 지연 중 시간 초과 안 됨, 멈춘 동안 타이머·콤보 그대로, 처치→히트스톱 경로),
  `GameFlow`를 만들던 4파일은 `TestFlow.Create(player)` 도우미로, `GameBootTests`에 실제 씬 배치 확인. Codex 구현 리뷰 2회.
- **2026-11-05 (5)** — **[나] 섬영 테스트 간헐 실패 원인 수정 (PlayMode 415/415, 섬영 테스트 3회 반복 54/54).** `Focus_Tier3_TrailHits_EnemyWithinBoostedRadius`가
  전체 실행 중 가끔 '3층 궤적 반경 안의 적이 안 맞았다'로 실패. **원인**: 테스트가 섬영·적을 기본 물리 레이어에 만들어서, 0.89 거리(반지름 합 1.0)로 겹친 콜라이더를
  물리 단계가 한 번이라도 돌면 서로 밀어냈다 — 적이 3층 판정 여유(0.05) 밖으로 밀려났고, 그 프레임에 물리 단계가 도는지가 타이밍에 달려 가끔만 실패.
  **고침**: 테스트도 실제 게임처럼 Player(6)/Enemy(7) 레이어(서로 물리 충돌 꺼짐, `BladeSkillTreeTests`·`BladeCombatTests`), 반경 경계를 재는 테스트 4개는 적 몸을 고정(`pinned`).
- **2026-11-05 (4)** — **[나] 씬 분할 2차 단계 0: 세이브 교체 경계 (`feature/profile-boundary`, PlayMode 415/415, Codex "단계 0 통과").** 사용자 "0단계 시작".
  `ProfileService.Current`를 공개 필드 → 읽기 전용 프로퍼티, 통째 교체는 `Replace`(불러오기)·`Reset`(새 프로필)이고 실행 코드에선 `SaveService`만 부른다
  (`SaveServiceTests.OnlySaveService_ReplacesOrResetsTheProfile`가 소스를 훑어 검사 — `using static`·별칭 우회도 금지). 타이틀 '새 원정'은
  `GameFlow.StartNewExpedition()`(세이브 삭제 → 로비)으로 — 화면이 프로필을 직접 초기화하지 않는다.
  **버그 수정(Codex 리뷰가 짚음)**: `PlayerHealth`가 처음 프로필의 레벨업에만 구독해서 '새 원정' 뒤 그 사냥 중 레벨업해도 최대 체력 재계산·회복이 안 됐다
  (런을 새로 시작할 땐 `ResetForRun`이 다시 계산해 가려져 있었다) → `ProfileService.Replaced` 이벤트로 새 프로필에 갈아탄다.
  **테스트 안전**: `SaveServiceTests`가 진짜 세이브 경로에 쓰고 백업으로 되돌리던 방식(테스트가 죽으면 진행 손실 위험) → 테스트 전용 임시 경로.
- **2026-11-05 (3)** — **[나] 씬 분할 2차 실행 계획 합의(문서만).** 사용자 "2차를 어떻게 진행할지, 지금 방식이 맞는지 Codex와 상의". GameFlow 실제 코드를 읽고 짠
  구체안 → Codex '수정 후 착수'. 정한 것: 단계 0(세이브 교체 경계)을 앞에 떼기, GameFlow→Director는 명시 호출·Director→GameFlow는 `RunEvents.RunEndRequested`,
  보스 격파 지연은 Director, 2단계를 2a(데이터)/2b(연결)로, 타이틀에선 월드를 안 띄움. **지난 합의 수정**: `WorldView`는 값만이 아니라 체력·스킬 칸은 읽기 계약
  (`IHealthView`·`ISkillSlotSource`), 위치·미니맵은 값 — HUD가 HP·스킬 칸·버프 줄도 읽는다는 걸 실제 코드에서 확인해서. `HANDOFF.md` "씬 분할 2차".
- **2026-11-05 (2)** — **[나] 구조 재검토 — 연결 규칙 확정(문서만).** 사용자 "정말 깔끔한 구조인지 다시 한번 확인". Claude가 'UI도 등록 목록을 직접 읽자(이미 9곳이 쓰는 패턴)'를
  제안했고 Codex가 'UI가 전투 구현 타입에 묶인다'고 반대 → `WorldView` 유지로 결론(Claude 동의). 대신 Claude 지적 3개 반영: 같은 씬 안은 직렬화 참조(탐색 금지),
  `WorldView`는 Director가 같은 씬 참조·스포너 목록으로 채워 탐색이 옮겨가지 않게, 공개된 가변 목록(`GravityWellZone.Active`)은 읽기 전용. `HANDOFF.md` "연결 규칙"·"경계".
- **2026-11-05 (1)** — **[나] 2차 전 보완 1: 씬이 원본인데 실행 중에 붙이던 것 제거 (`fix/scene-owned-components`, PlayMode 411/411, 씬 구성 검증 '문제 없음').**
  사용자 "보완 먼저 하자". Codex 판정 '보완 후 착수'의 1번. **찾은 문제**: `00_Persistent`의 `PixelPerfectCamera`에 기본값(100PPU·320×180·자르기 없음)이
  저장돼 있었고 진짜 값(128PPU·960×540)은 `CameraFollow2D.Awake`가 실행 중에 덮어쓰고 있었다 — 씬이 원본이라는 규칙과 정반대. → 씬에 진짜 값과 카메라 크기
  2.109375를 저장하고 Awake를 지웠다. `PlayerRig.Awake`가 붙이던 잔상(`PlayerAfterimages`)·섬영 베기 효과(`BladeSlashVfx`)도 씬의 Player에 배치하고 코드를 지웠다.
  `SceneSetupValidator`가 카메라 값·Player 효과를 검사하고, 카메라 테스트는 빈 오브젝트 대신 **실제 씬을 부팅하는** `GameBootTests`로 옮겼다
  (`SharedCamera_IsPixelPerfect960x540_AsSavedInTheScene`·`Player_HasItsEffects_FromTheScene`). 씬 값은 일회용 에디터 스크립트로 한 번 맞추고 그 스크립트는 지웠다.
  보완 2(상태 소유권·UI↔월드 `WorldView`)는 Codex '보완 2 합의' — 결정만 `HANDOFF.md` "2차 전 보완"에, 구현은 2차 단계에서.
  **팀원 주의**: 씬을 받으면 Player에 컴포넌트 2개가 늘고 카메라 값이 바뀐다(게임 화면은 그대로 — 원래 실행 중에 같은 값으로 덮어쓰던 것).
- **2026-11-04 (6)** — **[나] 섬영 HUD 칸·버프 줄 (`feature/blade-hud`, PlayMode 409/409).** 사용자 "섬영도 내가 작업할 때는 고쳐줘, 지금해" — 팀원 파일 `BladeCombat`에
  `ISkillSlotSource`를 붙였다(지금까지 섬영만 Z·X 칸이 비고 버프 줄 캐릭터 몫이 없었다). Z = `cdTimer / spin.cd(0.13)` — 원본 분모는 공격속도로 줄어든 값이
  아니라 기본 쿨다운 고정(:6322). X = 칼날폭풍 갈래면 `stormCd/8`, 아니면 `focusCd/11`(:6341~6345, 갈래 없음도 원본처럼 집중 쪽 = 빈 칸).
  버프 줄 = 원본 :6293~6301 순서·조건 그대로(속도 %·피해 ×·초과 이속 → 화력·【최고 속도】·집중/궤적 남은 초·칼날폭풍·연행 수). 원본 기호 ⚡🕛✂️🌪️는
  도트 글꼴에 없어 뺐고 ×·→·【】는 글꼴에 있어 그대로. 테스트 `SkillSlotTests.Blade_SlotsAndBuffLine_FollowOriginal`, HUD 사용처 검사에 `.BuffText` 추가.
- **2026-11-04** — **[나] 게임 이름 변경: 요괴전선 → Chrono Savior (`chore/rename-chrono-savior`).** 사용자 "컨셉이 바뀌었으니 yokai 이름 전부 바꿔, 팀원 파일 포함 지금 바로".
  네임스페이스·asmdef `YokaiFront.*` → `ChronoSavior.*`(asmdef 8개 파일 이름까지), 에디터 메뉴 `YokaiFront/` → `ChronoSavior/`, 셰이더 이름 `ChronoSavior/SpriteFlash`,
  게임 문구 '요괴' → '몬스터'(업적·아이템 '몬스터 유인향'·결과 화면 등), 제품명 `My project` → `Chrono Savior`·회사명 `DefaultCompany` → `PigeonHelicopter`
  (세이브 폴더가 `LocalLow/PigeonHelicopter/Chrono Savior/`로 바뀜 — 이 PC의 기존 세이브는 복사해 둠). 저장소 `kimJ02/yokai_unity` → `kimJ02/chrono-savior`.
  **안 바꾼 것**: `reference/project_test.html`(원본 — 수정 금지, 원본 이름 '요괴전선'은 원본을 가리킬 때만 남김), 몬스터 고유 이름(멧돼지 등)·업적 '몬스터 학살'은 그대로(사용자 확인 필요).
  **팀원 주의**: 내일 받을 때 `using YokaiFront…` 가 남은 작업 중 파일이 있으면 `ChronoSavior`로 바꿔야 컴파일된다.
- **2026-11-04 (5)** — **[나] 전투 HUD 버프 줄 (`feature/hud-buff-line`, PlayMode 408/408).** 사용자 "버프 표시줄 추가". 원본 `#buffs`(:495, 색 #8ef0c8)처럼
  상태창 바로 아래(Figma엔 자리 없음 — 임시 위치 `CombatHud.BuffBox`). 문구는 원본 `buffTxt`(:6283~6318) 순서·조건 그대로(`CombatHud.BuffLine`) —
  피해 배율(>1.01)·살기·성소 가호·성소 경고·회귀 부족·캐릭터별(마법사 차지율, 메카닉 충전·부품·설치기·링크). 원본 기호(⚔·殺·⛩·⚠)는 도트 글꼴에 없어 글자로.
  ~~확인 필요(팀원): 섬영은 아직 `BuffText`가 없다~~ → ✅ 로그 11-04 (6)에서 붙임.
- **2026-11-04 (4)** — **[나] 씬 분할 1차 (`main`, PlayMode 407/407).** 사용자 "처음부터 깔끔한 구조, 교수님이 보기에 완벽하게" — Codex와 4차례 검토·3차례 구현 리뷰 끝에 '통과'.
  씬 `CombatCore` 하나 → `00_Persistent`(GameBoot·GameFlow·AutoSave·UI 판 PixelUI·EventSystem·공용 카메라·Audio) + `20_Combat`(월드, 옛 CombatCore GUID 유지). `SampleScene` 삭제.
  `RunController` → `GameFlow`(이름만), `GameBoot` 신설(세이브 로드 → 월드 로드 → 활성 씬), 옛 IMGUI 7파일·`Sprites/UI`·`BuildUiTextures`·`BuildPartAScene` 삭제,
  씬 검사 `Editor/SceneSetupValidator`(메뉴 `ChronoSavior/씬 구성 검증`), 에디터 Play는 `00_Persistent`부터(`Editor/PlayFromPersistent`, 테스트 실행엔 안 걸림).
  화면은 판에 연결된 GameFlow만(`PxScreen.Flow`), 카메라 대상은 플레이어가 등록(`CameraFollow2D.Track`).
  **버그 2개 수정**: ① 보스 발판 세트가 꺼진 채 저장돼 보스 무대에 발판이 안 나왔다(9/10부터) → 켠 채 저장 + `PlatformSet.Awake`가 무대를 따름.
  ② 시간이 멈춘 화면에서 카메라가 목표에 정확히 서 있으면 `SmoothDamp`가 NaN → dt>0일 때만. 새 테스트 `GameBootTests`(실제 씬 부팅, 테스트 전용 세이브 경로).
  **팀원 주의**: `RunController`가 `GameFlow`로 바뀌었다. 씬은 이제 손으로 고치는 게 원본 — 고친 뒤 '씬 구성 검증'. 계획·2차 할 일은 `HANDOFF.md`.
- **2026-11-04 (3)** — **[나] 지역 이름도 컨셉에 맞게 (`main`).** 사용자 "지역 이름도 바꾸자". 1 대나무 숲→푸른 초원, 2 버려진 신사→버려진 마을,
  4 홍등 거리→고블린 소굴, 8 저승 문턱→망자의 묘지, 9 백귀야행→마왕성(3·5·6·7 안개 골짜기·폐허 성곽·설산 고개·화염 동굴은 그대로).
  업적 '숲의 수호자'→'초원의 수호자', '백귀야행 종결'→'마왕 토벌'.
- **2026-11-04 (2)** — **[나] 몬스터 이름도 컨셉에 맞게 (`chore/rename-chrono-savior`).** 사용자 "몬스터 고유 이름도 직관적인 이름으로".
  화면 이름: 도깨비불→박쥐, 오니→고블린, 대오니→오우거, 돌진귀→멧돼지, 사수귀→해골 궁수, 분열귀→슬라임, 새끼→꼬마 슬라임(업적 '백귀 참살'→'몬스터 학살', '백귀 토벌자'→'보스 토벌자').
  코드는 행동 기준 이름: `EnemyType.Wisp/Oni/BigOni` → `Flyer/Grunt/Brute`(나머지 Charger·Shooter·Splitter·Splitlet 그대로, enum 순서 유지 → 직렬화 값 안 바뀜),
  `EnemyWispMotion` → `EnemyFlyerMotion`, 데이터 `Wisp/Oni/BigOni.asset` → `Flyer/Grunt/Brute.asset`, 스프라이트 `enemy_wisp/oni/bigoni` → `enemy_flyer/grunt/brute`,
  기본 몹 프리팹 `Enemy_Oni.prefab` → `Enemy_Base.prefab`(.meta 같이 옮겨 GUID 유지). 원본 키 대응표는 `docs/original-parity.md` 맨 위.

- **2026-10-28 (2)** — **[나] 로비 한 화면 (`feature/gravity-impact-vfx`, PlayMode 400/400).** 사용자 "맨 왼쪽에서 나와 던전까지 오래 걸린다, 캐릭터가 건물보다 너무 작다, 한눈에 들어오게".
  건물을 96×104도트(0.75×0.81유닛, 캐릭터의 약 1.6배 — 틀은 9-슬라이스)로 줄여 필드 가운데에 ±0.9·±2.7 간격으로 모음, 캐릭터는 가운데서 나오고
  건물 줄 안(가운데 ±3.3)에서만 걷는다, 로비 카메라는 가운데 고정(`CameraFollow2D`). 들어가기 거리 1.1 → 0.6.

- **2026-10-28 (1)** — **[나] 화면 흔들림 키움 (`feature/gravity-impact-vfx`, PlayMode 400/400).** 사용자 "적 타격할 때 흔들림 올려줘"·"블랙홀 X에 흔들림".
  흔들림 전체 1.5배(화면에 옮길 때만) · 평타·무기 틱 적중에 흔들림(5px·0.14초, 모든 캐릭터 같은 값, 0.25초 간격 — 원본엔 없음) · 대붕괴 5/9 → 12/18. 원본 대조표 9절에 기록.

- **2026-10-26 (2)** — **[나] 로비에 섬영 잔상이 굳어 남던 버그 · 타격 소리 최소 간격 0.12초 · 레이저 등 무기 틱에도 소리 (`feature/gravity-impact-vfx`, PlayMode 399/399).**
  잔상·베기 그림은 시간이 멈춘 로비(dt 0)에서 안 사라져 하늘에 하얗게 줄지어 남았다 → 로비·타이틀로 나가면 지운다. 타격 소리는 마지막 소리에서 0.12초 안이면 건너뛴다(`HitSound.MinGap`).
  레이저·포탑·연결장·섬영 궤적·불길 장판·중력장은 틱 피해라 타격 알림이 없었다 → `CombatEvents.EnemyTickDamaged`(화상 틱은 빠짐)를 새로 두고 소리가 듣는다.

- **2026-10-26 (1)** — **[나] 마법사 깜빡임은 완충 때 한 번만 · 블랙홀 없이 X 누르면 터지던 것 막음 (`feature/gravity-impact-vfx`, PlayMode 396/397).**
  원본은 중력점이 없으면 정면에 한 번 터뜨리는데(`gravityCollapse` :2081) 사용자가 버그로 봐서 범위 안에 중력점이 없으면 X가 안 나가고 쿨다운도 안 쓴다.
  실패 1개는 섬영 팀원 테스트 `Focus_Tier3_TrailHits…` — 흔들리는 테스트(섬영 테스트만 따로 2번 돌리면 47/47).

- **2026-10-25 (4)** — **[나] 몹끼리 충돌 없앰·로비 스킬 버그·입장료·히트스톱 간격·마법사 차지 깜빡임 (`feature/gravity-impact-vfx`, PlayMode 396/396).** 사용자 7가지 요청.
  - **몹끼리 물리 충돌 없앰**(사용자 정정 "겹쳐도 된다, 충돌이 문제였다" — 처음엔 옆으로 밀어내기까지 넣었다가 뺐다): 몹끼리 충돌이 켜져 있어
    원형끼리 밀리다 위로 타고 올라가 쌓였다(중력장 셋을 깐 3스테이지 측정: 올라탄 쌍 최대 6). 몹 몸마다 접촉을 꺼서 원본처럼 겹쳐 지나간다.
  - **플레이어가 몹 위에 올라타기**: 재현 안 됨 — 레이어 충돌표에서 Player↔Enemy가 꺼져 있고 실험해도 몹을 통과한다. 사용자에게 상황을 물어봄(몹이 몹 위에 올라타던 것이면 위에서 고침).
  - **로비 들어갈 때 스킬이 나가던 버그**: 메뉴 "확인"도 Z라 결과 창에서 Z로 로비에 들어가면 같은 키가 공격으로 읽혔다. 전투 키(C·Z·X)는 사냥 중에만 읽히고
    (`GameInput`), 메뉴에서 사냥으로 들어오는 순간 누르던 키는 한 번 떼야 읽힌다(일시정지에서 돌아올 땐 안 잠금). 마법사는 사냥 밖에서 차지를 쏘지 않는다.
  - **입장료 없앰**(`RegionConfig.EntryFee` = 0, 원본 곡선은 `OriginalEntryFee`) · **히트스톱 쉬는 시간 0.25초**(`RunController.HitstopGap`, 성소·보스 처치는 예외)
    · **마법사 차지 단계(원본 50%·99%)마다 몸이 하얗게 한 번 깜빡**(`MageChargeFlash`) · **마법진 삭제**(팩 그림·라이선스 파일까지).
  - 주의: 섬영 `BladeSkillTreeTests.Storm_Tier4_GrabCapRespected`는 **원래부터 흔들리는 테스트** — 한 프레임 사이에 물리 계산(0.02초)이 끼면 겹쳐 둔 몹이 퍼져
    5마리만 잡힌다(그대로 재현: 변경 전 코드도 5번 중 2번 실패). 팀원 파일이라 안 건드림 — `WaitForFixedUpdate` 없이 프레임 하나에 기대는 구조라 팀원이 고쳐야 한다.

- **2026-10-25 (3)** — **[나] 받은 무료 팩으로 그림·소리.** 섬영 회전베기 베기 효과(Slash 1 · color4 — `main`) · 적 타격 소리(Kenney `footstep_carpet_002` — `main`)
  · 블랙홀 마법사 착탄 폭발 + 중력장이 남아 있는 동안 소용돌이(Gigapack violet, 회전 없음 · 보라 선 고리 삭제 — `feature/gravity-impact-vfx`). 판정은 그대로, 그림·소리만.
  섬영은 팀원 파일(`BladeCombat`)을 안 건드리고 밖에서 읽는다(`cdTimer` 오름 = 휘두름). 팩 라이선스는 각 폴더에 동봉.
- **2026-10-28 (2)** — **[나] (1)번 수정이 깨뜨린 PlayMode 테스트 수습 — 가드 위치를 좁혔다.** 사용자가 PlayMode를 돌려 쿨다운·장판·차지감속·드론 쿨다운 테스트 다수 실패를 보고(`Cooldown_ScalesWithAttackSpeedUpgrade`·`Field_ClosedTriangle_DamagesEnemyInside`·`Field_TwoLinkedTurrets_DamageEnemyOnLink`·`LaserBuildBullet_UsesLaserTierCooldownAndDamage`·`MageAttack_Charging_HalvesMoveSpeed`·`CooldownItem_ShortensGunnerCooldown`·`LaserDroneUlt_ShowsCooldownOnXSlot_AndCountsDown`).
  - **원인**: (1)번에서 `Update()`(섬영은 `LateUpdate()`도) 맨 앞에 넣은 `if (!GameState.IsRunning) return;`가 매 프레임 쿨다운·피해량 재계산, `UpdateField`/`UpdateFocus`/`UpdateStorm` 같은 지속 효과 처리까지 통째로 막아 버렸다. PlayMode 테스트는 `GameObject`를 실제 씬에 띄우고 `yield return null`/`WaitForSeconds`로 **진짜 `Update()`가 돌게** 해서 이 값들을 확인하는데, 테스트의 `GameState.Current`는 기본값 `Lobby`라(아무 테스트도 `GameState.Set(Run)`을 안 부른다) 저 가드에 전부 걸렸다.
  - **고침**: 가드를 함수 맨 앞이 아니라 **"새 입력을 읽어 액션을 거는" 지점만** 감싸게 좁혔다 — 마법사·메카닉은 공격/스킬 트리거 블록만 `if (GameState.IsRunning) { ... }`로, 쿨다운·피해량 재계산과 `UpdateField`/`UpdateBeam`은 그대로 매 프레임 돈다. 섬영은 Z 회전베기·X 스킬 진입 두 블록만 감싸고, `UpdateFocus`·`ApplyDirectionalInvuln`·`ApplyCrashImmunity`·`UpdatePassTick`은 그대로 — `LateUpdate()`의 `UpdateStorm`/`UpdateFalling`도 가드를 뺐다(테스트가 `TryStormStart`를 리플렉션으로 직접 불러 놓고 이 콜백이 자연스럽게 도는 것에 의존해서). Run을 벗어났는데 storming이 true로 남는 위험은 (1)번에서 넣은 `GameState.Changed` 구독(`OnSelected()` 재호출)이 이미 처리한다.
  - **주의**: 여전히 이 세션은 PlayMode를 못 돌린다 — 위 7개가 다시 통과하는지, 그리고 전체 스위트(지난 375/375)가 깨진 게 더 없는지 사용자 쪽에서 재확인 필요.

- **2026-10-28 (1)** — **[나] 로비 들어가면 스킬이 한 번 나가고 그 스프라이트가 안 사라지는 버그 수정.** 사용자 "마을에 처음 왔을 때 스킬이 딱 한 번 써지고 그 스킬 스프라이트가 계속 남아있다".
  - **원인**: `MageAttack`/`GunnerAttack`/`BladeCombat` 세 키트 모두 `Update()`에 `GameState.IsRunning` 가드가 없었다 — `GameState.cs`·`RunController.cs`가 명시한 "적·스폰너·투사체·장판엔 가드 안 넣어도 된다"(timeScale=0이 Time.deltaTime을 묶어 버리니까) 전제가 **발사 트리거 자체**엔 안 맞았다: `if (!held) Fire(...)`(마법사)·`held || AttackDown`(메카닉)·`AttackHeld`(섬영) 전부 `Time.deltaTime`과 무관한 bool 비교라 `timeScale=0`이어도 그대로 걸린다. 거기에 10-24에 추가된 `GameInput.MenuConfirmDown`이 메뉴 확인에 **Z를 공격키와 공유**해서, 로비 진입 직후 메뉴(결과창 등)를 확인하려고 누른 Z가 동시에 공격으로 읽혔다. 쏘고 난 투사체(`MageProjectile`/`GunnerBullet`)는 자기 `Update()`가 scaled `Time.deltaTime`으로 움직여서 `timeScale=0`인 로비에서 그대로 멈춰 화면에 박혔다.
  - **고침**: 세 파일 `Update()`(`BladeCombat`은 칼날폭풍을 처리하는 `LateUpdate()`도 같이) 맨 앞에 `docs/worksplit.md` 계약 그대로 `if (!GameState.IsRunning) return;` 추가. 추가로 `GameState.Changed`를 구독해서 Run을 벗어나는 즉시 차지(마법사)·광선·장판(메카닉)·집중/칼날폭풍(섬영) 상태를 정리(`OnSelected`/`OnDeselected`가 이미 하던 정리를 재사용) — "스킬 쓰는 중에 죽어서 Run이 끝난" 경우까지 커버한다.
  - **주의**: 이 세션은 Unity 빌드·PlayMode 테스트를 돌릴 방법이 없다(디바이스 브릿지로 파일만 고쳤다) — 에디터에서 컴파일 확인 및 PlayMode 전체(지난 375/375) 재실행이 꼭 필요하다.

- **2026-10-25 (2)** — **[나] UI 흐림 고침 — 판을 화면에 꽉 채우고 글꼴을 번짐 없이 (`feature/figma-ui`, PlayMode 375/375).** 사용자 "UI 창들이 다 흐릿하다"(타이틀·각성·로비 건물·스테이지 선택 스크린샷).
  - 원인 셋: ① UI 판을 정수배로만 키워서 에디터 Game 창(857×482)에선 1배(640×360)로 작게 그려졌다 — 8~12px 글자가 뭉개짐.
    ② 글꼴이 기본 가져오기 설정(Smooth = 안티에일리어싱)이라 작은 글자 가장자리가 회색으로 번졌다. ③ 에디터 Game 창의 "Low Resolution Aspect Ratios"가
    켜져 있어(Windows 125%) 80% 크기로 그린 그림을 1.25배 늘려 보여준다(스크린샷에서 도트가 7·8픽셀로 번갈아 커진 것으로 확인).
  - 고친 것: ① `PixelCanvas.ScaleFor` = 화면을 꽉 채우는 배율(720p·1080p·1440p는 그대로 딱 정수배 — 정수배에 2% 안으로 가깝고 2픽셀 넘게 안 넘치면 정수배).
    ② 글꼴 `fontRenderingMode: 2`(Hinted Raster, 번짐 없음) — 이 글꼴은 외곽선이 원래 계단 모양이라 큰 글자도 그대로 깔끔하고, 글꼴 안 gasp 표도 9~16px는 흑백을 권한다.
    로비 건물 간판(월드 캔버스)도 같이 선명해진다. ③은 에디터 설정이라 코드로 안 건드리고 사용자에게 끄는 법을 안내.
  - `CaptureUiPreview -captureSizes 857x482,1072x602` — 창 크기별로도 찍는다. 사용자 스크린샷과 같은 곳을 나란히 놓고 확인(지금 / 고친 뒤 에디터 설정 그대로 / 저해상도 끄면).
  - 주의: 섬영 `BladeSkillTreeTests.Storm_Tier4_GrabCapRespected`가 두 번 우연히 실패(겹쳐 놓은 적 8마리가 그 한 프레임에 물리 계산이 끼면 밀려나서 5마리만 잡힘).
    UI·글꼴과 무관 — 변경 전 코드 375/375, 같은 코드 재실행 375/375. 팀원 테스트라 안 건드렸다(`WaitForFixedUpdate` 없이 프레임 하나에 기대는 구조).

- **2026-10-25 (1)** — **[나] Figma UI 13페이지 전부 적용 + 걸어 다니는 로비 + 멸망까지 7일 (`feature/figma-ui`, PlayMode 375/375).** 사용자 "Figma UI 13페이지 다 넣을 거야" (10/24).
  - **바탕**: IMGUI(글자를 키워서 흐림·배치 캡처 불가) 대신 **uGUI 640×360 판을 정수배로**(1080p ×3) — `UI/Pixel/`(`PixelCanvas`·`Px`·`PxArt`·`PxButton`·`PxScreen`·`PxTooltip`).
    Figma 원본 PNG(`download_assets` rawImages)를 `Resources/Art/Figma/UI/`에, 버튼 올림·눌림·비활성은 원본 밝기만 바꿔 만든다. 글꼴 DNF Bit Bit v2(네오플 공식, 저작권 고지 동봉).
    화면은 `CaptureUiPreview`로 게임 화면 위에 찍어 Figma 그림과 나란히 비교(자리 1~3도트 안). 창이 떠 있으면 ESC는 창 몫(`Core/UiModal`).
  - **끝난 화면**: 일시정지(정보 없이 아이콘 3개) · 설정 창(Figma에 없음 — 화면 모드·해상도·음량·조작, ↻로 닫기) · 전투 HUD(빨간 칸 = 체력+숫자, 하늘·어두운 칸 비움,
    남은 초·COMBO·스킬 칸·실제 미니맵, **경험치 = 맨 아래 바**(옛 1920판 색), 임시로 토벌 진행·포탈 안내) · 타이틀 · 공용 팝업 · 시간 회귀(Figma 라벨) ·
    유물 개방(35종 두 쪽, 등급 ◆, 확률은 원본 55·30·12·3%) · 각성창(전문화 트리 금테/은테/회색 + [스탯]=원정 강화). 예전 IMGUI 화면은 Figma 화면이 있으면 안 그린다.
  - **이어서 끝낸 것(10-25)**: 스테이지 선택(왼쪽 목록은 옛 1920판, ↻ = 창 닫기) · 캐릭터 선택(뼈대 → 공용 부품, 무기 아이콘) · 원정 기록/전투 패배(뼈대) ·
    업적 창(Figma에 없음) · **걸어 다니는 로비**(`LobbyWorld` — 시간은 멈춘 채 캐릭터만 ←/→로 걷고 건물 앞 F/↑, 발판 숨김) · **멸망까지 7일**
    (`PlayerProfile.doomDays`, 스테이지에 들어갈 때마다 -1 `RunController.StartRun`, 회귀하면 7일, 0일이면 입장 불가) · 새 원정은 캐릭터 선택부터.
  - **사용자에게 물을 것**: 보스 체력바 자리(Figma 상자 = 화면 가운데라 가림) · HUD의 레벨·골드·버프 줄(Figma에 없음) · 유물 확률(Figma 옛 판 70·27·2·1%) ·
    메카닉·섬영 스킬 아이콘(Figma엔 마법사 것만) · 게임 캐릭터 그림 교체(Figma 캐릭터가 10/14 팀원 판에서 바뀜, 초상화만 새 그림) · 0일이 되면 어떻게 되는지.
  - 주의: 섬영 `BladeSkillTreeTests.Focus_Tier3_TrailHits…`가 한 번 우연히 실패(따로 돌리면 47/47) — 팀원 테스트, 타이밍에 따라 흔들린다.

- **2026-10-24 (5)** — **[나] 잔상 — 원본 `player.afterimages` (`fix/text-spawn-blink`, PlayMode 365/365).** 사용자 "섬영 깜빡임 대신 잔상으로".
  섬영이 빠를 때(속도 비율 0.55 초과 → 프레임마다 비율×0.7)·칼날폭풍 활공(80%)·마법사 순간이동 출발 자리에 푸른 반투명 그림
  (투명도 0.3 → 0, 0.25초, `Characters/PlayerAfterimages` — `PlayerRig`가 붙인다). 섬영 상태는 `BladeCombat`을 안 건드리고 밖에서 읽는다
  (물리 속도 ÷ 최고 속도, 칼날폭풍 = 물리 속도 없이 위치만 옮기는 상태). 원본 확률은 60fps 한 프레임 기준이라 프레임 길이에 맞춰 바꾼다.
  원본 궁극기 잔상은 우리 게임에 궁극기가 없어서 없다. 테스트 `AfterimageTests` 4개.

- **2026-10-24 (4)** — **[나] 글자 받침 잘림 · 스폰 반투명 유령 · 섬영 상시 무적 깜빡임 (`fix/text-spawn-blink`, PlayMode 361/361).**
  - **계기**: 사용자 "환생할 때 글자 깨짐 / 적 스폰 중일 때 효과 / 섬영 기본 공격 때 깜빡이는 건 다른 방식으로".
  - **글자**: 깨진 게 아니라 칸(15)이 글자(13px)보다 낮아 **받침이 잘렸다**(회귀 결과 통계 이름, HUD 줄). 기본 글자 스타일을
    넘쳐 그리기로(`UiTheme`, `TextClipping.Overflow`). 흐린 건 그대로 — Figma UI(도트 폰트·정수배) 때 같이.
  - **스폰**: 원본 "반투명 유령 상태" `globalAlpha = 0.4 + 0.1·sin(10t)`(:4773)이 빠져 있었다 → 스폰 보호(2초) 동안 몸 반투명
    (`EnemyMove.SpawnGhostAlpha`, 스포너가 칠한 색은 그대로).
  - **섬영 깜빡임**: 10-24 (2)에 넣은 무적 깜빡임이 섬영 방향키 무적(`BladeCombat`이 매 프레임 2프레임어치씩 주는 무적)에도
    걸려서 움직이는 내내 깜빡였다. 원본은 그 무적이 타이머가 아니라 맞는 순간의 조건 검사라 안 깜빡인다(:1883·:1889) →
    0.1초 이하로 주는 무적은 깜빡임에서 뺐다(`PlayerHealth.BlinkRemaining`). 맞은 뒤·부활·순간이동 깜빡임은 원본대로. 팀원 파일은 안 건드림.
  - 테스트 4개 추가(`SpawnGhostTests` 2, `HitFeelTests` 2).
  - **같은 날 Figma 13페이지 전부 확인** — 다음 할 일 8번, 정리 그림 `claude작업물/chrono_preview/Figma_UI_전체.png`.

- **2026-10-24 (3)** — **[나] 실제 맵 발판으로 발판 동작 검사 + 캐릭터 발 높이를 Figma대로 (`feature/figma-stage1`, PlayMode 357/357).**
  - **계기**: 사용자 "플랫폼 제대로 잘 작동하는지도 확인". 기존 발판 테스트는 테스트용 발판 하나로만 쟀다 → `PlatformLayoutTests`(7개)가
    `BuildPartAScene`과 똑같이 땅 + 일반 발판 15개 + 보스 발판 3개를 만들고 Figma 타일까지 깐 뒤 진짜 `CharacterMover2D`로 잰다:
    모든 발판의 타일 끝·윗면 = 판정(1px 안), 15개 발판 전부 위에서 착지, 실제 점프 속도로 1층을 아래에서 뚫고 올라가 착지,
    아래키 통과로 땅까지 → 통과 뒤 다시 단단해짐, 맨 바닥에선 통과 안 됨, 발판 끝 바깥 허공에 안 섬. **전부 통과.**
  - 아래키 통과를 `CharacterMover2D.TryStartDropThrough()`로 떼어 냈다(동작은 그대로 — 키보드 입력 없이 테스트가 부른다).
  - **캐릭터가 2px 떠 보였다**: 캐릭터 그림 아래에 투명 2px가 있어서. Figma "스테이지 HUD"는 캐릭터 그림 바닥이 타일 윗면보다 3px 아래
    (발이 풀 속으로 1px) → 캐릭터 그림 피벗을 3px 위로(`char_*.png.meta` 0.546875, `BuildPrototypeSprites`도). 판정은 그대로.
  - 몹 그림도 아래 투명 줄이 있다(슬라임 10px·도마뱀 5px·멧돼지 4px) — 3단계(몹 그림)에서 같은 식으로 맞출 것.

- **2026-10-24 (2)** — **[나] 타격감을 원본 값으로 — 히트스톱 공격별·피격 플래시 버그·화면 흔들림·화면 붉어짐·무적 깜빡임 (`feature/figma-stage1`, PlayMode 350/350).**
  - **계기**: 사용자 "2단계 전에 히트스톱·플래시 적용됐는지 + 타격감 효과 확인" → 원본과 전부 대조(히트스톱·플래시·넉백·흔들림·피해 숫자·
    파편·효과음·피격 연출·깜빡임·연쇄·체력바). 사용자 "1·2·3 적용, 나머지는 나중에".
  - **피격 플래시 버그 2개**: (1) 몹이 생길 때(Awake) "되돌릴 색"을 잡았는데 그땐 아직 프리팹 색(빨강)이라 — 스포너가 흰색·종류색을 칠하는
    건 그 뒤 — **한 번 맞으면 빨갛게 물들었다**. (2) 색을 흰색 쪽으로 섞는 방식이라 **흰색 그림(정식 아트)에선 안 보였다**. →
    `sr.color`는 안 건드리고 자식 렌더러가 몸 모양 흰 실루엣을 덮는다(`Resources/Shaders/SpriteFlash`, 세기·속도는 원본).
  - **히트스톱**: `IDamageable.TakeDamageWithKnockback`에 마지막 인자 `hitstop`(기본 0.045) → `CombatEvents.RequestHitstop` →
    `RunController.Hitstop`. 값은 `Core/HitFeel`. 처치 멈춤은 `RunController.KillFeel`(보스 0.25·성소 0.12·엘리트/일반 0.085).
  - **화면 흔들림**(`HitFeel.Shake` → `CameraFollow2D`가 따라가는 위치 위에 얹음, 히트스톱 중에도) · **화면 붉어짐**(`GameHud`) ·
    **무적 깜빡임**(`PlayerHealth`) — 원본 수치 그대로. 흔들림 세기만 화면 높이 비율로.
  - **안 한 것**: 섬영(팀원 파일 `BladeCombat`)의 멈춤 길이·흔들림 — 원본 값은 `docs/original-parity.md` 8-1에 적어 둠. 피해 숫자·몹 체력바
    (2단계 HUD·폰트와 같이), 파편·효과음(외주·재료 필요), 연쇄 처치 슬로모(묶음 5).
  - 테스트 `HitFeelTests` 11개 — 공격별 멈춤, 처치 연출 값, 플래시가 몹 색을 안 바꾸고 흰 실루엣으로 덮였다 사라짐, 흔들림 덮어쓰기·감쇠,
    카메라 흔들림 범위·복귀, 피격 붉어짐·감쇠, 무적 깜빡임. 셰이더가 실제로 그려지는지는 `CaptureStagePreview.RunFlashCheck`로 눈 확인.

- **2026-10-24 (1)** — **[나] Figma 1스테이지 화면 1단계 — C안 카메라 + 배경·땅·발판·캐릭터를 Figma 원본 그림으로 (`feature/figma-stage1`, PlayMode 338/338).**
  - **결정**: 10/23 미리보기(A Figma 그대로 / C 절충 / C+몹 2배 / 지금 카메라)에서 사용자가 **C안** 선택. 게임 이름은 **CHRONO SAVIOR**
    확정, UI는 Figma대로. 캐릭터는 전 직업 같은 그림(의도), 모션·스킬 이펙트는 아직 외주 전, 배경은 1스테이지만.
  - **카메라**(`World/CameraFollow2D` + `StageArtConfig`): 시작할 때 `PixelPerfectCamera`(URP 2D)를 붙인다 — 128px/유닛, 960×540,
    `UpscaleRenderTexture`, `StretchFill`. Y도 따라간다(서 있을 때 지면이 화면 아래 27.5%, 공중에선 머리·발이 화면 여유를 넘을 때만).
  - **그림**(`World/StageVisuals`): 씬 파일은 그대로 두고(충돌 방지) 씬이 열리면 땅·발판 판정 상자의 선을 끄고 Figma 타일을 한 장씩
    깐다(끝은 픽셀 단위로 잘라 판정 끝과 맞춘다). 배경은 3배로 깔고 카메라 범위를 그림 안쪽으로 옮겨 계산해 끝에서도 가장자리가 안 보인다.
    `SpriteRenderer` 타일 모드는 안 쓴다(캡처에서 엉뚱한 그림이 찍혔다 — 아래 캡처 주의).
  - **그림 가져오기**: `Editor/FigmaArtImporter`(Point·무압축·밉맵 없음·FullRect, `ground_*`만 64px/유닛). **모양을 2D로 박아야 한다** —
    메타가 빈 새 그림이 큐브맵으로 들어가 `Resources.Load`가 null이었다. 캐릭터 `char_*`는 100px/유닛·흐림 필터(Bilinear)였다 →
    128·Point·무압축(0.78배로 줄여 그리던 것이 1배가 됐다). `BuildPrototypeSprites` 메뉴도 `char_*`는 이렇게 들어가게.
  - **화면 확인 방법**: `Editor/CaptureStagePreview`(그래픽 있는 배치 실행, `-captureOut`) — 씬을 열어 960×540으로 찍는다.
    배치 편집 화면 렌더에선 **SRP 배처를 끄고 찍어야** 한다(켜 두면 모든 스프라이트가 첫 텍스처로 찍혔다 — 캡처할 때만 끈다).
  - 테스트 `StageVisualsTests` 9개 — 카메라 설정·Y 따라가기, 배경 가장자리, 타일 폭·윗면이 판정과 일치, 그림 픽셀/유닛·필터.
  - **같은 날 이어서**: 보스 포탈 = Figma 그림(32×64)을 **1.5배**로(사용자 결정, 1·1.5·2배 캡처 비교 후), 잠김은 어둡게·열림은
    그림 색 그대로 밝기만 깜빡. 발판 위 카메라는 지금 방식(서 있는 높이만큼 따라감) 유지 — "1층까지는 그대로"·"절반만" 안도
    캡처로 보여 드림(`CaptureStagePreview.RunCameraOptions`·`RunPortalSizes`).
  - **남은 것**: 2단계 HUD(Figma 640×360 — 초상화·빨간 바 = 체력·남은 초·콤보·스킬 칸·미니맵), 3단계 몹 11종 그림(⑤ 몬스터 템플릿과),
    몹 그림(`enemy_*`)도 아직 100px/유닛·흐림 필터.

- **2026-10-14 (1)** — **[나] 섬영 1~5층·아트(팀원, `main`)에 내 브랜치를 합쳐 `main`으로 (PlayMode 329/329).**
  - 팀원이 10/14 아침 `main`에 섬영 집중·칼날폭풍 1~5층(10/07)과 캐릭터·고블린·박쥐 아트(`sprite`)를 올렸다.
    내 `fix/mage-original-behavior`(캐릭터별 성장·SP +1·마법사 버그 5건·경험치 넘침·대붕괴 고리)를 합쳤다. 충돌 3곳:
    - `Combat/GravityWellZone.cs` — 중력점 높이 버그를 둘이 따로 같은 줄로 고쳤다(나 10/03, 팀원 10/07). 주석만 하나로.
    - `Core/PlayerProfile.cs` — 섬영 SP를 **섬영 성장 칸**으로 옮겼다(원본 `charProg('blade')`, 사용자 결정 "캐릭터별 분리는
      원본대로"). `bladeSpUsed`·`BladeSpAvailable`은 이름 그대로 프로퍼티가 돼 섬영 칸을 가리킨다. 시간 회귀는 원본대로
      SP 0, 봉인이 있으면 갈래·층만 유지. 그래서 팀원 테스트 3개(`TryLearnBladeTier_*`)의 준비 줄만 "섬영 칸 레벨"로 바꿨다.
    - `PROGRESS.md` — 양쪽 로그를 다 살렸다(내 09-30 (3)(4)는 팀원 번호와 겹쳐 (6)(7)로).
  - **병합 때 같이 넣은 것**: 로비 전문화 탭 **섬영**(원본 `SPEC.blade` 문구, 집중·칼날폭풍 1~5층 — 지금까진 게임 안에서
    섬영 스킬을 배울 방법이 없었다), 업적 섬영(원본 `spec1`·`specAll`에 섬영 포함 + `blade5` "질풍의 극의" `:823`).
  - 팀원 확인 요청 3건(`IGrabExempt`+`Boss`·`Shrine` 한 줄, `PlayerProfile` 섬영 필드, `BuildEnemyData` 아트 조건)은 받았다.

- **2026-10-07 (2)** — **[팀원] 중력장(GravityWellZone) 위치 버그 재발견 + 수정.**
  사용자가 플레이 테스트 중 "전에 중력장이 맞은 몬스터 위치가 아니라 땅에서 생성되는 거 고쳤었는데
  지금 보니까 안 고쳐졌다"고 보고. 원인 추적: 09-28에 `MageSkillEffects.DetonateGravityOrb`에서
  고친 것과 **완전히 같은 버그**(원본 `y=Math.min(y,groundY-20)`을 Y+가 위인 이 포트에서 부호 반전
  없이 그대로 옮겨서, 어느 층에서 터뜨리든 중력점이 맵 맨 밑바닥 아래로 끌려가던 것)가
  `GravityWellZone.SpawnOrMerge`(`Combat/GravityWellZone.cs:43`)에 **별도로 복사돼 있었는데 그쪽은
  안 고쳐진 채** 남아 있었다 — 그래서 피해 판정(OverlapCircle)은 맞는 위치에서 일어나는데, 실제로
  보이는 중력점 오브젝트만 계속 땅 밑에 생겼다. `DetonateGravityOrb`와 같은 수정(`Mathf.Min`→
  `Mathf.Max`, 부호 반전)을 적용. 기존 중력장 테스트들은 전부 Y좌표를 직접 비교하지 않아서 이 버그를
  못 잡았었다 — 회귀 방지용 테스트 `GravityWellZone_SpawnsAtHitFloorHeight_NotPulledToBottom`
  (`Tests/PlayMode/Characters/MageSkillTreeTests.cs`) 추가, 3층 발판 높이에서 터뜨렸을 때 중력점이
  그 높이 그대로 생기는지 검증.

- **2026-10-07 (1)** — **[팀원, 소유권 밖 수정] 캐릭터·고블린·박쥐 정식 아트 교체 + 적용 경로 신설.**
  사용자가 실제 캐릭터/몬스터 그림 파일을 구해 와서 교체 요청. `Assets/Sprites/Prototype/`의
  `char_mage`·`char_gunner`·`char_blade`·`char_druid`·`enemy_oni`·`enemy_wisp` PNG를 같은 파일명으로
  덮어쓰는 것까진 `docs/prototype-sprites.md` 절차 그대로였는데, **PNG만 바꿔선 게임에 반영되지
  않음을 발견** — `PlayerRig.characterSprites`(4칸)와 `EnemyData.sprite`가 2026-09-16 결정("일단
  스킨 씌우지 말고 네모 세모 동그라미로만")으로 코드에서 강제로 비워져 있었다
  (`PlayerRig.ApplySprite`는 배열이 비면 아무것도 안 함, `BuildEnemyData.Build()`는 매번
  `asset.sprite = null`을 강제 적용).
  - **[소유권 밖, 팀장 확인 필요] `Assets/Editor/BuildEnemyData.cs`**: `asset.sprite = null` 고정을
    `SpriteEnabledTypes`(HashSet) 조건부로 바꿔서, 정식 아트가 들어온 종류(지금은 고블린·박쥐)만
    `BuildPrototypeSprites.Load(...)`를 쓰고 나머지 5종(오우거·멧돼지·해골 궁수·슬라임·꼬마 슬라임)은 기존대로
    도형+색을 쓰게 했다. 한 종류 더 켜려면 그 HashSet에 `EnemyType.___` 한 줄만 추가하면 된다.
    `Enemies/`는 `docs/worksplit.md`상 팀장 담당이라 — 동작 자체는 메뉴(`ChronoSavior/Build Enemy
    Data`) 재실행만 하면 되는 1줄짜리 조건 변경이지만, 병합 전 팀장이 봐 줘야 한다.
  - **새 파일 `Assets/Editor/ApplyCharacterArt.cs`**: `PlayerRig.characterSprites`는 씬
    (`CombatCore.unity`)에 직렬화된 값이라 스크립트만 고쳐선 못 채운다. `BuildPartAScene.Build()`를
    다시 돌리면 씬 전체(바닥·발판·카메라·스포너·RunController까지)를 통째로 새로 지어 덮어쓰므로
    과하다고 판단해서, 열려 있는 씬의 Player만 찾아 `characterSprites` 4칸(마법사·메카닉·섬영·
    드루이드)을 `Assets/Sprites/Prototype/`의 `char_*` 그림으로 채우는 전용 메뉴
    `ChronoSavior/Apply Character Art (Player)`를 새로 만들었다. 실행 후 씬 저장(Ctrl+S) 필요 —
    `PlayerRig.Awake()`가 Play 시작마다 `characterSprites` 값으로 SpriteRenderer를 덮어쓰기 때문에,
    SpriteRenderer에 직접 드래그하는 방식은 Play를 누르는 순간 되돌아간다(실제로 사용자가 겪음).
  - **남은 것**: 오우거·멧돼지·해골 궁수·슬라임·꼬마 슬라임 5종은 아직 도형 그대로. 그림이 생기면
    `BuildEnemyData.cs`의 `SpriteEnabledTypes`에 한 줄씩 추가 + 해당 PNG를 같은 파일명으로
    덮어쓰면 된다.

- **2026-10-06 (2)** — **[나] 대붕괴 폭발 고리 — 원본 `gravityBurst` 그림(:5239) (PlayMode 281/281).** 사용자 "X를 눌러도 터진 게
  안 보인다" → `Combat/GravityBurstRing`: 보라 원판 + 0.90→1.08배로 퍼지는 고리(수명 0.42+순번×0.04초), 임계면 굵은 고리·
  도는 바퀴살 6개 + 바깥 고리(0.58초). 원본 가산 혼합 대신 보통 반투명. 넉백이 작은 건 원본도 같다(일반 16px·임계 26px,
  측정한 우리 값 0.14칸) — 버그 아님. 테스트 `GravityBurstRingTests` 2개.
- **2026-10-06 (1)** — **[나] 경험치가 `int`를 넘쳐 게임이 멈추던 버그 (`fix/mage-original-behavior`, PlayMode 279/279).**
  - **증상**: 사용자가 SP +1로 마법사를 32레벨까지 올리고 중력점을 모아 대붕괴(X)를 쓰자 에디터가 "응답 없음"이 됐다
    (몇 분 뒤 풀렸지만 그 사이 레벨이 이상한 값이 된다).
  - **원인**: 필요 경험치 `PlayerProfile.RequiredExp`가 `int`였다. 원본 곡선 `floor(700 × 1.8^(l-1))`은 27레벨에서 30억이라
    `int`를 넘고, 넘친 값이 음수가 돼 `AddExp`의 `while (exp >= 필요량)`이 끝나지 않았다 — 처치·구슬로 경험치가 들어오는
    순간 멈춘다. SP +1 버튼 때문에 드러났지만 **정상 플레이로도 27레벨이면 똑같이 났을 버그**다(구슬이 필요량의 25%라
    레벨이 올라도 레벨업 속도가 일정하다).
  - **고친 것**: 경험치·필요량·결과 화면 합계(`RunState.ExpEarned`)를 `long`으로, 필요량은 원본처럼 double로 계산한다(예전
    `float`는 3레벨이 2267 — 원본 2268, 15레벨부터 수~수천씩 어긋났다). 구슬 반올림도 JS식(.5 올림)으로 — 4레벨 구슬
    1020 → 1021(원본). `long`도 넘는 65레벨부터는 최댓값에서 멈추고(원본은 계속 커지지만 레벨업 속도는 같다), 1레벨
    미만(깨진 세이브)은 1레벨로 친다 — 둘 다 반복이 반드시 끝나게.
  - 테스트 `ExpCurveTests` 6개 — 전부 예전 코드였다면 실패한다(곡선 값, 27·32레벨 레벨업, `long` 끝, 구슬 반올림·30레벨 구슬).
  - 남은 같은 종류 차이: 처치 경험치 반올림(`Systems/EnemySpawner`)은 아직 C#식 — `docs/original-parity.md` 8-1.

- **2026-10-03 (1)** — **[나] 마법사를 원본(8/21 최종판)대로 바로잡음 — 동작 버그 5건 (`fix/mage-original-behavior`, PlayMode 273/273).**
  - **계기**: 사용자 "마법사 오류가 있다 / 모든 직업 스킬을 최종 HTML과 비교" → 전 직업 대조(결과는 `docs/original-parity.md`
    8-1). 원본은 이 PC의 요괴전선 HTML 중 최신인 `Downloads/project_test.html`(8/21)이고 `reference/project_test.html`과 바이트까지
    같다. 8/5판은 마법사 폭발 X가 "가장 가까운 각인 적 폭발"이었고 8/21판에서 순간이동(불길 이동)으로 바뀌어 사용자 기억과 달랐다.
    (`samurai-yokai-hunt/index.html`은 검·수리검·사슬낫·활의 다른 프로토타입이라 대조 대상이 아니다.)
  - **고친 것**: (1) 중력점 생성 높이 부호 — `Min`이라 늘 바닥 아래(-0.2)에 생겼다(09-28 `DetonateGravityOrb`만 고쳐졌었다).
    (2) 중력 노출이 초당 0.35씩 빠지게(원본 :1727). (3) 마법탄 지형 규칙 — 중력탄은 발판을 지나 바닥·벽·천장·적·수명에서만,
    폭발탄은 벽·천장·발판(원본 `groundYBelow`), 0차 탄은 지형 통과. 콜라이더 대신 좌표로 잰다(`FieldLayout.SurfaceBelow`).
    (4) 순간이동 착지 — 원본처럼 맵 안 0.28, 천장 아래, "지금 발 높이 아래의 발판·바닥"보다 위(밟던 발판을 못 뚫는다),
    불길 줄은 발+0.28. (5) 위·아래로 똑바로 쏜 탄은 바라보는 쪽에서 나가고 옆으로 밀지 않는다(원본 `kbDir: sign(vx)` = 0).
  - **정정**: 처음 대조 때 "폭발탄을 위로 쏘면 발판 밑면에서 터지는 게 원본과 다르다"고 했는데, 원본 식을 다시 계산하니 원본도
    발판 바로 밑(한 프레임 이동분 + 0.12 안)에서 터진다 — 터지는 자리만 발판 위(0.10)로 맞춘다. 그대로 옮겼다.
  - **천장은 원본 절댓값이 아니라 맨 위 발판 기준**: 층간 1.35 편차 때문에 원본 값(바닥 위 5.56·5.00)을 그대로 쓰면 우리 맨 위
    발판 윗면(5.475)보다 낮아진다 → 마법탄 6.685, 순간이동 6.125(`FieldLayout.ProjectileCeilingY`·`TeleportCeilingY`, 9절 편차에 적음).
  - 테스트 `MageOriginalBehaviorTests` 11개 — 각각 예전 동작이면 실패하는 값(중력점 높이, 노출, 발판 통과·천장 폭발, 착지, 탄 위치).
  - 남은 고칠 범위(묶음 2~6)는 위 "다음 할 일" 7번.

- **2026-10-01 (1)** — **[나] 최종 목표 변경 반영 + 작업 정리 (문서만, 게임 코드 변경 없음).**
  - **최종 목표 변경**(사용자, 9/30 회의 후): "원본 그대로 옮기기"가 아니라 **원본을 기준으로 회의에서 정한 개선을 반영**한다.
    원본과 같은 부분이 많으니 기본값은 원본 동작이고, 원본과 다른 부분은 짚는다. `CLAUDE.md` 작업 규칙 첫 항목·프로젝트
    상태, `HANDOFF.md` 머리말, `docs/worksplit.md` 1절, `docs/original-parity.md` 머리말을 고쳤다.
  - **작업 정리**: `feature/char-progress`를 백업으로 원격에 올렸다(`main`은 그대로 — 위 "다음 할 일" 4번).
    `main`에 다 들어간 로컬 브랜치를 지웠다(`git branch -d` — 합쳐진 것만 지워진다).
  - 팀원 섬영은 10/1 아침 기준 아직 원격에 없다.

- **2026-09-30 (7)** — **[나] 캐릭터별 레벨·경험치·SP — 원본대로 (`feature/char-progress`, PlayMode 262/262).**
  - **사용자 결정**: "캐릭터별 분리는 원본대로" — 09-29의 "골드까지 나눈다"를 바꿨다. 원본 `meta.charProgress`
    (`:1124`~`:1265`)는 **레벨·경험치·쓴 SP만** 캐릭터별이고 골드·골드 강화·시간의 파편·아이템·지역 진행·업적은 공용이다.
  - **구조**: `PlayerProfile.charProgress`(캐릭터 4칸, 원본 `makeCharProgress`) + `ProgressOf(id)`/`Progress`(원본 `charProg`).
    예전 필드 `level`·`exp`·`spUsed`는 **지금 고른 캐릭터 칸을 가리키는 프로퍼티**로 바꿨다 — 이름이 공유 계약이라 UI·보상·
    레벨 페널티·경험치 구슬·HUD·테스트 호출부가 하나도 안 바뀌고, 원본처럼 전부 "지금 캐릭터" 기준이 된다.
    `TryLearn*Tier`도 그대로다(원본 `learnSkill`도 `spAvail()` = 지금 캐릭터).
  - **시간 회귀**: 원본 `resetAllCharLevels()`·`resetAllCharSp()`처럼 **모든 캐릭터**를 1레벨·SP 0으로. **원본대로 바로잡은
    것 하나**: '각인의 봉인'이 있으면 쓴 SP까지 남기던 걸 0으로(원본은 봉인과 상관없이 `resetAllCharSp()` — 확인창 문구만
    "전문화 유지"다). 빌드(갈래·층)는 그대로 남는다. 그 동작을 고정하던 테스트(`KeepSpec_…`)도 원본대로 고쳤다.
  - **옛 세이브**: 맨 위 `level`·`exp`·`spUsed`를 `SaveService`가 **저장 당시 고른 캐릭터**에게 옮긴다(원본 `loadMeta` `:1234`).
    나머지 캐릭터는 1레벨부터. 안 옮기면 `JsonUtility`가 옛 값을 말없이 버린다.
  - **로비**: 캐릭터 탭에 캐릭터마다 `Lv · SP`(원본 캐릭터 카드 `:6418`·정보 패널 `:6424`), 머리말·전문화 탭에 누구 몫인지
    이름. 메카닉 테스트 메뉴는 메카닉 SP만 맞춘다(마법사 몫을 더하던 계산 제거). SP +1 버튼은 지금 캐릭터 레벨을 올린다.
  - 테스트: `CharacterProgressTests` 4개(캐릭터별 레벨·경험치·SP / 골드·강화 공용 / 회귀는 모든 캐릭터·봉인은 빌드만 /
    빈 칸 채우기) + `SaveServiceTests` 2개(캐릭터마다 저장·불러오기, 옛 세이브를 저장 당시 캐릭터로). 기존 테스트 2개는
    "캐릭터를 먼저 고른다"로 순서만 고쳤다(`SaveThenLoad_RestoresProgress`, `LearnGunnerTier_…`).
  - **팀원 영향**: `main`에 올라가면 섬영 브랜치가 `PlayerProfile` 변경을 같이 받는다 — 섬영 필드는 그냥 추가하면 된다
    (`docs/worksplit.md` 8절). 9/30 팀원 안내문의 "골드까지 나눈다·섬영 병합 뒤에 한다" 줄은 이걸로 바뀌었다.

- **2026-09-30 (6)** — **[나] 전문화 탭 "SP +1" 테스트 버튼 — 에디터 전용 (`feature/sp-test-button`, PlayMode 256/256).**
  - 사용자 요청(09-29): 스킬을 한 층씩 찍어 보며 테스트하려고. 로비 전문화 탭 SP 줄 밑 버튼 — 누를 때마다 레벨 +1
    (= SP +1, 원본 `spTotal() = level - 1` `:1258`). SP만 따로 더하는 칸을 세이브에 만들지 않으려고 레벨을 올렸다.
    경험치는 그대로라 다음 레벨 요구치 아래에 남는다. 누르면 바로 저장한다(스킬을 찍을 때처럼).
  - `#if UNITY_EDITOR`라 빌드엔 없다(`Editor/MechanicTestMenu`와 같은 취급 — CLAUDE.md의 "임시 디버그 키 금지"는 실제
    게임에 들어가는 것을 막는 규칙). 레벨이 오르면 몹 레벨 페널티가 줄고 경험치 구슬이 커지니 밸런스 볼 때는 쓰지 말 것.
  - 머리말 도우미(`DrawSpecHeader`)에 붙어서 마법사·메카닉 탭에 다 뜨고, 섬영 탭도 같은 도우미로 만들면 저절로 뜬다.
  - IMGUI 버튼이라 배치 테스트로는 못 누른다 — 컴파일과 기존 테스트만 확인했다. 화면은 에디터에서 눈으로 볼 것.

(2026-10-07 `main` 병합 중 재정렬: 09-29·09-30 날짜는 두 브랜치가 각자 (1)(2)...로 번호를
매겨서 겹쳤다 — 아래서 하나의 순서로 다시 번호 붙였다. 내용은 전부 그대로 보존, 번호만 바뀜.
09-28 이전은 원래부터 충돌이 없었다.)

- **2026-09-30 (5)** — **[팀원] 섬영 tier5(곡예비행·쿨타임 환급) 구현. `feature/blade-tier1`에
  이어 커밋, `main` 미병합. PlayMode 264/264 검증 완료(254 + 신규 10, 회귀 없음) — 이걸로 섬영
  1~5차 스킬트리(집중·칼날폭풍 두 갈래 모두) 완성.**
  - 사용자 지시 "넘어가자"(5단계, 마지막 층)로 착수. 원본 확인: `bladeFocusStart()`의 5층
    재시전-궤적파열 (`if(tier>=5 && trail.length>1) bladeRipTrail()`, :2526), `bladePassTick()`
    전체(:2594~2608, `F.cdRedPerPass=0.55`), `bladeStormUpdate()`의 5층 곡예비행 분기
    (:2662~2673, `S.hopVy=-720`·`S.hopSpdK=0.55`). `bladePassTick()`이 메인 루프 두 갈래(스토밍
    중/평상시) 양쪽에서 매 프레임 무조건 불린다는 것도 재확인(:2795~2815, :2865~2880) — `UpdateFalling`과
    같은 패턴이라 `BladeCombat.Update()`에 조건 없이 연결했다.
  - **Y축 부호 반전 주의(이번에도)**: 원본 `hopVy=-720px/s`(Y+아래 좌표계에서 음수=위로 솟구침)를
    이 포트(Y+가 위)에 맞춰 `+7.2`(=720÷100, 부호 반전)로 변환. `hopSpdK`(0.55)는 곱해지는
    `stormSpd`가 이미 포트 단위라 추가 스케일링 없이 그대로 사용.
  - **테스트 불가능 지점을 발견해서 프로덕션 코드를 리팩터링함**: 곡예비행은 점프키
    (`GameInput.JumpDown`)로 트리거되는데, `Core/GameInput.cs`를 읽어 확인해 보니 실제 Unity
    `Input`을 직접 읽는 얇은 래퍼라 테스트 주입 지점이 전혀 없다(이 프로젝트 다른 스킬 진입도
    전부 `Update()`를 안 거치고 `TryFocusStart(tier)`/`TryStormStart(tier)`처럼 조건을 매개변수로
    받는 private 메서드를 리플렉션으로 직접 호출해 검증하는 것과 같은 이유). 같은 패턴을 확장해
    곡예비행 실행부를 `TryStormHop(bool jumpPressed)`로 분리하고 `UpdateStorm`은
    `if (TryStormHop(GameInput.JumpDown)) return;` 한 줄만 남겼다 — 실제 동작(런타임에 `GameInput`을
    읽는 것)은 그대로고, 테스트는 `jumpPressed`를 직접 넘겨 도약 자체(쿨타임 반환·상승 속도 공식·
    칼날폭풍 종료·붙잡힌 적 낙하 전환)를 검증할 수 있게 됐다.
  - `Assets/Tests/PlayMode/Characters/BladeSkillTreeTests.cs`에 5층 테스트 10개 추가: 5층 재시전이
    남은 궤적을 찢는지(+4층 회귀), 패스 틱이 최고 속도로 스친 적마다 집중 쿨타임을 깎는지, 같은
    적은 0.5초 안에 중복 적용 안 되는지(+3층 회귀, +칼날폭풍 갈래 회귀), 곡예비행이 칼날폭풍을
    끝내고 쿨타임을 즉시 돌려주는지(+1층 회귀), 상승 속도가 `stormSpd`에 비례하는 공식대로
    나오는지, 곡예비행으로 종료할 때도 붙잡힌 적이 낙하 목록으로 넘어가는지(`EndStorm()` 경유
    확인).
  - **264/264 전부 통과(2026-09-30, 회귀 없음)** — 섬영 두 갈래(집중·칼날폭풍) 1~5차 스킬트리가
    기능적으로 완성됐다(로비 갈래 선택 UI는 이 몫 밖 — 위 "다음 할 일" 참고). 남은 건 `main` 병합
    전 팀장이 "소유권 밖 예외 2건"(`PlayerProfile.cs`, `IGrabExempt.cs`+`Boss.cs`+`Shrine.cs`)을
    확인하는 것뿐.

- **2026-09-30 (4)** — **[팀원] 섬영 tier4(궤적 파열·즉시 가속·강제 연행) 구현.
  `feature/blade-tier1`에 이어 커밋, `main` 미병합. PlayMode 254/254 검증 완료(242 + 신규 12,
  회귀 없음).**
  - 사용자 지시 "넘어가자"(4단계)로 착수. 원본 확인: `bladeFocusStart()`의 4층 즉시 가속
    (`p.vx = (p.runDir||p.facing) * bladeMaxSpeed()`, project_test.html:2529), `bladeRipTrail()`의
    4층 파열 폭발(:2570~2589, `ripR = bladeTrailR()*1.7`, `F.ripDmg=1.35`), `bladeStormUpdate()`의
    4층 강제 연행(:2691~2707, 반경 74px·최대 6명·랜덤 오프셋), `bladeStormEnd()`의 낙하 전환
    (:2630~2637), `bladeFallingUpdate()`(:2724~2737, 플랫폼 무시하고 낙하 후 착지 충격).
  - **착수 전 걸림돌**: 강제 연행은 보스·성소를 붙잡으면 안 되는데(`e.boss || e.shrine`, :2694)
    `Characters`가 `Enemies`의 구체 타입을 못 본다. 사용자에게 3지선다로 물어봤고 **"Core에 마커
    인터페이스 추가(추천)"**로 확정 — `Core/IGrabExempt.cs`(신규, 소유권 밖) + `Boss.cs`/`Shrine.cs`
    한 줄씩(위 "확인 필요" 참고, 팀장 확인 필요). `EnemyMove`엔 애초에 "붙잡힌 상태" 개념이 없어서
    (매 프레임 자기 AI로 움직임) 그 파일은 손대지 않고, 대신 칼날폭풍 활공(`WritePosition`)과
    똑같은 기법 — `LateUpdate`에서 매 프레임 붙잡힌 적의 `Rigidbody2D.position`을 직접 덮어써서
    그 프레임의 `EnemyMove.FixedUpdate` 결과를 이긴다 — 을 적 쪽에도 그대로 적용했다
    (`WriteEnemyPosition`). `Collider2D`/`Rigidbody2D`만 다루므로 asmdef 경계를 안 넘는다.
  - **4층 "즉시 최고 속도"는 완전히 못 옮기고 근사했다**: `CharacterMover2D.inertialVx`가
    private이라(팀장 소유, 안 고침) 속도를 순간이동시키듯 못 박는다 — 대신 캐스팅 시
    `pendingInstantAccel` 플래그를 세우고, 다음 `UpdateFocus` 호출에서 딱 한 번
    `AccelMultiplier`를 2000배로 올려 물리 스텝 한 번 안에 최고 속도까지 밀어붙인다(이미 `maxS`가
    상한이라 오버슈트는 없음). **알려진 한계**: `CharacterMover2D.ComputeInertialVx`가 이 배율을
    "같은 방향으로 계속 달리는 중"일 때만 보기 때문에, 이동 방향키를 누른 채로 캐스팅할 때만
    원본처럼 즉시 최고 속도가 나가고 무입력/반대 입력 중엔 평소 가속으로만 붙는다 — 그 파일을
    고치지 않고 낼 수 있는 최선으로 받아들였다.
  - **붙잡기 오프셋 Y축 부호 반전 주의**: 원본 `oy = rand(-24,12)`px(Y+가 아래)를 그대로 값만
    ÷100 하면 안 되고, 이 포팅(Y+가 위)에 맞춰 부호도 뒤집어야 한다 — `-24(원본 위쪽)→+0.24`,
    `+12(원본 아래쪽)→-0.12`로 변환했다(`BladeCombat.cs`의 `StormGrabOffsetYMin/Max` 주석 참고).
  - **원본과 다르게 받아들인 단순화 2건**: (1) 붙잡힌 적의 Y 클램프 — 원본 `clamp(p.y+oy, 60,
    groundY)`의 위쪽(60) 한도는 이 포트의 `FieldBounds`에 대응하는 천장 좌표가 없어 뺐다(바닥
    하한만 유지). (2) 원본 `e.kbx = 0`(붙잡는 동안 넉백 상태 리셋)은 `EnemyMove`의 private
    넉백 필드라 직접 못 지운다 — 매 프레임 위치·속도를 강제로 덮어쓰므로 잔여 넉백이 있어도 화면엔
    안 드러나 받아들였다.
  - 회전베기(`SpinHit`)의 기존 `skipGrabbed` 매개변수(1층부터 시그니처만 있었음)를 이번에 실제로
    구현 — 붙잡힌 적은 칼날폭풍 유지 틱에서 제외된다(:2486).
  - `Assets/Tests/PlayMode/Characters/BladeSkillTreeTests.cs`에 4층 테스트 12개 추가: 즉시가속
    배율이 캐스팅 직후 한 번만 걸리는지(+3층 회귀), 궤적 파열이 3층 반경 밖·4층 반경 안 적을
    맞히는지(+3층엔 안 터지는 회귀), 가까운 적이 붙잡히는지(+1층 회귀), `IGrabExempt` 적은 안
    붙잡히는지, 동시 최대 연행 수(6명) 제한, 붙잡힌 적이 회전베기 유지 틱을 피하는지, 칼날폭풍
    종료 시 붙잡힌 적이 낙하 목록으로 넘어가는지, 낙하한 적이 착지 시 피해를 받는지.
  - **1차 실행에서 254개 중 2개 실패, 둘 다 테스트 설계 문제였고 프로덕션 코드는 안 고침**:
    (1) `Focus_Tier3_DoesNotGetTier4InstantAccel`이 기대값을 `1.7`로 잘못 적어 놓음 — 3층은 이미
    2층 가속 보너스(`accelMul2`)를 포함해 `1.7×1.4=2.38`이 맞는 값인데(확인하려던 건 "4층
    즉시가속 2000배가 안 섞였는가"였음), 기대값을 1층 기본값으로 잘못 씀 → `1.7f*1.4f`로 수정.
    (2) `Storm_Tier4_..._DealsDamageOnLanding`/`..._EndReleasesGrabbedEnemyToFalling`이 착지
    지점 바로 옆에서 붙잡힌 적을 그대로 큰 dt로 착지시켰는데, 같은 프레임에 먼저 도는 2층 착지
    광역 피해(`StormLand`)가 그 적을 죽여서 "죽지 않은 적만 낙하로 넘긴다"(원본 `!e.dead`,
    `bladeStormEnd()`가 `bladeStormLand()` 다음에 도는 순서 그대로) 규칙에 걸려 낙하 목록에 안
    들어간 것 — 원본도 같은 순서라 정상 동작. 두 메커니즘이 한 시나리오에 얽혀 있던 게 문제라,
    `EndStorm()`을 리플렉션으로 직접 불러 해제 로직만 격리하도록 테스트를 다시 짰다. 재실행 결과
    **254/254 전부 통과.**
  - **다음**: 5층(곡예비행·쿨타임 환급) 착수 — 다음 세션 첫 일감.

- **2026-09-30 (3)** — **[팀원] 섬영 tier3(짙은 잔영·벽 반사) 구현. `feature/blade-tier1`에 이어 커밋,
  `main` 미병합. PlayMode 242/242 검증 완료(235 + 신규 7, 회귀 없음).**
  - **1차 확인 때 "미실행(Not Run) 7개"로 보고됨** — 정확히 이번에 추가한 신규 테스트 개수와 일치.
    콘솔에 컴파일 에러가 없는 걸 먼저 확인(사용자 확인)한 뒤, Unity Test Runner 창이 새로 추가된
    테스트 목록을 아직 못 읽어 온 것으로 추정 — 새로고침(창 껐다 켜기)하고 재실행하도록 안내했고,
    재실행 결과 242/242 전부 통과. 코드 문제가 아니라 에디터 UI 캐시 문제였다 — 다음에 테스트를
    새로 추가한 직후 "일부 테스트가 미실행으로 남는다"는 보고를 받으면 이 절차부터 확인할 것.
  - 사용자 지시 "넘어가자"(3단계)로 착수. 원본 확인: `bladeTrailLife/Dmg/R()`이 `bladeTier('move')>=3`
    이면 `t3Life`(1.45)·`t3Dmg`(1.8)·`t3R`(1.3)을 곱한다(project_test.html:2537~2539) — 지속시간은
    `bladeFocusStart()`가 캐스팅 순간 한 번만 계산해 담아 두지만(:2530), 피해·반경은 `bladeTrailUpdate()`
    가 매 틱 새로 계산한다(:2558) — 이 차이를 그대로 옮겼다(지속시간은 `TryFocusStart`가 시작 시
    한 번, 피해·반경은 `UpdateTrail`이 매 틱). 칼날폭풍 벽 반사는 `bladeStormUpdate()`의 벽 체크
    분기(:2681~2687) — `tier>=3`이면 `st.dir *= -1`로 반사하고 이번 프레임 나머지(회전베기 유지·
    착지 판정)가 그대로 이어지고, 아니면 원래대로 종료.
  - **원본과의 순서 차이를 하나 더 발견해서 이번에 같이 고침**: 원본은 `p.y`를 벽 체크보다 먼저
    무조건 갱신하는데(:2680→:2681), 1~2층 때 옮긴 `UpdateStorm`은 `pos.y` 갱신을 "벽에 안 부딪힌
    경우"로만 묶어 놨었다 — 지금까지는 벽에 부딪히면 항상 그냥 끝나 버려서 차이가 안 보였지만, 3층
    반사가 생기면 "벽에 부딪힌 바로 그 프레임에도 하강·회전베기 유지·착지 판정이 계속 이어져야" 하므로
    `pos.y` 갱신을 벽 체크 앞으로 옮기고 반사 후에도 로직이 계속 흐르게 고쳤다(`BladeCombat.cs` 주석
    "순서 주의" 참고). 기존 1~2층 테스트는 벽 근처를 아예 안 다뤄서 이 재배치로 깨지는 게 없다.
  - **칼날폭풍 3층에서 `bladeCrashImmune`의 나머지 절반을 실제로 열었다**: 2층 때 조건식(`집중≥2
    OR 칼날폭풍≥3`)은 이미 넣어 뒀지만, 칼날폭풍 중엔 물리 속도를 일부러 0으로 비우는 우리 포팅
    방식 때문에 `ComputeSpeedRatio()`가 항상 0을 내서 칼날폭풍 쪽은 죽어 있었다. `UpdateStorm`이
    매 프레임 `stormSpeedRatio` 필드에 직접 계산한 속도 비율을 담아 두고, `Update()`가 storming 중엔
    그 값을 대신 읽게 연결했다(원본은 `player.vx`를 그냥 직접 읽으니 이 구분이 필요 없지만, 우리는
    물리 엔진을 우회하는 기법을 쓰다 보니 생긴 포팅 전용 배선). 한 프레임 지연이 있지만
    `ApplyCrashImmunity` 자체가 이미 "감소 타이머로 상시를 근사"하는 방식이라 무시할 오차.
  - `Assets/Tests/PlayMode/Characters/BladeSkillTreeTests.cs`에 3층 테스트 7개 추가: 궤적 지속시간이
    3층부터 늘어나는지(+1층 회귀), 궤적 반경이 3층부터 커지는지(1층 반경 밖·3층 반경 안 딱 그 사이
    거리에 적을 둬서 반경 보너스만 격리), 칼날폭풍이 벽에서 3층엔 반사되고(방향 반전까지 확인) 1층엔
    그대로 끝나는지(회귀), 칼날폭풍 3층 최고 속도에서 실제로 무적이 걸리는지(리플렉션 호출이 아니라
    진짜 `yield return null`로 컴포넌트의 `Update()`를 한 번 돌려서 배선 자체를 검증).
  - **다음**: 4층(집중 즉시 가속+궤적 파열 폭발, 칼날폭풍 강제 연행) 착수 — 다음 세션 첫 일감.

- **2026-09-30 (2)** — **[나] `feature/gunner-tiers` → `main` 병합·push (메카닉 5층 + 로그 09-28 (5)~09-30 (1) 전부).**
  - **병합 전 확인**: 원격 `main`은 그대로(`82d9bb1`). 팀원은 9/29 15:33(한국 시간)에 `feature/blade-tier1`을 만들었지만
    커밋은 아직 없다(GitHub 활동 기록) — 섬영 1차를 로컬에서 작업 중일 가능성이 높아서 사용자 확인 후 올렸다. 팀원
    브랜치에 커밋이 쌓이기 전에 `main`을 받게 하는 쪽이 충돌이 가장 작다.
  - 병합 결과 코드는 `1e27aba`에서 배치로 돌린 PlayMode 256/256과 같다(그 뒤 커밋은 문서·주석뿐).
  - **팀원 안내**: 섬영 브랜치에 `main`을 먼저 받을 것 — 겹치는 파일과 푸는 법은 `docs/worksplit.md` 8절.

- **2026-09-30 (1)** — **[나] 문서를 노션 일정표 기준으로 정리 (게임 코드 변경 없음 — 테스트 주석 한 줄만).**
  - **계기**: 사용자 질문 "분업 문서가 아니라 내가 만들어 달라고 한 계획표를 따라가고 있는 것 아닌가" → 확인해 보니 맞았다.
    분업 문서의 진행 순서("단계 1 → 2 → 3")는 9/9 회의안에서 멈춰 있었고(머리말은 아직 "단계 1 ← 지금 여기"),
    9/23 노션 일정표는 저장소 어디에도 없었다(이 파일에 "10/14 프로토타입, 구두 합의" 한 줄뿐). 실제 작업(9/28
    섬영=팀원·메카닉=나 분담)은 일정표 ①을 따랐다. 게다가 **"단계 2"가 두 개였다** — 분업 문서의 단계 2(캐릭터별
    5층 = 지금 하는 일)와 일정표의 2단계(10/15~ 맵 템플릿부터). 그래서 "캐릭터별 레벨·SP 분리는 단계 2에서"를
    "나중에"로 읽게 됐다.
  - **한 일**: `HANDOFF.md`(단계 1 스펙) → `docs/sprints/05-all-characters-tier0.md`로 옮기고 완료 배너와 "나중에 바뀐
    결정" 표를 달았다. 새 `HANDOFF.md` = 스프린트 ① 직업별 스킬 구현. `docs/worksplit.md` 1절을 일정표(①~⑩, 날짜·
    저장소 상태)로 바꾸고, 9/28 분담(메카닉 = 내 표 11번, 섬영 1층~ = 팀원 표 C)과 팀원의 `PlayerProfile` 수정 예외를
    적었다. 7절 캐릭터별 진행 분리(골드 포함 결정, 시기 미정), 8절 병합 순서, 9절 범위 밖·미완 목록 갱신.
    `CLAUDE.md` "지금 프로젝트 상태"와 이 파일 "다음 할 일"도 일정표 기준으로. `CharacterKitTests` 주석의
    "`HANDOFF.md` 1번" → 아카이브 경로(CLAUDE.md "코드 주석에서 스펙을 인용할 땐 아카이브 경로" 규칙).
  - **발견한 불일치**: 일정표 ②·③·⑥~⑧이 저장소에 이미 있는 원본 이식본과 겹친다 → 위 "확인 필요".

- **2026-09-29 (3)** — **[팀원] 섬영 tier2(예리한 감각·칼날폭풍 낙하 충격) 구현.
  `feature/blade-tier1`에 이어 커밋, `main` 미병합. PlayMode 235/235 검증 완료(2026-09-30).**
  - **1차 실행에서 235개 중 1개 실패**: `Storm_FailsWhileGrounded`(tier2가 아니라 1층 때 만든
    기존 테스트, 로직 미변경) — `Expected: False, But was: True`(지상인데 칼날폭풍이 시작됨).
    원인은 코드가 아니라 테스트 타이밍: 바닥 콜라이더를 만들고 `yield return null;`(한 프레임)만
    기다린 뒤 바로 `IsGrounded()`(Physics2D.OverlapCircle)를 호출해서, 물리 씬에 콜라이더가 등록되기
    전에 판정이 돌아버릴 수 있었다. `PlayerAttackTests.Jump_RisesThenReturnsToGround`(:123-124)가
    이미 같은 이유로 `WaitForFixedUpdate()`를 두 번 기다리는 관례를 쓰고 있어서 그대로 맞춰
    고쳤다(`BladeSkillTreeTests.cs`, 프로덕션 코드는 무관). 재실행 결과 **235/235 전부 통과** —
    사용자 확인("문제없어").
  - 사용자 지시 "2단계로 넘어가자"로 착수. 원본 확인: `SPEC.blade.move/conv.tiers[1]`
    (project_test.html:938·945), `bladeMove`의 `accelMul * (t2 ? accelMul2 : 1)`(:2462),
    `bladeStormUpdate` 착지 분기의 `t≥2 → bladeStormLand()` 호출(:2644~2646), `bladeStormLand()`
    본체(:2640~2657), `bladeCrashImmune()`의 "집중 2층 또는 칼날폭풍 3층" 조건(:2444~2446).
  - `BladeCombat.cs`에 2층 상수 6개(`TopAtRatio`·`FocusAccelMul2`·`StormLandRadius`·
    `StormLandDmgMult`·`StormLandKnockback`·`StormLandYOffset`) 추가. `UpdateFocus`가
    `ProfileService.Current.bladeTier>=2`면 `accelMul2`를 한 번 더 곱하고, `UpdateStorm`의
    착지 분기가 같은 조건이면 새 `StormLand(speedRatio)` 메서드(피해·넉백만, 연출은 범위 밖 —
    프로젝트 관례)를 부른 뒤 `EndStorm()`한다. `Update()`에 `bladeCrashImmune` 계산 +
    `ApplyCrashImmunity(bool)`(= `ApplyDirectionalInvuln`과 같은 감소 타이머 근사 기법 재사용)도
    추가 — 조건식 자체는 원본과 동일하게 "집중≥2 OR 칼날폭풍≥3"을 다 넣어 뒀지만, 칼날폭풍 중엔
    `ComputeSpeedRatio()`가 물리 속도(칼날폭풍 중엔 일부러 0으로 비움)를 보므로 항상 0을 내 칼날폭풍
    쪽 절반은 3층을 만들 때까지 실질적으로 안 걸린다 — 코드 주석에 다음 손볼 지점으로 남겨 둠.
  - **알려진 한계(그대로 인정)**: 칼날폭풍 낙하 충격의 착지 지점은 `UpdateStorm`이 이미 계산해 둔
    `nx`(착지 순간 x좌표) 기준이라 정확하지만, 낙하 도중 회전베기 유지 틱과 착지 충격이 같은 프레임에
    겹치면(큰 dt) 둘 다 한 프레임에 들어갈 수 있다 — 원본도 프레임 단위 처리라 동일한 특성이고
    실제 플레이 dt(고정 프레임)에서는 문제 없다.
  - `Assets/Tests/PlayMode/Characters/BladeSkillTreeTests.cs`에 2층 테스트 6개 추가: 집중
    가속 배율이 `1.7×1.4=2.38`로 커지는지(+1층 회귀로 2.38이 안 나오는지), `ApplyCrashImmunity(bool)`이
    무적을 걸고/안 거는지, 칼날폭풍 착지 충격이 1층엔 안 들어가고 2층엔 들어가는지(회전베기 유지 틱
    간격 0.11초보다 짧은 dt=0.05로 착지시켜, 같은 프레임에 섞여 들어올 수 있는 회전 틱 피해와 착지
    충격 피해를 격리했다). SP 경제 테스트는 1층 것 3개를 그대로 두고 안 건드림 — 2층 동작 테스트는
    `TryLearnBladeTier`가 아니라 `ProfileService.Current.bladeBranch`/`bladeTier`를 직접 대입해서
    SP 세팅 없이 "그 티어에서 스킬이 맞는지"만 격리해서 봤다.
  - **다음**: 3층(집중 t3Life/t3Dmg/t3R 궤적 강화, 칼날폭풍 벽 반사) 착수 — 다음 세션 첫 일감.

- **2026-09-29 (2)** — **[팀원] 섬영 tier1(집중·칼날폭풍) 구현. `feature/blade-tier1`, `main` 미병합.**
  - 사용자 지시 "섬영 차례대로 시작해보자"로 착수. 원본 조사: `bladeTier(branch) = curTier('blade',
    branch)`(공용 `curTier` 헬퍼, project_test.html:1309·1315), `meta.skills.blade={branch,tier,
    element}`, `SPEC.blade.move/conv.tiers[]`(:933-949, 두 갈래 다 층당 SP 1~5), `learnSkill()`이
    갈래·SP·순서를 한 곳에서 검사(:7011) — 마법사와 완전히 같은 구조.
  - **착수 전 걸림돌 발견**: 갈래/티어/SP 저장 자리가 `Core/PlayerProfile.cs`(마법사 전용
    `mageBranch`/`mageTier`/`spUsed`) 하나뿐인데, `docs/worksplit.md` 7·9절과 `HANDOFF.md`가 이미
    "캐릭터별 SP/branch/tier 일반화는 단계2에서 메카닉 스킬트리와 같이 처리한다"고 못 박아 뒀고
    `Core/` 전체가 팀원 파일 목록엔 "읽기만"이다. 사용자에게 물어봤고(4지선다), **"내가
    PlayerProfile에 섬영 전용 필드 추가"**로 확정.
  - **`Core/PlayerProfile.cs`(소유권 밖, 팀장 확인 필요)** — `BladeBranch{None,Focus,Storm}` +
    `bladeBranch`/`bladeTier`/`bladeSpUsed`(마법사와 **별도 SP 풀**) + `TryLearnBladeTier()`(
    `TryLearnMageTier`와 완전히 같은 규칙: 갈래 최초 고정, 1→5 순서만, SP 부족하면 거부) 추가.
    마법사 필드는 전혀 안 건드림. `DoRegression()`(회귀)도 대칭으로 갱신 — 안 하면 회귀할 때
    마법사 스킬은 초기화되는데 섬영만 안 지워지는 비대칭 버그가 생겨서 같이 처리했다. 각인의
    봉인(keepSpec)도 마법사와 동일하게 섬영 진행을 유지시킨다.
  - **`Characters/BladeCombat.cs`(내 파일)** — 집중: X로 가속 배율(`CharacterMover2D.
    AccelMultiplier`, 그 파일이 이미 노출해 둔 공개 필드라 안 고치고 씀) 2초 상승 + 궤적(지나온
    경로) 3.2초간 0.22초마다 지속피해, 재사용 즉시 취소(궤적은 안 건드림), 쿨다운 11초. 칼날폭풍:
    공중 전용, 30도 대각선 활공 + 0.11초마다 회전베기 유지(흡혈 제외), 벽/바닥 도달·재사용·
    3.2초 경과 시 종료. **칼날폭풍의 "발판 통과"는 `CharacterMover2D.FixedUpdate`를 안 건드리고
    `LateUpdate`에서 매 프레임 `Rigidbody2D.position`을 직접 덮어써서(원본 `MageAttack.Teleport`와
    같은 기법을 반복) 구현** — 물리 충돌 자체가 안 걸린다. **좌표계 함정 주의**: 원본은 Y+가
    아래라 하강이 `y += vy*dt`인데, 이 포팅은 Y+가 위라 `y -= vy*dt`로 뒤집었다(이번 세션 중력장
    버그와 같은 종류 — 이번엔 처음부터 뒤집어서 씀).
  - **알려진 단순화(1층 한계, 나중에 보완 여지)**: (1) 칼날폭풍 지상 시전 시 원본은 'retry'(선입력
    유지)인데 여기선 그냥 무시. (2) 칼날폭풍 종료 후 원본은 활공 중 속도가 그대로 관성 이동에
    이어지는데, `CharacterMover2D.inertialVx`가 캡슐화돼 있어(그 파일 소유권 밖) 활공 자체 속도가
    아니라 활공 중 입력 기반으로 독립 계산된 관성 속도가 이어받는다 — 부드럽게 이어지긴 하나
    원본만큼 정확한 속도 승계는 아니다.
  - **기존 0차 테스트 호환 유지**: `SpinAttack(float)`을 `SpinHit(dmgMult,radius,skipGrabbed,
    lifesteal)`로 일반화(Z 공격·칼날폭풍 유지 틱이 공유)하면서, 기존 `BladeCombatTests.cs`가
    리플렉션으로 찾는 `SpinAttack(float)` 시그니처는 얇은 래퍼로 그대로 남겨 안 깨지게 함.
  - **`Assets/Tests/PlayMode/Characters/BladeSkillTreeTests.cs`(신규, 11개 테스트)** — SP 경제 3개
    (갈래 고정·순서, SP 부족 거부, **마법사와 SP 풀 분리 확인**), 집중 4개(1층 미만 무효, 가속
    배율 적용·지속시간 만료, 재사용 취소 시 궤적 유지, 쿨다운, 궤적 지속피해), 칼날폭풍 4개(1층
    미만 무효, 지상에서 실패, 공중에서 발동+하강, 바닥 도달 시 종료). **커밋 후 배치로 PlayMode
    재검증 — 228/228 통과(217 + 신규 11, 2026-09-29)**, 기존 테스트도 안 깨짐. 병합 전 팀장 확인
    (위 "확인 필요"의 `PlayerProfile.cs` 항목)만 남았다.
  - **로비 UI(갈래 선택 화면)는 여전히 없다** — `UI/LobbyScreen.DrawSpecTab`이 마법사 전용으로
    하드코딩돼 있고 UI는 이 담당 몫이 아니라(worksplit.md) 안 건드림. 실제 플레이에서 섬영 갈래를
    고를 방법이 아직 없다 — 이번 증분은 데이터/전투 로직까지만.

- **2026-09-29 (1)** — **[나] 전투 HUD 스킬 슬롯 — 모든 쿨다운이 보이게 (PlayMode 256/256).**
  - **계기**: 사용자 발견 "레이저 찍고 X 쓰면 쿨타임이 안 보인다" → "쿨타임 있는 캐릭터는 전부 보이게".
  - **모양은 Figma, 동작은 원본**: 왼쪽 아래 Z·X·C 세 칸. 틀·아이콘은 Figma "보스 HUD"(124:3)의 181:2~181:4
    그림(32×32)을 `Assets/Sprites/UI/skill_slot_*.png`로 받아 **정확히 2배**(64×64)로 그린다(좌표도 Figma ×2).
    쿨다운 표시는 원본 `setSlotCooldown`·`fmtCooldown`(:6244~:6254) 그대로 — 어두운 덮개가 아래에서 차오르고,
    남은 초(1초 이상 올림 정수, 미만 소수 한 자리)가 뜨고, 아이콘이 34%로 흐려진다. 메카닉 X 칸엔 충전 스택·부품
    `n/최대`(부품 0개면 붉게). 버프 줄에도 원본처럼 캐릭터 몫을 붙였다(마법사 차지율·폭발 빌드, 메카닉
    `충전 n/최대` 또는 `부품 · 적중 k/10 · 설치기 a/b · 링크`).
  - **구조**: 키트가 `Characters/ISkillSlotSource`(Z 칸·X 칸·버프 글)를 구현하고 HUD는 `PlayerRig.CurrentKit`에서
    읽는다. `ICharacterKit`에 넣지 않은 건 구현 안 한 키트(섬영)가 컴파일 에러 없이 그대로 돌게 하려는 것.
    덮개 비율의 분모는 원본 `p.ultCdMax`처럼 **쿨다운을 건 순간의 값**을 키트가 따로 들고 있다.
  - 그림 연결은 기존 Figma 그림과 같은 경로: `UiTextures` 필드 3개 + `BuildPartAScene` 연결 3줄 +
    `BuildUiTextures.Names` + **씬(`CombatCore.unity`)의 `UiTextures` 블록에 참조 3줄**(씬 재생성 없이 직접 추가).
    그림이 없으면 같은 색 도형으로 대신 그린다.
  - 테스트 `SkillSlotTests` 9개 — `fmtCooldown` 규칙, 레이저 드론 X 직후 덮개 100%·"11"·시간에 맞춰 감소,
    설치기 부품 표시·`noStack`, 0차는 스택 없음, 마법사 X 쿨다운, `CurrentKit`이 캐릭터 전환을 따라가는지 +
    **연결 검사 2개**(IMGUI·씬은 배치로 눈으로 못 보니 소스를 직접 본다): `GameHud`가 키트 슬롯 값·그림 3장을 실제로
    읽는지, 씬 `UiTextures`에 그림 3장의 guid가 꽂혀 있는지(빠지면 에러 없이 도형 대체 그림으로 조용히 바뀐다).
  - 마법사 차지 문구의 원본 앞 글자 '満'은 뺐다(한국어 윈도 기본 글꼴에 없는 일본 신자체 — HUD의 다른 줄도 '殺'·'⚔'를 뺀 상태).
  - 검증: 에디터가 꺼져 있었지만 같은 방식으로 `C:\dev\chrono-savior_verify`(worktree)에서 배치 전체 실행.

- **2026-09-28 (8)** — **[나] 보스를 잡은 다음 사냥이 입장 직후 "보스 격파"로 끝나던 버그 수정 + 메카닉 테스트 메뉴 (PlayMode 247/247).**
  - **원인**: 보스가 죽으면 `RunController`가 결과 화면을 **두 번** 예약했다 — `RunEvents.BossDefeated`(스포너 :422) →
    `bossDeadTimer`(멈춘 시간 기준, 사냥 시작·로비 진입 때 초기화)와 `CombatEvents.EnemyKilled`(보스) →
    `Invoke(EndRunAfterBoss, 1.6)`(**게임 시간 기준, 취소 안 됨**). 처치 히트스톱이 `timeScale = 0`을 걸고, 타이머
    분기가 히트스톱 해제보다 먼저 `return`하므로 `Invoke`는 한 번도 안 흐른 채 결과·로비를 지나 **다음 사냥에서
    시간이 흐르자마자** `EndRun(BossDead)`를 불렀다.
  - **수정**: 중복인 `Invoke` 경로(`EndRunAfterBoss`·`BossClearDelay`)를 없앴다. 보스 격파 → 런 종료는 타이머 한 곳뿐.
    회귀 테스트 `BossDefeatCarryOverTests` — 실제처럼 두 이벤트를 다 올리고, 결과 → 로비 → 다음 사냥이 2.5초 넘게 이어지는지.
  - **메카닉 테스트 메뉴**(`Assets/Editor/MechanicTestMenu.cs`, 사용자 요청 "테스트할 수 있게"): Play 중
    `ChronoSavior/메카닉 테스트/레이저 N층·설치기 N층·0차로 되돌리기·SP 넉넉히`. 진짜 세이브에 쓰고 SP 장부도 맞춘다
    (로비 전문화 탭에 그대로 보인다). 에디터 전용이라 빌드에 안 들어가고 게임 코드·씬은 무변경 — CLAUDE.md의 "임시
    디버그 키 금지"는 게임 안 입력 얘기라 해당하지 않는다.
  - 검증: 사용자가 에디터를 켜 둔 상태라 `C:\dev\chrono-savior_verify`(worktree)에서 배치 전체 실행.

- **2026-09-28 (7)** — **[나] 전문화 탭 버그 수정 + 메카닉 빌드를 로비에서 배우게 (PlayMode 246/246).**
  - **사용자 발견**: 메카닉을 골랐는데 전문화 탭에 마법사 트리가 뜨고, 사냥에선 메카닉 공격이 나가고, 로비로
    돌아오니 캐릭터 선택이 마법사로 돼 있었다.
  - **원인**: 선택 캐릭터의 출처는 세이브(`PlayerProfile.character`)인데 키트(`PlayerRig`)가 따로 놀 수 있었다 —
    ① 프로필이 통째로 바뀔 때(자동 불러오기 — `AutoSave.Awake`와 `PlayerRig.Awake` 순서 미보장, 타이틀 "새 원정",
    로비 "전체 초기화") 키트를 다시 맞추지 않았고, ② 이미 켜진 키트를 다시 고르면 `Select`가 프로필을 안 고치고
    끝났다. 전문화·캐릭터 탭은 프로필을, 사냥은 키트를 보니 서로 다른 캐릭터가 된다.
  - **수정**: `PlayerRig.Update`가 프로필의 캐릭터를 따라간다(키트 없는 캐릭터면 프로필을 지금 키트로 되돌림),
    `Select`는 같은 캐릭터여도 프로필을 다시 쓴다. 테스트 `PlayerRigProfileSyncTests` 3개.
  - **메카닉 전문화**: `PlayerProfile.gunnerBranch/gunnerTier` + `TryLearnGunnerTier`(원본 `learnSkill` 규칙, 층 비용
    1~5) — `GunnerBranch` enum은 세이브에 들어가야 해서 Core로 옮겼다. 시간 회귀 때 비우고 각인의 봉인이면 유지
    (원본 doRebirth는 모든 무기의 빌드를 비운다). 로비 전문화 탭이 **지금 고른 캐릭터**의 트리를 그린다(마법사/메카닉,
    그 외엔 "아직 없음"). `GunnerAttack`의 임시 인스펙터 필드(`branch`/`tier`)는 없앴다 — 이제 프로필만 본다.
  - 업적: 원본대로 `spec1`(어느 캐릭터든 1층)·`specAll`(어느 캐릭터든 5층)·`mechanic5` 추가 — 섬영 항은 트리가 생기면.
  - 같이 발견한 "보스 격파가 다음 사냥 직후 뜨는" 버그는 원인만 확인하고 아직 안 고쳤다(위 "확인 필요").

- **2026-09-28 (6)** — **[나] 플레이어 크기 1.00 → 0.50(몬스터와 1대1) + 공격 높이를 원본대로 "발" 기준으로 (PlayMode 241/241).**
  - 사용자 지시: "캐릭터가 너무 크다, 몬스터랑 1대1 크기로" → `EntitySizeConfig.PlayerHeight` 0.50(고블린 높이와 같음).
  - 씬에 `PlayerRig.spriteHeight: 1`이 직렬화돼 있어서 상수만 바꾸면 게임에 반영이 안 됐다 →
    `PlayerRig.Awake`에서 상수를 읽게 했다(씬 파일은 무변경).
  - **원본 `p.y`는 발이다**(`entRect` :1003). 그런데 Unity 기준점은 몸 중심이라 `p.y - 38`(메카닉 총구)·
    `p.y - 36`(마법탄)을 중심에서 재고 있었다 → **키 0.5 고블린 머리 위로 공격이 지나갔다**(크기를 줄이기 전에도).
    `Characters/PlayerBody.Feet`을 만들고 메카닉(총알·빔·설치기·드론)과 마법사(마법탄·아래 조준 중력점)를
    발 기준으로 바꿨다. 마법사 중력점은 "중심에서 0.34 **아래**"로 옮겨져 있던 걸 원본대로 "발에서 0.34 **위**"로.
    마법사 수정은 사용자 확인 후 진행("마법사도 고치고").
  - 테스트 +3: 메카닉·마법사가 같은 바닥의 고블린 크기 적을 정면으로 맞히는지, `Feet` 계산.
  - 검증: 사용자가 에디터를 켜 둔 상태라 `C:\dev\chrono-savior_verify`(git worktree, 분리된 HEAD)에 같은 변경을
    올려 배치로 전체 실행 — 241/241. (CLAUDE.md 협업 규칙 7 "다른 폴더에서 실행" 방식)
  - 아직 발 기준으로 안 바꾼 곳(영향 작음): 마법사 순간이동 궤적(원본 `p.y - 28`, 키 0.5에선 차이 0.03)·
    대붕괴 탐색 중심(원본 `p.y - 42`, 탐색 반높이 4.2라 영향 미미). **섬영 키트도 원본 `p.y - N`을 쓰면
    `PlayerBody.Feet`에서 잴 것.**

- **2026-09-28 (5)** — **[나] 단계 2 착수: 메카닉 스킬트리 로직 (`feature/gunner-tiers`, PlayMode 238/238).**
  - 사용자 지시: "메카닉 로직만". 팀원이 섬영 작업 중이라 **`Characters/Gunner*`와 새 테스트 파일만** 만들고 고쳤다 —
    이동(`CharacterMover2D`)·도형·마법사·`PlayerProfile`·`LobbyScreen`·씬·`BuildPartAScene`은 무변경.
  - 원본 `SPEC.gunner`(project_test.html:915) 두 갈래 5층 전부를 코드 기준으로 옮겼다(설명문과 다른 곳은 코드를 따름 —
    설치기 1층부터 3개·링크·장판, 충전 스택은 1층부터 드론 지속시간으로 전환):
    - **레이저 빌드**: Z를 누르는 동안 관통 광선(`updateGunnerBeam` :2224) — 3층부터 콘 안 적에게 유도, 5층 곡선.
      적중마다 충전 스택 +1. X는 스택을 전부 써서 레이저 드론 소환(`summonLaserDrone` :2363, 5층 2기, 4층부터 추적탄).
    - **설치기 빌드**: Z는 0차 총알 + 적중 10회마다 부품 1개(런 시작 시 1개). X는 부품 1개로 설치기(`placeGunnerTurret`
      :2349, 한도 3/4/5, 초과 시 가장 오래된 것 교체). 2개 이상 링크되면 연결선 위·닫힌 도형 안에 장판 피해(:3766).
    - 수치는 전부 `GunnerSpecConfig` 한 곳. 새 파일: `GunnerSpecConfig`·`GunnerLaserBeam`·`GunnerDrone`·`GunnerTurret`·
      `GunnerField`·`GunnerTargets`. `GunnerBullet`에 유도·스택 적립 추가, 관통을 다 쓴 뒤 같은 물리 스텝에
      한 번 더 맞던 문제도 막았다(원본은 적중 즉시 제거).
  - **테스트 21개 신규**(`GunnerSkillTreeTests`) — 수치가 아니라 실제로 적이 맞는지로 확인: 빔 사거리·등 뒤 제외·
    3층 유도·5층 곡선, 스택/부품 규칙, 드론 소환·교체·사거리, 설치기 부품 소모·위치·쿨다운·한도 교체·반경,
    링크/내부 장판(링크 한도 밖이면 연결 안 됨), 볼록 껍질·점-다각형 판정. 배치로 **PlayMode 전체 238/238 통과**.
  - 씬 재생성(`BuildPartAScene.Build`)은 **돌리지 않았다** — 씬은 이번에 바뀔 게 없고, 돌리면 씬 파일이 통째로 바뀐다.


- **2026-09-28 (4)** — **`feature/blade-tier0` → `main` 병합 완료. 단계 1 종료.**
  - 사용자가 팀장한테 소유권 밖 수정 3건(`PlayerHealth.Heal`·`MageSkillEffects.cs` 중력장 버그·
    `BuildPartAScene.cs` 섬영 부착)을 확인받고("확인했어") GitHub Desktop으로 병합 진행.
    커밋은 작업별로 4개로 나눠서 올림(섬영 0차 구현 / 중력장 버그 수정 / 씬 부착 / 문서).
  - 병합 후 배치로 PlayMode 전체를 다시 돌려 **217/217 통과 재확인**(중간에 Unity 에디터가 열린
    채로 배치를 돌려 테스트가 멈춘 적이 있었는데, 에디터를 닫고 재실행해서 해결된 것으로 보인다).
  - **이로써 단계 1(모든 캐릭터 0차 + 모든 몬스터)이 종료됐다** — 드루이드 제외, 나머지는 전부
    `main`에 있다. 다음은 단계 2(캐릭터별 5차까지) — 팀원 쪽은 섬영 tier1+, 팀장 쪽은 메카닉
    스킬트리.

- **2026-09-28 (3)** — **[팀원, 소유권 밖 수정] `BuildPartAScene.cs`에 `BladeCombat` 부착 — 사용자 지시로 진행.**
  - 사용자가 "컴포넌트 부착 지금 하자"고 직접 지시. `Assets/Editor/BuildPartAScene.cs`를 열어보니
    마법사·메카닉 키트를 붙이는 바로 그 자리에 "섬영·드루이드 키트(팀원 작업)가 생기면 여기에
    같이 붙일 것"이라는 주석이 이미 있었다 — 팀장이 미리 자리를 비워둔 지점.
  - `go.AddComponent<BladeCombat>();`를 그 자리에 추가. 드루이드는 기획 제외라 더 안 붙인다는
    주석도 같이 남겼다. `rig.characterSprites`/`characterColors` 배열은 이미 4칸(캐릭터 4종) 다
    채워져 있어 손댈 게 없었다(섬영 색은 이미 "흰빛"으로 지정돼 있었음).
  - **`Assets/Scenes/CombatCore.unity`·`Assets/Editor/BuildPartAScene.cs`는 `docs/worksplit.md` 8절상
    팀장 전담 파일이다** — 소유권 밖이지만 사용자가 명시적으로 지시해서 진행했다. `main` 병합 전
    팀장 확인 필요.
  - 사용자가 Unity 에디터에서 `Tools > ChronoSavior > Build Part A Scene` 실행 + 씬 저장까지 마침 —
    **로비 캐릭터 선택에 섬영이 정상적으로 뜨고 고를 수 있는 것까지 확인됨("잘 나오네", 2026-09-28).**
    섬영 0차가 처음으로 실제 씬에서 눈으로 확인됐다 — 관성 이동/회전베기 실플레이 검증은 아직
    안 했으니 다음에 직접 움직여보고 이상 있으면 알려줄 것.

- **2026-09-28 (2)** — **[팀원, 소유권 밖 수정] 중력장이 항상 맵 맨 밑바닥에만 생기던 버그 수정.**
  - 사용자가 실제 플레이 중 발견: 마법사 중력 빌드로 어느 층에서 중력탄을 터뜨려도 중력장이 항상
    맵 1층 바닥에만 생김.
  - **원인**: `MageSkillEffects.DetonateGravityOrb`의 착탄 지점 Y 클램프가 원본 JS
    `y = Math.min(y, groundY - 20)`(project_test.html:2023 부근)를 부호 그대로 베껴왔는데, 원본은
    **Y+가 아래인 캔버스 좌표계**라 이게 "바닥 아래로 못 내려가게" 막는 상한이었다. 이 Unity 포팅은
    Y+가 위(`FieldBounds.GroundY = 0f`, 발판이 위로 갈수록 Y가 커짐)인데 부호를 안 뒤집고
    `Mathf.Min`을 그대로 써서, `GroundY - 0.2 = -0.2`가 모든 유효 Y(≥0)보다 항상 작으니 **폭발
    지점이 무조건 -0.2로 강제되고 있었다** — 몇 층에서 터뜨리든 결과가 같았던 이유.
    같은 파일 안 `MageAttack.cs`의 순간이동 착지 클램프(`Mathf.Max(toPos.y, FieldBounds.GroundY)`)는
    이미 올바르게 방향을 뒤집어 놨던 걸 보고 패턴을 확인했다.
  - **수정**: `Mathf.Min(pos.y, GroundY - clearance)` → `Mathf.Max(pos.y, GroundY + clearance)`.
    "바닥보다 아래로는 못 내려간다"는 원본 의도는 그대로 유지, 실제 착탄 층 Y는 이제 그대로 쓰인다.
  - 기존 `MageSkillTreeTests`(중력 관련 5개)는 착탄 Y값 자체를 검증하지 않아(개수·hp·스택만 확인)
    이 수정으로 깨지지 않는 것 확인. **배치 재검증은 아직 안 함 — 사용자 확인 필요.**
  - **`docs/worksplit.md`상 팀원 담당 파일이 아니다**(`Combat/MageSkillEffects.cs`는 마법사 스킬,
    팀장 소유) — 사용자가 "바로 고쳐도 문제없으면 고쳐달라"고 명시적으로 지시해서 진행했다.
    `main` 병합 전 팀장 확인 필요.

- **2026-09-28** — **[팀원] 섬영 0차 재작성 (`feature/blade-tier0`) — 드루이드는 기획 제외, 구 브랜치 폐기 (PlayMode 217/217).**
  - **드루이드가 기획에서 빠졌다**(사용자 확정) — `DruidAttack.cs`는 더 이상 만들 필요가 없다.
    단계 1 남은 조각은 이제 섬영 하나뿐.
  - **구 브랜치(`feature/blade-druid-tier0`) 작업이 사라져 있었다.** 09-12·09-23·09-28 세 번의
    확인 시점마다 로컬 체크아웃을 직접 대조했는데, 어느 시점부터 `BladeCombat.cs`·`DruidAttack.cs`·
    `PlayerHealth.Heal()`이 전부 없어지고 로컬이 09-12 이전 `main` 상태로 되돌아가 있었다
    (원인 불명 — 리베이스/체크아웃 실수로 추정되나 확정 못 함). 복구를 더 시도하는 대신
    **사용자 판단으로 그 브랜치는 버리고 지금 `main` 기준으로 새로 쓰기로 함** — 사용자가 GitHub
    Desktop에서 구 브랜치를 삭제하고 `main`에서 `feature/blade-tier0`를 새로 만듦.
  - **재작성 전 공유 파일 재확인**: `PlayerRig.cs`가 팀장 쪽에서 바뀌어 있었다(스프라이트 표시용
    `ApplySprite()` + `SelectNext()` 순환 전환 추가) — `ICharacterKit` 계약 자체는 그대로라 섬영
    구현엔 영향 없음. `CharacterMover2D`/`ICharacterKit`/`CharacterId`는 무변경. `PlayerHealth.cs`는
    예상대로 `Heal()` 없는 원본 상태로 되돌아가 있었다.
  - **`BladeCombat.cs` 재작성** — 원본 `bladeMove`/`bladeSpinTick`/`bladeLifesteal`/`bladeDmgMult`/
    `bladeDirInvuln`(project_test.html:2420~2517)을 줄 번호 다시 대조해서 옮겼다:
    관성 이동은 `CharacterMover2D`의 Inertial 모드가 맡고 이 키트는 매 프레임 `MoveScale`(이속 캡,
    `bladeMsK`)만 넣는다 · 회전베기(Z, cd0.13/dmg0.42/r1.05) · 속도→피해(정지×1→최고속×2.4,
    100% 넘긴 이속은 surplus로 추가 환산) · 흡혈 15%(회전베기 총 피해 기준) · 방향키 상시 피격무적
    (티어 무관 — `GrantInvuln`을 매 프레임 갱신하는 근사, 한계는 코드 주석에 명시).
    **재작성하며 하나 더 반영함**: `Core.CombatModifiers.MoveSpeedMultiplier`(성소 버프의 플레이어
    이속 배수)가 이미 존재하길래 `bladeMsRaw` 계산에 곱해 넣었다 — 예전 버전엔 없었을 수도 있는
    항목이라 참고용으로 남긴다.
  - **`PlayerHealth.Heal(float)` 다시 추가** — `min(maxHp, hp+amount)` 클램프뿐인 최소 구현(이전과
    동일한 결정, 사용자 확인 이력 있음). **팀장 확인 필요**(공용 파일) — 아래 "확인 필요" 참고.
  - **`BladeCombatTests.cs` 7개 신규**(리플렉션으로 `SpinAttack(float)`/`SpeedDamageMultiplier(float)`/
    `ApplyDirectionalInvuln(bool)` 직접 호출 — `Z`/방향키 실제 입력은 시뮬레이트 불가라
    `GunnerAttackTests`/`PlayerAttackTests`와 같은 관례를 따름): 캐릭터/이동모드 선언, 공격속도에
    따른 쿨다운 스케일, 정지·최고속 피해배수(1×/2.4×), 반경 안 피해 + 스폰무적/사거리밖 스킵,
    흡혈량(피해 합계의 15%), 방향키 홀드 시 무적 부여.
    **사용자가 배치로 PlayMode 전체를 돌려 확인 — 217/217 통과, 컴파일 에러 없음(2026-09-28).**
  - **아직 안 한 것**: 씬에 `BladeCombat` 실제 부착(팀장 소유 파일), `main` 병합(팀장 확인 후).
    Oct 14 프로토타입 완성 목표 하에서의 전체 일정 재조정은 팀 연락 결과가 오면 다시 정리.

- **2026-09-12** — **원격 브랜치 정리 + 팀원 진행 확인.**
  - `origin/feature/run-cycle-impl` 삭제. 이건 **내가 09-10 새벽에 만든 WIP 세이브포인트**였다
    (컴파일이 깨진 상태로 중간 저장 + 이어서 할 일을 커밋 메시지에 남긴 것). 그 뒤 런 사이클을
    제대로 완성해 `main`에 병합했으므로(`9d5dd80`·`808e323`) 고유 커밋이 0개다.
    삭제 전에 `git merge-base --is-ancestor`로 `main`이 해당 커밋을 포함하는지 확인했다.
  - **정정**: 09-10 문서에 이 브랜치를 "팀원이 올린 마지막 흔적일 수 있다"고 적었는데 **틀렸다.**
    작성자가 내 계정이었고, 같은 날 확인한 팀원 커밋 8개 목록에도 없었다.
  - **팀원 진행 상황**: 원격 브랜치·PR·포크·전체 ref를 훑어본 결과 **섬영·드루이드 작업은 아직
    올라오지 않았다.** `Blade*`/`Druid*` 파일은 모든 ref를 통틀어 한 번도 추가된 적이 없고,
    팀원 마지막 커밋은 **2026-09-08**(`1d940d6`)이다. PR 0개, 포크 없음.
  - 남은 stale 브랜치 4개는 전부 팀원 것이라 손대지 않았다.

- **2026-09-10 (4)** — **원본 편차 10건 수정 · UI 가독성 · 덩치 정리 (PlayMode 196/196).**
  - **감사에서 한 가지 패턴이 보였다: 10건 중 5건이 "값은 정의해 놓고 호출부를 안 만든 것"이었다.**
    쿨감 아이템·살기 공속·성소 스폰 보호·보스 레벨 하한·구운 그림 3장. 상수도 함수도 멀쩡히 있으니
    **컴파일러도 기존 테스트도 아무 말을 안 한다** — 아무도 "그 값을 쓰는지"는 안 보기 때문이다.
    → `OriginalFidelityTests.DefinedApis_AreActuallyCalledSomewhere`가 **소스를 직접 훑어** 정의 파일
    밖에 호출부가 있는지 본다. 리플렉션으로는 못 잡는다(안 불리는 메서드도 타입엔 멀쩡히 존재한다).
    이 검사가 처음 돌자마자 하나 잡았다 — 목록에 넣은 `SplitSpawnProtect`가 같은 파일 안에서만
    쓰여서, "정의와 사용처가 같은 파일인 건 넣지 않는다"는 기준을 주석에 못 박았다.
  - **고친 편차**: 보스 레벨 페널티 하한(원본은 보스만 0.5, `:1652`) · 쿨감 아이템 미연결 ·
    구슬 경험치 배수 누락(`:4466`) · 웨이브 상한이 보스·성소까지 셈(`:3978`은 둘을 제외) ·
    보스 부하가 슬라임 꼬마 슬라임용 0.35초 보호를 받음(원본은 기본 2초, `:4278`) ·
    성소 4건(스폰 보호 미적용 / 보스전에도 등장 / 보호 중에도 적 버프 / 살아 있으면 타이머 정지).
  - **작업 중 테스트가 두 개를 더 잡았다**: ①스폰속도 아이템을 보스전 잡몹 간격에도 곱하고 있었다
    (원본 `:4444`는 `minionInterval`을 그대로 쓴다). ②보스전 잡몹 게이트가 원본과 구조가 달랐다 —
    원본은 `if (잡몹 < 4) spawnWave(2)`인 **문지기**인데, 상한을 웨이브 크기로 넘기고 있었다.
  - **`EnemyMove.isStructure` 추가** — 성소를 `enabled = false`로 세웠는데, 원본은 `spawnInvuln`을
    깎은 **뒤에** 성소를 건너뛴다(`:4023`→`:4024`). 컴포넌트를 끄면 Update가 안 돌아 스폰 보호가
    영영 안 풀린다.
  - **UI 가독성**(사용자 지적: *"로비 버튼도 투명하고 흰 글씨인데 배경이 몬스터 잡는 화면이라 보기 힘들다"*) —
    IMGUI 기본 스킨이 **밝은 판에 검은 글씨**를 전제로 만들어져 있는 게 원인. 원본이 이 문제를 푸는
    방식은 **자리마다 다르다**: ①읽어야 할 덩어리는 판으로 덮고(로비 본문 `rgba(14,11,20,.92)` `:180`,
    결과 화면은 화면 전체 `rgba(5,4,10,.88)` `:223`), ②덮을 수 없는 헤더·HUD는 글자에 그림자
    (`text-shadow:0 1px 2px #000`), ③HUD 수치는 바로 보여준다(바 자체가 작은 대비 영역이 된다).
    HUD에 판을 깔면 정작 봐야 할 사냥터가 가려지니 셋 다 필요하다. → `UI/UiTheme`.
  - 결과 화면은 가운데 420×260 상자에서 **화면 전체**로 바꿨다(원본 `#result`는 `inset:0`).
    막은 디자인 좌표가 아니라 **실제 화면 좌표**로 그린다 — 16:9가 아니면 레터박스로 사냥터가 비친다.
  - HUD는 원본 배치 그대로(좌상단 바 2개+정보줄, 상단 가운데 타이머, 우상단 콤보, 우하단 안내).
    콤보 라벨은 콤보 수가 아니라 **지금 배수**를 보여준다(원본 `:1627`). 처치 줄에 지역 토벌
    진행도가 붙었다(`:6271`).
  - **덩치**(사용자 지적: *"성소가 너무 작다 / 몬스터는 반으로 / 플레이어는 1.5배"*) —
    성소가 작아 보인 진짜 원인은 프리팹 기본 스프라이트가 **32×32짜리 내장 이미지**라, 거기 맞춰
    손으로 고른 `localScale`(1.3×1.9)이 실제로는 0.42×0.61유닛이었던 것 — **고블린보다도 작았다.**
    값이 세 군데(EnemyData·PlayerRig·스포너)에 흩어져 있어 비교가 안 되던 게 근본 문제라
    **`Core/EntitySizeConfig` 한 곳으로 모았다.** 몹은 원본 크기(반지름 0.25), 성소·보스는 원본
    크기(0.64×0.96 / 1.30×1.50), 플레이어만 사용자 지정 1.5(원본의 2.7배 — 문서에 명시).
  - 문서 정리: `HANDOFF.md` 재작성(절 번호가 1→9→8→7로 꼬여 있었고 "범위 밖"이 전부 옛날 내용),
    `docs/worksplit.md`에서 끝난 "로비 — 다음 작업" 절 삭제 + 확정 사항 갱신 + 신규 계약 3건 추가.

- **2026-09-10 (3)** — **성장 고리 완성: 구슬 · 성소 · 지역진행+보스 · 스프라이트 · 낙하/보스무대 ·
  시간 회귀 · 아이템/가챠 · 업적 (PlayMode 187/187).**
  - **경험치 구슬** — 50마리째마다 드랍. 획득량이 고정값이 아니라 **현재 레벨 필요 경험치의 25%**라
    후반에도 의미가 유지된다.
  - **성소** — 버프 방향이 둘이다: 살아 있으면 **적**이 강해지고, 부수면 그 힘이 **플레이어**에게
    15초간 넘어온다. 한쪽만 넣으면 "빨리 부술수록 이득"이라는 긴장이 사라진다.
  - **지역 진행도 + 보스** — 100마리 토벌 → 보스 해금 → 격파 → 다음 지역. 임시 전체 개방
    (`debugUnlockAllRegions`)을 **삭제**했다. 보스는 발판 위로 도망가면 원거리로 전환하고,
    내려찍기는 충격파 + 발밑 즉시 판정을 둘 다 한다(둘 중 하나만이면 발밑이 안전지대가 된다).
  - **프로토타입 그림** — 원본엔 이미지 파일이 0개다(전부 Canvas 드로잉 코드). 로컬 HTTP로 띄워
    `draw*()`를 호출하고 알파 크롭해 PNG 14장으로 구워냈다. 콜라이더와 스프라이트가 같은
    GameObject에 있어 `localScale`이 둘 다에 걸리므로, **콜라이더 radius를 역으로 나눠** 월드
    반지름을 유지한다. 절차: `docs/prototype-sprites.md`.
  - **아래키 관통 낙하** — 4층 맵인데 내려올 방법이 걸어서 떨어지기뿐이었다. 레이어를 끄면 적까지
    통과하고 플레이어 콜라이더를 끄면 바닥까지 빠져서, **밟고 있는 원웨이 발판만** 콜라이더 쌍으로 무시한다.
  - **보스 전용 무대** — 맵 2600→1800, 발판 15→3개. 좁은 무대에서 피하는 게 보스전 설계다.
    바닥 스폰 그리드도 맵 폭을 따라 줄어든다(고정 배열이면 맵 밖에 스폰된다).
  - **시간 회귀** — 입장료·몹 체력이 지수라 한 생의 강화만으로는 반드시 벽에 부딪히고, 그 벽을 넘는
    유일한 수단이다. 장벽은 **세 개가 동시에** 걸린다(몹 체력 ×2.8 · 몹 피해 ×1.45 · 내 피해 ×0.62).
  - **아이템 35종 + 가챠** — 합연산과 곱연산을 갈라 집계한다(섞으면 후반 배수가 완전히 달라진다).
    가챠는 **등급을 먼저 뽑고 그 안에서 균등** — 등급이 곧 확률 손잡이다. 천장 20회.
    조건부 특수 아이템 11종은 피격 순간의 대상/플레이어 상태가 필요해서 아직 미연결(커밋 메시지에 목록).
  - **업적 32종** — 누적 통계는 회귀해도 안 지워진다. 판정할 수 없는 업적(메카닉·섬영 5층)은
    목록에서 뺐다 — 항상 거짓인 줄이 섞이면 버그인지 미구현인지 구분이 안 된다.
  - **원본 재대조로 잡은 편차 2건**: 살기(fury) 공속이 **어디에도 안 붙어 있었다**(원본은 `statAs()`
    안에 있다 — 스탯에 넣으니 앞으로 들어올 섬영·드루이드도 자동 적용). 첫 웨이브가 원본보다 3초 늦었다.

- **2026-09-10 (2)** — **전투 배수 체인 + 세이브/로드 (PlayMode 130/130).** 섬영·드루이드가
  붙기 전에 해두면 이득인 기반부터 처리했다 — 모든 캐릭터의 피해가 `DamageCalculator` 한 곳을
  지나가므로 **키트 쪽은 아무것도 안 해도** 콤보·살기·레벨페널티가 적용된다.
  - `Core/CombatModifiers` — 콤보(3초 창, 피해 +1.2%·골드 +0.8%/콤보) · 살기(처치당 피해 +0.8%,
    공속 +0.4%, 런 내내 누적) · 연쇄 처치(0.8초 안 3킬부터 골드 보너스) · 레벨 페널티 · 성소 버프 수신.
  - **레벨 페널티가 핵심 변화다** — 내 레벨이 몹보다 낮으면 레벨당 -5%(하한 25%)이고 **높아도 이득은
    없다**(상한 1). 상위 지역을 강화만으로 못 뚫게 만드는 장치라 완화하면 지역 압력이 사라진다.
  - 곱하는 위치를 나눴다: 대상과 무관한 항(콤보·살기·성소)은 `DamageCalculator`, 대상에 달린 항
    (취약·레벨페널티)은 맞는 쪽 `EnemyHealth`. 계산기가 대상 참조 없는 순수 함수라서.
  - 히트스톱은 `RunController.Hitstop()` — `timeScale`을 만지는 유일한 주체가 거기다.
    **지속 피해 틱엔 안 걸린다**(원본 `!opts.isBurnTick`) — 장판 위 적이 여럿일 때 틱마다 0.045초씩
    멈추면 게임이 사실상 정지한다. `IDamageable.TakeTickDamage()`를 새로 둬서 갈랐다.
  - `CombatEvents.EnemyKilled`를 **아무도 발행하지 않고 있었다** — 이제 `EnemyHealth.Die()`가 쏜다.
  - **세이브/로드** — `Systems/SaveService`(순수) + `AutoSave`(컴포넌트). 나눈 이유는 테스트다:
    자동 로드가 컴포넌트에 안 섞여 있으면 PlayMode 테스트가 개발자의 진짜 세이브를 덮어쓴다.
    기본값 위에 덮어쓰므로(`FromJsonOverwrite`, 원본 `Object.assign(defaultMeta(), d)`) 나중에
    필드가 늘어도 옛 세이브가 열린다.
  - **테스트가 잡은 것**: 레벨 페널티가 붙자 기존 테스트 4개가 깨졌다 — "최대체력+1" 오버킬이
    더 이상 즉사가 아니게 된 것이라, 페널티가 실제로 작동한다는 증거다.
  - `docs/original-parity.md`를 현재 상태로 전면 갱신했다(09-08 기준이라 읽으면 오해할 내용이 많았다).

- **2026-09-10** — **런 사이클 + 로비 UI (PlayMode 113/113).** 게임이 원본과 같은 흐름으로 돌게 됐다.
  - **런 사이클** (`Systems/RunController`) — `startRun`/`pauseRun`/`resumeRun`/`endRun`/`toLobby`
    (:4293·:4332·:4346·:4354·:4382). ESC는 **일시정지**고 로비로는 거기서 한 단계 더 간다(:1027).
  - **일시정지는 `Time.timeScale = 0`** (확정 설계). 원본은 한 개의 `frame()` 루프라 `dt=0`으로
    한 번에 멈추는데(:7169) 우리는 컴포넌트마다 Update가 따로 돈다. 이 방식 덕에 적·스폰너·투사체에
    `IsRunning` 가드를 하나도 안 넣어도 된다 — 그게 실제로 성립하는지 테스트로 못 박았다.
  - **`Core/RunTransient`** — 런 중 생성물(적·투사체·장판) 표식. `RunController`가 타입 목록을 들고
    다니면 새 투사체가 생길 때마다 고쳐야 하고 **빠뜨려도 아무 에러가 안 나서** 표식 방식으로 갔다.
    ⚠️ 섬영·드루이드 투사체에도 붙여야 한다.
  - **로비 UI** (`Assets/Scripts/UI/`) — 캐릭터 선택/스테이지/강화/전문화 4탭 + HUD + 결과 화면.
    IMGUI로 만들었다(렌더링·비주얼이 범위 밖이라 uGUI 씬 빌더 수백 줄은 어차피 나중에 갈린다).
    UI 층은 아래 층을 읽고 공개 메서드를 부르기만 해서, 나중에 uGUI로 바꿔도 이 층 밖은 안 바뀐다.
  - **임시방편 3종 삭제** — R키 부활(`PlayerDeathHandler`), Tab 캐릭터 전환·숫자키 강화·6/7 빌드
    선택(`PlayerDebugController`). 전부 원본에 없고, 이제 정식 자리가 생겼다.
  - **`RunProgress.RegionLv`가 진짜 지역 위임이 됐다.** 그동안은 "누적 처치 100 = 가상 지역"이라
    한 판 안에서 몹이 계속 세졌는데, 원본 주석 "몬스터 레벨은 지역에만 의존"(:3925)과 이제야 맞는다.
  - **눈에 안 띄었을 고장 3건**: ①결과 화면이 읽는 `RunState.Kills`/`GoldEarned`/`ExpEarned`에
    스포너가 값을 안 넣고 있었다(에러 없이 전부 0으로만 떴을 것). ②`CharacterMover2D.Teleport`가
    `rb.position`만 바꿔서 `transform`이 다음 물리 스텝까지 안 따라왔다. ③`BuildPartAScene`이
    `BuildRunController()`를 `NewScene()` 앞에서 불러 만든 오브젝트가 씬 교체와 함께 버려졌다.
  - 지역 해금은 원본 규칙(이전 지역 보스 격파)을 그대로 넣되, 보스가 없어 1지역에서 못 나가므로
    `debugUnlockAllRegions`로 임시 개방했다 — 보스 구현 시 삭제. 원본 규칙 자체는 테스트가 검증한다.

- **2026-09-10** — **마법사 스킬트리 전수 대조 + 누락 1건(중력 취약) 구현 (PlayMode 97/97).**
  사용자가 "마법사 1~5차를 구현해줘"라고 해서 **먼저 실제 상태를 확인**했더니 양쪽 갈래 5티어가
  이미 다 들어가 있었다(티어별 SP 학습 `TryLearnMageTier`, 효과 공식 `MageSpecConfig`,
  X 스킬 불길이동·대붕괴 전부). 원본 `SPEC.bow`(`:897`~`:914`)의 티어 설명을 한 줄씩 대조한 결과
  **딱 하나가 빠져 있었다 — 중력 계열의 취약(`vulnT`)**.
  - 원본: 중력점 안에 있으면 `gravityExpose += dt*(1+stack*0.16)`, 누적 1.25를 넘으면 취약 3초,
    취약한 적은 **모든 피해를 1.2배**로 받는다(`vulnMult` `:1663`). 4층 설명에 적혀 있지만
    **코드엔 티어 게이트가 없어서** 실제로는 중력 1층부터 걸린다 — 설명이 아니라 코드를 따랐다.
  - `Core/IVulnerable`(Combat이 Enemies를 못 보는 계층 규칙 때문에 필요) + `EnemyHealth` 구현 +
    `GravityWellZone`이 노출을 누적. 배수는 `EnemyHealth.TakeDamageWithKnockback` 한 곳에서 곱한다 —
    `DamageCalculator`는 대상 참조가 없는 순수 계산기라 거기선 못 곱하고, 호출부 10곳에 대상을
    넘기는 건 더 나빴다. 대신 반올림이 두 번 일어나 원본과 **드물게 1 차이**가 날 수 있다(주석에 명시).
  - `gravityExpose`는 원본에서 **감쇠하지 않는다** — 한 번 임계치를 넘긴 적은 이후 중력점에 닿을
    때마다 즉시 다시 취약해진다. 감쇠를 넣으면 중력 빌드 후반 체감이 달라져서 그대로 뒀다.
  - 나머지 티어는 전부 원본과 일치 확인(3층 "충전 없이도 착탄 폭발" = `charged || tier >= 3`,
    4층 쿨감 `0.78`/`0.68`, 5층 관통 +2·폭발 반경 +0.40·화상 4스택 등).

- **2026-09-09** — **몹 7종 행동 + 지역별 스폰표 + 엘리트 (PlayMode 94/94, `fb5e094`).** 단계 1의 몬스터 쪽 완료.
  - **종류별 행동을 인터페이스로 분리** — `IEnemyMotion`(수평)·`IEnemyVerticalMotion`(비행)·`IEnemyContactDamageModifier`(돌진 ×1.4). `EnemyMove`는 중력·발판 반전·넉백·접촉처럼 **타입 공통인 것만** 계속 맡는다(원본도 `updateEnemies`가 타입 분기 뒤에 공통 코드를 돈다, `:4112`~`:4148`). 고블린·오우거·꼬마 슬라임은 붙는 컴포넌트가 없다 — 수치만 다르기 때문(CLAUDE.md SO 규칙의 '수치만' 쪽).
  - **순환참조 회피** — 슬라임이 꼬마 슬라임을 낳을 때 `Enemies`(2층)가 `Systems`(3층) 스포너를 직접 부르면 컴파일이 통째로 깨진다. CLAUDE.md에 미리 확정돼 있던 대로 `Core/EnemySpawnRequestBus`로 요청만 던진다(식별자는 `string` 대신 `EnemyType` enum으로 바꿨다 — 오타가 컴파일에서 걸리게).
  - **`Instantiate` 뒤 컴포넌트 부착 함정** — 스포너는 인스턴스를 만든 **뒤에** 종류별 컴포넌트를 붙이는데, 그 시점엔 `EnemyMove.Awake`가 이미 끝나 캐시한 참조가 null로 남는다. `RefreshTypeBehaviour()`를 만들어 마지막에 부르게 했다. 안 부르면 박쥐이 중력에 떨어지고 멧돼지가 그냥 걷는, **에러 없이 조용히 틀리는** 상태라 전용 테스트로 고정했다.
  - **원본 재확인으로 잡은 편차 5건**: ①멧돼지 상태 전이 — 원본은 속도를 정한 **뒤에** 상태를 바꿔서(`:4065`~`:4082`) 예고 진입 프레임은 아직 걷고 질주 마지막 프레임은 한 번 더 질주한다(우리 쪽은 그 한 프레임이 0이라 끝에서 멈칫했다). ②몸집을 콜라이더 반지름으로만 주면 스프라이트는 그대로라 오우거가 "보이는 것보다 넓게 때리는" 몹이 된다 → `transform.localScale`로 통일하고 `EnemyMove.WorldRadius` 추가. ③이동속도 편차 `rand(0.9,1.1)`(`:3960`) 누락 — 없으면 한 웨이브가 한 덩어리로 몰려온다. ④초기 방향(`:3959`)·돌진 첫 쿨다운(`:3966`) 무작위 누락. ⑤꼬마 슬라임 스폰 Y가 지면 아래로 내려갈 수 있었다(원본 `Math.min(e.y, groundY)`).
  - **지역별 해금표** `Systems/EnemySpawnTable`(원본 `rollSpawnType` `:3933`) — 균등 랜덤을 대체. 꼬마 슬라임은 이 표에 **절대** 안 들어간다(슬라임이 죽을 때만). 몹 레벨 `enemyLv()`는 안 넣었다 — 표가 쓰는 유일한 조건 `lv>=4`가 지역 조건과 등가라서(`regionBaseLv` `:972`), 없는 개념을 새로 들일 이유가 없었다.
  - **엘리트** `Enemies/EnemyElite` 표식 + 스포너가 수치를 곱한다(8%, 체력×4·피해×1.5·크기×1.35·보상×5, **골드는 확률 무시하고 항상 드랍** `:1818`). 꼬마 슬라임은 승격 제외(원본 `noElite`). 8% 확률이 기존 테스트 기대값을 **가끔씩만** 깨뜨려서(EXP 320이 384로) `EnemySpawner.eliteChanceOverride`를 넣었다 — 음수면 설정값을 쓰고, 테스트·밸런스 실험에서만 0/1로 고정한다.

- **2026-09-09** — **단계 1 착수: 캐릭터 뼈대 + 메카닉 0차 + EnemyData SO 전환 (PlayMode 77/77).** 세 덩어리를 순서대로 `main`에 병합·push.
  - **캐릭터 뼈대(착수 전제)** — `Core/CharacterId` + `CharacterStats.StatMultiplier`(원본 `CHAR_STAT_MULT` `:1282`, 섬영만 1.5이고 **statAtk·statMaxHp에만** 곱한다), `CharacterMover2D.MoveMode.Inertial`(원본 `bladeMove` `:2454`), `Characters/PlayerRig`+`ICharacterKit`(원본 `updatePlayer` 무기별 분기 `:3509`), Tab 캐릭터 전환(임시). 키트를 컴포넌트로 붙이기만 하면 `PlayerRig`가 자동 등록해서 팀원이 그 파일을 고칠 필요가 없다.
  - **테스트가 실제 버그를 잡음**: JS `Math.sign(0)`은 0인데 Unity `Mathf.Sign(0f)`은 1이라, 정지 상태의 첫 입력이 "이미 달리던 중"으로 오판돼 baseSpeed에 한 프레임 가속이 더 붙었다(원본은 정확히 baseSpeed). 명시적 부호 비교로 교체.
  - **메카닉 0차** — `GunnerAttack`/`GunnerBullet`. 원본 `gunnerFire()`(`:2188`)의 `laserTier==0` 분기 그대로(cd 0.24/statAs, 탄속 13.2, 수명 0.62, 피해 statAtk×0.82, 관통 1, 넉백 kb:95를 총알 진행 방향으로). **0차엔 스택이 아예 안 쌓인다** — `addGunnerStack`이 갈래 미선택이면 즉시 반환(`:1414`).
  - **`EnemyData` SO 전환** — CLAUDE.md 규칙("2번째 적 종류를 만들기 전에 SO 전환을 끝낸다") 이행. `Core/EnemyData`+`EnemyType` 7종, `Assets/Editor/BuildEnemyData`가 원본 `CONFIG.enemyBase`(`:707`~`:714`)·넉백 배율(`:1678`) 그대로 에셋 7개를 생성. `DifficultyScalingConfig`에서 고블린 기본 스탯을 걷어내 **지역 배율만** 맡게 하고(원본도 `enemyBase[type] × scale` 두 층, `:3958`), `EnemySpawner`가 스폰 시 스탯·몸집·색·넉백저항을 주입 + 처치 보상도 종류별 값을 쓴다.
  - **테스트 2건의 숨은 문제도 같이 수정**: 총알 테스트가 적 콜라이더를 0.3으로 둬서 실제 게임에선 맞는 공격이 테스트에서만 빗나갔다(실제 프리팹은 0.5). 대붕괴 테스트는 3중첩 피해가 치명타를 만나면 고블린을 한 방에 죽여 파괴된 오브젝트를 참조하는 **플래키 테스트**였다 — "죽었거나 체력이 깎였거나"로 완화.
  - **남긴 판단**: 우리 포트는 플레이어·고블린을 원본(34×56, 42×46px)보다 크게(지름 1유닛) 잡아둔 계통 편차가 있다. 이번에 바꾸면 스폰 높이·충돌·기존 테스트가 한꺼번에 흔들려서, 고블린을 현재 값에 고정하고 **종류 간 상대 크기만** 원본 비율로 환산했다. 절대 크기 재조정은 별도 작업.

- **2026-09-09** — **회의 결과로 진행 순서 전면 재편 — "캐릭터·몬스터 폭 먼저, 깊이는 나중".** 기존 계획은 메타 시스템(런사이클→로비UI→세이브→배수체인→아이템)을 먼저 쌓는 순서였는데, 회의에서 **① 모든 캐릭터를 0차(=기본공격만)까지 + 모든 몬스터를 프로토타입 그대로 → ② 캐릭터 하나씩 5차까지 심화 → ③ 완성된 캐릭터부터 밸런스**로 바꿨다. 밸런스를 잡으려면 비교 대상이 다 있어야 하기 때문(캐릭터 하나만 깊게 파 놓으면 "캐릭터가 센 건지 몹이 약한 건지"를 못 가른다).
  - **"0차" 정의 확정**(사용자 확인): 각 캐릭터의 **기본공격만 있는 상태**. 원본이 `tier < 1`이면 X 스킬을 막는 그 상태다(`:2169`/`:2741`/`:3385`). 기본공격이 채우는 자원(메카닉 스택·드루이드 마나)은 기본공격의 일부라 같이 이식하되 소비처가 전부 X 스킬이라 0차엔 쌓이기만 한다.
  - **마법사는 이미 5차까지 끝나 있어 되돌리지 않는다** — 단계 2의 첫 번째 심화 캐릭터가 이미 마법사인 셈.
  - **분업 재배치**: 팀원이 캐릭터 2종(섬영·드루이드)을 맡으므로 균형상 **몹 7종·엘리트를 내가 가져왔다.** 도메인이 갈려서(나=`Enemies/`+`Characters/Gunner*`·뼈대, 팀원=`Characters/Blade*`·`Druid*` 신규 파일) 오히려 충돌이 없다.
  - **착수 전제 재정의**: 캐릭터를 4종으로 늘리려면 플레이어 뼈대가 먼저다 — `Core/CharacterId`(+원본 `CHAR_STAT_MULT` `:1282`, 섬영만 1.5이고 statAtk·statMaxHp에만 곱함), `CharacterMover2D` **관성 이동 모드**(원본 `bladeMove` `:2454` — 방향 전환이 감속이 아니라 "속도 유지한 채 즉시 반전"인 게 핵심), `PlayerRig`+`ICharacterKit`.
  - **원본 조사에서 확인한 것**: `CONFIG.blade.brake`(2200)는 정의만 있고 `bladeMove`가 실제로 안 쓰는 **죽은 설정값**이다(`CONFIG.souls`와 같은 종류) — 이식하지 말 것.
  - **캐릭터별 레벨/SP 분리(원본 `charProgress` `:1249`)는 단계 2로 미룸** — 0차 검증엔 지장이 없고, 지금 가르면 기존 코드·테스트가 광범위하게 바뀐다. `branch`/`tier` 일반화와 같이 처리한다.
  - **런 사이클은 폐기가 아니라 보류** — `HANDOFF.md`에 있던 스펙을 `docs/sprints/04-run-cycle.md`로 옮기고 "⏸️ 착수 전 보류, 단계 3 직전 실행" 배너를 달았다. 계약 4종은 이미 `main`에 있다.

- **2026-09-09** — **레포 전체 정리 — 낡은 문서·브랜치·죽은 참조 제거 + 인수인계 정비.** 사용자 지시("구버전 내용 싹 없애고, 인수인계 받은 쪽이 바로 재개할 수 있게"). 문서가 9개로 늘면서 **어느 게 최신인지 알 수 없는 상태**가 핵심 문제였다 — 특히 완료된 스프린트 스펙이 루트 `HANDOFF.md`에 그대로 남아 있어서, 새 세션이 읽으면 **이미 폐기된 결정(R키 부활·숫자키 강화)을 현행 스펙으로 오해**하게 돼 있었다.
  - **아카이브**: 완료된 `HANDOFF.md`(성장곡선 검증) → `docs/sprints/03-growth-curve.md`, `docs/sprint2-handoff-split.md` → `docs/sprints/03-growth-curve-worksplit.md`. 아카이브 4개 전부 상단에 "⚠️ 완료된 기록, 현재 스펙 아님" 배너를 달고, **뒤집힌 결정 2건은 표로 명시**(R키 부활·숫자키 강화 → 폐기).
  - **`HANDOFF.md` 신규 작성** — 현재 스프린트(런 사이클) 스펙. 원본 줄 인용·완료 기준(DoD)·범위 밖·이미 만들어진 계약 목록까지.
  - **`docs/ROADMAP.md` 삭제** — `docs/original-parity.md`와 내용이 겹쳐 어느 쪽이 최신인지 헷갈렸고, 2절(현재 구현 상태)·4절(스프린트 순서)은 이미 사실과 달랐다. 고유하게 쓸모 있던 "원본 위치 색인"만 `original-parity.md` 부록으로 옮김.
  - **죽은 참조 제거**: 존재하지 않는 `HANDOFF_sprint2_draft.md`를 가리키던 코드 주석, 이동된 `docs/sprint2-handoff-split.md`를 가리키던 코드/테스트 주석을 전부 현행 경로로 교체.
  - **`.gitignore` 구멍 수정**: `*_results*.xml`만 있어서 실제로 쓰던 `testresults_*.xml` 파일명이 안 걸렸다(매번 수동으로 지우고 있었음). `*results*.xml`로 확장.
  - **브랜치 정리**: `main`에 전부 병합된 로컬 브랜치 5개 삭제. `feature/run-cycle`의 WIP(`Core/IRunResettable`)는 계약 성격이라 `main`에 병합. 원격 stale 브랜치 4개는 팀원이 쓸 수 있어 손대지 않고 "확인 필요"에 남김.
  - **`PROGRESS.md` 재작성**: 완료된 체크리스트 3개·과거 분업 기록·이미 틀린 "확인 필요" 항목(예: "접촉 데미지 미구현" — 실제로는 구현됨)을 걷어내고 **작업 재개 방법(클론→읽는 순서→배치 검증 명령)** 섹션을 추가. 로그는 날짜 기록이라 전부 보존.

- **2026-09-08** — **원본 전수 대조 + 전체 분업안 문서화.** 사용자가 "원본이랑 똑같이 만들어달라고 했는데 지금 게임은 다르다"고 지적 — 확인해보니 맞았다: (a) **R키 부활은 원본에 없다**(죽으면 `endRun('dead')`→결과→로비, `:1927`. 부활은 아이템 '최후의 발악' 보유 시 자동 발동뿐, `:1917`), (b) **강화는 로비에서 하는 것**(ESC는 일시정지 `:1026`, 강화/전문화는 로비 탭 `:6974`)인데 우리는 인게임 숫자키로 대체해뒀다. 둘 다 스프린트 2에서 "런 사이클이 아직 없으니 테스트가 끊기지 않게" 넣은 임시방편이었는데, 그 임시방편이 원본과의 차이로 쌓이고 있었다.
  - **근본 원인**: 원본은 로비↔사냥(90초)↔결과를 오가는 게임인데 우리는 끝없는 전투 씬 하나뿐 — `state.scene`(`:1466`)·런 타이머·결과 정산·세이브가 통째로 없어서 위 두 문제가 파생됐다.
  - 원본 7199줄을 시스템 단위로 다시 훑어 현재 구현(30파일 2636줄)과 전수 대조 → **[`docs/original-parity.md`](docs/original-parity.md)** 작성. 비주얼/렌더링(원본 1734줄)은 사용자 확인대로 대조 제외.
  - 2026-09-08 채팅에서 확정했던 전체 분업(7항목/9항목)이 **어느 파일에도 안 남아 있어 통째로 유실**된 것을 발견. 상대 세션은 채팅을 못 보므로 문서에 없는 분업은 존재하지 않는 것과 같다 → `CLAUDE.md`에 **"분업안 — 작성 위치와 형식"**(필수 9항목: 머리말/착수전제/공유계약/트랙별담당/건드리는·안되는 파일/DoD/확정사항/병합순서/범위밖) 규칙을 신설하고, 그 형식대로 **[`docs/worksplit.md`](docs/worksplit.md)**(단일 living 문서)를 작성. 스프린트마다 새 분업 파일을 만들지 않기로 함.
  - **분업 축**: 나 = 게임 구조·플레이어·메타(런사이클→UI→세이브→배수체인→구슬→아이템/가챠/시간 회귀→메카닉), 팀원 = 적·월드·나머지 캐릭터(몹6종→엘리트→성소→보스→지역스폰→출혈→섬영→드루이드→비기). 씬(`CombatCore.unity`)·`BuildPartAScene.cs` 소유권은 나, 새 프리팹은 팀원 자유.
  - **다음**: 착수 전제 3파일(`GameState`/`RunState`/`CombatEvents`)을 `main`에 올리고 팀원에게 연락 → 런 사이클 착수.

- **2026-09-08** — **`Core/DifficultyScalingConfig.cs`로 스케일링/보상 상수 분리 — `feature/kill-rewards` 브랜치.** 팀원이 `docs/sprint2-handoff-split.md`에 "0. 착수 전 필독"을 추가해 지시: 원본(`project_test.html`) 밸런스 자체가 완전히 정리된 게 아니라서(예: 아무 데서도 안 읽는 죽은 설정값 `CONFIG.souls`/`CONFIG.scale.soulGrow`를 실제로 발견, `:701`,`:727`) 나중에 직접 세밀하게 조정할 가능성이 높다는 판단 — 그때 로직 코드를 안 뒤지고 숫자만 한 파일에서 바꾸게 하려는 목적. 값 자체는 변경 없음, 위치만 이동.
  - `Core/DifficultyScalingConfig.cs` 신설 — `KillsPerRegionLevel`(100)/`HpPerRegion`(2.15)/`DmgPerRegion`(1.4)/`RewardGrow`(1.42)/`OniBaseHp`(38)/`OniBaseDmg`(13)/`OniBaseExp`(8)/`OniGoldMin,Max`(5,10)/`GoldDropChance`(0.75) 상수 + `ScaledHp()`/`ScaledDmg()`/`RewardMultiplier()` 계산 함수. 문서에 있는 코드 그대로 사용.
  - `Systems/RunProgress.cs`에서 자체 `KillsPerRegionLevel` 상수 제거하고 `DifficultyScalingConfig.KillsPerRegionLevel` 참조로 교체.
  - `Systems/EnemySpawner.cs`에 하드코딩했던 필드 9개(`baseEnemyHp`/`baseEnemyDamage`/`hpPerRegion`/`dmgPerRegion`/`rewardGrow`/`baseExp`/`goldDropChance`/`goldMin`/`goldMax`)를 전부 제거하고 `ApplyRegionScaling()`/`HandleEnemyDied()`가 `DifficultyScalingConfig`를 직접 호출하도록 정리 — 로직 자체(SetMaxHp 경유, Died 구독, RegisterKill/AddExp/AddGold 순서)는 그대로.
  - **테스트도 매직넘버 제거**: `RunProgressAndRewardsTests.cs`의 기대값 계산(hp/dmg 스케일링, EXP)을 리터럴 대신 `DifficultyScalingConfig`의 상수·함수를 직접 참조하도록 갱신 — 나중에 Config 값이 바뀌어도 테스트가 안 깨지고 같이 따라간다.
  - **배치 컴파일·PlayMode 재검증은 이 세션이 직접 못 함 — 사용자 확인 필요.** 확인되면 `main`에 병합.

- **2026-09-08** — **트랙 A(처치 보상 + 난이도 스케일링) 구현 — `feature/kill-rewards` 브랜치.** `docs/sprint2-handoff-split.md` 트랙 A 스펙 그대로 반영, 0단계에서 준비된 `EnemyHealth.SetMaxHp()`/`Died`·`ProfileService.Current`를 그대로 사용.
  - `Systems/RunProgress.cs` 신설 — 가상 지역 레벨 정적 카운터(`FieldBounds`와 같은 패턴). `TotalKills`/`RegionLv`(=1+TotalKills/100, 원본 regionKillTarget project_test.html:699)/`RegisterKill()`/`Reset()`.
  - `Systems/EnemySpawner.cs`에 스폰 직후 훅 2개 추가: `ApplyRegionScaling()`이 `EnemyHealth.SetMaxHp(38×2.15^(RegionLv-1))`(필드 직접 대입 대신 반드시 SetMaxHp 경유 — CurrentHp 미갱신 함정 회피) + `EnemyMove.attackPower = 13×1.4^(RegionLv-1)`을 계산해 적용하고 `EnemyHealth.Died += HandleEnemyDied` 구독. `HandleEnemyDied`가 `RunProgress.RegisterKill()` + `ProfileService.Current.AddExp(round(8×1.42^(RegionLv-1)))`(항상 지급) + 75% 확률로 `AddGold(round(randInt(5,10)×같은 배율))` 호출(원본 killEnemy(), project_test.html:1793).
  - **건드리지 않은 것(계약대로)**: `Core/PlayerProfile.cs`(메서드 호출만, 필드·이름 변경 없음), `Characters/` 전체, `Enemies/EnemyHealth.cs`·`Enemies/EnemyMove.cs`(0단계에서 이미 준비된 훅/필드를 호출만 함 — 소스 수정 없음).
  - **테스트 신규 4건**(`Assets/Tests/PlayMode/Systems/RunProgressAndRewardsTests.cs`): `RegionLv` 100마리 단위 증가 검증, 스폰 시 hp/dmg 스케일링 공식 검증, 처치 시 EXP 결정적 지급 검증, 40마리 연속 처치로 골드 확률 드랍 통계적 검증(0드랍 확률 0.25^40≈0).
  - **컴파일 에러 1건 + 테스트 실패 1건 발견·수정**: 테스트 파일에 `using ChronoSavior.Systems;` 누락으로 `EnemySpawner` 타입을 못 찾은 컴파일 에러(사용자가 Safe Mode 진입 후 에러 메시지 전달해 확인) → using 추가로 해결. `SpawnWave_ScalesEnemyStatsByRegionLevel` 테스트가 "1마리만 스폰" 기대했는데 2마리 나옴 → `EnemySpawner.waveTimer` 기본값이 0이라 수동 `SpawnWave()` 호출과 별개로 그 프레임의 자동 `Update()`가 웨이브를 한 번 더 터뜨린 것(프로덕션 버그 아님, 테스트가 스포너를 새로 만들 때 흔히 걸리는 함정) — 테스트 헬퍼에서 `waveTimer`를 리플렉션으로 크게 밀어 자동 웨이브만 차단(컴포넌트 자체를 끄면 `aliveMonsters.RemoveAll(null)` 같은 다른 Update 로직까지 죽어서 다른 테스트가 깨짐).
  - **아직 못 한 것 — 사용자 확인 필요**: 이 세션은 이 컴퓨터에서 git/Unity 배치모드를 직접 실행할 수 없어(파일 읽기/쓰기만 가능) 배치 컴파일·PlayMode 테스트 실행·커밋은 전부 사용자가 GitHub Desktop/에디터로 직접 해야 한다. **팀원이 `docs/sprint2-handoff-split.md`에 "0. 착수 전 필독"을 추가해 스케일링/보상 상수를 `Core/DifficultyScalingConfig.cs`로 분리하라고 지시 — 이 `main` 병합 끝나는 대로 반영 예정(값 자체는 변경 없음, 위치만 이동).**
- **2026-09-08** — **트랙 B 완료: 레벨업 + 골드 강화 5종 + 파생 스탯 적용 (PlayMode 40/40).** `feature/level-gold-upgrades` 브랜치에서 작업, 착수 전 팀원(트랙 A) 커밋이 아직 없음을 `git fetch`로 확인.
  - **레벨업**: `PlayerProfile.AddExp()`가 원본 `gainExpMeta()`(`:1440`)를 그대로 옮김 — 초과분 이월, 한 번의 지급으로 여러 레벨 가능, 실제로 레벨이 오를 때만 `LeveledUp` 이벤트 발생.
  - **골드 강화**: `Core/GoldUpgrade.cs`(비용표, 원본 `upCost` `:1268`) + `PlayerProfile.TryBuyUpgrade()`. `Core/PlayerStatCalculator.cs`(파생 스탯 5종, 원본 `:1284~1288`).
  - **원본을 다시 읽어 확인한 비직관적 동작**(그대로 구현): 골드 강화(hp)를 사도 **즉시 반영되지 않는다** — 원본은 레벨업 때만(`:1850`) 최대체력을 재계산하고 풀피로 채운다. `PlayerHealth`가 `PlayerProfile.LeveledUp`을 구독해서 그 순간에만 재계산하도록 만듦(매 프레임 폴링이었으면 원본과 다른 동작이 될 뻔함 — 구현 전에 원본을 직접 실행 로직까지 추적해서 확인).
  - **스탯 연결**: `MageAttack`(공격력→`baseDamage`, 공격속도→`cooldown`, 매 프레임 프로필에서 재계산해서 자기 참조 누적 없음), `MageProjectile`(치명타 확률을 `PlayerStatCalculator`에서), `CharacterMover2D`(이동속도 배율). `Combat.DamageCalculator`에 치명타 확률을 인자로 받는 오버로드 추가(기존 호출부 하위호환 유지).
  - **확정 사항 구현**: `PlayerDeathHandler`(HP0 → 정지, `Revive()` 공개 메서드로 R키 처리와 테스트 양쪽에서 호출), `PlayerDebugController`(숫자키 1~5 구매 + `OnGUI` 디버그 표시 — 골드/레벨/강화단계/다음비용).
  - **테스트**: 신규 10건(레벨업 공식·이월·이벤트, 강화 비용 공식·구매 성공실패, 파생 스탯 공식, 치명타 확률 0/1 경계, 레벨업시에만 체력반영 통합, MageAttack 스탯반영 통합, 사망→정지→부활 통합). `Core.ProfileService`에 정적 싱글턴 오염 방지용 `Reset()` 추가하고 모든 신규 테스트가 `[SetUp]`/`[TearDown]`에서 호출(EnemyHealth 테스트 오염을 이미 겪은 것과 같은 함정 사전 차단).
  - **막혔던 것**: 1건 실패 — `CharacterMover2D`가 `Collider2D`를 요구하는데 테스트가 안 붙여서 `CheckGrounded()`에서 NRE. 테스트 버그였고 콜라이더 추가로 해결. 이동속도 통합 테스트 하나는 애초에 `Assert.Pass()`로 항상 통과하는 가짜 테스트라 삭제(Input 시뮬레이션이 안 돼서 실제 검증이 불가능했음 — 없는 것보다 정직하게 빼는 게 낫다고 판단).
  - 에디터 직접 플레이 확인, 팀원 트랙 A 완료는 아직.
- **2026-09-08** — **스프린트 2 초안 접수 → 검토 → 팀 분업 확정.** 팀원이 `HANDOFF_sprint2_draft.md`("성장곡선 검증" — 체력/피격무적·처치보상·레벨EXP·골드강화5종·가상지역레벨·검증방법)를 `origin/main`에 push.
  - **겹치는 작업 발견**: 초안 "1. 체력 시스템" 항목이 바로 아래 로그(같은 날짜, 원본 전수 분석 로드맵)에서 이미 `feature/health-damage`에 구현·검증까지 끝낸 것과 사실상 동일 범위. 이 사실을 확인하고 사용자에게 알림.
  - 초안이 "확인 필요"로 남긴 3건을 논의해 확정: HP 0 처리(정지+R키 재시작 — 원안의 "로그만"은 죽을 때마다 에디터 재시작해야 해서 검증 자체를 방해한다고 판단해 변경), 강화 입력(숫자키+`OnGUI` 디버그 표시 — 표시가 없으면 "체감 벽" 검증이 불가능해서 원안에 추가), `regionLv` 트리거(누적 처치 100마리당 1 — 원본 `regionKillTarget`과 가장 가까움, 시간/레벨 기준은 원본에 없는 설계라 기각).
  - **트랙 분업 확정**: 트랙 A(팀원, Enemies/Systems 도메인) = 처치 보상 + 난이도 스케일링. 트랙 B(나, Core/Characters 도메인) = 레벨업 + 골드 강화 + 스탯 적용. 근거: 팀원은 최근(`d27af46`) `Enemy_Base.prefab`/물리 세팅을 직접 다뤘고, 나는 `PlayerHealth`/`MageAttack`/`CharacterMover2D`를 이번 세션에서 직접 만들어 가장 잘 앎. 상세 분업표는 `docs/sprint2-handoff-split.md`.
  - **공유 계약**: `Core.PlayerProfile`(`level, exp, gold, spUsed, upgrades{atk,hp,ms,atkSpeed,crit}`, `as`는 C# 예약어라 `atkSpeed`로 대체) + `Core.ProfileService.Current` 정적 접근자. 트랙 A는 `AddGold()`/`AddExp()` 메서드만 호출(필드 직접 증가 금지 — 레벨업 판정은 트랙 B 소유). `EnemyHealth`에 스탯 배율 setter(`SetMaxHp` 등) 필요 — `Awake()`가 이미 돈 뒤 `maxHp` 필드만 바꾸면 `CurrentHp`엔 반영 안 되는 이 프로젝트 단골 함정 주의(RequireComponent 자동보충·AddComponent Awake타이밍과 같은 종류).
  - 이어서 0단계(`feature/health-damage` 병합)를 바로 진행 — 아래 이 로그 항목 참고.
- **2026-09-03** — **원본 전수 분석 → 포팅 로드맵 작성 + 스프린트 2(체력&데미지) 확정·구현.** 사용자가 "프로토타입 전체적으로 분석하고 어떻게 업데이트할지 문서로 작성"을 요청.
  - `docs/ROADMAP.md` 신설 — 원본 7199줄을 전 구간 훑어 시스템 전수 목록화(씬 4상태 머신 / 런 루프 / 전투 코어 / 캐릭터 4종 / 적 7종+보스 / 성장 3계층 / 시간 회귀·가챠 / 세이브), 현재 Unity 구현과의 갭, 의존성 기반 권장 스프린트 순서를 정리. *(→ 2026-09-09에 `docs/original-parity.md`로 통합되고 삭제됨)*
  - **검증**: 문서에 쓴 원본 인용 68개를 전부 실제 파일과 재대조해 일치 확인. 2절(현재 구현 상태) 주장도 코드로 검증(스크립트 10개, `UI` 폴더 없음, `Destroy()` 직접 호출 2곳, `IDamageable`/`GameInput`/`PlayerProfile` 미구현, `PlayerAttack` 씬 미사용, 보스 코드 전무). 작성 중 오류 1건 발견·수정(아이템 개수를 26종으로 잘못 적었으나 실제 35종 — 등급별 9/14/8/4).
  - **핵심 결론**: 거의 모든 시스템(보상·런 종료·원소·엘리트/보스 hp배수·아이템 스탯)이 체력에 의존 → 순서가 사실상 강제됨. 체력/데미지 → 런 사이클 → 세이브/로비까지 해야 "게임 루프"가 처음 성립.
  - 사용자가 이 순서를 승인하고 1번부터 착수 지시 → **스프린트 2(체력 & 데미지) 확정 후 구현.** 신설: `Core/IDamageable`(피격 인터페이스) · `Combat/DamageCalculator`(치명타 10%·배수 1.7·±10% 난수·최소 1) · `Enemies/EnemyHealth`(체력 38·넉백·피격 플래시) · `Characters/PlayerHealth`(체력 100·무적 0.9초·피격 반동). 공격 스크립트를 `Destroy()` 직접 호출 → `IDamageable.TakeDamage()`로 전환, `EnemyMove.TryAttack()` 빈 스텁 → 실제 접촉 데미지.
  - **원본을 다시 읽어 확인한 비대칭 2건**(그대로 구현): ① 적 넉백은 AI 속도에 *더해지는* 별도 성분 + 초당 9배율 감쇠(`:4021`,`:4056`) — 그냥 속도에 넣으면 `FixedUpdate`가 다음 프레임에 지운다. ② 반면 **플레이어 수평 넉백은 유지하면 안 된다** — 원본도 다음 프레임 이동 입력이 vx를 덮어써서(`:1548`, 피격 중 이동잠금 없음) 사실상 1프레임짜리다. 우리 `CharacterMover2D`도 vx를 덮어쓰므로 아무 처리 안 하는 게 원본과 같음. 수직 튕김만 남는다.
  - **원본과 어긋나 있던 것 하나 같이 수정**: 스폰 보호 중 적이 계속 움직이고 접촉 데미지까지 줬는데, 원본은 "상호 무적 — 움직이지도, 때리지도, 맞지도 않는다"(`:4022~4023`)로 갱신 자체를 건너뛴다. `EnemyMove`가 보호 중엔 AI·접촉·수평이동을 전부 스킵하도록 수정.
  - **테스트**: 신규 10건 추가(적 체력/스폰무적/넉백/투사체 통합/데미지 공식, 플레이어 체력/무적창/반동/사망이벤트/접촉). 기존 4건은 "한 방에 파괴"를 전제로 짜여 있어 새 동작에 맞게 갱신 — 각 테스트가 원래 검증하던 것(사거리·태그 필터, 관통 횟수, 스폰 무적)은 그대로 두고 기대값만 "파괴됨"→"피해 입음"으로 바꿨다.
  - **막혔던 것**: 1차 실행에서 8건 실패. 그중 `EnemyMove_Chases...`는 단독 실행하면 통과 → **테스트 오염**이었다(내 신규 테스트가 중력 켜진 적을 같은 좌표에 남겨서 다른 테스트의 몹을 물리로 밀어냄). 프로덕션 버그 아님. 신규 테스트에 `[TearDown]` 정리 + 중력 off + 스폰 무적 해제를 넣어 해결. 접촉 테스트는 Player(6)/Enemy(7) 레이어를 실제 게임과 동일하게 지정해야 겹친 상태가 유지된다(팀원이 만든 레이어 분리 덕).
  - PlayMode 30/30. `feature/health-damage` 브랜치에 커밋(`c4518ad`) — 당시엔 `main` 미병합. CLAUDE.md "문서 구조" 규칙대로 HANDOFF.md를 `docs/sprints/01-combat-core.md`로 옮기고 이 스펙으로 교체하려 했으나, 같은 날 팀원 초안이 도착해 스프린트 2 범위 자체가 위(9월8일 로그) 항목처럼 재확정됨.
- **2026-09-08** — **0단계 완료: `feature/health-damage` → `main` 병합.** 위 스프린트 2 구현을 그대로 `main`에 반영(`--no-ff` 병합). PROGRESS.md만 충돌(로그 두 버전 병합, "다음 할 일" 새로 씀) — 코드 파일은 전부 깨끗하게 병합됨. 다음은 `Core/PlayerProfile` 스캐폴딩.
- **2026-08-29** — **버그 수정: 플레이어·몬스터가 서로 겹치지 못하고 물리로 밀어내는 문제.** 사용자가 리팩터링 이후분을 직접 플레이해보다 발견해 지적. 원본(`project_test.html:4148` `updateEnemies()`)은 물리엔진이 없어 `rectsOverlap()`로 접촉만 검사해 `damagePlayer()`를 부르고 끝 — 겹쳐도 밀어내는 로직 자체가 없다. 반면 Unity 쪽은 발판 착지를 위해 Player·Enemy 둘 다 `Rigidbody2D`(Dynamic) + 막힌(non-trigger) `CircleCollider2D`를 쓰는데, 같은 물리 레이어(`Default`, 0번)라 겹치는 순간 Physics2D가 자동으로 밀어냈다 — 원본엔 없는, 실제 물리엔진 도입(2025-08-25) 부작용이었음(그동안 안 걸리다가 이번에 처음 지적됨).
  - 콜라이더를 트리거로 바꾸면 발판 충돌까지 깨지므로, 새 물리 레이어 `Player`(6)·`Enemy`(7) 신설(`CLAUDE.md` "번호/이름 예약표" 갱신) 후 Player 오브젝트·`Enemy_Base` 프리팹에 각각 배정, **Physics2D Layer Collision Matrix에서 Player×Enemy 충돌만 비활성화**(Player×Ground, Enemy×Ground는 유지)하는 방식으로 해결.
  - 접촉 데미지 판정은 원래도 물리 충돌과 무관하게 `EnemyMove.OverlapsTarget()`의 수동 거리 계산으로 처리되고 있어 코드 수정은 불필요 — 순수 프로젝트 세팅(TagManager/Physics2DSettings) 변경만으로 해결됨.
  - 사용자가 Unity 에디터에서 직접 레이어·콜리전 매트릭스 설정 후 플레이로 재확인 완료. 코드 변경이 없어 컴파일/PlayMode 테스트에는 영향 없음(재실행 안 함 — 다음 코드 변경 시 같이 재검증).
  - `main`에서 바로 진행(팀원이 동시에 이 레포를 안 건드리고 있음을 확인함, CLAUDE.md 협업규칙 3번 예외 — 이미 병합된 기능의 소규모 후속 수정).
- **2026-08-26** — **대규모 리팩터링 완료 — 폴더/네임스페이스/asmdef 분리 + `Monster`→`Enemy` 리네임.** 사용자가 "리펙터링 ㄱㄱㄱ"로 승인, CLAUDE.md "대규모 리팩터링 절차"(미병합 브랜치 0개 확인 → 진행 중 선언 → 단일 커밋 → 배치 검증 → 병합)를 그대로 따라 진행. 착수 전 미병합 브랜치 0개 확인(`feature/monster-combat`/`feature/player-field` 둘 다 `main` 대비 unique 커밋 없음).
  - **폴더 = 네임스페이스 = asmdef 이름 일치**: `Assets/Scripts/`를 `Core/World/Combat/Characters/Enemies/Systems` 6개 폴더로 분리(전부 `git mv`로 이동해 히스토리 보존), 각각 `ChronoSavior.<도메인>` 네임스페이스 + 같은 이름의 asmdef 신설. 계층(`Core`←`World`/`Combat`←`Characters`/`Enemies`←`Systems`)대로 `references` 설정, 같은 층(`Characters`↔`Enemies`)은 서로 참조 안 함. 기존 단일 `ChronoSavior.Runtime.asmdef`는 삭제.
  - **`Core/ISpawnProtectable.cs` 신설** — 리팩터 도중 실제 계층 위반을 발견: `MageProjectile`(`Characters`)·`PlayerAttack`(`Combat`)이 `MonsterMove`(`Enemies` 예정) 타입을 직접 `GetComponent`하고 있었다. `Enemies`를 모르는 도메인이 스폰 무적 상태만 물을 수 있게 `Core`에 인터페이스를 만들고 `EnemyMove`가 구현, 공격 스크립트는 `GetComponent<ISpawnProtectable>()`로 전환.
  - **`Monster`→`Enemy` 리네임**: `MonsterMove.cs`→`EnemyMove.cs`, `MonsterSpawner.cs`→`EnemySpawner.cs`(클래스명도 동일하게), `Monster.prefab`→`Enemy_Base.prefab`(내부 `m_Name`도 갱신). `BuildPartAScene.cs`의 프리팹 경로 상수·타입 참조 전부 갱신.
  - `Assets/Editor/BuildPartAScene.cs`도 `ChronoSavior.Editor` 네임스페이스로 감쌈 — **배치모드 `-executeMethod`는 이제 `ChronoSavior.Editor.BuildPartAScene.Build`처럼 전체 경로가 필요**(옛 짧은 이름은 "class could not be found"로 실패).
  - `Assets/Tests/PlayMode/`도 도메인별 하위 폴더(`Combat/Characters/Enemies/`)로 재배치, `MonsterSpawnAndMoveTests.cs`→`Enemies/EnemySpawnAndMoveTests.cs`로 리네임하며 내부 타입 참조 갱신, 전부 `ChronoSavior.Tests.PlayMode` 네임스페이스로 감쌈. `ChronoSavior.PlayModeTests.asmdef`의 참조를 옛 `ChronoSavior.Runtime` 대신 새 6개 asmdef로 교체.
  - **1차 배치 검증에서 실제 컴파일 에러 발견**: `EnemySpawnAndMoveTests.cs`에 `using ChronoSavior.Enemies;`를 빠뜨려서 `EnemyMove`를 못 찾음(CS0246) — 추가하고 재검증. 두 번째 시도에선 컴파일은 통과했지만 `-executeMethod BuildPartAScene.Build`(옛 이름)가 네임스페이스 이동 때문에 실패 — `ChronoSavior.Editor.BuildPartAScene.Build`로 고쳐서 씬 재생성 성공.
  - 최종 배치 컴파일 + PlayMode 테스트 전체 재실행 → **20/20 통과**(리팩터 전과 동일한 개수, 회귀 없음).
  - ScriptableObject 데이터 전환·`GameInput` 중앙화는 CLAUDE.md 규칙상 **이번 리팩터 범위 밖**(SO는 "2번째 무기/적 종류를 만들기 전" 시점으로, GameInput은 새 코드부터 — 둘 다 명시적으로 유보).
  - `CLAUDE.md`에 "문서 3종 동기화" 규칙 신설(사용자가 세 문서 갱신이 잘 안 지켜지는 것 같다고 지적) + "지금 프로젝트 상태"를 리팩터 완료 상태로 갱신.
  - `origin/main`에 이 리팩터 커밋 push까지 완료.
- **2026-08-26** — **"만들어진 것 전체를 원본과 대조" 전수 감사 — 플레이어 이동/점프 디테일 4건 발견해 이식.** 사용자가 지금까지 구현된 전체를 원본과 다시 대조해달라고 요청 → 원본 플레이어 업데이트 루프(`bowFire` 호출부 포함 3500~3560행)를 처음부터 재검토:
  - 원본에 `bladeMove()`(관성 가속 이동)가 있어서 "이것도 빠졌나" 싶었는데, 확인해보니 **블레이드 캐릭터 전용**(`if (meta.weapon==='blade') updateBladePlayer()`로 분기)이고 활(마법사, 우리 스코프)은 원래 즉시-속도 이동이 맞다 — 헛다리 아니었음, 기존 구현 그대로 유지.
  - **코요테 타임(0.10초)·점프 입력 버퍼(0.13초)** 완전히 빠져있었음(`CharacterMover2D`에 추가, 원본 `COYOTE_T`/`INPUT_BUF_T`) — 이전엔 "grounded인 바로 그 프레임에 keydown"만 인정해서 원본보다 조작감이 빡빡했다.
  - **차지 중 이동속도 50% 감소**(원본 `chargeSlow`) 완전히 빠져있었음 — `CharacterMover2D.SpeedMultiplier`를 추가하고 `MageAttack`이 매 프레임 갱신하도록 연결. 처음엔 `charging` 플래그를 프레임 끝에서 읽어서 테스트가 실패했는데(리플렉션으로 charging=true만 주입하면 같은 프레임에서 "방금 뗐다"로 오인돼 즉시 발사되며 charging이 다시 꺼짐), 원본처럼 프레임 시작 시점 상태를 기준으로 삼도록 순서를 바꿔서 해결 — 실제 게임에서도 더 정확한 순서.
  - **낙하 종단속도 15유닛/s**(원본 1500px/s) 상한 없었음 — 실제 물리 중력만 쓰면 최상단 발판(5.4유닛)에서 떨어질 때 이론상 ≈16.8유닛/s까지 나서 원본보다 세게 떨어졌다. `CharacterMover2D`/`MonsterMove` 둘 다 추가.
  - **필드 X 경계 여백**: 플레이어 0.24유닛(원본 24px), 몬스터 0.3유닛(원본 30px, 서로 다른 값) — 몬스터 쪽은 경계 clamp 자체가 아예 없어서 배회 중 필드 밖으로 나갈 수 있었다.
  - PlayMode 테스트 5건 추가(`MovementFidelityTests.cs`) — 코요테 타임 안/밖, 차지 감속, 종단속도, 경계 여백. 종단속도 테스트는 처음에 실패했는데, 물리 스텝이 클램프보다 한 스텝 늦게 반영돼 매 스텝 중력만큼(26×fixedDeltaTime≈0.52유닛/s) 일시 초과하는 게 정상이라 허용치를 그에 맞게 조정 — 실제 게임에선 감지 불가능한 서브프레임 오차. 전체 **20/20 통과**.
  - `HANDOFF.md` 1번에 상세 기록. 아직 에디터로 직접 확인 전, `origin`에도 push 안 함(로컬에 8개 커밋 쌓임 — 플레이 확인되면 한 번에 push 권장).
- **2026-08-26** — **카메라 크기를 원본 캔버스 비율(1280×720px)에 맞게 재계산.** 사용자가 "원본은 맵이 크고 넓직한데 여긴 너무 작아 보인다, 원본과 맵을 똑같이 만들어달라"고 지적 — 확인해보니 카메라 `orthographicSize=5.5`가 원본 캔버스 크기랑 아무 관계 없이 "발판이 다 보이는 정도"로 임의로 잡은 값이었다. 원본은 캔버스가 1280×720px 고정이라 항상 맵(2600px)의 49%만 화면에 보이는데(나머지는 스크롤로 드러남), 이전 값은 맵의 75%(19.6/26유닛)를 한 번에 보여주고 있었다 — 원본보다 훨씬 더 넓게 보여줘서 오히려 "안 커 보인다"는 역설이 생긴 것.
  - 100px=1유닛 규칙을 카메라에도 그대로 적용: 세로 절반 크기 = 720px÷100÷2 = 3.6유닛이 원본 그대로의 기준값. 다만 발판 층간 간격을 넓힌 우리 필드(사용자가 이미 명시적으로 요청한 편차, HANDOFF.md 1번)에 이 값을 그대로 쓰면 최상단 발판(5.40유닛) 위에 선 캐릭터 머리가 화면 위로 살짝 잘린다 — 그래서 하단 여백(바닥 아래 1유닛)은 원본 그대로 유지하고, 상단만 우리 발판 높이 기준으로 재계산해서 `orthographicSize=3.84`(원본 3.6에서 소폭 확대), 카메라 Y=2.84로 최종 확정.
  - 가로세로 비율은 유지돼 필드/화면 비(26/12.8≈2.03)가 원본(2600/1280≈2.03)과 일치 — 스크롤되는 느낌까지 원본과 같아짐.
  - `BuildPartAScene.cs`만 수정(씬 재생성), 코드 로직 변경 없어 PlayMode 테스트는 그대로 **15/15 통과**.
  - `HANDOFF.md` 1번에 재개정 기록. 아직 에디터로 직접 확인 전, `origin`에도 push 안 함.
- **2026-08-26** — **플레이어 기본공격(마법사) 사거리 재검증 + 판정 크기를 원본과 일치시킴.** 사용자가 "공격이 맵 끝까지 간다, 원본은 사정거리가 있는 걸로 안다"고 지적 → 원본 `bowFire()`와 화살 업데이트 루프(3595~3690행)를 다시 정밀 대조:
  - **사거리(life) 자체는 실제로 원본과 일치했다** — `life = B.range/B.speed`(880/1080≈0.8148초, 차지와 무관하게 고정)를 새 PlayMode 테스트(`Projectile_DespawnsAfterFixedLife_NotOnFieldEdge`)로 직접 검증: 예상 수명 전엔 살아있고, 8.8~11.4유닛(필드 26유닛의 절반 이하)만 이동한 뒤 정확히 그 시점에 사라짐. **버그 아님.** 원본 자체가 캔버스 1280px 중 사거리 880px(68.75%)라 화면 대부분을 가로지르는 게 원래 그렇게 설계된 것 — "맵 끝까지 가는 것처럼 보인다"는 원본과 같은 체감.
  - **진짜 빠져있던 것을 찾음 — 판정(히트박스) 크기**: 원본은 `rectsOverlap(x-20*size, y-15*size, 40*size, 30*size, ...)` — 40×30px(0.4×0.3유닛) 직사각형이고 `size=1+chargeK*0.9`로 차지할수록 커진다. 기존 구현은 반지름 0.5(지름 1유닛) 고정 원이라 원본보다 훨씬 크고 차지에 반응하지 않았다. `MageProjectile`을 `BoxCollider2D`(0.4×0.3, 차지 시 최대 0.76×0.57)로 교체, `MageAttack`도 `sizeMul=1+chargeK*0.9` 공식을 그대로 전달하도록 수정. 판정과 시각(스프라이트)을 자식 오브젝트로 분리해서 스케일 이중 곱 버그도 같이 예방.
  - PlayMode 테스트 1건 추가, 전체 **15/15 통과**.
  - **확인 필요로 남긴 것**: 원본은 순수 수직 조준(위/아래만) 시 투사체 스폰 X 오프셋이 캐릭터의 "마지막 좌우 방향"(`p.facing`, 이동뿐 아니라 대각선 조준으로도 갱신됨)을 따르는데, 우리 `CharacterMover2D.Facing`은 이동 입력으로만 갱신돼서 순수 수직 조준 직후의 스폰 위치가 미묘하게 다를 수 있다(좌우 0.52유닛 차이, 코스메틱 수준). 지금은 안 고침 — 필요하면 나중에.
  - 아직 에디터로 직접 플레이 확인 전, `origin`에도 push 안 함.
- **2026-08-26** — **몬스터가 발판 스폰 포인트를 골라도 실제로는 바닥에만 나던 문제 + 이동 AI를 원본 그대로 재구현.** 사용자가 "왜 적이 바닥 축에서 스폰되냐, 발판 위에도 소환된다며 거짓말했냐, 제대로 작업해봐"라고 지적 — 확인해보니 실제로 X좌표만 발판 위치에서 빌리고 Y는 항상 GroundY로 고정해뒀던 게 맞았다(발판에 스폰된다는 말과 실제 동작이 달랐음). 사용자가 이어서 "이건 프로토타입이 아니라 실제 구현이니 원본과 세세한 부분까지 그대로 만들어야 한다, 단순화는 나중에 지시하겠다"고 명확히 함 — 원본 `updateEnemies()`를 처음부터 끝까지 다시 읽고 몹 관련 물리/AI를 전부 이식:
  - **몹도 실제 중력을 받는다**(`e.vy += gravity*dt`) — `Monster.prefab`에 `Rigidbody2D` 추가, `MonsterMove`가 `transform.position +=` 대신 물리 기반 이동으로 전환. (막혔던 지점: `[RequireComponent(typeof(Rigidbody2D))]`를 붙이면 프리팹 파일에 실제로 없어도 로드 시점에 엔진이 메모리상으로만 자동 보충해서 "이미 있음" 체크가 거짓으로 통과 — 항상 로드→설정→저장하도록 `EnsureMonsterPrefabPhysics()` 수정.)
  - **스폰 위치가 실제 발판 높이를 쓴다** — 발판 스폰 포인트는 `FieldLayout.PlatformLandingY()`(발판 윗면+몹 반지름)로 스폰, 이제 물리로 그 위에 실제로 선다.
  - **추적/배회 AI**: 원본 고블린 분기 그대로 — 플레이어가 추적범위(300px=3유닛) 안이면 방향만 맞추고 계속 걷는다(도달해도 안 멈춤). 범위 밖이면 1.5~3.5초마다 무작위로 방향을 바꾸며 배회. 이전엔 항상 무조건 플레이어를 향해 걷다가 접촉 시 멈추는, 원본에 없는 동작이었음.
  - **발판 가장자리 반전**(원본 주석 "발판 위 몹은 가장자리에서 되돌아간다 — 내려오지 않는다"): 발판 위에서 정지 중이고 가장자리 14px 안쪽이면 그 자리에 고정하고 안쪽으로 방향 반전. 몹이 실제로 발판 위에 계속 남아있게 됨(전 버전은 이 로직이 없어서 그냥 물리로 굴러떨어지게 뒀었는데, 원본과 다른 동작이었음).
  - **접촉 데미지**: 원본은 매 프레임 겹침 판정 + 무쿨다운(반복 방지는 플레이어 무적시간이 담당) — `contactDistance`로 멈춰서 쿨다운 도는 방식을 걷어내고 겹치는 동안 매 프레임 호출로 교체(실제 데미지는 Health 없어서 여전히 스텁).
  - `FieldLayout.cs`에 `PlatformLandingY`/`PlatformLeftX`/`PlatformRightX` 헬퍼 추가(스포너·이동 AI가 공유).
  - PlayMode 테스트 재정비: 발판 착지 물리 검증, 가장자리 반전 검증(신규), 추적범위 안/밖 방향 검증을 우연히 기본값과 맞아떨어지던 약한 테스트에서 실제로 반대 방향 이동을 요구하는 강한 테스트로 교체. **14/14 전체 통과.**
  - `HANDOFF.md` 2번을 실제 구현 상태로 갱신, "프로토타입처럼 단순화하지 않는다"는 작업 방침을 `CLAUDE.md`에도 기록.
  - 아직 에디터로 직접 플레이 확인 전, `origin`에도 push 안 함.
- **2026-08-26** — **스폰/히트 로직을 원본과 다시 대조해서 빠진 부분 보강.** 사용자가 직접 플레이해보고 "적 스폰 로직이 이상하다, 원본과 너무 다르다"고 지적 → 원본 `spawnWave()`/`dealDamage()`를 다시 읽어서 확인:
  - **스폰 위치**: 필드 전체 균등 랜덤이었던 걸 원본처럼 "발판 15개 중심 + 바닥 그리드 6곳" 총 21개의 정해진 스폰 포인트 중 하나를 골라 그 폭 안에서 흔드는 방식으로 교체(`MonsterSpawner.PickSpawnPointX`). 발판 좌표 데이터를 `BuildPartAScene.cs`와 중복으로 안 두려고 `FieldLayout.cs`로 공용화.
  - **웨이브 내 간격 체크**: 원본은 `spawnWave()` 호출마다 `placed=[]`를 새로 시작해서 이전 웨이브 몹과는 안 겹쳐도 되는데, 지금까진 전체 생존 몹과 비교해서 더 엄격했다 — 원본대로 이번 웨이브 안에서만 체크하도록 수정, 간격 기준도 원본 실측치(52px→0.52유닛, X축 전용)로 교체.
  - **스폰 무적(`spawnInvuln`)**: 원본은 스폰 직후 2초간(`CONFIG.run.spawnProtect`) 모든 피해 판정 함수가 대상을 건너뛰는데 이게 통째로 빠져 있었다. `MonsterMove`에 `IsSpawnProtected` 추가하고 `PlayerAttack`/`MageProjectile` 둘 다 파괴 전에 확인하도록 연결(관통 카운트도 원본처럼 안 깎임).
  - PlayMode 테스트 2건 추가(스폰 포인트가 균등 랜덤이 아니라 정해진 창 안에만 찍히는지, 스폰 무적 중엔 공격이 안 통하고 무적 풀리면 통하는지). 처음엔 무적 테스트가 실패했는데 원인은 `AddComponent`가 `Awake()`를 동기 실행해서 그 뒤에 바꾼 public 필드가 반영이 안 된 테스트 코드 버그였음(private 타이머를 리플렉션으로 직접 세팅하도록 수정) — 프로덕션 코드 문제 아니었음. 재실행 **12/12 전체 통과**.
  - 아직 에디터로 직접 플레이 확인 전, `origin`에도 push 안 함.
- **2026-08-26** — **Part B 병합 후 남은 수정 5건 + 테스트 완료.** 사용자가 "Part B가 수정 다 했다는데 남은 게 있다"고 지적, 직접 고쳐달라고 요청해서 진행:
  - `MonsterSpawner.cs`: `FieldBounds.Min/Max`(없어진 Vector2 API) → `RandomX()`/`GroundY`로 교체(컴파일 에러였음)
  - `MonsterMove.cs`: 추적을 X축만으로 제한(Y는 `GroundY` 유지), `moveSpeed` 76→0.76(÷100 축척)
  - `Monster.prefab`: `moveSpeed` 0.76로, 색을 흰색→빨강(0.85, 0.2, 0.2)으로(HANDOFF.md 4번 "아군/적군 색 구분" 위반이었음 — 병합 후 코드 diff 재확인 중 새로 발견)
  - `BuildPartAScene.cs`: `BuildMonsterSpawner()` 추가해 씬에 스포너 등록(프리팹 참조 연결)
  - PlayMode 테스트 신설(`MonsterSpawnAndMoveTests.cs`): 웨이브 스폰이 필드 경계 안·GroundY에 배치되는지, 몹이 X축으로만 쫓아가고 Y는 그대로인지(발판 위 플레이어를 시뮬레이션해서 예전 버그가 재발하면 바로 잡히게 설계)
  - Unity 에디터가 닫혀 있는 걸 확인 후 배치 컴파일 + PlayMode 테스트 전체 실행 → 처음엔 신설 테스트 1건 실패(비활성화한 프리팹 템플릿을 Instantiate하면 인스턴스도 비활성 상태로 복사돼 `FindGameObjectsWithTag`가 못 찾음 — 내 테스트 코드 버그, 프로덕션 코드 문제 아니었음). `aliveMonsters` 리스트를 리플렉션으로 직접 읽는 방식으로 고쳐 재실행 → **10/10 전체 통과**.
  - 아직 `origin`에는 push 안 함 — 사용자 최종 확인 대기.
- **2026-08-25** — **Part B 브랜치를 `main`에 병합(로컬, 아직 push 안 함).** `PROGRESS.md` 한 건만 충돌(예상된 정상 상황, CLAUDE.md 협업규칙 6번대로 로그는 양쪽 보존·상태 섹션은 새로 작성). **단, Part B 로그에 "고쳤다"고 적힌 수정 3건이 실제 커밋(`ffbf18d`)에는 들어있지 않은 것을 파일 diff로 확인함** — CLAUDE.md 협업규칙 3번("로그 말고 실제 diff로 재확인")이 바로 이 사례에서 나왔다. 미반영 항목은 아래 "확인 필요"에 목록으로 정리했고, 이번엔 사용자가 Unity에서 직접 수정하기로 함.
- **2026-08-25** — **발판을 원웨이로 수정 + 층간 간격 확대.** 사용자가 플레이해보고 "플랫폼에 머리를 박으면 안 되는데(점프할 땐 통과, 밟을 수는 있게), 그리고 발판 사이 간격이 너무 작다"고 지적. 두 가지 다 원본과의 실제 차이였음:
  - 막힌(solid) `BoxCollider2D`였던 발판을 `PlatformEffector2D`(`useOneWay=true`) + `Collider2D.usedByEffector=true`로 교체 — 원본처럼 아래/옆에서는 통과하고 위에서 떨어질 때만 착지된다. 원본의 `dropTimer`(아래로 뛰어내리기)까지는 재현 안 함(범위 밖).
  - 발판 층간 간격을 원본 값(1.0~1.1유닛)에서 1.35유닛으로 넓힘 — **사용자가 명시적으로 요청한 의도적 편차**(원본 그대로 되돌리지 말 것). X 배치(발판 개수·폭·좌우 위치)는 원본 그대로 유지, Y(층 높이)만 조정. 점프 최대 높이(1.772유닛) 대비 76% 지점이라 여유 있게 닿는다.
  - 카메라 Y 위치를 2.5→3으로 살짝 올림(발판이 더 높아져서). PlayMode 테스트 1건 추가(`Player_PassesThroughOneWayPlatformFromBelow_ThenLandsOnTopFromAbove` — 아래서 위로 지나갈 때 안 막히는지 + 위에서 착지하는지 둘 다 확인). **8/8 전체 통과.**
  - `HANDOFF.md` 1번의 "단순화" 문구를 실제 구현 상태로 갱신.
- **2026-08-25** — **Part B: `main` 병합 + 신규 `FieldBounds` API 대응** ⚠️ *아래 항목 중 코드 수정 3건은 실제 커밋에 반영되지 않았음(바로 위 로그 참고) — 기록만 남기고 실제 수정은 별도로 진행.* `git merge origin/main`에서 충돌 5건 발생, 다음과 같이 해결:
  - `Assets/Scripts.meta`, `Assets/Scripts/FieldBounds.cs.meta` — GUID 충돌, `main` 쪽 GUID로 통일
  - `Assets/Scripts/FieldBounds.cs` — Part B가 넣어둔 임시 스텁을 버리고 `main`(Part A) 버전으로 완전 교체
  - `ProjectSettings/TagManager.asset` — `Enemy` 태그·`Ground` 레이어는 자동으로 잘 합쳐졌고, `serializedVersion: 2` vs `3` 한 줄만 `3`(main)으로
  - `PROGRESS.md` — 이 파일. 양쪽 로그 다 보존해서 병합
  - 충돌 해결만으론 컴파일이 안 돼서 추가로 고침: `MonsterSpawner.TryGetSpawnPosition()`이 옛 `FieldBounds.Min/Max`(Vector2) API를 쓰고 있었는데, 새 `FieldBounds`엔 그 필드가 없어져서 `FieldBounds.RandomX()`/`FieldBounds.GroundY`를 쓰도록 수정
  - 인터페이스 계약 위반도 같이 수정: `MonsterMove`의 추적 로직이 X·Y 둘 다 플레이어를 쫓아가고 있어서, 플레이어가 발판 위에 있으면 몬스터가 공중으로 떠오르는 문제가 있었음 — X축만 이동하고 Y는 `FieldBounds.GroundY`에 고정하도록 수정
  - 병합 중 추가로 발견한 버그: `Monster.prefab`/`MonsterMove.cs`의 `moveSpeed`가 원본 고블린 스탯(76, px/s 스케일)을 캐릭터 이동속도와 같은 규칙(100px=1유닛, ÷100)으로 축척하지 않고 그대로 쓰고 있었음 — 26유닛 필드를 0.34초에 주파하는 셈이라 명백한 버그. `0.76`로 수정.
- **2026-08-25** — **물리엔진 실물 전환 + 원본 발판 15개 + 마법사(bow) 차지샷 구현.** 사용자 피드백("왜 이렇게 퀄리티가 낮지? 물리엔진이랑 마법사 캐릭터 기본공격을 구현해줘봐 그리고 플랫폼도 구현해줘")으로 이번 스프린트 범위를 확장(HANDOFF.md 1·3번 개정, 위 표 참고).
  - `CharacterMover2D`: 손으로 적분하던 중력(vy 변수)을 없애고 `Rigidbody2D`(실제 gravityScale) + `Physics2D.OverlapCircle` 접지 판정으로 교체. 전역 중력은 `Physics2D.gravity=(0,-26)`(원본 2600px/s² 축척).
  - `Ground` 물리 레이어 신설(`BuildPartAScene.EnsureGroundLayer`가 TagManager.asset에 직접 등록) — 바닥·발판만 여기 소속, 접지 판정이 플레이어/적/투사체를 오탐하지 않게.
  - 원본 `NORMAL_PLATFORMS`(15개, 4개 층) 좌표를 100px=1유닛로 환산해 실물 `BoxCollider2D` 발판으로 배치. **원웨이(아래서 통과) 로직은 이번엔 뺌** — 막힌 콜라이더로 단순화(위 HANDOFF.md 표 아래 단순화 항목 참고).
  - 필드 폭을 원본 그대로(`FieldBounds.MinX/MaxX` = 0/26, mapW 2600px)로 넓히고, 카메라를 고정 → X축 스크롤(`CameraFollow2D`, 플레이어를 따라가되 필드 경계에서 clamp)로 바꿈 — 넓어진 필드를 고정 카메라로 다 담으면 캐릭터가 너무 작아져서.
  - `MageAttack`/`MageProjectile` 신설: 원본 `bowFire()`/`CONFIG.bow` 차지 공식(데미지·관통·탄속 전부 차지율에 비례) 그대로 이식, ↑/↓로 상하 조준까지 지원. 근접형 `PlayerAttack`을 씬에서 빼고 이걸로 교체(코드는 남겨둠, 재사용 대비).
  - PlayMode 테스트 3건 추가(`PhysicsAndMageTests.cs`: 발판 착지, 풀차지/무차지 탄속·관통 비교, pierce 정확히 base+1타에서 멈추는지) + 기존 점프 테스트를 새 Rigidbody2D 기반 구현에 맞게 재작성. **7/7 전체 통과.**
- **2026-08-25** — **버그 수정: 조작키가 원본과 다름 + 필드 구조 자체가 잘못됨.** 사용자 피드백으로 발견. 원본 `KEYMAP`은 ArrowLeft/Right(좌우) · KeyC/Space(점프) · KeyZ(공격)인데 임의로 WASD+Space/좌클릭으로 구현했었다. 더 근본적으로, "점프"가 있다는 것 자체가 원본이 횡스크롤 플랫포머(X=좌우, Y=고정바닥+점프 중력)라는 뜻인데 `FieldBounds`를 top-down 자유이동 사각형(Vector2 Min/Max)으로 잘못 설계했었다 — HANDOFF.md의 "평면 아레나(점프 없음)" 결정 자체가 안일했음. `FieldBounds`를 `MinX/MaxX/GroundY`로, `CharacterMover2D`에 실제 점프 물리(원본 상수를 100px=1유닛로 축척: moveSpeed 2.7, jumpSpeed 9.6, gravity 26) 추가, `PlayerAttack` 트리거를 Z 단독으로 수정. PlayMode 테스트도 점프 물리(실제 컴포넌트를 FixedUpdate로 직접 구동, private 필드는 리플렉션으로 점프 시작 상태만 주입)까지 추가해 재검증 — 통과. `HANDOFF.md` 1·3번 항목도 같이 수정.
- **2026-08-25** — **Part A 완료, `main` 병합.** `FieldBounds.cs`(경계+clamp), `CharacterMover2D.cs`(이동), `PlayerAttack.cs`(공격 1개, Space/좌클릭)을 만들고, `Assets/Editor/BuildPartAScene.cs`(배치 실행용 씬 조립 스크립트)로 `CombatCore.unity`(Field/Camera/Player) 생성. 절차적 원형 스프라이트(`Circle.png`) 생성. TagManager에 `Enemy` 태그 등록.
  - **검증 과정에서 실제 이슈 하나 발견**: 처음엔 Edit Mode에서 `-executeMethod`로 물리 쿼리(`Physics2D.OverlapCircleAll`)를 직접 돌려 확인하려 했는데, 사거리 안의 Enemy가 안 죽는 것으로 나왔다(오탐). 원인은 Edit Mode에서는 Physics2D 월드가 제대로 안 돌고 `Destroy()`도 다음 프레임에 반영이 안 돼서였다 — 실제 `PlayerAttack` 로직 버그가 아니었다. `Assets/Tests/PlayMode/`에 PlayMode 테스트 2건(`PlayerAttackTests.cs`)을 만들어 `-runTests -testPlatform PlayMode`로 재검증 → 2/2 통과. **Edit Mode 배치 실행은 "씬/에셋이 예상대로 만들어졌는지" 구조 확인용으로만 쓰고, 실제 게임 로직(물리·충돌·Destroy) 검증은 항상 PlayMode 테스트로 할 것** — Part B도 동일하게 적용.
- **2026-08-25** — `Assets/Prefabs/Monster.prefab` 에디터에서 제작(SpriteRenderer+CircleCollider2D+`MonsterMove`, Tag=`Enemy`), `ProjectSettings/TagManager.asset`에 `Enemy` 태그 추가. 임시 GameObject에 `MonsterSpawner` 올리고 프리팹 연결해서 Play 테스트 — 웨이브 스폰 정상 동작 확인. 커밋 전.
- **2026-08-25** — Part B(몬스터&스폰) 착수. `Assets/Scripts/MonsterSpawner.cs`(웨이브 스폰: 3.6초 간격, 웨이브당 최대 7마리, 전체 상한 22, 최소 간격 유지 랜덤 배치·10회 재시도), `Assets/Scripts/MonsterMove.cs`(가장 가까운 Player 태그로 직선 이동 + 접촉 시 정지, 실제 데미지는 미구현) 작성. 브랜치 단독 컴파일용 `Assets/Scripts/FieldBounds.cs` 임시 스텁 추가(Part A 병합 시 교체 예정). `Monster.prefab`은 에디터 작업으로 남김.
- **2026-08-25** — 레포 세팅 완료. `HANDOFF.md`(스펙), `CLAUDE.md`(작업 규칙), `reference/project_test.html`(원본 참고) 커밋. 코드 작업은 아직 시작 전.
