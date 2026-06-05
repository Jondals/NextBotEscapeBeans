using Unity.Netcode;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(NetworkObject))]
public class Boxoffice : NetworkBehaviour
{
    [Header("Boxoffice Settings")]
    public Transform hinge;
    public float openAngle = 90f;
    public float openSpeed = 2f;

    private Quaternion closedRotation;
    private Quaternion openRotation;

    private NetworkVariable<bool> isOpen = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private Coroutine rotateCoroutine;

    private void Start()
    {
        if (hinge == null)
        {
            Debug.LogError("Hinge no asignado en Boxoffice");
            return;
        }

        closedRotation = hinge.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f); // ✅ eje Y
    }

    public override void OnNetworkSpawn()
    {
        isOpen.OnValueChanged += OnValueChanged;
    }

    public override void OnNetworkDespawn()
    {
        isOpen.OnValueChanged -= OnValueChanged;

        if (rotateCoroutine != null)
            StopCoroutine(rotateCoroutine);
    }

    private void OnValueChanged(bool oldValue, bool newValue)
    {
        if (!Application.isPlaying || hinge == null) return;

        if (rotateCoroutine != null)
            StopCoroutine(rotateCoroutine);

        rotateCoroutine = StartCoroutine(Rotate(newValue));
    }

    public void TryToggle()
    {
        if (!IsSpawned) return;
        ToggleServerRpc();
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void ToggleServerRpc()
    {
        if (!IsServer) return;
        isOpen.Value = !isOpen.Value;
    }

    private IEnumerator Rotate(bool open)
    {
        Quaternion target = open ? openRotation : closedRotation;

        while (Quaternion.Angle(hinge.localRotation, target) > 0.1f)
        {
            hinge.localRotation = Quaternion.Slerp(
                hinge.localRotation,
                target,
                Time.deltaTime * openSpeed
            );
            yield return null;
        }

        hinge.localRotation = target;
    }
}
