// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Holster
[DefaultExecutionOrder(950)]
public class KnifeHolster : MonoBehaviour, IHandZone // TypeDefIndex: 703
{
	// Fields
	[SerializeField]
	private PlayerModelRig rig; // 0x20
	public static readonly List<KnifeHolster> Local; // 0x0
	public static Func<bool> ModeSuppressed; // 0x8
	[CompilerGenerated]
	private bool <IsLocal>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <Draws>k__BackingField; // 0x2C
	[CompilerGenerated]
	private int <Stows>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <ZoneTicks>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Given>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <RefusedForeign>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <KnivesRemovedForPlane>k__BackingField; // 0x40
	private CombatNetwork combat; // 0x48
	private CombatNetwork hookedCombat; // 0x50
	private ItemNetwork items; // 0x58
	private ItemNetwork hookedItems; // 0x60
	private HandGrabber leftHand; // 0x68
	private HandGrabber rightHand; // 0x70
	private readonly bool[] wasInside; // 0x78
	private NetworkedGrabbable mine; // 0x80
	private Grabbable stowed; // 0x88
	private Transform sheath; // 0x90
	private PouchSide builtSide; // 0x98
	private bool needsKnife; // 0x9C
	private GunSlots slots; // 0xA0
	[CompilerGenerated]
	private static int <KnivesLeftWithHolder>k__BackingField; // 0x10

	// Properties
	public bool IsLocal { get; set; }
	public Grabbable InSheath { get; }
	public NetworkedGrabbable MyKnife { get; }
	public Transform Sheath { get; }
	public bool OnRightHip { get; }
	public static PouchSide Side { get; }
	public int Draws { get; set; }
	public int Stows { get; set; }
	public int ZoneTicks { get; set; }
	public int Given { get; set; }
	public int RefusedForeign { get; set; }
	public int KnivesRemovedForPlane { get; set; }
	public CombatNetwork Combat { get; set; }
	public ItemNetwork Items { get; set; }
	private static KnifeSettings S { get; }
	public Vector3 HipWorld { get; }
	public Grabbable StowedItem { get; }
	public Vector3 ZoneCenterBody { get; }
	public Vector3 ZoneCenterWorld { get; }
	private bool MyKnifeInSheath { get; }
	public static int KnivesLeftWithHolder { get; set; }

	// Methods

