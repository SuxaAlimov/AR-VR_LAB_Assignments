using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public sealed class ThirdPersonController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 6f;
    public Transform cameraTransform;
    public LayerMask groundMask;

    private Rigidbody body;
    private Vector2 moveInput;
    private bool jumpRequested;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        var keys = Keyboard.current;
        if (keys == null)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput = new Vector2(
            (keys.dKey.isPressed ? 1 : 0) - (keys.aKey.isPressed ? 1 : 0),
            (keys.wKey.isPressed ? 1 : 0) - (keys.sKey.isPressed ? 1 : 0));
        jumpRequested |= keys.spaceKey.wasPressedThisFrame;
    }

    private void FixedUpdate()
    {
        Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
        Vector3 direction = Vector3.ClampMagnitude(forward * moveInput.y + right * moveInput.x, 1f);
        Vector3 velocity = body.linearVelocity;

        bool grounded = velocity.y <= 0.1f && Physics.CheckSphere(
            body.position - Vector3.up * 0.92f, 0.15f, groundMask, QueryTriggerInteraction.Ignore);
        Vector3 planar = new Vector3(velocity.x, 0f, velocity.z);
        planar = Vector3.MoveTowards(planar, direction * moveSpeed, 22f * Time.fixedDeltaTime);
        velocity = new Vector3(planar.x, velocity.y, planar.z);

        if (jumpRequested && grounded)
            velocity.y = jumpForce;

        jumpRequested = false;
        body.linearVelocity = velocity;
        if (direction.sqrMagnitude > 0.01f)
            body.MoveRotation(Quaternion.LookRotation(direction));
    }
}
