# 렉(끊김) 원인 지도 — 증상 → 마커 → 처방

> 2026-12-09 정리. 1~3차는 GPT(Codex xhigh, 웹 검색), 4차는 Claude 직접 조사 + 이 저장소 코드 점검.
> 근거 원문·출처 URL 전체는 [research-rounds.md](research-rounds.md). 각 항목 끝 `[R1]~[R4]`는 몇 차 조사에서 나왔는지.
> **이 파일은 "무엇을 의심하고 어떻게 확인하나"의 지도다.** 원인 확정은 항상 측정으로 한다.

---

## 0. 먼저 할 일 — 측정 규칙

1. **FPS 평균 말고 프레임 시간(ms)·분포**를 본다. 60fps = 16.7ms. 평균이 높아도 몇 프레임만 튀면 끊겨 보인다 → 최악 프레임 ms, 1% low, 스파이크 횟수. [R1][R4]
2. **에디터 수치는 참고만.** 에디터는 Scene 뷰·기즈모·인스펙터·로그 비용이 섞인다(Scene 뷰가 열려 있으면 장면을 한 번 더 그림). 판정은 독립 실행 빌드. Development Build·Script Debugging·Deep Profile도 그 자체가 느려지게 한다. [R3][R4]
3. **재현 장면을 고정**한다 — 몹 수·스킬·시간을 고정한 시나리오를 테스트로 만들고 매번 같은 조건에서 잰다(DRG: Survivor 포트 방식). 우리는 캡처 테스트(`TmpBladeVfxCapture` 구조)를 재활용 가능. [R2][R4]
4. **병목 위치부터 가른다**: 메인 스레드 / 렌더 스레드 / GPU / 대기(VSync·Present). `WaitForTargetFPS`·`Gfx.WaitForPresentOnGfxThread`가 크다고 CPU가 한가하다는 뜻은 아니다 — GPU 시간과 함께 본다. [R1]
5. **도구 분담**

| 질문 | 도구 |
|---|---|
| 어느 함수가 오래 걸렸나 / 누가 할당했나 | Profiler CPU Timeline·Hierarchy, `GC.Alloc` + Call Stacks |
| 고치기 전후 비교·최악 프레임 | Profile Analyzer |
| 누수·Resources·Sprite·Material 누적 | Memory Profiler 스냅샷 비교 |
| 배치가 왜 나뉘었나 | Frame Debugger, Render Graph Viewer |
| 물리·2D 조명·오디오 | Physics 2D / 2D Graphics / Audio Profiler 모듈 |
| GPU 실제 시간·표시 간격 | RenderDoc·PIX, PresentMon |
| 빌드에서 상시 계측 | `ProfilerRecorder`("CPU Main Thread Frame Time", GC 할당, 드로우콜) — 이걸 쓰면 릴리스에서도 `FrameTimingManager`가 켜짐 |

6. **"렉"인지 "떨림"인지 구분**: 프레임 시간 그래프가 평평한데 화면이 덜덜 → 시간 설정·보간·픽셀 스냅 문제(§7). 그래프가 튐 → 진짜 히치.

---

## 1. 증상별 빠른 진단표

