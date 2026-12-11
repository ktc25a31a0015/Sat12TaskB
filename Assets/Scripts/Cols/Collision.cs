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

    /// <returns> ‘S‚Ä‚Ì’¸“_ˆÊ’u‚ðŽæ“¾ </returns>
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
    }
}