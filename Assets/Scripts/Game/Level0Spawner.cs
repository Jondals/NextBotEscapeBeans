using Unity.Netcode;
using UnityEngine;

public class Level0Spawner : NetworkBehaviour
{
    public Transform[] spawnPoints;
    public GameObject playerPrefab;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        SpawnExistingPlayers();

        NetworkManager.Singleton.OnClientConnectedCallback += SpawnLateJoin;
    }

    void SpawnExistingPlayers()
    {
        foreach (var client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            SpawnPlayer(client.ClientId);
        }
    }

    void SpawnLateJoin(ulong clientId)
    {
        SpawnPlayer(clientId);
    }

    void SpawnPlayer(ulong clientId)
    {
        if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(clientId))
            return;

        var dummy = NetworkManager.Singleton
            .ConnectedClients[clientId]
            .PlayerObject;

        if (dummy == null)
            return;

        var playerNetwork = dummy.GetComponent<PlayerNetwork>();

        int index = playerNetwork.SpawnIndex.Value;

        if (index < 0 || index >= spawnPoints.Length)
            index = (int)(clientId % (ulong)spawnPoints.Length);

        Transform spawn = spawnPoints[index];

        GameObject player = Instantiate(
            playerPrefab,
            spawn.position,
            spawn.rotation
        );

        player.GetComponent<NetworkObject>()
            .SpawnAsPlayerObject(clientId);

        dummy.GetComponent<NetworkObject>().Despawn(true);
    }
}