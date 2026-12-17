// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
[RequireComponent(typeof(Grabbable))]
public class Grenade : MonoBehaviour, IOwnLanding // TypeDefIndex: 97
{
	// Fields
	[SerializeField]
	private Transform pin; // 0x20
	[SerializeField]
	private Transform spoon; // 0x28
	[CompilerGenerated]
	private GrenadeState <State>k__BackingField; // 0x30
	[CompilerGenerated]
	private Grabbable <Grabbable>k__BackingField; // 0x38
	[CompilerGenerated]
	private NetworkedGrabbable <Item>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <Thrower>k__BackingField; // 0x48
	[CompilerGenerated]
	private bool <Bounced>k__BackingField; // 0x4C
	[CompilerGenerated]
	private float <LiveSince>k__BackingField; // 0x50
	private CombatNetwork combat; // 0x58
	private CombatNetwork hooked; // 0x60
	public static readonly List<Grenade> All; // 0x0
	private float explodeAt; // 0x68
	private Rigidbody body; // 0x70

	// Properties
	public GrenadeState State { get; set; }
	public Grabbable Grabbable { get; set; }
	public NetworkedGrabbable Item { get; set; }
	public int Thrower { get; set; }
	public float FuseLeft { get; }
	public bool Bounced { get; set; }
	public float LiveSince { get; set; }
	public Transform Pin { get; }
	public Transform Spoon { get; }
	public CombatNetwork Combat { get; set; }
	private static ExplosiveSettings S { get; }
	private int ItemId { get; }
	private int LocalActor { get; }
	private bool Online { get; }
	public bool SimulatedHere { get; }

	// Methods

	[CompilerGenerated]
	public GrenadeState get_State()
	{
		return this._State_k__BackingField;
	}

