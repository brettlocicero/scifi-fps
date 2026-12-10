using UnityEngine;

public class WeaponObject : MonoBehaviour
{
    [Header("References")]
    [SerializeField] WeaponSO weapon;
    [SerializeField] Transform aim;
    [SerializeField] CharacterController controller;
    [SerializeField] Animator animator;
    [SerializeField] Animation animation;

    [Header("VFX")]
    [SerializeField] ParticleSystem fireParticles;

    float nextFireTime;
    AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleFire();
        HandleAnimation();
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

        if (Physics.Raycast(aim.position, direction, out RaycastHit hit, weapon.range))
        {
            // target.TakeDamage(weapon.damage);
        }

        PlayFireVFX();
    }

    void PlayFireVFX()
    {
        animation.Play(weapon.attackAnimation.name);
        if (fireParticles) fireParticles.Play();
        
        if (weapon.attackSound)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(weapon.attackSound);
        }
    }

    void HandleAnimation()
    {
        float speedDamping = 0.1f;
        float speed = Vector3.ProjectOnPlane(controller.velocity, Vector3.up).magnitude;
        animator.SetFloat("Speed", Mathf.Clamp01(speed), speedDamping, Time.deltaTime);
    }
}