using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public struct CaptureStruct
{
    public Transform enemyT;
    public float angle;

    public CaptureStruct(Transform enemyT, float angle)
    {
        this.enemyT = enemyT;
        this.angle = angle;
    }
}

public class EnemyCaptureSystem : MonoBehaviour
{
    [SerializeField, Min(1)] private int _maxCapture;

    [SerializeField] private Transform _EnemiesT;

    [SerializeField] private Vector3 _halfExtend;
    [SerializeField] private float _distance;

    private List<Transform> _beforeEnemeis = new();

    public List<Transform> GetInsideEnemies()
    {
        List<CaptureStruct> structEnemies = new();

        foreach (Transform enemy in _EnemiesT)
        {
            Vector3 baseDir = transform.forward;

            Vector3 targetMove = enemy.position - transform.position;
            float length = Mathf.Sqrt((targetMove.x * targetMove.x) + (targetMove.y * targetMove.y) + (targetMove.z * targetMove.z));
            Vector3 targetDir = targetMove / length;

            float test = baseDir.x * targetDir.x + baseDir.y * targetDir.y + baseDir.z * targetDir.z;
            float rad = Mathf.Acos(test);
            float angle = (180 / Mathf.PI) * rad;

            if (angle > 30f) continue;

            structEnemies.Add(new CaptureStruct(enemy, angle));
        }

        structEnemies.Sort((a, b) => a.angle.CompareTo(b.angle));

        List<Transform> enemies = new();
        for(int i = 0; i < Mathf.Min(_maxCapture, structEnemies.Count); i++)
        {
            enemies.Add(structEnemies[i].enemyT);
        }

        List<Transform> addded = enemies.Except(_beforeEnemeis).ToList();
        List<Transform> removed = _beforeEnemeis.Except(enemies).ToList();

        foreach (var add in addded)
        {
            if (!add.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetCapture(true);
        }

        foreach (var remove in removed)
        {
            if (!remove.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetCapture(false);
        }

        _beforeEnemeis.Clear();
        _beforeEnemeis = new(enemies);

        return enemies;
    }
}