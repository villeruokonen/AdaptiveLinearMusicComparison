using UnityEngine;

public class WeaponModel : MonoBehaviour
{
    [SerializeField] private AK.Wwise.Event _gunShotEvent;
    [SerializeField] private ParticleSystem _bulletTrail;

    public void PlayShotEffects()
    {
        _gunShotEvent?.Post(gameObject);
        _bulletTrail.Play();
    }
}
