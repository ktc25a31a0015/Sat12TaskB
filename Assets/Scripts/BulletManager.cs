using UnityEngine;

public class BulletManager : MonoBehaviour
{
    [SerializeField] private float _impactSec;
    [SerializeField] private float _curveHalf;

    private Transform _target;
    private float _time;
    private Vector3 _acceleration;
    private Vector3 _velocity;

    public void Init(Transform player, Transform target, float angle)
    {
        _time = _impactSec;

        _target = target;

        Quaternion rot = Quaternion.AngleAxis(angle, player.forward);

        Vector3 dir = rot * player.up;

        _velocity = dir * _curveHalf;
    }

    private void Update()
    {
        if (_target == null) return;

        _acceleration = 2f / (_time * _time) * (_target.position - transform.position - _time * _velocity);

        _time -= Time.deltaTime;

        if (_time < 0f)
        {
            if (_target.TryGetComponent(out EnemyManager enemy))
            {
                enemy.HitBullet();
            }

            Destroy(gameObject);

            return;
        }

        _velocity += _acceleration * Time.deltaTime;
        transform.position += _velocity * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(_velocity);
    }
}