using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageEffect : MonoBehaviour
{
    [SerializeField] private Image _overlay;

    [SerializeField] private float _duration = 0.1f;

    private Coroutine _fadeRoutine;

    public void ShowDamageFlash()
    {
        if (_fadeRoutine != null)
            StopCoroutine(_fadeRoutine);

        _fadeRoutine = StartCoroutine(FadeRoutine());
    }

    private IEnumerator FadeRoutine()
    {
        var color = _overlay.color;

        for (float t = 0; t < _duration; t += Time.deltaTime)
        {
            color.a = 1 - t / _duration;
            _overlay.color = color;
            yield return null;
        }

        color.a = 0;
        _overlay.color = color;
        _fadeRoutine = null;
    }
}
