# 렉 위험 지점 전수 점검 (2026-12-09, `feature/relics`)

> 코드·설정을 읽어서 찾은 후보다. **측정 전**이라 실제 비용 순위는 프로파일러로 확인해야 한다(측정 방법은 [lag-causes.md](lag-causes.md) §0).
> 위험도: 🔴 몹·이펙트 수에 비례하거나 한 프레임에 크게 몰림 / 🟠 자주 도는 작은 할당·검색 / 🟡 첫 사용 1회 히치·체감·설정 / ⚪ 낮음(참고).
> 줄 번호는 이 날 기준이다. 코드가 바뀌면 함수 이름으로 찾는다.

---

## A. 몹 수에 비례하는 것

**1. ✅ (오판 — 이미 해결) 몹끼리 물리 충돌**
- 충돌표(`Physics2DSettings.asset`)에선 Enemy↔Enemy가 켜져 있지만, `Enemies/EnemyMove.cs` `Awake`가 몹 몸마다 `rb.excludeLayers`로 Enemy를 뺀다(2026-10-25 사용자 결정, `EnemySeparationTests`). 적 프리팹 9개는 모두 `Enemy_Base` 변형이라 전부 해당.
- 측정(2026-12-09, 배치 PlayMode, 원형 r0.5 Dynamic 몸을 x∈[-3,3]에 겹쳐 300스텝, 3회 중 최솟값): 몸마다 끄기 / 충돌표에서 끄기 / 충돌 켜짐 = n30 0.046 / 0.046 / 0.070ms, n90 0.164 / 0.161 / 0.273ms, n200 0.475 / 0.475 / 0.828ms. 끝 접촉 수는 끈 두 방식 모두 바닥뿐(n).
- 결론: 격리 측정에서 두 방식 차이가 관찰되지 않아 변경하지 않는다. 충돌표 수정은 에디터가 켜진 채 덮어써질 위험 때문에 예전에 일부러 안 했다(GPT 검토: 정정은 타당, 단 "내부 비용이 같다"까지는 입증 아님).
- 남은 확인: 실제 필드 최대(약 88마리)에서 물리 스텝과 몹 스크립트 비용 비교는 빌드 프로파일로.

**2. ✅ (2026-12-09 처리) 피격 이벤트를 살아 있는 몹 전원이 받던 것**
- 예전: `EnemySkinAnimator`가 몹마다 전역 `CombatEvents.EnemyDamaged`를 구독해, 한 대 맞을 때마다 몹 N 전원이 불리고(광역 k타 × N), 몹 생성·파괴마다 구독자 배열(O(N))을 새로 할당했다.
- 지금: 맞은 몹의 `EnemyHealth`가 자기 애니메이터의 `NotifyHit()`을 직접 부른다(꺼져 있으면 무시). 전역 이벤트는 다른 구독자(타격음·흔들림·유물·칼자국·보스) 때문에 그대로 보낸다. 보스 두 종·`BladeSlashVfx`는 하나씩이라 그대로 둔다.

**3. ✅ (2026-12-09 처리) 몹마다 매 프레임 플레이어 컴포넌트 검색**
- 예전: `EnemyMove.OverlapsTarget()`이 매 프레임 `target.GetComponent<Collider2D>()`, `TryAttack()`이 겹친 동안 매 프레임 `GetComponent<IDamageable>()`.
- 지금: 대상(Transform)이 바뀔 때만 다시 찾는다(`CacheTarget`). `TryAttack`은 인수 없이 캐시를 쓴다. 전제: 플레이어의 `PlayerHealth`·`CircleCollider2D`는 런 내내 같은 컴포넌트(교체하면 캐시가 낡는다 — GPT 지적).

**4. ⚪ (보류) 발판 끝 몹이 Transform을 직접 옮긴다**
- 위치: `EnemyMove.TryTurnBackAtPlatformEdge()`(`transform.position = …`), `WorldRadius`(`lossyScale`).
- 판단: 발판 끝 몹 몇 마리의 쓰기 1회라 비용이 작다. `rb.position`으로 바꾸면 반영 시점이 달라져 이미 두 번 고친 "끝에서 떨림 방지" 동작이 바뀔 위험이 있다. 반지름 캐시는 엘리트가 스폰 직후 스케일을 바꿔 시점 버그 위험. 측정에서 드러나기 전엔 손대지 않는다(GPT 동의).

