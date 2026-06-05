using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LobbyCodeManager : MonoBehaviour
{
    public static LobbyCodeManager Instance;

    [Header("UI")]
    public TMP_Text lobbyCodeText;
    public Button copyCodeButton;

    private void Awake()
    {
        // Singleton seguro
        if (Instance == null)
        {
            Instance = this;
            // Asegurarte que es root antes de DontDestroyOnLoad si quieres mantenerlo
            if (transform.parent != null) transform.SetParent(null);
            // DontDestroyOnLoad(gameObject); // solo si quieres que sobreviva entre escenas
        }
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (copyCodeButton != null)
            copyCodeButton.onClick.AddListener(CopyCode);

        // Esperar que RelayManager esté listo antes de actualizar UI
        StartCoroutine(WaitForRelay());
    }

    IEnumerator WaitForRelay()
    {
        while (RelayManager.Instance == null)
            yield return null;

        while (string.IsNullOrEmpty(RelayManager.Instance.JoinCode))
        {
            lobbyCodeText.text = "Generando...";
            yield return null;
        }

        UpdateUI();
    }

    public void UpdateUI()
    {
        if (lobbyCodeText == null) return;

        if (RelayManager.Instance == null || !NetworkManager.Singleton.IsHost)
        {
            lobbyCodeText.text = "-----";
            return;
        }

        lobbyCodeText.text = RelayManager.Instance.JoinCode ?? "Generando...";
    }

    void CopyCode()
    {
        if (!NetworkManager.Singleton.IsHost) return;

        if (RelayManager.Instance != null && !string.IsNullOrEmpty(RelayManager.Instance.JoinCode))
        {
            GUIUtility.systemCopyBuffer = RelayManager.Instance.JoinCode;
            Debug.Log("[RELAY] Código copiado: " + RelayManager.Instance.JoinCode);
        }
    }
}