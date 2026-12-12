using System.Collections.Generic;
using UnityEngine;

public class AttackSystem : MonoBehaviour
{
    [SerializeField] private PlayerManager _playerManager;
    [SerializeField] private BulletManager _bulletPrefab;

    private InputSystem_Actions _inputActions;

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
        if (_inputActions.Player.Attack.WasReleasedThisFrame())
        {
            Attack(_playerManager.enemies);
        }
    }

    private void Attack(List<Transform> enemies)
    {
        int enemyCount = enemies.Count;
        float angle = 360f / enemyCount;

        for (int i = 0; i < enemyCount; i++)
        {
            BulletManager bullet = Instantiate(_bulletPrefab, transform.position, transform.rotation, transform);
            bullet.Init(transform, enemies[i], angle * i);
        }
    }
}