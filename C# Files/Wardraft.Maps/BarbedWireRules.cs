// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Maps
public sealed class BarbedWireRules // TypeDefIndex: 561
{
	// Fields
	public int Damage; // 0x10
	public float Interval; // 0x14
	private float lastTick; // 0x18

	// Methods

	public int Tick(bool touching, float now)
	{
		int iVar1;

		if ((!touching) || (now - this.lastTick < this.Interval)) {
			iVar1 = 0;
		}
		else {
			iVar1 = this.Damage;
			this.lastTick = now;
		}
		return iVar1;
	}

	public void Reset()
	{
		this.lastTick = -INFINITY;
		return;
	}

	public void .ctor()
	{
		this.Damage = 10;
		this.Interval = 0.5;
		this.lastTick = -INFINITY;
		return;
	}
}

