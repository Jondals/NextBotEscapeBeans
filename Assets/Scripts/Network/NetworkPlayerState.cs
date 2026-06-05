using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

public enum PlayerStatus
{
    InLobby,
    Loading,
    InGame,
    Dead
}

public class NetworkPlayerState : NetworkBehaviour
{
    public NetworkVariable<FixedString32Bytes> PlayerName =
        new NetworkVariable<FixedString32Bytes>(writePerm: NetworkVariableWritePermission.Server);

    public NetworkVariable<PlayerStatus> CurrentStatus =
        new NetworkVariable<PlayerStatus>(PlayerStatus.InLobby, writePerm: NetworkVariableWritePermission.Server);

    // Para vincular el Avatar
    public NetworkVariable<NetworkObjectReference> AvatarReference =
        new NetworkVariable<NetworkObjectReference>();

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            PlayerRegistry.Instance.RegisterPlayer(this);
        }
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer)
        {
            PlayerRegistry.Instance.UnregisterPlayer(this);
        }
    }

    [ServerRpc]
    public void RequestLoadDataServerRpc(string playerGuid)
    {
        // TODO: Implementar Load desde JSON
        //PlayerData data = SaveSystem.LoadPlayer(playerGuid);

        //PlayerName.Value = data.name;
    }
}