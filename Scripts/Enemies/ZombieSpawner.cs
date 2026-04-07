using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public static ZombieSpawner Instance { get; private set; }

    [Header("Prefabs")]
    public GameObject zombiePrefab;
    public GameObject bossPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 1.5f;      
    public int baseMaxZombies = 5;          
    public int maxZombiesAfterTen = 12;     
    public float spawnEdgeOffset = 1f;      

    private int _currentMaxZombies;
    private bool _bossSpawned = false;
    private readonly List<Transform> _activeZombies = new(); // Track active zombies for cleanup and count

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _currentMaxZombies = baseMaxZombies; // Start with the base max zombies until the kill milestone is reached
    }

    void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            while (_activeZombies.Count < _currentMaxZombies)
            {
                SpawnZombie();
                yield return new WaitForSeconds(0.2f); //Short delay between spawns to prevent all zombies from appearing at once
            }
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    void SpawnZombie()
    {
        if (zombiePrefab == null) return;
        Vector2 spawnPos = GetRandomEdgePosition(); // Get a random position along the edge of the screen, and then spawn a zombie with no rotation since zombies will rotate to face the player in their own script
        Instantiate(zombiePrefab, spawnPos, Quaternion.identity);
    }

    public void SpawnBoss()
    {
        if (_bossSpawned || bossPrefab == null) return;
        _bossSpawned = true;

        Camera cam = Camera.main;
        float topY = cam.orthographicSize + spawnEdgeOffset;
        Vector2 spawnPos = new Vector2(0f, topY);
        Instantiate(bossPrefab, spawnPos, Quaternion.identity);
    }

    Vector2 GetRandomEdgePosition()
    {
        Camera cam = Camera.main;
        float camH = cam.orthographicSize + spawnEdgeOffset;
        float camW = cam.orthographicSize * cam.aspect + spawnEdgeOffset;

        // Pick a random edge: 0=top, 1=bottom, 2=left, 3=right
        int edge = Random.Range(0, 4);
        switch (edge)
        {
            case 0: return new Vector2(Random.Range(-camW, camW), camH);   // top
            case 1: return new Vector2(Random.Range(-camW, camW), -camH);   // bottom
            case 2: return new Vector2(-camW, Random.Range(-camH, camH));   // left
            default: return new Vector2(camW, Random.Range(-camH, camH));   // right
        }
    }
    public void IncreaseSpawnRate() // Called when the player reaches 10 kills to increase difficulty
    {
        _currentMaxZombies = maxZombiesAfterTen;
        spawnInterval = Mathf.Max(0.5f, spawnInterval - 0.3f);
    }

    public void RegisterZombie(Transform t) => _activeZombies.Add(t);
    public void UnregisterZombie(Transform t) => _activeZombies.Remove(t);
    public int ActiveZombieCount => _activeZombies.Count;
}