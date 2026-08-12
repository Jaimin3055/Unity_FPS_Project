using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GunScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float damage = 10f;
    public float range = 200f;
    public float impactForce = 30f;
    public float fireRate = 10f;
    private float nextBullet = 0f;
    public float reloadTime = 1f;
    public int magazineSize = 30;
    public int totalAmmo = 90;
    private int currentAmmo;
    private bool isReloading = false;
    public bool isScope = false;
    public Text ammoText;
    public ParticleSystem muzzleFlash;
    public AudioClip fireSound;
    public AudioClip reloadSound;
    
    public GameObject bulletHole;
    public Camera fpsCam;
    Animator animater;
    private AudioSource source;

    private void Start()
    {
        animater = GetComponent<Animator>();
        currentAmmo = magazineSize;
        source = GetComponent<AudioSource>();
        //UpdateAmmoText();
    }

    // Update is called once per frame
    void Update()
    {
        if (isReloading)
        {
            return;
        }

        if (currentAmmo <= 0)
        {
            if (totalAmmo > 0)
            {
                StartCoroutine(Reload());
            }
            return;
            //currentAmmo = maxAmmo;
        }

        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            if (!isScope)
            {
                animater.SetBool("scoping", true);
                isScope = true;
                fpsCam.fieldOfView = 45;
                if (muzzleFlash != null)
                {
                    muzzleFlash.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                }
            }
            else
            {
                animater.SetBool("scoping", false);
                isScope = false;
                fpsCam.fieldOfView = 60;
            }
        }

        if (Input.GetButton("Fire1") && Time.time >= nextBullet)
        {
            if (currentAmmo <= 0)
            {
                if (totalAmmo > 0)
                {
                    StartCoroutine(Reload());
                }
                return;
            }
            nextBullet = Time.time + 1f / fireRate;
            shoot();
        }

        if (Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmo < magazineSize && totalAmmo > 0)
        {
            StartCoroutine(Reload());
            return;
        }
    }

    IEnumerator Reload()
    {
        Debug.Log("Reloading");
        isReloading = true;

        int ammoNeeded = magazineSize - currentAmmo;
        int ammoToReload = Mathf.Min(totalAmmo, ammoNeeded);

        if (ammoToReload <= 0)
        {
            isReloading = false;
            yield break;
        }

        animater.SetBool("reload", true);
        source.PlayOneShot(reloadSound);

        yield return new WaitForSeconds(reloadTime - 0.25f);
        animater.SetBool("reload", false);
        yield return new WaitForSeconds(0.25f);

        currentAmmo += ammoToReload;
        totalAmmo -= ammoToReload;
        //UpdateAmmoText();
        isReloading = false;
    }
            
    void shoot()
    {
        if (!isScope && muzzleFlash != null)
        {
            muzzleFlash.Play(true);
        }

        source.PlayOneShot(fireSound);
        currentAmmo--;
        //UpdateAmmoText();
        RaycastHit hit;
        
        if (Physics.Raycast(fpsCam.transform.position, fpsCam.transform.forward, out hit, range))
        {
            Debug.Log(hit.transform.name);
            if(hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }
            Enemy enemy = hit.transform.GetComponent<Enemy>();
            
            if(enemy != null)
            {
                enemy.GetDamaged(damage);
            }
            GameObject hole = Instantiate(bulletHole, hit.point, Quaternion.LookRotation(hit.normal));
            Destroy(hole, 10f);
        }
    }
            
    /*private void UpdateAmmoText()
    {
        if (ammoText != null)
        {
            ammoText.text = "Ammo: " + currentAmmo + " / " + totalAmmo;
        }
    }*/
}
