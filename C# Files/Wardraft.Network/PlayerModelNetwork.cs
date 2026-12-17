// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct PlayerModelNetwork.HoldState // TypeDefIndex: 453
{
	// Fields
	public byte anchor; // 0x0
	public Vector3 localPosition; // 0x4
	public Quaternion localRotation; // 0x10
}

// Namespace: 
[NetworkStructWeaved(4)]
public struct PlayerModelNetwork.HoldWire : INetworkStruct // TypeDefIndex: 454
{
	// Fields
	public int xy; // 0x0
	public int za; // 0x4
	public long rot; // 0x8
}

// Namespace: Wardraft.Network
[NetworkBehaviourWeaved(61)]
public class PlayerModelNetwork : NetworkBehaviour, PlayerCombatState.IRespawnPoseGate // TypeDefIndex: 455
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x68
	[SerializeField]
	private LocalHandInput localInput; // 0x70
	[SerializeField]
	private FirstPersonVisibility visibility; // 0x78
	[DefaultForProperty("Fingers", 0, 2)]
	[WeaverGenerated]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private long _Fingers; // 0x80
	[WeaverGenerated]
	[DefaultForProperty("LeftHold", 2, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private PlayerModelNetwork.HoldWire _LeftHold; // 0x88
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("RightHold", 6, 4)]
	private PlayerModelNetwork.HoldWire _RightHold; // 0x98
	[WeaverGenerated]
	[DefaultForProperty("TabState", 10, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private byte _TabState; // 0xA8
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("TabPos", 11, 3)]
	[WeaverGenerated]
	private Vector3 _TabPos; // 0xAC
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("TabRot", 14, 4)]
	[WeaverGenerated]
	private Quaternion _TabRot; // 0xB8
	[WeaverGenerated]
	[DefaultForProperty("TabFx", 18, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private byte _TabFx; // 0xC8
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("DiveMs", 19, 1)]
	[WeaverGenerated]
	private int _DiveMs; // 0xCC
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("DiveVel", 20, 3)]
	private Vector3 _DiveVel; // 0xD0
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	[DefaultForProperty("FightMs", 23, 1)]
	private int _FightMs; // 0xDC
	[WeaverGenerated]
	[DefaultForProperty("FightBy", 24, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private int _FightBy; // 0xE0
	[DefaultForProperty("FightDmgMs", 25, 1)]
	[WeaverGenerated]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private int _FightDmgMs; // 0xE4
	[WeaverGenerated]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("FightWeapon", 26, 33)]
	private NetworkString<_32> _FightWeapon; // 0xE8
	private int fightVersion; // 0x16C
	[DefaultForProperty("SbPlay", 59, 1)]
	[WeaverGenerated]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private int _SbPlay; // 0x170
	[WeaverGenerated]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("HalfFace", 60, 1)]
	private byte _HalfFace; // 0x174
	private int halfSeen; // 0x178
	private int sbSeen; // 0x17C
	private bool sbInit; // 0x180
	private RemoteDiver diver; // 0x188
	private int myActor; // 0x190
	private float nextTabletSend; // 0x194
	private Vector3 sentTabPos; // 0x198
	private Quaternion sentTabRot; // 0x1A4
	private bool initialized; // 0x1B4
	private long appliedFingers; // 0x1B8
	private PlayerModelNetwork.HoldState appliedLeft; // 0x1C0
	private PlayerModelNetwork.HoldState appliedRight; // 0x1E0
	private PlayerModelNetwork.HoldWire appliedLeftWire; // 0x200
	private PlayerModelNetwork.HoldWire appliedRightWire; // 0x210
	private bool appliedOnce; // 0x220
	private string lastName; // 0x228
	private float nextNameRead; // 0x230
	private bool ownWritten; // 0x234

	// Properties
	[Networked]
	[NetworkedWeaved(0, 2)]
	private long Fingers { get; set; }
	[NetworkedWeaved(2, 4)]
	[Networked]
	private PlayerModelNetwork.HoldWire LeftHold { get; set; }
	[NetworkedWeaved(6, 4)]
	[Networked]
	private PlayerModelNetwork.HoldWire RightHold { get; set; }
	[Networked]
	[NetworkedWeaved(10, 1)]
	private byte TabState { get; set; }
	[Networked]
	[NetworkedWeaved(11, 3)]
	private Vector3 TabPos { get; set; }
	[NetworkedWeaved(14, 4)]
	[Networked]
	private Quaternion TabRot { get; set; }
	[Networked]
	[NetworkedWeaved(18, 1)]
	private byte TabFx { get; set; }
	[Networked]
	[NetworkedWeaved(19, 1)]
	private int DiveMs { get; set; }
	[NetworkedWeaved(20, 3)]
	[Networked]
	private Vector3 DiveVel { get; set; }
	[Networked]
	[NetworkedWeaved(23, 1)]
	private int FightMs { get; set; }
	[Networked]
	[NetworkedWeaved(24, 1)]
	private int FightBy { get; set; }
	[Networked]
	[NetworkedWeaved(25, 1)]
	private int FightDmgMs { get; set; }
	[Networked]
	[NetworkedWeaved(26, 33)]
	private NetworkString<_32> FightWeapon { get; set; }
	[Networked]
	[NetworkedWeaved(59, 1)]
	private int SbPlay { get; set; }
	[NetworkedWeaved(60, 1)]
	[Networked]
	private byte HalfFace { get; set; }
	public bool PoseArrived { get; }

	// Methods

	private long get_Fingers()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if ((longlong *)this.Ptr != (longlong *)0x0) {
			return *(longlong *)this.Ptr;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.Fingers. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_Fingers__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_Fingers(long value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if ((longlong *)this.Ptr != (longlong *)0x0) {
			*(longlong *)this.Ptr = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.Fingers. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_Fingers__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private PlayerModelNetwork.HoldWire get_LeftHold()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 2);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.LeftHold. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_LeftHold__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_LeftHold(PlayerModelNetwork.HoldWire value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			*(long *)(piVar2 + 2) = value._0_8_;
			*(longlong *)(piVar2 + 4) = value.rot;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.LeftHold. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_LeftHold__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private PlayerModelNetwork.HoldWire get_RightHold()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 6);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.RightHold. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_RightHold__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_RightHold(PlayerModelNetwork.HoldWire value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			*(long *)(piVar2 + 6) = value._0_8_;
			*(longlong *)(piVar2 + 8) = value.rot;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.RightHold. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_RightHold__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private byte get_TabState()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(byte *)(this.Ptr + 10);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabState. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_TabState__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TabState(byte value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			*(byte *)(this.Ptr + 10) = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabState. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_TabState__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private Vector3 get_TabPos()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 0xb);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabPos. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_TabPos__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TabPos(Vector3 value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			piVar2[0xb] = (int)value.x;
			piVar2[0xc] = (int)value.y;
			piVar2[0xd] = (int)value.z;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabPos. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_TabPos__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private Quaternion get_TabRot()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 0xe);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabRot. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_TabRot__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TabRot(Quaternion value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			piVar2[0xe] = (int)value.x;
			piVar2[0xf] = (int)value.y;
			piVar2[0x10] = (int)value.z;
			piVar2[0x11] = (int)value.w;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabRot. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_TabRot__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private byte get_TabFx()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(byte *)(this.Ptr + 0x12);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabFx. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_TabFx__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_TabFx(byte value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			*(byte *)(this.Ptr + 0x12) = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabFx. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_TabFx__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_DiveMs()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0x13];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.DiveMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_DiveMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_DiveMs(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0x13] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.DiveMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_DiveMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private Vector3 get_DiveVel()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 0x14);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.DiveVel. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_DiveVel__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_DiveVel(Vector3 value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			piVar2[0x14] = (int)value.x;
			piVar2[0x15] = (int)value.y;
			piVar2[0x16] = (int)value.z;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.DiveVel. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_DiveVel__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_FightMs()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0x17];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_FightMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_FightMs(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0x17] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_FightMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_FightBy()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0x18];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightBy. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_FightBy__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_FightBy(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0x18] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightBy. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_FightBy__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_FightDmgMs()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0x19];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightDmgMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_FightDmgMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_FightDmgMs(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0x19] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightDmgMs. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_FightDmgMs__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private NetworkString<_32> get_FightWeapon()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0x1a,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightWeapon. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_FightWeapon__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_FightWeapon(NetworkString<_32> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0x1a,value,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.FightWeapon. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_FightWeapon__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private int get_SbPlay()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return this.Ptr[0x3b];
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.SbPlay. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_SbPlay__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_SbPlay(int value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			this.Ptr[0x3b] = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.SbPlay. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_SbPlay__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private byte get_HalfFace()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(byte *)(this.Ptr + 0x3c);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.HalfFace. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_get_HalfFace__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_HalfFace(byte value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			*(byte *)(this.Ptr + 0x3c) = value;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.HalfFace. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_HalfFace__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public void BeginRespawn()
	{
		return;
	}

	public bool get_PoseArrived()
	{
		return true;
	}

	public override void Spawned()
	{
		byte bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Holster_GunSlots_o *__this_00;
		Wardraft_Holster_AmmoPouch_o *__this_01;
		Wardraft_Holster_KnifeHolster_o *__this_02;
		Wardraft_Weapons_GrenadeBelt_o *__this_03;
		Wardraft_Player_PlayerModelRig_HeldRecoilProvider_o *__this_04;
		Wardraft_Combat_PlayerCombatState_o *player;
		Wardraft_Combat_CombatNetwork_o *__this_05;
		Wardraft_Combat_PlayerCombatState_o **ppWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_CombatNetwork_o *network;
		UnityEngine_Camera_o *playerCamera;
		MethodInfo *method_00;
		Fusion_NetworkObject_o *obj;
		Wardraft_Network_FusionSession_o *x;
		Wardraft_Combat_PlayerHitboxes_o *x_00;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Interaction_HandGrabber_o *leftHand;
		Wardraft_Player_FirstPersonVisibility_o *__this_06;
		Wardraft_Player_PlayerModelRig_o *pWVar7;
		Wardraft_Interaction_HandGrabber_o *rightHand;
		float fVar8;
		float fVar9;
		undefined8 uStack_50;
		undefined8 uStack_48;

		obj = this._object;
		if ((obj == null) || (((byte)obj.RuntimeFlags >> 1 & 1) != 0)) {
			bVar1 = 0;
		}
		else {
			bVar1 = func_0x02763d4c(obj,0);
			obj = this._object;
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		iVar4 = Wardraft_Network_FusionSession.OwnerActorStatic(obj);
		bVar3 = (bool)(bVar1 & 1);
		if (this.initialized != false) {
			return;
		}
		this.myActor = iVar4;
		this.initialized = true;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (bVar3 != false) goto LAB_02788054;
		LAB_02788314:
			if (this.localInput == null) goto LAB_02788464;
			UnityEngine_Behaviour.set_enabled(this.localInput,false);
			if (this.visibility == null) goto LAB_02788464;
			Wardraft_Player_FirstPersonVisibility.SetFirstPerson(this.visibility,false,null);
			pWVar7 = this.rig;
			__this_04 =  func_0x02600c80(Wardraft_Player_PlayerModelRig_HeldRecoilProvider_TypeInfo);
			Wardraft_Player_PlayerModelRig_HeldRecoilProvider.ctor(__this_04,this, (longlong)Method_Wardraft_Network_PlayerModelNetwork_<Init>b__86_0__);
			if (pWVar7 == null) goto LAB_02788464;
			pWVar7.HeldRecoil = __this_04;
			func_0x026009b8(&pWVar7.HeldRecoil,__this_04);
		}
		else {
			if (bVar3 == false) goto LAB_02788314;
		LAB_02788054:
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) goto LAB_02788314;
			if ((x == null) || (this.rig == null)) goto LAB_02788464;
			Wardraft_Player_PlayerModelRig.SetLocalSources(this.rig,x.Head,x.LeftHand,x.RightHand);
			pUVar6 = x.LeftHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			leftHand = 0x0;
			if (bVar2) {
				if (x.LeftHand == null) goto LAB_02788464;
				leftHand =  UnityEngine_Component.GetComponent<object>(x.LeftHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
			}
			pUVar6 = x.RightHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			rightHand = 0x0;
			if (bVar2) {
				if (x.RightHand == null) goto LAB_02788464;
				rightHand =  UnityEngine_Component.GetComponent<object>(x.RightHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
			}
			if (this.localInput == null) goto LAB_02788464;
			Wardraft_Player_LocalHandInput.Init(this.localInput,leftHand,rightHand);
			__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GunSlots>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar2) {
				if (__this_00 == null) goto LAB_02788464;
				Wardraft_Holster_GunSlots.SetLocal(__this_00,leftHand,rightHand);
			}
			__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AmmoPouch>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar2) {
				if (__this_01 == null) goto LAB_02788464;
				Wardraft_Holster_AmmoPouch.SetLocal(__this_01,leftHand,rightHand);
			}
			__this_02 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<KnifeHolster>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
			if (bVar2) {
				if (__this_02 == null) goto LAB_02788464;
				Wardraft_Holster_KnifeHolster.SetLocal(__this_02,leftHand,rightHand);
			}
			__this_03 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GrenadeBelt>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_03,null);
			if (bVar2) {
				if (__this_03 == null) goto LAB_02788464;
				Wardraft_Weapons_GrenadeBelt.SetLocal(__this_03,leftHand,rightHand);
			}
			__this_06 = this.visibility;
			pUVar6 = x.Head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			playerCamera = 0x0;
			if (bVar2) {
				if (x.Head == null) goto LAB_02788464;
				playerCamera =  UnityEngine_Component.GetComponent<object>(x.Head,  Method_UnityEngine_Component_GetComponent<Camera>__);
			}
			if (__this_06 == null) goto LAB_02788464;
			Wardraft_Player_FirstPersonVisibility.SetFirstPerson(__this_06,true,playerCamera);
		}
		player =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player == null) {
		LAB_02788464:
			ThrowNullReferenceException();
		}
		network = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		__this_05 = player._Network_k__BackingField;
		if (__this_05 != null) {
			Wardraft_Combat_CombatNetwork.Unregister(__this_05,player);
		}
		player._Network_k__BackingField = network;
		func_0x026009b8(&player._Network_k__BackingField,network);
		player._Actor_k__BackingField = iVar4;
		player._IsLocal_k__BackingField = bVar3;
		if (bVar3 != false) {
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar5 = &Wardraft_Combat_PlayerCombatState._LastLocal_k__BackingField;
			*ppWVar5 = player;
			func_0x026009b8(ppWVar5,player);
		}
		x_00 = player.hitboxes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar2) {
			Wardraft_Combat_PlayerHitboxes.SetEnabled(player.hitboxes,(bool)(~bVar3 & 1),method_00);
		}
		if (network == null) {
			return;
		}
		uStack_48._0_4_ = 0;
		uStack_48._4_4_ = 0.0;
		uStack_50._0_4_ = 0;
		uStack_50._4_1_ = false;
		uStack_50._5_3_ = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar3) {
			if ((player == null) || (network.players == null))
			{
		LAB_02bc730c:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<int,_object>.set_Item(network.players, player._Actor_k__BackingField,player,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
			if (player._IsLocal_k__BackingField == false) {
				if (network.earlyStates == null) goto LAB_02bc730c;
				bVar3 = System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.TryGetValue(network.earlyStates,player._Actor_k__BackingField, &uStack_50,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_TryGetValue__);
				if (bVar3) {
					if (network.earlyStates == null) goto LAB_02bc730c;
					System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Remove(network.earlyStates,player._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Remove__);
					fVar8 = UnityEngine_Time.get_time();
					if (fVar8 - 0.0 < 30.0) {
						fVar8 = uStack_48._4_4_;
						fVar9 = UnityEngine_Time.get_time();
						fVar8 = fVar8 - (fVar9 - 0.0);
						if (fVar8 <= 0.0) {
							fVar8 = 0.0;
						}
						Wardraft_Combat_PlayerCombatState.ApplyState(player,(int)uStack_50,(bool)(uStack_50._4_1_ & 1),(int)uStack_48,fVar8,0);
						network._EarlyStatesApplied_k__BackingField = network._EarlyStatesApplied_k__BackingField + 1;
					}
				}
			}
			else {
				Wardraft_Combat_PlayerCombatState.SyncFromLocal(player,network);
			}
		}
		return;
	}

	private void Start()
	{
		bool bVar1;
		Wardraft_Player_PlayerModelRig_HeldRecoilProvider_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *player;
		ulong uVar2;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Combat_CombatNetwork_o *network;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Fusion_NetworkObject_o *pFVar3;
		Fusion_NetworkRunner_o *exists;
		Wardraft_Combat_PlayerHitboxes_o *x;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		float fVar5;
		float fVar6;
		undefined8 uStack_50;
		undefined8 uStack_48;

		if (this.initialized != false) {
			return;
		}
		pFVar3 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar3,null);
		if (!bVar1) {
			pFVar3 = this._object;
			if (pFVar3 == null) {
		LAB_02788560:
				ThrowNullReferenceException();
			}
			exists = pFVar3._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (bVar1) {
				if (pFVar3._runner == null) goto LAB_02788560;
				uVar2 = func_0x026bdfb8(pFVar3._runner,pFVar3,0);
				if ((uVar2 & 1) != 0) {
					return;
				}
			}
		}
		if (this.initialized != false) {
			return;
		}
		this.myActor = 0;
		this.initialized = true;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (this.localInput != null) {
			UnityEngine_Behaviour.set_enabled(this.localInput,false);
			if (this.visibility != null) {
				Wardraft_Player_FirstPersonVisibility.SetFirstPerson(this.visibility,false,null);
				pWVar4 = this.rig;
				__this_00 =  func_0x02600c80(Wardraft_Player_PlayerModelRig_HeldRecoilProvider_TypeInfo);
				Wardraft_Player_PlayerModelRig_HeldRecoilProvider.ctor(__this_00,this, (longlong)Method_Wardraft_Network_PlayerModelNetwork_<Init>b__86_0__);
				if (pWVar4 != null) {
					pWVar4.HeldRecoil = __this_00;
					func_0x026009b8(&pWVar4.HeldRecoil,__this_00);
					player =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Inequality(player,null);
					if (!bVar1) {
						return;
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (player != null) {
						network = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
						__this_01 = player._Network_k__BackingField;
						if (__this_01 != null) {
							Wardraft_Combat_CombatNetwork.Unregister(__this_01,player);
						}
						player._Network_k__BackingField = network;
						func_0x026009b8(&player._Network_k__BackingField,network);
						player._Actor_k__BackingField = 0;
						player._IsLocal_k__BackingField = false;
						x = player.hitboxes;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar1) {
							Wardraft_Combat_PlayerHitboxes.SetEnabled(player.hitboxes,true,method_00);
						}
						if (network == null) {
							return;
						}
						uStack_48._0_4_ = 0;
						uStack_48._4_4_ = 0.0;
						uStack_50._0_4_ = 0;
						uStack_50._4_1_ = false;
						uStack_50._5_3_ = 0;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(player,null);
						if (!bVar1) {
							if ((player == null) || (network.players == null)) {
		LAB_02bc730c:
								ThrowNullReferenceException();
							}
							System_Collections_Generic_Dictionary<int,_object>.set_Item(network.players, player._Actor_k__BackingField,player,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
							if (player._IsLocal_k__BackingField == false) {
								if (network.earlyStates == null) goto LAB_02bc730c;
								bVar1 = System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.TryGetValue(network.earlyStates,player._Actor_k__BackingField,  &uStack_50,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_TryGetValue__);
								if (bVar1) {
									if (network.earlyStates == null) goto LAB_02bc730c;
									System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Remove(network.earlyStates,player._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Remove__);
									fVar5 = UnityEngine_Time.get_time();
									if (fVar5 - 0.0 < 30.0) {
										fVar5 = uStack_48._4_4_;
										fVar6 = UnityEngine_Time.get_time();
										fVar5 = fVar5 - (fVar6 - 0.0);
										if (fVar5 <= 0.0) {
											fVar5 = 0.0;
										}
										Wardraft_Combat_PlayerCombatState.ApplyState(player,(int)uStack_50,(bool)(uStack_50._4_1_ & 1),(int)uStack_48,fVar5, 0);
										network._EarlyStatesApplied_k__BackingField = network._EarlyStatesApplied_k__BackingField + 1;
									}
								}
							}
							else {
								Wardraft_Combat_PlayerCombatState.SyncFromLocal(player,network);
							}
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Init(bool isMine, int actor)
	{
		bool bVar1;
		Wardraft_Holster_GunSlots_o *__this_00;
		Wardraft_Holster_AmmoPouch_o *__this_01;
		Wardraft_Holster_KnifeHolster_o *__this_02;
		Wardraft_Weapons_GrenadeBelt_o *__this_03;
		Wardraft_Player_PlayerModelRig_HeldRecoilProvider_o *__this_04;
		Wardraft_Combat_PlayerCombatState_o *player;
		Wardraft_Combat_CombatNetwork_o *__this_05;
		Wardraft_Combat_PlayerCombatState_o **ppWVar2;
		Wardraft_Combat_CombatNetwork_o *network;
		UnityEngine_Camera_o *playerCamera;
		MethodInfo *method_00;
		Wardraft_Network_FusionSession_o *x;
		Wardraft_Combat_PlayerHitboxes_o *x_00;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Interaction_HandGrabber_o *leftHand;
		Wardraft_Player_FirstPersonVisibility_o *__this_06;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		Wardraft_Interaction_HandGrabber_o *rightHand;
		float fVar5;

		if (this.initialized != false) {
			return;
		}
		this.myActor = actor;
		this.initialized = true;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (isMine) goto LAB_02788054;
		LAB_02788314:
			if (this.localInput == null) goto LAB_02788464;
			UnityEngine_Behaviour.set_enabled(this.localInput,false);
			if (this.visibility == null) goto LAB_02788464;
			Wardraft_Player_FirstPersonVisibility.SetFirstPerson(this.visibility,false,null);
			pWVar4 = this.rig;
			__this_04 =  func_0x02600c80(Wardraft_Player_PlayerModelRig_HeldRecoilProvider_TypeInfo);
			Wardraft_Player_PlayerModelRig_HeldRecoilProvider.ctor(__this_04,this, (longlong)Method_Wardraft_Network_PlayerModelNetwork_<Init>b__86_0__);
			if (pWVar4 == null) goto LAB_02788464;
			pWVar4.HeldRecoil = __this_04;
			func_0x026009b8(&pWVar4.HeldRecoil,__this_04);
		}
		else {
			if (!isMine) goto LAB_02788314;
		LAB_02788054:
			x = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) goto LAB_02788314;
			if ((x == null) || (this.rig == null)) goto LAB_02788464;
			Wardraft_Player_PlayerModelRig.SetLocalSources(this.rig,x.Head,x.LeftHand,x.RightHand);
			pUVar3 = x.LeftHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			leftHand = 0x0;
			if (bVar1) {
				if (x.LeftHand == null) goto LAB_02788464;
				leftHand =  UnityEngine_Component.GetComponent<object>(x.LeftHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
			}
			pUVar3 = x.RightHand;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			rightHand = 0x0;
			if (bVar1) {
				if (x.RightHand == null) goto LAB_02788464;
				rightHand =  UnityEngine_Component.GetComponent<object>(x.RightHand,  Method_UnityEngine_Component_GetComponent<HandGrabber>__);
			}
			if (this.localInput == null) goto LAB_02788464;
			Wardraft_Player_LocalHandInput.Init(this.localInput,leftHand,rightHand);
			__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GunSlots>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar1) {
				if (__this_00 == null) goto LAB_02788464;
				Wardraft_Holster_GunSlots.SetLocal(__this_00,leftHand,rightHand);
			}
			__this_01 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<AmmoPouch>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (bVar1) {
				if (__this_01 == null) goto LAB_02788464;
				Wardraft_Holster_AmmoPouch.SetLocal(__this_01,leftHand,rightHand);
			}
			__this_02 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<KnifeHolster>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
			if (bVar1) {
				if (__this_02 == null) goto LAB_02788464;
				Wardraft_Holster_KnifeHolster.SetLocal(__this_02,leftHand,rightHand);
			}
			__this_03 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<GrenadeBelt>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(__this_03,null);
			if (bVar1) {
				if (__this_03 == null) goto LAB_02788464;
				Wardraft_Weapons_GrenadeBelt.SetLocal(__this_03,leftHand,rightHand);
			}
			__this_06 = this.visibility;
			pUVar3 = x.Head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			playerCamera = 0x0;
			if (bVar1) {
				if (x.Head == null) goto LAB_02788464;
				playerCamera =  UnityEngine_Component.GetComponent<object>(x.Head,  Method_UnityEngine_Component_GetComponent<Camera>__);
			}
			if (__this_06 == null) goto LAB_02788464;
			Wardraft_Player_FirstPersonVisibility.SetFirstPerson(__this_06,true,playerCamera);
		}
		player =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(player,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (player == null) {
		LAB_02788464:
			ThrowNullReferenceException();
		}
		network = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		__this_05 = player._Network_k__BackingField;
		if (__this_05 != null) {
			Wardraft_Combat_CombatNetwork.Unregister(__this_05,player);
		}
		player._Network_k__BackingField = network;
		func_0x026009b8(&player._Network_k__BackingField,network);
		player._Actor_k__BackingField = actor;
		player._IsLocal_k__BackingField = isMine;
		if (isMine) {
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar2 = &Wardraft_Combat_PlayerCombatState._LastLocal_k__BackingField;
			*ppWVar2 = player;
			func_0x026009b8(ppWVar2,player);
		}
		x_00 = player.hitboxes;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		if (bVar1) {
			Wardraft_Combat_PlayerHitboxes.SetEnabled(player.hitboxes,(bool)(~isMine & 1),method_00);
		}
		if (network == null) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(player,null);
		if (!bVar1) {
			if ((player == null) || (network.players == null))
			{
		LAB_02bc730c:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<int,_object>.set_Item(network.players, player._Actor_k__BackingField,player,  Method_System_Collections_Generic_Dictionary<int,_PlayerCombatState>_set_Item__);
			if (player._IsLocal_k__BackingField == false) {
				if (network.earlyStates == null) goto LAB_02bc730c;
				bVar1 = System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.TryGetValue(network.earlyStates,player._Actor_k__BackingField,  &stack0xffffffffffffffb0,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_TryGetValue__);
				if (bVar1) {
					if (network.earlyStates == null) goto LAB_02bc730c;
					System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>.Remove(network.earlyStates,player._Actor_k__BackingField,  Method_System_Collections_Generic_Dictionary<int,_ValueTuple<int,_bool,_int,_float,_ulong,_float>>_Remove__);
					fVar5 = UnityEngine_Time.get_time();
					if (fVar5 - 0.0 < 30.0) {
						fVar5 = UnityEngine_Time.get_time();
						fVar5 = 0.0 - (fVar5 - 0.0);
						if (fVar5 <= 0.0) {
							fVar5 = 0.0;
						}
						Wardraft_Combat_PlayerCombatState.ApplyState(player,0,false,0,fVar5,0);
						network._EarlyStatesApplied_k__BackingField = network._EarlyStatesApplied_k__BackingField + 1;
					}
				}
			}
			else {
				Wardraft_Combat_PlayerCombatState.SyncFromLocal(player,network);
			}
		}
		return;
	}

	private void ResolveActorLate()
	{
		bool bVar1;
		byte bVar2;
		int actor;
		ulong uVar3;
		Wardraft_Combat_PlayerCombatState_o *__this_00;
		Il2CppObject *arg0;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Wardraft_Combat_CombatNetwork_o *network;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		int iStack_34;

		if (this.myActor < 1) {
			pFVar4 = this._object;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
			if (!bVar1) {
				pFVar4 = this._object;
				if (pFVar4 == null) {
		LAB_027887fc:
					ThrowNullReferenceException();
				}
				exists = pFVar4._runner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Implicit(exists);
				if (bVar1) {
					if (pFVar4._runner == null) goto LAB_027887fc;
					uVar3 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
					if ((uVar3 & 1) != 0) {
						pFVar4 = this._object;
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						actor = Wardraft_Network_FusionSession.OwnerActorStatic(pFVar4);
						if (0 < actor) {
							this.myActor = actor;
							__this_00 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
							if (bVar1) {
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pFVar4 = this._object;
								network = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
								bVar2 = 0;
								if (pFVar4 != null) {
									if (((byte)pFVar4.RuntimeFlags >> 1 & 1) == 0) {
										bVar2 = func_0x02763d4c(pFVar4,0);
									}
									else {
										bVar2 = 0;
									}
								}
								if (__this_00 == null) goto LAB_027887fc;
								Wardraft_Combat_PlayerCombatState.Init(__this_00,network,actor,(bool)(bVar2 & 1));
							}
							iStack_34 = actor;
							arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
							message = System_String.Format("[Network] Player model actor resolved late: {0}.",arg0);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(message);
						}
					}
				}
			}
		}
		return;
	}

	private void LateUpdate()
	{
		int iVar1;
		uint uVar2;
		long lVar3;
		bool bVar4;
		byte bVar5;
		byte bVar6;
		byte bVar7;
		byte bVar8;
		byte bVar9;
		byte bVar10;
		bool bVar11;
		int iVar12;
		System_String_o *pSVar13;
		ulong uVar14;
		MethodInfo *pMVar15;
		longlong sent;
		Wardraft_Combat_FightState_c *pWVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *pMVar17;
		Wardraft_Player_PlayerModelRig_o *pWVar18;
		System_String_o *pSVar19;
		Fusion_NetworkObject_o *pFVar20;
		longlong now;
		Fusion_NetworkRunner_o *exists;
		Wardraft_Player_FingerCurl_o *pWVar21;
		Wardraft_Player_FingerCurl_o *pWVar22;
		float fVar23;
		Wardraft_Network_PlayerModelNetwork_HoldWire_o WVar24;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_330;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_310;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_2f0;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_2d0;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_2b0;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_290;
		Wardraft_Player_LocalHandInput_NetworkHold_o WStack_270;
		Wardraft_Player_LocalHandInput_NetworkHold_o WStack_250;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_230;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_210;
		Fusion_NetworkString__32__o FStack_1f0;
		undefined1 auStack_168 [136];
		Wardraft_Player_LocalHandInput_NetworkHold_o aWStack_e0 [4];
		long lStack_58;

		lVar3 = tpidr_el0;
		lStack_58 = *(long *)(lVar3 + 0x28);
		WStack_210.localPosition.y = 0.0;
		WStack_210.localPosition.z = 0.0;
		WStack_210.anchor = 0;
		WStack_210._1_3_ = 0;
		WStack_210.localPosition.x = 0.0;
		WStack_210.localRotation.z = 0.0;
		WStack_210.localRotation.w = 0.0;
		WStack_210.localRotation.x = 0.0;
		WStack_210.localRotation.y = 0.0;
		WStack_230.localPosition.y = 0.0;
		WStack_230.localPosition.z = 0.0;
		WStack_230.anchor = 0;
		WStack_230._1_3_ = 0;
		WStack_230.localPosition.x = 0.0;
		WStack_230.localRotation.z = 0.0;
		WStack_230.localRotation.w = 0.0;
		WStack_230.localRotation.x = 0.0;
		WStack_230.localRotation.y = 0.0;
		Wardraft_Network_PlayerModelNetwork.ResolveActorLate(this,method);
		if ((0 < this.myActor) && (fVar23 = UnityEngine_Time.get_unscaledTime(), this.nextNameRead <= fVar23)) {
			fVar23 = UnityEngine_Time.get_unscaledTime();
			this.nextNameRead = fVar23 + 2.0;
			iVar1 = this.myActor;
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_Combat_PlayerNames.Of(iVar1);
			this.lastName = pSVar13;
			func_0x026009b8(&this.lastName);
		}
		pFVar20 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pFVar20,null);
		if (bVar4) goto LAB_02788fe8;
		pFVar20 = this._object;
		if (pFVar20 == null) goto LAB_02789014;
		exists = pFVar20._runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar4) goto LAB_02788fe8;
		if (pFVar20._runner == null) goto LAB_02789014;
		pMVar17 = 0x0;
		uVar14 = func_0x026bdfb8(pFVar20._runner,pFVar20);
		if (((((uVar14 & 1) == 0) || (pFVar20 = this._object, pFVar20 == null)) || (((byte)pFVar20.RuntimeFlags >> 1 & 1) != 0)) || (pMVar15 = func_0x02763d4c(pFVar20,0), ((ulong)pMVar15 & 1) == 0)) goto LAB_02788fe8;
		pWVar18 = this.rig;
		if ((pWVar18 == null) || (pWVar21 = pWVar18.leftFingers, pWVar21 == null)) goto LAB_02789014;
		pWVar22 = pWVar18.rightFingers;
		bVar5 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar21.targetThumb,pMVar15);
		bVar6 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar21.targetIndex,(ulong)bVar5);
		bVar7 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar21.targetGrip,(ulong)bVar6);
		if (pWVar22 == null) goto LAB_02789014;
		bVar8 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar22.targetThumb,(ulong)bVar7);
		bVar9 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar22.targetIndex,(ulong)bVar8);
		bVar10 = Wardraft_Network_PlayerModelNetwork.ToByte(pWVar22.targetGrip,(ulong)bVar9);
		now = CONCAT17(pWVar22._TargetPoseId_k__BackingField, CONCAT16(pWVar21._TargetPoseId_k__BackingField, CONCAT15(bVar10,CONCAT14(bVar9,CONCAT13(bVar8,CONCAT12(bVar7,CONCAT11(bVar6,bVar5)))))));
		pMVar15 = extraout_x1_00;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar15 = extraout_x1_01;
		}
		bVar4 = Wardraft_Network_NetworkedPlayer.LegacyPoseCopy;
		if (this.ownWritten == true && bVar4 == false) {
			sent = Wardraft_Network_PlayerModelNetwork.get_Fingers(this,pMVar15);
			bVar11 = Wardraft_Network_NetDeadband.FingersChanged(sent,now,pMVar17);
			if (bVar11) goto LAB_02788ab4;
		}
		else {
		LAB_02788ab4:
			Wardraft_Network_PlayerModelNetwork.set_Fingers(this,now,pMVar17);
		}
		if (this.localInput == null) goto LAB_02789014;
		Wardraft_Player_LocalHandInput.GetNetworkHold(aWStack_e0,this.localInput,true);
		WStack_250.localPosition.y = aWStack_e0[0].localPosition.y;
		WStack_250.localPosition.z = aWStack_e0[0].localPosition.z;
		WStack_250.anchor = aWStack_e0[0].anchor;
		WStack_250._1_3_ = aWStack_e0[0]._1_3_;
		WStack_250.localPosition.x = aWStack_e0[0].localPosition.x;
		WStack_250.localRotation.z = aWStack_e0[0].localRotation.z;
		WStack_250.localRotation.w = aWStack_e0[0].localRotation.w;
		WStack_250.localRotation.x = aWStack_e0[0].localRotation.x;
		WStack_250.localRotation.y = aWStack_e0[0].localRotation.y;
		Wardraft_Network_PlayerModelNetwork.ToState(&WStack_210,&WStack_250,method_00);
		if (this.localInput == null) goto LAB_02789014;
		pMVar15 = 0x0;
		Wardraft_Player_LocalHandInput.GetNetworkHold(aWStack_e0,this.localInput,false);
		WStack_270.localPosition.y = aWStack_e0[0].localPosition.y;
		WStack_270.localPosition.z = aWStack_e0[0].localPosition.z;
		WStack_270.anchor = aWStack_e0[0].anchor;
		WStack_270._1_3_ = aWStack_e0[0]._1_3_;
		WStack_270.localPosition.x = aWStack_e0[0].localPosition.x;
		WStack_270.localRotation.z = aWStack_e0[0].localRotation.z;
		WStack_270.localRotation.w = aWStack_e0[0].localRotation.w;
		WStack_270.localRotation.x = aWStack_e0[0].localRotation.x;
		WStack_270.localRotation.y = aWStack_e0[0].localRotation.y;
		Wardraft_Network_PlayerModelNetwork.ToState(&WStack_230,&WStack_270,method_01);
		pMVar17 = method_02;
		if (this.ownWritten == true && bVar4 == false) {
			WVar24 = Wardraft_Network_PlayerModelNetwork.get_LeftHold(this,method_02);
			Wardraft_Network_PlayerModelNetwork.Decode(&WStack_290,WVar24,pMVar15);
			WStack_2b0.localPosition.y = WStack_210.localPosition.y;
			WStack_2b0.localPosition.z = WStack_210.localPosition.z;
			WStack_2b0.anchor = WStack_210.anchor;
			WStack_2b0._1_3_ = WStack_210._1_3_;
			WStack_2b0.localPosition.x = WStack_210.localPosition.x;
			WStack_2b0.localRotation.z = WStack_210.localRotation.z;
			WStack_2b0.localRotation.w = WStack_210.localRotation.w;
			WStack_2b0.localRotation.x = WStack_210.localRotation.x;
			WStack_2b0.localRotation.y = WStack_210.localRotation.y;
			bVar11 = Wardraft_Network_PlayerModelNetwork.HoldChanged(&WStack_290,&WStack_2b0,pMVar15);
			pMVar17 = extraout_x1_02;
			if (bVar11) goto LAB_02788b50;
		}
		else {
		LAB_02788b50:
			WStack_2d0.localPosition.y = WStack_210.localPosition.y;
			WStack_2d0.localPosition.z = WStack_210.localPosition.z;
			WStack_2d0.anchor = WStack_210.anchor;
			WStack_2d0._1_3_ = WStack_210._1_3_;
			WStack_2d0.localPosition.x = WStack_210.localPosition.x;
			WStack_2d0.localRotation.z = WStack_210.localRotation.z;
			WStack_2d0.localRotation.w = WStack_210.localRotation.w;
			WStack_2d0.localRotation.x = WStack_210.localRotation.x;
			WStack_2d0.localRotation.y = WStack_210.localRotation.y;
			WVar24 = Wardraft_Network_PlayerModelNetwork.Encode(&WStack_2d0,pMVar17);
			pMVar15 = WVar24.rot;
			Wardraft_Network_PlayerModelNetwork.set_LeftHold(this,WVar24,pMVar15);
			pMVar17 = extraout_x1_03;
		}
		if (this.ownWritten == true && bVar4 == false) {
			WVar24 = Wardraft_Network_PlayerModelNetwork.get_RightHold(this,pMVar17);
			Wardraft_Network_PlayerModelNetwork.Decode(&WStack_2f0,WVar24,pMVar15);
			WStack_310.localPosition.y = WStack_230.localPosition.y;
			WStack_310.localPosition.z = WStack_230.localPosition.z;
			WStack_310.anchor = WStack_230.anchor;
			WStack_310._1_3_ = WStack_230._1_3_;
			WStack_310.localPosition.x = WStack_230.localPosition.x;
			WStack_310.localRotation.z = WStack_230.localRotation.z;
			WStack_310.localRotation.w = WStack_230.localRotation.w;
			WStack_310.localRotation.x = WStack_230.localRotation.x;
			WStack_310.localRotation.y = WStack_230.localRotation.y;
			bVar4 = Wardraft_Network_PlayerModelNetwork.HoldChanged(&WStack_2f0,&WStack_310,pMVar15);
			pMVar17 = extraout_x1_04;
			if (bVar4) goto LAB_02788bb0;
		}
		else {
		LAB_02788bb0:
			WStack_330.localPosition.y = WStack_230.localPosition.y;
			WStack_330.localPosition.z = WStack_230.localPosition.z;
			WStack_330.anchor = WStack_230.anchor;
			WStack_330._1_3_ = WStack_230._1_3_;
			WStack_330.localPosition.x = WStack_230.localPosition.x;
			WStack_330.localRotation.z = WStack_230.localRotation.z;
			WStack_330.localRotation.w = WStack_230.localRotation.w;
			WStack_330.localRotation.x = WStack_230.localRotation.x;
			WStack_330.localRotation.y = WStack_230.localRotation.y;
			WVar24 = Wardraft_Network_PlayerModelNetwork.Encode(&WStack_330,pMVar17);
			pMVar15 = WVar24.rot;
			Wardraft_Network_PlayerModelNetwork.set_RightHold(this,WVar24,pMVar15);
			pMVar17 = extraout_x1_05;
		}
		this.ownWritten = true;
		Wardraft_Network_PlayerModelNetwork.WriteTablet(this,pMVar17);
		uVar2 = (this._FightWeapon)._data._data31;
		pMVar17 = extraout_x1_06;
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar17 = extraout_x1_07;
		}
		if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar17 = extraout_x1_09;
		}
		if (uVar2 != Wardraft_Combat_FightState._Version_k__BackingField) {
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Combat_FightState_TypeInfo;
			(this._FightWeapon)._data._data31 = Wardraft_Combat_FightState._Version_k__BackingField;
			if ((pWVar16._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar16 = Wardraft_Combat_FightState_TypeInfo;
			}
			Wardraft_Network_PlayerModelNetwork.set_FightMs(this,pWVar16.static_fields._FightUntilMs_k__BackingField,pMVar15);
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_PlayerModelNetwork.set_FightBy(this,Wardraft_Combat_FightState. _LastAttacker_k__BackingField,pMVar15);
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_PlayerModelNetwork.set_FightDmgMs(this,Wardraft_Combat_FightState. _LastDamageMs_k__BackingField,pMVar15);
			if ((Wardraft_Combat_FightState_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar19 = Wardraft_Combat_FightState._LastWeapon_k__BackingField;
			pSVar13 = "";
			if (pSVar19 != null) {
				pSVar13 = pSVar19;
			}
			if (pSVar13 == null) goto LAB_02789014;
			if (0x1e < pSVar13._stringLength) {
				pSVar13 = System_String.Substring(pSVar13,0,0x1e);
			}
			Fusion_NetworkString<_32>.op_Implicit(pSVar13,Method_Fusion_NetworkString<_32>_op_Implicit__);
			func_0x05699ae0(aWStack_e0,auStack_168,0x84);
			pMVar15 = 0x84;
			func_0x05699ae0(&FStack_1f0,aWStack_e0);
			Wardraft_Network_PlayerModelNetwork.set_FightWeapon(this,&FStack_1f0,pMVar15);
			pMVar17 = extraout_x1_10;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar17 = extraout_x1_11;
		}
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar17 = extraout_x1_13;
		}
		iVar1 = Wardraft_Soundboard_Soundboard._LocalSequence_k__BackingField;
		iVar12 = Wardraft_Network_PlayerModelNetwork.get_SbPlay(this,pMVar17);
		pMVar17 = extraout_x1_14;
		if (iVar12 != iVar1) {
			Wardraft_Network_PlayerModelNetwork.set_SbPlay(this,iVar1,pMVar15);
			pMVar17 = extraout_x1_15;
		}
		bVar5 = Wardraft_Combat_Gore_HalfFace._Local_k__BackingField;
		bVar6 = Wardraft_Network_PlayerModelNetwork.get_HalfFace(this,pMVar17);
		if (bVar5 != bVar6) {
			Wardraft_Network_PlayerModelNetwork.set_HalfFace(this,bVar5,pMVar15);
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar18 = this.rig;
		iVar1 = Wardraft_CargoPlane_SkyDive._LocalDiveStartMs_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar15 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(pWVar18,null);
		pMVar17 = extraout_x1_17;
		if (bVar4) {
			pWVar18 = this.rig;
			if ((Wardraft_Player_PlayerModelRig_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar17 = extraout_x1_18;
			}
			if (pWVar18 == null) {
		LAB_02789014:
				ThrowNullReferenceException();
			}
			pWVar18.RemoteDiving = Wardraft_Player_PlayerModelRig.LocalDiving;
		}
		iVar12 = Wardraft_Network_PlayerModelNetwork.get_DiveMs(this,pMVar17);
		if (iVar12 != iVar1) {
			Wardraft_Network_PlayerModelNetwork.set_DiveMs(this,iVar1,pMVar15);
			pMVar17 = extraout_x1_19;
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar17 = extraout_x1_20;
			}
			if ((Wardraft_CargoPlane_SkyDive_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar17 = extraout_x1_22;
			}
			Wardraft_Network_PlayerModelNetwork.set_DiveVel(this,Wardraft_CargoPlane_SkyDive. _LocalDiveVelocity_k__BackingField,pMVar17);
		}
		LAB_02788fe8:
		if (*(long *)(lVar3 + 0x28) == lStack_58) {
			return;
		}
		FUN_05699c00();
	}

	private void WriteTablet()
	{
		byte value;
		UnityEngine_Vector3_o value_00;
		bool bVar1;
		byte bVar2;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar3;
		byte value_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		int *piVar4;
		Wardraft_CargoPlane_TabletSync_StaticFields *pWVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;

		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		value = Wardraft_CargoPlane_TabletSync.LocalState;
		if (value == 3) {
			bVar2 = Wardraft_Network_PlayerModelNetwork.get_TabState(this,method);
			bVar1 = bVar2 == 3;
			method = extraout_x1_01;
		}
		else {
			bVar1 = true;
		}
		bVar2 = Wardraft_Network_PlayerModelNetwork.get_TabState(this,method);
		method_00 = extraout_x1_02;
		if (value != bVar2) {
			Wardraft_Network_PlayerModelNetwork.set_TabState(this,value,in_x2);
			method_00 = extraout_x1_03;
		}
		bVar2 = Wardraft_Network_PlayerModelNetwork.get_TabFx(this,method_00);
		if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo);
		}
		value_01 = Wardraft_CargoPlane_TabletSync.LocalFx;
		if (value_01 != bVar2) {
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo);
				value_01 = Wardraft_CargoPlane_TabletSync.LocalFx;
			}
			Wardraft_Network_PlayerModelNetwork.set_TabFx(this,value_01,in_x2);
		}
		if ((value == 3) && ((!bVar1 || (fVar6 = UnityEngine_Time.get_unscaledTime(), this.nextTabletSend <= fVar6)))) {
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_CargoPlane_TabletSync_TypeInfo.static_fields;
			fVar13 = (pWVar5.LocalPos).x;
			fVar14 = (pWVar5.LocalPos).y;
			fVar15 = (pWVar5.LocalPos).z;
			value_00 = pWVar5.LocalPos;
			fVar6 = (pWVar5.LocalRot).x;
			fVar10 = (pWVar5.LocalRot).y;
			fVar11 = (pWVar5.LocalRot).z;
			fVar12 = (pWVar5.LocalRot).w;
			if (((!bVar1) || (fVar7 = fVar13 - (this.sentTabPos).x, fVar8 = fVar14 - (this.sentTabPos).y, fVar9 = fVar15 - (this.sentTabPos).z, 1e-06 <= fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9)) || ((fVar7 = (float)NEON_fminnm(ABS(fVar12 * (this.sentTabRot).w + fVar11 * (this.sentTabRot).z + fVar6 * (this.sentTabRot).x + fVar10 * (this.sentTabRot).y),0x3f800000), fVar7 <= 0.999999 && (fVar7 = (float)func_0x05699b20(), 0.5 <= (fVar7 + fVar7) * 57.29578)))) {
				fVar7 = UnityEngine_Time.get_unscaledTime();
				(this.sentTabPos).x = fVar13;
				this.nextTabletSend = fVar7 + 0.1;
				(this.sentTabPos).y = fVar14;
				(this.sentTabPos).z = fVar15;
				(this.sentTabRot).x = fVar6;
				(this.sentTabRot).y = fVar10;
				(this.sentTabRot).z = fVar11;
				(this.sentTabRot).w = fVar12;
				Wardraft_Network_PlayerModelNetwork.set_TabPos(this,value_00,method_01);
				piVar4 = this.Ptr;
				if (piVar4 != (int *)0x0) {
					piVar4[0xe] = (int)fVar6;
					piVar4[0xf] = (int)fVar10;
					piVar4[0x10] = (int)fVar11;
					piVar4[0x11] = (int)fVar12;
					return;
				}
				func_0x02600a20(&System_InvalidOperationException_TypeInfo);
				__this_00 = func_0x02600c80();
				message = func_0x02600a20(&"Error when accessing PlayerModelNetwork.TabRot. Networked properties can only be accessed when Spawned() has been called.");
				System_InvalidOperationException.ctor(__this_00,message);
				uVar3 = func_0x02600a20(&Method_Wardraft_Network_PlayerModelNetwork_set_TabRot__);
				FUN_02600b5c(__this_00,uVar3);
			}
		}
		return;
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
		long lVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		Fusion_NetworkObject_o *pFVar5;
		Wardraft_Combat_PlayerCombatState_o *p;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *pSVar6;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Network_FusionSession_o *__this_02;
		Fusion_NetworkRunner_o *x_00;
		Wardraft_Combat_LeaveSnapshot_o WStack_1c0;
		Wardraft_Combat_LeaveSnapshot_o WStack_190;
		Fusion_NetworkString__32__o FStack_168;
		Fusion_NetworkString__32__o FStack_e0;
		long lStack_58;

		iVar4 = this.myActor;
		if (0 < iVar4) {
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSync.RemoveRemote(iVar4);
		}
		lVar1 = tpidr_el0;
		lStack_58 = *(long *)(lVar1 + 0x28);
		WStack_190.name = 0x0;
		WStack_190.lastDamageMs = 0;
		WStack_190._12_4_ = 0;
		WStack_190.fightUntilMs = 0;
		WStack_190.lastAttacker = 0;
		WStack_190.uid = 0x0;
		WStack_190.lastWeapon = 0x0;
		func_0x05699bf0(&FStack_e0,0,0x84);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar5 = this._object;
		__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pFVar5 == null) || (((byte)pFVar5.RuntimeFlags >> 1 & 1) != 0)) {
			if ((__this_01 == null) || (!hasState)) goto LAB_02789bd4;
		}
		else {
			uVar3 = func_0x02763d4c(pFVar5,0);
			if ((__this_01 == null) || ((uVar3 & 1) != 0 || !hasState)) goto LAB_02789bd4;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
		if (!bVar2) {
			x_00 = __this_02._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,runner);
			if (!bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(runner,null);
				if (!bVar2) {
					bVar2 = Fusion_NetworkRunner.get_IsRunning(runner);
					if ((((bVar2) && (bVar2 = Fusion_NetworkRunner.get_IsShutdown(runner), !bVar2)) && (__this_02._State_k__BackingField == 4)) && (bVar2 = Wardraft_Network_FusionSession.get_LeavingSession(__this_02), !bVar2)) {
						p =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(p,null);
						if (!bVar2) {
							if ((0 < p._Actor_k__BackingField) && (p.excluded == false)) {
								__this_00 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<NetworkedPlayer>__);
								WStack_190.name = 0x0;
								WStack_190.lastDamageMs = 0;
								WStack_190._12_4_ = 0;
								WStack_190.fightUntilMs = 0;
								WStack_190.lastAttacker = 0;
								WStack_190.uid = 0x0;
								WStack_190.lastWeapon = 0x0;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightMs(this,method_00);
								WStack_190.fightUntilMs = iVar4;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightBy(this,method_01);
								WStack_190.lastAttacker = iVar4;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightDmgMs(this,method_02);
								WStack_190.lastDamageMs = iVar4;
								Wardraft_Network_PlayerModelNetwork.get_FightWeapon(&FStack_168,this,method_03);
								func_0x05699ae0(&FStack_e0,&FStack_168,0x84);
								WStack_190.lastWeapon = Fusion_NetworkString<_32>.ToString(&FStack_e0, Method_Fusion_NetworkString<_32>_ToString__);
								func_0x026009b8(&WStack_190.lastWeapon);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
								pSVar6 = "";
								if (bVar2) {
									pSVar6 = Wardraft_Network_NetworkedPlayer.get_Uid(__this_00,method_04);
								}
								WStack_190.uid = pSVar6;
								func_0x026009b8(&WStack_190.uid);
								bVar2 = System_String.IsNullOrEmpty(this.lastName);
								if (bVar2) {
									iVar4 = p._Actor_k__BackingField;
									if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									WStack_190.name = Wardraft_Combat_PlayerNames.Of(iVar4);
								}
								else {
									WStack_190.name = this.lastName;
								}
								func_0x026009b8(&WStack_190.name);
								WStack_1c0.lastDamageMs = WStack_190.lastDamageMs;
								WStack_1c0._12_4_ = WStack_190._12_4_;
								WStack_1c0.fightUntilMs = WStack_190.fightUntilMs;
								WStack_1c0.lastAttacker = WStack_190.lastAttacker;
								WStack_1c0.uid = WStack_190.uid;
								WStack_1c0.lastWeapon = WStack_190.lastWeapon;
								WStack_1c0.name = WStack_190.name;
								bVar2 = Wardraft_Combat_CombatNetwork.OnRemotePlayerGone(__this_01,p,&WStack_1c0);
								if (bVar2) {
									x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerZiplineNetwork>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar2) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.Destroy(x);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(this);
								}
							}
						}
					}
				}
			}
		}
		LAB_02789bd4:
		if (*(long *)(lVar1 + 0x28) != lStack_58) {
			FUN_05699c00();
		}
		return;
	}

	private void LeaveBodyIfFighting(NetworkRunner runner, bool hasState)
	{
		long lVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		Fusion_NetworkObject_o *pFVar5;
		Wardraft_Combat_PlayerCombatState_o *p;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *pSVar6;
		UnityEngine_Object_o *x;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Network_FusionSession_o *__this_02;
		Fusion_NetworkRunner_o *x_00;
		Wardraft_Combat_LeaveSnapshot_o WStack_1c0;
		Wardraft_Combat_LeaveSnapshot_o WStack_190;
		Fusion_NetworkString__32__o FStack_168;
		Fusion_NetworkString__32__o FStack_e0;
		long lStack_58;

		lVar1 = tpidr_el0;
		lStack_58 = *(long *)(lVar1 + 0x28);
		WStack_190.name = 0x0;
		WStack_190.lastDamageMs = 0;
		WStack_190._12_4_ = 0;
		WStack_190.fightUntilMs = 0;
		WStack_190.lastAttacker = 0;
		WStack_190.uid = 0x0;
		WStack_190.lastWeapon = 0x0;
		func_0x05699bf0(&FStack_e0,0,0x84);
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pFVar5 = this._object;
		__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if ((pFVar5 == null) || (((byte)pFVar5.RuntimeFlags >> 1 & 1) != 0)) {
			if ((__this_01 == null) || (!hasState)) goto LAB_02789bd4;
		}
		else {
			uVar3 = func_0x02763d4c(pFVar5,0);
			if ((__this_01 == null) || ((uVar3 & 1) != 0 || !hasState)) goto LAB_02789bd4;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_02,null);
		if (!bVar2) {
			x_00 = __this_02._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_00,runner);
			if (!bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(runner,null);
				if (!bVar2) {
					bVar2 = Fusion_NetworkRunner.get_IsRunning(runner);
					if ((((bVar2) && (bVar2 = Fusion_NetworkRunner.get_IsShutdown(runner), !bVar2)) && (__this_02._State_k__BackingField == 4)) && (bVar2 = Wardraft_Network_FusionSession.get_LeavingSession(__this_02), !bVar2)) {
						p =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(p,null);
						if (!bVar2) {
							if ((0 < p._Actor_k__BackingField) && (p.excluded == false)) {
								__this_00 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<NetworkedPlayer>__);
								WStack_190.name = 0x0;
								WStack_190.lastDamageMs = 0;
								WStack_190._12_4_ = 0;
								WStack_190.fightUntilMs = 0;
								WStack_190.lastAttacker = 0;
								WStack_190.uid = 0x0;
								WStack_190.lastWeapon = 0x0;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightMs(this,method_00);
								WStack_190.fightUntilMs = iVar4;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightBy(this,method_01);
								WStack_190.lastAttacker = iVar4;
								iVar4 = Wardraft_Network_PlayerModelNetwork.get_FightDmgMs(this,method_02);
								WStack_190.lastDamageMs = iVar4;
								Wardraft_Network_PlayerModelNetwork.get_FightWeapon(&FStack_168,this,method_03);
								func_0x05699ae0(&FStack_e0,&FStack_168,0x84);
								WStack_190.lastWeapon = Fusion_NetworkString<_32>.ToString(&FStack_e0, Method_Fusion_NetworkString<_32>_ToString__);
								func_0x026009b8(&WStack_190.lastWeapon);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
								pSVar6 = "";
								if (bVar2) {
									pSVar6 = Wardraft_Network_NetworkedPlayer.get_Uid(__this_00,method_04);
								}
								WStack_190.uid = pSVar6;
								func_0x026009b8(&WStack_190.uid);
								bVar2 = System_String.IsNullOrEmpty(this.lastName);
								if (bVar2) {
									iVar4 = p._Actor_k__BackingField;
									if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									WStack_190.name = Wardraft_Combat_PlayerNames.Of(iVar4);
								}
								else {
									WStack_190.name = this.lastName;
								}
								func_0x026009b8(&WStack_190.name);
								WStack_1c0.lastDamageMs = WStack_190.lastDamageMs;
								WStack_1c0._12_4_ = WStack_190._12_4_;
								WStack_1c0.fightUntilMs = WStack_190.fightUntilMs;
								WStack_1c0.lastAttacker = WStack_190.lastAttacker;
								WStack_1c0.uid = WStack_190.uid;
								WStack_1c0.lastWeapon = WStack_190.lastWeapon;
								WStack_1c0.name = WStack_190.name;
								bVar2 = Wardraft_Combat_CombatNetwork.OnRemotePlayerGone(__this_01,p,&WStack_1c0);
								if (bVar2) {
									x =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerZiplineNetwork>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(x,null);
									if (bVar2) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.Destroy(x);
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Object.Destroy(this);
								}
							}
						}
					}
				}
			}
		}
		LAB_02789bd4:
		if (*(long *)(lVar1 + 0x28) != lStack_58) {
			FUN_05699c00();
		}
		return;
	}

	public override void Render()
	{
		int actor;
		UnityEngine_Vector3_c *pUVar1;
		bool bVar2;
		byte bVar3;
		byte fx;
		int iVar4;
		uint uVar5;
		ulong uVar6;
		Wardraft_Combat_PlayerCombatState_o *p;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		Wardraft_Player_PlayerModelRig_o *pWVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Fusion_NetworkObject_o *pFVar10;
		MethodInfo *pMVar11;
		Fusion_NetworkRunner_o *pFVar12;
		Wardraft_Player_FingerCurl_o *__this_01;
		UnityEngine_Transform_o *head;
		Wardraft_CargoPlane_RemoteDiver_o *pWVar13;
		System_Func_int__bool__o *isMuted;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		undefined1 auVar18 [16];
		Wardraft_Network_PlayerModelNetwork_HoldWire_o w;
		Wardraft_Network_PlayerModelNetwork_HoldWire_o w_00;
		UnityEngine_Quaternion_o rot;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_d0;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_b0;
		Wardraft_Network_PlayerModelNetwork_HoldState_o WStack_90;

		pFVar10 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pFVar10,null);
		if (bVar2) {
			return;
		}
		pFVar10 = this._object;
		if (pFVar10 == null) goto LAB_0278a390;
		pFVar12 = pFVar10._runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Implicit(pFVar12);
		if (!bVar2) {
			return;
		}
		if (pFVar10._runner == null) goto LAB_0278a390;
		pMVar7 = 0x0;
		auVar18 = func_0x026bdfb8(pFVar10._runner,pFVar10);
		pMVar11 = auVar18._8_8_;
		if ((auVar18._0_8_ & 1) == 0) {
			return;
		}
		pFVar10 = this._object;
		if ((pFVar10 != null) && (((byte)pFVar10.RuntimeFlags >> 1 & 1) == 0)) {
			auVar18 = func_0x02763d4c(pFVar10,0);
			pMVar11 = auVar18._8_8_;
			if ((auVar18._0_8_ & 1) != 0) {
				return;
			}
		}
		uVar6 = Wardraft_Network_PlayerModelNetwork.get_Fingers(this,pMVar11);
		if ((this.appliedOnce == false) || (pMVar11 = extraout_x1_00, uVar6 != this.appliedFingers))
		{
			pWVar8 = this.rig;
			this.appliedFingers = uVar6;
			if ((pWVar8 == null) || (pWVar8.leftFingers == null)) goto LAB_0278a390;
			__this_01 = pWVar8.rightFingers;
			Wardraft_Player_FingerCurl.SetFromNetwork(pWVar8.leftFingers,(byte)(uVar6 >> 0x30),(float)(uVar6 & 0xff) / 255.0, (float)(uVar6 >> 8 & 0xff) / 255.0,(float)(uVar6 >> 0x10 & 0xff) / 255.0);
			if (__this_01 == null) goto LAB_0278a390;
			pMVar7 = 0x0;
			Wardraft_Player_FingerCurl.SetFromNetwork(__this_01,(byte)(uVar6 >> 0x38),(float)(uVar6 >> 0x18 & 0xff) / 255.0, (float)(uVar6 >> 0x20 & 0xff) / 255.0,(float)(uVar6 >> 0x28 & 0xff) / 255.0);
			pMVar11 = extraout_x1_01;
		}
		w = Wardraft_Network_PlayerModelNetwork.get_LeftHold(this,pMVar11);
		w_00 = Wardraft_Network_PlayerModelNetwork.get_RightHold(this,w.rot);
		if ((((this.appliedOnce == false) || (w.rot != (this.appliedLeftWire).rot)) || (w.xy != (this.appliedLeftWire).xy)) || (pMVar11 = w_00.rot, w.za != (this.appliedLeftWire).za)) {
			this.appliedLeftWire = w;
			Wardraft_Network_PlayerModelNetwork.Decode(&WStack_90,w,pMVar7);
			pMVar7 = 0x1;
			(this.appliedLeft).localPosition.y = WStack_90.localPosition.y;
			(this.appliedLeft).localPosition.z = WStack_90.localPosition.z;
			(this.appliedLeft).anchor = WStack_90.anchor;
			*(undefined3 *)&(this.appliedLeft).field_0x1 = WStack_90._1_3_;
			(this.appliedLeft).localPosition.x = WStack_90.localPosition.x;
			(this.appliedLeft).localRotation.z = WStack_90.localRotation.z;
			(this.appliedLeft).localRotation.w = WStack_90.localRotation.w;
			(this.appliedLeft).localRotation.x = WStack_90.localRotation.x;
			(this.appliedLeft).localRotation.y = WStack_90.localRotation.y;
			WStack_b0.localPosition.y = WStack_90.localPosition.y;
			WStack_b0.localPosition.z = WStack_90.localPosition.z;
			WStack_b0.anchor = WStack_90.anchor;
			WStack_b0._1_3_ = WStack_90._1_3_;
			WStack_b0.localPosition.x = WStack_90.localPosition.x;
			WStack_b0.localRotation.z = WStack_90.localRotation.z;
			WStack_b0.localRotation.w = WStack_90.localRotation.w;
			WStack_b0.localRotation.x = WStack_90.localRotation.x;
			WStack_b0.localRotation.y = WStack_90.localRotation.y;
			Wardraft_Network_PlayerModelNetwork.ApplyHold(this,&WStack_b0,true,in_x3);
			pMVar11 = extraout_x1_02;
			if (this.appliedOnce != false) goto LAB_02789fb0;
		LAB_02789fd8:
			this.appliedRightWire = w_00;
			Wardraft_Network_PlayerModelNetwork.Decode(&WStack_90,w_00,pMVar7);
			(this.appliedRight).localPosition.y = WStack_90.localPosition.y;
			(this.appliedRight).localPosition.z = WStack_90.localPosition.z;
			(this.appliedRight).anchor = WStack_90.anchor;
			*(undefined3 *)&(this.appliedRight).field_0x1 = WStack_90._1_3_;
			(this.appliedRight).localPosition.x = WStack_90.localPosition.x;
			(this.appliedRight).localRotation.z = WStack_90.localRotation.z;
			(this.appliedRight).localRotation.w = WStack_90.localRotation.w;
			(this.appliedRight).localRotation.x = WStack_90.localRotation.x;
			(this.appliedRight).localRotation.y = WStack_90.localRotation.y;
			WStack_d0.localPosition.y = WStack_90.localPosition.y;
			WStack_d0.localPosition.z = WStack_90.localPosition.z;
			WStack_d0.anchor = WStack_90.anchor;
			WStack_d0._1_3_ = WStack_90._1_3_;
			WStack_d0.localPosition.x = WStack_90.localPosition.x;
			WStack_d0.localRotation.z = WStack_90.localRotation.z;
			WStack_d0.localRotation.w = WStack_90.localRotation.w;
			WStack_d0.localRotation.x = WStack_90.localRotation.x;
			WStack_d0.localRotation.y = WStack_90.localRotation.y;
			Wardraft_Network_PlayerModelNetwork.ApplyHold(this,&WStack_d0,false,in_x3);
			pMVar11 = extraout_x1_03;
		}
		else {
		LAB_02789fb0:
			if (((w_00.rot != (this.appliedRightWire).rot) || (w_00.xy != (this.appliedRightWire).xy)) || (w_00.za != (this.appliedRightWire).za)) goto LAB_02789fd8;
		}
		iVar4 = this.myActor;
		this.appliedOnce = true;
		if (0 < iVar4) {
			bVar3 = Wardraft_Network_PlayerModelNetwork.get_TabState(this,pMVar11);
			UVar17 = Wardraft_Network_PlayerModelNetwork.get_TabPos(this,method_00);
			rot = Wardraft_Network_PlayerModelNetwork.get_TabRot(this,method_01);
			fx = Wardraft_Network_PlayerModelNetwork.get_TabFx(this,method_02);
			if ((Wardraft_CargoPlane_TabletSync_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSync_TypeInfo);
			}
			Wardraft_CargoPlane_TabletSync.SetRemote(iVar4,bVar3,UVar17,rot,fx);
			pMVar11 = extraout_x1_04;
		}
		iVar4 = Wardraft_Network_PlayerModelNetwork.get_SbPlay(this,pMVar11);
		pMVar11 = extraout_x1_05;
		if ((char)this.sbSeen == '\0') {
			*(undefined1 *)&this.sbSeen = 1;
			this.halfSeen = iVar4;
		}
		else if ((iVar4 != this.halfSeen) && (this.halfSeen = iVar4, iVar4 != 0)) {
			if (this.rig == null) goto LAB_0278a390;
			actor = this.myActor;
			head = this.rig.headTarget;
			isMuted = Wardraft_Voice_VoiceSpeakerSetup.LocallyMuted;
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Soundboard_Soundboard.PlayRemote(actor,iVar4,head,isMuted);
			pMVar11 = extraout_x1_06;
		}
		bVar3 = Wardraft_Network_PlayerModelNetwork.get_HalfFace(this,pMVar11);
		pMVar11 = extraout_x1_07;
		if (*(uint *)&this._HalfFace != (uint)bVar3) {
			*(uint *)&this._HalfFace = (uint)bVar3;
			p =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerCombatState>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(p,null);
			pMVar11 = extraout_x1_08;
			if (bVar2) {
				Wardraft_Combat_Gore_HalfFace.Apply(p,bVar3);
				pMVar11 = extraout_x1_09;
			}
		}
		uVar5 = Wardraft_Network_PlayerModelNetwork.get_DiveMs(this,pMVar11);
		if (this.rig == null) goto LAB_0278a390;
		pMVar11 = (ulong)uVar5;
		this.rig.RemoteDiving = uVar5 != 0;
		if (uVar5 == 0) {
			pWVar13 = this.diver;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar13,null);
			if (!bVar2) {
				return;
			}
		}
		pWVar13 = this.diver;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar13,null);
		if (bVar2) {
			__this_00 = UnityEngine_Component.get_gameObject(this);
			if (__this_00 == null) goto LAB_0278a390;
			pWVar13 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<RemoteDiver>__);
			this.diver = pWVar13;
			func_0x026009b8(&this.diver,pWVar13);
			if ((this.rig == null) || (this.diver == null)) goto LAB_0278a390;
			this.diver.head = this.rig.headTarget;
			func_0x026009b8();
			if ((this.rig == null) || (this.diver == null)) goto LAB_0278a390;
			this.diver.leftHand = this.rig.leftHandTarget;
			func_0x026009b8();
			if ((this.rig == null) || (this.diver == null)) goto LAB_0278a390;
			this.diver.rightHand = this.rig.rightHandTarget;
			func_0x026009b8();
		}
		pFVar12 = this._runner;
		pWVar13 = this.diver;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar12,null);
		if (bVar2) {
			if (pFVar12 == null) goto LAB_0278a390;
			fVar14 = Fusion_NetworkRunner.get_LocalRenderTime(pFVar12);
			fVar15 = Fusion_NetworkRunner.get_RemoteRenderTime(pFVar12);
			pMVar7 = extraout_x1_11;
			fVar16 = 0.0;
			if (0.0 <= fVar14 - fVar15) {
				fVar16 = fVar14 - fVar15;
			}
		}
		else {
			fVar16 = 0.1;
			pMVar7 = extraout_x1_10;
		}
		if (pWVar13 != null) {
			pWVar13._RenderDelay_k__BackingField = fVar16;
			pWVar13 = this.diver;
			UVar17 = Wardraft_Network_PlayerModelNetwork.get_DiveVel(this,pMVar7);
			if (pWVar13 != null) {
				if (uVar5 == 0) {
					bVar2 = false;
				}
				else {
					if ((pWVar13.active != false) && (pWVar13.startMs == uVar5)) {
						return;
					}
					(pWVar13.vel0).x = UVar17.x;
					(pWVar13.vel0).y = UVar17.y;
					(pWVar13.vel0).z = UVar17.z;
					fVar14 = (pWVar13.vel0).x;
					fVar15 = (pWVar13.vel0).y;
					fVar16 = (pWVar13.vel0).z;
					pWVar13.startMs = uVar5;
					(pWVar13.vel).x = fVar14;
					(pWVar13.vel).y = fVar15;
					(pWVar13.vel).z = fVar16;
					pUVar1 = UnityEngine_Vector3_TypeInfo;
					pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar16 = (pUVar9.zeroVector).x;
					fVar14 = (pUVar9.zeroVector).y;
					fVar15 = (pUVar9.zeroVector).z;
					pWVar13.simT = 0.0;
					pWVar13.histCount = 0;
					pWVar13.histNext = 0;
					(pWVar13.drop).x = fVar16;
					(pWVar13.drop).y = fVar14;
					(pWVar13.drop).z = fVar15;
					Wardraft_CargoPlane_RemoteDiver.Push(pWVar13,0.0,pUVar1.static_fields.zeroVector,pMVar11);
					bVar2 = true;
					pWVar13.anchored = false;
				}
				pWVar13.active = bVar2;
				return;
			}
		}
		LAB_0278a390:
		ThrowNullReferenceException();
	}

	private static PlayerModelNetwork.HoldState ToState(LocalHandInput.NetworkHold hold)
	{
		byte bVar1;
		byte bVar2;
		long lVar3;
		long lVar4;
		UnityEngine_Quaternion_StaticFields *pUVar5;
		undefined4 uVar7;
		undefined8 uVar6;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined8 uVar10;
		undefined1 auVar11 [16];
		undefined4 uStack_7c;
		undefined1 uStack_41;

		auVar11._8_8_ = method;
		auVar11._0_8_ = hold;
		lVar3 = tpidr_el0;
		lVar4 = *(long *)(lVar3 + 0x28);
		bVar1 = hold.anchor;
		bVar2 = bVar1;
		if (cRam0000000005e09066 == '\0') {
			auVar11 = func_0x02600a0c(&UnityEngine_Quaternion_TypeInfo);
			cRam0000000005e09066 = '\x01';
			bVar2 = hold.anchor;
		}
		pUVar5 = UnityEngine_Quaternion_TypeInfo.static_fields;
		uVar10._0_4_ = (pUVar5.identityQuaternion).x;
		uVar10._4_4_ = (pUVar5.identityQuaternion).y;
		uVar6._0_4_ = (pUVar5.identityQuaternion).z;
		uVar6._4_4_ = (pUVar5.identityQuaternion).w;
		if (bVar2 == 0) {
			(__return_storage_ptr__.localPosition).y = 0.0;
			(__return_storage_ptr__.localPosition).z = 0.0;
			*(undefined8 *)&__return_storage_ptr__.field_0x1 = 0;
		}
		else {
			uVar8 = (hold.localPosition).y;
			uVar9 = (hold.localPosition).z;
			uVar7 = (hold.localPosition).x;
			uStack_41 = (undefined1)uVar8;
			uVar10._0_4_ = (hold.localRotation).x;
			uVar10._4_4_ = (hold.localRotation).y;
			uVar6._0_4_ = (hold.localRotation).z;
			uVar6._4_4_ = (hold.localRotation).w;
			(__return_storage_ptr__.localPosition).y = (float)uVar8;
			(__return_storage_ptr__.localPosition).z = (float)uVar9;
			*(ulong *)&__return_storage_ptr__.field_0x1 = (ulong)CONCAT14(uStack_41,uVar7) << 0x18;
		}
		__return_storage_ptr__.anchor = bVar1;
		(__return_storage_ptr__.localRotation).x = (float)(int)uVar10;
		(__return_storage_ptr__.localRotation).y = (float)(int)((ulong)uVar10 >> 0x20);
		(__return_storage_ptr__.localRotation).z = (float)(int)uVar6;
		(__return_storage_ptr__.localRotation).w = (float)(int)((ulong)uVar6 >> 0x20);
		if (*(long *)(lVar3 + 0x28) == lVar4) {
			return;
		}
		FUN_05699c00(auVar11._0_8_,auVar11._8_8_);
	}

	private static bool HoldChanged(PlayerModelNetwork.HoldState sent, PlayerModelNetwork.HoldState now)
	{
		bool bVar1;

		if (sent.anchor == now.anchor) {
			if (sent.anchor == 0) {
				bVar1 = false;
			}
			else {
				bVar1 = Wardraft_Network_NetDeadband.Moved(sent.localPosition,sent.localRotation,now.localPosition, now.localRotation,0.0002,0.02,sent);
			}
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	private static bool Same(PlayerModelNetwork.HoldWire a, PlayerModelNetwork.HoldWire b)
	{
		bool bVar1;

		bVar1 = false;
		if ((a.xy == b.xy) && (a.za == b.za)) {
			bVar1 = a.rot == b.rot;
		}
		return bVar1;
	}

	internal static PlayerModelNetwork.HoldWire Encode(PlayerModelNetwork.HoldState s)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		longlong lVar5;
		ulong uVar6;
		float v;
		Wardraft_Network_PlayerModelNetwork_HoldWire_o WVar7;

		if (s.anchor == 0) {
			lVar5 = Wardraft_Network_PoseCodec.PackRotationFine(UnityEngine_Quaternion.identityQuaternion, s);
			uVar6 = 0;
		}
		else {
			v = (s.localPosition).y;
			uVar2 = Wardraft_Network_PoseCodec.HoldQ((s.localPosition).x,s);
			uVar3 = Wardraft_Network_PoseCodec.HoldQ(v,(ulong)uVar2);
			bVar1 = s.anchor;
			uVar4 = Wardraft_Network_PoseCodec.HoldQ((s.localPosition).z,(ulong)uVar3);
			lVar5 = Wardraft_Network_PoseCodec.PackRotationFine(s.localRotation,(ulong)uVar4);
			uVar6 = (ulong)CONCAT16(bVar1,CONCAT24(uVar4,CONCAT22(uVar3,uVar2)));
		}
		WVar7.rot = lVar5;
		WVar7.xy = (int)uVar6;
		WVar7.za = (int)(uVar6 >> 0x20);
		return WVar7;
	}

	internal static PlayerModelNetwork.HoldState Decode(PlayerModelNetwork.HoldWire w)
	{
		ulong uVar1;
		UnityEngine_Quaternion_StaticFields *pUVar2;
		byte bVar3;
		float fVar4;
		undefined8 uVar5;
		undefined1 auVar6 [16];
		undefined1 auVar7 [16];
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Quaternion_o UVar12;

		uVar1 = w._0_8_;
		if ((uVar1 >> 0x30 & 0xff) == 0) {
			bVar3 = 0;
			uVar5 = 0;
			fVar11 = 0.0;
			pUVar2 = UnityEngine_Quaternion_TypeInfo.static_fields;
			fVar4 = (pUVar2.identityQuaternion).x;
			fVar8 = (pUVar2.identityQuaternion).y;
			fVar9 = (pUVar2.identityQuaternion).z;
			fVar10 = (pUVar2.identityQuaternion).w;
		}
		else {
			fVar11 = (float)(int)(short)w.xy * 0.0001;
			auVar6._8_8_ = uVar1;
			auVar6._0_8_ = uVar1;
			auVar7._8_8_ = 0xffffffffffffffe0;
			auVar7._0_8_ = 0xfffffffffffffff0;
			auVar7 = NEON_ushl(auVar6,auVar7,8);
			bVar3 = w.za._2_1_;
			uVar5 = NEON_scvtf(CONCAT44((int)auVar7._8_2_,(int)auVar7._0_2_),4);
			uVar5 = CONCAT44((float)((ulong)uVar5 >> 0x20) * 0.0001,(float)uVar5 * 0.0001);
			UVar12 = Wardraft_Network_PoseCodec.UnpackRotationFine(w.rot,w.rot);
			fVar10 = UVar12.w;
			fVar9 = UVar12.z;
			fVar8 = UVar12.y;
			fVar4 = UVar12.x;
		}
		__return_storage_ptr__.anchor = bVar3;
		(__return_storage_ptr__.localPosition).x = fVar11;
		(__return_storage_ptr__.localPosition).y = (float)(int)uVar5;
		(__return_storage_ptr__.localPosition).z = (float)(int)((ulong)uVar5 >> 0x20);
		(__return_storage_ptr__.localRotation).x = fVar4;
		(__return_storage_ptr__.localRotation).y = fVar8;
		__return_storage_ptr__.field_0x3 = 0;
		*(undefined2 *)&__return_storage_ptr__.field_0x1 = 0;
		(__return_storage_ptr__.localRotation).z = fVar9;
		(__return_storage_ptr__.localRotation).w = fVar10;
		return;
	}

	private void ApplyHold(PlayerModelNetwork.HoldState s, bool isLeft)
	{
		long lVar1;
		bool bVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_110;
		undefined4 uStack_e0;
		float fStack_dc;
		float fStack_d8;
		float fStack_d4;
		UnityEngine_Vector3_o aUStack_d0 [2];
		float fStack_b8;
		undefined4 uStack_b4;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_90;
		Wardraft_Player_PlayerModelRig_HandTargetOverride_o WStack_60;

		WStack_90.localPosition.z = 0.0;
		WStack_90.localRotation.x = 0.0;
		WStack_90.localRotation.w = 0.0;
		WStack_90._44_4_ = 0;
		WStack_90.localRotation.y = 0.0;
		WStack_90.localRotation.z = 0.0;
		WStack_60.localPosition.z = 0.0;
		WStack_60.localRotation.x = 0.0;
		WStack_60.localPosition.x = 0.0;
		WStack_60.localPosition.y = 0.0;
		WStack_60.localRotation.w = 0.0;
		WStack_60._44_4_ = 0;
		WStack_60.localRotation.y = 0.0;
		WStack_60.localRotation.z = 0.0;
		WStack_60.reference = 0x0;
		WStack_60.active = false;
		WStack_60._1_7_ = 0;
		if (s.anchor != 0) {
			bVar2 = isLeft;
			if (s.anchor != 1) {
				bVar2 = !isLeft;
			}
			WStack_90.localPosition.z = 0.0;
			WStack_90.localRotation.x = 0.0;
			WStack_90.localPosition.x = 0.0;
			WStack_90.localPosition.y = 0.0;
			WStack_90.localRotation.w = 0.0;
			WStack_90._44_4_ = 0;
			WStack_90.localRotation.y = 0.0;
			WStack_90.localRotation.z = 0.0;
			WStack_90.active = true;
			WStack_90._1_7_ = 0;
			if (this.rig == null) goto LAB_0278a4e0;
			lVar1 = 0x28;
			if (bVar2 == false) {
				lVar1 = 0x30;
			}
			WStack_90.reference = *(UnityEngine_Transform_o **)((long)&this.rig.klass + lVar1);
			func_0x026009b8((ulong)&WStack_90 | 8);
			uVar4 = (s.localPosition).y;
			uVar5 = (s.localPosition).z;
			uVar3 = (s.localPosition).x;
			WStack_60.localPosition.y = (float)uVar4;
			WStack_60.localPosition.x = (float)uVar3;
			WStack_90.localPosition.z = (float)uVar5;
			uStack_a8._0_4_ = (s.localPosition).y;
			uStack_a8._4_4_ = (s.localPosition).z;
			uStack_b0._0_1_ = s.anchor;
			uStack_b0._1_3_ = *(undefined3 *)&s.field_0x1;
			uStack_b0._4_4_ = (s.localPosition).x;
			uStack_98._0_4_ = (s.localRotation).z;
			uStack_98._4_4_ = (s.localRotation).w;
			uStack_a0._0_4_ = (s.localRotation).x;
			uStack_a0._4_4_ = (s.localRotation).y;
			WStack_60.localRotation.x = (float)(undefined4)uStack_a0;
			WStack_60.localPosition.z = (float)uVar5;
			WStack_60._44_4_ = WStack_90._44_4_;
			WStack_60.localRotation.w = (float)uStack_98._4_4_;
			WStack_60.localRotation.z = (float)(undefined4)uStack_98;
			WStack_60.localRotation.y = (float)uStack_a0._4_4_;
			WStack_60.reference = WStack_90.reference;
			WStack_60.active = WStack_90.active;
			WStack_60._1_7_ = WStack_90._1_7_;
			WStack_90.localRotation.x = (float)(undefined4)uStack_a0;
			WStack_90.localRotation.y = (float)uStack_a0._4_4_;
			WStack_90.localRotation.z = (float)(undefined4)uStack_98;
			WStack_90.localRotation.w = (float)uStack_98._4_4_;
		}
		fStack_d8 = SUB84(WStack_60.reference,0);
		fStack_d4 = (float)((ulong)WStack_60.reference >> 0x20);
		uStack_e0 = WStack_60._0_4_;
		fStack_dc = WStack_60._4_4_;
		aUStack_d0[0].z = WStack_60.localPosition.z;
		aUStack_d0[1].x = WStack_60.localRotation.x;
		aUStack_d0[0].x = WStack_60.localPosition.x;
		aUStack_d0[0].y = WStack_60.localPosition.y;
		fStack_b8 = WStack_60.localRotation.w;
		uStack_b4 = WStack_60._44_4_;
		aUStack_d0[1].y = WStack_60.localRotation.y;
		aUStack_d0[1].z = WStack_60.localRotation.z;
		WStack_90._0_8_ = WStack_60._0_8_;
		if (this.rig != null) {
			WStack_110.reference = WStack_60.reference;
			WStack_110.active = WStack_60.active;
			WStack_110._1_7_ = WStack_60._1_7_;
			WStack_110.localPosition.z = WStack_60.localPosition.z;
			WStack_110.localRotation.x = WStack_60.localRotation.x;
			WStack_110.localPosition.x = WStack_60.localPosition.x;
			WStack_110.localPosition.y = WStack_60.localPosition.y;
			WStack_110.localRotation.w = WStack_60.localRotation.w;
			WStack_110._44_4_ = WStack_60._44_4_;
			WStack_110.localRotation.y = WStack_60.localRotation.y;
			WStack_110.localRotation.z = WStack_60.localRotation.z;
			WStack_90.reference = WStack_60.reference;
			WStack_90.localPosition._0_8_ = WStack_60.localPosition._0_8_;
			Wardraft_Player_PlayerModelRig.SetHandOverride(this.rig,isLeft,&WStack_110);
			return;
		}
		LAB_0278a4e0:
		WStack_90.reference = WStack_60.reference;
		WStack_90.localPosition._0_8_ = WStack_60.localPosition._0_8_;
		ThrowNullReferenceException();
	}

	private static byte ToByte(float v)
	{
		byte bVar1;
		double dVar2;
		float fVar3;
		double dVar4;
		double dStack_28;

		fVar3 = v * 255.0;
		if (v < 0.0) {
			fVar3 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)fVar3;
		dVar2 = (double)func_0x05699b50(dVar4,&dStack_28);
		if (0.0 <= fVar3) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar4 + 0.5);
				goto LAB_027890ec;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar4 + -0.5);
				goto LAB_027890ec;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_027890ec:
		bVar1 = 0;
		if (dStack_28 != INFINITY) {
			bVar1 = (byte)(int)dStack_28;
		}
		return bVar1;
	}

	private static float FromByte(long v)
	{
		return (float)(v & 0xff) / 255.0;
	}

	public void .ctor()
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Quaternion_StaticFields *pUVar4;

		(this._FightWeapon)._data._data31 = 0xffffffff;
		*(undefined4 *)&this._HalfFace = 0xffffffff;
		pUVar4 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar1 = (pUVar4.identityQuaternion).w;
		fVar2 = (pUVar4.identityQuaternion).x;
		fVar3 = (pUVar4.identityQuaternion).y;
		(this.sentTabRot).z = (pUVar4.identityQuaternion).z;
		(this.sentTabRot).w = fVar1;
		(this.sentTabRot).x = fVar2;
		(this.sentTabRot).y = fVar3;
		this.DefaultReplicated = true;
		this.Flags = 0x10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	[CompilerGenerated]
	private bool <Init>b__86_0(bool left, out Matrix4x4 d)
	{
		long lVar1;
		int iVar2;
		char cVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		bool bVar19;
		int iVar20;
		System_Collections_Generic_Dictionary_int__RemoteHeldRecoil_Entry__o *__this_00;
		UnityEngine_Matrix4x4_StaticFields *pUVar21;
		undefined1 auStack_d8 [8];
		undefined8 uStack_d0;
		undefined8 uStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;
		undefined8 uStack_a0;
		undefined8 uStack_98;
		Wardraft_Weapons_RemoteHeldRecoil_Entry_o WStack_90;

		lVar1 = 0x1c0;
		if (!left) {
			lVar1 = 0x1e0;
		}
		iVar2 = this.myActor;
		cVar3 = *(char *)((long)&this.klass + lVar1);
		if ((Wardraft_Weapons_RemoteHeldRecoil_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WStack_90.delta.m23 = 0.0;
		WStack_90.delta.m33 = 0.0;
		WStack_90.delta.m02 = 0.0;
		WStack_90.delta.m12 = 0.0;
		WStack_90.delta.m21 = 0.0;
		WStack_90.delta.m31 = 0.0;
		WStack_90.delta.m03 = 0.0;
		WStack_90.delta.m13 = 0.0;
		WStack_90.delta.m22 = 0.0;
		WStack_90.delta.m32 = 0.0;
		WStack_90.delta.m00 = 0.0;
		WStack_90.delta.m10 = 0.0;
		WStack_90.frame = 0;
		WStack_90.left = false;
		WStack_90._5_3_ = 0;
		WStack_90.delta.m01 = 0.0;
		WStack_90.delta.m11 = 0.0;
		WStack_90.delta.m20 = 0.0;
		WStack_90.delta.m30 = 0.0;
		pUVar21 = UnityEngine_Matrix4x4_TypeInfo.static_fields;
		fVar8 = (pUVar21.identityMatrix).m32;
		fVar9 = (pUVar21.identityMatrix).m02;
		fVar10 = (pUVar21.identityMatrix).m12;
		fVar4 = (pUVar21.identityMatrix).m23;
		fVar5 = (pUVar21.identityMatrix).m33;
		fVar6 = (pUVar21.identityMatrix).m03;
		fVar7 = (pUVar21.identityMatrix).m13;
		fVar15 = (pUVar21.identityMatrix).m20;
		fVar16 = (pUVar21.identityMatrix).m30;
		fVar17 = (pUVar21.identityMatrix).m00;
		fVar18 = (pUVar21.identityMatrix).m10;
		fVar11 = (pUVar21.identityMatrix).m21;
		fVar12 = (pUVar21.identityMatrix).m31;
		fVar13 = (pUVar21.identityMatrix).m01;
		fVar14 = (pUVar21.identityMatrix).m11;
		d.m22 = (pUVar21.identityMatrix).m22;
		d.m32 = fVar8;
		d.m02 = fVar9;
		d.m12 = fVar10;
		d.m23 = fVar4;
		d.m33 = fVar5;
		d.m03 = fVar6;
		d.m13 = fVar7;
		d.m20 = fVar15;
		d.m30 = fVar16;
		d.m00 = fVar17;
		d.m10 = fVar18;
		d.m21 = fVar11;
		d.m31 = fVar12;
		d.m01 = fVar13;
		d.m11 = fVar14;
		if ((Wardraft_Weapons_RemoteHeldRecoil_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Weapons_RemoteHeldRecoil.byActor;
		if (__this_00 != null) {
			bVar19 = System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>.TryGetValue(__this_00,iVar2,&WStack_90,  Method_System_Collections_Generic_Dictionary<int,_RemoteHeldRecoil_Entry>_TryGetValue__);
			if (((bVar19) && (iVar2 = WStack_90.frame, iVar20 = UnityEngine_Time.get_frameCount(), iVar2 == iVar20)) && ((((WStack_90._0_8_ & 0x100000000) == 0) != left || (cVar3 == '\x02')))) {
				func_0x05699ae0(auStack_d8,&WStack_90,0x48);
				bVar19 = true;
				d.m22 = (float)(undefined4)uStack_a8;
				d.m32 = (float)uStack_a8._4_4_;
				d.m02 = (float)(undefined4)uStack_b0;
				d.m12 = (float)uStack_b0._4_4_;
				d.m23 = (float)(undefined4)uStack_98;
				d.m33 = (float)uStack_98._4_4_;
				d.m03 = (float)(undefined4)uStack_a0;
				d.m13 = (float)uStack_a0._4_4_;
				d.m20 = (float)(undefined4)uStack_c8;
				d.m30 = (float)uStack_c8._4_4_;
				d.m00 = (float)(undefined4)uStack_d0;
				d.m10 = (float)uStack_d0._4_4_;
				d.m21 = (float)(undefined4)uStack_b8;
				d.m31 = (float)uStack_b8._4_4_;
				d.m01 = (float)(undefined4)uStack_c0;
				d.m11 = (float)uStack_c0._4_4_;
			}
			else {
				bVar19 = false;
			}
			return bVar19;
		}
		ThrowNullReferenceException();
	}

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool )
	{
		long lVar1;
		MethodInfo *method;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar2;
		Fusion_NetworkString__32__o FStack_b0;
		long lStack_28;

		lVar1 = tpidr_el0;
		lStack_28 = *(long *)(lVar1 + 0x28);
		Wardraft_Network_PlayerModelNetwork.set_Fingers(param_1,param_1._Fingers,param_3);
		Wardraft_Network_PlayerModelNetwork.set_LeftHold(param_1,param_1._LeftHold,param_4);
		pMVar2 = (param_1._RightHold).rot;
		Wardraft_Network_PlayerModelNetwork.set_RightHold(param_1,param_1._RightHold,param_4);
		Wardraft_Network_PlayerModelNetwork.set_TabState(param_1,param_1._TabState,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_TabPos(param_1,param_1._TabPos,method);
		Wardraft_Network_PlayerModelNetwork.set_TabRot(param_1,param_1._TabRot,method_00);
		Wardraft_Network_PlayerModelNetwork.set_TabFx(param_1,param_1._TabFx,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_DiveMs(param_1,param_1._DiveMs,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_DiveVel(param_1,param_1._DiveVel,method_01);
		Wardraft_Network_PlayerModelNetwork.set_FightMs(param_1,param_1._FightMs,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_FightBy(param_1,param_1._FightBy,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_FightDmgMs(param_1,param_1._FightDmgMs,pMVar2);
		pMVar2 = 0x84;
		func_0x05699ae0(&FStack_b0,&param_1._FightWeapon);
		Wardraft_Network_PlayerModelNetwork.set_FightWeapon(param_1,&FStack_b0,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_SbPlay(param_1,param_1.fightVersion,pMVar2);
		Wardraft_Network_PlayerModelNetwork.set_HalfFace(param_1,(byte)param_1._SbPlay,pMVar2);
		if (*(long *)(lVar1 + 0x28) == lStack_28) {
			return;
		}
		FUN_05699c00();
	}

	[WeaverGenerated]
	public override void CopyStateToBackingFields()
	{
		long lVar1;
		byte bVar2;
		int iVar3;
		longlong lVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *method_11;
		UnityEngine_Vector3_o UVar5;
		Wardraft_Network_PlayerModelNetwork_HoldWire_o WVar6;
		UnityEngine_Quaternion_o UVar7;
		Fusion_NetworkString__32__o FStack_b0;
		long lStack_28;

		lVar1 = tpidr_el0;
		lStack_28 = *(long *)(lVar1 + 0x28);
		lVar4 = Wardraft_Network_PlayerModelNetwork.get_Fingers(this,method);
		this._Fingers = lVar4;
		WVar6 = Wardraft_Network_PlayerModelNetwork.get_LeftHold(this,method_00);
		this._LeftHold = WVar6;
		WVar6 = Wardraft_Network_PlayerModelNetwork.get_RightHold(this,WVar6.rot);
		this._RightHold = WVar6;
		bVar2 = Wardraft_Network_PlayerModelNetwork.get_TabState(this,WVar6.rot);
		this._TabState = bVar2;
		UVar5 = Wardraft_Network_PlayerModelNetwork.get_TabPos(this,method_01);
		(this._TabPos).x = UVar5.x;
		(this._TabPos).y = UVar5.y;
		(this._TabPos).z = UVar5.z;
		UVar7 = Wardraft_Network_PlayerModelNetwork.get_TabRot(this,method_02);
		(this._TabRot).x = UVar7.x;
		(this._TabRot).y = UVar7.y;
		(this._TabRot).z = UVar7.z;
		(this._TabRot).w = UVar7.w;
		bVar2 = Wardraft_Network_PlayerModelNetwork.get_TabFx(this,method_03);
		this._TabFx = bVar2;
		iVar3 = Wardraft_Network_PlayerModelNetwork.get_DiveMs(this,method_04);
		this._DiveMs = iVar3;
		UVar5 = Wardraft_Network_PlayerModelNetwork.get_DiveVel(this,method_05);
		(this._DiveVel).x = UVar5.x;
		(this._DiveVel).y = UVar5.y;
		(this._DiveVel).z = UVar5.z;
		iVar3 = Wardraft_Network_PlayerModelNetwork.get_FightMs(this,method_06);
		this._FightMs = iVar3;
		iVar3 = Wardraft_Network_PlayerModelNetwork.get_FightBy(this,method_07);
		this._FightBy = iVar3;
		iVar3 = Wardraft_Network_PlayerModelNetwork.get_FightDmgMs(this,method_08);
		this._FightDmgMs = iVar3;
		Wardraft_Network_PlayerModelNetwork.get_FightWeapon(&FStack_b0,this,method_09);
		func_0x05699ae0(&this._FightWeapon,&FStack_b0,0x84);
		iVar3 = Wardraft_Network_PlayerModelNetwork.get_SbPlay(this,method_10);
		this.fightVersion = iVar3;
		bVar2 = Wardraft_Network_PlayerModelNetwork.get_HalfFace(this,method_11);
		*(byte *)&this._SbPlay = bVar2;
		if (*(long *)(lVar1 + 0x28) == lStack_28) {
			return;
		}
		FUN_05699c00();
	}
}

