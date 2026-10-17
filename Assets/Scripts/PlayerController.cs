using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(0f)] private Vector2 _moveSpeed;
    [SerializeField, Min(0f)] private Vector2 _lookSpeed;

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
        Vector2 moveValue = _inputActions.Player.Move.ReadValue<Vector2>();
        moveValue = moveValue.normalized * _moveSpeed * Time.deltaTime;
        transform.position += transform.forward * moveValue.y;
        transform.position += transform.right * moveValue.x;

        Vector2 lookValue = _inputActions.Player.Look.ReadValue<Vector2>();
        lookValue = lookValue.normalized * _lookSpeed * Time.deltaTime;

        _yaw += lookValue.x;
        _pitch -= lookValue.y;

        transform.eulerAngles = new Vector3(_pitch, _yaw, 0f);
    }
}