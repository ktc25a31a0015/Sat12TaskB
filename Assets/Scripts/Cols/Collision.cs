using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Collision : MonoBehaviour
{
    [SerializeField] private bool _isStatic;
    public bool IsStatic => _isStatic;

    [SerializeField] private Vector3 _size;
    public Vector3 HalfSize => _size * 0.5f;

    private HashSet<Collision> _beforeHittings = new();
    private HashSet<Collision> _currHittings = new();

    public event Action<Collision> OnHitStarted;
    public event Action<Collision> OnHitting;
    public event Action<Collision> OnHitFinished;

    private float[,] MulRotate(float[,] matrix, float[,] pos)
    {
        return new float[3, 1]
        {
            { matrix[0, 0] * pos[0, 0] + matrix[0, 1] * pos[1, 0] + matrix[0, 2] * pos[2, 0] },
            { matrix[1, 0] * pos[0, 0] + matrix[1, 1] * pos[1, 0] + matrix[1, 2] * pos[2, 0] },
            { matrix[2, 0] * pos[0, 0] + matrix[2, 1] * pos[1, 0] + matrix[2, 2] * pos[2, 0] }
        };
    }

    private List<Vector3> GetLocalVertices()
    {
        return new()
        {
            new(HalfSize.x, HalfSize.y, HalfSize.z),
            new(HalfSize.x, HalfSize.y, -HalfSize.z),
            new(HalfSize.x, -HalfSize.y, HalfSize.z),
            new(HalfSize.x, -HalfSize.y, -HalfSize.z),
            new(-HalfSize.x, HalfSize.y, HalfSize.z),
            new(-HalfSize.x, HalfSize.y, -HalfSize.z),
            new(-HalfSize.x, -HalfSize.y, HalfSize.z),
            new(-HalfSize.x, -HalfSize.y, -HalfSize.z),
        };
    }

    /// <returns> 全ての頂点位置を取得 </returns>
    public List<Vector3> GetVertices()
    {
        Vector3 plus = transform.position + HalfSize;
        Vector3 minus = transform.position - HalfSize;

        return new()
        {
            new(plus.x, plus.y, plus.z),
            new(plus.x, plus.y, minus.z),
            new(plus.x, minus.y, plus.z),
            new(plus.x, minus.y, minus.z),
            new(minus.x, plus.y, plus.z),
            new(minus.x, plus.y, minus.z),
            new(minus.x, minus.y, plus.z),
            new(minus.x, minus.y, minus.z),
        };
    }

    public Vector3 GetAABB()
    {
        if (IsStatic) return HalfSize;

        List<Vector3> vertices = GetLocalVertices();

        // 頂点を回転
        for (int i = 0; i < 8; ++i)
        {
            float[,] pos = new float[3, 1]
            {
                { vertices[i].x },
                { vertices[i].y },
                { vertices[i].z }
            };

            Vector3 angles = transform.rotation.eulerAngles * Mathf.Deg2Rad;

            float cosZ = Mathf.Cos(angles.z);
            float sinZ = Mathf.Sin(angles.z);
            float[,] matZ = new float[3, 3]
            {
                { cosZ, -sinZ, 0 },
                { sinZ, cosZ, 0 },
                { 0, 0, 1 }
            };
            pos = MulRotate(matZ, pos);

            float cosX = Mathf.Cos(angles.x);
            float sinX = Mathf.Sin(angles.x);
            float[,] matX = new float[3, 3]
            {
                { 1, 0, 0 },
                { 0, cosX, -sinX },
                { 0, sinX, cosX }
            };
            pos = MulRotate(matX, pos);

            float cosY = Mathf.Cos(angles.y);
            float sinY = Mathf.Sin(angles.y);
            float[,] matY = new float[3, 3]
            {
                { cosY, 0, sinY },
                { 0, 1, 0 },
                { -sinY, 0, cosY }
            };
            pos = MulRotate(matY, pos);

            vertices[i] = transform.position + new Vector3(pos[0, 0], pos[1, 0], pos[2, 0]);
        }

        // 昇順
        vertices.Sort((a, b) => b.x.CompareTo(a.x));
        Vector2 x = new(vertices[0].x, vertices[7].x);

        vertices.Sort((a, b) => b.y.CompareTo(a.y));
        Vector2 y = new(vertices[0].y, vertices[7].y);

        vertices.Sort((a, b) => b.z.CompareTo(a.z));
        Vector2 z = new(vertices[0].z, vertices[7].z);

        Vector3 result = new();
        result.x = x.x - x.y;
        result.y = y.x - y.y;
        result.z = z.x - z.y;
        result *= 0.5f;

        return result;
    }

    public void OnHit(Collision hit)
    {
        _currHittings.Add(hit);

        OnHitting?.Invoke(hit);
    }

    private void LateUpdate()
    {
        if (_currHittings.Count <= 0) return;
        if (_currHittings.Count == _beforeHittings.Count) return;

        foreach (var outCol in _beforeHittings.Except(_currHittings))
        {
            OnHitFinished?.Invoke(outCol);
        }

        foreach (var inCol in _currHittings.Except(_beforeHittings))
        {
            OnHitStarted?.Invoke(inCol);
        }

        _beforeHittings = _currHittings;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, _size);

        if (!IsStatic)
        {
            Gizmos.color = Color.red;
            Vector3 size = GetAABB() * 2f;
            Gizmos.DrawWireCube(transform.position, size);
        }
    }
}