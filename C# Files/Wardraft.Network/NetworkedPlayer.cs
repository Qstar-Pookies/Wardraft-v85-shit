// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class NetworkedPlayer.CosmeticSlot // TypeDefIndex: 445
{
	// Fields
	public string SlotName; // 0x10
	public Transform Object; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class NetworkedPlayer.<>c // TypeDefIndex: 446
{
	// Fields
	public static readonly NetworkedPlayer.<>c <>9; // 0x0
	public static Func<int, string> <>9__48_0; // 0x8
	public static Func<int, string> <>9__48_1; // 0x10
	public static Func<int, string> <>9__48_2; // 0x18
	public static Func<int, string> <>9__48_3; // 0x20

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_NetworkedPlayer___c_o *this;
		Wardraft_Network_NetworkedPlayer___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_NetworkedPlayer_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_NetworkedPlayer_<>c.__9 = this;
		pWVar4 = Wardraft_Network_NetworkedPlayer_<>c_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal string <InstallReportHooks>b__48_0(int a)
	{
		bool bVar1;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *value;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;

		method_00 = (ulong)(uint)a;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(a,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (bVar1) {
			if (__this_00 != null) {
				value = Wardraft_Network_NetworkedPlayer.get_PhotonUserId(__this_00,method_01);
				bVar1 = System_String.IsNullOrEmpty(value);
				if (((bVar1) || (bVar1 = System_String.op_Inequality(value,"wardraft-hub"), !bVar1)) || (bVar1 = Wardraft_Player_PlayerKeys.IsPlayFabId(value,method_02), !bVar1)) {
					value = "";
				}
				return value;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	internal string <InstallReportHooks>b__48_1(int a)
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		method_00 = (ulong)(uint)a;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(a,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar2) {
			return "";
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = __this_00._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = __this_00._object;
			if (pFVar4 == null) {
		LAB_0277e084:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277e084;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetMetaId(&FStack_d0,__this_00,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	internal string <InstallReportHooks>b__48_2(int a)
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		method_00 = (ulong)(uint)a;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(a,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar2) {
			return "";
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = __this_00._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = __this_00._object;
			if (pFVar4 == null) {
		LAB_0277d3d4:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277d3d4;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_d0,__this_00,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	internal string <InstallReportHooks>b__48_3(int a)
	{
		bool bVar1;
		ulong uVar2;
		Wardraft_Network_NetworkedPlayer_o *x;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Fusion_NetworkObject_o *pFVar3;
		Fusion_NetworkRunner_o *exists;
		uint *puVar4;

		method_00 = (ulong)(uint)a;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		x = Wardraft_Network_NetworkedPlayer.Find(a,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return "";
		}
		pFVar3 = x._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			pFVar3 = x._object;
			if (pFVar3 == null) {
		LAB_0277e468:
				ThrowNullReferenceException();
			}
			exists = pFVar3._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			puVar4 = (uint *)&"";
			if (bVar1) {
				if (pFVar3._runner == null) goto LAB_0277e468;
				uVar2 = func_0x026bdfb8(pFVar3._runner,pFVar3,0);
				puVar4 = &(x._NetMetaId)._data._data29;
				if ((uVar2 & 1) == 0) {
					puVar4 = (uint *)&"";
				}
			}
		}
		else {
			puVar4 = (uint *)&"";
		}
		return *(System_String_o **)puVar4;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class NetworkedPlayer.<DecodeCosmetics>d__96 : IEnumerable<KeyValuePair<string, string>>, IEnumerable, IEnumerator<KeyValuePair<string, string>>, IEnumerator, IDisposable // TypeDefIndex: 447
{
	// Fields
	private int <>1__state; // 0x10
	private KeyValuePair<string, string> <>2__current; // 0x18
	private int <>l__initialThreadId; // 0x28
	private string s; // 0x30
	public string <>3__s; // 0x38
	private string[] <>7__wrap1; // 0x40
	private int <>7__wrap2; // 0x48

	// Properties
	private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		bool bVar2;
		int length;
		System_String_array *pSVar3;
		System_String_array **ppSVar4;
		System_String_o *key;
		uint uVar5;
		System_String_o *pSVar6;
		System_Collections_Generic_KeyValuePair_object__object__o SStack_40;

		if (this.__1__state == 1) {
			this.__1__state = -1;
			goto LAB_02781f98;
		}
		if (this.__1__state == 0) {
			this.__1__state = -1;
			bVar2 = System_String.IsNullOrEmpty(this.s);
			if (!bVar2) {
				if (this.s != null) {
					pSVar3 = System_String.Split(this.s,0x3b,0);
					this.__7__wrap1 = pSVar3;
					func_0x026009b8(&this.__7__wrap1,pSVar3);
					uVar5 = 0;
					this.__7__wrap2 = 0;
					while( true ) {
						ppSVar4 = &this.__7__wrap1;
						pSVar3 = *ppSVar4;
						if (pSVar3 == null) break;
						uVar1 = (uint)pSVar3.Length;
						if ((int)uVar1 <= (int)uVar5) {
							*ppSVar4 = 0x0;
							func_0x026009b8(ppSVar4,0);
							return false;
						}
						pSVar6 = pSVar3[(int)uVar5];
						if (pSVar6 == null) break;
						length = System_String.IndexOf(pSVar6,0x3d);
						if (0 < length) {
							key = System_String.Substring(pSVar6,0,length);
							pSVar6 = System_String.Substring(pSVar6,length + 1);
							SStack_40.key = 0x0;
							SStack_40.value = 0x0;
							System_Collections_Generic_KeyValuePair<object,_object>.ctor(&SStack_40,key,pSVar6,  Method_System_Collections_Generic_KeyValuePair<string,_string>__ctor__);
							(this.__2__current).value = SStack_40.value;
							(this.__2__current).key = SStack_40.key;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
		LAB_02781f98:
						uVar5 = this.__7__wrap2 + 1;
						this.__7__wrap2 = uVar5;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	[DebuggerHidden]
	private KeyValuePair<string, string> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.String>>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Network_NetworkedPlayer_<DecodeCosmetics>d__96_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		System_String_o *pSStack_30;
		System_String_o *pSStack_28;

		pSStack_28 = (this.__2__current).value;
		pSStack_30 = (this.__2__current).key;
		pIVar1 =  func_0x02600b74(System_Collections_Generic_KeyValuePair<string,_string>_TypeInfo, &pSStack_30);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<KeyValuePair<string, string>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.String>>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Network_NetworkedPlayer__DecodeCosmetics_d__96_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Network_NetworkedPlayer_<DecodeCosmetics>d__96_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.s = this.__3__s;
		func_0x026009b8();
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		Wardraft_Network_NetworkedPlayer__DecodeCosmetics_d__96_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02600c80(Wardraft_Network_NetworkedPlayer_<DecodeCosmetics>d__96_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.s = this.__3__s;
		func_0x026009b8();
		return __this_00;
	}
}

// Namespace: Wardraft.Network
[NetworkBehaviourWeaved(282)]
public class NetworkedPlayer : NetworkBehaviour // TypeDefIndex: 448
{
	// Fields
	[Header("Objects")]
	public Transform Head; // 0x68
	public Transform Body; // 0x70
	public Transform LeftHand; // 0x78
	public Transform RightHand; // 0x80
	[Tooltip("The objects that will get the colour of the player applied to them")]
	public List<MeshRenderer> ColourObjects; // 0x88
	[Space]
	[Tooltip("Feel free to add as many slots as you feel necessary")]
	public List<NetworkedPlayer.CosmeticSlot> CosmeticSlots; // 0x90
	[Header("Other")]
	public bool HideLocalPlayer; // 0x98
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("NetName", 0, 33)]
	[WeaverGenerated]
	private NetworkString<_32> _NetName; // 0x9C
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("NetColour", 33, 4)]
	[WeaverGenerated]
	private Color _NetColour; // 0x120
	[WeaverGenerated]
	[DefaultForProperty("NetCosmetics", 37, 129)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	private NetworkString<_128> _NetCosmetics; // 0x130
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("NetParty", 166, 17)]
	[WeaverGenerated]
	private NetworkString<_16> _NetParty; // 0x334
	[DefaultForProperty("NetUid", 183, 33)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_32> _NetUid; // 0x378
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[DefaultForProperty("NetPfId", 216, 33)]
	[WeaverGenerated]
	private NetworkString<_32> _NetPfId; // 0x3FC
	[DefaultForProperty("NetMetaId", 249, 33)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_32> _NetMetaId; // 0x480
	private string writtenPf; // 0x508
	private string cachedCode; // 0x510
	private string writtenCode; // 0x518
	[CompilerGenerated]
	private int <Actor>k__BackingField; // 0x520
	private static readonly Dictionary<int, NetworkedPlayer> byActor; // 0x0
	private PlayerPoseSync poseSync; // 0x528
	private string writtenParty; // 0x530
	private string writtenUid; // 0x538
	private int writtenTeleports; // 0x540
	private CombatNetwork hookedCombat; // 0x548
	private NetworkBehaviour.ChangeDetector changes; // 0x550
	[CompilerGenerated]
	private bool <Duplicate>k__BackingField; // 0x558
	public static bool LegacyPoseCopy; // 0x8

	// Properties
	[Capacity(32)]
	[NetworkedWeaved(0, 33)]
	[Networked]
	private NetworkString<_32> NetName { get; set; }
	[Networked]
	[NetworkedWeaved(33, 4)]
	private Color NetColour { get; set; }
	[Capacity(128)]
	[NetworkedWeaved(37, 129)]
	[Networked]
	private NetworkString<_128> NetCosmetics { get; set; }
	[Capacity(16)]
	[Networked]
	[NetworkedWeaved(166, 17)]
	private NetworkString<_16> NetParty { get; set; }
	public string PartyCode { get; }
	[Networked]
	[NetworkedWeaved(183, 33)]
	[Capacity(32)]
	private NetworkString<_32> NetUid { get; set; }
	public string Uid { get; }
	[NetworkedWeaved(216, 33)]
	[Networked]
	[Capacity(32)]
	private NetworkString<_32> NetPfId { get; set; }
	[Networked]
	[Capacity(32)]
	[NetworkedWeaved(249, 33)]
	private NetworkString<_32> NetMetaId { get; set; }
	public string PlayFabId { get; }
	public string PhotonUserId { get; }
	public string VerifiedPlayFabId { get; }
	public string MetaId { get; }
	public string CosmeticsCode { get; }
	public int Actor { get; set; }
	public bool IsLocal { get; }
	public string NickName { get; }
	public static IEnumerable<NetworkedPlayer> All { get; }
	public int HeadTeleportKey { get; }
	public bool Duplicate { get; set; }

	// Methods

	private NetworkString<_32> get_NetName()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetName. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetName__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetName(NetworkString<_32> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr,value,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetName. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetName__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private Color get_NetColour()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			return *(this.Ptr + 0x21);
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetColour. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetColour__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetColour(Color value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;
		int *piVar2;

		piVar2 = this.Ptr;
		if (piVar2 != (int *)0x0) {
			piVar2[0x21] = (int)value.r;
			piVar2[0x22] = (int)value.g;
			piVar2[0x23] = (int)value.b;
			piVar2[0x24] = (int)value.a;
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetColour. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetColour__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private NetworkString<_128> get_NetCosmetics()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0x25,0x204);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetCosmetics. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetCosmetics__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetCosmetics(NetworkString<_128> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0x25,value,0x204);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetCosmetics. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetCosmetics__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private NetworkString<_16> get_NetParty()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0xa6,0x44);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetParty. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetParty__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetParty(NetworkString<_16> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0xa6,value,0x44);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetParty. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetParty__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public string get_PartyCode()
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__16__o FStack_90;
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		FStack_90._data._data14 = 0;
		FStack_90._data._data8 = 0;
		FStack_90._data._data9 = 0;
		FStack_90._data._data6 = 0;
		FStack_90._data._data7 = 0;
		FStack_90._data._data12 = 0;
		FStack_90._data._data13 = 0;
		FStack_90._data._data10 = 0;
		FStack_90._data._data11 = 0;
		FStack_90._data._data0 = 0;
		FStack_90._data._data1 = 0;
		FStack_90._length = 0;
		FStack_90._data.Data.FixedElementField = 0;
		FStack_90._data._data4 = 0;
		FStack_90._data._data5 = 0;
		FStack_90._data._data2 = 0;
		FStack_90._data._data3 = 0;
		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277db40:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277db40;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetParty(&FStack_90,this,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_16>.ToString(&FStack_90, Method_Fusion_NetworkString<_16>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	private NetworkString<_32> get_NetUid()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0xb7,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetUid. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetUid__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetUid(NetworkString<_32> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0xb7,value,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetUid. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetUid__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public string get_Uid()
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277dd70:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277dd70;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetUid(&FStack_d0,this,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	private NetworkString<_32> get_NetPfId()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0xd8,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetPfId. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetPfId__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetPfId(NetworkString<_32> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0xd8,value,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetPfId. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetPfId__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private NetworkString<_32> get_NetMetaId()
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			memcpy(__return_storage_ptr__,this.Ptr + 0xf9,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetMetaId. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_get_NetMetaId__);
		FUN_02600b5c(__this_00,uVar1);
	}

	private void set_NetMetaId(NetworkString<_32> value)
	{
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		undefined8 uVar1;

		if (this.Ptr != (int *)0x0) {
			func_0x05699b30(this.Ptr + 0xf9,value,0x84);
			return;
		}
		func_0x02600a20(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02600c80();
		message = func_0x02600a20(&"Error when accessing NetworkedPlayer.NetMetaId. Networked properties can only be accessed when Spawned() has been called.");
		System_InvalidOperationException.ctor(__this_00,message);
		uVar1 = func_0x02600a20(&Method_Wardraft_Network_NetworkedPlayer_set_NetMetaId__);
		FUN_02600b5c(__this_00,uVar1);
	}

	public string get_PlayFabId()
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277d274:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277d274;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetPfId(&FStack_d0,this,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	public string get_PhotonUserId()
	{
		bool bVar1;
		Fusion_PlayerRef_o player;
		ulong uVar2;
		System_String_o *pSVar3;
		Fusion_Simulation_o *pFVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		Fusion_NetworkObject_o *pFVar6;
		Fusion_NetworkRunner_o *pFVar7;

		pFVar6 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar6,null);
		pSVar3 = "";
		if (!bVar1) {
			pFVar6 = this._object;
			if (pFVar6 == null) {
		LAB_0277d074:
				ThrowNullReferenceException();
			}
			pFVar7 = pFVar6._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(pFVar7);
			pSVar3 = "";
			if (bVar1) {
				if (pFVar6._runner == null) goto LAB_0277d074;
				uVar2 = func_0x026bdfb8(pFVar6._runner,pFVar6,0);
				pSVar3 = "";
				if ((uVar2 & 1) != 0) {
					pFVar7 = this._runner;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pFVar7,null);
					pSVar3 = "";
					if (!bVar1) {
						pFVar6 = this._object;
						pFVar7 = this._runner;
						if (pFVar6.Ptr == (int *)0x0) {
							if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							player = Fusion_PlayerRef.get_None();
						}
						else {
							pFVar4 = pFVar6._runner._simulation;
							player.Raw = func_0x02763e74(pFVar4,pFVar6.Ptr[8],0);
						}
						pSVar5 = Fusion_NetworkRunner.GetPlayerUserId(pFVar7,player);
						pSVar3 = "";
						if (pSVar5 != null) {
							pSVar3 = pSVar5;
						}
					}
				}
			}
		}
		return pSVar3;
	}

	public string get_VerifiedPlayFabId()
	{
		bool bVar1;
		System_String_o *value;
		MethodInfo *method_00;

		value = Wardraft_Network_NetworkedPlayer.get_PhotonUserId(this,method);
		bVar1 = System_String.IsNullOrEmpty(value);
		if (((bVar1) || (bVar1 = System_String.op_Inequality(value,"wardraft-hub"), !bVar1)) || (bVar1 = Wardraft_Player_PlayerKeys.IsPlayFabId(value,method_00), !bVar1)) {
			value = "";
		}
		return value;
	}

	public string get_MetaId()
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277e084:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277e084;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetMetaId(&FStack_d0,this,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void InstallReportHooks()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_int__string__o **ppSVar4;
		System_Func_int__string__o *pSVar5;
		Wardraft_Network_NetworkedPlayer___c_o *pWVar6;

		if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Network_NetworkedPlayer_<>c.__9__48_0;
		if (pSVar5 == null) {
			if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Network_NetworkedPlayer_<>c.__9;
			pSVar5 = func_0x02600c80(System_Func<int,_string>_TypeInfo);
			System_Func<int,_object>.ctor(pSVar5,pWVar6, (longlong)Method_Wardraft_Network_NetworkedPlayer_<>c_<InstallReportHooks>b__48_0__, 0x0);
			ppSVar4 = &Wardraft_Network_NetworkedPlayer_<>c.__9__48_0;
			*ppSVar4 = pSVar5;
		}
		else {
			ppSVar4 = &Wardraft_Backend_PlayerReports.PlayFabIdOfActor;
			*ppSVar4 = pSVar5;
			func_0x026009b8(ppSVar4,pSVar5);
			if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_Network_NetworkedPlayer_<>c.__9__48_1;
			if (pSVar5 == null) {
				if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar6 = Wardraft_Network_NetworkedPlayer_<>c.__9;
				pSVar5 = func_0x02600c80(System_Func<int,_string>_TypeInfo);
				System_Func<int,_object>.ctor(pSVar5,pWVar6, (longlong)Method_Wardraft_Network_NetworkedPlayer_<>c_<InstallReportHooks>b__48_1__,null);
				ppSVar4 = &Wardraft_Network_NetworkedPlayer_<>c.__9__48_1;
				*ppSVar4 = pSVar5;
			}
			else {
				Wardraft_Backend_PlayerReports.MetaIdOfActor = pSVar5;
				func_0x026009b8(Wardraft_Backend_PlayerReports_TypeInfo.static_fields,pSVar5);
				if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 = Wardraft_Network_NetworkedPlayer_<>c.__9__48_2;
				if (pSVar5 == null) {
					if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Network_NetworkedPlayer_<>c.__9;
					pSVar5 = func_0x02600c80(System_Func<int,_string>_TypeInfo);
					System_Func<int,_object>.ctor(pSVar5,pWVar6, (longlong) Method_Wardraft_Network_NetworkedPlayer_<>c_<InstallReportHooks>b__48_2__, 0x0);
					ppSVar4 = &Wardraft_Network_NetworkedPlayer_<>c.__9__48_2;
					*ppSVar4 = pSVar5;
				}
				else {
					ppSVar4 = &Wardraft_Backend_PlayerReports.NameOfActor;
					*ppSVar4 = pSVar5;
					func_0x026009b8(ppSVar4,pSVar5);
					if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Network_NetworkedPlayer_<>c.__9__48_3;
					if (pSVar5 == null) {
						if ((Wardraft_Network_NetworkedPlayer_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Network_NetworkedPlayer_<>c.__9;
						pSVar5 = func_0x02600c80(System_Func<int,_string>_TypeInfo);
						System_Func<int,_object>.ctor(pSVar5,pWVar6, (longlong) Method_Wardraft_Network_NetworkedPlayer_<>c_<InstallReportHooks>b__48_3__, 0x0);
						ppSVar4 = &Wardraft_Network_NetworkedPlayer_<>c.__9__48_3;
						*ppSVar4 = pSVar5;
					}
					else {
						ppSVar4 = &Wardraft_Cosmetics_CosmeticHooks.CodeOfActor;
						*ppSVar4 = pSVar5;
					}
				}
			}
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public string get_CosmeticsCode()
	{
		bool bVar1;
		ulong uVar2;
		MethodInfo *extraout_x1;
		Fusion_NetworkObject_o *pFVar3;
		Fusion_NetworkRunner_o *exists;
		uint *puVar4;

		pFVar3 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
		if (bVar1) {
			pFVar3 = this._object;
			if (pFVar3 == null) {
		LAB_0277e468:
				ThrowNullReferenceException();
			}
			exists = pFVar3._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			puVar4 = (uint *)&"";
			if (bVar1) {
				if (pFVar3._runner == null) goto LAB_0277e468;
				uVar2 = func_0x026bdfb8(pFVar3._runner,pFVar3,0);
				puVar4 = &(this._NetMetaId)._data._data29;
				if ((uVar2 & 1) == 0) {
					puVar4 = (uint *)&"";
				}
			}
		}
		else {
			puVar4 = (uint *)&"";
		}
		return *(System_String_o **)puVar4;
	}

	private void WriteCosmetics()
	{
		long lVar1;
		bool bVar2;
		System_String_o *b;
		System_String_o *a;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		Fusion_NetworkString__128__o FStack_858;
		undefined1 auStack_650 [520];
		undefined1 auStack_448 [520];
		Fusion_NetworkString__128__o FStack_240;
		long lStack_38;

		lVar1 = tpidr_el0;
		lStack_38 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_240,0,0x204);
		if ((Wardraft_Cosmetics_CosmeticCode_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		b = Wardraft_Cosmetics_CosmeticCode.LocalCached();
		if (b != *(System_String_o **)&(this._NetMetaId)._data._data31) {
			*(System_String_o **)&(this._NetMetaId)._data._data31 = b;
			func_0x026009b8(&(this._NetMetaId)._data._data31,b);
			Wardraft_Network_NetworkedPlayer.get_NetCosmetics(&FStack_240,this,method_00);
			a = Fusion_NetworkString<_128>.ToString(&FStack_240,Method_Fusion_NetworkString<_128>_ToString__);
			bVar2 = System_String.op_Inequality(a,b);
			pMVar3 = extraout_x1;
			if (bVar2) {
				if (0x78 < b._stringLength) {
					b = System_String.Substring(b,0,0x78);
				}
				Fusion_NetworkString<_128>.op_Implicit(b,Method_Fusion_NetworkString<_128>_op_Implicit__);
				func_0x05699ae0(auStack_448,auStack_650,0x204);
				pMVar3 = 0x204;
				func_0x05699ae0(&FStack_858,auStack_448);
				Wardraft_Network_NetworkedPlayer.set_NetCosmetics(this,&FStack_858,pMVar3);
				pMVar3 = extraout_x1_00;
			}
			Wardraft_Network_NetworkedPlayer.ApplyCosmeticCode(this,pMVar3);
		}
		if (*(long *)(lVar1 + 0x28) == lStack_38) {
			return;
		}
		FUN_05699c00();
	}

	private void ApplyCosmeticCode()
	{
		long lVar1;
		bool bVar2;
		byte bVar3;
		System_String_o *code;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_GameObject_o *model;
		Wardraft_Cosmetics_CosmeticWearer_o *__this_00;
		MethodInfo *method_00;
		Fusion_NetworkObject_o *pFVar5;
		Fusion_NetworkString__128__o FStack_240;
		long lStack_38;

		lVar1 = tpidr_el0;
		lStack_38 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_240,0,0x204);
		Wardraft_Network_NetworkedPlayer.get_NetCosmetics(&FStack_240,this,method_00);
		code = Fusion_NetworkString<_128>.ToString(&FStack_240,Method_Fusion_NetworkString<_128>_ToString__);
		*(System_String_o **)&(this._NetMetaId)._data._data29 = code;
		func_0x026009b8(&(this._NetMetaId)._data._data29,code);
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			pUVar4 = UnityEngine_Transform.Find(pUVar4,"PlayerModel");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
			if (bVar2) {
		LAB_0277e734:
				if (*(long *)(lVar1 + 0x28) == lStack_38) {
					return;
				}
				FUN_05699c00();
			}
			if (pUVar4 != null) {
				model = UnityEngine_Component.get_gameObject(pUVar4);
				pFVar5 = this._object;
				if ((pFVar5 == null) || (((byte)pFVar5.RuntimeFlags >> 1 & 1) != 0))
				{
					bVar3 = 0;
				}
				else {
					bVar3 = func_0x02763d4c(pFVar5,0);
				}
				__this_00 = Wardraft_Cosmetics_CosmeticWearer.On(model,false,(bool)(bVar3 & 1));
				if (__this_00 != null) {
					Wardraft_Cosmetics_CosmeticWearer.Apply(__this_00,code);
					goto LAB_0277e734;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string UidOfActor(int actor)
	{
		Wardraft_Network_NetworkedPlayer_o *x;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *this;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_NetworkedPlayer_o *pWStack_18;

		pWStack_18 = 0x0;
		pSVar2 = "";
		if (0 < actor) {
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo,method);
			}
			this = Wardraft_Network_NetworkedPlayer.byActor;
			if (this == null) {
		LAB_0277e858:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this,actor, (Il2CppObject **)&pWStack_18,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_TryGetValue__);
			x = pWStack_18;
			pSVar2 = "";
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				pSVar2 = "";
				if (bVar1) {
					if (pWStack_18 == null) goto LAB_0277e858;
					pSVar2 = Wardraft_Network_NetworkedPlayer.get_Uid(pWStack_18,method_00);
				}
			}
		}
		return pSVar2;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void HookAchievements()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_int__string__o *this;
		System_Func_int__string__o **ppSVar4;

		this = func_0x02600c80(System_Func<int,_string>_TypeInfo);
		System_Func<int,_object>.ctor(this,0x0, (longlong)Method_Wardraft_Network_NetworkedPlayer_UidOfActor__, 0x0);
		if ((Wardraft_Match_AchievementRecorder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_Match_AchievementRecorder.UidOfActor;
		*ppSVar4 = this;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public static int ActorOfUid(string uid)
	{
		Il2CppObject *this;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *__this_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_String_o *a;
		MethodInfo *method_00;
		int iVar2;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_68;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_50;

		SStack_50._dictionary = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._currentValue = 0x0;
		bVar1 = System_String.IsNullOrEmpty(uid);
		if (bVar1) {
		LAB_0277ea98:
			iVar2 = 0;
		}
		else {
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Network_NetworkedPlayer.byActor;
			System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_68,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedPlayer>_GetEnumerator__);
			SStack_50._index = SStack_68._index;
			SStack_50._version = SStack_68._version;
			SStack_50._dictionary = SStack_68._dictionary;
			SStack_50._currentValue = SStack_68._currentValue;
			do {
				do {
					do {
						bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedPlayer>_MoveNext__);
						this = SStack_50._currentValue;
						if (!bVar1) {
							System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedPlayer>_Dispose__);
							goto LAB_0277ea98;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(this,null);
					} while (!bVar1);
				} while (*(int *)((long)this + 0x520) < 1);
				a = Wardraft_Network_NetworkedPlayer.get_Uid(this,method_00);
				bVar1 = System_String.op_Equality(a,uid);
			} while (!bVar1);
			iVar2 = *(int *)((long)this + 0x520);
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_50,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedPlayer>_Dispose__);
		}
		return iVar2;
	}

	[CompilerGenerated]
	public int get_Actor()
	{
		return *(int *)&this.writtenPf;
	}

	[CompilerGenerated]
	private void set_Actor(int value)
	{
		*(int *)&this.writtenPf = value;
		return;
	}

	public bool get_IsLocal()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		undefined4 uVar4;
		ulong uVar5;
		MethodInfo *extraout_x1;
		Fusion_Simulation_o *pFVar6;
		Fusion_NetworkObject_o *pFVar7;
		Fusion_NetworkRunner_o *pFVar8;
		long lStack_38;
		int iVar9;

		pFVar7 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar7,null);
		if (!bVar2) {
			return false;
		}
		pFVar7 = this._object;
		if (pFVar7 != null) {
			pFVar8 = pFVar7._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(pFVar8);
			if (!bVar2) {
				return false;
			}
			if (pFVar7._runner != null) {
				uVar5 = func_0x026bdfb8(pFVar7._runner,pFVar7,0);
				if ((uVar5 & 1) == 0) {
					return false;
				}
				pFVar7 = this._object;
				if (pFVar7 != null) {
					if (pFVar7.Ptr != (int *)0x0) {
						pFVar8 = pFVar7._runner;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Implicit(pFVar8);
						if (bVar2) {
							if (pFVar7._runner == null) {
		code_r0x02763e70:
								ThrowNullReferenceException();
							}
							pFVar6 = pFVar7._runner._simulation;
							if (pFVar6 != null) {
								if (pFVar6._config == null) goto code_r0x02763e70;
								if ((pFVar6._config.TickRateSelection).ClientSendIndex != 1) {
									iVar9 = pFVar7.Ptr[8];
									iVar3 = (*(pFVar6.klass.vtable)._22_unknown.methodPtr) (pFVar6,(pFVar6.klass.vtable)._22_unknown.method);
									lStack_38 = 0;
									if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (iVar9 == iVar3) {
										return true;
									}
									if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (iVar9 == 0) {
										uVar5 = FUN_02da4130(pFVar6,&stack0xffffffffffffffd8,0);
										if ((uVar5 & 1) != 0) {
											iVar9 = 0;
											uVar1 = (Fusion_PlayerRef_TypeInfo._2).cctor_finished;
		joined_r0x027640a4:
											if (uVar1 == 0) {
												func_0x02600b6c();
											}
											return iVar9 == iVar3;
										}
									}
									else {
										if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (iVar9 == -1) {
											if ((Fusion_NetworkId_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											uVar4 = FUN_02d76430(0);
											uVar5 = FUN_02db6bd8(pFVar6,uVar4,&lStack_38,0);
											if ((uVar5 & 1) != 0) {
												uVar1 = (Fusion_PlayerRef_TypeInfo._2).cctor_finished;
												iVar9 = *(int *)(*(long *)(lStack_38 + 0xe8) + 0xa0);
												goto joined_r0x027640a4;
											}
										}
									}
									return false;
								}
								if ((byte)Fusion_Simulation_Server_TypeInfo[0x130] <= (pFVar6.klass._2).naturalAligment) {
									return (pFVar6.klass._2).typeHierarchy [(ulong)(byte)Fusion_Simulation_Server_TypeInfo[0x130] - 1] == Fusion_Simulation_Server_TypeInfo;
								}
							}
						}
					}
					return false;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public string get_NickName()
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277d3d4:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277d3d4;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_d0,this,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	public static NetworkedPlayer Find(int actor)
	{
		Wardraft_Network_NetworkedPlayer_o *x;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *this;
		MethodInfo *extraout_x1;
		Wardraft_Network_NetworkedPlayer_o *pWStack_18;

		pWStack_18 = 0x0;
		if (0 < actor) {
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo,method);
			}
			this = Wardraft_Network_NetworkedPlayer.byActor;
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this,actor, (Il2CppObject **)&pWStack_18,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_TryGetValue__);
			x = pWStack_18;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					return pWStack_18;
				}
				return 0x0;
			}
		}
		return 0x0;
	}

	public static IEnumerable<NetworkedPlayer> get_All()
	{
		MethodInfo *pMVar1;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *pSVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar3;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar1 = Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_get_Values__;
		pSVar2 = Wardraft_Network_NetworkedPlayer.byActor;
		if (pSVar2 != null) {
			pSVar3 = pSVar2._values;
			if (pSVar3 == null) {
				if ((*(byte *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_get_Values__ + 0x20) + 0xc0) + 0xe0) + 0x135) & 1) == 0) {
					func_0x025e34b4();
				}
				pSVar3 =  func_0x02600c80();
				FUN_03c2efc8(pSVar3,pSVar2,*(undefined8 *)(*(long *)(*(long *)(pMVar1 + 0x20) + 0xc0) + 0xe8));
				pSVar2._values = pSVar3;
				func_0x026009b8(&pSVar2._values,pSVar3);
				pSVar3 = pSVar2._values;
			}
			return pSVar3;
		}
		ThrowNullReferenceException();
	}

	public int get_HeadTeleportKey()
	{
		bool bVar1;
		ulong uVar2;
		System_InvalidOperationException_o *__this_00;
		undefined8 uVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_PlayerPoseSync_o *__this_01;
		Fusion_NetworkObject_o *pFVar4;
		System_String_o *pSVar5;
		Fusion_NetworkRunner_o *exists;

		pFVar4 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
		if (!bVar1) {
			pFVar4 = this._object;
			if (pFVar4 == null) {
		LAB_0277cebc:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (bVar1) {
				if (pFVar4._runner == null) goto LAB_0277cebc;
				uVar2 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				if ((uVar2 & 1) != 0) {
					pSVar5 = this.cachedCode;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(pSVar5,null);
					if (!bVar1) {
						__this_01 = this.cachedCode;
						if (__this_01 == null) goto LAB_0277cebc;
						bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_01,method_00);
						if (bVar1) {
							if (__this_01.Ptr != (int *)0x0) {
								return __this_01.Ptr[0xc];
							}
							func_0x02600a20(&System_InvalidOperationException_TypeInfo);
							__this_00 = func_0x02600c80();
							pSVar5 = func_0x02600a20(&"Error when accessing PlayerPoseSync.TeleportKey. Networked properties can only be accessed when Spawned() has been called.");
							System_InvalidOperationException.ctor(__this_00,pSVar5);
							uVar3 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_get_TeleportKey__);
							FUN_02600b5c(__this_00,uVar3);
						}
					}
				}
			}
		}
		return 0;
	}

	public bool TryReceivedHead(out Vector3 head)
	{
		float fVar1;
		bool bVar2;
		ulong uVar3;
		Wardraft_Network_PlayerPoseSync_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Vector3_o *extraout_x1;
		UnityEngine_Vector3_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Fusion_NetworkObject_o *pFVar5;
		System_String_o *x;
		Fusion_NetworkRunner_o *exists;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar8;

		pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar1 = (pUVar4.zeroVector).y;
		fVar6 = (pUVar4.zeroVector).z;
		head.x = (pUVar4.zeroVector).x;
		head.y = fVar1;
		head.z = fVar6;
		pFVar5 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pFVar5,null);
		if (!bVar2) {
			pFVar5 = this._object;
			if (pFVar5 == null) {
		LAB_0277edcc:
				ThrowNullReferenceException();
			}
			exists = pFVar5._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			if (bVar2) {
				if (pFVar5._runner == null) goto LAB_0277edcc;
				uVar3 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
				if ((uVar3 & 1) != 0) {
					x = this.cachedCode;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						__this_00 = this.cachedCode;
						if (__this_00 != null) {
							method_00 = head;
							pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar1 = (pUVar4.zeroVector).y;
							fVar6 = (pUVar4.zeroVector).z;
							head.x = (pUVar4.zeroVector).x;
							head.y = fVar1;
							head.z = fVar6;
							bVar2 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_00,method_00);
							if ((bVar2) && (WVar8 = Wardraft_Network_PlayerPoseSync.get_HeadPose(__this_00,method_01), WVar8._8_8_ >> 0x20 != 0)) {
								__this_01 = UnityEngine_Component.get_transform(__this_00);
								UVar7 = UnityEngine_Transform.TransformPoint(__this_01,(float)WVar8.x * 0.00048828125, (float)WVar8.y * 0.00048828125,(float)WVar8.z * 0.00048828125);
								bVar2 = true;
								head.x = UVar7.x;
								head.y = UVar7.y;
								head.z = UVar7.z;
							}
							else {
								bVar2 = false;
							}
							return bVar2;
						}
						goto LAB_0277edcc;
					}
				}
			}
		}
		return false;
	}

	public override void Spawned()
	{
		bool bVar1;
		int iVar2;
		Fusion_Simulation_o *pFVar3;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *__this_00;
		System_String_o *pSVar4;
		Wardraft_Network_PlayerPoseSync_o *__this_01;
		Fusion_NetworkBehaviour_ChangeDetector_o *pFVar5;
		UnityEngine_GameObject_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkObject_o *pFVar8;
		undefined1 auVar9 [16];
		Fusion_PlayerRef_o aFStack_38 [2];

		aFStack_38[0].Raw = 0;
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		pFVar8 = this._object;
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_Network_FusionSession.OwnerActorStatic(pFVar8);
		}
		else {
			if (pFVar8 == null) goto LAB_0277f270;
			if (pFVar8.Ptr == (int *)0x0) {
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				aFStack_38[0] = Fusion_PlayerRef.get_None();
			}
			else {
				if ((pFVar8._runner == null) || (pFVar3 = pFVar8._runner._simulation, pFVar3 == null)) goto LAB_0277f270;
				aFStack_38[0].Raw = func_0x02763e74(pFVar3,pFVar8.Ptr[8],0);
			}
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
			}
			iVar2 = Fusion_PlayerRef.get_PlayerId(aFStack_38);
			if (iVar2 < 2) {
				iVar2 = 1;
			}
		}
		*(int *)&this.writtenPf = iVar2;
		bVar1 = OculusVisualizerComponent.RegisterReplicatedRig(this);
		*(byte *)&this.writtenTeleports = ~bVar1 & 1;
		if ((~bVar1 & 1U) == 0) {
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Network_NetworkedPlayer.byActor;
			if (__this_00 == null) goto LAB_0277f270;
			System_Collections_Generic_Dictionary<int,_object>.set_Item(__this_00, *(int *)&this.writtenPf,this,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_set_Item__);
		}
		pSVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerPoseSync>__);
		this.cachedCode = pSVar4;
		func_0x026009b8(&this.cachedCode,pSVar4);
		pSVar4 = this.cachedCode;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar4,null);
		if (bVar1) {
			__this_01 = this.cachedCode;
			if (__this_01 == null) goto LAB_0277f270;
			Wardraft_Network_PlayerPoseSync.Bind(__this_01,this.Head,this.LeftHand,this.RightHand,in_x4);
		}
		pFVar5 = Fusion_NetworkBehaviour.GetChangeDetector(this,1,true);
		this.writtenUid = pFVar5;
		func_0x026009b8(&this.writtenUid);
		if ((char)this.writtenTeleports == '\0') {
			pFVar8 = this._object;
			pMVar7 = method_00;
			if ((pFVar8 != null) && (((byte)pFVar8.RuntimeFlags >> 1 & 1) == 0)) {
				auVar9 = func_0x02763d4c(pFVar8,0);
				pMVar7 = auVar9._8_8_;
				if ((auVar9._0_8_ & 1) != 0) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_01 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					pMVar7 = extraout_x1_03;
					if (bVar1) {
						if (x == null) goto LAB_0277f270;
						x.LocalPlayer = this;
						func_0x026009b8(&x.LocalPlayer,this);
						pMVar7 = extraout_x1_04;
					}
					if (this.HideLocalPlayer != false) {
						if ((this.Head == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.Head), pUVar6 == null)) {
		LAB_0277f270:
							ThrowNullReferenceException();
						}
						UnityEngine_GameObject.SetActive(pUVar6,false);
						if ((this.Body == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.Body), pUVar6 == null)) goto LAB_0277f270;
						UnityEngine_GameObject.SetActive(pUVar6,false);
						if ((this.RightHand == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.RightHand), pUVar6 == null)) goto LAB_0277f270;
						UnityEngine_GameObject.SetActive(pUVar6,false);
						if ((this.LeftHand == null) || (pUVar6 = UnityEngine_Component.get_gameObject(this.LeftHand), pUVar6 == null)) goto LAB_0277f270;
						method_01 = 0x0;
						UnityEngine_GameObject.SetActive(pUVar6,false);
						pMVar7 = extraout_x1_05;
					}
					Wardraft_Network_NetworkedPlayer.PushPlayerValues(this,pMVar7);
					Wardraft_Network_NetworkedPlayer.CopyLocalPose(this,true,method_01);
					pMVar7 = extraout_x1_06;
				}
			}
			Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(this,pMVar7);
		}
		else {
			Wardraft_Network_NetworkedPlayer.HideDuplicate(this,method_00);
		}
		return;
	}

	[CompilerGenerated]
	public bool get_Duplicate()
	{
		return (bool)(char)this.writtenTeleports;
	}

	[CompilerGenerated]
	private void set_Duplicate(bool value)
	{
		*(bool *)&this.writtenTeleports = value;
		return;
	}

	private void HideDuplicate()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;

		pUVar3 = this.Head;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.Head == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.Head), pUVar2 == null)) goto LAB_0277f49c;
			UnityEngine_GameObject.SetActive(pUVar2,false);
		}
		pUVar3 = this.Body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.Body == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.Body), pUVar2 == null)) goto LAB_0277f49c;
			UnityEngine_GameObject.SetActive(pUVar2,false);
		}
		pUVar3 = this.RightHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.RightHand == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.RightHand), pUVar2 == null)) goto LAB_0277f49c;
			UnityEngine_GameObject.SetActive(pUVar2,false);
		}
		pUVar3 = this.LeftHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			if ((this.LeftHand == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.LeftHand), pUVar2 == null)) goto LAB_0277f49c;
			UnityEngine_GameObject.SetActive(pUVar2,false);
		}
		pUVar3 = UnityEngine_Component.get_transform(this);
		if (pUVar3 != null) {
			pUVar3 = UnityEngine_Transform.Find(pUVar3,"PlayerModel");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) {
				return;
			}
			if ((pUVar3 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(pUVar3), pUVar2 != null)) {
				if (pcRam0000000005e1ae08 == (code *)0x0) {
					pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam0000000005e1ae08)(pUVar2,0);
				return;
			}
		}
		LAB_0277f49c:
		ThrowNullReferenceException();
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
		UnityEngine_Object_o *x;
		bool bVar1;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *pSVar2;
		Fusion_NetworkRunner_o *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_FusionSession_o *x_00;
		Wardraft_Network_NetworkedPlayer_o **ppWVar3;
		Wardraft_Network_NetworkedPlayer_o *x_01;
		UnityEngine_Object_o *pUStack_28;

		pUStack_28 = 0x0;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo,runner);
		}
		pSVar2 = Wardraft_Network_NetworkedPlayer.byActor;
		if (pSVar2 != null) {
			method_00 = &pUStack_28;
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar2, *(int *)&this.writtenPf,(Il2CppObject **)method_00,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_TryGetValue__);
			x = pUStack_28;
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = UnityEngine_Object.op_Equality(x,this);
				if (bVar1) {
					if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar2 = Wardraft_Network_NetworkedPlayer.byActor;
					if (pSVar2 == null) goto LAB_02780504;
					method_00 = Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_Remove__;
					System_Collections_Generic_Dictionary<int,_object>.Remove(pSVar2, *(int *)&this.writtenPf,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_Remove__);
				}
			}
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_PlayerNames.Bump();
			Wardraft_Network_NetworkedPlayer.Hook(this,0x0,method_00);
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (x_00 == null) goto LAB_02780504;
				ppWVar3 = &x_00.LocalPlayer;
				x_01 = *ppWVar3;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_01,this);
				if (bVar1) {
					*ppWVar3 = 0x0;
					func_0x026009b8(ppWVar3,0);
				}
			}
			return;
		}
		LAB_02780504:
		ThrowNullReferenceException();
	}

	public void PushPlayerValues()
	{
		long lVar1;
		bool bVar2;
		ulong uVar3;
		System_String_o *str;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		Fusion_NetworkObject_o *pFVar5;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *exists;
		Fusion_NetworkString__32__o FStack_158;
		undefined1 auStack_d0 [136];
		long lStack_48;

		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		pFVar5 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pFVar5,null);
		if (!bVar2) {
			pFVar5 = this._object;
			if (pFVar5 == null) {
		LAB_0277f6d0:
				ThrowNullReferenceException();
			}
			exists = pFVar5._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			if (bVar2) {
				if (pFVar5._runner == null) goto LAB_0277f6d0;
				uVar3 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
				if (((((uVar3 & 1) != 0) && (pFVar5 = this._object, pFVar5 != null)) && (((byte)pFVar5.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar5,0), (uVar3 & 1) != 0)) {
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Network_FusionSession._Main_k__BackingField;
					str = UnityEngine_PlayerPrefs.GetString("Username");
					Fusion_NetworkString<_32>.op_Implicit(str,Method_Fusion_NetworkString<_32>_op_Implicit__);
					pMVar4 = 0x84;
					func_0x05699ae0(&FStack_158,auStack_d0);
					Wardraft_Network_NetworkedPlayer.set_NetName(this,&FStack_158,pMVar4);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					pMVar4 = method_00;
					if (bVar2) {
						if (x == null) goto LAB_0277f6d0;
						Wardraft_Network_NetworkedPlayer.set_NetColour(this,x.Colour,method_00);
						*(undefined8 *)&(this._NetMetaId)._data._data31 = 0;
						func_0x026009b8(&(this._NetMetaId)._data._data31,0);
						Wardraft_Network_NetworkedPlayer.WriteCosmetics(this,method_01);
						pMVar4 = extraout_x1_00;
					}
					Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(this,pMVar4);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) == lStack_48) {
			return;
		}
		FUN_05699c00();
	}

	private void Update()
	{
		uint *puVar1;
		ushort uVar2;
		long lVar3;
		UnityEngine_Object_o *x;
		bool bVar4;
		int iVar5;
		ulong uVar6;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *pSVar7;
		VirtualInvokeData *pVVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Network_NetworkedPlayer_o *method_04;
		MethodInfo *pMVar9;
		System_String_o *pSVar10;
		Wardraft_Backend_IAccountService_c *pWVar11;
		int *piVar12;
		Fusion_NetworkObject_o *pFVar13;
		Wardraft_Network_FusionSession_o *x_00;
		System_String_o *pSVar14;
		Wardraft_Backend_IAccountService_o *pWVar15;
		Fusion_NetworkRunner_o *exists;
		UnityEngine_Object_o *pUStack_388;
		Fusion_NetworkString__32__o FStack_380;
		Fusion_NetworkString__32__o FStack_2f8;
		undefined1 auStack_270 [136];
		Fusion_NetworkString__32__o FStack_1e8;
		Fusion_NetworkString__16__o FStack_160;
		Fusion_NetworkString__32__o FStack_118;
		Fusion_NetworkString__16__o FStack_90;
		long lStack_48;

		lVar3 = tpidr_el0;
		lStack_48 = *(long *)(lVar3 + 0x28);
		pUStack_388 = 0x0;
		FStack_90._data._data14 = 0;
		FStack_90._data._data8 = 0;
		FStack_90._data._data9 = 0;
		FStack_90._data._data6 = 0;
		FStack_90._data._data7 = 0;
		FStack_90._data._data12 = 0;
		FStack_90._data._data13 = 0;
		FStack_90._data._data10 = 0;
		FStack_90._data._data11 = 0;
		FStack_90._data._data0 = 0;
		FStack_90._data._data1 = 0;
		FStack_90._length = 0;
		FStack_90._data.Data.FixedElementField = 0;
		FStack_90._data._data4 = 0;
		FStack_90._data._data5 = 0;
		FStack_90._data._data2 = 0;
		FStack_90._data._data3 = 0;
		func_0x05699bf0(&FStack_118,0,0x84);
		pFVar13 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(pFVar13,null);
		if (!bVar4) {
			pFVar13 = this._object;
			if (pFVar13 == null) {
		LAB_02780e70:
				ThrowNullReferenceException();
			}
			exists = pFVar13._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Implicit(exists);
			if (bVar4) {
				if (pFVar13._runner == null) goto LAB_02780e70;
				method_04 = 0x0;
				uVar6 = func_0x026bdfb8(pFVar13._runner,pFVar13);
				if ((uVar6 & 1) != 0) {
					if (*(int *)&this.writtenPf < 1) {
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						x_00 = Wardraft_Network_FusionSession._Main_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						method_04 = 0x0;
						bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
						if (bVar4) {
							pFVar13 = this._object;
							if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar5 = Wardraft_Network_FusionSession.OwnerActorStatic(pFVar13);
							if (0 < iVar5) {
								if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Network_NetworkedPlayer.byActor;
								if (pSVar7 == null) goto LAB_02780e70;
								bVar4 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar7,0, (Il2CppObject **)&pUStack_388,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_TryGetValue__);
								x = pUStack_388;
								if (bVar4) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(x,this);
									if (bVar4) {
										if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar7 = Wardraft_Network_NetworkedPlayer.byActor;
										if (pSVar7 == null) goto LAB_02780e70;
										System_Collections_Generic_Dictionary<int,_object>.Remove(pSVar7,0,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_Remove__);
									}
								}
								*(int *)&this.writtenPf = iVar5;
								bVar4 = OculusVisualizerComponent.RegisterReplicatedRig(this);
								if (!bVar4) {
									*(undefined1 *)&this.writtenTeleports = 1;
									Wardraft_Network_NetworkedPlayer.HideDuplicate(this,method_00);
									goto LAB_02780990;
								}
								if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar7 = Wardraft_Network_NetworkedPlayer.byActor;
								if (pSVar7 == null) goto LAB_02780e70;
								method_04 = this;
								System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar7,iVar5, this,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_set_Item__);
								if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Combat_PlayerNames.Bump();
							}
						}
					}
					if (((((char)this.writtenTeleports == '\0') && (pFVar13 = this._object, pFVar13 != null)) && (((byte)pFVar13.RuntimeFlags >> 1 & 1) == 0)) && (uVar6 = func_0x02763d4c(pFVar13,0), (uVar6 & 1) != 0)) {
						Wardraft_Network_NetworkedPlayer.CopyLocalPose(this,false,method_04);
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar5 = Wardraft_Player_LocomotionTeleport. _HeadTeleports_k__BackingField;
						if (iVar5 != *(int *)&this.poseSync) {
							*(int *)&this.poseSync = iVar5;
							pSVar14 = this.cachedCode;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_04 = 0x0;
							bVar4 = UnityEngine_Object.op_Inequality(pSVar14,null);
							if (bVar4) {
								if (this.cachedCode == null) goto LAB_02780e70;
								Wardraft_Network_PlayerPoseSync.Teleport(this.cachedCode,method_01);
							}
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_NetworkedPlayer.Hook(this,Wardraft_Combat_CombatNetwork. _Main_k__BackingField,method_04);
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar10 = Wardraft_CargoPlane_Destinations.PartyCode;
						pSVar14 = "";
						if (pSVar10 != null) {
							pSVar14 = pSVar10;
						}
						if (pSVar14 != this.writtenCode) {
							this.writtenCode = pSVar14;
							func_0x026009b8(&this.writtenCode,pSVar14);
							Wardraft_Network_NetworkedPlayer.get_NetParty(&FStack_1e8,this,method_02);
							func_0x05699ae0(&FStack_90,&FStack_1e8,0x44);
							pSVar10 = Fusion_NetworkString<_16>.ToString(&FStack_90, Method_Fusion_NetworkString<_16>_ToString__);
							bVar4 = System_String.op_Inequality(pSVar10,pSVar14);
							if (bVar4) {
								if (pSVar14 == null) goto LAB_02780e70;
								if (0x10 < pSVar14._stringLength) {
									pSVar14 = System_String.Substring(pSVar14,0,0x10);
								}
								Fusion_NetworkString<_16>.op_Implicit(pSVar14, Method_Fusion_NetworkString<_16>_op_Implicit__);
								func_0x05699ae0(&FStack_1e8,auStack_270,0x44);
								pMVar9 = 0x44;
								func_0x05699ae0(&FStack_160,&FStack_1e8);
								Wardraft_Network_NetworkedPlayer.set_NetParty(this,&FStack_160,pMVar9);
							}
						}
						pSVar14 = Wardraft_Player_PlayerIdentity.get_Uid();
						if (pSVar14 != *(System_String_o **)&this._Actor_k__BackingField) {
							*(System_String_o **)&this._Actor_k__BackingField = pSVar14;
							func_0x026009b8(&this._Actor_k__BackingField,pSVar14);
							Wardraft_Network_NetworkedPlayer.get_NetUid(&FStack_1e8,this,method_03);
							func_0x05699ae0(&FStack_118,&FStack_1e8,0x84);
							pSVar10 = Fusion_NetworkString<_32>.ToString(&FStack_118, Method_Fusion_NetworkString<_32>_ToString__);
							bVar4 = System_String.op_Inequality(pSVar10,pSVar14);
							if (bVar4) {
								if (pSVar14 == null) goto LAB_02780e70;
								if (0x20 < pSVar14._stringLength) {
									pSVar14 = System_String.Substring(pSVar14,0,0x20);
								}
								Fusion_NetworkString<_32>.op_Implicit(pSVar14, Method_Fusion_NetworkString<_32>_op_Implicit__);
								func_0x05699ae0(&FStack_1e8,auStack_270,0x84);
								pMVar9 = 0x84;
								func_0x05699ae0(&FStack_2f8,&FStack_1e8);
								Wardraft_Network_NetworkedPlayer.set_NetUid(this,&FStack_2f8,pMVar9);
							}
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar14 = "";
						if (Wardraft_Backend_BackendBoot._Account_k__BackingField != null) {
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar15 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
							if (pWVar15 == null) goto LAB_02780e70;
							pWVar11 = pWVar15.klass;
							uVar2._0_1_ = (pWVar11._2).rank;
							uVar2._1_1_ = (pWVar11._2).minimumAlignment;
							uVar6 = (ulong)uVar2;
							if (uVar6 != 0) {
								piVar12 = &((pWVar11._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
										pVVar8 = pWVar11.vtable + (*piVar12 + 2);
										goto LAB_02780dbc;
									}
									uVar6 = uVar6 - 1;
									piVar12 = piVar12 + 4;
								} while (uVar6 != 0);
							}
							pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Backend_IAccountService_TypeInfo,2);
		LAB_02780dbc:
							pSVar10 = (*pVVar8.methodPtr)(pWVar15,pVVar8.method);
							pSVar14 = "";
							if (pSVar10 != null) {
								pSVar14 = pSVar10;
							}
						}
						bVar4 = System_String.op_Inequality(pSVar14,*(System_String_o **)&(this._NetMetaId)._data._data27);
						pMVar9 = extraout_x1;
						if (bVar4) {
							puVar1 = &(this._NetMetaId)._data._data27;
							*(System_String_o **)puVar1 = pSVar14;
							func_0x026009b8(puVar1,pSVar14);
							if (pSVar14 == null) goto LAB_02780e70;
							if (0x20 < pSVar14._stringLength) {
								pSVar14 = System_String.Substring(pSVar14,0,0x20);
							}
							Fusion_NetworkString<_32>.op_Implicit(pSVar14,Method_Fusion_NetworkString<_32>_op_Implicit__);
							func_0x05699ae0(&FStack_1e8,auStack_270,0x84);
							pMVar9 = 0x84;
							func_0x05699ae0(&FStack_380,&FStack_1e8);
							Wardraft_Network_NetworkedPlayer.set_NetPfId(this,&FStack_380,pMVar9);
							pMVar9 = extraout_x1_00;
						}
						Wardraft_Network_NetworkedPlayer.WriteCosmetics(this,pMVar9);
					}
				}
			}
		}
		LAB_02780990:
		if (*(long *)(lVar3 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return;
	}

	public override void Render()
	{
		bool bVar1;
		MethodInfo *method_00;
		Fusion_NetworkBehaviour_ChangeDetector_Enumerable_o FStack_50;
		Fusion_NetworkBehaviourBuffer_o FStack_40;
		Fusion_NetworkBehaviourBuffer_o FStack_30;
		Fusion_NetworkBehaviour_ChangeDetector_Enumerator_o FStack_20;

		FStack_20 = (Fusion_NetworkBehaviour_ChangeDetector_Enumerator_o)ZEXT816(0);
		FStack_30._ptr = (int *)0x0;
		FStack_30._length = 0;
		FStack_30._tick.Raw = 0;
		FStack_40._ptr = (int *)0x0;
		FStack_40._length = 0;
		FStack_40._tick.Raw = 0;
		FStack_50 = (Fusion_NetworkBehaviour_ChangeDetector_Enumerable_o)ZEXT816(0);
		if (this.writtenUid != null) {
			FStack_50 = Fusion_NetworkBehaviour_ChangeDetector.DetectChanges(this.writtenUid, this,&FStack_30,&FStack_40,true);
			FStack_20 = Fusion_NetworkBehaviour_ChangeDetector_Enumerable.GetEnumerator(&FStack_50);
			bVar1 = Fusion_NetworkBehaviour_ChangeDetector_Enumerator.MoveNext(&FStack_20);
			if (bVar1) {
				Fusion_NetworkBehaviour_ChangeDetector_Enumerator.get_Current(&FStack_20);
				Wardraft_Network_NetworkedPlayer.RefreshPlayerValues(this,method_00);
			}
		}
		return;
	}

	private void CopyLocalPose(bool force = False)
	{
		bool bVar1;
		Wardraft_Network_PlayerPoseSync_o *__this_00;
		Fusion_NetworkObject_o *pFVar2;
		ulong uVar3;
		System_InvalidOperationException_o *__this_01;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		System_String_o *pSVar6;
		Wardraft_Network_FusionSession_o *x;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *src;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar8;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar9;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (x == null) {
		LAB_0277f884:
				ThrowNullReferenceException();
			}
			pUVar7 = x.Head;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar7,null);
			if (!bVar1) {
				pUVar7 = this.Head;
				src = x.Head;
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_NetworkedPlayer.CopyPose(pUVar7,src,force,in_x3);
				Wardraft_Network_NetworkedPlayer.CopyPose(this.RightHand,x.RightHand,force,in_x3);
				Wardraft_Network_NetworkedPlayer.CopyPose(this.LeftHand,x.LeftHand,force,in_x3);
				pSVar6 = this.cachedCode;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pSVar6,null);
				if (bVar1) {
					__this_00 = this.cachedCode;
					if (__this_00 != null) {
						pMVar5 = extraout_x1;
						bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_00,pMVar5);
						if ((((bVar1) && (pFVar2 = __this_00._object, pFVar2 != null)) && (((byte)pFVar2.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar2,0), (uVar3 & 1) != 0)) {
							pUVar7 = __this_00.head;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar5 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (bVar1) {
								WVar8 = Wardraft_Network_PlayerPoseSync.get_HeadPose(__this_00,method_00);
								WVar9 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.head,pMVar5);
								if (((WVar8.x != WVar9.x) || (WVar8.y != WVar9.y)) || ((WVar8.z != WVar9.z || (WVar8.rot != WVar9.rot)))) {
									Wardraft_Network_PlayerPoseSync.set_HeadPose(__this_00,WVar9,in_x3);
								}
							}
							pUVar7 = __this_00.left;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar5 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (bVar1) {
								WVar8 = Wardraft_Network_PlayerPoseSync.get_LeftPose(__this_00,method_01);
								WVar9 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.left,pMVar5);
								if (((WVar8.x != WVar9.x) || (WVar8.y != WVar9.y)) || ((WVar8.z != WVar9.z || (WVar8.rot != WVar9.rot)))) {
									Wardraft_Network_PlayerPoseSync.set_LeftPose(__this_00,WVar9,in_x3);
								}
							}
							pUVar7 = __this_00.right;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pMVar5 = 0x0;
							bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (bVar1) {
								WVar8 = Wardraft_Network_PlayerPoseSync.get_RightPose(__this_00,method_02);
								WVar9 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.right,pMVar5);
								if ((((WVar8.x != WVar9.x) || (WVar8.y != WVar9.y)) || (WVar8.z != WVar9.z)) || (WVar8.rot != WVar9.rot)) {
									if (__this_00.Ptr != (int *)0x0) {
										*(__this_00.Ptr + 8) = WVar9;
										return;
									}
									func_0x02600a20(&System_InvalidOperationException_TypeInfo);
									__this_01 = func_0x02600c80();
									pSVar6 = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
									System_InvalidOperationException.ctor(__this_01,pSVar6);
									uVar4 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_RightPose__);
									FUN_02600b5c(__this_01,uVar4);
								}
							}
						}
						return;
					}
					goto LAB_0277f884;
				}
			}
		}
		return;
	}

	internal static void CopyPose(Transform dst, Transform src, bool force)
	{
		bool bVar1;
		MethodInfo *method_00;
		UnityEngine_Vector3_o pb;
		UnityEngine_Vector3_o pa;
		UnityEngine_Quaternion_o qb;
		UnityEngine_Quaternion_o qa;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(dst,null);
		if (bVar1) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(src,null);
		if (bVar1) {
			return;
		}
		if (src != null) {
			pb = UnityEngine_Transform.get_position(src);
			qb = UnityEngine_Transform.get_rotation(src);
			if (!force) {
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Network_NetworkedPlayer.LegacyPoseCopy == false) {
					if (dst == null) goto LAB_02781148;
					pa = UnityEngine_Transform.get_position(dst);
					qa = UnityEngine_Transform.get_rotation(dst);
					bVar1 = Wardraft_Network_NetDeadband.Moved(pa,qa,pb,qb,0.0009,0.09,method_00);
					if (!bVar1) {
						return;
					}
					goto LAB_02781080;
				}
			}
			if (dst != null) {
		LAB_02781080:
				if (pcRam0000000005e1b380 == (code *)0x0) {
					pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b380)(dst,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
				return;
			}
		}
		LAB_02781148:
		ThrowNullReferenceException();
	}

	private void Hook(CombatNetwork net)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		System_Action_o *pSVar3;
		System_Delegate_o *pSVar4;
		System_String_o *pSVar5;
		void **ppvVar6;
		System_Delegate_o *a;
		Wardraft_Combat_CombatNetwork_o *__this_00;

		__this_00 = this.writtenParty;
		if (net != __this_00) {
			ppSVar1 = &this.writtenParty;
			if (__this_00 != null) {
				pSVar3 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_NetworkedPlayer_OnLocalRespawned__);
				Wardraft_Combat_CombatNetwork.remove_LocalRespawned(__this_00,pSVar3);
			}
			*ppSVar1 = net;
			func_0x026009b8(ppSVar1,net);
			pSVar5 = *ppSVar1;
			if (pSVar5 != null) {
				pSVar3 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar3,this, (longlong)Method_Wardraft_Network_NetworkedPlayer_OnLocalRespawned__);
				ppvVar6 = &pSVar5[10].monitor;
				a = *ppvVar6;
				while ((pSVar4 = System_Delegate.Combine(a,pSVar3), pSVar4 == 0x0 || (pSVar4.klass == System_Action_TypeInfo))) {
					pSVar4 = func_0x025c3720(ppvVar6,pSVar4,a);
					bVar2 = a == pSVar4;
					a = pSVar4;
					if (bVar2) {
						return;
					}
				}
				ThrowInvalidCastException(pSVar4);
			}
		}
		return;
	}

	private void OnLocalRespawned()
	{
		bool bVar1;
		int iVar2;
		ulong uVar3;
		Wardraft_Network_PlayerPoseSync_o *__this_00;
		System_InvalidOperationException_o *__this_01;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_03;
		MethodInfo *pMVar5;
		MethodInfo *in_x3;
		UnityEngine_Transform_o *pUVar6;
		Fusion_NetworkObject_o *pFVar7;
		System_String_o *pSVar8;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar9 [16];
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar10;
		Wardraft_Network_PlayerPoseSync_CompactPose_o WVar11;

		pFVar7 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar7,null);
		if (!bVar1) {
			pFVar7 = this._object;
			if (pFVar7 == null) {
		LAB_027814a8:
				ThrowNullReferenceException();
			}
			exists = pFVar7._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Implicit(exists);
			if (bVar1) {
				if (pFVar7._runner == null) goto LAB_027814a8;
				pMVar5 = 0x0;
				uVar3 = func_0x026bdfb8(pFVar7._runner,pFVar7);
				if (((((uVar3 & 1) != 0) && (pFVar7 = this._object, pFVar7 != null)) && (((byte)pFVar7.RuntimeFlags >> 1 & 1) == 0)) && (uVar3 = func_0x02763d4c(pFVar7,0), (uVar3 & 1) != 0)) {
					Wardraft_Network_NetworkedPlayer.CopyLocalPose(this,true,pMVar5);
					pSVar8 = this.cachedCode;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar5 = 0x0;
					bVar1 = UnityEngine_Object.op_Inequality(pSVar8,null);
					if (bVar1) {
						__this_00 = this.cachedCode;
						if (__this_00 != null) {
							bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_00,method_03);
							if (((!bVar1) || (pFVar7 = __this_00._object, pFVar7 == null)) || ((((byte)pFVar7.RuntimeFlags >> 1 & 1) != 0 || (auVar9 = func_0x02763d4c(pFVar7,0), (auVar9._0_8_ & 1) == 0)))) {
								return;
							}
							iVar2 = Wardraft_Network_PlayerPoseSync.get_TeleportKey(__this_00,auVar9._8_8_);
							Wardraft_Network_PlayerPoseSync.set_TeleportKey(__this_00,iVar2 + 1,pMVar5);
							pMVar5 = extraout_x1;
							bVar1 = Wardraft_Network_PlayerPoseSync.get_Valid(__this_00,pMVar5);
							if (((bVar1) && (pFVar7 = __this_00._object, pFVar7 != null)) && ((((byte)pFVar7.RuntimeFlags >> 1 & 1) == 0 && (uVar3 = func_0x02763d4c(pFVar7,0), (uVar3 & 1) != 0)))) {
								pUVar6 = __this_00.head;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar5 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
								if (bVar1) {
									WVar10 = Wardraft_Network_PlayerPoseSync.get_HeadPose(__this_00,method_00);
									WVar11 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.head,pMVar5);
									if ((((WVar10.x != WVar11.x) || (WVar10.y != WVar11.y)) || (WVar10.z != WVar11.z)) || (WVar10.rot != WVar11.rot)) {
										Wardraft_Network_PlayerPoseSync.set_HeadPose(__this_00,WVar11,in_x3);
									}
								}
								pUVar6 = __this_00.left;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar5 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
								if (bVar1) {
									WVar10 = Wardraft_Network_PlayerPoseSync.get_LeftPose(__this_00,method_01);
									WVar11 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.left,pMVar5);
									if (((WVar10.x != WVar11.x) || (WVar10.y != WVar11.y)) || ((WVar10.z != WVar11.z || (WVar10.rot != WVar11.rot)))) {
										Wardraft_Network_PlayerPoseSync.set_LeftPose(__this_00,WVar11,in_x3);
									}
								}
								pUVar6 = __this_00.right;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar5 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(pUVar6,null);
								if (bVar1) {
									WVar10 = Wardraft_Network_PlayerPoseSync.get_RightPose(__this_00,method_02);
									WVar11 = Wardraft_Network_PlayerPoseSync.Encode(__this_00,__this_00.right,pMVar5);
									if (((WVar10.x != WVar11.x) || (WVar10.y != WVar11.y)) || ((WVar10.z != WVar11.z || (WVar10.rot != WVar11.rot)))) {
										if (__this_00.Ptr != (int *)0x0) {
											*(__this_00.Ptr + 8) = WVar11;
											return;
										}
										func_0x02600a20(&System_InvalidOperationException_TypeInfo);
										__this_01 = func_0x02600c80();
										pSVar8 = func_0x02600a20(&"Error when accessing PlayerPoseSync.RightPose. Networked properties can only be accessed when Spawned() has been called.");
										System_InvalidOperationException.ctor(__this_01,pSVar8);
										uVar4 = func_0x02600a20(&Method_Wardraft_Network_PlayerPoseSync_set_RightPose__);
										FUN_02600b5c(__this_01,uVar4);
									}
								}
							}
							return;
						}
						goto LAB_027814a8;
					}
				}
			}
		}
		return;
	}

	private void RefreshPlayerValues()
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		long lVar5;
		Il2CppObject *pIVar6;
		bool bVar7;
		ulong uVar8;
		UnityEngine_Material_o *__this_00;
		System_String_o *pSVar9;
		System_Collections_Generic_IEnumerable_KeyValuePair_string__string___o *pSVar10;
		VirtualInvokeData *pVVar11;
		long *plVar12;
		undefined8 *puVar13;
		System_Collections_IEnumerator_o *pSVar14;
		UnityEngine_Object_o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		long *plVar15;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_03;
		System_Collections_Generic_IEnumerable_KeyValuePair_string__string___c *pSVar16;
		long lVar17;
		System_Collections_IEnumerator_c *pSVar18;
		int *piVar19;
		Fusion_NetworkObject_o *pFVar20;
		Fusion_NetworkRunner_o *exists;
		UnityEngine_Color_o value;
		undefined1 auVar21 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_4b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_490;
		undefined1 auStack_478 [520];
		Fusion_NetworkString__128__o FStack_270;
		long lStack_68;

		lVar5 = tpidr_el0;
		lStack_68 = *(long *)(lVar5 + 0x28);
		SStack_490._list = 0x0;
		SStack_490._index = 0;
		SStack_490._version = 0;
		SStack_490._current = 0x0;
		func_0x05699bf0(&FStack_270,0,0x204);
		SStack_4b0._list = 0x0;
		SStack_4b0._index = 0;
		SStack_4b0._version = 0;
		SStack_4b0._current = 0x0;
		pFVar20 = this._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Equality(pFVar20,null);
		if (!bVar7) {
			pFVar20 = this._object;
			if (pFVar20 != null) {
				exists = pFVar20._runner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar7 = UnityEngine_Object.op_Implicit(exists);
				if (!bVar7) goto LAB_02780104;
				if (pFVar20._runner != null) {
					uVar8 = func_0x026bdfb8(pFVar20._runner,pFVar20,0);
					if ((uVar8 & 1) == 0) goto LAB_02780104;
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_PlayerNames.Bump();
					if (this.ColourObjects != null) {
						System_Collections_Generic_List<object>.GetEnumerator(auStack_478, this.ColourObjects,  Method_System_Collections_Generic_List<MeshRenderer>_GetEnumerator__);
						SStack_490._index = auStack_478._8_4_;
						SStack_490._version = auStack_478._12_4_;
						SStack_490._list = auStack_478._0_8_;
						SStack_490._current = auStack_478._16_8_;
						while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_490,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_MoveNext__), pIVar6 = SStack_490._current, bVar7) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(pIVar6,null);
							if (bVar7) {
								__this_00 = UnityEngine_Renderer.get_material(pIVar6);
								value = Wardraft_Network_NetworkedPlayer.get_NetColour(this,method_00);
								UnityEngine_Material.set_color(__this_00,value);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_490,  Method_System_Collections_Generic_List_Enumerator<MeshRenderer>_Dispose__);
						Wardraft_Network_NetworkedPlayer.ApplyCosmeticCode(this,method_01);
						Wardraft_Network_NetworkedPlayer.get_NetCosmetics(auStack_478,this,method_02);
						func_0x05699ae0(&FStack_270,auStack_478,0x204);
						pSVar9 = Fusion_NetworkString<_128>.ToString(&FStack_270, Method_Fusion_NetworkString<_128>_ToString__);
						method_03 = extraout_x1;
						if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_NetworkedPlayer_TypeInfo);
							method_03 = extraout_x1_00;
						}
						pSVar10 = Wardraft_Network_NetworkedPlayer.DecodeCosmetics(pSVar9,method_03);
						if (pSVar10 != null) {
							pSVar16 = pSVar10.klass;
							uVar2._0_1_ = (pSVar16._2).rank;
							uVar2._1_1_ = (pSVar16._2).minimumAlignment;
							uVar8 = (ulong)uVar2;
							if (uVar8 != 0) {
								piVar19 = &((pSVar16._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType ==  System_Collections_Generic_IEnumerable<KeyValuePair<string,_string>>_TypeInfo) {
										pVVar11 = pSVar16.vtable + *piVar19;
										goto LAB_0277fbf0;
									}
									uVar8 = uVar8 - 1;
									piVar19 = piVar19 + 4;
								} while (uVar8 != 0);
							}
							pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar10, System_Collections_Generic_IEnumerable<KeyValuePair<string,_string>>_TypeInfo,0);
		LAB_0277fbf0:
							plVar12 = (long *)(*pVVar11.methodPtr)(pSVar10,pVVar11.method);
							do {
								lVar17 = *plVar12;
								uVar8 = (ulong)*(ushort *)(lVar17 + 0x12e);
								if (uVar8 != 0) {
									piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar19 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar13 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
											goto LAB_0277fc70;
										}
										uVar8 = uVar8 - 1;
										piVar19 = piVar19 + 4;
									} while (uVar8 != 0);
								}
								puVar13 = (undefined8 *) func_0x025e35b8(plVar12,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0277fc70:
								uVar8 = (*(code *)*puVar13)(plVar12,puVar13[1]);
								if ((uVar8 & 1) == 0) {
									if (plVar12 == (long *)0x0) goto LAB_02780104;
									lVar17 = *plVar12;
									uVar8 = (ulong)*(ushort *)(lVar17 + 0x12e);
									if (uVar8 == 0) goto LAB_027800d8;
									piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
									goto LAB_027800c0;
								}
								lVar17 = *plVar12;
								uVar8 = (ulong)*(ushort *)(lVar17 + 0x12e);
								if (uVar8 != 0) {
									piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_KeyValuePair_string__string___c **) (piVar19 + -2) == System_Collections_Generic_IEnumerator<KeyValuePair<string,_string>>_TypeInfo)
										{
											puVar13 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
											goto LAB_0277fcd4;
										}
										uVar8 = uVar8 - 1;
										piVar19 = piVar19 + 4;
									} while (uVar8 != 0);
								}
								puVar13 = (undefined8 *) func_0x025e35b8(plVar12, System_Collections_Generic_IEnumerator<KeyValuePair<string,_string>>_TypeInfo,0);
		LAB_0277fcd4:
								auVar21 = (*(code *)*puVar13)(plVar12,puVar13[1]);
								System_Collections_Generic_List<object>.GetEnumerator(auStack_478, this.CosmeticSlots,  Method_System_Collections_Generic_List<NetworkedPlayer_CosmeticSlot>_GetEnumerator__);
								SStack_4b0._index = auStack_478._8_4_;
								SStack_4b0._version = auStack_478._12_4_;
								SStack_4b0._list = auStack_478._0_8_;
								SStack_4b0._current = auStack_478._16_8_;
		LAB_0277fd18:
								while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_4b0,  Method_System_Collections_Generic_List_Enumerator<NetworkedPlayer_CosmeticSlot>_MoveNext__), pIVar6 = SStack_4b0._current, bVar7) {
									bVar7 = System_String.op_Inequality(*(System_String_o **)((long)SStack_4b0._current + 0x10), auVar21._0_8_);
									if (!bVar7) {
										pSVar14 = UnityEngine_Transform.GetEnumerator( (((long)pIVar6 + 0x18)).klass);
										do {
											pSVar18 = pSVar14.klass;
											uVar3._0_1_ = (pSVar18._2).rank;
											uVar3._1_1_ = (pSVar18._2).minimumAlignment;
											uVar8 = (ulong)uVar3;
											if (uVar8 != 0) {
												piVar19 = &((pSVar18._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
														pVVar11 = pSVar18.vtable + *piVar19;
														goto LAB_0277fda8;
													}
													uVar8 = uVar8 - 1;
													piVar19 = piVar19 + 4;
												} while (uVar8 != 0);
											}
											pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0277fda8:
											uVar8 = (*pVVar11.methodPtr)(pSVar14,pVVar11.method);
											if ((uVar8 & 1) == 0) goto LAB_0277fe88;
											pSVar18 = pSVar14.klass;
											uVar4._0_1_ = (pSVar18._2).rank;
											uVar4._1_1_ = (pSVar18._2).minimumAlignment;
											uVar8 = (ulong)uVar4;
											if (uVar8 != 0) {
												piVar19 = &((pSVar18._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar19 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
														pVVar11 = pSVar18.vtable + (*piVar19 + 1);
														goto LAB_0277fe08;
													}
													uVar8 = uVar8 - 1;
													piVar19 = piVar19 + 4;
												} while (uVar8 != 0);
											}
											pVVar11 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_IEnumerator_TypeInfo,1);
		LAB_0277fe08:
											__this_01 =  (*pVVar11.methodPtr)(pSVar14,pVVar11.method);
											bVar1 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
											if (((__this_01.klass._2).naturalAligment < bVar1) || ((__this_01.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Transform_TypeInfo)) {
												ThrowInvalidCastException(__this_01);
											}
											__this_02 = UnityEngine_Component.get_gameObject(__this_01);
											pSVar9 = UnityEngine_Object.get_name(__this_01);
											bVar7 = System_String.op_Equality(pSVar9,auVar21._8_8_);
											UnityEngine_GameObject.SetActive(__this_02,bVar7);
										} while( true );
									}
								}
								System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_4b0,  Method_System_Collections_Generic_List_Enumerator<NetworkedPlayer_CosmeticSlot>_Dispose__);
							} while( true );
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		goto LAB_02780104;
		LAB_0277fe88:
		plVar15 = (long *)func_0x02600b70(pSVar14,System_IDisposable_TypeInfo);
		if (plVar15 != (long *)0x0) {
			lVar17 = *plVar15;
			uVar8 = (ulong)*(ushort *)(lVar17 + 0x12e);
			if (uVar8 != 0) {
				piVar19 = (int *)(*(long *)(lVar17 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar19 + -2) == System_IDisposable_TypeInfo) {
						puVar13 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
						goto LAB_0277fef0;
					}
					uVar8 = uVar8 - 1;
					piVar19 = piVar19 + 4;
				} while (uVar8 != 0);
			}
			puVar13 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		LAB_0277fef0:
			(*(code *)*puVar13)(plVar15,puVar13[1]);
		}
		goto LAB_0277fd18;
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar19 = piVar19 + 4;
			if (uVar8 == 0) break;
		LAB_027800c0:
			if (*(System_IDisposable_c **)(piVar19 + -2) == System_IDisposable_TypeInfo) {
				puVar13 = (undefined8 *)(lVar17 + (long)*piVar19 * 0x10 + 0x138);
				goto LAB_027800f4;
			}
		}
		LAB_027800d8:
		puVar13 = (undefined8 *)func_0x025e35b8(plVar12,System_IDisposable_TypeInfo,0);
		LAB_027800f4:
		(*(code *)*puVar13)(plVar12,puVar13[1]);
		LAB_02780104:
		if (*(long *)(lVar5 + 0x28) != lStack_68) {
			FUN_05699c00();
		}
		return;
	}

	private static string EncodeCosmetics(Dictionary<string, string> c)
	{
		Il2CppObject *value;
		Il2CppObject *value_00;
		bool bVar1;
		int iVar2;
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o *pSVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_Enumerator_object__object__o SStack_60;

		SStack_60._getEnumeratorRetType = 0;
		SStack_60._36_4_ = 0;
		SStack_60._version = 0;
		SStack_60._index = 0;
		SStack_60._dictionary = 0x0;
		SStack_60._current.value = 0x0;
		SStack_60._current.key = 0x0;
		pSVar4 = "";
		if ((c != null) && (iVar2 = System_Collections_Generic_Dictionary<object,_object>.get_Count(c,  Method_System_Collections_Generic_Dictionary<string,_string>_get_Count__), pSVar4 = "", iVar2 != 0)) {
			this = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(this);
			System_Collections_Generic_Dictionary<object,_object>.GetEnumerator(&SStack_88,c,  Method_System_Collections_Generic_Dictionary<string,_string>_GetEnumerator__);
			SStack_60._version = SStack_88._version;
			SStack_60._index = SStack_88._index;
			SStack_60._dictionary = SStack_88._dictionary;
			SStack_60._current.value = SStack_88._current.value;
			SStack_60._current.key = SStack_88._current.key;
			SStack_60._getEnumeratorRetType = SStack_88._getEnumeratorRetType;
			SStack_60._36_4_ = SStack_88._36_4_;
			while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<object,_object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_MoveNext__), value_00 = SStack_60._current.value, value = SStack_60._current.key, bVar1) {
				bVar1 = System_String.IsNullOrEmpty(SStack_60._current.key);
				if (!bVar1) {
					iVar2 = System_Text_StringBuilder.get_Length(this);
					if (0 < iVar2) {
						System_Text_StringBuilder.Append(this,0x3b);
					}
					pSVar3 = System_Text_StringBuilder.Append(this,value);
					pSVar3 = System_Text_StringBuilder.Append(pSVar3,0x3d);
					System_Text_StringBuilder.Append(pSVar3,value_00);
				}
			}
			System_Collections_Generic_Dictionary_Enumerator<object,_object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_string>_Dispose__);
			pSVar4 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
		}
		return pSVar4;
	}

	[IteratorStateMachine(typeof(NetworkedPlayer.<DecodeCosmetics>d__96))]
	private static IEnumerable<KeyValuePair<string, string>> DecodeCosmetics(string s)
	{
		int iVar1;
		System_Collections_Generic_IEnumerable_KeyValuePair_string__string___o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Network_NetworkedPlayer_<DecodeCosmetics>d__96_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0xfffffffe;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		*(int *)&this[1].field_0x10 = iVar1;
		this[2].monitor = s;
		func_0x026009b8(&this[2].monitor,s);
		return this;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_NetworkedPlayer_CosmeticSlot__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<NetworkedPlayer_CosmeticSlot>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<NetworkedPlayer_CosmeticSlot>__ctor__);
		this.CosmeticSlots = __this_00;
		func_0x026009b8(&this.CosmeticSlots,__this_00);
		this.HideLocalPlayer = true;
		*(System_String_o **)&(this._NetMetaId)._data._data29 = "";
		func_0x026009b8(&(this._NetMetaId)._data._data29);
		*(undefined4 *)&this.poseSync = 0xffffffff;
		this.DefaultReplicated = true;
		this.Flags = 0x10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_int__NetworkedPlayer__o *this;
		Wardraft_Network_NetworkedPlayer_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_NetworkedPlayer>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(this,  Method_System_Collections_Generic_Dictionary<int,_NetworkedPlayer>__ctor__);
		Wardraft_Network_NetworkedPlayer.byActor = this;
		pWVar4 = Wardraft_Network_NetworkedPlayer_TypeInfo.static_fields;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool )
	{
		long lVar1;
		MethodInfo *method;
		MethodInfo *pMVar2;
		Fusion_NetworkString__32__o FStack_498;
		Fusion_NetworkString__32__o FStack_410;
		Fusion_NetworkString__32__o FStack_388;
		Fusion_NetworkString__16__o FStack_300;
		Fusion_NetworkString__128__o FStack_2b8;
		Fusion_NetworkString__32__o FStack_b0;
		long lStack_28;

		lVar1 = tpidr_el0;
		lStack_28 = *(long *)(lVar1 + 0x28);
		pMVar2 = 0x84;
		func_0x05699ae0(&FStack_b0,&param_1._NetName);
		Wardraft_Network_NetworkedPlayer.set_NetName(param_1,&FStack_b0,pMVar2);
		Wardraft_Network_NetworkedPlayer.set_NetColour(param_1,*&(param_1._NetName)._data._data31,method);
		pMVar2 = 0x204;
		func_0x05699ae0(&FStack_2b8,&(param_1._NetColour).a);
		Wardraft_Network_NetworkedPlayer.set_NetCosmetics(param_1,&FStack_2b8,pMVar2);
		pMVar2 = 0x44;
		func_0x05699ae0(&FStack_300,&(param_1._NetCosmetics)._data._data126);
		Wardraft_Network_NetworkedPlayer.set_NetParty(param_1,&FStack_300,pMVar2);
		pMVar2 = 0x84;
		func_0x05699ae0(&FStack_388,&(param_1._NetParty)._data._data13);
		Wardraft_Network_NetworkedPlayer.set_NetUid(param_1,&FStack_388,pMVar2);
		pMVar2 = 0x84;
		func_0x05699ae0(&FStack_410,&(param_1._NetUid)._data._data28);
		Wardraft_Network_NetworkedPlayer.set_NetPfId(param_1,&FStack_410,pMVar2);
		pMVar2 = 0x84;
		func_0x05699ae0(&FStack_498,&(param_1._NetPfId)._data._data27);
		Wardraft_Network_NetworkedPlayer.set_NetMetaId(param_1,&FStack_498,pMVar2);
		if (*(long *)(lVar1 + 0x28) == lStack_28) {
			return;
		}
		FUN_05699c00();
	}

	[WeaverGenerated]
	public override void CopyStateToBackingFields()
	{
		long lVar1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		UnityEngine_Color_o UVar2;
		Fusion_NetworkString__32__o FStack_498;
		Fusion_NetworkString__32__o FStack_410;
		Fusion_NetworkString__32__o FStack_388;
		Fusion_NetworkString__16__o FStack_300;
		Fusion_NetworkString__128__o FStack_2b8;
		Fusion_NetworkString__32__o FStack_b0;
		long lStack_28;

		lVar1 = tpidr_el0;
		lStack_28 = *(long *)(lVar1 + 0x28);
		Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_b0,this,method);
		func_0x05699ae0(&this._NetName,&FStack_b0,0x84);
		UVar2 = Wardraft_Network_NetworkedPlayer.get_NetColour(this,method_00);
		(this._NetName)._data._data31 = (uint)UVar2.r;
		(this._NetColour).r = UVar2.g;
		(this._NetColour).g = UVar2.b;
		(this._NetColour).b = UVar2.a;
		Wardraft_Network_NetworkedPlayer.get_NetCosmetics(&FStack_2b8,this,method_01);
		func_0x05699ae0(&(this._NetColour).a,&FStack_2b8,0x204);
		Wardraft_Network_NetworkedPlayer.get_NetParty(&FStack_300,this,method_02);
		func_0x05699ae0(&(this._NetCosmetics)._data._data126,&FStack_300,0x44);
		Wardraft_Network_NetworkedPlayer.get_NetUid(&FStack_388,this,method_03);
		func_0x05699ae0(&(this._NetParty)._data._data13,&FStack_388,0x84);
		Wardraft_Network_NetworkedPlayer.get_NetPfId(&FStack_410,this,method_04);
		func_0x05699ae0(&(this._NetUid)._data._data28,&FStack_410,0x84);
		Wardraft_Network_NetworkedPlayer.get_NetMetaId(&FStack_498,this,method_05);
		func_0x05699ae0(&(this._NetPfId)._data._data27,&FStack_498,0x84);
		if (*(long *)(lVar1 + 0x28) == lStack_28) {
			return;
		}
		FUN_05699c00();
	}
}

