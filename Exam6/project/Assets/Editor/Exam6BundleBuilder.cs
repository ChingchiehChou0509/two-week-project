using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class Exam6BundleBuilder
{
    private const string BundleRoot = "Assets/StreamingAssets/Exam6";
    private const string ScratchRoot = "Temp/Exam6Bundles";
    private static readonly string[] RequiredBundles = { "configs", "images", "prefabs" };

    [MenuItem("Exam6/Rebuild AssetBundles")]
    public static void Rebuild()
    {
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android))
        {
            Debug.LogError("[Exam6] Android Build Support 未安装，无法构建 AssetBundle。");
            return;
        }

        // 本工程只打 Android 的 AssetBundle，不生成桌面平台包。
        RebuildFor(BuildTarget.Android, "Android");
        RemoveLegacyDesktopBundles();
        AssetDatabase.Refresh();
        Debug.Log("[Exam6] Android AssetBundle 重建完成，输出在 " + Path.Combine(BundleRoot, "Android"));
    }

    private static void RemoveLegacyDesktopBundles()
    {
        foreach (string platform in new[] { "macOS", "Windows" })
        {
            string directory = Path.Combine(BundleRoot, platform);
            if (Directory.Exists(directory))
                Directory.Delete(directory, true);
            if (File.Exists(directory + ".meta"))
                File.Delete(directory + ".meta");
        }
    }

    private static void RebuildFor(BuildTarget target, string platform)
    {
        string scratch = Path.Combine(ScratchRoot, platform);
        if (Directory.Exists(scratch)) Directory.Delete(scratch, true);
        Directory.CreateDirectory(scratch);

        AssetBundleManifest manifest = BuildPipeline.BuildAssetBundles(
            scratch,
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.ForceRebuildAssetBundle,
            target);
        if (manifest == null)
            throw new InvalidOperationException("[Exam6] " + platform + " AssetBundle 构建失败。");

        string[] built = manifest.GetAllAssetBundles();
        foreach (string name in RequiredBundles)
        {
            if (Array.IndexOf(built, name) < 0)
                throw new InvalidOperationException("[Exam6] 缺少 AssetBundle '" + name + "'，请检查源资源的 AssetBundle 标签。");
        }

        string destination = Path.Combine(BundleRoot, platform);
        if (Directory.Exists(destination)) Directory.Delete(destination, true);
        Directory.CreateDirectory(destination);
        foreach (string name in RequiredBundles)
        {
            File.Copy(Path.Combine(scratch, name), Path.Combine(destination, name), true);
        }
        Debug.Log("[Exam6] " + platform + " AssetBundle 重建完成: " + destination);
    }
}
