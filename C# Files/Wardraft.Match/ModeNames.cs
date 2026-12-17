// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public static class ModeNames // TypeDefIndex: 537
{
	// Fields
	public const string DraftZone = "DRAFT ZONE";
	public const string Deathmatch = "DEATHMATCH";

	// Properties
	public static string Current { get; }

	// Methods

	public static string Of(bool deathmatch)
	{
		System_String_o **ppSVar1;

		ppSVar1 = &"DEATHMATCH";
		if (!deathmatch) {
			ppSVar1 = &"DRAFT ZONE";
		}
		return *ppSVar1;
	}

	public static string get_Current()
	{
		System_String_o **ppSVar1;
		bool bVar2;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
		ppSVar1 = &"DEATHMATCH";
		if (!bVar2) {
			ppSVar1 = &"DRAFT ZONE";
		}
		return *ppSVar1;
	}
}

