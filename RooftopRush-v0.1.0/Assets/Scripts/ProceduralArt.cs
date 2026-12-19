using UnityEngine;

namespace RooftopRush
{
    public enum ObstacleKind { LowBar, HighBar, WaterTower, Clothesline }

    public static class ProceduralArt
    {
        public static readonly Color Sky = Hex("#111B2E");
        public static readonly Color Roof = Hex("#2C394B");
        public static readonly Color RoofEdge = Hex("#3E5068");
        public static readonly Color Stripe = Hex("#E8B84B");
        public static readonly Color Warm = Hex("#FFB35C");
        public static readonly Color Cyan = Hex("#57D6C6");
        public static readonly Color Scarf = Hex("#E4572E");
        public static readonly Color Jacket = Hex("#2E86AB");
        public static readonly Color Skin = Hex("#F2C6A0");
        public static readonly Color Dark = Hex("#1A2233");
        public static readonly Color Gold = Hex("#FFD166");
        public static readonly Color Window = Hex("#FFCE7A");

        public static Color Hex(string value)
        {
            Color color;
            return ColorUtility.TryParseHtmlString(value, out color) ? color : Color.magenta;
        }

        static Shader litShader;
        public static Shader LitShader
        {
            get
            {
                if (litShader == null)
                {
                    string[] candidates = { "Universal Render Pipeline/Lit", "Standard", "Unlit/Color", "Sprites/Default" };
                    foreach (string name in candidates)
                    {
                        Shader found = Shader.Find(name);
                        if (found != null) { litShader = found; break; }
                    }
                }
                return litShader;
            }
        }

        public static Material Mat(Color color, float metallic = 0f, float smooth = 0.25f)
        {
            var material = new Material(LitShader);
            material.color = color;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", metallic);
            if (material.HasProperty("_Smoothness")) material.SetFloat("_Smoothness", smooth);
            return material;
        }

        public static GameObject Primitive(PrimitiveType type, string name, Transform parent,
            Vector3 localPos, Vector3 localScale, Material material, bool keepCollider = false)
        {
            GameObject go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = localScale;
            Renderer renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = material;
            Collider collider = go.GetComponent<Collider>();
            if (collider != null && !keepCollider) UnityEngine.Object.Destroy(collider);
            return go;
        }

        public static void SetupWorld()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = Hex("#5A6B88");
            RenderSettings.fog = true;
            RenderSettings.fogColor = Sky;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogStartDistance = 28f;
            RenderSettings.fogEndDistance = 95f;
            if (Camera.main != null) Camera.main.backgroundColor = Sky;

            var lightGo = new GameObject("Moonlight");
            Light light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Hex("#FFE0B2");
            light.intensity = 1.15f;
            lightGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
        }

        public static GameObject CreatePlayer()
        {
            var root = new GameObject("Courier");
            var body = new GameObject("Body");
            body.transform.SetParent(root.transform, false);

            Material jacket = Mat(Jacket);
            Material skin = Mat(Skin);
            Material dark = Mat(Dark);
            Material scarfMat = Mat(Scarf);
            Material warm = Mat(Warm, 0.1f, 0.5f);

            Primitive(PrimitiveType.Capsule, "Torso", body.transform, new Vector3(0f, 0.95f, 0f), new Vector3(0.62f, 0.55f, 0.42f), jacket);
            Primitive(PrimitiveType.Sphere, "Head", body.transform, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.42f, skin);
            Primitive(PrimitiveType.Cylinder, "Cap", body.transform, new Vector3(0f, 1.82f, 0f), new Vector3(0.46f, 0.08f, 0.46f), warm);
            Primitive(PrimitiveType.Cube, "CapBrim", body.transform, new Vector3(0f, 1.78f, 0.28f), new Vector3(0.42f, 0.05f, 0.3f), warm);
            Primitive(PrimitiveType.Cube, "Pack", body.transform, new Vector3(0f, 1.05f, -0.34f), new Vector3(0.5f, 0.62f, 0.28f), warm);
            Primitive(PrimitiveType.Cube, "PackLid", body.transform, new Vector3(0f, 1.36f, -0.34f), new Vector3(0.54f, 0.06f, 0.32f), jacket);

            Transform armL = Primitive(PrimitiveType.Capsule, "ArmL", body.transform, new Vector3(-0.42f, 1.05f, 0f), new Vector3(0.18f, 0.4f, 0.18f), jacket).transform;
            Transform armR = Primitive(PrimitiveType.Capsule, "ArmR", body.transform, new Vector3(0.42f, 1.05f, 0f), new Vector3(0.18f, 0.4f, 0.18f), jacket).transform;
            Transform legL = Primitive(PrimitiveType.Capsule, "LegL", body.transform, new Vector3(-0.2f, 0.38f, 0f), new Vector3(0.2f, 0.4f, 0.2f), dark).transform;
            Transform legR = Primitive(PrimitiveType.Capsule, "LegR", body.transform, new Vector3(0.2f, 0.38f, 0f), new Vector3(0.2f, 0.4f, 0.2f), dark).transform;
            Primitive(PrimitiveType.Cube, "Scarf", body.transform, new Vector3(0f, 1.45f, 0.2f), new Vector3(0.5f, 0.12f, 0.12f), scarfMat);
            Transform tail = Primitive(PrimitiveType.Cube, "ScarfTail", body.transform, new Vector3(0.22f, 1.3f, 0.42f), new Vector3(0.12f, 0.1f, 0.55f), scarfMat).transform;

            CourierVisual visual = body.AddComponent<CourierVisual>();
            visual.ArmL = armL;
            visual.ArmR = armR;
            visual.LegL = legL;
            visual.LegR = legR;
            visual.ScarfTail = tail;
            visual.BodyRoot = body.transform;
            return root;
        }

