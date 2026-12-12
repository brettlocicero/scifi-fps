using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    [Header("Settings")]
    public bool automatic = true;
    public float damage = 25f;
    public float fireRate = 1f;
    public float range = 100f;

    [Header("Ammo")]
    public int maxAmmo = 20;
    public float reloadTime = 1f;

    [Header("Accuracy")]
    [Range(0f, 1f)] public float accuracy = 0.9f;
    public float recoil = 1f;
    public float maxSpread = 5f;

    [Header("VFX")]
    public AnimationClip attackAnimation;
    public AudioClip attackSound;
}