| 보이는 증상 | 먼저 의심 | 확인할 마커/도구 | 장 |
|---|---|---|---|
| 몹이 많아질수록 점점 느려짐 | 물리 쿼리·접촉·Update 수·VFX 조각 수 | `Physics2D.Simulate`, Overlap 쿼리 수, `BehaviourUpdate` | §2·§3 |
| 몇 초마다 툭툭 끊김 | GC | `GC.Collect`, `GC.Alloc` 콜스택 | §2 |
| 특정 스킬·이펙트 **첫 사용**에만 멈칫 | 동기 로드·셰이더 첫 컴파일·Sprite 생성 | `Resources.Load`, `Shader.CreateGPUProgram`, `SerializedFile::ReadObject` | §5·§6 |
| 새 UI 화면·새 문구 처음 뜰 때 멈칫 | 동적 폰트 아틀라스(한글)·Canvas 리빌드·프리팹 로드 | `Canvas.SendWillRenderCanvases`, 폰트 텍스처 갱신 | §4 |
| 씬 진입 직후 1~2프레임 크게 멈춤 | 씬 활성화·Awake/Start 몰림 | `Application.Integrate Assets in Background` | §5 |
| 큰 히치 뒤 한동안 더 느림 | 물리 따라잡기(spiral of doom) | 한 프레임 FixedUpdate 횟수 | §7 |
| 프레임은 일정한데 캐릭터·카메라가 떨림 | 물리 보간 꺼짐·픽셀 스냅·deltaTime 변동 | 영상 + 프레임 그래프 비교 | §7 |
| 이펙트 겹칠 때만 느림 (CPU 한가) | 오버드로·필레이트·투명 스프라이트 겹침 | GPU 시간, Scene Overdraw 뷰 | §4 |
| 저장·로그 순간 멈춤 | 동기 파일 쓰기·Full 스택트레이스 로그 | 해당 프레임 Timeline | §8 |
| 에디터에서만 느림 | Scene 뷰·기즈모·인스펙터 | Scene 뷰 닫고 재측정 | §0 |
| 특정 PC·창 모드에서만 | VSync/VRR/창 모드/다중 모니터/전원·발열/오버레이 | PresentMon, 설정 교차 비교 | §8 |

---

## 2. CPU — 스크립트 · GC

- **Update 비용 누적**: 매 프레임 전체 검색·중첩 루프·문자열·물리 쿼리. 수백~수천 MonoBehaviour면 중앙 업데이트 매니저가 이득일 수 있음(측정 후). 마커 `Update.ScriptRunBehaviourUpdate`, 직접 단 `ProfilerMarker`. [R1][R2]
- **반복 검색**: `Find*`·`GetComponent`·`Camera.main`을 핫 루프에서 → Awake에 캐시. (우리 규칙상 실행 코드에서 `Find*`·`Camera.main`은 이미 금지.) `SendMessage`는 문자열 탐색이라 비쌈. [R2]
- **GC 할당원**: `OverlapCircleAll` 같은 `*All` API(매번 새 배열), LINQ, 클로저/람다 캡처, 박싱, 문자열 보간·연결, `new List` 매 프레임, `new WaitForSeconds` 반복, 인터페이스 `foreach`. `foreach` 자체가 늘 할당하는 건 아니다 — 실제 `GC.Alloc`에 잡힌 경로만 고친다. [R1][R2]
- **Incremental GC**(우리 켜져 있음)는 멈춤을 나눌 뿐 할당을 없애지 않는다. 전투 중 `GC.Collect` 강제 금지. [R1][R3]
- **이벤트 구독 누수**: OnEnable 구독 ↔ OnDisable 해제 짝. 안 지키면 죽은 객체가 남고 핸들러가 계속 불림. [R2]
- **`renderer.material` 접근** = 렌더러마다 머티리얼 복제(읽기만 해도), 누수 + 배칭 깨짐 → `sharedMaterial`. `MaterialPropertyBlock`은 SRP Batcher에서 빠지게 한다. [R4]
- **풀도 공짜 아님**: `SetActive` 켜고 끌 때 OnEnable/OnDisable·렌더러 등록·Transform 더티. 한 프레임 수백 번이면 스파이크. 켜 둔 채 재사용, 무거운 초기화는 OnEnable 밖으로. [R4]
- **애니메이션**: Animator 수·레이어·전이. `Animators.ProcessGraphJob`·`WriteTransforms`. 화면 밖 컬링. (우리는 Animator 대신 플립북 — 해당 적음.) [R1]
- **Transform 계층**: 깊은 계층의 자주 움직이는 물체·실행 중 `SetParent`는 재배치·변경 전파 비용. 평평하게. [R4]

