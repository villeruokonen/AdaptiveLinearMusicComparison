using UnityEngine;
using System.Collections;

public class CombatMusicManager : MonoBehaviour
{
    enum MusicIntensity : byte
    {
        OutOfCombat,
        Low,
        Medium,
        High
    }

    [SerializeField] private RoundManager _roundManager;

    [SerializeField] private AK.Wwise.Event _playMusicEvent;

    [SerializeField] private AK.Wwise.State _musicStateIntensityLow;
    [SerializeField] private AK.Wwise.State _musicStateIntensityMedium;
    [SerializeField] private AK.Wwise.State _musicStateIntensityHigh;
    [SerializeField] private AK.Wwise.State _musicStateOutOfCombat;

    [SerializeField, Min(0.1f)] private float _intensityUpdateInterval = 0.25f;
    [SerializeField, Range(0f, 1f)] private float _mediumThreshold = 0.35f;
    [SerializeField, Range(0f, 1f)] private float _highThreshold = 0.7f;
    [SerializeField, Min(1)] private int _maxEnemiesForIntensity = 6;

    private static readonly WaitForSeconds _fallbackUpdateInterval = new WaitForSeconds(0.25f);

    private Coroutine _intensityRoutine;
    private MusicIntensity? _currentIntensity;
    private int _growthRound = -1;
    private MusicIntensity _maxIntensityThisRound = MusicIntensity.OutOfCombat;

    private void Start()
    {
        AkUnitySoundEngine.RegisterGameObj(gameObject);

        if (_roundManager != null)
            _roundManager.OnRoundNumberChanged.AddListener(OnRoundNumberChanged);

        if (_playMusicEvent != null && _playMusicEvent.IsValid())
            _playMusicEvent.Post(gameObject);
        
        ApplyIntensity(MusicIntensity.OutOfCombat);

        UpdateIntensityFromGameplay();
        _intensityRoutine = StartCoroutine(UpdateIntensityRoutine());
    }

    private void OnDestroy()
    {
        if (_roundManager != null)
            _roundManager.OnRoundNumberChanged.RemoveListener(OnRoundNumberChanged);

        if (_intensityRoutine != null)
            StopCoroutine(_intensityRoutine);

        _intensityRoutine = null;
    }

    private IEnumerator UpdateIntensityRoutine()
    {
        WaitForSeconds updateWait = _intensityUpdateInterval > 0f
            ? new WaitForSeconds(_intensityUpdateInterval)
            : _fallbackUpdateInterval;

        while (true)
        {
            UpdateIntensityFromGameplay();
            yield return updateWait;
        }
    }

    private void OnRoundNumberChanged(int _)
    {
        UpdateIntensityFromGameplay();
    }

    private void UpdateIntensityFromGameplay()
    {
        if (_roundManager == null)
            return;

        int livingEnemies = Mathf.Max(0, _roundManager.NumLivingEnemiesForIntensity);

        if (livingEnemies == 0)
        {
            // All enemies dead -> force out of combat and reset hysteresis
            _growthRound = -1;
            _maxIntensityThisRound = MusicIntensity.OutOfCombat;
            ApplyIntensity(MusicIntensity.OutOfCombat);
            return;
        }

        // Intensity now based on absolute living enemy count, not expected total.
        float combatPressure = Mathf.Clamp01((float)livingEnemies / Mathf.Max(1, _maxEnemiesForIntensity));
        MusicIntensity nextIntensity = EvaluateIntensity(combatPressure, _roundManager.RoundNumber);

        int currentRound = _roundManager.RoundNumber;

        // If we've entered a new round, start hysteresis from the current
        // applied intensity so intensity won't decrease during this round.
        if (_growthRound != currentRound)
        {
            _growthRound = currentRound;
            _maxIntensityThisRound = _currentIntensity ?? MusicIntensity.Low;
        }

        // Allow intensity to grow within the round, but prevent decreases.
        MusicIntensity allowedIntensity = nextIntensity;
        if (_maxIntensityThisRound < nextIntensity)
        {
            _maxIntensityThisRound = nextIntensity;
        }
        else
        {
            allowedIntensity = _maxIntensityThisRound;
        }

        ApplyIntensity(allowedIntensity);
    }

    private MusicIntensity EvaluateIntensity(float combatPressure, int round)
    {
        // Later rounds stay more energetic even when the enemy count dips.
        float roundBonus = Mathf.Min(0.15f, Mathf.Max(0, round - 1) * 0.01f);
        float intensityScore = combatPressure + roundBonus;

        if (intensityScore >= _highThreshold)
            return MusicIntensity.High;

        if (intensityScore >= _mediumThreshold)
            return MusicIntensity.Medium;

        return MusicIntensity.Low;
    }

    private void ApplyIntensity(MusicIntensity intensity)
    {
        if (_currentIntensity.HasValue && _currentIntensity.Value == intensity)
            return;

        _currentIntensity = intensity;

        switch (intensity)
        {
            case MusicIntensity.OutOfCombat:
                _musicStateOutOfCombat?.SetValue();
                break;
            case MusicIntensity.Low:
                _musicStateIntensityLow?.SetValue();
                break;
            case MusicIntensity.Medium:
                _musicStateIntensityMedium?.SetValue();
                break;
            case MusicIntensity.High:
                _musicStateIntensityHigh?.SetValue();
                break;
        }
    }
}
