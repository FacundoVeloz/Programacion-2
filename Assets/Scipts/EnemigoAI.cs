using UnityEngine;
using System.Collections;

public class EnemyTankAI : MonoBehaviour
{
    [Header("References")]
    public Transform turretPivot;
    public Transform firePoint;
    public GameObject bulletPrefab;
    public Transform player;

    [Header("Movement Settings")]
    public float moveForce = 4000f;
    public float turnSpeed = 2f;
    public float patrolRadius = 25f;
    public float waitTime = 3f;
    public float stopDistance = 5f;

    [Header("Combat Settings")]
    public float visionRange = 30f;
    public float fireCooldown = 2f;
    public float bulletForce = 1200f;

    [Header("Audio & FX")]
    public AudioSource fireAudioSource;
    public AudioClip fireClip;
    public AudioSource engineAudioSource;
    public AudioClip engineClip;
    public float minPitch = 0.8f;
    public float maxPitch = 1.5f;

    [Header("Debug")]
    public bool debugLogs = true;
    public bool drawGizmosLineToPlayer = true;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Vector3 patrolTarget;
    private float lastFireTime;
    private bool chasingPlayer;
    private bool waiting;
    private bool isStopped;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        startPosition = transform.position;
        SetNewPatrolPoint();

        if (engineAudioSource != null && engineClip != null)
        {
            engineAudioSource.clip = engineClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
        }
    }

    void FixedUpdate()
    {
        if (isStopped || Time.timeScale <= 0f) return;

        if (player == null)
        {
            Patrol();
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        bool playerInRange = distanceToPlayer <= visionRange;

        if (playerInRange)
        {
            chasingPlayer = true;
            ChasePlayer();
        }
        else
        {
            chasingPlayer = false;
            Patrol();
        }

        LimitMaxSpeed(8f);
        HandleEngineSound();
    }

    void Patrol()
    {
        if (waiting) return;

        Vector3 direction = (patrolTarget - transform.position);
        direction.y = 0;

        if (direction.magnitude < 2f)
        {
            StartCoroutine(WaitAndSetNewTarget());
            return;
        }

        Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.fixedDeltaTime);

        if (rb.linearVelocity.magnitude < 8f)
            rb.AddForce(transform.forward * moveForce * Time.fixedDeltaTime, ForceMode.Force);
    }

    IEnumerator WaitAndSetNewTarget()
    {
        waiting = true;
        yield return new WaitForSeconds(waitTime);
        SetNewPatrolPoint();
        waiting = false;
    }

    void SetNewPatrolPoint()
    {
        Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
        patrolTarget = startPosition + new Vector3(randomCircle.x, 0, randomCircle.y);
    }

    void ChasePlayer()
    {
        if (player == null) return;

        Vector3 direction = (player.position - transform.position);
        direction.y = 0;

        Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnSpeed * Time.fixedDeltaTime);

        if (direction.magnitude > stopDistance)
        {
            if (rb.linearVelocity.magnitude < 8f)
                rb.AddForce(transform.forward * moveForce * Time.fixedDeltaTime, ForceMode.Force);
        }

        RotateTurretToPlayer();

        if (Time.time - lastFireTime >= fireCooldown)
        {
            Fire();
            lastFireTime = Time.time;
        }
    }

    void RotateTurretToPlayer()
    {
        if (turretPivot == null || player == null) return;

        Vector3 dirToPlayer = player.position - turretPivot.position;
        dirToPlayer.y = 0;

        if (dirToPlayer.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dirToPlayer.normalized);
            turretPivot.rotation = Quaternion.Slerp(turretPivot.rotation, targetRot, turnSpeed * 3f * Time.fixedDeltaTime);
        }
    }

    void Fire()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        Rigidbody brb = bullet.GetComponent<Rigidbody>();
        if (brb != null)
            brb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);

        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.targetTag = "Player";
            bulletScript.owner = gameObject;
        }

        if (fireAudioSource != null && fireClip != null)
            fireAudioSource.PlayOneShot(fireClip, 3f);

        Destroy(bullet, 5f);
    }

    void HandleEngineSound()
    {
        if (engineAudioSource == null) return;

        float speed = rb.linearVelocity.magnitude;

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, speed / 8f);
        engineAudioSource.pitch = Mathf.Lerp(engineAudioSource.pitch, targetPitch, Time.deltaTime * 3f);

        float baseVolume = 0.50f;
        float moveVolumeBoost = 0.15f;
        float targetVolume = baseVolume + Mathf.Clamp01(speed / 16f) * moveVolumeBoost;

        engineAudioSource.volume = Mathf.Lerp(engineAudioSource.volume, targetVolume, Time.deltaTime * 2f);
    }

    void LimitMaxSpeed(float maxSpeed)
    {
        if (rb.linearVelocity.magnitude > maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
    }

    public void StopAI()
    {
        if (isStopped) return;
        isStopped = true;
        waiting = false;
        chasingPlayer = false;
        StopAllCoroutines();

        if (rb != null && !rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        if (engineAudioSource != null && engineAudioSource.isPlaying)
            engineAudioSource.Stop();

        enabled = false;
    }
}
