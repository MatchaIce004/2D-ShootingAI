public enum DistanceState
{
    Near,
    Mid,
    Far
}

public enum FireState
{
    Ready,
    Cooldown
}

public struct EnemyState
{
    public DistanceState Distance;
    public bool Danger;
    public FireState FireState;

    public EnemyState(DistanceState distance, bool danger, FireState fireState)
    {
        Distance = distance;
        Danger = danger;
        FireState = fireState;
    }
}