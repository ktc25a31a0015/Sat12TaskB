using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] private EnemyCaptureSystem _captureSystem;

    public List<Transform> enemies = new();

    private void Update()
    {
        enemies = _captureSystem.GetInsideEnemies();
    }
}