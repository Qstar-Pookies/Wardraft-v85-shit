// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Rendering
public sealed class FarDetailCuller : MonoBehaviour // TypeDefIndex: 195
{
	// Fields
	[Tooltip("Small things (bounding radius below this, m)...")]
	public float smallRadius; // 0x20
	[Tooltip("...are hidden beyond this distance from the head (m).")]
	public float smallDistance; // 0x24
	[Tooltip("Interior renderers of buildings are hidden beyond this distance (m).")]
	public float interiorDistance; // 0x28
	private static FarDetailCuller instance; // 0x0
	private CullingGroup group; // 0x30
	private Renderer[] renderers; // 0x38
	private BoundingSphere[] spheres; // 0x40
	private Bounds[] bounds; // 0x48
	private bool[] culled; // 0x50
	private byte[] kind; // 0x58
	public const float CoverFrom = 52;
	private readonly InteriorCover cover; // 0x60
	private int[] coverSet; // 0x68
	private int[] bandOf; // 0x70
	private bool[] byCover; // 0x78
	private float[] dists; // 0x80
	private bool[] coverHid; // 0x88
	private int[] coverList; // 0x90
	private int coverCursor; // 0x98
	public const int CoverPerFrame = 800;
	private readonly List<int> scopeOn; // 0xA0
	private readonly Plane[] planes; // 0xA8
	private Camera cam; // 0xB0
	private MapDefinition map; // 0xB8
	[CompilerGenerated]
	private int <CulledNow>k__BackingField; // 0xC0
	private static bool frozen; // 0x8
	[CompilerGenerated]
	private int <CoverHidden>k__BackingField; // 0xC4
	public const float JumpDistance = 4;
	private Vector3 lastEye; // 0xC8
	[CompilerGenerated]
	private int <JumpPasses>k__BackingField; // 0xD4
	public static bool LegacyNoJumpPass; // 0x9
	public static bool SnapshotJumps; // 0xA
	private int[] jumpBand; // 0xD8
	private bool[] frameEndCulled; // 0xE0
	private int[] frameEndBand; // 0xE8
	[CompilerGenerated]
	private double <LastJumpMs>k__BackingField; // 0xF0

	// Properties
	public int Count { get; }
	public int CulledNow { get; set; }
	public static bool Frozen { get; set; }
	public int CoverHidden { get; set; }
	public int JumpPasses { get; set; }
	public double LastJumpMs { get; set; }

	// Methods

