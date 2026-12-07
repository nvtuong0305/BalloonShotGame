using UnityEngine;

public enum BalloonKind { Normal, Gold, Slow }

public sealed class ArcadeRound
{
    public const int StartingLives = 3;
    public const int ChallengeDuration = 60;
    private const float ComboWindow = 2.2f;
    private const float SlowDuration = 3.5f;

    public bool Timed { get; }
    public int Score { get; private set; }
    public int Lives { get; private set; } = StartingLives;
    public int Combo { get; private set; }
    public int BestCombo { get; private set; }
    public bool Finished => Timed ? elapsed >= ChallengeDuration : Lives == 0;
    public int SecondsLeft => Mathf.Max(0, Mathf.CeilToInt(ChallengeDuration - elapsed));
    public bool IsSlow => elapsed < slowUntil;
    public float SpeedScale => IsSlow ? 0.62f : 1f;
    public float Difficulty => Mathf.Clamp01(elapsed / 80f + Score / 240f);

    private float elapsed;
    private float lastPop;
    private float slowUntil;

    public ArcadeRound(bool timed) => Timed = timed;

    public void Tick(float delta)
    {
        elapsed += delta;
        if (Combo > 0 && elapsed - lastPop > ComboWindow) Combo = 0;
    }

    public int Pop(BalloonKind kind)
    {
        lastPop = elapsed;
        Combo++;
        BestCombo = Mathf.Max(BestCombo, Combo);
        int points = (kind == BalloonKind.Gold ? 3 : 1) + Mathf.Min((Combo - 1) / 4, 2);
        Score += points;
        if (kind == BalloonKind.Slow) slowUntil = elapsed + SlowDuration;
        return points;
    }

    public void Escape()
    {
        Combo = 0;
        if (!Timed && Lives > 0) Lives--;
    }
}
