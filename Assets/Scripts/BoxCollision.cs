using UnityEngine;

public class BoxCollision : MonoBehaviour
{
    [SerializeField] private Vector3 _size;
    public Vector3 Size => _size;

    private BoxCollisionManager _manager;

    private void Awake()
    {
        _manager = FindAnyObjectByType<BoxCollisionManager>();

        if (_manager == null || !_manager.IsStarted) return;

        _manager.AddCol(this);
    }

    private void OnDestroy()
    {
        if (_manager != null)
        {
            _manager.RemoveCol(this);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(transform.position, _size * 2);
    }

    public void OnHit(BoxCollision other)
    {
        Debug.Log($"{gameObject.name} in hit {other.name}");
    }
}