using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private InputSystem_Actions _inputActions;

    private float _pitch;
    private float _yaw;

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
    }

    private void OnDisable()
    {
        _inputActions.Disable();
    }

    private void Update()
    {
        /*
        Vector2 moveInput = _inputActions.Player.Move.ReadValue<Vector2>();
        transform.position += new Vector3(moveInput.x, 0f, moveInput.y);
        */

        Vector2 lookInput = _inputActions.Player.Look.ReadValue<Vector2>();

        _yaw += lookInput.x;
        _yaw = Mathf.Clamp(_yaw, -60f, 60f);

        _pitch -= lookInput.y;
        _pitch = Mathf.Clamp(_pitch, -30, 30f);

        transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }
}