        public static GameObject CreateSegment(Vector3 position)
        {
            var segment = new GameObject("Segment");
            segment.transform.position = position;

            Material roof = Mat(Roof);
            Material edge = Mat(RoofEdge);
            Material stripe = Mat(Stripe, 0f, 0.2f);
            Material dark = Mat(Dark);
            Material windowMat = Mat(Window, 0f, 0.6f);

            Primitive(PrimitiveType.Cube, "Floor", segment.transform, new Vector3(0f, -0.25f, 0f), new Vector3(7.2f, 0.5f, 12f), roof);
            for (int i = -1; i <= 1; i++)
                Primitive(PrimitiveType.Cube, "Lane", segment.transform, new Vector3(i * 2.2f, 0.01f, 0f), new Vector3(0.14f, 0.02f, 12f), stripe);
            Primitive(PrimitiveType.Cube, "EdgeL", segment.transform, new Vector3(-3.7f, 0.25f, 0f), new Vector3(0.3f, 0.6f, 12f), edge);
            Primitive(PrimitiveType.Cube, "EdgeR", segment.transform, new Vector3(3.7f, 0.25f, 0f), new Vector3(0.3f, 0.6f, 12f), edge);

            for (int i = 0; i < 3; i++)
            {
                float x = (i - 1) * 6f + Random.Range(-1f, 1f);
                float height = Random.Range(5f, 11f);
                float y = -4f + height * 0.5f;
                float z = Random.Range(-4f, 4f);
                Primitive(PrimitiveType.Cube, "Building", segment.transform, new Vector3(x, y, z), new Vector3(4f, height, 4f), dark);
                for (int w = 0; w < 6; w++)
                {
                    float wx = x + Random.Range(-1.3f, 1.3f);
                    float wy = y - height * 0.35f + w * height * 0.12f;
                    Primitive(PrimitiveType.Cube, "Window", segment.transform, new Vector3(wx, wy, z + 2.02f), new Vector3(0.32f, 0.2f, 0.04f), windowMat);
                }
            }

            var dynamicRoot = new GameObject("Dynamic");
            dynamicRoot.transform.SetParent(segment.transform, false);
            return segment;
        }