**5. ✅ (2026-12-09 처리 — 나눠 세우기) 몹 생성·파괴에 풀링이 없다**
- 측정(에디터 PlayMode, 9회 중앙값/최대): 웨이브 7마리 생성 1.02/1.86ms, 14마리 1.90/1.97, 28마리 3.76/3.91(엘리트 섞이면 최대 5.9). 파괴는 0.1~0.8ms. **새 런 종류별 첫 생성(7종) 15.9ms.**
- 처리: `EnemySpawner`가 웨이브를 프레임당 `SpawnsPerFrame`(4)마리씩 나눠 세운다(28마리 → 7프레임 ≈ 0.12초). 겹침 검사는 웨이브 전체 기준 유지, 시간이 멈추면 멈춤, 판 종료·새 판·보스 필드·스포너 꺼짐·다음 웨이브에서 남은 몫 취소(일시정지 재개는 이어 세움). 차이: 나눠 세우는 사이 몹이 죽으면 조금 더 나올 수 있다(상한은 안 넘음).
- 보류(GPT 동의): **풀링** — 마리당 약 0.13ms 이득에 상태 초기화 회귀 위험이 큼. 빌드 프로파일에서 반복 생성·GC가 문제로 잡히면 다시. **첫 생성 예열** — 15.9ms가 빌드에서도 남는지 Development Build 프로파일러로 첫/두 번째 생성을 비교한 뒤에만(예열 생성이 Awake·구독·RunTransient를 타므로 전용 경로가 필요).

**6. ⚪ (보류) 엘리트가 되면 실행 중에 컴포넌트와 자식 오브젝트를 붙인다**
- 위치: `Systems/EnemySetup.cs:35` `AddComponent<EnemyElite>()` → `Enemies/EnemyElite.cs` `NewChild`(오라·왕관) + `VfxDots.AttachBodyRise`.
- 판단: 측정상 전부 엘리트인 7마리 웨이브 1.19ms vs 일반 1.02ms → 마리당 ≈0.025ms, 확률 8%, 웨이브는 프레임당 4마리로 나뉨(5번). 프리팹 수정 비용 대비 이득이 없다(GPT 동의).

**7. ✅ (2026-12-09 처리) 화상 표시 점을 걸릴 때마다 만들고 끝나면 지운다**
- 측정(에디터, 한 프레임 화상 걸기): 88마리 13.36 → **1.43ms**, 30마리 4.70 → 0.49ms.
- 처리: `EnemyHealth.Start`에서 화상 점(`VfxDots`)을 꺼진 채 미리 만들고, 끝나면 끄기·다시 걸리면 `VfxDots.Restart`(지금 몸 너비·배율·정렬로) 후 켜기. Start 전에 걸리면 예전처럼 그 자리에서 만든다.

**8. ✅ (2026-12-09 처리) 몹이 처음 맞을 때 흰 깜빡임 오브젝트를 만든다**
- 측정(에디터, 한 프레임 첫 피격): 88마리 5.44 → **0.65ms**(두 번째 피격 0.78ms와 같은 수준), 30마리 1.95 → 0.23ms.
- 처리: `EnemyHealth.Start`에서 `HitFlash`를 꺼진 채 미리 만든다(재질이 그때 없으면 예전처럼 처음 맞을 때). 생성 비용은 스폰 쪽(프레임당 4마리)으로 옮겨 갔다.

**9. ✅ (2026-12-09 처리) 처치 1회마다 붙는 일**
- 측정(실제 판 2-1, 유물 전부 각성 세이브 슬롯 3, 에디터): 한 프레임 약 70마리 처치 ≈6.5~7.7ms. 그중 판별 `GetComponent` 4번 ≈0.8ms.
  단계별(약 70마리): 처치 이벤트(타격감 + **처치 발동 유물**) ≈10~12ms, 스포너 보상·구슬 ≈4.6~5.2ms, `Destroy` 호출 ≈0.1ms, 다음 프레임 ≈4.5ms.
- 처리: `EnemyHealth.IsElite`·`IsShrine`(부품이 붙을 때 `MarkElite`/`MarkShrine`으로 알림 — 붙는 순서와 무관)을 `CombatDirector`·`EnemySpawner`·`EnemyRewards`·`RelicDirector`가 읽는다. 예전 성소 지연 캐시가 부품보다 먼저 읽히면 false로 굳던 틈도 같이 막았다(GPT 지적).
- **남은 큰 몫은 처치 발동 유물**(마리당 ≈0.15ms) — `RelicFx.Circle`·`Densest`·이펙트 생성 → 13·14·23·27·29번에서 다룬다. 보상·구슬(마리당 ≈0.07ms)은 그 뒤 다시 잰다.

**10. ✅ (2026-12-09 처리) 살수 정지 판정이 매 프레임 궤적 점마다 범위 검사를 한다**
- 측정(에디터, 궤적 점 240, 몹 88 / 30): 정지 판정 매 프레임 **3.40 → 0.31ms** / 1.25 → 0.14, 첫 프레임 3.45 → 1.10ms. 멈춘 수는 예전과 같다(71, 23).
- 처리: `BladeCombat.CollectTrailTouches` — 궤적 AABB(+반경)로 `OverlapArea` 한 번(재사용 리스트) → 후보마다 반경 안의 첫 궤적 점을 직접 계산(원은 중심 거리, 다른 모양은 `ClosestPoint`) → 몹당 한 번, 처음 닿는 점 순서. 정지 판정은 이미 멈춰 둔 몹을 거리 계산 전에 건너뛴다.
- 증명: `BladeFocusTests.TrailTouches_MatchPerPointOverlapCircle`(무작위 원·비균일 배율 원·오프셋 원·사각형·트리거를 예전 점마다 `OverlapCircleAll`과 대조).

