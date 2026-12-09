# 렌더 정렬 순서(`sortingOrder`)

새 값을 쓰기 전에 여기 적는다. 코드 상수가 바뀌면 이 표도 같이 고친다(2026-12-08 `CLAUDE.md`에서 옮김).

| 값 | 용도 |
|---|---|
| -100 | 배경(`StageVisuals.BackgroundOrder`) |
| -99~-96 | 로비 배경 레이어 — 하늘·먼 산·가까운 산·들판(`LobbyWorld.SkyOrder`~`FieldOrder`, 들판은 2026-12-08) |
| -50 | 살수 집중 — 배경만 어둡게 덮는 판(`BladeVfx.ShadeSortingOrder`, 배경 위·땅 아래) |
| -5 | 땅·발판 타일(`StageVisuals.GroundOrder`) |
| -3 | 필드 효과 — 중력장 구체·메카닉 내부 장판 칠(캐릭터·적 뒤) |
| -2 | 불길 장판 그림(`FireTrailZone.FlameSortingOrder`)·메카닉 내부 장판 흰 점·보스 바닥 빨간 경고(`GroundWarning.SortingOrder`)·덩어리 지배자 투척 길 선 |
| -1 | 몸 바로 뒤: 잔상(칼날폭풍 잔상 사슬 포함)·마법사 차지 오라·살수 집중 베이퍼 콘(몸 정렬 − 1)·화염 돌진 도착 폭발(`FireDashVfx.BehindBodyOrder`) |
| 0 | 캐릭터·적(기본) — 몸 바로 앞(+1)은 피격·완충 깜빡임, 베기 효과. 죽은 몹의 흐려지는 시체(`Combat/EnemyDeathVfx`)도 몸과 같은 값(흰빛은 +1) |
| 2 | 부서진 여신상이 플레이어를 잡고 있는 동안의 몸(`BrokenGoddessBoss.GrabFrontOrder` — 잡힌 캐릭터·그 깜빡임보다 손이 앞, 놓으면 0) |
| 3 | 투사체(덩어리 지배자 조약돌 포함)·메카닉 레이저·중계선 기준선·보조 아크·중계기 머리 전기 오라·드론 탄 꼬리 |
| 4 | 폭발·착탄 그림(`MageSkillEffects.ExplosionSortingOrder`)·중계기 머리·살수 스플래터·살수 집중 칼선(`BladeFocusVfx.CutOrder`)·회전베기(궤적 선은 3)·레이저 총구 빛 바깥(`GunnerBeamVfx`, 가운데 밝은 원은 5)·중계선 주 아크·설치기 전기(`GunnerZap`)·드론 발사 섬광·적중 불꽃·몹 처치 영혼 입자·흰 파편(`EnemyDeathVfx.ParticleSortingOrder`) |
| 5 | 공격 판정 표시(링)·살수 착지 섬광·화염 폭발 처치 해골 연기(`MageSkillEffects.FireKillSortingOrder`) |
| 6~9 | 살수 집중 파열 조각(`BladeFocusVfx.RipOrder`)·돌진 통과 붉은 칼자국(`SlashOrder` 6) |
| 11~16 | 살수 집중 — 멈춘 몹 처치 흰 폭발(`BladeFocusVfx.BurstOrder` 12 기준) |
