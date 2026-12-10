using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEditor;

public class MovementFPS : MonoBehaviour
{
    [SerializeField] public Transform cameraOrientation;
    [SerializeField] float cameraIncline;
    [SerializeField] private InputActionReference move, run, look, jump;
    [SerializeField] private Camera camera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private float mouseSensibility;
    private Rigidbody rb;
    private Vector2 movementDirection;
    private bool isRunning;
    private bool isJumping;
    

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        move.action.Enable();
        look.action.Enable();
        run.action.Enable();
        jump.action.Enable();
        Cursor.lockState = CursorLockMode.Locked;//Pone el cursor en el centro de la pantalla y bloquea su movimiento
    }

    private void OnDisable()
    {
        move.action.Disable();
        look.action.Disable();
        run.action.Disable();
        jump.action.Disable();
        Cursor.lockState = CursorLockMode.None;//desactiva el cursor
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
   

    // Update is called once per frame
    void Update()
    {
        movementDirection = move.action.ReadValue<Vector2>();
        isRunning = run.action.IsPressed();

        if(jump.action.WasPressedThisFrame())
        {
            isJumping = true;
        }

        Vector2 mouseInput = look.action.ReadValue<Vector2>();
        cameraOrientation.Rotate(0f, mouseInput.x * mouseSensibility, 0f);

        cameraIncline -= mouseInput.y * mouseSensibility;
        cameraIncline = Mathf.Clamp(cameraIncline, -80, 80f);
        cameraOrientation.localRotation = Quaternion.Euler(cameraIncline, 0f, 0f);
    }
    private void FixedUpdate()
    {
        Vector3 direction = (cameraOrientation.right * movementDirection.x)
            + (cameraOrientation.forward * movementDirection.y);
        direction = Vector3.ClampMagnitude(direction, 1f);

        float movementSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 movementDirectionAndSpeed = direction * movementSpeed;

        rb.AddForce(movementDirectionAndSpeed, ForceMode.VelocityChange);

        if (isJumping)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Force);
        }
        isJumping = false;

        
    }
    private bool IsGrounded()
    {
        Vector3 groundCheck = rb.position + Vector3.down * 0.95f;
        Gizmos.DrawSphere(groundCheck, 0.12f);
        return rb.linearVelocity.y <= 0.1f && Physics.CheckSphere(groundCheck, 0.12f, groundLayer);
    }
}
