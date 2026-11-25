 using UnityEngine;
 using UnityEngine.Animations;
#if ENABLE_INPUT_SYSTEM 
using UnityEngine.InputSystem;
#endif

/* Note: animations are called via the controller for both the character and capsule using animator null checks
 */

public static class GlobalVariables
{
    public static int player1Score = 0;
    public static int player2Score = 0;
}

namespace StarterAssets
{
    [RequireComponent(typeof(CharacterController))]
#if ENABLE_INPUT_SYSTEM 
    [RequireComponent(typeof(PlayerInput))]
#endif
    public class ThirdPersonController : MonoBehaviour
    {
        [Header("Player")]
        [Tooltip("Move speed of the character in m/s")]
        public float MoveSpeed = 2.0f;

        [Tooltip("Sprint speed of the character in m/s")]
        public float SprintSpeed = 5.335f;

        [Tooltip("How fast the character turns to face movement direction")]
        [Range(0.0f, 0.3f)]
        public float RotationSmoothTime = 0.12f;

        [Tooltip("Acceleration and deceleration")]
        public float SpeedChangeRate = 10.0f;

        public AudioClip LandingAudioClip;
        public AudioClip[] FootstepAudioClips;
        [Range(0, 1)] public float FootstepAudioVolume = 0.5f;

        [Space(10)]
        [Tooltip("The height the player can jump")]
        public float JumpHeight = 1.2f;

        [Tooltip("The character uses its own gravity value. The engine default is -9.81f")]
        public float Gravity = -15.0f;

        [Space(10)]
        [Tooltip("Time required to pass before being able to jump again. Set to 0f to instantly jump again")]
        public float JumpTimeout = 0.50f;

        [Tooltip("Can double jump")]
        public bool canDoubleJump = true;

        [Tooltip("Time required to pass before entering the fall state. Useful for walking down stairs")]
        public float FallTimeout = 0.15f;

        [Header("Player Grounded")]
        [Tooltip("If the character is grounded or not. Not part of the CharacterController built in grounded check")]
        public bool Grounded = true;

        [Tooltip("Useful for rough ground")]
        public float GroundedOffset = -0.14f;

        [Tooltip("The radius of the grounded check. Should match the radius of the CharacterController")]
        public float GroundedRadius = 0.28f;

        [Tooltip("What layers the character uses as ground")]
        public LayerMask GroundLayers;

        [Header("Cinemachine")]
        [Tooltip("The follow target set in the Cinemachine Virtual Camera that the camera will follow")]
        public GameObject CinemachineCameraTarget;

        [Tooltip("How far in degrees can you move the camera up")]
        public float TopClamp = 70.0f;

        [Tooltip("How far in degrees can you move the camera down")]
        public float BottomClamp = -30.0f;

        [Tooltip("Additional degress to override the camera. Useful for fine tuning camera position when locked")]
        public float CameraAngleOverride = 0.0f;

        [Tooltip("For locking the camera position on all axis")]
        public bool LockCameraPosition = false;

        public bool Targeting = false;

        public int playerHealth = 6;

        public GameObject deathPlane;
        public Vector3 startPos;
        private bool dodgeCooldown = false;
        public bool enemyClose = false;
        public int coins = 0;
        private int coinCheck = 0;
        public AudioSource coinAudio;
        public float volume = 5.0f;
        public bool playerHit = false;
        public GameObject enemyTarget;
        public int playerScore;
        private bool switchbool = true;
        private bool afterHit = true;
        private bool justHit = true;
        public GameObject otherPlayer;
        public ThirdPersonController otherPlayerScript;
        public int pineapples = 0;
        public int playerNum;

        // cinemachine
        private float _cinemachineTargetYaw;
        private float _cinemachineTargetPitch;

        // player
        private float _speed;
        private float _animationBlend;
        private float _targetRotation = 0.0f;
        private float _rotationVelocity;
        private float _verticalVelocity;
        private float _terminalVelocity = 53.0f;

        // timeout deltatime
        private float _jumpTimeoutDelta;
        private float _fallTimeoutDelta;

