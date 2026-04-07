using UnityEngine;

public class KillTracker : MonoBehaviour
{
    public static KillTracker Instance { get; private set; }

    private int _killCount = 0;
    private bool _difficultyIncreased = false;
    private bool _bossTriggered = false;

    public int KillCount => _killCount;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void RegisterKill()
    {
        _killCount++;
        UIManager.Instance?.UpdateKillCount(_killCount);
        if (_killCount % 10 == 0)
        {
            playerControl.Instance?.AddSpreadCharge();
        }
        if (_killCount == 10 && !_difficultyIncreased)
        {
            _difficultyIncreased = true;
            ZombieSpawner.Instance?.IncreaseSpawnRate();
        }
        if (_killCount >= 50 && !_bossTriggered) 
        {
            _bossTriggered = true;
            ZombieSpawner.Instance?.SpawnBoss();
            UIManager.Instance?.ShowAlert("BOSS INCOMING!");
        }
    }
}