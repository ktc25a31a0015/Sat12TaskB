using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private EnemyCaptureSystem _captureSystem;

    public List<Transform> enemies = new();

    private InputSystem_Actions _inputActions;

    private float _duration = 0.1f;
    private float _elapsed = 0f;

    private void Awake()
    {
        _inputActions = new();
    }

    private void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Attack.started += OnGetInsideEnemies;
        _inputActions.Player.Attack.canceled += OnUnsetEnemies;
    }

    private void OnDisable()
    {
        _inputActions.Player.Attack.started -= OnGetInsideEnemies;
        _inputActions.Player.Attack.canceled -= OnUnsetEnemies;
        _inputActions.Disable();
    }

    private void Update()
    {
        if (!_inputActions.Player.Attack.IsPressed()) return;

        Vector2 moveInput = _inputActions.Player.Move.ReadValue<Vector2>();
        Vector2 lookInput = _inputActions.Player.Look.ReadValue<Vector2>();

        if (moveInput.sqrMagnitude < 0.05f && lookInput.sqrMagnitude < 0.05f) return;

        _elapsed += Time.deltaTime;
        if (_elapsed < _duration) return;
        _elapsed = 0f;

        enemies = _captureSystem.GetInsideEnemies();
    }

    private void OnGetInsideEnemies(InputAction.CallbackContext _)
    {
        enemies = _captureSystem.GetInsideEnemies();
    }

    private void OnUnsetEnemies(InputAction.CallbackContext _)
    {
        foreach (var enemy in enemies)
        {
            if (!enemy.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetCapture(false);
        }
    }
}