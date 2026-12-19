using System.Collections.Generic;
using UnityEngine;

namespace RooftopRush
{
    public class TrackSpawner : MonoBehaviour
    {
        class ObstacleEntry
        {
            public GameObject go;
            public ObstacleKind kind;
            public float x;
            public float localZ;
            public bool resolved;
        }

        class PickupEntry
        {
            public GameObject go;
            public float x;
            public float y;
            public float localZ;
            public bool taken;
        }

        class SegmentData
        {
            public GameObject go;
            public Transform dynamicRoot;
            public readonly List<ObstacleEntry> obstacles = new List<ObstacleEntry>();
            public readonly List<PickupEntry> coins = new List<PickupEntry>();
            public PickupEntry shield;
            public PickupEntry magnet;
        }

        const int SegmentCount = 9;
        const float SegmentLength = 12f;

        public static TrackSpawner Instance { get; private set; }

        readonly List<SegmentData> segments = new List<SegmentData>();

        void Awake()
        {
            Instance = this;
            for (int i = 0; i < SegmentCount; i++)
            {
                var data = new SegmentData();
                data.go = ProceduralArt.CreateSegment(new Vector3(0f, 0f, i * SegmentLength));
                data.dynamicRoot = data.go.transform.Find("Dynamic");
                segments.Add(data);
                Regenerate(data, i < 2);
            }
        }

        void Regenerate(SegmentData segment, bool safe)
        {
            for (int i = segment.dynamicRoot.childCount - 1; i >= 0; i--)
                Destroy(segment.dynamicRoot.GetChild(i).gameObject);
            segment.obstacles.Clear();
            segment.coins.Clear();
            segment.shield = null;
            segment.magnet = null;
            if (safe) return;

            GameManager gm = GameManager.Instance;
            float difficulty = gm != null ? gm.SpeedFactor : 0f;
            int obstacleCount = Random.value < 0.25f + difficulty * 0.5f ? 2 : 1;

            var lanes = new List<int> { 0, 1, 2 };
            for (int i = lanes.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                int swap = lanes[i];
                lanes[i] = lanes[j];
                lanes[j] = swap;
            }

            for (int i = 0; i < obstacleCount; i++)
            {
                int lane = lanes[i];
                ObstacleKind kind = (ObstacleKind)Random.Range(0, 4);
                float x = (lane - 1) * PlayerController.LaneWidth;
                float z = Random.Range(-4f, 4f);
                GameObject go = ProceduralArt.CreateObstacle(kind, segment.dynamicRoot, new Vector3(x, 0f, z));
                segment.obstacles.Add(new ObstacleEntry { go = go, kind = kind, x = x, localZ = z });
            }

            int coinLane = lanes[obstacleCount];
            float coinX = (coinLane - 1) * PlayerController.LaneWidth;
            float coinY = Random.value < 0.3f ? 2.3f : 1f;
            for (int i = 0; i < 4; i++)
            {
                float z = -4.5f + i * 3f;
                GameObject go = ProceduralArt.CreateCoin(segment.dynamicRoot, new Vector3(coinX, coinY, z));
                segment.coins.Add(new PickupEntry { go = go, x = coinX, y = coinY, localZ = z });
            }

            float pickupZ = Random.Range(-3f, 3f);
            if (Random.value < 0.08f)
            {
                GameObject go = ProceduralArt.CreateShield(segment.dynamicRoot, new Vector3(coinX, 1.1f, pickupZ));
                segment.shield = new PickupEntry { go = go, x = coinX, y = 1.1f, localZ = pickupZ };
            }
            else if (Random.value < 0.09f)
            {
                GameObject go = ProceduralArt.CreateMagnet(segment.dynamicRoot, new Vector3(coinX, 1.1f, pickupZ));
                segment.magnet = new PickupEntry { go = go, x = coinX, y = 1.1f, localZ = pickupZ };
            }
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;

            if (gm.State == GameManager.GameState.Running)
            {
                float step = gm.Speed * Time.deltaTime;
                float maxZ = float.MinValue;
                for (int i = 0; i < segments.Count; i++)
                    maxZ = Mathf.Max(maxZ, segments[i].go.transform.position.z);

                for (int i = 0; i < segments.Count; i++)
                {
                    SegmentData segment = segments[i];
                    Vector3 p = segment.go.transform.position;
                    p.z -= step;
                    if (p.z < -SegmentLength * 1.5f)
                    {
                        p.z = maxZ + SegmentLength;
                        maxZ = p.z;
                        Regenerate(segment, false);
                    }
                    segment.go.transform.position = p;
                }
                CheckCollisions();
            }

            for (int i = 0; i < segments.Count; i++)
            {
                SegmentData segment = segments[i];
                for (int c = 0; c < segment.coins.Count; c++)
                {
                    if (segment.coins[c].go.activeSelf)
                        segment.coins[c].go.transform.Rotate(0f, 100f * Time.deltaTime, 0f);
                }
                if (segment.shield != null && segment.shield.go.activeSelf)
                    segment.shield.go.transform.Rotate(0f, 70f * Time.deltaTime, 0f);
                if (segment.magnet != null && segment.magnet.go.activeSelf)
                    segment.magnet.go.transform.Rotate(0f, 110f * Time.deltaTime, 0f);
            }
        }

