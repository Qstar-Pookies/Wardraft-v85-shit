// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Weapons
public class GrenadeBelt : MonoBehaviour // TypeDefIndex: 99
{
	// Fields
	public static readonly List<GrenadeBelt> Local; // 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x20
	[CompilerGenerated]
	private Grenade <Current>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <IsLocal>k__BackingField; // 0x30
	private CombatNetwork combat; // 0x38
	private CombatNetwork hooked; // 0x40
	private ItemNetwork items; // 0x48
	private HandGrabber leftHand; // 0x50
	private HandGrabber rightHand; // 0x58
	private bool puttingAway; // 0x60
	[CompilerGenerated]
	private int <TakenOut>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <PutAway>k__BackingField; // 0x68

	// Properties
	public int Count { get; set; }
	public int Available { get; }
	public Grenade Current { get; set; }
	public bool IsLocal { get; set; }
	public static GrenadeBelt Main { get; }
	public CombatNetwork Combat { get; set; }
	public ItemNetwork Items { get; set; }
	public int TakenOut { get; set; }
	public int PutAway { get; set; }
	private static ExplosiveSettings S { get; }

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

	public int get_Available()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		uint uVar3;
		Wardraft_Weapons_Grenade_o *x;

		iVar1 = this._Count_k__BackingField;
		x = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			uVar3 = (uint)(this._Current_k__BackingField._State_k__BackingField == 0);
		}
		else {
			uVar3 = 0;
		}
		return uVar3 + iVar1;
	}

	[CompilerGenerated]
	public Grenade get_Current()
	{
		return this._Current_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Current(Grenade value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Weapons_Grenade_o **ppWVar4;

		ppWVar4 = &this._Current_k__BackingField;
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

	public static GrenadeBelt get_Main()
	{
		System_Collections_Generic_List_GrenadeBelt__o *pSVar1;
		Wardraft_Weapons_GrenadeBelt_array *pWVar2;

		if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Weapons_GrenadeBelt.Local;
		if (pSVar1 != null) {
			if (pSVar1._size < 1) {
				return 0x0;
			}
			if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar1 = Wardraft_Weapons_GrenadeBelt.Local;
				if (pSVar1 == null) goto LAB_026cd070;
			}
			if (pSVar1._size == 0) {
				FUN_04b71db8(0,0,Method_System_Collections_Generic_List<GrenadeBelt>_get_Item__);
			}
			pWVar2 = pSVar1._items;
			if (pWVar2 != null) {
				if (*(int *)(pWVar2 + 0x18) != 0) {
					return *(Wardraft_Weapons_GrenadeBelt_o **)(pWVar2 + 0x20);
				}
				ThrowIndexOutOfRangeException();
			}
			ThrowNullReferenceException();
		}
		LAB_026cd070:
		ThrowNullReferenceException();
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

	public ItemNetwork get_Items()
	{
		Wardraft_Network_Items_ItemNetwork_o *pWVar1;

		pWVar1 = this.items;
		if (pWVar1 == null) {
			pWVar1 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		return pWVar1;
	}

	public void set_Items(ItemNetwork value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar4;

		ppWVar4 = &this.items;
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
	public int get_TakenOut()
	{
		return this._TakenOut_k__BackingField;
	}

	[CompilerGenerated]
	private void set_TakenOut(int value)
	{
		this._TakenOut_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PutAway()
	{
		return this._PutAway_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PutAway(int value)
	{
		this._PutAway_k__BackingField = value;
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

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *__this_00;
		System_Collections_Generic_List_GrenadeBelt__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Weapons_GrenadeBelt_array *pWVar7;

		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GrenadeBelt_TypeInfo,method);
		}
		__this_00 =  Wardraft_Weapons_GrenadeBelt.Local;
		if (__this_00 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_00,this,  Method_System_Collections_Generic_List<GrenadeBelt>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<GrenadeBelt>_Add__;
			pSVar6 = Wardraft_Weapons_GrenadeBelt.Local;
			if (pSVar6 != null) {
				pWVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pWVar7 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < *(uint *)(pWVar7 + 0x18)) {
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Weapons_GrenadeBelt_o **)pWVar7 = this;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar7 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Weapons_GrenadeBelt_o **)pWVar7 = this;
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
		bool bVar1;
		System_Collections_Generic_List_object__o *__this_00;
		System_Action_o *pSVar2;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		MethodInfo *extraout_x1;
		System_Action_o **ppSVar5;
		Wardraft_Combat_CombatNetwork_o **ppWVar6;
		System_Action_o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar7;

		if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_GrenadeBelt_TypeInfo,method);
		}
		__this_00 =  Wardraft_Weapons_GrenadeBelt.Local;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<GrenadeBelt>_Remove__);
			ppWVar6 = &this.hooked;
			pWVar7 = *ppWVar6;
			if (pWVar7 != null) {
				if (pWVar7 != null) {
					pSVar2 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_Refill__);
					Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar7,pSVar2);
				}
				*ppWVar6 = 0x0;
				func_0x026009b8(ppWVar6,0);
				pWVar7 = *ppWVar6;
				if (pWVar7 != null) {
					pSVar2 = func_0x02600c80(System_Action_TypeInfo);
					System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_Refill__);
					ppSVar5 = &pWVar7.LocalRespawned;
					a = *ppSVar5;
					while ((pSVar3 = System_Delegate.Combine(a,pSVar2), pSVar3 == 0x0 || (pSVar3.klass == System_Action_TypeInfo))) {
						pSVar4 = func_0x025c3720(ppSVar5,pSVar3,a);
						bVar1 = a == pSVar4;
						a = pSVar4;
						if (bVar1) {
							return;
						}
					}
					ThrowInvalidCastException(pSVar3);
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void Refill()
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar3;
		Wardraft_Weapons_Grenade_o **ppWVar4;
		Wardraft_Weapons_Grenade_o *pWVar5;

		ppWVar4 = &this._Current_k__BackingField;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar3 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar1) {
			pWVar5 = *ppWVar4;
			if (pWVar5._State_k__BackingField == 0) {
				Wardraft_Weapons_GrenadeBelt.Remove(this,pWVar5,pMVar3);
			}
		}
		this._Current_k__BackingField = 0x0;
		pMVar3 = func_0x026009b8(ppWVar4,0);
		iVar2 = Wardraft_Weapons_GrenadeRules.LifeAllowance(pMVar3);
		this._Count_k__BackingField = iVar2;
		return;
	}

	public void Empty()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Weapons_Grenade_o **ppWVar2;
		Wardraft_Weapons_Grenade_o *pWVar3;

		ppWVar2 = &this._Current_k__BackingField;
		pWVar3 = *ppWVar2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = *ppWVar2;
			if (pWVar3._State_k__BackingField == 0) {
				Wardraft_Weapons_GrenadeBelt.Remove(this,pWVar3,method_00);
			}
		}
		this._Current_k__BackingField = 0x0;
		func_0x026009b8(ppWVar2,0);
		this._Count_k__BackingField = 0;
		return;
	}

	private void Hook(CombatNetwork c)
	{
		bool bVar1;
		System_Action_o *pSVar2;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o **ppSVar5;
		Wardraft_Combat_CombatNetwork_o **ppWVar6;
		System_Action_o *a;
		Wardraft_Combat_CombatNetwork_o *pWVar7;

		ppWVar6 = &this.hooked;
		pWVar7 = *ppWVar6;
		if (pWVar7 != c) {
			if (pWVar7 != null) {
				pSVar2 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_Refill__);
				Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar7,pSVar2);
			}
			*ppWVar6 = c;
			func_0x026009b8(ppWVar6,c);
			pWVar7 = *ppWVar6;
			if (pWVar7 != null) {
				pSVar2 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar2,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_Refill__);
				ppSVar5 = &pWVar7.LocalRespawned;
				a = *ppSVar5;
				while ((pSVar3 = System_Delegate.Combine(a,pSVar2), pSVar3 == 0x0 || (pSVar3.klass == System_Action_TypeInfo))) {
					pSVar4 = func_0x025c3720(ppSVar5,pSVar3,a);
					bVar1 = a == pSVar4;
					a = pSVar4;
					if (bVar1) {
						return;
					}
				}
				ThrowInvalidCastException(pSVar3);
			}
		}
		return;
	}

	private void Update()
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		byte bVar1;
		undefined8 uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		System_Action_HandGrabber__o *pSVar6;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		UnityEngine_Transform_o *pUVar7;
		Wardraft_Weapons_GrenadeBelt_c *pWVar8;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar9;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		Wardraft_Interaction_HandGrabber_o *__this_01;
		MethodInfo *method_02;
		MethodInfo *in_x2;
		MethodInfo *method_03;
		MethodInfo *pMVar10;
		Wardraft_Weapons_Grenade_o **ppWVar11;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Weapons_Grenade_o *pWVar12;
		Wardraft_Interaction_Grabbable_o *pWVar13;
		UnityEngine_Object_o *x_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_02;
		System_String_o *key;
		UnityEngine_XR_InputDevice_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_b0;

		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		pWVar5 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,method);
		Wardraft_Weapons_GrenadeBelt.Hook(this,pWVar5,in_x2);
		ppWVar11 = &this._Current_k__BackingField;
		pWVar12 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar12,null);
		if ((bVar3) && (*ppWVar11 != null)) {
			*ppWVar11 = 0x0;
			func_0x026009b8(ppWVar11,0);
		}
		pWVar12 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_03 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		pMVar10 = extraout_x1_00;
		if (bVar3) {
			pWVar12 = *ppWVar11;
			if (pWVar12 == null) goto LAB_026cdb34;
			if (pWVar12._State_k__BackingField != 0) {
				pWVar13 = pWVar12._Grabbable_k__BackingField;
				pSVar6 = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
				System_Action<object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_OnCurrentReleased__, 0x0);
				if (pWVar13 == null) goto LAB_026cdb34;
				method_03 = 0x0;
				Wardraft_Interaction_Grabbable.remove_Released(pWVar13,pSVar6);
				*ppWVar11 = 0x0;
				func_0x026009b8(ppWVar11,0);
				pMVar10 = extraout_x1_01;
			}
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_02;
		}
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar10 = extraout_x1_04;
		}
		if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField != false) {
			return;
		}
		pWVar5 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,pMVar10);
		if (pWVar5 != null) {
			pWVar5 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,method_01);
			if (pWVar5 == null) {
		LAB_026cdb34:
				ThrowNullReferenceException();
			}
			if (pWVar5._LocalDead_k__BackingField != false) {
				return;
			}
		}
		if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
		if (bVar3) {
			return;
		}
		bVar3 = Wardraft_Maps_MapState.get_NoGrenades();
		if (bVar3) {
			return;
		}
		Wardraft_Weapons_GrenadeBelt.Button(this,this.rightHand,method_03);
		__this_01 = this.leftHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar3) {
			return;
		}
		if (__this_01 == null) {
		LAB_026cdc98:
			ThrowNullReferenceException();
		}
		if (__this_01._SecondaryButtonPressedThisFrame_k__BackingField == false) {
			return;
		}
		if (__this_01._Held_k__BackingField == null) {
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
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
			if (bVar3) {
				return;
			}
			if (__this_01 == null) goto LAB_026ce098;
			if ((__this_01._Held_k__BackingField == null) && (0 < this._Count_k__BackingField)) {
				pWVar12 = this._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
				if (!bVar3) {
					__this_02 = this.items;
					if (__this_02 == null) {
						__this_02 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						if (__this_02 == null) {
							return;
						}
					}
					pWVar8 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
					if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
						pWVar8 = func_0x02600b6c();
					}
					pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar8);
					if (pWVar9 != null) {
						key = pWVar9.grenadeKey;
						pUVar7 = UnityEngine_Component.get_transform(__this_01);
						if (pUVar7 != null) {
							UVar15 = UnityEngine_Transform.get_position(pUVar7);
							pUVar7 = UnityEngine_Component.get_transform(__this_01);
							if (pUVar7 != null) {
								rotation = UnityEngine_Transform.get_rotation(pUVar7);
								WStack_b0.chambered = false;
								WStack_b0._17_3_ = 0;
								WStack_b0.rounds = 0;
								WStack_b0.reserve = 0;
								WStack_b0._44_4_ = 0;
								WStack_b0.insertMag = 0x0;
								WStack_b0.holdStill = false;
								WStack_b0._1_3_ = 0;
								WStack_b0.tag = 0;
								WStack_b0.exactPose = true;
								WStack_b0._25_7_ = 0;
								WStack_b0.grabWith = __this_01;
								func_0x026009b8(&WStack_b0.grabWith,__this_01);
								WStack_b0.tag = 0x386;
								uVar2 = WStack_b0._0_8_;
								WStack_e0.exactPose = WStack_b0.exactPose;
								WStack_e0._25_7_ = WStack_b0._25_7_;
								WStack_e0.chambered = WStack_b0.chambered;
								WStack_e0._17_3_ = WStack_b0._17_3_;
								WStack_e0.rounds = WStack_b0.rounds;
								WStack_e0.reserve = WStack_b0.reserve;
								WStack_e0._44_4_ = WStack_b0._44_4_;
								WStack_e0.grabWith = WStack_b0.grabWith;
								WStack_110.reserve = WStack_b0.reserve;
								WStack_110._44_4_ = WStack_b0._44_4_;
								WStack_110.grabWith = WStack_b0.grabWith;
								WStack_e0.insertMag = WStack_b0.insertMag;
								WStack_e0.holdStill = WStack_b0.holdStill;
								WStack_e0._1_3_ = WStack_b0._1_3_;
								WStack_e0.tag = 0x386;
								WStack_110.insertMag = WStack_b0.insertMag;
								WStack_110.holdStill = WStack_b0.holdStill;
								WStack_110._1_3_ = WStack_b0._1_3_;
								WStack_110.tag = 0x386;
								WStack_110.exactPose = WStack_b0.exactPose;
								WStack_110._25_7_ = WStack_b0._25_7_;
								WStack_110.chambered = WStack_b0.chambered;
								WStack_110._17_3_ = WStack_b0._17_3_;
								WStack_110.rounds = WStack_b0.rounds;
								WStack_b0._0_8_ = uVar2;
								x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_02,key,UVar15,rotation,&WStack_110);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(x,null);
								if (bVar3) {
									return;
								}
								if (__this_01._Held_k__BackingField == null) {
									if (x == null) goto LAB_026ce098;
									Wardraft_Interaction_HandGrabber.ForceGrab(__this_01, x._Grabbable_k__BackingField);
								}
								else if (x == null) goto LAB_026ce098;
								pWVar12 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<Grenade>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
								if (bVar3) {
									pWVar5 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,method_02);
									if (pWVar12 == null) goto LAB_026ce098;
									pWVar12.combat = pWVar5;
									func_0x026009b8();
								}
								this._Current_k__BackingField = pWVar12;
								this._Count_k__BackingField = this._Count_k__BackingField + -1;
								func_0x026009b8(&this._Current_k__BackingField,pWVar12);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
								if (bVar3) {
									if (pWVar12 == null) goto LAB_026ce098;
									pWVar13 = pWVar12._Grabbable_k__BackingField;
									pSVar6 =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
									System_Action<object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_OnCurrentReleased__, 0x0);
									if (pWVar13 == null) goto LAB_026ce098;
									Wardraft_Interaction_Grabbable.add_Released(pWVar13,pSVar6);
								}
								this._TakenOut_k__BackingField = this._TakenOut_k__BackingField + 1;
								pWVar8 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
								if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
									pWVar8 = func_0x02600b6c();
								}
								pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar8);
								if (pWVar9 != null) {
									set = pWVar9.beltSound;
									pUVar7 = UnityEngine_Component.get_transform(__this_01);
									if (pUVar7 != null) {
										UVar15 = UnityEngine_Transform.get_position(pUVar7);
										Wardraft_Audio_SfxPool.Play(set,UVar15,1.0,1);
										Wardraft_Interaction_HandGrabber.Haptic(__this_01,0.25,0.04);
										return;
									}
								}
							}
						}
					}
		LAB_026ce098:
					ThrowNullReferenceException();
				}
			}
			return;
		}
		pWVar12 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar12,null);
		if (!bVar3) {
			return;
		}
		pWVar12 = this._Current_k__BackingField;
		if (pWVar12 == null) goto LAB_026cdc98;
		if (pWVar12._State_k__BackingField != 0) {
			return;
		}
		x_00 = __this_01._Held_k__BackingField;
		pWVar13 = pWVar12._Grabbable_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (x_00 != null) {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if (bVar1 <= (x_00.klass._2).naturalAligment) {
				if ((x_00.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					x_00 = 0x0;
				}
				goto LAB_026cdc60;
			}
		}
		x_00 = 0x0;
		LAB_026cdc60:
		bVar3 = UnityEngine_Object.op_Equality(x_00,pWVar13);
		if (!bVar3) {
			return;
		}
		ppWVar11 = &this._Current_k__BackingField;
		pWVar12 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar10 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pWVar12,null);
		if (!bVar3) {
			pWVar12 = *ppWVar11;
			if (pWVar12 != null) {
				if (pWVar12._State_k__BackingField != 0) {
					return;
				}
				pUVar7 = UnityEngine_Component.get_transform(pWVar12);
				if (pUVar7 != null) {
					UVar15 = UnityEngine_Transform.get_position(pUVar7);
					Wardraft_Weapons_GrenadeBelt.Remove(this,this._Current_k__BackingField,pMVar10);
					this._Current_k__BackingField = 0x0;
					pMVar10 = func_0x026009b8(ppWVar11,0);
					iVar4 = Wardraft_Weapons_GrenadeRules.LifeAllowance(pMVar10);
					if (this._Count_k__BackingField + 1 <= iVar4) {
						iVar4 = this._Count_k__BackingField + 1;
					}
					this._PutAway_k__BackingField = this._PutAway_k__BackingField + 1;
					this._Count_k__BackingField = iVar4;
					pWVar8 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
					if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
						pWVar8 = func_0x02600b6c();
					}
					pWVar9 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar8);
					if (pWVar9 != null) {
						Wardraft_Audio_SfxPool.Play(pWVar9.beltSound,UVar15,0.9,1);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
						if (!bVar3) {
							return;
						}
						if (__this_01 != null) {
							method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							bVar3 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
							if (bVar3) {
								if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
							}
							else {
								__this_00 = &__this_01.device;
								bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
								if (!bVar3) {
									UVar14 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(__this_01.handNode);
									__this_01.device = UVar14;
								}
								bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
								if (bVar3) {
									UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,0.2,0.03);
								}
								__this_01._HapticsSent_k__BackingField = __this_01._HapticsSent_k__BackingField + 1;
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void Button(HandGrabber hand)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		byte bVar1;
		undefined8 uVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		System_Action_HandGrabber__o *value;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Weapons_GrenadeBelt_c *pWVar7;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar8;
		Wardraft_Loading_PlayerReady_c *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar9;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Weapons_Grenade_o *pWVar10;
		Wardraft_Interaction_Grabbable_o *pWVar11;
		Wardraft_Weapons_Grenade_o **ppWVar12;
		UnityEngine_Object_o *x_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_String_o *key;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_XR_InputDevice_o UVar14;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_b0;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar3) {
			return;
		}
		if (hand == null) {
		LAB_026cdc98:
			ThrowNullReferenceException();
		}
		if (hand._SecondaryButtonPressedThisFrame_k__BackingField == false) {
			return;
		}
		if (hand._Held_k__BackingField == null) {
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
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(hand,null);
			if (bVar3) {
				return;
			}
			if (hand == null) goto LAB_026ce098;
			if ((hand._Held_k__BackingField == null) && (0 < this._Count_k__BackingField)) {
				pWVar10 = this._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
				if (!bVar3) {
					__this_01 = this.items;
					if (__this_01 == null) {
						__this_01 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						if (__this_01 == null) {
							return;
						}
					}
					pWVar7 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
					if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
						pWVar7 = func_0x02600b6c();
					}
					pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar7);
					if (pWVar8 != null) {
						key = pWVar8.grenadeKey;
						pUVar6 = UnityEngine_Component.get_transform(hand);
						if (pUVar6 != null) {
							UVar13 = UnityEngine_Transform.get_position(pUVar6);
							pUVar6 = UnityEngine_Component.get_transform(hand);
							if (pUVar6 != null) {
								rotation = UnityEngine_Transform.get_rotation(pUVar6);
								WStack_b0.chambered = false;
								WStack_b0._17_3_ = 0;
								WStack_b0.rounds = 0;
								WStack_b0.reserve = 0;
								WStack_b0._44_4_ = 0;
								WStack_b0.insertMag = 0x0;
								WStack_b0.holdStill = false;
								WStack_b0._1_3_ = 0;
								WStack_b0.tag = 0;
								WStack_b0.exactPose = true;
								WStack_b0._25_7_ = 0;
								WStack_b0.grabWith = hand;
								func_0x026009b8(&WStack_b0.grabWith,hand);
								WStack_b0.tag = 0x386;
								uVar2 = WStack_b0._0_8_;
								WStack_e0.exactPose = WStack_b0.exactPose;
								WStack_e0._25_7_ = WStack_b0._25_7_;
								WStack_e0.chambered = WStack_b0.chambered;
								WStack_e0._17_3_ = WStack_b0._17_3_;
								WStack_e0.rounds = WStack_b0.rounds;
								WStack_e0.reserve = WStack_b0.reserve;
								WStack_e0._44_4_ = WStack_b0._44_4_;
								WStack_e0.grabWith = WStack_b0.grabWith;
								WStack_110.reserve = WStack_b0.reserve;
								WStack_110._44_4_ = WStack_b0._44_4_;
								WStack_110.grabWith = WStack_b0.grabWith;
								WStack_e0.insertMag = WStack_b0.insertMag;
								WStack_e0.holdStill = WStack_b0.holdStill;
								WStack_e0._1_3_ = WStack_b0._1_3_;
								WStack_e0.tag = 0x386;
								WStack_110.insertMag = WStack_b0.insertMag;
								WStack_110.holdStill = WStack_b0.holdStill;
								WStack_110._1_3_ = WStack_b0._1_3_;
								WStack_110.tag = 0x386;
								WStack_110.exactPose = WStack_b0.exactPose;
								WStack_110._25_7_ = WStack_b0._25_7_;
								WStack_110.chambered = WStack_b0.chambered;
								WStack_110._17_3_ = WStack_b0._17_3_;
								WStack_110.rounds = WStack_b0.rounds;
								WStack_b0._0_8_ = uVar2;
								x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_01,key,UVar13,rotation,&WStack_110);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(x,null);
								if (bVar3) {
									return;
								}
								if (hand._Held_k__BackingField == null) {
									if (x == null) goto LAB_026ce098;
									Wardraft_Interaction_HandGrabber.ForceGrab(hand, x._Grabbable_k__BackingField);
								}
								else if (x == null) goto LAB_026ce098;
								pWVar10 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<Grenade>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
								if (bVar3) {
									pWVar5 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,method_01);
									if (pWVar10 == null) goto LAB_026ce098;
									pWVar10.combat = pWVar5;
									func_0x026009b8();
								}
								this._Current_k__BackingField = pWVar10;
								this._Count_k__BackingField = this._Count_k__BackingField + -1;
								func_0x026009b8(&this._Current_k__BackingField,pWVar10);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
								if (bVar3) {
									if (pWVar10 == null) goto LAB_026ce098;
									pWVar11 = pWVar10._Grabbable_k__BackingField;
									value =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
									System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_OnCurrentReleased__, 0x0);
									if (pWVar11 == null) goto LAB_026ce098;
									Wardraft_Interaction_Grabbable.add_Released(pWVar11,value);
								}
								this._TakenOut_k__BackingField = this._TakenOut_k__BackingField + 1;
								pWVar7 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
								if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
									pWVar7 = func_0x02600b6c();
								}
								pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar7);
								if (pWVar8 != null) {
									set = pWVar8.beltSound;
									pUVar6 = UnityEngine_Component.get_transform(hand);
									if (pUVar6 != null) {
										UVar13 = UnityEngine_Transform.get_position(pUVar6);
										Wardraft_Audio_SfxPool.Play(set,UVar13,1.0,1);
										Wardraft_Interaction_HandGrabber.Haptic(hand,0.25,0.04);
										return;
									}
								}
							}
						}
					}
		LAB_026ce098:
					ThrowNullReferenceException();
				}
			}
			return;
		}
		pWVar10 = this._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (!bVar3) {
			return;
		}
		pWVar10 = this._Current_k__BackingField;
		if (pWVar10 == null) goto LAB_026cdc98;
		if (pWVar10._State_k__BackingField != 0) {
			return;
		}
		x_00 = hand._Held_k__BackingField;
		pWVar11 = pWVar10._Grabbable_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (x_00 != null) {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if (bVar1 <= (x_00.klass._2).naturalAligment) {
				if ((x_00.klass._2).typeHierarchy[(ulong)bVar1 - 1] != Wardraft_Interaction_Grabbable_TypeInfo) {
					x_00 = 0x0;
				}
				goto LAB_026cdc60;
			}
		}
		x_00 = 0x0;
		LAB_026cdc60:
		bVar3 = UnityEngine_Object.op_Equality(x_00,pWVar11);
		if (!bVar3) {
			return;
		}
		ppWVar12 = &this._Current_k__BackingField;
		pWVar10 = *ppWVar12;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar9 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pWVar10,null);
		if (!bVar3) {
			pWVar10 = *ppWVar12;
			if (pWVar10 != null) {
				if (pWVar10._State_k__BackingField != 0) {
					return;
				}
				pUVar6 = UnityEngine_Component.get_transform(pWVar10);
				if (pUVar6 != null) {
					UVar13 = UnityEngine_Transform.get_position(pUVar6);
					Wardraft_Weapons_GrenadeBelt.Remove(this,this._Current_k__BackingField,pMVar9);
					this._Current_k__BackingField = 0x0;
					pMVar9 = func_0x026009b8(ppWVar12,0);
					iVar4 = Wardraft_Weapons_GrenadeRules.LifeAllowance(pMVar9);
					if (this._Count_k__BackingField + 1 <= iVar4) {
						iVar4 = this._Count_k__BackingField + 1;
					}
					this._PutAway_k__BackingField = this._PutAway_k__BackingField + 1;
					this._Count_k__BackingField = iVar4;
					pWVar7 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
					if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
						pWVar7 = func_0x02600b6c();
					}
					pWVar8 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar7);
					if (pWVar8 != null) {
						Wardraft_Audio_SfxPool.Play(pWVar8.beltSound,UVar13,0.9,1);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = UnityEngine_Object.op_Inequality(hand,null);
						if (!bVar3) {
							return;
						}
						if (hand != null) {
							method_00 = Wardraft_Loading_PlayerReady_TypeInfo;
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							bVar3 = Wardraft_Loading_PlayerReady.get_Frozen(method_00);
							if (bVar3) {
								if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
							}
							else {
								__this_00 = &hand.device;
								bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
								if (!bVar3) {
									UVar14 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(hand.handNode);
									hand.device = UVar14;
								}
								bVar3 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
								if (bVar3) {
									UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,0.2,0.03);
								}
								hand._HapticsSent_k__BackingField = hand._HapticsSent_k__BackingField + 1;
							}
							return;
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public bool TakeOut(HandGrabber hand)
	{
		undefined8 uVar1;
		bool bVar2;
		Wardraft_Weapons_GrenadeBelt_c *pWVar3;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar4;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Combat_CombatNetwork_o *pWVar6;
		System_Action_HandGrabber__o *value;
		MethodInfo *method_00;
		Wardraft_Audio_SoundSet_o *set;
		Wardraft_Interaction_Grabbable_o *__this_00;
		Wardraft_Weapons_Grenade_o *pWVar7;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		System_String_o *key;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_110;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_e0;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_b0;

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
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar2) {
			return false;
		}
		if (hand == null) goto LAB_026ce098;
		if ((hand._Held_k__BackingField == null) && (0 < this._Count_k__BackingField)) {
			pWVar7 = this._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
			if (!bVar2) {
				__this_01 = this.items;
				if (__this_01 == null) {
					__this_01 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
					if (__this_01 == null) {
						return false;
					}
				}
				pWVar3 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
				if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar3);
				if (pWVar4 != null) {
					key = pWVar4.grenadeKey;
					pUVar5 = UnityEngine_Component.get_transform(hand);
					if (pUVar5 != null) {
						UVar8 = UnityEngine_Transform.get_position(pUVar5);
						pUVar5 = UnityEngine_Component.get_transform(hand);
						if (pUVar5 != null) {
							rotation = UnityEngine_Transform.get_rotation(pUVar5);
							WStack_b0.chambered = false;
							WStack_b0._17_3_ = 0;
							WStack_b0.rounds = 0;
							WStack_b0.reserve = 0;
							WStack_b0._44_4_ = 0;
							WStack_b0.insertMag = 0x0;
							WStack_b0.holdStill = false;
							WStack_b0._1_3_ = 0;
							WStack_b0.tag = 0;
							WStack_b0.exactPose = true;
							WStack_b0._25_7_ = 0;
							WStack_b0.grabWith = hand;
							func_0x026009b8(&WStack_b0.grabWith,hand);
							WStack_b0.tag = 0x386;
							uVar1 = WStack_b0._0_8_;
							WStack_e0.exactPose = WStack_b0.exactPose;
							WStack_e0._25_7_ = WStack_b0._25_7_;
							WStack_e0.chambered = WStack_b0.chambered;
							WStack_e0._17_3_ = WStack_b0._17_3_;
							WStack_e0.rounds = WStack_b0.rounds;
							WStack_e0.reserve = WStack_b0.reserve;
							WStack_e0._44_4_ = WStack_b0._44_4_;
							WStack_e0.grabWith = WStack_b0.grabWith;
							WStack_110.reserve = WStack_b0.reserve;
							WStack_110._44_4_ = WStack_b0._44_4_;
							WStack_110.grabWith = WStack_b0.grabWith;
							WStack_e0.insertMag = WStack_b0.insertMag;
							WStack_e0.holdStill = WStack_b0.holdStill;
							WStack_e0._1_3_ = WStack_b0._1_3_;
							WStack_e0.tag = 0x386;
							WStack_110.insertMag = WStack_b0.insertMag;
							WStack_110.holdStill = WStack_b0.holdStill;
							WStack_110._1_3_ = WStack_b0._1_3_;
							WStack_110.tag = 0x386;
							WStack_110.exactPose = WStack_b0.exactPose;
							WStack_110._25_7_ = WStack_b0._25_7_;
							WStack_110.chambered = WStack_b0.chambered;
							WStack_110._17_3_ = WStack_b0._17_3_;
							WStack_110.rounds = WStack_b0.rounds;
							WStack_b0._0_8_ = uVar1;
							x = Wardraft_Network_Items_ItemNetwork.Spawn(__this_01,key,UVar8,rotation,&WStack_110);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(x,null);
							if (bVar2) {
								return false;
							}
							if (hand._Held_k__BackingField == null) {
								if (x == null) goto LAB_026ce098;
								Wardraft_Interaction_HandGrabber.ForceGrab(hand, x._Grabbable_k__BackingField);
							}
							else if (x == null) goto LAB_026ce098;
							pWVar7 =  UnityEngine_Component.GetComponent<object>(x,  Method_UnityEngine_Component_GetComponent<Grenade>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
							if (bVar2) {
								pWVar6 = Wardraft_Weapons_GrenadeBelt.get_Combat(this,method_00);
								if (pWVar7 == null) goto LAB_026ce098;
								pWVar7.combat = pWVar6;
								func_0x026009b8();
							}
							this._Current_k__BackingField = pWVar7;
							this._Count_k__BackingField = this._Count_k__BackingField + -1;
							func_0x026009b8(&this._Current_k__BackingField,pWVar7);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
							if (bVar2) {
								if (pWVar7 == null) goto LAB_026ce098;
								__this_00 = pWVar7._Grabbable_k__BackingField;
								value =  func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
								System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_OnCurrentReleased__, 0x0);
								if (__this_00 == null) goto LAB_026ce098;
								Wardraft_Interaction_Grabbable.add_Released(__this_00,value);
							}
							this._TakenOut_k__BackingField = this._TakenOut_k__BackingField + 1;
							pWVar3 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
							if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
								pWVar3 = func_0x02600b6c();
							}
							pWVar4 = Wardraft_Weapons_ExplosiveSettings.Get(pWVar3);
							if (pWVar4 != null) {
								set = pWVar4.beltSound;
								pUVar5 = UnityEngine_Component.get_transform(hand);
								if (pUVar5 != null) {
									UVar8 = UnityEngine_Transform.get_position(pUVar5);
									Wardraft_Audio_SfxPool.Play(set,UVar8,1.0,1);
									Wardraft_Interaction_HandGrabber.Haptic(hand,0.25,0.04);
									return true;
								}
							}
						}
					}
				}
		LAB_026ce098:
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public void PutBack(HandGrabber hand)
	{
		UnityEngine_XR_InputDevice_o *__this_00;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Weapons_GrenadeBelt_c *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		Wardraft_Loading_PlayerReady_c *method_01;
		MethodInfo *pMVar4;
		Wardraft_Weapons_Grenade_o **ppWVar5;
		Wardraft_Weapons_Grenade_o *pWVar6;
		UnityEngine_Vector3_o position;
		UnityEngine_XR_InputDevice_o UVar7;

		ppWVar5 = &this._Current_k__BackingField;
		pWVar6 = *ppWVar5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar4 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			return;
		}
		pWVar6 = *ppWVar5;
		if (pWVar6 != null) {
			if (pWVar6._State_k__BackingField != 0) {
				return;
			}
			__this_01 = UnityEngine_Component.get_transform(pWVar6);
			if (__this_01 != null) {
				position = UnityEngine_Transform.get_position(__this_01);
				Wardraft_Weapons_GrenadeBelt.Remove(this,this._Current_k__BackingField,pMVar4);
				this._Current_k__BackingField = 0x0;
				pMVar4 = func_0x026009b8(ppWVar5,0);
				iVar2 = Wardraft_Weapons_GrenadeRules.LifeAllowance(pMVar4);
				if (this._Count_k__BackingField + 1 <= iVar2) {
					iVar2 = this._Count_k__BackingField + 1;
				}
				this._PutAway_k__BackingField = this._PutAway_k__BackingField + 1;
				this._Count_k__BackingField = iVar2;
				method_00 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
				if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
				if (pWVar3 != null) {
					Wardraft_Audio_SfxPool.Play(pWVar3.beltSound,position,0.9,1);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(hand,null);
					if (!bVar1) {
						return;
					}
					if (hand != null) {
						method_01 = Wardraft_Loading_PlayerReady_TypeInfo;
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							method_01 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Loading_PlayerReady.get_Frozen(method_01);
						if (bVar1) {
							if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Loading_PlayerReady.RefusedHaptics = Wardraft_Loading_PlayerReady.RefusedHaptics + 1;
						}
						else {
							__this_00 = &hand.device;
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (!bVar1) {
								UVar7 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(hand.handNode);
								hand.device = UVar7;
							}
							bVar1 = UnityEngine_XR_InputDevice.get_isValid(__this_00);
							if (bVar1) {
								UnityEngine_XR_InputDevice.SendHapticImpulse(__this_00,0,0.2,0.03);
							}
							hand._HapticsSent_k__BackingField = hand._HapticsSent_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnCurrentReleased(HandGrabber hand)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_GrenadeBelt_c *method_00;
		Wardraft_Weapons_ExplosiveSettings_o *pWVar3;
		Wardraft_Interaction_HandGrabber_o *extraout_x1;
		MethodInfo *pMVar4;
		Wardraft_Weapons_Grenade_o *pWVar5;
		Wardraft_Weapons_Grenade_o **ppWVar6;
		UnityEngine_Vector3_o position;

		if (this.puttingAway == false) {
			pWVar5 = this._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,hand);
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (!bVar1) {
				if (this._Current_k__BackingField._State_k__BackingField == 0) {
					ppWVar6 = &this._Current_k__BackingField;
					pWVar5 = *ppWVar6;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar4 = 0x0;
					bVar1 = UnityEngine_Object.op_Equality(pWVar5,null);
					if (bVar1) {
						return;
					}
					pWVar5 = *ppWVar6;
					if (pWVar5 != null) {
						if (pWVar5._State_k__BackingField != 0) {
							return;
						}
						__this_00 = UnityEngine_Component.get_transform(pWVar5);
						if (__this_00 != null) {
							position = UnityEngine_Transform.get_position(__this_00);
							Wardraft_Weapons_GrenadeBelt.Remove(this,this._Current_k__BackingField,pMVar4);
							this._Current_k__BackingField = 0x0;
							pMVar4 = func_0x026009b8(ppWVar6,0);
							iVar2 = Wardraft_Weapons_GrenadeRules.LifeAllowance(pMVar4);
							if (this._Count_k__BackingField + 1 <= iVar2) {
								iVar2 = this._Count_k__BackingField + 1;
							}
							this._PutAway_k__BackingField = this._PutAway_k__BackingField + 1;
							this._Count_k__BackingField = iVar2;
							method_00 = Wardraft_Weapons_GrenadeBelt_TypeInfo;
							if ((Wardraft_Weapons_GrenadeBelt_TypeInfo._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							pWVar3 = Wardraft_Weapons_ExplosiveSettings.Get(method_00);
							if (pWVar3 != null) {
								Wardraft_Audio_SfxPool.Play(pWVar3.beltSound,position,0.9,1);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(0x0,null);
								if (!bVar1) {
									return;
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void Remove(Grenade g)
	{
		bool bVar1;
		System_Action_HandGrabber__o *value;
		UnityEngine_Object_o *obj;
		Wardraft_Interaction_Grabbable_o *__this_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(g,null);
		if (bVar1) {
			return;
		}
		this.puttingAway = true;
		__this_00 = g._Grabbable_k__BackingField;
		value = func_0x02600c80(System_Action<HandGrabber>_TypeInfo);
		System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Weapons_GrenadeBelt_OnCurrentReleased__, 0x0);
		Wardraft_Interaction_Grabbable.remove_Released(__this_00,value);
		__this_01 = this.items;
		if (__this_01 == null) {
			__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (__this_01 != null) goto LAB_026cd768;
		}
		else {
		LAB_026cd768:
			x = g._Item_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if ((bVar1) && (bVar1 = Wardraft_Network_Items_ItemNetwork.IsRuntime(__this_01,g._Item_k__BackingField), bVar1)) {
				Wardraft_Network_Items_ItemNetwork.Despawn(__this_01,g._Item_k__BackingField);
				goto LAB_026cd7e4;
			}
		}
		obj =  UnityEngine_Component.get_gameObject(g);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.Destroy(obj);
		LAB_026cd7e4:
		this.puttingAway = false;
		return;
	}

	public static bool IsLeft(HandGrabber h)
	{
		bool bVar1;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(h,null);
		if (bVar1) {
			bVar1 = h.handNode == 4;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public void .ctor()
	{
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
		Wardraft_Weapons_GrenadeBelt_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<GrenadeBelt>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<GrenadeBelt>__ctor__);
		Wardraft_Weapons_GrenadeBelt.Local = this;
		pWVar4 = Wardraft_Weapons_GrenadeBelt_TypeInfo.static_fields;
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

