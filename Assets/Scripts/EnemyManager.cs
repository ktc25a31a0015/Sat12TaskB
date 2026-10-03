using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private MeshRenderer _meshRenderer;

    [SerializeField] private Material _whiteM;
    [SerializeField] private Material _yellowM;
    [SerializeField] private Material _redM;

    private Coroutine _coroutine;

    private bool _hitting;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        SetMaterial(false);
    }

    public void SetMaterial(bool select)
    {
        if (_hitting) return;

        _meshRenderer.material = select ? _yellowM : _whiteM;
    }

    public void HitBullet()
    {
        if (_coroutine != null)
        {
            StopCoroutine(_coroutine);
        }

        _coroutine = StartCoroutine(HitCoroutine());
    }

    private IEnumerator HitCoroutine()
    {
        _hitting = true;
        _meshRenderer.material = _redM;

        yield return new WaitForSeconds(0.5f);

        _meshRenderer.material = _whiteM;
        _hitting = false;
    }
}