        void CheckCollisions()
        {
            PlayerController player = PlayerController.Instance;
            if (player == null) return;
            float px = player.transform.position.x;
            float bottom = player.FootY + 0.05f;
            float top = player.TopY;
            bool magnet = GameManager.Instance.MagnetActive;

            for (int i = 0; i < segments.Count; i++)
            {
                SegmentData segment = segments[i];
                float baseZ = segment.go.transform.position.z;

                for (int o = 0; o < segment.obstacles.Count; o++)
                {
                    ObstacleEntry obstacle = segment.obstacles[o];
                    if (obstacle.resolved) continue;
                    float z = baseZ + obstacle.localZ;
                    if (z < -0.8f) { obstacle.resolved = true; continue; }
                    if (Mathf.Abs(z) > 0.7f || Mathf.Abs(obstacle.x - px) > 0.85f) continue;
                    if (Overlaps(obstacle.kind, bottom, top))
                    {
                        obstacle.resolved = true;
                        EffectsController.Burst(new Vector3(obstacle.x, 0.8f, z), ProceduralArt.Scarf, 12);
                        player.Hit();
                    }
                }

                for (int c = 0; c < segment.coins.Count; c++)
                {
                    PickupEntry coin = segment.coins[c];
                    if (coin.taken) continue;
                    float z = baseZ + coin.localZ;
                    if (z < -0.8f) { coin.taken = true; continue; }
                    bool laneMatch = Mathf.Abs(coin.x - px) < 0.7f;
                    bool inRange = magnet ? Mathf.Abs(z) < 4f : Mathf.Abs(z) < 0.7f;
                    if (!inRange || (!magnet && !laneMatch)) continue;
                    if (bottom - 0.3f <= coin.y && coin.y <= top + 0.3f)
                    {
                        coin.taken = true;
                        coin.go.SetActive(false);
                        Vector3 pos = segment.go.transform.position + new Vector3(coin.x, coin.y, coin.localZ);
                        EffectsController.Burst(pos, ProceduralArt.Gold, magnet ? 3 : 6);
                        GameManager.Instance.AddCoin();
                    }
                }

                PickupEntry shield = segment.shield;
                if (shield != null && !shield.taken)
                {
                    float z = baseZ + shield.localZ;
                    if (z < -0.8f) shield.taken = true;
                    else if (Mathf.Abs(z) < 0.7f && Mathf.Abs(shield.x - px) < 0.7f &&
                             bottom - 0.3f <= shield.y && shield.y <= top + 0.3f)
                    {
                        shield.taken = true;
                        shield.go.SetActive(false);
                        EffectsController.Burst(segment.go.transform.position + new Vector3(shield.x, shield.y, shield.localZ), ProceduralArt.Cyan, 10);
                        player.GiveShield();
                    }
                }

                PickupEntry magnetPickup = segment.magnet;
                if (magnetPickup != null && !magnetPickup.taken)
                {
                    float z = baseZ + magnetPickup.localZ;
                    if (z < -0.8f) magnetPickup.taken = true;
                    else if (Mathf.Abs(z) < 0.7f && Mathf.Abs(magnetPickup.x - px) < 0.7f &&
                             bottom - 0.3f <= magnetPickup.y && magnetPickup.y <= top + 0.3f)
                    {
                        magnetPickup.taken = true;
                        magnetPickup.go.SetActive(false);
                        EffectsController.Burst(segment.go.transform.position + new Vector3(magnetPickup.x, magnetPickup.y, magnetPickup.localZ), ProceduralArt.Hex("#E94F64"), 10);
                        GameManager.Instance.GiveMagnet();
                    }
                }
            }
        }

        static bool Overlaps(ObstacleKind kind, float bottom, float top)
        {
            switch (kind)
            {
                case ObstacleKind.LowBar: return bottom < 0.85f;
                case ObstacleKind.HighBar: return top > 1.45f;
                case ObstacleKind.Clothesline: return top > 1.25f;
                default: return true;
            }
        }

        public void ResetAll()
        {
            for (int i = 0; i < segments.Count; i++)
            {
                segments[i].go.transform.position = new Vector3(0f, 0f, i * SegmentLength);
                Regenerate(segments[i], i < 2);
            }
        }
    }
}
