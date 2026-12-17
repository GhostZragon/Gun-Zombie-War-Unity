using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(CharacterController))]
public sealed class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0)] private float moveSpeed = 5f;

    private CharacterController controller;
    private PlayerRotator rotator;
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
    }

    public void Tick(Vector2 input, float dt)
    {
        Vector3 direction = GetMoveDirection(input);
        ApplyGravity(dt);
        controller.Move((direction * moveSpeed + Vector3.up * verticalSpeed) * dt);
        rotator.Rotate(direction, dt);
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
