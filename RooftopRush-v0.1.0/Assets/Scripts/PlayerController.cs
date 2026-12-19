using UnityEngine;

namespace RooftopRush
{
    public class PlayerController : MonoBehaviour
    {
        public static PlayerController Instance { get; private set; }

        public const float LaneWidth = 2.2f;
        public int Lane = 1;
        public bool HasShield;
        public bool Sliding { get { return sliding; } }
        public float FootY { get { return transform.position.y; } }
        public float TopY { get { return transform.position.y + (sliding ? 0.55f : 1.75f); } }

        GameObject visual;
        CourierVisual courier;
        Renderer[] renderers;
        Vector2 touchStart;
        bool touchActive;
        bool jumping;
        bool sliding;
        float jumpVelocity;
        float jumpHeight;
        float slideTimer;
        float invulnerableTimer;

        void Awake()
        {
            Instance = this;
            visual = ProceduralArt.CreatePlayer();
            visual.transform.SetParent(transform, false);
            courier = visual.GetComponent<CourierVisual>();
            renderers = visual.GetComponentsInChildren<Renderer>();
        }

        public void ResetRun()
        {
            Lane = 1;
            HasShield = false;
            jumping = false;
            sliding = false;
            jumpHeight = 0f;
            slideTimer = 0f;
            invulnerableTimer = 0f;
            transform.position = new Vector3(0f, 0f, 0f);
        }

        public void MoveLane(int direction)
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameManager.GameState.Running) return;
            int next = Mathf.Clamp(Lane + direction, 0, 2);
            if (next == Lane) return;
            Lane = next;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySwipe();
        }

        public void Jump()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameManager.GameState.Running) return;
            if (jumping || sliding) return;
            jumping = true;
            jumpVelocity = 8.2f;
            jumpHeight = 0f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJump();
        }

        public void Slide()
        {
            if (GameManager.Instance == null || GameManager.Instance.State != GameManager.GameState.Running) return;
            if (jumping) return;
            sliding = true;
            slideTimer = 0.75f;
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySlide();
        }

        public void Hit()
        {
            if (invulnerableTimer > 0f) return;
            if (HasShield)
            {
                HasShield = false;
                invulnerableTimer = 1.2f;
                CameraRig.Shake(0.28f);
                if (AudioManager.Instance != null) AudioManager.Instance.PlayShieldBreak();
                return;
            }
            CameraRig.Shake(0.7f);
            if (GameManager.Instance != null) GameManager.Instance.BreakCombo();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
            GameManager.Instance.GameOver();
        }

        public void GiveShield()
        {
            HasShield = true;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayShield();
        }

        void Update()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null) return;
            HandleInput();

            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, (Lane - 1) * LaneWidth, Time.deltaTime * 14f);

            if (jumping)
            {
                jumpVelocity -= 22f * Time.deltaTime;
                jumpHeight += jumpVelocity * Time.deltaTime;
                if (jumpHeight <= 0f) { jumpHeight = 0f; jumping = false; }
                position.y = jumpHeight;
            }
            else position.y = 0f;

            if (sliding)
            {
                slideTimer -= Time.deltaTime;
                if (slideTimer <= 0f) sliding = false;
            }
            transform.position = position;

            courier.Sliding = sliding;
            courier.SpeedFactor = gm.SpeedFactor;

            if (invulnerableTimer > 0f)
            {
                invulnerableTimer -= Time.deltaTime;
                bool visible = Mathf.FloorToInt(invulnerableTimer * 12f) % 2 == 0;
                for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = visible;
            }
            else
            {
                for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = true;
            }
        }

        void HandleInput()
        {
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Began)
                {
                    touchActive = true;
                    touchStart = touch.position;
                }
                else if (touch.phase == TouchPhase.Ended && touchActive)
                {
                    touchActive = false;
                    Vector2 delta = touch.position - touchStart;
                    if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                    {
                        if (Mathf.Abs(delta.x) > 40f) MoveLane(delta.x > 0f ? 1 : -1);
                    }
                    else if (Mathf.Abs(delta.y) > 40f)
                    {
                        if (touch.position.y > touchStart.y) Jump(); else Slide();
                    }
                }
            }

            if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow)) MoveLane(-1);
            if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow)) MoveLane(1);
            if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)) Jump();
            if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow)) Slide();
        }
    }
}