**11. ✅ (2026-12-09 처리) 칼선 틱 피해와 찢기도 점마다 검사한다**
- 처리: 10번과 같은 판정으로 바꿈. 파열 88마리 1.04 → 0.78ms. 틱은 0.74 → 0.79ms(그대로 — 대부분 피해 처리 자체). 후보를 피해 전에 모으므로 도중에 꺼진 콜라이더는 건너뛴다(GPT 지적). `trailPts.ToArray()`(파열 1회 1번)는 그대로.

**12. ⚪ 궤적 리스트를 앞에서 지운다**
- 위치: `BladeCombat.cs:694` `trailPts.RemoveAt(0)`. 240칸을 매 프레임 한 칸씩 민다.
- 처방: 원형 버퍼.

**13. ✅ (2026-12-09 처리) `OverlapCircleAll` 16곳 모두 재사용 버퍼가 없다**
- 처리: `RelicFx` 전용이던 빌림 목록(재진입 안전 — 피해 → 처치 → 유물이 질의 안에서 질의)을 `Combat/PhysicsQuery`(`Circle`·`Box`·`Release`)로 옮겨 공용화하고 `RelicFx`는 위임. 바꾼 곳: `BladeCombat` 4, `BladeFocusVfx` 통과 판정, `MageAttack` 대시·최근접, `FireTrailZone`, `GravityWellZone`, `MageSkillEffects` 2(궤적 3곳은 10·11번에서 이미 쿼리 한 번).
- 남김: `CharacterMover2D` 발판 내려가기(키 입력 1회), `GunnerTargets.Query`(16번).
- 차이: 목록판은 Z 정렬을 보장하지 않는다(몹은 모두 Z=0이라 실질 차이 없음). 증명 `PhysicsQueryTests`.

**14. ⚪ (보류) 레이어 필터 없는 쿼리가 6곳이다**
- 판단: 6곳 모두 결과를 바로 `CompareTag("Enemy")`로 거르고, 섞이는 건 땅·발판·플레이어·투사체 몇 개다. 테스트 다수가 태그만 달고 `Enemy` 레이어가 아닌 몹을 만들어, 레이어로 좁히면 판정이 달라질 위험이 이득보다 크다(GPT 동의). `PhysicsQuery`가 마스크를 받으므로 필요해지면 호출부만 바꾸면 된다.

**15. ✅ (2026-12-09 처리) 블랙홀(중력점)이 매 프레임 리스트 생성과 범위 검사를 한다**
- 측정(에디터, 블랙홀 1개, 범위 안 몹 88 / 30): `Update` **0.69 → 0.18ms** / 0.23 → 0.06ms.
- 처리: 새 `Combat/TargetParts`(콜라이더 → Core 인터페이스 부품 캐시 — 부품 수가 바뀌거나 기억한 부품이 파괴되면 다시 찾음)로 몹마다 인터페이스 `GetComponent` 5번을 없앰. 틱 대상 목록은 필드 재사용, 틱 프레임에만 모음. 범위 질의는 13번 `PhysicsQuery`.
- 23번(다른 범위 판정의 인터페이스 `GetComponent`)에 같은 캐시를 쓴다.

**16. ✅ (2026-12-09 처리) 거너 표적 검색이 호출마다 컬렉션 3개를 새로 만든다**
- 처리: `GunnerTargets.Query`가 빌린 목록(풀) + 정적 집합 + `PhysicsQuery`를 쓰고, `TryMake`의 `GetComponent` 2번은 `TargetParts` 캐시. 탄·드론·레이저 호출부는 다 쓰고 `GunnerTargets.Release`.
- 남김: 설치기(`GunnerField`·`GunnerTurret`) 호출부 — 팀 재설계 대기라 건드리지 않음(돌려주지 않으면 GC될 뿐, 내부 개선은 그대로 받음).

**17. ✅ (2026-12-09 처리) 유도탄이 표적이 없으면 탄마다 매 프레임 검색한다**
- 처리: 찾았는데 없으면 `GunnerBullet.RetargetInterval`(0.05초) 쉬고 다시 찾는다. 표적이 죽거나 맞혀서 놓친 프레임엔 바로 찾는다. `alreadyHit`은 원래 해시셋이었다(선형 탐색 아님).

