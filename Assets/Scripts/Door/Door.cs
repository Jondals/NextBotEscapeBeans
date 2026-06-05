using Unity.Netcode;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(NetworkObject))]
public class Door : NetworkBehaviour
{
    [Header("Door Settings")]
    public Transform hinge;
    public float openAngle = 90f;
    public float openSpeed = 2f;
    public bool requiresKey = true;
    public int requiredKeyId = 0;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private NetworkVariable<bool> isOpen = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private NetworkVariable<bool> keyConsumed = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private Coroutine rotateCoroutine;

    private void Start()
    {
        if (hinge == null)
        {
            Debug.LogError("Hinge no asignado en Door");
            return;
        }

        closedRotation = hinge.localRotation;
        openRotation = closedRotation * Quaternion.Euler(openAngle, 0f, 0f);
    }

    public override void OnNetworkSpawn()
    {
        isOpen.OnValueChanged += OnDoorValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        isOpen.OnValueChanged -= OnDoorValueChanged;

        if (rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
            rotateCoroutine = null;
        }
    }

    private void OnDoorValueChanged(bool oldValue, bool newValue)
    {
        if (!Application.isPlaying || hinge == null) return;

        if (rotateCoroutine != null)
            StopCoroutine(rotateCoroutine);

        rotateCoroutine = StartCoroutine(RotateDoor(newValue));
    }

    public void TryToggleDoor(PlayerKeys player)
    {
        if (!Application.isPlaying || !IsSpawned) return;
        ToggleDoorServerRpc(player.OwnerClientId);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void ToggleDoorServerRpc(ulong playerId)
    {
        if (!IsServer) return;
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(playerId, out var client)) return;

        PlayerKeys playerKeys = client.PlayerObject.GetComponent<PlayerKeys>();
        if (playerKeys == null) return;

        ToggleDoorLogic(playerKeys);
    }

    private void ToggleDoorLogic(PlayerKeys player)
    {
        bool opening = !isOpen.Value;

        if (requiresKey && !keyConsumed.Value && opening)
        {
            if (!player.HasKey(requiredKeyId))
            {
                Debug.Log("[Door] Player no tiene la llave necesaria.");
                return;
            }

            player.ConsumeKeyServerRpc(requiredKeyId);
            keyConsumed.Value = true;
            requiresKey = false;
        }

        isOpen.Value = !isOpen.Value;
    }

    private IEnumerator RotateDoor(bool open)
    {
        if (hinge == null) yield break;

        Quaternion target = open ? openRotation : closedRotation;

        while (Quaternion.Angle(hinge.localRotation, target) > 0.1f)
        {
            if (!Application.isPlaying || hinge == null) yield break;
            hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * openSpeed);
            yield return null;
        }

        hinge.localRotation = target;
    }
}