        // animation IDs
        private int _animIDSpeed;
        private int _animIDGrounded;
        private int _animIDJump;
        private int _animIDFreeFall;
        private int _animIDMotionSpeed;

#if ENABLE_INPUT_SYSTEM 
        private PlayerInput _playerInput;
#endif
        private Animator _animator;
        private CharacterController _controller;
        public StarterAssetsInputs _input;
        private GameObject _mainCamera;

        private const float _threshold = 0.01f;

        private bool _hasAnimator;

        private bool IsCurrentDeviceMouse
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                return _playerInput.currentControlScheme == "KeyboardMouse";
#else
				return false;
#endif
            }
        }


        private void Awake()
        {
            // get a reference to our main camera
            if (_mainCamera == null)
            {
                _mainCamera = gameObject.transform.GetChild(2).GetChild(0).gameObject;
                //_mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
            }
        }

        private void Start()
        {
            _cinemachineTargetYaw = CinemachineCameraTarget.transform.rotation.eulerAngles.y;
            
            _hasAnimator = TryGetComponent(out _animator);
            _controller = GetComponent<CharacterController>();
            _input = GetComponent<StarterAssetsInputs>();
#if ENABLE_INPUT_SYSTEM 
            _playerInput = GetComponent<PlayerInput>();
#else
			Debug.LogError( "Starter Assets package is missing dependencies. Please use Tools/Starter Assets/Reinstall Dependencies to fix it");
#endif
            startPos = transform.position;

            AssignAnimationIDs();

            // reset our timeouts on start
            _jumpTimeoutDelta = JumpTimeout;
            _fallTimeoutDelta = FallTimeout;
        }

        private void Update()
        {
            _hasAnimator = TryGetComponent(out _animator);

            JumpAndGravity();
            Invoke("GroundedCheck",.4f);
            Move();
            targeting();
            attack();
            IframeCheck();

            if (!enemyTarget.activeSelf)
            {
                enemyClose = false;
                _animator.SetBool("targetEnemy", false);
                _input.target = false;
            }
            if (playerHealth <= 0)
            {
                death();
            }
            if (!playerHit)
            {
                transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
            }
            if(coins % 5 == 0 && coins != coinCheck)
            {
                if(playerHealth < 6)
                {
                    playerHealth += 1;
                }
                coinCheck = coins;
            }
            if (playerScore < 0)
            {
                playerScore = 0;
            }
            if (playerNum == 1)
            {
                GlobalVariables.player1Score = playerScore;
            }
            else if (playerNum == 2)
            {
                GlobalVariables.player2Score = playerScore;
            }
        }

        private void LateUpdate()
        {
            CameraRotation();
        }

        private void AssignAnimationIDs()
        {
            _animIDSpeed = Animator.StringToHash("Speed");
            _animIDGrounded = Animator.StringToHash("Grounded");
            _animIDJump = Animator.StringToHash("Jump");
            _animIDFreeFall = Animator.StringToHash("FreeFall");
            _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        }

        private void GroundedCheck()
        {
            // set sphere position, with offset
            Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset,
                transform.position.z);
            Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers,
                QueryTriggerInteraction.Ignore);

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetBool(_animIDGrounded, Grounded);
            }
        }

        private void CameraRotation()
        {
            // if there is an input and camera position is not fixed
            if (_input.look.sqrMagnitude >= _threshold && !LockCameraPosition)
            {
                //Don't multiply mouse input by Time.deltaTime;
                float deltaTimeMultiplier = IsCurrentDeviceMouse ? 1.0f : Time.deltaTime;

                _cinemachineTargetYaw += _input.look.x * deltaTimeMultiplier;
                _cinemachineTargetPitch += _input.look.y * deltaTimeMultiplier;
            }

            // clamp our rotations so our values are limited 360 degrees
            _cinemachineTargetYaw = ClampAngle(_cinemachineTargetYaw, float.MinValue, float.MaxValue);
            _cinemachineTargetPitch = ClampAngle(_cinemachineTargetPitch, BottomClamp, TopClamp);

            // Cinemachine will follow this target
            CinemachineCameraTarget.transform.rotation = Quaternion.Euler(_cinemachineTargetPitch + CameraAngleOverride,
                _cinemachineTargetYaw, 0.0f);
        }

        private void Move()
        {
            // set target speed based on move speed, sprint speed and if sprint is pressed
            float targetSpeed = _input.sprint ? SprintSpeed : MoveSpeed;

            // a simplistic acceleration and deceleration designed to be easy to remove, replace, or iterate upon

            // note: Vector2's == operator uses approximation so is not floating point error prone, and is cheaper than magnitude
            // if there is no input, set the target speed to 0
            if (_input.move == Vector2.zero) targetSpeed = 0.0f;

            // a reference to the players current horizontal velocity
            float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;

            float speedOffset = 0.1f;
            float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;

            // accelerate or decelerate to target speed
            if (currentHorizontalSpeed < targetSpeed - speedOffset ||
                currentHorizontalSpeed > targetSpeed + speedOffset)
            {
                // creates curved result rather than a linear one giving a more organic speed change
                // note T in Lerp is clamped, so we don't need to clamp our speed
                _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude,
                    Time.deltaTime * SpeedChangeRate);

                // round speed to 3 decimal places
                _speed = Mathf.Round(_speed * 1000f) / 1000f;
            }
            else
            {
                _speed = targetSpeed;
            }

            _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);
            if (_animationBlend < 0.01f) _animationBlend = 0f;

            // normalise input direction
            Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;

            // note: Vector2's != operator uses approximation so is not floating point error prone, and is cheaper than magnitude
            // if there is a move input rotate player when the player is moving
            if (_input.move != Vector2.zero)
            {
                _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg +
                                  _mainCamera.transform.eulerAngles.y;
                float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity,
                    RotationSmoothTime);

                // rotate to face input direction relative to camera position
                transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);
            }


            Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;

            Vector3 moveVector = targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime;

            // move the player
            _controller.Move(moveVector);

            // update animator if using character
            if (_hasAnimator)
            {
                _animator.SetFloat(_animIDSpeed, _animationBlend);
                _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
            }

            dodging(moveVector);
        }

        private void JumpAndGravity()
        {
            if (Grounded)
            {
                // reset the fall timeout timer
                _fallTimeoutDelta = FallTimeout;

                // update animator if using character
                if (_hasAnimator)
                {
                    _animator.SetBool(_animIDJump, false);
                    _animator.SetBool(_animIDFreeFall, false);
                }

                // stop our velocity dropping infinitely when grounded
                if (_verticalVelocity < 0.0f)
                {
                    _verticalVelocity = -2f;
                }

                // Jump
                if (_input.jump && _jumpTimeoutDelta <= 0.0f)
                {
                    // the square root of H * -2 * G = how much velocity needed to reach desired height
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);

                    // update animator if using character
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDJump, true);
                        GetComponents<AudioSource>()[3].Play();
                    }
                    _input.jump = false;
                }

                // jump timeout
                if (_jumpTimeoutDelta >= 0.0f)
                {
                    _jumpTimeoutDelta -= Time.deltaTime;
                }
                
                canDoubleJump = true;
            }
            else
            {
                
                // reset the jump timeout timer
                _jumpTimeoutDelta = JumpTimeout;

                // fall timeout
                if (_fallTimeoutDelta >= 0.0f)
                {
                    _fallTimeoutDelta -= Time.deltaTime;
                }
                else
                {
                    // update animator if using character
                    if (_hasAnimator)
                    {
                        _animator.SetBool(_animIDFreeFall, true);
                    }
                }

                // if we are not grounded, do not jump
                //_input.jump = false;
                //Double Jump
                if (canDoubleJump && _input.jump && !Grounded)
                {
                    // the square root of H * -2 * G = how much velocity needed to reach desired height
                    _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                    transform.GetChild(3).GetChild(3).gameObject.SetActive(true);
                    Invoke("DjumpRefresh", .5f);

                    // update animator if using character
                    if (_hasAnimator)
                    {
                        //_animator.SetBool(_animIDJump, true);
                        GetComponents<AudioSource>()[2].Play();
                    }

                    canDoubleJump = false;
                }
                else
                {
                    _input.jump = false;
                }
            }

            // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
            if (_verticalVelocity < _terminalVelocity)
            {
                _verticalVelocity += Gravity * Time.deltaTime;
            }
        }

        private static float ClampAngle(float lfAngle, float lfMin, float lfMax)
        {
            if (lfAngle < -360f) lfAngle += 360f;
            if (lfAngle > 360f) lfAngle -= 360f;
            return Mathf.Clamp(lfAngle, lfMin, lfMax);
        }

        private void OnDrawGizmosSelected()
        {
            Color transparentGreen = new Color(0.0f, 1.0f, 0.0f, 0.35f);
            Color transparentRed = new Color(1.0f, 0.0f, 0.0f, 0.35f);

            if (Grounded) Gizmos.color = transparentGreen;
            else Gizmos.color = transparentRed;

            // when selected, draw a gizmo in the position of, and matching radius of, the grounded collider
            Gizmos.DrawSphere(
                new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z),
                GroundedRadius);
        }

        private void OnFootstep(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                if (FootstepAudioClips.Length > 0)
                {
                    var index = Random.Range(0, FootstepAudioClips.Length);
                    AudioSource.PlayClipAtPoint(FootstepAudioClips[index], transform.TransformPoint(_controller.center), FootstepAudioVolume);
                }
            }
        }

        private void OnLand(AnimationEvent animationEvent)
        {
            if (animationEvent.animatorClipInfo.weight > 0.5f)
            {
                AudioSource.PlayClipAtPoint(LandingAudioClip, transform.TransformPoint(_controller.center), FootstepAudioVolume);
            }
        }

        private void targeting()
        {
            //ContactPoint contact = collision.contacts[0];
            //if (contact && _input.target)
            if (_input.target && enemyClose)
            {
                _animator.SetBool("targetEnemy", !_animator.GetBool("targetEnemy"));
                GetComponents<AudioSource>()[8].Play();
            }
            _input.target = false;
        }

        private void dodging(Vector3 moveVector)
        {
            // _animator.GetBool("targetEnemy") &&
            if (Grounded)
            {
                dodgeRefresh();
            }
            else if (_input.dodge && dodgeCooldown == false)
            {
                if (Mathf.Abs(moveVector.x) > 0.01f || Mathf.Abs(moveVector.z) > 0.01f)
                {
                    Vector3 moveVector2 = new Vector3(moveVector.x, 0f, moveVector.z);
                    //transform.position += moveVector2 * 100f;
                    _controller.Move(moveVector * 4f);
                    _input.dodge = false;
                    dodgeCooldown = true;
                    transform.GetChild(0).GetChild(1).gameObject.SetActive(true);
                    GetComponents<AudioSource>()[4].Play();
                    Invoke("dodgeAnimRefresh", .25f);
                    //Invoke("dodgeRefresh", 2);
                }
                //Debug.Log(moveVector);
                //_controller.Move(new Vector3(0,0,0));
            }
        }

        private void dodgeRefresh()
        {
            _input.dodge = false;
            dodgeCooldown = false;
        }

        private void attack()
        {
            if (_input.attack)
            {
                GetComponents<AudioSource>()[5].PlayOneShot(GetComponents<AudioSource>()[5].clip, volume);
                _animator.SetBool("attackAnim", true);
                _input.attack = false;
            }
            else
            {
                _animator.SetBool("attackAnim", false);
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if(other.tag == "CinemachineTarget")
            {
                enemyTarget = other.gameObject;
                enemyClose = true;
                _animator.SetInteger("enemyID", other.GetComponent<Target>().enemyID);
                other.transform.GetChild(0).GetComponent<AimConstraint>().constraintActive = true;

                other.transform.GetChild(0).GetComponent<AimConstraint>().SetSource(0,  
                    new ConstraintSource
                    {
                        sourceTransform = transform,
                        weight = 1f
                    });

                transform.GetChild(2).transform.GetChild(0).GetComponent<AimConstraint>().SetSource(0,  
                    new ConstraintSource
                    {
                        sourceTransform = other.transform.GetChild(0),
                        weight = 1f
                    });
                
                transform.GetChild(3).GetComponent<AimConstraint>().SetSource(0,  
                    new ConstraintSource
                    {
                        sourceTransform = other.transform.GetChild(0),
                        weight = 1f
                    });
                
                transform.GetChild(0).GetComponent<AimConstraint>().SetSource(0,  
                    new ConstraintSource
                    {
                        sourceTransform = other.transform.GetChild(0),
                        weight = 1f
                    });

                //_animator.SetInteger("enemyID", other.gameObject.transform.parent.gameObject.GetComponent<Enemy>().enemyID);
            }
            else if (other.tag == "Attack")
            {
                otherPlayer = other.gameObject.transform.parent.parent.gameObject;
                otherPlayerScript = otherPlayer.GetComponent <ThirdPersonController> ();
                
                if(playerHit == false && otherPlayer != gameObject){
                    /*var heading = (otherPlayer.transform.position - transform.position).normalized;
                    var distance = heading.magnitude;
                    var direction = heading / distance;
                    float singleStep = 1.0f * Time.deltaTime;

                    Vector3 newDirection = Vector3.RotateTowards(transform.position, otherPlayer.transform.position, .3f, 0.0f);
                    transform.rotation = Quaternion.LookRotation(new Vector3(0.0f, 0.0f, newDirection.z));

                    //otherPlayer.transform.rotation.y;
                    //Vector3 targetDirection = Quaternion.Euler(0.0f, direction, 0.0f) * Vector3.forward;
                    _controller.Move(new Vector3(0.0f, newDirection.y, 0.0f));*/


                    //var dir = (transform.position - otherPlayer.transform.position).normalized;
                    //GetComponent<CharacterController>().Move(new Vector3(dir.x * Time.deltaTime * 60, 0.0f, dir.z * Time.deltaTime * 60));

                    GetComponents<AudioSource>()[7].PlayOneShot(otherPlayer.GetComponents<AudioSource>()[7].clip, 4.0f);
                    playerHealth -= 1;
                    playerHit = true;
                }
            }
            else if(other.tag == "deathPlane")
            {
                death();
            }
            else if(other.tag == "Coin")
            {
                coins += 1;
                playerScore += 10;
                other.transform.gameObject.SetActive(false);
                coinAudio.PlayOneShot(coinAudio.clip, volume);
            }
            else if(other.tag == "Pineapple")
            {
                pineapples += 1;
                playerScore += 150;
                other.transform.gameObject.SetActive(false);
                GetComponents<AudioSource>()[9].PlayOneShot(GetComponents<AudioSource>()[9].clip, 1.5f);
            }

        }

        void OnTriggerExit(Collider other)
        {
            if(other.tag == "CinemachineTarget")
            {
                enemyClose = false;
                _animator.SetBool("targetEnemy", false);
                _input.target = false;
                other.transform.GetChild(0).GetComponent<AimConstraint>().constraintActive = false;
            }
        }

        void death()
        {
            playerScore -= 100;
            playerHealth = 0;
            GetComponents<AudioSource>()[6].Play();
            enemyClose = false;
            _input.target = false;
            _animator.SetBool("targetEnemy", false);
            GetComponent<ThirdPersonController>().enabled = false;
            GetComponent<CharacterController>().enabled = false;
            transform.GetChild(1).gameObject.SetActive(false);
            transform.GetChild(0).gameObject.SetActive(false);
            Invoke("death2",1);
        }

        void death2()
        {
            transform.GetChild(1).gameObject.SetActive(true);
            transform.GetChild(0).gameObject.SetActive(true);
            transform.position = startPos;
            playerHealth = 6;
            GetComponent<ThirdPersonController>().enabled = true;
            GetComponent<CharacterController>().enabled = true;
        }

        void DjumpRefresh()
        {
            transform.GetChild(3).GetChild(3).gameObject.SetActive(false);
        }

        void dodgeAnimRefresh()
        {
            transform.GetChild(0).GetChild(1).gameObject.SetActive(false);
        }

        void IframeCheck()
        {
            if (playerHit == true)
            {
                if (justHit)
                {
                    Invoke("colRefresh", 2);
                    justHit = false;
                }
                Invoke("flash", .5f);
            }
            else if(afterHit == false)
            {
                transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
                afterHit = true;
            }
        }

        void colRefresh()
            {
                playerHit = false; 
                justHit = true;
                transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, 1.0f));
            }

        void flash()
            {
                switchbool = !switchbool;
                transform.GetChild(1).GetComponent<Renderer>().material.SetColor("_Color", new Color(1f, 1f, 1f, System.Convert.ToSingle(switchbool)));
            }
    }
}