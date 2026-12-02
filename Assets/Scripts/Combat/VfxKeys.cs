namespace ChronoSavior.Combat
{
    /// <summary>
    /// 라이선스 이펙트 그림의 **키** — `Resources/Vfx/<키>/frame_000…`(git 밖, `HANDOFF.md` 0-3).
    /// 규칙 `<캐릭터>/<효과>[_<부위·상태>][_<크기>]`, 소문자 snake_case. 키 폴더 하나 = 프레임 시퀀스 하나.
    /// 어느 팩의 어느 프레임을 이 키로 쓰는지는 에디터 도구 `Editor/VfxPackImporter`의 목록이 정한다(그 목록은 이 상수를 쓴다 — 키가 어긋나면 컴파일이 안 된다).
    /// 그림이 없으면(팩을 안 가져온 클론) <see cref="VfxFrames.Get"/>가 빈 배열을 주고, 쓰는 쪽은 지금 임시 그림으로 그린다.
    /// </summary>
    public static class VfxKeys
    {
        // ── 마법사 ──
        public const string MageChargeLarge = "mage/charge_large";
        public const string MageChargeSmall = "mage/charge_small";
        /// <summary>차지 보라(중력 갈래) — 가져오기 도구가 노랑을 색상 회전으로 만든 파생 그림.</summary>
        public const string MageChargeLargeViolet = "mage/charge_large_violet";
        public const string MageChargeSmallViolet = "mage/charge_small_violet";
        public const string MageFireProjectile = "mage/fire_projectile";
        /// <summary>화염탄 완충(차지 50% 이상 — MageAttack의 <c>charged</c> 문턱과 같음) — 안 찼을 땐 위 작은 쪽.</summary>
        public const string MageFireProjectileLarge = "mage/fire_projectile_large";
        /// <summary>0차(갈래 없음) 기본탄 — Projectiles Pack 4 energy_blast B 파랑(2026-11-16, 그 전엔 그림이 없어 원 색칠).</summary>
        public const string MageBasicProjectile = "mage/basic_projectile";
        /// <summary>기본탄 완충(차지 50% 이상) — 안 찼을 땐 위 작은 쪽.</summary>
        public const string MageBasicProjectileLarge = "mage/basic_projectile_large";
        public const string MageFireTrail = "mage/fire_trail";
        public const string MageFireTrailSmall = "mage/fire_trail_small";
        /// <summary>화상 걸린 적에 붙는 불꽃(Pixel Fire).</summary>
        public const string MageBurn = "mage/burn";
        /// <summary>화염돌진 바닥 불꽃 모양 더(넓은·낮은·큰) — 기존 fire_trail(가늘고 긴)·fire_trail_small과 섞는다.</summary>
        public const string MageFireTrailWide = "mage/fire_trail_wide";
        public const string MageFireTrailLow = "mage/fire_trail_low";
        public const string MageFireTrailBig = "mage/fire_trail_big";
        /// <summary>화염돌진: 바닥 불길 사이 작은 연기·출발 퍼프·도착 불꽃.</summary>
        public const string MageFireSmoke = "mage/fire_smoke";
        /// <summary>화염 돌진 출발 — 몸 뒤로 뿜는 불꽃 분출(2026-12-02 X스킬 '다'안, 예전 작은 폭발 퍼프에서 바꿈). 도착은 화염 폭발(<see cref="MageFireExplosion"/>).</summary>
        public const string MageDashPuff = "mage/dash_puff";
        /// <summary>화염 돌진 중 몸 앞으로 뿜는 굵은 불줄기와 그 앞끝 불덩이(2026-12-02 사용자 '나'안 — "불을 뿜으며 돌진").</summary>
        public const string MageDashBreath = "mage/dash_breath";
        public const string MageDashBreathHead = "mage/dash_breath_head";
        /// <summary>중력 공격이 적에게 맞을 때 튀는 보라 충격(작은 것 = 착탄, 큰 것 = 대붕괴 임계).</summary>
        public const string MageGravitySpark = "mage/gravity_spark";
        public const string MageGravitySparkLarge = "mage/gravity_spark_large";
        public const string MageGravityOrbSmall = "mage/gravity_orb_small";
        public const string MageGravityOrbLarge = "mage/gravity_orb_large";
        public const string MageFireExplosion = "mage/fire_explosion";
        /// <summary>화염 폭발 흩뿌림용 작은 폭발(같은 그림의 48px 변형, 끝 남보라 연기 프레임은 잘라 냄) — 2026-12-02.</summary>
        public const string MageFireExplosionSmall = "mage/fire_explosion_small";
        /// <summary>폭발 갈래 5단계 착탄 폭발 — 퍼지는 불꽃 고리(2026-12-02 사용자 '나'안, 성장은 모양으로).</summary>
        public const string MageFireExplosionT5 = "mage/fire_explosion_t5";
        /// <summary>화염 폭발이 맞힌 몹마다 바깥으로 튀는 작은 충격(2026-12-02 1단계 B 타격감, 사용자 '가'안 — 중력 충격과 같은 방식, 불 색).</summary>
        public const string MageFireSpark = "mage/fire_spark";
        /// <summary>화염 폭발로 죽은 몹 자리의 작은 주황 해골 연기(2026-12-02 1단계 C 처치 보상, 사용자 '다'안 — 스컬식 처치 보상).</summary>
        public const string MageFireKill = "mage/fire_kill";
        public const string MageGravityExplosion = "mage/gravity_explosion";
        /// <summary>대붕괴 폭발(가시 충격 고리)과 임계 붕괴에 겹치는 큰 충격 — 둘 다 가져오기 도구가 보라로 돌린 파생 그림.</summary>
        public const string MageCollapseExplosion = "mage/collapse_explosion";
        public const string MageCollapseCritical = "mage/collapse_critical";

        // ── 메카닉 ──
        /// <summary>레이저 한 토막: <c>mechanic/laser_{origin|center|impact}_{start|loop|end}_{small|large}</c>.</summary>
        /// <summary>메카닉 레이저(팩 B형 small 파랑) — 두께는 셰이더가 층마다 잘라 정한다(2026-11-10).</summary>
        public static string MechanicLaser(string part, string phase) => $"mechanic/laser_b_{part}_{phase}";
        public static readonly string[] LaserParts = { "origin", "center", "impact" };
        public static readonly string[] LaserPhases = { "start", "loop", "end" };
        public const string MechanicPellet = "mechanic/pellet";
        /// <summary>자율 포좌(유물) 추가 탄 — 같은 에너지 펠렛의 노랑(금색) 그림(2026-11-24 사용자 "금색으로" — 파랑 그림에 금색을 곱하면 초록으로 보였다).</summary>
        public const string MechanicPelletGold = "mechanic/pellet_gold";
        /// <summary>레이저 차징(맞을 적이 없을 때 총구) — 가져오기 도구가 노랑 차지를 파랑으로 돌린 파생 그림.</summary>
        public const string MechanicCharge = "mechanic/charge";
        /// <summary>레이저에 맞은 적 자리의 작은 파란 충격(기가팩 directional_impact_001 파랑).</summary>
        public const string MechanicHitSpark = "mechanic/hit_spark";
        /// <summary>레이저 드론 몸통 — 팀원 문서의 드론 그림(Projectiles Pack 4 `scrap_metal` 회색).</summary>
        public const string MechanicDrone = "mechanic/drone";
        public const string MechanicRelayHead = "mechanic/relay_head";
        /// <summary>드론 발사 섬광 — 기가팩 scifi_muzzle_flash_003을 파랑으로(2026-11-10 사용자 D-B '발사 강조형').</summary>
        public const string MechanicDroneMuzzle = "mechanic/drone_muzzle";
        /// <summary>드론 탄 적중 불꽃 — 기가팩 scifi_spark_burst_001을 파랑으로(D-B).</summary>
        public const string MechanicDroneHit = "mechanic/drone_hit";
        /// <summary>설치기 피해 순간 적 자리의 전기 — 기가팩 lightning_burst_001을 파랑으로(2026-11-10 사용자 I-B '전기 아크형').</summary>
        public const string MechanicZap = "mechanic/zap";
        /// <summary>중계기 머리에 붙는 전기 오라 — 기가팩 lightning_aura_002 파랑(I-B).</summary>
        public const string MechanicRelayAura = "mechanic/relay_aura";

        // ── 경험치 구슬(2026-11-23 사용자 후보 B) ──
        /// <summary>떠 있을 때 — 빙글 도는 보라 에너지 조각(Projectiles Pack 4 energy_pellet small 보라, 16px).</summary>
        public const string OrbIdle = "common/orb_pellet";
        /// <summary>끌려올 때 — 혜성 모양(energy_blast_B small 보라, 머리가 오른쪽), 날아오는 쪽으로 돌린다.</summary>
        public const string OrbComet = "common/orb_comet";
        /// <summary>먹을 때 플레이어 자리 반짝임(기가팩 round_sparkle_burst_001 small 파랑을 보라로 +60도).</summary>
        public const string OrbPickup = "common/orb_pickup";
        /// <summary>편지(공용 유물) 메카닉 레이저 폭발 — 위에서 에너지가 떨어져 바닥에서 전기 기둥이 솟는다(기가팩 scifi_warp_003 large 파랑, 2026-11-23 사용자 후보 B).</summary>
        public const string MechanicWarp = "mechanic/warp";

        // ── 살수 ──
        public const string AssassinSlash1 = "assassin/slash_1";
        public const string AssassinSlash2 = "assassin/slash_2";
        public const string AssassinSlash3 = "assassin/slash_3";
        /// <summary>칼날폭풍 회전베기(Slash Vol 2 업데이트 시트).</summary>
        public const string AssassinSpin = "assassin/spin";
        public const string AssassinHeartbeat = "assassin/heartbeat";
        // 2026-11-10 사용자 확정 — 집중 'B 잔상 복제'·칼날폭풍 '잔상 연쇄 파열 + 착지 폭발'(다른 게임 사례·Codex xhigh·예시 그림). 스플래터·연기는 안 쓴다.
        /// <summary>칼날폭풍 틱마다 좌우 번갈아 터지는 큰 청록 초승달 — Slash Vol 2 업데이트 시트 13줄.</summary>
        public const string AssassinCrescent = "assassin/crescent";
        /// <summary>잔상 사슬이 터질 때 번개 베기 — Slash Vol 2 본 시트 13·15줄(노랑만 청록으로).</summary>
        public const string AssassinBolt1 = "assassin/bolt_1";
        public const string AssassinBolt2 = "assassin/bolt_2";
        /// <summary>잔상이 터질 때 파란 반짝임 — 기가팩 round_sparkle_burst_001 파랑.</summary>
        public const string AssassinBurstSpark = "assassin/burst_spark";
        /// <summary>착지 폭발 — 기가팩 symmetrical_impact_002 large 파랑(가시 고리)·symmetrical_impact_001 large(노랑 → 청록)·directional_smoke_burst_001 흰 먼지.</summary>
        public const string AssassinLandRing = "assassin/land_ring";
        public const string AssassinLandBurst = "assassin/land_burst";
        public const string AssassinLandDust = "assassin/land_dust";
        /// <summary>집중 궤적 파열에 맞은 적 자리 — 기가팩 directional_impact_001 파랑.</summary>
        public const string AssassinRipHit = "assassin/rip_hit";

        /// <summary>모든 키(검사용).</summary>
        public static string[] All
        {
            get
            {
                var keys = new System.Collections.Generic.List<string>
                {
                    MageChargeLarge, MageChargeSmall, MageChargeLargeViolet, MageChargeSmallViolet, MageFireProjectile, MageFireProjectileLarge, MageBasicProjectile, MageBasicProjectileLarge, MageFireTrail, MageFireTrailSmall, MageBurn, MageFireTrailWide, MageFireTrailLow, MageFireTrailBig,
                    MageFireSmoke, MageDashPuff, MageDashBreath, MageDashBreathHead, MageGravitySpark, MageGravitySparkLarge,
                    MageGravityOrbSmall, MageGravityOrbLarge, MageFireExplosion, MageFireExplosionSmall, MageFireExplosionT5, MageFireSpark, MageFireKill, MageGravityExplosion, MageCollapseExplosion, MageCollapseCritical,
                    MechanicPellet, MechanicPelletGold, MechanicCharge, MechanicHitSpark, MechanicDrone, MechanicRelayHead,
                    MechanicDroneMuzzle, MechanicDroneHit, MechanicZap, MechanicRelayAura, MechanicWarp, OrbIdle, OrbComet, OrbPickup,
                    AssassinSlash1, AssassinSlash2, AssassinSlash3, AssassinSpin, AssassinHeartbeat,
                    AssassinCrescent, AssassinBolt1, AssassinBolt2, AssassinBurstSpark, AssassinLandRing, AssassinLandBurst, AssassinLandDust, AssassinRipHit,
                };
                foreach (var part in LaserParts)
                    foreach (var phase in LaserPhases)
                    {
                        keys.Add(MechanicLaser(part, phase));
                    }
                return keys.ToArray();
            }
        }
    }
}
