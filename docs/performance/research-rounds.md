# 렉 원인 조사 원문 (1~4차, 2026-12-09)

> 정리본은 [lag-causes.md](lag-causes.md). 이 파일은 근거 확인용 원문이다. 1~3차는 GPT(Codex, xhigh, 웹 검색), 4차는 Claude 직접.


---

<!-- 1차 (GPT) -->
## Unity 게임 렉 원인: 1차 조사

**판정은 FPS 평균보다 프레임 시간(ms)으로 한다.** 60 FPS는 프레임마다 약 16.7ms, 30 FPS는 33.3ms 안에 화면을 내보내야 한다. 평균 FPS가 높아도 몇 프레임만 크게 늦으면 끊김으로 느껴질 수 있다. Unity 6 Profiler의 Highlights와 CPU Usage Timeline에서 병목이 메인 스레드, 렌더 스레드, GPU 중 어디에 있는지 먼저 가른다. 에디터는 오버헤드가 있으므로 실제 플레이 빌드와 목표 PC에서도 확인한다.[1][2]

### ① CPU 메인 스레드

- **스크립트 Update 비용** — 각 `Update`의 작업은 메인 스레드 시간을 나눠 쓴다. 매 프레임 전체 오브젝트를 검색하거나, 중첩 루프·문자열 처리·불필요한 물리 쿼리를 반복하면 그만큼 게임 로직과 렌더링 준비가 늦어진다. CPU Usage에서 `Update.ScriptRunBehaviourUpdate`, `BehaviourUpdate`, `FixedBehaviourUpdate`와 직접 추가한 `ProfilerMarker`를 확인한다. 값이 큰 로직은 캐싱하고, 매 프레임 처리 대신 이벤트로 갱신하거나 실행 빈도를 낮춘다.[2]

- **GC 할당·수집** — 임시 객체를 자주 만들면 관리 힙이 커지고, GC가 사용 중인 객체를 확인하는 동안 게임 작업이 지연될 수 있다. `GC.Alloc`은 할당 위치를, `GC.Collect`는 수집이 실행된 프레임을 가리킨다. Call Stacks를 켜서 발생 코드를 찾고, 배열·컬렉션·문자열을 재사용하거나 풀링한다. Incremental GC는 수집 작업을 여러 프레임에 나눌 수 있지만, 할당 자체를 없애지는 않는다.[2][3]

- **물리** — 활성 `Rigidbody2D`, 접촉 수, 충돌 콜백, 시뮬레이션 횟수와 빈번한 `Overlap` 쿼리가 많을수록 비용이 커진다. Physics 2D Profiler에서 `Dynamic Bodies`, `Total Contacts`, `Total Queries`, `Overlap Queries`, `Simulation Count`, `Sim` 시간을 확인한다. 필요한 물체만 Dynamic으로 두고, 충돌 레이어·콜라이더 복잡도·쿼리 횟수를 줄인다. 반복 쿼리의 결과 배열도 재사용해 할당을 줄인다.[4]

- **애니메이션** — 활성 Animator 수와 상태·전이·레이어·애니메이션 프로퍼티가 늘면 평가와 Transform 반영 비용이 증가한다. CPU Timeline에서 `Director.PrepareFrameJob`, `Animators.ProcessGraphJob`, `Animators.ProcessAnimationsJob`, `Animators.WriteTransforms`를 살펴본다. 화면 밖 캐릭터의 갱신을 컬링하고, 컨트롤러를 단순화하며, Animator와 스크립트가 같은 Transform 계층을 과도하게 수정하지 않도록 한다.[2]

- **uGUI 리빌드** — Canvas의 텍스트나 위치가 바뀌면 메시와 배치를 다시 계산할 수 있다. 큰 Canvas에서 잦은 변경이 생기면 한 항목을 고친 비용이 전체 Canvas 분석으로 이어진다. UI Profiler의 Layout·Render 시간과 Canvas별 배치 수를 보고, CPU Timeline의 `Canvas.SendWillRenderCanvases`, `Canvas.BuildBatch`도 확인한다. 정적 UI와 자주 바뀌는 UI를 Canvas로 나누고, 값이 변했을 때만 갱신하며 Layout Group과 불필요한 Raycast Target을 줄인다.[5]

### ② 렌더링 CPU

**드로우콜·SetPass·배칭·정렬**은 CPU가 렌더 명령을 만들고 GPU에 전달하는 비용이다. 오브젝트마다 다른 머티리얼·텍스처·셰이더 키워드를 쓰면 배치가 나뉘고, 투명 오브젝트는 정렬 때문에 추가 비용이 생길 수 있다. Rendering Profiler의 Batches·SetPass, CPU Timeline의 렌더 스레드, Frame Debugger에서 배치가 깨지는 지점을 찾는다. 공용 머티리얼과 아틀라스를 쓰고 불필요한 머티리얼 복제를 피한다. URP의 SRP Batcher는 드로우콜 수 자체보다 호출별 CPU 설정 비용을 낮춘다.[6]

### ③ GPU

GPU 병목은 **필레이트·오버드로, 복잡한 픽셀 셰이더, 높은 해상도, 조명·후처리**에서 생긴다. 투명 스프라이트·이펙트·UI가 겹치면 같은 픽셀을 여러 번 그려야 하고, 해상도가 커지면 처리할 픽셀 수도 늘어난다. GPU Usage 시간과 플랫폼 GPU 캡처를 확인하고, Scene 뷰 Overdraw로 겹침을 찾는다. 투명 영역과 화면을 덮는 효과를 줄이고, 셰이더·조명·후처리를 단순화하거나 렌더 해상도를 낮춰 비교한다. Frame Debugger는 무엇이 그려졌는지 보여주지만 GPU 실행 시간 자체를 측정하지는 않는다.[6]

### ④ 메모리·로딩·오브젝트 수명

동기식 에셋 로딩, 텍스처의 GPU 업로드, 런타임 `Instantiate`/`Destroy`는 한 프레임에 로드·복제·생성 작업을 몰아 넣어 스파이크를 만들 수 있다. CPU Timeline에서 `SerializedFile::ReadObject`는 동기식 에셋 로딩, `CloneObject` 아래 `Transfer`는 오브젝트 복제를 살펴볼 단서다. Asset Loading·Memory Profiler와 함께 확인하고, 로딩 화면에서 미리 준비하거나 비동기 로딩과 캐싱을 사용한다. 자주 생성되는 오브젝트는 풀로 재사용한다. 텍스처·메시 업로드는 `AsyncUploadManager.ScheduleAsyncRead`, `Async.DirectTextureLoadBegin` 등을 확인하고, `AsyncBufferResized`가 보이면 업로드 버퍼 크기도 살펴본다.[7][8][9]

### ⑤ 프레임 페이싱

