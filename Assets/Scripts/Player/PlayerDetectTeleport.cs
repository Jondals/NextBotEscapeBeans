using UnityEngine;
using Unity.Netcode;
using System.Collections;

public class PlayerPortalHandler : NetworkBehaviour
{
    public float cooldown = 2f;
    private bool canTeleport = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsOwner) return;

        Portal portal = other.GetComponent<Portal>();
        if (portal != null && canTeleport && portal.teleportTarget != null)
        {
            Debug.Log($"[PortalHandler] Player {OwnerClientId} detectó portal '{portal.name}', llamando ServerRpc.");
            TeleportServerRpc(portal.teleportTarget.position, portal.teleportTarget.rotation);
            StartCoroutine(ResetCooldown());
        }
    }

    // 🔥 NUEVA API (reemplaza RequireOwnership = false)
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void TeleportServerRpc(Vector3 targetPos, Quaternion targetRot)
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = targetPos;
        transform.rotation = targetRot;

        if (cc != null) cc.enabled = true;

        Debug.Log($"[PortalHandler] ServerRpc: Player {OwnerClientId} teletransportado a {targetPos}");

        TeleportClientRpc(targetPos, targetRot);
    }

    [ClientRpc]
    private void TeleportClientRpc(Vector3 targetPos, Quaternion targetRot)
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        transform.position = targetPos;
        transform.rotation = targetRot;

        if (cc != null) cc.enabled = true;

        Debug.Log($"[PortalHandler] ClientRpc: Player {OwnerClientId} movido a {targetPos} en cliente.");
    }

    private IEnumerator ResetCooldown()
    {
        canTeleport = false;
        yield return new WaitForSeconds(cooldown);
        canTeleport = true;
        Debug.Log($"[PortalHandler] Player {OwnerClientId} puede teletransportarse de nuevo.");
    }
}