	[CompilerGenerated]
	private void set_State(GrenadeState value)
	{
		this._State_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Grabbable get_Grabbable()
	{
		return this._Grabbable_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Grabbable(Grabbable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o **ppWVar4;

		ppWVar4 = &this._Grabbable_k__BackingField;
		*ppWVar4 = value;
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

	[CompilerGenerated]
	public NetworkedGrabbable get_Item()
	{
		return this._Item_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Item(NetworkedGrabbable value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar4;

		ppWVar4 = &this._Item_k__BackingField;
		*ppWVar4 = value;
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

	[CompilerGenerated]
	public int get_Thrower()
	{
		return this._Thrower_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Thrower(int value)
	{
		this._Thrower_k__BackingField = value;
		return;
	}

	public float get_FuseLeft()
	{
		float fVar1;
		float fVar2;

		fVar1 = -1.0;
		if (this._State_k__BackingField == 2) {
			fVar1 = this.explodeAt;
			fVar2 = UnityEngine_Time.get_time();
			fVar1 = fVar1 - fVar2;
			if (fVar1 <= 0.0) {
				fVar1 = 0.0;
			}
		}
		return fVar1;
	}

	[CompilerGenerated]
	public bool get_Bounced()
	{
		return this._Bounced_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Bounced(bool value)
	{
		this._Bounced_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public float get_LiveSince()
	{
		return this._LiveSince_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LiveSince(float value)
	{
		this._LiveSince_k__BackingField = value;
		return;
	}

	public Transform get_Pin()
	{
		return this.pin;
	}

	public Transform get_Spoon()
	{
		return this.spoon;
	}

	public CombatNetwork get_Combat()
	{
		Wardraft_Combat_CombatNetwork_o *pWVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		pWVar1 = this.combat;
		if (pWVar1 == null) {
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			}
			pWVar1 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		}
		return pWVar1;
	}

	public void set_Combat(CombatNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o **ppWVar4;

		ppWVar4 = &this.combat;
		*ppWVar4 = value;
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

	private static ExplosiveSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("ExplosiveSettings", Method_UnityEngine_Resources_Load<ExplosiveSettings>__);
			Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_ExplosiveSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<ExplosiveSettings>__);
				Wardraft_Weapons_ExplosiveSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_ExplosiveSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_ExplosiveSettings.cached;
	}

	private void Awake()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o *pWVar4;
		Wardraft_Interaction_Grabbable_o **ppWVar5;

		pWVar4 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Grabbable>__);
		ppWVar5 = &this._Grabbable_k__BackingField;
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

	private void OnEnable()
	{
		uint uVar1;
		System_Action_int__int__float__c *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_object__o *__this_00;
		System_Action_HandGrabber__o *pSVar5;
		System_Func_CombatNetwork__int__GrenadeLedger_Copy__o *__this_01;
		System_Func_CombatNetwork__int__GrenadeLedger_Copy__o **ppSVar6;
		Wardraft_Combat_CombatNetwork_o *pWVar7;
		System_Action_int__o *pSVar8;
		System_Action_int__int__float__o *pSVar9;
		System_Delegate_o *pSVar10;
		long lVar11;
		System_Action_int__int__float__o *pSVar12;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Object_array *pSVar13;
		Wardraft_Interaction_Grabbable_o *pWVar14;
		Wardraft_Combat_CombatNetwork_o **ppWVar15;
		System_Action_int__int__float__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar16;

		if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Grenade_TypeInfo,method);
		}
		pMVar3 = Method_System_Collections_Generic_List<Grenade>_Add__;
		__this_00 =  Wardraft_Weapons_Grenade.All;
		if (__this_00 == null) {
		LAB_026cb734:
			ThrowNullReferenceException();
		}
		pSVar13 = __this_00._items;
		__this_00._version = __this_00._version + 1;
		if (pSVar13 == null) goto LAB_026cb734;
		uVar1 = __this_00._size;
		if (uVar1 < (uint)pSVar13.Length) {
			__this_00._size = uVar1 + 1;
			pSVar13[(int)uVar1] = this;
			func_0x026009b8(pSVar13.m_Items + (int)uVar1,this);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(__this_00,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
		}
		pWVar14 = this._Grabbable_k__BackingField;
		pSVar5 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Grenade_OnReleased__,null);
		if (pWVar14 == null) goto LAB_026cb734;
		Wardraft_Interaction_Grabbable.add_Released(pWVar14,pSVar5);
		pWVar14 = this._Grabbable_k__BackingField;
		pSVar5 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Grenade_OnGrabbed__,null);
		if (pWVar14 == null) goto LAB_026cb734;
		Wardraft_Interaction_Grabbable.add_Grabbed(pWVar14,pSVar5);
		__this_01 =  func_0x02600c80(System_Func<CombatNetwork,_int,_GrenadeLedger_Copy>_TypeInfo);
		System_Func<object,_int,_GrenadeLedger_Copy>.ctor(__this_01,0x0, (longlong)Method_Wardraft_Weapons_Grenade_Lookup__,null);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_CombatNetwork.GrenadeLookup;
		*ppSVar6 = __this_01;
		func_0x026009b8(ppSVar6,__this_01);
		pWVar7 = Wardraft_Weapons_Grenade.get_Combat(this,method_00);
		ppWVar15 = &this.hooked;
		pWVar16 = *ppWVar15;
		if (pWVar16 != pWVar7) {
			if (pWVar16 != null) {
				pSVar8 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar8,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeArmed(pWVar16,pSVar8);
				pWVar16 = this.hooked;
				pSVar9 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar9,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar16 == null) goto LAB_026cb8d8;
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeFuse(pWVar16,pSVar9);
			}
			*ppWVar15 = pWVar7;
			func_0x026009b8(ppWVar15,pWVar7);
			pWVar7 = *ppWVar15;
			if (pWVar7 != null) {
				pSVar8 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar8,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.add_RemoteGrenadeArmed(pWVar7,pSVar8);
				pWVar7 = this.hooked;
				pSVar9 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar9,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar7 != null) {
					a = pWVar7.RemoteGrenadeFuse;
					do {
						pSVar10 = System_Delegate.Combine(a,pSVar9);
						pSVar2 = System_Action<int,_int,_float>_TypeInfo;
						if (pSVar10 == null) {
							lVar11 = 0;
						}
						else {
							lVar11 = func_0x02600b70(pSVar10,System_Action<int,_int,_float>_TypeInfo);
							if (lVar11 == 0) {
								ThrowInvalidCastException(pSVar10,pSVar2);
							}
						}
						pSVar12 =  func_0x025c3720(&pWVar7.RemoteGrenadeFuse,lVar11,a);
						bVar4 = a != pSVar12;
						a = pSVar12;
					} while (bVar4);
					return;
				}
		LAB_026cb8d8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static GrenadeLedger.Copy Lookup(CombatNetwork core, int id)
	{
		Il2CppObject *this;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_Combat_CombatNetwork_o *pWVar3;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Combat_GrenadeLedger_Copy_o WVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		undefined8 uStack_70;
		int iStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		iStack_68 = 0;
		uStack_70 = 0;
		if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Weapons_Grenade.All;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,__this_00, Method_System_Collections_Generic_List<Grenade>_GetEnumerator__);
		SStack_60._index = SStack_88._index;
		SStack_60._version = SStack_88._version;
		SStack_60._list = SStack_88._list;
		SStack_60._current = SStack_88._current;
		do {
			do {
				bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Grenade>_MoveNext__);
				this = SStack_60._current;
				if (!bVar1) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Grenade>_Dispose__);
					uStack_70 = 0;
					iStack_68 = 0;
					goto LAB_026cba80;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(this,null);
			} while (bVar1);
			iVar2 = Wardraft_Weapons_Grenade.get_ItemId(this,method_00);
		} while (((id < 1) || (iVar2 != id)) || (pWVar3 = Wardraft_Weapons_Grenade.get_Combat(this,method_01), pWVar3 != core));
		x = *(Wardraft_Network_Items_NetworkedGrabbable_o **)((long)this + 0x40);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			__this_01 = (*(Wardraft_Network_Items_NetworkedGrabbable_o **)((long)this + 0x40)). _Network_k__BackingField;
		}
		else {
			__this_01 = 0x0;
		}
		uStack_70._0_4_ = (uint)CONCAT11(*(int *)((long)this + 0x30) == 2,1);
		uStack_70 = CONCAT44(*(int *)((long)this + 0x48),(uint)uStack_70);
		iStack_68 = 0;
		iVar2 = 0;
		if (__this_01 != null) {
			if (__this_01._Active_k__BackingField == false) {
				iVar2 = 0;
			}
			else {
				iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(__this_01, *(Wardraft_Network_Items_NetworkedGrabbable_o **)((long)this + 0x40));
			}
		}
		iStack_68 = iVar2;
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<Grenade>_Dispose__);
		LAB_026cba80:
		WVar4.authority = iStack_68;
		WVar4.found = (bool)(char)uStack_70;
		WVar4.live = (bool)(char)((ulong)uStack_70 >> 8);
		WVar4._2_2_ = (short)((ulong)uStack_70 >> 0x10);
		WVar4.runner = (int)((ulong)uStack_70 >> 0x20);
		return WVar4;
	}

	private void OnDisable()
	{
		System_Action_int__int__float__c *pSVar1;
		bool bVar2;
		System_Action_int__o *pSVar3;
		System_Action_int__int__float__o *pSVar4;
		System_Collections_Generic_List_object__o *__this_00;
		System_Action_HandGrabber__o *pSVar5;
		System_Delegate_o *pSVar6;
		long lVar7;
		System_Action_int__int__float__o *pSVar8;
		MethodInfo *extraout_x1;
		Wardraft_Interaction_Grabbable_o *pWVar9;
		Wardraft_Combat_CombatNetwork_o **ppWVar10;
		System_Action_int__int__float__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar11;

		if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Grenade_TypeInfo,method);
		}
		__this_00 =  Wardraft_Weapons_Grenade.All;
		if (__this_00 == null) {
		LAB_026cbd54:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<Grenade>_Remove__);
		pWVar9 = this._Grabbable_k__BackingField;
		pSVar5 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Grenade_OnReleased__,null);
		if (pWVar9 == null) goto LAB_026cbd54;
		Wardraft_Interaction_Grabbable.remove_Released(pWVar9,pSVar5);
		pWVar9 = this._Grabbable_k__BackingField;
		pSVar5 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(pSVar5,this, (longlong)Method_Wardraft_Weapons_Grenade_OnGrabbed__,null);
		if (pWVar9 == null) goto LAB_026cbd54;
		Wardraft_Interaction_Grabbable.remove_Grabbed(pWVar9,pSVar5);
		ppWVar10 = &this.hooked;
		pWVar11 = *ppWVar10;
		if (pWVar11 != null) {
			if (pWVar11 != null) {
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeArmed(pWVar11,pSVar3);
				pWVar11 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar4,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar11 == null) goto LAB_026cb8d8;
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeFuse(pWVar11,pSVar4);
			}
			*ppWVar10 = 0x0;
			func_0x026009b8(ppWVar10,0);
			pWVar11 = *ppWVar10;
			if (pWVar11 != null) {
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.add_RemoteGrenadeArmed(pWVar11,pSVar3);
				pWVar11 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar4,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar11 != null) {
					a = pWVar11.RemoteGrenadeFuse;
					do {
						pSVar6 = System_Delegate.Combine(a,pSVar4);
						pSVar1 = System_Action<int,_int,_float>_TypeInfo;
						if (pSVar6 == null) {
							lVar7 = 0;
						}
						else {
							lVar7 = func_0x02600b70(pSVar6,System_Action<int,_int,_float>_TypeInfo);
							if (lVar7 == 0) {
								ThrowInvalidCastException(pSVar6,pSVar1);
							}
						}
						pSVar8 =  func_0x025c3720(&pWVar11.RemoteGrenadeFuse,lVar7,a);
						bVar2 = a != pSVar8;
						a = pSVar8;
					} while (bVar2);
					return;
				}
		LAB_026cb8d8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private int get_ItemId()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		x = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			iVar2 = this._Item_k__BackingField.itemId;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	private int get_LocalActor()
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_ItemNetwork_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Network_Items_IItemTransport_c *pWVar8;
		Wardraft_Combat_ICombatTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_Items_IItemTransport_o *pWVar12;
		Wardraft_Combat_ICombatTransport_o *pWVar13;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		x = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (this._Item_k__BackingField == null) goto LAB_026cbe10;
			pWVar5 = this._Item_k__BackingField._Network_k__BackingField;
			if ((pWVar5 != null) && (pWVar5._Active_k__BackingField != false)) {
				pWVar12 = pWVar5._Transport_k__BackingField;
				pWVar8 = pWVar12.klass;
				uVar1._0_1_ = (pWVar8._2).rank;
				uVar1._1_1_ = (pWVar8._2).minimumAlignment;
				uVar10 = (ulong)uVar1;
				if (uVar10 != 0) {
					piVar11 = &((pWVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
							pVVar7 = pWVar8.vtable + (*piVar11 + 2);
							goto LAB_0278e104;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Network_Items_IItemTransport_TypeInfo,2);
		LAB_0278e104:
				iVar4 = (*pVVar7.methodPtr)(pWVar12,pVVar7.method);
				return iVar4;
			}
		}
		pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_00);
		if (pWVar6 == null) {
			return 0;
		}
		pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_01);
		if (pWVar6 != null) {
			pWVar13 = pWVar6._Transport_k__BackingField;
			if (pWVar13 == null) {
				return 0;
			}
			pWVar9 = pWVar13.klass;
			uVar2._0_1_ = (pWVar9._2).rank;
			uVar2._1_1_ = (pWVar9._2).minimumAlignment;
			uVar10 = (ulong)uVar2;
			if (uVar10 != 0) {
				piVar11 = &((pWVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
						pVVar7 = pWVar9.vtable + (*piVar11 + 1);
						goto LAB_02bc2f9c;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar13,Wardraft_Combat_ICombatTransport_TypeInfo,1);
		LAB_02bc2f9c:
			iVar4 = (*pVVar7.methodPtr)(pWVar13,pVVar7.method);
			return iVar4;
		}
		LAB_026cbe10:
		ThrowNullReferenceException();
	}

	private bool get_Online()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemNetwork_o *pWVar2;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		x = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			pWVar2 = this._Item_k__BackingField._Network_k__BackingField;
			if (pWVar2 != null) {
				return pWVar2._Active_k__BackingField != false;
			}
		}
		return false;
	}

	public bool get_SimulatedHere()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;

		pWVar4 = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar4,null);
		if (!bVar1) {
			pWVar4 = this._Item_k__BackingField;
			__this_00 = pWVar4._Network_k__BackingField;
			if ((__this_00 != null) && (__this_00._Active_k__BackingField != false)) {
				if (__this_00._Active_k__BackingField == false) {
					bVar1 = true;
				}
				else {
					iVar2 = Wardraft_Network_Items_ItemNetwork.Authority(__this_00,pWVar4);
					iVar3 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_00,method_00);
					bVar1 = iVar2 == iVar3;
				}
				return bVar1;
			}
		}
		return true;
	}

	private void Update()
	{
		bool bVar1;
		int itemId;
		Wardraft_Combat_CombatNetwork_o *pWVar2;
		Wardraft_Weapons_Grenade_c *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar5;
		MethodInfo *in_x2;
		MethodInfo *pMVar6;
		Wardraft_Weapons_Gun_o *pWVar7;
		int iVar8;
		Wardraft_Interaction_HandGrabber_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar9;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		UnityEngine_Object_o *pUVar10;
		Wardraft_Network_Items_NetworkedGun_o *x_00;
		Wardraft_Weapons_Magazine_o *x_01;
		Wardraft_Weapons_MagazineWell_o *x_02;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		float fVar11;
		float fVar12;

		pWVar2 = Wardraft_Weapons_Grenade.get_Combat(this,method);
		Wardraft_Weapons_Grenade.HookCombat(this,pWVar2,in_x2);
		if (this._Grabbable_k__BackingField == null) goto LAB_026cc05c;
		iVar8 = this._State_k__BackingField;
		pMVar5 = extraout_x1_00;
		if (iVar8 == 0) {
			x = this._Grabbable_k__BackingField._Holder_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar6 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			pMVar5 = extraout_x1_01;
			if (bVar1) {
				if (x == null) {
		LAB_026cc05c:
					ThrowNullReferenceException();
				}
				fVar13 = x._TriggerValue_k__BackingField;
				method_00 = Wardraft_Weapons_Grenade_TypeInfo;
				if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
				if (pWVar3 == null) goto LAB_026cc05c;
				pMVar5 = extraout_x1_02;
				if (pWVar3.pinPullTrigger <= fVar13) {
					Wardraft_Weapons_Grenade.PullPin(this,true,pMVar6);
					pMVar5 = extraout_x1_03;
				}
			}
			iVar8 = this._State_k__BackingField;
		}
		if (((iVar8 != 2) || (bVar1 = Wardraft_Weapons_Grenade.get_SimulatedHere(this,pMVar5), !bVar1)) || (fVar13 = UnityEngine_Time.get_time(), fVar13 < this.explodeAt)) {
			return;
		}
		pMVar5 = extraout_x1_04;
		if (this._State_k__BackingField == 3) {
			return;
		}
		this._State_k__BackingField = 3;
		pWVar2 = Wardraft_Weapons_Grenade.get_Combat(this,pMVar5);
		pUVar10 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
		if (bVar1) {
			if (this.body == null) goto LAB_026cc47c;
			UVar14 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
			fVar12 = UVar14.z;
			fVar11 = UVar14.y;
			fVar13 = UVar14.x;
			pMVar5 = extraout_x1_06;
		}
		else {
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 == null) goto LAB_026cc47c;
			UVar14 = UnityEngine_Transform.get_position(__this_00);
			fVar12 = UVar14.z;
			fVar11 = UVar14.y;
			fVar13 = UVar14.x;
			pMVar5 = extraout_x1_07;
		}
		if (pWVar2 != null) {
			iVar8 = this._Thrower_k__BackingField;
			itemId = Wardraft_Weapons_Grenade.get_ItemId(this,pMVar5);
			UVar14.y = fVar11;
			UVar14.x = fVar13;
			UVar14.z = fVar12;
			Wardraft_Combat_CombatNetwork.Explode(pWVar2,UVar14,iVar8,itemId);
		}
		pWVar9 = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar1) {
			pWVar9 = this._Item_k__BackingField;
			if (pWVar9 == null) goto LAB_026cc47c;
			__this_01 = pWVar9._Network_k__BackingField;
			if ((__this_01 != null) && (bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_01,pWVar9), bVar1)) {
				pWVar9 = this._Item_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
				if (bVar1) {
					return;
				}
				if ((pWVar9 == null) || (__this_01.runtime == null)) goto LAB_02796464;
				bVar1 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_01.runtime, pWVar9.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
				if (!bVar1) {
					return;
				}
				x_00 = pWVar9._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar1) {
					if ((pWVar9._Gun_k__BackingField == null) || (pWVar7 = pWVar9._Gun_k__BackingField.gun, pWVar7 == null)) goto LAB_02796464;
					x_02 = pWVar7.magazineWell;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x_02,null);
					pUVar10 = 0x0;
					if (bVar1) {
						if (x_02 == null) goto LAB_02796464;
						x_01 = x_02._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(x_01,null);
						pUVar10 = 0x0;
						if (bVar1) {
							if (x_02._Current_k__BackingField == null) goto LAB_02796464;
							pUVar10 =  UnityEngine_Component.GetComponent<object>(x_02._Current_k__BackingField,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pUVar10,null);
					if ((bVar1) && (((pUVar10 == 0x0 || (__this_01.runtime == null)) || (bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( __this_01.runtime,*(int *)&pUVar10[1].monitor, (Il2CppObject **)&stack0xffffffffffffffc0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__), bVar1)))) goto LAB_02796464;
				}
				if (__this_01.runtime != null) {
					iVar8 = pWVar9.itemId;
					pMVar5 = &stack0xffffffffffffffc8;
					pMVar6 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
					bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( __this_01.runtime,iVar8,(Il2CppObject **)pMVar5,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
					if (!bVar1) {
						Wardraft_Network_Items_ItemNetwork.DestroyLocal(__this_01,pWVar9,pMVar5);
						Wardraft_Network_Items_ItemNetwork.SendDespawn(__this_01,iVar8,-1,pMVar6);
						return;
					}
				}
		LAB_02796464:
				ThrowNullReferenceException();
			}
		}
		pUVar4 = UnityEngine_Component.get_gameObject(this);
		if (pUVar4 != null) {
			if (pcRam0000000005e1ae08 == (code *)0x0) {
				pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			(*pcRam0000000005e1ae08)(pUVar4,0);
			return;
		}
		LAB_026cc47c:
		ThrowNullReferenceException();
	}

	public void PullPin(bool local)
	{
		ushort uVar1;
		bool bVar2;
		uint v;
		Wardraft_Weapons_Grenade_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		VirtualInvokeData *pVVar7;
		System_Byte_array *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar9;
		Wardraft_Combat_ICombatTransport_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		UnityEngine_Transform_o *pUVar13;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *pWVar14;
		Wardraft_Combat_ICombatTransport_o *pWVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o dir;

		pWVar3 = this;
		if (this._State_k__BackingField != 0) {
			return;
		}
		this._State_k__BackingField = 1;
		if (this._Grabbable_k__BackingField == null) goto LAB_026cc2d0;
		pUVar13 = this.pin;
		pWVar14 = this._Grabbable_k__BackingField._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
		pWVar14 = this;
		if (bVar2) {
			pWVar3 = 0x1;
			if (this._Grabbable_k__BackingField == null) goto LAB_026cc2d0;
			pWVar14 = this._Grabbable_k__BackingField._Holder_k__BackingField;
			if (pWVar14 == null) {
				pWVar3 = 0x0;
				goto LAB_026cc2d0;
			}
		}
		pUVar4 = UnityEngine_Component.get_transform(pWVar14);
		pWVar3 = 0x0;
		if (pUVar4 != null) {
			UVar16 = UnityEngine_Transform.get_right(pUVar4);
			pMVar9 = extraout_x1;
			if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar9 = extraout_x1_00;
			}
			Wardraft_Weapons_Grenade.PopOff(pUVar13,UVar16,1.2,pMVar9);
			pUVar4 = this.spoon;
			pUVar13 = UnityEngine_Component.get_transform(this);
			pWVar3 = 0x0;
			if (pUVar13 != null) {
				UVar16 = UnityEngine_Transform.get_forward(pUVar13);
				pUVar13 = UnityEngine_Component.get_transform(this);
				pWVar3 = 0x0;
				if (pUVar13 != null) {
					UVar17 = UnityEngine_Transform.get_up(pUVar13);
					dir.x = UVar16.x + UVar17.x * 0.6;
					dir.y = UVar16.y + UVar17.y * 0.6;
					dir.z = UVar16.z + UVar17.z * 0.6;
					Wardraft_Weapons_Grenade.PopOff(pUVar4,dir,2.4,method_01);
					pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
					pWVar3 = 0x0;
					if (pWVar5 != null) {
						set = pWVar5.pinPull;
						pUVar13 = UnityEngine_Component.get_transform(this);
						pWVar3 = 0x0;
						if (pUVar13 != null) {
							UVar16 = UnityEngine_Transform.get_position(pUVar13);
							bVar2 = Wardraft_Audio_SfxPool.Play(set,UVar16,1.0,1);
							pWVar3 = (ulong)bVar2;
							if (this._Grabbable_k__BackingField != null) {
								pWVar14 = this._Grabbable_k__BackingField._Holder_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
								pMVar9 = extraout_x1_01;
								if (bVar2) {
									pWVar3 = 0x1;
									if (this._Grabbable_k__BackingField == null) goto LAB_026cc2d0;
									pWVar14 = this._Grabbable_k__BackingField._Holder_k__BackingField;
									pWVar3 = 0x0;
									if (pWVar14 == null) goto LAB_026cc2d0;
									Wardraft_Interaction_HandGrabber.Haptic(pWVar14,0.35,0.05);
									pMVar9 = extraout_x1_02;
								}
								if (!local) {
									return;
								}
								bVar2 = Wardraft_Weapons_Grenade.get_Online(this,pMVar9);
								if (!bVar2) {
									return;
								}
								pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_02);
								if (pWVar6 == null) {
									return;
								}
								pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_03);
								v = Wardraft_Weapons_Grenade.get_ItemId(this,method_04);
								pWVar3 = (ulong)v;
								if (pWVar6 != null) {
									if (pWVar6.writer != null) {
										Wardraft_Network_Items_NetWriter.Clear(pWVar6.writer);
										if (pWVar6.writer != null) {
											Wardraft_Network_Items_NetWriter.ItemId(pWVar6.writer,v);
											if (pWVar6.writer != null) {
												pSVar8 = Wardraft_Network_Items_NetWriter.ToArray(pWVar6.writer);
												pMVar9 = 0xa8;
												bVar2 = Wardraft_Combat_CombatNetwork.get_Online(pWVar6,pMVar9);
												if (bVar2) {
													pWVar15 = pWVar6._Transport_k__BackingField;
													pWVar10 = pWVar15.klass;
													uVar1._0_1_ = (pWVar10._2).rank;
													uVar1._1_1_ = (pWVar10._2).minimumAlignment;
													uVar11 = (ulong)uVar1;
													if (uVar11 != 0) {
														piVar12 = &((pWVar10._1).interfaceOffsets).offset;
														do {
															if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
																pVVar7 = pWVar10.vtable + (*piVar12 + 3);
																goto LAB_02bc4f08;
															}
															uVar11 = uVar11 - 1;
															piVar12 = piVar12 + 4;
														} while (uVar11 != 0);
													}
													pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar15,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
													(*pVVar7.methodPtr)(pWVar15,0xa8,pSVar8,0,pVVar7.method);
													pWVar6._MessagesSent_k__BackingField = pWVar6._MessagesSent_k__BackingField + 1;
												}
												return;
											}
										}
									}
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		LAB_026cc2d0:
		ThrowNullReferenceException(pWVar3);
	}

	private static void PopOff(Transform part, Vector3 dir, float speed)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_GameObject_o *this;
		Il2CppObject *pIVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_StaticFields *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o rotation;

		fVar7 = dir.z;
		fVar6 = dir.y;
		fVar9 = dir.x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(part,null);
		if (bVar1) {
			return;
		}
		if ((part != null) && (pUVar2 = UnityEngine_Component.get_gameObject(part), pUVar2 != null)) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (!bVar1) {
				return;
			}
			pUVar2 = UnityEngine_Component.get_gameObject(part);
			UVar12 = UnityEngine_Transform.get_position(part);
			rotation = UnityEngine_Transform.get_rotation(part);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar2 =  UnityEngine_Object.Instantiate<object>(pUVar2,UVar12,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if (pUVar2 != null) {
				UnityEngine_GameObject.set_layer(pUVar2,10);
				this = UnityEngine_Component.get_gameObject(part);
				if (this != null) {
					UnityEngine_GameObject.SetActive(this,false);
					pIVar3 = UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<FlyingDebris>__);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar5 = SQRT(fVar7 * fVar7 + fVar9 * fVar9 + fVar6 * fVar6);
					if (fVar5 <= 1e-05) {
						pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar8._0_4_ = (pUVar4.zeroVector).x;
						uVar8._4_4_ = (pUVar4.zeroVector).y;
						fVar7 = (pUVar4.zeroVector).z;
					}
					else {
						uVar8 = CONCAT44(fVar6 / fVar5,fVar9 / fVar5);
						fVar7 = fVar7 / fVar5;
					}
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar10 = (pUVar4.upVector).x;
					uVar11 = (pUVar4.upVector).y;
					fVar9 = (pUVar4.upVector).z;
					UVar12 = UnityEngine_Random.get_insideUnitSphere();
					if (pIVar3 != null) {
						pIVar3[2].klass =  CONCAT44((float)((ulong)uVar8 >> 0x20) * speed + (float)uVar11 * 1.2 + UVar12.y * 0.4,(float)uVar8 * speed + (float)uVar10 * 1.2 + UVar12.x * 0.4);
						*(float *)&pIVar3[2].monitor = fVar7 * speed + fVar9 * 1.2 + UVar12.z * 0.4;
						UVar12 = UnityEngine_Random.get_insideUnitSphere();
						*(float *)((long)&pIVar3[2].monitor + 4) = UVar12.x * 18.0;
						*(float *)&pIVar3[3].klass = UVar12.y * 18.0;
						*(float *)((long)&pIVar3[3].klass + 4) = UVar12.z * 18.0;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnGrabbed(HandGrabber hand)
	{
		return;
	}

	private void OnReleased(HandGrabber hand)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Weapons_Grenade_c *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		VirtualInvokeData *pVVar6;
		System_Byte_array *pSVar7;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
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
		MethodInfo *extraout_x1_00;
		MethodInfo *method_11;
		Wardraft_Combat_ICombatTransport_c *pWVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Combat_ICombatTransport_o *pWVar11;
		float fVar12;
		double dVar13;
		float fVar14;
		double dVar15;
		double dStack_38;

		if (this._State_k__BackingField == 2) {
			bVar2 = Wardraft_Weapons_Grenade.get_SimulatedHere(this,hand);
			if (!bVar2) {
				return;
			}
			iVar3 = Wardraft_Weapons_Grenade.get_LocalActor(this,method_02);
			this._Thrower_k__BackingField = iVar3;
			bVar2 = Wardraft_Weapons_Grenade.get_Online(this,method_03);
			if (!bVar2) {
				return;
			}
			pWVar5 = Wardraft_Weapons_Grenade.get_Combat(this,method_04);
			if (pWVar5 == null) {
				return;
			}
			pWVar5 = Wardraft_Weapons_Grenade.get_Combat(this,method_05);
			iVar3 = Wardraft_Weapons_Grenade.get_ItemId(this,method_06);
			fVar14 = -1.0;
			if (this._State_k__BackingField == 2) {
				fVar14 = this.explodeAt;
				fVar12 = UnityEngine_Time.get_time();
				fVar14 = fVar14 - fVar12;
				if (fVar14 <= 0.0) {
					fVar14 = 0.0;
				}
			}
			if (pWVar5 == null) goto LAB_026cc8c4;
		}
		else {
			if (this._State_k__BackingField != 1) {
				return;
			}
			method_00 = Wardraft_Weapons_Grenade_TypeInfo;
			if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
			if (pWVar4 == null) {
		LAB_026cc8c4:
				ThrowNullReferenceException();
			}
			fVar14 = pWVar4.fuseSeconds;
			iVar3 = Wardraft_Weapons_Grenade.get_LocalActor(this,method_01);
			this._State_k__BackingField = 2;
			this._Thrower_k__BackingField = iVar3;
			fVar12 = UnityEngine_Time.get_time();
			this._LiveSince_k__BackingField = fVar12;
			fVar12 = UnityEngine_Time.get_time();
			this.explodeAt = fVar12 + fVar14;
			bVar2 = Wardraft_Weapons_Grenade.get_Online(this,method_07);
			if ((!bVar2) || (pWVar5 = Wardraft_Weapons_Grenade.get_Combat(this,method_08), pWVar5 == null)) {
				return;
			}
			pWVar5 = Wardraft_Weapons_Grenade.get_Combat(this,method_09);
			iVar3 = Wardraft_Weapons_Grenade.get_ItemId(this,method_10);
		}
		if (pWVar5.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.Clear(pWVar5.writer);
		if (pWVar5.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.ItemId(pWVar5.writer,iVar3);
		__this_00 = pWVar5.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar15 = (double)(fVar14 * 1000.0);
		dVar13 = (double)func_0x05699b50(dVar15,&dStack_38);
		if (0.0 <= fVar14 * 1000.0) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_02bd3cf4;
			}
			dStack_38 = (double)(long)(dVar15 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_02bd3cf4:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar13;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar15 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar3 = (int)dStack_38;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (__this_00 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_00,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			if (pWVar5.writer != null) {
				pSVar7 = Wardraft_Network_Items_NetWriter.ToArray(pWVar5.writer);
				method_11 = 0xa9;
				bVar2 = Wardraft_Combat_CombatNetwork.get_Online(pWVar5,method_11);
				if (bVar2) {
					pWVar11 = pWVar5._Transport_k__BackingField;
					pWVar8 = pWVar11.klass;
					uVar1._0_1_ = (pWVar8._2).rank;
					uVar1._1_1_ = (pWVar8._2).minimumAlignment;
					uVar9 = (ulong)uVar1;
					if (uVar9 != 0) {
						piVar10 = &((pWVar8._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
								pVVar6 = pWVar8.vtable + (*piVar10 + 3);
								goto LAB_02bc4f08;
							}
							uVar9 = uVar9 - 1;
							piVar10 = piVar10 + 4;
						} while (uVar9 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar11,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
					(*pVVar6.methodPtr)(pWVar11,0xa9,pSVar7,0,pVVar6.method);
					pWVar5._MessagesSent_k__BackingField = pWVar5._MessagesSent_k__BackingField + 1;
				}
				return;
			}
		}
		LAB_02bd3d88:
		ThrowNullReferenceException();
	}

	private void GoLive(float fuse, int thrower, bool local)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_CombatNetwork_o *pWVar4;
		VirtualInvokeData *pVVar5;
		System_Byte_array *pSVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *method_04;
		Wardraft_Combat_ICombatTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Combat_ICombatTransport_o *pWVar10;
		float fVar11;
		double dVar12;
		double dVar13;
		double dStack_38;

		this._State_k__BackingField = 2;
		this._Thrower_k__BackingField = thrower;
		fVar11 = UnityEngine_Time.get_time();
		this._LiveSince_k__BackingField = fVar11;
		fVar11 = UnityEngine_Time.get_time();
		this.explodeAt = fVar11 + fuse;
		if (((!local) || (bVar2 = Wardraft_Weapons_Grenade.get_Online(this,method_00), !bVar2)) || (pWVar4 = Wardraft_Weapons_Grenade.get_Combat(this,method_01), pWVar4 == null)) {
			return;
		}
		pWVar4 = Wardraft_Weapons_Grenade.get_Combat(this,method_02);
		iVar3 = Wardraft_Weapons_Grenade.get_ItemId(this,method_03);
		if (pWVar4.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.Clear(pWVar4.writer);
		if (pWVar4.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.ItemId(pWVar4.writer,iVar3);
		__this_00 = pWVar4.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)(fuse * 1000.0);
		dVar12 = (double)func_0x05699b50(dVar13,&dStack_38);
		if (0.0 <= fuse * 1000.0) {
			if (dVar12 == 0.5) {
				dVar12 = 1.0;
				goto LAB_02bd3cf4;
			}
			dStack_38 = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar12 == -0.5) {
			dVar12 = -1.0;
		LAB_02bd3cf4:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar12;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar13 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar3 = (int)dStack_38;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (__this_00 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_00,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			if (pWVar4.writer != null) {
				pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(pWVar4.writer);
				method_04 = 0xa9;
				bVar2 = Wardraft_Combat_CombatNetwork.get_Online(pWVar4,method_04);
				if (bVar2) {
					pWVar10 = pWVar4._Transport_k__BackingField;
					pWVar7 = pWVar10.klass;
					uVar1._0_1_ = (pWVar7._2).rank;
					uVar1._1_1_ = (pWVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar1;
					if (uVar8 != 0) {
						piVar9 = &((pWVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
								pVVar5 = pWVar7.vtable + (*piVar9 + 3);
								goto LAB_02bc4f08;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
					(*pVVar5.methodPtr)(pWVar10,0xa9,pSVar6,0,pVVar5.method);
					pWVar4._MessagesSent_k__BackingField = pWVar4._MessagesSent_k__BackingField + 1;
				}
				return;
			}
		}
		LAB_02bd3d88:
		ThrowNullReferenceException();
	}

	private void OnCollisionEnter(Collision c)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Weapons_Grenade_c *pWVar4;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		VirtualInvokeData *pVVar7;
		System_Byte_array *pSVar8;
		UnityEngine_Collision_o *extraout_x1;
		UnityEngine_Collision_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_05;
		Wardraft_Combat_ICombatTransport_c *pWVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Combat_ICombatTransport_o *pWVar12;
		float fVar13;
		float fVar14;
		double dVar15;
		double dVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		double dStack_38;

		method_00 = c;
		if (((this._State_k__BackingField != 2) || (this._Bounced_k__BackingField != false)) || (bVar2 = Wardraft_Weapons_Grenade.get_SimulatedHere(this,method_00), !bVar2))
		{
			return;
		}
		if (this._Grabbable_k__BackingField == null) {
		LAB_026ccb54:
			ThrowNullReferenceException();
		}
		bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(this._Grabbable_k__BackingField);
		if (bVar2) {
			return;
		}
		if (c == null) goto LAB_026ccb54;
		UVar18 = UnityEngine_Collision.get_relativeVelocity(c);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Weapons_Grenade_TypeInfo;
		if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar4);
		if (pWVar5 == null) goto LAB_026ccb54;
		if (SQRT(UVar18.z * UVar18.z + UVar18.x * UVar18.x + UVar18.y * UVar18.y) < pWVar5.bounceMinSpeed) {
			return;
		}
		this._Bounced_k__BackingField = true;
		fVar13 = UnityEngine_Time.get_time();
		fVar17 = this.explodeAt;
		pWVar4 = Wardraft_Weapons_Grenade_TypeInfo;
		if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar4);
		if (pWVar5 == null) goto LAB_026ccb54;
		fVar17 = fVar17 - pWVar5.bounceCut;
		fVar14 = fVar13 + 0.05;
		if (fVar13 + 0.05 <= fVar17) {
			fVar14 = fVar17;
		}
		this.explodeAt = fVar14;
		bVar2 = Wardraft_Weapons_Grenade.get_Online(this,method_01);
		if (!bVar2) {
			return;
		}
		pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_02);
		if (pWVar6 == null) {
			return;
		}
		pWVar6 = Wardraft_Weapons_Grenade.get_Combat(this,method_03);
		iVar3 = Wardraft_Weapons_Grenade.get_ItemId(this,method_04);
		fVar13 = -1.0;
		if (this._State_k__BackingField == 2) {
			fVar13 = this.explodeAt;
			fVar17 = UnityEngine_Time.get_time();
			fVar13 = fVar13 - fVar17;
			if (fVar13 <= 0.0) {
				fVar13 = 0.0;
			}
		}
		if (pWVar6 == null) goto LAB_026ccb54;
		if (pWVar6.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.Clear(pWVar6.writer);
		if (pWVar6.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.ItemId(pWVar6.writer,iVar3);
		__this_00 = pWVar6.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar16 = (double)(fVar13 * 1000.0);
		dVar15 = (double)func_0x05699b50(dVar16,&dStack_38);
		if (0.0 <= fVar13 * 1000.0) {
			if (dVar15 == 0.5) {
				dVar15 = 1.0;
				goto LAB_02bd3cf4;
			}
			dStack_38 = (double)(long)(dVar16 + 0.5);
		}
		else if (dVar15 == -0.5) {
			dVar15 = -1.0;
		LAB_02bd3cf4:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar15;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar16 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar3 = (int)dStack_38;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (__this_00 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_00,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			if (pWVar6.writer != null) {
				pSVar8 = Wardraft_Network_Items_NetWriter.ToArray(pWVar6.writer);
				method_05 = 0xa9;
				bVar2 = Wardraft_Combat_CombatNetwork.get_Online(pWVar6,method_05);
				if (bVar2) {
					pWVar12 = pWVar6._Transport_k__BackingField;
					pWVar9 = pWVar12.klass;
					uVar1._0_1_ = (pWVar9._2).rank;
					uVar1._1_1_ = (pWVar9._2).minimumAlignment;
					uVar10 = (ulong)uVar1;
					if (uVar10 != 0) {
						piVar11 = &((pWVar9._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
								pVVar7 = pWVar9.vtable + (*piVar11 + 3);
								goto LAB_02bc4f08;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar12,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
					(*pVVar7.methodPtr)(pWVar12,0xa9,pSVar8,0,pVVar7.method);
					pWVar6._MessagesSent_k__BackingField = pWVar6._MessagesSent_k__BackingField + 1;
				}
				return;
			}
		}
		LAB_02bd3d88:
		ThrowNullReferenceException();
	}

	public void Explode()
	{
		int iVar1;
		bool bVar2;
		int itemId;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		Wardraft_Weapons_Gun_o *pWVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar6;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		UnityEngine_Object_o *pUVar7;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Weapons_Magazine_o *x_00;
		Wardraft_Weapons_MagazineWell_o *x_01;
		float fVar8;
		UnityEngine_Vector3_o UVar11;
		float fVar9;
		float fVar10;

		if (this._State_k__BackingField == 3) {
			return;
		}
		this._State_k__BackingField = 3;
		__this_00 = Wardraft_Weapons_Grenade.get_Combat(this,method);
		pUVar7 = this.body;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this.body == null) goto LAB_026cc47c;
			UVar11 = UnityEngine_Rigidbody.get_worldCenterOfMass(this.body);
			fVar10 = UVar11.z;
			fVar9 = UVar11.y;
			fVar8 = UVar11.x;
			pMVar4 = extraout_x1_00;
		}
		else {
			__this_01 = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) goto LAB_026cc47c;
			UVar11 = UnityEngine_Transform.get_position(__this_01);
			fVar10 = UVar11.z;
			fVar9 = UVar11.y;
			fVar8 = UVar11.x;
			pMVar4 = extraout_x1_01;
		}
		if (__this_00 != null) {
			iVar1 = this._Thrower_k__BackingField;
			itemId = Wardraft_Weapons_Grenade.get_ItemId(this,pMVar4);
			UVar11.y = fVar9;
			UVar11.x = fVar8;
			UVar11.z = fVar10;
			Wardraft_Combat_CombatNetwork.Explode(__this_00,UVar11,iVar1,itemId);
		}
		pWVar6 = this._Item_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (bVar2) {
			pWVar6 = this._Item_k__BackingField;
			if (pWVar6 == null) goto LAB_026cc47c;
			__this_02 = pWVar6._Network_k__BackingField;
			if ((__this_02 != null) && (bVar2 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_02,pWVar6), bVar2)) {
				pWVar6 = this._Item_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
				if (bVar2) {
					return;
				}
				if ((pWVar6 == null) || (__this_02.runtime == null)) goto LAB_02796464;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_02.runtime, pWVar6.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
				if (!bVar2) {
					return;
				}
				x = pWVar6._Gun_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					if ((pWVar6._Gun_k__BackingField == null) || (pWVar5 = pWVar6._Gun_k__BackingField.gun, pWVar5 == null)) goto LAB_02796464;
					x_01 = pWVar5.magazineWell;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
					pUVar7 = 0x0;
					if (bVar2) {
						if (x_01 == null) goto LAB_02796464;
						x_00 = x_01._Current_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
						pUVar7 = 0x0;
						if (bVar2) {
							if (x_01._Current_k__BackingField == null) goto LAB_02796464;
							pUVar7 =  UnityEngine_Component.GetComponent<object>(x_01._Current_k__BackingField,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
						}
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
					if ((bVar2) && (((pUVar7 == 0x0 || (__this_02.runtime == null)) || (bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( __this_02.runtime,*(int *)&pUVar7[1].monitor, (Il2CppObject **)&stack0xffffffffffffffc0,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__), bVar2)))) goto LAB_02796464;
				}
				if (__this_02.runtime != null) {
					iVar1 = pWVar6.itemId;
					pMVar4 = &stack0xffffffffffffffc8;
					method_00 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( __this_02.runtime,iVar1,(Il2CppObject **)pMVar4,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
					if (!bVar2) {
						Wardraft_Network_Items_ItemNetwork.DestroyLocal(__this_02,pWVar6,pMVar4);
						Wardraft_Network_Items_ItemNetwork.SendDespawn(__this_02,iVar1,-1,method_00);
						return;
					}
				}
		LAB_02796464:
				ThrowNullReferenceException();
			}
		}
		pUVar3 = UnityEngine_Component.get_gameObject(this);
		if (pUVar3 != null) {
			if (pcRam0000000005e1ae08 == (code *)0x0) {
				pcRam0000000005e1ae08 = (code *)func_0x026009d0(&UNK_01187218 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			(*pcRam0000000005e1ae08)(pUVar3,0);
			return;
		}
		LAB_026cc47c:
		ThrowNullReferenceException();
	}

	private void HookCombat(CombatNetwork c)
	{
		System_Action_int__int__float__c *pSVar1;
		bool bVar2;
		System_Action_int__o *pSVar3;
		System_Action_int__int__float__o *pSVar4;
		System_Delegate_o *pSVar5;
		long lVar6;
		System_Action_int__int__float__o *pSVar7;
		Wardraft_Combat_CombatNetwork_o **ppWVar8;
		System_Action_int__int__float__o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar9;

		ppWVar8 = &this.hooked;
		pWVar9 = *ppWVar8;
		if (pWVar9 != c) {
			if (pWVar9 != null) {
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeArmed(pWVar9,pSVar3);
				pWVar9 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar4,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar9 == null) goto LAB_026cb8d8;
				Wardraft_Combat_CombatNetwork.remove_RemoteGrenadeFuse(pWVar9,pSVar4);
			}
			*ppWVar8 = c;
			func_0x026009b8(ppWVar8,c);
			pWVar9 = *ppWVar8;
			if (pWVar9 != null) {
				pSVar3 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar3,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteArmed__,null);
				Wardraft_Combat_CombatNetwork.add_RemoteGrenadeArmed(pWVar9,pSVar3);
				pWVar9 = this.hooked;
				pSVar4 =  func_0x02600c80(System_Action<int,_int,_float>_TypeInfo);
				System_Action<int,_int,_float>.ctor(pSVar4,this, (longlong)Method_Wardraft_Weapons_Grenade_OnRemoteFuse__,null);
				if (pWVar9 != null) {
					a = pWVar9.RemoteGrenadeFuse;
					do {
						pSVar5 = System_Delegate.Combine(a,pSVar4);
						pSVar1 = System_Action<int,_int,_float>_TypeInfo;
						if (pSVar5 == null) {
							lVar6 = 0;
						}
						else {
							lVar6 = func_0x02600b70(pSVar5,System_Action<int,_int,_float>_TypeInfo);
							if (lVar6 == 0) {
								ThrowInvalidCastException(pSVar5,pSVar1);
							}
						}
						pSVar7 =  func_0x025c3720(&pWVar9.RemoteGrenadeFuse,lVar6,a);
						bVar2 = a != pSVar7;
						a = pSVar7;
					} while (bVar2);
					return;
				}
		LAB_026cb8d8:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnRemoteArmed(int id)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Weapons_Grenade_o *pWVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_HandGrabber_o *pWVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o dir;

		iVar2 = Wardraft_Weapons_Grenade.get_ItemId(this,(ulong)(uint)id);
		if ((id < 1) || (iVar2 != id)) {
			return;
		}
		pWVar3 = this;
		if (this._State_k__BackingField != 0) {
			return;
		}
		this._State_k__BackingField = 1;
		if (this._Grabbable_k__BackingField == null) goto LAB_026cc2d0;
		pUVar6 = this.pin;
		pWVar7 = this._Grabbable_k__BackingField._Holder_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
		pWVar7 = this;
		if (bVar1) {
			pWVar3 = 0x1;
			if (this._Grabbable_k__BackingField == null) goto LAB_026cc2d0;
			pWVar7 = this._Grabbable_k__BackingField._Holder_k__BackingField;
			if (pWVar7 == null) {
				pWVar3 = 0x0;
				goto LAB_026cc2d0;
			}
		}
		pUVar4 = UnityEngine_Component.get_transform(pWVar7);
		pWVar3 = 0x0;
		if (pUVar4 != null) {
			UVar8 = UnityEngine_Transform.get_right(pUVar4);
			method_01 = extraout_x1;
			if ((Wardraft_Weapons_Grenade_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_01 = extraout_x1_00;
			}
			Wardraft_Weapons_Grenade.PopOff(pUVar6,UVar8,1.2,method_01);
			pUVar4 = this.spoon;
			pUVar6 = UnityEngine_Component.get_transform(this);
			pWVar3 = 0x0;
			if (pUVar6 != null) {
				UVar8 = UnityEngine_Transform.get_forward(pUVar6);
				pUVar6 = UnityEngine_Component.get_transform(this);
				pWVar3 = 0x0;
				if (pUVar6 != null) {
					UVar9 = UnityEngine_Transform.get_up(pUVar6);
					dir.x = UVar8.x + UVar9.x * 0.6;
					dir.y = UVar8.y + UVar9.y * 0.6;
					dir.z = UVar8.z + UVar9.z * 0.6;
					Wardraft_Weapons_Grenade.PopOff(pUVar4,dir,2.4,method_02);
					pWVar5 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
					pWVar3 = 0x0;
					if (pWVar5 != null) {
						set = pWVar5.pinPull;
						pUVar6 = UnityEngine_Component.get_transform(this);
						pWVar3 = 0x0;
						if (pUVar6 != null) {
							UVar8 = UnityEngine_Transform.get_position(pUVar6);
							bVar1 = Wardraft_Audio_SfxPool.Play(set,UVar8,1.0,1);
							pWVar3 = (ulong)bVar1;
							if (this._Grabbable_k__BackingField != null) {
								pWVar7 = this._Grabbable_k__BackingField._Holder_k__BackingField;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
								if (!bVar1) {
									return;
								}
								pWVar3 = 0x1;
								if (this._Grabbable_k__BackingField != null) {
									pWVar7 = this._Grabbable_k__BackingField._Holder_k__BackingField;
									pWVar3 = 0x0;
									if (pWVar7 != null) {
										Wardraft_Interaction_HandGrabber.Haptic(pWVar7,0.35,0.05);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_026cc2d0:
		ThrowNullReferenceException(pWVar3);
	}

	private void OnRemoteFuse(int id, int sender, float left)
	{
		int iVar1;
		MethodInfo *method_00;
		float fVar2;

		method_00 = (ulong)(uint)sender;
		iVar1 = Wardraft_Weapons_Grenade.get_ItemId(this,(ulong)(uint)id);
		if (((0 < id) && (iVar1 == id)) && (iVar1 = this._State_k__BackingField, iVar1 != 3)) {
			if (iVar1 == 0) {
				Wardraft_Weapons_Grenade.PullPin(this,false,method_00);
				iVar1 = this._State_k__BackingField;
			}
			if (iVar1 == 2) {
				fVar2 = UnityEngine_Time.get_time();
				this.explodeAt = fVar2 + left;
				this._Thrower_k__BackingField = sender;
			}
			else {
				this._State_k__BackingField = 2;
				this._Thrower_k__BackingField = sender;
				fVar2 = UnityEngine_Time.get_time();
				this._LiveSince_k__BackingField = fVar2;
				fVar2 = UnityEngine_Time.get_time();
				this.explodeAt = fVar2 + left;
			}
		}
		return;
	}

	public void DebugGoLive(float fuse)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_CombatNetwork_o *pWVar4;
		VirtualInvokeData *pVVar5;
		System_Byte_array *pSVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_04;
		MethodInfo *in_x2;
		Wardraft_Combat_ICombatTransport_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		Wardraft_Combat_ICombatTransport_o *pWVar10;
		float fVar11;
		double dVar12;
		double dVar13;
		double dStack_38;

		if (this._State_k__BackingField == 0) {
			Wardraft_Weapons_Grenade.PullPin(this,true,in_x2);
			method = extraout_x1;
		}
		iVar3 = Wardraft_Weapons_Grenade.get_LocalActor(this,method);
		this._State_k__BackingField = 2;
		this._Thrower_k__BackingField = iVar3;
		fVar11 = UnityEngine_Time.get_time();
		this._LiveSince_k__BackingField = fVar11;
		fVar11 = UnityEngine_Time.get_time();
		this.explodeAt = fVar11 + fuse;
		bVar2 = Wardraft_Weapons_Grenade.get_Online(this,method_00);
		if ((!bVar2) || (pWVar4 = Wardraft_Weapons_Grenade.get_Combat(this,method_01), pWVar4 == null)) {
			return;
		}
		pWVar4 = Wardraft_Weapons_Grenade.get_Combat(this,method_02);
		iVar3 = Wardraft_Weapons_Grenade.get_ItemId(this,method_03);
		if (pWVar4.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.Clear(pWVar4.writer);
		if (pWVar4.writer == null) goto LAB_02bd3d88;
		Wardraft_Network_Items_NetWriter.ItemId(pWVar4.writer,iVar3);
		__this_00 = pWVar4.writer;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)(fuse * 1000.0);
		dVar12 = (double)func_0x05699b50(dVar13,&dStack_38);
		if (0.0 <= fuse * 1000.0) {
			if (dVar12 == 0.5) {
				dVar12 = 1.0;
				goto LAB_02bd3cf4;
			}
			dStack_38 = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar12 == -0.5) {
			dVar12 = -1.0;
		LAB_02bd3cf4:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar12;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar13 + -0.5);
		}
		iVar3 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar3 = (int)dStack_38;
		}
		if (0xfffe < iVar3) {
			iVar3 = 0xffff;
		}
		if (__this_00 != null) {
			Wardraft_Network_Items_NetWriter.UShort(__this_00,(ushort)iVar3 & ((ushort)(iVar3 >> 0x1f) ^ 0xffff));
			if (pWVar4.writer != null) {
				pSVar6 = Wardraft_Network_Items_NetWriter.ToArray(pWVar4.writer);
				method_04 = 0xa9;
				bVar2 = Wardraft_Combat_CombatNetwork.get_Online(pWVar4,method_04);
				if (bVar2) {
					pWVar10 = pWVar4._Transport_k__BackingField;
					pWVar7 = pWVar10.klass;
					uVar1._0_1_ = (pWVar7._2).rank;
					uVar1._1_1_ = (pWVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar1;
					if (uVar8 != 0) {
						piVar9 = &((pWVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
								pVVar5 = pWVar7.vtable + (*piVar9 + 3);
								goto LAB_02bc4f08;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Combat_ICombatTransport_TypeInfo,3);
		LAB_02bc4f08:
					(*pVVar5.methodPtr)(pWVar10,0xa9,pSVar6,0,pVVar5.method);
					pWVar4._MessagesSent_k__BackingField = pWVar4._MessagesSent_k__BackingField + 1;
				}
				return;
			}
		}
		LAB_02bd3d88:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this._LiveSince_k__BackingField = -1.0;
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
		Wardraft_Weapons_Grenade_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<Grenade>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<Grenade>__ctor__);
		Wardraft_Weapons_Grenade.All = this;
		pWVar4 = Wardraft_Weapons_Grenade_TypeInfo.static_fields;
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
}

