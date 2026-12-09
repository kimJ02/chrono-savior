using System.Collections.Generic;
using UnityEngine;
using ChronoSavior.Combat;
using ChronoSavior.Core;

namespace ChronoSavior.Characters
{
    /// <summary>
    /// 살수 집중(X) 그림 — VFX 축3 '집중 단계' 확정안(2026-12-08 사용자, GPT 합의·인게임 후보 비교로 고름). 그림만이다(판정은 <see cref="BladeCombat"/>).
    /// <see cref="BladeVfx"/>가 가지고 매 프레임 <see cref="Refresh"/>를 부른다. 매 프레임 필요한 조각만 풀에서 꺼내 그리는 방식(즉시 그리기).
    /// <list type="bullet">
    /// <item>칼선: 판정 궤적을 흰 선 + 어두운 테두리로(1~2층 2px, 3층+ 3px·옅은 바깥선, 5층 칼끝 쪽 바깥선이 판정 박자마다 밝아짐).</item>
    /// <item>파열(4층+, <see cref="BladeCombat.TrailRipped"/>): 칼선이 앞에서부터 울퉁불퉁 부풀고(4프레임) → 1프레임 순백 섬광·틈·충격선 →
    ///   쐐기 조각이 위아래·앞으로 튀며 감속·중력, 뒤끝부터 깎여 사라짐(약 0.6초). 칼끝 네모 없음(사용자).</item>
    /// <item>멈춘 몹 처치(<see cref="BladeCombat.StasisShattered"/>): 죽는 순간 흰 실루엣 → 섬광 프레임에 십자 섬광 → 112%·86% 맥동 + 8마디 고리 →
    ///   흰 조각 8방향 발사·중력(땅에서 멈춤).</item>
    /// <item>베이퍼 콘: 같은 방향 전속(6 이상) 질주가 0.35초 이어지면 몸 앞 16도트에 반투명 '(' 콘이 0.2초에 걸쳐 나타남, 오래 달릴수록 약·중·강.
    ///   돌아서는 중(바라보는 방향 ≠ 이동 방향)·감속 중이면 바로 꺼진다 — 사용자 "돌아서자마자 콘이 보이면 안 된다".</item>
    /// <item>돌진 자세(B안): 달리기 대신 공격 그림 — 출발 2프레임 그림5, 이후 그림3 5프레임 + 그림2 1프레임 반복.
    ///   적을 지나칠 때 그림4 3프레임 → 5 → 6, 붉은 칼자국(시트 12프레임 0.4초), 히트스톱 1프레임, 흔들림 1px(3프레임 안 연속은 한 번).
    ///   지나친 몹의 흰 번쩍임은 집중 한 번에 몹마다 처음 한 번만(사용자 "계속 반짝인다").</item>
    /// </list>
    /// 시트 두 장(`Resources/Art/Effects/Blade/` — 우리가 만든 그림이라 git 안)은 실행 중 이름으로 불러 칸을 자른다. 없으면 그 부분만 안 보인다.
    /// </summary>
    public sealed class BladeFocusVfx
    {
        /// <summary>정렬: 칼선 3·4, 파열 조각 6~9, 칼자국 6, 처치 폭발 11~16, 베이퍼 콘 몸 −1.</summary>
        public const int CutOrder = 4, RipOrder = 6, SlashOrder = 6, BurstOrder = 12;
        public const string VaporSheet = "Art/Effects/Blade/blade_vapor_cone", SlashSheet = "Art/Effects/Blade/blade_slash_mark";
        /// <summary>베이퍼 콘 — 같은 방향 전속 몇 초 뒤 나타나는지·나타나는 시간, 몸 앞 몇 도트.</summary>
        public const float VaporDelay = 0.35f, VaporFadeIn = 0.2f, VaporMinSpeed = 6f;
        public const int VaporGap = 16;
        /// <summary>파열 피해 7배 — <see cref="BladeCombat"/> 쪽 상수와 같은 값(문서용).</summary>
        const float F = 1f / 30f, TB = 4 * F;

        static float U => DotScale.Units(1);
        static float Snap(float v) => Mathf.Round(v / U) * U;
        static Vector2 Snap(Vector2 v) => new Vector2(Snap(v.x), Snap(v.y));
        static readonly Color White = new Color(0.95f, 0.97f, 1f), Pale = new Color(0.72f, 0.76f, 0.86f), Ink = new Color(0.07f, 0.09f, 0.17f);
        static readonly Color Teal13 = new Color(0.086f, 0.294f, 0.329f), Ice13 = new Color(0.608f, 0.863f, 0.941f), White13 = new Color(0.96f, 0.99f, 1f);
        static Color A(Color c, float a) => new Color(c.r, c.g, c.b, c.a * a);

        readonly BladeCombat blade;
        readonly SpriteRenderer body;
        readonly Transform tf;
        readonly CharacterMover2D mover;
        readonly Rigidbody2D rb;
        readonly CharacterFlipbook flip;
        readonly System.Func<Material> flashMat;
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
        int used;
        Material defaultMat;
        float midOff, feetOff, trailStart = -1f;

        /// <summary>테스트용.</summary>
        public float VaporGain => windGain;
        public bool DashPoseOn => dashT >= 0f;
        public int SlashCount => slashes.Count;
        public int PassFlashCount { get; private set; }
        public int RipCount => rips.Count;
        public int BurstCount => bursts.Count;

        public BladeFocusVfx(BladeCombat blade, SpriteRenderer body, System.Func<Material> flashMaterial)
        {
            this.blade = blade; this.body = body; tf = blade.transform; flashMat = flashMaterial;
            mover = blade.GetComponent<CharacterMover2D>(); rb = blade.GetComponent<Rigidbody2D>(); flip = blade.GetComponent<CharacterFlipbook>();
        }

        int Tier => ProfileService.Current.bladeBranch == BladeBranch.Focus ? ProfileService.Current.bladeTier : 0;
        static float TrailLife(int tier) => 3.2f * (tier >= 3 ? 1.45f : 1f);

