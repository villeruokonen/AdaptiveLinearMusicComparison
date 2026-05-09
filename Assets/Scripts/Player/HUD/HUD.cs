using UnityEngine;

public class HUD : MonoBehaviour
{
    public DamageEffect DamageEffect => _damageEffect;

    [SerializeField] private DamageEffect _damageEffect;
}
