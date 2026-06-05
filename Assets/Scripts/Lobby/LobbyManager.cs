using UnityEngine;
using Unity.Netcode;
using UnityEngine.SceneManagement;
using System;

public class LobbyManager : NetworkBehaviour
{
    public static LobbyManager Instance;

    [Header("Lobby Spawn Points")]
    public Transform[] spawnPoints;

    [Header("Player Prefab (NetworkObject)")]
    public NetworkObject playerPrefab;

    [Header("Loading Screen")]
    public Canvas loadingScreen;

    [Header("Camera")]
    public CameraTravelling cameraTravelling;

    private LobbySlot[] slots;
    public event Action OnAllPlayersReady;

    // =========================
    // Singleton
    // =========================
    private void Awake()
    {
        if (Instance != null)
            Debug.LogWarning("LobbyManager ya existe, reemplazando.");

        Instance = this;

        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("No hay spawn points asignados!");
        }

        // Inicializar slots
        slots = new LobbySlot[spawnPoints.Length];
        for (int i = 0; i < spawnPoints.Length; i++)
            slots[i] = new LobbySlot { clientId = null, spawnPoint = spawnPoints[i] };

        if (loadingScreen != null)
            loadingScreen.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback += HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback += HandleClientDisconnect;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= HandleClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= HandleClientDisconnect;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // =========================
    // Control de máximo de jugadores
    // =========================
    public bool HasFreeSlot()
    {
        foreach (var slot in slots)
            if (slot.clientId == null) return true;
        return false;
    }

    public int MaxPlayers => slots.Length;

    public int CurrentPlayers
    {
        get
        {
            int count = 0;
            foreach (var slot in slots)
                if (slot.clientId != null) count++;
            return count;
        }
    }

    // =========================
    // Callback Netcode: Cliente se conecta
    // =========================
    private void HandleClientConnected(ulong clientId)
    {
        if (!IsServer) return; // solo el host/servidor decide

        if (!HasFreeSlot())
        {
            Debug.Log($"Lobby lleno, desconectando cliente {clientId}");
            NetworkManager.Singleton.DisconnectClient(clientId);
            return;
        }

        // Spawn automático si hay espacio
        SpawnPlayer(clientId);
    }

    // =========================
    // Spawn Player
    // =========================
    public void SpawnPlayer(ulong clientId)
    {
        if (!IsServer) return;

        Transform spawn = AssignSpawn(clientId);
        if (spawn == null)
        {
            Debug.LogError("No hay spawn disponible para cliente " + clientId);
            return;
        }

        NetworkObject playerInstance = Instantiate(playerPrefab, spawn.position, spawn.rotation);
        playerInstance.SpawnAsPlayerObject(clientId, true);
    }

    public Transform AssignSpawn(ulong clientId)
    {
        // Reconexion: buscar slot que ya tenía el cliente
        for (int i = 0; i < slots.Length; i++)
            if (slots[i].clientId == clientId)
                return slots[i].spawnPoint;

        // Buscar primer slot libre
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].clientId == null)
            {
                slots[i].clientId = clientId;
                return slots[i].spawnPoint;
            }
        }

        return null; // No hay spawn libre
    }

    public void FreePlayerSpawn(ulong clientId)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].clientId == clientId)
            {
                slots[i].clientId = null;
                Debug.Log($"Slot liberado para cliente {clientId} en índice {i}");
                return;
            }
        }
    }

    private struct LobbySlot
    {
        public ulong? clientId; // null = libre
        public Transform spawnPoint;
    }

    // =========================
    // Ready check
    // =========================
    public bool AreAllPlayersReady()
    {
        if (NetworkManager.Singleton == null) return false;

        foreach (var client in NetworkManager.Singleton.ConnectedClients.Values)
        {
            PlayerNetwork player = client.PlayerObject?.GetComponent<PlayerNetwork>();
            if (player != null && !player.IsReady.Value)
                return false;
        }

        return true;
    }

    public void CheckReadyState()
    {
        if (AreAllPlayersReady())
            OnAllPlayersReady?.Invoke();
    }

    // =========================
    // Start Game
    // =========================
    public void StartGame()
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (!AreAllPlayersReady()) return;

        ShowLoadingScreen();
        NetworkManager.Singleton.SceneManager.LoadScene("Level0", UnityEngine.SceneManagement.LoadSceneMode.Single);
    }

    private void ShowLoadingScreen()
    {
        if (loadingScreen != null)
            loadingScreen.gameObject.SetActive(true);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Level0") return;

        if (loadingScreen != null)
            loadingScreen.gameObject.SetActive(false);
    }

    // =========================
    // Callback Netcode: Cliente desconectado
    // =========================
    private void HandleClientDisconnect(ulong clientId)
    {
        Debug.Log("[LobbyManager] Cliente desconectado: " + clientId);
        FreePlayerSpawn(clientId);

        if (!NetworkManager.Singleton.IsServer)
        {
            NetworkManager.Singleton.Shutdown();

            // Volver al menú principal
            if (cameraTravelling != null)
                cameraTravelling.PlayPath("Menu");
        }
    }

    // =========================
    // Reset lobby
    // =========================
    public void ResetLobby()
    {
        for (int i = 0; i < slots.Length; i++)
            slots[i].clientId = null;
    }
}