using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0)] private float moveSpeed = 5f;

    [SerializeField, Min(0.01f)] private float speedTransitionRate = 10f;

    private float currentMoveSpeed;
    private CharacterController controller;
    private PlayerRotator rotator;
    [SerializeField, Min(0.1f)] private float stepDistance = 1.55f;
    private float distanceToStep;
    private float verticalSpeed;

    public float MovementFactor { get; private set; }
    public Vector3 MoveDirection { get; private set; }
    public Vector2 AnimationVelocity { get; private set; }

    private void Awake()
    {
        currentMoveSpeed = moveSpeed;
        controller = GetComponent<CharacterController>();
        rotator = GetComponent<PlayerRotator>();
        if (!cameraTransform && Camera.main)
            cameraTransform = Camera.main.transform;
    }

    public void ResetVerticalSpeed()
    {
        currentMoveSpeed = moveSpeed;
        MovementFactor = 0f;
        MoveDirection = Vector3.zero;
        AnimationVelocity = Vector2.zero;
        verticalSpeed = 0f;
        distanceToStep = stepDistance * 0.35f;
    }

    public void Tick(Vector2 input, float dt, float speedMultiplier = 1f)
    {
        float targetSpeed = moveSpeed * Mathf.Clamp01(speedMultiplier);
        currentMoveSpeed = Mathf.MoveTowards(currentMoveSpeed, targetSpeed, speedTransitionRate * dt);

        MoveDirection = GetMoveDirection(input);
        ApplyGravity(dt);
        Vector3 before = transform.position;
        controller.Move((MoveDirection * currentMoveSpeed + Vector3.up * verticalSpeed) * dt);
        rotator.Rotate(MoveDirection, dt);

        Vector3 travel = transform.position - before;
        travel.y = 0f;
        float distance = travel.magnitude;
        float actualSpeed = dt > 0f ? distance / dt : 0f;
        MovementFactor = moveSpeed > 0f ? Mathf.Clamp01(actualSpeed / moveSpeed) : 0f;
        AnimationVelocity = CalculateAnimationVelocity(MoveDirection, MovementFactor);

        if (!controller.isGrounded || input.sqrMagnitude < 0.001f) return;
        distanceToStep -= distance;
        if (distanceToStep > 0f) return;

        distanceToStep = Mathf.Max(0.1f, stepDistance);
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.Footstep, transform.position);
    }

    private Vector2 CalculateAnimationVelocity(Vector3 moveDirection, float movementFactor)
    {
        var local = rotator.Visual.InverseTransformDirection(moveDirection);
        var maxAxis = Mathf.Max(Mathf.Abs(local.x), Mathf.Abs(local.z));
        if (maxAxis <= 0f) return Vector2.zero;

        // Debug.Log($"[PlayerMovement {moveDirection} {movementFactor}]");
        var scale = 2f * movementFactor / maxAxis;
        return new Vector2(local.x, local.z) * scale;
    }

    private Vector3 GetMoveDirection(Vector2 input)
    {
        Quaternion yaw = Quaternion.Euler(0f, cameraTransform.eulerAngles.y, 0f);
        return yaw * new Vector3(input.x, 0f, input.y);
    }

    private void ApplyGravity(float dt)
    {
        if (controller.isGrounded && verticalSpeed < 0f)
            verticalSpeed = -2f;

        verticalSpeed += Physics.gravity.y * dt;
    }
}
