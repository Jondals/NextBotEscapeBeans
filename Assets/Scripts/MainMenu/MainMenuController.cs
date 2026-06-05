using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("Botones")]
    public Button hostGameButton;
    public Button optionsButton;
    public Button exitButton;
    public Button joinGameButton;
    public Button customizationButton;

    [Header("Menús")]
    public GameObject optionsMenu;
    public GameObject joinGameMenu;
    public GameObject customizationMenu;

    [Header("Camera Travelling")]
    public CameraTravelling cameraTravelling;

    private bool isCreatingLobby = false;

    void Start()
    {
        hostGameButton.onClick.AddListener(StartHostAndMoveToLobby);
        optionsButton.onClick.AddListener(OpenOptionsMenu);
        joinGameButton.onClick.AddListener(OpenJoinGameMenu);
        exitButton.onClick.AddListener(ExitGame);

        if (customizationButton != null)
            customizationButton.onClick.AddListener(OpenCustomizationMenu);
    }

    // ============================
    // CREAR HOST + IR AL LOBBY
    // ============================
    public async void StartHostAndMoveToLobby()
    {
        if (isCreatingLobby) return;

        isCreatingLobby = true;
        hostGameButton.interactable = false;

        if (cameraTravelling != null)
        {
            cameraTravelling.PlayPath("Lobby");
        }

        if (NetworkManager.Singleton == null || RelayManager.Instance == null)
        {
            Debug.LogError("NetworkManager o RelayManager no existen");
            ResetUI();
            return;
        }

        NetworkManager.Singleton.OnServerStarted += OnServerStarted;

        try
        {
            if (!NetworkManager.Singleton.IsListening)
            {
                Debug.Log("Iniciando Host Relay...");
                await RelayManager.Instance.StartHostRelay(5);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("[MAINMENU] Error creando lobby: " + e);
            NetworkManager.Singleton.OnServerStarted -= OnServerStarted;
            ResetUI();
        }
    }

    private void OnServerStarted()
    {
        NetworkManager.Singleton.OnServerStarted -= OnServerStarted;

        if (cameraTravelling != null)
        {
            cameraTravelling.PlayPath("Lobby");
        }

        StartCoroutine(ReenableHostButton(0.25f));
    }

    private IEnumerator ReenableHostButton(float delay)
    {
        yield return new WaitForSeconds(delay);
        hostGameButton.interactable = true;
        isCreatingLobby = false;
    }

    // ============================
    // MENÚS
    // ============================
    void OpenOptionsMenu()
    {
        if (optionsMenu != null)
            optionsMenu.SetActive(true);
    }

    void OpenJoinGameMenu()
    {
        if (joinGameMenu != null)
            joinGameMenu.SetActive(true);
    }

    void OpenCustomizationMenu()
    {
        if (cameraTravelling != null)
        {
            cameraTravelling.PlayPath("Customization");
        }
    }

    void ExitGame()
    {
        Application.Quit();
    }

    void ResetUI()
    {
        isCreatingLobby = false;
        hostGameButton.interactable = true;
    }
}