## 3. CPU — Physics2D

- **비용 요인**: 활성 Dynamic Rigidbody2D 수, 접촉 수, 콜백 수, 쿼리 수, 콜라이더 복잡도(PolygonCollider 분할 도형 수가 쿼리를 느리게 한 사례). Physics 2D Profiler: `Dynamic Bodies`·`Total Contacts`·`Total Queries`·`Sim` 시간. [R1][R2]
- **쿼리**: `*All` 대신 재사용 `List<Collider2D>` + `ContactFilter2D`(레이어 마스크) 오버로드. 매 프레임 필요 없으면 간격. 여러 점을 각각 쿼리하지 말고 큰 영역 한 번 + 거리 검사. [R2]
- **콜백**: 몹끼리 접촉 시 `OnCollisionStay2D` 폭증. `Reuse Collision Callbacks`(우리 켜짐). [R2]
- **Transform 직접 이동**: `autoSyncTransforms`(우리 꺼짐) 켜진 채 이동+쿼리 반복은 동기화 비용. 콜라이더를 Transform·offset으로 움직이지 말고 Rigidbody2D로. 콜라이더 크기 매 프레임 변경도 비용. [R2][R4]
- **스케일 사례**: 생존자류에서 500~700마리부터 Physics2D 급락 보고. DRG: Survivor는 적 이동·물리를 Burst/Jobs로 빼고, 공간 쿼리를 KD-tree, 경로를 Flow Field로 공유. 수십 마리 규모엔 과한 처방 — 적 수에 비례하는 시스템부터 분리하는 원칙만 가져온다. [R2]

## 4. 렌더링 — CPU 쪽 · GPU 쪽 · UI

- **배칭(2D)**: 투명 스프라이트는 정렬 순서대로 그리고 **이웃끼리만** 배칭. 같은 아틀라스라도 사이에 다른 텍스처·머티리얼이 끼면 끊김. Frame Debugger로 분할 이유 확인. SRP Batcher는 드로우콜을 합치지 않고 설정 비용만 줄인다. Unity 6.0 URP에서 같은 SpriteRenderer가 배칭 안 되는 이슈도 등록돼 있음. [R1][R2]
- **SpriteMask**: SRP Batcher 비호환. **Light2D·Shadow Caster**: 캐스터는 영향 주는 광원마다 그려짐. [R2]
- **URP 설정(2D 도트)**: HDR·MSAA 끄기, 중간 텍스처 Auto, 렌더 패스·오버레이 카메라·후처리는 필요할 때만(Render Graph에서 패스 하나하나가 CPU 비용). PixelPerfectCamera `Upscale Render Texture`는 임시 RT + 확대 단계 추가 — GPU 병목 시 켜고 끈 비교. [R2][R4]
- **GPU**: 오버드로(투명 이펙트·UI 겹침), 픽셀 셰이더, 해상도, 후처리. Scene Overdraw 뷰. Frame Debugger는 GPU 시간을 재지 않는다. [R1]
- **Sprite.Create**: 매번 스프라이트+메시 생성. `Tight` 메시는 큰 텍스처에서 매우 느림(`FullRect`가 빠름). 초기화 때 한 번 만들고 캐시, 만든 건 지운다. [R2]
- **타일 GameObject**: 타일마다 Transform·Renderer·Collider. Tilemap 비교 사례 244ms → 13ms(구형 폰). 정적 바닥은 Tilemap + CompositeCollider2D 후보. [R2]
- **uGUI**: Canvas 하나에서 뭐 하나 바뀌면 그 Canvas 전체 리빌드. 정적/동적 Canvas 분리, 값이 바뀔 때만 텍스트 갱신, Layout Group·ContentSizeFitter 중첩 줄이기, 불필요한 Raycast Target 끄기. 마커 `Canvas.SendWillRenderCanvases`·`Canvas.BuildBatch`. [R1][R2]
- **한글 동적 폰트**: 처음 보는 글자를 실행 중 래스터화해 아틀라스에 넣음 → 새 문구 첫 표시 프레임 히치, 아틀라스 꽉 차면 재생성. "쓰는 글자만 담은 정적 아틀라스 + 동적 폴백"이 권장. 우리 UI는 레거시 `Font` 동적 폰트(DNFBitBitv2). [R4]
- **피해 숫자**: 몹마다 텍스트 메시 대신 숫자 스프라이트 시트(DRG 사례). [R2]
- **파티클**: 화면 밖에서 멈췄다 돌아올 때 큰 시뮬레이션 스텝 → Culling Mode·Max Particles. [R2]

