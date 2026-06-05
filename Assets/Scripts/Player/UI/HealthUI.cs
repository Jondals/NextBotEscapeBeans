using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    public Image healthImage;
    public PlayerMovement player;

    void Update()
    {
        if (!player) return;
        healthImage.fillAmount = player.GetHealthNormalized();
    }
}
