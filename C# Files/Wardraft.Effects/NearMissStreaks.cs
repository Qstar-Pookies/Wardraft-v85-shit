// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class NearMissStreaks.Streak // TypeDefIndex: 728
{
	// Fields
	public MeshFilter mf; // 0x10
	public MeshRenderer r; // 0x18
	public Mesh mesh; // 0x20
	public Vector3 center; // 0x28
	public Vector3 dir; // 0x34
	public float born; // 0x40
	public bool on; // 0x44

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: Wardraft.Effects
[DefaultExecutionOrder(1180)]
public sealed class NearMissStreaks : MonoBehaviour // TypeDefIndex: 729
{
	// Fields
	public const int Pool = 4;
	public const float Life = 0.1;
	public const float HalfLength = 1.6;
	public const float Width = 0.003;
	public const float Alpha = 0.18;
	private static NearMissStreaks instance; // 0x0
	private readonly NearMissStreaks.Streak[] streaks; // 0x20
	private readonly Vector3[] verts; // 0x28
	private readonly Color[] cols; // 0x30
	private static readonly Vector2[] Uvs; // 0x8
	private static readonly int[] Tris; // 0x10
	private Material mat; // 0x38
	[CompilerGenerated]
	private static int <Started>k__BackingField; // 0x18
	[CompilerGenerated]
	private static Vector3 <LastCenter>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static Vector3 <LastDir>k__BackingField; // 0x28

	// Properties
	public static int Started { get; set; }
	public static int VisibleNow { get; }
	public static Vector3 LastCenter { get; set; }
	public static Vector3 LastDir { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Started()
	{
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Effects_NearMissStreaks._Started_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Started(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo,method);
		}
		Wardraft_Effects_NearMissStreaks._Started_k__BackingField = value;
		return;
	}

	public static int get_VisibleNow()
	{
		bool bVar1;
		int iVar2;
		ulong uVar3;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar4;
		Wardraft_Effects_NearMissStreaks_Streak_o **ppWVar5;
		Wardraft_Effects_NearMissStreaks_o *pWVar6;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Effects_NearMissStreaks.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar6,null);
		if (bVar1) {
			iVar2 = 0;
		}
		else {
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Effects_NearMissStreaks.instance;
			iVar2 = 0;
			if ((0 < (int)pWVar4.Length) && (uVar3 = pWVar4.Length & 0xffffffff, uVar3 != 0)) {
				iVar2 = 0;
				ppWVar5 = pWVar4.m_Items;
				do {
					if (*ppWVar5 != null) {
						iVar2 = iVar2 + (uint)(*ppWVar5).on;
					}
					uVar3 = uVar3 - 1;
					ppWVar5 = ppWVar5 + 1;
				} while (uVar3 != 0);
			}
		}
		return iVar2;
	}

	[CompilerGenerated]
	public static Vector3 get_LastCenter()
	{
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Effects_NearMissStreaks._LastCenter_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastCenter(Vector3 value)
	{
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar1;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Effects_NearMissStreaks_TypeInfo.static_fields;
		(pWVar1._LastCenter_k__BackingField).x = value.x;
		(pWVar1._LastCenter_k__BackingField).y = value.y;
		(pWVar1._LastCenter_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public static Vector3 get_LastDir()
	{
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Effects_NearMissStreaks._LastDir_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastDir(Vector3 value)
	{
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar1;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Effects_NearMissStreaks_TypeInfo.static_fields;
		(pWVar1._LastDir_k__BackingField).x = value.x;
		(pWVar1._LastDir_k__BackingField).y = value.y;
		(pWVar1._LastDir_k__BackingField).z = value.z;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar4;
		Wardraft_Effects_NearMissStreaks_o *pWVar5;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Effects_NearMissStreaks.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[NearMissStreaks]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<NearMissStreaks>__);
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo);
			}
			Wardraft_Effects_NearMissStreaks.instance = pWVar5;
			pWVar4 = Wardraft_Effects_NearMissStreaks_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		UnityEngine_Material_o *pUVar1;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		Wardraft_Effects_NearMissStreaks_Streak_o *__this_02;
		UnityEngine_MeshFilter_o *pUVar3;
		UnityEngine_MeshRenderer_o *pUVar4;
		UnityEngine_Object_o *__this_03;
		UnityEngine_Vector3_array *value;
		UnityEngine_Color_array *value_00;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar5;
		UnityEngine_Material_o **ppUVar6;
		UnityEngine_MeshRenderer_o **ppUVar7;
		UnityEngine_MeshFilter_o **ppUVar8;
		UnityEngine_Mesh_o **ppUVar9;
		UnityEngine_Mesh_o *pUVar10;
		uint uStack_64;

		pUVar1 =  UnityEngine_Resources.Load<object>("Effects/NearMissStreak", Method_UnityEngine_Resources_Load<Material>__);
		ppUVar6 = &this.mat;
		*ppUVar6 = pUVar1;
		func_0x026009b8(ppUVar6,pUVar1);
		uStack_64 = 0;
		while( true ) {
			pSVar2 = System_Int32.ToString((int)&uStack_64);
			pSVar2 = System_String.Concat("Streak",pSVar2);
			__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,pSVar2);
			if (__this_00 == null) break;
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) break;
			UnityEngine_Transform.SetParent(__this_01,parent,false);
			__this_02 =  func_0x02600c80(Wardraft_Effects_NearMissStreaks_Streak_TypeInfo);
			System_Object.ctor(__this_02);
			pUVar3 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			if (__this_02 == null) break;
			ppUVar8 = &__this_02.mf;
			*ppUVar8 = pUVar3;
			func_0x026009b8(ppUVar8,pUVar3);
			pUVar4 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			ppUVar7 = &__this_02.r;
			*ppUVar7 = pUVar4;
			func_0x026009b8(ppUVar7,pUVar4);
			__this_03 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_03);
			if (__this_03 == null) break;
			UnityEngine_Object.set_name(__this_03,"NearMissStreak");
			ppUVar9 = &__this_02.mesh;
			*ppUVar9 = __this_03;
			func_0x026009b8(ppUVar9,__this_03);
			if (*ppUVar9 == null) break;
			UnityEngine_Mesh.MarkDynamic(*ppUVar9);
			pUVar10 = *ppUVar9;
			value = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
			if (pUVar10 == null) break;
			UnityEngine_Mesh.set_vertices(pUVar10,value);
			pUVar10 = *ppUVar9;
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pUVar10 == null) break;
			UnityEngine_Mesh.set_uv(pUVar10,Wardraft_Effects_NearMissStreaks.Uvs);
			pUVar10 = *ppUVar9;
			value_00 = func_0x02600adc(UnityEngine_Color___TypeInfo,4);
			if (pUVar10 == null) break;
			UnityEngine_Mesh.set_colors(pUVar10,value_00);
			if (*ppUVar9 == null) break;
			UnityEngine_Mesh.set_triangles(*ppUVar9,Wardraft_Effects_NearMissStreaks.Tris);
			if (*ppUVar8 == null) break;
			UnityEngine_MeshFilter.set_sharedMesh(*ppUVar8,*ppUVar9);
			if (*ppUVar7 == null) break;
			UnityEngine_Renderer.set_sharedMaterial(*ppUVar7,*ppUVar6);
			if (*ppUVar7 == null) break;
			UnityEngine_Renderer.set_shadowCastingMode(*ppUVar7,0);
			if (*ppUVar7 == null) break;
			UnityEngine_Renderer.set_receiveShadows(*ppUVar7,false);
			if (*ppUVar7 == null) break;
			UnityEngine_Renderer.set_lightProbeUsage(*ppUVar7,0);
			if (*ppUVar7 == null) break;
			UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar7,0);
			UnityEngine_GameObject.SetActive(__this_00,false);
			pWVar5 = this.streaks;
			if (pWVar5 == null) break;
			pWVar5[(int)uStack_64] = __this_02;
			func_0x026009b8(pWVar5.m_Items + (int)uStack_64,__this_02);
			uStack_64 = uStack_64 + 1;
			if (3 < (int)uStack_64) {
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnEnable()
	{
		System_Action_Vector3__Vector3__float__c *pSVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		System_Action_Vector3__Vector3__float__o *pSVar5;
		System_Delegate_o *pSVar6;
		long lVar7;
		UnityEngine_Events_UnityAction_o *__this_00;
		MethodInfo *extraout_x1;
		undefined8 uVar8;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar9;
		Il2CppObject *obj;
		int iVar10;
		System_Action_Vector3__Vector3__float__o *a;
		System_Action_Vector3__Vector3__float__o **ppSVar11;
		undefined1 auVar12 [16];
		System_Delegate_o *pSStack_68;
		ulong uStack_60;
		System_Delegate_o *apSStack_58 [2];
		bool abStack_44 [4];

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
		}
		a = Wardraft_Weapons_Bullet.PassedLocalHeadPath;
		pSVar5 =  func_0x02600c80(System_Action<Vector3,_Vector3,_float>_TypeInfo);
		System_Action<Vector3,_Vector3,_float>.ctor(pSVar5,this, (longlong)Method_Wardraft_Effects_NearMissStreaks_OnPassed__,null);
		pSVar6 = System_Delegate.Combine(a,pSVar5);
		pSVar1 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
		if (pSVar6 == null) {
			lVar7 = 0;
			ppSVar11 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
			*ppSVar11 = 0x0;
		}
		else {
			pSVar5 =  func_0x02600b70(pSVar6,System_Action<Vector3,_Vector3,_float>_TypeInfo);
			if (pSVar5 == null) {
				ThrowInvalidCastException(pSVar6,pSVar1);
			}
			ppSVar11 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
			*ppSVar11 = pSVar5;
			pSVar1 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
			lVar7 = func_0x02600b70(pSVar6,System_Action<Vector3,_Vector3,_float>_TypeInfo);
			if (lVar7 == 0) {
				ThrowInvalidCastException(pSVar6,pSVar1);
			}
		}
		func_0x026009b8(ppSVar11,lVar7);
		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Effects_NearMissStreaks_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar8 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar8 = extraout_x1_01;
		}
		uStack_60 = 0;
		apSStack_58[0] = 0x0;
		pSStack_68 = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar2 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_44[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_44);
		iVar10 = 0;
		do {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
			}
			pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar9 + 0x18) <= iVar10) {
		LAB_05434f38:
				apSStack_58[0] = 0x0;
				uStack_60 = (ulong)uVar2;
				pSVar6 = System_Delegate.Combine(0x0,__this_00);
				if (pSVar6 != null) {
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar6);
					}
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						apSStack_58[0] = pSVar6;
						ThrowInvalidCastException(pSVar6);
					}
				}
				apSStack_58[0] = pSVar6;
				func_0x026009b8(apSStack_58,pSVar6);
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e7ce8(pSVar9,iVar10,uStack_60,apSStack_58[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
				goto LAB_05435074;
			}
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_BeforeRenderHelper_TypeInfo);
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar3 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if ((int)uVar2 < iVar3) goto LAB_05434f38;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			uVar4 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (uVar2 == uVar4) {
				if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				auVar12 = FUN_036e6bd4(pSVar9,iVar10, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
				pSStack_68 = auVar12._8_8_;
				pSVar6 = System_Delegate.Combine(pSStack_68,__this_00);
				if (pSVar6 != null) {
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						ThrowInvalidCastException(pSVar6);
					}
					if (pSVar6.klass != UnityEngine_Events_UnityAction_TypeInfo) {
						pSStack_68 = pSVar6;
						ThrowInvalidCastException(pSVar6);
					}
				}
				pSStack_68 = pSVar6;
				func_0x026009b8(&pSStack_68,pSVar6);
				pSVar9 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
				FUN_036e6c2c(pSVar9,iVar10,auVar12._0_8_,pSStack_68, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		LAB_05435074:
				if (abStack_44[0] != false) {
					System_Threading_Monitor.Exit(obj);
				}
				return;
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}

	private void OnDisable()
	{
		System_Action_Vector3__Vector3__float__c *pSVar1;
		int iVar2;
		int iVar3;
		System_Action_Vector3__Vector3__float__o *pSVar4;
		System_Delegate_o *pSVar5;
		long lVar6;
		UnityEngine_Events_UnityAction_o *__this_00;
		MethodInfo *extraout_x1;
		undefined8 uVar7;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		System_Collections_Generic_List_BeforeRenderHelper_OrderBlock__o *pSVar8;
		Il2CppObject *obj;
		int iVar9;
		System_Action_Vector3__Vector3__float__o *source;
		System_Action_Vector3__Vector3__float__o **ppSVar10;
		undefined1 auVar11 [16];
		System_Delegate_o *apSStack_48 [2];
		bool abStack_34 [4];

		if ((Wardraft_Weapons_Bullet_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Bullet_TypeInfo,method);
		}
		source = Wardraft_Weapons_Bullet.PassedLocalHeadPath;
		pSVar4 =  func_0x02600c80(System_Action<Vector3,_Vector3,_float>_TypeInfo);
		System_Action<Vector3,_Vector3,_float>.ctor(pSVar4,this, (longlong)Method_Wardraft_Effects_NearMissStreaks_OnPassed__,null);
		pSVar5 = System_Delegate.Remove(source,pSVar4);
		pSVar1 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
		if (pSVar5 == null) {
			lVar6 = 0;
			ppSVar10 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
			*ppSVar10 = 0x0;
		}
		else {
			pSVar4 =  func_0x02600b70(pSVar5,System_Action<Vector3,_Vector3,_float>_TypeInfo);
			if (pSVar4 == null) {
				ThrowInvalidCastException(pSVar5,pSVar1);
			}
			ppSVar10 = &Wardraft_Weapons_Bullet.PassedLocalHeadPath;
			*ppSVar10 = pSVar4;
			pSVar1 = System_Action<Vector3,_Vector3,_float>_TypeInfo;
			lVar6 = func_0x02600b70(pSVar5,System_Action<Vector3,_Vector3,_float>_TypeInfo);
			if (lVar6 == 0) {
				ThrowInvalidCastException(pSVar5,pSVar1);
			}
		}
		func_0x026009b8(ppSVar10,lVar6);
		__this_00 =  func_0x02600c80(UnityEngine_Events_UnityAction_TypeInfo);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_Wardraft_Effects_NearMissStreaks_OnBeforeRender__);
		if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = 0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_01;
		}
		apSStack_48[0] = 0x0;
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = FUN_0543fdf8(__this_00);
		obj = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		abStack_34[0] = false;
		System_Threading_Monitor.Enter(obj,abStack_34);
		iVar9 = 0;
		while( true ) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			if (*(int *)(pSVar8 + 0x18) <= iVar9) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			}
			iVar3 = FUN_036e6bd4(pSVar8,iVar9, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar2 < iVar3) goto LAB_05435414;
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			iVar3 = FUN_036e6bd4(pSVar8,iVar9, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
			if (iVar2 == iVar3) break;
			iVar9 = iVar9 + 1;
		}
		if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		auVar11 = FUN_036e6bd4(pSVar8,iVar9, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_get_Item__);
		apSStack_48[0] = auVar11._8_8_;
		pSVar5 = System_Delegate.Remove(apSStack_48[0],__this_00);
		if (pSVar5 != null) {
			if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				ThrowInvalidCastException(pSVar5);
			}
			if (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo) {
				apSStack_48[0] = pSVar5;
				ThrowInvalidCastException(pSVar5);
			}
		}
		apSStack_48[0] = pSVar5;
		func_0x026009b8(apSStack_48,pSVar5);
		pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
		FUN_036e6c2c(pSVar8,iVar9,auVar11._0_8_,apSStack_48[0], Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_set_Item__);
		if (apSStack_48[0] == null) {
			if ((UnityEngine_BeforeRenderHelper_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = UnityEngine_BeforeRenderHelper.s_OrderBlocks;
			FUN_036e8740(pSVar8,iVar9, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_RemoveAt__);
		}
		LAB_05435414:
		if (abStack_34[0] != false) {
			System_Threading_Monitor.Exit(obj);
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Effects_NearMissStreaks_o *x;

		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Effects_NearMissStreaks_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = Wardraft_Effects_NearMissStreaks.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Effects_NearMissStreaks.instance = 0x0;
			pWVar4 = Wardraft_Effects_NearMissStreaks_TypeInfo.static_fields;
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
		return;
	}

	public static void TestPass(Vector3 closest, Vector3 dir, float d)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		Wardraft_Effects_NearMissStreaks_c *pWVar3;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		undefined8 *puVar4;
		System_String_o *pSVar5;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar6;
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Vector3_array *pUVar9;
		long lVar10;
		ulong uVar11;
		int iVar12;
		int *piVar13;
		UnityEngine_Color_array *pUVar14;
		Wardraft_Effects_NearMissStreaks_o *pWVar15;
		UnityEngine_Object_o *pUVar16;
		Wardraft_Effects_NearMissStreaks_Streak_o *pWVar17;
		Wardraft_Effects_NearMissStreaks_Streak_o *pWVar18;
		UnityEngine_ILogger_o *pUVar19;
		float fVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		float fVar23;
		undefined8 uVar24;
		float fVar25;
		undefined4 uVar26;
		float fVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		UnityEngine_Vector3_o UVar38;

		fVar25 = dir.z;
		fVar23 = dir.y;
		fVar20 = dir.x;
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar15 = Wardraft_Effects_NearMissStreaks.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar15,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar15 = Wardraft_Effects_NearMissStreaks.instance;
		pUVar16 = pWVar15.mat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar16,null);
		if ((bVar2) || (fVar35 = fVar25 * fVar25 + fVar20 * fVar20 + fVar23 * fVar23, fVar35 < 1e-06)) {
			return;
		}
		pWVar6 = pWVar15.streaks;
		if (pWVar6 == null) {
		LAB_02893a8c:
			ThrowNullReferenceException();
		}
		iVar1 = (int)pWVar6.Length;
		if (0 < iVar1) {
			iVar12 = 0;
			do {
				if (iVar1 == iVar12) goto LAB_02893a90;
				pWVar17 = pWVar6[iVar12];
				if (pWVar17 == null) goto LAB_02893a8c;
				if (pWVar17.on == false) goto LAB_0289387c;
				iVar12 = iVar12 + 1;
			} while (iVar1 != iVar12);
		}
		if (iVar1 == 0) {
		LAB_02893a90:
			ThrowIndexOutOfRangeException();
		}
		pWVar17 = pWVar6[0];
		if (iVar1 < 1) {
			if (pWVar17 == null) goto LAB_02893a8c;
		}
		else {
			iVar12 = 0;
			pWVar18 = pWVar17;
			do {
				pWVar17 = pWVar6[iVar12];
				if ((pWVar17 == null) || (pWVar18 == null)) goto LAB_02893a8c;
				iVar12 = iVar12 + 1;
				if (pWVar18.born <= pWVar17.born) {
					pWVar17 = pWVar18;
				}
				pWVar18 = pWVar17;
			} while (iVar1 != iVar12);
		}
		LAB_0289387c:
		(pWVar17.center).x = closest.x;
		(pWVar17.center).y = closest.y;
		(pWVar17.center).z = closest.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar35 = SQRT(fVar35);
		if (fVar35 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar20 = (pUVar8.zeroVector).x;
			fVar23 = (pUVar8.zeroVector).y;
			fVar25 = (pUVar8.zeroVector).z;
		}
		else {
			fVar20 = fVar20 / fVar35;
			fVar23 = fVar23 / fVar35;
			fVar25 = fVar25 / fVar35;
		}
		(pWVar17.dir).x = fVar20;
		(pWVar17.dir).y = fVar23;
		(pWVar17.dir).z = fVar25;
		fVar20 = UnityEngine_Time.get_time();
		pWVar17.born = fVar20;
		pWVar17.on = true;
		if ((pWVar17.r == null) || (this = UnityEngine_Component.get_gameObject(pWVar17.r), this == null)) goto LAB_02893a8c;
		UnityEngine_GameObject.SetActive(this,true);
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Effects_NearMissStreaks._Started_k__BackingField;
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		Wardraft_Effects_NearMissStreaks._Started_k__BackingField = iVar1 + 1;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		}
		pWVar7 = pWVar3.static_fields;
		(pWVar7._LastCenter_k__BackingField).x = closest.x;
		(pWVar7._LastCenter_k__BackingField).y = closest.y;
		(pWVar7._LastCenter_k__BackingField).z = closest.z;
		fVar20 = (pWVar17.dir).x;
		fVar23 = (pWVar17.dir).y;
		fVar25 = (pWVar17.dir).z;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		}
		pWVar7 = pWVar3.static_fields;
		(pWVar7._LastDir_k__BackingField).x = fVar20;
		(pWVar7._LastDir_k__BackingField).y = fVar23;
		(pWVar7._LastDir_k__BackingField).z = fVar25;
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if ((x == null) || (__this_00 = UnityEngine_Component.get_transform(x), __this_00 == null)) goto LAB_02893e6c;
			UVar38 = UnityEngine_Transform.get_position(__this_00);
			fVar25 = UVar38.z;
			fVar23 = UVar38.y;
			fVar20 = UVar38.x;
			if (pWVar17 == null) goto LAB_02893e6c;
		}
		else {
			if (pWVar17 == null) goto LAB_02893e6c;
			uVar21 = (pWVar17.center).x;
			uVar22 = (pWVar17.center).y;
			uVar26 = (pWVar17.dir).x;
			uVar28 = (pWVar17.dir).y;
			fVar20 = (float)uVar21 - (float)uVar26;
			fVar23 = (float)uVar22 - (float)uVar28;
			fVar25 = (pWVar17.center).z - (pWVar17.dir).z;
		}
		fVar29 = (pWVar17.center).x;
		fVar30 = (pWVar17.center).y;
		fVar31 = (pWVar17.center).z;
		fVar32 = (pWVar17.dir).x;
		fVar33 = (pWVar17.dir).y;
		fVar34 = (pWVar17.dir).z;
		fVar35 = (fVar25 - fVar31) * fVar33 - (fVar23 - fVar30) * fVar34;
		fVar25 = (fVar20 - fVar29) * fVar34 - fVar32 * (fVar25 - fVar31);
		fVar20 = (fVar23 - fVar30) * fVar32 - (fVar20 - fVar29) * fVar33;
		if (fVar20 * fVar20 + fVar35 * fVar35 + fVar25 * fVar25 < 1e-08) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar8.upVector).y;
			fVar20 = (pUVar8.upVector).z;
			fVar27 = (pUVar8.upVector).x;
			fVar35 = fVar33 * fVar20 - fVar34 * fVar23;
			fVar25 = fVar34 * fVar27 - fVar32 * fVar20;
			fVar20 = fVar32 * fVar23 - fVar33 * fVar27;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar23 = SQRT(fVar20 * fVar20 + fVar35 * fVar35 + fVar25 * fVar25);
		if (fVar23 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar35 = (pUVar8.zeroVector).x;
			fVar25 = (pUVar8.zeroVector).y;
			fVar20 = (pUVar8.zeroVector).z;
		}
		else {
			fVar35 = fVar35 / fVar23;
			fVar25 = fVar25 / fVar23;
			fVar20 = fVar20 / fVar23;
		}
		fVar23 = UnityEngine_Time.get_time();
		fVar27 = (fVar23 - pWVar17.born) / 0.1;
		pUVar9 = pWVar15.verts;
		fVar23 = fVar27;
		if (1.0 < fVar27) {
			fVar23 = 1.0;
		}
		fVar23 = (1.0 - fVar23) * 0.18;
		if (fVar27 < 0.0) {
			fVar23 = 0.18;
		}
		if (pUVar9 != null) {
			if ((int)pUVar9.Length == 0) {
		LAB_02893e70:
				ThrowIndexOutOfRangeException();
			}
			fVar35 = fVar35 * 0.0015;
			fVar25 = fVar25 * 0.0015;
			fVar20 = fVar20 * 0.0015;
			fVar37 = fVar29 - fVar32 * 1.6;
			fVar36 = fVar30 - fVar33 * 1.6;
			fVar27 = fVar31 - fVar34 * 1.6;
			pUVar9[0].x = fVar37 - fVar35;
			pUVar9[0].y = fVar36 - fVar25;
			pUVar9[0].z = fVar27 - fVar20;
			pUVar9 = pWVar15.verts;
			if (pUVar9 != null) {
				if ((uint)pUVar9.Length < 2) goto LAB_02893e70;
				pUVar9[1].x = fVar37 + fVar35;
				pUVar9[1].y = fVar36 + fVar25;
				pUVar9[1].z = fVar27 + fVar20;
				pUVar9 = pWVar15.verts;
				if (pUVar9 != null) {
					if ((uint)pUVar9.Length < 3) goto LAB_02893e70;
					fVar29 = fVar29 + fVar32 * 1.6;
					fVar30 = fVar30 + fVar33 * 1.6;
					fVar31 = fVar31 + fVar34 * 1.6;
					pUVar9[2].x = fVar29 + fVar35;
					pUVar9[2].y = fVar30 + fVar25;
					pUVar9[2].z = fVar31 + fVar20;
					pUVar9 = pWVar15.verts;
					if (pUVar9 != null) {
						if ((uint)pUVar9.Length < 4) goto LAB_02893e70;
						uVar11 = 0;
						uVar24 = NEON_fmov(0x3f800000,4);
						pUVar9[3].x = fVar29 - fVar35;
						pUVar9[3].y = fVar30 - fVar25;
						pUVar9[3].z = fVar31 - fVar20;
						lVar10 = 0;
						do {
							pUVar14 = pWVar15.cols;
							if (pUVar14 == null) goto LAB_02893e6c;
							if ((uint)pUVar14.Length <= uVar11) goto LAB_02893e70;
							uVar11 = uVar11 + 1;
							*(undefined8 *)((long)&pUVar14[0].r + lVar10) = uVar24;
							*(undefined4 *)((long)&pUVar14[0].b + lVar10) = 0x3f800000;
							*(float *)((long)&pUVar14[0].a + lVar10) = fVar23;
							lVar10 = lVar10 + 0x10;
						} while (uVar11 != 4);
						if (pWVar17.mesh != null) {
							UnityEngine_Mesh.set_vertices(pWVar17.mesh,pWVar15.verts);
							if (pWVar17.mesh != null) {
								UnityEngine_Mesh.set_colors(pWVar17.mesh,pWVar15.cols);
								pUVar16 = pWVar17.mesh;
								if (pUVar16 != null) {
									if (pcRam0000000005e1a6f0 == (code *)0x0) {
										pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
									}
									uVar11 = (*pcRam0000000005e1a6f0)(pUVar16);
									if ((uVar11 & 1) != 0) {
										if (pcRam0000000005e1a718 == (code *)0x0) {
											pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
										}
										(*pcRam0000000005e1a718)(pUVar16,0);
										return;
									}
									pSVar5 = UnityEngine_Object.get_name(pUVar16);
									pSVar5 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar5);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar19 = UnityEngine_Debug.s_Logger;
									lVar10 = *(long *)pUVar19;
									uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar11 != 0) {
										piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar4 = (undefined8 *)(lVar10 + (long)(*piVar13 + 3) * 0x10 + 0x138);
												goto LAB_054392a0;
											}
											uVar11 = uVar11 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar11 != 0);
									}
									puVar4 = (undefined8 *)func_0x025e35b8(pUVar19,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
									(*(code *)*puVar4)(pUVar19,0,pSVar5,puVar4[1]);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02893e6c:
		ThrowNullReferenceException();
	}

	private void OnPassed(Vector3 closest, Vector3 dir, float distance)
	{
		int iVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Effects_NearMissStreaks_c *pWVar3;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_01;
		undefined8 *puVar4;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar6;
		Wardraft_Effects_NearMissStreaks_StaticFields *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		UnityEngine_Vector3_array *pUVar9;
		long lVar10;
		ulong uVar11;
		int iVar12;
		int *piVar13;
		UnityEngine_Color_array *pUVar14;
		UnityEngine_Object_o *pUVar15;
		Wardraft_Effects_NearMissStreaks_Streak_o *pWVar16;
		Wardraft_Effects_NearMissStreaks_Streak_o *pWVar17;
		UnityEngine_ILogger_o *pUVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		undefined8 uVar23;
		float fVar24;
		undefined4 uVar25;
		float fVar26;
		undefined4 uVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;

		fVar24 = dir.z;
		fVar22 = dir.y;
		fVar19 = dir.x;
		pUVar15 = this.mat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar15,null);
		if ((bVar2) || (fVar34 = fVar24 * fVar24 + fVar19 * fVar19 + fVar22 * fVar22, fVar34 < 1e-06)) {
			return;
		}
		pWVar6 = this.streaks;
		if (pWVar6 == null) {
		LAB_02893a8c:
			ThrowNullReferenceException();
		}
		iVar1 = (int)pWVar6.Length;
		if (0 < iVar1) {
			iVar12 = 0;
			do {
				if (iVar1 == iVar12) goto LAB_02893a90;
				pWVar16 = pWVar6[iVar12];
				if (pWVar16 == null) goto LAB_02893a8c;
				if (pWVar16.on == false) goto LAB_0289387c;
				iVar12 = iVar12 + 1;
			} while (iVar1 != iVar12);
		}
		if (iVar1 == 0) {
		LAB_02893a90:
			ThrowIndexOutOfRangeException();
		}
		pWVar16 = pWVar6[0];
		if (iVar1 < 1) {
			if (pWVar16 == null) goto LAB_02893a8c;
		}
		else {
			iVar12 = 0;
			pWVar17 = pWVar16;
			do {
				pWVar16 = pWVar6[iVar12];
				if ((pWVar16 == null) || (pWVar17 == null)) goto LAB_02893a8c;
				iVar12 = iVar12 + 1;
				if (pWVar17.born <= pWVar16.born) {
					pWVar16 = pWVar17;
				}
				pWVar17 = pWVar16;
			} while (iVar1 != iVar12);
		}
		LAB_0289387c:
		(pWVar16.center).x = closest.x;
		(pWVar16.center).y = closest.y;
		(pWVar16.center).z = closest.z;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar34 = SQRT(fVar34);
		if (fVar34 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar19 = (pUVar8.zeroVector).x;
			fVar22 = (pUVar8.zeroVector).y;
			fVar24 = (pUVar8.zeroVector).z;
		}
		else {
			fVar19 = fVar19 / fVar34;
			fVar22 = fVar22 / fVar34;
			fVar24 = fVar24 / fVar34;
		}
		(pWVar16.dir).x = fVar19;
		(pWVar16.dir).y = fVar22;
		(pWVar16.dir).z = fVar24;
		fVar19 = UnityEngine_Time.get_time();
		pWVar16.born = fVar19;
		pWVar16.on = true;
		if ((pWVar16.r == null) || (__this_00 = UnityEngine_Component.get_gameObject(pWVar16.r), __this_00 == null)) goto LAB_02893a8c;
		UnityEngine_GameObject.SetActive(__this_00,true);
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Effects_NearMissStreaks._Started_k__BackingField;
		if ((Wardraft_Effects_NearMissStreaks_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		Wardraft_Effects_NearMissStreaks._Started_k__BackingField = iVar1 + 1;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		}
		pWVar7 = pWVar3.static_fields;
		(pWVar7._LastCenter_k__BackingField).x = closest.x;
		(pWVar7._LastCenter_k__BackingField).y = closest.y;
		(pWVar7._LastCenter_k__BackingField).z = closest.z;
		fVar19 = (pWVar16.dir).x;
		fVar22 = (pWVar16.dir).y;
		fVar24 = (pWVar16.dir).z;
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Effects_NearMissStreaks_TypeInfo;
		}
		pWVar7 = pWVar3.static_fields;
		(pWVar7._LastDir_k__BackingField).x = fVar19;
		(pWVar7._LastDir_k__BackingField).y = fVar22;
		(pWVar7._LastDir_k__BackingField).z = fVar24;
		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			if ((x == null) || (__this_01 = UnityEngine_Component.get_transform(x), __this_01 == null)) goto LAB_02893e6c;
			UVar37 = UnityEngine_Transform.get_position(__this_01);
			fVar24 = UVar37.z;
			fVar22 = UVar37.y;
			fVar19 = UVar37.x;
			if (pWVar16 == null) goto LAB_02893e6c;
		}
		else {
			if (pWVar16 == null) goto LAB_02893e6c;
			uVar20 = (pWVar16.center).x;
			uVar21 = (pWVar16.center).y;
			uVar25 = (pWVar16.dir).x;
			uVar27 = (pWVar16.dir).y;
			fVar19 = (float)uVar20 - (float)uVar25;
			fVar22 = (float)uVar21 - (float)uVar27;
			fVar24 = (pWVar16.center).z - (pWVar16.dir).z;
		}
		fVar28 = (pWVar16.center).x;
		fVar29 = (pWVar16.center).y;
		fVar30 = (pWVar16.center).z;
		fVar31 = (pWVar16.dir).x;
		fVar32 = (pWVar16.dir).y;
		fVar33 = (pWVar16.dir).z;
		fVar34 = (fVar24 - fVar30) * fVar32 - (fVar22 - fVar29) * fVar33;
		fVar24 = (fVar19 - fVar28) * fVar33 - fVar31 * (fVar24 - fVar30);
		fVar19 = (fVar22 - fVar29) * fVar31 - (fVar19 - fVar28) * fVar32;
		if (fVar19 * fVar19 + fVar34 * fVar34 + fVar24 * fVar24 < 1e-08) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar22 = (pUVar8.upVector).y;
			fVar19 = (pUVar8.upVector).z;
			fVar26 = (pUVar8.upVector).x;
			fVar34 = fVar32 * fVar19 - fVar33 * fVar22;
			fVar24 = fVar33 * fVar26 - fVar31 * fVar19;
			fVar19 = fVar31 * fVar22 - fVar32 * fVar26;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar22 = SQRT(fVar19 * fVar19 + fVar34 * fVar34 + fVar24 * fVar24);
		if (fVar22 <= 1e-05) {
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar34 = (pUVar8.zeroVector).x;
			fVar24 = (pUVar8.zeroVector).y;
			fVar19 = (pUVar8.zeroVector).z;
		}
		else {
			fVar34 = fVar34 / fVar22;
			fVar24 = fVar24 / fVar22;
			fVar19 = fVar19 / fVar22;
		}
		fVar22 = UnityEngine_Time.get_time();
		fVar26 = (fVar22 - pWVar16.born) / 0.1;
		pUVar9 = this.verts;
		fVar22 = fVar26;
		if (1.0 < fVar26) {
			fVar22 = 1.0;
		}
		fVar22 = (1.0 - fVar22) * 0.18;
		if (fVar26 < 0.0) {
			fVar22 = 0.18;
		}
		if (pUVar9 != null) {
			if ((int)pUVar9.Length == 0) {
		LAB_02893e70:
				ThrowIndexOutOfRangeException();
			}
			fVar34 = fVar34 * 0.0015;
			fVar24 = fVar24 * 0.0015;
			fVar19 = fVar19 * 0.0015;
			fVar36 = fVar28 - fVar31 * 1.6;
			fVar35 = fVar29 - fVar32 * 1.6;
			fVar26 = fVar30 - fVar33 * 1.6;
			pUVar9[0].x = fVar36 - fVar34;
			pUVar9[0].y = fVar35 - fVar24;
			pUVar9[0].z = fVar26 - fVar19;
			pUVar9 = this.verts;
			if (pUVar9 != null) {
				if ((uint)pUVar9.Length < 2) goto LAB_02893e70;
				pUVar9[1].x = fVar36 + fVar34;
				pUVar9[1].y = fVar35 + fVar24;
				pUVar9[1].z = fVar26 + fVar19;
				pUVar9 = this.verts;
				if (pUVar9 != null) {
					if ((uint)pUVar9.Length < 3) goto LAB_02893e70;
					fVar28 = fVar28 + fVar31 * 1.6;
					fVar29 = fVar29 + fVar32 * 1.6;
					fVar30 = fVar30 + fVar33 * 1.6;
					pUVar9[2].x = fVar28 + fVar34;
					pUVar9[2].y = fVar29 + fVar24;
					pUVar9[2].z = fVar30 + fVar19;
					pUVar9 = this.verts;
					if (pUVar9 != null) {
						if ((uint)pUVar9.Length < 4) goto LAB_02893e70;
						uVar11 = 0;
						uVar23 = NEON_fmov(0x3f800000,4);
						pUVar9[3].x = fVar28 - fVar34;
						pUVar9[3].y = fVar29 - fVar24;
						pUVar9[3].z = fVar30 - fVar19;
						lVar10 = 0;
						do {
							pUVar14 = this.cols;
							if (pUVar14 == null) goto LAB_02893e6c;
							if ((uint)pUVar14.Length <= uVar11) goto LAB_02893e70;
							uVar11 = uVar11 + 1;
							*(undefined8 *)((long)&pUVar14[0].r + lVar10) = uVar23;
							*(undefined4 *)((long)&pUVar14[0].b + lVar10) = 0x3f800000;
							*(float *)((long)&pUVar14[0].a + lVar10) = fVar22;
							lVar10 = lVar10 + 0x10;
						} while (uVar11 != 4);
						if (pWVar16.mesh != null) {
							UnityEngine_Mesh.set_vertices(pWVar16.mesh,this.verts);
							if (pWVar16.mesh != null) {
								UnityEngine_Mesh.set_colors(pWVar16.mesh,this.cols);
								pUVar15 = pWVar16.mesh;
								if (pUVar15 != null) {
									if (pcRam0000000005e1a6f0 == (code *)0x0) {
										pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
									}
									uVar11 = (*pcRam0000000005e1a6f0)(pUVar15);
									if ((uVar11 & 1) != 0) {
										if (pcRam0000000005e1a718 == (code *)0x0) {
											pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
										}
										(*pcRam0000000005e1a718)(pUVar15,0);
										return;
									}
									pSVar5 = UnityEngine_Object.get_name(pUVar15);
									pSVar5 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar5);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar18 = UnityEngine_Debug.s_Logger;
									lVar10 = *(long *)pUVar18;
									uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar11 != 0) {
										piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar4 = (undefined8 *)(lVar10 + (long)(*piVar13 + 3) * 0x10 + 0x138);
												goto LAB_054392a0;
											}
											uVar11 = uVar11 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar11 != 0);
									}
									puVar4 = (undefined8 *)func_0x025e35b8(pUVar18,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
									(*(code *)*puVar4)(pUVar18,0,pSVar5,puVar4[1]);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02893e6c:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		ulong uVar3;
		Wardraft_Effects_NearMissStreaks_Streak_o *s;
		UnityEngine_Object_o *x;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar4;
		ulong uVar5;
		float fVar6;

		pWVar4 = this.streaks;
		if (pWVar4 != null) {
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				do {
					s = pWVar4[uVar5];
					if ((s != null) && (s.on != false)) {
						x = s.r;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar2 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar2) {
							fVar6 = UnityEngine_Time.get_time();
							if (0.1 <= fVar6 - s.born) {
								s.on = false;
								if ((s.r == null) || (__this_00 = UnityEngine_Component.get_gameObject(s.r), __this_00 == null)) goto LAB_02893f94;
								UnityEngine_GameObject.SetActive(__this_00,false);
							}
							else {
								Wardraft_Effects_NearMissStreaks.Build(this,s,method_00);
							}
						}
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			return;
		}
		LAB_02893f94:
		ThrowNullReferenceException();
	}

	[BeforeRenderOrder(2090)]
	private void OnBeforeRender()
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		ulong uVar3;
		Wardraft_Effects_NearMissStreaks_Streak_o *s;
		UnityEngine_Object_o *x;
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar4;
		ulong uVar5;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(this,null);
		if (!bVar2) {
			pWVar4 = this.streaks;
			if (0 < (int)pWVar4.Length) {
				uVar5 = 0;
				uVar3 = pWVar4.Length & 0xffffffff;
				do {
					s = pWVar4[uVar5];
					if ((s != null) && (s.on != false)) {
						x = s.r;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_00 = 0x0;
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							Wardraft_Effects_NearMissStreaks.Build(this,s,method_00);
						}
					}
					uVar1 = (uint)pWVar4.Length;
					uVar3 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
		}
		return;
	}

	private void Build(NearMissStreaks.Streak s)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *__this_01;
		undefined8 *puVar2;
		System_String_o *pSVar3;
		UnityEngine_Vector3_StaticFields *pUVar4;
		UnityEngine_Vector3_array *pUVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_Color_array *pUVar9;
		UnityEngine_ILogger_o *pUVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		undefined8 uVar14;
		undefined4 uVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		UnityEngine_Vector3_o UVar29;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((x == null) || (__this_00 = UnityEngine_Component.get_transform(x), __this_00 == null)) goto LAB_02893e6c;
			UVar29 = UnityEngine_Transform.get_position(__this_00);
			fVar20 = UVar29.z;
			fVar13 = UVar29.y;
			fVar21 = UVar29.x;
			if (s == null) goto LAB_02893e6c;
		}
		else {
			if (s == null) goto LAB_02893e6c;
			uVar11 = (s.center).x;
			uVar12 = (s.center).y;
			uVar15 = (s.dir).x;
			uVar17 = (s.dir).y;
			fVar21 = (float)uVar11 - (float)uVar15;
			fVar13 = (float)uVar12 - (float)uVar17;
			fVar20 = (s.center).z - (s.dir).z;
		}
		fVar18 = (s.center).x;
		fVar19 = (s.center).y;
		fVar22 = (s.center).z;
		fVar23 = (s.dir).x;
		fVar24 = (s.dir).y;
		fVar25 = (s.dir).z;
		fVar26 = (fVar20 - fVar22) * fVar24 - (fVar13 - fVar19) * fVar25;
		fVar20 = (fVar21 - fVar18) * fVar25 - fVar23 * (fVar20 - fVar22);
		fVar21 = (fVar13 - fVar19) * fVar23 - (fVar21 - fVar18) * fVar24;
		if (fVar21 * fVar21 + fVar26 * fVar26 + fVar20 * fVar20 < 1e-08) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar13 = (pUVar4.upVector).y;
			fVar21 = (pUVar4.upVector).z;
			fVar16 = (pUVar4.upVector).x;
			fVar26 = fVar24 * fVar21 - fVar25 * fVar13;
			fVar20 = fVar25 * fVar16 - fVar23 * fVar21;
			fVar21 = fVar23 * fVar13 - fVar24 * fVar16;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar13 = SQRT(fVar21 * fVar21 + fVar26 * fVar26 + fVar20 * fVar20);
		if (fVar13 <= 1e-05) {
			pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar26 = (pUVar4.zeroVector).x;
			fVar20 = (pUVar4.zeroVector).y;
			fVar21 = (pUVar4.zeroVector).z;
		}
		else {
			fVar26 = fVar26 / fVar13;
			fVar20 = fVar20 / fVar13;
			fVar21 = fVar21 / fVar13;
		}
		fVar13 = UnityEngine_Time.get_time();
		fVar16 = (fVar13 - s.born) / 0.1;
		pUVar5 = this.verts;
		fVar13 = fVar16;
		if (1.0 < fVar16) {
			fVar13 = 1.0;
		}
		fVar13 = (1.0 - fVar13) * 0.18;
		if (fVar16 < 0.0) {
			fVar13 = 0.18;
		}
		if (pUVar5 != null) {
			if ((int)pUVar5.Length == 0) {
		LAB_02893e70:
				ThrowIndexOutOfRangeException();
			}
			fVar26 = fVar26 * 0.0015;
			fVar20 = fVar20 * 0.0015;
			fVar21 = fVar21 * 0.0015;
			fVar28 = fVar18 - fVar23 * 1.6;
			fVar27 = fVar19 - fVar24 * 1.6;
			fVar16 = fVar22 - fVar25 * 1.6;
			pUVar5[0].x = fVar28 - fVar26;
			pUVar5[0].y = fVar27 - fVar20;
			pUVar5[0].z = fVar16 - fVar21;
			pUVar5 = this.verts;
			if (pUVar5 != null) {
				if ((uint)pUVar5.Length < 2) goto LAB_02893e70;
				pUVar5[1].x = fVar28 + fVar26;
				pUVar5[1].y = fVar27 + fVar20;
				pUVar5[1].z = fVar16 + fVar21;
				pUVar5 = this.verts;
				if (pUVar5 != null) {
					if ((uint)pUVar5.Length < 3) goto LAB_02893e70;
					fVar18 = fVar18 + fVar23 * 1.6;
					fVar19 = fVar19 + fVar24 * 1.6;
					fVar22 = fVar22 + fVar25 * 1.6;
					pUVar5[2].x = fVar18 + fVar26;
					pUVar5[2].y = fVar19 + fVar20;
					pUVar5[2].z = fVar22 + fVar21;
					pUVar5 = this.verts;
					if (pUVar5 != null) {
						if ((uint)pUVar5.Length < 4) goto LAB_02893e70;
						uVar7 = 0;
						uVar14 = NEON_fmov(0x3f800000,4);
						pUVar5[3].x = fVar18 - fVar26;
						pUVar5[3].y = fVar19 - fVar20;
						pUVar5[3].z = fVar22 - fVar21;
						lVar6 = 0;
						do {
							pUVar9 = this.cols;
							if (pUVar9 == null) goto LAB_02893e6c;
							if ((uint)pUVar9.Length <= uVar7) goto LAB_02893e70;
							uVar7 = uVar7 + 1;
							*(undefined8 *)((long)&pUVar9[0].r + lVar6) = uVar14;
							*(undefined4 *)((long)&pUVar9[0].b + lVar6) = 0x3f800000;
							*(float *)((long)&pUVar9[0].a + lVar6) = fVar13;
							lVar6 = lVar6 + 0x10;
						} while (uVar7 != 4);
						if (s.mesh != null) {
							UnityEngine_Mesh.set_vertices(s.mesh,this.verts);
							if (s.mesh != null) {
								UnityEngine_Mesh.set_colors(s.mesh,this.cols);
								__this_01 = s.mesh;
								if (__this_01 != null) {
									if (pcRam0000000005e1a6f0 == (code *)0x0) {
										pcRam0000000005e1a6f0 = (code *)func_0x026009d0(&UNK_0116e866 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
									}
									uVar7 = (*pcRam0000000005e1a6f0)(__this_01);
									if ((uVar7 & 1) != 0) {
										if (pcRam0000000005e1a718 == (code *)0x0) {
											pcRam0000000005e1a718 = (code *)func_0x026009d0(&UNK_01161386 /* constant table: int[] {1953066581, 1735279993, 778399337, 1752393037} */);
										}
										(*pcRam0000000005e1a718)(__this_01,0);
										return;
									}
									pSVar3 = UnityEngine_Object.get_name(__this_01);
									pSVar3 = System_String.Format("Not allowed to call RecalculateBounds() on mesh '{0}'",pSVar3);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pUVar10 = UnityEngine_Debug.s_Logger;
									lVar6 = *(long *)pUVar10;
									uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
									if (uVar7 != 0) {
										piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
										do {
											if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
												puVar2 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
												goto LAB_054392a0;
											}
											uVar7 = uVar7 - 1;
											piVar8 = piVar8 + 4;
										} while (uVar7 != 0);
									}
									puVar2 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_054392a0:
									(*(code *)*puVar2)(pUVar10,0,pSVar3,puVar2[1]);
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02893e6c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		Wardraft_Effects_NearMissStreaks_Streak_array *pWVar1;
		UnityEngine_Vector3_array *pUVar2;
		UnityEngine_Color_array *pUVar3;

		pWVar1 =  func_0x02600adc(Wardraft_Effects_NearMissStreaks_Streak___TypeInfo,4);
		this.streaks = pWVar1;
		func_0x026009b8();
		pUVar2 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,4);
		this.verts = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Color___TypeInfo,4);
		this.cols = pUVar3;
		func_0x026009b8();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		UnityEngine_Vector2_array *pUVar5;
		UnityEngine_Vector2_array **ppUVar6;
		UnityEngine_Vector2_o UVar7;

		pUVar5 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
		if (pUVar5 != null) {
			uVar2 = (uint)pUVar5.Length;
			if ((uVar2 != 0) && (pUVar5[0].x = 0.0, pUVar5[0].y = 0.0, uVar2 != 1)) {
				pUVar5[1].x = 0.0;
				pUVar5[1].y = 1.0;
				if (2 < uVar2) {
					UVar7 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
					pUVar5[2] = UVar7;
					if (uVar2 != 3) {
						pUVar5[3].x = 1.0;
						pUVar5[3].y = 0.0;
						ppUVar6 = &Wardraft_Effects_NearMissStreaks.Uvs;
						*ppUVar6 = pUVar5;
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)ppUVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar3 = '\x01';
								bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar4) {
									*puVar1 = *puVar1 | 1L << ((ulong)ppUVar6 >> 0xc & 0x3f);
									cVar3 = ExclusiveMonitorsStatus();
								}
							} while (cVar3 != '\0');
						}
						return;
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