	public int get_Count()
	{
		if (this.renderers != null) {
			return (int)this.renderers.Length;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public int get_CulledNow()
	{
		return this._CulledNow_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CulledNow(int value)
	{
		this._CulledNow_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Rendering_FarDetailCuller_StaticFields *pWVar4;
		Wardraft_Rendering_FarDetailCuller_o *pWVar5;

		pWVar5 = Wardraft_Rendering_FarDetailCuller.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FarDetailCuller]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FarDetailCuller>__);
			Wardraft_Rendering_FarDetailCuller.instance = pWVar5;
			pWVar4 = Wardraft_Rendering_FarDetailCuller_TypeInfo.static_fields;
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

	private void OnEnable()
	{
		System_Action_Camera__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_Camera__o *pSVar5;
		System_Action_o *__this_00;
		System_Action_Camera__o *pSVar6;
		System_Action_object__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_Rebuild__);
		Wardraft_Maps_MapState.add_Changed(__this_00);
		pSVar6 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(pSVar6,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_ScopeOn__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.add_ScopeRendering(pSVar6);
		__this_01 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(__this_01,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_ScopeOff__, 0x0);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_Weapons_ScopeView.ScopeRendered;
		do {
			pSVar3 = System_Delegate.Combine(pSVar6,__this_01);
			pSVar1 = System_Action<Camera>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<Camera>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Weapons_ScopeView.ScopeRendered, lVar4,pSVar6);
			bVar2 = pSVar6 != pSVar5;
			pSVar6 = pSVar5;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		uint uVar1;
		bool bVar2;
		System_Action_o *__this_00;
		System_Action_Camera__o *pSVar3;
		MethodInfo *extraout_x1;
		UnityEngine_Renderer_array *pUVar4;
		System_Boolean_array *pSVar5;
		UnityEngine_CullingGroup_o **ppUVar6;
		UnityEngine_Renderer_array **ppUVar7;
		UnityEngine_Object_o *x;
		ulong uVar8;

		__this_00 = func_0x02600c80(System_Action_TypeInfo,method);
		System_Action.ctor(__this_00,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_Rebuild__);
		Wardraft_Maps_MapState.remove_Changed(__this_00);
		pSVar3 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_ScopeOn__,null);
		if ((Wardraft_Weapons_ScopeView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_ScopeView.remove_ScopeRendering(pSVar3);
		pSVar3 = func_0x02600c80(System_Action<Camera>_TypeInfo);
		System_Action<object>.ctor(pSVar3,this, (longlong)Method_Wardraft_Rendering_FarDetailCuller_ScopeOff__, 0x0);
		Wardraft_Weapons_ScopeView.remove_ScopeRendered(pSVar3);
		ppUVar6 = &this.group;
		if (*ppUVar6 != null) {
			UnityEngine_CullingGroup.set_onStateChanged(*ppUVar6,null);
			if (*ppUVar6 == null) goto LAB_02a991b0;
			UnityEngine_CullingGroup.Dispose(*ppUVar6);
			*ppUVar6 = 0x0;
			func_0x026009b8(ppUVar6,0);
		}
		ppUVar7 = &this.renderers;
		pUVar4 = *ppUVar7;
		if (pUVar4 != null) {
			uVar8 = 0;
			do {
				uVar1 = (uint)pUVar4.Length;
				if ((long)(int)uVar1 <= (long)uVar8) {
					pUVar4 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
					this.renderers = pUVar4;
					func_0x026009b8(ppUVar7,pUVar4);
					this._CulledNow_k__BackingField = 0;
					return;
				}
				pSVar5 = this.culled;
				if (pSVar5 == null) break;
				if ((uint)pSVar5.Length <= uVar8) {
		LAB_02a991e8:
					ThrowIndexOutOfRangeException();
				}
				if (pSVar5[uVar8] != false) {
					if (uVar1 <= uVar8) goto LAB_02a991e8;
					x = pUVar4[uVar8];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						pUVar4 = *ppUVar7;
						if (pUVar4 == null) break;
						if ((uint)pUVar4.Length <= uVar8) goto LAB_02a991e8;
						if (pUVar4[uVar8] == null) break;
						UnityEngine_Renderer.set_enabled(pUVar4[uVar8],true);
					}
				}
				pUVar4 = *ppUVar7;
				uVar8 = uVar8 + 1;
			} while (pUVar4 != null);
		}
		LAB_02a991b0:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int index;
		UnityEngine_Vector3_o pos;
		ulonglong uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Camera_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_object__o *pSVar7;
		System_Collections_Generic_List_byte__o *__this_00;
		System_Collections_Generic_List_bool__o *__this_01;
		long lVar8;
		System_Object_array *pSVar9;
		UnityEngine_Renderer_array *pUVar10;
		System_Byte_array *pSVar11;
		UnityEngine_BoundingSphere_array *pUVar12;
		UnityEngine_Bounds_array *pUVar13;
		Wardraft_Rendering_FogCull_c *method_00;
		System_Collections_Generic_List_int__o *pSVar14;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar15;
		MethodInfo *extraout_x0_00;
		MethodInfo *extraout_x0_01;
		System_Int32_array *pSVar16;
		System_Collections_Generic_List_float__o *__this_02;
		UnityEngine_CullingGroup_StateChanged_o *__this_03;
		Il2CppObject *pIVar17;
		undefined8 uVar18;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		int iVar19;
		ulong uVar20;
		System_Object_array *pSVar21;
		long lVar22;
		System_Boolean_array *pSVar23;
		System_Int32_array *pSVar24;
		System_Single_array *pSVar25;
		Wardraft_Maps_MapDefinition_o **ppWVar26;
		Wardraft_Maps_MapDefinition_o *pWVar27;
		ulong uVar28;
		UnityEngine_CullingGroup_o *pUVar29;
		Wardraft_Maps_MapDefinition_o *y;
		UnityEngine_BoundingSphere_array **ppUVar30;
		UnityEngine_Camera_o **ppUVar31;
		UnityEngine_Camera_o *y_00;
		Wardraft_Rendering_InteriorCover_o *__this_04;
		System_Int32_array **ppSVar32;
		UnityEngine_CullingGroup_o **ppUVar33;
		uint uVar34;
		UnityEngine_Renderer_array **ppUVar35;
		UnityEngine_Bounds_array **ppUVar36;
		System_String_o *pSVar37;
		int iVar38;
		UnityEngine_Renderer_o *pUVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		undefined4 uStack_104;
		int iStack_100;
		int iStack_fc;
		float fStack_f8;
		float fStack_f4;
		UnityEngine_Vector3_o aUStack_f0 [2];
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b0;

		pUVar5 = UnityEngine_Camera.get_main();
		if (this.group != null) {
			y_00 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar5,y_00);
			if (bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar3) {
					this.cam = pUVar5;
					func_0x026009b8(&this.cam,pUVar5);
					if ((this.group == null) || (UnityEngine_CullingGroup.set_targetCamera(this.group,pUVar5), pUVar5 == null)) {
		LAB_02a99354:
						ThrowNullReferenceException();
					}
					pUVar29 = this.group;
					pUVar6 = UnityEngine_Component.get_transform(pUVar5);
					if (pUVar29 == null) goto LAB_02a99354;
					UnityEngine_CullingGroup.SetDistanceReferencePoint(pUVar29,pUVar6);
				}
			}
		}
		pWVar27 = this.map;
		y = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar27,y);
		if (!bVar3) {
			return;
		}
		pMVar15 = extraout_x1;
		(this.lastEye).x = NAN;
		(this.lastEye).y = 0.0;
		(this.lastEye).z = 0.0;
		Wardraft_Rendering_FarDetailCuller.Dispose(this,pMVar15);
		ppWVar26 = &this.map;
		*ppWVar26 = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(ppWVar26);
		pWVar27 = *ppWVar26;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar27,null);
		if (bVar3) {
			return;
		}
		if (*ppWVar26 != null) {
			x =  UnityEngine_Component.GetComponent<object>(*ppWVar26, Method_UnityEngine_Component_GetComponent<PlaneMap>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				return;
			}
			pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar7,Method_System_Collections_Generic_List<Renderer>__ctor__);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<byte>_TypeInfo);
			System_Collections_Generic_List<byte>.ctor(__this_00,Method_System_Collections_Generic_List<byte>__ctor__);
			__this_01 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
			System_Collections_Generic_List<bool>.ctor(__this_01,Method_System_Collections_Generic_List<bool>__ctor__);
			lVar8 = func_0x02600adc(string___TypeInfo,3);
			if (lVar8 != 0) {
				if (*(int *)(lVar8 + 0x18) != 0) {
					*(undefined8 *)(lVar8 + 0x20) = "Interiors";
					func_0x026009b8((undefined8 *)(lVar8 + 0x20));
					if (1 < *(uint *)(lVar8 + 0x18)) {
						*(undefined8 *)(lVar8 + 0x28) = "Details";
						func_0x026009b8((undefined8 *)(lVar8 + 0x28));
						if (2 < *(uint *)(lVar8 + 0x18)) {
							*(undefined8 *)(lVar8 + 0x30) = "Props";
							func_0x026009b8((undefined8 *)(lVar8 + 0x30));
							if (0 < (int)*(ulong *)(lVar8 + 0x18)) {
								uVar28 = 0;
								uVar20 = *(ulong *)(lVar8 + 0x18) & 0xffffffff;
								do {
									if (uVar20 <= uVar28) goto LAB_02a9a6d4;
									if (*ppWVar26 == null) goto LAB_02a9a6d0;
									pSVar37 = *(System_String_o **)(lVar8 + uVar28 * 8 + 0x20);
									pUVar6 = UnityEngine_Component.get_transform(*ppWVar26);
									if (pUVar6 == null) goto LAB_02a9a6d0;
									pUVar6 = UnityEngine_Transform.Find(pUVar6,pSVar37);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar6,null);
									if (!bVar3) {
										if ((pUVar6 == null) || (pSVar9 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar6,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar9 == null)) goto LAB_02a9a6d0;
										uVar4 = (uint)pSVar9.Length;
										if (0 < (int)uVar4) {
											uVar34 = 0;
											do {
												if (uVar4 <= uVar34) goto LAB_02a9a6d4;
												pUVar39 = pSVar9[(int)uVar34];
												if (pUVar39 == null) goto LAB_02a9a6d0;
												bVar3 = UnityEngine_Renderer.get_enabled(pUVar39);
												if ((bVar3) && (pUVar39.klass != UnityEngine_ParticleSystemRenderer_TypeInfo)) {
													UnityEngine_Renderer.get_bounds(&UStack_b0,pUVar39);
													fVar42 = UStack_b0.m_Extents.x;
													fVar40 = UStack_b0.m_Extents.y;
													fVar43 = UStack_b0.m_Extents.z;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar41 = this.smallRadius;
													fVar42 = SQRT(fVar42 * fVar42 + fVar40 * fVar40 + fVar43 * fVar43);
													bVar3 = System_String.op_Equality(pSVar37,"Interiors");
													pMVar15 = Method_System_Collections_Generic_List<Renderer>_Add__;
													if ((fVar42 < fVar41) || (bVar3)) {
														if (pSVar7 == null) goto LAB_02a9a6d0;
														pSVar21 = pSVar7._items;
														pSVar7._version = pSVar7._version + 1;
														if (pSVar21 == null) goto LAB_02a9a6d0;
														uVar4 = pSVar7._size;
														if (uVar4 < (uint)pSVar21.Length) {
															pSVar7._size = uVar4 + 1;
															pSVar21[(int)uVar4] = pUVar39;
															func_0x026009b8(pSVar21.m_Items + (int)uVar4,pUVar39);
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(pSVar7,pUVar39, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
														}
														pMVar15 = Method_System_Collections_Generic_List<byte>_Add__;
														if (__this_00 == null) goto LAB_02a9a6d0;
														lVar22 = *(long *)(__this_00 + 0x10);
														*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
														if (lVar22 == 0) goto LAB_02a9a6d0;
														uVar4 = *(uint *)(__this_00 + 0x18);
														if (uVar4 < *(uint *)(lVar22 + 0x18)) {
															*(uint *)(__this_00 + 0x18) = uVar4 + 1;
															*(bool *)(lVar22 + (int)uVar4 + 0x20) = fVar41 <= fVar42;
														}
														else {
															System_Collections_Generic_List<byte>.AddWithResize(__this_00,fVar41 <= fVar42, *(MethodInfo_34BD5F4 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
														}
														pMVar15 = Method_System_Collections_Generic_List<bool>_Add__;
														if (__this_01 == null) goto LAB_02a9a6d0;
														pSVar23 = __this_01._items;
														__this_01._version = __this_01._version + 1;
														if (pSVar23 == null) goto LAB_02a9a6d0;
														uVar4 = __this_01._size;
														if (uVar4 < (uint)pSVar23.Length) {
															__this_01._size = uVar4 + 1;
															pSVar23[(int)uVar4] = bVar3;
														}
														else {
															System_Collections_Generic_List<bool>.AddWithResize(__this_01,bVar3, *(MethodInfo_34B802C **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
														}
													}
												}
												uVar4 = (uint)pSVar9.Length;
												uVar34 = uVar34 + 1;
											} while ((int)uVar34 < (int)uVar4);
										}
									}
									uVar28 = uVar28 + 1;
									uVar20 = (ulong)*(uint *)(lVar8 + 0x18);
								} while ((long)uVar28 < (long)(int)*(uint *)(lVar8 + 0x18));
							}
							if (pSVar7 != null) {
								fVar42 = (float)pSVar7._size;
								uVar28 = (ulong)(uint)fVar42;
								pUVar10 =  System_Collections_Generic_List<object>.ToArray(pSVar7, Method_System_Collections_Generic_List<Renderer>_ToArray__);
								ppUVar35 = &this.renderers;
								*ppUVar35 = pUVar10;
								func_0x026009b8(ppUVar35,pUVar10);
								if (__this_00 != null) {
									pSVar11 = System_Collections_Generic_List<byte>.ToArray(__this_00,  Method_System_Collections_Generic_List<byte>_ToArray__);
									this.kind = pSVar11;
									func_0x026009b8();
									pSVar23 = func_0x02600adc(bool___TypeInfo,uVar28);
									this.culled = pSVar23;
									func_0x026009b8();
									pUVar12 =  func_0x02600adc(UnityEngine_BoundingSphere___TypeInfo,uVar28);
									ppUVar30 = &this.spheres;
									*ppUVar30 = pUVar12;
									func_0x026009b8(ppUVar30,pUVar12);
									pUVar13 =  func_0x02600adc(UnityEngine_Bounds___TypeInfo,uVar28);
									ppUVar36 = &this.bounds;
									*ppUVar36 = pUVar13;
									func_0x026009b8(ppUVar36,pUVar13);
									if (0 < (int)fVar42) {
										fVar40 = 0.0;
										do {
											pUVar10 = *ppUVar35;
											if (pUVar10 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar10.Length <= (uint)fVar40) goto LAB_02a9a6d4;
											if (pUVar10[(int)fVar40] == null) goto LAB_02a9a6d0;
											pUVar13 = *ppUVar36;
											UnityEngine_Renderer.get_bounds(&UStack_d0,pUVar10[(int)fVar40]);
											UStack_b0.m_Center.z = UStack_d0.m_Center.z;
											UStack_b0.m_Extents.x = UStack_d0.m_Extents.x;
											UStack_b0.m_Center.x = UStack_d0.m_Center.x;
											UStack_b0.m_Center.y = UStack_d0.m_Center.y;
											UStack_b0.m_Extents.y = UStack_d0.m_Extents.y;
											UStack_b0.m_Extents.z = UStack_d0.m_Extents.z;
											if (pUVar13 == null) goto LAB_02a9a6d0;
											aUStack_f0[0].z = UStack_d0.m_Center.z;
											aUStack_f0[1].x = UStack_d0.m_Extents.x;
											aUStack_f0[0].x = UStack_d0.m_Center.x;
											aUStack_f0[0].y = UStack_d0.m_Center.y;
											aUStack_f0[1].y = UStack_d0.m_Extents.y;
											aUStack_f0[1].z = UStack_d0.m_Extents.z;
											if ((uint)*(float *)&pUVar13.Length <= (uint)fVar40) goto LAB_02a9a6d4;
											pUVar13[(int)fVar40].m_Extents.y = UStack_d0.m_Extents.y;
											pUVar13[(int)fVar40].m_Extents.z = UStack_d0.m_Extents.z;
											*(undefined8 *)&pUVar13[(int)fVar40].m_Center.z = UStack_d0._8_8_;
											pUVar13[(int)fVar40].m_Center.x = UStack_d0.m_Center.x;
											pUVar13[(int)fVar40].m_Center.y = UStack_d0.m_Center.y;
											pUVar13 = *ppUVar36;
											if (pUVar13 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar13.Length <= (uint)fVar40) goto LAB_02a9a6d4;
											pUVar12 = *ppUVar30;
											pos = pUVar13[(int)fVar40].m_Center;
											fVar44 = pUVar13[(int)fVar40].m_Extents.x;
											fVar41 = pUVar13[(int)fVar40].m_Extents.y;
											fVar43 = pUVar13[(int)fVar40].m_Extents.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UStack_d0.m_Center.x = 0.0;
											UStack_d0.m_Center.y = 0.0;
											UStack_d0.m_Center.z = 0.0;
											UStack_d0.m_Extents.x = 0.0;
											UnityEngine_BoundingSphere.ctor(&UStack_d0,pos, SQRT(fVar44 * fVar44 + fVar41 * fVar41 + fVar43 * fVar43));
											if (pUVar12 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar12.Length <= (uint)fVar40) goto LAB_02a9a6d4;
											fVar43 = (float)((int)fVar40 + 1);
											*(undefined8 *)&pUVar12[(int)fVar40].position.z = UStack_d0._8_8_;
											pUVar12[(int)fVar40].position.x = UStack_d0.m_Center.x;
											pUVar12[(int)fVar40].position.y = UStack_d0.m_Center.y;
											fVar40 = fVar43;
										} while (fVar42 != fVar43);
									}
									method_00 = Wardraft_Rendering_FogCull_TypeInfo;
									if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									fVar40 = Wardraft_Rendering_FogCull.Distance(method_00);
									if (0.0 < fVar40) {
										fVar40 = fVar40 + 4.0;
										fVar43 = fVar40;
										if (fVar40 <= 52.0) {
											fVar43 = 52.0;
										}
										this.smallDistance = fVar40;
										this.interiorDistance = fVar43;
									}
									pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
									System_Collections_Generic_List<object>.ctor(pSVar7, Method_System_Collections_Generic_List<Renderer>__ctor__);
									pSVar14 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(pSVar14, Method_System_Collections_Generic_List<int>__ctor__);
									pMVar15 = extraout_x0;
									if (0 < (int)fVar42) {
										if (__this_01 == null) goto LAB_02a9a6d0;
										uVar20 = 0;
										do {
											iVar19 = (int)uVar20;
											bVar3 = System_Collections_Generic_List<bool>.get_Item(__this_01,iVar19,  Method_System_Collections_Generic_List<bool>_get_Item__);
											pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
											pMVar15 = (ulong)bVar3;
											if (bVar3) {
												pUVar10 = *ppUVar35;
												if (pUVar10 == null) goto LAB_02a9a6d0;
												if ((uint)pUVar10.Length <= uVar20) goto LAB_02a9a6d4;
												if (pSVar7 == null) goto LAB_02a9a6d0;
												pUVar39 = pUVar10[uVar20];
												pSVar9 = pSVar7._items;
												pSVar7._version = pSVar7._version + 1;
												if (pSVar9 == null) goto LAB_02a9a6d0;
												uVar4 = pSVar7._size;
												if (uVar4 < (uint)pSVar9.Length) {
													pSVar7._size = uVar4 + 1;
													pSVar9[(int)uVar4] = pUVar39;
													pMVar15 = func_0x026009b8();
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar7,pUVar39, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													pMVar15 = extraout_x0_00;
												}
												pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
												if (pSVar14 == null) goto LAB_02a9a6d0;
												pSVar24 = pSVar14._items;
												pSVar14._version = pSVar14._version + 1;
												if (pSVar24 == null) goto LAB_02a9a6d0;
												uVar4 = pSVar14._size;
												if (uVar4 < (uint)pSVar24.Length) {
													pSVar14._size = uVar4 + 1;
													pSVar24[(int)uVar4] = iVar19;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(pSVar14,iVar19, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													pMVar15 = extraout_x0_01;
												}
											}
											uVar20 = uVar20 + 1;
										} while (uVar28 != uVar20);
									}
									bVar3 = Wardraft_Rendering_FarDetailCuller.Legacy(pMVar15);
									if (bVar3) {
										if (pSVar7 == null) goto LAB_02a9a6d0;
										pSVar24 = func_0x02600adc(int___TypeInfo,pSVar7._size);
									}
									else {
										if (this.map == null) goto LAB_02a9a6d0;
										__this_04 = this.cover;
										pUVar6 = UnityEngine_Component.get_transform(this.map);
										if (__this_04 == null) goto LAB_02a9a6d0;
										pSVar24 = Wardraft_Rendering_InteriorCover.Build(__this_04,pUVar6, pSVar7,in_x3);
									}
									pSVar16 = func_0x02600adc(int___TypeInfo,fVar42);
									ppSVar32 = &this.coverSet;
									*ppSVar32 = pSVar16;
									func_0x026009b8(ppSVar32,pSVar16);
									if (0 < (int)fVar42) {
										pSVar16 = *ppSVar32;
										if (pSVar16 == null) goto LAB_02a9a6d0;
										uVar1 = pSVar16.Length;
										uVar20 = 0;
										do {
											if ((uint)uVar1 <= uVar20) goto LAB_02a9a6d4;
											pSVar16[uVar20] = -1;
											uVar20 = uVar20 + 1;
										} while (uVar28 != uVar20);
									}
									if (pSVar14 != null) {
										if (0 < pSVar14._size) {
											uVar20 = 0;
											do {
												pSVar16 = *ppSVar32;
												uVar4 = System_Collections_Generic_List<int>.get_Item(pSVar14,(int)uVar20,  Method_System_Collections_Generic_List<int>_get_Item__);
												bVar3 = Wardraft_Rendering_FarDetailCuller.Legacy((ulong)uVar4);
												if (bVar3) {
													iVar19 = -1;
												}
												else {
													if (pSVar24 == null) goto LAB_02a9a6d0;
													if ((uint)pSVar24.Length <= uVar20) goto LAB_02a9a6d4;
													iVar19 = pSVar24[uVar20];
												}
												if (pSVar16 == null) goto LAB_02a9a6d0;
												if ((uint)pSVar16.Length <= uVar4) goto LAB_02a9a6d4;
												pSVar16[(int)uVar4] = iVar19;
												uVar20 = uVar20 + 1;
											} while ((long)uVar20 < (long)pSVar14._size);
										}
										pSVar23 = func_0x02600adc(bool___TypeInfo,fVar42);
										this.coverHid = pSVar23;
										func_0x026009b8();
										pSVar14 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
										System_Collections_Generic_List<int>.ctor(pSVar14, Method_System_Collections_Generic_List<int>__ctor__);
										if (0 < (int)fVar42) {
											uVar20 = 0;
											do {
												pMVar15 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar24 = *ppSVar32;
												if (pSVar24 == null) goto LAB_02a9a6d0;
												if ((uint)pSVar24.Length <= uVar20) goto LAB_02a9a6d4;
												if (-1 < pSVar24[uVar20]) {
													if (pSVar14 == null) goto LAB_02a9a6d0;
													pSVar24 = pSVar14._items;
													pSVar14._version = pSVar14._version + 1;
													if (pSVar24 == null) goto LAB_02a9a6d0;
													uVar4 = pSVar14._size;
													if (uVar4 < (uint)pSVar24.Length) {
														pSVar14._size = uVar4 + 1;
														pSVar24[(int)uVar4] = (int)uVar20;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(pSVar14,(int)uVar20, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
													}
												}
												uVar20 = uVar20 + 1;
											} while (uVar28 != uVar20);
										}
										if (pSVar14 != null) {
											pSVar24 = System_Collections_Generic_List<int>.ToArray(pSVar14, Method_System_Collections_Generic_List<int>_ToArray__);
											ppSVar32 = &this.coverList;
											*ppSVar32 = pSVar24;
											func_0x026009b8(ppSVar32,pSVar24);
											this.coverCursor = 0;
											if (*ppSVar32 != null) {
												iVar19 = (int)(*ppSVar32).Length;
												pSVar24 = func_0x02600adc(int___TypeInfo,fVar42);
												this.bandOf = pSVar24;
												func_0x026009b8();
												pSVar23 = func_0x02600adc(bool___TypeInfo,uVar28);
												this.byCover = pSVar23;
												func_0x026009b8(&this.byCover,pSVar23);
												this._CoverHidden_k__BackingField = 0;
												__this_02 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
												System_Collections_Generic_List<float>.ctor(__this_02,  Method_System_Collections_Generic_List<float>__ctor__);
												pMVar15 = Method_System_Collections_Generic_List<float>_Add__;
												if (__this_02 != null) {
													fVar40 = this.smallDistance;
													iVar38 = __this_02._version;
													pSVar25 = __this_02._items;
													__this_02._version = iVar38 + 1;
													if (pSVar25 != null) {
														uVar4 = __this_02._size;
														if (uVar4 < (uint)pSVar25.Length) {
															uVar34 = uVar4 + 1;
															__this_02._size = uVar34;
															pSVar25[(int)uVar4] = fVar40;
															fVar40 = this.interiorDistance;
															__this_02._version = iVar38 + 2;
														}
														else {
															System_Collections_Generic_List<float>.AddWithResize(__this_02,fVar40, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
															pMVar15 = Method_System_Collections_Generic_List<float>_Add__;
															uVar34 = __this_02._size;
															pSVar25 = __this_02._items;
															fVar40 = this.interiorDistance;
															__this_02._version = __this_02._version + 1;
															if (pSVar25 == null) goto LAB_02a9a6d0;
														}
														if (uVar34 < (uint)pSVar25.Length) {
															__this_02._size = uVar34 + 1;
															pSVar25[(int)uVar34] = fVar40;
														}
														else {
															System_Collections_Generic_List<float>.AddWithResize(__this_02,fVar40, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
														}
														pMVar15 = Method_System_Collections_Generic_List<float>_Add__;
														if (0 < iVar19) {
															pSVar25 = __this_02._items;
															__this_02._version = __this_02._version + 1;
															if (pSVar25 == null) goto LAB_02a9a6d0;
															uVar4 = __this_02._size;
															if (uVar4 < (uint)pSVar25.Length) {
																__this_02._size = uVar4 + 1;
																pSVar25[(int)uVar4] = 52.0;
															}
															else {
																System_Collections_Generic_List<float>.AddWithResize(__this_02,52.0, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar15 + 0x20) + 0xc0) + 0x70));
															}
														}
														System_Collections_Generic_List<float>.Sort(__this_02,  Method_System_Collections_Generic_List<float>_Sort__);
														iVar38 = __this_02._size;
														if (0 < iVar38 + -1) {
															do {
																index = iVar38 + -1;
																fVar40 = System_Collections_Generic_List<float>.get_Item(__this_02,index,  Method_System_Collections_Generic_List<float>_get_Item__);
																fVar43 = System_Collections_Generic_List<float>.get_Item(__this_02,iVar38 + -2,  Method_System_Collections_Generic_List<float>_get_Item__);
																if (ABS(fVar40 - fVar43) < 0.01) {
																	System_Collections_Generic_List<float>.RemoveAt(__this_02,index,  Method_System_Collections_Generic_List<float>_RemoveAt__);
																}
																iVar38 = index;
															} while (1 < index);
														}
														pSVar25 = System_Collections_Generic_List<float>.ToArray(__this_02,  Method_System_Collections_Generic_List<float>_ToArray__);
														this.dists = pSVar25;
														func_0x026009b8();
														pUVar29 =  func_0x02600c80(UnityEngine_CullingGroup_TypeInfo);
														UnityEngine_CullingGroup.ctor(pUVar29);
														ppUVar33 = &this.group;
														*ppUVar33 = pUVar29;
														func_0x026009b8(ppUVar33,pUVar29);
														if (*ppUVar33 != null) {
															UnityEngine_CullingGroup.SetBoundingSpheres(*ppUVar33,*ppUVar30);
															if (*ppUVar33 != null) {
																UnityEngine_CullingGroup.SetBoundingSphereCount(*ppUVar33,(int)fVar42);
																if (*ppUVar33 != null) {
																	UnityEngine_CullingGroup.SetBoundingDistances(*ppUVar33,this.dists);
																	pUVar5 = UnityEngine_Camera.get_main();
																	ppUVar31 = &this.cam;
																	*ppUVar31 = pUVar5;
																	func_0x026009b8(ppUVar31,pUVar5);
																	pUVar5 = *ppUVar31;
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar3 = UnityEngine_Object.op_Inequality(pUVar5, 0x0);
																	if (bVar3) {
																		if (*ppUVar33 == null) goto LAB_02a9a6d0;
																		UnityEngine_CullingGroup.set_targetCamera(*ppUVar33,*ppUVar31);
																		if (*ppUVar31 == null) goto LAB_02a9a6d0;
																		pUVar29 = *ppUVar33;
																		pUVar6 = UnityEngine_Component.get_transform(*ppUVar31);
																		if (pUVar29 == null) goto LAB_02a9a6d0;
																		UnityEngine_CullingGroup.SetDistanceReferencePoint(pUVar29,pUVar6);
																	}
																	pUVar29 = this.group;
																	__this_03 =  func_0x02600c80(UnityEngine_CullingGroup_StateChanged_TypeInfo);
																	UnityEngine_CullingGroup_StateChanged.ctor(__this_03,this, (longlong) Method_Wardraft_Rendering_FarDetailCuller_OnState__);
																	if (pUVar29 != null) {
																		UnityEngine_CullingGroup.set_onStateChanged(pUVar29,__this_03);
																		pSVar9 =  func_0x02600adc(object___TypeInfo,7);
																		UStack_b0.m_Center.x = fVar42;
																		pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_b0);
																		if (pSVar9 != null) {
																			if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj).klass)._1). element_class), lVar8 == 0))
																			{
		LAB_02a9a6d8:
																				uVar18 = func_0x02600cac();
																				FUN_02600b5c(uVar18,0);
																			}
																			if ((int)pSVar9.Length != 0) {
																				pSVar9[0] = pIVar17;
																				func_0x026009b8(pSVar9.m_Items,pIVar17);
																				UStack_d0.m_Center.x = this.smallRadius;
																				pIVar17 =  func_0x02600b74(float_TypeInfo,&UStack_d0);
																				if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																				if (1 < (uint)pSVar9.Length) {
																					pSVar9[1] = pIVar17;
																					func_0x026009b8(pSVar9.m_Items + 1,pIVar17);
																					fStack_f4 = this.smallDistance;
																					pIVar17 =  func_0x02600b74(float_TypeInfo,&fStack_f4);
																					if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj).klass). _1).element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																					if (2 < (uint)pSVar9.Length) {
																						pSVar9[2] = pIVar17;
																						func_0x026009b8(pSVar9.m_Items + 2,pIVar17);
																						fStack_f8 = this.interiorDistance;
																						pIVar17 =  func_0x02600b74(float_TypeInfo,&fStack_f8);
																						if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj).klass) ._1).element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																						if (3 < (uint)pSVar9.Length) {
																							pSVar9[3] = pIVar17;
																							func_0x026009b8(pSVar9.m_Items + 3,pIVar17);
																							iStack_fc = iVar19;
																							pIVar17 =  func_0x02600b74(int_TypeInfo,&iStack_fc);
																							if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj). klass)._1). element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																							if (4 < (uint)pSVar9.Length) {
																								pSVar9[4] = pIVar17;
																								func_0x026009b8(pSVar9.m_Items + 4,pIVar17);
																								if (this.cover == null) goto LAB_02a9a6d0;
																								iStack_100 = Wardraft_Rendering_InteriorCover.get_SetCount(this.cover,method_01);
																								pIVar17 =  func_0x02600b74(int_TypeInfo,&iStack_100);
																								if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj). klass)._1). element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																								if (5 < (uint)pSVar9.Length) {
																									pSVar9[5] = pIVar17;
																									func_0x026009b8(pSVar9.m_Items + 5,pIVar17);
																									uStack_104 = 0x42500000;
																									pIVar17 =  func_0x02600b74(float_TypeInfo,&uStack_104);
																									if ((pIVar17 != null) && (lVar8 = func_0x02600b70(pIVar17,(((pSVar9.obj). klass)._1). element_class), lVar8 == 0)) goto LAB_02a9a6d8;
																									if (6 < (uint)pSVar9.Length) {
																										pSVar9[6] = pIVar17;
																										func_0x026009b8(pSVar9.m_Items + 6,pIVar17);
																										pSVar37 = System_String.Format("[Perf] Far detail culling: {0} renderers (small props < {1} m hidden past {2} m, interiors past {3} m; {4} interior renderers in {5} buildings also hidden past {6} m while their walls cover them; the scope sees everything).",pSVar9);
																										if ((UnityEngine_Debug_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																										}
																										UnityEngine_Debug.Log(pSVar37);
																										return;
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																			goto LAB_02a9a6d4;
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
							goto LAB_02a9a6d0;
						}
					}
				}
		LAB_02a9a6d4:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02a9a6d0:
		ThrowNullReferenceException();
	}

	private void Dispose()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Renderer_array *pUVar3;
		System_Boolean_array *pSVar4;
		UnityEngine_CullingGroup_o **ppUVar5;
		UnityEngine_Renderer_array **ppUVar6;
		UnityEngine_Object_o *x;
		ulong uVar7;

		ppUVar5 = &this.group;
		if (*ppUVar5 != null) {
			UnityEngine_CullingGroup.set_onStateChanged(*ppUVar5,null);
			if (*ppUVar5 == null) goto LAB_02a991b0;
			UnityEngine_CullingGroup.Dispose(*ppUVar5);
			*ppUVar5 = 0x0;
			func_0x026009b8(ppUVar5,0);
		}
		ppUVar6 = &this.renderers;
		pUVar3 = *ppUVar6;
		if (pUVar3 != null) {
			uVar7 = 0;
			do {
				uVar1 = (uint)pUVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar7) {
					pUVar3 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
					this.renderers = pUVar3;
					func_0x026009b8(ppUVar6,pUVar3);
					this._CulledNow_k__BackingField = 0;
					return;
				}
				pSVar4 = this.culled;
				if (pSVar4 == null) break;
				if ((uint)pSVar4.Length <= uVar7) {
		LAB_02a991e8:
					ThrowIndexOutOfRangeException();
				}
				if (pSVar4[uVar7] != false) {
					if (uVar1 <= uVar7) goto LAB_02a991e8;
					x = pUVar3[uVar7];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						pUVar3 = *ppUVar6;
						if (pUVar3 == null) break;
						if ((uint)pUVar3.Length <= uVar7) goto LAB_02a991e8;
						if (pUVar3[uVar7] == null) break;
						UnityEngine_Renderer.set_enabled(pUVar3[uVar7],true);
					}
				}
				pUVar3 = *ppUVar6;
				uVar7 = uVar7 + 1;
			} while (pUVar3 != null);
		}
		LAB_02a991b0:
		ThrowNullReferenceException();
	}

	private void Rebuild()
	{
		int index;
		UnityEngine_Vector3_o pos;
		ulonglong uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_Object_o *x;
		System_Collections_Generic_List_object__o *pSVar5;
		System_Collections_Generic_List_byte__o *__this_00;
		System_Collections_Generic_List_bool__o *__this_01;
		long lVar6;
		UnityEngine_Transform_o *pUVar7;
		System_Object_array *pSVar8;
		UnityEngine_Renderer_array *pUVar9;
		System_Byte_array *pSVar10;
		UnityEngine_BoundingSphere_array *pUVar11;
		UnityEngine_Bounds_array *pUVar12;
		Wardraft_Rendering_FogCull_c *method_00;
		System_Collections_Generic_List_int__o *pSVar13;
		MethodInfo *extraout_x0;
		MethodInfo *pMVar14;
		MethodInfo *extraout_x0_00;
		MethodInfo *extraout_x0_01;
		System_Int32_array *pSVar15;
		System_Collections_Generic_List_float__o *__this_02;
		UnityEngine_CullingGroup_o *pUVar16;
		UnityEngine_Camera_o *pUVar17;
		UnityEngine_CullingGroup_StateChanged_o *__this_03;
		Il2CppObject *pIVar18;
		undefined8 uVar19;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		int iVar20;
		ulong uVar21;
		System_Object_array *pSVar22;
		long lVar23;
		System_Boolean_array *pSVar24;
		System_Int32_array *pSVar25;
		System_Single_array *pSVar26;
		Wardraft_Maps_MapDefinition_o **ppWVar27;
		ulong uVar28;
		Wardraft_Maps_MapDefinition_o *x_00;
		UnityEngine_BoundingSphere_array **ppUVar29;
		UnityEngine_Camera_o **ppUVar30;
		Wardraft_Rendering_InteriorCover_o *__this_04;
		System_Int32_array **ppSVar31;
		UnityEngine_CullingGroup_o **ppUVar32;
		uint uVar33;
		UnityEngine_Renderer_array **ppUVar34;
		UnityEngine_Bounds_array **ppUVar35;
		System_String_o *pSVar36;
		int iVar37;
		UnityEngine_Renderer_o *pUVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		undefined4 uStack_104;
		int iStack_100;
		int iStack_fc;
		float fStack_f8;
		float fStack_f4;
		UnityEngine_Vector3_o aUStack_f0 [2];
		UnityEngine_Bounds_o UStack_d0;
		UnityEngine_Bounds_o UStack_b0;

		(this.lastEye).x = NAN;
		(this.lastEye).y = 0.0;
		(this.lastEye).z = 0.0;
		Wardraft_Rendering_FarDetailCuller.Dispose(this,method);
		ppWVar27 = &this.map;
		*ppWVar27 = Wardraft_Maps_MapState._Current_k__BackingField;
		func_0x026009b8(ppWVar27);
		x_00 = *ppWVar27;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar3) {
			return;
		}
		if (*ppWVar27 != null) {
			x =  UnityEngine_Component.GetComponent<object>(*ppWVar27, Method_UnityEngine_Component_GetComponent<PlaneMap>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar3) {
				return;
			}
			pSVar5 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar5,Method_System_Collections_Generic_List<Renderer>__ctor__);
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<byte>_TypeInfo);
			System_Collections_Generic_List<byte>.ctor(__this_00,Method_System_Collections_Generic_List<byte>__ctor__);
			__this_01 =  func_0x02600c80(System_Collections_Generic_List<bool>_TypeInfo);
			System_Collections_Generic_List<bool>.ctor(__this_01,Method_System_Collections_Generic_List<bool>__ctor__);
			lVar6 = func_0x02600adc(string___TypeInfo,3);
			if (lVar6 != 0) {
				if (*(int *)(lVar6 + 0x18) != 0) {
					*(undefined8 *)(lVar6 + 0x20) = "Interiors";
					func_0x026009b8((undefined8 *)(lVar6 + 0x20));
					if (1 < *(uint *)(lVar6 + 0x18)) {
						*(undefined8 *)(lVar6 + 0x28) = "Details";
						func_0x026009b8((undefined8 *)(lVar6 + 0x28));
						if (2 < *(uint *)(lVar6 + 0x18)) {
							*(undefined8 *)(lVar6 + 0x30) = "Props";
							func_0x026009b8((undefined8 *)(lVar6 + 0x30));
							if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
								uVar28 = 0;
								uVar21 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
								do {
									if (uVar21 <= uVar28) goto LAB_02a9a6d4;
									if (*ppWVar27 == null) goto LAB_02a9a6d0;
									pSVar36 = *(System_String_o **)(lVar6 + uVar28 * 8 + 0x20);
									pUVar7 = UnityEngine_Component.get_transform(*ppWVar27);
									if (pUVar7 == null) goto LAB_02a9a6d0;
									pUVar7 = UnityEngine_Transform.Find(pUVar7,pSVar36);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
									if (!bVar3) {
										if ((pUVar7 == null) || (pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar7,  Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__), pSVar8 == null)) goto LAB_02a9a6d0;
										uVar4 = (uint)pSVar8.Length;
										if (0 < (int)uVar4) {
											uVar33 = 0;
											do {
												if (uVar4 <= uVar33) goto LAB_02a9a6d4;
												pUVar38 = pSVar8[(int)uVar33];
												if (pUVar38 == null) goto LAB_02a9a6d0;
												bVar3 = UnityEngine_Renderer.get_enabled(pUVar38);
												if ((bVar3) && (pUVar38.klass != UnityEngine_ParticleSystemRenderer_TypeInfo)) {
													UnityEngine_Renderer.get_bounds(&UStack_b0,pUVar38);
													fVar41 = UStack_b0.m_Extents.x;
													fVar39 = UStack_b0.m_Extents.y;
													fVar42 = UStack_b0.m_Extents.z;
													if ((System_Math_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar40 = this.smallRadius;
													fVar41 = SQRT(fVar41 * fVar41 + fVar39 * fVar39 + fVar42 * fVar42);
													bVar3 = System_String.op_Equality(pSVar36,"Interiors");
													pMVar14 = Method_System_Collections_Generic_List<Renderer>_Add__;
													if ((fVar41 < fVar40) || (bVar3)) {
														if (pSVar5 == null) goto LAB_02a9a6d0;
														pSVar22 = pSVar5._items;
														pSVar5._version = pSVar5._version + 1;
														if (pSVar22 == null) goto LAB_02a9a6d0;
														uVar4 = pSVar5._size;
														if (uVar4 < (uint)pSVar22.Length) {
															pSVar5._size = uVar4 + 1;
															pSVar22[(int)uVar4] = pUVar38;
															func_0x026009b8(pSVar22.m_Items + (int)uVar4,pUVar38);
														}
														else {
															System_Collections_Generic_List<object>.AddWithResize(pSVar5,pUVar38, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
														}
														pMVar14 = Method_System_Collections_Generic_List<byte>_Add__;
														if (__this_00 == null) goto LAB_02a9a6d0;
														lVar23 = *(long *)(__this_00 + 0x10);
														*(int *)(__this_00 + 0x1c) = *(int *)(__this_00 + 0x1c) + 1;
														if (lVar23 == 0) goto LAB_02a9a6d0;
														uVar4 = *(uint *)(__this_00 + 0x18);
														if (uVar4 < *(uint *)(lVar23 + 0x18)) {
															*(uint *)(__this_00 + 0x18) = uVar4 + 1;
															*(bool *)(lVar23 + (int)uVar4 + 0x20) = fVar40 <= fVar41;
														}
														else {
															System_Collections_Generic_List<byte>.AddWithResize(__this_00,fVar40 <= fVar41, *(MethodInfo_34BD5F4 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
														}
														pMVar14 = Method_System_Collections_Generic_List<bool>_Add__;
														if (__this_01 == null) goto LAB_02a9a6d0;
														pSVar24 = __this_01._items;
														__this_01._version = __this_01._version + 1;
														if (pSVar24 == null) goto LAB_02a9a6d0;
														uVar4 = __this_01._size;
														if (uVar4 < (uint)pSVar24.Length) {
															__this_01._size = uVar4 + 1;
															pSVar24[(int)uVar4] = bVar3;
														}
														else {
															System_Collections_Generic_List<bool>.AddWithResize(__this_01,bVar3, *(MethodInfo_34B802C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
														}
													}
												}
												uVar4 = (uint)pSVar8.Length;
												uVar33 = uVar33 + 1;
											} while ((int)uVar33 < (int)uVar4);
										}
									}
									uVar28 = uVar28 + 1;
									uVar21 = (ulong)*(uint *)(lVar6 + 0x18);
								} while ((long)uVar28 < (long)(int)*(uint *)(lVar6 + 0x18));
							}
							if (pSVar5 != null) {
								fVar41 = (float)pSVar5._size;
								uVar28 = (ulong)(uint)fVar41;
								pUVar9 =  System_Collections_Generic_List<object>.ToArray(pSVar5, Method_System_Collections_Generic_List<Renderer>_ToArray__);
								ppUVar34 = &this.renderers;
								*ppUVar34 = pUVar9;
								func_0x026009b8(ppUVar34,pUVar9);
								if (__this_00 != null) {
									pSVar10 = System_Collections_Generic_List<byte>.ToArray(__this_00,  Method_System_Collections_Generic_List<byte>_ToArray__);
									this.kind = pSVar10;
									func_0x026009b8();
									pSVar24 = func_0x02600adc(bool___TypeInfo,uVar28);
									this.culled = pSVar24;
									func_0x026009b8();
									pUVar11 =  func_0x02600adc(UnityEngine_BoundingSphere___TypeInfo,uVar28);
									ppUVar29 = &this.spheres;
									*ppUVar29 = pUVar11;
									func_0x026009b8(ppUVar29,pUVar11);
									pUVar12 =  func_0x02600adc(UnityEngine_Bounds___TypeInfo,uVar28);
									ppUVar35 = &this.bounds;
									*ppUVar35 = pUVar12;
									func_0x026009b8(ppUVar35,pUVar12);
									if (0 < (int)fVar41) {
										fVar39 = 0.0;
										do {
											pUVar9 = *ppUVar34;
											if (pUVar9 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar9.Length <= (uint)fVar39) goto LAB_02a9a6d4;
											if (pUVar9[(int)fVar39] == null) goto LAB_02a9a6d0;
											pUVar12 = *ppUVar35;
											UnityEngine_Renderer.get_bounds(&UStack_d0,pUVar9[(int)fVar39]);
											UStack_b0.m_Center.z = UStack_d0.m_Center.z;
											UStack_b0.m_Extents.x = UStack_d0.m_Extents.x;
											UStack_b0.m_Center.x = UStack_d0.m_Center.x;
											UStack_b0.m_Center.y = UStack_d0.m_Center.y;
											UStack_b0.m_Extents.y = UStack_d0.m_Extents.y;
											UStack_b0.m_Extents.z = UStack_d0.m_Extents.z;
											if (pUVar12 == null) goto LAB_02a9a6d0;
											aUStack_f0[0].z = UStack_d0.m_Center.z;
											aUStack_f0[1].x = UStack_d0.m_Extents.x;
											aUStack_f0[0].x = UStack_d0.m_Center.x;
											aUStack_f0[0].y = UStack_d0.m_Center.y;
											aUStack_f0[1].y = UStack_d0.m_Extents.y;
											aUStack_f0[1].z = UStack_d0.m_Extents.z;
											if ((uint)*(float *)&pUVar12.Length <= (uint)fVar39) goto LAB_02a9a6d4;
											pUVar12[(int)fVar39].m_Extents.y = UStack_d0.m_Extents.y;
											pUVar12[(int)fVar39].m_Extents.z = UStack_d0.m_Extents.z;
											*(undefined8 *)&pUVar12[(int)fVar39].m_Center.z = UStack_d0._8_8_;
											pUVar12[(int)fVar39].m_Center.x = UStack_d0.m_Center.x;
											pUVar12[(int)fVar39].m_Center.y = UStack_d0.m_Center.y;
											pUVar12 = *ppUVar35;
											if (pUVar12 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar12.Length <= (uint)fVar39) goto LAB_02a9a6d4;
											pUVar11 = *ppUVar29;
											pos = pUVar12[(int)fVar39].m_Center;
											fVar43 = pUVar12[(int)fVar39].m_Extents.x;
											fVar40 = pUVar12[(int)fVar39].m_Extents.y;
											fVar42 = pUVar12[(int)fVar39].m_Extents.z;
											if ((System_Math_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UStack_d0.m_Center.x = 0.0;
											UStack_d0.m_Center.y = 0.0;
											UStack_d0.m_Center.z = 0.0;
											UStack_d0.m_Extents.x = 0.0;
											UnityEngine_BoundingSphere.ctor(&UStack_d0,pos, SQRT(fVar43 * fVar43 + fVar40 * fVar40 + fVar42 * fVar42));
											if (pUVar11 == null) goto LAB_02a9a6d0;
											if ((uint)*(float *)&pUVar11.Length <= (uint)fVar39) goto LAB_02a9a6d4;
											fVar42 = (float)((int)fVar39 + 1);
											*(undefined8 *)&pUVar11[(int)fVar39].position.z = UStack_d0._8_8_;
											pUVar11[(int)fVar39].position.x = UStack_d0.m_Center.x;
											pUVar11[(int)fVar39].position.y = UStack_d0.m_Center.y;
											fVar39 = fVar42;
										} while (fVar41 != fVar42);
									}
									method_00 = Wardraft_Rendering_FogCull_TypeInfo;
									if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									fVar39 = Wardraft_Rendering_FogCull.Distance(method_00);
									if (0.0 < fVar39) {
										fVar39 = fVar39 + 4.0;
										fVar42 = fVar39;
										if (fVar39 <= 52.0) {
											fVar42 = 52.0;
										}
										this.smallDistance = fVar39;
										this.interiorDistance = fVar42;
									}
									pSVar5 =  func_0x02600c80(System_Collections_Generic_List<Renderer>_TypeInfo);
									System_Collections_Generic_List<object>.ctor(pSVar5, Method_System_Collections_Generic_List<Renderer>__ctor__);
									pSVar13 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
									System_Collections_Generic_List<int>.ctor(pSVar13, Method_System_Collections_Generic_List<int>__ctor__);
									pMVar14 = extraout_x0;
									if (0 < (int)fVar41) {
										if (__this_01 == null) goto LAB_02a9a6d0;
										uVar21 = 0;
										do {
											iVar20 = (int)uVar21;
											bVar3 = System_Collections_Generic_List<bool>.get_Item(__this_01,iVar20,  Method_System_Collections_Generic_List<bool>_get_Item__);
											pMVar2 = Method_System_Collections_Generic_List<Renderer>_Add__;
											pMVar14 = (ulong)bVar3;
											if (bVar3) {
												pUVar9 = *ppUVar34;
												if (pUVar9 == null) goto LAB_02a9a6d0;
												if ((uint)pUVar9.Length <= uVar21) goto LAB_02a9a6d4;
												if (pSVar5 == null) goto LAB_02a9a6d0;
												pUVar38 = pUVar9[uVar21];
												pSVar8 = pSVar5._items;
												pSVar5._version = pSVar5._version + 1;
												if (pSVar8 == null) goto LAB_02a9a6d0;
												uVar4 = pSVar5._size;
												if (uVar4 < (uint)pSVar8.Length) {
													pSVar5._size = uVar4 + 1;
													pSVar8[(int)uVar4] = pUVar38;
													pMVar14 = func_0x026009b8();
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar5,pUVar38, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													pMVar14 = extraout_x0_00;
												}
												pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
												if (pSVar13 == null) goto LAB_02a9a6d0;
												pSVar25 = pSVar13._items;
												pSVar13._version = pSVar13._version + 1;
												if (pSVar25 == null) goto LAB_02a9a6d0;
												uVar4 = pSVar13._size;
												if (uVar4 < (uint)pSVar25.Length) {
													pSVar13._size = uVar4 + 1;
													pSVar25[(int)uVar4] = iVar20;
												}
												else {
													System_Collections_Generic_List<int>.AddWithResize(pSVar13,iVar20, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													pMVar14 = extraout_x0_01;
												}
											}
											uVar21 = uVar21 + 1;
										} while (uVar28 != uVar21);
									}
									bVar3 = Wardraft_Rendering_FarDetailCuller.Legacy(pMVar14);
									if (bVar3) {
										if (pSVar5 == null) goto LAB_02a9a6d0;
										pSVar25 = func_0x02600adc(int___TypeInfo,pSVar5._size);
									}
									else {
										if (this.map == null) goto LAB_02a9a6d0;
										__this_04 = this.cover;
										pUVar7 = UnityEngine_Component.get_transform(this.map);
										if (__this_04 == null) goto LAB_02a9a6d0;
										pSVar25 = Wardraft_Rendering_InteriorCover.Build(__this_04,pUVar7, pSVar5,in_x3);
									}
									pSVar15 = func_0x02600adc(int___TypeInfo,fVar41);
									ppSVar31 = &this.coverSet;
									*ppSVar31 = pSVar15;
									func_0x026009b8(ppSVar31,pSVar15);
									if (0 < (int)fVar41) {
										pSVar15 = *ppSVar31;
										if (pSVar15 == null) goto LAB_02a9a6d0;
										uVar1 = pSVar15.Length;
										uVar21 = 0;
										do {
											if ((uint)uVar1 <= uVar21) goto LAB_02a9a6d4;
											pSVar15[uVar21] = -1;
											uVar21 = uVar21 + 1;
										} while (uVar28 != uVar21);
									}
									if (pSVar13 != null) {
										if (0 < pSVar13._size) {
											uVar21 = 0;
											do {
												pSVar15 = *ppSVar31;
												uVar4 = System_Collections_Generic_List<int>.get_Item(pSVar13,(int)uVar21,  Method_System_Collections_Generic_List<int>_get_Item__);
												bVar3 = Wardraft_Rendering_FarDetailCuller.Legacy((ulong)uVar4);
												if (bVar3) {
													iVar20 = -1;
												}
												else {
													if (pSVar25 == null) goto LAB_02a9a6d0;
													if ((uint)pSVar25.Length <= uVar21) goto LAB_02a9a6d4;
													iVar20 = pSVar25[uVar21];
												}
												if (pSVar15 == null) goto LAB_02a9a6d0;
												if ((uint)pSVar15.Length <= uVar4) goto LAB_02a9a6d4;
												pSVar15[(int)uVar4] = iVar20;
												uVar21 = uVar21 + 1;
											} while ((long)uVar21 < (long)pSVar13._size);
										}
										pSVar24 = func_0x02600adc(bool___TypeInfo,fVar41);
										this.coverHid = pSVar24;
										func_0x026009b8();
										pSVar13 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
										System_Collections_Generic_List<int>.ctor(pSVar13, Method_System_Collections_Generic_List<int>__ctor__);
										if (0 < (int)fVar41) {
											uVar21 = 0;
											do {
												pMVar14 = Method_System_Collections_Generic_List<int>_Add__;
												pSVar25 = *ppSVar31;
												if (pSVar25 == null) goto LAB_02a9a6d0;
												if ((uint)pSVar25.Length <= uVar21) goto LAB_02a9a6d4;
												if (-1 < pSVar25[uVar21]) {
													if (pSVar13 == null) goto LAB_02a9a6d0;
													pSVar25 = pSVar13._items;
													pSVar13._version = pSVar13._version + 1;
													if (pSVar25 == null) goto LAB_02a9a6d0;
													uVar4 = pSVar13._size;
													if (uVar4 < (uint)pSVar25.Length) {
														pSVar13._size = uVar4 + 1;
														pSVar25[(int)uVar4] = (int)uVar21;
													}
													else {
														System_Collections_Generic_List<int>.AddWithResize(pSVar13,(int)uVar21, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
													}
												}
												uVar21 = uVar21 + 1;
											} while (uVar28 != uVar21);
										}
										if (pSVar13 != null) {
											pSVar25 = System_Collections_Generic_List<int>.ToArray(pSVar13, Method_System_Collections_Generic_List<int>_ToArray__);
											ppSVar31 = &this.coverList;
											*ppSVar31 = pSVar25;
											func_0x026009b8(ppSVar31,pSVar25);
											this.coverCursor = 0;
											if (*ppSVar31 != null) {
												iVar20 = (int)(*ppSVar31).Length;
												pSVar25 = func_0x02600adc(int___TypeInfo,fVar41);
												this.bandOf = pSVar25;
												func_0x026009b8();
												pSVar24 = func_0x02600adc(bool___TypeInfo,uVar28);
												this.byCover = pSVar24;
												func_0x026009b8(&this.byCover,pSVar24);
												this._CoverHidden_k__BackingField = 0;
												__this_02 =  func_0x02600c80(System_Collections_Generic_List<float>_TypeInfo);
												System_Collections_Generic_List<float>.ctor(__this_02,  Method_System_Collections_Generic_List<float>__ctor__);
												pMVar14 = Method_System_Collections_Generic_List<float>_Add__;
												if (__this_02 != null) {
													fVar39 = this.smallDistance;
													iVar37 = __this_02._version;
													pSVar26 = __this_02._items;
													__this_02._version = iVar37 + 1;
													if (pSVar26 != null) {
														uVar4 = __this_02._size;
														if (uVar4 < (uint)pSVar26.Length) {
															uVar33 = uVar4 + 1;
															__this_02._size = uVar33;
															pSVar26[(int)uVar4] = fVar39;
															fVar39 = this.interiorDistance;
															__this_02._version = iVar37 + 2;
														}
														else {
															System_Collections_Generic_List<float>.AddWithResize(__this_02,fVar39, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
															pMVar14 = Method_System_Collections_Generic_List<float>_Add__;
															uVar33 = __this_02._size;
															pSVar26 = __this_02._items;
															fVar39 = this.interiorDistance;
															__this_02._version = __this_02._version + 1;
															if (pSVar26 == null) goto LAB_02a9a6d0;
														}
														if (uVar33 < (uint)pSVar26.Length) {
															__this_02._size = uVar33 + 1;
															pSVar26[(int)uVar33] = fVar39;
														}
														else {
															System_Collections_Generic_List<float>.AddWithResize(__this_02,fVar39, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
														}
														pMVar14 = Method_System_Collections_Generic_List<float>_Add__;
														if (0 < iVar20) {
															pSVar26 = __this_02._items;
															__this_02._version = __this_02._version + 1;
															if (pSVar26 == null) goto LAB_02a9a6d0;
															uVar4 = __this_02._size;
															if (uVar4 < (uint)pSVar26.Length) {
																__this_02._size = uVar4 + 1;
																pSVar26[(int)uVar4] = 52.0;
															}
															else {
																System_Collections_Generic_List<float>.AddWithResize(__this_02,52.0, *(MethodInfo_359477C **) (*(long *)(*(long *)(pMVar14 + 0x20) + 0xc0) + 0x70));
															}
														}
														System_Collections_Generic_List<float>.Sort(__this_02,  Method_System_Collections_Generic_List<float>_Sort__);
														iVar37 = __this_02._size;
														if (0 < iVar37 + -1) {
															do {
																index = iVar37 + -1;
																fVar39 = System_Collections_Generic_List<float>.get_Item(__this_02,index,  Method_System_Collections_Generic_List<float>_get_Item__);
																fVar42 = System_Collections_Generic_List<float>.get_Item(__this_02,iVar37 + -2,  Method_System_Collections_Generic_List<float>_get_Item__);
																if (ABS(fVar39 - fVar42) < 0.01) {
																	System_Collections_Generic_List<float>.RemoveAt(__this_02,index,  Method_System_Collections_Generic_List<float>_RemoveAt__);
																}
																iVar37 = index;
															} while (1 < index);
														}
														pSVar26 = System_Collections_Generic_List<float>.ToArray(__this_02,  Method_System_Collections_Generic_List<float>_ToArray__);
														this.dists = pSVar26;
														func_0x026009b8();
														pUVar16 =  func_0x02600c80(UnityEngine_CullingGroup_TypeInfo);
														UnityEngine_CullingGroup.ctor(pUVar16);
														ppUVar32 = &this.group;
														*ppUVar32 = pUVar16;
														func_0x026009b8(ppUVar32,pUVar16);
														if (*ppUVar32 != null) {
															UnityEngine_CullingGroup.SetBoundingSpheres(*ppUVar32,*ppUVar29);
															if (*ppUVar32 != null) {
																UnityEngine_CullingGroup.SetBoundingSphereCount(*ppUVar32,(int)fVar41);
																if (*ppUVar32 != null) {
																	UnityEngine_CullingGroup.SetBoundingDistances(*ppUVar32,this.dists);
																	pUVar17 = UnityEngine_Camera.get_main();
																	ppUVar30 = &this.cam;
																	*ppUVar30 = pUVar17;
																	func_0x026009b8(ppUVar30,pUVar17);
																	pUVar17 = *ppUVar30;
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	bVar3 = UnityEngine_Object.op_Inequality(pUVar17, 0x0);
																	if (bVar3) {
																		if (*ppUVar32 == null) goto LAB_02a9a6d0;
																		UnityEngine_CullingGroup.set_targetCamera(*ppUVar32,*ppUVar30);
																		if (*ppUVar30 == null) goto LAB_02a9a6d0;
																		pUVar16 = *ppUVar32;
																		pUVar7 = UnityEngine_Component.get_transform(*ppUVar30);
																		if (pUVar16 == null) goto LAB_02a9a6d0;
																		UnityEngine_CullingGroup.SetDistanceReferencePoint(pUVar16,pUVar7);
																	}
																	pUVar16 = this.group;
																	__this_03 =  func_0x02600c80(UnityEngine_CullingGroup_StateChanged_TypeInfo);
																	UnityEngine_CullingGroup_StateChanged.ctor(__this_03,this, (longlong) Method_Wardraft_Rendering_FarDetailCuller_OnState__);
																	if (pUVar16 != null) {
																		UnityEngine_CullingGroup.set_onStateChanged(pUVar16,__this_03);
																		pSVar8 =  func_0x02600adc(object___TypeInfo,7);
																		UStack_b0.m_Center.x = fVar41;
																		pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_b0);
																		if (pSVar8 != null) {
																			if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj).klass)._1). element_class), lVar6 == 0))
																			{
		LAB_02a9a6d8:
																				uVar19 = func_0x02600cac();
																				FUN_02600b5c(uVar19,0);
																			}
																			if ((int)pSVar8.Length != 0) {
																				pSVar8[0] = pIVar18;
																				func_0x026009b8(pSVar8.m_Items,pIVar18);
																				UStack_d0.m_Center.x = this.smallRadius;
																				pIVar18 =  func_0x02600b74(float_TypeInfo,&UStack_d0);
																				if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																				if (1 < (uint)pSVar8.Length) {
																					pSVar8[1] = pIVar18;
																					func_0x026009b8(pSVar8.m_Items + 1,pIVar18);
																					fStack_f4 = this.smallDistance;
																					pIVar18 =  func_0x02600b74(float_TypeInfo,&fStack_f4);
																					if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj).klass). _1).element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																					if (2 < (uint)pSVar8.Length) {
																						pSVar8[2] = pIVar18;
																						func_0x026009b8(pSVar8.m_Items + 2,pIVar18);
																						fStack_f8 = this.interiorDistance;
																						pIVar18 =  func_0x02600b74(float_TypeInfo,&fStack_f8);
																						if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj).klass) ._1).element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																						if (3 < (uint)pSVar8.Length) {
																							pSVar8[3] = pIVar18;
																							func_0x026009b8(pSVar8.m_Items + 3,pIVar18);
																							iStack_fc = iVar20;
																							pIVar18 =  func_0x02600b74(int_TypeInfo,&iStack_fc);
																							if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj). klass)._1). element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																							if (4 < (uint)pSVar8.Length) {
																								pSVar8[4] = pIVar18;
																								func_0x026009b8(pSVar8.m_Items + 4,pIVar18);
																								if (this.cover == null) goto LAB_02a9a6d0;
																								iStack_100 = Wardraft_Rendering_InteriorCover.get_SetCount(this.cover,method_01);
																								pIVar18 =  func_0x02600b74(int_TypeInfo,&iStack_100);
																								if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj). klass)._1). element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																								if (5 < (uint)pSVar8.Length) {
																									pSVar8[5] = pIVar18;
																									func_0x026009b8(pSVar8.m_Items + 5,pIVar18);
																									uStack_104 = 0x42500000;
																									pIVar18 =  func_0x02600b74(float_TypeInfo,&uStack_104);
																									if ((pIVar18 != null) && (lVar6 = func_0x02600b70(pIVar18,(((pSVar8.obj). klass)._1). element_class), lVar6 == 0)) goto LAB_02a9a6d8;
																									if (6 < (uint)pSVar8.Length) {
																										pSVar8[6] = pIVar18;
																										func_0x026009b8(pSVar8.m_Items + 6,pIVar18);
																										pSVar36 = System_String.Format("[Perf] Far detail culling: {0} renderers (small props < {1} m hidden past {2} m, interiors past {3} m; {4} interior renderers in {5} buildings also hidden past {6} m while their walls cover them; the scope sees everything).",pSVar8);
																										if ((UnityEngine_Debug_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																										}
																										UnityEngine_Debug.Log(pSVar36);
																										return;
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																			goto LAB_02a9a6d4;
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
							goto LAB_02a9a6d0;
						}
					}
				}
		LAB_02a9a6d4:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02a9a6d0:
		ThrowNullReferenceException();
	}

	public static bool get_Frozen()
	{
		return Wardraft_Rendering_FarDetailCuller.frozen;
	}

	public static void set_Frozen(bool value)
	{
		bool bVar1;
		int band;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Rendering_FarDetailCuller_StaticFields *pWVar2;
		UnityEngine_Renderer_array *pUVar3;
		Wardraft_Rendering_FarDetailCuller_o *pWVar4;
		int index;

		pWVar2 = Wardraft_Rendering_FarDetailCuller_TypeInfo.static_fields;
		if ((pWVar2.frozen != value) && (pWVar2.frozen = value, !value)) {
			pWVar4 = pWVar2.instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
			if (bVar1) {
				pWVar4 = Wardraft_Rendering_FarDetailCuller.instance;
				if (pWVar4.group == null) {
					return;
				}
				pUVar3 = pWVar4.renderers;
				if (pUVar3 != null) {
					index = 0;
					do {
						if ((int)pUVar3.Length <= index) {
							return;
						}
						if (pWVar4.group == null) break;
						band = UnityEngine_CullingGroup.GetDistance(pWVar4.group,index);
						Wardraft_Rendering_FarDetailCuller.Apply(pWVar4,index,band,in_x3);
						pUVar3 = pWVar4.renderers;
						index = index + 1;
					} while (pUVar3 != null);
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Resync()
	{
		int band;
		MethodInfo *in_x3;
		UnityEngine_Renderer_array *pUVar1;
		int index;

		if (this.group == null) {
			return;
		}
		pUVar1 = this.renderers;
		if (pUVar1 != null) {
			index = 0;
			do {
				if ((int)pUVar1.Length <= index) {
					return;
				}
				if (this.group == null) break;
				band = UnityEngine_CullingGroup.GetDistance(this.group,index);
				Wardraft_Rendering_FarDetailCuller.Apply(this,index,band,in_x3);
				pUVar1 = this.renderers;
				index = index + 1;
			} while (pUVar1 != null);
		}
		ThrowNullReferenceException();
	}

	private static bool Legacy()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_AndroidJavaObject_o *this;
		UnityEngine_AndroidJavaObject_o *__this_00;
		UnityEngine_AndroidJavaObject_o *__this_01;
		System_Object_array *args;
		System_String_o *pSVar6;
		VirtualInvokeData *pVVar7;
		undefined8 uVar8;
		System_String_o *pSVar9;
		Wardraft_Rendering_FogCull_StaticFields *pWVar10;
		long lVar11;
		UnityEngine_AndroidJavaObject_c *pUVar12;
		ulong uVar13;
		int *piVar14;

		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Rendering_FogCull_TypeInfo.static_fields;
		if (pWVar10.legacy < 0) {
			if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar10 = Wardraft_Rendering_FogCull_TypeInfo.static_fields;
			}
			pWVar10.legacy = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Debug.get_isDebugBuild();
			if (bVar5) {
				this =  func_0x02600c80(UnityEngine_AndroidJavaClass_TypeInfo);
				UnityEngine_AndroidJavaClass.ctor(this,"com.unity3d.player.UnityPlayer");
				__this_00 =  UnityEngine_AndroidJavaObject.GetStatic<object>(this,"currentActivity",  Method_UnityEngine_AndroidJavaObject_GetStatic<AndroidJavaObject>__);
				pMVar4 = Method_System_Array_Empty<object>__;
				lVar11 = *(long *)(Method_System_Array_Empty<object>__ + 0x38);
				if (lVar11 == 0) {
					func_0x025e3510(Method_System_Array_Empty<object>__);
					lVar11 = *(long *)(pMVar4 + 0x38);
				}
				lVar11 = *(long *)(lVar11 + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				if (*(int *)(lVar11 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar11 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				__this_01 =  UnityEngine_AndroidJavaObject.Call<object>(__this_00,"getIntent", **(undefined8 **)(lVar11 + 0xb8),  Method_UnityEngine_AndroidJavaObject_Call<AndroidJavaObject>__);
				args = func_0x02600adc(object___TypeInfo,1);
				if ("wd_popin" == null) {
					pSVar9 = 0x0;
				}
				else {
					lVar11 = func_0x02600b70("wd_popin",(((args.obj).klass)._1).element_class);
					pSVar9 = "wd_popin";
					if (lVar11 == 0) {
						uVar8 = func_0x02600cac();
						FUN_02600b5c(uVar8,0);
					}
				}
				args[0] = pSVar9;
				func_0x026009b8();
				pSVar6 =  UnityEngine_AndroidJavaObject.Call<object>(__this_01,"getStringExtra",args, Method_UnityEngine_AndroidJavaObject_Call<string>__);
				pSVar9 = "";
				if (pSVar6 != null) {
					pSVar9 = pSVar6;
				}
				bVar5 = System_String.op_Equality(pSVar9,"old");
				if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Rendering_FogCull.legacy = (uint)bVar5;
				pUVar12 = __this_01.klass;
				uVar1._0_1_ = (pUVar12._2).rank;
				uVar1._1_1_ = (pUVar12._2).minimumAlignment;
				uVar13 = (ulong)uVar1;
				if (uVar13 != 0) {
					piVar14 = &((pUVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
							goto LAB_02a9c100;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_01,System_IDisposable_TypeInfo,0);
		LAB_02a9c100:
				(*pVVar7.methodPtr)(__this_01,pVVar7.method);
				if (__this_00 != null) {
					pUVar12 = __this_00.klass;
					uVar2._0_1_ = (pUVar12._2).rank;
					uVar2._1_1_ = (pUVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar2;
					if (uVar13 != 0) {
						piVar14 = &((pUVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
								goto LAB_02a9c188;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar7 = (VirtualInvokeData *)func_0x025e35b8(__this_00,System_IDisposable_TypeInfo,0);
		LAB_02a9c188:
					(*pVVar7.methodPtr)(__this_00,pVVar7.method);
				}
				if (this != null) {
					pUVar12 = this.klass;
					uVar3._0_1_ = (pUVar12._2).rank;
					uVar3._1_1_ = (pUVar12._2).minimumAlignment;
					uVar13 = (ulong)uVar3;
					if (uVar13 != 0) {
						piVar14 = &((pUVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_IDisposable_TypeInfo) {
								pVVar7 = &(pUVar12.vtable)._0_Equals + *piVar14;
								goto LAB_02a9c210;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					pVVar7 = (VirtualInvokeData *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02a9c210:
					(*pVVar7.methodPtr)(this,pVVar7.method);
				}
			}
			if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Rendering_FogCull.legacy == 1) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[FogCull] LEGACY cull distances (wd_popin old)");
			}
		}
		if ((Wardraft_Rendering_FogCull_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Rendering_FogCull.legacy == 1;
	}

	[CompilerGenerated]
	public int get_CoverHidden()
	{
		return this._CoverHidden_k__BackingField;
	}

	[CompilerGenerated]
	private void set_CoverHidden(int value)
	{
		this._CoverHidden_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_JumpPasses()
	{
		return this._JumpPasses_k__BackingField;
	}

	[CompilerGenerated]
	private void set_JumpPasses(int value)
	{
		this._JumpPasses_k__BackingField = value;
		return;
	}

	public void SnapshotFrameEnd()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Il2CppClass *pIVar4;
		Il2CppObject *pIVar5;
		System_Boolean_array *pSVar6;
		long lVar7;
		MethodInfo *extraout_x1;

		if (this.culled == null) {
			ThrowNullReferenceException(0,method);
		}
		pIVar5 = System_Array.Clone(this.culled);
		pIVar4 = bool___TypeInfo;
		if (pIVar5 == null) {
			this.frameEndCulled = 0x0;
		}
		else {
			pSVar6 = func_0x02600b70(pIVar5,bool___TypeInfo);
			if (pSVar6 == null) {
				ThrowInvalidCastException(pIVar5,pIVar4);
			}
			this.frameEndCulled = pSVar6;
			pIVar4 = bool___TypeInfo;
			lVar7 = func_0x02600b70(pIVar5,bool___TypeInfo);
			if (lVar7 == 0) {
				ThrowInvalidCastException(pIVar5,pIVar4);
			}
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)&this.frameEndCulled >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)&this.frameEndCulled >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	public string DiagnosePopIn()
	{
		uint uVar1;
		bool bVar2;
		System_Text_StringBuilder_o *__this_00;
		System_Object_array *args;
		System_String_o *pSVar3;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		UnityEngine_Renderer_array *pUVar7;
		System_Boolean_array *pSVar8;
		System_Byte_array *pSVar9;
		System_Int32_array *pSVar10;
		UnityEngine_BoundingSphere_array *pUVar11;
		UnityEngine_Object_o *x;
		int iVar12;
		ulong uVar13;
		long lVar14;
		undefined4 uStack_7c;
		undefined1 auStack_78 [4];
		int iStack_74;
		int iStack_70;
		int iStack_6c;
		int iStack_68;
		byte abStack_64 [4];

		if ((this.frameEndCulled == null) || (this.jumpBand == null)) {
			return "no snapshot";
		}
		__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(__this_00);
		pUVar7 = this.renderers;
		if (pUVar7 != null) {
			uVar13 = 0;
			iVar12 = 0;
			lVar14 = 0x2c;
			do {
				uVar1 = (uint)pUVar7.Length;
				if ((long)(int)uVar1 <= (long)uVar13) {
		LAB_02a9cc4c:
					iStack_68 = iVar12;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
					pSVar3 = System_String.Format("{0} hidden at the end of the jump frame, shown now:{1}",pIVar5,__this_00);
					return pSVar3;
				}
				if (this.frameEndCulled == null) break;
				if ((long)(int)this.frameEndCulled.Length <= (long)uVar13) goto LAB_02a9cc4c;
				if (uVar1 <= uVar13) goto LAB_02a9cc9c;
				x = pUVar7[uVar13];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					pSVar8 = this.frameEndCulled;
					if (pSVar8 == null) break;
					if ((uint)pSVar8.Length <= uVar13) goto LAB_02a9cc9c;
					if (pSVar8[uVar13] != false) {
						pSVar8 = this.culled;
						if (pSVar8 == null) break;
						if ((uint)pSVar8.Length <= uVar13) goto LAB_02a9cc9c;
						if ((pSVar8[uVar13] == false) && (iVar12 = iVar12 + 1, iVar12 < 7)) {
							args = func_0x02600adc(object___TypeInfo,8);
							pUVar7 = this.renderers;
							if (pUVar7 == null) break;
							if ((uint)pUVar7.Length <= uVar13) goto LAB_02a9cc9c;
							if ((pUVar7[uVar13] == null) || (pSVar3 = UnityEngine_Object.get_name(pUVar7[uVar13]), args == null)) break;
							if ((pSVar3 != null) && (lVar4 = func_0x02600b70(pSVar3,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_02a9cca0:
								uVar6 = func_0x02600cac();
								FUN_02600b5c(uVar6,0);
							}
							if ((int)args.Length == 0) {
		LAB_02a9cc9c:
								ThrowIndexOutOfRangeException();
							}
							args[0] = pSVar3;
							func_0x026009b8(args.m_Items,pSVar3);
							pSVar9 = this.kind;
							if (pSVar9 == null) break;
							if ((uint)pSVar9.Length <= uVar13) goto LAB_02a9cc9c;
							abStack_64[0] = pSVar9[uVar13];
							pIVar5 = func_0x02600b74(byte_TypeInfo,abStack_64);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 2) goto LAB_02a9cc9c;
							args[1] = pIVar5;
							func_0x026009b8(args.m_Items + 1,pIVar5);
							pSVar10 = this.jumpBand;
							if (pSVar10 == null) break;
							if ((uint)pSVar10.Length <= uVar13) goto LAB_02a9cc9c;
							iStack_68 = pSVar10[uVar13];
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_68);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 3) goto LAB_02a9cc9c;
							args[2] = pIVar5;
							func_0x026009b8(args.m_Items + 2,pIVar5);
							pSVar10 = this.frameEndBand;
							if (pSVar10 == null) break;
							if ((uint)pSVar10.Length <= uVar13) goto LAB_02a9cc9c;
							iStack_6c = pSVar10[uVar13];
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_6c);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 4) goto LAB_02a9cc9c;
							args[3] = pIVar5;
							func_0x026009b8(args.m_Items + 3,pIVar5);
							pSVar10 = this.bandOf;
							if (pSVar10 == null) break;
							if ((uint)pSVar10.Length <= uVar13) goto LAB_02a9cc9c;
							iStack_70 = pSVar10[uVar13];
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_70);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 5) goto LAB_02a9cc9c;
							args[4] = pIVar5;
							func_0x026009b8(args.m_Items + 4,pIVar5);
							pSVar10 = this.coverSet;
							if (pSVar10 == null) break;
							if ((uint)pSVar10.Length <= uVar13) goto LAB_02a9cc9c;
							iStack_74 = pSVar10[uVar13];
							pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_74);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 6) goto LAB_02a9cc9c;
							args[5] = pIVar5;
							func_0x026009b8(args.m_Items + 5,pIVar5);
							pSVar8 = this.coverHid;
							if (pSVar8 == null) break;
							if ((uint)pSVar8.Length <= uVar13) goto LAB_02a9cc9c;
							auStack_78[0] = pSVar8[uVar13];
							pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_78);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 7) goto LAB_02a9cc9c;
							args[6] = pIVar5;
							func_0x026009b8(args.m_Items + 6,pIVar5);
							pUVar11 = this.spheres;
							if (pUVar11 == null) break;
							if ((uint)pUVar11.Length <= uVar13) goto LAB_02a9cc9c;
							uStack_7c = *(undefined4 *) ((long)&(((pUVar11.m_Items + -2)).obj).klass + lVar14);
							pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_7c);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_02a9cca0;
							if ((uint)args.Length < 8) goto LAB_02a9cc9c;
							args[7] = pIVar5;
							func_0x026009b8(args.m_Items + 7,pIVar5);
							pSVar3 = System_String.Format(" [{0} kind {1} jumpBand {2} frameEndBand {3} nowBand {4} coverSet {5} coverHidNow {6} r {7:F1}]",args);
							if (__this_00 == null) break;
							System_Text_StringBuilder.Append(__this_00,pSVar3);
						}
					}
				}
				pUVar7 = this.renderers;
				uVar13 = uVar13 + 1;
				lVar14 = lVar14 + 0x10;
			} while (pUVar7 != null);
		}
		ThrowNullReferenceException();
	}

	public string DiagnoseJump(Vector3 eye)
	{
		float fVar1;
		bool bVar2;
		int iVar3;
		uint uVar4;
		System_Text_StringBuilder_o *__this_00;
		System_Object_array *pSVar5;
		System_String_o *pSVar6;
		long lVar7;
		Il2CppObject *pIVar8;
		undefined8 uVar9;
		MethodInfo *in_x3;
		UnityEngine_Renderer_array *pUVar10;
		UnityEngine_BoundingSphere_array *pUVar11;
		System_Int32_array *pSVar12;
		System_Int32_array *pSVar13;
		UnityEngine_Bounds_array *pUVar14;
		System_Single_array *pSVar15;
		System_Boolean_array *pSVar16;
		System_Byte_array *pSVar17;
		ulong uVar18;
		UnityEngine_Object_o *x;
		ulong uVar19;
		float fVar20;
		int iVar21;
		int iVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		undefined1 auStack_f8 [4];
		int iStack_f4;
		undefined1 auStack_f0 [4];
		undefined1 auStack_ec [4];
		float fStack_e8;
		int iStack_e4;
		UnityEngine_Bounds_o UStack_e0;
		UnityEngine_Vector3_o aUStack_c0 [2];

		iVar3 = System_Array.IndexOf<float>(this.dists,52.0,Method_System_Array_IndexOf<float>__);
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00);
		pUVar10 = this.renderers;
		if (pUVar10 != null) {
			uVar19 = 0;
			fVar23 = 0.0;
			fVar20 = 0.0;
			iVar21 = 0;
			iVar22 = 0;
			do {
				uVar4 = (uint)pUVar10.Length;
				if ((long)(int)uVar4 <= (long)uVar19) {
					pSVar5 = func_0x02600adc(object___TypeInfo,5);
					aUStack_c0[0].x = fVar23;
					pIVar8 = func_0x02600b74(int_TypeInfo,aUStack_c0);
					if (pSVar5 != null) {
						if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02a9d658:
							uVar9 = func_0x02600cac();
							FUN_02600b5c(uVar9,0);
						}
						if ((int)pSVar5.Length != 0) {
							pSVar5[0] = pIVar8;
							func_0x026009b8(pSVar5.m_Items,pIVar8);
							iStack_e4 = iVar22;
							pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_e4);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if (1 < (uint)pSVar5.Length) {
								pSVar5[1] = pIVar8;
								func_0x026009b8(pSVar5.m_Items + 1,pIVar8);
								fStack_e8 = fVar20;
								pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_e8);
								if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
								if (2 < (uint)pSVar5.Length) {
									pSVar5[2] = pIVar8;
									func_0x026009b8(pSVar5.m_Items + 2,pIVar8);
									iStack_f4 = iVar21;
									pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_f4);
									if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
									if (3 < (uint)pSVar5.Length) {
										pSVar5[3] = pIVar8;
										func_0x026009b8(pSVar5.m_Items + 3,pIVar8);
										if ((__this_00 != null) && (lVar7 = func_0x02600b70(__this_00,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
										if (4 < (uint)pSVar5.Length) {
											pSVar5[4] = __this_00;
											func_0x026009b8(pSVar5.m_Items + 4,__this_00);
											pSVar6 = System_String.Format("bands differ {0}, cover differs {1}, jump would hide {2} shown now, show {3} hidden now:{4}",pSVar5);
											return pSVar6;
										}
									}
								}
							}
						}
		LAB_02a9d654:
						ThrowIndexOutOfRangeException();
					}
					break;
				}
				if (uVar4 <= uVar19) goto LAB_02a9d654;
				x = pUVar10[uVar19];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar2) {
					pUVar11 = this.spheres;
					if (pUVar11 == null) break;
					if ((uint)pUVar11.Length <= uVar19) goto LAB_02a9d654;
					fVar25 = pUVar11[uVar19].position.x;
					fVar24 = pUVar11[uVar19].position.y;
					fVar26 = pUVar11[uVar19].position.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar11 = this.spheres;
					if (pUVar11 == null) break;
					if ((uint)pUVar11.Length <= uVar19) goto LAB_02a9d654;
					pSVar15 = this.dists;
					if (pSVar15 == null) break;
					fVar25 = eye.x - fVar25;
					fVar24 = eye.y - fVar24;
					fVar26 = eye.z - fVar26;
					uVar4 = (uint)pSVar15.Length;
					fVar25 = (SQRT(fVar26 * fVar26 + fVar25 * fVar25 + fVar24 * fVar24) - pUVar11[uVar19].radius) + -0.1;
					if (fVar25 <= 0.0) {
						fVar25 = 0.0;
					}
					uVar18 = 0;
					if (0 < (long)((ulong)uVar4 << 0x20)) {
						do {
							if (uVar4 <= uVar18) goto LAB_02a9d654;
						} while ((pSVar15[uVar18] <= fVar25) && (uVar18 = uVar18 + 1, (long)uVar18 < (long)(int)uVar4));
					}
					pSVar12 = this.bandOf;
					if (pSVar12 == null) break;
					if ((uint)pSVar12.Length <= uVar19) goto LAB_02a9d654;
					pSVar13 = this.coverSet;
					fVar24 = (float)uVar18;
					if ((float)pSVar12[uVar19] != fVar24) {
						fVar23 = (float)((int)fVar23 + 1);
					}
					if (pSVar13 == null) break;
					if ((uint)pSVar13.Length <= uVar19) goto LAB_02a9d654;
					uVar4 = 0;
					if ((iVar3 + 1 <= (int)fVar24) && (-1 < pSVar13[uVar19])) {
						pUVar14 = this.bounds;
						if (pUVar14 == null) break;
						if ((uint)pUVar14.Length <= uVar19) goto LAB_02a9d654;
						aUStack_c0[1].y = pUVar14[uVar19].m_Extents.y;
						aUStack_c0[1].z = pUVar14[uVar19].m_Extents.z;
						aUStack_c0._8_8_ = *(undefined8 *)&pUVar14[uVar19].m_Center.z;
						aUStack_c0[0].x = pUVar14[uVar19].m_Center.x;
						aUStack_c0[0].y = pUVar14[uVar19].m_Center.y;
						if (this.cover == null) break;
						UStack_e0.m_Center._0_8_ = aUStack_c0[0]._0_8_;
						UStack_e0._8_8_ = aUStack_c0._8_8_;
						UStack_e0.m_Extents._4_8_ = aUStack_c0[1]._4_8_;
						bVar2 = Wardraft_Rendering_InteriorCover.Hidden(this.cover,pSVar13[uVar19],&UStack_e0,eye,in_x3);
						pSVar13 = this.coverSet;
						if (pSVar13 == null) break;
						uVar4 = (uint)bVar2;
					}
					if ((uint)pSVar13.Length <= uVar19) goto LAB_02a9d654;
					if (-1 < pSVar13[uVar19]) {
						pSVar16 = this.coverHid;
						if (pSVar16 == null) break;
						if ((uint)pSVar16.Length <= uVar19) goto LAB_02a9d654;
						iVar22 = (uVar4 ^ pSVar16[uVar19]) + iVar22;
					}
					pSVar17 = this.kind;
					if (pSVar17 == null) break;
					if ((uint)pSVar17.Length <= uVar19) goto LAB_02a9d654;
					lVar7 = 0x24;
					if (pSVar17[uVar19] != 0) {
						lVar7 = 0x28;
					}
					if ((int)fVar24 < 1) {
						fVar26 = 0.0;
					}
					else {
						pSVar15 = this.dists;
						if (pSVar15 == null) break;
						fVar1 = *(float *)&pSVar15.Length;
						fVar26 = fVar24;
						if ((int)fVar1 <= (int)fVar24) {
							fVar26 = fVar1;
						}
						if ((uint)fVar1 <= (int)fVar26 - 1U) goto LAB_02a9d654;
						fVar26 = pSVar15[(int)((int)fVar26 - 1U)];
					}
					if ((*(float *)((long)&this.klass + lVar7) + -0.01 <= fVar26) || ((uVar4 & (51.99 <= fVar26 && -1 < pSVar13[uVar19])) != 0)) {
						pSVar16 = this.culled;
						if (pSVar16 == null) break;
						if ((uint)pSVar16.Length <= uVar19) goto LAB_02a9d654;
						if ((pSVar16[uVar19] == false) && (fVar20 = (float)((int)fVar20 + 1), (int)fVar20 < 5)) {
							pSVar5 = func_0x02600adc(object___TypeInfo,8);
							pUVar10 = this.renderers;
							if (pUVar10 == null) break;
							if ((uint)pUVar10.Length <= uVar19) goto LAB_02a9d654;
							if ((pUVar10[uVar19] == null) || (pSVar6 = UnityEngine_Object.get_name(pUVar10[uVar19]), pSVar5 == null)) break;
							if ((pSVar6 != null) && (lVar7 = func_0x02600b70(pSVar6,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((int)pSVar5.Length == 0) goto LAB_02a9d654;
							pSVar5[0] = pSVar6;
							func_0x026009b8(pSVar5.m_Items,pSVar6);
							aUStack_c0[0].x = fVar24;
							pIVar8 = func_0x02600b74(int_TypeInfo,aUStack_c0);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 2) goto LAB_02a9d654;
							pSVar5[1] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 1,pIVar8);
							pSVar12 = this.bandOf;
							if (pSVar12 == null) break;
							if ((uint)pSVar12.Length <= uVar19) goto LAB_02a9d654;
							iStack_e4 = pSVar12[uVar19];
							pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_e4);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 3) goto LAB_02a9d654;
							pSVar5[2] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 2,pIVar8);
							fStack_e8 = fVar25;
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_e8);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 4) goto LAB_02a9d654;
							pSVar5[3] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 3,pIVar8);
							auStack_ec[0] = (undefined1)uVar4;
							pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_ec);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 5) goto LAB_02a9d654;
							pSVar5[4] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 4,pIVar8);
							pSVar16 = this.coverHid;
							if (pSVar16 == null) break;
							if ((uint)pSVar16.Length <= uVar19) goto LAB_02a9d654;
							auStack_f0[0] = pSVar16[uVar19];
							pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_f0);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 6) goto LAB_02a9d654;
							pSVar5[5] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 5,pIVar8);
							pSVar12 = this.coverSet;
							if (pSVar12 == null) break;
							if ((uint)pSVar12.Length <= uVar19) goto LAB_02a9d654;
							iStack_f4 = pSVar12[uVar19];
							pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_f4);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 7) goto LAB_02a9d654;
							pSVar5[6] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 6,pIVar8);
							pUVar10 = this.renderers;
							if (pUVar10 == null) break;
							if ((uint)pUVar10.Length <= uVar19) goto LAB_02a9d654;
							if (pUVar10[uVar19] == null) break;
							auStack_f8[0] = UnityEngine_Renderer.get_enabled(pUVar10[uVar19]);
							pIVar8 = func_0x02600b74(bool_TypeInfo,auStack_f8);
							if ((pIVar8 != null) && (lVar7 = func_0x02600b70(pIVar8,(((pSVar5.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_02a9d658;
							if ((uint)pSVar5.Length < 8) goto LAB_02a9d654;
							pSVar5[7] = pIVar8;
							func_0x026009b8(pSVar5.m_Items + 7,pIVar8);
							pSVar6 = System_String.Format(" [{0} band {1} vs {2} d {3:F1} cover {4} vs {5} set {6} enabled {7}]",pSVar5);
							if (__this_00 == null) break;
							System_Text_StringBuilder.Append(__this_00,pSVar6);
						}
					}
					else {
						pSVar16 = this.culled;
						if (pSVar16 == null) break;
						if ((uint)pSVar16.Length <= uVar19) goto LAB_02a9d654;
						iVar21 = iVar21 + (uint)pSVar16[uVar19];
					}
				}
				pUVar10 = this.renderers;
				uVar19 = uVar19 + 1;
			} while (pUVar10 != null);
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		uint uVar2;
		uint i;
		int iVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Transform_o *__this_00;
		longlong lVar6;
		longlong lVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Int32_array *pSVar8;
		UnityEngine_Renderer_array *pUVar9;
		UnityEngine_Bounds_array *pUVar10;
		System_Boolean_array *pSVar11;
		UnityEngine_Camera_o *pUVar12;
		UnityEngine_Object_o *x;
		int iVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o eye;
		UnityEngine_Bounds_o UStack_a0;
		UnityEngine_Vector3_o aUStack_80 [4];

		if (this.group != null) {
			if (Wardraft_Rendering_FarDetailCuller.frozen != false) {
				(this.lastEye).z = 0.0;
				(this.lastEye).x = NAN;
				(this.lastEye).y = 0.0;
				return;
			}
			pUVar12 = this.cam;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
			if (bVar4) {
				pUVar12 = this.cam;
			}
			else {
				pUVar12 = UnityEngine_Camera.get_main();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
			if (bVar4) {
				return;
			}
			eye = UnityEngine_Transform.get_position(__this_00);
			fVar17 = eye.z;
			fVar16 = eye.y;
			fVar18 = eye.x;
			iVar5 = System_Array.IndexOf<float>(this.dists,52.0,Method_System_Array_IndexOf<float>__);
			fVar14 = (this.lastEye).x;
			if ((uint)ABS(fVar14) < 0x7f800001) {
				fVar15 = (this.lastEye).y;
				fVar14 = fVar18 - fVar14;
				(this.lastEye).x = fVar18;
				(this.lastEye).y = fVar16;
				fVar16 = fVar16 - fVar15;
				fVar18 = fVar17 - (this.lastEye).z;
				(this.lastEye).z = fVar17;
				if (fVar14 * fVar14 + fVar16 * fVar16 + fVar18 * fVar18 <= 16.0) goto LAB_02a9dbc8;
			}
			else {
				(this.lastEye).x = fVar18;
				(this.lastEye).y = fVar16;
				(this.lastEye).z = fVar17;
			}
			if (Wardraft_Rendering_FarDetailCuller.LegacyNoJumpPass != false) {
		LAB_02a9dbc8:
				pSVar8 = this.coverList;
				if (pSVar8 != null) {
					if (pSVar8.Length == 0) {
						return;
					}
					iVar13 = 0;
					do {
						uVar1 = (uint)pSVar8.Length;
						if ((int)uVar1 <= iVar13) {
							return;
						}
						uVar2 = this.coverCursor;
						if (uVar1 <= uVar2) {
		LAB_02a9e398:
							ThrowIndexOutOfRangeException();
						}
						pUVar9 = this.renderers;
						i = pSVar8[(int)uVar2];
						iVar3 = 0;
						if (uVar1 != 0) {
							iVar3 = (int)(uVar2 + 1) / (int)uVar1;
						}
						this.coverCursor = (uVar2 + 1) - iVar3 * uVar1;
						if (pUVar9 == null) break;
						if ((uint)pUVar9.Length <= i) goto LAB_02a9e398;
						x = pUVar9[(int)i];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(x,null);
						if (!bVar4) {
							pSVar8 = this.bandOf;
							if (pSVar8 == null) break;
							if ((uint)pSVar8.Length <= i) goto LAB_02a9e398;
							if (pSVar8[(int)i] < iVar5 + 1) {
								bVar4 = false;
							}
							else {
								pSVar8 = this.coverSet;
								if (pSVar8 == null) break;
								if ((uint)pSVar8.Length <= i) goto LAB_02a9e398;
								pUVar10 = this.bounds;
								if (pUVar10 == null) break;
								if ((uint)pUVar10.Length <= i) goto LAB_02a9e398;
								aUStack_80[1].y = pUVar10[(int)i].m_Extents.y;
								aUStack_80[1].z = pUVar10[(int)i].m_Extents.z;
								aUStack_80._8_8_ = *(undefined8 *)&pUVar10[(int)i].m_Center.z;
								aUStack_80[0].x = pUVar10[(int)i].m_Center.x;
								aUStack_80[0].y = pUVar10[(int)i].m_Center.y;
								if (this.cover == null) break;
								UStack_a0.m_Center._0_8_ = aUStack_80[0]._0_8_;
								UStack_a0._8_8_ = aUStack_80._8_8_;
								UStack_a0.m_Extents._4_8_ = aUStack_80[1]._4_8_;
								bVar4 = Wardraft_Rendering_InteriorCover.Hidden(this.cover,pSVar8[(int)i],&UStack_a0,eye,in_x3);
							}
							pSVar11 = this.coverHid;
							if (pSVar11 == null) break;
							if ((uint)pSVar11.Length <= i) goto LAB_02a9e398;
							if (bVar4 != pSVar11[(int)i]) {
								pSVar11[(int)i] = bVar4;
								pSVar8 = this.bandOf;
								if (pSVar8 == null) break;
								if ((uint)pSVar8.Length <= i) goto LAB_02a9e398;
								Wardraft_Rendering_FarDetailCuller.Apply(this,i,pSVar8[(int)i],in_x3);
							}
						}
						iVar13 = iVar13 + 1;
						if (iVar13 == 800) {
							return;
						}
						pSVar8 = this.coverList;
					} while (pSVar8 != null);
				}
				ThrowNullReferenceException();
			}
			this._JumpPasses_k__BackingField = this._JumpPasses_k__BackingField + 1;
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar6 = System_Diagnostics_Stopwatch.GetTimestamp();
			Wardraft_Rendering_FarDetailCuller.JumpPass(this,eye,iVar5 + 1,method_00);
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar7 = System_Diagnostics_Stopwatch.GetTimestamp();
			this._LastJumpMs_k__BackingField = ((double)(lVar7 - lVar6) * 1000.0) / (double)System_Diagnostics_Stopwatch.Frequency;
		}
		return;
	}

	[CompilerGenerated]
	public double get_LastJumpMs()
	{
		return this._LastJumpMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LastJumpMs(double value)
	{
		this._LastJumpMs_k__BackingField = value;
		return;
	}

	private void JumpPass(Vector3 eye, int coverBand)
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		bool bVar4;
		Il2CppObject *pIVar5;
		MethodInfo *in_x3;
		UnityEngine_Renderer_array *pUVar6;
		UnityEngine_BoundingSphere_array *pUVar7;
		ulong uVar8;
		System_Int32_array *pSVar9;
		UnityEngine_Bounds_array *pUVar10;
		System_Single_array *pSVar11;
		System_Boolean_array *pSVar12;
		Il2CppClass *pIVar13;
		UnityEngine_Object_o *pUVar14;
		long lVar15;
		ulong uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Bounds_o UStack_e0;
		UnityEngine_Vector3_o aUStack_c0 [2];

		pUVar6 = this.renderers;
		if (pUVar6 != null) {
			uVar16 = 0;
			do {
				uVar2 = (uint)pUVar6.Length;
				if ((long)(int)uVar2 <= (long)uVar16) {
					pSVar9 = this.coverList;
					if (pSVar9 != null) {
						lVar15 = 0;
						goto LAB_02a9df44;
					}
					break;
				}
				if (uVar2 <= uVar16) goto LAB_02a9e180;
				pUVar14 = pUVar6[uVar16];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pUVar14,null);
				if (!bVar4) {
					pUVar7 = this.spheres;
					if (pUVar7 == null) break;
					if ((uint)pUVar7.Length <= uVar16) goto LAB_02a9e180;
					fVar19 = pUVar7[uVar16].position.x;
					fVar18 = pUVar7[uVar16].position.y;
					fVar17 = pUVar7[uVar16].position.z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar7 = this.spheres;
					if (pUVar7 == null) break;
					if ((uint)pUVar7.Length <= uVar16) goto LAB_02a9e180;
					pSVar11 = this.dists;
					if (pSVar11 == null) break;
					uVar2 = (uint)pSVar11.Length;
					if ((long)((ulong)uVar2 << 0x20) < 1) {
						uVar8 = 0;
					}
					else {
						fVar19 = eye.x - fVar19;
						fVar18 = eye.y - fVar18;
						fVar17 = eye.z - fVar17;
						fVar19 = (SQRT(fVar17 * fVar17 + fVar19 * fVar19 + fVar18 * fVar18) - pUVar7[uVar16].radius) + -0.1;
						uVar8 = 0;
						if (fVar19 <= 0.0) {
							fVar19 = 0.0;
						}
						do {
							if (uVar2 <= uVar8) goto LAB_02a9e180;
						} while ((pSVar11[uVar8] <= fVar19) && (uVar8 = uVar8 + 1, (long)uVar8 < (long)(int)uVar2));
					}
					pSVar9 = this.bandOf;
					if (pSVar9 == null) break;
					if ((uint)pSVar9.Length <= uVar16) goto LAB_02a9e180;
					pSVar9[uVar16] = (int)uVar8;
				}
				pUVar6 = this.renderers;
				uVar16 = uVar16 + 1;
			} while (pUVar6 != null);
		}
		goto LAB_02a9e0b8;
		while( true ) {
			if (uVar2 <= (uint)lVar15) goto LAB_02a9e180;
			pUVar6 = this.renderers;
			if (pUVar6 == null) break;
			uVar2 = pSVar9[lVar15];
			if ((uint)pUVar6.Length <= uVar2) goto LAB_02a9e180;
			pUVar14 = pUVar6[(int)uVar2];
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar14,null);
			if (!bVar4) {
				pSVar9 = this.bandOf;
				if (pSVar9 == null) break;
				if ((uint)pSVar9.Length <= uVar2) goto LAB_02a9e180;
				pSVar12 = this.coverHid;
				if (pSVar9[(int)uVar2] < coverBand) {
					bVar4 = false;
				}
				else {
					pSVar9 = this.coverSet;
					if (pSVar9 == null) break;
					if ((uint)pSVar9.Length <= uVar2) goto LAB_02a9e180;
					pUVar10 = this.bounds;
					if (pUVar10 == null) break;
					if ((uint)pUVar10.Length <= uVar2) goto LAB_02a9e180;
					aUStack_c0[1].y = pUVar10[(int)uVar2].m_Extents.y;
					aUStack_c0[1].z = pUVar10[(int)uVar2].m_Extents.z;
					aUStack_c0._8_8_ = *(undefined8 *)&pUVar10[(int)uVar2].m_Center.z;
					aUStack_c0[0].x = pUVar10[(int)uVar2].m_Center.x;
					aUStack_c0[0].y = pUVar10[(int)uVar2].m_Center.y;
					if (this.cover == null) break;
					UStack_e0.m_Center._0_8_ = aUStack_c0[0]._0_8_;
					UStack_e0._8_8_ = aUStack_c0._8_8_;
					UStack_e0.m_Extents._4_8_ = aUStack_c0[1]._4_8_;
					bVar4 = Wardraft_Rendering_InteriorCover.Hidden(this.cover,pSVar9[(int)uVar2],&UStack_e0,eye,in_x3);
				}
				if (pSVar12 == null) break;
				if ((uint)pSVar12.Length <= uVar2) goto LAB_02a9e180;
				pSVar12[(int)uVar2] = bVar4;
			}
			pSVar9 = this.coverList;
			lVar15 = lVar15 + 1;
			if (pSVar9 == null) break;
		LAB_02a9df44:
			uVar2 = (uint)pSVar9.Length;
			if ((int)uVar2 <= (int)(uint)lVar15) {
				pUVar6 = this.renderers;
				if (pUVar6 != null) {
					uVar16 = 0;
					goto LAB_02a9e078;
				}
				break;
			}
		}
		goto LAB_02a9e0b8;
		LAB_02a9e078:
		do {
			if ((long)(int)pUVar6.Length <= (long)uVar16) {
				if (Wardraft_Rendering_FarDetailCuller.SnapshotJumps == false) {
					return;
				}
				if (this.bandOf != null) {
					pIVar5 = System_Array.Clone(this.bandOf);
					pIVar13 = int___TypeInfo;
					if (pIVar5 != null) {
						pSVar9 = func_0x02600b70(pIVar5,int___TypeInfo);
						if (pSVar9 != null) {
							this.jumpBand = pSVar9;
							pIVar13 = int___TypeInfo;
							lVar15 = func_0x02600b70(pIVar5,int___TypeInfo);
							if (lVar15 != 0) goto SUB_026009b8;
						}
						ThrowInvalidCastException(pIVar5,pIVar13);
					}
					this.jumpBand = 0x0;
		SUB_026009b8:
					if (iRam0000000006032b30 != 0) {
						puVar1 = (ulong *)(((ulong)&this.jumpBand >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
						do {
							cVar3 = '\x01';
							bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
							if (bVar4) {
								*puVar1 = *puVar1 | 1L << ((ulong)&this.jumpBand >> 0xc & 0x3f);
								cVar3 = ExclusiveMonitorsStatus();
							}
						} while (cVar3 != '\0');
					}
					return;
				}
				break;
			}
			pSVar9 = this.bandOf;
			if (pSVar9 == null) break;
			if ((uint)pSVar9.Length <= uVar16) {
		LAB_02a9e180:
				ThrowIndexOutOfRangeException();
			}
			Wardraft_Rendering_FarDetailCuller.Apply(this,(int)uVar16,pSVar9[uVar16],in_x3);
			pUVar6 = this.renderers;
			uVar16 = uVar16 + 1;
		} while (pUVar6 != null);
		LAB_02a9e0b8:
		ThrowNullReferenceException();
	}

	private void SlicedPass(Vector3 eye, int coverBand)
	{
		uint uVar1;
		uint uVar2;
		uint i;
		int iVar3;
		bool bVar4;
		MethodInfo *in_x3;
		System_Int32_array *pSVar5;
		UnityEngine_Renderer_array *pUVar6;
		UnityEngine_Bounds_array *pUVar7;
		System_Boolean_array *pSVar8;
		UnityEngine_Object_o *x;
		int iVar9;
		UnityEngine_Bounds_o UStack_a0;
		UnityEngine_Vector3_o aUStack_80 [2];

		pSVar5 = this.coverList;
		if (pSVar5 != null) {
			if (pSVar5.Length == 0) {
				return;
			}
			iVar9 = 0;
			do {
				uVar1 = (uint)pSVar5.Length;
				if ((int)uVar1 <= iVar9) {
					return;
				}
				uVar2 = this.coverCursor;
				if (uVar1 <= uVar2) {
		LAB_02a9e398:
					ThrowIndexOutOfRangeException();
				}
				pUVar6 = this.renderers;
				i = pSVar5[(int)uVar2];
				iVar3 = 0;
				if (uVar1 != 0) {
					iVar3 = (int)(uVar2 + 1) / (int)uVar1;
				}
				this.coverCursor = (uVar2 + 1) - iVar3 * uVar1;
				if (pUVar6 == null) break;
				if ((uint)pUVar6.Length <= i) goto LAB_02a9e398;
				x = pUVar6[(int)i];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar4) {
					pSVar5 = this.bandOf;
					if (pSVar5 == null) break;
					if ((uint)pSVar5.Length <= i) goto LAB_02a9e398;
					if (pSVar5[(int)i] < coverBand) {
						bVar4 = false;
					}
					else {
						pSVar5 = this.coverSet;
						if (pSVar5 == null) break;
						if ((uint)pSVar5.Length <= i) goto LAB_02a9e398;
						pUVar7 = this.bounds;
						if (pUVar7 == null) break;
						if ((uint)pUVar7.Length <= i) goto LAB_02a9e398;
						aUStack_80[1].y = pUVar7[(int)i].m_Extents.y;
						aUStack_80[1].z = pUVar7[(int)i].m_Extents.z;
						aUStack_80._8_8_ = *(undefined8 *)&pUVar7[(int)i].m_Center.z;
						aUStack_80[0].x = pUVar7[(int)i].m_Center.x;
						aUStack_80[0].y = pUVar7[(int)i].m_Center.y;
						if (this.cover == null) break;
						UStack_a0.m_Center._0_8_ = aUStack_80[0]._0_8_;
						UStack_a0._8_8_ = aUStack_80._8_8_;
						UStack_a0.m_Extents._4_8_ = aUStack_80[1]._4_8_;
						bVar4 = Wardraft_Rendering_InteriorCover.Hidden(this.cover,pSVar5[(int)i],&UStack_a0,eye,in_x3);
					}
					pSVar8 = this.coverHid;
					if (pSVar8 == null) break;
					if ((uint)pSVar8.Length <= i) goto LAB_02a9e398;
					if (bVar4 != pSVar8[(int)i]) {
						pSVar8[(int)i] = bVar4;
						pSVar5 = this.bandOf;
						if (pSVar5 == null) break;
						if ((uint)pSVar5.Length <= i) goto LAB_02a9e398;
						Wardraft_Rendering_FarDetailCuller.Apply(this,i,pSVar5[(int)i],in_x3);
					}
				}
				iVar9 = iVar9 + 1;
				if (iVar9 == 800) {
					return;
				}
				pSVar5 = this.coverList;
			} while (pSVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void OnState(CullingGroupEvent e)
	{
		int i;
		int band;
		MethodInfo *in_x3;
		UnityEngine_CullingGroupEvent_o UStack_28;

		UStack_28 = e;
		if (Wardraft_Rendering_FarDetailCuller.frozen == false) {
			i = UnityEngine_CullingGroupEvent.get_index(&UStack_28);
			band = UnityEngine_CullingGroupEvent.get_currentDistance(&UStack_28);
			Wardraft_Rendering_FarDetailCuller.Apply(this,i,band,in_x3);
		}
		return;
	}

	private void Apply(int i, int band)
	{
		long lVar1;
		uint uVar2;
		bool bVar3;
		int iVar4;
		byte bVar5;
		UnityEngine_Renderer_array *pUVar6;
		System_Int32_array *pSVar7;
		System_Boolean_array *pSVar8;
		System_Byte_array *pSVar9;
		System_Single_array *pSVar10;
		UnityEngine_Object_o *x;
		float fVar11;

		if (-1 < i) {
			pUVar6 = this.renderers;
			if (pUVar6 == null) goto LAB_02a9bda4;
			uVar2 = (uint)pUVar6.Length;
			if (i < (int)uVar2) {
				if (uVar2 <= (uint)i) goto LAB_02a9bda8;
				x = pUVar6[(uint)i];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					pSVar7 = this.bandOf;
					if (pSVar7 != null) {
						if ((uint)pSVar7.Length <= (uint)i) goto LAB_02a9bda8;
						pSVar7[(uint)i] = band;
						if (this.coverHid != null) {
							if ((i < (int)this.coverHid.Length) && (iVar4 = System_Array.IndexOf<float>(this.dists,52.0, Method_System_Array_IndexOf<float>__), band < iVar4 + 1)) {
								pSVar8 = this.coverHid;
								if (pSVar8 == null) goto LAB_02a9bda4;
								if ((uint)pSVar8.Length <= (uint)i) goto LAB_02a9bda8;
								pSVar8[(uint)i] = false;
							}
							pSVar9 = this.kind;
							if (pSVar9 != null) {
								if ((uint)pSVar9.Length <= (uint)i) {
		LAB_02a9bda8:
									ThrowIndexOutOfRangeException();
								}
								lVar1 = 0x24;
								if (pSVar9[(uint)i] != 0) {
									lVar1 = 0x28;
								}
								if (band < 1) {
									fVar11 = 0.0;
								}
								else {
									pSVar10 = this.dists;
									if (pSVar10 == null) goto LAB_02a9bda4;
									uVar2 = (uint)pSVar10.Length;
									if ((int)uVar2 <= band) {
										band = uVar2;
									}
									if (uVar2 <= band - 1U) goto LAB_02a9bda8;
									fVar11 = pSVar10[(int)(band - 1U)];
								}
								if (*(float *)((long)&this.klass + lVar1) + -0.01 <= fVar11) {
									bVar3 = false;
									bVar5 = 1;
								}
								else {
									pSVar7 = this.coverSet;
									if (pSVar7 == null) goto LAB_02a9bda4;
									if ((uint)pSVar7.Length <= (uint)i) goto LAB_02a9bda8;
									bVar5 = 0;
									if (fVar11 < 51.99) {
										bVar3 = false;
									}
									else {
										bVar3 = false;
										if (-1 < pSVar7[(uint)i]) {
											pSVar8 = this.coverHid;
											if (pSVar8 == null) goto LAB_02a9bda4;
											if ((uint)pSVar8.Length <= (uint)i) goto LAB_02a9bda8;
											bVar5 = 0;
											bVar3 = pSVar8[(uint)i] != false;
										}
									}
								}
								pSVar8 = this.byCover;
								if (pSVar8 != null) {
									if ((uint)pSVar8.Length <= (uint)i) goto LAB_02a9bda8;
									if (bVar3 != (pSVar8[(uint)i] != false)) {
										pSVar8[(uint)i] = bVar3;
										iVar4 = -1;
										if (bVar3 != false) {
											iVar4 = 1;
										}
										this._CoverHidden_k__BackingField = this._CoverHidden_k__BackingField + iVar4;
									}
									pSVar8 = this.culled;
									if (pSVar8 != null) {
										if ((uint)pSVar8.Length <= (uint)i) goto LAB_02a9bda8;
										bVar3 = (bool)(bVar5 | bVar3);
										if ((bVar3 != false) == (pSVar8[(uint)i] != false)) {
											return;
										}
										pSVar8[(uint)i] = bVar3;
										pUVar6 = this.renderers;
										if (pUVar6 != null) {
											if ((uint)pUVar6.Length <= (uint)i) goto LAB_02a9bda8;
											if (pUVar6[(uint)i] != null) {
												iVar4 = -1;
												if (bVar3 != false) {
													iVar4 = 1;
												}
												UnityEngine_Renderer.set_enabled(pUVar6[(uint)i],bVar3 == false);
												this._CulledNow_k__BackingField = this._CulledNow_k__BackingField + iVar4;
												return;
											}
										}
									}
								}
							}
						}
					}
		LAB_02a9bda4:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void ScopeOn(Camera c)
	{
		undefined8 *puVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		System_Collections_Generic_List_int__o *pSVar5;
		UnityEngine_Renderer_array *pUVar6;
		UnityEngine_Bounds_array *pUVar7;
		System_Int32_array *pSVar8;
		System_Boolean_array *pSVar9;
		ulong uVar10;
		UnityEngine_Object_o *x;
		long lVar11;
		UnityEngine_Bounds_o UStack_60;

		pSVar5 = this.scopeOn;
		if (pSVar5 != null) {
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (this.renderers != null) {
				if (this.renderers.Length != 0) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = UnityEngine_Object.op_Equality(c,null);
					if (!bVar4) {
						UnityEngine_GeometryUtility.CalculateFrustumPlanes(c,this.planes);
						pUVar6 = this.renderers;
						if (pUVar6 != null) {
							uVar10 = 0;
							lVar11 = 0x20;
							do {
								uVar2 = (uint)pUVar6.Length;
								if ((long)(int)uVar2 <= (long)uVar10) {
									return;
								}
								pSVar9 = this.culled;
								if (pSVar9 == null) break;
								if ((uint)pSVar9.Length <= uVar10) {
		LAB_02a9e64c:
									ThrowIndexOutOfRangeException();
								}
								if (pSVar9[uVar10] != false) {
									if (uVar2 <= uVar10) goto LAB_02a9e64c;
									x = pUVar6[uVar10];
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar4 = UnityEngine_Object.op_Equality(x,null);
									if (!bVar4) {
										pUVar7 = this.bounds;
										if (pUVar7 == null) break;
										if ((uint)pUVar7.Length <= uVar10) goto LAB_02a9e64c;
										puVar1 = (undefined8 *)((long)pUVar7.m_Items + lVar11 + -0x20);
										UStack_60.m_Extents._4_8_ = puVar1[2];
										UStack_60._8_8_ = puVar1[1];
										UStack_60.m_Center._0_8_ = *puVar1;
										bVar4 = UnityEngine_GeometryUtility.TestPlanesAABB(this.planes,&UStack_60);
										if (bVar4) {
											pUVar6 = this.renderers;
											if (pUVar6 == null) break;
											if ((uint)pUVar6.Length <= uVar10) goto LAB_02a9e64c;
											if (pUVar6[uVar10] == null) break;
											UnityEngine_Renderer.set_enabled(pUVar6[uVar10],true);
											pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
											pSVar5 = this.scopeOn;
											if (pSVar5 == null) break;
											pSVar8 = pSVar5._items;
											pSVar5._version = pSVar5._version + 1;
											if (pSVar8 == null) break;
											uVar2 = pSVar5._size;
											if (uVar2 < (uint)pSVar8.Length) {
												pSVar5._size = uVar2 + 1;
												pSVar8[(int)uVar2] = (int)uVar10;
											}
											else {
												System_Collections_Generic_List<int>.AddWithResize(pSVar5,(int)uVar10, *(MethodInfo_34F3304 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
								}
								pUVar6 = this.renderers;
								uVar10 = uVar10 + 1;
								lVar11 = lVar11 + 0x18;
							} while (pUVar6 != null);
						}
						goto LAB_02a9e648;
					}
				}
				return;
			}
		}
		LAB_02a9e648:
		ThrowNullReferenceException();
	}

	private void ScopeOff(Camera c)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_Renderer_array *pUVar3;
		System_Boolean_array *pSVar4;
		System_Collections_Generic_List_int__o *pSVar5;
		UnityEngine_Object_o *x;
		long lVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		undefined1 auStack_60 [16];
		Il2CppObject *pIStack_50;

		auStack_60._0_8_ = 0x0;
		auStack_60._8_4_ = 0;
		auStack_60._12_4_ = 0;
		pIStack_50 = 0x0;
		if (this.scopeOn != null) {
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_78,this.scopeOn, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_60._8_4_ = SStack_78._index;
			auStack_60._12_4_ = SStack_78._version;
			auStack_60._0_8_ = SStack_78._list;
			pIStack_50 = SStack_78._current;
			while( true ) {
				bVar2 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
				if (!bVar2) break;
				pUVar3 = this.renderers;
				uVar1 = (uint)pIStack_50;
				lVar6 = (long)(int)(uint)pIStack_50;
				x = pUVar3[lVar6];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					pSVar4 = this.culled;
					if (pSVar4[lVar6] != false) {
						pUVar3 = this.renderers;
						UnityEngine_Renderer.set_enabled(pUVar3[lVar6],false);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_60,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			pSVar5 = this.scopeOn;
			if (pSVar5 != null) {
				pSVar5._size = 0;
				pSVar5._version = pSVar5._version + 1;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		UnityEngine_Renderer_array *pUVar1;
		UnityEngine_BoundingSphere_array *pUVar2;
		UnityEngine_Bounds_array *pUVar3;
		System_Boolean_array *pSVar4;
		System_Byte_array *pSVar5;
		Wardraft_Rendering_InteriorCover_o *__this_00;
		System_Int32_array *pSVar6;
		System_Single_array *pSVar7;
		System_Collections_Generic_List_int__o *__this_01;
		UnityEngine_Plane_array *pUVar8;
		undefined1 auVar9 [16];

		this.interiorDistance = 52.0;
		this.smallRadius = 0.7;
		this.smallDistance = 38.0;
		pUVar1 = func_0x02600adc(UnityEngine_Renderer___TypeInfo,0);
		this.renderers = pUVar1;
		func_0x026009b8();
		pUVar2 =  func_0x02600adc(UnityEngine_BoundingSphere___TypeInfo,0);
		this.spheres = pUVar2;
		func_0x026009b8();
		pUVar3 = func_0x02600adc(UnityEngine_Bounds___TypeInfo,0);
		this.bounds = pUVar3;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(bool___TypeInfo,0);
		this.culled = pSVar4;
		func_0x026009b8();
		pSVar5 = func_0x02600adc(byte___TypeInfo,0);
		this.kind = pSVar5;
		func_0x026009b8();
		auVar9 = func_0x02600c80(Wardraft_Rendering_InteriorCover_TypeInfo);
		__this_00 = auVar9._0_8_;
		Wardraft_Rendering_InteriorCover.ctor(__this_00,auVar9._8_8_);
		this.cover = __this_00;
		func_0x026009b8(&this.cover,__this_00);
		pSVar6 = func_0x02600adc(int___TypeInfo,0);
		this.coverSet = pSVar6;
		func_0x026009b8();
		pSVar6 = func_0x02600adc(int___TypeInfo,0);
		this.bandOf = pSVar6;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(bool___TypeInfo,0);
		this.byCover = pSVar4;
		func_0x026009b8();
		pSVar7 = func_0x02600adc(float___TypeInfo,0);
		this.dists = pSVar7;
		func_0x026009b8();
		pSVar4 = func_0x02600adc(bool___TypeInfo,0);
		this.coverHid = pSVar4;
		func_0x026009b8();
		pSVar6 = func_0x02600adc(int___TypeInfo,0);
		this.coverList = pSVar6;
		func_0x026009b8();
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_01,0x100, Method_System_Collections_Generic_List<int>__ctor__);
		this.scopeOn = __this_01;
		func_0x026009b8(&this.scopeOn,__this_01);
		pUVar8 = func_0x02600adc(UnityEngine_Plane___TypeInfo,6);
		this.planes = pUVar8;
		func_0x026009b8();
		(this.lastEye).z = 0.0;
		(this.lastEye).x = NAN;
		(this.lastEye).y = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

