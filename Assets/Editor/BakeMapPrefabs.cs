using System.Collections.Generic;
using System.Linq;
using ChronoSavior.World;
using UnityEditor;
using UnityEngine;

namespace ChronoSavior.Editor
{
    /// <summary>
    /// 전투 맵 프리팹(`Assets/Prefabs/Maps/Map_*.prefab`)의 타일 그림을 다시 굽는다(2026-12-08 — 예전엔 Play 때마다 `StageVisuals`가 깔았다).
    ///
    /// 프리팹 루트의 <see cref="StageVisuals"/>가 실행 중과 **똑같은 코드**(<see cref="StageVisuals.BuildMapArt"/>)로 땅·발판 타일과 포탈 그림을
    /// 깔고, 그대로 프리팹에 저장한다. 판정 상자 크기·발판 위치·그림 묶음(`StageArtSet`)을 바꾼 뒤에 돌린다.
    /// 폭이 타일 배수가 아닌 발판의 마지막 장(잘라 낸 그림)은 실행 중 `Sprite.Create`로 만든 것이라 프리팹이 참조할 수 있게
    /// 같은 폴더의 `&lt;맵 이름&gt;_PartialTiles.asset`에 모아 저장한다(굽기마다 새로 만든다).
    /// </summary>
    public static class BakeMapPrefabs
    {
        public const string MapsFolder = "Assets/Prefabs/Maps";
        const string GroundTiles = "GroundTiles";
        const string PlatformTiles = "Tiles";

        [MenuItem("ChronoSavior/맵 프리팹/타일 다시 굽기")]
        public static void BakeAll()
        {
            var paths = AssetDatabase.FindAssets("t:Prefab", new[] { MapsFolder })
                .Select(AssetDatabase.GUIDToAssetPath).ToList();
            int n = 0;
            foreach (var path in paths)
                if (Bake(path)) n++;
            Debug.Log($"[BakeMapPrefabs] 맵 프리팹 {n}개 타일을 구웠다({MapsFolder})");
        }

        /// <summary>프리팹 하나를 굽는다. 루트에 `StageVisuals`가 없으면 건너뛴다.</summary>
        public static bool Bake(string prefabPath)
        {
            var root = PrefabUtility.LoadPrefabContents(prefabPath);
            try
            {
                var visuals = root.GetComponent<StageVisuals>();
                if (visuals == null) { Debug.LogWarning($"[BakeMapPrefabs] {prefabPath} 루트에 StageVisuals가 없다 — 건너뜀"); return false; }

                // 옛 타일을 지우고(잘라 낸 그림 에셋도) 처음부터 다시 깐다
                ClearTiles(visuals);
                string partialPath = PartialTilesPath(prefabPath);
                AssetDatabase.DeleteAsset(partialPath);

                if (!visuals.BuildMapArt()) return false;

                SavePartialSprites(root, partialPath);
                PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
                return true;
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        public static string PartialTilesPath(string prefabPath) =>
            System.IO.Path.ChangeExtension(prefabPath, null) + "_PartialTiles.asset";

        static void ClearTiles(StageVisuals visuals)
        {
            var old = visuals.transform.Find(GroundTiles);
            if (old != null) Object.DestroyImmediate(old.gameObject);
            if (visuals.PlatformSets == null) return;
            foreach (var set in visuals.PlatformSets)
                if (set != null)
                    foreach (Transform platform in set.transform)
                    {
                        var tiles = platform.Find(PlatformTiles);
                        if (tiles != null) Object.DestroyImmediate(tiles.gameObject);
                    }
        }

        /// <summary>에셋이 아닌(실행 중 만든) 그림을 한 에셋에 모아 저장한다 — 안 그러면 프리팹 저장 때 참조가 빈칸이 된다.</summary>
        static void SavePartialSprites(GameObject root, string path)
        {
            var made = new List<Sprite>();
            foreach (var sr in root.GetComponentsInChildren<SpriteRenderer>(true))
                if (sr.sprite != null && !EditorUtility.IsPersistent(sr.sprite) && !made.Contains(sr.sprite))
                    made.Add(sr.sprite);
            if (made.Count == 0) return;

            AssetDatabase.CreateAsset(made[0], path);
            for (int i = 1; i < made.Count; i++) AssetDatabase.AddObjectToAsset(made[i], path);
            AssetDatabase.SaveAssets();
        }
    }
}
