using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class LobbyUI : MonoBehaviour
{
    [Header("Botones")]
    public Button readyButton;
    public Button startGameButton;
    public Button backButton;
    public Button optionsMenuButton;

    [Header("Panels")]
    public GameObject optionsPanel;

    [Header("Camera Travelling")]
    public CameraTravelling cameraTravelling;

    private PlayerNetwork localPlayer;

    private void Start()
    {
        // Suscribir botones
        if (readyButton != null)
            readyButton.onClick.AddListener(ToggleReady);

        if (startGameButton != null)
            startGameButton.onClick.AddListener(StartGame);

        if (backButton != null)
            backButton.onClick.AddListener(BackToMainMenu);

        if (optionsMenuButton != null)
            optionsMenuButton.onClick.AddListener(ToggleOptionsMenu);

        if (optionsPanel != null)
            optionsPanel.SetActive(false);

        // Start desactivado inicialmente
        if (startGameButton != null)
            startGameButton.gameObject.SetActive(false);

        // Suscribirse al evento de LobbyManager
        if (LobbyManager.Instance != null)
            LobbyManager.Instance.OnAllPlayersReady += EnableStartButton;

        // Intentar obtener el localPlayer
        UpdateLocalPlayer();
    }

    private void OnDestroy()
    {
        if (LobbyManager.Instance != null)
            LobbyManager.Instance.OnAllPlayersReady -= EnableStartButton;
    }

    /// <summary>
    /// Intentar obtener el jugador local si aún no se tiene
    /// </summary>
    private void UpdateLocalPlayer()
    {
        if (localPlayer != null) return;

        if (NetworkManager.Singleton != null &&
            NetworkManager.Singleton.LocalClient != null &&
            NetworkManager.Singleton.LocalClient.PlayerObject != null)
        {
            localPlayer = NetworkManager.Singleton.LocalClient.PlayerObject.GetComponent<PlayerNetwork>();
        }
    }

    /// <summary>
    /// Alternar estado de ready del jugador local
    /// </summary>
    private void ToggleReady()
    {
        UpdateLocalPlayer();

        if (localPlayer != null)
        {
            localPlayer.ToggleReady();

            // Revisar si todos los jugadores están listos
            LobbyManager.Instance?.CheckReadyState();
        }
        else
        {
            Debug.LogWarning("[LobbyUI] Local player no disponible al hacer ToggleReady.");
        }
    }

    /// <summary>
    /// Habilitar el botón Start solo para host cuando todos estén listos
    /// </summary>
    private void EnableStartButton()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
        {
            if (startGameButton != null)
                startGameButton.gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// Iniciar el juego (solo host)
    /// </summary>
    private void StartGame()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsHost)
        {
            LobbyManager.Instance?.StartGame();
        }
    }

    /// <summary>
    /// Volver al menú principal
    /// </summary>
    private void BackToMainMenu()
    {
        if (NetworkManager.Singleton != null && NetworkManager.Singleton.IsListening)
        {
            NetworkManager.Singleton.Shutdown();
        }

        if (cameraTravelling != null)
            cameraTravelling.PlayPath("Menu");
    }

    /// <summary>
    /// Alternar panel de opciones
    /// </summary>
    private void ToggleOptionsMenu()
    {
        if (optionsPanel == null) return;

        bool isActive = optionsPanel.activeSelf;
        optionsPanel.SetActive(!isActive);
    }
}