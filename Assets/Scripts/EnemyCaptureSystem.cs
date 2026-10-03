using System.Collections.Generic;
using UnityEngine;
using NaughtyAttributes;
using System.Linq;

public class EnemyCaptureSystem : MonoBehaviour
{
    [SerializeField] private Transform _EnemiesT;

    [SerializeField] private Vector3 _halfExtend;
    [SerializeField] private float _distance;

    private List<Transform> _beforeEnemeis = new();

    public List<Transform> GetInsideEnemies()
    {
        List<Transform> enemies = new();

        Vector3 startPos = transform.position;
        Vector3 endPos = transform.forward * _distance;

        startPos -= _halfExtend;
        endPos += _halfExtend;

        foreach (Transform enemy in _EnemiesT)
        {
            Vector3 localPos = transform.InverseTransformPoint(enemy.position);

            if (Mathf.Abs(localPos.x) > _halfExtend.x) continue;
            if (Mathf.Abs(localPos.y) > _halfExtend.y) continue;
            if (localPos.z < 0f) continue;
            if (localPos.z > _distance) continue;

            enemies.Add(enemy);
        }

        List<Transform> addded = enemies.Except(_beforeEnemeis).ToList();
        List<Transform> removed = _beforeEnemeis.Except(enemies).ToList();

        foreach (var add in addded)
        {
            if (!add.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetMaterial(true);
        }

        foreach (var remove in removed)
        {
            if (!remove.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetMaterial(false);
        }

        _beforeEnemeis.Clear();
        _beforeEnemeis = new(enemies);

        return enemies;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.matrix = Matrix4x4.TRS(
            transform.position + transform.forward * (_distance * 0.5f),
            transform.rotation,
            new Vector3(_halfExtend.x * 2f, _halfExtend.y * 2f, _distance)
        );
        Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
        Gizmos.matrix = Matrix4x4.identity;
    }
}