프레임 작업량이 크게 변하면 평균 FPS는 높아도 화면 움직임은 고르지 않을 수 있다. VSync에서 주사 시점을 놓치면 화면 표시 간격이 한 번 더 밀릴 수 있다. Profiler의 `WaitForTargetFPS`, `Gfx.PresentFrame`, `Gfx.WaitForPresentOnGfxThread`를 보고, 렌더 스레드 작업과 GPU 시간을 함께 확인한다. 대기 마커만으로 CPU 병목이라고 단정하지 않는다. Windows 데스크톱은 `vSyncCount > 0`일 때 `targetFrameRate`가 무시되며, Unity 문서는 부드러운 페이싱에 VSync 사용을 권한다. 첫 등장 셰이더·동기 로딩·GC도 평균에 가려지는 순간 끊김의 원인이 될 수 있다.[2][10][11]

**주어진 프로젝트 맥락에서 먼저 측정할 후보**는 몹이 몰린 장면의 2D 물리·공격 쿼리, 투명 VFX의 오버드로와 배칭, 타일 GameObject의 렌더·Transform 관리, VFX 사용 시점의 `Resources.Load`와 오브젝트 생성이다. `Sprite.Create`를 반복한다면 생성 시점과 빈도를 확인하고, 재사용 가능한 Sprite는 캐싱한다. 이는 우선순위 후보이지 원인 확정은 아니다. 오디오·파일 I/O·네이티브 플러그인·OS 스케줄링도 프레임을 막을 수 있으므로, 다섯 축에서 설명되지 않는 스파이크는 스레드 Timeline과 플랫폼 도구로 추적한다.

### 출처 URL

