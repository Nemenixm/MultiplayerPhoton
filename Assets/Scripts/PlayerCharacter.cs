using UnityEngine;

namespace ReactorDuo
{
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerCharacter : MonoBehaviour
    {
        [Header("Movimiento")]
        [SerializeField] private float moveSpeed = 5.5f;
        [SerializeField] private float jumpSpeed = 11.7f;

        public int PlayerIndex { get; private set; } = -1;
        public bool AcceptsLocalInput { get; private set; }
        public Vector2 SpawnPosition { get; private set; }

        private Rigidbody2D body;
        private BoxCollider2D hitbox;
        private Transform visualRoot;
        private SpriteRenderer head;
        private SpriteRenderer chest;
        private SpriteRenderer eyes;
        private float horizontal;
        private bool jumpQueued;
        private float facing = 1;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            hitbox = GetComponent<BoxCollider2D>();
            body.gravityScale = 2.8f;
            body.freezeRotation = true;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            hitbox.size = new Vector2(0.68f, 1.06f);
            hitbox.offset = Vector2.zero;
            BuildAppearance();
        }

        private void BuildAppearance()
        {
            if (visualRoot != null) return;
            visualRoot = new GameObject("RobotGraphics").transform;
            visualRoot.SetParent(transform, false);
            Art2D.Disc("Sombra", visualRoot, new Vector2(0, -0.53f), new Vector2(0.8f, 0.13f), Art2D.RGB(8, 10, 28, 170), 8);
            Art2D.Rect("Pierna izquierda", visualRoot, new Vector2(-0.18f, -0.4f), new Vector2(0.19f, 0.28f), Art2D.RGB(30, 42, 67), 13);
            Art2D.Rect("Pierna derecha", visualRoot, new Vector2(0.18f, -0.4f), new Vector2(0.19f, 0.28f), Art2D.RGB(30, 42, 67), 13);
            Art2D.Rect("Brazo izquierdo", visualRoot, new Vector2(-0.39f, -0.05f), new Vector2(0.2f, 0.42f), Art2D.RGB(30, 42, 67), 14);
            Art2D.Rect("Brazo derecho", visualRoot, new Vector2(0.39f, -0.05f), new Vector2(0.2f, 0.42f), Art2D.RGB(30, 42, 67), 14);
            chest = Art2D.Rect("Cuerpo", visualRoot, new Vector2(0, -0.11f), new Vector2(0.64f, 0.62f), Color.white, 15).GetComponent<SpriteRenderer>();
            Art2D.Rect("Panel", visualRoot, new Vector2(0, -0.10f), new Vector2(0.37f, 0.29f), Art2D.RGB(16, 33, 57), 16);
            head = Art2D.Rect("Cabeza", visualRoot, new Vector2(0, 0.34f), new Vector2(0.72f, 0.42f), Color.white, 17).GetComponent<SpriteRenderer>();
            eyes = Art2D.Rect("Visor", visualRoot, new Vector2(0, 0.35f), new Vector2(0.46f, 0.16f), Art2D.RGB(11, 27, 53), 18).GetComponent<SpriteRenderer>();
            Art2D.Rect("Antena", visualRoot, new Vector2(0, 0.61f), new Vector2(0.07f, 0.2f), Art2D.RGB(218, 236, 255), 17);
            Art2D.Disc("Antena luz", visualRoot, new Vector2(0, 0.71f), new Vector2(0.16f, 0.16f), Art2D.RGB(255, 223, 105), 19);
        }

        
        public void Configure(int index, bool isControlledHere, Vector2 initialPosition)
        {
            PlayerIndex = index;
            SpawnPosition = initialPosition;
            transform.position = initialPosition;
            SetLocalControl(isControlledHere);
            name = index == 1 ? "Jugador 1 - Turquesa" : "Jugador 2 - Coral";
            Color primary = index == 1 ? Art2D.RGB(56, 225, 215) : Art2D.RGB(255, 123, 135);
            head.color = primary;
            chest.color = primary;
            eyes.color = index == 1 ? Art2D.RGB(13, 67, 84) : Art2D.RGB(91, 35, 69);
        }

        public void SetLocalControl(bool enabled)
        {
            AcceptsLocalInput = enabled;
            horizontal = 0;
            jumpQueued = false;
            if (body == null) body = GetComponent<Rigidbody2D>();
            body.bodyType = enabled ? RigidbodyType2D.Dynamic : RigidbodyType2D.Kinematic;
            body.velocity = Vector2.zero;
            body.angularVelocity = 0;
        }

        public void TeleportToSpawn()
        {
            if (body == null) return;
            body.position = SpawnPosition;
            body.velocity = Vector2.zero;
            transform.position = SpawnPosition;
        }

        private void Update()
        {
            if (!AcceptsLocalInput) return;
            KeyCode left = PlayerIndex == 1 ? KeyCode.A : KeyCode.LeftArrow;
            KeyCode right = PlayerIndex == 1 ? KeyCode.D : KeyCode.RightArrow;
            KeyCode jump = PlayerIndex == 1 ? KeyCode.W : KeyCode.UpArrow;
            horizontal = (Input.GetKey(right) ? 1f : 0f) - (Input.GetKey(left) ? 1f : 0f);
            if (Input.GetKeyDown(jump) && IsGrounded()) jumpQueued = true;
            bool interact = PlayerIndex == 1 ? Input.GetKeyDown(KeyCode.F)
                : (Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.Return));
            if (interact && GameDirector.Instance != null)
                GameDirector.Instance.RequestInteraction(this);
            if (horizontal != 0) facing = Mathf.Sign(horizontal);
        }

        private void FixedUpdate()
        {
            if (!AcceptsLocalInput) return;
            Vector2 speed = body.velocity;
            speed.x = horizontal * moveSpeed;
            if (jumpQueued)
            {
                speed.y = jumpSpeed;
                GameAudio.PlayJump();
                jumpQueued = false;
            }
            body.velocity = speed;
        }

        private void LateUpdate()
        {
            if (visualRoot == null) return;
            float running = Mathf.Abs(AcceptsLocalInput ? horizontal : body.velocity.x);
            float bounce = running > 0.2f && IsGrounded() ? Mathf.Sin(Time.time * 17f) * 0.035f : 0f;
            visualRoot.localPosition = new Vector3(0, bounce, 0);
            visualRoot.localScale = new Vector3(facing, 1, 1);
        }

        private bool IsGrounded()
        {
            Vector2 foot = (Vector2)transform.position + new Vector2(0, -0.56f);
            Collider2D[] surfaces = Physics2D.OverlapBoxAll(foot, new Vector2(0.5f, 0.12f), 0);
            foreach (Collider2D surface in surfaces)
                if (surface != hitbox && surface.GetComponent<PlatformSurface>() != null) return true;
            return false;
        }
    }
}
