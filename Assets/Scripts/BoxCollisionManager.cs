using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoxCollisionManager : MonoBehaviour
{
    [SerializeField] private Vector3 _chunkSize;

    public bool IsStarted { get; private set; } = false;

    private List<BoxCollision> cols = new();
    public void AddCol(BoxCollision col)
    {
        cols.Add(col);
    }

    public void RemoveCol(BoxCollision col)
    {
        cols.Remove(col);
    }

    private Vector3 _aPos = Vector3.zero;
    private Vector3 _bPos = Vector3.zero;

    private void Start()
    {
        cols = FindObjectsByType<BoxCollision>(FindObjectsSortMode.None).ToList();

        IsStarted = true;
    }

    private void Update()
    {
        if (cols.Count <= 0) return;

        foreach (var a in cols)
        {
            foreach (var b in cols)
            {
                if (a == b) continue;

                _aPos = a.transform.position;
                _bPos = b.transform.position;

                if (Mathf.Abs(_aPos.x - _bPos.x) > a.Size.x + b.Size.x) continue;
                if (Mathf.Abs(_aPos.y - _bPos.y) > a.Size.y + b.Size.y) continue;
                if (Mathf.Abs(_aPos.z - _bPos.z) > a.Size.z + b.Size.z) continue;

                a.OnHit(b);
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, _chunkSize);
    }
}