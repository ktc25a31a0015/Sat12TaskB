using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class Octree
{
    const int limit = 8; // 矩形内に存在可能な静的コリジョンの数

    /*
     * nwUp,   neUp,   swUp,   seUp,
     * nwDown, neDown, swDown, seDown
    */
    private List<Octree> _children;

    private bool _initialized = false;
    private bool _separated = false;

    private List<Collision> _statics;
    private Vector3 _position;
    private float _halfExtents; // 矩形の表示用（基本使わない）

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
        _halfExtents = halfExtents;

        if (cols.Count <= limit)
        {
            _statics = new List<Collision>(cols);

            return;
        }

        List<List<Collision>> separate = new(8)
        {
            new(), new(), new(), new(),
            new(), new(), new(), new()
        };

        // 自身の持つコリジョンを８つの方向で分割
        // コリジョンの軸の最大、最小の頂点のいずれかが入っている全ての矩形に追加する
        foreach (var col in cols)
        {
            Vector3 colPos = col.transform.position;

            int[] indices = new int[6]
            {
                GetSeparateIndex(new(colPos.x + halfExtents, colPos.y, colPos.z)),
                GetSeparateIndex(new(colPos.x - halfExtents, colPos.y, colPos.z)),
                GetSeparateIndex(new(colPos.x, colPos.y + halfExtents, colPos.z)),
                GetSeparateIndex(new(colPos.x, colPos.y - halfExtents, colPos.z)),
                GetSeparateIndex(new(colPos.x, colPos.y, colPos.z + halfExtents)),
                GetSeparateIndex(new(colPos.x, colPos.y, colPos.z - halfExtents))
            };

            int[] added = new int[8] { -1, -1, -1, -1, -1, -1, -1, -1 };
            foreach (int index in indices)
            {
                if (added[index] == index) continue;

                added[index] = index;

                separate[index].Add(col);
            }
        }

        float separateExtents = halfExtents / 2f;

        _children = new(8)
        {
            new(), new(), new(), new(),
            new(), new(), new(), new()
        };

        // 分割したコリジョンを対応する子どもたちへ
        for (int i = 0; i < 8; i++)
        {
            Vector3 separatePos = selfPos;
            separatePos.x += i % 2 == 0 ? -separateExtents : separateExtents; // 左方向か
            separatePos.y += i < 4 ? separateExtents : -separateExtents; // 上方向か
            separatePos.z += i % 4 < 2 ? separateExtents : -separateExtents; // 前方向か

            _children[i] = new Octree();
            Task.Run(() => _children[i].Init(separate[i], separatePos, separateExtents));
        }

        _separated = true;
    }

    public void CheckStart(Collision target)
    {
        if (!_initialized) return;

        // Visualize(); // 有効な矩形のみ表示

        if (!_separated) // 分割していなければ
        {
            Checking(target);

            return;
        }

        // 当たり判定の方向の矩形だけ有効化
        int index = GetSeparateIndex(target.transform.position);

        _children[index].CheckStart(target);
    }

    private void Checking(Collision target)
    {
        if (!_initialized) return;

        foreach (var stat in _statics)
        {
            if (target == stat) continue;

            float addR = target.Radius + stat.Radius;

            Vector3 diff = target.transform.position - stat.transform.position;
            float distance = Mathf.Sqrt((diff.x * diff.x) + (diff.y * diff.y) + (diff.z * diff.z));

            if (addR < distance) continue;

            target.OnHit();
            stat.OnHit();
        }
    }

    // 矩形の表示
    private void Visualize()
    {
        Vector2 x = new(_position.x + _halfExtents, _position.x - _halfExtents);
        Vector2 y = new(_position.y + _halfExtents, _position.y - _halfExtents);
        Vector2 z = new(_position.z + _halfExtents, _position.z - _halfExtents);

        Vector3[] points = new Vector3[8]
        {
            new(x.x, y.x, z.x), new(x.y, y.x, z.x), new(x.x, y.x, z.y), new(x.y, y.x, z.y),
            new(x.x, y.y, z.x), new(x.y, y.y, z.x), new(x.x, y.y, z.y), new(x.y, y.y, z.y)
        };

        Debug.DrawLine(points[0], points[1]);
        Debug.DrawLine(points[0], points[2]);
        Debug.DrawLine(points[0], points[4]);
        Debug.DrawLine(points[1], points[3]);
        Debug.DrawLine(points[1], points[5]);
        Debug.DrawLine(points[2], points[3]);
        Debug.DrawLine(points[2], points[6]);
        Debug.DrawLine(points[3], points[7]);
        Debug.DrawLine(points[4], points[5]);
        Debug.DrawLine(points[4], points[6]);
        Debug.DrawLine(points[5], points[7]);
        Debug.DrawLine(points[6], points[7]);
    }
}