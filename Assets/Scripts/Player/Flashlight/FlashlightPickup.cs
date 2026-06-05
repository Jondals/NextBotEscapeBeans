using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(NetworkObject))]
public class FlashlightPickup : NetworkBehaviour
{
    [Header("Lights")]
    public Light spotLight;
    public Light pointLight;

    public NetworkVariable<bool> isOn = new NetworkVariable<bool>(
        writePerm: NetworkVariableWritePermission.Server
    );

    private Collider col;

    private void Awake()
    {
        col = GetComponent<Collider>();
    }

    public override void OnNetworkSpawn()
    {
        ApplyLightState(isOn.Value);
        isOn.OnValueChanged += (o, n) => ApplyLightState(n);
    }

    // ================== PICKUP ==================
    [Rpc(SendTo.Server)]
    public void PickupServerRpc(ulong ownerId)
    {
        NetworkObject.ChangeOwnership(ownerId);

        // 🔥 IMPORTANTE: desactivar collider en TODOS
        SetPickedUpClientRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void SetPickedUpClientRpc()
    {
        if (col)
            col.enabled = false;
    }

    // ================== TOGGLE ==================
    public void ToggleLightLocal()
    {
        ToggleLightServerRpc();
    }

    [Rpc(SendTo.Server)]
    private void ToggleLightServerRpc()
    {
        isOn.Value = !isOn.Value;
    }

    private void ApplyLightState(bool state)
    {
        if (spotLight) spotLight.enabled = state;
        if (pointLight) pointLight.enabled = state;
    }
}
