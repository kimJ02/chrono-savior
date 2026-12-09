using System.IO;
using ChronoSavior.Characters;
using ChronoSavior.Combat;
using UnityEditor;
using UnityEngine;

namespace ChronoSavior.Editor
{
    /// <summary>
    /// 무기 수치 에셋(`Assets/Resources/Weapons/Weapon_Mage.asset`·`Weapon_Gunner.asset`)을 만든다(2026-12-08 SO 전환).
    ///
    /// **이미 있으면 건드리지 않는다** — 에디터에서 고친 수치를 덮어쓰지 않게. 처음 값은 데이터 클래스의 필드 기본값
    /// (= 원본 수치)이다. 원본 값으로 되돌리고 싶으면 에셋 인스펙터의 ⋮ → Reset.
    /// </summary>
    public static class BuildWeaponData
    {
        public const string Folder = "Assets/Resources/Weapons";

        [MenuItem("ChronoSavior/무기 수치/에셋 만들기")]
        public static void CreateMissing()
        {
            int made = 0;
            if (Ensure<MageSpecData>(MageSpecData.ResourcePath)) made++;
            if (Ensure<GunnerSpecData>(GunnerSpecData.ResourcePath)) made++;
            AssetDatabase.SaveAssets();
            Debug.Log($"[BuildWeaponData] 새로 만든 무기 수치 에셋 {made}개({Folder})");
        }

        static bool Ensure<T>(string resourcePath) where T : ScriptableObject
        {
            string path = $"Assets/Resources/{resourcePath}.asset";
            if (AssetDatabase.LoadAssetAtPath<T>(path) != null) return false;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            AssetDatabase.Refresh();
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<T>(), path);
            return true;
        }
    }
}
