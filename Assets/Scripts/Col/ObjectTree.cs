using UnityEngine;

public class ObjectTree<T>
{
    CCell<T> m_cell; // 登録空間
    T m_object; // 判定対象のオブジェ
    ObjectTree<T> m_prevTree; // 前の ObjectTree
    ObjectTree<T> m_NextTree; // 次の ObjectTree

    // 自らリストから外れる
    public bool Remove()
    {
        // すでに逸脱してるなら終了
        if (m_cell == null) return false;

        // 自分を登録している空間に通知
        if(m_cell->OnRemove(this))
    }
}