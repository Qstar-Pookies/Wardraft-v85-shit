// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(950)]
public sealed class PlaneArrivalVisibility : MonoBehaviour // TypeDefIndex: 280
{
	// Fields
	public static readonly Bounds HeadBox; // 0x0
	public const float DwellSeconds = 0.3;
	public static bool Enabled; // 0x18
	[CompilerGenerated]
	private static int <Hides>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static int <Reveals>k__BackingField; // 0x20
	private static PlaneArrivalVisibility instance; // 0x28
	private readonly Dictionary<PlayerCombatState, float> insideSince; // 0x20
	private readonly List<PlayerCombatState> prune; // 0x28
	private bool wasActive; // 0x30
	[CompilerGenerated]
	private static int <LateHides>k__BackingField; // 0x30
	private int lastTickFrame; // 0x34
	public static float NearTimeoutSeconds; // 0x34
	public const float NearRadius = 40;
	[CompilerGenerated]
	private static int <TimeoutReveals>k__BackingField; // 0x38
	private readonly Dictionary<PlayerCombatState, float> hiddenSince; // 0x38

	// Properties
	public static int Hides { get; set; }
	public static int Reveals { get; set; }
	public static int LateHides { get; set; }
	public static int TimeoutReveals { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Hides()
	{
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneArrivalVisibility._Hides_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Hides(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneArrivalVisibility._Hides_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Reveals()
	{
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneArrivalVisibility. _Reveals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Reveals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneArrivalVisibility._Reveals_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_CargoPlane_PlaneArrivalVisibility_o **ppWVar4;
		Wardraft_CargoPlane_PlaneArrivalVisibility_o *pWVar5;

		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_PlaneArrivalVisibility.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[PlaneArrivalVisibility]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<PlaneArrivalVisibility>__);
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo);
			}
			ppWVar4 = &Wardraft_CargoPlane_PlaneArrivalVisibility.instance;
			*ppWVar4 = pWVar5;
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
		ThrowNullReferenceException();
	}

	public static bool InsidePlane(Vector3 head)
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneArrivalVisibility_StaticFields *pWVar2;
		UnityEngine_Bounds_o UStack_50;

