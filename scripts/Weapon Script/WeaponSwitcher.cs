using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [SerializeField] private GameObject[] weapons;
    private int currentWeaponIndex = 0;

    private void Start()
    {
        if (weapons == null || weapons.Length == 0)
        {
            GunScript[] gunScripts = GetComponentsInChildren<GunScript>(true);
            weapons = new GameObject[gunScripts.Length];

            for (int i = 0; i < gunScripts.Length; i++)
            {
                weapons[i] = gunScripts[i].gameObject;
            }
        }

        if (weapons == null || weapons.Length == 0)
        {
            Debug.LogWarning("No weapons assigned to WeaponSwitcher on " + gameObject.name);
            return;
        }

        currentWeaponIndex = Mathf.Clamp(currentWeaponIndex, 0, weapons.Length - 1);
        ActivateWeapon(currentWeaponIndex);
    }

    private void Update()
    {
        if (weapons == null || weapons.Length == 0)
        {
            return;
        }

        for (int i = 0; i < weapons.Length; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                currentWeaponIndex = i;
                ActivateWeapon(currentWeaponIndex);
                break;
            }
        }
    }

    private void ActivateWeapon(int index)
    {
        if (weapons == null || weapons.Length == 0)
        {
            return;
        }

        currentWeaponIndex = Mathf.Clamp(index, 0, weapons.Length - 1);

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                weapons[i].SetActive(i == currentWeaponIndex);
            }
        }
    }
}