**18. ✅ (2026-12-09 처리) 레이저가 쏘는 동안 그림 쪽이 매 프레임 검색한다**
- 위치: `Characters/GunnerLaserBeam.cs:301` `UpdateVisual` → `HasSomethingToHit`(:235). 판정 쪽(:108·:260)도 따로 검색한다.
- 처방: 한 프레임 결과를 판정과 그림이 같이 쓴다.
- 처리: 판정 틱이 돈 프레임엔 그 결과를 그림이 쓰고, 빔에 뭔가 닿는 동안엔 `VisualRecheckInterval`(0.05초)마다만 재확인(빔 유지 0.35초가 그림을 지탱). 아무것도 안 닿는 동안엔 매 프레임 확인 — 적이 들어온 프레임에 빔이 켜져야 한다(기존 테스트). 몹이 몰린 쪽을 쏘는, 검색이 비싼 경우가 줄어드는 쪽이다.

**19. ⚪ (보류 — 설치기 팀 재설계 대기) 설치기 장판이 매 프레임 리스트·LINQ·메시를 새로 만든다**
- 위치: `Characters/GunnerAttack.cs:390` `UpdateField` → `GunnerField.FieldTurrets`(new List), `FieldPoints`(`Select/OrderBy/ToList`), `ConvexHull`(`OrderBy/ThenBy/ToList` + `Select/Where/OrderBy` :101~103), `LinkSegments`(new List), `GunnerFieldVfx.Show`(메시 꼭짓점·삼각형 다시 넣기).
- 문제: 설치기 위치는 설치·제거 때만 바뀐다.
- 처방: 설치기 목록이 바뀔 때만 다시 계산한다.

**20. ⚪ 설치기·드론 목록이 읽을 때마다 정리된다**
- 위치: `GunnerTurret.Active`(:23), `GunnerDrone.Active`(:25). 읽기만 해도 `RemoveAll`이 돈다. 거너 `BuffText`가 매 프레임 읽는다.

**21. ✅ (2026-12-09 처리) 마법사 대시가 대시 중 매 프레임 필터 없이 검사한다**
- 위치: `Characters/MageAttack.cs:484` `DashBurn`(대시 중 매 프레임 `OverlapCircleAll` + `dashHit.Contains` 리스트 탐색).
- 함께: `FindNearestEnemyPosition`(:529).
- 처리: 범위 검사는 13번에서 `PhysicsQuery`로, `dashHit`은 원래 해시셋이었다. 부품 조회는 23번으로.

**22. ✅ (2026-12-09 처리) 불길 장판이 틱마다 필터 없이 검사한다**
- 위치: `Combat/FireTrailZone.cs:45`. 장판이 여러 개 깔리면 곱해진다.
- 처리: 범위 검사는 13번에서 `PhysicsQuery`로, 부품 조회는 23번으로.

**23. ✅ (2026-12-09 처리) 인터페이스 `GetComponent`를 콜라이더마다 2~4번 한다**
- 위치: 위 모든 공격 루프(`ISpawnProtectable`·`IDamageable`·`ICrowdControlImmune`·`IGravityAffectable`·`IElementAfflictable`·`IVulnerable`).
- 문제: 인터페이스 검색은 일반 컴포넌트 검색보다 느리고, 광역기 × 몹 수만큼 반복된다.
- 처방: 몹 쪽에 참조를 모아 둔 컴포넌트 하나(예: `EnemyRefs`)를 두고 한 번만 찾는다. 또는 콜라이더 → 몹 사전을 스폰 때 등록한다.
- 처리: 15번의 `Combat/TargetParts`(콜라이더 → 부품 캐시)를 플레이어 공격 쪽 11개 파일 51곳에 적용하고, 한 자리에서 여러 부품을 읽으면 `TargetParts.Of`를 한 번만 부른다. 몹이 플레이어를 때리는 쪽(`Enemies/*`)은 대상이 하나라 그대로.

---

## C. 이펙트

**24. ✅ (2026-12-09 처리) `BladeFocusVfx`가 조각 하나 꺼낼 때마다 풀 전체를 훑는다**
- 위치: `Characters/BladeFocusVfx.cs:76` `Get()`의 `pool.RemoveAll(p => p == null)`.
- 문제: 원소마다 Unity 객체 null 검사(네이티브 호출)가 들어간다. 조각 n개면 프레임당 n²이다.
- 처방: `Refresh` 시작에 1번만.
- 처리: `Refresh` 시작에 1번 정리하고, `Get`은 꺼낼 칸 하나만 확인. `SetActive(true)`는 꺼져 있을 때만. 측정(합성, 에디터): 조각 600개 프레임당 5.61→0.11ms, 1200개 22.6→0.32ms.

