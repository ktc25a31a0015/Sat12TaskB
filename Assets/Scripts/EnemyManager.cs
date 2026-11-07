using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private MeshRenderer _meshRenderer;

    [SerializeField] private Material _whiteM;
    [SerializeField] private Material _yellowM;
    [SerializeField] private Material _redM;

    private Coroutine _coroutine;

    private bool _capturing;
    private bool _hitting;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        SetMaterial();
    }

    private void SetMaterial()
    {
        _meshRenderer.material = _hitting ? _yellowM : _capturing ? _redM : _whiteM;
    }

    public void SetCapture(bool capture)
    {
        _capturing = capture;

        SetMaterial();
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

        SetMaterial();

        yield return new WaitForSeconds(0.5f);

        _hitting = false;

        SetMaterial();
    }
}