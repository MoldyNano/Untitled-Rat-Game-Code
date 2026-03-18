using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float runSpeed = 9f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    [Header("Look Settings")]
    public float mouseSensitivity = 2f;
    public Transform playerCameraTransform;
    public float cameraPitchLimit = 85f;

    [Header("Lunge Settings")]
    public float lungeForce = 20f;
    public float lungeUpwardForce = 2f;
    public float lungeDrag = 8f;
    public float lungeCooldown = 1f;
    public float runLockDuration = 2.5f;

    [Header("Lunge FOV")]
    public Camera playerCamera;
    public float normalFOV = 60f;
    public float lungeFOV = 80f;
    public float fovLerpSpeed = 8f;

    private float _targetFOV;

    private Vector3 _lungeVelocity;
    private float _lastLungeTime = -Mathf.Infinity;
    private float _runLockedUntil;

    private CharacterController _controller;
    private float _verticalVelocity;
    private float _cameraPitch;

    private bool lockControls;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        _targetFOV = normalFOV;
        playerCamera.fieldOfView = normalFOV;
    }

    private void Update()
    {
        if (lockControls)
            return;
        
        HandleLungeInput();
        HandleMovement();
        HandleMouseLook();
    }

    private void HandleLungeInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl) && Time.time >= _lastLungeTime + lungeCooldown)
        {
            _lastLungeTime = Time.time;
            _runLockedUntil = Time.time + runLockDuration;

            _lungeVelocity += transform.forward * lungeForce;
            _lungeVelocity += transform.up * lungeUpwardForce;

            _targetFOV = lungeFOV;
        }
    }

    private void HandleMovement()
    {
        bool canRun = Time.time >= _runLockedUntil;
        bool isTryingToWalk = Input.GetKey(KeyCode.LeftShift);

        float speed = (!isTryingToWalk && canRun) ? runSpeed : walkSpeed;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        move *= speed;

        if (_controller.isGrounded)
        {
            if (_verticalVelocity < 0)
                _verticalVelocity = -1f;

            if (Input.GetButtonDown("Jump"))
            {
                _verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            _verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = _verticalVelocity;
        move += _lungeVelocity;

        _lungeVelocity = Vector3.Lerp(_lungeVelocity, Vector3.zero, lungeDrag * Time.deltaTime);

        CollisionFlags flags = _controller.Move(move * Time.deltaTime);

        if ((flags & CollisionFlags.Above) != 0 && _verticalVelocity > 0)
        {
            _verticalVelocity = 0;
        }

        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, _targetFOV, Time.deltaTime * fovLerpSpeed);
        if (Time.time > _lastLungeTime + 0.2f)
        {
            _targetFOV = normalFOV;
        }
    }

    private void HandleMouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        _cameraPitch -= mouseY;
        _cameraPitch = Mathf.Clamp(_cameraPitch, -cameraPitchLimit, cameraPitchLimit);

        playerCameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    public void LockControls()
    {
        lockControls = true;
    }
    
}
