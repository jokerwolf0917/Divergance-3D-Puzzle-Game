// Dependency-free executable regression checks for the actual gameplay FSM.
using System;

internal static class Program
{
    private static int checks;

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new Exception(message);
    }

    private static void Main()
    {
        var guard = new EnemyAwareness(true, 3f, 4f);
        Check(guard.State == EnemyStates.GUARD, "Starts in guard mode.");
        guard.Tick(true, false, true, 0.1f);
        Check(guard.State == EnemyStates.CHASE, "Visible player initiates a chase.");
        guard.Tick(false, false, false, 0.1f);
        Check(guard.State == EnemyStates.INVESTIGATE && !guard.IsSearching, "Losing sight investigates last known position.");
        guard.Tick(false, false, false, 2f);
        Check(!guard.IsSearching, "Travel is not stationary search time.");
        guard.Tick(false, true, false, 1f);
        Check(guard.IsSearching, "Arrival starts search.");
        guard.Tick(false, true, false, 2f);
        Check(guard.State == EnemyStates.INVESTIGATE, "Full search duration is available after travel.");
        guard.Tick(false, true, false, 1f);
        Check(guard.State == EnemyStates.RETURN && !guard.IsSearching, "Search ends with return.");
        guard.Tick(false, true, false, 1f);
        Check(guard.State == EnemyStates.RETURN, "Guard returns before resuming guard.");
        guard.Tick(false, true, true, 0.1f);
        Check(guard.State == EnemyStates.GUARD, "Guard resumes at home.");

        var patrol = new EnemyAwareness(false, 2f, 4f);
        Check(patrol.State == EnemyStates.PATROL, "Starts in patrol mode.");
        patrol.Tick(true, false, false, 1f);
        patrol.Tick(false, true, false, 1f);
        Check(patrol.IsSearching, "Immediate arrival begins search.");
        patrol.Tick(false, true, false, 1.9f);
        patrol.Tick(true, true, false, 0.1f);
        Check(patrol.State == EnemyStates.CHASE && !patrol.IsSearching, "Reacquisition interrupts search.");
        patrol.Tick(false, true, false, 0.1f);
        patrol.Tick(false, true, false, 0.5f);
        Check(patrol.State == EnemyStates.INVESTIGATE, "New chase gets a fresh search timer.");
        patrol.Tick(false, true, false, 2f);
        Check(patrol.State == EnemyStates.RETURN, "Patrol also returns after search.");
        patrol.Tick(true, true, false, 1f);
        Check(patrol.State == EnemyStates.CHASE, "Reacquisition interrupts return.");
        patrol.Tick(false, true, false, 0.1f);
        patrol.Tick(false, true, false, 2f);
        patrol.Tick(false, true, true, 0.1f);
        Check(patrol.State == EnemyStates.PATROL, "Non-guard resumes patrol at home.");

        var blocked = new EnemyAwareness(false, 1f, 2f);
        blocked.Tick(true, false, false, 0.1f);
        blocked.Tick(false, false, false, 0.1f);
        blocked.Tick(false, false, false, 2f);
        Check(blocked.IsSearching, "Unreachable target does not cause indefinite travel.");
        blocked.Tick(false, false, false, 1f);
        blocked.Tick(false, false, false, 2f);
        Check(blocked.State == EnemyStates.PATROL, "Unreachable home does not cause indefinite return.");

        var dead = new EnemyAwareness(true, 1f, 2f);
        dead.Tick(true, false, false, 0.1f);
        dead.MarkDead();
        dead.Tick(true, false, false, 100f);
        Check(dead.State == EnemyStates.DEAD && !dead.IsSearching, "Dead state is terminal.");

        var clamped = new EnemyAwareness(true, -1f, 0f);
        clamped.Tick(true, false, false, 0f);
        clamped.Tick(false, false, false, 0f);
        clamped.Tick(false, false, false, -10f);
        Check(!clamped.IsSearching, "Negative time cannot advance timers.");
        clamped.Tick(false, false, false, 0.1f);
        clamped.Tick(false, false, false, 0f);
        Check(clamped.State == EnemyStates.RETURN, "Zero search duration is supported.");

        Check((int)EnemyStates.GUARD == 0 && (int)EnemyStates.PATROL == 1
            && (int)EnemyStates.CHASE == 2 && (int)EnemyStates.DEAD == 3,
            "Legacy enum numeric values preserved.");
        Console.WriteLine("PASS: " + checks + " EnemyAwareness assertions.");
    }
}
