using UnityEngine;
using UnityEngine.AI;

public class NextBotStandard : NextBot
{
    [Header("Standard Bot Settings")]
    public float stalkingSpeed = 5f;
    public float pursueSpeed = 8f;
    public float attackSpeed = 12f;
    public float hideSpeed = 10f;
    public int attackTriggerTimes = 3;
    public float pursueMaxTime = 5f;
    public float hideDelay = 1.5f;

    private enum BotState { Stalking, Pursue, Attacking, Hiding }
    private BotState state = BotState.Stalking;
    private float hideTimer;

    protected override void UpdateBotLogic()
    {
        switch (state)
        {
            case BotState.Stalking: Stalking(); break;
            case BotState.Pursue: Pursue(); break;
            case BotState.Attacking: Attacking(); break;
            case BotState.Hiding: Hiding(); break;
        }
    }

    void Stalking()
    {
        agent.speed = stalkingSpeed;

        Vector3 offset = Random.insideUnitSphere * 2f;
        offset.y = 0f;
        agent.SetDestination(target.position + offset);

        float angle = Vector3.Angle(target.forward, transform.position - target.position);
        if (angle < 50f)
        {
            stateTimer += Time.deltaTime;
            if (stateTimer > 1.5f)
            {
                state = BotState.Pursue;
                stateTimer = 0f;
            }
        }
        else stateTimer = 0f;
    }

    void Pursue()
    {
        agent.speed = pursueSpeed;
        agent.SetDestination(target.position);
        stateTimer += Time.deltaTime;

        if (Vector3.Distance(transform.position, target.position) < 2f && timesSeen >= attackTriggerTimes)
            state = BotState.Attacking;

        if (stateTimer > pursueMaxTime)
        {
            stateTimer = 0f;
            state = Random.value < 0.7f ? BotState.Hiding : BotState.Stalking;
        }
    }

    void Attacking()
    {
        agent.speed = attackSpeed;
        agent.SetDestination(target.position);

        if (Vector3.Distance(transform.position, target.position) < 1.5f)
        {
            KillPlayer(target.GetComponent<PlayerMovement>());
            state = BotState.Stalking;
        }
    }

    void Hiding()
    {
        agent.speed = hideSpeed;

        Vector3 dir = (transform.position - target.position).normalized;
        Vector3 hidePos = transform.position + dir * Random.Range(5f, maxRoamDistance);

        if (NavMesh.SamplePosition(hidePos, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);

        hideTimer += Time.deltaTime;
        if (hideTimer > hideDelay)
        {
            hideTimer = 0f;
            state = BotState.Stalking;
        }
    }
}
