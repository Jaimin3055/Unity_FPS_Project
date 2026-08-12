using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("References")]
    public Camera playerCamera;
    public Image damageFlashImage;

    [Header("Player Control Scripts (to disable on death)")]
    public PlayerController playerController;
    public GunScript[] allWeaponScripts;   // Ab single nahi, array
    public WeaponSwitcher weaponSwitcher;
    [Header("Screen Flash Settings")]
    public float flashDuration = 0.3f;
    public Color flashColor = new Color(1f, 0f, 0f, 0.35f);

    [Header("Camera Shake Settings")]
    public float shakeDuration = 0.2f;
    public float shakeMagnitude = 0.15f;

    [Header("Health Bar UI")]
    public Slider healthBarSlider;
    public Image healthBarFillImage;

    [Header("Death Screen")]
    public GameObject deathScreenPanel;

    private bool isDead = false;
    private Vector3 camOriginalPos;

    void Awake()
    {
        currentHealth = maxHealth;

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera != null)
            camOriginalPos = playerCamera.transform.localPosition;

        if (playerController == null)
            playerController = GetComponent<PlayerController>();

        // true parameter zaroori hai — taaki inactive/disabled guns bhi mil jayein
        if (allWeaponScripts == null || allWeaponScripts.Length == 0)
            allWeaponScripts = GetComponentsInChildren<GunScript>(true);

        if (weaponSwitcher == null)
            weaponSwitcher = GetComponentInChildren<WeaponSwitcher>();

        if (damageFlashImage != null)
        {
            Color c = damageFlashImage.color;
            c.a = 0f;
            damageFlashImage.color = c;
        }

        UpdateHealthUI();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        UpdateHealthUI();

        StartCoroutine(ScreenFlash());
        StartCoroutine(CameraShake());

        Debug.Log("Player took damage: " + damage + " | Current Health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }
    }

    IEnumerator ScreenFlash()
    {
        if (damageFlashImage == null) yield break;

        float elapsed = 0f;

        Color c = damageFlashImage.color;
        c.a = flashColor.a;
        damageFlashImage.color = c;

        while (elapsed < flashDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(flashColor.a, 0f, elapsed / flashDuration);
            c.a = alpha;
            damageFlashImage.color = c;
            yield return null;
        }

        c.a = 0f;
        damageFlashImage.color = c;
    }

    IEnumerator CameraShake()
    {
        if (playerCamera == null) yield break;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            playerCamera.transform.localPosition = camOriginalPos + new Vector3(x, y, 0f);

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerCamera.transform.localPosition = camOriginalPos;
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player Died!");

        if (deathScreenPanel != null)
            deathScreenPanel.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        // Saari guns disable karo, chahe active ho ya nahi
        if (allWeaponScripts != null)
        {
            foreach (GunScript gun in allWeaponScripts)
            {
                if (gun != null)
                    gun.enabled = false;
            }
        }

        if (weaponSwitcher != null)
            weaponSwitcher.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    void UpdateHealthUI()
    {
        if (healthBarSlider != null)
            healthBarSlider.value = currentHealth;
        
        if (healthBarFillImage != null)
        {
            float percent = currentHealth / maxHealth;

            if (percent > 0.7f)
                healthBarFillImage.color = Color.green;
            else if (percent > 0.4f)
                healthBarFillImage.color = Color.yellow;
            else if (percent > 0.15f)
                healthBarFillImage.color = new Color(1f, 0.5f, 0f); //orange
            else
                healthBarFillImage.color = Color.red; 
        }
    }

    public void RestartLeval()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}