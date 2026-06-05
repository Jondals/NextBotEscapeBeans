using UnityEngine;
using Unity.Netcode;

[System.Serializable]
public class NextBotSpawnEntry
{
    [Header("Prefab")]
    public GameObject prefab;          // Prefab del NextBot (con NetworkObject + NextBot)

    [Header("Spawn Points")]
    public Transform[] spawnPoints;    // Array de posibles puntos de spawn
}

public class NextBotSpawnTriggerHybrid : MonoBehaviour
{
    [Header("Spawnable Bots")]
    public NextBotSpawnEntry[] botsToSpawn;   // Prefabs que se pueden spawnear

    [Header("General Spawn Settings")]
    public bool spawnOnce = true;             // Cada prefab solo spawnea una vez
    public bool spawnOnStart = true;          // Spawn automático al cargar la escena

    private bool[] hasSpawned;                // Control interno

    private void Awake()
    {
        if (botsToSpawn != null)
            hasSpawned = new bool[botsToSpawn.Length];
    }

    private void Start()
    {
        // Solo spawn automático si está marcado y si es servidor
        if (spawnOnStart && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
        {
            SpawnInternal();
        }
    }

    /// <summary>
    /// Llamar desde trigger, puerta o acción
    /// </summary>
    public void RequestSpawn()
    {
        SpawnInternal();
    }

    private void SpawnInternal()
    {
        if (botsToSpawn == null) return;

        for (int i = 0; i < botsToSpawn.Length; i++)
        {
            var entry = botsToSpawn[i];

            if (entry.prefab == null)
            {
                Debug.LogWarning($"[NextBotSpawnTriggerHybrid] Prefab no asignado en entry {i}!");
                continue;
            }

            if (spawnOnce && hasSpawned != null && hasSpawned[i]) continue;

            Vector3 spawnPos;
            Quaternion spawnRot = Quaternion.identity;

            if (entry.spawnPoints != null && entry.spawnPoints.Length > 0)
            {
                Transform point = entry.spawnPoints[Random.Range(0, entry.spawnPoints.Length)];
                spawnPos = point.position;
                spawnRot = point.rotation;
            }
            else
            {
                spawnPos = transform.position;
                spawnRot = transform.rotation;
            }

            // Instanciar prefab
            GameObject botGO = Instantiate(entry.prefab, spawnPos, spawnRot);

            // Spawn en Netcode si tiene NetworkObject
            NetworkObject netObj = botGO.GetComponent<NetworkObject>();
            if (netObj != null && NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer)
            {
                netObj.Spawn();
            }

            if (hasSpawned != null)
                hasSpawned[i] = true;

            Debug.Log($"[NextBotSpawnTriggerHybrid] Spawned '{entry.prefab.name}' en {spawnPos}");
        }
    }
}