		UStack_50.m_Center.x = 0.0;
		UStack_50.m_Center.y = 0.0;
		UStack_50.m_Center.z = 0.0;
		UStack_50.m_Extents.x = 0.0;
		UStack_50.m_Extents.y = 0.0;
		UStack_50.m_Extents.z = 0.0;
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo.static_fields;
		UStack_50._8_8_ = *(undefined8 *)&(pWVar2.HeadBox).m_Center.z;
		UStack_50.m_Center.x = (pWVar2.HeadBox).m_Center.x;
		UStack_50.m_Center.y = (pWVar2.HeadBox).m_Center.y;
		UStack_50.m_Extents.y = (pWVar2.HeadBox).m_Extents.y;
		UStack_50.m_Extents.z = (pWVar2.HeadBox).m_Extents.z;
		bVar1 = UnityEngine_Bounds.Contains(&UStack_50,head);
		return bVar1;
	}

	public static bool WouldHide(PlayerCombatState p, float insideForSeconds)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_CargoPlane_PlaneArrivalVisibility_c *method_00;
		MethodInfo *extraout_x1;
		UnityEngine_Vector3_o head;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(p,null);
		if (!bVar1) {
			return false;
		}
		if (p != null) {
			if (p._IsLocal_k__BackingField != false) {
				return false;
			}
			bVar1 = Wardraft_Combat_PlayerCombatState.get_RemoteDiving(p);
			if (bVar1) {
				return false;
			}
			pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(p);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (!bVar1) {
				return true;
			}
			pUVar2 = Wardraft_Combat_PlayerCombatState.get_Head(p);
			if (pUVar2 != null) {
				head = UnityEngine_Transform.get_position(pUVar2);
				method_00 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility.InsidePlane(head,method_00);
				return (bool)(insideForSeconds < 0.3 | (bVar1 ^ 0xffU) & 1);
			}
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar6;
		Il2CppObject *obj;
		int iVar7;
		undefined1 auVar8 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneArrivalVisibility_Tick__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar5 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar7 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar6 + 0x18) <= iVar7) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar1;
				pSVar4 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				apSStack_58[0] = pSVar4;
				func_0x026009b8(apSStack_58,pSVar4);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar6,iVar7,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar1 < iVar2) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar3 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar1 == uVar3) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar8 = FUN_036e6bd4(pSVar6,iVar7, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar8._8_8_;
				pSVar4 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar4 != null) {
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar4);
					}
					if (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar4;
						ThrowInvalidCastException(pSVar4);
					}
				}
				pSStack_68 = pSVar4;
				func_0x026009b8(&pSStack_68,pSVar4);
				pSVar6 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar6,iVar7,auVar8._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar7 = iVar7 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_o *__this_00;
		System_Delegate_o *pSVar3;
		MethodInfo *extraout_x1;
		undefined8 uVar4;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar5;
		Il2CppObject *obj;
		int iVar6;
		undefined1 auVar7 [16];
		System_Delegate_o *apSStack_48 [2];
		bool abStack_34 [4];

		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneArrivalVisibility_Tick__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar4 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_01;
		}
		apSStack_48[0] = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		iVar6 = 0;
		while( true ) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar5 + 0x18) <= iVar6) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 < iVar2) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			iVar2 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar1 == iVar2) break;
			iVar6 = iVar6 + 1;
		}
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		auVar7 = FUN_036e6bd4(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
		apSStack_48[0] = auVar7._8_8_;
		pSVar3 = System_Delegate.Remove(apSStack_48[0],__this_00);
		if (pSVar3 != null) {
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				ThrowInvalidCastException(pSVar3);
			}
			if (pSVar3.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				apSStack_48[0] = pSVar3;
				ThrowInvalidCastException(pSVar3);
			}
		}
		apSStack_48[0] = pSVar3;
		func_0x026009b8(apSStack_48,pSVar3);
		pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		FUN_036e6c2c(pSVar5,iVar6,auVar7._0_8_,apSStack_48[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		if (apSStack_48[0] == null) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			FUN_036e8740(pSVar5,iVar6, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_RemoveAt__);
		}
		LAB_05435414:
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}

	private void LateUpdate()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		iVar1 = this.lastTickFrame;
		iVar2 = UnityEngine_Time.get_frameCount();
		iVar3 = UnityEngine_Time.get_frameCount();
		this.lastTickFrame = iVar3;
		method_00 = extraout_x1;
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_02;
		}
		iVar3 = Wardraft_CargoPlane_PlaneArrivalVisibility._Hides_k__BackingField;
		Wardraft_CargoPlane_PlaneArrivalVisibility.Apply(this,method_00);
		if (iVar1 == iVar2) {
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar3 < Wardraft_CargoPlane_PlaneArrivalVisibility. _Hides_k__BackingField) {
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility. _LateHides_k__BackingField;
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneArrivalVisibility._LateHides_k__BackingField = iVar1 + 1;
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_LateHides()
	{
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneArrivalVisibility. _LateHides_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LateHides(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneArrivalVisibility._LateHides_k__BackingField = value;
		return;
	}

	private void Tick()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		iVar1 = this.lastTickFrame;
		iVar2 = UnityEngine_Time.get_frameCount();
		iVar3 = UnityEngine_Time.get_frameCount();
		this.lastTickFrame = iVar3;
		method_00 = extraout_x1;
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_02;
		}
		iVar3 = Wardraft_CargoPlane_PlaneArrivalVisibility._Hides_k__BackingField;
		Wardraft_CargoPlane_PlaneArrivalVisibility.Apply(this,method_00);
		if (iVar1 == iVar2) {
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar3 < Wardraft_CargoPlane_PlaneArrivalVisibility. _Hides_k__BackingField) {
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility. _LateHides_k__BackingField;
				if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_PlaneArrivalVisibility._LateHides_k__BackingField = iVar1 + 1;
			}
		}
		return;
	}

	private void Apply()
	{
		uint uVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		int iVar4;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *pMVar6;
		System_Collections_Generic_List_PlayerCombatState__o *pSVar7;
		Wardraft_Combat_PlayerCombatState_array *pWVar8;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		float now;
		System_Collections_Generic_Dictionary_KeyCollection_Enumerator_TKey__TValue__o SStack_e8;
		System_Collections_Generic_List_Enumerator_T__o SStack_d0;
		System_Collections_Generic_Dictionary_KeyCollection_Enumerator_TKey__TValue__o SStack_b0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		SStack_b0._dictionary = 0x0;
		SStack_b0._index = 0;
		SStack_b0._version = 0;
		SStack_b0._currentKey = 0x0;
		SStack_d0._list = 0x0;
		SStack_d0._index = 0;
		SStack_d0._version = 0;
		SStack_d0._current = 0x0;
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo,method);
			method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		}
		Wardraft_CargoPlane_Destinations_TypeInfo = method_00;
		if ((__this_01 != null) && (Wardraft_CargoPlane_PlaneArrivalVisibility.Enabled != false)) {
			if ((method_00._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_CargoPlane_Destinations.get_InPlane(method_00);
			if (bVar3) {
				this.wasActive = true;
				now = UnityEngine_Time.get_unscaledTime();
				__this_00 =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
				if (__this_00 != null)
				{
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_e8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					SStack_90._index = SStack_e8._index;
					SStack_90._version = SStack_e8._version;
					SStack_90._dictionary = SStack_e8._dictionary;
					SStack_90._currentValue = SStack_e8._currentKey;
					while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), pIVar2 = SStack_90._currentValue, bVar3) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar6 = 0x0;
						bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
						if (!bVar3) {
							if ((*(bool *)((long)pIVar2 + 0x54) == false) && (*(bool *)((long)pIVar2 + 0x1c4) == false)) {
								bVar3 = Wardraft_Combat_PlayerCombatState.get_RemoteDiving(pIVar2);
								if (bVar3) {
									bVar3 = false;
								}
								else {
									bVar3 = Wardraft_CargoPlane_PlaneArrivalVisibility.Settled(this,pIVar2,now,pMVar6);
									bVar3 = (bool)(~bVar3 & 1);
								}
								if (bVar3 != *(bool *)((long)pIVar2 + 0x71)) {
									Wardraft_Combat_PlayerCombatState.SetArrivalHidden(pIVar2,bVar3);
									uVar1 = (Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished;
									if (bVar3 == false) {
										if (uVar1 == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0)
										{
											func_0x02600b6c();
										}
										iVar4 = Wardraft_CargoPlane_PlaneArrivalVisibility. _Reveals_k__BackingField;
										if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0)
										{
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_PlaneArrivalVisibility. _Reveals_k__BackingField = iVar4 + 1;
									}
									else {
										if (uVar1 == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0)
										{
											func_0x02600b6c();
										}
										iVar4 = Wardraft_CargoPlane_PlaneArrivalVisibility. _Hides_k__BackingField;
										if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0)
										{
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_PlaneArrivalVisibility. _Hides_k__BackingField = iVar4 + 1;
									}
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
					if (this.insideSince != null) {
						iVar4 = System_Collections_Generic_Dictionary<object,_float>.get_Count( this.insideSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_get_Count__);
						if (0x20 < iVar4) {
							pSVar7 = this.prune;
							if (pSVar7 == null) goto LAB_02cb8cb0;
							iVar4 = pSVar7._size;
							pSVar7._size = 0;
							pSVar7._version = pSVar7._version + 1;
							if (0 < iVar4) {
								System_Array.Clear(pSVar7._items,0,iVar4);
							}
							if ((this.insideSince == null) || (pSVar5 = System_Collections_Generic_Dictionary<object,_float>.get_Keys( this.insideSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_get_Keys__), pSVar5 == null)) goto LAB_02cb8cb0;
							System_Collections_Generic_Dictionary_KeyCollection<object,_float>.GetEnumerator(&SStack_e8,pSVar5,  Method_System_Collections_Generic_Dictionary_KeyCollection<PlayerCombatState,_float>_GetEnumerator__);
							SStack_b0._index = SStack_e8._index;
							SStack_b0._version = SStack_e8._version;
							SStack_b0._dictionary = SStack_e8._dictionary;
							SStack_b0._currentKey = SStack_e8._currentKey;
							while (bVar3 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<object,_float>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<PlayerCombatState,_float>_MoveNext__), pIVar2 = SStack_b0._currentKey, bVar3) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
								pMVar6 = Method_System_Collections_Generic_List<PlayerCombatState>_Add__;
								if (bVar3) {
									pSVar7 = this.prune;
									pWVar8 = pSVar7._items;
									pSVar7._version = pSVar7._version + 1;
									uVar1 = pSVar7._size;
									if (uVar1 < (uint)pWVar8.Length) {
										pSVar7._size = uVar1 + 1;
										pWVar8[(int)uVar1] = pIVar2;
										func_0x026009b8(pWVar8.m_Items + (int)uVar1,pIVar2);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(pSVar7,pIVar2, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
							System_Collections_Generic_Dictionary_KeyCollection_Enumerator<object,_float>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<PlayerCombatState,_float>_Dispose__);
							if (this.prune == null) goto LAB_02cb8cb0;
							System_Collections_Generic_List<object>.GetEnumerator(&SStack_e8, this.prune,  Method_System_Collections_Generic_List<PlayerCombatState>_GetEnumerator__);
							SStack_d0._index = SStack_e8._index;
							SStack_d0._version = SStack_e8._version;
							SStack_d0._list = SStack_e8._dictionary;
							SStack_d0._current = SStack_e8._currentKey;
							while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<PlayerCombatState>_MoveNext__), bVar3) {
								System_Collections_Generic_Dictionary<object,_float>.Remove( this.insideSince,SStack_d0._current,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Remove__);
							}
							System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<PlayerCombatState>_Dispose__);
						}
						if (this.hiddenSince != null) {
							iVar4 = System_Collections_Generic_Dictionary<object,_float>.get_Count( this.hiddenSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_get_Count__);
							if (iVar4 < 0x21) {
								return;
							}
							pSVar7 = this.prune;
							if (pSVar7 != null) {
								iVar4 = pSVar7._size;
								pSVar7._size = 0;
								pSVar7._version = pSVar7._version + 1;
								if (0 < iVar4) {
									System_Array.Clear(pSVar7._items,0,iVar4);
								}
								if ((this.hiddenSince != null) && (pSVar5 = System_Collections_Generic_Dictionary<object,_float>.get_Keys( this.hiddenSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_get_Keys__), pSVar5 !=  0x0)) {
									System_Collections_Generic_Dictionary_KeyCollection<object,_float>.GetEnumerator(&SStack_e8,pSVar5,  Method_System_Collections_Generic_Dictionary_KeyCollection<PlayerCombatState,_float>_GetEnumerator__);
									SStack_b0._index = SStack_e8._index;
									SStack_b0._version = SStack_e8._version;
									SStack_b0._dictionary = SStack_e8._dictionary;
									SStack_b0._currentKey = SStack_e8._currentKey;
									while (bVar3 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<object,_float>.MoveNext(&SStack_b0,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<PlayerCombatState,_float>_MoveNext__), pIVar2 = SStack_b0._currentKey, bVar3) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar3 = UnityEngine_Object.op_Equality(pIVar2,null);
										pMVar6 = Method_System_Collections_Generic_List<PlayerCombatState>_Add__;
										if (bVar3) {
											pSVar7 = this.prune;
											pWVar8 = pSVar7._items;
											pSVar7._version = pSVar7._version + 1;
											uVar1 = pSVar7._size;
											if (uVar1 < (uint)pWVar8.Length) {
												pSVar7._size = uVar1 + 1;
												pWVar8[(int)uVar1] = pIVar2;
												func_0x026009b8(pWVar8.m_Items + (int)uVar1,pIVar2);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(pSVar7,pIVar2, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
									System_Collections_Generic_Dictionary_KeyCollection_Enumerator<object,_float>.Dispose(&SStack_b0,  Method_System_Collections_Generic_Dictionary_KeyCollection_Enumerator<PlayerCombatState,_float>_Dispose__);
									if (this.prune != null) {
										System_Collections_Generic_List<object>.GetEnumerator(&SStack_e8, this.prune,  Method_System_Collections_Generic_List<PlayerCombatState>_GetEnumerator__);
										SStack_d0._index = SStack_e8._index;
										SStack_d0._version = SStack_e8._version;
										SStack_d0._list = SStack_e8._dictionary;
										SStack_d0._current = SStack_e8._currentKey;
										while( true ) {
											bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<PlayerCombatState>_MoveNext__);
											if (!bVar3) {
												System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_d0,  Method_System_Collections_Generic_List_Enumerator<PlayerCombatState>_Dispose__);
												return;
											}
											if (this.hiddenSince == null) break;
											System_Collections_Generic_Dictionary<object,_float>.Remove( this.hiddenSince,SStack_d0._current,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Remove__);
										}
										ThrowNullReferenceException();
									}
								}
							}
						}
					}
				}
		LAB_02cb8cb0:
				ThrowNullReferenceException();
			}
		}
		if (this.wasActive != false) {
			Wardraft_CargoPlane_PlaneArrivalVisibility.ReleaseAll(this,__this_01,in_x2);
		}
		this.wasActive = false;
		return;
	}

	[CompilerGenerated]
	public static int get_TimeoutReveals()
	{
		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneArrivalVisibility. _TimeoutReveals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TimeoutReveals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneArrivalVisibility. _TimeoutReveals_k__BackingField = value;
		return;
	}

	private bool Settled(PlayerCombatState p, float now)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		System_Collections_Generic_Dictionary_PlayerCombatState__float__o *__this_01;
		Wardraft_CargoPlane_PlaneArrivalVisibility_StaticFields *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		float fStack_6c;
		float fStack_68;
		float fStack_64;
		float fStack_60;
		int iStack_58;
		float fStack_54;

		fStack_54 = 0.0;
		bVar2 = Wardraft_CargoPlane_PlaneArrivalVisibility.SettledInBox(this,p,now,method);
		__this_01 = this.hiddenSince;
		if (__this_01 == null) {
		LAB_02cb9548:
			ThrowNullReferenceException();
		}
		if (bVar2) {
			System_Collections_Generic_Dictionary<object,_float>.Remove(__this_01,p, Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Remove__);
		LAB_02cb9288:
			bVar2 = true;
		}
		else {
			bVar2 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue(__this_01, p,&fStack_54,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_TryGetValue__);
			if (!bVar2) {
				if (this.hiddenSince == null) goto LAB_02cb9548;
				System_Collections_Generic_Dictionary<object,_float>.set_Item(this.hiddenSince, p,now,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_set_Item__);
				fStack_54 = now;
			}
			if (p == null) goto LAB_02cb9548;
			__this_00 = Wardraft_Combat_PlayerCombatState.get_Head(p);
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo);
			}
			if (0.0 < Wardraft_CargoPlane_PlaneArrivalVisibility.NearTimeoutSeconds) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
				fVar4 = fStack_54;
				if (bVar2) {
					if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_CargoPlane_PlaneArrivalVisibility.NearTimeoutSeconds <= now - fVar4) {
						if (__this_00 == null) goto LAB_02cb9548;
						UVar7 = UnityEngine_Transform.get_position(__this_00);
						if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo.static_fields;
						fVar4 = UVar7.x - (pWVar3.HeadBox).m_Center.x;
						fVar5 = UVar7.y - (pWVar3.HeadBox).m_Center.y;
						fVar6 = UVar7.z - (pWVar3.HeadBox).m_Center.z;
						if (fVar4 * fVar4 + fVar5 * fVar5 + fVar6 * fVar6 < 1600.0) {
							if (p.arrivalHidden != false) {
								if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility. _TimeoutReveals_k__BackingField;
								if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_CargoPlane_PlaneArrivalVisibility. _TimeoutReveals_k__BackingField = iVar1 + 1;
								iStack_58 = p._Actor_k__BackingField;
								arg0 = func_0x02600b74(int_TypeInfo,&iStack_58);
								UVar7 = UnityEngine_Transform.get_position(__this_00);
								fStack_60 = UVar7.z;
								fStack_64 = UVar7.y;
								fStack_68 = UVar7.x;
								arg1 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&fStack_68);
								fStack_6c = now - fStack_54;
								arg2 = func_0x02600b74(float_TypeInfo,&fStack_6c);
								message = System_String.Format("[VisCheck] unhid {0} reason=plane-head-outside-box head={1:F1} hidden {2:F0} s",arg0,arg1,arg2);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
							goto LAB_02cb9288;
						}
					}
				}
			}
			bVar2 = false;
		}
		return bVar2;
	}

	private bool SettledInBox(PlayerCombatState p, float now)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		Wardraft_CargoPlane_PlaneArrivalVisibility_c *method_00;
		UnityEngine_Vector3_o head;
		float fStack_44;

		fStack_44 = 0.0;
		if (p == null) goto LAB_02cb97a0;
		__this_00 = Wardraft_Combat_PlayerCombatState.get_Head(p);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if (__this_00 == null) goto LAB_02cb97a0;
			head = UnityEngine_Transform.get_position(__this_00);
			method_00 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility.InsidePlane(head,method_00);
			if (bVar1) {
				if (this.insideSince != null) {
					bVar1 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( this.insideSince,p,&fStack_44,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_TryGetValue__);
					if (!bVar1) {
						if (this.insideSince == null) goto LAB_02cb97a0;
						System_Collections_Generic_Dictionary<object,_float>.set_Item(this.insideSince, p,now,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_set_Item__);
						fStack_44 = now;
					}
					return 0.3 <= now - fStack_44;
				}
				goto LAB_02cb97a0;
			}
		}
		if (this.insideSince != null) {
			System_Collections_Generic_Dictionary<object,_float>.Remove(this.insideSince, p,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Remove__);
			return false;
		}
		LAB_02cb97a0:
		ThrowNullReferenceException();
	}

	private void ReleaseAll(CombatNetwork c)
	{
		uint uVar1;
		Il2CppObject *__this_00;
		bool bVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_Object_array *pSVar3;
		ulong uVar4;
		Wardraft_Combat_PlayerCombatState_o *__this_02;
		ulong uVar5;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_48;

		SStack_48._dictionary = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._currentValue = 0x0;
		if (this.insideSince != null) {
			System_Collections_Generic_Dictionary<object,_float>.Clear(this.insideSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Clear__);
			if (this.hiddenSince != null) {
				System_Collections_Generic_Dictionary<object,_float>.Clear(this.hiddenSince,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>_Clear__);
				if (c == null) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlayerCombatState>__);
					if (pSVar3 == null) goto LAB_02cb9124;
					if (0 < (int)pSVar3.Length) {
						uVar5 = 0;
						uVar4 = pSVar3.Length & 0xffffffff;
						do {
							__this_02 = pSVar3[uVar5];
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
							if (bVar2) {
								if (__this_02 == null) goto LAB_02cb9124;
								if (__this_02.arrivalHidden != false) {
									Wardraft_Combat_PlayerCombatState.SetArrivalHidden(__this_02,false);
								}
							}
							uVar1 = (uint)pSVar3.Length;
							uVar4 = (ulong)uVar1;
							uVar5 = uVar5 + 1;
						} while ((long)uVar5 < (long)(int)uVar1);
					}
				}
				else {
					__this_01 =  Wardraft_Combat_CombatNetwork.get_Players(c);
					if (__this_01 == null) goto LAB_02cb9124;
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_48,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					while (bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), __this_00 = SStack_48._currentValue, bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
						if (bVar2) {
							if (*(bool *)((long)__this_00 + 0x71) != false) {
								Wardraft_Combat_PlayerCombatState.SetArrivalHidden(__this_00,false);
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_48,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				}
				return;
			}
		}
		LAB_02cb9124:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_PlayerCombatState__float__o *pSVar1;
		System_Collections_Generic_List_PlayerCombatState__o *__this_00;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<PlayerCombatState,_float>_TypeInfo, method);
		System_Collections_Generic_Dictionary<object,_float>.ctor(pSVar1,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>__ctor__);
		this.insideSince = pSVar1;
		func_0x026009b8(&this.insideSince,pSVar1);
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PlayerCombatState>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<PlayerCombatState>__ctor__);
		this.prune = __this_00;
		func_0x026009b8(&this.prune,__this_00);
		this.lastTickFrame = -1;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<PlayerCombatState,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<object,_float>.ctor(pSVar1,  Method_System_Collections_Generic_Dictionary<PlayerCombatState,_float>__ctor__);
		this.hiddenSince = pSVar1;
		func_0x026009b8(&this.hiddenSince,pSVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_PlaneArrivalVisibility_StaticFields *pWVar1;

		pWVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo.static_fields;
		*(undefined8 *)&(pWVar1.HeadBox).m_Center.z = 0x404ccccd3e800000;
		(pWVar1.HeadBox).m_Center.x = 0.0;
		(pWVar1.HeadBox).m_Center.y = 0.75;
		(pWVar1.HeadBox).m_Extents.y = 3.75;
		(pWVar1.HeadBox).m_Extents.z = 12.25;
		pWVar1 = Wardraft_CargoPlane_PlaneArrivalVisibility_TypeInfo.static_fields;
		pWVar1.Enabled = true;
		pWVar1.NearTimeoutSeconds = 6.0;
		return;
	}
}