**25. ✅ (2026-12-09 처리) 칼선 찢어짐을 "한 줄 = 오브젝트 하나"로 그린다**
- 위치: `BladeFocusVfx.DrawRip`·`DrawShape`(:281~395). 조각마다 줄(row)마다 3겹 `Box`를 그리고, `Box` 하나가 SpriteRenderer 오브젝트 하나다.
- 문제: 궤적이 길면 한 프레임에 수백~수천 오브젝트에 위치·크기·색을 쓰고 켜고 끈다. 24번과 겹치면 더 커진다. 정렬 순서도 3가지가 섞여 배칭이 끊길 수 있다.
- 처방: 조각 모양을 한 번 텍스처나 메시로 구워 조각당 렌더러 1개로 줄이거나, 프레임마다 메시 1장에 모아 그린다.
- 처리: 단색 사각형(`Box`)을 정렬 순서마다 메시 한 장에 모아 그린다(스프라이트 기본 재질, Linear 색 공간이라 정점 색은 `c.linear`). 그림 스프라이트(`Pixel`·폭발 몸체)는 풀 그대로.
- 검증: 그래픽 배치에서 옛/새 방식으로 찢어짐 + 처치 폭발을 카메라로 그려 8프레임 **화소 차이 0**. 측정(에디터, 스크립트만): 찢어짐 6유닛 오브젝트 624개 → 메시 4장 이하, 프레임 중앙값 0.71→0.32ms, 14유닛 1452개 → 4장 이하, 튀는 프레임 9.6→1.3ms. 렌더링 쪽 이득은 `-nographics`라 빠진 수치.
- 남은 위험(GPT): 같은 정렬 순서의 스프라이트와 메시의 앞뒤(예전에도 수백 개 사이에서 정해져 있지 않던 부분), 노멀 맵·2D 조명(게임 씬 3개에 2D 조명 없음, 노멀 맵 안 씀).

**26. ✅ (2026-12-09 처리, 25번과 함께) 즉시모드 풀이 매 프레임 켜고 끈다**
- 위치: `BladeFocusVfx.Hide()`(:189), `BladeVfx` 조각들. 쓰는 개수가 출렁이면 매 프레임 수백 번 `SetActive`가 돈다.
- 처방: 남는 것을 끄는 대신 투명·화면 밖으로 두거나, 25번처럼 렌더러 수 자체를 줄인다.

**27. ✅ (2026-12-09 처리) 처치 폭발마다 스프라이트를 새로 만들고 지우지 않는다**
- 위치: `BladeFocusVfx.OnShattered`(:400~430). 몹마다 `Sprite.Create` 6~8개 + `new List` + `System.Random`.
- 문제: 만든 스프라이트를 해제하지 않아 메모리에 계속 쌓인다(누수).
- 처방: 몹 그림·칸별로 캐시하거나, 끝나면 `Destroy(sprite)`.
- 처리: 몹 그림마다 3×3 조각 스프라이트를 한 번 만들어 정적 캐시로 재사용(원본 텍스처·영역이 바뀌면 다시 자름, 파괴된 그림 항목 정리). 칸 목록도 재사용. 쌓이는 양의 상한은 몹 그림 프레임 수 × 9.

**28. ✅ (2026-12-09 처리 — 13번에서) 대시 잔상이 대시 중 매 프레임 필터 없이 검사한다**
- 위치: `BladeFocusVfx.DrawDash`(:580): `OverlapCircleAll`(필터 없음) + `GetComponentInChildren<SpriteRenderer>`.
- 처리: 13번에서 `PhysicsQuery`(빌린 목록)로. `GetComponentInChildren`은 새로 지나친 적에게만 불려 드물다. 레이어 필터는 14번과 같은 이유로 보류.

**29. ✅ (2026-12-09 처리) 일회용 이펙트를 매번 새로 만들고 지운다**
- 위치: `Combat/VfxPlayer.cs:43` `Spawn`: 이펙트 하나마다 `new GameObject` + `AddComponent` 2번 + 문자열 연결·`Replace`, 끝나면 `Destroy`.
- 문제: 호출처가 46곳이고, 포탑 틱 적중(:207·:240), 탄 적중(`GunnerBullet:205`), 칼선 적중(`BladeVfx:243`), 드론 총구처럼 **적중마다** 불리는 곳이 많다.
- 처방: `VfxPlayer` 풀(키 무관, 렌더러 재사용).
- 처리: 풀을 쓰는 `VfxPlayer.Fire`(한 번 재생만)를 더해, 돌려받은 것을 그 자리에서만 만지는 32곳을 옮겼다(적중 불꽃·총구 섬광·칼선 적중·처치 연기·유물 등). 끝나면 꺼서 반납하고, 꺼낼 때 위치·회전·배율·정렬·반전·이름(`Vfx_키`)을 되돌린다. 런 정리 세대(`RunTransient.Generation`)가 바뀐 것은 다시 쓰지 않고, 쉬는 것은 256개까지.
- 남김: 참조를 들고 있는 곳(폭발 본체·흩뿌림 목록·화염 돌진·체인 빔 적중·편지 표식·유물 투사체 그림)은 `Spawn` 그대로. 설치기(포탑·`GunnerZap`)는 팀 재설계 대기.

