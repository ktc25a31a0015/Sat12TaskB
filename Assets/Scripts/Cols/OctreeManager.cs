using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OctreeManager : MonoBehaviour
{
    [SerializeField, Min(1f)] private float _halfExtents = 1000f;

    private Octree _baseTree = new();

    private void Start()
    {
        List<Collision> cols = FindObjectsByType<Collision>(FindObjectsSortMode.None).ToList();
        cols.RemoveAll(m => !m.IsStatic);

        _baseTree.Init(cols.ToHashSet(), Vector3.zero, _halfExtents);
    }

    private void Update()
    {
        List<Collision> cols = FindObjectsByType<Collision>(FindObjectsSortMode.None).ToList();
        cols.RemoveAll(m => m.IsStatic);

        _baseTree.Init(cols.ToHashSet(), Vector3.zero, _halfExtents);

        foreach (var col in cols)
        {
            _baseTree.CheckStart(col);
        }
    }
}