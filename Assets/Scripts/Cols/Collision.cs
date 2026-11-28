using UnityEngine;

public class Collision : MonoBehaviour
{
    [SerializeField] private bool _isStatic;
    public bool IsStatic => _isStatic;

    [SerializeField] private float _radius;
    public float Radius => _radius;

    public void OnHit()
    {
        Debug.Log(gameObject.name);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(transform.position, Radius);
    }
}