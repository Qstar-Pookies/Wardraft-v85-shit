// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public struct GlassBreakRecord // TypeDefIndex: 584
{
	// Fields
	public int id; // 0x0
	public BreakCause cause; // 0x4
	public Vector2 impact; // 0x8
	public Vector3 vec; // 0x10
	public int seed; // 0x1C
	public int timeMs; // 0x20
	public int actor; // 0x24

	// Properties
	public bool Blast { get; }

	// Methods

	public bool get_Blast()
	{
		return this.cause == 3;
	}

	public bool Before(GlassBreakRecord o)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		bool bVar4;

		iVar2 = this.timeMs;
		iVar3 = o.timeMs;
		bVar4 = SBORROW4(iVar2,iVar3);
		iVar1 = iVar2 - iVar3;
		if (iVar2 == iVar3) {
			bVar4 = SBORROW4(this.actor,o.actor);
			iVar1 = this.actor - o.actor;
		}
		return iVar1 < 0 != bVar4;
	}
}