1. [Unity 6 프로파일링 가이드](https://unity.com/resources/ultimate-guide-to-profiling-unity-games-unity-6)
2. [Unity 6 Profiler 마커 참조](https://docs.unity.com/en-us/engine/6000.6/manual/analysis/profiler/markers)
3. [Unity GC 개요](https://docs.unity3d.com/cn/2023.2/Manual/performance-garbage-collector.html)
4. [Unity 6 Physics 2D Profiler](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/2d-physics/physics-2d-profiler/module-reference)
5. [Unity UI 최적화 팁](https://unity.com/how-to/unity-ui-optimization-tips)
6. [PC·콘솔 GPU 최적화](https://unity.com/how-to/gpu-optimization)
7. [Unity Profiler Trace에서 에셋 로딩 분석](https://docs.unity3d.com/cn/2022.3/Manual/performance-profiler-traces.html)
8. [텍스처·메시 데이터 로딩](https://docs.unity3d.com/es/2021.1/Manual/LoadingTextureandMeshData.html)
9. [Unity 6 오브젝트 풀링](https://docs.unity.com/en-us/engine/6000.7/manual/analysis/performance-memory/managed-memory/optimizing-code-managed-memory/reusable-code)
10. [Unity 6 `Application.targetFrameRate`](https://docs.unity3d.com/ja/6000.0/ScriptReference/Application-targetFrameRate.html)
11. [셰이더 스터터 예방](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/shader-troubleshooting/shader-reduce-stalling/shader-prevent-stutter)

---

<!-- 2차 (GPT) -->
## 1차 조사에서 덜 다룬 Unity 성능 사례

프레임을 크게 늦추는 지점은 같은 기능 안에서도 달라집니다. 아래는 스프라이트 배칭 조건, 물리 쿼리와 콜백, 런타임 코드 함정, 효과·UI·오디오, 다수 적 처리의 구체적인 메커니즘과 확인 지점입니다.

### 2D 렌더링·스프라이트

- **정렬 순서와 배칭** — 투명 렌더러는 화면에 보이는 순서를 지켜야 해서, Unity는 정렬된 렌더러 목록에서 조건이 맞는 이웃끼리 배칭합니다. 같은 Sprite Atlas에 들어 있어도 중간에 다른 텍스처·머티리얼·셰이더가 끼거나 Atlas 페이지가 달라지면 배치가 나뉠 수 있습니다. SRP Batcher는 같은 셰이더 변형을 쓰는 드로우의 CPU 상태 설정 비용을 낮추지만, 드로우콜을 하나로 합치는 기능은 아닙니다. Frame Debugger에서 분할 이유를 보고, 함께 그려질 스프라이트의 Atlas·머티리얼·정렬 순서를 맞추세요. [1][2][3] Unity Issue Tracker에는 Unity 6.0 URP에서 동일한 SpriteRenderer도 배칭되지 않는 사례가 등록돼 있으므로, 엔진 버전과 실제 Frame Debugger 결과를 함께 확인하는 편이 안전합니다. [4]

- **SpriteMask의 숨은 비용** — SpriteMask는 SRP Batcher와 호환되지 않아 해당 렌더러가 동적 배칭 경로로 전환될 수 있습니다. 여러 마스크가 서로 영향을 주면 렌더 순서 관리도 복잡해집니다. 마스크 전후의 배치 수를 Frame Debugger에서 비교하고, 꼭 필요한 구간에만 마스크를 두세요. [5]

- **Light2D와 Shadow Caster** — 빛이 적용되는 픽셀 범위, 정렬 레이어, Blend Style, 그림자 캐스터 수가 늘면 조명·그림자 텍스처 작업이 증가합니다. 특히 캐스터는 영향을 주는 각 Light2D마다 그려집니다. 2D Graphics Profiler에서 `Light Textures`, `Shadow Textures`, `Shadow Casters Draw Calls`, `Draw Shadow Time`을 확인하고, 큰 광원·그림자 광원·Blend Style 수를 줄여 보세요. [6]

- **PixelPerfectCamera** — `Upscale Render Texture`는 낮은 기준 해상도로 장면을 그린 뒤 임시 텍스처를 확대합니다. 픽셀 모양을 유지하는 데 유용하지만, 임시 렌더 타깃과 확대 단계가 추가되므로 GPU 병목이 있는 장면에서는 설정을 켜고 끈 빌드를 비교하세요. 카메라 기능이 항상 병목이라는 뜻은 아닙니다. [7]

- **Sprite.Create와 타일 GameObject** — Sprite.Create를 매 프레임 호출하면 매번 Sprite를 생성하고 스프라이트 메시를 구성하는 일을 반복합니다. Unity Discussions에서는 큰 텍스처의 기본 `Tight` 메시 생성이 오래 걸린 사례가 있고, Stack Overflow에도 유사 사례가 보고됐습니다. 프레임별 Sprite는 초기화 때 한 번 만들고 재사용하세요. `FullRect`는 더 빠를 수 있지만 투명 영역까지 메시가 덮으므로 용도에 맞게 선택해야 합니다. [8] 타일마다 GameObject를 만들면 Transform·Renderer·Collider 관리 비용도 타일 수만큼 생깁니다. Unity의 2D 타일맵 비교에서는 구형 iPhone 7 테스트 장면이 스프라이트 오브젝트 방식 244ms, Tilemap 방식 13ms였고 RAM 사용량도 크게 차이 났습니다. 정적 바닥·발판은 Tilemap 및 CompositeCollider2D 전환 후보입니다. [9]

### Physics2D

- **공격 쿼리의 검색 비용** — `OverlapCircleAll`은 결과 배열을 매번 만들고, 쿼리 자체도 겹치는 콜라이더와 그 모양을 검사합니다. Unity Discussions의 한 사례에서는 반경 30 쿼리가 느린 원인이 큰 결과 수가 아니라 복잡한 PolygonCollider2D의 분할 도형 수였습니다. Unity 6에서는 `NonAlloc` 접미사 API 대신 재사용 배열이나 List를 받는 `Physics2D.OverlapCircle` 오버로드를 확인하세요. Profiler에서 쿼리 시간·`GC.Alloc`을 함께 보고, ContactFilter2D와 레이어로 후보를 줄이며 매 프레임 반복할 필요가 없는 검사는 간격을 두세요. [10]

- **콜백 폭증과 할당** — 몹끼리 접촉하면 접촉 수에 따라 충돌·트리거 콜백이 늘고, `OnCollisionStay2D`는 물리 스텝마다 호출될 수 있습니다. 2D 물리 설정에서 Reuse Collision Callbacks를 확인하면 `Collision2D` 데이터의 반복 할당을 줄일 수 있습니다. 콜백에서 매번 검색·문자열 처리·오브젝트 생성을 하는지도 살펴보세요. [12]

- **Transform 동기화와 물리 스텝** — `Physics2D.autoSyncTransforms`가 켜진 채 Transform을 바꾸고 쿼리하는 패턴을 반복하면 물리 월드 동기화가 비용이 됩니다. 보통 자동 동기화를 끄고 변경을 모아 두며, 꼭 필요할 때만 수동 동기화하세요. Script 시뮬레이션 모드는 실행 시점 제어용이지 자동 성능 향상 옵션은 아닙니다. 또한 프레임 지연 뒤 여러 FixedUpdate가 한 프레임에 몰리면 물리 부하가 더 커지는 ‘spiral of doom’이 생길 수 있습니다. `FixedUpdate` 호출 횟수와 물리 시뮬레이션 시간을 보고 Fixed Timestep·Maximum Allowed Timestep을 조정하되, 정확도와 움직임 안정성도 확인하세요. [11][13]

### 스크립트·UI·효과·오디오

- **반복 검색과 작은 할당** — `Find*`, `GetComponent`, `Camera.main`을 핫 루프에서 반복하면 불필요한 검색과 엔진 API 호출이 누적됩니다. Awake나 초기화 때 참조를 저장하고, CPU Usage의 호출 횟수와 `GC.Alloc`으로 확인하세요. `Camera.main`은 Unity 2020.2 이후 캐시가 개선됐으므로 버전에 따른 차이도 고려해야 합니다. [14] LINQ, 클로저, 박싱, 반복 문자열 생성은 짧아 보여도 매 프레임 실행되면 할당을 쌓을 수 있습니다. `foreach`도 모든 경우에 할당되는 것은 아니므로, 인터페이스 열거·LINQ 체인 등 실제 `GC.Alloc`이 나타난 경로를 고치세요. `WaitForSeconds`를 반복 생성하는 코루틴도 캐싱 대상입니다. [14]

- **Update 호출·메시지 전달·로그** — Unity 공식 자료는 수백~수천 개의 MonoBehaviour가 각각 빈번한 프레임 콜백을 가질 때 중앙 업데이트 매니저가 도움이 될 수 있다고 설명합니다. 전부 바꿀 필요는 없고, Profiler에서 콜백 관리 비용이 두드러질 때 등록된 활성 객체만 처리하는 방식을 검토하세요. [15] `SendMessage`는 문자열로 컴포넌트 메서드를 찾아 호출하므로 직접 참조나 이벤트보다 비쌀 수 있습니다. [16] `Debug.Log`도 릴리스 빌드에서 자동 제거된다고 가정하지 마세요. 로그가 많은 경로는 비활성화하고, 필요한 로그도 스택 트레이스 비용을 설정에서 확인하세요. [16]

- **이벤트 구독 누수** — 파괴되거나 비활성화된 객체가 정적 이벤트 구독을 유지하면 발행자가 객체를 계속 참조해 수거를 막고, 이후 불필요한 핸들러 호출도 발생할 수 있습니다. `OnEnable`에서 구독했다면 `OnDisable`에서 해제하고, Memory Profiler 스냅샷에서 씬 전환 후 남는 객체를 확인하세요. [17]

- **TMP·uGUI·파티클·오디오** — 자주 바뀌는 긴 TMP 문자열은 텍스트 메시 생성 비용을 만들고, 중첩 Layout Group이나 ContentSizeFitter는 레이아웃 재계산 범위를 넓힐 수 있습니다. 값이 변할 때만 텍스트를 갱신하고 `Canvas.SendWillRenderCanvases`, TMP 메시 생성, Layout 마커를 확인하세요. [18] Particle System은 화면 밖에서 멈춘 뒤 다시 나타날 때 큰 시뮬레이션 단계를 처리해 복잡한 시스템에서 스파이크를 낼 수 있습니다. Culling Mode와 Max Particles를 확인하세요. [19] 몹 사망음이 겹칠 때는 Audio Profiler의 Playing Audio Sources, Audio Voices, Total Audio CPU와 Virtual 여부를 확인하고, 낮은 우선순위 효과음의 동시 재생 수를 조절하세요. [20]

### 몹이 많은 게임의 실제 사례

- **Deep Rock Galactic: Survivor 모바일 포트** — Funday Games와 Piktiv은 1,000마리 적 이동, 500마리 적의 자동 공격 등 재현 가능한 시나리오를 만들어 CPU·GPU·메모리를 측정했습니다. 적마다 NavMesh 경로를 계산하던 비용은 목표 방향을 공유하는 Flow Field로 옮기고, 공간 쿼리는 KD-tree로 대체했습니다. 적 애니메이션은 스키닝 대신 텍스처에 굽고 GPU 셰이더로 버텍스를 움직였습니다. 피해 숫자도 적마다 TMP 메시를 만드는 대신 숫자 스프라이트 시트를 쓰는 Particle System으로 바꿨습니다. 이동과 물리는 Burst·Jobs 체인으로 처리해 기본 Physics 시스템 바깥으로 옮겼습니다. Unity 사례 보고는 포트 과정에서 최대 물리 실행 시간이 기존의 30%로 줄고 60 FPS 목표를 달성했다고 전합니다. 이는 수십 마리 게임에 그대로 적용할 처방이라기보다, 적 수에 따라 비용이 커지는 시스템부터 분리한 사례입니다. [21]

- **Unity Unite·커뮤니티 사례** — Unite 2025의 *Survival Kids* 세션은 GameObject 기반 플레이에도 Burst Jobs와 TransformAccessArray를 적용해 전체 ECS 전환 없이 병목을 줄인 과정을 다룹니다. [22] Reddit의 생존자류 개발자는 500~700마리부터 Physics2D 성능이 급락했다고 보고했고, Stack Overflow의 1,000마리 boid 사례에서는 매 프레임 `OverlapCircleAll`·LINQ·배열 생성을 겹쳐 사용했습니다. 사용자 사례는 하드웨어와 설정에 따라 달라지므로, 몹 수·쿼리 반경·콜라이더 수를 고정한 재현 장면으로 확인하세요. [23][24]

### 출처 URL

1. [Unity Discussions: 2D 정렬과 렌더러 순서](https://discussions.unity.com/t/how-does-sorting-layer-work-under-the-hood/900375)
2. [Unity Sprite Atlas 문서](https://docs.unity.com/en-us/engine/6000.0/manual/unity2d/sprite/atlas/atlas-introduction)
3. [Unity SRP Batcher 문서](https://docs.unity3d.com/es/2021.1/Manual/SRPBatcher.html)
4. [Unity Issue Tracker: URP SpriteRenderer 배칭 사례](https://issuetracker.unity.com/issues/21040)
5. [Unity Discussions: URP 2D 조명·그림자 기법](https://discussions.unity.com/t/2d-light-and-shadow-techniques-with-the-universal-render-pipeline/1641848)
6. [Unity 2D Graphics Profiler 문서](https://docs.unity.com/en-us/engine/7000.0/manual/unity2d/2d-urp/2d-index/2d-graphics-profiler-module-reference)
7. [Unity Pixel Perfect Camera 문서](https://docs.unity.cn/Components/urp/2d-pixelperfect-ref.html)
8. [Stack Overflow: Sprite.Create 메시 타입 성능 사례](https://stackoverflow.com/questions/67981287/drawing-to-a-texture-in-unity-is-very-slow)
9. [Unity Korea: Tilemap 2D 성능 최적화](https://unity.com/kr/how-to/optimize-performance-2d-games-unity-tilemap)
10. [Unity Physics2D 쿼리 API](https://docs.unity.com/en-us/engine/6000.5/script-reference/unityengine/physics2d/overlapcircle), [Discussions: 복잡한 콜라이더와 Overlap 비용](https://discussions.unity.com/t/overlap-circle-optimization-issues/915590)
11. [Physics2D.autoSyncTransforms 문서](https://docs.unity3d.com/kr/6000.0/ScriptReference/Physics2D-autoSyncTransforms.html), [Physics2D 시뮬레이션 모드 문서](https://docs.unity3d.com/jp/6000.0/ScriptReference/SimulationMode2D.Script.html)
12. [Unity Physics2D 콜백 재사용 문서](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/physics2d/reusecollisioncallbacks)
13. [Unity: 고정 물리 시간 간격과 성능](https://unity.com/how-to/enhanced-physics-performance-smooth-gameplay)
14. [Unity 프로그래밍 베스트 프랙티스](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/optimization/programming-best-practices)
15. [Unity 커스텀 업데이트 매니저](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/managing-update-order/events-per-frame-optimization), [Unity 블로그: 10,000 Update 호출](https://unity.com/blog/engine-platform/10000-update-calls)
16. [Unity 고급 프로그래밍·코드 아키텍처](https://unity.com/how-to/advanced-programming-and-code-architecture), [Unity Learn: 성능 문제 해결과 SendMessage](https://learn.unity.com/tutorial/fixing-performance-problems-2019-3)
17. [Android Developers: Unity 메모리 누수와 이벤트 구독](https://developer.android.com/games/engines/unity/unity-lmks)
18. [Unity UI 최적화 팁](https://unity.com/how-to/unity-ui-optimization-tips), [Unity Discussions: TMP 속도 문제](https://discussions.unity.com/t/text-mesh-pro-speed-problem/746943)
19. [Unity Particle System Culling Mode 문서](https://docs.unity.com/en-us/engine/6000.7/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)
20. [Unity Audio Profiler 문서](https://docs.unity.com/en-us/engine/7000.0/manual/audio/profiler)
21. [Unity: Deep Rock Galactic: Survivor 모바일 최적화 사례](https://web-prd.hexagon.unity.com/blog/optimizing-deep-rock-galactic-survivor-for-mobile)
22. [Unite 2025: Survival Kids GameObject 최적화 사례](https://www.youtube.com/watch?v=ZkvK0mX-id4)
23. [Reddit: 생존자류 게임에서 Physics2D 적 수 병목](https://www.reddit.com/r/Unity3D/comments/1k1gaqk/collision_avoidance_and_detection_with_hundreds_of_entities/)
24. [Stack Overflow: 1,000 boid와 OverlapCircleAll 최적화](https://stackoverflow.com/questions/65494312/overlapcircleall-optimization)

---

<!-- 3차 (GPT) -->
## 3차 조사: 엔진·빌드·플랫폼·체감 끊김

이번 범위는 앞선 조사에서 다룬 일반적인 스크립트·물리·렌더링 병목과 구분해, 실제 프레임 작업이 길어진 경우와 화면 움직임만 끊겨 보이는 경우를 함께 정리했다. 확인은 Editor Play Mode보다 **목표 설정의 독립 실행 빌드**에서 시작하는 편이 정확하다.

### 셰이더·그래픽 API·빌드

- **셰이더 변형·PSO 첫 사용 히치** — Unity가 셰이더 변형을 읽었다고 GPU가 바로 쓸 준비까지 끝난 것은 아니다. 첫 렌더에서 드라이버가 GPU용 셰이더 표현을 만들 수 있고, DX12·Vulkan에서는 셰이더뿐 아니라 정점 배치·렌더 타깃 등 그래픽 상태 조합도 PSO 생성에 관여한다. 같은 이펙트가 첫 등장 때만 멈추고 `Shader.CreateGPUProgram`이 보이는지 확인한다. 실제 플레이에서 쓰는 변형은 `ShaderVariantCollection`에 수집해 예열하되, DX12·Vulkan에선 이 방식만으로 필요한 PSO 상태까지 맞지 않을 수 있다. Unity 6의 `GraphicsStateCollection`은 런타임 상태를 기록해 점진적으로 예열할 수 있지만 Experimental API다. 효과가 처음 나오는 시점에 예열하는 대신 로딩 화면에서 미리 준비한다. [1][2][3] NVIDIA는 PSO 생성을 컴파일 관련 스톨이 생기는 지점으로 설명하고, AMD도 런타임 PSO 생성을 피하고 캐시를 공유하라고 권한다. Intel의 사전 컴파일 셰이더 배포도 첫 플레이 중 컴파일을 줄이려는 사례다. [4][5][6] **실제 패치 사례:** Horizon Zero Dawn PC 패치 1.11은 플레이 중 셰이더 컴파일로 인한 끊김을 줄이는 대신 로딩 화면이 길어질 수 있다고 안내했다. [7]

- **DX11·DX12·Vulkan과 Graphics Jobs** — 그래픽 API에 따라 드라이버와 엔진이 맡는 일, 스레드 처리 방식, 프레젠테이션 경로가 달라진다. 낮은 수준의 API라고 항상 더 빠른 것은 아니다. Unity Discussions에도 같은 장면에서 API별 결과가 달랐다는 개발자 보고가 있지만, 한 프로젝트의 비교를 일반적인 성능 순위로 볼 수는 없다. 같은 릴리스 설정과 장면으로 API별 CPU·GPU 시간, 프레임 시간, 안정성을 비교한다. Graphics Jobs는 렌더링 명령 처리를 여러 작업 스레드로 나누는 옵션이므로 렌더 스레드가 병목일 때 효과가 있는지 확인하고, 켜고 끈 빌드를 비교한다. 특정 PC 결과에 따라 API와 옵션을 선택한다. [8][9] 멀티모니터 복제 화면에서 DX11·DX12 창 모드 프레임률이 낮아진 Unity 이슈도 있었다. 이는 구버전의 특정 재현 사례로, 모든 다중 모니터 문제의 원인으로 일반화하면 안 된다. [10]

- **개발 빌드·스크립팅 백엔드·프로파일러 착시** — Editor는 게임과 CPU·GPU·메모리를 공유한다. Development Build, Script Debugging, Deep Profile은 측정용 계측이나 디버깅 기능으로 실행 성능을 바꿀 수 있고, Deep Profile은 메서드 호출 계측 비용을 추가한다. Mono는 JIT, IL2CPP는 AOT 방식이라 첫 실행·컴파일·실행 특성이 다르지만, 백엔드 이름만으로 최종 성능을 단정할 수 없다. Editor, 계측된 개발 빌드, 일반 독립 실행 빌드를 구분해 비교하고, 최종 판정은 배포 설정과 목표 PC에서 한다. [11][12][13]

### 로딩·메모리·오디오

- **비동기 씬 로드 뒤 활성화 스파이크** — `LoadSceneAsync`는 데이터 읽기와 역직렬화를 백그라운드에서 진행해도 씬 활성화와 오브젝트 통합, `Awake`·`OnEnable`·`Start` 작업이 한꺼번에 몰릴 수 있다. 로딩 진행률은 0.9 부근인데 활성화 프레임에서 멈추는지, Profiler의 `Application.Integrate Assets in Background` 및 씬 진입 직후 메인 스레드 작업을 살펴본다. `allowSceneActivation`으로 전환 시점을 관리하고, 무거운 초기화를 한 콜백에 몰지 말고 여러 프레임에 나눠 처리한다. [14][15]

- **Async Upload Pipeline 우회·버퍼 조정** — Unity의 비동기 업로드는 텍스처·메시 데이터를 렌더 스레드에 시간 분할해 넘긴다. 하지만 `Resources` 로딩, `LoadImage`, Read/Write 텍스처 등은 해당 경로를 타지 않을 수 있다. 특히 Resources에 둔 VFX를 전투 중 처음 불러오면 동기 로드와 GPU 준비가 겹칠 여지가 있다. `AsyncUploadManager` 계열 마커와 `Application.Integrate Assets in Background`를 보고, `asyncUploadTimeSlice`·버퍼 크기와 백그라운드 통합 우선순위를 조절한다. 시간을 줄이면 업로드는 느려질 수 있으므로 실제 장면에서 확인한다. [16][17]

- **Resources와 Addressables** — Resources 폴더의 에셋은 참조 여부와 관계없이 빌드에 포함되고, 폴더가 커지면 빌드와 시작 시간이 늘 수 있다. Resources에서 불러온 에셋은 명시적으로 해제하기 전까지 메모리에 남을 수 있다. 전투 중 `Resources.Load`를 호출하는 구조라면 필요한 에셋을 메뉴·로딩 단계에서 준비하거나 Addressables로 옮기는 것을 검토한다. Addressables도 첫 API 호출에서 시스템 초기화와 카탈로그 로드가 일어날 수 있어 미리 `InitializeAsync`할 수 있다. 이름 그대로 `InstantiateAsync`라 해도 의존성 로드는 비동기일 수 있지만 실제 Instantiate는 일반적으로 동기 작업이므로 한 프레임에 여러 개 만들면 스파이크가 남을 수 있다. [18][19]

- **오디오 첫 재생 지연** — `Decompress On Load`는 재생 CPU 부담을 낮추지만 클립을 로드할 때 압축 해제 작업과 메모리 비용이 든다. `Compressed In Memory`는 재생 중 디코딩 비용이 생기며, `Streaming`은 디스크 읽기와 스트리밍 스레드 사용이 따른다. 사용하지 않은 클립을 처음 재생할 때 지연되는지 확인하고, 자주 쓰는 짧은 효과음은 미리 로드하며 큰 배경음은 메모리·CPU 조건에 맞춰 압축 방식과 Streaming을 비교한다. `Load In Background`도 검토하되, 아직 로드 중인 클립의 재생은 준비될 때까지 늦어질 수 있다. Audio Profiler에서 DSP·Streaming CPU와 메모리를 확인한다. [20]

- **Incremental GC의 한계와 수동 수집** — Incremental GC는 수집 작업을 여러 프레임으로 나눠 긴 멈춤을 완화하지만, 총 작업량이나 할당 자체를 없애지는 않는다. 참조 변경이 많으면 마킹 작업이 다시 필요해져 이득이 줄거나 전체 수집으로 돌아갈 수 있다. GC 마커와 프레임 시간을 확인하고, `GC.Collect`를 전투 중 주기적으로 강제하지 않는다. `CollectIncremental`은 기다리는 시간에 제한된 수집 작업을 허용하는 용도다. 씬 전환 등 허용 가능한 구간에 적용해도 실제 빌드에서 스파이크가 줄었는지 측정한다. [21][22]

### 프레임 시간과 화면 움직임

- **긴 프레임 뒤 `deltaTime`·물리 따라잡기** — 큰 프레임 히치 뒤에는 `FixedUpdate`가 여러 번 실행될 수 있다. `Time.maximumDeltaTime`은 한 프레임의 `deltaTime`과 그 안에서 실행할 FixedUpdate 횟수를 제한한다. 낮추면 따라잡기 폭주는 줄 수 있지만 게임 시간이 실제 경과 시간보다 덜 진행될 수 있다. Profiler에서 히치 뒤 FixedUpdate 반복 여부를 확인하고, 값은 게임 반응과 물리 안정성에 맞춰 조정한다. [23]

- **물리 보간과 PixelPerfect 카메라 지터** — 렌더 프레임과 고정 주기의 물리 업데이트가 어긋나면 Rigidbody를 따라가는 카메라가 끊겨 보일 수 있다. 프레임 시간은 일정한데 캐릭터만 흔들린다면 추적 대상 Rigidbody의 Interpolate를 켜 비교한다. PixelPerfect의 픽셀 격자 스냅은 카메라·캐릭터가 한 픽셀 단위로 이동하게 해 움직임을 계단형으로 보이게 할 수도 있다. Profiler와 영상에서 실제 프레임 간격이 튀는지, 화면 위치만 픽셀 단위로 건너뛰는지 구분하고, 스냅·추적 보간·이동 속도를 따로 비교한다. [24][25] Unity는 `deltaTime` 측정의 미세한 변동이 움직임 지터로 느껴질 수 있는 문제를 별도 엔진 블로그에서 다뤘다. [26]

- **히트스톱의 `timeScale = 0`** — 0이면 `FixedUpdate`와 `WaitForSeconds` 코루틴은 진행하지 않는다. `Animator`의 Normal 모드는 게임 시간에 묶이지만 UnscaledTime은 계속 움직인다. 따라서 히트스톱 중 적·물리만 멈추고 UI나 일부 애니메이션은 움직이는 현상이 생길 수 있는데, 이는 렉과 다른 시간 설정 결과다. 히트스톱 종료 타이머는 `WaitForSecondsRealtime` 등 비스케일 시간으로 처리하고, 애니메이션별 업데이트 모드와 `fixedDeltaTime` 복구를 점검한다. [27]

- **VSync·VRR·창 모드와 Present 지연** — VSync는 화면 주사와 표시를 동기화하고, G-Sync·FreeSync 같은 VRR은 지원 범위에서 주사율을 프레임 생성 속도에 맞춘다. Windows의 DXGI flip model은 현대적인 창·보더리스 표시 경로에서 성능과 지연 이점을 제공할 수 있으며, 독점 전체화면이 늘 더 빠르다고 단정할 수 없다. 창·보더리스·전체화면, VSync, VRR 조합을 바꿔 Present 대기와 프레임 시간 분포를 비교한다. Windows 11은 호환되는 DX10/11 창 게임을 flip model 경로로 전환하는 옵션도 제공한다. [28][29][30] 모니터 복제·주사율이 다른 다중 모니터는 별도 비교 변수로 두고 PresentMon 등으로 표시 간격을 확인한다. Unity Issue Tracker에도 복제 모드에서 프레임률이 떨어진 특정 사례가 기록돼 있다. [10]

- **Windows 타이머·전원·GPU·오버레이** — 높은 타이머 해상도 요청은 스케줄러 전환과 전력 사용을 늘릴 수 있고, Windows 버전에 따라 적용 범위도 다르다. 임의로 타이머 해상도를 높이는 처방은 피하고, 배터리·전원 연결 상태, CPU/GPU 클럭·온도, Windows 그래픽 설정에서 실제 선택된 GPU를 확인한다. Windows는 앱별 고성능 GPU를 지정할 수 있고, 발열 시 CPU는 보호를 위해 클럭을 낮출 수 있다. Discord·Game Bar·GPU 오버레이·녹화 기능은 하나씩 끄고 비교해 원인 후보를 분리한다. [31][32][33]

- **입력 지연과 렉 구분** — 프레임 시간 그래프가 안정적인데 입력 반응만 늘 늦으면 입력 처리·프레임 대기열·화면 표시 지연을 의심한다. 입력 직후 특정 순간에만 캐릭터와 화면이 함께 멈추고 프레임 시간이 튀면 실제 히치 가능성이 높다. 입력 시점부터 화면 반응까지를 고속 촬영하거나 같은 장면에서 VSync·창 모드·입력 설정을 바꿔 비교한다. Unity의 프레임 시간 블로그도 렌더 대기와 입력 지연의 관계를 설명한다. [26][28]

### 로그·저장

- **로그와 동기 저장 히치** — 로그를 매 프레임 남기면 Player.log 쓰기와 문자열·스택 트레이스 생성이 누적될 수 있다. Full 스택 트레이스는 비용이 크다. Windows Player.log 위치와 로그 발생 프레임을 대조하고, 반복 로그·불필요한 스택 출력을 줄인다. 저장도 큰 상태를 직렬화한 뒤 `File.WriteAllText`처럼 동기 파일 쓰기를 메인 스레드에서 하면 디스크 지연만큼 프레임이 멈출 수 있다. 저장 직렬화와 쓰기 시간을 따로 기록하고, 메인 스레드에서 저장 데이터를 짧게 스냅샷한 뒤 파일 쓰기를 비동기 처리하는 방식을 검토한다. [34][35]

### 출처 URL

1. [Unity — 셰이더 로딩 및 예열](https://docs.unity3d.com/6000.0/Documentation/Manual/shader-loading.html)
2. [Unity — ShaderVariantCollection.WarmUp](https://docs.unity3d.com/kr/6000.0/ScriptReference/ShaderVariantCollection.WarmUp.html)
3. [Unity — GraphicsStateCollection.WarmUp](https://docs.unity3d.com/kr/6000.0/ScriptReference/Experimental.Rendering.GraphicsStateCollection.WarmUp.html)
4. [NVIDIA — Pipeline State Objects 성능 가이드](https://developer.nvidia.com/blog/advanced-api-performance-pipeline-state-objects/)
5. [AMD GPUOpen — RDNA 성능 가이드](https://gpuopen.com/learn/rdna-performance-guide/)
6. [Intel — Precompiled Shaders](https://www.intel.com/content/www/us/en/support/articles/000102440/graphics.html)
7. [Horizon Zero Dawn — PC Patch 1.11](https://store.steampowered.com/oldnews/?appgroupname=Horizon+Zero+Dawn&appids=1151640&enddate=1793516400&feed=steam_community_announcements)
8. [Unity — PlayerSettings.graphicsJobs](https://docs.unity3d.com/kr/6000.0/ScriptReference/PlayerSettings-graphicsJobs.html)
9. [Unity Discussions — DX11·DX12 성능 비교 토론](https://discussions.unity.com/t/is-performance-parity-planned-between-dx11-and-dx12/1616930)
10. [Unity Issue Tracker — 복제된 다중 모니터에서 프레임률 저하](https://issuetracker.unity3d.com/issues/frame-rate-drops-when-using-multiple-monitors-with-duplicated-screen)
11. [Unity — 애플리케이션 프로파일링](https://docs.unity3d.com/2022.2/Documentation/Manual/profiler-profiling-applications.html)
12. [Unity — 스크립팅 백엔드 소개](https://docs.unity3d.com/jp/current/Manual/scripting-backends-intro.html)
13. [Unity — Build Settings 및 Deep Profiling](https://docs.unity3d.com/cn/2022.3/Manual/BuildSettings.html)
14. [Unity — AsyncOperation.allowSceneActivation](https://docs.unity3d.com/kr/current/ScriptReference/AsyncOperation-allowSceneActivation.html)
15. [Unity — Application.backgroundLoadingPriority](https://docs.unity3d.com/cn/current/ScriptReference/Application-backgroundLoadingPriority.html)
16. [Unity — QualitySettings.asyncUploadTimeSlice](https://docs.unity3d.com/ja/current/ScriptReference/QualitySettings-asyncUploadTimeSlice.html)
17. [Unity — 런타임 에셋 관리와 Resources](https://docs.unity3d.com/kr/6000.0/Manual/assets-managing-introduction.html)
18. [Addressables — InitializeAsync](https://docs.unity3d.com/ja/Packages/com.unity.addressables%401.20/api/UnityEngine.AddressableAssets.Addressables.InitializeAsync.html)
19. [Addressables — InstantiateAsync](https://docs.unity3d.com/ja/Packages/com.unity.addressables%401.20/api/UnityEngine.AddressableAssets.Addressables.InstantiateAsync.html)
20. [Unity — AudioClip 로드 방식 및 백그라운드 로드](https://docs.unity3d.com/ja/6000.0/ScriptReference/AudioClip-loadInBackground.html)
21. [Unity — Incremental Garbage Collection](https://docs.unity3d.com/cn/2023.1/Manual/performance-incremental-garbage-collection.html)
22. [Unity — GarbageCollector.CollectIncremental](https://docs.unity3d.com/ja/current/ScriptReference/Scripting.GarbageCollector.CollectIncremental.html)
23. [Unity — Time.maximumDeltaTime](https://docs.unity3d.com/cn/6000.0/ScriptReference/Time-maximumDeltaTime.html)
24. [Unity — Rigidbody.interpolation](https://docs.unity3d.com/kr/6000.0/ScriptReference/Rigidbody-interpolation.html)
25. [Unity — 2D Pixel Perfect 패키지](https://docs.unity3d.com/ja/current/Manual/com.unity.2d.pixel-perfect.html)
26. [Unity 엔진 블로그 — Fixing Time.deltaTime for smoother gameplay](https://unity.com/blog/engine-platform/fixing-time-deltatime-in-unity-2020-2-for-smoother-gameplay)
27. [Unity — Time.timeScale](https://docs.unity3d.com/ja/6000.0/ScriptReference/Time-timeScale.html)
28. [Microsoft — DXGI Flip Model](https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/dxgi-flip-model)
29. [Microsoft — Variable Refresh Rate Displays](https://learn.microsoft.com/en-us/windows/win32/direct3ddxgi/variable-refresh-rate-displays)
30. [Microsoft — Windows 11 창 게임 최적화](https://support.microsoft.com/en-au/windows/hardware/display-graphics/optimizations-for-windowed-games-in-windows-11)
31. [Microsoft — timeBeginPeriod](https://learn.microsoft.com/en-us/windows/win32/api/timeapi/nf-timeapi-timebeginperiod)
32. [Microsoft — Windows 앱별 GPU 선택](https://support.microsoft.com/en-au/windows/hardware/display-graphics/optimizations-for-windowed-games-in-windows-11)
33. [Intel — CPU 스로틀링과 게임 끊김](https://www.intel.com/content/www/us/en/support/articles/000088048/processors.html)
34. [Unity — Player 로그 파일](https://docs.unity3d.com/es/current/Manual/LogFiles.html)
35. [Microsoft — 비동기 파일 접근](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/async/using-async-for-file-access)
36. [GDC Vault — Advanced Shader Delivery on Windows](https://gdcvault.com/play/1036022/Advanced-Shader-Delivery-on-Windows)

---

## 4차 조사(Claude 직접): 1~3차에 없던 원인 + 측정 방법 + 우리 코드 점검

### A. 1~3차에 없던 원인

- **한글 동적 폰트 아틀라스** — 동적 폰트는 처음 보는 글자를 실행 중에 래스터화해 아틀라스에 넣는다. 한글은 완성형 음절이 11,172자라 아틀라스가 빨리 차고, 새 글자가 처음 나올 때(대사·유물 설명·숫자 아닌 문구) 그 프레임에 래스터화·텍스처 갱신이 몰린다. 아틀라스가 꽉 차면 다시 만드는 비용도 생긴다. 권장 패턴은 "쓰는 글자만 담은 정적 아틀라스 + 동적 폴백(멀티 아틀라스)". 우리 UI는 레거시 `Font`(DNFBitBitv2) 동적 폰트라 같은 계열 위험이 있다 — 새 화면을 처음 열 때 멈칫하면 의심. [W1][W2]
- **풀의 `SetActive` 자체 비용** — 풀링은 Instantiate보다 싸지만 공짜가 아니다. 켜고 끌 때 `OnEnable`/`OnDisable`·렌더러 등록·Transform 더티 처리가 돈다. 한 프레임에 수백 개를 켜고 끄면 스파이크가 된다. 무거운 초기화는 `OnEnable`에서 빼고, 매 프레임 켜고 끄는 대신 "켜 둔 채 위치·투명도만 바꾸기"를 검토. [W3]
- **`renderer.material` 접근 = 머티리얼 복제** — 읽기만 해도 렌더러마다 사본이 생기고 직접 지우기 전까지 남는다(메모리 누수·배칭 깨짐). `sharedMaterial`을 쓰고, 렌더러별 값은 `MaterialPropertyBlock` — 단 MPB를 붙이면 그 렌더러는 SRP Batcher에서 빠진다. 우리 코드에는 `.material` 접근이 0건(확인함). [W4][W5]
- **URP 렌더 패스·카메라 설정** — Unity 6 URP(Render Graph)는 패스 하나하나가 CPU 비용이다. 2D 도트 게임에선 HDR·MSAA를 끄고, 중간 텍스처는 Auto, 오버레이 카메라 스택·후처리는 필요할 때만. [W6][W7]
- **Transform 계층** — 깊은 계층에서 자주 움직이는 물체, 실행 중 `SetParent`는 계층 데이터 재배치·변경 전파 비용이 든다. 자주 움직이는 물체는 루트 가까이 평평하게, 루트당 수십 개 단위로 묶는다. [W8]
- **콜라이더를 Transform·offset으로 움직이기** — 2D 물리는 Rigidbody2D로 움직이는 것이 가장 싸다. 콜라이더 크기·offset을 매 프레임 바꾸면 모양 재계산과 겹침 해소가 생긴다. [W9]
- **에디터 착시** — Play 중 Scene 뷰가 열려 있으면 장면을 한 번 더 그린다. 스크립트 아이콘 기즈모·인스펙터 갱신·대량 로그도 에디터만의 비용이다. 에디터에서만 끊기면 Scene 뷰를 닫고 다시 본다. [W10]

### B. 측정 방법(무엇으로 어떻게)

1. **재현 장면 고정** — 몹 수·스킬·시간을 고정한 시나리오(예: "몹 60마리 + 살수 집중 5층 10초")를 테스트로 만들어 매번 같은 조건에서 잰다(DRG: Survivor도 이 방식). 우리 캡처 테스트(`TmpBladeVfxCapture`) 구조를 재활용할 수 있다.
2. **빌드에서 잰다** — 에디터 수치는 참고만. Development Build + Autoconnect Profiler로 프로파일링하되, 최종 판정은 일반 빌드.
3. **게임 안 계측** — `ProfilerRecorder`로 "CPU Main Thread Frame Time"·GC 할당량·드로우콜을 읽어 화면에 띄우거나 로그로 남긴다. ProfilerRecorder를 쓰면 릴리스 빌드에서도 `FrameTimingManager`가 켜진다(지금 `enableFrameTimingStats: 0`). [W11]
4. **도구 분담** — Profiler(CPU Timeline·Hierarchy, GC.Alloc 콜스택), Profile Analyzer(전후 비교·최악 프레임), Memory Profiler(누수·Resources·Sprite 누적), Frame Debugger(배치가 왜 나뉘는지), Physics 2D·2D Graphics·Audio 모듈, 외부는 RenderDoc/PIX(GPU), PresentMon(표시 간격).
5. **평균이 아니라 분포** — 평균 FPS 대신 1% low·최악 프레임 ms·스파이크 횟수를 본다.

### C. 우리 코드·설정 점검(2026-12-09, `feature/relics`)

| 발견 | 위치 | 왜 문제 | 처방 |
|---|---|---|---|
| 풀 꺼내기마다 `pool.RemoveAll` | `Characters/BladeFocusVfx.cs:76` `Get()` | 조각 하나 그릴 때마다 풀 전체를 훑음 → 조각 수 n이면 프레임당 O(n²). 칼선·고리는 조각이 수백 개 | RemoveAll을 프레임당 1번(Refresh 시작)으로 옮기기 |
| 매 프레임 조각을 SetActive 켜고 끔 | `BladeFocusVfx`·`BladeVfx` 풀 | 위 A의 SetActive 비용 | 쓰는 개수가 크게 안 변하면 켜 둔 채 재사용, 남는 것만 끄기(지금도 일부 그렇게 함) |
| 처치 폭발 조각마다 `Sprite.Create` | `BladeFocusVfx.cs:423` `OnShattered` | 몹이 죽을 때마다 스프라이트 6~8개를 새로 만들고 지우지 않음 → 누적·메모리 증가 | 몹 그림별로 캐시하거나 조각 끝나면 `Destroy` |
| **정지 판정이 매 프레임 궤적 점마다 Overlap** | `Characters/BladeCombat.cs:165` `UpdateStasisCatch`(축3에서 추가) | 궤적 점 최대 240개 × 매 프레임 `OverlapCircleAll` = 프레임당 최대 240번 물리 쿼리 + 배열 240개 할당. 집중 5층에서 가장 큰 후보 | 궤적 전체를 덮는 사각형으로 한 번 쿼리 → 몹마다 가장 가까운 점 거리 검사, 또는 새로 추가된 점 근처만 검사 |
| `OverlapCircleAll` 16곳(재사용 배열 0곳) | `BladeCombat` 7곳, `BladeFocusVfx`, `MageAttack`, `GunnerTargets`, `FireTrailZone`, `GravityWellZone`, `MageSkillEffects`, `CharacterMover2D` | 매 호출 배열 할당 → GC. `GravityWellZone`은 매 프레임 + 매 프레임 `new List`, 칼선 틱 피해(`BladeCombat:716`)는 0.22초마다 궤적 점마다, `FireTrailZone`은 틱마다 | 공용 `List<Collider2D>` 버퍼 + `Physics2D.OverlapCircle(pt, r, filter, list)`; 칼선은 궤적 전체를 덮는 박스 한 번 → 점별 거리 검사 |
| 마스크 없는 Overlap | `MageAttack`·`GunnerTargets`·`FireTrailZone`·`GravityWellZone`·`MageSkillEffects`·`BladeFocusVfx` | 땅·발판·플레이어까지 결과에 들어와 후보가 늘어남 | Enemy 레이어 필터 |
| 물리 보간 꺼짐 + 고정 스텝 50Hz | `20_Combat` Player·`Enemy_Base` `m_Interpolate: 0`, `Fixed Timestep 0.02` | 60·144Hz 화면에서 카메라가 따라가는 플레이어가 미세하게 떨려 보일 수 있음(렉으로 오인) | 플레이어만 Interpolate 켜고 비교 |
| `Maximum Allowed Timestep 0.333` | TimeManager | 큰 히치 뒤 FixedUpdate가 최대 16번 몰려 2차 스파이크 | 0.1 안팎으로 낮추고 체감 비교 |
| 전투 중 `Resources.Load` 첫 호출 | `VfxFrames.Get`(캐시 있음), `BladeFocusVfx.Sheet`, `GameplaySfx`(캐시 있음) | 캐시는 있지만 **첫 사용 프레임**에 동기 로드 | 전투 씬 진입 때 쓰는 키를 미리 `Get` |
| LINQ | `GunnerField.cs`, `MageSkillEffects.cs` | 호출 경로에 따라 할당 | 프로파일러에서 GC.Alloc 보이면 제거 |
| Update 61개, GetComponent 258곳 | 전체 | 대부분 캐시돼 있을 것 — 핫루프 안인지만 확인 | 프로파일 후 |
| 설정 양호 | `autoSyncTransforms 0`, `reuseCollisionCallbacks 1`, `gcIncremental 1`, Standalone 품질 Ultra `vSyncCount 1`, 로그 스택트레이스 ScriptOnly | — | 유지 |

### 출처(4차)
- [W1] Unity TextMeshPro — Dynamic font assets: https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.2/manual/FontAssetsDynamicFonts.html
- [W2] Unity Discussions — Dynamic fonts aren't practical for mobile apps with CJK: https://discussions.unity.com/t/dynamic-fonts-arent-practical-for-mobile-apps-with-cjk/800587
- [W3] Unity — Object pooling: https://unity.com/how-to/use-object-pooling-boost-performance-c-scripts-unity · Unity Discussions — Instantiate/Destroy vs Enable/Disable: https://discussions.unity.com/t/instantiate-and-destroy-vs-enable-and-disable/859001
- [W4] Unity Manual — SRP Batcher 비호환(MaterialPropertyBlock): https://docs.unity3d.com/Manual/SRPBatcher-Incompatible.html
- [W5] Unity Discussions — Material instantiation and cleanup: https://discussions.unity.com/t/material-instantiation-and-cleanup/648196
- [W6] Unity 6 — Render graph 최적화: https://docs.unity3d.com/kr/6000.0/Manual/urp/render-graph-optimize.html
- [W7] Unity 6 — URP Asset(HDR·MSAA·Render Scale): https://docs.unity3d.com/6/Documentation/Manual/urp/universalrp-asset.html
- [W8] Unity 블로그 — Spotlight Team: Optimizing the hierarchy: https://unity.com/blog/engine-platform/best-practices-from-the-spotlight-team-optimizing-the-hierarchy · Transform.hierarchyCapacity: https://docs.unity3d.com/ScriptReference/Transform-hierarchyCapacity.html
- [W9] Unity Discussions — Best way to change collider size at runtime: https://forum.unity.com/threads/best-way-to-change-colliders-size-in-runtime.1217055/
- [W10] Unity Issue Tracker — Script icon gizmos cause lag: https://issuetracker.unity3d.com/issues/script-icon-gizmos-cause-lag-slash-performance-issues-in-scene-view-even-when-the-scene-camera-is-not-pointed-at-gizmos · Discussions — Low performance in editor: https://discussions.unity.com/t/low-performance-in-editor-but-working-fine-in-build/674725
- [W11] Unity — FrameTimingManager 기록: https://docs.unity3d.com/Manual/frame-timing-manager-record-timing-data.html
