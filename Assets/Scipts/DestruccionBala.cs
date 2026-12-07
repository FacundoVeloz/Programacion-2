using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 5f;
    public int damage = 10;
    public string targetTag;

    [HideInInspector]
    public GameObject owner;

    private bool hasHit;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        // Ignorar colisiones con el propio tanque que disparó el proyectil
        if (owner != null && (collision.transform == owner.transform || collision.transform.IsChildOf(owner.transform)))
            return;

        hasHit = true;

        Health targetHealth = collision.collider.GetComponentInParent<Health>();
        if (targetHealth != null && !targetHealth.IsDead && IsValidTarget(collision.collider, targetHealth))
        {
            targetHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }

    private bool IsValidTarget(Collider hitCollider, Health targetHealth)
    {
        if (string.IsNullOrEmpty(targetTag))
            return false;

        // Proteger al jugador frente a proyectiles destinados a enemigos
        if (targetTag == "Enemy" && targetHealth.CompareTag("Player"))
            return false;

        return hitCollider.CompareTag(targetTag) || targetHealth.CompareTag(targetTag);
    }
}
