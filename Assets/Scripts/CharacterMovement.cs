// This first example shows how to move using Input System Package (New)

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CharacterMovement : MonoBehaviour
{
    private static readonly int Kick = Animator.StringToHash("Kick");
    private float playerSpeed = 5.0f;
    private float rotationSpeed = 180f; 
    private float gravityValue = -9.81f;

    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool groundedPlayer;
    
    private Animator animator;
    private GameObject feet;
    private Transform feetTransform;

    [Header("Input Actions")] public InputActionReference moveAction; // expects Vector2
    public InputActionReference kickAction; // expects Button
    private Rigidbody _feetRigidbody;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        
    }

    private void Start()
    {
        _feetRigidbody = transform.Find("Feet").GetComponent<Rigidbody>();
        feet = transform.Find("Feet").gameObject;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        kickAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        kickAction.action.Disable();
    }

    void Update()
    {
        groundedPlayer = controller.isGrounded;
        if (groundedPlayer && playerVelocity.y < 0)
        {
            playerVelocity.y = 0f;
        }

        // Read input
        Vector2 input = moveAction.action.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(0, 0, Mathf.Clamp(input.y, 0, 1)) * playerSpeed;
        moveDirection = transform.TransformDirection(moveDirection);
        Vector3 rotation = new Vector3(0, input.x * rotationSpeed * Time.deltaTime, 0);

        // Kick
        if (kickAction.action.triggered)
        {
            animator.SetTrigger(Kick);
            // Apply a force to the ball in front of the character
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up, transform.forward, out hit, 2f))
            {
                if (hit.collider.CompareTag("Ball"))
                {
                    Rigidbody ballRigidbody = hit.collider.GetComponent<Rigidbody>();
                    if (ballRigidbody != null)
                    {
                        Vector3 kickDirection = (hit.collider.transform.position - transform.position).normalized;
                        ballRigidbody.AddForce(kickDirection * 10f, ForceMode.Impulse);
                    }
                }
            }
        }

        // Apply gravity
        playerVelocity.y += gravityValue * Time.deltaTime;

        // Combine horizontal and vertical movement
        moveDirection.y += playerVelocity.y;
        transform.Rotate(rotation);
        controller.Move(moveDirection * Time.deltaTime);
        animator.SetFloat("Speed", input.y);
        
    }
}