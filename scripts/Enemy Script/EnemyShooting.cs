using UnityEngine;

// EnemyAI decides WHEN to fire - this script handles the actual shot:
// raycast damage, muzzle flash, fire sound, and impact effect.
[RequireComponent(typeof(AudioSource))]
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

    private AudioSource audioSource;
    private float fireTimer = 0f;
    private float currentRecoil = 0f;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        audioSource = GetComponent<AudioSource>();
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
        // Damage, sound and muzzle flash all happen in OnFireHit(), called
        // from an Animation Event on the firing clip at the muzzle-flash frame -
        // this keeps the visual/audio timing perfectly synced to the animation.
    }

    // Call this from an Animation Event on the firing clip.
    public void OnFireHit()
    {
        if (firePoint == null || player == null || weapon == null) return;

        PlayFireEffects();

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

                SpawnImpactEffect(hit);

                Debug.Log($"{name} ({weapon.weaponName}) hits player for {weapon.damagePerPellet} damage.");
            }
        }
    }

    void PlayFireEffects()
    {
        // Muzzle flash
        if (weapon.muzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(weapon.muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);
            Destroy(flash, weapon.muzzleFlashLifetime);
        }

        // Fire sound
        if (weapon.fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(weapon.fireSound, weapon.fireVolume);
        }
    }

    void SpawnImpactEffect(RaycastHit hit)
    {
        if (weapon.impactEffectPrefab == null) return;

        GameObject impact = Instantiate(weapon.impactEffectPrefab, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(impact, 2f);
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
