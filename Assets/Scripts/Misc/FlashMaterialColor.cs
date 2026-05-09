using System.Collections;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class FlashMaterialColor : MonoBehaviour
{
    [SerializeField] private Color _flashColor;

    [SerializeField] private float _flashDuration = 0.1f;

    private Color _originalColor;

    private Material _material;

    private void Awake()
    {
        _material = GetComponent<Renderer>().material;
        _originalColor = _material.color;
    }

    private void OnDisable()
    {
        _material.color = _originalColor;
        _material.DOKill();
    }

    public void Flash()
    {
        if (!gameObject.activeInHierarchy)
            return;
        
        _material.DOKill();
        
        _material.DOColor(_flashColor, _flashDuration * 0.25f)
            .SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                _material.DOColor(_originalColor, _flashDuration * 0.75f);
            });
    }

}
