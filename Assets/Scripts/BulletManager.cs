using UnityEngine;

public class BulletManager : MonoBehaviour
{
    [SerializeField] private float _impactSec;
    [SerializeField] private float _curveDistance;

    private bool _isInitialized = false;

    private Vector3 _startPos;
    private Transform _target;
    private float _elapsed;
    private float _angle;

    public void Init(Transform target, float angle)
    {
        _startPos = transform.position;
        _target = target;
        _elapsed = 0f;
        _angle = angle;

        _isInitialized = true;
    }

    private void Update()
    {
        if (!_isInitialized) return;

        _elapsed += Time.deltaTime;
        _elapsed = Mathf.Min(_elapsed, _impactSec);

        float t = Mathf.Clamp01(_elapsed / _impactSec);

        Vector3 basePos = Vector3.Lerp(_startPos, _target.position, t);
        Vector3 direction = (_target.position - _startPos).normalized;
        Vector3 side = Vector3.Cross(direction, Vector3.up).normalized;

        float curve = Mathf.Sin(t * Mathf.PI);

        Vector3 offset = Quaternion.AngleAxis(_angle, direction) * side * _curveDistance * curve;

        transform.position = basePos + offset;

        if (t >= 1f)
        {
            if (_target.TryGetComponent(out EnemyManager enemy))
            {
                enemy.HitBullet();
            }

            Destroy(gameObject);
        }
    }
}