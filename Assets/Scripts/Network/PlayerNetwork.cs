using TMPro;
using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Script para el Dummy de Lobby.
/// Gestiona Ready, SpawnIndex y la referencia al NetworkPlayerState.
/// No contiene lógica de juego.
/// </summary>
public class PlayerNetwork : NetworkBehaviour
{
    [Header("UI Ready (Lobby)")]
    public TextMeshPro readyText;

    // Solo el propietario puede cambiar su ready, todos pueden leerlo
    public NetworkVariable<bool> IsReady = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    // SpawnIndex en la Lobby
    public NetworkVariable<int> SpawnIndex = new NetworkVariable<int>(
        -1,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    // Referencia al NetworkPlayerState (opcional para leer datos del jugador)
    private NetworkPlayerState state;

    // Delegado para OnValueChanged
    private NetworkVariable<bool>.OnValueChangedDelegate readyDelegate;

    public override void OnNetworkSpawn()
    {
        // Guardamos la referencia del estado del jugador
        state = PlayerRegistry.Instance.GetPlayerState(OwnerClientId);

        // Configurar el delegado y suscribirse
        readyDelegate = (_, __) => UpdateReady();
        IsReady.OnValueChanged += readyDelegate;
        UpdateReady();

        // Solo el servidor asigna spawn en la lobby
        if (IsServer)
        {
            AssignLobbySpawn();
        }

        // Solo el propietario ve el cursor
        if (IsOwner)
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    /// <summary>
    /// Asigna posición en la Lobby según el LobbyManager
    /// </summary>
    void AssignLobbySpawn()
    {
        if (LobbyManager.Instance == null)
        {
            Debug.LogError("[PlayerNetwork] LobbyManager no encontrado.");
            return;
        }

        Transform spawn = LobbyManager.Instance.AssignSpawn(OwnerClientId);
        if (spawn == null)
        {
            Debug.LogWarning("[PlayerNetwork] No se pudo asignar spawn. Desconectando cliente.");
            NetworkManager.Singleton.DisconnectClient(OwnerClientId);
            return;
        }

        // Guardamos índice de spawn en la NetworkVariable
        SpawnIndex.Value = System.Array.IndexOf(LobbyManager.Instance.spawnPoints, spawn);

        // Posicionamos el Dummy en el spawn
        transform.SetPositionAndRotation(spawn.position, spawn.rotation);
    }

    /// <summary>
    /// Actualiza el texto Ready/Not Ready en la UI
    /// </summary>
    void UpdateReady()
    {
        if (!readyText) return;

        readyText.text = IsReady.Value ? "READY" : "NOT READY";
        readyText.color = IsReady.Value ? Color.green : Color.red;
    }

    /// <summary>
    /// Toggle del estado Ready (solo Owner)
    /// </summary>
    public void ToggleReady()
    {
        if (!IsOwner) return;

        // Netcode sincroniza automáticamente a todos
        IsReady.Value = !IsReady.Value;
    }

    public override void OnNetworkDespawn()
    {
        // Desuscribirse correctamente del delegado
        if (readyDelegate != null)
            IsReady.OnValueChanged -= readyDelegate;
    }
}