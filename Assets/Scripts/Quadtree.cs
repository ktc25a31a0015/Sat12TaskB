using System.Collections.Generic;
using UnityEngine;

public struct Rect
{
    public Rect(Vector3 center, Vector3 halfSize)
    {
        this.center = center;
        this.halfSize = halfSize;
    }

    public Vector3 center;
    public Vector3 halfSize;

    // 点を含むか
    public bool Contains(Vector3 pos)
    {
        if (pos.x < center.x + halfSize.x || pos.x > center.x - halfSize.x) return false;
        if (pos.z < center.z + halfSize.z || pos.z > center.z - halfSize.z) return false;
        if (pos.y < center.y + halfSize.y || pos.y > center.y - halfSize.y) return false;

        return true;
    }

    // 他の矩形と重なるか
    public bool Intersects(Rect o)
    {
        return !(
            o.center.x - o.halfSize.x > center.x + halfSize.x || o.center.x + o.halfSize.x < center.x - halfSize.x ||
            o.center.y - o.halfSize.y > center.y + halfSize.y || o.center.y + o.halfSize.y < center.y - halfSize.y ||
            o.center.z - o.halfSize.z > center.z + halfSize.z || o.center.z + o.halfSize.z < center.z - halfSize.z
        );
    }
}

public class Quadtree : MonoBehaviour
{
    public Quadtree(Rect boundary, int capacity = 4)
    {
        _boundary = boundary;
        _capacity = capacity;
        _divided = false;
    }

    private Rect _boundary;
    private int _capacity;
    private bool _divided;
    private List<Transform> _objects;
    Quadtree _nw, _ne, _sw, _se;

    public bool Insert(Transform obj)
    {
        if (!_boundary.Contains(obj.position)) return false; // 範囲外
        
        // 容量があるなら自分で持つ
        if(_objects.Count < _capacity && !_divided)
        {
            _objects.Add(obj);

            return true;
        }

        // 容量オーバーなら４分割
        if (!_divided) Subdivide();

        // 子のどこかに入れる
        if (_nw.Insert(obj)) return true;
        if (_ne.Insert(obj)) return true;
        if (_sw.Insert(obj)) return true;
        if (_se.Insert(obj)) return true;

        Debug.LogWarning("子供たちの中に入れられませんでした。");

        return false;
    }

    public void Query(Rect range, out List<Transform> outs)
    {
        outs = new List<Transform>();

        if (!_boundary.Intersects(range)) return;

        foreach (var obj in _objects)
        {
            if (range.Contains(obj.position))
            {
                outs.Add(obj);
            }
        }

        if (_divided)
        {
            _nw.Query(range, out outs);
            _ne.Query(range, out outs);
            _sw.Query(range, out outs);
            _se.Query(range, out outs);
        }
    }

    private void Subdivide()
    {
        Vector3 halfSize = _boundary.halfSize / 2f;
        Vector3 center = _boundary.center;

        _nw = new(new Rect(cx - hw, cy - hh, hw, hh), _capacity);
        _ne = new(new Rect(cx + hw, cy - hh, hw, hh), _capacity);
        _sw = new(new Rect(cx - hw, cy + hh, hw, hh), _capacity);
        _se = new(new Rect(cx + hw, cy - hh, hw, hh), _capacity);

        _divided = true;

        foreach (var obj in _objects)
        {
            if (_nw.Insert(obj)) continue;
            if (_ne.Insert(obj)) continue;
            if (_sw.Insert(obj)) continue;
            if (_se.Insert(obj)) continue;

            Debug.LogWarning("子供たちの中に入れられませんでした。");
        }

        _objects.Clear();
    }
}