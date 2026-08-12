using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    public static WeaponInventory instance;
    public List<GunScript> weapons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
    }

    public bool isInventoryWeapon(GunScript weapon)
    {
        return weapons.Contains(weapon);
    }
}
