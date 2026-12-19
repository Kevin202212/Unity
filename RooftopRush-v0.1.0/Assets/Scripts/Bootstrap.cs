using UnityEngine;

namespace RooftopRush
{
    public static class Bootstrap
    {
        static bool started;

        // 运行时搭建全部对象，避免依赖手工编辑的场景文件。
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start()
        {
            if (started) return;
            started = true;

            ProceduralArt.SetupWorld();

            var root = new GameObject("RooftopRush");
            root.AddComponent<GameManager>();
            root.AddComponent<TrackSpawner>();
            root.AddComponent<PlayerController>();
            root.AddComponent<CameraRig>();
            root.AddComponent<UIController>();
            root.AddComponent<AudioManager>();
            root.AddComponent<EffectsController>();
        }
    }
}
