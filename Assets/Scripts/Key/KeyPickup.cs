using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(Collider))]
public class KeyPickup : NetworkBehaviour
{
    public int keyId = 0;
    private Collider col;

    private void Awake()
    {
        col = GetComponent<Collider>();
        col.enabled = true;
    }

    // LLAMADO POR EL CLIENTE
    [Rpc(SendTo.Server)]
    public void PickupServerRpc(ulong playerId)
    {
        if (!IsServer) return;
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(playerId, out var client)) return;

        PlayerKeys playerKeys = client.PlayerObject.GetComponent<PlayerKeys>();
        if (playerKeys == null) return;

        // Añadimos la llave al jugador
        playerKeys.ObtainKeyInternal(keyId);

        // Destruir la llave en todos los clientes
        DestroyKeyClientRpc();
    }

    [ClientRpc]
    private void DestroyKeyClientRpc()
    {
        if (!Application.isPlaying || !this) return;

        if (col != null) col.enabled = false;
        Destroy(gameObject);
    }
}
