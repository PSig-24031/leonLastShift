using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class playerControl : MonoBehaviour
{
    public static playerControl Instance { get; private set; }

    [Header("Movement")]
    public float moveSpeed = 5f;

    [Header("Health")]
    public float maxHealth = 100f;
    private float _currentHealth;

    [Header("Shooting")]
    public GameObject bulletPrefab;
    public Transform firePoint;         
    public float fireRate = 0.3f;       
    private float _nextFireTime;

    [Header("Spread")]
    public float spreadAngle = 20f;
    private int _spreadCharges = 0;

    private Rigidbody2D _rb;
    private Vector2 _moveInput;
    private Camera _cam;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        _rb = GetComponent<Rigidbody2D>();
        _cam = Camera.main;
        _currentHealth = maxHealth;
    }

    void Update()
    {   //movement input and rotation to face mouse position
        _moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        Vector3 mouseWorld = _cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mouseWorld - transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        if (Input.GetMouseButton(0) && Time.time >= _nextFireTime)//shooting input and fire rate control
        {
            Shoot();
            _nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = _moveInput * moveSpeed;
        Camera cam = Camera.main;
        float camH = cam.orthographicSize;
        float camW = cam.orthographicSize * cam.aspect;

        Vector3 pos = transform.position; // Keep player within camera bounds
        pos.x = Mathf.Clamp(pos.x, -camW + 0.5f, camW - 0.5f);
        pos.y = Mathf.Clamp(pos.y, -camH + 0.5f, camH - 0.5f);
        transform.position = pos;
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        AudioManager.Instance?.PlayShoot();

        if (_spreadCharges > 0) // If player has spread charges, fire a 3 bullets spread
        {
            FireSpread(3, spreadAngle); 
            _spreadCharges--;           
        }
        else
        {
            FireSpread(1, spreadAngle); 
        }
    }

    void FireSpread(int bulletCount, float totalSpreadAngle)
    {
        if (bulletCount == 1)
        {
            SpawnBullet(0f);
            return;
        }

        float angleStep = totalSpreadAngle / (bulletCount - 1);// Calculate the starting angle so that the bullets are centered around the fire point's forward direction
        float startAngle = -totalSpreadAngle / 2f;

        for (int i = 0; i < bulletCount; i++) // Spawn each bullet with the appropriate angle offset
        {
            float angleOffset = startAngle + (angleStep * i);
            SpawnBullet(angleOffset);
        }
    }

    void SpawnBullet(float angleOffset)
    {
        Quaternion rotation = firePoint.rotation * Quaternion.Euler(0f, 0f, angleOffset); // Rotate the bullet by the specified angle offset from the fire point's rotation
        //like when firing straight, angleOffset is 0, so it spawns with firePoint's rotation. When firing with spread, angleOffset will be negative for left bullets and positive for right bullets, creating a spread effect.
        Instantiate(bulletPrefab, firePoint.position, rotation);
    }
    public void AddSpreadCharge()
    {
        _spreadCharges++;
    }

    public void TakeDamage(float amount)
    {
        _currentHealth -= amount;
        _currentHealth = Mathf.Max(_currentHealth, 0f);
        UIManager.Instance?.UpdateHealthBar(_currentHealth, maxHealth);

        if (_currentHealth <= 0f)
            GameManager.Instance?.OnPlayerDeath();
        AudioManager.Instance?.PlayPlayerHurt();
    }

    public void Heal(float amount)
    {
        _currentHealth = Mathf.Min(_currentHealth + amount, maxHealth);
        UIManager.Instance?.UpdateHealthBar(_currentHealth, maxHealth);
    }
}