	public void TakeAwayUntilRespawn()
	{
		Wardraft_Holster_KnifeHolster.TakeKnifeAway(this,method);
		this.needsKnife = true;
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

	public Grabbable get_InSheath()
	{
		return this.stowed;
	}

	public NetworkedGrabbable get_MyKnife()
	{
		return this.mine;
	}

	public Transform get_Sheath()
	{
		return this.sheath;
	}

	public bool get_OnRightHip()
	{
		int iVar1;
		Wardraft_Holster_KnifeHolster_c *method_00;
		MethodInfo *extraout_x1;

		method_00 = Wardraft_Holster_KnifeHolster_TypeInfo;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Holster_KnifeHolster_TypeInfo,method);
		}
		iVar1 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		return iVar1 == 1;
	}

	public static PouchSide get_Side()
	{
		int iVar1;

		if ((Wardraft_Holster_AmmoPouch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Holster_AmmoPouch.get_Side();
		return (int)(iVar1 == 0);
	}

	[CompilerGenerated]
	public int get_Draws()
	{
		return this._Draws_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Draws(int value)
	{
		this._Draws_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_Stows()
	{
		return this._Stows_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Stows(int value)
	{
		this._Stows_k__BackingField = value;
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

	[CompilerGenerated]
	public int get_Given()
	{
		return this._Given_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Given(int value)
	{
		this._Given_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_RefusedForeign()
	{
		return this._RefusedForeign_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RefusedForeign(int value)
	{
		this._RefusedForeign_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_KnivesRemovedForPlane()
	{
		return this._KnivesRemovedForPlane_k__BackingField;
	}

	[CompilerGenerated]
	private void set_KnivesRemovedForPlane(int value)
	{
		this._KnivesRemovedForPlane_k__BackingField = value;
		return;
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

	private static KnifeSettings get_S()
	{
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;

		pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("KnifeSettings", Method_UnityEngine_Resources_Load<KnifeSettings>__);
			Wardraft_Weapons_KnifeSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			pWVar2 = Wardraft_Weapons_KnifeSettings.cached;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
			if (bVar1) {
				pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<KnifeSettings>__);
				Wardraft_Weapons_KnifeSettings.cached = pWVar2;
				func_0x026009b8(Wardraft_Weapons_KnifeSettings_TypeInfo.static_fields,pWVar2);
			}
		}
		return Wardraft_Weapons_KnifeSettings.cached;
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
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o value_00;
		bool bVar1;
		int iVar2;
		Wardraft_Holster_GunSlots_o *pWVar3;
		UnityEngine_Object_o *pUVar4;
		Wardraft_Holster_KnifeHolster_c *method_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		UnityEngine_Transform_o **ppUVar7;
		UnityEngine_Transform_o *pUVar8;
		Wardraft_Player_PlayerModelRig_o *pWVar9;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Quaternion_o UStack_60;
		UnityEngine_Vector3_o aUStack_50 [2];

		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			pWVar9 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<PlayerModelRig>__);
			this.rig = pWVar9;
			func_0x026009b8(&this.rig,pWVar9);
		}
		pWVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<GunSlots>__);
		this.slots = pWVar3;
		func_0x026009b8();
		aUStack_50[0].z = 0.0;
		UStack_60.z = 0.0;
		UStack_60.w = 0.0;
		aUStack_50[0].x = 0.0;
		aUStack_50[0].y = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar9,null);
		if (bVar1) {
			return;
		}
		ppUVar7 = &this.sheath;
		pUVar8 = *ppUVar7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar1) {
			if (*ppUVar7 == null) goto LAB_02884b54;
			pUVar4 =  UnityEngine_Component.get_gameObject(*ppUVar7);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar4);
		}
		method_00 = Wardraft_Holster_KnifeHolster_TypeInfo;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar2 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		this.builtSide = iVar2;
		pWVar5 = Wardraft_Weapons_KnifeSettings.Get();
		pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar6,"KnifeSheath");
		if (pUVar6 != null) {
			pUVar8 = UnityEngine_GameObject.get_transform(pUVar6);
			this.sheath = pUVar8;
			func_0x026009b8(ppUVar7,pUVar8);
			if (this.rig != null) {
				__this_02 = this.sheath;
				pUVar8 = UnityEngine_Component.get_transform(this.rig);
				if (__this_02 != null) {
					method_01 = 0x0;
					UnityEngine_Transform.SetParent(__this_02,pUVar8,false);
					Wardraft_Holster_KnifeHolster.SheathPose(aUStack_50,&UStack_60,method_01);
					if (*ppUVar7 != null) {
						value_00.z = aUStack_50[0].z;
						value_00.x = aUStack_50[0].x;
						value_00.y = aUStack_50[0].y;
						UnityEngine_Transform.set_localPosition(*ppUVar7,value_00);
						if ((*ppUVar7 != null) && (value.z = UStack_60.z, value.w = UStack_60.w, value.x = UStack_60.x, value.y = UStack_60.y, UnityEngine_Transform.set_localRotation(*ppUVar7,value), pWVar5 != null)) {
							pUVar4 = pWVar5.sheathMesh;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
							if (!bVar1) {
								return;
							}
							pUVar6 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar6,"Mesh");
							if ((pUVar6 != null) && (pUVar8 = UnityEngine_GameObject.get_transform(pUVar6), pUVar8 != null)) {
								UnityEngine_Transform.SetParent(pUVar8,*ppUVar7,false);
								__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
								if (__this_00 != null) {
									UnityEngine_MeshFilter.set_sharedMesh(__this_00,pWVar5.sheathMesh);
									__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar6, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
									if (__this_01 != null) {
										UnityEngine_Renderer.set_sharedMaterial(__this_01,pWVar5.sheathMaterial);
										UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
										UnityEngine_Renderer.set_receiveShadows(__this_01,false);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02884b54:
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Action_o *__this_00;
		System_Collections_Generic_List_object__o *__this_01;
		System_Collections_Generic_List_KnifeHolster__o *pSVar6;
		MethodInfo *extraout_x1;
		Wardraft_Holster_KnifeHolster_array *pWVar7;
		Wardraft_Player_PlayerModelRig_o *pWVar8;

		pWVar8 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (bVar5) {
			pWVar8 = this.rig;
			__this_00 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Holster_KnifeHolster_Place__);
			if (pWVar8 == null) goto LAB_02884d48;
			Wardraft_Player_PlayerModelRig.add_Solved(pWVar8,__this_00);
		}
		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandZones.Register(this);
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 =  Wardraft_Holster_KnifeHolster.Local;
		if (__this_01 != null) {
			bVar5 = System_Collections_Generic_List<object>.Contains(__this_01,this,  Method_System_Collections_Generic_List<KnifeHolster>_Contains__);
			if (bVar5) {
				return;
			}
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar4 = Method_System_Collections_Generic_List<KnifeHolster>_Add__;
			pSVar6 = Wardraft_Holster_KnifeHolster.Local;
			if (pSVar6 != null) {
				pWVar7 = pSVar6._items;
				pSVar6._version = pSVar6._version + 1;
				if (pWVar7 != null) {
					uVar2 = pSVar6._size;
					if (uVar2 < *(uint *)(pWVar7 + 0x18)) {
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_KnifeHolster_o **)pWVar7 = this;
					}
					else {
						uVar2 = pSVar6._size;
						FUN_03655e08(pSVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
						pWVar7 = pSVar6._items;
						pSVar6._size = uVar2 + 1;
						pWVar7 = pWVar7 + (long)(int)uVar2 * 8 + 0x20;
						*(Wardraft_Holster_KnifeHolster_o **)pWVar7 = this;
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
		LAB_02884d48:
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_o *pSVar6;
		System_Collections_Generic_List_object__o *__this_00;
		System_Action_int__o *pSVar7;
		MethodInfo *extraout_x1;
		System_Action_int__o **ppSVar8;
		Wardraft_Player_PlayerModelRig_o *pWVar9;
		System_Action_int__o *a;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar10;
		Wardraft_Combat_CombatNetwork_o **ppWVar11;
		Wardraft_Network_Items_ItemNetwork_o *pWVar12;
		Wardraft_Combat_CombatNetwork_o *pWVar13;

		pWVar9 = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (bVar2) {
			pWVar9 = this.rig;
			pSVar6 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar6,this,(longlong)Method_Wardraft_Holster_KnifeHolster_Place__);
			if (pWVar9 == null) goto LAB_02884ea0;
			Wardraft_Player_PlayerModelRig.remove_Solved(pWVar9,pSVar6);
		}
		if ((Wardraft_Interaction_HandZones_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandZones.Unregister(this);
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 =  Wardraft_Holster_KnifeHolster.Local;
		if (__this_00 == null) {
		LAB_02884ea0:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.Remove(__this_00,this, Method_System_Collections_Generic_List<KnifeHolster>_Remove__);
		ppWVar11 = &this.hookedCombat;
		pWVar13 = *ppWVar11;
		if (pWVar13 != null) {
			if (pWVar13 != null) {
				pSVar7 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnDied__,null);
				Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar13,pSVar7);
				pWVar13 = this.hookedCombat;
				pSVar6 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnRespawned__);
				if (pWVar13 == null) goto LAB_02885104;
				Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar13,pSVar6);
			}
			*ppWVar11 = 0x0;
			func_0x026009b8(ppWVar11,0);
			pWVar13 = *ppWVar11;
			if (pWVar13 != null) {
				pSVar7 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnDied__,null);
				Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar13,pSVar7);
				pWVar13 = this.hookedCombat;
				pSVar6 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnRespawned__);
				if (pWVar13 == null) {
		LAB_02885104:
					ThrowNullReferenceException();
				}
				Wardraft_Combat_CombatNetwork.add_LocalRespawned(pWVar13,pSVar6);
			}
		}
		ppWVar10 = &this.hookedItems;
		pWVar12 = *ppWVar10;
		if (pWVar12 != null) {
			if (pWVar12 != null) {
				pSVar7 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnPlayerLeft__, 0x0);
				Wardraft_Network_Items_ItemNetwork.remove_PlayerLeft(pWVar12,pSVar7);
			}
			*ppWVar10 = 0x0;
			func_0x026009b8(ppWVar10,0);
			pWVar12 = *ppWVar10;
			if (pWVar12 != null) {
				pSVar7 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnPlayerLeft__, 0x0);
				ppSVar8 = &pWVar12.PlayerLeft;
				a = *ppSVar8;
				do {
					pSVar3 = System_Delegate.Combine(a,pSVar7);
					pSVar1 = System_Action<int>_TypeInfo;
					if (pSVar3 == null) {
						lVar4 = 0;
					}
					else {
						lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
						if (lVar4 == 0) {
							ThrowInvalidCastException(pSVar3,pSVar1);
						}
					}
					pSVar5 = func_0x025c3720(ppSVar8,lVar4,a);
					bVar2 = a != pSVar5;
					a = pSVar5;
				} while (bVar2);
				return;
			}
		}
		return;
	}

	private void OnDestroy()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar3;
		MethodInfo *pMVar4;
		Wardraft_Weapons_Gun_o *pWVar5;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar6;
		Wardraft_Network_Items_NetworkedGun_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o *item;
		Wardraft_Weapons_Magazine_o *x_00;
		int iVar7;
		Wardraft_Weapons_MagazineWell_o *x_01;
		Il2CppObject *pIStack_40;
		long alStack_38 [2];

		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		pWVar6 = this.mine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if (!bVar2) {
			return;
		}
		__this_00 = this.items;
		if (this.items == null) {
			__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (__this_00 == null) {
				return;
			}
			if (this.items != null) {
				__this_00 = this.items;
			}
		}
		pWVar6 = this.mine;
		pMVar3 = &pIStack_40;
		pIStack_40 = 0x0;
		alStack_38[0] = 0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar2) {
			return;
		}
		if ((pWVar6 != null) && (__this_00.runtime != null)) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.ContainsKey(__this_00.runtime, pWVar6.itemId,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_ContainsKey__);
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
				item = 0x0;
				if (bVar2) {
					if (x_01 == null) goto LAB_02796464;
					x_00 = x_01._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
					item = 0x0;
					if (bVar2) {
						if (x_01._Current_k__BackingField == null) goto LAB_02796464;
						item =  UnityEngine_Component.GetComponent<object>(x_01._Current_k__BackingField,  Method_UnityEngine_Component_GetComponent<NetworkedGrabbable>__);
					}
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(item,null);
				if (bVar2) {
					if ((item == null) || (__this_00.runtime == null)) goto LAB_02796464;
					pMVar4 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
					bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( __this_00.runtime,item.itemId,&pIStack_40,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
					if (bVar2) {
						if (pIStack_40 == null) goto LAB_02796464;
						iVar1 = item.itemId;
						iVar7 = *(int *)((long)&pIStack_40[1].klass + 4);
						Wardraft_Network_Items_ItemNetwork.DestroyLocal(__this_00,item,pMVar3);
						Wardraft_Network_Items_ItemNetwork.SendDespawn(__this_00,iVar1,iVar7,pMVar4);
					}
				}
			}
			if (__this_00.runtime != null) {
				iVar1 = pWVar6.itemId;
				pMVar3 = alStack_38;
				pMVar4 = Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__;
				bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00.runtime, iVar1,(Il2CppObject **)pMVar3,  Method_System_Collections_Generic_Dictionary<int,_ItemNetwork_RuntimeRecord>_TryGetValue__);
				if (bVar2) {
					if (alStack_38[0] == 0) goto LAB_02796464;
					iVar7 = *(int *)(alStack_38[0] + 0x14);
				}
				else {
					iVar7 = -1;
				}
				Wardraft_Network_Items_ItemNetwork.DestroyLocal(__this_00,pWVar6,pMVar3);
				Wardraft_Network_Items_ItemNetwork.SendDespawn(__this_00,iVar1,iVar7,pMVar4);
				return;
			}
		}
		LAB_02796464:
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

	private void BuildSheath()
	{
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o value_00;
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *pUVar3;
		Wardraft_Holster_KnifeHolster_c *method_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_MeshFilter_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Transform_o **ppUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Quaternion_o UStack_60;
		UnityEngine_Vector3_o UStack_50;

		UStack_50.z = 0.0;
		UStack_60.z = 0.0;
		UStack_60.w = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		ppUVar6 = &this.sheath;
		pUVar7 = *ppUVar6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar1) {
			if (*ppUVar6 == null) goto LAB_02884b54;
			pUVar3 =  UnityEngine_Component.get_gameObject(*ppUVar6);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		method_00 = Wardraft_Holster_KnifeHolster_TypeInfo;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar2 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		this.builtSide = iVar2;
		pWVar4 = Wardraft_Weapons_KnifeSettings.Get();
		pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"KnifeSheath");
		if (pUVar5 != null) {
			pUVar7 = UnityEngine_GameObject.get_transform(pUVar5);
			this.sheath = pUVar7;
			func_0x026009b8(ppUVar6,pUVar7);
			if (this.rig != null) {
				__this_02 = this.sheath;
				pUVar7 = UnityEngine_Component.get_transform(this.rig);
				if (__this_02 != null) {
					method_01 = 0x0;
					UnityEngine_Transform.SetParent(__this_02,pUVar7,false);
					Wardraft_Holster_KnifeHolster.SheathPose(&UStack_50,&UStack_60,method_01);
					if (*ppUVar6 != null) {
						value_00.z = UStack_50.z;
						value_00.x = UStack_50.x;
						value_00.y = UStack_50.y;
						UnityEngine_Transform.set_localPosition(*ppUVar6,value_00);
						if ((*ppUVar6 != null) && (value.z = UStack_60.z, value.w = UStack_60.w, value.x = UStack_60.x, value.y = UStack_60.y, UnityEngine_Transform.set_localRotation(*ppUVar6,value), pWVar4 != null)) {
							pUVar3 = pWVar4.sheathMesh;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
							if (!bVar1) {
								return;
							}
							pUVar5 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar5,"Mesh");
							if ((pUVar5 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar5), pUVar7 != null)) {
								UnityEngine_Transform.SetParent(pUVar7,*ppUVar6,false);
								__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
								if (__this_00 != null) {
									UnityEngine_MeshFilter.set_sharedMesh(__this_00,pWVar4.sheathMesh);
									__this_01 =  UnityEngine_GameObject.AddComponent<object>(pUVar5, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
									if (__this_01 != null) {
										UnityEngine_Renderer.set_sharedMaterial(__this_01,pWVar4.sheathMaterial);
										UnityEngine_Renderer.set_shadowCastingMode(__this_01,0);
										UnityEngine_Renderer.set_receiveShadows(__this_01,false);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02884b54:
		ThrowNullReferenceException();
	}

	public static void SheathPose(out Vector3 position, out Quaternion rotation)
	{
		int iVar1;
		Wardraft_Weapons_KnifeSettings_o *method_00;
		float fVar2;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o euler;
		UnityEngine_Quaternion_o UVar10;
		float fVar3;

		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_Weapons_KnifeSettings.Get();
		iVar1 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		if (method_00 != null) {
			fVar2 = (method_00.sheathPosition).x;
			fVar3 = (method_00.sheathPosition).z;
			if (iVar1 != 1) {
				fVar2 = -fVar2;
			}
			fVar6 = *(float *)(&UNK_01157e20 /* constant table: float[] {-0.01745329, 0.01745329, 0, 0.8} or int[] {-1131480523, 1016003125, 0, 1061997773} */ + (ulong)(iVar1 == 1) * 4);
			position.y = (method_00.sheathPosition).y;
			position.z = fVar3;
			position.x = fVar2;
			euler.x = (method_00.sheathEuler).x * 0.017453292;
			euler.y = (method_00.sheathEuler).y * fVar6;
			euler.z = (method_00.sheathEuler).z * fVar6;
			UVar10 = UnityEngine_Quaternion.Internal_FromEulerRad(euler);
			fVar8 = UVar10.w;
			fVar6 = UVar10.z;
			fVar2 = UVar10.y;
			fVar3 = UVar10.x;
			rotation.x = fVar3;
			rotation.y = fVar2;
			rotation.z = fVar6;
			rotation.w = fVar8;
			if (iVar1 != 1) {
				UVar10 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x40490fdb) << 0x40));
				fVar9 = UVar10.w;
				fVar7 = UVar10.z;
				fVar5 = UVar10.y;
				fVar4 = UVar10.x;
				rotation.x = (fVar2 * fVar7 + fVar8 * fVar4 + fVar3 * fVar9) - fVar6 * fVar5;
				rotation.y = (fVar6 * fVar4 + fVar8 * fVar5 + fVar2 * fVar9) - fVar3 * fVar7;
				rotation.z = (fVar3 * fVar5 + fVar8 * fVar7 + fVar6 * fVar9) - fVar2 * fVar4;
				rotation.w = ((fVar8 * fVar9 - fVar3 * fVar4) - fVar2 * fVar5) - fVar6 * fVar7;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Place()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;

		pUVar2 = this.sheath;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			pWVar3 = this.stowed;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
			if (!bVar1) {
				pWVar3 = this.stowed;
				if (pWVar3 != null) {
					if (pWVar3._IsStowed_k__BackingField == false) {
						return;
					}
					pUVar2 = UnityEngine_Component.get_transform(pWVar3);
					if (this.sheath != null) {
						UnityEngine_Transform.get_position(this.sheath);
						if ((this.sheath != null) && (UnityEngine_Transform.get_rotation(this.sheath), pUVar2 != null)) {
							if (pcRam0000000005e1b380 == (code *)0x0) {
								pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
							}
							(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void ShowStowed(Grabbable item)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(item,null);
		if (!bVar1) {
			this.stowed = item;
			func_0x026009b8(&this.stowed,item);
			pUVar2 = this.sheath;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
			if (!bVar1) {
				pWVar3 = this.stowed;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
				if (!bVar1) {
					pWVar3 = this.stowed;
					if (pWVar3 != null) {
						if (pWVar3._IsStowed_k__BackingField == false) {
							return;
						}
						pUVar2 = UnityEngine_Component.get_transform(pWVar3);
						if (this.sheath != null) {
							UnityEngine_Transform.get_position(this.sheath);
							if ((this.sheath != null) && (UnityEngine_Transform.get_rotation(this.sheath), pUVar2 != null)) {
								if (pcRam0000000005e1b380 == (code *)0x0) {
									pcRam0000000005e1b380 = (code *)func_0x026009d0(&UNK_011749d7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
								}
								(*pcRam0000000005e1b380)(pUVar2,&stack0xffffffffffffffd0,&stack0xffffffffffffffc0);
								return;
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
			return;
		}
		return;
	}

	public void ClearStowed(Grabbable item)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Interaction_Grabbable_o **ppWVar4;
		Wardraft_Interaction_Grabbable_o *x;

		ppWVar4 = &this.stowed;
		x = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,item);
		if (bVar3) {
			*ppWVar4 = 0x0;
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
		return;
	}

	public Vector3 get_HipWorld()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		UnityEngine_Transform_o *pUVar3;
		undefined8 uStack_30;
		float fStack_28;

		pUVar3 = this.sheath;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar2) {
			pUVar3 = this.sheath;
		}
		else {
			pUVar3 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar3 != null) {
			fStack_28 = 0.0;
			uStack_30 = 0;
			if (pcRam0000000005e1b320 == (code *)0x0) {
				pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
			}
			(*pcRam0000000005e1b320)(pUVar3,&uStack_30);
			UVar1.z = fStack_28;
			UVar1.x = (float)(undefined4)uStack_30;
			UVar1.y = (float)uStack_30._4_4_;
			return UVar1;
		}
		ThrowNullReferenceException();
	}

	public Grabbable get_StowedItem()
	{
		return this.stowed;
	}

	public void PlaySound(bool draw)
	{
		long lVar1;
		float volumeScale;
		bool bVar2;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		Wardraft_Holster_HolsterSettings_o *pWVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_Audio_SoundSet_o *pWVar5;
		UnityEngine_Vector3_o UVar6;

		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
		if (pWVar3 != null) {
			pWVar5 = pWVar3.sheathSound;
			UVar6 = Wardraft_Holster_KnifeHolster.get_HipWorld(this,method_00);
			volumeScale = 1.0;
			if (!draw) {
				volumeScale = 0.9;
			}
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar3 != null) {
				bVar2 = Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar5,UVar6,volumeScale,1,pWVar3.soundRolloff);
				pWVar4 = Wardraft_Holster_HolsterSettings.Get((ulong)bVar2);
				if (pWVar4 != null) {
					lVar1 = 0x128;
					if (!draw) {
						lVar1 = 0x118;
					}
					pWVar5 = *(Wardraft_Audio_SoundSet_o **)((long)&pWVar4.klass + lVar1);
					UVar6 = Wardraft_Holster_KnifeHolster.get_HipWorld(this,method_01);
					if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar3 != null) {
						Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar5,UVar6,0.8,1,pWVar3.soundRolloff);
						if (draw) {
							this._Draws_k__BackingField = this._Draws_k__BackingField + 1;
						}
						else {
							this._Stows_k__BackingField = this._Stows_k__BackingField + 1;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool MineHand(HandGrabber hand)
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

	public Vector3 get_ZoneCenterBody()
	{
		int iVar1;
		Wardraft_Holster_KnifeHolster_c *method_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		method_00 = Wardraft_Holster_KnifeHolster_TypeInfo;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Holster_KnifeHolster_TypeInfo,method);
		}
		iVar1 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_KnifeHolster_TypeInfo);
		}
		pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
		if (pWVar2 != null) {
			fVar3 = (pWVar2.zoneCenter).x;
			UVar4.y = (pWVar2.zoneCenter).y;
			UVar4.z = (pWVar2.zoneCenter).z;
			if (iVar1 != 1) {
				fVar3 = -fVar3;
			}
			UVar4.x = fVar3;
			return UVar4;
		}
		ThrowNullReferenceException();
	}

	public Vector3 get_ZoneCenterWorld()
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		Wardraft_Holster_KnifeHolster_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Player_PlayerModelRig_o *x;
		UnityEngine_Vector3_o UVar4;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if (this.rig != null) {
				__this_00 =  UnityEngine_Component.get_transform(this.rig);
				UVar4 = Wardraft_Holster_KnifeHolster.get_ZoneCenterBody(__this_00,method_00);
				fStack_28 = UVar4.z;
				fStack_2c = UVar4.y;
				fStack_30 = UVar4.x;
				if (__this_00 != null) {
					fStack_38 = 0.0;
					uStack_40 = 0;
					if (pcRam0000000005e1b3c0 == (code *)0x0) {
						pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
					}
					(*pcRam0000000005e1b3c0)(__this_00,&fStack_30,&uStack_40);
					UVar1.z = fStack_38;
					UVar1.x = (float)(undefined4)uStack_40;
					UVar1.y = (float)uStack_40._4_4_;
					return UVar1;
				}
			}
		}
		else {
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (pUVar3 != null) {
				fStack_28 = 0.0;
				fStack_30 = 0.0;
				fStack_2c = 0.0;
				if (pcRam0000000005e1b320 == (code *)0x0) {
					pcRam0000000005e1b320 = (code *)func_0x026009d0(&UNK_0118be61 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b320)(pUVar3,&fStack_30);
				UVar4.y = fStack_2c;
				UVar4.x = fStack_30;
				UVar4.z = fStack_28;
				return UVar4;
			}
		}
		ThrowNullReferenceException();
	}

	public bool InZone(Vector3 world)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Holster_KnifeHolster_o *__this_01;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Player_PlayerModelRig_o *x;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_Vector3_o UVar7;

		x = this.rig;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if ((this.rig != null) && (__this_00 = UnityEngine_Component.get_transform(this.rig), __this_00 != null)) {
			UVar6 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			UVar7 = Wardraft_Holster_KnifeHolster.get_ZoneCenterBody(__this_01,method_00);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar2 != null) {
				fVar3 = UVar6.x - UVar7.x;
				fVar4 = UVar6.y - UVar7.y;
				fVar5 = UVar6.z - UVar7.z;
				return SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4) <= pWVar2.zoneRadius;
			}
		}
		ThrowNullReferenceException();
	}

	private bool get_MyKnifeInSheath()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Interaction_Grabbable_o *pWVar2;
		Wardraft_Interaction_Grabbable_o *y;

		x = this.mine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (this.mine != null) {
			pWVar2 = this.stowed;
			y = this.mine._Grabbable_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar2,y);
			if (!bVar1) {
				return false;
			}
			if ((this.mine != null) && (pWVar2 = this.mine._Grabbable_k__BackingField, pWVar2 != null)) {
				if (pWVar2._IsStowed_k__BackingField == false) {
					return false;
				}
				return pWVar2._IsAttached_k__BackingField != false;
			}
		}
		ThrowNullReferenceException();
	}

	public bool IsMine(Grabbable g)
	{
		byte bVar1;
		bool bVar2;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(g,null);
		if (bVar2) {
			x = this.mine;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar2) {
				pWVar3 = this.mine._Grabbable_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (g == 0x0 && pWVar3 == null) {
					bVar1 = 1;
				}
				else {
					if (pWVar3 == null) {
						pWVar3 = g;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
					}
					else {
						if (g != null) {
							bVar1 = g == pWVar3;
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

	public bool TryGrab(HandGrabber hand)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Interaction_Grabbable_o *__this_01;
		float amplitude;
		UnityEngine_Vector3_o world;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Combat_CombatNetwork.get_MeleeAllowed();
		if ((!bVar1) || (bVar1 = Wardraft_Holster_KnifeHolster.MineHand(this,hand,method), !bVar1)) {
			return false;
		}
		if (hand != null) {
			if (hand._Held_k__BackingField != null) {
				return false;
			}
			__this_00 = UnityEngine_Component.get_transform(hand);
			if (__this_00 != null) {
				world = UnityEngine_Transform.get_position(__this_00);
				bVar1 = Wardraft_Holster_KnifeHolster.InZone(this,world,method_00);
				if (!bVar1) {
					return false;
				}
				bVar1 = Wardraft_Holster_KnifeHolster.get_MyKnifeInSheath(this,method_01);
				if (!bVar1) {
					return false;
				}
				if (this.mine != null) {
					__this_01 = this.mine._Grabbable_k__BackingField;
					this.stowed = 0x0;
					func_0x026009b8(&this.stowed,0);
					if (__this_01 != null) {
						method_02 = 0x0;
						Wardraft_Interaction_Grabbable.Draw(__this_01,hand);
						if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar2 != null) {
							amplitude = pWVar2.drawAmplitude;
							pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
							if (pWVar2 != null) {
								Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar2.drawDuration);
								Wardraft_Holster_KnifeHolster.PlaySound(this,true,method_02);
								return true;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool TryRelease(HandGrabber hand, IHandInteractable held)
	{
		byte bVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		MethodInfo *method_00;
		Wardraft_Interaction_IHandInteractable_o *method_01;
		MethodInfo *pMVar4;
		Wardraft_Interaction_Grabbable_o *x_00;
		Wardraft_Holster_GunSlots_o *x_01;
		float fVar5;
		UnityEngine_Vector3_o world;

		method_01 = held;
		bVar2 = Wardraft_Holster_KnifeHolster.MineHand(this,hand,method_01);
		if ((bVar2) && (held != null)) {
			bVar1 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
			if ((bVar1 <= (held.klass._2).naturalAligment) && ((held.klass._2).typeHierarchy[(ulong)bVar1 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(held,null);
				if (!bVar2) {
					if (held == null) {
		LAB_02885f84:
						ThrowNullReferenceException();
					}
					x =  UnityEngine_Component.GetComponent<object>(held, Method_UnityEngine_Component_GetComponent<Knife>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					pMVar4 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar2) {
						if ((hand == null) || (__this_00 = UnityEngine_Component.get_transform(hand), __this_00 == null)) goto LAB_02885f84;
						world = UnityEngine_Transform.get_position(__this_00);
						bVar2 = Wardraft_Holster_KnifeHolster.InZone(this,world,method_00);
						if (bVar2) {
							bVar2 = Wardraft_Holster_KnifeHolster.IsMine(this,held,pMVar4);
							if (!bVar2) {
								this._RefusedForeign_k__BackingField = this._RefusedForeign_k__BackingField + 1;
								return false;
							}
							x_00 = this.stowed;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(x_00,null);
							if (!bVar2) {
								x_01 = this.slots;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pMVar4 = 0x0;
								bVar2 = UnityEngine_Object.op_Inequality(x_01,null);
								if (!bVar2) {
		LAB_02885f44:
									Wardraft_Holster_KnifeHolster.StowMine(this,hand,pMVar4);
									return true;
								}
								if (this.slots != null) {
									fVar5 = Wardraft_Holster_GunSlots.RelativeHandSpeed(this.slots,hand,pMVar4);
									if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
									if (pWVar3 != null) {
										if (pWVar3.stowMaxReleaseSpeed < fVar5) {
											return false;
										}
										goto LAB_02885f44;
									}
								}
								goto LAB_02885f84;
							}
						}
					}
				}
			}
		}
		return false;
	}

	private void StowMine(HandGrabber hand)
	{
		bool bVar1;
		Wardraft_Holster_HolsterSettings_o *pWVar2;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Audio_SoundSet_o *pWVar4;
		Wardraft_Interaction_Grabbable_o *__this_00;
		float amplitude;
		UnityEngine_Vector3_o UVar5;

		if ((this.mine != null) && (__this_00 = this.mine._Grabbable_k__BackingField, __this_00 != null)) {
			Wardraft_Interaction_Grabbable.Stow(__this_00,2);
			this.stowed = __this_00;
			func_0x026009b8(&this.stowed,__this_00);
			Wardraft_Holster_KnifeHolster.Place(this,method_02);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(hand,null);
			if (!bVar1) {
		Wardraft_Holster_KnifeHolster__PlaySound:
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
				if (pWVar3 != null) {
					pWVar4 = pWVar3.sheathSound;
					UVar5 = Wardraft_Holster_KnifeHolster.get_HipWorld(this,method_00);
					if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
					if (pWVar3 != null) {
						bVar1 = Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar4,UVar5,0.9,1,pWVar3.soundRolloff);
						pWVar2 = Wardraft_Holster_HolsterSettings.Get((ulong)bVar1);
						if (pWVar2 != null) {
							pWVar4 = pWVar2.stowLayer;
							UVar5 = Wardraft_Holster_KnifeHolster.get_HipWorld(this,method_01);
							if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
							if (pWVar3 != null) {
								Wardraft_Audio_SfxPool.PlayWithRolloff(pWVar4,UVar5,0.8,1,pWVar3.soundRolloff);
								this._Stows_k__BackingField = this._Stows_k__BackingField + 1;
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
			if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
			if (pWVar3 != null) {
				amplitude = pWVar3.stowAmplitude;
				pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
				if ((pWVar3 != null) && (hand != null)) {
					Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar3.stowDuration);
					goto Wardraft_Holster_KnifeHolster__PlaySound;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool WouldAct(HandGrabber hand)
	{
		bool bVar1;
		byte bVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Interaction_Grabbable_o *pWVar3;
		MethodInfo *method_01;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;
		Wardraft_Interaction_Grabbable_o *y;
		UnityEngine_Vector3_o world;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar1) {
			world = UnityEngine_Transform.get_position(__this_00);
			bVar1 = Wardraft_Holster_KnifeHolster.InZone(this,world,method_00);
			if (bVar1) {
				pWVar3 = hand._Held_k__BackingField;
				if (pWVar3 == null) {
					x = this.mine;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar1) {
						return false;
					}
					if (this.mine != null) {
						pWVar3 = this.stowed;
						y = this.mine._Grabbable_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Equality(pWVar3,y);
						if (!bVar1) {
							return false;
						}
						if ((this.mine != null) && (pWVar3 = this.mine._Grabbable_k__BackingField, pWVar3 != null)) {
							if (pWVar3._IsStowed_k__BackingField != false) {
								return pWVar3._IsAttached_k__BackingField != false;
							}
							return false;
						}
					}
					ThrowNullReferenceException();
				}
				bVar2 = (Wardraft_Interaction_Grabbable_TypeInfo._2).naturalAligment;
				if (((bVar2 <= (pWVar3.klass._2).naturalAligment) && ((pWVar3.klass._2).typeHierarchy[(ulong)bVar2 - 1] == Wardraft_Interaction_Grabbable_TypeInfo)) && (bVar1 = Wardraft_Holster_KnifeHolster.IsMine(this,pWVar3,method_01), bVar1)) {
					pWVar3 = this.stowed;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (pWVar3 == null) {
						bVar2 = 1;
					}
					else {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = FUN_05467298(pWVar3);
						bVar2 = bVar2 ^ 1;
					}
					return (bool)(bVar2 & 1);
				}
			}
		}
		return false;
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Holster_KnifeHolster_c *method_00;
		UnityEngine_GameObject_o *pUVar4;
		Wardraft_Combat_CombatNetwork_o *pWVar5;
		Wardraft_Weapons_KnifeSettings_o *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		Wardraft_Interaction_HandGrabber_o *hand;
		Wardraft_Network_Items_ItemNetwork_o *i;
		MethodInfo *pMVar7;
		MethodInfo *in_x3;
		byte bVar8;
		System_Func_bool__o *pSVar9;
		System_Boolean_array *pSVar10;
		UnityEngine_Transform_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar11;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar12;
		Wardraft_Interaction_Grabbable_o **ppWVar13;
		Wardraft_Interaction_Grabbable_o *pWVar14;
		float amplitude;
		undefined1 auVar15 [16];

		method_00 = Wardraft_Holster_KnifeHolster_TypeInfo;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Holster_KnifeHolster_TypeInfo,method);
		}
		iVar3 = Wardraft_Holster_KnifeHolster.get_Side(method_00);
		if (iVar3 != this.builtSide) {
			Wardraft_Holster_KnifeHolster.BuildSheath(this,method_01);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Combat_CombatNetwork.get_MeleeAllowed();
		x = this.sheath;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		pMVar7 = extraout_x1_00;
		if (bVar2) {
			if ((this.sheath == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.sheath), pUVar4 == null)) goto LAB_02886564;
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
			pMVar7 = extraout_x1_01;
			if (bVar1 != bVar2) {
				if ((this.sheath == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.sheath), pUVar4 == null)) goto LAB_02886564;
				UnityEngine_GameObject.SetActive(pUVar4,bVar1);
				pMVar7 = extraout_x1_02;
			}
		}
		if (this._IsLocal_k__BackingField == false) {
			return;
		}
		pWVar5 = Wardraft_Holster_KnifeHolster.get_Combat(this,pMVar7);
		i = this.items;
		if (i == null) {
			i = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		Wardraft_Holster_KnifeHolster.Hook(this,pWVar5,i,in_x3);
		ppWVar11 = &this.mine;
		pWVar12 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar12,null);
		if ((bVar2) && (*ppWVar11 != null)) {
			*ppWVar11 = 0x0;
			func_0x026009b8(ppWVar11,0);
		}
		ppWVar13 = &this.stowed;
		pWVar14 = *ppWVar13;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar14,null);
		if ((bVar2) && (*ppWVar13 != null)) {
			*ppWVar13 = 0x0;
			func_0x026009b8(ppWVar13,0);
		}
		pWVar14 = *ppWVar13;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar14,null);
		pMVar7 = extraout_x1_03;
		if (bVar2) {
			if (*ppWVar13 == null) goto LAB_02886564;
			if ((*ppWVar13)._IsStowed_k__BackingField == false) {
				*ppWVar13 = 0x0;
				func_0x026009b8(ppWVar13,0);
				pMVar7 = extraout_x1_04;
			}
		}
		if (!bVar1) {
			pWVar12 = *ppWVar11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar12,null);
			if (bVar1) {
				Wardraft_Holster_KnifeHolster.TakeKnifeAway(this,method_02);
				this._KnivesRemovedForPlane_k__BackingField = this._KnivesRemovedForPlane_k__BackingField + 1;
			}
			this.needsKnife = true;
			return;
		}
		pWVar5 = Wardraft_Holster_KnifeHolster.get_Combat(this,pMVar7);
		if (pWVar5 == null) {
			bVar8 = 1;
		}
		else {
			bVar8 = pWVar5._LocalDead_k__BackingField ^ 1;
		}
		if ((bVar8 & this.needsKnife) != 0) {
			pWVar12 = *ppWVar11;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(pWVar12,null);
			if ((bVar1) && (bVar1 = Wardraft_Holster_KnifeHolster.SessionReady(this,method_03), bVar1)) {
				pMVar7 = extraout_x1_05;
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_06;
				}
				pSVar9 = Wardraft_Holster_KnifeHolster.ModeSuppressed;
				if (pSVar9 != null) {
					if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar9 = Wardraft_Holster_KnifeHolster.ModeSuppressed;
						if (pSVar9 == null) {
		LAB_02886564:
							ThrowNullReferenceException();
						}
					}
					auVar15 = (*(code *)pSVar9.invoke_impl)(pSVar9.method_code,pSVar9.method);
					pMVar7 = auVar15._8_8_;
					if ((auVar15._0_8_ & 1) != 0) goto LAB_02886534;
				}
				Wardraft_Holster_KnifeHolster.GiveKnife(this,pMVar7);
			}
		}
		LAB_02886534:
		Wardraft_Holster_KnifeHolster.ZoneHint(this,this.leftHand,0,in_x3);
		hand = this.rightHand;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar7 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar1) {
			bVar1 = Wardraft_Holster_KnifeHolster.WouldAct(this,hand,pMVar7);
			if (bVar1) {
				pSVar10 = this.wasInside;
				if (pSVar10 == null) goto LAB_02886a94;
				if ((uint)pSVar10.Length < 2) goto LAB_02886a98;
				if (pSVar10[1] == false) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
						if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar6 == null) goto LAB_02886a94;
						amplitude = pWVar6.zoneHintAmplitude;
						pWVar6 = Wardraft_Weapons_KnifeSettings.Get();
						if ((pWVar6 == null) || (hand == null)) goto LAB_02886a94;
						Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar6.zoneHintDuration);
						this._ZoneTicks_k__BackingField = this._ZoneTicks_k__BackingField + 1;
					}
				}
			}
			pSVar10 = this.wasInside;
			if (pSVar10 == null) {
		LAB_02886a94:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar10.Length < 2) {
		LAB_02886a98:
				ThrowIndexOutOfRangeException();
			}
			pSVar10[1] = bVar1;
		}
		return;
	}

	private bool SessionReady()
	{
		ushort uVar1;
		byte bVar2;
		VirtualInvokeData *pVVar3;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemNetwork_o *pWVar4;
		Wardraft_Network_Items_IItemTransport_c *pWVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Network_Items_IItemTransport_o *pWVar8;

		pWVar4 = this.items;
		if (pWVar4 == null) {
			pWVar4 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			bVar2 = 0;
			if (pWVar4 == null) goto LAB_02886654;
		}
		if (pWVar4._Active_k__BackingField == false) {
			pWVar8 = pWVar4._Transport_k__BackingField;
			pWVar5 = pWVar8.klass;
			uVar1._0_1_ = (pWVar5._2).rank;
			uVar1._1_1_ = (pWVar5._2).minimumAlignment;
			uVar6 = (ulong)uVar1;
			if (uVar6 != 0) {
				piVar7 = &((pWVar5._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar3 = pWVar5.vtable + (*piVar7 + 1);
						goto LAB_02886644;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar8,Wardraft_Network_Items_IItemTransport_TypeInfo,1);
		LAB_02886644:
			bVar2 = (*pVVar3.methodPtr)(pWVar8,pVVar3.method);
			bVar2 = bVar2 ^ 1;
		}
		else {
			bVar2 = 1;
		}
		LAB_02886654:
		return (bool)(bVar2 & 1);
	}

	private void ZoneHint(HandGrabber hand, int index)
	{
		bool bVar1;
		Wardraft_Weapons_KnifeSettings_o *pWVar2;
		MethodInfo *method_00;
		System_Boolean_array *pSVar3;
		float amplitude;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (!bVar1) {
			bVar1 = Wardraft_Holster_KnifeHolster.WouldAct(this,hand,method_00);
			if (bVar1) {
				pSVar3 = this.wasInside;
				if (pSVar3 == null) goto LAB_02886a94;
				if ((uint)pSVar3.Length <= (uint)index) goto LAB_02886a98;
				if (pSVar3[index] == false) {
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Interaction_HandGrabber._InputBlocked_k__BackingField == false) {
						if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
						if (pWVar2 == null) goto LAB_02886a94;
						amplitude = pWVar2.zoneHintAmplitude;
						pWVar2 = Wardraft_Weapons_KnifeSettings.Get();
						if ((pWVar2 == null) || (hand == null)) goto LAB_02886a94;
						Wardraft_Interaction_HandGrabber.Haptic(hand,amplitude,pWVar2.zoneHintDuration);
						this._ZoneTicks_k__BackingField = this._ZoneTicks_k__BackingField + 1;
					}
				}
			}
			pSVar3 = this.wasInside;
			if (pSVar3 == null) {
		LAB_02886a94:
				ThrowNullReferenceException();
			}
			if ((uint)pSVar3.Length <= (uint)index) {
		LAB_02886a98:
				ThrowIndexOutOfRangeException();
			}
			pSVar3[index] = bVar1;
		}
		return;
	}

	public void GiveKnife()
	{
		long lVar1;
		bool bVar2;
		Wardraft_Weapons_KnifeSettings_o *pWVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Interaction_Grabbable_o *__this_01;
		UnityEngine_Transform_o *x;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar5;
		System_String_o *key;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		Wardraft_Network_Items_ItemNetwork_SpawnOptions_o WStack_b0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined7 uStack_68;
		undefined1 uStack_61;
		undefined7 uStack_60;
		long lStack_58;

		lVar1 = tpidr_el0;
		lStack_58 = *(long *)(lVar1 + 0x28);
		__this_00 = this.items;
		if (__this_00 == null) {
			__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (__this_00 == null) goto LAB_028868bc;
		}
		x = this.sheath;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) goto LAB_028868bc;
		ppWVar4 = &this.mine;
		pWVar5 = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar2) {
			Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,*ppWVar4);
		}
		this.needsKnife = false;
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Weapons_KnifeSettings.Get();
		if ((pWVar3 != null) && (this.sheath != null)) {
			key = pWVar3.knifeKey;
			position = UnityEngine_Transform.get_position(this.sheath);
			if (this.sheath != null) {
				rotation = UnityEngine_Transform.get_rotation(this.sheath);
				uStack_80 = 0;
				uStack_78 = 0;
				uStack_70 = 0;
				uStack_68 = 0;
				uStack_61 = 0;
				uStack_60 = 0;
				WStack_b0.holdStill = false;
				WStack_b0._1_3_ = 0;
				WStack_b0.tag = 0x385;
				WStack_b0.chambered = false;
				WStack_b0._17_3_ = 0;
				WStack_b0.rounds = 0;
				WStack_b0.insertMag = 0x0;
				WStack_b0._41_7_ = 0;
				WStack_b0.grabWith._1_7_ = 0;
				WStack_b0.reserve._0_1_ = 0;
				WStack_b0._25_8_ = 0;
				WStack_b0.exactPose = true;
				pWVar5 = Wardraft_Network_Items_ItemNetwork.Spawn(__this_00,key,position,rotation,&WStack_b0);
				*ppWVar4 = pWVar5;
				func_0x026009b8(ppWVar4,pWVar5);
				pWVar5 = *ppWVar4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(pWVar5,null);
				if (!bVar2) {
					if ((*ppWVar4 == null) || (__this_01 = (*ppWVar4)._Grabbable_k__BackingField, __this_01 == null)) goto LAB_028868ec;
					Wardraft_Interaction_Grabbable.Stow(__this_01,2);
					this.stowed = __this_01;
					func_0x026009b8(&this.stowed,__this_01);
					Wardraft_Holster_KnifeHolster.Place(this,method_00);
					this._Given_k__BackingField = this._Given_k__BackingField + 1;
				}
		LAB_028868bc:
				if (*(long *)(lVar1 + 0x28) == lStack_58) {
					return;
				}
				FUN_05699c00();
			}
		}
		LAB_028868ec:
		ThrowNullReferenceException();
	}

	public void TakeKnifeAway()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o *x;

		__this_00 = this.items;
		if (__this_00 == null) {
			__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		ppWVar4 = &this.mine;
		x = *ppWVar4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if ((__this_00 != null) && (bVar3)) {
			Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,*ppWVar4);
		}
		this.mine = 0x0;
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

	private void Hook(CombatNetwork c, ItemNetwork i)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		System_Action_int__o *pSVar6;
		System_Action_o *pSVar7;
		System_Action_int__o **ppSVar8;
		System_Action_int__o *a;
		Wardraft_Network_Items_ItemNetwork_o **ppWVar9;
		Wardraft_Combat_CombatNetwork_o **ppWVar10;
		Wardraft_Network_Items_ItemNetwork_o *pWVar11;
		Wardraft_Combat_CombatNetwork_o *pWVar12;

		ppWVar10 = &this.hookedCombat;
		pWVar12 = *ppWVar10;
		if (pWVar12 != c) {
			if (pWVar12 != null) {
				pSVar6 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnDied__,null);
				Wardraft_Combat_CombatNetwork.remove_LocalDied(pWVar12,pSVar6);
				pWVar12 = this.hookedCombat;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnRespawned__);
				if (pWVar12 == null) goto LAB_02885104;
				Wardraft_Combat_CombatNetwork.remove_LocalRespawned(pWVar12,pSVar7);
			}
			*ppWVar10 = c;
			func_0x026009b8(ppWVar10,c);
			pWVar12 = *ppWVar10;
			if (pWVar12 != null) {
				pSVar6 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnDied__,null);
				Wardraft_Combat_CombatNetwork.add_LocalDied(pWVar12,pSVar6);
				pWVar12 = this.hookedCombat;
				pSVar7 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar7,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnRespawned__);
				if (pWVar12 == null) {
		LAB_02885104:
					ThrowNullReferenceException();
				}
				Wardraft_Combat_CombatNetwork.add_LocalRespawned(pWVar12,pSVar7);
			}
		}
		ppWVar9 = &this.hookedItems;
		pWVar11 = *ppWVar9;
		if (pWVar11 != i) {
			if (pWVar11 != null) {
				pSVar6 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnPlayerLeft__, 0x0);
				Wardraft_Network_Items_ItemNetwork.remove_PlayerLeft(pWVar11,pSVar6);
			}
			*ppWVar9 = i;
			func_0x026009b8(ppWVar9,i);
			pWVar11 = *ppWVar9;
			if (pWVar11 != null) {
				pSVar6 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar6,this, (longlong)Method_Wardraft_Holster_KnifeHolster_OnPlayerLeft__, 0x0);
				ppSVar8 = &pWVar11.PlayerLeft;
				a = *ppSVar8;
				do {
					pSVar3 = System_Delegate.Combine(a,pSVar6);
					pSVar1 = System_Action<int>_TypeInfo;
					if (pSVar3 == null) {
						lVar4 = 0;
					}
					else {
						lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
						if (lVar4 == 0) {
							ThrowInvalidCastException(pSVar3,pSVar1);
						}
					}
					pSVar5 = func_0x025c3720(ppSVar8,lVar4,a);
					bVar2 = a != pSVar5;
					a = pSVar5;
				} while (bVar2);
				return;
			}
		}
		return;
	}

	private void OnDied(int killer)
	{
		ulong *puVar1;
		int iVar2;
		char cVar3;
		bool bVar4;
		Il2CppObject *arg0;
		System_String_o *message;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar5;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar6;
		Wardraft_Interaction_Grabbable_o *__this_01;
		int iStack_34;

		ppWVar5 = &this.mine;
		pWVar6 = *ppWVar5;
		this.needsKnife = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
		__this_01 = 0x0;
		if (bVar4) {
			if (*ppWVar5 == null) goto LAB_02886cd0;
			__this_01 = (*ppWVar5)._Grabbable_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar4) {
			if (__this_01 == null) {
		LAB_02886cd0:
				ThrowNullReferenceException();
			}
			if ((__this_01._HeldElsewhere_k__BackingField != false) && (bVar4 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_01), !bVar4)) {
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Holster_KnifeHolster. _KnivesLeftWithHolder_k__BackingField;
				if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Holster_KnifeHolster._KnivesLeftWithHolder_k__BackingField = iVar2 + 1;
				if (*ppWVar5 == null) goto LAB_02886cd0;
				iStack_34 = (*ppWVar5).itemId;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
				message = System_String.Format("[Knife] died: our knife #{0} is in another player's hand, it stays with them.",arg0);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				this.mine = 0x0;
				goto code_r0x026009b8;
			}
		}
		__this_00 = this.items;
		if (__this_00 == null) {
			__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
		}
		pWVar6 = this.mine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pWVar6,null);
		if ((__this_00 != null) && (bVar4)) {
			Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,this.mine);
		}
		this.mine = 0x0;
		code_r0x026009b8:
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.mine >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar4) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.mine >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_KnivesLeftWithHolder()
	{
		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Holster_KnifeHolster. _KnivesLeftWithHolder_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_KnivesLeftWithHolder(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Holster_KnifeHolster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Holster_KnifeHolster_TypeInfo,method);
		}
		Wardraft_Holster_KnifeHolster._KnivesLeftWithHolder_k__BackingField = value;
		return;
	}

	public static bool IsOrphanKnife(ItemNetwork net, NetworkedGrabbable item)
	{
		Il2CppObject *x;
		bool bVar1;
		int iVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *this;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_48;

		SStack_48._dictionary = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._currentValue = 0x0;
		if (net != null) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(item,null);
			if (!bVar1) {
				bVar1 = Wardraft_Network_Items_ItemNetwork.IsNewestOfOwner(net,item);
				if (!bVar1) {
					return true;
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (__this_00 != null) {
					iVar2 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(net,item);
					if (iVar2 == 0) {
						return __this_00._LocalDead_k__BackingField != false;
					}
					this =  Wardraft_Combat_CombatNetwork.get_Players(__this_00);
					if (this == null)
					{
						ThrowNullReferenceException();
					}
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_48,this,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					do {
						do {
							bVar1 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
							x = SStack_48._currentValue;
							if (!bVar1) {
								bVar1 = false;
								iVar2 = 10;
								goto LAB_02886f68;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_Object.op_Inequality(x,null);
						} while (!bVar1);
					} while (*(int *)&(((long)x + 0x48)).monitor != iVar2);
					iVar2 = 9;
					bVar1 = *(char *)((long)&(((long)x + 0x48)).m_CachedPtr + 4) != '\0';
		LAB_02886f68:
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
					return (bool)(bVar1 | iVar2 != 9);
				}
			}
		}
		return false;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void InstallOrphanRule()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Func_ItemNetwork__NetworkedGrabbable__bool__o *this;
		System_Func_ItemNetwork__NetworkedGrabbable__bool__o **ppSVar4;

		this =  func_0x02600c80(System_Func<ItemNetwork,_NetworkedGrabbable,_bool>_TypeInfo);
		System_Func<object,_object,_bool>.ctor(this,0x0, (longlong)Method_Wardraft_Holster_KnifeHolster_IsOrphanKnife__, 0x0);
		ppSVar4 = &Wardraft_Network_Items_ItemNetwork.KnifeOrphaned;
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

	private void OnRespawned()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Wardraft_Network_Items_ItemNetwork_o *__this_00;
		Wardraft_Network_Items_NetworkedGrabbable_o *pWVar4;
		Wardraft_Network_Items_NetworkedGrabbable_o **ppWVar5;

		this.needsKnife = true;
		pWVar4 = this.mine;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar3) {
			__this_00 = this.items;
			if (__this_00 == null) {
				__this_00 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			}
			ppWVar5 = &this.mine;
			pWVar4 = *ppWVar5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if ((__this_00 != null) && (bVar3)) {
				Wardraft_Network_Items_ItemNetwork.Despawn(__this_00,*ppWVar5);
			}
			this.mine = 0x0;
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
		return;
	}

	private void OnPlayerLeft(int actor)
	{
		ushort uVar1;
		Il2CppObject *item;
		bool bVar2;
		int iVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		System_Collections_Generic_List_NetworkedGrabbable__o *result;
		Wardraft_Network_Items_IItemTransport_c *pWVar6;
		Wardraft_Interaction_Grabbable_o *__this_00;
		ulong uVar7;
		int *piVar8;
		Wardraft_Network_Items_ItemNetwork_o *__this_01;
		Wardraft_Network_Items_IItemTransport_o *pWVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_68;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;

		SStack_50._list = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		__this_01 = this.items;
		if (__this_01 == null) {
			__this_01 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
			if (__this_01 == null) {
				return;
			}
		}
		if (__this_01._Active_k__BackingField != false) {
			pWVar9 = __this_01._Transport_k__BackingField;
			if (pWVar9 == null) {
		LAB_028873e4:
				ThrowNullReferenceException();
			}
			pWVar6 = pWVar9.klass;
			uVar1._0_1_ = (pWVar6._2).rank;
			uVar1._1_1_ = (pWVar6._2).minimumAlignment;
			uVar7 = (ulong)uVar1;
			if (uVar7 != 0) {
				piVar8 = &((pWVar6._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Network_Items_IItemTransport_TypeInfo) {
						pVVar5 = pWVar6.vtable + (*piVar8 + 3);
						goto LAB_02887280;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Network_Items_IItemTransport_TypeInfo,3);
		LAB_02887280:
			iVar3 = (*pVVar5.methodPtr)(pWVar9,pVVar5.method);
			iVar4 = Wardraft_Network_Items_ItemNetwork.get_LocalActor(__this_01);
			if (iVar3 == iVar4) {
				result =  func_0x02600c80(System_Collections_Generic_List<NetworkedGrabbable>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(result,  Method_System_Collections_Generic_List<NetworkedGrabbable>__ctor__);
				Wardraft_Network_Items_ItemNetwork.GetRuntimeItems(__this_01,result);
				if (result == null) goto LAB_028873e4;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_68,result,  Method_System_Collections_Generic_List<NetworkedGrabbable>_GetEnumerator__);
				SStack_50._index = SStack_68._index;
				SStack_50._version = SStack_68._version;
				SStack_50._list = SStack_68._list;
				SStack_50._current = SStack_68._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_MoveNext__), item = SStack_50._current, bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(item,null);
					if (((bVar2) && (iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeTag(__this_01,item), iVar3 == 0x385)) && (iVar3 = Wardraft_Network_Items_ItemNetwork.RuntimeOwner(__this_01,item), iVar3 == actor)) {
						__this_00 = *(Wardraft_Interaction_Grabbable_o **)((long)item + 0x28);
						if ((__this_00._HeldElsewhere_k__BackingField == false) && (bVar2 = Wardraft_Interaction_Grabbable.get_IsHeld(__this_00), !bVar2)) {
							Wardraft_Network_Items_ItemNetwork.Despawn(__this_01,item);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_List_Enumerator<NetworkedGrabbable>_Dispose__);
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Boolean_array *pSVar1;

		pSVar1 = func_0x02600adc(bool___TypeInfo,2);
		this.wasInside = pSVar1;
		func_0x026009b8();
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
		Wardraft_Holster_KnifeHolster_StaticFields *pWVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<KnifeHolster>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<KnifeHolster>__ctor__);
		Wardraft_Holster_KnifeHolster.Local = this;
		pWVar4 = Wardraft_Holster_KnifeHolster_TypeInfo.static_fields;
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

