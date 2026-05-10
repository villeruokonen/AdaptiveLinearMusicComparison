using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : MonoBehaviour
{
    public int RoundNumber { get; private set; } = 1;

    public int NumLivingEnemies => _spawner.GetNumLivingEnemies();

    public int NumLivingEnemiesForIntensity => _spawner.GetNumLivingEnemiesForIntensity();

    private readonly NetworkVariable<int> _roundNumberNV = new(1);

    [SerializeField] private SpawnerManager _spawner;

    [Tooltip("Parameter is the new number")]
    public UnityEvent<int> OnRoundNumberChanged = new();

    public int GetNumEnemies(int roundNumber)
    {
        const int baseCount = 10;
        const float difficulty = 0.08f;

        return Mathf.FloorToInt(baseCount * Mathf.Pow(1 + difficulty, roundNumber - 1));
    }

    public void Start()
    {
        OnRoundNumberChanged.Invoke(RoundNumber);
        StartCoroutine(RoundRoutine());
    }

    private IEnumerator RoundRoutine()
    {
        while (true)
        {
            int round = RoundNumber;
            int numEnemies = GetNumEnemies(round);

            _spawner.SpawnEnemies(numEnemies, round);

            while (_spawner.GetNumRemainingEnemiesToSpawn() > 0)
            {
                yield return new WaitForSeconds(3);
            }

            while (_spawner.GetNumLivingEnemies() > 0)
            {
                yield return new WaitForSeconds(3);
            }

            RoundNumber++;
            OnRoundNumberChanged.Invoke(RoundNumber);

            foreach (var player in FindObjectsByType<Player>(default))
            {
                if (player.Health.IsDead)
                    player.Health.ResetHealth();
            }

            yield return new WaitForSeconds(3);
        }
    }
}
