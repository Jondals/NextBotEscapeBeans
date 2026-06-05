using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Singleton que mantiene un registro de todos los NetworkPlayerState activos.
/// </summary>
public class PlayerRegistry : MonoBehaviour
{
    public static PlayerRegistry Instance { get; private set; }

    private Dictionary<ulong, NetworkPlayerState> registry = new Dictionary<ulong, NetworkPlayerState>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void RegisterPlayer(NetworkPlayerState state)
    {
        if (!registry.ContainsKey(state.OwnerClientId))
        {
            registry.Add(state.OwnerClientId, state);
            //Debug.Log($"PlayerRegistry: registrado jugador {state.OwnerClientId}");
        }
    }

    public void UnregisterPlayer(NetworkPlayerState state)
    {
        if (registry.ContainsKey(state.OwnerClientId))
        {
            registry.Remove(state.OwnerClientId);
            //Debug.Log($"PlayerRegistry: eliminado jugador {state.OwnerClientId}");
        }
    }

    public NetworkPlayerState GetPlayerState(ulong clientId)
    {
        if (registry.TryGetValue(clientId, out var state))
            return state;
        return null;
    }

    public IEnumerable<NetworkPlayerState> GetAllPlayers()
    {
        return registry.Values;
    }
}