**30. ⚪ (2026-12-09 측정 후 보류) 투사체·장판도 풀링이 없다**
- 대상: `MageProjectile`, `GunnerBullet`, `EnemyBolt`, `RelicProjectile`, `BoulderProjectile`, `FireTrailZone`, `PathFlame`, `RangeRing`, `FireDashVfx`. 모두 `Instantiate`/`new GameObject` → `Destroy`.
- 처방: 연사형(거너 탄·마법사 탄·적 탄)부터 풀링한다.
- 측정(에디터): 만들기 거너 탄 0.125ms(그림·꼬리 포함), 마법사 탄 0.068ms, 적 탄 0.071ms, 지우기 약 0.01ms. 발사 간격(주무기 0.18~0.24초, 드론 0.32~0.42초)이면 드론이 여럿이어도 초당 20발 안팎 = 프레임당 평균 약 0.04ms. 탄의 상태(이미 맞힌 적·관통·유도·꼬리·그림 컴포넌트)와 물리 콜백, "맞히면 사라진다(null)"를 보는 테스트를 흔들 만한 이득이 아니어서 보류. 탄막형 무기가 생기면 다시 본다.

**31. ⚪ 점 하나가 오브젝트 하나다**
- 위치: `VfxDots`, `GunnerFieldVfx` 점, `PlayerAfterimages`.
- 문제: 개수가 적으면 괜찮지만, 화상·엘리트(7번·6번)와 합쳐지면 오브젝트 수가 몹 수에 비례한다.

---

## D. HUD·문자열

**32. ✅ (2026-12-09 처리) 버프 줄 글자를 키트가 매 프레임 새로 만든다**
- 위치: `Characters/BladeCombat.cs:324` `BuffText`(항상 문자열 연결 2~8번 + `ToString`), `MageAttack.cs:82`(차징 중 `$""`), `GunnerAttack.cs:147`(설치기 `$""` 4조각).
- 문제: HUD의 `BuffLine` 캐시(`CombatHud`)는 `kit.BuffText`를 비교 키로 쓰기 때문에 매 프레임 만든 뒤 비교한다. 캐시가 할당을 못 막는다.
- 처방: 키트가 숫자 키(반올림한 값들)가 바뀔 때만 문자열을 다시 만든다.
- 처리: 살수(속도%·피해×100·초과 이속·집중/궤적 0.1초·연행 수·최고 속도)·마법사(차지%·폭발 갈래)·거너 레이저(충전 n/최대)가 정수 키가 같으면 지난 글자를 돌려준다. 살수 글자는 그 정수로 만들어 키와 표시가 어긋날 수 없다(GPT 지적). 거너 설치기 줄은 팀 재설계 대기로 그대로.

**33. ✅ (2026-12-09 처리) 스킬 칸 글자를 매 프레임 새로 만든다**
- 위치: `UI/Screens/CombatHud.cs` `RefreshSlot`: 쿨다운 중 `st.CooldownText`(`Core/ISkillSlotSource.cs:62` `ToString`), 스택 있으면 `$"{st.Stacks}/{st.StackMax}"`.
- 처방: 표시 값이 바뀔 때만 대입한다(다른 줄은 이미 그렇게 한다, 2026-11-20 최적화).
- 처리: `FormatCooldown`이 미리 만든 글자(정수 0~999·"0.1"~"1.0")를 돌려준다. 소수 반올림은 `(decimal)` 변환으로 예전 `ToString("0.0")`과 같게 — 1초 미만 1000개 값 + 반올림 경계 앞뒤 인접 float까지 테스트로 대조해 차이 0. HUD 칸은 스택 값이 바뀔 때만 `n/최대`를 만든다. 32번 살수 글자도 같은 반올림으로 보정.

**34. ✅ (2026-12-09 확인 — 문제 없음) HUD 막대·미니맵을 매 프레임 다시 대입한다**
- 위치: 체력·경험치·덮개 `sizeDelta`, 미니맵 점 `Place`, `playerDot.SetAsLastSibling()`(`CombatMinimapView`, 매 프레임).
- 문제: 값이 같아도 Canvas가 더러워지는지 확인해야 한다. 바뀌면 HUD Canvas 전체가 다시 짜인다.
- 확인: Profiler `Canvas.SendWillRenderCanvases`·`Canvas.BuildBatch`. 필요하면 미니맵을 별도 Canvas로 분리.
- 확인 결과: 같은 값의 `sizeDelta`·`anchoredPosition` 대입과 이미 마지막인 형제의 `SetAsLastSibling`은 `OnRectTransformDimensionsChange` 0회·`hasChanged` false(PlayMode 테스트로 확인). 막대 너비는 정수로 반올림돼 있어 값이 바뀔 때만 다시 짜인다. 미니맵 몹 점은 실제로 움직이므로 다시 짜이는 게 맞다 — 별도 Canvas 분리는 빌드 프로파일에서 `Canvas.BuildBatch`가 보이면.

