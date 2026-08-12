using UnityEngine;

// Fully generic and reusable across projects. Its only job: tell the
// Animator which weapon-locomotion set to play (Unarmed / Melee /
// Pistol / Rifle / SMG / Shotgun / Sniper) based on the currently
// equipped WeaponData. Drop this on any character, hook up the
// Animator int parameter "WeaponType", and it just works - no
// dependency on EnemyAI, EnemyShooting, or any game-specific script.
public class EnemyEquipment : MonoBehaviour
{
    private const string ANIM_WEAPON_TYPE = "WeaponType";

    [Header("References")]
    public Animator animator;

    [Header("Currently Equipped")]
    public WeaponData equippedWeapon; // leave empty for an unarmed character

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Start()
    {
        ApplyToAnimator();
    }

    // Call this whenever the character picks up / switches weapons.
    public void Equip(WeaponData newWeapon)
    {
        equippedWeapon = newWeapon;
        ApplyToAnimator();
    }

    public void Unequip()
    {
        equippedWeapon = null;
        ApplyToAnimator();
    }

    void ApplyToAnimator()
    {
        if (animator == null) return;

        int weaponType = equippedWeapon != null
            ? (int)equippedWeapon.category
            : (int)WeaponData.WeaponCategory.Unarmed;

        animator.SetInteger(ANIM_WEAPON_TYPE, weaponType);
    }
}