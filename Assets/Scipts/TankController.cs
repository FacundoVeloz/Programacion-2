using System.Security.Cryptography;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float turnSpeed = 60f;

    [Header("Turret Settings")]
    public Transform turretTransform;
    public Transform firePoint;
    public float turretRotationSpeed = 60f;

    [Header("Firing Settings")]
    public GameObject bulletPrefab;
    public float bulletForce = 1200f;
    public float fireCooldown = 1.5f;
    public float lastFireTime;

    [Header("FX & Audio")]
    public ParticleSystem fireVFX;
    public AudioSource fireAudioSource;
    public AudioClip fireClip;

    [Header("Movement Sound")]
    public AudioSource engineAudioSource;
    public AudioClip engineClip;
    public float minPitch = 0.8f;
    public float maxPitch = 1.5f;

    [Header("Camera Settings")]
    public Transform cameraFollowPoint;

    private Rigidbody rb;
    private Health playerHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        playerHealth = GetComponent<Health>();
        lastFireTime = -fireCooldown;

        if (Time.timeScale > 0f)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (engineAudioSource != null && engineClip != null)
        {
            engineAudioSource.clip = engineClip;
            engineAudioSource.loop = true;
            engineAudioSource.Play();
        }
    }

    void Update()
    {
        if (Time.timeScale <= 0f || (playerHealth != null && playerHealth.IsDead))
        {
            if (engineAudioSource != null && engineAudioSource.isPlaying)
                engineAudioSource.Pause();
            return;
        }

        if (engineAudioSource != null && engineClip != null && !engineAudioSource.isPlaying)
            engineAudioSource.UnPause();

        HandleMovement();
        HandleTurretRotation();
        HandleFiring();
        HandleEngineSound();
        HandleCamera();
    }

    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Vertical");    
        float turnInput = Input.GetAxis("Horizontal");  

        Vector3 moveDirection = transform.forward * moveInput * moveSpeed * Time.deltaTime;
        rb.MovePosition(rb.position + moveDirection);

        float turnAmount = turnInput * turnSpeed * Time.deltaTime;
        Quaternion turnRotation = Quaternion.Euler(0f, turnAmount, 0f);
        rb.MoveRotation(rb.rotation * turnRotation);
    }

    void HandleFiring()
    {
        if (Input.GetButtonDown("Fire1") && Time.time - lastFireTime >= fireCooldown)
        {
            lastFireTime = Time.time;

            if (bulletPrefab != null && firePoint != null)
            {
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
                Rigidbody brb = bullet.GetComponent<Rigidbody>();
                if (brb != null)
                    brb.AddForce(firePoint.forward * bulletForce, ForceMode.Impulse);

                Bullet bulletScript = bullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.targetTag = "Enemy";
                    bulletScript.owner = gameObject;
                }

                if (fireVFX != null) fireVFX.Play();
                if (fireAudioSource != null && fireClip != null)
                    fireAudioSource.PlayOneShot(fireClip);

                Destroy(bullet, 5f);
            }
        }
    }

    void HandleTurretRotation()
    {
        if (turretTransform == null) return;

        float mouseX = Input.GetAxis("Mouse X");
        turretTransform.Rotate(Vector3.up, -mouseX * turretRotationSpeed * Time.deltaTime);
    }

    void HandleEngineSound()
    {
        if (engineAudioSource == null) return;

        float moveInput = Mathf.Abs(Input.GetAxis("Vertical"));

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, moveInput);
        engineAudioSource.pitch = Mathf.Lerp(engineAudioSource.pitch, targetPitch, Time.deltaTime * 5f);

        float baseVolume = 0.25f;         
        float moveVolumeBoost = 0.05f;    
        float targetVolume = baseVolume + (moveInput * moveVolumeBoost);

        engineAudioSource.volume = Mathf.Lerp(engineAudioSource.volume, targetVolume, Time.deltaTime * 2f);
    }

    void HandleCamera()
    {
        if (cameraFollowPoint == null || Camera.main == null) return;

        Camera.main.transform.position = cameraFollowPoint.position;
        Camera.main.transform.rotation = cameraFollowPoint.rotation;
    }
}