## 5. 로딩 · 메모리 · 오브젝트 수명

- **동기 로드**: `Resources.Load`를 전투 중 **처음** 부르면 그 프레임에 디스크 읽기 + 역직렬화 + GPU 업로드. Resources 경로는 Async Upload Pipeline을 안 탈 수 있음. 캐시가 있어도 첫 호출은 비싸다 → 로딩 단계에서 미리 `Get`. 마커 `SerializedFile::ReadObject`, `AsyncUploadManager.*`. [R1][R3]
- **Resources 폴더**: 참조 여부 무관하게 빌드 포함, 크면 시작 느림, 명시 해제 전까지 메모리 잔류. 장기적으로 Addressables(단 첫 호출 초기화 → `InitializeAsync` 미리, `InstantiateAsync`도 실제 생성은 동기). [R3]
- **Instantiate/Destroy**: 한 프레임에 몰리면 스파이크(`CloneObject`). 자주 생기는 것은 풀. [R1]
- **씬 비동기 로드**: 읽기는 백그라운드여도 **활성화 프레임**에 Awake/OnEnable/Start가 몰림. `allowSceneActivation`으로 시점 관리, 무거운 초기화는 여러 프레임에 분산. [R3]
- **오디오**: `Decompress On Load`(로드 비용·메모리) / `Compressed In Memory`(재생 중 디코딩) / `Streaming`(디스크). 짧은 효과음은 미리 로드. 몹 사망음 겹침은 동시 재생 수 제한(Audio Profiler `Playing Sources`·`Voices`). [R2][R3]

## 6. 셰이더 · 그래픽 API · 빌드

- **첫 사용 셰이더/PSO 히치**: 같은 이펙트가 **처음에만** 멈추고 `Shader.CreateGPUProgram`이 보이면. `ShaderVariantCollection` 예열(로딩 화면에서), DX12/Vulkan은 PSO까지라 부족할 수 있음 → Unity 6 `GraphicsStateCollection`(Experimental). 우리 `SpriteFlash` 같은 커스텀 셰이더 해당. [R1][R3]
- **그래픽 API·Graphics Jobs**: DX11/DX12/Vulkan 중 무엇이 빠른지는 프로젝트마다 다름 — 같은 빌드로 비교. Graphics Jobs는 렌더 스레드 병목일 때만 의미. [R3]
- **스크립팅 백엔드**: Mono(JIT)·IL2CPP(AOT) 특성 차이, 이름만으로 단정 금지. [R3]

## 7. 프레임 시간 · 화면 움직임 (렉처럼 보이는 떨림)

