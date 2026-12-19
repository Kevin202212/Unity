#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAndroid
{
    public static void CompileOnly()
    {
        Debug.Log("CompileOnly: scripts compiled successfully.");
    }

    // 在独立会话中调用，让下一次启动时 Unity 读取到无空格的 SDK 路径。
    public static void ConfigureSdk()
    {
        string sdk = @"D:\ChengXu\004XMDD\AndroidSdk";
        string jdk = @"D:\ChengXu\004XMDD\Tj Codely\Tuanjie\Hub\Editor\2022.3.62t20\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK";
        EditorPrefs.SetString("AndroidSDKRoot", sdk);
        EditorPrefs.SetString("AndroidSdkPath", sdk);
        EditorPrefs.SetString("AndroidSdkRoot", sdk);
        EditorPrefs.SetString("AndroidJdkRoot", jdk);
        EditorPrefs.SetString("AndroidJDKRoot", jdk);
        EditorPrefs.SetString("JdkPath", jdk);

        string ndk = @"D:\ChengXu\004XMDD\AndroidNdkExtract\android-ndk-r23b";
        EditorPrefs.SetString("AndroidNdkRootR23B", ndk);
        EditorPrefs.SetString("AndroidNdkRoot", ndk);
        EditorPrefs.SetString("AndroidNDKRoot", ndk);
        EditorPrefs.SetString("AndroidNDKPath", ndk);
        EditorPrefs.SetString("AndroidNdkPath", ndk);
        EditorPrefs.SetBool("NdkUseEmbedded", false);
        EditorPrefs.SetBool("AndroidNdkUseEmbedded", false);
        EditorPrefs.SetBool("SdkUseEmbedded", false);
        Debug.Log("Configured AndroidSDKRoot=" + EditorPrefs.GetString("AndroidSDKRoot") +
                  " NDK=" + EditorPrefs.GetString("AndroidNDKRoot"));
    }

    public static void Build()
    {
        Debug.Log("Prefs check: SDK=" + EditorPrefs.GetString("AndroidSDKRoot", "<empty>") +
                  " NDK=" + EditorPrefs.GetString("AndroidNdkRoot", "<empty>") +
                  " embedded=" + EditorPrefs.GetBool("NdkUseEmbedded", true));
        string sdk = EditorPrefs.GetString("AndroidSdkRoot", System.Environment.GetEnvironmentVariable("ANDROID_HOME"));
        if (!string.IsNullOrEmpty(sdk)) EditorPrefs.SetString("AndroidSdkRoot", sdk);

        string jdk = EditorPrefs.GetString("AndroidJdkRoot", System.Environment.GetEnvironmentVariable("JAVA_HOME"));
        if (!string.IsNullOrEmpty(jdk)) EditorPrefs.SetString("AndroidJdkRoot", jdk);

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.Mono2x);
#if UNITY_2022_1_OR_NEWER
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.Mono2x);
#endif
        Debug.Log("Android scripting backend=" +
                  PlayerSettings.GetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android));

        string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        if (scenes.Length == 0)
        {
            scenes = AssetDatabase.FindAssets("t:Scene")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => path.StartsWith("Assets/") && (path.EndsWith(".unity") || path.EndsWith(".scene")))
                .ToArray();
        }
        if (scenes.Length == 0) throw new System.Exception("No scene found to build.");

        PlayerSettings.productName = "夜班送达";
        PlayerSettings.bundleVersion = "0.1.0";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.codely.rooftoprush");

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = "Builds/RooftopRush.apk",
            target = BuildTarget.Android,
            options = BuildOptions.Development
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result);

        Debug.Log("APK built: " + report.summary.outputPath + " (" + report.summary.totalSize + " bytes)");
    }
}
#endif
