// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class RosterEntry // TypeDefIndex: 528
{
	// Fields
	public int uid; // 0x10
	public int actor; // 0x14
	public string name; // 0x18
	public int kills; // 0x20
	public int deaths; // 0x24
	public bool ready; // 0x28
	public bool inMatch; // 0x29
	public bool eliminated; // 0x2A
	public bool startedIn; // 0x2B
	public bool rejoinable; // 0x2C
	public int rejoinHp; // 0x30
	public int place; // 0x34
	public bool tied; // 0x38
	public readonly List<int> formerActors; // 0x40

	// Properties
	public bool Connected { get; }

	// Methods

	public bool get_Connected()
	{
		return this.actor != 0;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_int__o *__this_00;

		this.name = "";
		func_0x026009b8();
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_00,2,Method_System_Collections_Generic_List<int>__ctor__);
		this.formerActors = __this_00;
		func_0x026009b8(&this.formerActors,__this_00);
		return;
	}
}

