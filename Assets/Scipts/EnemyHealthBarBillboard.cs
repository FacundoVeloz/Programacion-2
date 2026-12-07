using UnityEngine;

public class EnemyHealthBarBillboard : MonoBehaviour
{
    private Camera cachedCamera;
    private Canvas worldCanvas;
    private Health ownerHealth;

    void Awake()
    {
        worldCanvas = GetComponentInChildren<Canvas>(true);
        ownerHealth = GetComponentInParent<Health>();

        if (ownerHealth != null)
            ownerHealth.OnDie += HandleOwnerDied;
    }

    void OnDestroy()
    {
        if (ownerHealth != null)
            ownerHealth.OnDie -= HandleOwnerDied;
    }

    void LateUpdate()
    {
        if (cachedCamera == null)
            cachedCamera = Camera.main;

        if (cachedCamera == null) return;

        if (worldCanvas != null && worldCanvas.worldCamera != cachedCamera)
            worldCanvas.worldCamera = cachedCamera;

        transform.forward = cachedCamera.transform.forward;
    }

    private void HandleOwnerDied()
    {
        gameObject.SetActive(false);
    }
}
