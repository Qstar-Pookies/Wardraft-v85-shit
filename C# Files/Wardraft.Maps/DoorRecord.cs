// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public struct DoorRecord // TypeDefIndex: 597
{
	// Fields
	public bool targetOpen; // 0x0
	public int startMs; // 0x4
	public int presser; // 0x8

	// Properties
	public static DoorRecord StartOpen { get; }

	// Methods

	public static DoorRecord get_StartOpen()
	{
		return (Wardraft_Maps_DoorRecord_o)ZEXT812(0xc000000000000001);
	}
}