- **물리 보간**: 렌더(60/144Hz)와 FixedUpdate(우리 50Hz) 주기가 어긋나면 Rigidbody를 따라가는 카메라·캐릭터가 떨림 → 추적 대상 Rigidbody2D `Interpolate`. [R3]
- **픽셀 스냅**: PixelPerfect 격자 스냅이 이동을 계단처럼 보이게 함 — 스냅·보간·이동 속도를 따로 비교. [R3]
- **deltaTime 변동**: 측정 미세 변동이 지터로 느껴질 수 있음(Unity 2020.2에서 개선). [R3]
- **물리 따라잡기**: 긴 프레임 뒤 FixedUpdate 여러 번 → 더 느려짐. `Maximum Allowed Timestep`(우리 0.333 = 최대 약 16회)을 낮추면 폭주는 줄고 게임 시간이 덜 흐름. [R2][R3]
- **히트스톱 `timeScale = 0`**: FixedUpdate·`WaitForSeconds` 정지, Unscaled는 계속 → 일부만 멈춰 보이는 건 렉이 아니라 시간 설정. 복귀 타이머는 `WaitForSecondsRealtime`, `fixedDeltaTime` 복구 점검. [R3]
- **VSync·VRR·창 모드**: Windows는 `vSyncCount > 0`이면 `targetFrameRate` 무시. 부드러운 페이싱엔 VSync 권장. 창/보더리스/전체화면·VRR 조합별 Present 대기 비교. 다중 모니터 복제 모드 프레임 저하 이슈 사례. [R1][R3]
- **입력 지연 vs 렉**: 프레임 그래프는 안정인데 반응만 늦으면 입력·대기열·표시 지연. [R3]

## 8. 로그 · 저장 · 플랫폼

- **로그**: `Debug.Log`는 릴리스에서도 남는다 — Player.log 쓰기 + 문자열 + 스택트레이스. 반복 로그 제거, Full 스택트레이스 피하기(우리 ScriptOnly). [R2][R3]
- **저장**: 메인 스레드 직렬화 + `File.WriteAllText` 동기 쓰기 = 디스크 지연만큼 멈춤. 스냅샷 후 쓰기는 비동기. [R3]
- **PC 환경**: 전원/배터리·발열 스로틀링, 내장/외장 GPU 선택, Discord·Game Bar·녹화 오버레이, 타이머 해상도. 하나씩 끄고 비교. [R3]

---

## 9. 이 프로젝트 점검 결과 (2026-12-09, `feature/relics`, 측정 전 — 코드 읽기만)

> **전수 점검(47항목, 위치·처방 포함)은 [lag-audit.md](lag-audit.md).** 아래 표는 첫 점검 요약이다.

**우선순위 = 몹 수·이펙트 수에 비례하는 것 먼저.** 아래는 후보이고, 고치기 전에 재현 장면으로 측정한다.

