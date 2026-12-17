// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public enum ConnectionState // TypeDefIndex: 412
{
	// Fields
	public int value__; // 0x0
	public const ConnectionState Disconnected = 0;
	public const ConnectionState Connecting = 1;
	public const ConnectionState Connected = 2;
	public const ConnectionState JoiningRoom = 3;
	public const ConnectionState InRoom = 4;
}

