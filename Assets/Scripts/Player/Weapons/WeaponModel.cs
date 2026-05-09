using UnityEngine;

public class WeaponModel : MonoBehaviour
{
    [SerializeField] private AudioClip _shotSound;
    [SerializeField] private ParticleSystem _bulletTrail;

    public void PlayShotEffects()
    {
        AudioSource.PlayClipAtPoint(_shotSound, transform.position);
        _bulletTrail.Play();
    }
}