**35. ⚪ (빌드 프로파일 대기) 한글 동적 폰트**
- 위치: `UI/Pixel/Px.cs:14`, 레거시 `Font` DNFBitBitv2(동적).
- 문제: 처음 보는 글자(새 화면·유물 설명·스테이지 클리어 문구)에서 글리프 텍스처 재구성 히치가 날 수 있다.
- 처방: 첫 진입 멈칫이 확인되면 쓰는 글자를 미리 요청(`Font.RequestCharactersInTexture`)하거나 정적 아틀라스.

---

## E. 첫 사용 히치 (로딩)

**36. ✅ (2026-12-09 처리 — 이펙트 그림) 전투 중 첫 `Resources.Load`**
- `VfxFrames.Get`: 키별 첫 사용 때 `LoadAll` + 정렬.
- `BladeFocusVfx.Sheet`: `Sprite.Create` 31개.
- `SpriteFlash` 셰이더 + `new Material`.
- `GameplaySfx` 클립.
- 모두 캐시는 있지만 첫 프레임은 동기 로드다.
- 처방: 전투 씬 진입 때 그 캐릭터·빌드가 쓰는 키를 미리 부른다.
- 측정(에디터): `VfxFrames.Get` 첫 호출이 키 하나 최대 26~56ms, 캐릭터당 합계 160~210ms.
- 처리: `VfxFrames.Preload(CharacterId)` — 그 캐릭터 + 공용 키를 `CombatDirector.OnEnable`(전투 씬이 켜질 때)에서 몰아 읽는다. 다시 도전 땐 캐시라 0개. 맞교환(GPT 지적): 씬이 켜지는 프레임(원래도 씬 전체 Awake로 멈칫하는 순간, 전환 덮개 없음)이 그만큼 길어진다 — 전투 중 스킬 첫 사용마다의 멈칫보다 낫다고 판단. 다른 캐릭터 키를 쓰는 유물 경로는 첫 사용 그대로.
- 남김: `BladeFocusVfx.Sheet`·`SpriteFlash`·효과음 첫 로드는 빌드 프로파일에서 크면.

**37. ✅ (2026-12-09 확인 — 이미 됨) BGM 전환이 동기 로드다**
- 위치: `UI/BgmPlayer.cs:175` `Resources.Load<AudioClip>`.
- 문제: 곡이 바뀌는 순간(보스 진입·결과) 큰 파일을 메인 스레드에서 읽는다. 가져오기 설정이 Decompress On Load면 디코드까지 한다.
- 확인: 오디오 가져오기 설정(BGM은 Streaming 권장).
- 확인 결과: 긴 곡(로비·스테이지·보스·타이틀 4~5MB)은 이미 Streaming + Load In Background. 짧은 곡(클리어·사망 90~250KB)만 Decompress On Load — 결과 화면 순간이고 작아서 그대로.

**38. ⚪ (빌드 프로파일 대기) 커스텀 셰이더 첫 사용**
- `SpriteFlash` 등 첫 피격·첫 플래시에서 `Shader.CreateGPUProgram`이 날 수 있다.
- 처방: 로딩 때 예열한다.

**39. ⚪ (빌드 프로파일 대기) 몹 지역 그림(RegionSkin)의 첫 등장**
- 새 종류 첫 스폰 때 텍스처 업로드가 일어난다.
- 확인: `AsyncUploadManager` 마커.

---

## F. 시간·화면 (렉처럼 보이는 것)

**40. ⚪ (2026-12-09 사용자 결정 — 그대로) 히트스톱이 연속 처치에서 끊김처럼 느껴질 수 있다**
- 위치: `Core/HitFeel.cs`(타격 0.045초, 처치 0.085초, 보스 0.25초), `Systems/GameFlow.cs:47` `HitstopGap 0.25`.
- 문제: 쉬지 않고 잡으면 약 0.33초마다 최대 85ms씩 화면이 멈춘다. 의도된 손맛이지만, 몹이 많을 때는 프레임 드랍과 구분이 안 된다.
- 처방: 기획 판단. 처치 히트스톱을 "한 번에 n마리 이상이면 1번만"으로 하거나 간격을 늘린다.
- 비교(사냥터 영상, 살수 7연속 처치 약 1.5초): 현재 5번·16프레임 멈춤 / 간격 0.5초 4번·12프레임 / 처치 0.05초 4번·12프레임. 사용자 결정: 현재 그대로.

