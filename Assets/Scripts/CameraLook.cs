using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    [SerializeField] 
    private float sensitivity = 15f; 
    [SerializeField] 
    private float upDownLimit = 85f; 

    private InputSystem_Actions inputActions;
    private Vector2 lookInput;

    private float xRotation = 0f;
    private float yRotation = 0f;

    private void Awake()
    {
        inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();
    }

    private void OnDisable()
    {
        inputActions.Player.Disable();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Vector3 rot = transform.localRotation.eulerAngles;
        yRotation = rot.y;
        xRotation = rot.x;
    }

    private void Update()
    {
        lookInput = inputActions.Player.Look.ReadValue<Vector2>();
        float mouseX = lookInput.x * sensitivity * Time.deltaTime;
        float mouseY = lookInput.y * sensitivity * Time.deltaTime;
        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -upDownLimit, upDownLimit);
        transform.localRotation = Quaternion.Euler(xRotation, yRotation, 0f);
    }
}