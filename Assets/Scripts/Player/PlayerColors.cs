using UnityEngine;
using TMPro;
using Unity.Netcode;
using Unity.Collections;
using System.Collections;

public class PlayerColors : NetworkBehaviour
{
    [Header("Renderers del jugador")]
    public Renderer[] bodyParts;

    [Header("Texto del nombre")]
    public TextMeshPro nameText;

    [Header("Network Variables")]
    public NetworkVariable<Color> PlayerColor = new NetworkVariable<Color>(Color.white);
    public NetworkVariable<FixedString32Bytes> PlayerName = new NetworkVariable<FixedString32Bytes>();

    public override void OnNetworkSpawn()
    {
        // Suscribirse a cambios de NetworkVariables
        PlayerColor.OnValueChanged += (_, __) => UpdateColor();
        PlayerName.OnValueChanged += (_, __) => UpdateName();

        // Host o cliente propio
        if (IsOwner)
        {
            // Esperar 1 frame para asegurarnos de que Netcode ha asignado autoridad
            StartCoroutine(ApplyLocalSettingsNextFrame());
        }

        // Aplicar los valores actuales para que nadie vea negro mientras se sincroniza
        UpdateColor();
        UpdateName();
    }

    private IEnumerator ApplyLocalSettingsNextFrame()
    {
        yield return null; // Espera 1 frame

        if (IsServer)
        {
            // Host: asigna directamente sus NetworkVariables
            PlayerColor.Value = GameSettings.Instance.PlayerColor;
            PlayerName.Value = GameSettings.Instance.PlayerName;
        }
        else
        {
            // Cliente: envía RPC al servidor
            SetPlayerColorRpc(GameSettings.Instance.PlayerColor);
            SetPlayerNameRpc(GameSettings.Instance.PlayerName);
        }

        // Aplicar de nuevo para asegurar que el host se vea bien
        UpdateColor();
        UpdateName();
    }

    private void UpdateColor()
    {
        if (bodyParts == null) return;

        foreach (var r in bodyParts)
        {
            if (r == null) continue;

            if (!r.material.name.EndsWith("(Instance)"))
                r.material = new Material(r.material);

            r.material.color = PlayerColor.Value;
            if (r.material.HasProperty("_BaseColor"))
                r.material.SetColor("_BaseColor", PlayerColor.Value);
            else if (r.material.HasProperty("_Color"))
                r.material.SetColor("_Color", PlayerColor.Value);
        }
    }

    private void UpdateName()
    {
        if (nameText != null)
            nameText.text = PlayerName.Value.ToString();
    }

    // --------------------
    // RPCs al servidor
    // --------------------
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    public void SetPlayerColorRpc(Color c)
    {
        PlayerColor.Value = c;
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    public void SetPlayerNameRpc(string name)
    {
        PlayerName.Value = name;
    }
}