**41. ✅ (2026-12-09 처리 — 플레이어만 보간) 물리 보간이 꺼져 있고 고정 스텝이 50Hz다**
- 위치: 플레이어(`20_Combat`)·`Enemy_Base` `m_Interpolate: 0`, `TimeManager Fixed Timestep 0.02`.
- 문제: 60/144Hz 모니터에서 카메라(LateUpdate SmoothDamp)가 따라가는 플레이어가 미세하게 떨린다.
- 처방: 플레이어만 Interpolate를 켜고 영상으로 비교한다.
- 비교(60Hz, 마법사 달리기): 끄면 6프레임마다 한 번 캐릭터가 뒤로 튐, 프레임 사이 흔들림 3.6px → 켜면 1.5px. 사용자 결정으로 `CharacterMover2D.Awake`에서 켬(씬은 안 고침). 테스트 `MovementFidelityTests.Player_IsInterpolated_SoEveryDisplayFrameMoves`(끄면 실패 확인).

**42. ⚪ (2026-12-09 사용자 결정 — 그대로) `Maximum Allowed Timestep 0.333`**
- 위치: `TimeManager`.
- 문제: 큰 히치(5번 웨이브 생성 등) 뒤 FixedUpdate가 최대 약 16번 몰려 2차 스파이크가 난다.
- 처방: 0.1 안팎으로 비교한다.
- 비교(0.25초 멈칫 한 번): 0.333은 고정 스텝 12~13번·그 프레임 2.6~6.9ms, 0.1은 5번·2.0~3.6ms(에디터, 몹 한 줄). 두 번째 렉은 작았다. 사용자 결정: 그대로.

---

## G. 렌더 설정

**43. ⚪ (2026-12-09 사용자 결정 — 그대로) URP HDR이 켜져 있다**
- 위치: `Assets/Settings/UniversalRP.asset` `m_SupportsHDR: 1`, 카메라 `m_AllowHDROutput: 1`.
- 문제: 후처리가 꺼져 있어(`m_RenderPostProcessing: 0`) 이득이 없고, 컬러 버퍼만 커진다.
- 처방: 끄고 화면이 같은지 확인한다(MSAA는 이미 꺼짐, SRP Batcher 켜짐).
- 비교(폭발 마법사 5단계, 같은 프레임을 켜고/끄고 그림): 120프레임 화소 차이 0. HDR 버퍼가 32비트(`m_HDRColorBufferPrecision: 0`)라 메모리 이득도 없다. 사용자 결정: 그대로.

**44. 🟡 배칭 끊김** (빌드·Frame Debugger 확인 필요 — 25번으로 칼선 조각 드로우는 이미 줄었다)
- 문제: 이펙트 조각(흰 점 텍스처)·몹(지역 텍스처)·이펙트 시트가 정렬 순서로 섞이면 배치가 끊긴다. 25번처럼 조각이 수천 개면 드로우콜도 커진다.
- 확인: Frame Debugger로 집중 5층 + 몹 다수 장면의 배치 수를 본다.

---

## H. 낮음·참고

**45. ⚪ 저장은 동기 파일 쓰기다**
- `SaveService.Save`는 로비·결과·일시정지 메뉴에서만 불린다(전투 프레임엔 없음). 일시정지 중이라 체감은 적다.

**46. ⚪ `Debug.Log` 54곳**
- 매 프레임 경로에는 에러 분기만 있다. 빌드에서는 스택트레이스 ScriptOnly라 낮다.

**47. ⚪ 에디터 전용 비용**
- Play 중 Scene 뷰가 열려 있으면 두 번 그린다. 에디터에서만 느리면 Scene 뷰를 닫고 다시 잰다.

---

## 이미 괜찮은 것 (건드리지 않음)
- `autoSyncTransforms 0`, `reuseCollisionCallbacks 1`, `gcIncremental 1`, Standalone Ultra `vSyncCount 1`, MSAA 끔, SRP Batcher 켬, PixelPerfect `UpscaleRT 0`.
- `.material` 접근 0건, `Find*`/`Camera.main` 0건(테스트로 금지), Light2D 0개.
- 유물 수치(`Relics.V`)·아이템 합(`items.Add/Pow`)은 사전·캐시로 이미 싸다.
- HUD 대부분은 값이 바뀔 때만 글자를 새로 만든다(2026-11-20).
- 스포너의 죽은 몹 정리는 웨이브 때만 한다.

## 권장 순서
1. 재현 장면 3개로 기준선을 잰다(lag-causes.md §10): 몹 다수 + 살수 집중 5층 / 마법사 블랙홀·불길 겹침 / 거너 설치기·유도탄.
2. 🔴 중 싸게 고칠 수 있는 것부터: **24 → 2 → 10·11 → 13·14·16 공용 버퍼** → 27 누수.
3. 그다음 구조 작업: 25(칼선 그리기 방식), 29·30·5(풀링), 7·8·6(몹에 미리 붙여 두기).
4. 체감 항목(40·41·42)은 영상과 프레임 그래프로 따로 판정한다.
