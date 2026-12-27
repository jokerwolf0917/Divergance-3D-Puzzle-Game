using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class enemycontroller : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator anim;
    private EnemyAwareness awareness;
    private float chaseSpeed;
    private Vector3 home;
    private Vector3 lastKnownPosition;
    private Vector3 waypoint;
    private bool hasWaypoint;
    private float nextPatrolTime;

    private Vector3 lastDestination;
    private float nextRepathTime;
    private bool hasDestination;
    private readonly Collider[] nearby = new Collider[32];

    [Header("Basic Settings")]
    [Min(0f)] public float sightRadius;
    public bool isGuard;
    [Min(0f)] public float lookAtTime;

    [Header("Patrol State")]
    [Min(0f)] public float patrolRange;

    [Header("Stealth / Investigation")]
    [Range(1f, 360f)] public float fieldOfView = 360f;
    [Min(0f)] public float eyeHeight = 1f;
    public LayerMask playerLayers = ~0;
    // Set this to wall/terrain layers (not player/enemy layers) in the Inspector.
    public LayerMask occlusionLayers = 0;
    [Min(0.1f)] public float travelTimeout = 10f;
    [Min(0.05f)] public float repathInterval = 0.2f;

    public EnemyStates State
    {
        get { return awareness == null ? (isGuard ? EnemyStates.GUARD : EnemyStates.PATROL) : awareness.State; }
    }

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        chaseSpeed = agent.speed;
        home = transform.position;
        lastKnownPosition = home;
        awareness = new EnemyAwareness(isGuard, lookAtTime, travelTimeout);
    }

    private void Update()
    {
        if (awareness == null || agent == null || !agent.enabled || !agent.isOnNavMesh)
        {
            SetAnimation(false, false, false);
            return;
        }

        if (awareness.State == EnemyStates.DEAD)
        {
            StopAgent();
            SetAnimation(false, false, false);
            return;
        }

        Vector3 observedPosition;
        bool visible = TryFindPlayer(out observedPosition);
        if (visible)
            lastKnownPosition = observedPosition;

        EnemyStates previous = awareness.State;
        awareness.Tick(visible, ArrivedAt(lastKnownPosition), ArrivedAt(home), Time.deltaTime);

        if (previous != awareness.State)
        {
            // Avoid a stale path/animation or a patrol timer leaking into
            // another state. Keep the same serialized Inspector fields.
            StopAgent();
            hasWaypoint = false;
            nextPatrolTime = Time.time;
        }

        switch (awareness.State)
        {
            case EnemyStates.GUARD:
                StopAgent();
                SetAnimation(false, false, false);
                break;

            case EnemyStates.PATROL:
                agent.speed = chaseSpeed * 0.5f;
                UpdatePatrol();
                break;

            case EnemyStates.CHASE:
                agent.speed = chaseSpeed;
                MoveTowards(lastKnownPosition);
                SetAnimation(false, true, true);
                break;

            case EnemyStates.INVESTIGATE:
                agent.speed = chaseSpeed * 0.5f;
                if (awareness.IsSearching)
                {
                    StopAgent();
                    SetAnimation(false, true, false);
                }
                else
                {
                    MoveTowards(lastKnownPosition);
                    SetAnimation(true, false, false);
                }
                break;

            case EnemyStates.RETURN:
                agent.speed = chaseSpeed * 0.5f;
                MoveTowards(home);
                SetAnimation(true, false, false);
                break;
        }
    }

    private void UpdatePatrol()
    {
        if (!hasWaypoint && Time.time >= nextPatrolTime)
        {
            hasWaypoint = TryChooseWaypoint(out waypoint);
            if (!hasWaypoint)
                nextPatrolTime = Time.time + Mathf.Max(0.2f, lookAtTime);
        }

        if (!hasWaypoint)
        {
            StopAgent();
            SetAnimation(false, false, false);
            return;
        }

        bool pathFailed = hasDestination && !agent.pathPending &&
            agent.pathStatus != NavMeshPathStatus.PathComplete;
        if (ArrivedAt(waypoint) || pathFailed)
        {
            hasWaypoint = false;
            nextPatrolTime = Time.time + Mathf.Max(0.2f, lookAtTime);
            StopAgent();
            SetAnimation(false, false, false);
            return;
        }

        MoveTowards(waypoint);
        SetAnimation(!agent.isStopped, false, false);
    }

    private bool TryChooseWaypoint(out Vector3 point)
    {
        point = transform.position;
        if (patrolRange <= 0f)
            return false;

        // Try a few reachable, bounded patrol points instead of assigning an
        // arbitrary point that may have no complete NavMesh path.
        var path = new NavMeshPath();
        for (int attempt = 0; attempt < 5; attempt++)
        {
            Vector2 offset = Random.insideUnitCircle * patrolRange;
            Vector3 candidate = home + new Vector3(offset.x, 0f, offset.y);
            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, Mathf.Max(1f, patrolRange * 0.25f), agent.areaMask)
                && Vector3.Distance(home, hit.position) <= patrolRange
                && agent.CalculatePath(hit.position, path)
                && path.status == NavMeshPathStatus.PathComplete)
            {
                point = hit.position;
                return true;
            }
        }

        return false;
    }

    private bool ArrivedAt(Vector3 destination)
    {
        float stoppingDistance = Mathf.Max(agent.stoppingDistance, 0.1f);
        if ((transform.position - destination).sqrMagnitude <= stoppingDistance * stoppingDistance)
            return true;

        // Only use the path distance if it still describes this destination.
        return hasDestination && (lastDestination - destination).sqrMagnitude < 0.01f
            && !agent.pathPending && agent.hasPath
            && agent.pathStatus == NavMeshPathStatus.PathComplete
            && agent.remainingDistance <= stoppingDistance;
    }

    private void MoveTowards(Vector3 destination)
    {
        agent.isStopped = false;
        // Bound SetDestination traffic even if the player is moving.
        if (hasDestination && Time.time < nextRepathTime)
            return;

        if (hasDestination && (lastDestination - destination).sqrMagnitude < 0.01f
            && (agent.pathPending || (agent.hasPath && agent.pathStatus == NavMeshPathStatus.PathComplete)))
            return;

        if (Time.time < nextRepathTime)
            return;

        hasDestination = agent.SetDestination(destination);
        if (hasDestination)
            lastDestination = destination;
        nextRepathTime = Time.time + Mathf.Max(0.05f, repathInterval);
    }

    private void StopAgent()
    {
        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            if (!agent.isStopped || agent.hasPath || agent.pathPending)
            {
                agent.isStopped = true;
                // ResetPath completes an active off-mesh link immediately.
                // Preserve the link instead of teleporting a character.
                if (!agent.isOnOffMeshLink)
                    agent.ResetPath();
            }
        }
        hasDestination = false;
        nextRepathTime = Time.time;
    }

    private bool TryFindPlayer(out Vector3 position)
    {
        position = lastKnownPosition;
        if (sightRadius <= 0f)
            return false;

        int count = Physics.OverlapSphereNonAlloc(transform.position, sightRadius, nearby,
            playerLayers, QueryTriggerInteraction.Collide);
        // The non-allocating common path avoids a per-frame garbage allocation.
        // Fall back only on saturation so a crowded scene cannot hide a player.
        Collider[] candidates = nearby;
        if (count == nearby.Length)
        {
            candidates = Physics.OverlapSphere(transform.position, sightRadius,
                playerLayers, QueryTriggerInteraction.Collide);
            count = candidates.Length;
        }

        float closest = float.PositiveInfinity;
        bool found = false;
        Vector3 eyes = transform.position + Vector3.up * eyeHeight;
        for (int i = 0; i < count; i++)
        {
            Collider candidate = candidates[i];
            if (candidate == null)
                continue;

            Transform player = candidate.transform;
            while (player != null && !player.CompareTag("Player"))
                player = player.parent;
            if (player == null)
                continue;

            Vector3 sightPoint = candidate.bounds.center;
            Vector3 flatDirection = sightPoint - eyes;
            flatDirection.y = 0f;
            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (flatDirection.sqrMagnitude > 0.001f && forward.sqrMagnitude > 0.001f
                && Vector3.Angle(forward, flatDirection) > fieldOfView * 0.5f)
                continue;

            if (occlusionLayers.value != 0 && Physics.Linecast(eyes, sightPoint,
                    occlusionLayers, QueryTriggerInteraction.Ignore))
                continue;

            float distance = (player.position - transform.position).sqrMagnitude;
            if (distance < closest)
            {
                closest = distance;
                position = player.position;
                found = true;
            }
        }
        return found;
    }

    private void SetAnimation(bool walk, bool chase, bool follow)
    {
        if (anim == null)
            return;

        anim.SetBool("Walk", walk);
        anim.SetBool("Chase", chase);
        anim.SetBool("Follow", follow);
    }

    // An existing health/damage script can call this explicitly when appropriate.
    public void MarkDead()
    {
        if (awareness != null)
            awareness.MarkDead();
        StopAgent();
        SetAnimation(false, false, false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, sightRadius);
    }
}
