using SkiaSharp;

namespace RollingMaze;

internal sealed record BallProfile(
    string Name, int ScoreValue, float MaxSpeed,
    float Friction, float Inertia, float Bounce, float Attraction,
    SKColor Highlight, SKColor BaseColor, SKColor Shadow)
{
    // Tune each ball here. Ratings run from 1 (low) to 3 (high), with 2
    // matching Silver's original response. Fractional ratings work too.
    public static BallProfile Wood { get; } = new("Wood", 1, 650f,
        Friction: 3f, Inertia: 1f, Bounce: 3f, Attraction: 3f,
        new SKColor(225, 169, 91), new SKColor(145, 82, 40), new SKColor(70, 36, 21));

    public static BallProfile Silver { get; } = new("Silver", 2, 850f,
        Friction: 2f, Inertia: 2f, Bounce: 2f, Attraction: 2f,
        new SKColor(250, 253, 255), new SKColor(150, 164, 170), new SKColor(56, 65, 70));

    public static BallProfile Gold { get; } = new("Gold", 3, 950f,
        Friction: 2f, Inertia: 3f, Bounce: 1f, Attraction: 1f,
        new SKColor(255, 240, 142), new SKColor(211, 158, 34), new SKColor(100, 64, 8));

    public float RollingResistance => 2f * Friction;

    // Higher inertia makes the same tilt change the ball's velocity more slowly.
    public float Acceleration => 1280f / (1f + (0.2f * (Inertia - 2f)));

    // Restitution is the fraction of speed retained along the collision normal.
    public float Restitution => Math.Clamp(0.26f * Bounce, 0f, 1f);
    public float KnockLaunchSpeed => 440f + (66f * (Bounce - 2f));

    public float BlackHolePull => 0.375f * Attraction;
}
