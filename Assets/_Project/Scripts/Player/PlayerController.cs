using System;
using UnityEngine;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.World;

namespace Kornaaa.Player
{
    /// <summary>
    /// 3 şeritli hareket, araba üstüne çıkma, zıplama/eğilme/hızlı iniş,
    /// Halı uçuşu, 4 karakter özel yeteneği, güçlendirici/simit toplama, tökezleme ve eğitim entegrasyonu.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Referanslar")]
        [SerializeField] private GameManager gameManager;
        [SerializeField] private SwipeInputReader inputReader;
        [SerializeField] private PowerUpManager powerUpManager;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private ChaserController chaserController;
        [SerializeField] private OnboardingController onboardingController;
        [SerializeField] private Transform visualRoot;

        [Header("Başlatma Modu")]
        [Tooltip("Ana Menü kullanılıyorsa false yap (yalnızca OYNA butonuyla başlar).")]
        [SerializeField] private bool allowTapToStartWhenReady = false;

        [Header("Şerit Ayarları")]
        [SerializeField] private float laneWidth = 2.5f;
        [SerializeField] private float laneSwitchSpeed = 19f;

        [Header("Zıplama, Rampa ve Yerçekimi")]
        [SerializeField] private float jumpForce = 12.2f;
        [SerializeField] private float gravity = -32f;
        [SerializeField] private float fallGravityMultiplier = 1.35f;
        [SerializeField] private float fastFallSpeed = -35f;
        [SerializeField] private float coyoteTime = 0.09f;
        [SerializeField] private float jumpBufferTime = 0.14f;
        [SerializeField] private float flightVerticalSmoothSpeed = 9f;

        [Header("Eğilme / Yuvarlanma")]
        [SerializeField] private float standingHeight = 1.8f;
        [SerializeField] private float slidingHeight = 0.8f;
        [SerializeField] private float slideDuration = 0.65f;
        [SerializeField] private LayerMask obstacleLayers = ~0;

        public event Action OnSideBump;

        public int CurrentLane => _currentLane;
        public float LastDodgeActionTime { get; private set; } = -10f;
        public bool IsSliding => _isSliding;
        public bool IsFlying => (powerUpManager != null && powerUpManager.IsCarpetActive) ||
                                (abilityController != null && abilityController.IsWingGliding);

        private CharacterController _controller;
        private int _currentLane;
        private int _previousLane;
        private float _verticalVelocity;
        private float _coyoteTimer;
        private float _jumpBufferTimer;
        private bool _wasGrounded;

        private bool _isSliding;
        private bool _slideQueuedOnLand;
        private float _slideTimer;

        private Vector3 _initialVisualScale = Vector3.one;
        private Vector3 _initialVisualLocalPos = new Vector3(0f, 0.9f, 0f);
        private float _lastSideBumpTime = -10f;
        private readonly RaycastHit[] _ceilingHits = new RaycastHit[4];

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            _controller.slopeLimit = 50f;
            _controller.stepOffset = 0.45f;

            if (visualRoot != null)
            {
                _initialVisualScale = visualRoot.localScale;
                _initialVisualLocalPos = visualRoot.localPosition;
            }

