// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Combat
public sealed class KillStreak // TypeDefIndex: 1688
{
	// Fields
	public float Window; // 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x14
	[CompilerGenerated]
	private float <LastKillTime>k__BackingField; // 0x18

	// Properties
	public int Count { get; set; }
	public float LastKillTime { get; set; }

	// Methods

	[CompilerGenerated]
	public int get_Count()
	{
		return this._Count_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Count(int value)
	{
		this._Count_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LastKillTime()
	{
		return this._LastKillTime_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastKillTime(float value)
	{
		this._LastKillTime_k__BackingField = value;
		return;
	}

	public int RegisterKill(float time)
	{
		int iVar1;

		iVar1 = 1;
		if ((0 < this._Count_k__BackingField) && (iVar1 = 1, time - this._LastKillTime_k__BackingField <= this.Window)) {
			iVar1 = this._Count_k__BackingField + 1;
		}
		this._Count_k__BackingField = iVar1;
		this._LastKillTime_k__BackingField = time;
		return iVar1;
	}

	public void Reset()
	{
		this._Count_k__BackingField = 0;
		this._LastKillTime_k__BackingField = -INFINITY;
		return;
	}

	public void .ctor()
	{
		this.Window = 4.0;
		this._LastKillTime_k__BackingField = -INFINITY;
		return;
	}
}

