using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Collision : MonoBehaviour
{
    [SerializeField] private bool _isStatic;
    public bool IsStatic => _isStatic;

    [SerializeField] private float _radius;
    public float Radius => _radius;

    private HashSet<Collision> _beforeHittings = new();
    private HashSet<Collision> _currHittings = new();

    public event Action<Collision> OnHitStarted;
    public event Action<Collision> OnHitting;
    public event Action<Collision> OnHitFinished;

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
        Gizmos.DrawSphere(transform.position, Radius);
    }
}