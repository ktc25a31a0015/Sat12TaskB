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

    [SerializeField] private float _distance;

    private List<Transform> _beforeEnemeis = new();

    public List<Transform> GetInsideEnemies()
    {
        List<CaptureStruct> structEnemies = new();

        // ”ÍˆÍ“à‚Ì‘S‚Ä‚Ì“G‚ğæ“¾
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

        // w’è”‚ğƒ‰ƒ“ƒ_ƒ€‚Éæ“¾
        int max = Mathf.Min(_maxCapture, structEnemies.Count);
        List<int> gotList = new();
        List<Transform> enemies = new();
        for(int i = 0; i < max; i++)
        {
            int index = 0;

            do
            {
                index = Random.Range(0, max);
            } while (gotList.Contains(index));

            enemies.Add(structEnemies[index].enemyT);
        }

        foreach (var before in _beforeEnemeis)
        {
            if (!before.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetCapture(false);
        }

        foreach (var after in enemies)
        {
            if (!after.TryGetComponent(out EnemyManager mgr)) continue;

            mgr.SetCapture(true);
        }

        _beforeEnemeis.Clear();
        _beforeEnemeis = new(enemies);

        return enemies;
    }
}