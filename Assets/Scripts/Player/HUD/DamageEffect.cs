using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class DamageEffect : MonoBehaviour
{
    [SerializeField] private Image _overlay;

    [SerializeField] private float _duration = 0.1f;

    public void ShowDamageFlash()
    {
        _overlay.DOKill();
        
        var color = _overlay.color;
        color.a = 1;
        _overlay.color = color;

        color.a = 0;
        _overlay.DOColor(color, _duration);
    }
}
