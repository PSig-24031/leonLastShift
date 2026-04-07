using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossController : MonoBehaviour //boss behavior, including movement, combat, health management, and player damage
{
    [Header("Stats")]
    public float maxHealth = 500f;
    public float moveSpeed = 1.5f;
    public float contactDamage = 25f;
    public float damageInterval = 1f;

    private float _currentHealth;
    private float _lastDamageTime;
    private Rigidbody2D _rb;
    private Transform _player;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;   // Disable gravity for top-down movement
        _rb.freezeRotation = true;    // Prevent physics - based rotation
        _currentHealth = maxHealth;
    }

    void Start()
    {
        _player = playerControl.Instance?.transform;
        UIManager.Instance?.ShowBossHealthBar(true);
        UIManager.Instance?.UpdateBossHealthBar(_currentHealth, maxHealth);
    }

    void FixedUpdate()
    {
        if (_player == null) return;
        Vector2 dir = (_player.position - transform.position).normalized; // Calculate direction to player and move toward them
        _rb.linearVelocity = dir * moveSpeed;

        SpriteRenderer sr = GetComponent<SpriteRenderer>(); // Flip sprite to face the player's direction
        if (sr != null)
        {
            if (dir.x < 0)
                sr.flipX = true;
            else
                sr.flipX = false;
        }
    }

    void OnCollisionStay2D(Collision2D other) //Damage player on contact, but only at specified intervals to prevent rapid damage
    {
        if (other.gameObject.CompareTag("Player") && Time.time > _lastDamageTime + damageInterval)
        {
            playerControl.Instance?.TakeDamage(contactDamage);
            _lastDamageTime = Time.time;
        }
    }

    public void TakeDamage(float amount) //Reduces the boss health by the specified amount and updates the UI. If health drops to 0 or below, triggers the Die() method.
    {
        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0f);
        UIManager.Instance?.UpdateBossHealthBar(_currentHealth, maxHealth);
        if (_currentHealth <= 0f) Die();
    }

    void Die()  //Handles boss death. Hides the health bar, triggers victory
    {
        UIManager.Instance?.ShowBossHealthBar(false);
        GameManager.Instance?.OnVictory();
        Destroy(gameObject);
    }
}