| # | 발견 | 위치 | 왜 문제 | 처방 후보 |
|---|---|---|---|---|
| P1 | **정지 판정이 매 프레임 궤적 점마다 Overlap** | `Characters/BladeCombat.cs` `UpdateStasisCatch`(축3 추가) | 궤적 점 최대 240(`TrailPointCap`) × 매 프레임 `OverlapCircleAll` = 프레임당 최대 240 쿼리 + 배열 240개 할당. 집중 5층 최대 후보 | 궤적 전체 덮는 영역 한 번 쿼리 → 몹별 최근접 점 거리, 또는 새로 추가된 점 주변만 |
| P2 | 풀 꺼낼 때마다 `pool.RemoveAll` | `Characters/BladeFocusVfx.cs` `Get()` | 조각 하나마다 풀 전체 훑기 → 프레임당 O(n²), 칼선·고리 조각 수백 | RemoveAll을 프레임당 1번(Refresh 시작)으로 |
| P3 | 처치 폭발 조각마다 `Sprite.Create`, 안 지움 | `BladeFocusVfx.cs` `OnShattered` | 몹 죽을 때마다 스프라이트 6~8개 생성·누적(메모리 증가) | 몹 그림별 캐시 또는 끝나면 Destroy |
| P4 | `OverlapCircleAll` 16곳, 재사용 버퍼 0곳 | `BladeCombat`×7, `BladeFocusVfx`, `MageAttack`×2, `GunnerTargets`, `FireTrailZone`, `GravityWellZone`, `MageSkillEffects`×2, `CharacterMover2D` | 호출마다 배열 할당 → GC. `GravityWellZone`은 매 프레임 + 매 프레임 `new List`, 칼선 틱 피해는 0.22초마다 점별 | 공용 `List<Collider2D>` + `ContactFilter2D` 오버로드 |
| P5 | 레이어 마스크 없는 Overlap | `MageAttack`·`GunnerTargets`·`FireTrailZone`·`GravityWellZone`·`MageSkillEffects`·`BladeFocusVfx` | 땅·발판·플레이어까지 결과에 섞여 후보 증가 | Enemy 레이어 필터 |
| P6 | 조각을 매 프레임 SetActive 켜고 끔 | `BladeFocusVfx`·`BladeVfx` 즉시모드 풀 | §2 풀 비용 | 개수 변화가 적으면 켜 둔 채 재사용(일부는 이미 그렇게 함) |
| P7 | 물리 보간 꺼짐 + 고정 50Hz | `20_Combat` Player·`Enemy_Base` `m_Interpolate: 0`, `Fixed Timestep 0.02` | 60/144Hz 화면에서 카메라 추적 대상이 떨려 보일 수 있음 | 플레이어만 Interpolate 켜고 영상 비교 |
| P8 | `Maximum Allowed Timestep 0.333` | `ProjectSettings/TimeManager.asset` | 큰 히치 뒤 FixedUpdate 최대 ~16회 몰림 | 0.1 안팎 비교 |
| P9 | 전투 중 `Resources.Load` 첫 호출 | `VfxFrames.Get`·`BladeFocusVfx.Sheet`·`GameplaySfx`(모두 캐시 있음) | 첫 사용 프레임에 동기 로드 | 전투 진입 때 쓰는 키 미리 로드 |
| P10 | 한글 동적 폰트 | `UI/Pixel/Px.cs` `DNFBitBitv2` | 새 문구 첫 표시 히치 가능 | 화면 첫 진입 멈칫 시 확인 |
| P11 | LINQ | `Characters/GunnerField.cs`, `Combat/MageSkillEffects.cs` | 경로에 따라 할당 | GC.Alloc 잡히면 제거 |
| P12 | 첫 사용 셰이더 | `Shaders/SpriteFlash` 등 | 첫 피격 플래시 히치 가능 | 로딩 때 예열 |
| — | 참고 수치 | Update 메서드 61, `GetComponent` 258곳, `Debug.Log` 54, 문자열 보간 120 | 대부분 초기화·에디터용일 것 — 핫루프 안인지만 프로파일로 확인 | — |

**이미 괜찮은 설정** (바꾸지 않음): `autoSyncTransforms 0`, `reuseCollisionCallbacks 1`, `gcIncremental 1`, Standalone 품질 Ultra `vSyncCount 1`, 로그 스택트레이스 ScriptOnly, `.material` 접근 0건, `Find*` 0건(테스트로 금지), 저장은 결과·로비·메뉴에서만(전투 중 아님).

**미확인**: URP 에셋 HDR·MSAA·후처리 설정, 실제 빌드 프레임 시간(아직 측정 안 함), `enableFrameTimingStats: 0`(ProfilerRecorder 쓰면 무관).

---

## 10. 작업 순서 제안

1. 재현 장면 테스트 만들기(예: 몹 60 + 살수 집중 5층 10초 / 마법사 장판 겹침 / 거너) + `ProfilerRecorder`로 프레임 ms·GC 할당 기록 → 기준선.
2. 빌드에서 Profiler 연결해 최악 프레임 3개를 본다 → 위 표에서 맞는 항목 확인.
3. 측정으로 확인된 것부터 고친다(예상 우선: P1 → P2 → P4/P5 → P3). 고칠 때마다 같은 장면 재측정, Profile Analyzer로 전후 비교.
4. 떨림(P7·P8)은 프레임 그래프와 영상으로 따로 판정.
