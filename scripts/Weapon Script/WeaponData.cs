using UnityEngine;


[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    public enum WeaponCategory
    {
        Unarmed = 0,
        Melee = 1,
        Pistol = 2,
        Rifle = 3,
        SMG = 4,
        Shotgun = 5,
        Sniper = 6
    }

    [Header("Identity")]
    public string weaponName = "Rifle";
    public WeaponCategory category = WeaponCategory.Rifle;

    [Header("Range")]
    public float fireRange = 15f;
    public float minFireRange = 0f;

    [Header("Fire Rate")]
    public float fireCooldown = 1.2f;

    [Header("Damage")]
    public float damagePerPellet = 8f;
    public int pelletsPerShot = 1;

    [Header("Accuracy")]
    public float bulletSpread = 1.5f;

    [Header("Recoil")]
    public float recoilKick = 2f;
    public float recoilRecoverySpeed = 6f;

    [Header("Audio")]
    public AudioClip fireSound;
    [Range(0f, 1f)] public float fireVolume = 1f;

    [Header("Visual Effects")]
    public GameObject muzzleFlashPrefab; 
    public float muzzleFlashLifetime = 0.1f; 
    public GameObject impactEffectPrefab;  
}
