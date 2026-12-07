using UnityEngine;

public class HealthPowerUp : MonoBehaviour
{
    [Header("Configuración del PowerUp")]
    [SerializeField, Tooltip("Cantidad de vida que se le suma al jugador.")]
    private int healingAmount = 20;

    [SerializeField, Tooltip("Partículas que se reproducen al recogerlo.")]
    private ParticleSystem collectFX;

    private bool collected;

    public void ConfigureHealing(int amount)
    {
        if (amount > 0)
            healingAmount = amount;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 50f * Time.time, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        Health health = other.GetComponentInParent<Health>();
        bool isPlayer = other.CompareTag("Player") || (health != null && health.CompareTag("Player"));

        if (!isPlayer || health == null || health.IsDead)
            return;

        collected = true;
        health.Heal(healingAmount);

        if (collectFX != null)
        {
            ParticleSystem fx = Instantiate(collectFX, transform.position, Quaternion.identity);
            Destroy(fx.gameObject, 3f);
        }

        Destroy(gameObject);
    }
}