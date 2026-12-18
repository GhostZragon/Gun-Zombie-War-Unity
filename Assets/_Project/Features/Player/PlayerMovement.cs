using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0)] private float moveSpeed = 5f;

    private CharacterController controller;
    private PlayerRotator rotator;
    [SerializeField, Min(0.1f)] private float stepDistance = 1.55f;
    private float distanceToStep;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        rotator = GetComponent<PlayerRotator>();
        if (!cameraTransform && Camera.main)
            cameraTransform = Camera.main.transform;
    }

    public void ResetVerticalSpeed()
    {
        verticalSpeed = 0f;
        distanceToStep = stepDistance * 0.35f;
    }

    public void Tick(Vector2 input, float dt)
    {
        Vector3 direction = GetMoveDirection(input);
        ApplyGravity(dt);
        Vector3 before = transform.position;
        controller.Move((direction * moveSpeed + Vector3.up * verticalSpeed) * dt);
        rotator.Rotate(direction, dt);

        if (!controller.isGrounded || input.sqrMagnitude < 0.001f) return;
        Vector3 travel = transform.position - before;
        travel.y = 0f;
        distanceToStep -= travel.magnitude;
        if (distanceToStep > 0f) return;

        distanceToStep = Mathf.Max(0.1f, stepDistance);
        if (AudioController.Instance)
            AudioController.Instance.PlaySound3D(SoundName.Footstep, transform.position);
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
