using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class FlashMaterialColor : MonoBehaviour
{
    [SerializeField] private Color _flashColor;

    [SerializeField] private float _flashDuration = 0.1f;

    private Color _originalColor;

    private Material _material;

    private Coroutine _flashRoutine;

    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
        _originalColor = _material.color;
    }

    private void OnDisable()
    {
        _flashRoutine = null;
        _material.color = _originalColor;
    }

    public void Flash()
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);

        _flashRoutine = StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        yield return LerpColor(_material.color, _flashColor, _flashDuration * 0.25f);
        yield return LerpColor(_flashColor, _originalColor, _flashDuration * 0.75f);
        _flashRoutine = null;
    }

    private IEnumerator LerpColor(Color from, Color to, float duration)
    {
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            _material.color = Color.Lerp(from, to, t / duration);
            yield return null;
        }

        _material.color = to;
    }
}
