using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Destino del teletransporte")]
    public Transform teleportTarget; // Empty dentro del portal donde debe aparecer el player

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
            //Debug.Log($"[Portal] Collider de portal '{name}' configurado como trigger.");
        }

        if (teleportTarget == null)
        {
            Debug.LogWarning($"[Portal] {name} no tiene asignado teleportTarget!");
        }
    }
}
