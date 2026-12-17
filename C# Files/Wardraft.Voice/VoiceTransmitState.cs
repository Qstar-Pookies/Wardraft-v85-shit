// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
public sealed class VoiceTransmitState // TypeDefIndex: 189
{
	// Fields
	[CompilerGenerated]
	private bool <Wanted>k__BackingField; // 0x10
	[CompilerGenerated]
	private bool <Blocked>k__BackingField; // 0x11
	private bool initialized; // 0x12
	private bool lastApplied; // 0x13

	// Properties
	public bool Wanted { get; set; }
	public bool Blocked { get; set; }
	public bool Effective { get; }

	// Methods

	[CompilerGenerated]
	public bool get_Wanted()
	{
		return this._Wanted_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Wanted(bool value)
	{
		this._Wanted_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_Blocked()
	{
		return this._Blocked_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Blocked(bool value)
	{
		this._Blocked_k__BackingField = value;
		return;
	}

	public bool get_Effective()
	{
		if (this._Wanted_k__BackingField != false) {
			return this._Blocked_k__BackingField == false;
		}
		return false;
	}

	public void SetBlocked(bool blocked)
	{
		this._Blocked_k__BackingField = blocked;
		return;
	}

	public void SetWanted(bool wanted)
	{
		this._Wanted_k__BackingField = wanted;
		this.initialized = true;
		return;
	}

	public bool Sync(bool actual)
	{
		if (this.initialized == false) {
			this._Wanted_k__BackingField = actual;
			this.initialized = true;
		joined_r0x029c39ac:
			if (!actual) goto LAB_029c39c8;
		}
		else {
			if (this.lastApplied != actual) {
				this._Wanted_k__BackingField = actual;
				goto joined_r0x029c39ac;
			}
			if (this._Wanted_k__BackingField == false) {
				actual = false;
				goto LAB_029c39c8;
			}
		}
		actual = this._Blocked_k__BackingField == false;
		LAB_029c39c8:
		this.lastApplied = actual;
		return actual;
	}

	public void .ctor()
	{
		this._Wanted_k__BackingField = true;
		return;
	}
}