        // ───────── 그리기 도구 ─────────
        SpriteRenderer Get(int order)
        {
            // 런이 끝나 치워진 것(RunTransient)은 Refresh 시작에서 한 번에 걷어 낸다 — 예전엔 조각 하나마다 풀 전체를 훑었다(n²,
            // 2026-12-09 렉 최적화 24번). 그 사이에 치워졌을 때만 여기서 다시 걷는다(꺼낼 칸 하나만 확인).
            if (used < pool.Count && pool[used] == null) PurgeDestroyed();
            if (used >= pool.Count) NewPooled();
            var r = pool[used++]; if (!r.gameObject.activeSelf) r.gameObject.SetActive(true); r.sharedMaterial = defaultMat;
            r.sortingLayerID = body.sortingLayerID; r.sortingOrder = order; r.flipX = false; r.flipY = false; r.transform.rotation = Quaternion.identity;
            return r;
        }
        SpriteRenderer NewPooled()
        {
            var go = new GameObject("BladeFocusFx", typeof(SpriteRenderer));
            RunTransient.Mark(go);
            go.SetActive(false);
            var n = go.GetComponent<SpriteRenderer>();
            if (defaultMat == null) defaultMat = n.sharedMaterial;
            pool.Add(n);
            return n;
        }

        // ───────── 단색 사각형 묶음(2026-12-09 렉 최적화 25·26번) ─────────
        // 칼선·파열 조각·폭발 테두리는 "1px 줄 = 사각형 하나"로 그린다. 예전엔 사각형마다 SpriteRenderer 오브젝트 하나라 찢어짐 하나에
        // 600~1500개를 매 프레임 옮기고 켜고 껐다. 이제 정렬 순서마다 메시 한 장에 사각형을 모아 그린다 — 좌표·색은 예전과 같은 계산.
        // 그림(스프라이트)을 쓰는 Pixel·폭발 몸체는 그대로 풀에서 꺼낸다. 옛 방식과 그래픽 배치로 그려 비교해 찢어짐·처치 폭발 8프레임
        // 화소 차이 0을 확인했다(2026-12-09).
        sealed class QuadLayer
        {
            public GameObject go; public Mesh mesh; public MeshRenderer mr;
            public readonly List<Vector3> v = new List<Vector3>();
            public readonly List<Color> c = new List<Color>();
            public readonly List<Vector2> uv = new List<Vector2>();
            public readonly List<int> tri = new List<int>();
        }
        readonly Dictionary<int, QuadLayer> layers = new Dictionary<int, QuadLayer>();
        static MaterialPropertyBlock dotBlock;

        /// <summary>지금 켜진 사각형 메시 수(테스트용) — 정렬 순서마다 하나.</summary>
        public int QuadLayerCount { get { int n = 0; foreach (var l in layers.Values) if (l.go != null && l.go.activeSelf) n++; return n; } }
        /// <summary>이번 프레임에 그린 사각형 수(테스트용).</summary>
        public int QuadCount { get { int n = 0; foreach (var l in layers.Values) n += l.v.Count / 4; return n; } }

        QuadLayer Layer(int order)
        {
            if (layers.TryGetValue(order, out var l) && l.go != null) return l;
            if (l == null) { l = new QuadLayer(); layers[order] = l; }
            if (defaultMat == null) NewPooled(); // 스프라이트 기본 재질을 얻는다(조각 그림과 같은 셰이더·조명)
            l.go = new GameObject("BladeFocusFx", typeof(MeshFilter), typeof(MeshRenderer));
            RunTransient.Mark(l.go);
            if (l.mesh == null) { l.mesh = new Mesh { name = "BladeFocusQuads" }; l.mesh.MarkDynamic(); }
            l.go.GetComponent<MeshFilter>().sharedMesh = l.mesh;
            l.mr = l.go.GetComponent<MeshRenderer>();
            l.mr.sharedMaterial = defaultMat;
            l.mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            l.mr.receiveShadows = false;
            if (dotBlock == null) { dotBlock = new MaterialPropertyBlock(); dotBlock.SetTexture("_MainTex", VfxDots.DotSprite().texture); }
            l.mr.SetPropertyBlock(dotBlock);
            l.mr.sortingLayerID = body.sortingLayerID;
            l.mr.sortingOrder = order;
            return l;
        }

        void BeginFrame()
        {
            used = 0;
            foreach (var l in layers.Values) { l.v.Clear(); l.c.Clear(); l.uv.Clear(); l.tri.Clear(); }
        }

        void FlushQuads()
        {
            foreach (var l in layers.Values)
            {
                if (l.go == null) continue; // 런이 끝나 치워졌다 — 다음에 그릴 때 다시 만든다
                if (l.v.Count == 0) { if (l.go.activeSelf) l.go.SetActive(false); continue; }
                l.mesh.Clear();
                l.mesh.SetVertices(l.v); l.mesh.SetColors(l.c); l.mesh.SetUVs(0, l.uv); l.mesh.SetTriangles(l.tri, 0, true);
                l.mr.sortingLayerID = body != null ? body.sortingLayerID : l.mr.sortingLayerID;
                if (!l.go.activeSelf) l.go.SetActive(true);
            }
        }

