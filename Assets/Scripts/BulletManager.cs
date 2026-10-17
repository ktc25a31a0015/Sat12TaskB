using UnityEngine;

public class BulletManager : MonoBehaviour
{
    [SerializeField] private float _impactSec;
    [SerializeField] private float _curveHalf;
    [SerializeField] private Vector3 _defVel;

    private Transform _target;
    private float _time;
    private Vector3 _acceleration;
    private Vector3 _velocity;

    public void Init(Transform player, Transform target, float angle)
    {
        _time = _impactSec;

        _target = target;

        float rad = (Mathf.PI / 180) * (angle);
        float x = Mathf.Cos(rad) * _curveHalf;
        float y = Mathf.Sin(rad) * _curveHalf;

        Vector3 a;
        a.x = player.rotation.x;
        a.y = player.rotation.y;
        a.z = player.rotation.z;
        float sin = Mathf.Sin(rad / 2);
        float cos = Mathf.Cos(rad / 2);
        Quaternion q = new(a.x * sin, a.y * sin, a.z * sin, cos);
        Quaternion qA = new(-a.x * sin, -a.y * sin, -a.z * sin, cos);
        Quaternion pq = new(x, y, _curveHalf, 0);
        Quaternion pD = q * pq * qA;

        _velocity = new Vector3(pD.x, pD.y, pD.z);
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