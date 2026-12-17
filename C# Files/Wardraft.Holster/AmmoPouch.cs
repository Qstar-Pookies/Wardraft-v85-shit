// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct AmmoPouch.Tracked // TypeDefIndex: 695
{
	// Fields
	public NetworkedGrabbable item; // 0x0
	public float looseSince; // 0x8
	public int order; // 0xC
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class AmmoPouch.<>c // TypeDefIndex: 696
{
	// Fields
	public static readonly AmmoPouch.<>c <>9; // 0x0
	public static Action<NetworkedGrabbable> <>9__98_0; // 0x8
	public static Action<Vector3> <>9__98_1; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Holster_AmmoPouch___c_o *this;
		Wardraft_Holster_AmmoPouch___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Holster_AmmoPouch_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Holster_AmmoPouch_<>c.__9 = this;
		pWVar4 = Wardraft_Holster_AmmoPouch_<>c_TypeInfo.static_fields;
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

	internal void <Hook>b__98_0(NetworkedGrabbable item)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o position;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(item,null);
		if (!bVar2) {
			return;
		}
		position = UnityEngine_Transform.get_position(__this_00);
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar3 != null) {
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar3.pouchSound,position,1.0,1,pWVar3.soundRolloff);
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar3.pouchLayer,position,1.0,1,pWVar3.soundRolloff);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	internal void <Hook>b__98_1(Vector3 pos)
	{
		int iVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		pWVar2 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar2 != null) {
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.putBackSound,pos,1.0,1,pWVar2.soundRolloff);
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.putBackLayer,pos,1.0,1,pWVar2.soundRolloff);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Holster
[DefaultExecutionOrder(950)]
public class AmmoPouch : MonoBehaviour, IHandZone // TypeDefIndex: 697
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x20
	[CompilerGenerated]
	private static Nullable<PouchMode> <ModeOverride>k__BackingField; // 0x0
	[CompilerGenerated]
	private static Nullable<PouchSide> <SideOverride>k__BackingField; // 0x8
	public static readonly List<AmmoPouch> Local; // 0x10
	[CompilerGenerated]
	private bool <IsLocal>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <Remaining>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <Pulled>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <PutBack>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Expired>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <ZoneTicks>k__BackingField; // 0x3C
	private readonly List<AmmoPouch.Tracked> tracked; // 0x40
	private int orderCounter; // 0x48
	private HandGrabber leftHand; // 0x50
	private HandGrabber rightHand; // 0x58
	private readonly bool[] wasInside; // 0x60
	private Transform visual; // 0x68
	private PouchSide builtSide; // 0x70
	private static readonly Dictionary<GunData, string> keyCache; // 0x18
	private static readonly Dictionary<string, int> capacityCache; // 0x20
	private float zoneYaw; // 0x74
	private bool zoneYawSet; // 0x78
	private int zoneYawFrame; // 0x7C
	[CompilerGenerated]
	private static int <PouchSoundsPlayed>k__BackingField; // 0x28
	private static bool hooked; // 0x2C
	[CompilerGenerated]
	private static int <PutBackSoundsPlayed>k__BackingField; // 0x30

	// Properties
	public static Nullable<PouchMode> ModeOverride { get; set; }
	public static PouchMode Mode { get; }
	public static Nullable<PouchSide> SideOverride { get; set; }
	public static PouchSide Side { get; }
	public bool IsLocal { get; set; }
	public int Remaining { get; set; }
	public int Pulled { get; set; }
	public int PutBack { get; set; }
	public int Expired { get; set; }
	public int ZoneTicks { get; set; }
	public Transform Visual { get; }
	private static HolsterSettings S { get; }
	public Vector3 ZoneCenterBody { get; }
	private Transform ZoneHead { get; }
	public Vector3 ZoneCenterWorld { get; }
	public static int PouchSoundsPlayed { get; set; }
	public static int PutBackSoundsPlayed { get; set; }
	public int TrackedCount { get; }
	public int LooseCount { get; }

	// Methods

	[CompilerGenerated]
	public static Nullable<PouchMode> get_ModeOverride()
	{
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField;
	}

	[CompilerGenerated]
	public static void set_ModeOverride(Nullable<PouchMode> value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField = value;
		return;
	}

	public static PouchMode get_Mode()
	{
		int iVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField).hasValue == false) {
			pWVar2 = Wardraft_Holster_HolsterSettings.Get();
			iVar1 = pWVar2.pouchMode;
		}
		else {
			iVar1 = (Wardraft_Holster_AmmoPouch._ModeOverride_k__BackingField). value;
		}
		return iVar1;
	}

	[CompilerGenerated]
	public static Nullable<PouchSide> get_SideOverride()
	{
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Holster_AmmoPouch._SideOverride_k__BackingField;
	}

	[CompilerGenerated]
	public static void set_SideOverride(Nullable<PouchSide> value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		Wardraft_Holster_AmmoPouch._SideOverride_k__BackingField = value;
		return;
	}

	public static PouchSide get_Side()
	{
		int iVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Holster_AmmoPouch._SideOverride_k__BackingField).hasValue == false) {
			pWVar2 = Wardraft_Holster_HolsterSettings.Get();
			iVar1 = pWVar2.pouchSide;
		}
		else {
			iVar1 = (Wardraft_Holster_AmmoPouch._SideOverride_k__BackingField). value;
		}
		return iVar1;
	}

	[CompilerGenerated]
	public bool get_IsLocal()
	{
		return this._IsLocal_k__BackingField;
	}

	[CompilerGenerated]
	private void set_IsLocal(bool value)
	{
		this._IsLocal_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Remaining()
	{
		return this._Remaining_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Remaining(int value)
	{
		this._Remaining_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Pulled()
	{
		return this._Pulled_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Pulled(int value)
	{
		this._Pulled_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PutBack()
	{
		return this._PutBack_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PutBack(int value)
	{
		this._PutBack_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Expired()
	{
		return this._Expired_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Expired(int value)
	{
		this._Expired_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_ZoneTicks()
	{
		return this._ZoneTicks_k__BackingField;
	}

	[CompilerGenerated]
	private void set_ZoneTicks(int value)
	{
		this._ZoneTicks_k__BackingField = value;
		return;
	}

	public Transform get_Visual()
	{
		return this.visual;
	}

	private static HolsterSettings get_S()
	{
		bool bVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		pWVar2 = Wardraft_Holster_HolsterSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("HolsterSettings", Method_UnityEngine_Resources_Load<HolsterSettings>__);
			Wardraft_Holster_HolsterSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Holster_HolsterSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<HolsterSettings>__);
				Wardraft_Holster_HolsterSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Holster_HolsterSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Holster_HolsterSettings.cached;
	}

	private void Reset()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_PlayerModelRig_o *pWVar4;
		Wardraft_Player_PlayerModelRig_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
		ppWVar5 = &this.rig;
		*ppWVar5 = pWVar4;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private void Awake()
	{
		System_Action_Vector3__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__o *pSVar5;
		Wardraft_Holster_HolsterSettings_o *pWVar6;
		System_Action_NetworkedGrabbable__o **ppSVar7;
		System_Action_Vector3__o **ppSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar9;
		System_Action_NetworkedGrabbable__o *value;
		System_Action_Vector3__o *__this_00;
		System_Action_Vector3__o *a;
		Wardraft_Holster_AmmoPouch___c_o *pWVar10;
		Wardraft_Player_PlayerModelRig_o *pWVar11;

		pWVar11 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar11,null);
		if (bVar2) {
			pWVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
			this.rig = pWVar11;
			func_0x026009b8(&this.rig,pWVar11);
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar6 != null) {
			this._Remaining_k__BackingField = pWVar6.limitedCount;
			Wardraft_Holster_AmmoPouch.BuildVisual(this,method_00);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			if (pWVar9.hooked != false) {
				return;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
			}
			pWVar9.hooked = true;
			if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			value = Wardraft_Holster_AmmoPouch_<>c.__9__98_0;
			if (value == null) {
				if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar10 = Wardraft_Holster_AmmoPouch_<>c.__9;
				value =  func_0x02600c80(System_Action<NetworkedGrabbable>_TypeInfo);
				System_Action<object>.ctor(value,pWVar10, (longlong)Method_Wardraft_Holster_AmmoPouch_<>c_<Hook>b__98_0__, 0x0);
				ppSVar7 = &Wardraft_Holster_AmmoPouch_<>c.__9__98_0;
				*ppSVar7 = value;
				func_0x026009b8(ppSVar7,value);
			}
			if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_Items_NetworkedGrabbable.add_RemotePouchPull(value);
			if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Holster_AmmoPouch_<>c.__9__98_1;
			if (__this_00 == null) {
				if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar10 = Wardraft_Holster_AmmoPouch_<>c.__9;
				__this_00 = func_0x02600c80(System_Action<Vector3>_TypeInfo);
				System_Action<Vector3>.ctor(__this_00,pWVar10, (longlong)Method_Wardraft_Holster_AmmoPouch_<>c_<Hook>b__98_1__, 0x0);
				ppSVar8 = &Wardraft_Holster_AmmoPouch_<>c.__9__98_1;
				*ppSVar8 = __this_00;
				func_0x026009b8(ppSVar8,__this_00);
			}
			if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			a = Wardraft_Network_Items_NetworkedGrabbable.RemotePouchPutBack;
			do {
				pSVar3 = System_Delegate.Combine(a,__this_00);
				pSVar1 = System_Action<Vector3>_TypeInfo;
				if (pSVar3 == null) {
					lVar4 = 0;
				}
				else {
					lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3>_TypeInfo);
					if (lVar4 == 0) {
						ThrowInvalidCastException(pSVar3,pSVar1);
					}
				}
				if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar5 =  func_0x025c3720(&Wardraft_Network_Items_NetworkedGrabbable. RemotePouchPutBack,lVar4,a);
				bVar2 = a != pSVar5;
				a = pSVar5;
			} while (bVar2);
			return;
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_AmmoPouch__o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Holster_AmmoPouch_array *pWVar7;

		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Interaction_HandZones.Register(this,method);
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Holster_AmmoPouch.Local;
		if (__this_00 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_00,this,  Method_System_Collections_Generic_List<AmmoPouch>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<AmmoPouch>_Add__;
			pSVar6 = Wardraft_Holster_AmmoPouch.Local;
			if (pSVar6 != null) {
				pWVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pWVar7 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < *(uint *)(pWVar7 + 0x18)) {
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_AmmoPouch_o **)pWVar7 = this;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar7 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_AmmoPouch_o **)pWVar7 = this;
					}
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)pWVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar5) {
								*puVar1 = *puVar1 | 1L << ((ulong)pWVar7 >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int index;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo_355700C *method_00;

		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		Wardraft_Interaction_HandZones.Unregister(this,method);
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Holster_AmmoPouch.Local;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0333e27c(__this_00._items,this,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<AmmoPouch>_Remove__ + 0x20) + 0xc0) + 0xd0) + 0x20) + 0xc0) + 0x158));
			if (-1 < index) {
				System_Collections_Generic_List<object>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void SetLocal(HandGrabber left, HandGrabber right)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_HandGrabber_o **ppWVar4;

		ppWVar4 = &this.leftHand;
		*ppWVar4 = left;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppWVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppWVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public void Refill()
	{
		Wardraft_Holster_HolsterSettings_o *pWVar1;
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		pWVar1 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar1 != null) {
			this._Remaining_k__BackingField = pWVar1.limitedCount;
			return;
		}
		ThrowNullReferenceException();
	}

	public static void RefillLocal()
	{
		bool bVar1;
		System_Collections_Generic_List_object__o *this;
		MethodInfo *method_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_38;

		SStack_38._list = 0x0;
		SStack_38._index = 0;
		SStack_38._version = 0;
		SStack_38._current = 0x0;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  Wardraft_Holster_AmmoPouch.Local;
		if (this != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_38,this,  Method_System_Collections_Generic_List<AmmoPouch>_GetEnumerator__);
			while( true ) {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<AmmoPouch>_MoveNext__);
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_38,  Method_System_Collections_Generic_List_Enumerator<AmmoPouch>_Dispose__);
					return;
				}
				if (SStack_38._current == null) break;
				Wardraft_Holster_AmmoPouch.Refill(SStack_38._current,method_00);
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public static int ItemCapacity(string key)
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_Dictionary_string__int__o *pSVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *this;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		int iStack_34;

		iStack_34 = 0;
		bVar1 = System_String.IsNullOrEmpty(key);
		iVar2 = 0;
		if (!bVar1) {
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Holster_AmmoPouch.capacityCache;
			if (pSVar3 == null) {
		LAB_0287c024:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_Dictionary<object,_int>.TryGetValue(pSVar3, key,&iStack_34,  Method_System_Collections_Generic_Dictionary<string,_int>_TryGetValue__);
			iVar2 = iStack_34;
			if (!bVar1) {
				this = Wardraft_Network_Items_ItemPrefabLibrary.Get();
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Inequality(this,null);
				x = 0x0;
				if (bVar1) {
					if (this == null) goto LAB_0287c024;
					iVar2 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(this,key);
					if (iVar2 < 0) {
						x = 0x0;
					}
					else {
						x =  Wardraft_Network_Items_ItemPrefabLibrary.Prefab(this,iVar2);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				x_00 = 0x0;
				if (bVar1) {
					if (x == null) goto LAB_0287c024;
					x_00 =  UnityEngine_GameObject.GetComponent<object>(x,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					if (x_00 == null) goto LAB_0287c024;
					iStack_34 = (int)x_00[1].m_CachedPtr;
					if (iStack_34 < 2) {
						iStack_34 = 1;
					}
				}
				else {
					iStack_34 = 1;
				}
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Holster_AmmoPouch.capacityCache;
				if (pSVar3 == null) goto LAB_0287c024;
				System_Collections_Generic_Dictionary<object,_int>.set_Item(pSVar3,key, iStack_34,  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__);
				iVar2 = iStack_34;
			}
		}
		return iVar2;
	}

	public static int RoundsPerMag(Gun gun)
	{
		bool bVar1;
		int iVar2;
		System_String_o *key;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Weapons_TubeMagazine_o *x;
		Wardraft_Weapons_Revolver_o *x_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar1) {
			iVar2 = 1;
		}
		else {
			if (gun == null) {
		LAB_0287c140:
				ThrowNullReferenceException();
			}
			x = gun.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (gun.tube == null) goto LAB_0287c140;
				iVar2 = gun.tube.capacity;
				if (iVar2 < 2) {
					iVar2 = 1;
				}
			}
			else {
				x_00 = gun.revolver;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					iVar2 = 6;
				}
				else {
					method_00 = extraout_x1_00;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					key = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun,method_00);
					iVar2 = Wardraft_Holster_AmmoPouch.ItemCapacity(key,method_01);
					if (iVar2 < 2) {
						iVar2 = 1;
					}
				}
			}
		}
		return iVar2;
	}

	public static int DropReserve(GunData data, int roundsPerMag, int mags)
	{
		bool bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(data,null);
		if (bVar1) {
			if (0 < data.reserveRounds) {
				return data.reserveRounds;
			}
		}
		if (roundsPerMag < 2) {
			roundsPerMag = 1;
		}
		return (mags & (mags >> 0x1f ^ 0xffffffffU)) * roundsPerMag;
	}

	public static int DropReserve(Gun gun, int mags)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_Weapons_GunData_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(gun,null);
		x = 0x0;
		method_00 = extraout_x1;
		if (bVar1) {
			x = Wardraft_Weapons_Gun.get_BaseData(gun);
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		iVar2 = Wardraft_Holster_AmmoPouch.RoundsPerMag(gun,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (0 < x.reserveRounds) {
				return x.reserveRounds;
			}
		}
		if (iVar2 < 2) {
			iVar2 = 1;
		}
		return (mags & (mags >> 0x1f ^ 0xffffffffU)) * iVar2;
	}

	public static int SpareMagsOf(Gun gun)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (!bVar1) {
			if (0 < gun._SpareRounds_k__BackingField) {
				method_00 = extraout_x1_00;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_01;
				}
				iVar2 = Wardraft_Holster_AmmoPouch.RoundsPerMag(gun,method_00);
				if (iVar2 == 0) {
					return 0;
				}
				return (iVar2 + gun._SpareRounds_k__BackingField + -1) / iVar2;
			}
		}
		return 0;
	}

	private static MagazineType AcceptedType(Gun gun)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_MagazineWell_o *pWVar2;
		Wardraft_Weapons_TubeMagazine_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		if (!bVar1) {
			if (gun != null) {
				pWVar2 = gun.magazineWell;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
				if (bVar1) {
					pWVar2 = gun.magazineWell;
				}
				else {
					x = gun.tube;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar1) {
						return 0x0;
					}
					pWVar2 = gun.tube;
				}
				if (pWVar2 != null) {
					return pWVar2.acceptedType;
				}
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	private void BuildVisual()
	{
		long lVar1;
		undefined1 auVar2 [12];
		System_String_o *name;
		bool bVar3;
		int iVar4;
		UnityEngine_Object_o *pUVar5;
		Wardraft_Holster_AmmoPouch_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar6;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_MeshFilter_o *pUVar8;
		UnityEngine_Renderer_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		UnityEngine_Vector3_StaticFields *pUVar9;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Transform_o **ppUVar11;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Material_o *pUVar12;
		UnityEngine_Mesh_o *pUVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			return;
		}
		ppUVar11 = &this.visual;
		pUVar10 = *ppUVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar3) {
			if (*ppUVar11 == null) goto LAB_0287b68c;
			pUVar5 =  UnityEngine_Component.get_gameObject(*ppUVar11);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar5);
		}
		method_00 = Wardraft_Holster_AmmoPouch_TypeInfo;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar4 = Wardraft_Holster_AmmoPouch.get_Side(method_00);
		this.builtSide = iVar4;
		pWVar6 = Wardraft_Holster_HolsterSettings.Get();
		pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar7,"AmmoPouch");
		if (pUVar7 != null) {
			pUVar10 = UnityEngine_GameObject.get_transform(pUVar7);
			this.visual = pUVar10;
			func_0x026009b8(ppUVar11,pUVar10);
			if (this.rig != null) {
				__this_01 = this.visual;
				pUVar10 = UnityEngine_Component.get_transform(this.rig);
				if ((__this_01 != null) && (UnityEngine_Transform.SetParent(__this_01,pUVar10,false), pWVar6 != null)) {
					fVar14 = (pWVar6.pouchVisualCenter).x;
					fVar15 = (pWVar6.pouchVisualCenter).y;
					fVar16 = (pWVar6.pouchVisualCenter).z;
					if (this.builtSide == 1) {
						UVar17 = Wardraft_Holster_HolsterSettings.Mirror(pWVar6.pouchVisualCenter);
						fVar16 = UVar17.z;
						fVar15 = UVar17.y;
						fVar14 = UVar17.x;
					}
					if (*ppUVar11 != null) {
						UVar17.y = fVar15;
						UVar17.x = fVar14;
						UVar17.z = fVar16;
						UnityEngine_Transform.set_localPosition(*ppUVar11,UVar17);
						pUVar10 = *ppUVar11;
						if (pUVar10 != null) {
							UnityEngine_Transform.set_localRotation(pUVar10,UnityEngine_Quaternion.identityQuaternion);
							pUVar5 = pWVar6.pouchMesh;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (!bVar3) {
								pUVar13 =  UnityEngine_Resources.GetBuiltinResource<object>("Cube.fbx",  Method_UnityEngine_Resources_GetBuiltinResource<Mesh>__);
								Wardraft_Holster_AmmoPouch.Part(this,"Body",pUVar13, UnityEngine_Vector3.zeroVector, pWVar6.pouchVisualSize,pWVar6.pouchMaterial,in_x4);
								name = "Flap";
								fVar15 = (pWVar6.pouchVisualSize).x;
								fVar14 = (pWVar6.pouchVisualSize).y;
								fVar16 = (pWVar6.pouchVisualSize).z;
								pUVar12 = pWVar6.pouchMaterial;
								pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar7,name);
								if ((pUVar7 != null) && (pUVar10 = UnityEngine_GameObject.get_transform(pUVar7), pUVar10 != null)) {
									UnityEngine_Transform.SetParent(pUVar10,this.visual,false);
									pUVar10 = UnityEngine_GameObject.get_transform(pUVar7);
									if (pUVar10 != null) {
										auVar2._4_8_ = 0;
										auVar2._0_4_ = fVar14 * 0.42;
										UnityEngine_Transform.set_localPosition(pUVar10,(UnityEngine_Vector3_o)(auVar2 << 0x20));
										pUVar10 = UnityEngine_GameObject.get_transform(pUVar7);
										if (pUVar10 != null) {
											value_01.y = fVar14 * 0.22;
											value_01.x = fVar15 * 1.12;
											value_01.z = fVar16 * 1.06;
											UnityEngine_Transform.set_localScale(pUVar10,value_01);
											pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
											if (pUVar8 != null) {
												UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pUVar13);
												__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar7,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
												if (__this_00 != null) {
													UnityEngine_Renderer.set_sharedMaterial(__this_00,pUVar12);
													UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
													goto UnityEngine_Renderer__set_receiveShadows;
												}
											}
										}
									}
								}
								ThrowNullReferenceException();
							}
							if (this.builtSide == 1) {
								if (*ppUVar11 == null) goto LAB_0287b68c;
								value.z = 1.0;
								value.x = -1.0;
								value.y = 1.0;
								UnityEngine_Transform.set_localScale(*ppUVar11,value);
							}
							pUVar5 = pWVar6.gearMaterial;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							lVar1 = 0xe0;
							if (!bVar3) {
								lVar1 = 200;
							}
							pUVar12 = *(UnityEngine_Material_o **)((long)&pWVar6.klass + lVar1);
							pUVar13 = pWVar6.pouchMesh;
							pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar17 = pUVar9.zeroVector;
							if (cRam0000000005e09063 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09063 = '\x01';
								pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							Wardraft_Holster_AmmoPouch.Part(this,"Pouch",pUVar13,UVar17,pUVar9.oneVector,pUVar12,in_x4);
							pUVar5 = pWVar6.beltMesh;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
							if (!bVar3) {
								return;
							}
							pUVar7 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar7,"Belt");
							if ((pUVar7 != null) && (pUVar10 = UnityEngine_GameObject.get_transform(pUVar7), pUVar10 != null)) {
								UnityEngine_Transform.SetParent(pUVar10,*ppUVar11,false);
								value_00.x = -(pWVar6.pouchVisualCenter).x;
								value_00.y = -(pWVar6.pouchVisualCenter).y;
								value_00.z = -(pWVar6.pouchVisualCenter).z;
								UnityEngine_Transform.set_localPosition(pUVar10,value_00);
								pUVar7 = UnityEngine_Component.get_gameObject(pUVar10);
								if ((pUVar7 != null) && (pUVar8 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__), pUVar8 != null)) {
									UnityEngine_MeshFilter.set_sharedMesh(pUVar8,pWVar6.beltMesh);
									pUVar7 = UnityEngine_Component.get_gameObject(pUVar10);
									if ((pUVar7 != null) && (__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar7, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__), __this_00 != null)) {
										UnityEngine_Renderer.set_sharedMaterial(__this_00,pUVar12);
										UnityEngine_Renderer.set_shadowCastingMode(__this_00,0);
		UnityEngine_Renderer__set_receiveShadows:
										if (pcRam0000000005e1a210 == (code *)0x0) {
											pcRam0000000005e1a210 = (code *)func_0x026009d0(&UNK_01173152 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
										}
										(*pcRam0000000005e1a210)(__this_00,0);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_0287b68c:
		ThrowNullReferenceException();
	}

	private void Part(string partName, Mesh mesh, Vector3 local, Vector3 size, Material mat)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;

		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,partName);
		if ((__this_00 != null) && (pUVar1 = UnityEngine_GameObject.get_transform(__this_00), pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,this.visual,false);
			pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,local);
				pUVar1 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar1 != null) {
					UnityEngine_Transform.set_localScale(pUVar1,size);
					__this_01 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					if (__this_01 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(__this_01,mesh);
						__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (__this_02 != null) {
							UnityEngine_Renderer.set_sharedMaterial(__this_02,mat);
							UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
							if (pcRam0000000005e1a210 == (code *)0x0) {
								pcRam0000000005e1a210 = (code *)func_0x026009d0(&UNK_01173152 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
							}
							(*pcRam0000000005e1a210)(__this_02,0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool Mine(HandGrabber hand)
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Interaction_HandGrabber_o *pWVar3;

		if (this._IsLocal_k__BackingField != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(hand,null);
			if (bVar2) {
				pWVar3 = this.leftHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(hand,pWVar3);
				if (bVar2) {
					return true;
				}
				pWVar3 = this.rightHand;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (hand == 0x0 && pWVar3 == null) {
					bVar1 = 1;
				}
				else {
					if (pWVar3 == null) {
						pWVar3 = hand;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if (hand != null) {
							bVar1 = hand == pWVar3;
							goto LAB_05467224;
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					bVar1 = FUN_05467298(pWVar3);
					bVar1 = bVar1 ^ 1;
				}
		LAB_05467224:
				return (bool)(bVar1 & 1);
			}
		}
		return false;
	}

	private HandGrabber Other(HandGrabber hand)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Interaction_HandGrabber_o *y;

		y = this.leftHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(hand,y);
		lVar1 = 0x58;
		if (!bVar2) {
			lVar1 = 0x50;
		}
		return *(Wardraft_Interaction_HandGrabber_o **)((long)&this.klass + lVar1);
	}

	public Vector3 get_ZoneCenterBody()
	{
		int iVar1;
		Wardraft_Holster_AmmoPouch_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		method_00 = Wardraft_Holster_AmmoPouch_TypeInfo;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		iVar1 = Wardraft_Holster_AmmoPouch.get_Side(method_00);
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
		}
		pWVar2 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar2 != null) {
			fVar3 = (pWVar2.pouchZoneCenter).x;
			fVar4 = (pWVar2.pouchZoneCenter).y;
			fVar5 = (pWVar2.pouchZoneCenter).z;
			if (iVar1 == 1) {
				UVar6 = Wardraft_Holster_HolsterSettings.Mirror(pWVar2.pouchZoneCenter);
				fVar5 = UVar6.z;
				fVar4 = UVar6.y;
				fVar3 = UVar6.x;
			}
			UVar6.y = fVar4;
			UVar6.x = fVar3;
			UVar6.z = fVar5;
			return UVar6;
		}
		ThrowNullReferenceException();
	}

	private Transform get_ZoneHead()
	{
		long lVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		Wardraft_Player_PlayerModelRig_o *pWVar3;
		UnityEngine_Transform_o *x;

		pWVar3 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar2) {
			pWVar3 = this.rig;
			if (pWVar3 != null) {
				x = pWVar3.headSource;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				lVar1 = 0xd8;
				if (!bVar2) {
					lVar1 = 0x20;
				}
				return *(UnityEngine_Transform_o **)((long)&pWVar3.klass + lVar1);
			}
			ThrowNullReferenceException();
		}
		return 0x0;
	}

	private bool ZoneFrame(out Vector3 origin, out Quaternion rot)
	{
		undefined1 auVar1 [12];
		float fVar2;
		float fVar3;
		float fVar4;
		bool bVar5;
		UnityEngine_Transform_o *head;
		UnityEngine_Vector3_o *extraout_x1;
		UnityEngine_Vector3_o *extraout_x1_00;
		UnityEngine_Vector3_o *method_00;
		MethodInfo *method_01;
		UnityEngine_Quaternion_StaticFields *pUVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Quaternion_o UVar8;

		method_00 = origin;
		origin.z = 0.0;
		origin.x = 0.0;
		origin.y = 0.0;
		pUVar6 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar2 = (pUVar6.identityQuaternion).w;
		fVar3 = (pUVar6.identityQuaternion).x;
		fVar4 = (pUVar6.identityQuaternion).y;
		rot.z = (pUVar6.identityQuaternion).z;
		rot.w = fVar2;
		rot.x = fVar3;
		rot.y = fVar4;
		head = Wardraft_Holster_AmmoPouch.get_ZoneHead(this,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		method_01 = 0x0;
		bVar5 = UnityEngine_Object.op_Equality(head,null);
		if (!bVar5) {
			Wardraft_Holster_AmmoPouch.UpdateZoneYaw(this,head,method_01);
			UVar7 = UnityEngine_Transform.get_position(head);
			origin.x = UVar7.x;
			origin.y = UVar7.y;
			origin.z = UVar7.z;
			auVar1._4_8_ = 0;
			auVar1._0_4_ = this.zoneYaw * 0.017453292;
			UVar8 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(auVar1 << 0x20));
			rot.x = UVar8.x;
			rot.y = UVar8.y;
			rot.z = UVar8.z;
			rot.w = UVar8.w;
		}
		return (bool)(~bVar5 & 1);
	}

	private void UpdateZoneYaw(Transform head)
	{
		int iVar1;
		int iVar2;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		iVar2 = this.zoneYawFrame;
		iVar1 = UnityEngine_Time.get_frameCount();
		if (iVar2 == iVar1) {
			if (this.zoneYawSet != false) {
				return;
			}
		LAB_0287cd38:
			fVar4 = 0.0;
		}
		else {
			if (this.zoneYawSet == false) goto LAB_0287cd38;
			fVar4 = this.zoneYaw;
		}
		method_00 = extraout_x1;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		fVar4 = Wardraft_Holster_AmmoPouch.HeadYaw(head,fVar4,method_00);
		if (this.zoneYawSet == false) {
			this.zoneYaw = fVar4;
			this.zoneYawSet = true;
			goto LAB_0287ceac;
		}
		if (this.zoneYawFrame < 0) {
			fVar5 = 0.0;
		}
		else {
			fVar5 = UnityEngine_Time.get_deltaTime();
		}
		fVar8 = this.zoneYaw;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar3 != null) {
			fVar6 = (float)func_0x05699b80(fVar5 * -pWVar3.pouchYawFollow);
			fVar7 = fVar4 - fVar8;
			fVar7 = fVar7 + (float)(int)(fVar7 / 360.0) * -360.0;
			fVar5 = fVar7;
			if (360.0 < fVar7) {
				fVar5 = 360.0;
			}
			if (fVar7 < 0.0) {
				fVar5 = 0.0;
			}
			fVar6 = 1.0 - fVar6;
			fVar7 = fVar5 + -360.0;
			if (fVar5 <= 180.0) {
				fVar7 = fVar5;
			}
			if (fVar6 < 0.0) {
				fVar6 = 0.0;
			}
			fVar8 = fVar8 + fVar7 * fVar6;
			this.zoneYaw = fVar8;
			fVar8 = fVar8 - fVar4;
			fVar8 = fVar8 + (float)(int)(fVar8 / 360.0) * -360.0;
			fVar5 = fVar8;
			if (360.0 < fVar8) {
				fVar5 = 360.0;
			}
			if (fVar8 < 0.0) {
				fVar5 = 0.0;
			}
			fVar8 = fVar5 + -360.0;
			if (fVar5 <= 180.0) {
				fVar8 = fVar5;
			}
			pWVar3 = Wardraft_Holster_HolsterSettings.Get();
			if (pWVar3 != null) {
				if (pWVar3.pouchYawMaxLag < ABS(fVar8)) {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Holster_HolsterSettings.Get();
					if (pWVar3 == null) goto LAB_0287cecc;
					fVar5 = pWVar3.pouchYawMaxLag;
					if (fVar8 < 0.0) {
						fVar5 = -pWVar3.pouchYawMaxLag;
					}
					this.zoneYaw = fVar4 + fVar5;
				}
		LAB_0287ceac:
				iVar2 = UnityEngine_Time.get_frameCount();
				this.zoneYawFrame = iVar2;
				return;
			}
		}
		LAB_0287cecc:
		ThrowNullReferenceException();
	}

	private static float HeadYaw(Transform head, float fallback)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UVar6;

		if (head != null) {
			UVar5 = UnityEngine_Transform.get_forward(head);
			UVar6 = UnityEngine_Transform.get_up(head);
			fVar2 = 1.0;
			if (0.0 <= UVar5.y) {
				fVar2 = -1.0;
			}
			fVar4 = ABS(UVar5.y);
			fVar1 = UVar5.x + fVar4 * UVar6.x * fVar2;
			fVar3 = fVar4 * fVar2 * 0.0 + 0.0;
			fVar2 = UVar5.z + fVar4 * UVar6.z * fVar2;
			if (1e-06 <= fVar2 * fVar2 + fVar1 * fVar1 + fVar3 * fVar3) {
				fVar2 = (float)func_0x05699b90();
				fallback = fVar2 * 57.29578;
			}
			return fallback;
		}
		ThrowNullReferenceException();
	}

	private bool ToZone(Vector3 world, out Vector3 local)
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Holster_AmmoPouch_c *method_00;
		MethodInfo *in_x3;
		UnityEngine_Vector3_o UVar4;
		UnityEngine_Quaternion_o UVar5;
		UnityEngine_Quaternion_o UStack_60;
		UnityEngine_Vector3_o UStack_50;

		UStack_50.z = 0.0;
		UStack_60.z = 0.0;
		UStack_60.w = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		local.z = 0.0;
		local.x = 0.0;
		local.y = 0.0;
		bVar1 = Wardraft_Holster_AmmoPouch.ZoneFrame(this,&UStack_50,&UStack_60,in_x3);
		bVar2 = false;
		if (bVar1) {
			UVar5.z = UStack_60.z;
			UVar5.w = UStack_60.w;
			UVar5.x = UStack_60.x;
			UVar5.y = UStack_60.y;
			UVar5 = UnityEngine_Quaternion.Inverse(UVar5);
			UVar4.x = world.x - UStack_50.x;
			UVar4.y = world.y - UStack_50.y;
			UVar4.z = world.z - UStack_50.z;
			UVar4 = UnityEngine_Quaternion.op_Multiply(UVar5,UVar4);
			local.x = UVar4.x;
			local.y = UVar4.y;
			local.z = UVar4.z;
			method_00 = Wardraft_Holster_AmmoPouch_TypeInfo;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_Holster_AmmoPouch.get_Side(method_00);
			if (iVar3 == 0) {
				local.x = -local.x;
			}
			bVar2 = true;
		}
		return bVar2;
	}

	public Vector3 get_ZoneCenterWorld()
	{
		UnityEngine_Quaternion_o rotation;
		bool bVar1;
		int iVar2;
		Wardraft_Holster_HolsterSettings_o *method_00;
		Wardraft_Holster_AmmoPouch_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_Player_PlayerModelRig_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Quaternion_o UStack_70;
		UnityEngine_Vector3_o UStack_60;

		UStack_60.z = 0.0;
		UStack_70.z = 0.0;
		UStack_70.w = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		UStack_70.x = 0.0;
		UStack_70.y = 0.0;
		bVar1 = Wardraft_Holster_AmmoPouch.ZoneFrame(this,&UStack_60,&UStack_70,in_x3);
		if (bVar1) {
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = Wardraft_Holster_HolsterSettings.Get();
			if (method_00 != null) {
				fVar9 = (method_00.pouchBoxCenter).x;
				fVar7 = (method_00.pouchBoxCenter).y;
				fVar8 = (method_00.pouchBoxCenter).z;
				iVar2 = Wardraft_Holster_AmmoPouch.get_Side(method_00);
				fVar5 = UStack_60.z;
				rotation.z = UStack_70.z;
				rotation.w = UStack_70.w;
				rotation.x = UStack_70.x;
				rotation.y = UStack_70.y;
				fVar3 = UStack_60.x;
				fVar4 = UStack_60.y;
				fVar6 = -fVar9;
				if (iVar2 != 0) {
					fVar6 = fVar9;
				}
				UVar10.y = fVar7;
				UVar10.x = fVar6;
				UVar10.z = fVar8;
				UVar10 = UnityEngine_Quaternion.op_Multiply(rotation,UVar10);
				fVar3 = fVar3 + UVar10.x;
				fVar4 = fVar4 + UVar10.y;
				fVar5 = fVar5 + UVar10.z;
		LAB_0287d1cc:
				UVar11.y = fVar4;
				UVar11.x = fVar3;
				UVar11.z = fVar5;
				return UVar11;
			}
		}
		else {
			x = this.rig;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (this.rig != null) {
					__this_00 =  UnityEngine_Component.get_transform(this.rig);
					UVar10 = Wardraft_Holster_AmmoPouch.get_ZoneCenterBody(__this_00,method_01);
					if (__this_00 != null) {
						UVar10 = UnityEngine_Transform.TransformPoint(__this_00,UVar10.x,UVar10.y,UVar10.z);
						fVar5 = UVar10.z;
						fVar4 = UVar10.y;
						fVar3 = UVar10.x;
						goto LAB_0287d1cc;
					}
				}
			}
			else {
				__this_01 = UnityEngine_Component.get_transform(this);
				if (__this_01 != null) {
					UVar10 = UnityEngine_Transform.get_position(__this_01);
					fVar5 = UVar10.z;
					fVar4 = UVar10.y;
					fVar3 = UVar10.x;
					goto LAB_0287d1cc;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool InZone(Vector3 world)
	{
		bool bVar1;
		bool bVar2;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *in_x2;
		UnityEngine_Vector3_o UStack_40;

		UStack_40.z = 0.0;
		UStack_40.x = 0.0;
		UStack_40.y = 0.0;
		bVar1 = Wardraft_Holster_AmmoPouch.ToZone(this,world,&UStack_40,in_x2);
		bVar2 = false;
		if (bVar1) {
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Holster_HolsterSettings.Get();
			if ((((UStack_40.x < (pWVar3.pouchBoxSide).x) || ((pWVar3.pouchBoxSide).y < UStack_40.x)) || (UStack_40.y < (pWVar3.pouchBoxHeight).x)) || (((pWVar3.pouchBoxHeight).y < UStack_40.y || (UStack_40.z < (pWVar3.pouchBoxForward).x))))
			{
				bVar2 = false;
			}
			else {
				bVar2 = UStack_40.z <= (pWVar3.pouchBoxForward).y;
			}
		}
		return bVar2;
	}

	public static Gun HeldGun(HandGrabber hand)
	{
		byte bVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Type_o *pSVar4;
		long lVar5;
		Wardraft_Weapons_Gun_o *pWVar6;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *x;
		longlong *plVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(hand,null);
		if (bVar3) {
			if (hand == null) {
		LAB_0287d400:
				ThrowNullReferenceException();
			}
			x = hand._Held_k__BackingField;
			if (x != null) {
				bVar1 = (UnityEngine_Component_TypeInfo._2).naturalAligment;
				if ((bVar1 <= (x.klass._2).naturalAligment) && ((x.klass._2).typeHierarchy[(ulong)bVar1 - 1] == UnityEngine_Component_TypeInfo)) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					pMVar2 = Method_UnityEngine_Component_GetComponentInParent<Gun>__;
					if (bVar3) {
						if (x != null) {
							plVar7 = *(longlong **)(Method_UnityEngine_Component_GetComponentInParent<Gun>__ + 0x38);
							if (plVar7 == (longlong *)0x0) {
								func_0x02600a0c(&System_Type_TypeInfo);
								plVar7 = *(longlong **)(pMVar2 + 0x38);
								if (plVar7 == (longlong *)0x0) {
									func_0x025e3510(pMVar2);
									plVar7 = *(longlong **)(pMVar2 + 0x38);
								}
							}
							handle.value = *plVar7;
							if ((System_Type_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar4 = System_Type.GetTypeFromHandle(handle);
							lVar5 = FUN_054611a8(x,pSVar4,0,0);
							lVar8 = *(long *)(*(long *)(pMVar2 + 0x38) + 8);
							if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
								lVar8 = func_0x025e34b4(lVar8);
							}
							if (lVar5 == 0) {
								pWVar6 = 0x0;
							}
							else {
								pWVar6 = func_0x02600b70(lVar5,lVar8);
								if (pWVar6 == null) {
									ThrowInvalidCastException(lVar5,lVar8);
								}
							}
							return pWVar6;
						}
						goto LAB_0287d400;
					}
				}
			}
		}
		return 0x0;
	}

	public static string AmmoKeyFor(Gun gun)
	{
		uint uVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_GunData__string__o *pSVar3;
		Wardraft_Network_Items_ItemPrefabLibrary_o *x;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GunData_o *x_00;
		Wardraft_Weapons_MagazineWell_o *pWVar4;
		Wardraft_Weapons_TubeMagazine_o *x_01;
		System_String_o *value;
		UnityEngine_Object_o *x_02;
		UnityEngine_Object_o *pUVar5;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_array *pWVar6;
		long lVar7;
		Wardraft_Network_Items_ItemPrefabLibrary_Entry_o *pWVar8;
		System_String_o *pSStack_68;

		pSStack_68 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(gun,null);
		if (bVar2) {
			return "";
		}
		if (gun == null) goto LAB_0287c4a4;
		x_00 = gun.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar2) {
			return "";
		}
		if (gun.data == null) goto LAB_0287c4a4;
		bVar2 = System_String.IsNullOrEmpty(gun.data.pouchItemKey);
		if (!bVar2) {
			if (gun.data != null) {
				return gun.data.pouchItemKey;
			}
			goto LAB_0287c4a4;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Holster_AmmoPouch.keyCache;
		if (pSVar3 == null) goto LAB_0287c4a4;
		bVar2 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pSVar3, gun.data,(Il2CppObject **)&pSStack_68,  Method_System_Collections_Generic_Dictionary<GunData,_string>_TryGetValue__);
		if (bVar2) {
			return pSStack_68;
		}
		pWVar4 = gun.magazineWell;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar2) {
			pWVar4 = gun.magazineWell;
		joined_r0x0287c324:
			if (pWVar4 == null) goto LAB_0287c4a4;
			x_02 = pWVar4.acceptedType;
		}
		else {
			x_01 = gun.tube;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
			x_02 = 0x0;
			if (bVar2) {
				pWVar4 = gun.tube;
				goto joined_r0x0287c324;
			}
		}
		value = "";
		x = Wardraft_Network_Items_ItemPrefabLibrary.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x_02,null);
		if (bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				if (x == null) goto LAB_0287c4a4;
				pWVar6 = x.items;
				if ((pWVar6 != null) && (uVar1 = (uint)pWVar6.Length, 0 < (int)uVar1)) {
					lVar7 = 0;
					do {
						pWVar8 = pWVar6[lVar7];
						if (pWVar8 == null) goto LAB_0287c4a4;
						pUVar5 = pWVar8.prefab;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
						pUVar5 = 0x0;
						if (bVar2) {
							if (pWVar8.prefab == null) goto LAB_0287c4a4;
							pUVar5 =  UnityEngine_GameObject.GetComponent<object>(pWVar8.prefab,  Method_UnityEngine_GameObject_GetComponent<Magazine>__);
						}
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar2) {
							if (pUVar5 == null) goto LAB_0287c4a4;
							pUVar5 = pUVar5[1].monitor;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar5,x_02);
							if (bVar2) {
								value = pWVar8.key;
								break;
							}
						}
						uVar1 = (uint)pWVar6.Length;
						lVar7 = lVar7 + 1;
					} while ((int)lVar7 < (int)uVar1);
				}
			}
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Holster_AmmoPouch.keyCache;
		if (pSVar3 != null) {
			System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar3, gun.data,value,  Method_System_Collections_Generic_Dictionary<GunData,_string>_set_Item__);
			return value;
		}
		LAB_0287c4a4:
		ThrowNullReferenceException();
	}

	private bool CanPull(HandGrabber hand, out string key, out Gun gun)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Interaction_HandGrabber_o *hand_00;
		Wardraft_Weapons_Gun_o *pWVar3;
		System_String_o *pSVar4;
		Wardraft_Holster_AmmoPouch_c *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar6;

		*key = "";
		func_0x026009b8(key,"");
		*gun = 0x0;
		func_0x026009b8(gun,0);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar6 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar1) {
			if (hand == null) {
		LAB_0287d5a0:
				ThrowNullReferenceException();
			}
			if (hand._Held_k__BackingField == null) {
				hand_00 = Wardraft_Holster_AmmoPouch.Other(this,hand,pMVar6);
				pMVar6 = extraout_x1;
				if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
					pMVar6 = extraout_x1_00;
				}
				pWVar3 = Wardraft_Holster_AmmoPouch.HeldGun(hand_00,pMVar6);
				*gun = pWVar3;
				func_0x026009b8(gun,pWVar3);
				pSVar4 = Wardraft_Holster_AmmoPouch.AmmoKeyFor(*gun,method_00);
				*key = pSVar4;
				func_0x026009b8(key,pSVar4);
				bVar1 = System_String.IsNullOrEmpty(*key);
				if (!bVar1) {
					pWVar5 = Wardraft_Holster_AmmoPouch_TypeInfo;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					iVar2 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar5);
					if (iVar2 == 2) {
						if (*gun == null) goto LAB_0287d5a0;
						iVar2 = (*gun)._SpareRounds_k__BackingField;
					}
					else {
						pWVar5 = Wardraft_Holster_AmmoPouch_TypeInfo;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							pWVar5 = func_0x02600b6c();
						}
						iVar2 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar5);
						if (iVar2 == 0) {
							return true;
						}
						iVar2 = this._Remaining_k__BackingField;
					}
					return 0 < iVar2;
				}
			}
		}
		return false;
	}

	public bool TryGrab(HandGrabber hand)
	{
		Wardraft_Holster_AmmoPouch_Tracked_o item;
		undefined8 uVar1;
		System_String_o *pSVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Holster_AmmoPouch_c *pWVar7;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Holster_HolsterSettings_o *pWVar8;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_03;
		MethodInfo *pMVar9;
		MethodInfo *in_x4;
		Wardraft_Holster_AmmoPouch_Tracked_array *pWVar10;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		System_Collections_Generic_List_AmmoPouch_Tracked__o *__this_01;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_f0;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWStack_c0;
		undefined4 uStack_b8;
		int iStack_b4;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_b0;
		Wardraft_Weapons_Gun_o *pWStack_80;
		System_String_o *pSStack_78;

		pWStack_80 = 0x0;
		pSStack_78 = 0x0;
		WStack_b0.exactPose = false;
		WStack_b0._25_7_ = 0;
		WStack_b0.chambered = false;
		WStack_b0._17_3_ = 0;
		WStack_b0.rounds = 0;
		WStack_b0.reserve = 0;
		WStack_b0._44_4_ = 0;
		WStack_b0.grabWith = 0x0;
		WStack_b0.insertMag = 0x0;
		WStack_b0.holdStill = false;
		WStack_b0._1_3_ = 0;
		WStack_b0.tag = 0;
		pWStack_c0 = 0x0;
		uStack_b8 = 0;
		iStack_b4 = 0;
		bVar3 = Wardraft_Holster_AmmoPouch.Mine(this,hand,method);
		if (bVar3) {
			if (hand == null) {
		LAB_0287d9b4:
				ThrowNullReferenceException();
			}
			if (hand._Held_k__BackingField == null) {
				pUVar6 = UnityEngine_Component.get_transform(hand);
				if (pUVar6 == null) goto LAB_0287d9b4;
				UVar12 = UnityEngine_Transform.get_position(pUVar6);
				bVar3 = Wardraft_Holster_AmmoPouch.InZone(this,UVar12,method_01);
				if (((bVar3) && (bVar3 = Wardraft_Interaction_HandGrabber.HeldGunPartInReach(hand,method_02), !bVar3)) && (bVar3 = Wardraft_Holster_AmmoPouch.CanPull(this,hand,&pSStack_78,&pWStack_80,in_x4), bVar3)) {
					__this_00 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
					if (__this_00 != null) {
						pWVar7 = Wardraft_Holster_AmmoPouch_TypeInfo;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							pWVar7 = func_0x02600b6c();
						}
						iVar4 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar7);
						pSVar2 = pSStack_78;
						if (iVar4 == 2) {
							pMVar9 = extraout_x1;
							if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar9 = extraout_x1_00;
							}
							uVar5 = Wardraft_Holster_AmmoPouch.ItemCapacity(pSVar2,pMVar9);
							if (pWStack_80 == null) goto LAB_0287d9b4;
							if (pWStack_80._SpareRounds_k__BackingField <= (int)uVar5) {
								uVar5 = pWStack_80._SpareRounds_k__BackingField;
							}
						}
						else {
							uVar5 = 0xffffffff;
						}
						pSVar2 = pSStack_78;
						pUVar6 = UnityEngine_Component.get_transform(hand);
						if (pUVar6 != null) {
							UVar12 = UnityEngine_Transform.get_position(pUVar6);
							pUVar6 = UnityEngine_Component.get_transform(hand);
							if (pUVar6 != null) {
								rotation = UnityEngine_Transform.get_rotation(pUVar6);
								WStack_b0.reserve = 0;
								WStack_b0._44_4_ = 0;
								WStack_b0.insertMag = 0x0;
								WStack_b0.holdStill = false;
								WStack_b0._1_3_ = 0;
								WStack_b0.tag = 0;
								WStack_b0.exactPose = true;
								WStack_b0._25_7_ = 0;
								WStack_b0._16_8_ = (ulong)uVar5 << 0x20;
								WStack_b0.grabWith = hand;
								func_0x026009b8(&WStack_b0.grabWith,hand);
								WStack_b0.tag = 900;
								uVar1 = WStack_b0._0_8_;
								WStack_f0.exactPose = WStack_b0.exactPose;
								WStack_f0._25_7_ = WStack_b0._25_7_;
								WStack_f0.chambered = WStack_b0.chambered;
								WStack_f0._17_3_ = WStack_b0._17_3_;
								WStack_f0.rounds = WStack_b0.rounds;
								WStack_f0.reserve = WStack_b0.reserve;
								WStack_f0._44_4_ = WStack_b0._44_4_;
								WStack_f0.grabWith = WStack_b0.grabWith;
								WStack_f0.insertMag = WStack_b0.insertMag;
								WStack_f0.holdStill = WStack_b0.holdStill;
								WStack_f0._1_3_ = WStack_b0._1_3_;
								WStack_f0.tag = 900;
								WStack_b0._0_8_ = uVar1;
								x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_00,pSVar2,UVar12,rotation,&WStack_f0);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								pMVar9 = 0x0;
								bVar3 = UnityEngine_Object.op_Equality(x,null);
								if (bVar3) {
									return false;
								}
								if (hand._Held_k__BackingField == null) {
									if (x == null) goto LAB_0287d9b4;
									Wardraft_Interaction_HandGrabber.ForceGrab(hand, x._Grabbable_k__BackingField,pMVar9);
								}
								pWVar7 = Wardraft_Holster_AmmoPouch_TypeInfo;
								if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
									pWVar7 = func_0x02600b6c();
								}
								iVar4 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar7);
								if (iVar4 == 1) {
									this._Remaining_k__BackingField = this._Remaining_k__BackingField + -1;
								}
								pWVar7 = Wardraft_Holster_AmmoPouch_TypeInfo;
								if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
									pWVar7 = func_0x02600b6c();
								}
								iVar4 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar7);
								if (iVar4 == 2) {
									if (pWStack_80 == null) goto LAB_0287d9b4;
									uVar5 = pWStack_80._SpareRounds_k__BackingField - uVar5;
									pWStack_80._SpareRounds_k__BackingField = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
								}
								__this_01 = this.tracked;
								this._Pulled_k__BackingField = this._Pulled_k__BackingField + 1;
								uStack_b8 = 0;
								iStack_b4 = 0;
								pWStack_c0 = x;
								func_0x026009b8(&pWStack_c0,x);
								iStack_b4 = this.orderCounter;
								this.orderCounter = iStack_b4 + 1;
								pMVar9 = Method_System_Collections_Generic_List<AmmoPouch_Tracked>_Add__;
								uStack_b8 = 0xbf800000;
								if (__this_01 != null) {
									item.looseSince = -1.0;
									item.item = pWStack_c0;
									item.order = iStack_b4;
									pWVar10 = __this_01._items;
									__this_01._version = __this_01._version + 1;
									if (pWVar10 != null) {
										uVar5 = __this_01._size;
										if (uVar5 < (uint)pWVar10.Length) {
											__this_01._size = uVar5 + 1;
											pWVar10[(int)uVar5].item = pWStack_c0;
											pWVar10[(int)uVar5].looseSince = -1.0;
											pWVar10[(int)uVar5].order = iStack_b4;
											func_0x026009b8(pWVar10.m_Items + (int)uVar5,0);
										}
										else {
											System_Collections_Generic_List<AmmoPouch_Tracked>.AddWithResize(__this_01,item, *(MethodInfo_35E1498 **) (*(long *)(*(long *)(pMVar9 + 0x20) + 0xc0) + 0x70));
										}
										if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar8 = Wardraft_Holster_HolsterSettings.Get();
										if (pWVar8 != null) {
											fVar11 = pWVar8.drawAmplitude;
											pWVar8 = Wardraft_Holster_HolsterSettings.Get();
											if (pWVar8 != null) {
												Wardraft_Interaction_HandGrabber.Haptic(hand,fVar11 * 0.8,pWVar8.drawDuration,method_03);
												pUVar6 = UnityEngine_Component.get_transform(hand);
												if (pUVar6 != null) {
													UVar12 = UnityEngine_Transform.get_position(pUVar6);
													Wardraft_Holster_AmmoPouch.PlayPouchSound(UVar12,method_00);
													return true;
												}
											}
										}
									}
								}
							}
						}
						goto LAB_0287d9b4;
					}
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	public static int get_PouchSoundsPlayed()
	{
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PouchSoundsPlayed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField = value;
		return;
	}

	public static void PlayPouchSound(Vector3 at)
	{
		int iVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar2 != null) {
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.pouchSound,at,1.0,1,pWVar2.soundRolloff);
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.pouchLayer,at,1.0,1,pWVar2.soundRolloff);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._PouchSoundsPlayed_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_PutBackSoundsPlayed()
	{
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PutBackSoundsPlayed(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField = value;
		return;
	}

	public static void PlayPutBackSound(Vector3 at)
	{
		int iVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Holster_HolsterSettings.Get();
		if (pWVar2 != null) {
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.putBackSound,at,1.0,1,pWVar2.soundRolloff);
			Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar2.putBackLayer,at,1.0,1,pWVar2.soundRolloff);
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Holster_AmmoPouch._PutBackSoundsPlayed_k__BackingField = iVar1 + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Hook()
	{
		System_Action_Vector3__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Vector3__o *pSVar5;
		System_Action_NetworkedGrabbable__o **ppSVar6;
		System_Action_Vector3__o **ppSVar7;
		Wardraft_Holster_AmmoPouch_StaticFields *pWVar8;
		System_Action_NetworkedGrabbable__o *value;
		System_Action_Vector3__o *this;
		System_Action_Vector3__o *a;
		Wardraft_Holster_AmmoPouch___c_o *pWVar9;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
		if (pWVar8.hooked != false) {
			return;
		}
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar8 = Wardraft_Holster_AmmoPouch_TypeInfo.static_fields;
		}
		pWVar8.hooked = true;
		if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		value = Wardraft_Holster_AmmoPouch_<>c.__9__98_0;
		if (value == null) {
			if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Holster_AmmoPouch_<>c.__9;
			value =  func_0x02600c80(System_Action<NetworkedGrabbable>_TypeInfo);
			System_Action<object>.ctor(value,pWVar9, (longlong)Method_Wardraft_Holster_AmmoPouch_<>c_<Hook>b__98_0__, 0x0);
			ppSVar6 = &Wardraft_Holster_AmmoPouch_<>c.__9__98_0;
			*ppSVar6 = value;
			func_0x026009b8(ppSVar6,value);
		}
		if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_Items_NetworkedGrabbable.add_RemotePouchPull(value);
		if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this = Wardraft_Holster_AmmoPouch_<>c.__9__98_1;
		if (this == null) {
			if ((Wardraft_Holster_AmmoPouch_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Holster_AmmoPouch_<>c.__9;
			this = func_0x02600c80(System_Action<Vector3>_TypeInfo);
			System_Action<Vector3>.ctor(this,pWVar9, (longlong)Method_Wardraft_Holster_AmmoPouch_<>c_<Hook>b__98_1__, 0x0);
			ppSVar7 = &Wardraft_Holster_AmmoPouch_<>c.__9__98_1;
			*ppSVar7 = this;
			func_0x026009b8(ppSVar7,this);
		}
		if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Network_Items_NetworkedGrabbable.RemotePouchPutBack;
		do {
			pSVar3 = System_Delegate.Combine(a,this);
			pSVar1 = System_Action<Vector3>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Vector3>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Network_Items_NetworkedGrabbable_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Network_Items_NetworkedGrabbable. RemotePouchPutBack,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	public bool TryRelease(HandGrabber hand, IHandInteractable held)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		byte bVar4;
		bool bVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Weapons_Magazine_o *mag;
		Wardraft_Holster_AmmoPouch_c *pWVar8;
		Wardraft_Weapons_Gun_o *x;
		MethodInfo *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar9;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_IHandInteractable_o *method_03;
		MethodInfo *in_x5;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		float fVar10;
		UnityEngine_Vector3_o UVar11;

		method_03 = held;
		bVar5 = Wardraft_Holster_AmmoPouch.Mine(this,hand,method_03);
		if ((bVar5) && (held != null)) {
			bVar4 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if ((bVar4 <= (held.klass._2).naturalAligment) && ((held.klass._2).typeHierarchy[(ulong)bVar4 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = UnityEngine_Object.op_Equality(held,null);
				if (!bVar5) {
					if ((hand == null) || (pUVar7 = UnityEngine_Component.get_transform(hand), pUVar7 == null)) {
		LAB_0287e16c:
						ThrowNullReferenceException();
					}
					UVar11 = UnityEngine_Transform.get_position(pUVar7);
					bVar5 = Wardraft_Holster_AmmoPouch.InZone(this,UVar11,method_01);
					if (bVar5) {
						if (held == null) goto LAB_0287e16c;
						item =  UnityEngine_Component.GetComponent<object>(held,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
						__this_00 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						mag =  UnityEngine_Component.GetComponent<object>(held,  Method_UnityEngine_Component_GetComponent<Magazine>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar5 = UnityEngine_Object.op_Equality(mag,null);
						if (!bVar5) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(item,null);
							if (__this_00 == null) {
								return false;
							}
							if (bVar5) {
								return false;
							}
							bVar5 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_00,item);
							if (bVar5) {
								if (mag != null) {
									iVar1 = mag._Rounds_k__BackingField;
									iVar2 = mag.capacity;
									pWVar8 = Wardraft_Holster_AmmoPouch_TypeInfo;
									if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
										pWVar8 = func_0x02600b6c();
									}
									iVar6 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar8);
									if (iVar6 == 2) {
										x = Wardraft_Holster_AmmoPouch.PutBackTarget(this,hand,item,mag,__this_00,in_x5);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar5 = UnityEngine_Object.op_Equality(x,null);
										if (bVar5) {
											return false;
										}
									}
									else {
										x = 0x0;
									}
									uVar3 = mag._Rounds_k__BackingField;
									pUVar7 = UnityEngine_Component.get_transform(hand);
									if (pUVar7 != null) {
										UVar11 = UnityEngine_Transform.get_position(pUVar7);
										bVar5 = Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,item);
										if (!bVar5) {
											return false;
										}
										pWVar8 = Wardraft_Holster_AmmoPouch_TypeInfo;
										if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
											pWVar8 = func_0x02600b6c();
										}
										Wardraft_Holster_AmmoPouch.PlayPutBackSound(UVar11,pWVar8);
										iVar6 = Wardraft_Holster_AmmoPouch.get_Mode(method_00);
										if ((iVar2 <= iVar1) && (iVar6 == 1)) {
											if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar9 = Wardraft_Holster_HolsterSettings.Get();
											if (pWVar9 == null) goto LAB_0287e16c;
											iVar1 = pWVar9.limitedCount;
											if (this._Remaining_k__BackingField + 1 <= iVar1) {
												iVar1 = this._Remaining_k__BackingField + 1;
											}
											this._Remaining_k__BackingField = iVar1;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar5 = UnityEngine_Object.op_Inequality(x,null);
										if (bVar5) {
											if (x == null) goto LAB_0287e16c;
											uVar3 = x._SpareRounds_k__BackingField + (uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU));
											if (0xfffe < (int)uVar3) {
												uVar3 = 0xffff;
											}
											x._SpareRounds_k__BackingField = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
										}
										this._PutBack_k__BackingField = this._PutBack_k__BackingField + 1;
										if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar9 = Wardraft_Holster_HolsterSettings.Get();
										if (pWVar9 != null) {
											fVar10 = pWVar9.zoneTickAmplitude;
											pWVar9 = Wardraft_Holster_HolsterSettings.Get();
											if (pWVar9 != null) {
												Wardraft_Interaction_HandGrabber.Haptic(hand,fVar10 + fVar10, pWVar9.zoneTickDuration + pWVar9.zoneTickDuration,method_02);
												return true;
											}
										}
									}
								}
								goto LAB_0287e16c;
							}
						}
					}
				}
			}
		}
		return false;
	}

	private Gun PutBackTarget(HandGrabber hand, NetworkedGrabbable item, Magazine mag, ItemNetwork net)
	{
		bool bVar1;
		Wardraft_Interaction_HandGrabber_o *hand_00;
		Wardraft_Weapons_Gun_o *gun;
		System_String_o *value;
		System_String_o *b;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Gun_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *method_00;
		UnityEngine_Object_o *x_00;

		method_00 = item;
		hand_00 = Wardraft_Holster_AmmoPouch.Other(this,hand,method_00);
		pMVar3 = extraout_x1;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo);
			pMVar3 = extraout_x1_00;
		}
		gun = Wardraft_Holster_AmmoPouch.HeldGun(hand_00,pMVar3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(gun,null);
		pWVar2 = 0x0;
		if (!bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(mag,null);
			if (bVar1) {
				return 0x0;
			}
			pMVar3 = extraout_x1_01;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_02;
			}
			value = Wardraft_Holster_AmmoPouch.AmmoKeyFor(gun,pMVar3);
			bVar1 = System_String.IsNullOrEmpty(value);
			pMVar3 = extraout_x1_03;
			if (!bVar1) {
				if (net == null) goto LAB_0287e344;
				b = Wardraft_Network_Items_ItemNetwork.RuntimeKey(net,item);
				bVar1 = System_String.op_Equality(value,b);
				pMVar3 = extraout_x1_04;
				if (bVar1) {
					return gun;
				}
			}
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar3 = extraout_x1_05;
			}
			x = Wardraft_Holster_AmmoPouch.AcceptedType(gun,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pWVar2 = 0x0;
			if (bVar1) {
				if (mag == null) {
		LAB_0287e344:
					ThrowNullReferenceException();
				}
				x_00 = mag.type;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x_00,x);
				pWVar2 = gun;
				if (!bVar1) {
					pWVar2 = 0x0;
				}
			}
		}
		return pWVar2;
	}

	private void Update()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Holster_AmmoPouch_c *pWVar4;
		System_Collections_Generic_List_AmmoPouch_Tracked__o *pSVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Holster_HolsterSettings_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		int iVar7;
		float fVar8;
		float fVar9;
		Wardraft_Holster_AmmoPouch_Tracked_o WVar10;
		Wardraft_Holster_AmmoPouch_Tracked_o WVar11;
		Wardraft_Holster_AmmoPouch_Tracked_o value;

		value._8_8_ = in_x3;
		if ((bRam0000000005e09d23 & 1) == 0) {
			func_0x02600a0c(&Wardraft_Holster_AmmoPouch_TypeInfo);
			bRam0000000005e09d23 = 1;
			method = extraout_x1;
			value._8_8_ = in_x3;
		}
		pWVar4 = Wardraft_Holster_AmmoPouch_TypeInfo;
		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			pWVar4 =  func_0x02600b6c(Wardraft_Holster_AmmoPouch_TypeInfo,method);
		}
		iVar2 = Wardraft_Holster_AmmoPouch.get_Side(pWVar4);
		if (iVar2 != this.builtSide) {
			Wardraft_Holster_AmmoPouch.BuildVisual(this,method_00);
		}
		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		Wardraft_Holster_AmmoPouch.ZoneHint(this,this.leftHand,0,value._8_8_);
		Wardraft_Holster_AmmoPouch.ZoneHint(this,this.rightHand,1,value._8_8_);
		__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		fVar8 = UnityEngine_Time.get_time();
		pSVar5 = this.tracked;
		if (pSVar5 != null) {
			iVar2 = pSVar5._size + -1;
			if (iVar2 < 0) {
				iVar7 = 0;
		LAB_0287e990:
				do {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Holster_HolsterSettings.Get();
					if (pWVar6 == null) goto LAB_0287e9dc;
					if (iVar7 <= (int)(pWVar6.maxLoose & (pWVar6.maxLoose >> 0x1f ^ 0xffffffffU))) {
						return;
					}
					pSVar5 = this.tracked;
					if (pSVar5 == null) goto LAB_0287e9dc;
					iVar2 = 0;
					iVar3 = -1;
					while (iVar2 < pSVar5._size) {
						WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(pSVar5,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
						if (WVar10.looseSince < 0.0) goto LAB_0287e968;
						if (iVar3 < 0) {
		LAB_0287e964:
							iVar3 = iVar2;
						}
						else {
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar11 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar3,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (WVar10.looseSince < WVar11.looseSince) goto LAB_0287e964;
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar11 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar3,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (WVar10.looseSince == WVar11.looseSince) {
								if (this.tracked == null) goto LAB_0287e9dc;
								WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
								if (this.tracked == null) goto LAB_0287e9dc;
								WVar11 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar3,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
								if (WVar10.order < WVar11.order) goto LAB_0287e964;
							}
						}
		LAB_0287e968:
						pSVar5 = this.tracked;
						iVar2 = iVar2 + 1;
						if (pSVar5 == null) goto LAB_0287e9dc;
					}
					if (iVar3 < 0) {
						return;
					}
					Wardraft_Holster_AmmoPouch.Expire(this,__this_00,iVar3,value._8_8_);
					iVar7 = iVar7 + -1;
				} while( true );
			}
			iVar7 = 0;
			do {
				WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(pSVar5,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
				item = WVar10.item;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(item,null);
				if ((__this_00 == null) || (bVar1)) {
		LAB_0287e7cc:
					if (this.tracked == null) break;
					System_Collections_Generic_List<AmmoPouch_Tracked>.RemoveAt(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_RemoveAt__);
				}
				else {
					method_01 = 0x0;
					bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_00,item);
					if (!bVar1) goto LAB_0287e7cc;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Holster_AmmoPouch.IsLoose(__this_00,item,method_01);
					fVar9 = -1.0;
					if (bVar1) {
						pWVar4 = Wardraft_Holster_AmmoPouch_TypeInfo;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							pWVar4 = func_0x02600b6c();
						}
						iVar3 = Wardraft_Holster_AmmoPouch.get_Mode(pWVar4);
						if (iVar3 == 2) goto LAB_0287e7cc;
						fVar9 = WVar10.looseSince;
						if (WVar10.looseSince < 0.0) {
							fVar9 = fVar8;
						}
					}
					if (this.tracked == null) break;
					value._8_8_ = (WVar10._8_8_ & 0xffffffff00000000 | (ulong)(uint)fVar9);
					value.item = item;
					System_Collections_Generic_List<AmmoPouch_Tracked>.set_Item(this.tracked,iVar2,value,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_set_Item__);
					if (bVar1) {
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Holster_HolsterSettings.Get();
						if (pWVar6 == null) break;
						if (pWVar6.looseLifetime <= fVar8 - fVar9) {
							Wardraft_Holster_AmmoPouch.Expire(this,__this_00,iVar2,value._8_8_);
						}
						else {
							iVar7 = iVar7 + 1;
						}
					}
				}
				iVar2 = iVar2 + -1;
				if (iVar2 < 0) goto LAB_0287e990;
				pSVar5 = this.tracked;
			} while (pSVar5 != null);
		}
		LAB_0287e9dc:
		ThrowNullReferenceException();
	}

	private void ZoneHint(HandGrabber hand, int index)
	{
		byte bVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Holster_HolsterSettings_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		System_Boolean_array *pSVar4;
		Wardraft_Interaction_Grabbable_o *g;
		float amplitude;
		UnityEngine_Vector3_o world;
		Wardraft_Weapons_Gun_o *pWStack_48;
		System_String_o *pSStack_38;

		pSStack_38 = 0x0;
		pWStack_48 = 0x0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar2) {
			return;
		}
		if ((hand == null) || (__this_00 = UnityEngine_Component.get_transform(hand), __this_00 == null)) goto LAB_0287e63c;
		world = UnityEngine_Transform.get_position(__this_00);
		bVar2 = Wardraft_Holster_AmmoPouch.InZone(this,world,method_00);
		if (bVar2) {
			g = hand._Held_k__BackingField;
			if (g != null) {
				bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if ((bVar1 <= (g.klass._2).naturalAligment) && ((g.klass._2).typeHierarchy[(ulong)bVar1 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(g,null);
					if ((bVar2) && (bVar2 = Wardraft_Holster_AmmoPouch.WouldTake(this,hand,g,method), bVar2)) goto LAB_0287e56c;
				}
				goto LAB_0287e51c;
			}
			bVar2 = Wardraft_Holster_AmmoPouch.CanPull(this,hand,&pSStack_38,&pWStack_48,in_x4);
			if (!bVar2) goto LAB_0287e51c;
		LAB_0287e56c:
			pSVar4 = this.wasInside;
			if (pSVar4 == null) goto LAB_0287e63c;
			if ((uint)pSVar4.Length <= (uint)index) goto LAB_0287e640;
			if (pSVar4[index] == false) {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Holster_HolsterSettings.Get();
					if (pWVar3 == null) goto LAB_0287e63c;
					amplitude = pWVar3.zoneTickAmplitude;
					pWVar3 = Wardraft_Holster_HolsterSettings.Get();
					if (pWVar3 == null) goto LAB_0287e63c;
					Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar3.zoneTickDuration,method_01);
					this._ZoneTicks_k__BackingField = this._ZoneTicks_k__BackingField + 1;
				}
			}
			bVar2 = true;
		}
		else {
		LAB_0287e51c:
			bVar2 = false;
		}
		pSVar4 = this.wasInside;
		if (pSVar4 == null) {
		LAB_0287e63c:
			ThrowNullReferenceException();
		}
		if ((uint)index < (uint)pSVar4.Length) {
			pSVar4[index] = bVar2;
			return;
		}
		LAB_0287e640:
		ThrowIndexOutOfRangeException();
	}

	private bool WouldTake(HandGrabber hand, Grabbable g)
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		Wardraft_Weapons_Magazine_o *mag;
		Wardraft_Holster_AmmoPouch_c *method_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Weapons_Gun_o *pWVar4;
		MethodInfo *in_x5;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;

		mag =  UnityEngine_Component.GetComponent<object>(g, Method_UnityEngine_Component_GetComponent<Magazine>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(mag,null);
		if (!bVar1) {
			method_00 = Wardraft_Holster_AmmoPouch_TypeInfo;
			if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_Holster_AmmoPouch.get_Mode(method_00);
			if (iVar3 != 2) {
				return true;
			}
			__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			item =  UnityEngine_Component.GetComponent<object>(g,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
			if (__this_00 != null) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(item,null);
				if ((bVar1) && (bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_00,item), bVar1)) {
					pWVar4 = Wardraft_Holster_AmmoPouch.PutBackTarget(this,hand,item,mag,__this_00,in_x5);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = FUN_0546718c(pWVar4,0);
					return (bool)(~bVar2 & 1);
				}
			}
		}
		return false;
	}

	private void TickLoose()
	{
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_AmmoPouch_Tracked__o *pSVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Holster_AmmoPouch_c *method_00;
		Wardraft_Holster_HolsterSettings_o *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		int iVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		Wardraft_Holster_AmmoPouch_Tracked_o WVar9;
		Wardraft_Holster_AmmoPouch_Tracked_o WVar10;
		Wardraft_Holster_AmmoPouch_Tracked_o value;

		value._8_8_ = in_x3;
		if ((bRam0000000005e09d26 & 1) == 0) {
			func_0x02600a0c(&Wardraft_Holster_AmmoPouch_TypeInfo);
			func_0x02600a0c(&Method_System_Collections_Generic_List<AmmoPouch_Tracked>_RemoveAt__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Count__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
			func_0x02600a0c(&Method_System_Collections_Generic_List<AmmoPouch_Tracked>_set_Item__);
			func_0x02600a0c(&UnityEngine_Object_TypeInfo);
			bRam0000000005e09d26 = 1;
			method = extraout_x1;
			value._8_8_ = in_x3;
		}
		__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		fVar7 = UnityEngine_Time.get_time();
		pSVar3 = this.tracked;
		if (pSVar3 != null) {
			iVar5 = pSVar3._size + -1;
			if (iVar5 < 0) {
				iVar6 = 0;
		LAB_0287e990:
				do {
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Holster_HolsterSettings.Get();
					if (pWVar4 == null) goto LAB_0287e9dc;
					if (iVar6 <= (int)(pWVar4.maxLoose & (pWVar4.maxLoose >> 0x1f ^ 0xffffffffU))) {
						return;
					}
					pSVar3 = this.tracked;
					if (pSVar3 == null) goto LAB_0287e9dc;
					iVar5 = 0;
					iVar2 = -1;
					while (iVar5 < pSVar3._size) {
						WVar9 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(pSVar3,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
						if (WVar9.looseSince < 0.0) goto LAB_0287e968;
						if (iVar2 < 0) {
		LAB_0287e964:
							iVar2 = iVar5;
						}
						else {
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar9 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (WVar9.looseSince < WVar10.looseSince) goto LAB_0287e964;
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar9 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (this.tracked == null) goto LAB_0287e9dc;
							WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
							if (WVar9.looseSince == WVar10.looseSince) {
								if (this.tracked == null) goto LAB_0287e9dc;
								WVar9 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
								if (this.tracked == null) goto LAB_0287e9dc;
								WVar10 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,iVar2,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
								if (WVar9.order < WVar10.order) goto LAB_0287e964;
							}
						}
		LAB_0287e968:
						pSVar3 = this.tracked;
						iVar5 = iVar5 + 1;
						if (pSVar3 == null) goto LAB_0287e9dc;
					}
					if (iVar2 < 0) {
						return;
					}
					Wardraft_Holster_AmmoPouch.Expire(this,__this_00,iVar2,value._8_8_);
					iVar6 = iVar6 + -1;
				} while( true );
			}
			iVar6 = 0;
			do {
				WVar9 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(pSVar3,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
				item = WVar9.item;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(item,null);
				if ((__this_00 == null) || (bVar1)) {
		LAB_0287e7cc:
					if (this.tracked == null) break;
					System_Collections_Generic_List<AmmoPouch_Tracked>.RemoveAt(this.tracked,iVar5,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_RemoveAt__);
				}
				else {
					method_01 = 0x0;
					bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_00,item);
					if (!bVar1) goto LAB_0287e7cc;
					if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Holster_AmmoPouch.IsLoose(__this_00,item,method_01);
					fVar8 = -1.0;
					if (bVar1) {
						method_00 = Wardraft_Holster_AmmoPouch_TypeInfo;
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						iVar2 = Wardraft_Holster_AmmoPouch.get_Mode(method_00);
						if (iVar2 == 2) goto LAB_0287e7cc;
						fVar8 = WVar9.looseSince;
						if (WVar9.looseSince < 0.0) {
							fVar8 = fVar7;
						}
					}
					if (this.tracked == null) break;
					value._8_8_ = (WVar9._8_8_ & 0xffffffff00000000 | (ulong)(uint)fVar8);
					value.item = item;
					System_Collections_Generic_List<AmmoPouch_Tracked>.set_Item(this.tracked,iVar5,value,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_set_Item__);
					if (bVar1) {
						if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Holster_HolsterSettings.Get();
						if (pWVar4 == null) break;
						if (pWVar4.looseLifetime <= fVar7 - fVar8) {
							Wardraft_Holster_AmmoPouch.Expire(this,__this_00,iVar5,value._8_8_);
						}
						else {
							iVar6 = iVar6 + 1;
						}
					}
				}
				iVar5 = iVar5 + -1;
				if (iVar5 < 0) goto LAB_0287e990;
				pSVar3 = this.tracked;
			} while (pSVar3 != null);
		}
		LAB_0287e9dc:
		ThrowNullReferenceException();
	}

	private static bool IsLoose(ItemNetwork net, NetworkedGrabbable item)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Interaction_Grabbable_o *this;

		if ((item != null) && (this = item._Grabbable_k__BackingField, this != null))
		{
			bVar1 = Wardraft_Interaction_Grabbable.get_IsHeld(this,item);
			if ((bVar1) || ((this._IsAttached_k__BackingField != false || (this._HeldElsewhere_k__BackingField != false)))) {
				bVar1 = false;
			}
			else {
				if (net == null) goto LAB_0287ec24;
				if (net._Active_k__BackingField == false) {
					bVar1 = true;
				}
				else {
					iVar2 = Wardraft_Network_Items_ItemNetwork.OwnedByOther(net,item);
					bVar1 = iVar2 == 0;
				}
			}
			return bVar1;
		}
		LAB_0287ec24:
		ThrowNullReferenceException();
	}

	private void Expire(ItemNetwork net, int index)
	{
		bool bVar1;
		Wardraft_Holster_AmmoPouch_Tracked_o WVar2;

		if (this.tracked != null) {
			WVar2 = System_Collections_Generic_List<AmmoPouch_Tracked>.get_Item(this.tracked,index,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_get_Item__);
			if (this.tracked != null) {
				System_Collections_Generic_List<AmmoPouch_Tracked>.RemoveAt(this.tracked,index,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_RemoveAt__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(WVar2.item,null);
				if (bVar1) {
					if (net == null) goto LAB_0287ed18;
					bVar1 = Wardraft_Network_Items_ItemNetwork.Despawn(net,WVar2.item);
					if (bVar1) {
						this._Expired_k__BackingField = this._Expired_k__BackingField + 1;
					}
				}
				return;
			}
		}
		LAB_0287ed18:
		ThrowNullReferenceException();
	}

	public int get_TrackedCount()
	{
		undefined1 auVar1 [16];

		auVar1._8_8_ = method;
		auVar1._0_8_ = this;
		if (this.tracked != null) {
			return this.tracked._size;
		}
		ThrowNullReferenceException(auVar1._0_8_,auVar1._8_8_);
	}

	public int get_LooseCount()
	{
		Il2CppObject *x;
		float fVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined8 uStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;
		undefined8 uStack_48;

		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._list = 0x0;
		uStack_48 = 0;
		SStack_60._current = 0x0;
		if (this.tracked != null) {
			System_Collections_Generic_List<AmmoPouch_Tracked>.GetEnumerator(&SStack_80,this.tracked,  Method_System_Collections_Generic_List<AmmoPouch_Tracked>_GetEnumerator__);
			iVar3 = 0;
			SStack_60._index = SStack_80._index;
			SStack_60._version = SStack_80._version;
			SStack_60._list = SStack_80._list;
			uStack_48 = uStack_68;
			SStack_60._current = SStack_80._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<AmmoPouch_Tracked>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AmmoPouch_Tracked>_MoveNext__), x = SStack_60._current, bVar2) {
				fVar1 = (float)uStack_48;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				iVar3 = iVar3 + (uint)(0.0 <= fVar1 && bVar2);
			}
			System_Collections_Generic_List_Enumerator<AmmoPouch_Tracked>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AmmoPouch_Tracked>_Dispose__);
			return iVar3;
		}
		ThrowNullReferenceException(0,method);
	}

	public void .ctor()
	{
		System_Collections_Generic_List_AmmoPouch_Tracked__o *__this_00;
		System_Boolean_array *pSVar1;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<AmmoPouch_Tracked>_TypeInfo,method);
		System_Collections_Generic_List<AmmoPouch_Tracked>.ctor(__this_00, Method_System_Collections_Generic_List<AmmoPouch_Tracked>__ctor__);
		this.tracked = __this_00;
		func_0x026009b8(&this.tracked,__this_00);
		pSVar1 = func_0x02600adc(bool___TypeInfo,2);
		this.wasInside = pSVar1;
		func_0x026009b8();
		this.zoneYawFrame = -1;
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
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_AmmoPouch__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<AmmoPouch>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<AmmoPouch>__ctor__);
		ppSVar4 = &Wardraft_Holster_AmmoPouch.Local;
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
}

