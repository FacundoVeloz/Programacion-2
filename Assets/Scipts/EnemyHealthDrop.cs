using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyHealthDrop : MonoBehaviour
{
    [Header("Aparición de Objeto de Curación")]
    [Range(0f, 100f)]
    [Tooltip("Probabilidad de aparición al destruir al enemigo (0% a 100%).")]
    public float dropChance = 50f;

    [Min(1)]
    [Tooltip("Cantidad de vida que recupera el objeto al ser recogido.")]
    public int healAmount = 25;

    [Tooltip("Prefab del objeto de curación (VidaPowerUp).")]
    public GameObject healthPickupPrefab;

    [Tooltip("Altura sobre la posición del enemigo donde aparece el objeto.")]
    public float spawnHeight = 1.2f;

    [Tooltip("Desplazamiento adicional respecto de la posición del enemigo.")]
    public Vector3 spawnOffset = Vector3.zero;

    private Health ownerHealth;
    private bool hasDropped;

    void Awake()
    {
        ownerHealth = GetComponent<Health>();
        if (ownerHealth != null)
            ownerHealth.OnDie += HandleOwnerDied;
    }

    void OnDestroy()
    {
        if (ownerHealth != null)
            ownerHealth.OnDie -= HandleOwnerDied;
    }

    private void HandleOwnerDied()
    {
        if (hasDropped || healthPickupPrefab == null) return;
        hasDropped = true;

        float roll = Random.Range(0f, 100f);
        if (roll > dropChance) return;

        Vector3 spawnPos = transform.position + new Vector3(spawnOffset.x, spawnHeight + spawnOffset.y, spawnOffset.z);
        GameObject pickup = Instantiate(healthPickupPrefab, spawnPos, Quaternion.identity);

        HealthPowerUp powerUp = pickup.GetComponent<HealthPowerUp>();
        if (powerUp != null)
            powerUp.ConfigureHealing(healAmount);
    }
}
