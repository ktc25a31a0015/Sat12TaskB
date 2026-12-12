using UnityEngine;

public class BulletManager : MonoBehaviour
{
    private Collision _collision;

    [SerializeField] private float _impactSec;
    [SerializeField] private float _curveHalf;

    private Transform _target;
    private float _time;
    private Vector3 _acceleration;
    private Vector3 _velocity;

    private void Awake()
    {
        _collision = GetComponent<Collision>();
    }

    private void OnEnable()
    {
        _collision.OnHitStarted += OnHitStarted;
    }

    private void OnDisable()
    {
        _collision.OnHitStarted -= OnHitStarted;
    }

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

        _acceleration = (_target.position - transform.position - _time * _velocity) * 2f / (_time * _time);

        _time -= Time.deltaTime;

        if (_time < 0f)
        {
            transform.position = _target.position;

            return;
        }

        _velocity += _acceleration * Time.deltaTime;
        transform.position += _velocity * Time.deltaTime;

        Vector3 target = _velocity.normalized;
        Vector3 norm = Vector3.forward;
        float dot = Vector3.Dot(norm, target);
        float theta = Mathf.Acos(dot);
        Vector3 cross = Vector3.Cross(norm, target);
        Quaternion q;
        cross = cross.normalized;
        theta /= 2f;
        float sin = Mathf.Sin(theta);
        q.x = cross.x * sin;
        q.y = cross.y * sin;
        q.z = cross.z * sin;
        q.w = Mathf.Cos(theta);
        transform.rotation = q;
    }

    private void OnHitStarted(Collision hit)
    {
        if (hit.TryGetComponent(out EnemyManager enemy))
        {
            enemy.HitBullet();
        }

        Destroy(gameObject);
    }
}