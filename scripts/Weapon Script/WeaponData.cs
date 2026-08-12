using UnityEngine;

// One asset per weapon type (SMG, Rifle, Sniper, Pistol, Shotgun, Melee).
// Right-click in Project window -> Create -> Weapons -> Weapon Data
// to make a new one, then fill in the numbers for that weapon.
[CreateAssetMenu(fileName = "NewWeaponData", menuName = "Weapons/Weapon Data")]
public class WeaponData : ScriptableObject
{
    // Used by EnemyEquipment to pick which Locomotion animation set to play.
    // The int value of this enum is sent straight to the Animator's
    // "WeaponType" parameter - so the numbering here must match the
    // numbering you use for the Blend Tree conditions in the Animator.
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
}