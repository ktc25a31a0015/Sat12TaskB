using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private MeshRenderer _meshRenderer;

    [SerializeField] private Material _whiteM;
    [SerializeField] private Material _yellowM;
    [SerializeField] private Material _redM;

    private Coroutine _hitCoroutine;
    private Coroutine _moveCoroutine;

    private bool _capturing;
    private bool _hitting;

    private Vector3 _basePos;
    private Vector3 _beforePos;
    private Vector3 _targetPos;
    private float _duration;
    private float _elapsed;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        SetMaterial();

        _moveCoroutine = StartCoroutine(MoveCoroutine());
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
        if (_hitCoroutine != null)
        {
            StopCoroutine(_hitCoroutine);
        }

        _hitCoroutine = StartCoroutine(HitCoroutine());
    }

    private IEnumerator HitCoroutine()
    {
        _hitting = true;

        SetMaterial();

        float elapsed = 0.5f;
        while (elapsed > 0f)
        {
            elapsed -= Time.deltaTime;

            Vector3 vibe = Vector3.zero;
            vibe.x = Random.Range(-0.2f, 0.2f);
            vibe.y = Random.Range(-0.2f, 0.2f);
            transform.position = _basePos + vibe;

            yield return new WaitForSeconds(0.02f);
        }

        transform.position = _basePos;

        _hitting = false;

        SetMaterial();

        if (_moveCoroutine != null)
        {
            StopCoroutine(_moveCoroutine);
        }

        _moveCoroutine = StartCoroutine(MoveCoroutine());
    }

    private IEnumerator MoveCoroutine()
    {
        _basePos = transform.position;
        _targetPos = transform.position;
        _elapsed = 0f;
        _duration = 0f;

        while (!_hitting)
        {
            if (_elapsed >= _duration)
            {
                _beforePos = _targetPos;

                _targetPos.x = Random.Range(-5f, 5f);
                _targetPos.y = Random.Range(-3f, 3f);
                _targetPos.z = Random.Range(-5f, 5f);

                _targetPos += _basePos;

                _duration = Random.Range(3f, 7f);
                _elapsed = 0f;
            }

            _elapsed += Time.deltaTime;

            transform.position = Vector3.Lerp(_beforePos, _targetPos, _elapsed / _duration);

            yield return null;
        }

        _moveCoroutine = null;
    }
}