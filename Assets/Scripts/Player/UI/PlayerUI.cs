using Unity.Netcode;
using UnityEngine;

public class PlayerUI : NetworkBehaviour
{
    public CircularBarUI healthBar;
    public CircularBarUI staminaBar;

    PlayerMovement player;
    Canvas canvas;

    public override void OnNetworkSpawn()
    {
        canvas = GetComponentInChildren<Canvas>();

        if (!IsOwner)
        {
            if (canvas) canvas.gameObject.SetActive(false);
            return;
        }

        player = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (!IsOwner || player == null) return;

        healthBar.SetValue(player.GetHealthNormalized());
        staminaBar.SetValue(player.GetStaminaNormalized());
    }
}
