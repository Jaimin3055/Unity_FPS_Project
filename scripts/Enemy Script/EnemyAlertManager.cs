using System.Collections.Generic;
using UnityEngine;

// Central "broadcast station" - every EnemyAI registers itself here.
// When one enemy spots the player for the first time, it tells this
// manager, and this manager tells every OTHER enemy to start chasing
// too. No manual setup needed - it creates itself automatically.
public class EnemyAlertManager : MonoBehaviour
{
    private static EnemyAlertManager _instance;
    public static EnemyAlertManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("EnemyAlertManager");
                _instance = go.AddComponent<EnemyAlertManager>();
            }
            return _instance;
        }
    }

    private readonly List<EnemyAI> registeredEnemies = new List<EnemyAI>();

    public void Register(EnemyAI enemy)
    {
        if (!registeredEnemies.Contains(enemy))
            registeredEnemies.Add(enemy);
    }

    public void Unregister(EnemyAI enemy)
    {
        registeredEnemies.Remove(enemy);
    }

    // Called by an EnemyAI the moment IT spots the player itself.
    // Every other registered enemy gets told to start chasing too.
    public void AlertAll(EnemyAI source, Vector3 playerLastKnownPos)
    {
        for (int i = 0; i < registeredEnemies.Count; i++)
        {
            EnemyAI enemy = registeredEnemies[i];
            if (enemy == null || enemy == source) continue;

            enemy.ReceiveAlert(playerLastKnownPos);
        }
    }

    // Useful for the future Respawn System - tells us if every enemy
    // currently in the scene is aware of the player.
    public bool AreAllEnemiesAlerted()
    {
        if (registeredEnemies.Count == 0) return false;

        for (int i = 0; i < registeredEnemies.Count; i++)
        {
            if (registeredEnemies[i] != null && !registeredEnemies[i].IsAlerted())
                return false;
        }
        return true;
    }

    public int GetEnemyCount()
    {
        return registeredEnemies.Count;
    }
}
