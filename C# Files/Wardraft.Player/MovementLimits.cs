// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
public static class MovementLimits // TypeDefIndex: 228
{
	// Fields
	public const float FlyMinSeconds = 9;
	public const float FlyMinTravelMeters = 25;
	public const float FlyMinRiseMeters = 6;
	public const float FlyStallResetSeconds = 0.5;
	public const float SpeedLimit = 25;
	public const float SpeedWindowSeconds = 1;
	public const float SpeedMinSeconds = 3;
	public const float TeleportMinMeters = 20;
	public const float TeleportWindowSeconds = 0.3;
	public const float TeleportStallSlackMeters = 5;
	public const float TeleportCatchUpSeconds = 1.2;
	public const int TeleportMinEvents = 2;
	public const float TeleportEventWindowSeconds = 120;
	public const float HoverMinSeconds = 15;
	public const float HoverMinHeightMeters = 4;
	public const float HoverLiveMeters = 0.015;
	public const float HoverLiveGapSeconds = 2.5;
	public const float HoverMaxVerticalSpeed = 0.5;
	public const float HoverMaxDriftMeters = 3;
	public const float HoverSurfaceReach = 3;
	public const float JoinGraceSeconds = 6;
	public const float ExcuseGraceSeconds = 4;
	public const float MaxSampleGapSeconds = 0.5;
	public const float MoveEpsilonMeters = 0.002;
}

