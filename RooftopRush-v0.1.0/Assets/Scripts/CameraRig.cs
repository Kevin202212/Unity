using UnityEngine;

namespace RooftopRush
{
    public class CameraRig : MonoBehaviour
    {
        static CameraRig instance;

        Camera cameraComponent;
        float shake;
        readonly Vector3 basePosition = new Vector3(0f, 4.6f, -8.2f);

        void Awake()
        {
            instance = this;
            cameraComponent = Camera.main;
            if (cameraComponent == null)
            {
                var go = new GameObject("Main Camera");
                cameraComponent = go.AddComponent<Camera>();
                go.tag = "MainCamera";
            }
            cameraComponent.transform.position = basePosition;
            cameraComponent.transform.LookAt(new Vector3(0f, 1.1f, 5f));
            cameraComponent.fieldOfView = 62f;
            cameraComponent.clearFlags = CameraClearFlags.SolidColor;
            cameraComponent.backgroundColor = ProceduralArt.Sky;
        }

        public static void Shake(float amount)
        {
            if (instance != null) instance.shake = Mathf.Max(instance.shake, amount);
        }

        void LateUpdate()
        {
            PlayerController player = PlayerController.Instance;
            if (player == null) return;

            float laneOffset = player.transform.position.x * 0.25f;
            Vector3 target = basePosition + new Vector3(laneOffset, 0f, 0f);
            cameraComponent.transform.position = Vector3.Lerp(cameraComponent.transform.position, target, Time.deltaTime * 3f);
            cameraComponent.transform.LookAt(new Vector3(player.transform.position.x * 0.35f, 1.1f, 5f));

            GameManager gm = GameManager.Instance;
            float fov = 62f + (gm != null ? gm.SpeedFactor * 8f : 0f);
            cameraComponent.fieldOfView = Mathf.Lerp(cameraComponent.fieldOfView, fov, Time.deltaTime * 2f);

            if (shake > 0f)
            {
                shake = Mathf.Max(0f, shake - Time.deltaTime * 1.2f);
                cameraComponent.transform.position += Random.insideUnitSphere * shake;
            }
        }
    }
}
