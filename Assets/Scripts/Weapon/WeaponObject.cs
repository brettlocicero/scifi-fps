using Unity.Cinemachine;
using UnityEngine;

public class WeaponObject : MonoBehaviour
{
    [Header("References")]
    [SerializeField] WeaponSO weapon;
    [SerializeField] Transform aim;
    [SerializeField] Transform muzzle;
    [SerializeField] Animator animator;
    [SerializeField] Animation animation;

    [Header("VFX")]
    [SerializeField] ParticleSystem fireParticles;
    [SerializeField] GameObject bulletHole;

    float nextFireTime;
    CinemachineImpulseSource impulse;
    PlayerController playerController;
    CharacterController controller;
    AudioSource audioSource;
    LineRenderer tracer;

    void Start()
    {
        InitReferences();
        tracer.enabled = false;
    }

    void InitReferences()
    {
        impulse = GetComponent<CinemachineImpulseSource>();
        playerController = GetComponentInParent<PlayerController>();
        controller = GetComponentInParent<CharacterController>();
        audioSource = GetComponent<AudioSource>();
        tracer = GetComponent<LineRenderer>();

    }

    void Update()
    {
        HandleFire();
        HandleAnimation();
    }
    
    void LateUpdate()
    {
        if (tracer.enabled)
        {
            tracer.SetPosition(0, muzzle.position);
        }
    }

    void HandleFire()
    {
        bool wantsToFire = weapon.automatic ? 
            InputManager.Actions.Player.Attack.IsPressed() : 
            InputManager.Actions.Player.Attack.WasPressedThisFrame();

        if (wantsToFire && Time.time >= nextFireTime)
        {
            Fire();
        }
    }

    void Fire()
    {
        animation.Rewind();

        nextFireTime = Time.time + weapon.fireRate;

        Vector2 spread = (1f - weapon.accuracy) * weapon.maxSpread * Random.insideUnitCircle;
        Vector3 direction = aim.rotation * Quaternion.Euler(spread.y, spread.x, 0f) * Vector3.forward;

        Vector3 end = aim.position + direction * weapon.range;

        if (Physics.Raycast(aim.position, direction, out RaycastHit hit, weapon.range))
        {
            // target.TakeDamage(weapon.damage);
            SpawnBulletHole(hit);
            end = hit.point;
        }

        playerController.AddRecoil(new Vector2(Random.Range(-0.5f, 0.5f), 1f) * weapon.recoil);

        PlayTracer(end);
        PlayFireVFX();
    }

    void PlayFireVFX()
    {
        Vector3 kick = new Vector3(0f, 0f, -0.05f);
        impulse.GenerateImpulseWithVelocity(kick * weapon.recoil);

        animation.Play(weapon.attackAnimation.name);
        if (fireParticles) fireParticles.Play();

        if (weapon.attackSound)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(weapon.attackSound);
        }
    }

    void SpawnBulletHole(RaycastHit hit)
    {
        Quaternion rotation = Quaternion.LookRotation(-hit.normal);
        GameObject hole = Instantiate(bulletHole, hit.point + hit.normal * 0.01f, rotation);

        Destroy(hole, 10f);
    }

    void PlayTracer(Vector3 end)
    {
        tracer.SetPosition(1, end);
        tracer.enabled = true;

        CancelInvoke(nameof(HideTracer));
        Invoke(nameof(HideTracer), 0.05f);
    }

    void HideTracer()
    {
        tracer.enabled = false;
    }

    void HandleAnimation()
    {
        float speedDamping = 0.1f;
        float speed = Vector3.ProjectOnPlane(controller.velocity, Vector3.up).magnitude;
        float target = controller.isGrounded ? Mathf.Clamp01(speed) : 0f;

        animator.SetFloat("Speed", target, speedDamping, Time.deltaTime);
    }
}