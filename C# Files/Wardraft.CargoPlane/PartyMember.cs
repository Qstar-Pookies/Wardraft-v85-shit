// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class PartyMember // TypeDefIndex: 275
{
	// Fields
	public string uid; // 0x10
	public string name; // 0x18
	public int order; // 0x20
	public MemberStatus status; // 0x24
	public PartyMode mode; // 0x25
	public string session; // 0x28
	public bool matchJoinable; // 0x30
	public int matchAlive; // 0x34
	public byte matchPhase; // 0x38
	public int matchSecondsLeft; // 0x3C

	// Methods

	public void CopyFrom(PartyMember o)
	{
		if (o != null) {
			this.uid = o.uid;
			func_0x026009b8();
			this.name = o.name;
			func_0x026009b8();
			this.order = o.order;
			this.status = o.status;
			this.mode = o.mode;
			this.session = o.session;
			func_0x026009b8(&this.session);
			this.matchJoinable = o.matchJoinable;
			this.matchAlive = o.matchAlive;
			this.matchPhase = o.matchPhase;
			this.matchSecondsLeft = o.matchSecondsLeft;
			return;
		}
		ThrowNullReferenceException();
	}

	public bool SamePublished(PartyMember o)
	{
		bool bVar1;

		if ((((((o == null) || (bVar1 = System_String.op_Equality(this.uid,o.uid), !bVar1)) || (bVar1 = System_String.op_Equality(this.name,o.name), !bVar1)) || ((this.status != o.status || (this.mode != o.mode)))) || ((bVar1 = System_String.op_Equality(this.session,o.session), !bVar1 || ((this.matchJoinable != o.matchJoinable || (this.matchAlive != o.matchAlive)))))) || (this.matchPhase != o.matchPhase)) {
			bVar1 = false;
		}
		else {
			bVar1 = this.matchSecondsLeft == o.matchSecondsLeft;
		}
		return bVar1;
	}

	public void .ctor()
	{
		this.uid = "";
		func_0x026009b8();
		this.name = "";
		func_0x026009b8();
		this.session = "";
		func_0x026009b8();
		return;
	}
}

