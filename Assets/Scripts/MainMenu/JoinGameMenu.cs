using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;

public class JoinGameMenu : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField lobbyCodeInput;
    public Button okButton;
    public Button backButton;

    [Header("Menus")]
    public GameObject joinMenu;   // menú actual
    public GameObject backMenu;   // menú anterior


    [Header("Camera Travelling")]
    public CameraTravelling cameraTravelling;

    private void Start()
    {
        okButton.onClick.AddListener(async () => await JoinLobby());
        backButton.onClick.AddListener(Back);
    }

    private async Task JoinLobby()
    {
        string code = lobbyCodeInput.text.Trim();

        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("[RELAY] Código de lobby vacío");
            return;
        }

        if (RelayManager.Instance == null)
        {
            Debug.LogError("[RELAY] RelayManager no inicializado");
            return;
        }

        Debug.Log("[RELAY] Intentando unirse con join code: " + code);

        try
        {
            await RelayManager.Instance.StartClientRelay(code);
            if (cameraTravelling != null)
            {
                cameraTravelling.PlayPath("Lobby");
            }
            Debug.Log("[RELAY] Conexión al lobby iniciada correctamente");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[RELAY] Error al unirse al lobby: " + e.Message);
        }
    }

    private void Back()
    {
        if (joinMenu != null)
            joinMenu.SetActive(false);

        if (backMenu != null)
            backMenu.SetActive(true);
    }
}
