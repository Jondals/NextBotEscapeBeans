using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CustomizationMenu : MonoBehaviour
{
    [Header("Player Name UI")]
    public TMP_Text playerNameLabel;
    public TMP_InputField playerNameInput;
    public Button okButton;

    [Header("Back Button")]
    public Button backButton;

    [Header("Camera Travelling")]
    public CameraTravelling cameraTravelling;

    private void Start()
    {
        // Inicializa label con nombre guardado
        if (playerNameLabel != null)
            playerNameLabel.text = GameSettings.Instance.PlayerName;

        if (playerNameInput != null)
            playerNameInput.text = GameSettings.Instance.PlayerName;

        // Listeners
        if (backButton != null)
            backButton.onClick.AddListener(BackToMainMenu);

        if (okButton != null)
            okButton.onClick.AddListener(UpdatePlayerName);
    }

    void BackToMainMenu()
    {
        if (cameraTravelling != null)
        {
            cameraTravelling.PlayPath("Menu");
        }
    }

    void UpdatePlayerName()
    {
        string newName = playerNameInput != null ? playerNameInput.text : playerNameLabel.text;

        if (!string.IsNullOrEmpty(newName))
        {
            GameSettings.Instance.SetPlayerName(newName);

            if (playerNameLabel != null)
                playerNameLabel.text = newName;
        }
    }
}
