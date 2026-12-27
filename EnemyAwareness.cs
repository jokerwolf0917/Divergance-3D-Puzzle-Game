/// <summary>
/// Engine-independent state and timers for the stealth AI. Values of the
/// original states stay unchanged for compatibility with existing scripts.
/// </summary>
public enum EnemyStates
{
    GUARD = 0,
    PATROL = 1,
    CHASE = 2,
    DEAD = 3,
    INVESTIGATE = 4,
    RETURN = 5
}

public sealed class EnemyAwareness
{
    private readonly bool isGuard;
    private readonly float searchDuration;
    private readonly float travelTimeout;
    private float remainingTravel;
    private float remainingSearch;

    public EnemyStates State { get; private set; }
    public bool IsSearching { get; private set; }

    public EnemyAwareness(bool isGuard, float searchDuration, float travelTimeout)
    {
        this.isGuard = isGuard;
        this.searchDuration = System.Math.Max(0f, searchDuration);
        this.travelTimeout = System.Math.Max(0.1f, travelTimeout);
        State = isGuard ? EnemyStates.GUARD : EnemyStates.PATROL;
    }

    /// <summary>
    /// Tick once per frame with the current perception and navigation
    /// observations. Losing sight never grants knowledge of the player's new
    /// position. Search begins only after arrival or a bounded travel timeout.
    /// </summary>
    public void Tick(bool playerVisible, bool reachedLastKnownPosition, bool reachedHome, float deltaTime)
    {
        if (State == EnemyStates.DEAD)
            return;

        float elapsed = System.Math.Max(0f, deltaTime);
        if (playerVisible)
        {
            State = EnemyStates.CHASE;
            IsSearching = false;
            return;
        }

        switch (State)
        {
            case EnemyStates.CHASE:
                // Fresh loss of sight starts a fresh investigation.
                State = EnemyStates.INVESTIGATE;
                IsSearching = reachedLastKnownPosition;
                remainingTravel = travelTimeout;
                remainingSearch = searchDuration;
                break;

            case EnemyStates.INVESTIGATE:
                if (!IsSearching)
                {
                    remainingTravel -= elapsed;
                    if (reachedLastKnownPosition || remainingTravel <= 0f)
                        IsSearching = true;
                    // Do not count time spent travelling against search time.
                    return;
                }

                remainingSearch -= elapsed;
                if (remainingSearch <= 0f)
                {
                    State = EnemyStates.RETURN;
                    IsSearching = false;
                    remainingTravel = travelTimeout;
                }
                break;

            case EnemyStates.RETURN:
                remainingTravel -= elapsed;
                if (reachedHome || remainingTravel <= 0f)
                    State = isGuard ? EnemyStates.GUARD : EnemyStates.PATROL;
                break;
        }
    }

    public void MarkDead()
    {
        State = EnemyStates.DEAD;
        IsSearching = false;
    }
}
