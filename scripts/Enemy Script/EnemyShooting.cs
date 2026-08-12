using UnityEngine;

// This script no longer decides WHEN to fire - EnemyAI decides that
// (it's the single source of truth for state). EnemyAI calls
// TickFiring() every frame while it's in the RangedAttack state.
public class EnemyShooting : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public Transform firePoint;
    public LayerMask hitMask;
    public WeaponData weapon;

    [Header("Animation")]
    public Animator animator;

    private const string ANIM_SHOOT = "Shoot";

    private float fireTimer = 0f;
    private float currentRecoil = 0f;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    // Called by EnemyAI every frame while in RangedAttack state.
    public void TickFiring()
    {
        currentRecoil = Mathf.Lerp(currentRecoil, 0f, Time.deltaTime * weapon.recoilRecoverySpeed);

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            FireShot();
            fireTimer = weapon.fireCooldown;
        }
    }

    void FireShot()
    {
        if (animator != null)
            animator.SetTrigger(ANIM_SHOOT);

        currentRecoil += weapon.recoilKick;
        // Actual damage happens in OnFireHit(), called from an Animation
        // Event on the firing clip at the muzzle-flash frame.
    }

    // Call this from an Animation Event on the firing clip.
    public void OnFireHit()
    {
        if (firePoint == null || player == null || weapon == null) return;

        for (int i = 0; i < weapon.pelletsPerShot; i++)
        {
            Vector3 dir = (player.position + Vector3.up * 0.9f) - firePoint.position;
            dir = ApplySpread(dir);

            if (Physics.Raycast(firePoint.position, dir, out RaycastHit hit, weapon.fireRange, hitMask))
            {
                PlayerHealth playerHealth = hit.transform.GetComponent<PlayerHealth>();
                if (playerHealth == null)
                    playerHealth = hit.transform.GetComponentInParent<PlayerHealth>();

                if (playerHealth != null)
                    playerHealth.TakeDamage(weapon.damagePerPellet);

                Debug.Log($"{name} ({weapon.weaponName}) hits player for {weapon.damagePerPellet} damage.");
            }
        }
    }

    Vector3 ApplySpread(Vector3 dir)
    {
        if (weapon.bulletSpread <= 0f) return dir.normalized;

        Quaternion spreadRot = Quaternion.Euler(
            Random.Range(-weapon.bulletSpread, weapon.bulletSpread),
            Random.Range(-weapon.bulletSpread, weapon.bulletSpread),
            0f
        );
        return spreadRot * dir.normalized;
    }

    public float GetCurrentRecoil()
    {
        return currentRecoil;
    }

    void OnDrawGizmosSelected()
    {
        if (weapon == null) return;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, weapon.fireRange);
    }
}