using System.Collections.Generic;
using UnityEngine;

namespace RooftopRush
{
    public class EffectsController : MonoBehaviour
    {
        class Particle
        {
            public GameObject go;
            public Vector3 velocity;
            public float life;
            public float maxLife;
        }

        static readonly Color[] Themes =
        {
            ProceduralArt.Hex("#111B2E"),
            ProceduralArt.Hex("#3A2438"),
            ProceduralArt.Hex("#123A3A")
        };
        static readonly Color[] ThemeLights =
        {
            ProceduralArt.Hex("#FFE0B2"),
            ProceduralArt.Hex("#FF9A6B"),
            ProceduralArt.Hex("#9FFFE0")
        };

        static EffectsController instance;
        readonly List<Particle> particles = new List<Particle>();
        readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();
        Light moon;
        int themeIndex = -1;

        void Awake()
        {
            instance = this;
            moon = GameObject.Find("Moonlight") != null ? GameObject.Find("Moonlight").GetComponent<Light>() : null;
        }

        public static void Burst(Vector3 position, Color color, int count)
        {
            if (instance != null) instance.DoBurst(position, color, count);
        }

        void DoBurst(Vector3 position, Color color, int count)
        {
            Material material;
            if (!materials.TryGetValue(color, out material))
            {
                material = ProceduralArt.Mat(color, 0f, 0.6f);
                materials[color] = material;
            }
            for (int i = 0; i < count; i++)
            {
                GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = "Spark";
                go.transform.position = position;
                go.transform.localScale = Vector3.one * Random.Range(0.08f, 0.16f);
                go.GetComponent<Renderer>().sharedMaterial = material;
                UnityEngine.Object.Destroy(go.GetComponent<Collider>());
                particles.Add(new Particle
                {
                    go = go,
                    velocity = new Vector3(Random.Range(-3f, 3f), Random.Range(1f, 5f), Random.Range(-2f, 2f)),
                    life = Random.Range(0.45f, 0.75f),
                    maxLife = 0.75f
                });
            }
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.State == GameManager.GameState.Running)
            {
                int index = Mathf.FloorToInt(gm.Distance / 350f) % Themes.Length;
                if (index != themeIndex) ApplyTheme(index);
            }

            for (int i = particles.Count - 1; i >= 0; i--)
            {
                Particle p = particles[i];
                p.life -= Time.deltaTime;
                if (p.life <= 0f)
                {
                    Destroy(p.go);
                    particles.RemoveAt(i);
                    continue;
                }
                p.velocity.y -= 9f * Time.deltaTime;
                p.go.transform.position += p.velocity * Time.deltaTime;
                p.go.transform.Rotate(120f * Time.deltaTime, 160f * Time.deltaTime, 0f);
                float scale = Mathf.Clamp01(p.life / p.maxLife);
                p.go.transform.localScale = Vector3.one * 0.14f * scale;
            }
        }

        void ApplyTheme(int index)
        {
            themeIndex = index;
            RenderSettings.fogColor = Themes[index];
            RenderSettings.ambientLight = Themes[index] * 1.4f;
            if (Camera.main != null) Camera.main.backgroundColor = Themes[index];
            if (moon != null) moon.color = ThemeLights[index];
        }
    }
}
