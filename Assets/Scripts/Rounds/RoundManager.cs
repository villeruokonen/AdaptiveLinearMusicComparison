using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Events;

public class RoundManager : NetworkBehaviour
{

    public int RoundNumber
    {
        get => _roundNumberNV.Value;
        set
        {
            if (IsServer)
                _roundNumberNV.Value = value;
        }
    }

    public int NumLivingEnemies => _spawner.GetNumLivingEnemies();

    private readonly NetworkVariable<int> _roundNumberNV = new(1);

    [SerializeField] private SpawnerManager _spawner;

    [Tooltip("Parameter is the new number")]
    public UnityEvent<int> OnRoundNumberChanged = new();

    public int GetNumEnemies(int roundNumber)
    {
        const int baseCount = 10;
        const float difficulty = 0.077f;

        return Mathf.FloorToInt(baseCount * Mathf.Pow(1 + difficulty, roundNumber - 1));
    }

    public override void OnNetworkSpawn()
    {
        _roundNumberNV.OnValueChanged += (oldNum, newNum) => OnRoundNumberChanged.Invoke(newNum);
        OnRoundNumberChanged.Invoke(RoundNumber);

        if (IsServer)
        {
            StartCoroutine(RoundRoutine());
        }
    }

    private IEnumerator RoundRoutine()
    {
        while (true)
        {
            int round = RoundNumber;
            int numEnemies = GetNumEnemies(round);

            _spawner.SpawnEnemies(numEnemies);

            while (_spawner.GetNumRemainingEnemiesToSpawn() > 0)
            {
                yield return new WaitForSeconds(1);
            }

            while (_spawner.GetNumLivingEnemies() > 0)
            {
                yield return new WaitForSeconds(1);
            }

            Debug.Log("Round complete");

            RoundNumber++;

            foreach (var player in FindObjectsByType<Player>(default))
            {
                if (player.Health.IsDead)
                    player.Health.ResetHealth();
            }

            yield return new WaitForSeconds(3);
        }
    }
}
