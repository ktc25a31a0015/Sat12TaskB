using System.Collections.Generic;
using UnityEngine;

public class Octree
{
    const int limit = 8;

    /*
     * nwUp,   neUp,   swUp,   seUp,
     * nwDown, neDown, swDown, seDown
    */
    private List<Octree> _children = new();

    private bool _initialized = false;
    private bool _separated = false;

    private List<Collision> _statics;
    private Vector3 _position;

    private int GetSeparateIndex(Vector3 targetPos)
    {
        int index = targetPos.y > _position.y ? 0 : 4; // 上方向か

        if (targetPos.z <= _position.z) // 後ろ方向か
        {
            index += 2;
        }

        if (targetPos.x > _position.x) // 右方向か
        {
            index += 1;
        }

        return index;
    }

    public void Init(List<Collision> cols, Vector3 selfPos, float halfExtents)
    {
        if (_initialized) return;

        _initialized = true;

        _position = selfPos;

        if (cols.Count <= limit)
        {
            _statics = new List<Collision>(cols);

            return;
        }

        List<List<Collision>> separate = new();

        // 自身の持つコリジョンを８つの方向で分割
        foreach (var col in cols)
        {
            Vector3 colPos = col.transform.position;

            int index = GetSeparateIndex(colPos);

            separate.Add(new());
            separate[index].Add(col);
        }

        float separateExtents = halfExtents / 2f;

        // 分割したコリジョンを対応する子どもたちへ
        for (int i = 0; i < 8; i++)
        {
            Vector3 separatePos = selfPos;
            separatePos.x += i % 2 == 0 ? -separateExtents : separateExtents; // 左方向か
            separatePos.y += i < 4 ? separateExtents : -separateExtents; // 上方向か
            separatePos.z += i % 4 < 2 ? separateExtents : -separateExtents; // 前方向か

            _children[i] = new Octree();
            _children[i].Init(separate[i], separatePos, separateExtents);
        }

        _separated = true;
    }

    public void CheckStart(Collision target)
    {
        if (!_initialized) return;

        if (!_separated) // 分割していなければ
        {
            Checking(target);

            return;
        }

        int index = GetSeparateIndex(target.transform.position);

        _children[index].CheckStart(target);
    }

    private void Checking(Collision target)
    {
        if (!_initialized) return;

        foreach (var stat in _statics)
        {
            float addR = target.Radius + stat.Radius;

            Vector3 diff = target.transform.position - stat.transform.position;
            float distance = Mathf.Sqrt((diff.x * diff.x) + (diff.y * diff.y) + (diff.z * diff.z));

            if (addR < distance) return;

            target.OnHit();
            stat.OnHit();
        }
    }
}