            ApplyStandingDimensions();
        }

        private void OnEnable()
        {
            if (inputReader != null)
            {
                inputReader.OnSwipe += HandleSwipe;
                inputReader.OnTap += HandleTap;
                inputReader.OnRestartRequested += HandleRestartRequested;
            }

            if (gameManager != null) gameManager.OnRunReset += ResetPlayer;
        }

        private void OnDisable()
        {
            if (inputReader != null)
            {
                inputReader.OnSwipe -= HandleSwipe;
                inputReader.OnTap -= HandleTap;
                inputReader.OnRestartRequested -= HandleRestartRequested;
            }

            if (gameManager != null) gameManager.OnRunReset -= ResetPlayer;
        }

        private void Update()
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing) return;

            float dt = Time.deltaTime;
            UpdateTimers(dt);
            UpdateSlideState(dt);
            MoveCharacter(dt);
        }

        public void ResetPlayer()
        {
            _currentLane = 0;
            _previousLane = 0;
            _verticalVelocity = 0f;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
            _wasGrounded = true;
            _isSliding = false;
            _slideQueuedOnLand = false;
            _slideTimer = 0f;
            LastDodgeActionTime = -10f;

            ApplyStandingDimensions();

            _controller.enabled = false;
            transform.position = new Vector3(0f, 0.05f, 0f);
            _controller.enabled = true;
        }

        public void ShiftPosition(Vector3 delta)
        {
            _controller.enabled = false;
            transform.position += delta;
            _controller.enabled = true;
        }

        private void HandleTap()
        {
            if (allowTapToStartWhenReady && gameManager != null && gameManager.CurrentState == GameState.Ready)
                gameManager.StartRun();
        }

        private void HandleRestartRequested()
        {
            if (gameManager != null && gameManager.CurrentState == GameState.GameOver)
                gameManager.RestartRun();
        }

        private void HandleSwipe(SwipeDirection direction)
        {
            if (gameManager == null) return;
            if (allowTapToStartWhenReady && gameManager.CurrentState == GameState.Ready) gameManager.StartRun();
            if (gameManager.CurrentState != GameState.Playing) return;

            if (onboardingController != null)
                onboardingController.NotifyPlayerSwipe(direction);

            switch (direction)
            {
                case SwipeDirection.Left:
                    ChangeLane(-1);
                    break;
                case SwipeDirection.Right:
                    ChangeLane(1);
                    break;
                case SwipeDirection.Up:
                    if (!IsFlying)
                    {
                        _jumpBufferTimer = jumpBufferTime;
                        LastDodgeActionTime = Time.time;
                    }
                    break;
                case SwipeDirection.Down:
                    if (!IsFlying)
                    {
                        TriggerSlideOrFastFall();
                        LastDodgeActionTime = Time.time;
                    }
                    break;
            }
        }

        private void ChangeLane(int delta)
        {
            int nextLane = Mathf.Clamp(_currentLane + delta, -1, 1);
            if (nextLane == _currentLane) return;

            _previousLane = _currentLane;
            _currentLane = nextLane;
            LastDodgeActionTime = Time.time;
        }

        private void TriggerSlideOrFastFall()
        {
            if (_controller.isGrounded)
            {
                StartSlide();
            }
            else
            {
                _verticalVelocity = Mathf.Min(_verticalVelocity, fastFallSpeed);
                _slideQueuedOnLand = true;
            }
        }

        private void StartSlide()
        {
            _isSliding = true;
            _slideTimer = slideDuration;
            _slideQueuedOnLand = false;
            ApplySlidingDimensions();
        }

        private void EndSlide()
        {
            _isSliding = false;
            _slideTimer = 0f;
            ApplyStandingDimensions();
        }

        private void UpdateTimers(float dt)
        {
            bool grounded = _controller.isGrounded;
            if (grounded && !_wasGrounded)
            {
                abilityController?.NotifyPlayerLanded();
            }

            _wasGrounded = grounded;

            if (grounded) _coyoteTimer = coyoteTime;
            else _coyoteTimer -= dt;

            if (_jumpBufferTimer > 0f) _jumpBufferTimer -= dt;
        }

        private void UpdateSlideState(float dt)
        {
            if (!_isSliding) return;
            if (IsFlying)
            {
                EndSlide();
                return;
            }

            _slideTimer -= dt;
            if (_slideTimer <= 0f && !HasCeilingOverhead()) EndSlide();
        }

        private void MoveCharacter(float dt)
        {
            float moveY;

            if (IsFlying)
            {
                if (_isSliding) EndSlide();

                float targetY = powerUpManager != null && powerUpManager.IsCarpetActive
                    ? powerUpManager.FlightTargetHeight
                    : (abilityController != null ? abilityController.GlideTargetHeight : 2.65f);

                float nextY = Mathf.Lerp(transform.position.y, targetY, flightVerticalSmoothSpeed * dt);
                moveY = nextY - transform.position.y;
                _verticalVelocity = 0f;
            }
            else
            {
                if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && !HasCeilingOverhead())
                {
                    if (_isSliding) EndSlide();
                    float jumpMult = abilityController != null ? abilityController.JumpForceMultiplier : 1f;
                    _verticalVelocity = jumpForce * jumpMult;
                    _jumpBufferTimer = 0f;
                    _coyoteTimer = 0f;
                    _slideQueuedOnLand = false;
                }

                if (_controller.isGrounded && _verticalVelocity < 0f)
                {
                    _verticalVelocity = -2f;
                    if (_slideQueuedOnLand) StartSlide();
                }
                else
                {
                    float currentGravity = _verticalVelocity < 0f ? gravity * fallGravityMultiplier : gravity;
                    _verticalVelocity += currentGravity * dt;
                }

                moveY = _verticalVelocity * dt;
            }

            float targetX = _currentLane * laneWidth;
            float currentX = transform.position.x;
            float nextX = Mathf.MoveTowards(currentX, targetX, laneSwitchSpeed * dt);
            float moveX = nextX - currentX;
            float moveZ = gameManager.CurrentSpeed * dt;

            _controller.Move(new Vector3(moveX, moveY, moveZ));

            // Güvenlik ağı: ilk karede fizik senkronizasyonu gecikse bile yolun altına düşmeyi önle
            if (!IsFlying && transform.position.y < -0.5f)
            {
                _controller.enabled = false;
                Vector3 p = transform.position;
                p.y = 0.05f;
                transform.position = p;
                _controller.enabled = true;
                _verticalVelocity = 0f;
            }
        }

        private bool HasCeilingOverhead()
        {
            Vector3 origin = transform.position + Vector3.up * (slidingHeight * 0.5f);
            float checkDistance = (standingHeight - slidingHeight) + 0.15f;
            int hitCount = Physics.SphereCastNonAlloc(
                origin,
                _controller.radius * 0.85f,
                Vector3.up,
                _ceilingHits,
                checkDistance,
                obstacleLayers,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < hitCount; i++)
            {
                Collider col = _ceilingHits[i].collider;
                if (col != null && !col.transform.IsChildOf(transform)) return true;
            }

            return false;
        }

        private void ApplyStandingDimensions()
        {
            _controller.height = standingHeight;
            _controller.center = new Vector3(0f, standingHeight * 0.5f, 0f);

            if (visualRoot != null)
            {
                visualRoot.localScale = _initialVisualScale;
                visualRoot.localPosition = _initialVisualLocalPos;
            }
        }

        private void ApplySlidingDimensions()
        {
            _controller.height = slidingHeight;
            _controller.center = new Vector3(0f, slidingHeight * 0.5f, 0f);

            if (visualRoot != null)
            {
                float ratio = slidingHeight / standingHeight;
                visualRoot.localScale = new Vector3(
                    _initialVisualScale.x * 1.1f,
                    _initialVisualScale.y * ratio,
                    _initialVisualScale.z * 1.1f);
                visualRoot.localPosition = new Vector3(
                    _initialVisualLocalPos.x,
                    _initialVisualLocalPos.y * ratio,
                    _initialVisualLocalPos.z);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing) return;
            if (!other.TryGetComponent<CollectibleItem>(out CollectibleItem item)) return;
            if (!item.TryCollect()) return;

            if (item.ItemType == CollectibleType.Simit)
                gameManager.AddSimit(1);
            else if (powerUpManager != null)
                powerUpManager.ActivatePowerUp(item.ItemType);
        }

        private void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (gameManager == null || gameManager.CurrentState != GameState.Playing) return;

            SimpleObstacle obstacle = hit.collider.GetComponentInParent<SimpleObstacle>();
            if (obstacle == null || obstacle.IsTemporarilyDisabled) return;

            if (hit.normal.y > 0.55f) return;

            // Necmi kanat süzülüşü veya Eğitim ölümsüzlüğü veya Çay/Halı koruması
            if ((onboardingController != null && onboardingController.IsOnboardingActive) ||
                (powerUpManager != null && powerUpManager.IsInvulnerable) ||
                (abilityController != null && abilityController.IsWingGliding))
            {
                obstacle.SetTemporarilyDisabled();
                return;
            }

            // Hırt Kadir'in Mahalle Dalışı: hafif/orta engelleri devirip simit kazanır!
            if (abilityController != null && abilityController.TrySmashObstacle(obstacle))
            {
                return;
            }

            if (Mathf.Abs(hit.normal.x) > 0.55f && hit.normal.y < 0.45f)
            {
                if (Time.time - _lastSideBumpTime > 0.35f)
                {
                    _lastSideBumpTime = Time.time;
                    _currentLane = _previousLane;
                    OnSideBump?.Invoke();

                    if (chaserController != null && chaserController.RegisterStumble())
                    {
                        if (powerUpManager == null || !powerUpManager.TryAbsorbCrash())
                            gameManager.TriggerGameOver();
                    }
                }

                return;
            }

            if (hit.normal.z < -0.65f && hit.normal.y < 0.45f)
            {
                if (powerUpManager != null && powerUpManager.TryAbsorbCrash())
                {
                    obstacle.SetTemporarilyDisabled();
                    return;
                }

                gameManager.TriggerGameOver();
            }
        }
    }
}
