using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] Transform cameraHolder;
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float jumpHeight = 1.2f;
    [SerializeField] float gravity = -20f;
    [SerializeField] float lookSensitivity = 0.1f;

    CharacterController controller;
    float verticalVelocity;
    float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        Vector2 look = Mouse.current.delta.ReadValue() * lookSensitivity;

        pitch = Mathf.Clamp(pitch - look.y, -89f, 89f);
        cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.Rotate(0f, look.x, 0f);
    }

    void Move()
    {
        Keyboard keyboard = Keyboard.current;

        Vector3 input = new Vector3(keyboard.dKey.ReadValue() - keyboard.aKey.ReadValue(), 0f, keyboard.wKey.ReadValue() - keyboard.sKey.ReadValue());

        verticalVelocity += gravity * Time.deltaTime;

        if (controller.isGrounded)
        {
            verticalVelocity = keyboard.spaceKey.isPressed ? Mathf.Sqrt(jumpHeight * -2f * gravity) : -2f;
        }

        Vector3 velocity = transform.TransformDirection(Vector3.ClampMagnitude(input, 1f)) * moveSpeed;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}