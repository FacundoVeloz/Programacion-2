using System;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [Header("Vida del tanque")]
    [Min(1)]
    public int maxHealth = 100;

    [Tooltip("Vida inicial al iniciar la escena. Si es <= 0, inicia con maxHealth.")]
    public int initialHealth = 0;

    [Header("Daño recibido")]
    [Tooltip("Si es > 0, sobrescribe el daño recibido por cada impacto de proyectil.")]
    public int incomingProjectileDamage = 0;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public bool IsDead => isDead;

    [Header("UI de Vida")]
    public Image healthBarFill;
    [Tooltip("Objeto raíz de la barra de vida flotante (se oculta al morir).")]
    public GameObject healthBarRoot;

    [Header("Muerte y Explosión")]
    public GameObject explosionPrefab;
    public float explosionDestroyDelay = 4f;

    public event Action OnDie;
    public event Action<int, int> OnHealthChanged;
    public static event Action OnAnyHealthDied;

    void Awake()
    {
        maxHealth = Mathf.Max(1, maxHealth);
        int startHealth = initialHealth > 0 ? Mathf.Min(initialHealth, maxHealth) : maxHealth;
        currentHealth = startHealth;
        isDead = false;

        UpdateHealthBar();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        int appliedDamage = incomingProjectileDamage > 0 ? incomingProjectileDamage : Mathf.Max(0, amount);
        if (appliedDamage <= 0) return;

        currentHealth = Mathf.Max(0, currentHealth - appliedDamage);
        Debug.Log($"{gameObject.name} recibió {appliedDamage} de daño. Vida actual: {currentHealth}/{maxHealth}");

        UpdateHealthBar();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (isDead || amount <= 0) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        Debug.Log($"{gameObject.name} curado. Vida actual: {currentHealth}/{maxHealth}");

        UpdateHealthBar();
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"{gameObject.name} destruido!");

        if (healthBarRoot != null)
            healthBarRoot.SetActive(false);

        EnemyTankAI ai = GetComponent<EnemyTankAI>();
        if (ai != null)
            ai.StopAI();

        Collider[] colliders = GetComponentsInChildren<Collider>();
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        SpawnExplosion();

        gameObject.SetActive(false);

        OnDie?.Invoke();
        OnAnyHealthDied?.Invoke();
    }

    void SpawnExplosion()
    {
        if (explosionPrefab == null) return;

        GameObject explosion = Instantiate(explosionPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

        ParticleSystem[] particles = explosion.GetComponentsInChildren<ParticleSystem>(true);
        for (int i = 0; i < particles.Length; i++)
            particles[i].Play();

        AudioSource[] audios = explosion.GetComponentsInChildren<AudioSource>(true);
        for (int i = 0; i < audios.Length; i++)
            audios[i].Play();

        Destroy(explosion, Mathf.Max(1f, explosionDestroyDelay));
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            float fillValue = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
            healthBarFill.fillAmount = Mathf.Clamp01(fillValue);
        }
    }
}
