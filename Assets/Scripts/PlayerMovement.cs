using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] 
    private float speed = 5f;

    private InputSystem_Actions inputActions;
    private Vector2 moveInput;
    private float moveSpeed;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
        moveSpeed = speed;
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        moveInput = inputActions.Player.Move.ReadValue<Vector2>();
        Vector3 moveDirection = transform.right * moveInput.x + transform.forward * moveInput.y;
        float verticalInput = 0f;

        if (inputActions.Player.Sprint.IsPressed()) verticalInput -= 1f;
        if (inputActions.Player.Jump.IsPressed()) verticalInput += 1f;

        moveDirection += Vector3.up * verticalInput;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}