        void Box(float x0, float y0, float wPx, float hPx, Color c, int order)
        {
            if (wPx <= 0f || hPx <= 0f || c.a <= 0.001f) return;
            var l = Layer(order);
            float qx = Snap(x0), qy = Snap(y0), qw = wPx * U, qh = hPx * U;
            int i0 = l.v.Count;
            l.v.Add(new Vector3(qx, qy, 0f)); l.v.Add(new Vector3(qx + qw, qy, 0f));
            l.v.Add(new Vector3(qx, qy + qh, 0f)); l.v.Add(new Vector3(qx + qw, qy + qh, 0f));
            // SpriteRenderer.color는 Linear 색 공간에서 선형으로 바뀌어 들어가지만 메시 정점 색은 그대로 들어간다 — 같은 색이 나오게 바꿔 넣는다
            if (QualitySettings.activeColorSpace == ColorSpace.Linear) c = c.linear;
            l.c.Add(c); l.c.Add(c); l.c.Add(c); l.c.Add(c);
            l.uv.Add(new Vector2(0f, 0f)); l.uv.Add(new Vector2(1f, 0f)); l.uv.Add(new Vector2(0f, 1f)); l.uv.Add(new Vector2(1f, 1f));
            l.tri.Add(i0); l.tri.Add(i0 + 2); l.tri.Add(i0 + 1);
            l.tri.Add(i0 + 1); l.tri.Add(i0 + 2); l.tri.Add(i0 + 3);
        }
        void HBar(float xa, float xb, float yMid, float hPx, Color c, int order)
        {
            float x0 = Mathf.Min(xa, xb), x1 = Mathf.Max(xa, xb);
            Box(x0, yMid - Mathf.Floor(hPx * 0.5f) * U, Mathf.Max(1f, Mathf.Round((x1 - x0) / U) + 1f), hPx, c, order);
        }
        void PolyBar(IReadOnlyList<Vector2> pts, float yOff, float hPx, Color c, int order, int from = 0)
        {
            if (pts == null || pts.Count == 0) return;
            if (pts.Count == 1) { HBar(pts[0].x, pts[0].x, Snap(pts[0].y + yOff), hPx, c, order); return; }
            for (int i = Mathf.Max(1, from); i < pts.Count; i++)
            {
                Vector2 a = pts[i - 1], b = pts[i];
                HBar(a.x, b.x, Snap(a.y + yOff), hPx, c, order);
                if (Mathf.Abs(b.y - a.y) > U) Box(b.x, Snap(Mathf.Min(a.y, b.y) + yOff) - Mathf.Floor(hPx * 0.5f) * U, hPx, Mathf.Round(Mathf.Abs(b.y - a.y) / U) + hPx, c, order);
            }
        }
        /// <summary>흰 선 + 위아래 1px 어두운 테두리(밝은 배경에서도 보이게).</summary>
        void InkBar(IReadOnlyList<Vector2> pts, float yOff, float hPx, Color c, int order, int from = 0)
        {
            PolyBar(pts, yOff, hPx + 2f, new Color(Ink.r, Ink.g, Ink.b, 0.75f * c.a), order - 1, from);
            PolyBar(pts, yOff, hPx, c, order, from);
        }
        void Pixel(Sprite sp, Vector2 at, Color c, int order, bool flipX = false, bool flipY = false)
        {
            if (sp == null) return;
            var sr = Get(order); sr.sprite = sp; sr.flipX = flipX; sr.flipY = flipY; sr.transform.position = Snap(at);
            sr.transform.localScale = Vector3.one * DotScale.ScaleFor(sp); sr.color = c;
        }
        Material FlashMat()
        {
            var m = flashMat != null ? flashMat() : null;
            if (m != null) return m;
            if (fallbackFlash == null) { var sh = Resources.Load<Shader>("Shaders/SpriteFlash"); if (sh != null) fallbackFlash = new Material(sh); }
            return fallbackFlash;
        }
        static Material fallbackFlash;

        // ───────── 시트 ─────────
        static readonly Dictionary<string, Sprite[]> sheets = new Dictionary<string, Sprite[]>();
        /// <summary>시트를 rows줄 × (폭/fw)칸으로 자른다 — [줄(위→아래) * 칸수 + 칸].</summary>
        static Sprite[] Sheet(string path, int fw, int fh)
        {
            if (sheets.TryGetValue(path, out var got) && got != null && (got.Length == 0 || got[0] != null)) return got;
            var src = Resources.Load<Sprite>(path);
            if (src == null) return sheets[path] = new Sprite[0];
            var tex = src.texture; Rect r = src.rect; // textureRect는 투명 여백을 잘라 칸이 밀린다(실제로 베이퍼 18칸이 10칸이 됨)
            int cols = Mathf.RoundToInt(r.width) / fw, rows = Mathf.RoundToInt(r.height) / fh;
            var arr = new Sprite[cols * rows];
            for (int row = 0; row < rows; row++)
                for (int c = 0; c < cols; c++)
                    arr[row * cols + c] = Sprite.Create(tex, new Rect(r.x + c * fw, r.y + (rows - 1 - row) * fh, fw, fh), new Vector2(0.5f, 0.5f), 128f, 0, SpriteMeshType.FullRect);
            return sheets[path] = arr;
        }
        /// <summary>베이퍼 콘: 72×36 × 6프레임 × 약·중·강(위→아래). 캔버스 안 캐릭터 박스 중심 x=19.</summary>
        const int VaporFw = 72, VaporFh = 36;
        static Sprite[] Vapor => Sheet(VaporSheet, VaporFw, VaporFh);
        /// <summary>칼자국: 32×18 × 13프레임(0~11 그림, 12 빈칸), 30fps.</summary>
        static Sprite[] SlashMark => Sheet(SlashSheet, 32, 18);
        /// <summary>테스트용 — 실제 시트를 잘랐을 때 칸 수(베이퍼 18, 칼자국 13이어야 한다).</summary>
        public static int VaporFrameCount => Vapor.Length;
        public static int SlashFrameCount => SlashMark.Length;

        // ───────── 매 프레임 ─────────
        public void Refresh(float dt)
        {
            BeginFrame();
            PurgeDestroyed();
            if (blade == null || body == null) { Hide(); return; }
            int tier = Tier;
            var pts = blade.TrailPoints;
            bool live = pts != null && pts.Count > 0;
            if (live && trailStart < 0f) trailStart = Time.time;
            if (!live) trailStart = -1f;
            if (rb == null || Mathf.Abs(rb.linearVelocity.y) < 0.01f) { midOff = Snap(body.bounds.center.y - tf.position.y); feetOff = Snap(tf.position.y - body.bounds.min.y); }
            float age = live ? Time.time - trailStart : 0f;
            float fade = live ? Mathf.Clamp01((TrailLife(tier) - age) / 0.4f) : 0f;
            bool tick = live && ((age % 0.22f) < 0.05f);

            if (tier > 0 && live) DrawCut(pts, tier, fade, tick);
            for (int i = rips.Count - 1; i >= 0; i--) { rips[i].t += dt; if (!DrawRip(rips[i])) rips.RemoveAt(i); }
            DrawVapor(dt);
            DrawDash(dt);
            for (int i = bursts.Count - 1; i >= 0; i--) { bursts[i].t += dt; if (!DrawBurst(bursts[i])) bursts.RemoveAt(i); }
            Hide();
        }

        public void HideAll()
        {
            BeginFrame(); Hide();
            if (flip != null) flip.FrameOverride = null;
            dashT = -1f;
        }
        void PurgeDestroyed() { if (pool.Count > 0) pool.RemoveAll(p => p == null); }
        void Hide() { FlushQuads(); for (int i = used; i < pool.Count; i++) if (pool[i] != null && pool[i].gameObject.activeSelf) pool[i].gameObject.SetActive(false); }

