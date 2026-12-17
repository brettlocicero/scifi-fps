using DG.Tweening;
using TMPro;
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
    [SerializeField] CrosshairUI crosshair;

    [Header("VFX")]
    [SerializeField] ParticleSystem fireParticles;
    [SerializeField] Light muzzleFlashLight;
    [SerializeField] GameObject bulletHole;

    [Header("Reload")]
    [SerializeField] TextMeshProUGUI reloadText;
    [SerializeField] float reloadDrop = 0.3f;

    float nextFireTime;
    float startY;
    int ammo;
    bool reloading;
    CinemachineImpulseSource impulse;
    PlayerController playerController;
    CharacterController controller;
    AudioSource audioSource;
    LineRenderer tracer;

    void Start()
    {
        InitReferences();
        tracer.enabled = false;

        ammo = weapon.maxAmmo;
        startY = transform.localPosition.y;

        UpdateAmmoText();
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
        HandleReload();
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

        bool canFire = !reloading && Time.time >= nextFireTime;

        if (wantsToFire && canFire)
        {
            Fire();
        }
    }

    void HandleReload()
    {
        bool wantsToReload = InputManager.Actions.Player.Reload.WasPressedThisFrame();
        bool canReload = !reloading && ammo < weapon.maxAmmo;

        if (wantsToReload && canReload)
        {
            Reload();
        }
    }

    void Reload()
    {
        reloading = true;

        float half = weapon.reloadTime / 2f;

        DOTween.Sequence()
            .Append(transform.DOLocalMoveY(startY - reloadDrop, half).SetEase(Ease.OutQuad))
            .Append(transform.DOLocalMoveY(startY, half).SetEase(Ease.InQuad))
            .OnComplete(FinishReload)
            .SetLink(gameObject);
    }

    void FinishReload()
    {
        ammo = weapon.maxAmmo;
        reloading = false;
        UpdateAmmoText();
    }

    void Fire()
    {
        animation.Rewind();

        ammo--;
        nextFireTime = Time.time + weapon.fireRate;

        Vector2 spread = (1f - weapon.accuracy) * weapon.maxSpread * Random.insideUnitCircle;
        Vector3 direction = aim.rotation * Quaternion.Euler(spread.y, spread.x, 0f) * Vector3.forward;

        Vector3 end = aim.position + direction * weapon.range;

        if (Physics.Raycast(aim.position, direction, out RaycastHit hit, weapon.range))
        {
            Debug.Log(hit.collider.gameObject.name);
            if (hit.collider.TryGetComponent(out EnemyAI target))
            {
                target.TakeDamage(weapon.damage);
            }
            
            else
            {
                SpawnBulletHole(hit);
            }
            
            end = hit.point;
        }

        playerController.AddRecoil(new Vector2(Random.Range(-0.5f, 0.5f), 1f) * weapon.recoil);
        crosshair.Kick(weapon.recoil);
        
        PlayTracer(end);
        PlayFireVFX();
        UpdateAmmoText();

        // If we want auto reload?
        if (ammo <= 0)
        {
            Reload();
        }
    }

    void PlayFireVFX()
    {
        Vector3 kick = new Vector3(0f, 0f, -0.05f);
        impulse.GenerateImpulseWithVelocity(kick * weapon.recoil);

        animation.Play(weapon.attackAnimation.name);
        if (fireParticles) fireParticles.Play();
        if (muzzleFlashLight) PlayFlash();

        if (weapon.attackSound)
        {
            audioSource.pitch = Random.Range(0.95f, 1.05f);
            audioSource.PlayOneShot(weapon.attackSound);
        }
    }

    void PlayFlash()
    {
        muzzleFlashLight.enabled = true;

        CancelInvoke(nameof(HideFlash));
        Invoke(nameof(HideFlash), 0.08f);
    }

    void HideFlash()
    {
        muzzleFlashLight.enabled = false;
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

    void UpdateAmmoText()
    {
        reloadText.text = ammo + " / "  + weapon.maxAmmo;
    }
}