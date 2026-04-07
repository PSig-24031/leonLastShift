using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Zombie: MonoBehaviour
{
    [Header("Stats")]
    public float maxHealth = 50f;
    public float moveSpeed = 2f;
    public float contactDamage = 10f;
    public float damageInterval = 1f;

    private float _currentHealth;
    private float _lastDamageTime;
    private float _nextGrowlTime;
    private Rigidbody2D _rb;
    private Transform _player;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;
        _currentHealth = maxHealth;
    }

    void Start() //Find the player and register with the spawner so it can be tracked and cleaned up when the player dies or restarts the game
    {
        _player = playerControl.Instance?.transform;
        ZombieSpawner.Instance?.RegisterZombie(transform);
    }

    void FixedUpdate() // Move toward the player and rotate to face them
    {
        if (_player == null) return;
        Vector2 dir = (_player.position - transform.position).normalized;
        _rb.linearVelocity = dir * moveSpeed;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (Time.time > _nextGrowlTime)
        {
            AudioManager.Instance?.PlayZombieGrowl();
            _nextGrowlTime = Time.time + Random.Range(3f, 8f);
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            playerControl.Instance?.TakeDamage(contactDamage);
            ZombieSpawner.Instance?.UnregisterZombie(transform);
            KillTracker.Instance?.RegisterKill();
            Destroy(gameObject);
        }
    }

    public void TakeDamage(float amount)
    {
        _currentHealth -= amount;
        if (_currentHealth <= 0f) Die();

    }

    void Die() //register the kill and destroy the zombie
    {
        ZombieSpawner.Instance?.UnregisterZombie(transform);
        KillTracker.Instance?.RegisterKill();
        AudioManager.Instance?.PlayZombieDeath();
        Destroy(gameObject);
    }
}