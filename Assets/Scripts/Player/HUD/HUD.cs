using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    public DamageEffect DamageEffect => _damageEffect;

    public Slider Healthbar => _healthbar;

    [SerializeField] private DamageEffect _damageEffect;
    [SerializeField] private Slider _healthbar;
}
