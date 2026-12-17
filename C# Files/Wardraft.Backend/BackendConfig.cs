// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Backend
public static class BackendConfig // TypeDefIndex: 1795
{
	// Fields
	public const string MetaAppId = "1482569407117717";
	public const string PlayFabTitleId = "18F10D";
	public const string SaveKey = "wd_save";
	public const float SaveDebounceSeconds = 6;
	public const float SaveMinIntervalSeconds = 60;
	public const float StartupWaitSeconds = 8;

	// Properties
	public static bool QuitOnEntitlementFail { get; }

	// Methods

	public static bool get_QuitOnEntitlementFail()
	{
		return false;
	}
}

