using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Camera mainCamera;
    private NavMeshAgent agent;
    private IsometricCameraController cameraController;

    public float walkSpeed = 3.5f;
    public float sprintSpeed = 7f;

    private bool isSprinting = false;
    private bool moveRequested = false;
    private Vector3 targetPosition;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Get the camera controller to check pan state
        cameraController = mainCamera.GetComponentInParent<IsometricCameraController>();
        agent.speed = walkSpeed;
    }

    // Called on click input action
    public void OnClick(InputAction.CallbackContext context)
    {
        if (cameraController != null && cameraController.isPanning)
            return; // Don't move player during camera pan

        if (context.performed)
        {
            // Check if Shift was held during click
            bool shiftHeld = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
            isSprinting = shiftHeld;

            // Raycast to point on ground
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                targetPosition = hit.point;
                moveRequested = true;

                // Set speed based on sprint toggle
                agent.speed = isSprinting ? sprintSpeed : walkSpeed;

                // Set destination
                agent.SetDestination(targetPosition);
            }
        }
    }

    void Update()
    {
        // Movement handled by NavMeshAgent
    }
}
