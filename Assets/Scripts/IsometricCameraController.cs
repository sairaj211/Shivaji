using UnityEngine;
using UnityEngine.InputSystem;

public class IsometricCameraController : MonoBehaviour
{
    private Camera mainCamera;

    [Header("Move")]
    public float cameraMoveSpeed = 20f;

    [Header("Pan")]
    public float mousePanSpeed = 200f; 
    private Vector2 moveInput;      // For WASD/arrow keys

    [Header("Zoom")]
    public float zoomSpeed = 300f;
    public float minZoom = 5f;
    public float maxZoom = 25f;
    private float targetZoom;
    private float currentZoom;
    private float zoomInput = 0f;        // For scroll wheel

    [Header("Rotation")]
    public float rotationSpeed = 200f;
    public float rotationSmoothTime = 0.15f;
    public float minPitch = 0f;
    public float maxPitch = 60f;
    public float zoomInfluenceOnRotation = 0.5f;  // How zoom affects rotation speed
    public float rotationAcceleration = 0.5f;     // How fast the rotation speed accelerates
    private float targetYaw;
    private float currentYaw;
    private float yawVelocity;

    public bool invertPitch = false;              // Invert pitch rotation
    public bool invertYaw = false;                // Invert yaw rotation


    private float targetPitch = 0f; // Default pitch angle
    private float currentPitch;
    private float pitchVelocity;

    private bool rotating = false;
    private bool panning = false;
    private Vector3 lastMousePos;

    [HideInInspector]
    public bool isPanning = false;

    void Start()
    {
        mainCamera = GetComponentInChildren<Camera>();
        currentZoom = mainCamera.orthographicSize;
        targetZoom = currentZoom;

        currentYaw = targetYaw = transform.eulerAngles.y;
        currentPitch = targetPitch;
    }

    // Input System callback methods ---
    public void OnMoveCamera(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void OnZoomCamera(InputAction.CallbackContext context)
    {
        zoomInput = context.ReadValue<Vector2>().y;
    }
    public void OnRotateCamera(InputAction.CallbackContext context)
    {
        rotating = context.performed || context.started;
        if (rotating)
            lastMousePos = Mouse.current.position.ReadValue();
        else
            lastMousePos = Vector3.zero;
    }
    public void OnPanCamera(InputAction.CallbackContext context)
    {
        panning = context.performed || context.started;
        isPanning = panning; // Used externally (e.g. player movement)
        if (panning)
            lastMousePos = Mouse.current.position.ReadValue();
        else
            lastMousePos = Vector3.zero;
    }
    // ----------------------------------

    void Update()
    {
        // Pan with WASD / Arrow keys
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y);
        transform.position += move * cameraMoveSpeed * Time.deltaTime;

        // Smooth zoom control
        if (Mathf.Abs(zoomInput) > 0.01f)
        {
            targetZoom -= zoomInput * zoomSpeed * Time.deltaTime;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
            zoomInput = 0f;
        }
        currentZoom = Mathf.Lerp(currentZoom, targetZoom, 0.2f);
        mainCamera.orthographicSize = currentZoom;

        // Dynamic rotation speed based on zoom level
        float adjustedRotationSpeed = rotationSpeed * (currentZoom / maxZoom) * zoomInfluenceOnRotation;

        // Rotation using mouse drag and smoothing
        if (rotating && Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = (Vector2)Mouse.current.position.ReadValue() - (Vector2)lastMousePos;

            // Apply rotation acceleration and inversion
            targetYaw += (invertYaw ? -1 : 1) * mouseDelta.x * adjustedRotationSpeed * Time.deltaTime * rotationAcceleration;
            targetPitch -= (invertPitch ? -1 : 1) * mouseDelta.y * adjustedRotationSpeed * Time.deltaTime * rotationAcceleration;

            // Clamp pitch to prevent over-rotation
            targetPitch = Mathf.Clamp(targetPitch, minPitch, maxPitch);

            lastMousePos = Mouse.current.position.ReadValue();
        }

        // Smooth rotation interpolation
        currentYaw = Mathf.SmoothDampAngle(currentYaw, targetYaw, ref yawVelocity, rotationSmoothTime);
        currentPitch = Mathf.SmoothDampAngle(currentPitch, targetPitch, ref pitchVelocity, rotationSmoothTime);

        // Apply rotation
        transform.rotation = Quaternion.Euler(currentPitch, currentYaw, 0);

        // Pan camera with ALT + left mouse drag
        if (panning && Keyboard.current.leftAltKey.isPressed && Mouse.current.leftButton.isPressed)
        {
            Vector2 mouseDelta = (Vector2)Mouse.current.position.ReadValue() - (Vector2)lastMousePos;
            Vector3 pan = new Vector3(-mouseDelta.x, 0, -mouseDelta.y) * mousePanSpeed * 0.05f * Time.deltaTime;
            transform.Translate(pan, Space.Self);
            lastMousePos = Mouse.current.position.ReadValue();
        }
    }
}
