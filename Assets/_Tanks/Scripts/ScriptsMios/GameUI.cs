using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameUI : MonoBehaviour
{
    [Header("Referencias")]
    public Slider healthSlider;
    public Slider fireCooldownSlider;
    public TMP_Text enemiesText;

    [Header("Indicadores Minimalistas")]
    public TMP_Text healthValueText;
    public Image healthFillImage;
    public TMP_Text cooldownStatusText;
    public Image cooldownFillImage;

    [Header("Colores HUD")]
    public Color fullHealthColor = new Color(0.24f, 0.80f, 0.42f, 1f);
    public Color lowHealthColor = new Color(0.88f, 0.24f, 0.20f, 1f);
    public Color readyColor = new Color(0.28f, 0.82f, 0.48f, 1f);
    public Color reloadingColor = new Color(0.90f, 0.64f, 0.20f, 1f);

    [Header("Player y Enemigos")]
    public Health playerHealth;
    public TankController playerController;
    public EnemyTankAI[] enemies;

    private int lastDisplayedHealth = -1;
    private int lastDisplayedMaxHealth = -1;

    void Awake()
    {
        ResolvePlayerReferences();
    }

    void OnEnable()
    {
        ResolvePlayerReferences();
        if (playerHealth != null)
            playerHealth.OnHealthChanged += HandlePlayerHealthChanged;

        Health.OnAnyHealthDied += UpdateEnemiesText;
    }

    void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.OnHealthChanged -= HandlePlayerHealthChanged;

        Health.OnAnyHealthDied -= UpdateEnemiesText;
    }

    void Start()
    {
        if (playerHealth != null)
            UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.maxHealth);

        UpdateCooldownUI();
        UpdateEnemiesText();
    }

    void Update()
    {
        if (playerHealth != null &&
            (playerHealth.CurrentHealth != lastDisplayedHealth || playerHealth.maxHealth != lastDisplayedMaxHealth))
        {
            UpdateHealthUI(playerHealth.CurrentHealth, playerHealth.maxHealth);
        }

        UpdateCooldownUI();
    }

    private void ResolvePlayerReferences()
    {
        if (playerHealth == null || playerController == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                if (playerHealth == null) playerHealth = playerObj.GetComponent<Health>();
                if (playerController == null) playerController = playerObj.GetComponent<TankController>();
            }
        }
    }

    private void HandlePlayerHealthChanged(int current, int max)
    {
        UpdateHealthUI(current, max);
    }

    private void UpdateHealthUI(int current, int max)
    {
        int safeMax = Mathf.Max(1, max);
        int safeCurrent = Mathf.Clamp(current, 0, safeMax);

        lastDisplayedHealth = safeCurrent;
        lastDisplayedMaxHealth = safeMax;

        if (healthSlider != null)
        {
            healthSlider.minValue = 0f;
            healthSlider.maxValue = safeMax;
            healthSlider.value = safeCurrent;
        }

        if (healthValueText != null)
            healthValueText.text = $"{safeCurrent} / {safeMax}";

        if (healthFillImage != null)
            healthFillImage.color = Color.Lerp(lowHealthColor, fullHealthColor, (float)safeCurrent / safeMax);
    }

    private void UpdateCooldownUI()
    {
        if (playerController == null) return;

        float cd = Mathf.Max(0.01f, playerController.fireCooldown);
        float timeSinceLastShot = Time.time - playerController.lastFireTime;
        float progress = Mathf.Clamp01(timeSinceLastShot / cd);

        if (fireCooldownSlider != null)
        {
            fireCooldownSlider.minValue = 0f;
            fireCooldownSlider.maxValue = 1f;
            fireCooldownSlider.value = progress;
        }

        bool isReady = timeSinceLastShot >= cd;

        if (cooldownStatusText != null)
        {
            if (isReady)
                cooldownStatusText.text = "LISTO";
            else
                cooldownStatusText.text = $"{Mathf.Max(0f, cd - timeSinceLastShot):0.0}s";
        }

        if (cooldownFillImage != null)
            cooldownFillImage.color = isReady ? readyColor : reloadingColor;
    }

    public void UpdateEnemiesText()
    {
        if (enemiesText == null) return;

        enemies = FindObjectsByType<EnemyTankAI>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        int remaining = 0;

        for (int i = 0; i < enemies.Length; i++)
        {
            EnemyTankAI enemy = enemies[i];
            if (enemy == null || !enemy.gameObject.activeInHierarchy) continue;

            Health h = enemy.GetComponent<Health>();
            if (h != null && h.IsDead) continue;

            remaining++;
        }

        enemiesText.text = $"ENEMIGOS: {remaining}";
    }
}