        // ───────── 칼선 ─────────
        void DrawCut(IReadOnlyList<Vector2> pts, int tier, float fade, bool tick)
        {
            float core = tier >= 3 ? 3f : 2f;
            InkBar(pts, midOff, core, new Color(White.r, White.g, White.b, 0.92f * fade), CutOrder);
            if (tier < 3) return;
            float gap = Mathf.Ceil(core * 0.5f) + 2f;
            var edge = new Color(Pale.r, Pale.g, Pale.b, 0.45f * fade);
            PolyBar(pts, midOff + gap * U, 1f, edge, CutOrder - 1); PolyBar(pts, midOff - gap * U, 1f, edge, CutOrder - 1);
            if (tier >= 5 && tick)
            {
                int from = Mathf.Max(1, pts.Count - 8);
                var hot = new Color(1, 1, 1, fade);
                PolyBar(pts, midOff + gap * U, 1f, hot, CutOrder, from); PolyBar(pts, midOff - gap * U, 1f, hot, CutOrder, from);
            }
        }

        // ───────── 파열 ─────────
        class Frag { public float x, y, len, peak, delay, vx, vy, fr; public int h, rot; public bool smear, tickUp, tick; public int[] ls, ws; }
        class Chip { public float x, y, vx, vy; public int size; }
        class RipFx
        {
            public float t; public int dir;
            public readonly List<Vector2> cols = new List<Vector2>();
            public readonly List<Frag> frags = new List<Frag>();
            public readonly List<Chip> chips = new List<Chip>();
            public RipFx(IReadOnlyList<Vector2> pts, float midOff, int dir, float u)
            {
                this.dir = dir;
                for (int i = 1; i < pts.Count; i++)
                {
                    Vector2 a = pts[i - 1] + Vector2.up * midOff, b = pts[i] + Vector2.up * midOff;
                    int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(b.x - a.x) / u));
                    for (int k = 0; k < n; k++) cols.Add(Vector2.Lerp(a, b, k / (float)n));
                }
                if (cols.Count == 0) cols.Add(pts[0] + Vector2.up * midOff);
                if (cols[cols.Count - 1].x < cols[0].x) cols.Reverse();
                var rnd = new System.Random(cols.Count * 17 + 13);
                float R(float lo, float hi) => lo + (float)rnd.NextDouble() * (hi - lo);
                int c = 0; bool up = true;
                while (c < cols.Count)
                {
                    int len = Mathf.RoundToInt(rnd.NextDouble() < 0.15 ? R(22, 32) : R(8, 18)), end = Mathf.Min(cols.Count - 1, c + len - 1);
                    float ym = 0f; for (int q = c; q <= end; q++) ym += cols[q].y; ym /= (end - c + 1);
                    float front = dir > 0 ? (cols[cols.Count - 1].x - cols[end].x) : (cols[c].x - cols[0].x);
                    float span = Mathf.Max(u, cols[cols.Count - 1].x - cols[0].x);
                    var f = new Frag { x = cols[c].x, y = ym, len = end - c + 1, peak = R(12, 18), delay = front / span * 0.07f, rot = rnd.NextDouble() < 0.5 ? -1 : 1, smear = rnd.NextDouble() < 0.3, fr = front / span, tick = rnd.NextDouble() < 0.35, tickUp = rnd.NextDouble() < 0.5 };
                    f.vx = dir * R(2f, 4f) * (1.2f - 0.5f * front / span); f.vy = up ? R(2.5f, 4f) : -R(1f, 2f); up = !up; if (rnd.NextDouble() < 0.3) up = !up;
                    // 쐐기 윤곽: 왼쪽·오른쪽 가장자리를 각각 다른 기울기로(사다리꼴·쐐기·평행사변형), 홈 1줄
                    f.h = Mathf.Max(4, Mathf.RoundToInt(f.peak * R(0.45f, 0.65f)));
                    f.ls = new int[f.h]; f.ws = new int[f.h];
                    float mid = (f.h - 1) * 0.5f, sl = R(-0.9f, 0.9f), sr = R(-0.9f, 0.9f);
                    if (Mathf.Abs(sl - sr) < 0.4f) sr = -sl;
                    int notch = rnd.Next(f.h); bool notchLeft = rnd.NextDouble() < 0.5;
                    int L = (int)f.len; float minL = float.MaxValue, minR = float.MaxValue;
                    for (int r = 0; r < f.h; r++) { minL = Mathf.Min(minL, (r - mid) * sl); minR = Mathf.Min(minR, -(r - mid) * sr); }
                    for (int r = 0; r < f.h; r++)
                    {
                        int li = Mathf.RoundToInt((r - mid) * sl - minL), ri = Mathf.RoundToInt(-(r - mid) * sr - minR);
                        if (r == notch) { if (notchLeft) li += 2; else ri += 2; }
                        f.ls[r] = li; f.ws[r] = Mathf.Max(1, L - li - ri);
                    }
                    frags.Add(f);
                    c = end + 1 + rnd.Next(2, 6); // 2~5px 틈
                }
                if (frags.Count > 2) frags[rnd.Next(frags.Count)].peak = 22;
                int chipN = Mathf.Clamp(frags.Count / 4, 3, 8);
                for (int i = 0; i < chipN; i++)
                {
                    var cc = cols[rnd.Next(cols.Count)]; float ang = R(0, Mathf.PI * 2), sp = R(5, 8);
                    chips.Add(new Chip { x = cc.x, y = cc.y, vx = Mathf.Cos(ang) * sp + dir * 2, vy = Mathf.Sin(ang) * sp, size = rnd.Next(1, 3) });
                }
            }
        }
        readonly List<RipFx> rips = new List<RipFx>();

        public void OnRip(IReadOnlyList<Vector2> pts)
        {
            if (pts == null || pts.Count == 0) return;
            bool left = pts.Count > 1 && pts[pts.Count - 2].x > pts[pts.Count - 1].x;
            rips.Add(new RipFx(pts, midOff, left ? -1 : 1, U));
        }

        float SwellH(RipFx r, int fi, float t)
        {
            var f = r.frags[fi]; float k = Mathf.Clamp01((t - F - f.delay) / (TB - F - 0.02f));
            k = 1f - (1f - k) * (1f - k);
            return Mathf.Round(Mathf.Lerp(3f, f.peak, k));
        }

        bool DrawRip(RipFx r)
        {
            float t = r.t;
            if (t < TB)
            {   // F0 압축(얇고 밝은 선) / F1~3 앞에서부터 부푸는 울퉁불퉁 띠
                for (int fi = 0; fi < r.frags.Count; fi++)
                {
                    var f = r.frags[fi];
                    float h0 = t < F ? 2f : SwellH(r, fi, t);
                    float h1 = fi + 1 < r.frags.Count ? (t < F ? 2f : SwellH(r, fi + 1, t)) : h0;
                    float xEnd = fi + 1 < r.frags.Count ? r.frags[fi + 1].x : f.x + (f.len - 1) * U;
                    int w = Mathf.RoundToInt((xEnd - f.x) / U) + 1;
                    for (int cx = 0; cx < w; cx += 2)
                    {
                        float s = Mathf.Clamp01((cx - f.len * 0.5f) / Mathf.Max(1f, w - f.len * 0.5f));
                        s = s * s * (3 - 2 * s);
                        float h = Mathf.Round(Mathf.Lerp(h0, h1, s)), x = f.x + cx * U, y = Snap(f.y);
                        float yb = y - Mathf.Floor(h * 0.5f) * U;
                        Box(x, yb - U, 2, h + 2, Teal13, RipOrder);
                        Box(x, yb, 2, h, Ice13, RipOrder + 1);
                        if (h > 4) Box(x, yb + 2 * U, 2, h - 4, White13, RipOrder + 2);
                        else Box(x, yb + U, 2, Mathf.Max(1f, h - 2), White13, RipOrder + 2);
                    }
                }
                return true;
            }
            int n = Mathf.FloorToInt((t - TB) / F);
            if (n > 13) return false;
            if (n == 0)
            {   // 1프레임 순백 섬광 + 틈 + 충격선
                foreach (var f in r.frags)
                {
                    DrawShape(f, f.x, f.y, f.h, 0, 0, 1f, true, 0);
                    if (!f.tick) continue;
                    float gx = r.dir > 0 ? f.x + (f.len + 1) * U : f.x - 2 * U;
                    float yy = Snap(f.y) + (f.tickUp ? (Mathf.Ceil(f.peak * 0.5f) + 2) * U : -(Mathf.Ceil(f.peak * 0.5f) + 2 + 4) * U);
                    Box(gx, yy, 1, 4, White13, RipOrder + 3);
                    Box(gx + (f.tickUp ? 1 : -1) * 2 * U, yy + (f.tickUp ? 2 : 0) * U, 1, 3, A(White13, 0.8f), RipOrder + 3);
                }
                return true;
            }
            foreach (var f in r.frags)
            {
                // 첫 프레임 0.55배, 그다음 1배, 이후 수평 0.87배씩 감속, 수직 중력
                float px = 0, py = 0, vx = f.vx, vy = f.vy;
                for (int k = 1; k <= n; k++)
                {
                    float m = k == 1 ? 0.55f : 1f;
                    px += vx * m; py += vy * m;
                    if (k >= 2) vx *= 0.87f;
                    vy -= 0.18f;
                }
                int cut = n >= 3 ? Mathf.RoundToInt((n - 2) * 1.5f) : 0;
                int drop = n >= 4 ? (n - 2) / 2 : 0;
                float alpha = 1f;
                int shear = f.rot * Mathf.Min(3, n / 2);
                py += Mathf.Sign(f.vy) * Mathf.Min(n, 2) * 2f;
                py = Mathf.Max(py, -7f);
                int nEnd = 8 + Mathf.RoundToInt(4f * (1f - f.fr)); // 꼬리(먼 쪽)부터 사라짐
                if (n > nEnd) continue;
                if (n == nEnd) alpha = 0.5f;
                float x = f.x + Mathf.Round(px) * U, y = f.y + Mathf.Round(py) * U;
                if (f.smear && n <= 2)
                {
                    int sl = n == 1 ? 8 : 5; float sx = f.vx > 0 ? x - sl * U : x + f.len * U;
                    Box(sx, Snap(y), sl, 1, A(Ice13, 0.9f), RipOrder);
                }
                DrawShape(f, x, y, f.h - drop * 2, cut * (f.vx > 0 ? 1 : -1), shear, alpha, false, n);
            }
            if (n <= 3)
                foreach (var c in r.chips)
                    Box(c.x + c.vx * n * U, c.y + c.vy * n * U, c.size, c.size, A(White13, n == 3 ? 0.5f : 1f), RipOrder + 3);
            return true;
        }

        /// <summary>쐐기 조각 하나. hh = 남은 높이, cut&gt;0이면 왼쪽(뒤)을, &lt;0이면 오른쪽을 깎음.</summary>
        void DrawShape(Frag f, float x, float y, int hh, int cut, int shear, float a, bool flash, int n)
        {
            if (hh < 2 || a <= 0.01f) return;
            int skip = (f.h - hh) / 2; float mid = (f.h - 1) * 0.5f;
            float yb = Snap(y) - Mathf.Floor(f.h * 0.5f) * U;
            bool small = f.len - Mathf.Abs(cut) < 8 || hh < 6;
            int inset = n >= 3 ? 3 : 2;
            for (int pass = 0; pass < 3; pass++)
            {
                if (flash && pass == 0) continue;
                if (small && pass == 1) continue;
                for (int row = skip; row < f.h - skip; row++)
                {
                    int l = f.ls[row], w = f.ws[row];
                    l += Mathf.RoundToInt(shear * (row - mid) / Mathf.Max(1f, f.h * 0.5f));
                    if (cut > 0) { int c = Mathf.Max(0, cut - f.ls[row]); l += c; w -= c; }
                    else if (cut < 0) { int over = Mathf.Max(0, (f.ls[row] + f.ws[row]) - ((int)f.len + cut)); w -= over; }
                    if (w < 1) continue;
                    float rx = x + l * U, ry = yb + row * U;
                    bool edgeRow = row == skip || row == f.h - skip - 1;
                    if (pass == 0)
                    {
                        Box(rx - U, ry, w + 2, 1, A(Teal13, 0.9f * a), RipOrder);
                        if (edgeRow) Box(rx, ry + (row == skip ? -U : U), w, 1, A(Teal13, 0.9f * a), RipOrder);
                    }
                    else if (pass == 1) Box(rx, ry, w, 1, flash ? Color.white : A(Ice13, a), RipOrder + 1);
                    else
                    {
                        int ins = flash ? 1 : small ? 0 : inset;
                        bool coreRow = flash ? !edgeRow : small || (row - skip >= (inset - 1) && (f.h - skip - 1 - row) >= (inset - 1));
                        if (!coreRow || w - 2 * ins < 1) continue;
                        Box(rx + ins * U, ry, w - 2 * ins, 1, A(flash ? Color.white : White13, a), RipOrder + 2);
                    }
                }
            }
        }

        // ───────── 멈춘 몹 처치: 흰색으로 바뀐 뒤 터짐 ─────────
        class Chunk { public Sprite sp; public Vector2 off; public float vx, vy; public int rotEvery; }
        class Burst { public float t; public Vector3 pos; public Vector2 center, scale; public bool flip, ring; public int order; public float S; public Sprite body; public List<Chunk> chunks = new List<Chunk>(); }
        readonly List<Burst> bursts = new List<Burst>();
        int burstFrame = -1, burstCount;

        public void OnShattered(GameObject enemy)
        {
            if (enemy == null) return;
            var esr = enemy.GetComponent<SpriteRenderer>();
            if (esr == null || esr.sprite == null) return;
            if (burstFrame != Time.frameCount) { burstFrame = Time.frameCount; burstCount = 0; }
            burstCount++;
            var ls = esr.transform.lossyScale;
            var sp = esr.sprite; float ppu = sp.pixelsPerUnit;
            var b = new Burst { pos = esr.transform.position, center = esr.bounds.center, scale = new Vector2(Mathf.Abs(ls.x), Mathf.Abs(ls.y)), flip = esr.flipX, order = esr.sortingOrder, body = sp, ring = burstCount <= 4 };
            b.S = Mathf.Max(esr.bounds.size.x, esr.bounds.size.y) / U;
            int want = burstCount >= 6 ? 4 : (b.S >= 32 ? 8 : 6); // 한꺼번에 많이 죽으면 조각을 줄인다
            var rnd = new System.Random(enemy.GetInstanceID());
            float R(float lo, float hi) => lo + (float)rnd.NextDouble() * (hi - lo);
            // 3×3 칸으로 잘라 가운데에서 먼 순(모서리)을 빼고 want개
            Rect r = sp.rect; float cw = r.width / 3f, ch = r.height / 3f;
            var pieces = CellSprites(sp, cw, ch);
            var cells = burstCells; cells.Clear();
            for (int yy = 0; yy < 3; yy++) for (int xx = 0; xx < 3; xx++)
                { var cr = new Rect(Mathf.Round(r.x + xx * cw), Mathf.Round(r.y + yy * ch), Mathf.Round(cw), Mathf.Round(ch)); cells.Add((cr, (xx == 1 ? 0 : 1) + (yy == 1 ? 0 : 1) + R(0, 0.5f), yy * 3 + xx)); }
            cells.Sort((a, c) => a.Item2.CompareTo(c.Item2));
            for (int i = 0; i < Mathf.Min(want, cells.Count); i++)
            {
                var cr = cells[i].Item1;
                var csp = pieces[cells[i].Item3];
                Vector2 off = (cr.center - (r.position + sp.pivot)) / ppu; off = new Vector2(off.x * b.scale.x * (b.flip ? -1 : 1), off.y * b.scale.y);
                Vector2 dirv = (Vector2)b.pos + off - b.center; if (dirv.sqrMagnitude < 1e-6f) dirv = new Vector2(R(-1, 1), 1);
                float ang = Mathf.Atan2(dirv.y, dirv.x) + R(-0.25f, 0.25f), spd = R(2f, 3.5f);
                b.chunks.Add(new Chunk { sp = csp, off = off, vx = Mathf.Cos(ang) * spd, vy = Mathf.Sin(ang) * spd + (dirv.y > 0 ? R(0.5f, 1f) : 0f), rotEvery = rnd.Next(3, 5) });
            }
            bursts.Add(b);
        }

        // 처치 폭발 조각 그림 — 몹 그림마다 3×3 칸을 한 번만 만들어 다시 쓴다(2026-12-09 렉 최적화 27번: 예전엔 폭발마다 Sprite.Create
        // 6~8개를 만들고 지우지 않아 쌓였다). 칸 모양은 그림 크기로만 정해진다(난수는 어느 칸을 쓸지·날아가는 방향에만).
        // 쌓이는 양은 게임에 있는 몹 그림(플립북 프레임) 수가 상한이다 — 그림마다 작은 스프라이트 9개.
        sealed class CellSet { public Sprite[] pieces; public Texture2D tex; public Rect rect; }
        static readonly Dictionary<Sprite, CellSet> cellSprites = new Dictionary<Sprite, CellSet>();
        static int cellPurgeAt = 512;
        readonly List<(Rect, float, int)> burstCells = new List<(Rect, float, int)>(9);

        /// <summary>캐시에 든 몹 그림 수(테스트용).</summary>
        public static int CachedCellSpriteSets => cellSprites.Count;

        static Sprite[] CellSprites(Sprite sp, float cw, float ch)
        {
            var tex = sp.texture; Rect src = sp.rect;
            if (cellSprites.TryGetValue(sp, out var set) && set.pieces[0] != null && set.tex == tex && set.rect == src) return set.pieces;
            if (set != null)
            {
                foreach (var c in set.pieces) if (c != null) Object.Destroy(c); // 그림이 바뀌었다(아틀라스 재구성 등) — 다시 자른다
            }
            else if (cellSprites.Count >= cellPurgeAt) { PurgeCellSprites(); cellPurgeAt = Mathf.Max(512, cellSprites.Count * 2); }
            var arr = new Sprite[9];
            Rect r = sp.rect;
            for (int yy = 0; yy < 3; yy++) for (int xx = 0; xx < 3; xx++)
            {
                var cr = new Rect(Mathf.Round(r.x + xx * cw), Mathf.Round(r.y + yy * ch), Mathf.Round(cw), Mathf.Round(ch));
                arr[yy * 3 + xx] = Sprite.Create(sp.texture, cr, new Vector2(0.5f, 0.5f), sp.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            }
            cellSprites[sp] = new CellSet { pieces = arr, tex = tex, rect = src };
            return arr;
        }

        static void PurgeCellSprites()
        {
            var deadKeys = new List<Sprite>();
            foreach (var kv in cellSprites) if (kv.Key == null) { deadKeys.Add(kv.Key); foreach (var c in kv.Value.pieces) if (c != null) Object.Destroy(c); }
            foreach (var k in deadKeys) cellSprites.Remove(k);
        }

        void BodyAt(Burst b, float sc, Material mat, Color c, int order, Vector2 shift)
        {
            var sr = Get(order); sr.sprite = b.body; sr.flipX = b.flip;
            Vector2 p = b.center + ((Vector2)b.pos - b.center) * sc + shift;
            sr.transform.position = new Vector3(Snap(p.x), Snap(p.y), 0f);
            sr.transform.localScale = new Vector3(b.scale.x * sc, b.scale.y * sc, 1f);
            if (mat != null) sr.sharedMaterial = mat;
            sr.color = c;
        }

        /// <summary>격자 사각형 8마디 고리(틈 있음). r = 반지름 px.</summary>
        void Ring8(Vector2 c, int r, Color col, int thick, int order)
        {
            int seg = Mathf.Max(2, Mathf.RoundToInt(r * 0.55f));
            float cx = Snap(c.x), cy = Snap(c.y);
            Box(cx - seg / 2 * U, cy + r * U, seg, thick, col, order); Box(cx - seg / 2 * U, cy - (r + thick - 1) * U, seg, thick, col, order);
            Box(cx + r * U, cy - seg / 2 * U, thick, seg, col, order); Box(cx - (r + thick - 1) * U, cy - seg / 2 * U, thick, seg, col, order);
            int d = Mathf.RoundToInt(r * 0.7071f), st = Mathf.Max(2, seg / 2);
            for (int k = 0; k < st; k++)
            {
                int o = k - st / 2;
                Box(cx + (d + o) * U, cy + (d - o) * U, thick, thick, col, order); Box(cx - (d + o) * U, cy + (d - o) * U, thick, thick, col, order);
                Box(cx + (d + o) * U, cy - (d - o) * U, thick, thick, col, order); Box(cx - (d + o) * U, cy - (d - o) * U, thick, thick, col, order);
            }
        }

        bool DrawBurst(Burst b)
        {
            var white = FlashMat();
            int n = b.t < TB ? -1 : Mathf.FloorToInt((b.t - TB) / F);
            if (n > 14) return false;
            int o = BurstOrder;
            if (white == null) return n < 0; // 흰 칠 머티리얼이 없으면(테스트 등) 그리지 않는다
            if (n < 0) { BodyAt(b, 1f, white, Color.white, b.order, Vector2.zero); return true; } // 섬광 전: 죽는 순간부터 흰 몸
            if (n == 0)
            {
                BodyAt(b, 1f, white, Color.white, o, Vector2.zero);
                int arm = Mathf.Max(4, Mathf.RoundToInt(b.S * 0.35f));
                float cx = Snap(b.center.x), cy = Snap(b.center.y);
                Box(cx - (arm + 1) * U, cy - 2 * U, arm * 2 + 3, 5, Ice13, o + 2); Box(cx - 2 * U, cy - (arm + 1) * U, 5, arm * 2 + 3, Ice13, o + 2);
                Box(cx - arm * U, cy - U, arm * 2 + 1, 3, Color.white, o + 3); Box(cx - U, cy - arm * U, 3, arm * 2 + 1, Color.white, o + 3);
                return true;
            }
            if (n <= 3)
            {
                float sc = n == 1 ? 1f : n == 2 ? 1.12f : 0.86f;
                BodyAt(b, sc, white, Teal13, o - 1, new Vector2(-U, -U));
                BodyAt(b, sc, white, Color.white, o, Vector2.zero);
            }
            int R0 = Mathf.RoundToInt((b.S + 8) * 0.5f);
            if (b.ring && (n == 3 || n == 4))
            {
                int rr = n == 3 ? Mathf.RoundToInt(R0 * 0.75f) : R0;
                Ring8(b.center, rr, Teal13, 3, o + 1);
                Ring8(b.center, rr, Ice13, 1, o + 2);
            }
            if (b.ring && (n == 4 || n == 5))
            {
                int d = Mathf.RoundToInt((R0 + 2) * 0.7071f), len = n == 4 ? 5 : 3;
                float cx = Snap(b.center.x), cy = Snap(b.center.y);
                for (int k = 0; k < len; k++)
                    for (int q = 0; q < 4; q++)
                    {
                        int sx = q % 2 == 0 ? 1 : -1, sy = q < 2 ? 1 : -1;
                        Box(cx + sx * (d + k) * U - U, cy + sy * (d + k) * U - U, 3, 3, Teal13, o + 1);
                        Box(cx + sx * (d + k) * U, cy + sy * (d + k) * U, 1, 1, Ice13, o + 2);
                    }
            }
            if (n >= 4)
            {
                int a = n - 4;
                foreach (var c in b.chunks)
                {
                    float px = 0, py = 0, vx = c.vx, vy = c.vy;
                    for (int k = 0; k < a; k++) { px += vx; py += vy; vx *= 0.92f; vy = vy * 0.92f - 0.19f; }
                    var sr = Get(o + 4); sr.sprite = c.sp; sr.flipX = b.flip;
                    float cyw = Mathf.Max(b.pos.y + c.off.y + py * U, FieldBounds.GroundY + c.sp.bounds.extents.y * b.scale.y); // 땅에서 멈춤
                    sr.transform.position = new Vector3(Snap(b.pos.x + c.off.x + px * U), Snap(cyw), 0f);
                    sr.transform.localScale = new Vector3(b.scale.x, b.scale.y, 1f);
                    sr.transform.rotation = Quaternion.Euler(0, 0, 90f * (a / c.rotEvery) * (c.vx >= 0 ? -1 : 1));
                    sr.sharedMaterial = white; sr.color = Color.white;
                }
            }
            return true;
        }

        // ───────── 베이퍼 콘 ─────────
        int windDir; float windRun, windGain, windAnimT, windPrevSp;

        static int Stage(float run) => run < 0.12f ? 0 : run < 0.35f ? 1 : run < 0.8f ? 2 : 3;
        static int Level(int stage) => stage <= 1 ? 0 : stage == 2 ? 1 : 2;

        void DrawVapor(float dt)
        {
            float vx = rb != null ? rb.linearVelocity.x : 0f, sp = Mathf.Abs(vx);
            int face = mover != null ? mover.Facing : 0;
            bool turning = face != 0 && vx != 0f && face != (vx > 0 ? 1 : -1);  // 바라보는 방향 ≠ 이동 방향
            bool braking = sp < windPrevSp - 0.05f; windPrevSp = sp;              // 속도가 줄고 있다(돌아서기 직전 포함)
            if (turning || braking) { windGain = 0f; windRun = 0f; }
            bool on = blade.IsFocusing && sp >= VaporMinSpeed && !turning && !braking;
            if (on)
            {
                int d = vx > 0 ? 1 : -1;
                if (d != windDir) { windGain = 0f; windDir = d; windRun = 0f; }
                windRun += dt;
            }
            float ramp = Mathf.Clamp01((windRun - VaporDelay) / VaporFadeIn);
            windGain = on ? ramp : Mathf.Max(0f, windGain - dt / (3 * F));
            windAnimT += dt;
            if (windGain <= 0.01f || windDir == 0) return;
            var sheet = Vapor; if (sheet.Length < 18) return;
            int fr = Mathf.FloorToInt(windAnimT * 18f) % 6;
            var s = sheet[Level(Stage(windRun)) * 6 + fr];
            // 캔버스 안 캐릭터 박스 중심(x 19)이 몸 중심에 오게 + 몸 앞으로 VaporGap 도트
            Rect b = new Rect(body.bounds.min, body.bounds.size);
            var at = new Vector2(Mathf.Round(b.center.x / U) * U + windDir * (VaporFw / 2 - 19 + VaporGap) * U, Mathf.Round(b.center.y / U) * U);
            Pixel(s, at, new Color(1, 1, 1, windGain), body.sortingOrder - 1, windDir < 0);
        }

        // ───────── 돌진 자세 + 통과 베기 ─────────
        float dashT = -1f, passT = -1f, lastPassFx = -9f; int passCount;
        readonly Dictionary<Collider2D, float> passSeen = new Dictionary<Collider2D, float>();
        readonly HashSet<Collider2D> passFlashed = new HashSet<Collider2D>();
        readonly List<(Vector2 at, int dir, float t, bool flipY)> slashes = new List<(Vector2, int, float, bool)>();
        readonly List<(SpriteRenderer sr, float t)> flashes = new List<(SpriteRenderer, float)>();
        static readonly int[] PassSeq = { 3, 3, 3, 4, 5 };

        Sprite AtkFrame(int i)
        {
            var fb = flip != null && flip.Set != null ? flip.Set.AttackAt(0) : null;
            return fb != null && fb.Count > i ? fb.frames[i] : null;
        }

        void DrawDash(float dt)
        {
            float sp = rb != null ? Mathf.Abs(rb.linearVelocity.x) : 0f;
            bool dashing = blade.IsFocusing && sp >= 4f;
            if (!blade.IsFocusing) { passFlashed.Clear(); passSeen.Clear(); }
            if (!dashing)
            {
                dashT = -1f; passT = -1f;
                if (flip != null) flip.FrameOverride = null;
            }
            else
            {
                dashT = dashT < 0f ? 0f : dashT + dt;
                // 적 통과: 몸 가운데 반경 안에 들어온 적(같은 적은 6프레임 넘게 떨어졌다 다시 들어와야 새 통과)
                Vector2 c = body.bounds.center;
                var overlapHits = PhysicsQuery.Circle(c, body.bounds.extents.y * 0.8f); // 빌린 목록(2026-12-09 최적화 13번)
                foreach (var col in overlapHits)
                {
                    if (col == null || !col.CompareTag("Enemy")) continue;
                    bool again = passSeen.TryGetValue(col, out var lt) && Time.time - lt < 6 * F;
                    passSeen[col] = Time.time;
                    if (again) continue;
                    var esr = col.GetComponentInChildren<SpriteRenderer>();
                    if (esr != null && passFlashed.Add(col)) { flashes.Add((esr, 0f)); PassFlashCount++; }
                    if (Time.time - lastPassFx < 3 * F) continue; // 3프레임 안 연속 통과는 한 번으로 묶는다
                    lastPassFx = Time.time; passT = 0f; passCount++;
                    Vector2 at = esr != null ? (Vector2)esr.bounds.center : (Vector2)col.transform.position;
                    slashes.Add((at, rb != null && rb.linearVelocity.x < 0 ? -1 : 1, 0f, passCount % 2 == 1));
                    CombatEvents.RequestHitstop(F);
                    HitFeel.Shake(1f, 0.1f);
                }
                PhysicsQuery.Release(overlapHits);
                // 자세(공격 그림 0~5 = 그림 1~6)
                int pf = passT >= 0f ? Mathf.FloorToInt(passT / F) : -1;
                int idx = pf >= 0 && pf < PassSeq.Length ? PassSeq[pf]
                    : dashT < 2 * F ? 4
                    : (Mathf.FloorToInt(dashT / F) % 6) == 5 ? 1 : 2;
                if (passT >= 0f) passT += dt;
                if (flip != null) flip.FrameOverride = AtkFrame(idx);
            }
            // 지나친 적 흰 번쩍임 50% 2프레임
            var white = FlashMat();
            for (int i = flashes.Count - 1; i >= 0; i--)
            {
                var (esr, t) = flashes[i];
                if (esr == null || t >= 2 * F) { flashes.RemoveAt(i); continue; }
                var sr = Get(esr.sortingOrder + 1); sr.sprite = esr.sprite; sr.flipX = esr.flipX;
                sr.transform.position = esr.transform.position; sr.transform.localScale = esr.transform.lossyScale;
                if (white != null) sr.sharedMaterial = white;
                sr.color = new Color(1, 1, 1, 0.5f);
                flashes[i] = (esr, t + dt);
            }
            // 칼자국(시트 0~11프레임, 반 번갈아 위아래 뒤집어 엇갈린 사선)
            var marks = SlashMark;
            for (int i = slashes.Count - 1; i >= 0; i--)
            {
                var s = slashes[i];
                int fi = Mathf.FloorToInt(s.t / F);
                if (fi >= 12) { slashes.RemoveAt(i); continue; }
                if (fi < marks.Length) Pixel(marks[fi], s.at, Color.white, SlashOrder, s.dir < 0, s.flipY);
                slashes[i] = (s.at, s.dir, s.t + dt, s.flipY);
            }
        }
    }
}