        public static GameObject CreateObstacle(ObstacleKind kind, Transform parent, Vector3 localPos)
        {
            var go = new GameObject("Obstacle_" + kind);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;

            Material wood = Mat(Hex("#8A5A44"));
            Material metal = Mat(Hex("#9FB3C8"), 0.3f, 0.5f);
            Material cloth = Mat(Hex("#F0E2C8"));

            switch (kind)
            {
                case ObstacleKind.LowBar:
                    Primitive(PrimitiveType.Cube, "Bar", go.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.7f, 0.9f, 0.35f), wood);
                    break;
                case ObstacleKind.HighBar:
                    Primitive(PrimitiveType.Cube, "Top", go.transform, new Vector3(0f, 1.85f, 0f), new Vector3(1.9f, 0.5f, 0.35f), metal);
                    Primitive(PrimitiveType.Cube, "PostL", go.transform, new Vector3(-0.9f, 1f, 0f), new Vector3(0.15f, 2f, 0.2f), metal);
                    Primitive(PrimitiveType.Cube, "PostR", go.transform, new Vector3(0.9f, 1f, 0f), new Vector3(0.15f, 2f, 0.2f), metal);
                    break;
                case ObstacleKind.WaterTower:
                    Primitive(PrimitiveType.Cylinder, "Tank", go.transform, new Vector3(0f, 2f, 0f), new Vector3(1.2f, 0.7f, 1.2f), metal);
                    for (int i = 0; i < 4; i++)
                    {
                        float angle = Mathf.PI * 0.5f * i;
                        Primitive(PrimitiveType.Cylinder, "Leg", go.transform,
                            new Vector3(Mathf.Cos(angle) * 0.45f, 0.9f, Mathf.Sin(angle) * 0.45f),
                            new Vector3(0.1f, 0.9f, 0.1f), wood);
                    }
                    break;
                case ObstacleKind.Clothesline:
                    Primitive(PrimitiveType.Cylinder, "PoleL", go.transform, new Vector3(-0.85f, 1.2f, 0f), new Vector3(0.08f, 1.2f, 0.08f), wood);
                    Primitive(PrimitiveType.Cylinder, "PoleR", go.transform, new Vector3(0.85f, 1.2f, 0f), new Vector3(0.08f, 1.2f, 0.08f), wood);
                    Primitive(PrimitiveType.Cube, "Line", go.transform, new Vector3(0f, 2.2f, 0f), new Vector3(1.8f, 0.04f, 0.04f), metal);
                    Primitive(PrimitiveType.Cube, "Sheet", go.transform, new Vector3(0f, 1.7f, 0f), new Vector3(1.2f, 0.9f, 0.05f), cloth);
                    break;
            }
            return go;
        }

        public static GameObject CreateCoin(Transform parent, Vector3 localPos)
        {
            GameObject coin = Primitive(PrimitiveType.Cylinder, "Tip", parent, localPos,
                new Vector3(0.42f, 0.05f, 0.42f), Mat(Gold, 0.5f, 0.7f));
            coin.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            return coin;
        }

        public static GameObject CreateShield(Transform parent, Vector3 localPos)
        {
            var go = new GameObject("Shield");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            Primitive(PrimitiveType.Sphere, "Orb", go.transform, Vector3.zero, Vector3.one * 0.55f, Mat(Cyan, 0.2f, 0.8f));
            Primitive(PrimitiveType.Cube, "Box", go.transform, Vector3.zero, Vector3.one * 0.4f, Mat(Warm, 0.2f, 0.6f));
            return go;
        }

        public static GameObject CreateMagnet(Transform parent, Vector3 localPos)
        {
            var go = new GameObject("Magnet");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            Material metal = Mat(Hex("#E94F64"), 0.4f, 0.65f);
            Material tip = Mat(Hex("#E8E8E8"), 0.2f, 0.5f);
            Primitive(PrimitiveType.Cylinder, "Core", go.transform, Vector3.zero, new Vector3(0.42f, 0.45f, 0.42f), metal);
            Primitive(PrimitiveType.Cube, "Left", go.transform, new Vector3(-0.22f, -0.22f, 0f), new Vector3(0.16f, 0.4f, 0.32f), tip);
            Primitive(PrimitiveType.Cube, "Right", go.transform, new Vector3(0.22f, -0.22f, 0f), new Vector3(0.16f, 0.4f, 0.32f), tip);
            return go;
        }
    }

    public class CourierVisual : MonoBehaviour
    {
        public Transform ArmL, ArmR, LegL, LegR, ScarfTail, BodyRoot;
        public bool Sliding;
        public float SpeedFactor = 1f;

        float t;

        void Update()
        {
            t += Time.deltaTime * (8f + SpeedFactor * 3f);
            if (Sliding)
            {
                BodyRoot.localScale = Vector3.Lerp(BodyRoot.localScale, new Vector3(1f, 0.45f, 1f), Time.deltaTime * 14f);
                ArmL.localRotation = Quaternion.Euler(-70f, 0f, 0f);
                ArmR.localRotation = Quaternion.Euler(-70f, 0f, 0f);
                LegL.localRotation = Quaternion.Euler(20f, 0f, 0f);
                LegR.localRotation = Quaternion.Euler(20f, 0f, 0f);
            }
            else
            {
                BodyRoot.localScale = Vector3.Lerp(BodyRoot.localScale, Vector3.one, Time.deltaTime * 14f);
                float swing = Mathf.Sin(t) * 35f;
                ArmL.localRotation = Quaternion.Euler(swing, 0f, 0f);
                ArmR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
                LegL.localRotation = Quaternion.Euler(-swing, 0f, 0f);
                LegR.localRotation = Quaternion.Euler(swing, 0f, 0f);
                BodyRoot.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(t)) * 0.06f, 0f);
            }
            if (ScarfTail != null)
                ScarfTail.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 0.7f) * 18f, Mathf.Sin(t * 1.1f) * 12f);
        }
    }
}
