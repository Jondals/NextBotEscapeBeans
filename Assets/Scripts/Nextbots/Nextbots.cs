using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(NetworkObject))]
[RequireComponent(typeof(NextBotAudio))]
public abstract class NextBot : NetworkBehaviour
{
    [Header("Bot General Settings")]
    public string botName;
    public Sprite jumpscareSprite; // Para tu UI de jumpscare
    public float maxRoamDistance = 20f;

    // --- VARIABLES PROTEGIDAS PARA LOS BOTS HIJOS ---
    protected NavMeshAgent agent;
    protected Transform target;
    protected NextBotAudio audioCtrl;
    protected float stateTimer;
    protected int timesSeen;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        agent = GetComponent<NavMeshAgent>();
        audioCtrl = GetComponent<NextBotAudio>();

        agent.updateRotation = false;
        agent.updateUpAxis = false;

        stateTimer = 0f;
        timesSeen = 0;
    }

    void Update()
    {
        if (!IsServer || agent == null) return;

        target = GetClosestPlayer();
        if (target == null || !agent.isOnNavMesh) return;

        // Llamada a la lógica específica del bot
        UpdateBotLogic();

        LookAtTarget();
    }

    // Cada bot hijo debe implementar su propia lógica
    protected abstract void UpdateBotLogic();

    protected void LookAtTarget()
    {
        if (target == null) return;
        Vector3 dir = (target.position - transform.position).normalized;
        if (dir == Vector3.zero) return;
        float yRot = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(90f, yRot, 0f);
    }

    protected Transform GetClosestPlayer()
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");
        float min = Mathf.Infinity;
        Transform closest = null;

        foreach (GameObject p in players)
        {
            float d = Vector3.Distance(transform.position, p.transform.position);
            if (d < min)
            {
                min = d;
                closest = p.transform;
            }
        }
        return closest;
    }

    protected void KillPlayer(PlayerMovement player)
    {
        if (player != null)
        {
            audioCtrl?.PlayScreamer();
            player.KillInstantServerRpc();
        }
    }
}
