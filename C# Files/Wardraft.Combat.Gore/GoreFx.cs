// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct GoreFx.PendingDecal // TypeDefIndex: 1716
{
	// Fields
	public Vector3 p; // 0x0
	public Vector3 n; // 0xC
	public Vector3 travel; // 0x18
	public float size; // 0x24
	public float at; // 0x28
	public int owner; // 0x2C
	public int cell; // 0x30
	public bool live; // 0x34
}

// Namespace: 
private sealed class GoreFx.BurstSlot // TypeDefIndex: 1717
{
	// Fields
	public ParticleSystem mist; // 0x10
	public ParticleSystem drops; // 0x18
	public ParticleSystem spray; // 0x20
	public float started; // 0x28
	public int owner; // 0x2C

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private struct GoreFx.PoolGrow // TypeDefIndex: 1718
{
	// Fields
	public int decal; // 0x0
	public int owner; // 0x4
	public float start; // 0x8
	public float from; // 0xC
	public float to; // 0x10
	public float seconds; // 0x14
	public float want; // 0x18
	public Transform at; // 0x20
	public Vector3 localPos; // 0x28
	public bool live; // 0x34
}

// Namespace: 
private sealed class GoreFx.Stuck // TypeDefIndex: 1719
{
	// Fields
	public GameObject go; // 0x10
	public MeshFilter mf; // 0x18
	public MeshRenderer mr; // 0x20
	public Transform at; // 0x28
	public Vector3 localPos; // 0x30
	public Quaternion localRot; // 0x3C
	public float died; // 0x4C
	public float born; // 0x50
	public int owner; // 0x54
	public bool live; // 0x58

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private sealed class GoreFx.Gib // TypeDefIndex: 1720
{
	// Fields
	public GameObject go; // 0x10
	public Rigidbody rb; // 0x18
	public MeshFilter mf; // 0x20
	public MeshRenderer mr; // 0x28
	public float died; // 0x30
	public int owner; // 0x34
	public bool live; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
private struct GoreFx.Decal // TypeDefIndex: 1721
{
	// Fields
	public Vector3 p; // 0x0
	public Vector3 n; // 0xC
	public Vector3 t; // 0x18
	public float size; // 0x24
	public float stretch; // 0x28
	public float born; // 0x2C
	public float life; // 0x30
	public float poolStart; // 0x34
	public float poolSeed; // 0x38
	public float poolSeconds; // 0x3C
	public int cell; // 0x40
	public int owner; // 0x44
	public bool live; // 0x48
	public bool pool; // 0x49
}

// Namespace: 
private sealed class GoreFx.Bleeder // TypeDefIndex: 1722
{
	// Fields
	public ParticleSystem ps; // 0x10
	public Transform at; // 0x18
	public Vector3 localPos; // 0x20
	public Vector3 localDir; // 0x2C
	public float start; // 0x38
	public float spurt; // 0x3C
	public float drip; // 0x40
	public float rate; // 0x44
	public int owner; // 0x48
	public int pool; // 0x4C
	public bool live; // 0x50

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GoreFx.<>c // TypeDefIndex: 1723
{
	// Fields
	public static readonly GoreFx.<>c <>9; // 0x0

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreFx___c_o *this;
		Wardraft_Combat_Gore_GoreFx___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Combat_Gore_GoreFx_<>c.__9 = this;
		pWVar4 = Wardraft_Combat_Gore_GoreFx_<>c_TypeInfo.static_fields;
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

	internal bool <.cctor>b__167_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Combat_Gore_GoreFx_o *pWVar2;
		float fVar3;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_Combat_Gore_GoreFx.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Combat_Gore_GoreFx.instance;
			if (pWVar2.inViewRunning != false) {
				fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return fVar3 - Wardraft_Combat_Gore_GoreFx.inViewSince < 4.0;
			}
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private struct GoreFx.<>c__DisplayClass145_0 // TypeDefIndex: 1724
{
	// Fields
	public Camera cam; // 0x0
	public List<GameObject> temp; // 0x8
}

// Namespace: 
[CompilerGenerated]
private struct GoreFx.<>c__DisplayClass156_0 // TypeDefIndex: 1725
{
	// Fields
	public int warmLayer; // 0x0
	public GameObject holder; // 0x8
	[TupleElementNames(new[] { "ps", "layer" })]
	public List<ValueTuple<ParticleSystem, int>> warmed; // 0x10
	public ParticleSystem.EmitParams p; // 0x18
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreFx.<PrewarmInView>d__156 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1726
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GoreFx <>4__this; // 0x20
	private GoreFx.<>c__DisplayClass156_0 <>8__1; // 0x28
	private float <waitUntil>5__2; // 0xD0
	private int[] <psLayers>5__3; // 0xD8

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		UnityEngine_ParticleSystem_EmitParams_o *pUVar1;
		Il2CppObject *pIVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_Camera_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Material_array *value;
		System_Object_array *pSVar8;
		System_String_o *a;
		UnityEngine_Component_o *pUVar9;
		UnityEngine_GameObject_o *pUVar10;
		System_Collections_Generic_List_ValueTuple_ParticleSystem__int___o *pSVar11;
		long *plVar12;
		long *plVar13;
		UnityEngine_SkinnedMeshRenderer_o *__this_00;
		UnityEngine_Matrix4x4_array *pUVar14;
		UnityEngine_Transform_array *value_00;
		System_Collections_Generic_List_ValueTuple_ParticleSystem__int___o **ppSVar15;
		System_Collections_IEnumerator_o *routine;
		undefined8 uVar16;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		UnityEngine_Mesh_array *pUVar19;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar20;
		long lVar21;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar22;
		System_Collections_Generic_List_Mesh__o *pSVar23;
		ulong uVar24;
		uint uVar25;
		UnityEngine_Object_o *pUVar26;
		Wardraft_Combat_Gore_GoreFx_o *__this_01;
		Wardraft_Combat_Gore_GoreFx___c__DisplayClass156_0_o *pWVar27;
		UnityEngine_GameObject_o **ppUVar28;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a_00;
		UnityEngine_ParticleSystem_o *pUVar29;
		uint uVar30;
		UnityEngine_Material_o *pUVar31;
		UnityEngine_Mesh_o *pUVar32;
		UnityEngine_Material_array *pUVar33;
		UnityEngine_Transform_o **ppUVar34;
		ulonglong mask;
		ulong uVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		undefined1 auVar38 [16];
		UnityEngine_ParticleSystem_EmitParams_o UStack_498;
		UnityEngine_ParticleSystem_EmitParams_o UStack_378;
		undefined1 auStack_258 [144];
		System_Collections_Generic_List_Enumerator_T__o SStack_1c8;
		undefined8 uStack_1b0;
		System_Collections_Generic_List_Enumerator_T__o SStack_138;
		System_Collections_Generic_List_Enumerator_T__o SStack_120;
		undefined8 uStack_108;
		undefined1 auStack_100 [144];

		func_0x05699bf0(auStack_100,0,0x90);
		SStack_138._index = 0;
		SStack_138._version = 0;
		SStack_138._list = 0x0;
		SStack_120._index = 0;
		SStack_120._version = 0;
		SStack_120._list = 0x0;
		uStack_108 = 0;
		SStack_120._current = 0x0;
		SStack_138._current = 0x0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		case 1:
			this.__1__state = -1;
			fVar36 = UnityEngine_Time.get_realtimeSinceStartup();
			*(float *)&(this.__8__1).p.m_StartLifetimeSet = fVar36 + 120.0;
			break;
		case 2:
			this.__1__state = -1;
			break;
		case 3:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 4;
			goto code_r0x02c32dc0;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 5;
			goto code_r0x02c32dc0;
		case 5:
			this.__1__state = -1;
			if ((__this_01 != null) && (pWVar20 = __this_01.bursts, pWVar20 != null))
			{
				if ((int)pWVar20.Length != 0) {
					if ((pWVar20[0] != null) && (pUVar9 = pWVar20[0].mist, pUVar9 != null)) {
						pUVar10 = UnityEngine_Component.get_gameObject(pUVar9);
						lVar21 = *(long *)&this._waitUntil_5__2;
						if (lVar21 != 0) {
							if (*(int *)(lVar21 + 0x18) == 0) goto code_r0x02c34338;
							if (pUVar10 != null) {
								UnityEngine_GameObject.set_layer(pUVar10,*(int *)(lVar21 + 0x20));
								pWVar20 = __this_01.bursts;
								if (pWVar20 != null) {
									if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
									if ((pWVar20[0] != null) && (pUVar9 = pWVar20[0].drops, pUVar9 != null)) {
										pUVar10 = UnityEngine_Component.get_gameObject(pUVar9);
										lVar21 = *(long *)&this._waitUntil_5__2;
										if (lVar21 != 0) {
											if (*(uint *)(lVar21 + 0x18) < 2) goto code_r0x02c34338;
											if (pUVar10 != null) {
												UnityEngine_GameObject.set_layer(pUVar10,*(int *)(lVar21 + 0x24));
												pWVar22 = __this_01.bleeders;
												if (pWVar22 != null) {
													if ((int)pWVar22.Length == 0) goto code_r0x02c34338;
													if ((pWVar22[0] != null) && (pUVar9 = pWVar22[0].ps, pUVar9 != null)) {
														pUVar10 = UnityEngine_Component.get_gameObject(pUVar9);
														lVar21 = *(long *)&this._waitUntil_5__2;
														if (lVar21 != 0) {
															if (*(uint *)(lVar21 + 0x18) < 3) goto code_r0x02c34338;
															if (pUVar10 != null) {
																UnityEngine_GameObject.set_layer(pUVar10,*(int *)(lVar21 + 0x28));
																pSVar11 = (this.__8__1).warmed;
																if (pSVar11 != null) {
																	System_Collections_Generic_List<ValueTuple<object,_int>>.GetEnumerator(&SStack_1c8, pSVar11,  Method_System_Collections_Generic_List<ValueTuple<ParticleSystem,_int>>_GetEnumerator__);
																	SStack_120._index = SStack_1c8._index;
																	SStack_120._version = SStack_1c8._version;
																	SStack_120._list = SStack_1c8._list;
																	uStack_108 = uStack_1b0;
																	SStack_120._current = SStack_1c8._current;
																	while (bVar3 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_int>>.MoveNext(&SStack_120, 

																										Method_System_Collections_Generic_List_Enumerator<ValueTuple<ParticleSystem,_int>>_MoveNext__), pIVar2 = SStack_120._current, bVar3) {
																		iVar4 = (int)uStack_108;
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar3 = UnityEngine_Object.op_Equality(pIVar2, 0x0);
																		if (!bVar3) {
																			UnityEngine_ParticleSystem.Clear(pIVar2,true);
																			pUVar10 = UnityEngine_Component.get_gameObject(pIVar2);
																			UnityEngine_GameObject.set_layer(pUVar10,iVar4);
																		}
																	}
																	System_Collections_Generic_List_Enumerator<ValueTuple<object,_int>>.Dispose(&SStack_120,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<ParticleSystem,_int>>_Dispose__);
																	pUVar26 = (this.__8__1).holder;
																	if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																		func_0x02600b6c();
																	}
																	UnityEngine_Object.Destroy(pUVar26);
																	if (__this_01.warmMeshes != null) {
																		System_Collections_Generic_List<object>.GetEnumerator(&SStack_138,  __this_01.warmMeshes,  Method_System_Collections_Generic_List<Mesh>_GetEnumerator__);
																		while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_138, 

																										Method_System_Collections_Generic_List_Enumerator<Mesh>_MoveNext__), pIVar2 = SStack_138._current, bVar3) {
																			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			bVar3 = UnityEngine_Object.op_Inequality(pIVar2, 0x0);
																			if (bVar3) {
																				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																					func_0x02600b6c();
																				}
																				UnityEngine_Object.Destroy(pIVar2);
																			}
																		}
																		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_138,  Method_System_Collections_Generic_List_Enumerator<Mesh>_Dispose__);
																		pSVar23 = __this_01.warmMeshes;
																		if (pSVar23 != null) {
																			iVar4 = pSVar23._size;
																			pSVar23._size = 0;
																			pSVar23._version = pSVar23._version + 1;
																			if (iVar4 < 1) {
																				return false;
																			}
																			System_Array.Clear(pSVar23._items,0,iVar4);
																			return false;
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
						}
					}
					goto code_r0x02c342dc;
				}
				goto code_r0x02c34338;
			}
			goto code_r0x02c342dc;
		}
		pUVar5 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
		if ((bVar3) && (fVar36 = UnityEngine_Time.get_realtimeSinceStartup(), fVar36 < *(float *)&(this.__8__1).p.m_StartLifetimeSet)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
		code_r0x02c32dc0:
			this.__1__state = iVar4;
			return true;
		}
		pUVar5 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar3) {
			return false;
		}
		pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar10,"GoreWarmView");
		ppUVar28 = &(this.__8__1).holder;
		*ppUVar28 = pUVar10;
		pWVar27 = &this.__8__1;
		func_0x026009b8(ppUVar28,pUVar10);
		if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Loading_LoadingScreen.get_Masking();
		iVar4 = 0x1c;
		if (!bVar3) {
			iVar4 = 0;
		}
		pWVar27.warmLayer = iVar4;
		if (*ppUVar28 == null) goto code_r0x02c342dc;
		UnityEngine_GameObject.set_layer(*ppUVar28,iVar4);
		if (((*ppUVar28 == null) || (pUVar6 = UnityEngine_GameObject.get_transform(*ppUVar28), pUVar5 == null)) || (pUVar7 = UnityEngine_Component.get_transform(pUVar5), pUVar6 == null)) goto code_r0x02c342dc;
		UnityEngine_Transform.SetParent(pUVar6,pUVar7,false);
		if ((*ppUVar28 == null) || (pUVar6 = UnityEngine_GameObject.get_transform(*ppUVar28), pUVar6 == null)) goto code_r0x02c342dc;
		UnityEngine_Transform.set_localPosition(pUVar6,(UnityEngine_Vector3_o)(ZEXT412(0x3f19999a) << 0x40));
		if (*ppUVar28 == null) goto code_r0x02c342dc;
		pUVar6 = UnityEngine_GameObject.get_transform(*ppUVar28);
		if (pUVar6 == null) goto code_r0x02c342dc;
		pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
		UVar37.z = (pUVar18.oneVector).z * 0.0005;
		UVar37.y = (pUVar18.oneVector).y * 0.0005;
		UVar37.x = (pUVar18.oneVector).x * 0.0005;
		UnityEngine_Transform.set_localScale(pUVar6,UVar37);
		if (__this_01 == null) goto code_r0x02c342dc;
		a_00 = __this_01.A;
		value = func_0x02600adc(UnityEngine_Material___TypeInfo,4);
		if ((a_00 == null) || (value == null)) goto code_r0x02c342dc;
		pUVar31 = a_00.flesh;
		if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
		if ((int)value.Length == 0) goto code_r0x02c34338;
		value[0] = pUVar31;
		func_0x026009b8(value.m_Items,pUVar31);
		pUVar31 = a_00.flesh;
		if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
		if ((uint)value.Length < 2) goto code_r0x02c34338;
		value[1] = pUVar31;
		func_0x026009b8(value.m_Items + 1,pUVar31);
		pUVar31 = a_00.flesh;
		if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
		if ((uint)value.Length < 3) goto code_r0x02c34338;
		value[2] = pUVar31;
		func_0x026009b8(value.m_Items + 2,pUVar31);
		pUVar31 = a_00.flesh;
		if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
		if ((uint)value.Length < 4) goto code_r0x02c34338;
		value[3] = pUVar31;
		func_0x026009b8(value.m_Items + 3,pUVar31);
		pUVar19 = a_00.gone;
		if (pUVar19 == null) goto code_r0x02c342dc;
		if ((int)pUVar19.Length == 0) goto code_r0x02c34338;
		pUVar32 = pUVar19[0];
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,value,pWVar27,0);
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(a_00.stumpBody,value,pWVar27,0);
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(a_00.stumpHead,value,pWVar27,0);
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(a_00.popped,value,pWVar27,0);
		pUVar26 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar26,null);
		if (bVar3) {
			if ((pUVar26 == null) || (pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar26,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar8 == null)) goto code_r0x02c342dc;
			uVar25 = (uint)pSVar8.Length;
			if (0 < (int)uVar25) {
				uVar30 = 0;
				pUVar33 = 0x0;
				do {
					if (uVar25 <= uVar30) goto code_r0x02c34338;
					pUVar26 = pSVar8[(int)uVar30];
					if (pUVar26 == null) goto code_r0x02c342dc;
					a = UnityEngine_Object.get_name(pUVar26);
					bVar3 = System_String.op_Equality(a,"WardraftPlayer");
					if (bVar3) {
						pUVar33 = UnityEngine_Renderer.get_sharedMaterials(pUVar26);
					}
					uVar25 = (uint)pSVar8.Length;
					uVar30 = uVar30 + 1;
				} while ((int)uVar30 < (int)uVar25);
				if ((pUVar33 != null) && (2 < (int)pUVar33.Length)) {
					plVar13 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,4);
					if ((int)pUVar33.Length == 0) goto code_r0x02c34338;
					if (plVar13 == (long *)0x0) goto code_r0x02c342dc;
					pUVar31 = pUVar33[0];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if ((int)plVar13[3] == 0) goto code_r0x02c34338;
					plVar13[4] = (long)pUVar31;
					func_0x026009b8(plVar13 + 4,pUVar31);
					if ((uint)pUVar33.Length < 2) goto code_r0x02c34338;
					pUVar31 = pUVar33[1];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar13 + 3) < 2) goto code_r0x02c34338;
					plVar13[5] = (long)pUVar31;
					func_0x026009b8(plVar13 + 5,pUVar31);
					if ((uint)pUVar33.Length < 3) goto code_r0x02c34338;
					pUVar31 = pUVar33[2];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar13 + 3) < 3) goto code_r0x02c34338;
					plVar13[6] = (long)pUVar31;
					func_0x026009b8(plVar13 + 6,pUVar31);
					pUVar31 = a_00.flesh;
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar13 + 3) < 4) goto code_r0x02c34338;
					plVar13[7] = (long)pUVar31;
					func_0x026009b8(plVar13 + 7,pUVar31);
					pUVar19 = a_00.intact;
					if (pUVar19 == null) goto code_r0x02c342dc;
					if ((int)pUVar19.Length == 0) goto code_r0x02c34338;
					pUVar32 = pUVar19[0];
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
					pUVar19 = a_00.damaged;
					if (pUVar19 == null) goto code_r0x02c342dc;
					if ((int)pUVar19.Length == 0) goto code_r0x02c34338;
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar19[0],plVar13,pWVar27,0);
					mask = 0;
					iVar4 = 0;
					do {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar17 = 0x1;
						mask = Wardraft_Combat_Gore_HeadGore.WithState(mask,iVar4,1);
						iVar4 = iVar4 + 1;
					} while (iVar4 != 0x12);
					if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,mask,pMVar17);
					pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo);
					}
					pMVar17 = pWVar27;
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,Wardraft_Combat_Gore_HeadGore.Popped, pMVar17);
					pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
					pMVar17 = pWVar27;
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
					pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,Wardraft_Combat_Gore_HeadGore.Popped, pMVar17);
					pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
					pMVar17 = pWVar27;
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
					auVar38 = func_0x02600adc(UnityEngine_Material___TypeInfo,4);
					plVar12 = auVar38._0_8_;
					if ((int)pUVar33.Length == 0) goto code_r0x02c34338;
					pUVar31 = Wardraft_Combat_Gore_GoreHeadView.TwoSidedFor(pUVar33[0],auVar38._8_8_);
					if (plVar12 == (long *)0x0) goto code_r0x02c342dc;
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar12 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if ((int)plVar12[3] == 0) goto code_r0x02c34338;
					plVar12[4] = (long)pUVar31;
					func_0x026009b8(plVar12 + 4,pUVar31);
					if ((uint)pUVar33.Length < 2) goto code_r0x02c34338;
					pUVar31 = Wardraft_Combat_Gore_GoreHeadView.TwoSidedFor(pUVar33[1],method_00);
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar12 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar12 + 3) < 2) goto code_r0x02c34338;
					plVar12[5] = (long)pUVar31;
					func_0x026009b8(plVar12 + 5,pUVar31);
					if ((uint)pUVar33.Length < 3) goto code_r0x02c34338;
					pUVar31 = Wardraft_Combat_Gore_GoreHeadView.TwoSidedFor(pUVar33[2],method_01);
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar12 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar12 + 3) < 3) goto code_r0x02c34338;
					plVar12[6] = (long)pUVar31;
					func_0x026009b8(plVar12 + 6,pUVar31);
					pUVar31 = a_00.flesh;
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar12 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
					if (*(uint *)(plVar12 + 3) < 4) goto code_r0x02c34338;
					plVar12[7] = (long)pUVar31;
					func_0x026009b8(plVar12 + 7,pUVar31);
					pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,mask,pMVar17);
					pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
					pMVar17 = 0x0;
					Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar12,pWVar27);
					iVar4 = 1;
					do {
						if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,0,iVar4,pMVar17);
						pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo);
						}
						pMVar17 = 0x0;
						Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27);
						pUVar32 = Wardraft_Combat_Gore_GoreHeadView.CombinedFor(a_00,mask,iVar4,pMVar17);
						pUVar32 = Wardraft_Combat_Gore_GoreFx.WarmMesh(__this_01,pUVar32);
						pMVar17 = 0x0;
						Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar12,pWVar27);
						iVar4 = iVar4 + 1;
					} while (iVar4 != 4);
					value = func_0x02600adc(UnityEngine_Material___TypeInfo,3);
					if ((int)pUVar33.Length == 0) goto code_r0x02c34338;
					if (value == null) goto code_r0x02c342dc;
					pUVar31 = pUVar33[0];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
					if ((int)value.Length == 0) goto code_r0x02c34338;
					value[0] = pUVar31;
					func_0x026009b8(value.m_Items,pUVar31);
					if ((uint)pUVar33.Length < 2) goto code_r0x02c34338;
					pUVar31 = pUVar33[1];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
					if ((uint)value.Length < 2) goto code_r0x02c34338;
					value[1] = pUVar31;
					func_0x026009b8(value.m_Items + 1,pUVar31);
					if ((uint)pUVar33.Length < 3) goto code_r0x02c34338;
					pUVar31 = pUVar33[2];
					if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
					if ((uint)value.Length < 3) goto code_r0x02c34338;
					value[2] = pUVar31;
					func_0x026009b8(value.m_Items + 2,pUVar31);
				}
			}
		}
		pUVar19 = a_00.gibs;
		if ((pUVar19 != null) && (0 < (int)pUVar19.Length)) {
			uVar35 = 0;
			uVar24 = pUVar19.Length & 0xffffffff;
			do {
				if (uVar24 <= uVar35) goto code_r0x02c34338;
				pUVar32 = pUVar19[uVar35];
				plVar13 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,1);
				if (plVar13 == (long *)0x0) goto code_r0x02c342dc;
				pUVar31 = a_00.flesh;
				if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
				if ((int)plVar13[3] == 0) goto code_r0x02c34338;
				plVar13[4] = (long)pUVar31;
				func_0x026009b8(plVar13 + 4,pUVar31);
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
				uVar25 = (uint)pUVar19.Length;
				uVar24 = (ulong)uVar25;
				uVar35 = uVar35 + 1;
			} while ((long)uVar35 < (long)(int)uVar25);
		}
		pUVar26 = __this_01.decalMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar26,null);
		if (bVar3) {
			pUVar26 = a_00.bloodDecal;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar26,null);
			if (bVar3) {
				pUVar32 = __this_01.decalMesh;
				plVar13 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,1);
				if (plVar13 == (long *)0x0) goto code_r0x02c342dc;
				pUVar31 = a_00.bloodDecal;
				if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,*(undefined8 *)(*plVar13 + 0x40)), lVar21 == 0)) goto code_r0x02c34344;
				if ((int)plVar13[3] == 0) goto code_r0x02c34338;
				plVar13[4] = (long)pUVar31;
				func_0x026009b8(plVar13 + 4,pUVar31);
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__Show_156_0(pUVar32,plVar13,pWVar27,0);
			}
		}
		pUVar26 = a_00.goreBody;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar26,null);
		if (bVar3) {
			pUVar10 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar10,"wbody");
			if (pUVar10 == null) goto code_r0x02c342dc;
			UnityEngine_GameObject.set_layer(pUVar10,pWVar27.warmLayer);
			pUVar6 = UnityEngine_GameObject.get_transform(pUVar10);
			if ((*ppUVar28 == null) || (pUVar7 = UnityEngine_GameObject.get_transform(*ppUVar28), pUVar6 == null)) goto code_r0x02c342dc;
			UnityEngine_Transform.SetParent(pUVar6,pUVar7,false);
			__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar10, Method_UnityEngine_GameObject_AddComponent<SkinnedMeshRenderer>__);
			if ((a_00.goreBody == null) || ((pUVar14 = UnityEngine_Mesh.get_bindposes(a_00.goreBody), pUVar14 == 0x0 || (value_00 =  func_0x02600adc(UnityEngine_Transform_.TypeInfo,(int)pUVar14.Length), value_00 == null)))) goto code_r0x02c342dc;
			if (0 < (int)value_00.Length) {
				uVar35 = 0;
				ppUVar34 = value_00.m_Items;
				do {
					pUVar6 = UnityEngine_GameObject.get_transform(pUVar10);
					if ((pUVar6 != null) && (lVar21 = func_0x02600b70(pUVar6,(((value_00.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
					if ((uint)value_00.Length <= uVar35) goto code_r0x02c34338;
					*ppUVar34 = pUVar6;
					func_0x026009b8(ppUVar34,pUVar6);
					uVar35 = uVar35 + 1;
					ppUVar34 = ppUVar34 + 1;
				} while ((long)uVar35 < (long)(int)value_00.Length);
			}
			if (__this_00 == null) goto code_r0x02c342dc;
			UnityEngine_SkinnedMeshRenderer.set_bones(__this_00,value_00);
			UnityEngine_SkinnedMeshRenderer.set_sharedMesh(__this_00,a_00.goreBody);
			if ((int)value.Length != 3) {
				value = func_0x02600adc(UnityEngine_Material___TypeInfo,3);
				if (value == null) goto code_r0x02c342dc;
				pUVar31 = a_00.flesh;
				if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0))
				{
		code_r0x02c34344:
					uVar16 = func_0x02600cac();
					FUN_02600b5c(uVar16,0);
				}
				if ((int)value.Length == 0) goto code_r0x02c34338;
				value[0] = pUVar31;
				func_0x026009b8(value.m_Items,pUVar31);
				pUVar31 = a_00.flesh;
				if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
				if ((uint)value.Length < 2) goto code_r0x02c34338;
				value[1] = pUVar31;
				func_0x026009b8(value.m_Items + 1,pUVar31);
				pUVar31 = a_00.flesh;
				if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((value.obj).klass)._1).element_class), lVar21 == 0)) goto code_r0x02c34344;
				if ((uint)value.Length < 3) goto code_r0x02c34338;
				value[2] = pUVar31;
				func_0x026009b8(value.m_Items + 2,pUVar31);
			}
			UnityEngine_Renderer.set_sharedMaterials(__this_00,value);
			UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_00,true);
		}
		func_0x05699bf0(auStack_100,0,0x90);
		UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(auStack_100,false);
		UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_100,0.0005);
		if ((*ppUVar28 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(*ppUVar28), pUVar6 != null)) {
			UVar37 = UnityEngine_Transform.get_position(pUVar6);
			UnityEngine_ParticleSystem_EmitParams.set_position(auStack_100,UVar37);
			UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_100, UnityEngine_Vector3.zeroVector);
			UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_100,0.1);
			pUVar1 = &(this.__8__1).p;
			func_0x05699ae0(pUVar1,auStack_100,0x90);
			lVar21 = func_0x02600adc(int___TypeInfo,3);
			pWVar20 = __this_01.bursts;
			if (pWVar20 != null) {
				if ((int)pWVar20.Length == 0) {
		code_r0x02c34338:
					ThrowIndexOutOfRangeException();
				}
				if ((((pWVar20[0] != null) && (pUVar9 = pWVar20[0].mist, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) && (iVar4 = UnityEngine_GameObject.get_layer(pUVar10), lVar21 != 0)) {
					if (*(int *)(lVar21 + 0x18) == 0) goto code_r0x02c34338;
					*(int *)(lVar21 + 0x20) = iVar4;
					pWVar20 = __this_01.bursts;
					if (pWVar20 != null) {
						if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
						if (((pWVar20[0] != null) && (pUVar9 = pWVar20[0].drops, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) {
							iVar4 = UnityEngine_GameObject.get_layer(pUVar10);
							if (*(uint *)(lVar21 + 0x18) < 2) goto code_r0x02c34338;
							*(int *)(lVar21 + 0x24) = iVar4;
							pWVar22 = __this_01.bleeders;
							if (pWVar22 != null) {
								if ((int)pWVar22.Length == 0) goto code_r0x02c34338;
								if (((pWVar22[0] != null) && (pUVar9 = pWVar22[0].ps, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) {
									iVar4 = UnityEngine_GameObject.get_layer(pUVar10);
									if (*(uint *)(lVar21 + 0x18) < 3) goto code_r0x02c34338;
									*(int *)(lVar21 + 0x28) = iVar4;
									*(long *)&this._waitUntil_5__2 = lVar21;
									func_0x026009b8(&this._waitUntil_5__2,lVar21);
									pWVar20 = __this_01.bursts;
									if (pWVar20 != null) {
										if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
										if (((pWVar20[0] != null) && (pUVar9 = pWVar20[0].mist, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) {
											UnityEngine_GameObject.set_layer(pUVar10,pWVar27.warmLayer);
											pWVar20 = __this_01.bursts;
											if (pWVar20 != null) {
												if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
												if (((pWVar20[0] != null) && (pUVar9 = pWVar20[0].drops, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) {
													UnityEngine_GameObject.set_layer(pUVar10,pWVar27.warmLayer);
													pWVar22 = __this_01.bleeders;
													if (pWVar22 != null) {
														if ((int)pWVar22.Length == 0) goto code_r0x02c34338;
														if (((pWVar22[0] != null) && (pUVar9 = pWVar22[0].ps, pUVar9 != null)) && (pUVar10 = UnityEngine_Component.get_gameObject(pUVar9), pUVar10 != null)) {
															UnityEngine_GameObject.set_layer(pUVar10,pWVar27.warmLayer);
															pWVar20 = __this_01.bursts;
															if (pWVar20 != null) {
																if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
																if (pWVar20[0] != null) {
																	pUVar29 = pWVar20[0].mist;
																	func_0x05699ae0(&SStack_1c8,pUVar1,0x90);
																	if (pUVar29 != null) {
																		func_0x05699ae0(auStack_258,&SStack_1c8,0x90);
																		UnityEngine_ParticleSystem.Emit(pUVar29, auStack_258,1);
																		pWVar20 = __this_01.bursts;
																		if (pWVar20 != null)
																		{
																			if ((int)pWVar20.Length == 0) goto code_r0x02c34338;
																			if (pWVar20[0] != null) {
																				pUVar29 = pWVar20[0].drops;
																				func_0x05699ae0(&UStack_378.m_StartLifetimeSet,pUVar1,0x90);
																				if (pUVar29 != null) {
																					func_0x05699ae0(&UStack_378,&UStack_378.m_StartLifetimeSet, 0x90);
																					UnityEngine_ParticleSystem.Emit(pUVar29,&UStack_378,1);
																					pWVar22 = __this_01.bleeders;
																					if (pWVar22 != null) {
																						if ((int)pWVar22.Length == 0) goto code_r0x02c34338;
																						if (pWVar22[0] != null) {
																							pUVar29 = pWVar22[0].ps;
																							func_0x05699ae0(&UStack_498.m_StartLifetimeSet,pUVar1, 0x90);
																							if (pUVar29 != null) {
																								func_0x05699ae0(&UStack_498, &UStack_498.m_StartLifetimeSet,0x90);
																								UnityEngine_ParticleSystem.Emit(pUVar29,&UStack_498,1);
																								pSVar11 = func_0x02600c80(System_Collections_Generic_List<ValueTuple<ParticleSystem,_int>>_TypeInfo);
																								System_Collections_Generic_List<ValueTuple<object,_int>>.ctor( pSVar11,

																										Method_System_Collections_Generic_List<ValueTuple<ParticleSystem,_int>>__ctor__);
																								ppSVar15 = &(this.__8__1).warmed;
																								*ppSVar15 = pSVar11;
																								func_0x026009b8(ppSVar15,pSVar11);
																								pWVar20 = __this_01.bursts;
																								if (pWVar20 != null) {
																									lVar21 = 5;
																									do {
																										uVar35 = pWVar20.Length;
																										uVar30 = (int)lVar21 - 4;
																										uVar25 = (uint)uVar35;
																										if ((int)uVar25 <= (int)uVar30) {
																											if ((int)uVar25 < 1) goto code_r0x02c3424c;
																											uVar25 = 0;
																											goto code_r0x02c341fc;
																										}
																										if (uVar25 <= uVar30) goto code_r0x02c34338;
																										if (pWVar20[lVar21 + -4] == null) break;
																										pUVar29 = pWVar20[lVar21 + -4].mist;
																										if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(pUVar29,pWVar27,0);
																										pWVar20 = __this_01.bursts;
																										if (pWVar20 == null) break;
																										if ((uint)pWVar20.Length <= uVar30) goto code_r0x02c34338;
																										if (pWVar20[lVar21 + -4] == null) break;
																										Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(pWVar20[lVar21 + -4].drops, pWVar27,0);
																										pWVar20 = __this_01.bursts;
																										lVar21 = lVar21 + 1;
																									} while (pWVar20 != null);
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
		code_r0x02c342dc:
		ThrowNullReferenceException();
		while( true ) {
			if (pWVar20[(int)uVar25] == null) goto code_r0x02c342dc;
			pUVar29 = pWVar20[(int)uVar25].spray;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(pUVar29,pWVar27,0);
			pWVar20 = __this_01.bursts;
			if (pWVar20 == null) goto code_r0x02c342dc;
			uVar30 = (uint)pWVar20.Length;
			uVar35 = (ulong)uVar30;
			uVar25 = uVar25 + 1;
			if ((int)uVar30 <= (int)uVar25) break;
		code_r0x02c341fc:
			if ((uint)uVar35 <= uVar25) goto code_r0x02c34338;
		}
		code_r0x02c3424c:
		pUVar29 = __this_01.hitDrops;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(pUVar29,pWVar27,0);
		Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(__this_01.hitPuff,pWVar27,0);
		pWVar22 = __this_01.bleeders;
		if (pWVar22 != null) {
			lVar21 = 5;
			do {
				uVar25 = (uint)pWVar22.Length;
				uVar30 = (int)lVar21 - 4;
				if ((int)uVar25 <= (int)uVar30) {
					routine = Wardraft_Audio_GoreAudio.Prewarm();
					UnityEngine_MonoBehaviour.StartCoroutine(__this_01,routine);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 3;
					return true;
				}
				if (uVar25 <= uVar30) goto code_r0x02c34338;
				if (pWVar22[lVar21 + -4] == null) break;
				pUVar29 = pWVar22[lVar21 + -4].ps;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.<PrewarmInView>g__WarmPs_156_1(pUVar29,pWVar27,0);
				pWVar22 = __this_01.bleeders;
				lVar21 = lVar21 + 1;
			} while (pWVar22 != null);
		}
		goto code_r0x02c342dc;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Combat_Gore_GoreFx_<PrewarmInView>d__156_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreFx.<RewarmAfterLoad>d__155 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1727
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GoreFx <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Collections_IEnumerator_o *pSVar3;
		int iVar4;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		System_Func_bool__o *h;
		undefined1 auVar5 [16];

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		switch(this.__1__state) {
		case 0:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			bVar1 = true;
			this.__1__state = 1;
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 2;
		code_r0x02c3481c:
			this.__1__state = iVar4;
			bVar1 = true;
			break;
		case 2:
			__this_00 = this.__4__this;
			this.__1__state = -1;
			if (__this_00 == null) {
				ThrowNullReferenceException(auVar5._0_8_,auVar5._8_8_);
			}
			if ((__this_00._Prewarmed_k__BackingField != false) && (__this_00.inViewRunning == false)) {
				if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Loading_LoadingScreen.get_Active();
				if (bVar1) {
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					h = Wardraft_Combat_Gore_GoreFx.InViewHold;
					if ((Wardraft_Loading_LoadingScreen_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Loading_LoadingScreen_TypeInfo);
					}
					Wardraft_Loading_LoadingScreen.AddHold(h);
					Wardraft_Loading_LoadingScreen.get_Masking();
					if ((bool_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(bool_TypeInfo);
					}
					pSVar2 = System_Boolean.ToString(true);
					pSVar2 = System_String.Concat("[Warmup] gore in-view re-warm after scene load (masking=",pSVar2,")");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar2);
					pSVar3 = Wardraft_Combat_Gore_GoreFx.RunInView(__this_00);
					this.__2__current = pSVar3;
					func_0x026009b8(&this.__2__current,pSVar3);
					iVar4 = 3;
					goto code_r0x02c3481c;
				}
			}
		default:
			bVar1 = false;
			break;
		case 3:
			bVar1 = false;
			this.__1__state = -1;
		}
		return bVar1;
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Combat_Gore_GoreFx_<RewarmAfterLoad>d__155_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreFx.<RunInView>d__153 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1728
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GoreFx <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		if ((this.__1__state == 1) || (this.__1__state == -3)) {
			this.__1__state = -1;
			this.__4__this.inViewRunning = false;
		}
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreFx_c *pWVar3;
		System_Collections_IEnumerator_o *pSVar4;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		float fVar5;
		undefined1 auVar6 [16];

		auVar6._8_8_ = method;
		auVar6._0_8_ = this;
		__this_00 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (__this_00 == null) {
				ThrowNullReferenceException(auVar6._0_8_,auVar6._8_8_);
			}
			bVar2 = false;
			__this_00.inViewRunning = false;
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			if (__this_00 == null) {
				ThrowNullReferenceException(auVar6._0_8_,auVar6._8_8_);
			}
			__this_00.inViewRunning = true;
			fVar5 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
			Wardraft_Combat_Gore_GoreFx.inViewSince = fVar5;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
			}
			iVar1 = pWVar3.static_fields._InViewRuns_k__BackingField;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar3 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
			}
			pWVar3.static_fields._InViewRuns_k__BackingField = iVar1 + 1;
			this.__1__state = -3;
			pSVar4 = Wardraft_Combat_Gore_GoreFx.PrewarmInView(__this_00);
			this.__2__current = pSVar4;
			func_0x026009b8();
			bVar2 = true;
			this.__1__state = 1;
		}
		else {
			bVar2 = false;
		}
		return bVar2;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		if (this.__4__this != null) {
			this.__4__this.inViewRunning = false;
			return;
		}
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Combat_Gore_GoreFx_<RunInView>d__153_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Combat.Gore
public class GoreFx : MonoBehaviour // TypeDefIndex: 1729
{
	// Fields
	public const int GibLayer = 10;
	private static GoreFx instance; // 0x0
	private GoreSettings S; // 0x20
	private GoreHeadAsset A; // 0x28
	private Material mistMat; // 0x30
	private Material dropMat; // 0x38
	public static bool LegacySplash; // 0x8
	private bool legacy; // 0x40
	private ParticleSystem hitDrops; // 0x48
	private ParticleSystem hitPuff; // 0x50
	private GoreFx.PendingDecal[] pending; // 0x58
	private int nextPending; // 0x60
	public static int DropletsEmitted; // 0xC
	public static int SplatsQueued; // 0x10
	public static int HitSprays; // 0x14
	private GoreFx.PoolGrow[] pools; // 0x68
	private GoreFx.Stuck[] stuck; // 0x70
	private int nextStuck; // 0x78
	private GoreFx.BurstSlot[] bursts; // 0x80
	private int nextBurst; // 0x88
	private GoreFx.Gib[] gibs; // 0x90
	private int nextGib; // 0x98
	private GoreFx.Decal[] decals; // 0xA0
	private int nextDecal; // 0xA8
	private Mesh decalMesh; // 0xB0
	private Vector3[] dv; // 0xB8
	private Vector2[] duv; // 0xC0
	private Color32[] dcol; // 0xC8
	private int[] dtri; // 0xD0
	private Vector4[] duv1; // 0xD8
	private static readonly int PoolNowId; // 0x18
	private bool decalsDirty; // 0xE0
	private float nextDecalFade; // 0xE4
	private GoreFx.Bleeder[] bleeders; // 0xE8
	public static int BurstsPlayed; // 0x1C
	public static int BurstsRecycled; // 0x20
	public static int GibsThrown; // 0x24
	public static int DecalsPlaced; // 0x28
	public static int Created; // 0x2C
	public static int BigSprays; // 0x30
	public static int StuckPlaced; // 0x34
	private static Vector3 eyePos; // 0x38
	private static bool eyeKnown; // 0x44
	public Color BurstTint; // 0xF0
	private static readonly int GibTintId; // 0x48
	private MaterialPropertyBlock gibBlock; // 0x100
	private static readonly int[] Plates; // 0x50
	private static readonly int[] Meat; // 0x58
	private static readonly RaycastHit[] rays; // 0x60
	public const float KeepForever = 1E+09;
	public static int DecalsRecycled; // 0x68
	public static int DecalsRecycledFromShowingBody; // 0x6C
	public static int PoolsPlaced; // 0x70
	public static int PoolsDropped; // 0x74
	public static int PoolsShrunk; // 0x78
	private const int SupportRays = 8;
	public const float MinPool = 0.12;
	private static readonly float[] RingSteps; // 0x80
	public static int GibWallWakes; // 0x88
	private static int gibWorldMask; // 0x8C
	private bool inViewRunning; // 0x108
	private static float inViewSince; // 0x90
	[CompilerGenerated]
	private static int <InViewRuns>k__BackingField; // 0x94
	private static readonly Func<bool> InViewHold; // 0x98
	private readonly List<Mesh> warmMeshes; // 0x110
	[CompilerGenerated]
	private bool <Prewarmed>k__BackingField; // 0x118

	// Properties
	public static GoreFx Instance { get; }
	public static bool Exists { get; }
	public int LiveBursts { get; }
	public int LiveGibs { get; }
	public int LiveDecals { get; }
	public int LiveBleeders { get; }
	public int LiveStuckBits { get; }
	public int LivePools { get; }
	public int MaxGibsCap { get; }
	public int MaxDecalsCap { get; }
	public int MaxStuckCap { get; }
	public int LiveParticles { get; }
	public int ParticleCap { get; }
	public int PoolObjects { get; }
	public int MaxBursts { get; }
	public Color LastGibTint { get; }
	private static int WorldMask { get; }
	public static int InViewRuns { get; set; }
	public bool Prewarmed { get; set; }

	// Methods

	public static GoreFx get_Instance()
	{
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreFx.instance;
	}

	public static bool get_Exists()
	{
		byte bVar1;
		Wardraft_Combat_Gore_GoreFx_o *pWVar2;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_Gore_GoreFx.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = FUN_0546718c(pWVar2,0);
		return (bool)(~bVar1 & 1);
	}

	public int get_LiveBursts()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar4;
		uint uVar5;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar6;

		pWVar4 = this.bursts;
		if (pWVar4 == null) {
		LAB_02c24fa4:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pWVar4.Length;
		if ((int)uVar1 < 1) {
			iVar3 = 0;
		}
		else {
			uVar5 = 0;
			iVar3 = 0;
			do {
				pWVar6 = pWVar4[(int)uVar5];
				if ((pWVar6 == null) || (pWVar6.mist == null)) goto LAB_02c24fa4;
				bVar2 = UnityEngine_ParticleSystem.get_isPlaying(pWVar6.mist);
				if (bVar2) {
		LAB_02c24f74:
					iVar3 = iVar3 + 1;
				}
				else {
					if (pWVar6.drops == null) goto LAB_02c24fa4;
					bVar2 = UnityEngine_ParticleSystem.get_isPlaying(pWVar6.drops);
					if (bVar2) goto LAB_02c24f74;
				}
				uVar1 = (uint)pWVar4.Length;
				uVar5 = uVar5 + 1;
			} while ((int)uVar5 < (int)uVar1);
		}
		return iVar3;
	}

	public int get_LiveGibs()
	{
		long lVar1;
		int iVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar4;
		int iVar5;

		pWVar4 = this.gibs;
		if (pWVar4 == null) {
		LAB_02c25008:
			ThrowNullReferenceException();
		}
		iVar2 = (int)pWVar4.Length;
		if (iVar2 < 1) {
			iVar3 = 0;
		}
		else {
			iVar5 = 0;
			iVar3 = 0;
			do {
				lVar1 = (long)iVar5;
				if (pWVar4[lVar1] == null) goto LAB_02c25008;
				iVar5 = iVar5 + 1;
				iVar3 = iVar3 + (uint)pWVar4[lVar1].live;
			} while (iVar2 != iVar5);
		}
		return iVar3;
	}

	public int get_LiveDecals()
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		long lVar4;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar5;
		bool *pbVar6;

		pWVar5 = this.decals;
		uVar1 = (uint)pWVar5.Length;
		uVar3 = (ulong)uVar1;
		if ((long)(uVar3 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			lVar4 = (long)(int)uVar1;
			pbVar6 = &pWVar5[0].live;
			do {
				lVar4 = lVar4 + -1;
				uVar3 = uVar3 - 1;
				if (*pbVar6 != false) {
					iVar2 = iVar2 + 1;
				}
				pbVar6 = pbVar6 + 0x4c;
			} while (lVar4 != 0);
		}
		return iVar2;
	}

	public float DecalLife(int i)
	{
		uint uVar1;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar2;
		float fVar3;

		fVar3 = 0.0;
		if (-1 < i) {
			pWVar2 = this.decals;
			uVar1 = (uint)pWVar2.Length;
			if (i < (int)uVar1) {
				fVar3 = pWVar2[(uint)i].life;
			}
		}
		return fVar3;
	}

	public int DecalsOf(int owner)
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		long lVar4;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar5;
		bool *pbVar6;

		pWVar5 = this.decals;
		uVar1 = (uint)pWVar5.Length;
		uVar3 = (ulong)uVar1;
		if ((long)(uVar3 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			lVar4 = (long)(int)uVar1;
			pbVar6 = &pWVar5[0].live;
			do {
				lVar4 = lVar4 + -1;
				uVar3 = uVar3 - 1;
				iVar2 = iVar2 + (uint)(byte)(*pbVar6 & *(int *)(pbVar6 + -4) == owner);
				pbVar6 = pbVar6 + 0x4c;
			} while (lVar4 != 0);
		}
		return iVar2;
	}

	public int get_LiveBleeders()
	{
		long lVar1;
		int iVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar4;
		int iVar5;

		pWVar4 = this.bleeders;
		if (pWVar4 == null) {
		LAB_02c2516c:
			ThrowNullReferenceException();
		}
		iVar2 = (int)pWVar4.Length;
		if (iVar2 < 1) {
			iVar3 = 0;
		}
		else {
			iVar5 = 0;
			iVar3 = 0;
			do {
				lVar1 = (long)iVar5;
				if (pWVar4[lVar1] == null) goto LAB_02c2516c;
				iVar5 = iVar5 + 1;
				iVar3 = iVar3 + (uint)pWVar4[lVar1].live;
			} while (iVar2 != iVar5);
		}
		return iVar3;
	}

	public int get_LiveStuckBits()
	{
		long lVar1;
		int iVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar4;
		int iVar5;

		pWVar4 = this.stuck;
		if (pWVar4 == null) {
		LAB_02c251cc:
			ThrowNullReferenceException();
		}
		iVar2 = (int)pWVar4.Length;
		if (iVar2 < 1) {
			iVar3 = 0;
		}
		else {
			iVar5 = 0;
			iVar3 = 0;
			do {
				lVar1 = (long)iVar5;
				if (pWVar4[lVar1] == null) goto LAB_02c251cc;
				iVar5 = iVar5 + 1;
				iVar3 = iVar3 + (uint)pWVar4[lVar1].live;
			} while (iVar2 != iVar5);
		}
		return iVar3;
	}

	public int get_LivePools()
	{
		uint uVar1;
		int iVar2;
		ulong uVar3;
		long lVar4;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar5;
		bool *pbVar6;

		pWVar5 = this.pools;
		uVar1 = (uint)pWVar5.Length;
		uVar3 = (ulong)uVar1;
		if ((long)(uVar3 << 0x20) < 1) {
			iVar2 = 0;
		}
		else {
			iVar2 = 0;
			lVar4 = (long)(int)uVar1;
			pbVar6 = &pWVar5[0].live;
			do {
				lVar4 = lVar4 + -1;
				uVar3 = uVar3 - 1;
				if (*pbVar6 != false) {
					iVar2 = iVar2 + 1;
				}
				pbVar6 = pbVar6 + 0x38;
			} while (lVar4 != 0);
		}
		return iVar2;
	}

	public int get_MaxGibsCap()
	{
		if (this.gibs != null) {
			return (int)this.gibs.Length;
		}
		ThrowNullReferenceException();
	}

	public int get_MaxDecalsCap()
	{
		if (this.decals != null) {
			return (int)this.decals.Length;
		}
		ThrowNullReferenceException();
	}

	public int get_MaxStuckCap()
	{
		if (this.stuck != null) {
			return (int)this.stuck.Length;
		}
		ThrowNullReferenceException();
	}

	public int get_LiveParticles()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		UnityEngine_ParticleSystem_o *__this_00;
		int iVar6;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar7;
		UnityEngine_Object_o *x;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar8;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar9;
		uint uVar10;

		pWVar9 = this.bursts;
		if (pWVar9 != null) {
			uVar1 = (uint)pWVar9.Length;
			if ((int)uVar1 < 1) {
				iVar6 = 0;
			}
			else {
				uVar10 = 0;
				iVar6 = 0;
				do {
					if (uVar1 <= uVar10) goto LAB_02c25414;
					pWVar8 = pWVar9[(int)uVar10];
					if ((pWVar8 == null) || (pWVar8.mist == null)) goto LAB_02c25410;
					iVar3 = UnityEngine_ParticleSystem.get_particleCount(pWVar8.mist);
					if (pWVar8.drops == null) goto LAB_02c25410;
					iVar4 = UnityEngine_ParticleSystem.get_particleCount(pWVar8.drops);
					if (pWVar8.spray == null) goto LAB_02c25410;
					iVar5 = UnityEngine_ParticleSystem.get_particleCount(pWVar8.spray);
					uVar1 = (uint)pWVar9.Length;
					uVar10 = uVar10 + 1;
					iVar6 = iVar3 + iVar6 + iVar4 + iVar5;
				} while ((int)uVar10 < (int)uVar1);
			}
			pWVar7 = this.bleeders;
			if (pWVar7 != null) {
				uVar1 = (uint)pWVar7.Length;
				if (0 < (int)uVar1) {
					uVar10 = 0;
					do {
						if (uVar1 <= uVar10) {
		LAB_02c25414:
							ThrowIndexOutOfRangeException();
						}
						if ((pWVar7[(int)uVar10] == null) || (__this_00 = pWVar7[(int)uVar10].ps, __this_00 == null)) goto LAB_02c25410;
						iVar3 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
						uVar1 = (uint)pWVar7.Length;
						uVar10 = uVar10 + 1;
						iVar6 = iVar3 + iVar6;
					} while ((int)uVar10 < (int)uVar1);
				}
				x = this.hitDrops;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar2) {
					return iVar6;
				}
				if (this.hitDrops != null) {
					iVar3 = UnityEngine_ParticleSystem.get_particleCount(this.hitDrops);
					if (this.hitPuff != null) {
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(this.hitPuff);
						return iVar3 + iVar6 + iVar4;
					}
				}
			}
		}
		LAB_02c25410:
		ThrowNullReferenceException();
	}

	public int get_ParticleCap()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		UnityEngine_ParticleSystem_o *__this_00;
		int iVar6;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar7;
		UnityEngine_Object_o *x;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar8;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar9;
		uint uVar10;
		UnityEngine_ParticleSystem_MainModule_o UStack_38;

		UStack_38.m_ParticleSystem = 0x0;
		pWVar9 = this.bursts;
		if (pWVar9 != null) {
			uVar1 = (uint)pWVar9.Length;
			if ((int)uVar1 < 1) {
				iVar6 = 0;
			}
			else {
				uVar10 = 0;
				iVar6 = 0;
				do {
					if (uVar1 <= uVar10) goto LAB_02c25610;
					pWVar8 = pWVar9[(int)uVar10];
					if ((pWVar8 == null) || (pWVar8.mist == null)) goto LAB_02c2560c;
					UStack_38 = UnityEngine_ParticleSystem.get_main(pWVar8.mist);
					iVar3 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
					if (pWVar8.drops == null) goto LAB_02c2560c;
					UStack_38 = UnityEngine_ParticleSystem.get_main(pWVar8.drops);
					iVar4 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
					if (pWVar8.spray == null) goto LAB_02c2560c;
					UStack_38 = UnityEngine_ParticleSystem.get_main(pWVar8.spray);
					iVar5 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
					uVar1 = (uint)pWVar9.Length;
					uVar10 = uVar10 + 1;
					iVar6 = iVar3 + iVar6 + iVar4 + iVar5;
				} while ((int)uVar10 < (int)uVar1);
			}
			pWVar7 = this.bleeders;
			if (pWVar7 != null) {
				uVar1 = (uint)pWVar7.Length;
				if (0 < (int)uVar1) {
					uVar10 = 0;
					do {
						if (uVar1 <= uVar10) {
		LAB_02c25610:
							ThrowIndexOutOfRangeException();
						}
						if ((pWVar7[(int)uVar10] == null) || (__this_00 = pWVar7[(int)uVar10].ps, __this_00 == null)) goto LAB_02c2560c;
						UStack_38 = UnityEngine_ParticleSystem.get_main(__this_00);
						iVar3 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
						uVar1 = (uint)pWVar7.Length;
						uVar10 = uVar10 + 1;
						iVar6 = iVar3 + iVar6;
					} while ((int)uVar10 < (int)uVar1);
				}
				x = this.hitDrops;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar2) {
					return iVar6;
				}
				if (this.hitDrops != null) {
					UStack_38 = UnityEngine_ParticleSystem.get_main(this.hitDrops);
					iVar3 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
					if (this.hitPuff != null) {
						UStack_38 = UnityEngine_ParticleSystem.get_main(this.hitPuff);
						iVar4 = UnityEngine_ParticleSystem_MainModule.get_maxParticles(&UStack_38);
						return iVar3 + iVar6 + iVar4;
					}
				}
			}
		}
		LAB_02c2560c:
		ThrowNullReferenceException();
	}

	public int get_PoolObjects()
	{
		int iVar1;
		UnityEngine_Transform_o *pUVar2;

		pUVar2 = UnityEngine_Component.get_transform(this);
		if (pUVar2 != null) {
			if (pcRam0000000005e1b2d8 == (code *)0x0) {
				pcRam0000000005e1b2d8 = (code *)func_0x026009d0(&UNK_0115df8b /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			iVar1 = (*pcRam0000000005e1b2d8)(pUVar2);
			return iVar1;
		}
		ThrowNullReferenceException();
	}

	public int get_MaxBursts()
	{
		if (this.bursts != null) {
			return (int)this.bursts.Length;
		}
		ThrowNullReferenceException();
	}

	public static GoreFx Get()
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreHeadAsset_o *x;
		UnityEngine_Object_o *target;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar2;
		Wardraft_Combat_Gore_GoreFx_o *pWVar3;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_Gore_GoreFx.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
		LAB_02c2580c:
			return pWVar2.instance;
		}
		x = Wardraft_Combat_Gore_GoreHeadAsset.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return 0x0;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[GoreFx]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar3 =  UnityEngine_GameObject.AddComponent<object>(target, Method_UnityEngine_GameObject_AddComponent<GoreFx>__);
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo);
			}
			Wardraft_Combat_Gore_GoreFx.instance = pWVar3;
			func_0x026009b8(Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields,pWVar3);
			pWVar3 = Wardraft_Combat_Gore_GoreFx.instance;
			if (pWVar3 != null) {
				Wardraft_Combat_Gore_GoreFx.Init(pWVar3,method_00);
				pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
				pWVar2.Created = pWVar2.Created + 1;
				goto LAB_02c2580c;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Shutdown()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *obj;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar4;
		Wardraft_Combat_Gore_GoreFx_o *pWVar5;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Combat_Gore_GoreFx.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Combat_Gore_GoreFx.instance;
			obj =  UnityEngine_Component.get_gameObject(pWVar5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(obj);
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreFx.instance = 0x0;
		pWVar4 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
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

	private void Init()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar3;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar4;
		UnityEngine_Object_o *pUVar5;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar6;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *__this_00;
		System_String_o *pSVar7;
		UnityEngine_ParticleSystem_o *pUVar8;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar9;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar10;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar11;
		UnityEngine_GameObject_o *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Transform_o *pUVar14;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *__this_01;
		UnityEngine_MeshFilter_o *pUVar15;
		UnityEngine_MeshRenderer_o *pUVar16;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar17;
		UnityEngine_PhysicMaterial_o *__this_02;
		Wardraft_Combat_Gore_GoreFx_Gib_o *__this_03;
		UnityEngine_Rigidbody_o *pUVar18;
		UnityEngine_SphereCollider_o *__this_04;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar19;
		UnityEngine_Vector3_array *pUVar20;
		UnityEngine_Vector2_array *pUVar21;
		UnityEngine_Color32_array *pUVar22;
		System_Int32_array *pSVar23;
		UnityEngine_Vector4_array *pUVar24;
		UnityEngine_Renderer_o *__this_05;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar25;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *__this_06;
		MethodInfo *pMVar26;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		UnityEngine_Vector3_StaticFields *pUVar27;
		uint uVar28;
		long lVar29;
		int iVar30;
		int iVar31;
		ulong uVar32;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array **ppWVar33;
		Wardraft_Combat_Gore_GoreHeadAsset_o **ppWVar34;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array **ppWVar35;
		Wardraft_Combat_Gore_GoreFx_Stuck_array **ppWVar36;
		Wardraft_Combat_Gore_GoreFx_Gib_array **ppWVar37;
		Wardraft_Combat_Gore_GoreFx_Decal_array **ppWVar38;
		System_Int32_array **ppSVar39;
		UnityEngine_Mesh_o *__this_07;
		UnityEngine_Material_o *source;
		UnityEngine_Mesh_o **ppUVar40;
		Wardraft_Combat_Gore_GoreSettings_o **ppWVar41;
		UnityEngine_Vector3_array **ppUVar42;
		UnityEngine_MeshRenderer_o **ppUVar43;
		UnityEngine_Vector2_array **ppUVar44;
		UnityEngine_Rigidbody_o **ppUVar45;
		UnityEngine_Color32_array **ppUVar46;
		UnityEngine_Vector4_array **ppUVar47;
		undefined4 uVar48;
		undefined4 uVar49;
		float fVar50;
		undefined8 uVar51;
		UnityEngine_Bounds_o UStack_b0;
		uint uStack_98;
		uint uStack_94;
		uint uStack_88;
		uint uStack_84;

		uStack_88 = 0;
		uStack_84 = 0;
		uStack_98 = 0;
		uStack_94 = 0;
		pWVar3 = Wardraft_Combat_Gore_GoreSettings.Get();
		ppWVar41 = &this.S;
		*ppWVar41 = pWVar3;
		func_0x026009b8(ppWVar41,pWVar3);
		pWVar4 = Wardraft_Combat_Gore_GoreHeadAsset.Get();
		ppWVar34 = &this.A;
		*ppWVar34 = pWVar4;
		func_0x026009b8(ppWVar34,pWVar4);
		if (*ppWVar34 != null) {
			this.mistMat = (*ppWVar34).bloodParticle;
			func_0x026009b8(&this.mistMat);
			if (this.A != null) {
				source = this.A.bloodParticle;
				pUVar5 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar5,source);
				if (pUVar5 != null) {
					UnityEngine_Object.set_name(pUVar5,"GoreDrops");
					if (*ppWVar34 != null) {
						UnityEngine_Material.set_mainTexture(pUVar5, (*ppWVar34).dropTexture);
						this.dropMat = pUVar5;
						func_0x026009b8(&this.dropMat,pUVar5);
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this.legacy = Wardraft_Combat_Gore_GoreFx.LegacySplash;
						if (this.S != null) {
							iVar30 = this.S.maxBursts;
							if (iVar30 < 2) {
								iVar30 = 1;
							}
							pWVar6 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_BurstSlot___TypeInfo,iVar30);
							ppWVar35 = &this.bursts;
							*ppWVar35 = pWVar6;
							func_0x026009b8(ppWVar35,pWVar6);
							uStack_84 = 0;
							pWVar6 = *ppWVar35;
							uVar1 = uStack_84;
							while (uStack_84 = uVar1, pWVar6 != null)
							{
								if ((int)pWVar6.Length <= (int)uVar1) {
									pWVar9 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_PendingDecal___TypeInfo,0x80);
									this.pending = pWVar9;
									func_0x026009b8(&this.pending,pWVar9);
									if (this.legacy == false) {
										pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeDroplets(this,"HitDrops",0xf0,in_x3);
										this.hitDrops = pUVar8;
										func_0x026009b8();
										pUVar8 = Wardraft_Combat_Gore_GoreFx.MakePuff(this,"HitPuff",0x18,in_x3);
										this.hitPuff = pUVar8;
										func_0x026009b8();
									}
									if (*ppWVar41 != null) {
										iVar30 = (*ppWVar41).maxBleeders * 2;
										if (iVar30 < 3) {
											iVar30 = 2;
										}
										pWVar10 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_PoolGrow___TypeInfo,iVar30);
										this.pools = pWVar10;
										func_0x026009b8(&this.pools,pWVar10);
										if (this.S != null) {
											iVar30 = this.S.maxStuckBits;
											if (iVar30 < 2) {
												iVar30 = 1;
											}
											pWVar11 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_Stuck___TypeInfo,iVar30);
											ppWVar36 = &this.stuck;
											*ppWVar36 = pWVar11;
											func_0x026009b8(ppWVar36,pWVar11);
											uStack_88 = 0;
											pWVar11 = *ppWVar36;
											if (pWVar11 != null) goto LAB_02c25e7c;
										}
									}
									break;
								}
								bVar2 = this.legacy;
								__this_00 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_BurstSlot_TypeInfo);
								Wardraft_Combat_Gore_GoreFx_BurstSlot.ctor(__this_00);
								pSVar7 = System_Int32.ToString((int)&uStack_84);
								if (bVar2 == false) {
									pSVar7 = System_String.Concat("Puff",pSVar7);
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakePuff(this,pSVar7,0x1c,in_x3);
									if (__this_00 == null) break;
									__this_00.mist = pUVar8;
									func_0x026009b8();
									pSVar7 = System_Int32.ToString((int)&uStack_84);
									pSVar7 = System_String.Concat("Drops",pSVar7);
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeDroplets(this,pSVar7,200,in_x3);
									__this_00.drops = pUVar8;
									func_0x026009b8();
									pSVar7 = System_Int32.ToString((int)&uStack_84);
									pSVar7 = System_String.Concat("Spray",pSVar7);
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeDroplets(this,pSVar7,0x78,in_x3);
								}
								else {
									pMVar26 = 0x0;
									pSVar7 = System_String.Concat("Mist",pSVar7);
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeMist(this,pSVar7,pMVar26);
									if (__this_00 == null) break;
									__this_00.mist = pUVar8;
									func_0x026009b8();
									pSVar7 = System_Int32.ToString((int)&uStack_84);
									pSVar7 = System_String.Concat("Drops",pSVar7);
									in_x3 = 0x0;
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeDrops(this,pSVar7,0x96,1.0,false,in_x4);
									__this_00.drops = pUVar8;
									func_0x026009b8();
									pSVar7 = System_Int32.ToString((int)&uStack_84);
									pMVar26 = 0x0;
									pSVar7 = System_String.Concat("Spray",pSVar7);
									pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeSpray(this,pSVar7,pMVar26);
								}
								__this_00.spray = pUVar8;
								func_0x026009b8(&__this_00.spray,pUVar8);
								__this_00.owner = -1;
								if ((uint)pWVar6.Length <= uVar1) goto LAB_02c268d8;
								pWVar6[(int)uVar1] = __this_00;
								func_0x026009b8(pWVar6.m_Items + (int)uVar1,__this_00);
								uVar1 = uStack_84 + 1;
								pWVar6 = *ppWVar35;
							}
						}
					}
				}
			}
		}
		goto LAB_02c268a8;
		LAB_02c25e7c:
		if ((int)pWVar11.Length <= (int)uStack_88) {
			if (*ppWVar41 != null) {
				iVar30 = (*ppWVar41).maxGibs;
				if (iVar30 < 2) {
					iVar30 = 1;
				}
				pWVar17 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_Gib___TypeInfo,iVar30);
				ppWVar37 = &this.gibs;
				*ppWVar37 = pWVar17;
				func_0x026009b8(ppWVar37,pWVar17);
				__this_02 =  func_0x02600c80(UnityEngine_PhysicMaterial_TypeInfo);
				UnityEngine_PhysicMaterial.ctor(__this_02,"Gib");
				if (__this_02 != null) {
					UnityEngine_PhysicMaterial.set_bounciness(__this_02,0.2);
					UnityEngine_PhysicMaterial.set_dynamicFriction(__this_02,0.9);
					UnityEngine_PhysicMaterial.set_staticFriction(__this_02,1.0);
					UnityEngine_PhysicMaterial.set_bounceCombine(__this_02,2);
					uStack_94 = 0;
					pWVar17 = *ppWVar37;
					if (pWVar17 != null) goto LAB_02c260f4;
				}
			}
			goto LAB_02c268a8;
		}
		pSVar7 = System_Int32.ToString((int)&uStack_88);
		pSVar7 = System_String.Concat("Stuck",pSVar7);
		pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar12,pSVar7);
		if (pUVar12 == null) goto LAB_02c268a8;
		pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
		pUVar14 = UnityEngine_Component.get_transform(this);
		if (pUVar13 == null) goto LAB_02c268a8;
		UnityEngine_Transform.SetParent(pUVar13,pUVar14,false);
		__this_01 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_Stuck_TypeInfo);
		Wardraft_Combat_Gore_GoreFx_Stuck.ctor(__this_01);
		if (__this_01 == null) goto LAB_02c268a8;
		__this_01.go = pUVar12;
		func_0x026009b8(&__this_01.go,pUVar12);
		pUVar15 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
		__this_01.mf = pUVar15;
		func_0x026009b8();
		pUVar16 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
		ppUVar43 = &__this_01.mr;
		*ppUVar43 = pUVar16;
		func_0x026009b8(ppUVar43,pUVar16);
		if ((*ppWVar34 == null) || (*ppUVar43 == null)) goto LAB_02c268a8;
		UnityEngine_Renderer.set_sharedMaterial(*ppUVar43,(*ppWVar34).flesh);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_shadowCastingMode(*ppUVar43,0);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_receiveShadows(*ppUVar43,false);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar43,0);
		UnityEngine_GameObject.SetActive(pUVar12,false);
		pWVar11 = *ppWVar36;
		if (pWVar11 == null) goto LAB_02c268a8;
		if ((uint)pWVar11.Length <= uStack_88) goto LAB_02c268d8;
		pWVar11[(int)uStack_88] = __this_01;
		func_0x026009b8(pWVar11.m_Items + (int)uStack_88,__this_01);
		uStack_88 = uStack_88 + 1;
		pWVar11 = *ppWVar36;
		if (pWVar11 == null) goto LAB_02c268a8;
		goto LAB_02c25e7c;
		LAB_02c260f4:
		if ((int)pWVar17.Length <= (int)uStack_94) {
			if (*ppWVar41 != null) {
				iVar30 = (*ppWVar41).maxDecals;
				if (iVar30 < 5) {
					iVar30 = 4;
				}
				pWVar19 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_Decal___TypeInfo,iVar30);
				ppWVar38 = &this.decals;
				*ppWVar38 = pWVar19;
				func_0x026009b8(ppWVar38,pWVar19);
				if (*ppWVar38 != null) {
					uVar32 = (*ppWVar38).Length;
					iVar31 = (int)uVar32;
					iVar30 = iVar31 << 2;
					pUVar20 =  func_0x02600adc(UnityEngine_Vector3___TypeInfo,iVar30);
					ppUVar42 = &this.dv;
					*ppUVar42 = pUVar20;
					func_0x026009b8(ppUVar42,pUVar20);
					pUVar21 =  func_0x02600adc(UnityEngine_Vector2___TypeInfo,iVar30);
					ppUVar44 = &this.duv;
					*ppUVar44 = pUVar21;
					func_0x026009b8(ppUVar44,pUVar21);
					pUVar22 =  func_0x02600adc(UnityEngine_Color32___TypeInfo,iVar30);
					ppUVar46 = &this.dcol;
					*ppUVar46 = pUVar22;
					func_0x026009b8(ppUVar46,pUVar22);
					pSVar23 = func_0x02600adc(int___TypeInfo,iVar31 * 6);
					ppSVar39 = &this.dtri;
					*ppSVar39 = pSVar23;
					func_0x026009b8(ppSVar39,pSVar23);
					pUVar24 =  func_0x02600adc(UnityEngine_Vector4___TypeInfo,iVar30);
					ppUVar47 = &this.duv1;
					*ppUVar47 = pUVar24;
					func_0x026009b8(ppUVar47,pUVar24);
					if (iVar31 < 1) goto LAB_02c26554;
					pSVar23 = *ppSVar39;
					if (pSVar23 != null) {
						uVar1 = (uint)pSVar23.Length;
						lVar29 = 0;
						iVar30 = 3;
						goto LAB_02c264c4;
					}
				}
			}
			goto LAB_02c268a8;
		}
		pSVar7 = System_Int32.ToString((int)&uStack_94);
		pSVar7 = System_String.Concat("Gib",pSVar7);
		pUVar12 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar12,pSVar7);
		if (pUVar12 == null) goto LAB_02c268a8;
		UnityEngine_GameObject.set_layer(pUVar12,10);
		pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
		pUVar14 = UnityEngine_Component.get_transform(this);
		if (pUVar13 == null) goto LAB_02c268a8;
		UnityEngine_Transform.SetParent(pUVar13,pUVar14,false);
		__this_03 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_Gib_TypeInfo);
		Wardraft_Combat_Gore_GoreFx_Gib.ctor(__this_03);
		if (__this_03 == null) goto LAB_02c268a8;
		__this_03.go = pUVar12;
		func_0x026009b8(&__this_03.go,pUVar12);
		pUVar15 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
		__this_03.mf = pUVar15;
		func_0x026009b8();
		pUVar16 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
		ppUVar43 = &__this_03.mr;
		*ppUVar43 = pUVar16;
		func_0x026009b8(ppUVar43,pUVar16);
		pUVar18 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<Rigidbody>__);
		ppUVar45 = &__this_03.rb;
		*ppUVar45 = pUVar18;
		func_0x026009b8(ppUVar45,pUVar18);
		if ((*ppWVar34 == null) || (*ppUVar43 == null)) goto LAB_02c268a8;
		UnityEngine_Renderer.set_sharedMaterial(*ppUVar43,(*ppWVar34).flesh);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_shadowCastingMode(*ppUVar43,0);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_receiveShadows(*ppUVar43,false);
		if (*ppUVar43 == null) goto LAB_02c268a8;
		UnityEngine_Renderer.set_reflectionProbeUsage(*ppUVar43,0);
		__this_04 =  UnityEngine_GameObject.AddComponent<object>(pUVar12, Method_UnityEngine_GameObject_AddComponent<SphereCollider>__);
		if (__this_04 == null) goto LAB_02c268a8;
		UnityEngine_SphereCollider.set_radius(__this_04,0.012);
		UnityEngine_Collider.set_sharedMaterial(__this_04,__this_02);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_mass(*ppUVar45,0.08);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_drag(*ppUVar45,0.2);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_angularDrag(*ppUVar45,0.8);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_interpolation(*ppUVar45,1);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_collisionDetectionMode(*ppUVar45,3);
		if (*ppUVar45 == null) goto LAB_02c268a8;
		UnityEngine_Rigidbody.set_sleepThreshold(*ppUVar45,0.05);
		UnityEngine_GameObject.SetActive(pUVar12,false);
		pWVar17 = *ppWVar37;
		if (pWVar17 == null) goto LAB_02c268a8;
		if ((uint)pWVar17.Length <= uStack_94) goto LAB_02c268d8;
		pWVar17[(int)uStack_94] = __this_03;
		func_0x026009b8(pWVar17.m_Items + (int)uStack_94,__this_03);
		uStack_94 = uStack_94 + 1;
		pWVar17 = *ppWVar37;
		if (pWVar17 == null) goto LAB_02c268a8;
		goto LAB_02c260f4;
		while( true ) {
			pSVar23[(int)uVar28] = iVar30 + -3;
			if (uVar1 <= uVar28 + 1) goto LAB_02c268d8;
			pSVar23[(int)(uVar28 + 1)] = iVar30 + -2;
			if (uVar1 <= uVar28 + 2) goto LAB_02c268d8;
			pSVar23[(int)(uVar28 + 2)] = iVar30 + -1;
			if (uVar1 <= uVar28 + 3) goto LAB_02c268d8;
			pSVar23[(int)(uVar28 + 3)] = iVar30 + -3;
			if (uVar1 <= uVar28 + 4) goto LAB_02c268d8;
			pSVar23[(int)(uVar28 + 4)] = iVar30 + -1;
			if (uVar1 <= uVar28 + 5) goto LAB_02c268d8;
			lVar29 = lVar29 + 6;
			pSVar23[(int)(uVar28 + 5)] = iVar30;
			iVar30 = iVar30 + 4;
			if ((uVar32 & 0xffffffff) * 6 - lVar29 == 0) break;
		LAB_02c264c4:
			uVar28 = (uint)lVar29;
			if (uVar1 <= uVar28) goto LAB_02c268d8;
		}
		LAB_02c26554:
		pUVar5 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
		UnityEngine_Mesh.ctor(pUVar5);
		if (pUVar5 != null) {
			UnityEngine_Object.set_name(pUVar5,"GoreDecals");
			ppUVar40 = &this.decalMesh;
			*ppUVar40 = pUVar5;
			func_0x026009b8(ppUVar40,pUVar5);
			if (*ppUVar40 != null) {
				UnityEngine_Mesh.MarkDynamic(*ppUVar40);
				if (*ppUVar40 != null) {
					UnityEngine_Mesh.set_vertices(*ppUVar40,*ppUVar42);
					if (*ppUVar40 != null) {
						UnityEngine_Mesh.set_uv(*ppUVar40,*ppUVar44);
						if (*ppUVar40 != null) {
							UnityEngine_Mesh.set_colors32(*ppUVar40,*ppUVar46);
							if (*ppUVar40 != null) {
								UnityEngine_Mesh.SetUVs(*ppUVar40,1,*ppUVar47);
								if (*ppUVar40 != null) {
									UnityEngine_Mesh.set_triangles(*ppUVar40,*ppSVar39);
									__this_07 = *ppUVar40;
									pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar51._0_4_ = (pUVar27.zeroVector).x;
									uVar51._4_4_ = (pUVar27.zeroVector).y;
									fVar50 = (pUVar27.zeroVector).z;
									if (cRam0000000005e09063 == '\0') {
										func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
										cRam0000000005e09063 = '\x01';
										pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
									}
									if (__this_07 != null) {
										uVar48 = (pUVar27.oneVector).x;
										uVar49 = (pUVar27.oneVector).y;
										UStack_b0.m_Extents.x = (float)uVar48 * 100000.0 * 0.5;
										UStack_b0.m_Extents.y = (float)uVar49 * 100000.0 * 0.5;
										UStack_b0.m_Extents.z = (pUVar27.oneVector).z * 100000.0 * 0.5;
										UStack_b0.m_Center._0_8_ = uVar51;
										UStack_b0.m_Center.z = fVar50;
										UnityEngine_Mesh.set_bounds(__this_07,&UStack_b0);
										pUVar12 =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar12,"Decals");
										if (pUVar12 != null) {
											pUVar13 = UnityEngine_GameObject.get_transform(pUVar12);
											pUVar14 = UnityEngine_Component.get_transform(this);
											if (pUVar13 != null) {
												UnityEngine_Transform.SetParent(pUVar13,pUVar14,false);
												pUVar15 =  UnityEngine_GameObject.AddComponent<object>(pUVar12,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
												if (pUVar15 != null) {
													UnityEngine_MeshFilter.set_sharedMesh(pUVar15,*ppUVar40);
													__this_05 =  UnityEngine_GameObject.AddComponent<object>(pUVar12,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
													if ((*ppWVar34 != null) && (__this_05 != null)) {
														UnityEngine_Renderer.set_sharedMaterial(__this_05,(*ppWVar34).bloodDecal);
														UnityEngine_Renderer.set_shadowCastingMode(__this_05,0);
														UnityEngine_Renderer.set_receiveShadows(__this_05,false);
														if (*ppWVar41 != null) {
															iVar30 = (*ppWVar41).maxBleeders;
															if (iVar30 < 2) {
																iVar30 = 1;
															}
															pWVar25 =  func_0x02600adc(Wardraft_Combat_Gore_GoreFx_Bleeder___TypeInfo,iVar30);
															ppWVar33 = &this.bleeders;
															*ppWVar33 = pWVar25;
															func_0x026009b8(ppWVar33,pWVar25);
															uStack_98 = 0;
															pWVar25 = *ppWVar33;
															uVar1 = uStack_98;
															while (uStack_98 = uVar1, pWVar25 != null) {
																if ((int)pWVar25.Length <= (int)uVar1) {
																	return;
																}
																__this_06 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_Bleeder_TypeInfo);
																Wardraft_Combat_Gore_GoreFx_Bleeder.ctor(__this_06);
																pSVar7 = System_Int32.ToString((int)&uStack_98);
																pSVar7 = System_String.Concat("Bleed",pSVar7);
																pUVar8 = Wardraft_Combat_Gore_GoreFx.MakeDrops(this,pSVar7,0xa0,1.0,true,in_x4);
																if (__this_06 == null) break;
																__this_06.ps = pUVar8;
																func_0x026009b8(&__this_06.ps,pUVar8);
																__this_06.owner = -1;
																__this_06.pool = -1;
																if ((uint)pWVar25.Length <= uVar1) {
		LAB_02c268d8:
																	ThrowIndexOutOfRangeException();
																}
																pWVar25[(int)uVar1] = __this_06;
																func_0x026009b8(pWVar25.m_Items + (int)uVar1,__this_06);
																uVar1 = uStack_98 + 1;
																pWVar25 = *ppWVar33;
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
			}
		}
		LAB_02c268a8:
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeMist(string name)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_ParticleSystem_o *__this_02;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_Gradient_o *__this_03;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Renderer_o *__this_04;
		UnityEngine_Color_o min;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o max;
		undefined1 auStack_3a0 [40];
		UnityEngine_AnimationCurve_o *pUStack_378;
		UnityEngine_AnimationCurve_o *pUStack_370;
		UnityEngine_Color_o UStack_368;
		UnityEngine_Color_o UStack_358;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_340;
		UnityEngine_GradientAlphaKey_o UStack_308;
		UnityEngine_GradientAlphaKey_o UStack_300;
		UnityEngine_GradientAlphaKey_o UStack_2f8;
		UnityEngine_Color_o UStack_2f0;
		float fStack_2e0;
		UnityEngine_GradientColorKey_o UStack_2d8;
		UnityEngine_Color_o UStack_2c0;
		float fStack_2b0;
		UnityEngine_GradientColorKey_o UStack_2a8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_290;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_270;
		undefined1 auStack_250 [32];
		undefined1 auStack_230 [40];
		UnityEngine_Gradient_o *pUStack_208;
		UnityEngine_Gradient_o *pUStack_200;
		UnityEngine_Color_o UStack_1f8;
		UnityEngine_Color_o UStack_1e8;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_1d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_190;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_110;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule_o UStack_90;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_88;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_80;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_78;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_70;
		UnityEngine_ParticleSystem_MainModule_o UStack_68;

		UStack_70.m_ParticleSystem = 0x0;
		UStack_78.m_ParticleSystem = 0x0;
		UStack_80.m_ParticleSystem = 0x0;
		UStack_88.m_ParticleSystem = 0x0;
		UStack_90.m_ParticleSystem = 0x0;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
				if (__this_02 != null) {
					UnityEngine_ParticleSystem.Stop(__this_02,true,0);
					UStack_68 = UnityEngine_ParticleSystem.get_main(__this_02);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_68,false);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_68,false);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_68,0.2);
					UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_68,1);
					UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_68,0x3c);
					UStack_b0.m_CurveMin = 0x0;
					UStack_b0.m_Mode = 0;
					UStack_b0.m_CurveMultiplier = 0.0;
					UStack_b0.m_ConstantMin = 0.0;
					UStack_b0.m_ConstantMax = 0.0;
					UStack_b0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_b0,0.65,1.15);
					UStack_d0.m_CurveMin = UStack_b0.m_CurveMin;
					UStack_d0.m_Mode = UStack_b0.m_Mode;
					UStack_d0.m_CurveMultiplier = UStack_b0.m_CurveMultiplier;
					UStack_d0.m_ConstantMin = UStack_b0.m_ConstantMin;
					UStack_d0.m_ConstantMax = UStack_b0.m_ConstantMax;
					UStack_d0.m_CurveMax = UStack_b0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_68,&UStack_d0);
					UStack_f0.m_CurveMin = 0x0;
					UStack_f0.m_Mode = 0;
					UStack_f0.m_CurveMultiplier = 0.0;
					UStack_f0.m_ConstantMin = 0.0;
					UStack_f0.m_ConstantMax = 0.0;
					UStack_f0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_f0,0.6,3.4);
					UStack_110.m_CurveMin = UStack_f0.m_CurveMin;
					UStack_110.m_Mode = UStack_f0.m_Mode;
					UStack_110.m_CurveMultiplier = UStack_f0.m_CurveMultiplier;
					UStack_110.m_ConstantMin = UStack_f0.m_ConstantMin;
					UStack_110.m_ConstantMax = UStack_f0.m_ConstantMax;
					UStack_110.m_CurveMax = UStack_f0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_68,&UStack_110);
					UStack_130.m_CurveMin = 0x0;
					UStack_130.m_Mode = 0;
					UStack_130.m_CurveMultiplier = 0.0;
					UStack_130.m_ConstantMin = 0.0;
					UStack_130.m_ConstantMax = 0.0;
					UStack_130.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_130,0.2,0.6);
					UStack_150.m_CurveMin = UStack_130.m_CurveMin;
					UStack_150.m_Mode = UStack_130.m_Mode;
					UStack_150.m_CurveMultiplier = UStack_130.m_CurveMultiplier;
					UStack_150.m_ConstantMin = UStack_130.m_ConstantMin;
					UStack_150.m_ConstantMax = UStack_130.m_ConstantMax;
					UStack_150.m_CurveMax = UStack_130.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_68,&UStack_150);
					UStack_170.m_CurveMin = 0x0;
					UStack_170.m_Mode = 0;
					UStack_170.m_CurveMultiplier = 0.0;
					UStack_170.m_ConstantMin = 0.0;
					UStack_170.m_ConstantMax = 0.0;
					UStack_170.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,0.0,6.28);
					UStack_190.m_CurveMin = UStack_170.m_CurveMin;
					UStack_190.m_Mode = UStack_170.m_Mode;
					UStack_190.m_CurveMultiplier = UStack_170.m_CurveMultiplier;
					UStack_190.m_ConstantMin = UStack_170.m_ConstantMin;
					UStack_190.m_ConstantMax = UStack_170.m_ConstantMax;
					UStack_190.m_CurveMax = UStack_170.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_68,&UStack_190);
					UStack_1d0.m_ColorMin.r = 0.0;
					UStack_1d0.m_ColorMin.g = 0.0;
					UStack_1d0.m_GradientMax = 0x0;
					UStack_1d0.m_ColorMax.r = 0.0;
					UStack_1d0.m_ColorMax.g = 0.0;
					UStack_1d0.m_ColorMin.b = 0.0;
					UStack_1d0.m_ColorMin.a = 0.0;
					UStack_1d0.m_GradientMin = 0x0;
					UStack_1d0.m_Mode = 0;
					UStack_1d0._4_4_ = 0;
					UStack_1d0.m_ColorMax.b = 0.0;
					UStack_1d0.m_ColorMax.a = 0.0;
					min.b = 0.009;
					min.a = 1.0;
					min.r = 0.24;
					min.g = 0.012;
					max.b = 0.005;
					max.a = 0.95;
					max.r = 0.14;
					max.g = 0.006;
					UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_1d0,min,max);
					pUStack_208 = UStack_1d0.m_GradientMin;
					auStack_230._32_8_ = UStack_1d0._0_8_;
					UStack_1f8.r = UStack_1d0.m_ColorMin.r;
					UStack_1f8.g = UStack_1d0.m_ColorMin.g;
					pUStack_200 = UStack_1d0.m_GradientMax;
					UStack_1e8.r = UStack_1d0.m_ColorMax.r;
					UStack_1e8.g = UStack_1d0.m_ColorMax.g;
					UStack_1f8.b = UStack_1d0.m_ColorMin.b;
					UStack_1f8.a = UStack_1d0.m_ColorMin.a;
					UStack_1e8.b = UStack_1d0.m_ColorMax.b;
					UStack_1e8.a = UStack_1d0.m_ColorMax.a;
					UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_68,(auStack_230 + 0x20));
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_340,0.12);
					auStack_230._8_8_ = UStack_340.m_GradientMin;
					auStack_230._0_8_ = UStack_340._0_8_;
					auStack_230._24_4_ = UStack_340.m_ColorMin.r;
					auStack_230._28_4_ = UStack_340.m_ColorMin.g;
					auStack_230._16_8_ = UStack_340.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_68,auStack_230);
					UStack_70 = UnityEngine_ParticleSystem.get_emission(__this_02);
					UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_70,true);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_340,0.0);
					auStack_250._8_8_ = UStack_340.m_GradientMin;
					auStack_250._0_8_ = UStack_340._0_8_;
					auStack_250._24_4_ = UStack_340.m_ColorMin.r;
					auStack_250._28_4_ = UStack_340.m_ColorMin.g;
					auStack_250._16_8_ = UStack_340.m_GradientMax;
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_70,auStack_250);
					UStack_78 = UnityEngine_ParticleSystem.get_shape(__this_02);
					UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_78,true);
					UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_78,4);
					UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_78,22.0);
					UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_78,0.03);
					UStack_80 = UnityEngine_ParticleSystem.get_sizeOverLifetime(__this_02);
					UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_80,true);
					curve = UnityEngine_AnimationCurve.EaseInOut(0.0,0.6,1.0,1.6);
					UStack_270.m_CurveMin = 0x0;
					UStack_270.m_Mode = 0;
					UStack_270.m_CurveMultiplier = 0.0;
					UStack_270.m_ConstantMin = 0.0;
					UStack_270.m_ConstantMax = 0.0;
					UStack_270.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_270,1.0,curve);
					UStack_290.m_CurveMin = UStack_270.m_CurveMin;
					UStack_290.m_Mode = UStack_270.m_Mode;
					UStack_290.m_CurveMultiplier = UStack_270.m_CurveMultiplier;
					UStack_290.m_ConstantMin = UStack_270.m_ConstantMin;
					UStack_290.m_ConstantMax = UStack_270.m_ConstantMax;
					UStack_290.m_CurveMax = UStack_270.m_CurveMax;
					UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_80,&UStack_290);
					UStack_88 = UnityEngine_ParticleSystem.get_colorOverLifetime(__this_02);
					UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_88,true);
					__this_03 = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
					UnityEngine_Gradient.ctor(__this_03);
					colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
					UStack_2a8.color.r = 0.0;
					UStack_2a8.color.g = 0.0;
					UStack_2a8.color.b = 0.0;
					UStack_2a8.color.a = 0.0;
					UStack_2a8.time = 0.0;
					col.b = 1.0;
					col.a = 1.0;
					col.r = 1.0;
					col.g = 1.0;
					UnityEngine_GradientColorKey.ctor(&UStack_2a8,col,0.0);
					if (colorKeys != null) {
						UStack_2c0.b = UStack_2a8.color.b;
						UStack_2c0.a = UStack_2a8.color.a;
						UStack_2c0.r = UStack_2a8.color.r;
						UStack_2c0.g = UStack_2a8.color.g;
						fStack_2b0 = UStack_2a8.time;
						if (*(int *)(colorKeys + 0x18) != 0) {
							*(float *)(colorKeys + 0x30) = UStack_2a8.time;
							*(undefined8 *)(colorKeys + 0x28) = UStack_2a8.color._8_8_;
							*(undefined8 *)(colorKeys + 0x20) = UStack_2a8.color._0_8_;
							UStack_2d8.color.r = 0.0;
							UStack_2d8.color.g = 0.0;
							UStack_2d8.color.b = 0.0;
							UStack_2d8.color.a = 0.0;
							UStack_2d8.time = 0.0;
							col_00.b = 0.6;
							col_00.a = 1.0;
							col_00.r = 0.7;
							col_00.g = 0.6;
							UnityEngine_GradientColorKey.ctor(&UStack_2d8,col_00,1.0);
							fStack_2e0 = UStack_2d8.time;
							UStack_2f0.b = UStack_2d8.color.b;
							UStack_2f0.a = UStack_2d8.color.a;
							UStack_2f0.r = UStack_2d8.color.r;
							UStack_2f0.g = UStack_2d8.color.g;
							if (1 < *(uint *)(colorKeys + 0x18)) {
								*(float *)(colorKeys + 0x44) = UStack_2d8.time;
								*(undefined8 *)(colorKeys + 0x3c) = UStack_2d8.color._8_8_;
								*(undefined8 *)(colorKeys + 0x34) = UStack_2d8.color._0_8_;
								alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
								UStack_2f8.alpha = 0.0;
								UStack_2f8.time = 0.0;
								UnityEngine_GradientAlphaKey.ctor(&UStack_2f8,1.0,0.0);
								if (alphaKeys == null) goto LAB_02c2791c;
								if (*(int *)(alphaKeys + 0x18) != 0) {
									*(alphaKeys + 0x20) = UStack_2f8;
									UStack_300.alpha = 0.0;
									UStack_300.time = 0.0;
									UnityEngine_GradientAlphaKey.ctor(&UStack_300,0.85,0.5);
									if (1 < *(uint *)(alphaKeys + 0x18)) {
										*(alphaKeys + 0x28) = UStack_300;
										UStack_308.alpha = 0.0;
										UStack_308.time = 0.0;
										UnityEngine_GradientAlphaKey.ctor(&UStack_308,0.0,1.0);
										if (2 < *(uint *)(alphaKeys + 0x18)) {
											*(alphaKeys + 0x30) = UStack_308;
											if (__this_03 != null) {
												UnityEngine_Gradient.SetKeys(__this_03,colorKeys,alphaKeys);
												UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_340,__this_03);
												pUStack_378 = UStack_340.m_GradientMin;
												auStack_3a0._32_8_ = UStack_340._0_8_;
												UStack_368.r = UStack_340.m_ColorMin.r;
												UStack_368.g = UStack_340.m_ColorMin.g;
												pUStack_370 = UStack_340.m_GradientMax;
												UStack_358.r = UStack_340.m_ColorMax.r;
												UStack_358.g = UStack_340.m_ColorMax.g;
												UStack_368.b = UStack_340.m_ColorMin.b;
												UStack_368.a = UStack_340.m_ColorMin.a;
												UStack_358.b = UStack_340.m_ColorMax.b;
												UStack_358.a = UStack_340.m_ColorMax.a;
												UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_88, (auStack_3a0 + 0x20));
												UStack_90 = UnityEngine_ParticleSystem.get_limitVelocityOverLifetime(__this_02);
												UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_enabled(&UStack_90,true);
												UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_dampen(&UStack_90,0.45);
												UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_340,0.22);
												auStack_3a0._8_8_ = UStack_340.m_GradientMin;
												auStack_3a0._0_8_ = UStack_340._0_8_;
												auStack_3a0._24_4_ = UStack_340.m_ColorMin.r;
												auStack_3a0._28_4_ = UStack_340.m_ColorMin.g;
												auStack_3a0._16_8_ = UStack_340.m_GradientMax;
												UnityEngine_ParticleSystem_LimitVelocityOverLifetimeModule.set_limit(&UStack_90,auStack_3a0);
												__this_04 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
												if (__this_04 != null) {
													UnityEngine_Renderer.set_sharedMaterial(__this_04,this.mistMat);
													UnityEngine_ParticleSystemRenderer.set_renderMode(__this_04,0);
													UnityEngine_Renderer.set_shadowCastingMode(__this_04,0);
													UnityEngine_Renderer.set_receiveShadows(__this_04,false);
													UnityEngine_ParticleSystemRenderer.set_maxParticleSize(__this_04,0.6);
													return __this_02;
												}
											}
											goto LAB_02c2791c;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_02c2791c:
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeSpray(string name)
	{
		int max;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystemRenderer_o *__this_01;
		MethodInfo *in_x4;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_90;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_70;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_50;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_30;
		UnityEngine_ParticleSystem_MainModule_o UStack_28;

		UStack_30.m_ParticleSystem = 0x0;
		if (this.S != null) {
			max = this.S.bigSprayDrops + 0x14;
			if (max < 0x3d) {
				max = 0x3c;
			}
			__this_00 = Wardraft_Combat_Gore_GoreFx.MakeDrops(this,name,max,1.0,false,in_x4);
			if (__this_00 != null) {
				UStack_28 = UnityEngine_ParticleSystem.get_main(__this_00);
				UStack_50.m_CurveMin = 0x0;
				UStack_50.m_Mode = 0;
				UStack_50.m_CurveMultiplier = 0.0;
				UStack_50.m_ConstantMin = 0.0;
				UStack_50.m_ConstantMax = 0.0;
				UStack_50.m_CurveMax = 0x0;
				UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_50,4.5,11.0);
				UStack_70.m_CurveMin = UStack_50.m_CurveMin;
				UStack_70.m_Mode = UStack_50.m_Mode;
				UStack_70.m_CurveMultiplier = UStack_50.m_CurveMultiplier;
				UStack_70.m_ConstantMin = UStack_50.m_ConstantMin;
				UStack_70.m_ConstantMax = UStack_50.m_ConstantMax;
				UStack_70.m_CurveMax = UStack_50.m_CurveMax;
				UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_28,&UStack_70);
				UStack_90.m_CurveMin = 0x0;
				UStack_90.m_Mode = 0;
				UStack_90.m_CurveMultiplier = 0.0;
				UStack_90.m_ConstantMin = 0.0;
				UStack_90.m_ConstantMax = 0.0;
				UStack_90.m_CurveMax = 0x0;
				UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_90,0.5,1.1);
				UStack_b0.m_CurveMin = UStack_90.m_CurveMin;
				UStack_b0.m_Mode = UStack_90.m_Mode;
				UStack_b0.m_CurveMultiplier = UStack_90.m_CurveMultiplier;
				UStack_b0.m_ConstantMin = UStack_90.m_ConstantMin;
				UStack_b0.m_ConstantMax = UStack_90.m_ConstantMax;
				UStack_b0.m_CurveMax = UStack_90.m_CurveMax;
				UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_28,&UStack_b0);
				UStack_d0.m_CurveMin = 0x0;
				UStack_d0.m_Mode = 0;
				UStack_d0.m_CurveMultiplier = 0.0;
				UStack_d0.m_ConstantMin = 0.0;
				UStack_d0.m_ConstantMax = 0.0;
				UStack_d0.m_CurveMax = 0x0;
				UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_d0,0.005,0.016);
				UStack_f0.m_CurveMin = UStack_d0.m_CurveMin;
				UStack_f0.m_Mode = UStack_d0.m_Mode;
				UStack_f0.m_CurveMultiplier = UStack_d0.m_CurveMultiplier;
				UStack_f0.m_ConstantMin = UStack_d0.m_ConstantMin;
				UStack_f0.m_ConstantMax = UStack_d0.m_ConstantMax;
				UStack_f0.m_CurveMax = UStack_d0.m_CurveMax;
				UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_28,&UStack_f0);
				UStack_30 = UnityEngine_ParticleSystem.get_shape(__this_00);
				UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_30,17.0);
				UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_30,0.04);
				__this_01 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
				if (__this_01 != null) {
					UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_01,0.009);
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeDrops(string name, int max, float gravity, bool stream = False)
	{
		float min;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_ParticleSystem_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		float fVar1;
		float fVar2;
		UnityEngine_Color_o min_00;
		UnityEngine_Color_o max_00;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_210;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1d0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_1b0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_170;
		undefined1 auStack_130 [32];
		undefined1 auStack_110 [32];
		undefined1 auStack_f0 [40];
		UnityEngine_Gradient_o *pUStack_c8;
		UnityEngine_Gradient_o *pUStack_c0;
		undefined1 auStack_b8 [16];
		UnityEngine_Gradient_o *pUStack_a8;
		UnityEngine_Gradient_o *pUStack_a0;
		UnityEngine_Color_o UStack_98;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_88;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_80;
		UnityEngine_ParticleSystem_MainModule_o UStack_78;

		UStack_88.m_ParticleSystem = 0x0;
		UStack_80.m_ParticleSystem = 0x0;
		pUStack_a8 = 0x0;
		auStack_b8._8_8_ = 0;
		UStack_98.r = 0.0;
		UStack_98.g = 0.0;
		pUStack_a0 = 0x0;
		pUStack_c8 = 0x0;
		auStack_f0._32_8_ = 0;
		auStack_b8._0_4_ = 0.0;
		auStack_b8._4_4_ = 0.0;
		pUStack_c0 = 0x0;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
				if (__this_02 != null) {
					UnityEngine_ParticleSystem.Stop(__this_02,true,0);
					UStack_78 = UnityEngine_ParticleSystem.get_main(__this_02);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_78,false);
					fVar1 = 1.0;
					if (!stream) {
						fVar1 = 0.15;
					}
					fVar2 = 0.9;
					min = 0.5;
					if (!stream) {
						fVar2 = 1.3;
						min = 0.6;
					}
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_78,stream);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_78,fVar1);
					UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_78,1);
					UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_78,max);
					UStack_170.m_GradientMin = 0x0;
					UStack_170.m_Mode = 0;
					UStack_170._4_4_ = 0;
					UStack_170.m_ColorMin.r = 0.0;
					UStack_170.m_ColorMin.g = 0.0;
					UStack_170.m_GradientMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,min,fVar2);
					auStack_f0._8_8_ = UStack_170.m_GradientMin;
					auStack_f0._0_8_ = UStack_170._0_8_;
					auStack_f0._24_4_ = UStack_170.m_ColorMin.r;
					auStack_f0._28_4_ = UStack_170.m_ColorMin.g;
					auStack_f0._16_8_ = UStack_170.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_78,auStack_f0);
					if (stream) {
						UStack_170.m_GradientMin = 0x0;
						UStack_170.m_Mode = 0;
						UStack_170._4_4_ = 0;
						UStack_170.m_ColorMin.r = 0.0;
						UStack_170.m_ColorMin.g = 0.0;
						UStack_170.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,0.6,1.6);
						pUStack_a8 = UStack_170.m_GradientMin;
						auStack_b8._8_8_ = UStack_170._0_8_;
						UStack_98.r = UStack_170.m_ColorMin.r;
						UStack_98.g = UStack_170.m_ColorMin.g;
						pUStack_a0 = UStack_170.m_GradientMax;
						auStack_110._8_8_ = UStack_170.m_GradientMin;
						auStack_110._0_8_ = UStack_170._0_8_;
						auStack_110._24_4_ = UStack_170.m_ColorMin.r;
						auStack_110._28_4_ = UStack_170.m_ColorMin.g;
						auStack_110._16_8_ = UStack_170.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_78,auStack_110);
						UStack_170.m_GradientMin = 0x0;
						UStack_170.m_Mode = 0;
						UStack_170._4_4_ = 0;
						UStack_170.m_ColorMin.r = 0.0;
						UStack_170.m_ColorMin.g = 0.0;
						UStack_170.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,0.006,0.013);
						fVar1 = 0.008;
						fVar2 = 9.0;
					}
					else {
						UStack_170.m_GradientMin = 0x0;
						UStack_170.m_Mode = 0;
						UStack_170._4_4_ = 0;
						UStack_170.m_ColorMin.r = 0.0;
						UStack_170.m_ColorMin.g = 0.0;
						UStack_170.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,2.2,6.5);
						pUStack_a8 = UStack_170.m_GradientMin;
						auStack_b8._8_8_ = UStack_170._0_8_;
						UStack_98.r = UStack_170.m_ColorMin.r;
						UStack_98.g = UStack_170.m_ColorMin.g;
						pUStack_a0 = UStack_170.m_GradientMax;
						auStack_110._8_8_ = UStack_170.m_GradientMin;
						auStack_110._0_8_ = UStack_170._0_8_;
						auStack_110._24_4_ = UStack_170.m_ColorMin.r;
						auStack_110._28_4_ = UStack_170.m_ColorMin.g;
						auStack_110._16_8_ = UStack_170.m_GradientMax;
						UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_78,auStack_110);
						UStack_170.m_GradientMin = 0x0;
						UStack_170.m_Mode = 0;
						UStack_170._4_4_ = 0;
						UStack_170.m_ColorMin.r = 0.0;
						UStack_170.m_ColorMin.g = 0.0;
						UStack_170.m_GradientMax = 0x0;
						UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_170,0.004,0.011);
						fVar1 = 0.03;
						fVar2 = 30.0;
					}
					pUStack_c8 = UStack_170.m_GradientMin;
					auStack_f0._32_8_ = UStack_170._0_8_;
					auStack_b8._0_4_ = UStack_170.m_ColorMin.r;
					auStack_b8._4_4_ = UStack_170.m_ColorMin.g;
					pUStack_c0 = UStack_170.m_GradientMax;
					auStack_130._8_8_ = UStack_170.m_GradientMin;
					auStack_130._0_8_ = UStack_170._0_8_;
					auStack_130._24_4_ = UStack_170.m_ColorMin.r;
					auStack_130._28_4_ = UStack_170.m_ColorMin.g;
					auStack_130._16_8_ = UStack_170.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_78,auStack_130);
					UStack_170.m_ColorMin.r = 0.0;
					UStack_170.m_ColorMin.g = 0.0;
					UStack_170.m_GradientMax = 0x0;
					UStack_170.m_ColorMax.r = 0.0;
					UStack_170.m_ColorMax.g = 0.0;
					UStack_170.m_ColorMin.b = 0.0;
					UStack_170.m_ColorMin.a = 0.0;
					UStack_170.m_GradientMin = 0x0;
					UStack_170.m_Mode = 0;
					UStack_170._4_4_ = 0;
					UStack_170.m_ColorMax.b = 0.0;
					UStack_170.m_ColorMax.a = 0.0;
					min_00.b = 0.01;
					min_00.a = 1.0;
					min_00.r = 0.26;
					min_00.g = 0.015;
					max_00.b = 0.006;
					max_00.a = 1.0;
					max_00.r = 0.16;
					max_00.g = 0.008;
					UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_170,min_00,max_00);
					UStack_1b0.m_GradientMin = UStack_170.m_GradientMin;
					UStack_1b0.m_Mode = UStack_170.m_Mode;
					UStack_1b0._4_4_ = UStack_170._4_4_;
					UStack_1b0.m_ColorMin.r = UStack_170.m_ColorMin.r;
					UStack_1b0.m_ColorMin.g = UStack_170.m_ColorMin.g;
					UStack_1b0.m_GradientMax = UStack_170.m_GradientMax;
					UStack_1b0.m_ColorMax.r = UStack_170.m_ColorMax.r;
					UStack_1b0.m_ColorMax.g = UStack_170.m_ColorMax.g;
					UStack_1b0.m_ColorMin.b = UStack_170.m_ColorMin.b;
					UStack_1b0.m_ColorMin.a = UStack_170.m_ColorMin.a;
					UStack_1b0.m_ColorMax.b = UStack_170.m_ColorMax.b;
					UStack_1b0.m_ColorMax.a = UStack_170.m_ColorMax.a;
					UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_78,&UStack_1b0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1d0,gravity);
					UStack_1f0.m_CurveMin = UStack_1d0.m_CurveMin;
					UStack_1f0.m_Mode = UStack_1d0.m_Mode;
					UStack_1f0.m_CurveMultiplier = UStack_1d0.m_CurveMultiplier;
					UStack_1f0.m_ConstantMin = UStack_1d0.m_ConstantMin;
					UStack_1f0.m_ConstantMax = UStack_1d0.m_ConstantMax;
					UStack_1f0.m_CurveMax = UStack_1d0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_78,&UStack_1f0);
					UStack_80 = UnityEngine_ParticleSystem.get_emission(__this_02);
					UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_80,true);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1d0,0.0);
					UStack_210.m_CurveMin = UStack_1d0.m_CurveMin;
					UStack_210.m_Mode = UStack_1d0.m_Mode;
					UStack_210.m_CurveMultiplier = UStack_1d0.m_CurveMultiplier;
					UStack_210.m_ConstantMin = UStack_1d0.m_ConstantMin;
					UStack_210.m_ConstantMax = UStack_1d0.m_ConstantMax;
					UStack_210.m_CurveMax = UStack_1d0.m_CurveMax;
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_80,&UStack_210);
					UStack_88 = UnityEngine_ParticleSystem.get_shape(__this_02);
					UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_88,true);
					UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_88,4);
					UnityEngine_ParticleSystem_ShapeModule.set_angle(&UStack_88,fVar2);
					UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_88,fVar1);
					__this_03 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
					if (__this_03 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_03,this.dropMat);
						UnityEngine_ParticleSystemRenderer.set_renderMode(__this_03,1);
						UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_03,0.006);
						UnityEngine_ParticleSystemRenderer.set_lengthScale(__this_03,1.2);
						UnityEngine_Renderer.set_shadowCastingMode(__this_03,0);
						UnityEngine_Renderer.set_receiveShadows(__this_03,false);
						return __this_02;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private ParticleSystem MakePuff(string name, int max)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_ParticleSystem_o *__this_02;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_Gradient_o *__this_03;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Renderer_o *__this_04;
		UnityEngine_Color_o min;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o max_00;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_370;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_330;
		UnityEngine_GradientAlphaKey_o UStack_2f8;
		UnityEngine_GradientAlphaKey_o UStack_2f0;
		UnityEngine_GradientAlphaKey_o UStack_2e8;
		UnityEngine_Color_o UStack_2e0;
		float fStack_2d0;
		UnityEngine_GradientColorKey_o UStack_2c8;
		UnityEngine_Color_o UStack_2b0;
		float fStack_2a0;
		UnityEngine_GradientColorKey_o UStack_298;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_280;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_260;
		undefined1 auStack_240 [32];
		undefined1 auStack_220 [40];
		UnityEngine_Gradient_o *pUStack_1f8;
		UnityEngine_Gradient_o *pUStack_1f0;
		UnityEngine_Color_o UStack_1e8;
		UnityEngine_Color_o UStack_1d8;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_1c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_180;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_160;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_140;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_120;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_100;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_78;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_70;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_68;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_58;

		UStack_60.m_ParticleSystem = 0x0;
		UStack_68.m_ParticleSystem = 0x0;
		UStack_70.m_ParticleSystem = 0x0;
		UStack_78.m_ParticleSystem = 0x0;
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if (__this_00 != null) {
			__this_01 = UnityEngine_GameObject.get_transform(__this_00);
			parent = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,parent,false);
				__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
				if (__this_02 != null) {
					UnityEngine_ParticleSystem.Stop(__this_02,true,0);
					UStack_58 = UnityEngine_ParticleSystem.get_main(__this_02);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_58,false);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_58,false);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_58,0.1);
					UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_58,1);
					UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_58,max);
					UStack_a0.m_CurveMin = 0x0;
					UStack_a0.m_Mode = 0;
					UStack_a0.m_CurveMultiplier = 0.0;
					UStack_a0.m_ConstantMin = 0.0;
					UStack_a0.m_ConstantMax = 0.0;
					UStack_a0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_a0,0.1,0.2);
					UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
					UStack_c0.m_Mode = UStack_a0.m_Mode;
					UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
					UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
					UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
					UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_58,&UStack_c0);
					UStack_e0.m_CurveMin = 0x0;
					UStack_e0.m_Mode = 0;
					UStack_e0.m_CurveMultiplier = 0.0;
					UStack_e0.m_ConstantMin = 0.0;
					UStack_e0.m_ConstantMax = 0.0;
					UStack_e0.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_e0,1.5,4.0);
					UStack_100.m_CurveMin = UStack_e0.m_CurveMin;
					UStack_100.m_Mode = UStack_e0.m_Mode;
					UStack_100.m_CurveMultiplier = UStack_e0.m_CurveMultiplier;
					UStack_100.m_ConstantMin = UStack_e0.m_ConstantMin;
					UStack_100.m_ConstantMax = UStack_e0.m_ConstantMax;
					UStack_100.m_CurveMax = UStack_e0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_58,&UStack_100);
					UStack_120.m_CurveMin = 0x0;
					UStack_120.m_Mode = 0;
					UStack_120.m_CurveMultiplier = 0.0;
					UStack_120.m_ConstantMin = 0.0;
					UStack_120.m_ConstantMax = 0.0;
					UStack_120.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_120,0.03,0.08);
					UStack_140.m_CurveMin = UStack_120.m_CurveMin;
					UStack_140.m_Mode = UStack_120.m_Mode;
					UStack_140.m_CurveMultiplier = UStack_120.m_CurveMultiplier;
					UStack_140.m_ConstantMin = UStack_120.m_ConstantMin;
					UStack_140.m_ConstantMax = UStack_120.m_ConstantMax;
					UStack_140.m_CurveMax = UStack_120.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_58,&UStack_140);
					UStack_160.m_CurveMin = 0x0;
					UStack_160.m_Mode = 0;
					UStack_160.m_CurveMultiplier = 0.0;
					UStack_160.m_ConstantMin = 0.0;
					UStack_160.m_ConstantMax = 0.0;
					UStack_160.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_160,0.0,6.28);
					UStack_180.m_CurveMin = UStack_160.m_CurveMin;
					UStack_180.m_Mode = UStack_160.m_Mode;
					UStack_180.m_CurveMultiplier = UStack_160.m_CurveMultiplier;
					UStack_180.m_ConstantMin = UStack_160.m_ConstantMin;
					UStack_180.m_ConstantMax = UStack_160.m_ConstantMax;
					UStack_180.m_CurveMax = UStack_160.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_58,&UStack_180);
					UStack_1c0.m_ColorMin.r = 0.0;
					UStack_1c0.m_ColorMin.g = 0.0;
					UStack_1c0.m_GradientMax = 0x0;
					UStack_1c0.m_ColorMax.r = 0.0;
					UStack_1c0.m_ColorMax.g = 0.0;
					UStack_1c0.m_ColorMin.b = 0.0;
					UStack_1c0.m_ColorMin.a = 0.0;
					UStack_1c0.m_GradientMin = 0x0;
					UStack_1c0.m_Mode = 0;
					UStack_1c0._4_4_ = 0;
					UStack_1c0.m_ColorMax.b = 0.0;
					UStack_1c0.m_ColorMax.a = 0.0;
					min.b = 0.008;
					min.a = 0.85;
					min.r = 0.22;
					min.g = 0.012;
					max_00.b = 0.004;
					max_00.a = 0.75;
					max_00.r = 0.13;
					max_00.g = 0.006;
					UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_1c0,min,max_00);
					pUStack_1f8 = UStack_1c0.m_GradientMin;
					auStack_220._32_8_ = UStack_1c0._0_8_;
					UStack_1e8.r = UStack_1c0.m_ColorMin.r;
					UStack_1e8.g = UStack_1c0.m_ColorMin.g;
					pUStack_1f0 = UStack_1c0.m_GradientMax;
					UStack_1d8.r = UStack_1c0.m_ColorMax.r;
					UStack_1d8.g = UStack_1c0.m_ColorMax.g;
					UStack_1e8.b = UStack_1c0.m_ColorMin.b;
					UStack_1e8.a = UStack_1c0.m_ColorMin.a;
					UStack_1d8.b = UStack_1c0.m_ColorMax.b;
					UStack_1d8.a = UStack_1c0.m_ColorMax.a;
					UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_58,(auStack_220 + 0x20));
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_330,0.4);
					auStack_220._8_8_ = UStack_330.m_GradientMin;
					auStack_220._0_8_ = UStack_330._0_8_;
					auStack_220._24_4_ = UStack_330.m_ColorMin.r;
					auStack_220._28_4_ = UStack_330.m_ColorMin.g;
					auStack_220._16_8_ = UStack_330.m_GradientMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_58,auStack_220);
					UStack_60 = UnityEngine_ParticleSystem.get_emission(__this_02);
					UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_60,true);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_330,0.0);
					auStack_240._8_8_ = UStack_330.m_GradientMin;
					auStack_240._0_8_ = UStack_330._0_8_;
					auStack_240._24_4_ = UStack_330.m_ColorMin.r;
					auStack_240._28_4_ = UStack_330.m_ColorMin.g;
					auStack_240._16_8_ = UStack_330.m_GradientMax;
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_60,auStack_240);
					UStack_68 = UnityEngine_ParticleSystem.get_shape(__this_02);
					UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_68,false);
					UStack_70 = UnityEngine_ParticleSystem.get_sizeOverLifetime(__this_02);
					UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_70,true);
					curve = UnityEngine_AnimationCurve.EaseInOut(0.0,0.5,1.0,1.7);
					UStack_260.m_CurveMin = 0x0;
					UStack_260.m_Mode = 0;
					UStack_260.m_CurveMultiplier = 0.0;
					UStack_260.m_ConstantMin = 0.0;
					UStack_260.m_ConstantMax = 0.0;
					UStack_260.m_CurveMax = 0x0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_260,1.0,curve);
					UStack_280.m_CurveMin = UStack_260.m_CurveMin;
					UStack_280.m_Mode = UStack_260.m_Mode;
					UStack_280.m_CurveMultiplier = UStack_260.m_CurveMultiplier;
					UStack_280.m_ConstantMin = UStack_260.m_ConstantMin;
					UStack_280.m_ConstantMax = UStack_260.m_ConstantMax;
					UStack_280.m_CurveMax = UStack_260.m_CurveMax;
					UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_70,&UStack_280);
					UStack_78 = UnityEngine_ParticleSystem.get_colorOverLifetime(__this_02);
					UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_78,true);
					__this_03 = func_0x02600c80(UnityEngine_Gradient_TypeInfo);
					UnityEngine_Gradient.ctor(__this_03);
					colorKeys =  func_0x02600adc(UnityEngine_GradientColorKey___TypeInfo,2);
					UStack_298.color.r = 0.0;
					UStack_298.color.g = 0.0;
					UStack_298.color.b = 0.0;
					UStack_298.color.a = 0.0;
					UStack_298.time = 0.0;
					col.b = 1.0;
					col.a = 1.0;
					col.r = 1.0;
					col.g = 1.0;
					UnityEngine_GradientColorKey.ctor(&UStack_298,col,0.0);
					if (colorKeys != null) {
						UStack_2b0.b = UStack_298.color.b;
						UStack_2b0.a = UStack_298.color.a;
						UStack_2b0.r = UStack_298.color.r;
						UStack_2b0.g = UStack_298.color.g;
						fStack_2a0 = UStack_298.time;
						if (*(int *)(colorKeys + 0x18) != 0) {
							*(undefined8 *)(colorKeys + 0x28) = UStack_298.color._8_8_;
							*(undefined8 *)(colorKeys + 0x20) = UStack_298.color._0_8_;
							*(float *)(colorKeys + 0x30) = UStack_298.time;
							UStack_2c8.color.r = 0.0;
							UStack_2c8.color.g = 0.0;
							UStack_2c8.color.b = 0.0;
							UStack_2c8.color.a = 0.0;
							UStack_2c8.time = 0.0;
							col_00.b = 1.0;
							col_00.a = 1.0;
							col_00.r = 1.0;
							col_00.g = 1.0;
							UnityEngine_GradientColorKey.ctor(&UStack_2c8,col_00,1.0);
							fStack_2d0 = UStack_2c8.time;
							UStack_2e0.b = UStack_2c8.color.b;
							UStack_2e0.a = UStack_2c8.color.a;
							UStack_2e0.r = UStack_2c8.color.r;
							UStack_2e0.g = UStack_2c8.color.g;
							if (1 < *(uint *)(colorKeys + 0x18)) {
								*(float *)(colorKeys + 0x44) = UStack_2c8.time;
								*(undefined8 *)(colorKeys + 0x3c) = UStack_2c8.color._8_8_;
								*(undefined8 *)(colorKeys + 0x34) = UStack_2c8.color._0_8_;
								alphaKeys =  func_0x02600adc(UnityEngine_GradientAlphaKey___TypeInfo,3);
								UStack_2e8.alpha = 0.0;
								UStack_2e8.time = 0.0;
								UnityEngine_GradientAlphaKey.ctor(&UStack_2e8,0.9,0.0);
								if (alphaKeys == null) goto LAB_02c27054;
								if (*(int *)(alphaKeys + 0x18) != 0) {
									*(alphaKeys + 0x20) = UStack_2e8;
									UStack_2f0.alpha = 0.0;
									UStack_2f0.time = 0.0;
									UnityEngine_GradientAlphaKey.ctor(&UStack_2f0,0.35,0.45);
									if (1 < *(uint *)(alphaKeys + 0x18)) {
										*(alphaKeys + 0x28) = UStack_2f0;
										UStack_2f8.alpha = 0.0;
										UStack_2f8.time = 0.0;
										UnityEngine_GradientAlphaKey.ctor(&UStack_2f8,0.0,1.0);
										if (2 < *(uint *)(alphaKeys + 0x18)) {
											*(alphaKeys + 0x30) = UStack_2f8;
											if (__this_03 != null) {
												UnityEngine_Gradient.SetKeys(__this_03,colorKeys,alphaKeys);
												UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_330,__this_03);
												UStack_370.m_GradientMin = UStack_330.m_GradientMin;
												UStack_370.m_Mode = UStack_330.m_Mode;
												UStack_370._4_4_ = UStack_330._4_4_;
												UStack_370.m_ColorMin.r = UStack_330.m_ColorMin.r;
												UStack_370.m_ColorMin.g = UStack_330.m_ColorMin.g;
												UStack_370.m_GradientMax = UStack_330.m_GradientMax;
												UStack_370.m_ColorMax.r = UStack_330.m_ColorMax.r;
												UStack_370.m_ColorMax.g = UStack_330.m_ColorMax.g;
												UStack_370.m_ColorMin.b = UStack_330.m_ColorMin.b;
												UStack_370.m_ColorMin.a = UStack_330.m_ColorMin.a;
												UStack_370.m_ColorMax.b = UStack_330.m_ColorMax.b;
												UStack_370.m_ColorMax.a = UStack_330.m_ColorMax.a;
												UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_78,&UStack_370);
												__this_04 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
												if (__this_04 != null) {
													UnityEngine_Renderer.set_sharedMaterial(__this_04,this.mistMat);
													UnityEngine_ParticleSystemRenderer.set_renderMode(__this_04,0);
													UnityEngine_Renderer.set_shadowCastingMode(__this_04,0);
													UnityEngine_Renderer.set_receiveShadows(__this_04,false);
													UnityEngine_ParticleSystemRenderer.set_maxParticleSize(__this_04,0.12);
													return __this_02;
												}
											}
											goto LAB_02c27054;
										}
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_02c27054:
		ThrowNullReferenceException();
	}

	private ParticleSystem MakeDroplets(string name, int max)
	{
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystemRenderer_o *__this_01;
		MethodInfo *in_x4;
		UnityEngine_Color_o min;
		UnityEngine_Color_o max_00;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_e0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_a0;
		undefined1 auStack_60 [40];
		UnityEngine_ParticleSystem_ShapeModule_o UStack_38;
		UnityEngine_ParticleSystem_MainModule_o UStack_28;

		UStack_38.m_ParticleSystem = 0x0;
		__this_00 = Wardraft_Combat_Gore_GoreFx.MakeDrops(this,name,max,1.0,false,in_x4);
		if (__this_00 != null) {
			UStack_28 = UnityEngine_ParticleSystem.get_main(__this_00);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,1.0);
			auStack_60._8_8_ = UStack_a0.m_GradientMin;
			auStack_60._0_8_ = UStack_a0._0_8_;
			auStack_60._24_4_ = UStack_a0.m_ColorMin.r;
			auStack_60._28_4_ = UStack_a0.m_ColorMin.g;
			auStack_60._16_8_ = UStack_a0.m_GradientMax;
			UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_28,auStack_60);
			UStack_a0.m_ColorMin.r = 0.0;
			UStack_a0.m_ColorMin.g = 0.0;
			UStack_a0.m_GradientMax = 0x0;
			UStack_a0.m_ColorMax.r = 0.0;
			UStack_a0.m_ColorMax.g = 0.0;
			UStack_a0.m_ColorMin.b = 0.0;
			UStack_a0.m_ColorMin.a = 0.0;
			UStack_a0.m_GradientMin = 0x0;
			UStack_a0.m_Mode = 0;
			UStack_a0._4_4_ = 0;
			UStack_a0.m_ColorMax.b = 0.0;
			UStack_a0.m_ColorMax.a = 0.0;
			min.b = 0.02;
			min.a = 1.0;
			min.r = 0.46;
			min.g = 0.03;
			max_00.b = 0.01;
			max_00.a = 1.0;
			max_00.r = 0.3;
			max_00.g = 0.016;
			UnityEngine_ParticleSystem_MinMaxGradient.ctor(&UStack_a0,min,max_00);
			UStack_e0.m_GradientMin = UStack_a0.m_GradientMin;
			UStack_e0.m_Mode = UStack_a0.m_Mode;
			UStack_e0._4_4_ = UStack_a0._4_4_;
			UStack_e0.m_ColorMin.r = UStack_a0.m_ColorMin.r;
			UStack_e0.m_ColorMin.g = UStack_a0.m_ColorMin.g;
			UStack_e0.m_GradientMax = UStack_a0.m_GradientMax;
			UStack_e0.m_ColorMax.r = UStack_a0.m_ColorMax.r;
			UStack_e0.m_ColorMax.g = UStack_a0.m_ColorMax.g;
			UStack_e0.m_ColorMin.b = UStack_a0.m_ColorMin.b;
			UStack_e0.m_ColorMin.a = UStack_a0.m_ColorMin.a;
			UStack_e0.m_ColorMax.b = UStack_a0.m_ColorMax.b;
			UStack_e0.m_ColorMax.a = UStack_a0.m_ColorMax.a;
			UnityEngine_ParticleSystem_MainModule.set_startColor(&UStack_28,&UStack_e0);
			UStack_38 = UnityEngine_ParticleSystem.get_shape(__this_00);
			UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_38,false);
			__this_01 =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
			if (__this_01 != null) {
				UnityEngine_ParticleSystemRenderer.set_renderMode(__this_01,1);
				UnityEngine_ParticleSystemRenderer.set_velocityScale(__this_01,0.009);
				UnityEngine_ParticleSystemRenderer.set_lengthScale(__this_01,1.6);
				UnityEngine_ParticleSystemRenderer.set_cameraVelocityScale(__this_01,0.0);
				UnityEngine_ParticleSystemRenderer.set_maxParticleSize(__this_01,0.05);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private static float GroundBelow(Vector3 p)
	{
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_RaycastHit_o UStack_90;

		UStack_90.m_UV.y = 0.0;
		UStack_90.m_Collider = 0;
		UStack_90.m_UV.x = 0.0;
		UStack_90.m_Point.z = 0.0;
		UStack_90.m_Normal.x = 0.0;
		UStack_90.m_Point.x = 0.0;
		UStack_90.m_Point.y = 0.0;
		UStack_90.m_FaceID = 0;
		UStack_90.m_Distance = 0.0;
		UStack_90.m_Normal.y = 0.0;
		UStack_90.m_Normal.z = 0.0;
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar2.upVector).x;
		fVar4 = (pUVar2.upVector).y;
		fVar5 = (pUVar2.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar6 = pUVar2.downVector;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		origin.y = p.y + fVar4 * 0.05;
		origin.x = p.x + fVar3 * 0.05;
		origin.z = p.z + fVar5 * 0.05;
		bVar1 = UnityEngine_Physics.Raycast(origin,UVar6,&UStack_90,6.0,1,1);
		if (bVar1) {
			UVar6 = UnityEngine_RaycastHit.get_point(&UStack_90);
			fVar3 = UVar6.y;
		}
		else {
			fVar3 = p.y + -1.8;
		}
		return fVar3;
	}

	private static float FallTime(Vector3 p, Vector3 v, float groundY)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		fVar3 = v.y;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar4 = UnityEngine_Physics.get_gravity();
		fVar2 = p.y - groundY;
		fVar1 = -UVar4.y;
		if (-UVar4.y <= 0.1) {
			fVar1 = 0.1;
		}
		if (fVar2 <= 0.0) {
			fVar2 = 0.0;
		}
		fVar1 = (fVar3 + SQRT(fVar3 * fVar3 + fVar2 * (fVar1 + fVar1))) / fVar1;
		fVar3 = fVar1;
		if (1.1 < fVar1) {
			fVar3 = 1.1;
		}
		if (fVar1 < 0.05) {
			fVar3 = 0.05;
		}
		return fVar3;
	}

	private static void ReadEye()
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *this;
		UnityEngine_Vector3_StaticFields *pUVar2;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		x = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo);
		}
		Wardraft_Combat_Gore_GoreFx.eyeKnown = bVar1;
		if (bVar1) {
			UVar7 = UnityEngine_Transform.get_position(this);
			fVar6 = UVar7.z;
			fVar5 = UVar7.y;
			fVar4 = UVar7.x;
		}
		else {
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = (pUVar2.zeroVector).x;
			fVar5 = (pUVar2.zeroVector).y;
			fVar6 = (pUVar2.zeroVector).z;
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
		(pWVar3.eyePos).x = fVar4;
		(pWVar3.eyePos).y = fVar5;
		(pWVar3.eyePos).z = fVar6;
		return;
	}

	private void Drop(ParticleSystem ps, Vector3 p, Vector3 v, float size, float groundY, bool splat = False, int owner = -1)
	{
		UnityEngine_Vector3_o travel;
		bool bVar1;
		Wardraft_Combat_Gore_GoreFx_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_RaycastHit_o UStack_2a0;
		undefined1 auStack_270 [168];
		uint uStack_1c8;
		float fStack_1c4;
		float fStack_1c0;
		float fStack_1bc;
		int iStack_1b8;
		UnityEngine_RaycastHit_o UStack_150;
		undefined1 auStack_120 [144];

		fVar9 = v.z;
		fVar11 = v.y;
		fVar8 = v.x;
		func_0x05699bf0(auStack_120,0,0x90);
		UStack_150.m_UV.y = 0.0;
		UStack_150.m_Collider = 0;
		UStack_150.m_UV.x = 0.0;
		UStack_150.m_Point.z = 0.0;
		UStack_150.m_Normal.x = 0.0;
		UStack_150.m_Point.x = 0.0;
		UStack_150.m_Point.y = 0.0;
		UStack_150.m_FaceID = 0;
		UStack_150.m_Distance = 0.0;
		UStack_150.m_Normal.y = 0.0;
		UStack_150.m_Normal.z = 0.0;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
		if (pWVar2.eyeKnown != false) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
			}
			fVar5 = (pWVar2.eyePos).x;
			fVar6 = (pWVar2.eyePos).y;
			fVar7 = (pWVar2.eyePos).z;
			fVar5 = fVar5 - p.x;
			fVar6 = fVar6 - p.y;
			fVar7 = fVar7 - p.z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar4 = SQRT(fVar5 * fVar5 + fVar6 * fVar6 + fVar7 * fVar7);
			if ((fVar4 < 0.9) && (0.001 < fVar4)) {
				fVar10 = fVar9 * (fVar7 / fVar4) + fVar8 * (fVar5 / fVar4) + fVar11 * (fVar6 / fVar4);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (SQRT(fVar9 * fVar9 + fVar8 * fVar8 + fVar11 * fVar11) * 0.15 < fVar10) {
					fVar10 = fVar10 * -2.0;
					fVar8 = fVar8 + (fVar5 / fVar4) * fVar10;
					fVar11 = fVar11 + (fVar6 / fVar4) * fVar10;
					fVar9 = fVar9 + (fVar7 / fVar4) * fVar10;
				}
			}
		}
		method_00 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		UVar13.y = fVar11;
		UVar13.x = fVar8;
		UVar13.z = fVar9;
		fVar5 = Wardraft_Combat_Gore_GoreFx.FallTime(p,UVar13,groundY,method_00);
		func_0x05699bf0(auStack_120,0,0x90);
		UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(auStack_120,false);
		UnityEngine_ParticleSystem_EmitParams.set_position(auStack_120,p);
		UVar12.y = fVar11;
		UVar12.x = fVar8;
		UVar12.z = fVar9;
		UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_120,UVar12);
		UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_120,size);
		UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_120,fVar5);
		func_0x05699ae0(auStack_270 + 0x90,auStack_120,0x90);
		if (ps != null) {
			func_0x05699ae0(auStack_270,auStack_270 + 0x90,0x90);
			UnityEngine_ParticleSystem.Emit(ps,auStack_270,1);
			Wardraft_Combat_Gore_GoreFx.DropletsEmitted = Wardraft_Combat_Gore_GoreFx.DropletsEmitted + 1;
			if ((fVar5 < 1.09) && (splat)) {
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar12 = UnityEngine_Physics.get_gravity();
				pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar7 = (pUVar3.upVector).x;
				fVar6 = (pUVar3.upVector).y;
				fVar4 = (pUVar3.upVector).z;
				if (cRam0000000005e09130 == '\0') {
					func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
					cRam0000000005e09130 = '\x01';
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
				}
				UVar13 = pUVar3.downVector;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_02 = 0x0;
				origin.y = p.y + fVar11 * fVar5 + fVar5 * fVar5 * UVar12.y * 0.5 + fVar6 * 0.6;
				origin.x = p.x + fVar8 * fVar5 + fVar5 * fVar5 * UVar12.x * 0.5 + fVar7 * 0.6;
				origin.z = p.z + fVar9 * fVar5 + fVar5 * fVar5 * UVar12.z * 0.5 + fVar4 * 0.6;
				bVar1 = UnityEngine_Physics.Raycast(origin,UVar13,&UStack_150,1.2,1,1);
				if (bVar1) {
					auStack_270._152_4_ = UStack_150.m_Point.z;
					auStack_270._156_4_ = UStack_150.m_Normal.x;
					auStack_270._144_4_ = UStack_150.m_Point.x;
					auStack_270._148_4_ = UStack_150.m_Point.y;
					uStack_1c8 = UStack_150.m_FaceID;
					auStack_270._160_4_ = UStack_150.m_Normal.y;
					auStack_270._164_4_ = UStack_150.m_Normal.z;
					fStack_1bc = UStack_150.m_UV.y;
					iStack_1b8 = UStack_150.m_Collider;
					fStack_1c4 = UStack_150.m_Distance;
					fStack_1c0 = UStack_150.m_UV.x;
					method_01 = extraout_x1;
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_01 = extraout_x1_00;
					}
					UStack_2a0.m_Point.z = (float)auStack_270._152_4_;
					UStack_2a0.m_Normal.x = (float)auStack_270._156_4_;
					UStack_2a0.m_Point.x = (float)auStack_270._144_4_;
					UStack_2a0.m_Point.y = (float)auStack_270._148_4_;
					UStack_2a0.m_FaceID = uStack_1c8;
					UStack_2a0.m_Normal.y = (float)auStack_270._160_4_;
					UStack_2a0.m_Normal.z = (float)auStack_270._164_4_;
					UStack_2a0.m_UV.y = fStack_1bc;
					UStack_2a0.m_Collider = iStack_1b8;
					UStack_2a0.m_Distance = fStack_1c4;
					UStack_2a0.m_UV.x = fStack_1c0;
					bVar1 = Wardraft_Combat_Gore_GoreFx.SeeThrough(&UStack_2a0,method_01);
					if (!bVar1) {
						UVar12 = UnityEngine_RaycastHit.get_point(&UStack_150);
						UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_150);
						fVar7 = UnityEngine_Random.Range(0.05,0.12);
						travel.y = fVar11;
						travel.x = fVar8;
						travel.z = fVar9;
						Wardraft_Combat_Gore_GoreFx.QueueDecal(this,fVar5,UVar12,UVar13,travel,fVar7,owner,-1,method_02);
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private static bool SeeThrough(RaycastHit h)
	{
		int iVar1;
		UnityEngine_Collider_o *collider;
		UnityEngine_Vector3_o worldPoint;

		collider = UnityEngine_RaycastHit.get_collider(h);
		worldPoint = UnityEngine_RaycastHit.get_point(h);
		iVar1 = Wardraft_Effects_ImpactSurface.At(collider,worldPoint,1);
		return iVar1 == 9;
	}

	private void AimedDrop(ParticleSystem ps, Vector3 p, Vector3 target, float t, float size)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Vector3_o value;
		UnityEngine_ParticleSystem_EmitParams_o UStack_220;
		undefined1 auStack_100 [144];

		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UVar1 = UnityEngine_Physics.get_gravity();
		func_0x05699bf0(auStack_100,0,0x90);
		UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(auStack_100,false);
		UnityEngine_ParticleSystem_EmitParams.set_position(auStack_100,p);
		value.y = (target.y - p.y) / t - UVar1.y * 0.5 * t;
		value.x = (target.x - p.x) / t - UVar1.x * 0.5 * t;
		value.z = (target.z - p.z) / t - UVar1.z * 0.5 * t;
		UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_100,value);
		UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_100,size);
		UnityEngine_ParticleSystem_EmitParams.set_startLifetime(auStack_100,t);
		func_0x05699ae0(&UStack_220.m_StartLifetimeSet,auStack_100,0x90);
		if (ps != null) {
			func_0x05699ae0(&UStack_220,&UStack_220.m_StartLifetimeSet,0x90);
			UnityEngine_ParticleSystem.Emit(ps,&UStack_220,1);
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.DropletsEmitted = Wardraft_Combat_Gore_GoreFx.DropletsEmitted + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	private void QueueDecal(float delay, Vector3 p, Vector3 n, Vector3 travel, float size, int owner, int cell = -1)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar4;
		float fVar5;

		pWVar4 = this.pending;
		uVar2 = this.nextPending;
		iVar1 = (int)pWVar4.Length;
		iVar3 = 0;
		if (iVar1 != 0) {
			iVar3 = (int)(uVar2 + 1) / iVar1;
		}
		this.nextPending = (uVar2 + 1) - iVar3 * iVar1;
		fVar5 = UnityEngine_Time.get_time();
		if (uVar2 < (uint)pWVar4.Length) {
			pWVar4[(int)uVar2].p.x = p.x;
			pWVar4[(int)uVar2].p.y = p.y;
			pWVar4[(int)uVar2].p.z = p.z;
			pWVar4[(int)uVar2].n.x = n.x;
			pWVar4[(int)uVar2].n.y = n.y;
			pWVar4[(int)uVar2].n.z = n.z;
			pWVar4[(int)uVar2].size = size;
			pWVar4[(int)uVar2].at = fVar5 + delay;
			pWVar4[(int)uVar2].owner = owner;
			pWVar4[(int)uVar2].cell = cell;
			pWVar4[(int)uVar2].live = true;
			pWVar4[(int)uVar2].travel.x = travel.x;
			pWVar4[(int)uVar2].travel.y = travel.y;
			pWVar4[(int)uVar2].travel.z = travel.z;
			pWVar4[(int)uVar2].field_0x37 = 0;
			*(undefined2 *)&pWVar4[(int)uVar2].field_0x35 = 0;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.SplatsQueued = Wardraft_Combat_Gore_GoreFx.SplatsQueued + 1;
			return;
		}
		ThrowIndexOutOfRangeException();
	}

	private void UpdatePending()
	{
		undefined1 *puVar1;
		uint uVar2;
		MethodInfo *in_x3;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar3;
		ulong uVar4;
		long lVar5;
		float fVar6;

		fVar6 = UnityEngine_Time.get_time();
		pWVar3 = this.pending;
		if (pWVar3 != null) {
			uVar4 = 0;
			lVar5 = 0x54;
			do {
				uVar2 = (uint)pWVar3.Length;
				if ((long)(int)uVar2 <= (long)uVar4) {
					return;
				}
				if ((*(char *)((long)pWVar3.m_Items + lVar5 + -0x20) != '\0') && (puVar1 = (undefined1 *)((long)pWVar3.m_Items + lVar5 + -0x20), *(float *)(puVar1 + -0xc) <= fVar6)) {
					*puVar1 = 0;
					Wardraft_Combat_Gore_GoreFx.AddDecal(this,*(puVar1 + -0x34), *(puVar1 + -0x28), *(puVar1 + -0x1c),*(float *)(puVar1 + -0x10), *(int *)(puVar1 + -8),*(float *)(puVar1 + -0x10),*(int *)(puVar1 + -4),in_x3);
					pWVar3 = this.pending;
				}
				uVar4 = uVar4 + 1;
				lVar5 = lVar5 + 0x38;
			} while (pWVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void PuffAt(ParticleSystem ps, Vector3 p, Vector3 dir, int count, float sizeMul)
	{
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o value;
		UnityEngine_ParticleSystem_EmitParams_o UStack_2d0;
		UnityEngine_ParticleSystem_EmitParams_o UStack_1b0;

		func_0x05699bf0(&UStack_1b0.m_StartLifetimeSet,0,0x90);
		func_0x05699bf0(&UStack_1b0,0,0x90);
		if (0 < count) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
			if (pWVar1.eyeKnown != false) {
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar1 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
				}
				fVar3 = (pWVar1.eyePos).x - p.x;
				fVar4 = (pWVar1.eyePos).y - p.y;
				fVar5 = (pWVar1.eyePos).z - p.z;
				if (fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5 < 0.64000005) {
					return;
				}
			}
			func_0x05699bf0(&UStack_1b0,0,0x90);
			UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(&UStack_1b0,false);
			func_0x05699ae0(&UStack_1b0.m_StartLifetimeSet,&UStack_1b0,0x90);
			do {
				UVar7 = UnityEngine_Random.get_insideUnitSphere();
				value.x = p.x + UVar7.x * 0.015;
				value.y = p.y + UVar7.y * 0.015;
				value.z = p.z + UVar7.z * 0.015;
				UnityEngine_ParticleSystem_EmitParams.set_position(&UStack_1b0.m_StartLifetimeSet,value);
				UVar7 = UnityEngine_Random.get_insideUnitSphere();
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar3 = dir.x * 0.8 + UVar7.x * 0.6;
				fVar4 = dir.y * 0.8 + UVar7.y * 0.6;
				fVar5 = dir.z * 0.8 + UVar7.z * 0.6;
				fVar6 = SQRT(fVar5 * fVar5 + fVar3 * fVar3 + fVar4 * fVar4);
				if (fVar6 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar3 = (pUVar2.zeroVector).x;
					fVar4 = (pUVar2.zeroVector).y;
					fVar5 = (pUVar2.zeroVector).z;
				}
				else {
					fVar3 = fVar3 / fVar6;
					fVar4 = fVar4 / fVar6;
					fVar5 = fVar5 / fVar6;
				}
				fVar6 = UnityEngine_Random.Range(1.5,4.0);
				UVar7.y = fVar4 * fVar6;
				UVar7.z = fVar5 * fVar6;
				UVar7.x = fVar3 * fVar6;
				UnityEngine_ParticleSystem_EmitParams.set_velocity(&UStack_1b0.m_StartLifetimeSet,UVar7);
				fVar3 = UnityEngine_Random.Range(0.04,0.09);
				UnityEngine_ParticleSystem_EmitParams.set_startSize(&UStack_1b0.m_StartLifetimeSet, fVar3 * sizeMul);
				fVar3 = UnityEngine_Random.Range(0.09,0.2);
				UnityEngine_ParticleSystem_EmitParams.set_startLifetime(&UStack_1b0.m_StartLifetimeSet,fVar3);
				func_0x05699ae0(&UStack_2d0.m_StartLifetimeSet,&UStack_1b0.m_StartLifetimeSet,0x90);
				func_0x05699ae0(&UStack_2d0,&UStack_2d0.m_StartLifetimeSet,0x90);
				UnityEngine_ParticleSystem.Emit(ps,&UStack_2d0,1);
				count = count + -1;
			} while (count != 0);
		}
		return;
	}

	private void SprayBurst(GoreFx.BurstSlot b, Vector3 point, Vector3 dir, float strength, int owner, bool big)
	{
		int iVar1;
		Wardraft_Combat_Gore_GoreFx_c *method_00;
		MethodInfo *method_01;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_o *__this_01;
		MethodInfo *method_02;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar2;
		uint uVar3;
		UnityEngine_ParticleSystem_o *pUVar4;
		uint uVar5;
		float fVar6;
		float groundY;
		float fVar7;
		float fVar8;
		int iVar9;
		double extraout_d0;
		float fVar10;
		undefined8 uVar11;
		float fVar12;
		undefined4 uVar13;
		float fVar14;
		undefined4 uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		double dVar19;
		double dVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		double dStack_a8;

		fVar18 = dir.z;
		fVar17 = dir.y;
		fVar16 = dir.x;
		fVar12 = point.z;
		fVar10 = point.y;
		fVar6 = point.x;
		method_02 = (ulong)big;
		method_00 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreFx.ReadEye(method_00);
		groundY = Wardraft_Combat_Gore_GoreFx.GroundBelow(point,method_01);
		if (b == null) goto LAB_02c29fd8;
		pUVar4 = b.mist;
		fVar21 = strength;
		if (strength < 0.0) {
			fVar21 = 0.0;
		}
		fVar22 = fVar21 * 4.0 + 8.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar19 = (double)fVar22;
		__this_00 = func_0x05699b50(dVar19,&dStack_a8);
		if (0.0 <= fVar22) {
			if (extraout_d0 == 0.5) {
				dVar19 = 1.0;
				goto LAB_02c29708;
			}
			dVar20 = (double)(long)(dVar19 + 0.5);
		}
		else if (extraout_d0 == -0.5) {
			dVar19 = -1.0;
		LAB_02c29708:
			dVar20 = dStack_a8;
			if (((long)dStack_a8 & 1U) != 0) {
				dVar20 = dStack_a8 + dVar19;
			}
		}
		else {
			dVar20 = (double)(long)(dVar19 + -0.5);
		}
		if (this == null) goto LAB_02c29fd8;
		fVar22 = 1.4;
		iVar9 = 5;
		if (!big) {
			iVar9 = 0;
			fVar22 = 1.0;
		}
		iVar1 = -0x80000000;
		if (dVar20 != INFINITY) {
			iVar1 = (int)dVar20;
		}
		Wardraft_Combat_Gore_GoreFx.PuffAt(__this_00,pUVar4,point,dir,iVar1 + iVar9,fVar22,method_02);
		UVar26.x = -fVar16;
		UVar26.y = -fVar17;
		UVar27.x = fVar6 - fVar16 * 0.18;
		UVar27.y = fVar10 - fVar17 * 0.18;
		UVar27.z = fVar12 - fVar18 * 0.18;
		UVar26.z = -fVar18;
		Wardraft_Combat_Gore_GoreFx.PuffAt(__this_01,b.mist,UVar27,UVar26,3,0.8,method_02);
		fVar21 = fVar21 * 35.0 + 50.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar20 = (double)fVar21;
		dVar19 = (double)func_0x05699b50(dVar20,&dStack_a8);
		if (0.0 <= fVar21) {
			if (dVar19 == 0.5) {
				dVar19 = 1.0;
				goto LAB_02c29870;
			}
			dVar20 = (double)(long)(dVar20 + 0.5);
		}
		else if (dVar19 == -0.5) {
			dVar19 = -1.0;
		LAB_02c29870:
			dVar20 = dStack_a8;
			if (((long)dStack_a8 & 1U) != 0) {
				dVar20 = dStack_a8 + dVar19;
			}
		}
		else {
			dVar20 = (double)(long)(dVar20 + -0.5);
		}
		uVar3 = 0x80000000;
		if (dVar20 != INFINITY) {
			uVar3 = (int)dVar20;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar20 = (double)((float)(int)uVar3 * 0.25);
		dVar19 = (double)func_0x05699b50(dVar20,&dStack_a8);
		if (0.0 <= (float)(int)uVar3 * 0.25) {
			if (dVar19 == 0.5) {
				dVar19 = 1.0;
				goto LAB_02c29938;
			}
			dVar20 = (double)(long)(dVar20 + 0.5);
		}
		else if (dVar19 == -0.5) {
			dVar19 = -1.0;
		LAB_02c29938:
			dVar20 = dStack_a8;
			if (((long)dStack_a8 & 1U) != 0) {
				dVar20 = dStack_a8 + dVar19;
			}
		}
		else {
			dVar20 = (double)(long)(dVar20 + -0.5);
		}
		iVar9 = -0x80000000;
		if (dVar20 != INFINITY) {
			iVar9 = (int)dVar20;
		}
		if (0 < (int)uVar3) {
			uVar5 = 0;
			do {
				UVar26 = UnityEngine_Random.get_insideUnitSphere();
				if ((int)uVar5 < iVar9) {
					fVar24 = UVar26.x * 0.55 - fVar16;
					fVar25 = UVar26.y * 0.55 - fVar17;
					fVar23 = UVar26.z * 0.55 - fVar18;
					fVar7 = UnityEngine_Random.Range(1.0,3.0);
					fVar21 = UVar27.z;
					fVar22 = UVar27.y;
					fVar14 = UVar27.x;
				}
				else {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar13 = (pUVar2.upVector).x;
					uVar15 = (pUVar2.upVector).y;
					fVar24 = fVar16 + UVar26.x * 0.38 + (float)uVar13 * 0.08;
					fVar25 = fVar17 + UVar26.y * 0.38 + (float)uVar15 * 0.08;
					fVar23 = fVar18 + UVar26.z * 0.38 + (pUVar2.upVector).z * 0.08;
					fVar7 = UnityEngine_Random.Range(2.2,7.5);
					fVar21 = fVar12;
					fVar22 = fVar10;
					fVar14 = fVar6;
				}
				UVar26 = UnityEngine_Random.get_insideUnitSphere();
				pUVar4 = b.drops;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar8 = SQRT(fVar23 * fVar23 + fVar24 * fVar24 + fVar25 * fVar25);
				if (fVar8 <= 1e-05) {
					pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar11._0_4_ = (pUVar2.zeroVector).x;
					uVar11._4_4_ = (pUVar2.zeroVector).y;
					fVar23 = (pUVar2.zeroVector).z;
				}
				else {
					uVar11 = CONCAT44(fVar25 / fVar8,fVar24 / fVar8);
					fVar23 = fVar23 / fVar8;
				}
				v.y = (float)((ulong)uVar11 >> 0x20) * fVar7;
				v.x = (float)uVar11 * fVar7;
				fVar24 = UnityEngine_Random.Range(0.01,0.022);
				p.y = fVar22 + UVar26.y * 0.02;
				p.x = fVar14 + UVar26.x * 0.02;
				p.z = fVar21 + UVar26.z * 0.02;
				v.z = fVar7 * fVar23;
				Wardraft_Combat_Gore_GoreFx.Drop(this,pUVar4,p,v,fVar24,groundY,(uVar5 & 3) == 0 && iVar9 <= (int)uVar5,owner, method);
				uVar5 = uVar5 + 1;
			} while (uVar3 != uVar5);
		}
		if (big) {
			if (this.S == null) goto LAB_02c29fd8;
			iVar9 = this.S.bigSprayDrops;
			fVar21 = (float)iVar9 * 0.55;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar20 = (double)fVar21;
			dVar19 = (double)func_0x05699b50(dVar20,&dStack_a8);
			if (0.0 <= fVar21) {
				if (dVar19 == 0.5) {
					dVar19 = 1.0;
					goto LAB_02c29ce8;
				}
				dStack_a8 = (double)(long)(dVar20 + 0.5);
			}
			else if (dVar19 == -0.5) {
				dVar19 = -1.0;
		LAB_02c29ce8:
				if (((long)dStack_a8 & 1U) != 0) {
					dStack_a8 = dStack_a8 + dVar19;
				}
			}
			else {
				dStack_a8 = (double)(long)(dVar20 + -0.5);
			}
			iVar9 = -0x80000000;
			if (dStack_a8 != INFINITY) {
				iVar9 = (int)dStack_a8;
			}
			iVar1 = iVar9;
			if (0x6d < iVar9) {
				iVar1 = 0x6e;
			}
			if (0 < iVar9) {
				uVar3 = 0;
				do {
					pUVar4 = b.spray;
					UVar27 = UnityEngine_Random.get_insideUnitSphere();
					UVar26 = UnityEngine_Random.get_insideUnitSphere();
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar21 = fVar16 + UVar26.x * 0.22;
					fVar22 = fVar17 + UVar26.y * 0.22;
					fVar14 = fVar18 + UVar26.z * 0.22;
					fVar7 = SQRT(fVar14 * fVar14 + fVar21 * fVar21 + fVar22 * fVar22);
					if (fVar7 <= 1e-05) {
						pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar21 = (pUVar2.zeroVector).x;
						fVar22 = (pUVar2.zeroVector).y;
						fVar14 = (pUVar2.zeroVector).z;
					}
					else {
						fVar21 = fVar21 / fVar7;
						fVar22 = fVar22 / fVar7;
						fVar14 = fVar14 / fVar7;
					}
					fVar7 = UnityEngine_Random.Range(5.0,12.0);
					fVar23 = UnityEngine_Random.Range(0.01,0.022);
					p_00.y = fVar10 + UVar27.y * 0.03;
					p_00.x = fVar6 + UVar27.x * 0.03;
					p_00.z = fVar12 + UVar27.z * 0.03;
					v_00.y = fVar22 * fVar7;
					v_00.x = fVar21 * fVar7;
					v_00.z = fVar14 * fVar7;
					Wardraft_Combat_Gore_GoreFx.Drop(this,pUVar4,p_00,v_00,fVar23,groundY,(uVar3 / 10) * 10 == uVar3,owner,method);
					uVar3 = uVar3 + 1;
				} while ((int)uVar3 < iVar1);
			}
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.BigSprays = Wardraft_Combat_Gore_GoreFx.BigSprays + 1;
		}
		Wardraft_Combat_Gore_GoreFx.SplatterTimed(this,b.drops,point,dir,strength,owner,big,1.0,-1,1.0,in_x5);
		if (b.mist != null) {
			UnityEngine_ParticleSystem.Play(b.mist);
			if (b.drops != null) {
				UnityEngine_ParticleSystem.Play(b.drops);
				pUVar4 = b.spray;
				if (pUVar4 != null) {
					if (pcRam0000000005e1bf00 == (code *)0x0) {
						pcRam0000000005e1bf00 = (code *)func_0x026009d0(&UNK_01187627 /* constant table: int[] {1953066581, 1735279993, 778399337, 1953653072} */,0);
					}
					(*pcRam0000000005e1bf00)(pUVar4,1);
					return;
				}
			}
		}
		LAB_02c29fd8:
		ThrowNullReferenceException();
	}

	private void SplatterTimed(ParticleSystem ps, Vector3 point, Vector3 dir, float strength, int owner, bool big, float sizeMul = 1, int rays = -1, float reachMul = 1)
	{
		uint cell;
		bool bVar1;
		int iVar2;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_o *__this_01;
		Wardraft_Combat_Gore_GoreFx_o *__this_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		MethodInfo *pMVar4;
		uint uVar5;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		int iVar8;
		uint uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		double dVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar19;
		undefined8 uVar18;
		float fVar20;
		float fVar21;
		double dVar22;
		undefined8 uVar23;
		float fVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		float fVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o UVar33;
		UnityEngine_Vector3_o UVar34;
		UnityEngine_Vector3_o UVar35;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o target;
		UnityEngine_Vector3_o target_00;
		UnityEngine_Vector3_o target_01;
		UnityEngine_Vector3_o p_01;
		float fStack_284;
		float fStack_238;
		uint uStack_200;
		float fStack_1fc;
		float fStack_1f4;
		double adStack_190 [3];
		uint uStack_178;
		float fStack_174;
		float fStack_170;
		float fStack_16c;
		int iStack_168;
		double adStack_160 [3];
		uint uStack_148;
		float fStack_144;
		float fStack_140;
		float fStack_13c;
		int iStack_138;
		UnityEngine_RaycastHit_o UStack_130;
		UnityEngine_RaycastHit_o UStack_100;
		double adStack_d0 [3];
		uint uStack_b8;
		float fStack_b4;
		float fStack_b0;
		undefined8 uStack_ac;

		fVar20 = point.z;
		fVar14 = point.y;
		fVar10 = point.x;
		uStack_ac._0_4_ = 0.0;
		uStack_ac._4_4_ = 0;
		fStack_b0 = 0.0;
		UStack_100.m_UV.y = 0.0;
		UStack_100.m_Collider = 0;
		UStack_100.m_UV.x = 0.0;
		adStack_d0[1] = 0.0;
		adStack_d0[0] = 0.0;
		uStack_b8 = 0;
		fStack_b4 = 0.0;
		adStack_d0[2] = 0.0;
		UStack_100.m_Point.z = 0.0;
		UStack_100.m_Normal.x = 0.0;
		UStack_100.m_Point.x = 0.0;
		UStack_100.m_Point.y = 0.0;
		UStack_100.m_FaceID = 0;
		UStack_100.m_Distance = 0.0;
		UStack_100.m_Normal.y = 0.0;
		UStack_100.m_Normal.z = 0.0;
		UStack_130.m_UV.y = 0.0;
		UStack_130.m_Collider = 0;
		UStack_130.m_UV.x = 0.0;
		UStack_130.m_Point.z = 0.0;
		UStack_130.m_Normal.x = 0.0;
		UStack_130.m_Point.x = 0.0;
		UStack_130.m_Point.y = 0.0;
		UStack_130.m_FaceID = 0;
		UStack_130.m_Distance = 0.0;
		UStack_130.m_Normal.y = 0.0;
		UStack_130.m_Normal.z = 0.0;
		uStack_200 = rays;
		if (-1 < rays) goto LAB_02c2a18c;
		fVar11 = strength * 7.0 + 8.0;
		if (strength < 0.0) {
			fVar11 = 8.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar22 = (double)fVar11;
		dVar13 = (double)func_0x05699b50(dVar22,adStack_160);
		if (0.0 <= fVar11) {
			if (dVar13 == 0.5) {
				dVar13 = 1.0;
				goto LAB_02c2a130;
			}
			dVar22 = (double)(long)(dVar22 + 0.5);
		}
		else if (dVar13 == -0.5) {
			dVar13 = -1.0;
		LAB_02c2a130:
			dVar22 = adStack_160[0];
			if (((long)adStack_160[0] & 1U) != 0) {
				dVar22 = adStack_160[0] + dVar13;
			}
		}
		else {
			dVar22 = (double)(long)(dVar22 + -0.5);
		}
		iVar2 = -0x80000000;
		if (dVar22 != INFINITY) {
			iVar2 = (int)dVar22;
		}
		iVar8 = 7;
		if (!big) {
			iVar8 = 0;
		}
		uStack_200 = iVar2 + iVar8;
		LAB_02c2a18c:
		pWVar6 = this.S;
		if (pWVar6 != null) {
			fVar11 = 1.0;
			if (big) {
				fVar11 = pWVar6.bigSprayReach;
			}
			if (0 < (int)uStack_200) {
				fStack_1f4 = 0.15;
				fVar15 = pWVar6.splatterReach * fVar11 * reachMul;
				fVar11 = 0.26;
				if (!big) {
					fVar11 = 0.32;
				}
				fStack_284 = 0.03;
				uVar9 = 0;
				do {
					UVar32 = UnityEngine_Random.get_insideUnitSphere();
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar27 = (pUVar7.downVector).x;
					uVar28 = (pUVar7.downVector).y;
					fVar24 = (pUVar7.downVector).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar24 = dir.z + fVar11 * UVar32.z + fVar24 * 0.15;
					fVar16 = dir.x + fVar11 * UVar32.x + (float)uVar27 * 0.15;
					fVar19 = dir.y + fVar11 * UVar32.y + (float)uVar28 * 0.15;
					fVar21 = SQRT(fVar24 * fVar24 + fVar16 * fVar16 + fVar19 * fVar19);
					if (fVar21 <= 1e-05) {
						pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar18._0_4_ = (pUVar7.zeroVector).x;
						uVar18._4_4_ = (pUVar7.zeroVector).y;
						fVar24 = (pUVar7.zeroVector).z;
					}
					else {
						uVar18 = CONCAT44(fVar19 / fVar21,fVar16 / fVar21);
						fVar24 = fVar24 / fVar21;
					}
					if (big) {
						fVar16 = 7.0;
						fVar19 = 11.0;
					}
					else {
						fVar16 = 4.5;
						fVar19 = 7.5;
					}
					fVar16 = UnityEngine_Random.Range(fVar16,fVar19);
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar19 = (float)((ulong)uVar18 >> 0x20);
					pMVar4 = 0x0;
					UVar32.z = fVar24;
					UVar32.x = (float)(int)uVar18;
					UVar32.y = (float)(int)((ulong)uVar18 >> 0x20);
					bVar1 = UnityEngine_Physics.Raycast(point,UVar32,adStack_d0,fVar15,1,1);
					if (bVar1) {
						adStack_160[1] = adStack_d0[1];
						adStack_160[0] = adStack_d0[0];
						uStack_148 = uStack_b8;
						adStack_160[2] = adStack_d0[2];
						fStack_13c = (float)uStack_ac;
						iStack_138 = uStack_ac._4_4_;
						fStack_144 = fStack_b4;
						fStack_140 = fStack_b0;
						pMVar3 = extraout_x1;
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar3 = extraout_x1_00;
						}
						adStack_190[1] = adStack_160[1];
						adStack_190[0] = adStack_160[0];
						uStack_178 = uStack_148;
						adStack_190[2] = adStack_160[2];
						fStack_16c = fStack_13c;
						iStack_168 = iStack_138;
						fStack_174 = fStack_144;
						fStack_170 = fStack_140;
						bVar1 = Wardraft_Combat_Gore_GoreFx.SeeThrough(adStack_190,pMVar3);
						if (bVar1) goto LAB_02c2a4b0;
						fVar19 = UnityEngine_RaycastHit.get_distance(adStack_d0);
						fVar21 = UnityEngine_RaycastHit.get_distance(adStack_d0);
						pWVar6 = this.S;
						if (pWVar6 == null) goto LAB_02c2b088;
						fVar17 = (pWVar6.splatSize).x;
						fVar29 = (pWVar6.splatSize).y;
						fVar12 = fVar21 / fVar16;
						if (fVar21 / fVar16 <= 0.03) {
							fVar12 = fStack_284;
						}
						fVar16 = UnityEngine_Random.get_value();
						fVar19 = (strength * 0.4 + 0.6) * ((1.0 - fVar19 / fVar15) * 0.6 + 0.4) * fVar16;
						fVar16 = fVar19;
						if (1.0 < fVar19) {
							fVar16 = 1.0;
						}
						if (fVar19 < 0.0) {
							fVar16 = 0.0;
						}
						fVar16 = (fVar17 + (fVar29 - fVar17) * fVar16) * 0.8 * sizeMul;
						UVar32 = UnityEngine_RaycastHit.get_point(adStack_d0);
						UVar33 = UnityEngine_RaycastHit.get_normal(adStack_d0);
						uVar5 = uVar9 & 1 | 2;
						cell = uVar5;
						if (2 < uVar9) {
							cell = 0xffffffff;
						}
						UVar35.z = fVar24;
						UVar35.x = (float)(int)uVar18;
						UVar35.y = (float)(int)((ulong)uVar18 >> 0x20);
						Wardraft_Combat_Gore_GoreFx.QueueDecal(this,fVar12,UVar32,UVar33,UVar35,fVar16,owner,cell,pMVar4);
						UVar32 = UnityEngine_RaycastHit.get_normal(adStack_d0);
						if ((uVar9 < 3) && (ABS(UVar32.y) < 0.4)) {
							UVar32 = UnityEngine_RaycastHit.get_point(adStack_d0);
							pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
							fVar19 = (pUVar7.downVector).x;
							fVar21 = (pUVar7.downVector).y;
							fVar17 = (pUVar7.downVector).z;
							fVar24 = UnityEngine_Random.Range(0.08,0.2);
							UVar33 = UnityEngine_RaycastHit.get_normal(adStack_d0);
							UVar34 = UnityEngine_Vector3.downVector;
							fVar29 = UnityEngine_Random.Range(0.12,0.3);
							p_01.y = UVar32.y + fVar21 * fVar24;
							p_01.x = UVar32.x + fVar19 * fVar24;
							p_01.z = UVar32.z + fVar17 * fVar24;
							Wardraft_Combat_Gore_GoreFx.QueueDecal(this,fVar12 + 0.12,p_01,UVar33,UVar34,fVar29 * sizeMul,owner,uVar5,pMVar4);
						}
						pMVar4 = 0x0;
						iVar2 = UnityEngine_Random.Range(2,5);
						if (0 < iVar2) {
							do {
								UVar32 = UnityEngine_Random.get_insideUnitSphere();
								UVar33 = UnityEngine_RaycastHit.get_point(adStack_d0);
								UVar34 = UnityEngine_Random.get_insideUnitSphere();
								UVar35 = UnityEngine_RaycastHit.get_normal(adStack_d0);
								fVar24 = UnityEngine_Random.Range(0.92,1.08);
								fVar19 = UnityEngine_Random.Range(0.011,0.022);
								p_00.y = fVar14 + UVar32.y * 0.02;
								p_00.x = fVar10 + UVar32.x * 0.02;
								p_00.z = fVar20 + UVar32.z * 0.02;
								target_00.y = UVar35.y * 0.01 + UVar33.y + fVar16 * UVar34.y * 0.3;
								target_00.x = UVar35.x * 0.01 + UVar33.x + fVar16 * UVar34.x * 0.3;
								target_00.z = UVar35.z * 0.01 + UVar33.z + fVar16 * UVar34.z * 0.3;
								Wardraft_Combat_Gore_GoreFx.AimedDrop(__this_01,ps,p_00,target_00,fVar12 * fVar24,fVar19,pMVar4);
								iVar2 = iVar2 + -1;
							} while (iVar2 != 0);
						}
					}
					else {
		LAB_02c2a4b0:
						pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar25 = (pUVar7.upVector).x;
						uVar26 = (pUVar7.upVector).y;
						fVar21 = (pUVar7.upVector).z;
						fVar12 = fVar21 * fVar21 + (float)uVar25 * (float)uVar25 + (float)uVar26 * (float)uVar26;
						if (UnityEngine_Mathf.Epsilon <= fVar12) {
							fVar17 = fVar24 * fVar21 + (float)uVar18 * (float)uVar25 + fVar19 * (float)uVar26;
							uVar18 = CONCAT44(fVar19 - ((float)uVar26 * fVar17) / fVar12, (float)uVar18 - ((float)uVar25 * fVar17) / fVar12);
							fVar24 = fVar24 - (fVar21 * fVar17) / fVar12;
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar21 = (float)uVar18;
						fVar12 = (float)((ulong)uVar18 >> 0x20);
						fVar17 = fVar24 * fVar24 + fVar21 * fVar21 + fVar12 * fVar12;
						fVar19 = SQRT(fVar17);
						if (fVar19 <= 1e-05) {
							pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar23._0_4_ = (pUVar7.zeroVector).x;
							uVar23._4_4_ = (pUVar7.zeroVector).y;
							fVar19 = (pUVar7.zeroVector).z;
						}
						else {
							uVar23 = CONCAT44(fVar12 / fVar19,fVar21 / fVar19);
							fVar19 = fVar24 / fVar19;
						}
						fVar21 = UnityEngine_Random.Range(0.6,fVar15 * 0.9);
						if (0.0001 < fVar17) {
							pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar30 = (pUVar7.upVector).x;
							uVar31 = (pUVar7.upVector).y;
							fVar12 = (pUVar7.upVector).z;
							if (cRam0000000005e09130 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e09130 = '\x01';
								pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							UVar32 = pUVar7.downVector;
							if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar33.x = fVar10 + (float)uVar23 * fVar21 + (float)uVar30 * 0.3;
							UVar33.z = fVar20 + fVar19 * fVar21 + fVar12 * 0.3;
							pMVar4 = 0x0;
							UVar33.y = fVar14 + (float)((ulong)uVar23 >> 0x20) * fVar21 + (float)uVar31 * 0.3;
							bVar1 = UnityEngine_Physics.Raycast(UVar33,UVar32,&UStack_100,4.0,1,1);
							if (bVar1) {
								UVar32 = UnityEngine_RaycastHit.get_point(&UStack_100);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar19 = fVar10 - UVar32.x;
								fVar21 = fVar14 - UVar32.y;
								fVar12 = fVar20 - UVar32.z;
								fVar16 = SQRT(fVar12 * fVar12 + fVar19 * fVar19 + fVar21 * fVar21) / fVar16 + 0.12;
								pWVar6 = this.S;
								if (fVar16 < 0.15) {
									fVar16 = fStack_1f4;
								}
								if (pWVar6 == null) goto LAB_02c2b088;
								fVar21 = (pWVar6.splatSize).x;
								fVar12 = (pWVar6.splatSize).y;
								fVar19 = UnityEngine_Random.get_value();
								fVar19 = (strength * 0.5 + 0.5) * fVar19;
								if (fVar19 < 0.0) {
									fVar19 = 0.0;
								}
								fVar19 = (fVar21 + (fVar12 - fVar21) * fVar19) * 0.75 * sizeMul;
								UVar32 = UnityEngine_RaycastHit.get_point(&UStack_100);
								UVar33 = UnityEngine_RaycastHit.get_normal(&UStack_100);
								uVar5 = uVar9 & 1 | 2;
								if (3 < uVar9) {
									uVar5 = 0xffffffff;
								}
								UVar34.z = fVar24;
								UVar34.x = (float)(int)uVar18;
								UVar34.y = (float)(int)((ulong)uVar18 >> 0x20);
								Wardraft_Combat_Gore_GoreFx.QueueDecal(this,fVar16,UVar32,UVar33,UVar34,fVar19,owner,uVar5,pMVar4);
								pMVar4 = 0x0;
								iVar2 = UnityEngine_Random.Range(2,4);
								if (0 < iVar2) {
									do {
										UVar32 = UnityEngine_Random.get_insideUnitSphere();
										p.x = fVar10 + UVar32.x * 0.02;
										UVar33 = UnityEngine_RaycastHit.get_point(&UStack_100);
										UVar34 = UnityEngine_Random.get_insideUnitSphere();
										UVar35 = UnityEngine_RaycastHit.get_normal(&UStack_100);
										fVar24 = UnityEngine_Random.Range(0.94,1.06);
										fVar21 = UnityEngine_Random.Range(0.011,0.022);
										p.y = fVar14 + UVar32.y * 0.02;
										p.z = fVar20 + UVar32.z * 0.02;
										target.y = UVar35.y * 0.01 + UVar33.y + fVar19 * UVar34.y * 0.3;
										target.x = UVar35.x * 0.01 + UVar33.x + fVar19 * UVar34.x * 0.3;
										target.z = UVar35.z * 0.01 + UVar33.z + fVar19 * UVar34.z * 0.3;
										Wardraft_Combat_Gore_GoreFx.AimedDrop(__this_00,ps,p,target,fVar16 * fVar24,fVar21,pMVar4);
										iVar2 = iVar2 + -1;
									} while (iVar2 != 0);
								}
							}
						}
					}
					uVar9 = uVar9 + 1;
				} while (uVar9 != uStack_200);
			}
			fStack_1fc = 0.2;
			origin.y = dir.y * 0.35 * reachMul + fVar14 + reachMul * 0.2;
			uVar9 = 0;
			uVar5 = 4;
			if (-1 < rays) {
				uVar5 = 1;
			}
			do {
				fVar11 = UnityEngine_Random.Range(-0.45,0.45);
				fVar15 = UnityEngine_Random.Range(-0.45,0.45);
				UVar32 = UnityEngine_Vector3.downVector;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				origin.x = dir.x * 0.35 * reachMul + fVar10 + fVar11 * reachMul;
				origin.z = dir.z * 0.35 * reachMul + fVar20 + fVar15 * reachMul;
				pMVar4 = 0x0;
				bVar1 = UnityEngine_Physics.Raycast(origin,UVar32,&UStack_130,3.0,1,1);
				if (bVar1) {
					UVar32 = UnityEngine_RaycastHit.get_point(&UStack_130);
					fVar11 = fVar14 - UVar32.y;
					fStack_238 = 0.05;
					if (fVar11 <= 0.05) {
						fVar11 = fStack_238;
					}
					fVar11 = SQRT((fVar11 + fVar11) / 9.81);
					if (fVar11 < 0.2) {
						fVar11 = fStack_1fc;
					}
					UVar32 = UnityEngine_RaycastHit.get_point(&UStack_130);
					UVar33 = UnityEngine_RaycastHit.get_normal(&UStack_130);
					fVar15 = UnityEngine_Random.Range(0.07,0.2);
					pMVar3 = 0xffffffff;
					Wardraft_Combat_Gore_GoreFx.QueueDecal(this,fVar11,UVar32,UVar33,dir,fVar15 * sizeMul,owner,-1,pMVar4);
					UVar32 = UnityEngine_RaycastHit.get_point(&UStack_130);
					UVar33 = UnityEngine_RaycastHit.get_normal(&UStack_130);
					fVar15 = UnityEngine_Random.Range(0.011,0.02);
					target_01.y = UVar32.y + UVar33.y * 0.01;
					target_01.x = UVar32.x + UVar33.x * 0.01;
					target_01.z = UVar32.z + UVar33.z * 0.01;
					Wardraft_Combat_Gore_GoreFx.AimedDrop(__this_02,ps,point,target_01,fVar11,fVar15,pMVar3);
				}
				uVar9 = uVar9 + 1;
			} while (uVar9 < uVar5);
			return;
		}
		LAB_02c2b088:
		ThrowNullReferenceException();
	}

	public void HitSpray(Vector3 point, Vector3 normal, Vector3 dir, int owner = -1)
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreFx_c *pWVar2;
		System_Math_c *__this_00;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar3;
		int iVar4;
		UnityEngine_Object_o *x;
		UnityEngine_ParticleSystem_o *pUVar5;
		uint uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float size;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		UnityEngine_Vector3_o UVar21;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o p_00;
		UnityEngine_Vector3_o point_00;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o v_00;
		UnityEngine_Vector3_o dir_00;
		float fStack_b8;
		float fStack_b4;
		float fStack_ac;

		fVar18 = normal.z;
		fStack_ac = normal.y;
		fVar19 = normal.x;
		if (this.legacy == false) {
			x = this.hitDrops;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				Wardraft_Combat_Gore_GoreFx.ReadEye(pWVar2);
				fStack_b4 = -fVar19;
				fStack_b8 = -fStack_ac;
				fVar8 = -fVar18;
				if (1e-06 <= dir.z * dir.z + dir.x * dir.x + dir.y * dir.y) {
					fStack_b4 = dir.x;
					fStack_b8 = dir.y;
					fVar8 = dir.z;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(fVar8 * fVar8 + fStack_b4 * fStack_b4 + fStack_b8 * fStack_b8);
				if (fVar7 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fStack_b4 = (pUVar3.zeroVector).x;
					fStack_b8 = (pUVar3.zeroVector).y;
					fVar8 = (pUVar3.zeroVector).z;
				}
				else {
					fStack_b4 = fStack_b4 / fVar7;
					fStack_b8 = fStack_b8 / fVar7;
					fVar8 = fVar8 / fVar7;
				}
				fVar7 = fVar18 * fVar18 + fVar19 * fVar19 + fStack_ac * fStack_ac;
				if (fVar7 <= 0.5) {
					fVar19 = -fStack_b4;
					fStack_ac = -fStack_b8;
					fVar18 = -fVar8;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar7 = SQRT(fVar7);
					if (fVar7 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar19 = (pUVar3.zeroVector).x;
						fStack_ac = (pUVar3.zeroVector).y;
						fVar18 = (pUVar3.zeroVector).z;
					}
					else {
						fStack_ac = fStack_ac / fVar7;
						fVar19 = fVar19 / fVar7;
						fVar18 = fVar18 / fVar7;
					}
				}
				pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				fVar7 = Wardraft_Combat_Gore_GoreFx.GroundBelow(point,pWVar2);
				pUVar5 = this.hitPuff;
				fVar12 = fVar19 - fStack_b4 * 0.3;
				fVar20 = fStack_ac - fStack_b8 * 0.3;
				fVar13 = fVar18 - fVar8 * 0.3;
				__this_00 = System_Math_TypeInfo;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					__this_00 = func_0x02600b6c();
				}
				UVar22.x = point.x + fVar19 * 0.01;
				fVar19 = SQRT(fVar13 * fVar13 + fVar12 * fVar12 + fVar20 * fVar20);
				fVar16 = point.y + fStack_ac * 0.01;
				fVar18 = point.z + fVar18 * 0.01;
				if (fVar19 <= 1e-05) {
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar14 = (pUVar3.zeroVector).x;
					fVar17 = (pUVar3.zeroVector).y;
					fVar19 = (pUVar3.zeroVector).z;
				}
				else {
					fVar14 = fVar12 / fVar19;
					fVar17 = fVar20 / fVar19;
					fVar19 = fVar13 / fVar19;
				}
				fVar11 = point.x + fStack_b4 * 0.12;
				fVar9 = point.y + fStack_b8 * 0.12;
				fVar10 = point.z + fVar8 * 0.12;
				UVar22.y = fVar16;
				UVar22.z = fVar18;
				UVar21.y = fVar17;
				UVar21.x = fVar14;
				UVar21.z = fVar19;
				Wardraft_Combat_Gore_GoreFx.PuffAt(__this_00,pUVar5,UVar22,UVar21,3,0.7,in_x3);
				iVar4 = 0xc;
				do {
					pUVar5 = this.hitDrops;
					UVar21 = UnityEngine_Random.get_insideUnitSphere();
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar19 = fVar12 + UVar21.x * 0.5;
					fVar14 = fVar20 + UVar21.y * 0.5;
					fVar17 = fVar13 + UVar21.z * 0.5;
					fVar15 = SQRT(fVar17 * fVar17 + fVar19 * fVar19 + fVar14 * fVar14);
					if (fVar15 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar19 = (pUVar3.zeroVector).x;
						fVar14 = (pUVar3.zeroVector).y;
						fVar17 = (pUVar3.zeroVector).z;
					}
					else {
						fVar19 = fVar19 / fVar15;
						fVar14 = fVar14 / fVar15;
						fVar17 = fVar17 / fVar15;
					}
					fVar15 = UnityEngine_Random.Range(0.8,2.6);
					size = UnityEngine_Random.Range(0.009,0.016);
					p.y = fVar16;
					p.x = UVar22.x;
					p.z = fVar18;
					v.y = fVar14 * fVar15;
					v.x = fVar19 * fVar15;
					v.z = fVar17 * fVar15;
					Wardraft_Combat_Gore_GoreFx.Drop(this,pUVar5,p,v,size,fVar7,false,-1,in_x4);
					iVar4 = iVar4 + -1;
				} while (iVar4 != 0);
				pUVar5 = this.hitDrops;
				iVar4 = 0;
				uVar6 = 0;
				do {
					UVar22 = UnityEngine_Random.get_insideUnitSphere();
					UVar21 = UnityEngine_Random.get_insideUnitSphere();
					pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar18 = (pUVar3.upVector).x;
					fVar19 = (pUVar3.upVector).y;
					fVar12 = (pUVar3.upVector).z;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar13 = fStack_b8 + UVar21.y * 0.35 + fVar19 * 0.05;
					fVar18 = fStack_b4 + UVar21.x * 0.35 + fVar18 * 0.05;
					fVar19 = fVar8 + UVar21.z * 0.35 + fVar12 * 0.05;
					fVar12 = SQRT(fVar19 * fVar19 + fVar18 * fVar18 + fVar13 * fVar13);
					if (fVar12 <= 1e-05) {
						pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar18 = (pUVar3.zeroVector).x;
						fVar13 = (pUVar3.zeroVector).y;
						fVar19 = (pUVar3.zeroVector).z;
					}
					else {
						fVar18 = fVar18 / fVar12;
						fVar13 = fVar13 / fVar12;
						fVar19 = fVar19 / fVar12;
					}
					fVar12 = UnityEngine_Random.Range(2.0,6.0);
					fVar20 = UnityEngine_Random.Range(0.01,0.019);
					p_00.y = fVar9 + UVar22.y * 0.02;
					p_00.x = fVar11 + UVar22.x * 0.02;
					p_00.z = fVar10 + UVar22.z * 0.02;
					v_00.y = fVar13 * fVar12;
					v_00.x = fVar18 * fVar12;
					v_00.z = fVar19 * fVar12;
					Wardraft_Combat_Gore_GoreFx.Drop(this,pUVar5,p_00,v_00,fVar20,fVar7,(uVar6 / 6) * -6 == iVar4,owner,in_x4);
					pUVar5 = this.hitDrops;
					iVar4 = iVar4 + -1;
					uVar6 = uVar6 + 1;
				} while (iVar4 != -0x1a);
				point_00.y = fVar9;
				point_00.x = fVar11;
				point_00.z = fVar10;
				dir_00.y = fStack_b8;
				dir_00.x = fStack_b4;
				dir_00.z = fVar8;
				Wardraft_Combat_Gore_GoreFx.SplatterTimed(this,pUVar5,point_00,dir_00,0.4,owner,false,0.55,4,0.7,in_x5);
				if (this.hitPuff != null) {
					UnityEngine_ParticleSystem.Play(this.hitPuff);
					if (this.hitDrops != null) {
						UnityEngine_ParticleSystem.Play(this.hitDrops);
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreFx.HitSprays = Wardraft_Combat_Gore_GoreFx.HitSprays + 1;
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void Burst(Vector3 point, Vector3 dir, float strength, int regionsGone, int regionsDamaged, int owner)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *pMVar5;
		MethodInfo *in_x5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar7;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *b;
		UnityEngine_ParticleSystem_o *__this_00;
		int iVar8;
		float fVar9;
		double dVar10;
		float fVar11;
		double dVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o dir_01;
		UnityEngine_Vector3_o dir_02;
		UnityEngine_Vector3_o dir_03;
		float fStack_408;
		float fStack_404;
		UnityEngine_ParticleSystem_EmitParams_o UStack_400;
		double adStack_2e0 [18];
		UnityEngine_ParticleSystem_EmitParams_o UStack_250;
		undefined1 auStack_130 [144];

		fVar11 = dir.z;
		fStack_408 = dir.y;
		fStack_404 = dir.x;
		pMVar5 = 0x0;
		func_0x05699bf0(auStack_130,0,0x90);
		func_0x05699bf0(&UStack_250.m_StartLifetimeSet,0,0x90);
		func_0x05699bf0(&UStack_250,0,0x90);
		if (fVar11 * fVar11 + fStack_404 * fStack_404 + fStack_408 * fStack_408 < 1e-06) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_404 = (pUVar6.upVector).x;
			fStack_408 = (pUVar6.upVector).y;
			fVar11 = (pUVar6.upVector).z;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar9 = SQRT(fVar11 * fVar11 + fStack_408 * fStack_408 + fStack_404 * fStack_404);
		if (fVar9 <= 1e-05) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_404 = (pUVar6.zeroVector).x;
			fStack_408 = (pUVar6.zeroVector).y;
			fVar11 = (pUVar6.zeroVector).z;
		}
		else {
			fStack_404 = fStack_404 / fVar9;
			fStack_408 = fStack_408 / fVar9;
			fVar11 = fVar11 / fVar9;
		}
		pWVar7 = this.bursts;
		if (strength < 0.0) {
			strength = 0.0;
		}
		if (pWVar7 == null) goto LAB_02c2c398;
		b = pWVar7[this.nextBurst];
		if ((b == null) || (b.mist == null)) goto LAB_02c2c398;
		bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.mist);
		if (bVar3) {
		LAB_02c2bb50:
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.BurstsRecycled = Wardraft_Combat_Gore_GoreFx.BurstsRecycled + 1;
		}
		else {
			if (b.drops == null) goto LAB_02c2c398;
			bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.drops);
			if (bVar3) goto LAB_02c2bb50;
			if (b.spray == null) goto LAB_02c2c398;
			bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.spray);
			if (bVar3) goto LAB_02c2bb50;
		}
		if (this.bursts == null) goto LAB_02c2c398;
		iVar1 = (int)this.bursts.Length;
		iVar8 = this.nextBurst + 1;
		iVar2 = 0;
		if (iVar1 != 0) {
			iVar2 = iVar8 / iVar1;
		}
		this.nextBurst = iVar8 - iVar2 * iVar1;
		fVar9 = UnityEngine_Time.get_time();
		b.started = fVar9;
		b.owner = owner;
		UVar14.y = fStack_408;
		UVar14.x = fStack_404;
		UVar14.z = fVar11;
		rotation = UnityEngine_Quaternion.LookRotation(UVar14);
		if (b.mist == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.mist,true,0);
		if ((b.mist == null) || (pUVar4 = UnityEngine_Component.get_transform(b.mist), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (b.drops == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.drops,true,0);
		if ((b.drops == null) || (pUVar4 = UnityEngine_Component.get_transform(b.drops), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (b.spray == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.spray,true,0);
		if ((b.spray == null) || (pUVar4 = UnityEngine_Component.get_transform(b.spray), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (this.legacy == false) {
			dir_00.y = fStack_408;
			dir_00.x = fStack_404;
			dir_00.z = fVar11;
			Wardraft_Combat_Gore_GoreFx.SprayBurst(this,b,point,dir_00,strength,owner,false,pMVar5);
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.BurstsPlayed = Wardraft_Combat_Gore_GoreFx.BurstsPlayed + 1;
			dir_01.y = fStack_408;
			dir_01.x = fStack_404;
			dir_01.z = fVar11;
			Wardraft_Combat_Gore_GoreFx.ThrowGibs(this,point,dir_01,strength,regionsGone,regionsDamaged,owner,false,in_x5);
			return;
		}
		fVar9 = strength;
		if (strength <= 0.0) {
			fVar9 = 0.0;
		}
		fVar13 = fVar9 * 20.0 + 22.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar12 = (double)fVar13;
		dVar10 = (double)func_0x05699b50(dVar12,adStack_2e0);
		if (0.0 <= fVar13) {
			if (dVar10 == 0.5) {
				dVar10 = 1.0;
				goto LAB_02c2bdd4;
			}
			dVar12 = (double)(long)(dVar12 + 0.5);
		}
		else if (dVar10 == -0.5) {
			dVar10 = -1.0;
		LAB_02c2bdd4:
			dVar12 = adStack_2e0[0];
			if (((long)adStack_2e0[0] & 1U) != 0) {
				dVar12 = adStack_2e0[0] + dVar10;
			}
		}
		else {
			dVar12 = (double)(long)(dVar12 + -0.5);
		}
		iVar8 = -0x80000000;
		if (dVar12 != INFINITY) {
			iVar8 = (int)dVar12;
		}
		fVar9 = fVar9 * 60.0 + 80.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar12 = (double)fVar9;
		dVar10 = (double)func_0x05699b50(dVar12,adStack_2e0);
		if (0.0 <= fVar9) {
			if (dVar10 == 0.5) {
				dVar10 = 1.0;
				goto LAB_02c2be9c;
			}
			adStack_2e0[0] = (double)(long)(dVar12 + 0.5);
		}
		else if (dVar10 == -0.5) {
			dVar10 = -1.0;
		LAB_02c2be9c:
			if (((long)adStack_2e0[0] & 1U) != 0) {
				adStack_2e0[0] = adStack_2e0[0] + dVar10;
			}
		}
		else {
			adStack_2e0[0] = (double)(long)(dVar12 + -0.5);
		}
		iVar1 = -0x80000000;
		if (adStack_2e0[0] != INFINITY) {
			iVar1 = (int)adStack_2e0[0];
		}
		if (b.mist != null) {
			UnityEngine_ParticleSystem.Emit(b.mist,iVar8);
			if (b.drops != null) {
				UnityEngine_ParticleSystem.Emit(b.drops,iVar1);
				func_0x05699bf0(&UStack_250,0,0x90);
				UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(&UStack_250,false);
				func_0x05699ae0(auStack_130,&UStack_250,0x90);
				iVar8 = 7;
				do {
					UVar14 = UnityEngine_Random.get_insideUnitSphere();
					value.x = (point.x - fStack_404 * 0.2) + UVar14.x * 0.03;
					value.y = (point.y - fStack_408 * 0.2) + UVar14.y * 0.03;
					value.z = (point.z - fVar11 * 0.2) + UVar14.z * 0.03;
					UnityEngine_ParticleSystem_EmitParams.set_position(auStack_130,value);
					UVar14 = UnityEngine_Random.get_insideUnitSphere();
					fVar9 = UnityEngine_Random.Range(0.4,1.4);
					value_00.y = fVar9 * (UVar14.y * 0.6 - fStack_408);
					value_00.z = fVar9 * (UVar14.z * 0.6 - fVar11);
					value_00.x = fVar9 * (UVar14.x * 0.6 - fStack_404);
					UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_130,value_00);
					fVar9 = UnityEngine_Random.Range(0.1,0.26);
					UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_130,fVar9);
					__this_00 = b.mist;
					func_0x05699ae0(adStack_2e0,auStack_130,0x90);
					if (__this_00 == null) goto LAB_02c2c398;
					func_0x05699ae0(&UStack_400,adStack_2e0,0x90);
					UnityEngine_ParticleSystem.Emit(__this_00,&UStack_400,1);
					iVar8 = iVar8 + -1;
				} while (iVar8 != 0);
				if (b.mist != null) {
					UnityEngine_ParticleSystem.Play(b.mist);
					if (b.drops != null) {
						UnityEngine_ParticleSystem.Play(b.drops);
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar5 = (ulong)(uint)owner;
						Wardraft_Combat_Gore_GoreFx.BurstsPlayed = Wardraft_Combat_Gore_GoreFx.BurstsPlayed + 1;
						dir_02.y = fStack_408;
						dir_02.x = fStack_404;
						dir_02.z = fVar11;
						Wardraft_Combat_Gore_GoreFx.ThrowGibs(this,point,dir_02,strength,regionsGone,regionsDamaged,owner,false,in_x5);
						dir_03.y = fStack_408;
						dir_03.x = fStack_404;
						dir_03.z = fVar11;
						Wardraft_Combat_Gore_GoreFx.Splatter(this,point,dir_03,strength,owner,false,pMVar5);
						return;
					}
				}
			}
		}
		LAB_02c2c398:
		ThrowNullReferenceException();
	}

	public void Burst(Vector3 point, Vector3 dir, float strength, int regionsGone, int regionsDamaged, int owner, bool big)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		MethodInfo *pMVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar7;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *b;
		UnityEngine_ParticleSystem_o *pUVar8;
		int iVar9;
		float fVar10;
		double dVar11;
		float fVar12;
		double dVar13;
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Vector3_o dir_01;
		UnityEngine_Vector3_o dir_02;
		UnityEngine_Vector3_o dir_03;
		float fStack_408;
		float fStack_404;
		undefined1 auStack_400 [288];
		double adStack_2e0 [18];
		undefined1 auStack_250 [288];
		undefined1 auStack_130 [144];

		fVar12 = dir.z;
		fStack_408 = dir.y;
		fStack_404 = dir.x;
		pMVar5 = (ulong)big;
		func_0x05699bf0(auStack_130,0,0x90);
		func_0x05699bf0(auStack_250 + 0x90,0,0x90);
		func_0x05699bf0(auStack_250,0,0x90);
		if (fVar12 * fVar12 + fStack_404 * fStack_404 + fStack_408 * fStack_408 < 1e-06) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_404 = (pUVar6.upVector).x;
			fStack_408 = (pUVar6.upVector).y;
			fVar12 = (pUVar6.upVector).z;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar10 = SQRT(fVar12 * fVar12 + fStack_408 * fStack_408 + fStack_404 * fStack_404);
		if (fVar10 <= 1e-05) {
			pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_404 = (pUVar6.zeroVector).x;
			fStack_408 = (pUVar6.zeroVector).y;
			fVar12 = (pUVar6.zeroVector).z;
		}
		else {
			fStack_404 = fStack_404 / fVar10;
			fStack_408 = fStack_408 / fVar10;
			fVar12 = fVar12 / fVar10;
		}
		pWVar7 = this.bursts;
		if (strength < 0.0) {
			strength = 0.0;
		}
		if (pWVar7 == null) goto LAB_02c2c398;
		b = pWVar7[this.nextBurst];
		if ((b == null) || (b.mist == null)) goto LAB_02c2c398;
		bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.mist);
		if (bVar3) {
		LAB_02c2bb50:
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.BurstsRecycled = Wardraft_Combat_Gore_GoreFx.BurstsRecycled + 1;
		}
		else {
			if (b.drops == null) goto LAB_02c2c398;
			bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.drops);
			if (bVar3) goto LAB_02c2bb50;
			if (b.spray == null) goto LAB_02c2c398;
			bVar3 = UnityEngine_ParticleSystem.get_isPlaying(b.spray);
			if (bVar3) goto LAB_02c2bb50;
		}
		if (this.bursts == null) goto LAB_02c2c398;
		iVar1 = (int)this.bursts.Length;
		iVar9 = this.nextBurst + 1;
		iVar2 = 0;
		if (iVar1 != 0) {
			iVar2 = iVar9 / iVar1;
		}
		this.nextBurst = iVar9 - iVar2 * iVar1;
		fVar10 = UnityEngine_Time.get_time();
		b.started = fVar10;
		b.owner = owner;
		UVar15.y = fStack_408;
		UVar15.x = fStack_404;
		UVar15.z = fVar12;
		rotation = UnityEngine_Quaternion.LookRotation(UVar15);
		if (b.mist == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.mist,true,0);
		if ((b.mist == null) || (pUVar4 = UnityEngine_Component.get_transform(b.mist), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (b.drops == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.drops,true,0);
		if ((b.drops == null) || (pUVar4 = UnityEngine_Component.get_transform(b.drops), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (b.spray == null) goto LAB_02c2c398;
		UnityEngine_ParticleSystem.Stop(b.spray,true,0);
		if ((b.spray == null) || (pUVar4 = UnityEngine_Component.get_transform(b.spray), pUVar4 == null)) goto LAB_02c2c398;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,point,rotation);
		if (this.legacy == false) {
			dir_00.y = fStack_408;
			dir_00.x = fStack_404;
			dir_00.z = fVar12;
			Wardraft_Combat_Gore_GoreFx.SprayBurst(this,b,point,dir_00,strength,owner,big,pMVar5);
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.BurstsPlayed = Wardraft_Combat_Gore_GoreFx.BurstsPlayed + 1;
			dir_01.y = fStack_408;
			dir_01.x = fStack_404;
			dir_01.z = fVar12;
			Wardraft_Combat_Gore_GoreFx.ThrowGibs(this,point,dir_01,strength,regionsGone,regionsDamaged,owner,big,method);
			return;
		}
		fVar10 = strength;
		if (strength <= 0.0) {
			fVar10 = 0.0;
		}
		fVar14 = fVar10 * 20.0 + 22.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)fVar14;
		dVar11 = (double)func_0x05699b50(dVar13,adStack_2e0);
		if (0.0 <= fVar14) {
			if (dVar11 == 0.5) {
				dVar11 = 1.0;
				goto LAB_02c2bdd4;
			}
			dVar13 = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar11 == -0.5) {
			dVar11 = -1.0;
		LAB_02c2bdd4:
			dVar13 = adStack_2e0[0];
			if (((long)adStack_2e0[0] & 1U) != 0) {
				dVar13 = adStack_2e0[0] + dVar11;
			}
		}
		else {
			dVar13 = (double)(long)(dVar13 + -0.5);
		}
		iVar9 = -0x80000000;
		if (dVar13 != INFINITY) {
			iVar9 = (int)dVar13;
		}
		fVar10 = fVar10 * 60.0 + 80.0;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar13 = (double)fVar10;
		dVar11 = (double)func_0x05699b50(dVar13,adStack_2e0);
		if (0.0 <= fVar10) {
			if (dVar11 == 0.5) {
				dVar11 = 1.0;
				goto LAB_02c2be9c;
			}
			adStack_2e0[0] = (double)(long)(dVar13 + 0.5);
		}
		else if (dVar11 == -0.5) {
			dVar11 = -1.0;
		LAB_02c2be9c:
			if (((long)adStack_2e0[0] & 1U) != 0) {
				adStack_2e0[0] = adStack_2e0[0] + dVar11;
			}
		}
		else {
			adStack_2e0[0] = (double)(long)(dVar13 + -0.5);
		}
		iVar1 = -0x80000000;
		if (adStack_2e0[0] != INFINITY) {
			iVar1 = (int)adStack_2e0[0];
		}
		if (b.mist != null) {
			UnityEngine_ParticleSystem.Emit(b.mist,iVar9);
			if (b.drops != null) {
				UnityEngine_ParticleSystem.Emit(b.drops,iVar1);
				if (big) {
					if ((this.S == null) || (b.spray == null)) goto LAB_02c2c398;
					UnityEngine_ParticleSystem.Emit(b.spray,this.S.bigSprayDrops);
					func_0x05699bf0(auStack_250,0,0x90);
					UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(auStack_250,false);
					func_0x05699ae0(auStack_250 + 0x90,auStack_250,0x90);
					iVar9 = 0xe;
					do {
						fVar10 = UnityEngine_Random.Range(0.15,1.1);
						UVar15 = UnityEngine_Random.get_insideUnitSphere();
						fVar14 = fVar10 * 0.12 + 0.05;
						value.x = point.x + fStack_404 * fVar10 + UVar15.x * fVar14;
						value.y = point.y + fStack_408 * fVar10 + UVar15.y * fVar14;
						value.z = point.z + fVar12 * fVar10 + UVar15.z * fVar14;
						UnityEngine_ParticleSystem_EmitParams.set_position((auStack_250 + 0x90),value);
						UVar15 = UnityEngine_Random.get_insideUnitSphere();
						fVar14 = UnityEngine_Random.Range(1.2,3.2);
						value_00.y = fVar14 * (fStack_408 + UVar15.y * 0.35);
						value_00.z = fVar14 * (fVar12 + UVar15.z * 0.35);
						value_00.x = fVar14 * (fStack_404 + UVar15.x * 0.35);
						UnityEngine_ParticleSystem_EmitParams.set_velocity((auStack_250 + 0x90),value_00);
						fVar14 = UnityEngine_Random.Range(0.22,0.5);
						UnityEngine_ParticleSystem_EmitParams.set_startSize((auStack_250 + 0x90), (fVar10 * 0.5 + 0.7) * fVar14);
						pUVar8 = b.mist;
						func_0x05699ae0(adStack_2e0,auStack_250 + 0x90,0x90);
						if (pUVar8 == null) goto LAB_02c2c398;
						func_0x05699ae0(auStack_400 + 0x90,adStack_2e0,0x90);
						UnityEngine_ParticleSystem.Emit(pUVar8,(auStack_400 + 0x90),1);
						iVar9 = iVar9 + -1;
					} while (iVar9 != 0);
					if (b.spray == null) goto LAB_02c2c398;
					UnityEngine_ParticleSystem.Play(b.spray);
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreFx.BigSprays = Wardraft_Combat_Gore_GoreFx.BigSprays + 1;
				}
				func_0x05699bf0(auStack_250,0,0x90);
				UnityEngine_ParticleSystem_EmitParams.set_applyShapeToPosition(auStack_250,false);
				func_0x05699ae0(auStack_130,auStack_250,0x90);
				iVar9 = 7;
				do {
					UVar15 = UnityEngine_Random.get_insideUnitSphere();
					value_01.x = (point.x - fStack_404 * 0.2) + UVar15.x * 0.03;
					value_01.y = (point.y - fStack_408 * 0.2) + UVar15.y * 0.03;
					value_01.z = (point.z - fVar12 * 0.2) + UVar15.z * 0.03;
					UnityEngine_ParticleSystem_EmitParams.set_position(auStack_130,value_01);
					UVar15 = UnityEngine_Random.get_insideUnitSphere();
					fVar10 = UnityEngine_Random.Range(0.4,1.4);
					value_02.y = fVar10 * (UVar15.y * 0.6 - fStack_408);
					value_02.z = fVar10 * (UVar15.z * 0.6 - fVar12);
					value_02.x = fVar10 * (UVar15.x * 0.6 - fStack_404);
					UnityEngine_ParticleSystem_EmitParams.set_velocity(auStack_130,value_02);
					fVar10 = UnityEngine_Random.Range(0.1,0.26);
					UnityEngine_ParticleSystem_EmitParams.set_startSize(auStack_130,fVar10);
					pUVar8 = b.mist;
					func_0x05699ae0(adStack_2e0,auStack_130,0x90);
					if (pUVar8 == null) goto LAB_02c2c398;
					func_0x05699ae0(auStack_400,adStack_2e0,0x90);
					UnityEngine_ParticleSystem.Emit(pUVar8,auStack_400,1);
					iVar9 = iVar9 + -1;
				} while (iVar9 != 0);
				if (b.mist != null) {
					UnityEngine_ParticleSystem.Play(b.mist);
					if (b.drops != null) {
						UnityEngine_ParticleSystem.Play(b.drops);
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pMVar5 = (ulong)(uint)owner;
						Wardraft_Combat_Gore_GoreFx.BurstsPlayed = Wardraft_Combat_Gore_GoreFx.BurstsPlayed + 1;
						dir_02.y = fStack_408;
						dir_02.x = fStack_404;
						dir_02.z = fVar12;
						Wardraft_Combat_Gore_GoreFx.ThrowGibs(this,point,dir_02,strength,regionsGone,regionsDamaged,owner,big,method);
						dir_03.y = fStack_408;
						dir_03.x = fStack_404;
						dir_03.z = fVar12;
						Wardraft_Combat_Gore_GoreFx.Splatter(this,point,dir_03,strength,owner,big,pMVar5);
						return;
					}
				}
			}
		}
		LAB_02c2c398:
		ThrowNullReferenceException();
	}

	private void ThrowGibs(Vector3 point, Vector3 dir, float strength, int regionsGone, int regionsDamaged, int owner, bool big)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar3;
		uint uVar4;
		float strength_00;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o at;

		method_00 = (ulong)(uint)owner;
		pWVar3 = this.S;
		if (pWVar3 != null) {
			uVar1 = pWVar3.maxGibsPerBurst;
			uVar2 = (pWVar3.gibsPerRegion).m_Y * regionsGone + (pWVar3.gibsPerRegion).m_X * regionsDamaged;
			uVar4 = 10;
			if (!big) {
				uVar4 = 7;
			}
			if ((int)uVar2 <= (int)uVar4 && 0 < regionsGone) {
				uVar2 = uVar4;
			}
			if ((int)uVar1 < 2) {
				uVar1 = 1;
			}
			if ((int)uVar1 <= (int)uVar2) {
				uVar2 = uVar1;
			}
			if (0 < (int)uVar2) {
				strength_00 = strength + 0.3;
				if (1.0 < strength_00) {
					strength_00 = 1.0;
				}
				uVar4 = 0;
				if (!big) {
					strength_00 = strength;
				}
				do {
					UVar5 = UnityEngine_Random.get_insideUnitSphere();
					at.z = point.z + UVar5.z * 0.03;
					at.y = point.y + UVar5.y * 0.03;
					at.x = point.x + UVar5.x * 0.03;
					Wardraft_Combat_Gore_GoreFx.ThrowGib(this,at,dir,(uVar4 & 1) == 0,owner,strength_00,method_00);
					uVar4 = uVar4 + 1;
				} while (uVar2 != uVar4);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public Color get_LastGibTint()
	{
		return this.BurstTint;
	}

	private void ThrowGib(Vector3 at, Vector3 dir, bool bone, int owner, float strength)
	{
		UnityEngine_MaterialPropertyBlock_o **ppUVar1;
		uint uVar2;
		int iVar3;
		uint uVar4;
		UnityEngine_Transform_o *pUVar5;
		UnityEngine_Mesh_array *pUVar6;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar7;
		UnityEngine_Vector3_StaticFields *pUVar8;
		long lVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		UnityEngine_MaterialPropertyBlock_o *pUVar11;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar12;
		float fVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o rotation;

		if (this.A != null) {
			pUVar6 = this.A.gibs;
			if ((pUVar6 == null) || (pUVar6.Length == 0)) {
				return;
			}
			pWVar7 = this.gibs;
			if (pWVar7 != null) {
				uVar2 = this.nextGib;
				uVar4 = (uint)pWVar7.Length;
				if (uVar4 <= uVar2) {
		LAB_02c2d570:
					ThrowIndexOutOfRangeException();
				}
				pWVar12 = pWVar7[(int)uVar2];
				iVar3 = 0;
				if (uVar4 != 0) {
					iVar3 = (int)(uVar2 + 1) / (int)uVar4;
				}
				this.nextGib = (uVar2 + 1) - iVar3 * uVar4;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar9 = 0x50;
				if (!bone) {
					lVar9 = 0x58;
				}
				lVar9 = *(long *)((long)&Wardraft_Combat_Gore_GoreFx.instance + lVar9);
				if (lVar9 != 0) {
					uVar4 = UnityEngine_Random.Range(0,*(int *)(lVar9 + 0x18));
					if (*(uint *)(lVar9 + 0x18) <= uVar4) goto LAB_02c2d570;
					if ((this.A != null) && (pUVar6 = this.A.gibs, pUVar6 != null)) {
						uVar4 = *(uint *)(lVar9 + (long)(int)uVar4 * 4 + 0x20);
						iVar3 = (int)pUVar6.Length;
						if (iVar3 <= (int)uVar4) {
							uVar4 = UnityEngine_Random.Range(0,iVar3);
						}
						if (((pWVar12 != null) && (this.A != null)) && (pUVar6 = this.A.gibs, pUVar6 != null)) {
							if ((uint)pUVar6.Length <= uVar4) goto LAB_02c2d570;
							if (pWVar12.mf != null) {
								UnityEngine_MeshFilter.set_sharedMesh(pWVar12.mf,pUVar6[(int)uVar4]);
								pUVar11 = this.gibBlock;
								ppUVar1 = &this.gibBlock;
								if (pUVar11 == null) {
									pUVar11 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
									UnityEngine_MaterialPropertyBlock.ctor(pUVar11);
									*ppUVar1 = pUVar11;
									func_0x026009b8(ppUVar1,pUVar11);
									pUVar11 = *ppUVar1;
								}
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar11 != null) {
									UnityEngine_MaterialPropertyBlock.SetColor(pUVar11,Wardraft_Combat_Gore_GoreFx.GibTintId, this.BurstTint);
									if (pWVar12.mr != null) {
										UnityEngine_Renderer.SetPropertyBlock(pWVar12.mr,*ppUVar1);
										if (pWVar12.go != null) {
											pUVar5 = UnityEngine_GameObject.get_transform(pWVar12.go);
											rotation = UnityEngine_Random.get_rotation();
											if (pUVar5 != null) {
												UnityEngine_Transform.SetPositionAndRotation(pUVar5,at,rotation);
												if (pWVar12.go != null) {
													pUVar5 = UnityEngine_GameObject.get_transform(pWVar12.go);
													pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar17 = (pUVar8.oneVector).x;
													fVar18 = (pUVar8.oneVector).y;
													fVar19 = (pUVar8.oneVector).z;
													fVar13 = UnityEngine_Random.Range(0.9,1.4);
													if (pUVar5 != null) {
														UVar20.z = fVar19 * fVar13;
														UVar20.y = fVar18 * fVar13;
														UVar20.x = fVar17 * fVar13;
														UnityEngine_Transform.set_localScale(pUVar5,UVar20);
														if (pWVar12.go != null) {
															UnityEngine_GameObject.SetActive(pWVar12.go,true);
															if (pWVar12.rb != null) {
																UnityEngine_Rigidbody.set_isKinematic(pWVar12.rb,false);
																UVar20 = UnityEngine_Random.get_insideUnitSphere();
																pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
																uVar16 = NEON_fmov(0x3e800000,4);
																uVar14 = (pUVar8.upVector).x;
																uVar15 = (pUVar8.upVector).y;
																fVar13 = (pUVar8.upVector).z;
																fVar17 = dir.x + UVar20.x * 0.55 + (float)uVar14 * (float)uVar16;
																fVar18 = dir.y + UVar20.y * 0.55 + (float)uVar15 * (float)((ulong)uVar16 >> 0x20);
																fVar13 = dir.z + UVar20.z * 0.55 + fVar13 * 0.25;
																if ((System_Math_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																fVar19 = SQRT(fVar13 * fVar13 + fVar17 * fVar17 + fVar18 * fVar18);
																if (fVar19 <= 1e-05) {
																	pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
																	uVar16._0_4_ = (pUVar8.zeroVector).x;
																	uVar16._4_4_ = (pUVar8.zeroVector).y;
																	fVar13 = (pUVar8.zeroVector).z;
																}
																else {
																	uVar16 = CONCAT44(fVar18 / fVar19,fVar17 / fVar19);
																	fVar13 = fVar13 / fVar19;
																}
																if (this.S != null) {
																	fVar18 = this.S.gibSpeed;
																	pUVar10 = pWVar12.rb;
																	fVar19 = UnityEngine_Random.Range(0.5,1.2);
																	fVar17 = strength * 0.59999996 + 0.7;
																	if (strength < 0.0) {
																		fVar17 = 0.7;
																	}
																	if (pUVar10 != null) {
																		value.x = (float)uVar16 * fVar18 * fVar19 * fVar17;
																		value.z = fVar17 * fVar13 * fVar18 * fVar19;
																		value.y = (float)((ulong)uVar16 >> 0x20) * fVar18 * fVar19 * fVar17;
																		UnityEngine_Rigidbody.set_velocity(pUVar10,value);
																		pUVar10 = pWVar12.rb;
																		UVar20 = UnityEngine_Random.get_insideUnitSphere();
																		if (pUVar10 != null) {
																			value_00.z = UVar20.z * 18.0;
																			value_00.y = UVar20.y * 18.0;
																			value_00.x = UVar20.x * 18.0;
																			UnityEngine_Rigidbody.set_angularVelocity(pUVar10,value_00);
																			fVar13 = UnityEngine_Time.get_time();
																			if (this.S != null) {
																				fVar18 = this.S.gibLifetime;
																				fVar17 = UnityEngine_Random.Range(0.85,1.15);
																				pWVar12.owner = owner;
																				pWVar12.died = fVar13 + fVar18 * fVar17;
																				pWVar12.live = true;
																				Wardraft_Combat_Gore_GoreFx. GibsThrown = Wardraft_Combat_Gore_GoreFx_TypeInfo. static_fields.GibsThrown + 1;
																				return;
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
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static int get_WorldMask()
	{
		return 1;
	}

	private void Splatter(Vector3 point, Vector3 dir, float strength, int owner, bool big = False)
	{
		uint uVar1;
		uint cell;
		UnityEngine_Vector3_o travel;
		UnityEngine_Vector3_o UVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar5;
		UnityEngine_Vector3_StaticFields *pUVar6;
		int iVar7;
		int iVar8;
		uint uVar9;
		float fVar10;
		float fVar11;
		double dVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		undefined8 in_d7;
		double dVar17;
		float fVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined8 uVar23;
		float fVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o UVar28;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o origin;
		UnityEngine_RaycastHit_o UStack_140;
		UnityEngine_RaycastHit_o UStack_110;
		UnityEngine_RaycastHit_o UStack_e0;
		double dStack_a8;

		UStack_e0.m_UV.y = 0.0;
		UStack_e0.m_Collider = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_110.m_UV.y = 0.0;
		UStack_110.m_Collider = 0;
		UStack_110.m_UV.x = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		UStack_110.m_Point.z = 0.0;
		UStack_110.m_Normal.x = 0.0;
		UStack_110.m_Point.x = 0.0;
		UStack_110.m_Point.y = 0.0;
		UStack_110.m_FaceID = 0;
		UStack_110.m_Distance = 0.0;
		UStack_110.m_Normal.y = 0.0;
		UStack_110.m_Normal.z = 0.0;
		UStack_140.m_UV.y = 0.0;
		UStack_140.m_Collider = 0;
		UStack_140.m_UV.x = 0.0;
		UStack_140.m_Point.z = 0.0;
		UStack_140.m_Normal.x = 0.0;
		UStack_140.m_Point.x = 0.0;
		UStack_140.m_Point.y = 0.0;
		UStack_140.m_FaceID = 0;
		UStack_140.m_Distance = 0.0;
		UStack_140.m_Normal.y = 0.0;
		UStack_140.m_Normal.z = 0.0;
		fVar10 = strength * 7.0 + 8.0;
		if (strength < 0.0) {
			fVar10 = 8.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar17 = (double)fVar10;
		dVar12 = (double)func_0x05699b50(dVar17,&dStack_a8);
		if (0.0 <= fVar10) {
			if (dVar12 != 0.5) {
				dStack_a8 = (double)(long)(dVar17 + 0.5);
				goto LAB_02c2c630;
			}
			dVar12 = 1.0;
		}
		else {
			if (dVar12 != -0.5) {
				dStack_a8 = (double)(long)(dVar17 + -0.5);
				goto LAB_02c2c630;
			}
			dVar12 = -1.0;
		}
		if (((long)dStack_a8 & 1U) != 0) {
			dStack_a8 = dStack_a8 + dVar12;
		}
		LAB_02c2c630:
		pWVar5 = this.S;
		iVar8 = -0x80000000;
		if (dStack_a8 != INFINITY) {
			iVar8 = (int)dStack_a8;
		}
		iVar7 = 7;
		if (!big) {
			iVar7 = 0;
		}
		if (pWVar5 == null) {
		LAB_02c2d018:
			ThrowNullReferenceException();
		}
		fVar10 = 1.0;
		if (big) {
			fVar10 = pWVar5.bigSprayReach;
		}
		if (0 < iVar8 + iVar7) {
			fVar10 = pWVar5.splatterReach * fVar10;
			in_d7 = point._0_8_;
			fVar11 = 0.26;
			if (!big) {
				fVar11 = 0.32;
			}
			uVar9 = 0;
			do {
				UVar27 = UnityEngine_Random.get_insideUnitSphere();
				pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar21 = (pUVar6.downVector).x;
				uVar22 = (pUVar6.downVector).y;
				fVar18 = (pUVar6.downVector).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar18 = dir.z + fVar11 * UVar27.z + fVar18 * 0.15;
				fVar13 = dir.x + fVar11 * UVar27.x + (float)uVar21 * 0.15;
				fVar14 = dir.y + fVar11 * UVar27.y + (float)uVar22 * 0.15;
				fVar15 = SQRT(fVar18 * fVar18 + fVar13 * fVar13 + fVar14 * fVar14);
				if (fVar15 <= 1e-05) {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar16._0_4_ = (pUVar6.zeroVector).x;
					uVar16._4_4_ = (pUVar6.zeroVector).y;
					fVar18 = (pUVar6.zeroVector).z;
				}
				else {
					uVar16 = CONCAT44(fVar14 / fVar15,fVar13 / fVar15);
					fVar18 = fVar18 / fVar15;
				}
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar13 = (float)((ulong)uVar16 >> 0x20);
				pMVar4 = 0x0;
				UVar27.z = fVar18;
				UVar27.x = (float)(int)uVar16;
				UVar27.y = (float)(int)((ulong)uVar16 >> 0x20);
				bVar3 = UnityEngine_Physics.Raycast(point,UVar27,&UStack_e0,fVar10,1,1);
				if (bVar3) {
					fVar13 = UnityEngine_RaycastHit.get_distance(&UStack_e0);
					UVar27 = UnityEngine_RaycastHit.get_point(&UStack_e0);
					UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_e0);
					pWVar5 = this.S;
					if (pWVar5 == null) goto LAB_02c2d018;
					fVar24 = (pWVar5.splatSize).x;
					fVar15 = (pWVar5.splatSize).y;
					fVar14 = UnityEngine_Random.get_value();
					uVar1 = uVar9 & 1 | 2;
					fVar13 = (strength * 0.4 + 0.6) * ((1.0 - fVar13 / fVar10) * 0.6 + 0.4) * fVar14;
					if (fVar13 < 0.0) {
						fVar13 = 0.0;
					}
					cell = uVar1;
					if (2 < uVar9) {
						cell = 0xffffffff;
					}
					travel.z = fVar18;
					travel.x = (float)(int)uVar16;
					travel.y = (float)(int)((ulong)uVar16 >> 0x20);
					Wardraft_Combat_Gore_GoreFx.AddDecal(this,UVar27,UVar28,travel,(float)in_d7,owner, fVar24 + (fVar15 - fVar24) * fVar13,cell,pMVar4);
					UVar27 = UnityEngine_RaycastHit.get_normal(&UStack_e0);
					if ((uVar9 < 3) && (ABS(UVar27.y) < 0.4)) {
						UVar27 = UnityEngine_RaycastHit.get_point(&UStack_e0);
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						fVar13 = (pUVar6.downVector).x;
						fVar14 = (pUVar6.downVector).y;
						fVar15 = (pUVar6.downVector).z;
						fVar18 = UnityEngine_Random.Range(0.08,0.2);
						UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_e0);
						UVar2 = UnityEngine_Vector3.downVector;
						fVar24 = UnityEngine_Random.Range(0.12,0.3);
						p.y = UVar27.y + fVar14 * fVar18;
						p.x = UVar27.x + fVar13 * fVar18;
						p.z = UVar27.z + fVar15 * fVar18;
						Wardraft_Combat_Gore_GoreFx.AddDecal(this,p,UVar28,UVar2,(float)in_d7,owner,fVar24,uVar1,pMVar4);
					}
				}
				else {
					pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar19 = (pUVar6.upVector).x;
					uVar20 = (pUVar6.upVector).y;
					fVar14 = (pUVar6.upVector).z;
					fVar15 = fVar14 * fVar14 + (float)uVar19 * (float)uVar19 + (float)uVar20 * (float)uVar20;
					if (UnityEngine_Mathf.Epsilon <= fVar15) {
						fVar24 = fVar18 * fVar14 + (float)uVar16 * (float)uVar19 + fVar13 * (float)uVar20;
						uVar16 = CONCAT44(fVar13 - ((float)uVar20 * fVar24) / fVar15, (float)uVar16 - ((float)uVar19 * fVar24) / fVar15);
						fVar18 = fVar18 - (fVar14 * fVar24) / fVar15;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar14 = (float)uVar16;
					fVar15 = (float)((ulong)uVar16 >> 0x20);
					fVar24 = fVar18 * fVar18 + fVar14 * fVar14 + fVar15 * fVar15;
					fVar13 = SQRT(fVar24);
					if (fVar13 <= 1e-05) {
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar23._0_4_ = (pUVar6.zeroVector).x;
						uVar23._4_4_ = (pUVar6.zeroVector).y;
						fVar13 = (pUVar6.zeroVector).z;
					}
					else {
						uVar23 = CONCAT44(fVar15 / fVar13,fVar14 / fVar13);
						fVar13 = fVar18 / fVar13;
					}
					fVar14 = UnityEngine_Random.Range(0.6,fVar10 * 0.9);
					if (0.0001 < fVar24) {
						pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar25 = (pUVar6.upVector).x;
						uVar26 = (pUVar6.upVector).y;
						fVar15 = (pUVar6.upVector).z;
						if (cRam0000000005e09130 == '\0') {
							func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
							cRam0000000005e09130 = '\x01';
							pUVar6 = UnityEngine_Vector3_TypeInfo.static_fields;
						}
						UVar27 = pUVar6.downVector;
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UVar28.x = point.x + (float)uVar23 * fVar14 + (float)uVar25 * 0.3;
						UVar28.z = point.z + fVar13 * fVar14 + fVar15 * 0.3;
						pMVar4 = 0x0;
						UVar28.y = point.y + (float)((ulong)uVar23 >> 0x20) * fVar14 + (float)uVar26 * 0.3;
						bVar3 = UnityEngine_Physics.Raycast(UVar28,UVar27,&UStack_110,4.0,1,1);
						if (bVar3) {
							UVar27 = UnityEngine_RaycastHit.get_point(&UStack_110);
							UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_110);
							pWVar5 = this.S;
							if (pWVar5 == null) goto LAB_02c2d018;
							fVar14 = (pWVar5.splatSize).x;
							fVar15 = (pWVar5.splatSize).y;
							fVar13 = UnityEngine_Random.get_value();
							uVar1 = uVar9 & 1 | 2;
							fVar13 = (strength * 0.5 + 0.5) * fVar13;
							if (fVar13 < 0.0) {
								fVar13 = 0.0;
							}
							if (3 < uVar9) {
								uVar1 = 0xffffffff;
							}
							UVar2.z = fVar18;
							UVar2.x = (float)(int)uVar16;
							UVar2.y = (float)(int)((ulong)uVar16 >> 0x20);
							Wardraft_Combat_Gore_GoreFx.AddDecal(this,UVar27,UVar28,UVar2,(float)in_d7,owner, fVar14 + (fVar15 - fVar14) * fVar13,uVar1,pMVar4);
						}
					}
				}
				uVar9 = uVar9 + 1;
			} while (iVar8 + iVar7 != uVar9);
		}
		iVar8 = 4;
		do {
			fVar10 = UnityEngine_Random.Range(-0.45,0.45);
			fVar11 = UnityEngine_Random.Range(-0.45,0.45);
			UVar27 = UnityEngine_Vector3.downVector;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			origin.z = dir.z * 0.35 + point.z + fVar11;
			origin.x = dir.x * 0.35 + point.x + fVar10;
			pMVar4 = 0x0;
			origin.y = point.y + 0.2 + dir.y * 0.35;
			bVar3 = UnityEngine_Physics.Raycast(origin,UVar27,&UStack_140,3.0,1,1);
			if (bVar3) {
				UVar27 = UnityEngine_RaycastHit.get_point(&UStack_140);
				UVar28 = UnityEngine_RaycastHit.get_normal(&UStack_140);
				fVar10 = UnityEngine_Random.Range(0.07,0.22);
				Wardraft_Combat_Gore_GoreFx.AddDecal(this,UVar27,UVar28,dir,(float)in_d7,owner,fVar10,-1,pMVar4);
			}
			iVar8 = iVar8 + -1;
		} while (iVar8 != 0);
		return;
	}

	public int AddDecal(Vector3 p, Vector3 n, Vector3 travel, float size, int owner, float life = -1, int cell = -1)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		uint i;
		MethodInfo *method_00;
		UnityEngine_Vector3_StaticFields *pUVar4;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar5;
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
		UnityEngine_Vector3_o UVar16;
		float in_stack_00000018;
		float fStack_e8;
		float fStack_e4;

		fVar12 = n.z;
		fVar11 = n.y;
		fVar10 = n.x;
		method_00 = (ulong)(uint)cell;
		i = Wardraft_Combat_Gore_GoreFx.FreeDecalSlot(this,owner,method_00);
		if (this.decals != null) {
			iVar1 = (int)this.decals.Length;
			iVar2 = 0;
			if (iVar1 != 0) {
				iVar2 = (int)(i + 1) / iVar1;
			}
			this.nextDecal = (i + 1) - iVar2 * iVar1;
			if (-1 < owner) {
				in_stack_00000018 = 1e+09;
			}
			fVar13 = fVar12 * fVar12 + fVar10 * fVar10 + fVar11 * fVar11;
			fVar14 = travel.x;
			fVar15 = travel.y;
			fVar6 = travel.z;
			if (UnityEngine_Mathf.Epsilon <= fVar13) {
				fVar6 = fVar12 * travel.z + fVar10 * travel.x + fVar11 * travel.y;
				fVar14 = travel.x - (fVar10 * fVar6) / fVar13;
				fVar15 = travel.y - (fVar11 * fVar6) / fVar13;
				fVar6 = travel.z - (fVar12 * fVar6) / fVar13;
			}
			if (0.0001 <= fVar14 * fVar14 + fVar15 * fVar15 + fVar6 * fVar6) {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar7 = SQRT(travel.z * travel.z + travel.x * travel.x + travel.y * travel.y);
				if (fVar7 <= 1e-05) {
					pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar8 = (pUVar4.zeroVector).x;
					fVar9 = (pUVar4.zeroVector).y;
					fVar7 = (pUVar4.zeroVector).z;
				}
				else {
					fVar8 = travel.x / fVar7;
					fVar9 = travel.y / fVar7;
					fVar7 = travel.z / fVar7;
				}
				fVar7 = 1.0 - ABS(fVar12 * fVar7 + fVar10 * fVar8 + fVar11 * fVar9);
				bVar3 = fVar7 < 0.0;
				if (1.0 < fVar7) {
					fVar7 = 1.0;
				}
				if (bVar3) {
					fVar7 = 0.0;
				}
				fVar7 = *(float *)(&UNK_01156b48 /* constant table: float[] {1.2, 0.8, 1.8, 1.6} or int[] {1067030938, 1061997773, 1072064102, 1070386381} */ + (ulong)(1 < cell) * 4) * fVar7 + 1.0;
			}
			else {
				UVar16 = UnityEngine_Random.get_onUnitSphere();
				fVar14 = fVar11 * UVar16.z - fVar12 * UVar16.y;
				fVar15 = fVar12 * UVar16.x - fVar10 * UVar16.z;
				fVar6 = fVar10 * UVar16.y - fVar11 * UVar16.x;
				fVar7 = 1.0;
			}
			pWVar5 = this.decals;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = SQRT(fVar13);
			if (fVar13 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fStack_e4 = (pUVar4.zeroVector).x;
				fStack_e8 = (pUVar4.zeroVector).y;
				fVar13 = (pUVar4.zeroVector).z;
			}
			else {
				fStack_e4 = fVar10 / fVar13;
				fStack_e8 = fVar11 / fVar13;
				fVar13 = fVar12 / fVar13;
			}
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar8 = SQRT(fVar6 * fVar6 + fVar14 * fVar14 + fVar15 * fVar15);
			if (fVar8 <= 1e-05) {
				pUVar4 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar14 = (pUVar4.zeroVector).x;
				fVar15 = (pUVar4.zeroVector).y;
				fVar6 = (pUVar4.zeroVector).z;
			}
			else {
				fVar14 = fVar14 / fVar8;
				fVar15 = fVar15 / fVar8;
				fVar6 = fVar6 / fVar8;
			}
			fVar8 = UnityEngine_Time.get_time();
			if (in_stack_00000018 <= 0.0) {
				if (this.S == null) goto LAB_02c29240;
				in_stack_00000018 = this.S.decalLifetime;
			}
			if (cell < 0) {
				method_00 = 0x0;
				cell = UnityEngine_Random.Range(0,2);
			}
			if (pWVar5 != null) {
				if (i < (uint)pWVar5.Length) {
					pWVar5[(int)i].n.y = fStack_e8;
					pWVar5[(int)i].n.z = fVar13;
					pWVar5[(int)i].life = in_stack_00000018;
					pWVar5[(int)i].t.z = fVar6;
					pWVar5[(int)i].size = life;
					pWVar5[(int)i].stretch = fVar7;
					pWVar5[(int)i].born = fVar8;
					pWVar5[(int)i].t.x = fVar14;
					pWVar5[(int)i].t.y = fVar15;
					pWVar5[(int)i].p.x = p.x + fVar10 * 0.003;
					pWVar5[(int)i].p.y = p.y + fVar11 * 0.003;
					pWVar5[(int)i].p.z = p.z + fVar12 * 0.003;
					pWVar5[(int)i].n.x = fStack_e4;
					pWVar5[(int)i].cell = cell;
					pWVar5[(int)i].owner = owner;
					pWVar5[(int)i].live = true;
					pWVar5[(int)i].poolStart = 0.0;
					pWVar5[(int)i].poolSeed = 0.0;
					pWVar5[(int)i].poolSeconds = 0.0;
					pWVar5[(int)i].field_0x4b = 0;
					*(undefined2 *)&pWVar5[(int)i].pool = 0;
					Wardraft_Combat_Gore_GoreFx.WriteDecal(this,i,method_00);
					this.decalsDirty = true;
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_Gore_GoreFx.DecalsPlaced = Wardraft_Combat_Gore_GoreFx.DecalsPlaced + 1;
					return i;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02c29240:
		ThrowNullReferenceException();
	}

	private int FreeDecalSlot(int newOwner)
	{
		uint uVar1;
		int iVar2;
		Wardraft_Combat_Gore_GoreFx_c *pWVar3;
		bool bVar4;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar5;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar6;
		uint uVar7;
		float fVar8;
		ulong uVar9;
		long lVar10;
		int iVar11;
		ulong uVar12;
		uint uVar13;
		float fVar14;

		pWVar5 = this.decals;
		if (pWVar5 == null) {
		LAB_02c2d6f0:
			ThrowNullReferenceException();
		}
		uVar9 = pWVar5.Length;
		iVar11 = this.nextDecal;
		uVar7 = (uint)uVar9;
		if (0 < (int)uVar7) {
			uVar13 = 0;
			do {
				iVar2 = 0;
				if (uVar7 != 0) {
					iVar2 = (int)(iVar11 + uVar13) / (int)uVar7;
				}
				uVar1 = (iVar11 + uVar13) - iVar2 * uVar7;
				if (uVar7 <= uVar1) goto LAB_02c2d778;
				if (pWVar5[(int)uVar1].live == false) {
					return uVar1;
				}
				uVar13 = uVar13 + 1;
			} while (uVar7 != uVar13);
			if (0 < (int)uVar7) {
				lVar10 = 0;
				uVar12 = 0;
				uVar7 = 0x7fffffff;
				fVar8 = 3.4028235e+38;
				do {
					if ((uint)pWVar5.Length <= uVar12) {
		LAB_02c2d778:
						ThrowIndexOutOfRangeException();
					}
					iVar2 = *(int *)((long)&pWVar5[0].owner + lVar10);
					fVar14 = *(float *)((long)&pWVar5[0].born + lVar10);
					if (iVar2 < 0) {
						uVar13 = 0;
					}
					else {
						uVar1 = *(uint *)(&pWVar5[0].live + lVar10);
						if ((Wardraft_Combat_Gore_GoreSystem_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = Wardraft_Combat_Gore_GoreSystem.BodyShowing(iVar2);
						if (bVar4) {
							if (iVar2 == newOwner) {
								uVar13 = 3;
								if ((uVar1 & 0x100) != 0) {
									uVar13 = 4;
								}
							}
							else {
								uVar13 = 2;
							}
						}
						else {
							uVar13 = 1;
						}
					}
					if ((uVar13 < uVar7) || ((fVar14 < fVar8 && (uVar13 == uVar7)))) {
						iVar11 = (int)uVar12;
						fVar8 = fVar14;
						uVar7 = uVar13;
					}
					if ((uVar9 & 0xffffffff) - 1 == uVar12) goto LAB_02c2d6f8;
					pWVar5 = this.decals;
					uVar12 = uVar12 + 1;
					lVar10 = lVar10 + 0x4c;
				} while (pWVar5 != null);
				goto LAB_02c2d6f0;
			}
		}
		uVar7 = 0x7fffffff;
		LAB_02c2d6f8:
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
		pWVar6 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
		pWVar6.DecalsRecycled = pWVar6.DecalsRecycled + 1;
		if (1 < uVar7) {
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
			}
			pWVar6.DecalsRecycledFromShowingBody = pWVar6.DecalsRecycledFromShowingBody + 1;
		}
		return iVar11;
	}

	private void WriteDecal(int i)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		uint uVar5;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar6;
		ulong uVar7;
		UnityEngine_Vector4_StaticFields *pUVar8;
		UnityEngine_Color32_array *pUVar9;
		ulong uVar10;
		UnityEngine_Vector2_array *pUVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		UnityEngine_Vector3_array *pUVar13;
		uint uVar14;
		uint uVar15;
		ulong uVar16;
		uint uVar17;
		ulong uVar18;
		UnityEngine_Vector4_array *pUVar19;
		float fVar20;
		double dVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		UnityEngine_Vector2_o UVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		double dVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		double dStack_48;

		pWVar6 = this.decals;
		if (pWVar6 == null) goto LAB_02c2ddb0;
		if ((uint)pWVar6.Length <= (uint)i) goto LAB_02c2ddac;
		uVar5 = i << 2;
		if ((pWVar6[i].live & 1U) == 0) {
			pUVar13 = this.dv;
			if (pUVar13 == null) goto LAB_02c2ddb0;
			uVar7 = (ulong)(int)uVar5;
			uVar10 = uVar7 | 3;
			if ((uint)uVar10 < (uint)pUVar13.Length) {
				pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar23 = (pUVar12.zeroVector).x;
				fVar22 = (pUVar12.zeroVector).y;
				fVar20 = (pUVar12.zeroVector).z;
				pUVar13[uVar10].x = fVar23;
				pUVar13[uVar10].y = fVar22;
				pUVar13[uVar10].z = fVar20;
				uVar10 = uVar7 | 2;
				if ((uint)uVar10 < (uint)pUVar13.Length) {
					pUVar13[uVar10].x = fVar23;
					pUVar13[uVar10].y = fVar22;
					pUVar13[uVar10].z = fVar20;
					uVar10 = uVar7 | 1;
					if ((uint)uVar10 < (uint)pUVar13.Length) {
						pUVar13[uVar10].x = fVar23;
						pUVar13[uVar10].y = fVar22;
						pUVar13[uVar10].z = fVar20;
						if (uVar5 < (uint)pUVar13.Length) {
							pUVar13[uVar7].x = fVar23;
							pUVar13[uVar7].y = fVar22;
							pUVar13[uVar7].z = fVar20;
							return;
						}
					}
				}
			}
			goto LAB_02c2ddac;
		}
		pUVar13 = this.dv;
		if (pUVar13 == null) goto LAB_02c2ddb0;
		if ((uint)pUVar13.Length <= uVar5) goto LAB_02c2ddac;
		fVar27 = pWVar6[i].p.z;
		fVar20 = pWVar6[i].n.x;
		fVar22 = pWVar6[i].n.y;
		fVar23 = pWVar6[i].n.z;
		fVar31 = pWVar6[i].t.x;
		fVar32 = pWVar6[i].t.y;
		fVar34 = pWVar6[i].t.z;
		fVar36 = pWVar6[i].size;
		fVar37 = pWVar6[i].stretch;
		fVar28 = pWVar6[i].born;
		fVar24 = pWVar6[i].p.x;
		fVar26 = pWVar6[i].p.y;
		fVar35 = fVar37 * fVar31 * fVar36 * 0.5;
		fVar33 = fVar37 * fVar32 * fVar36 * 0.5;
		fVar37 = fVar37 * fVar34 * fVar36 * 0.5;
		uVar7 = (ulong)(int)uVar5;
		fVar30 = fVar36 * (fVar22 * fVar34 - fVar23 * fVar32) * 0.5;
		fVar34 = fVar36 * (fVar23 * fVar31 - fVar20 * fVar34) * 0.5;
		fVar31 = (fVar20 * fVar32 - fVar22 * fVar31) * fVar36 * 0.5;
		fVar36 = fVar24 - fVar35;
		fVar38 = fVar26 - fVar33;
		fVar39 = fVar27 - fVar37;
		fVar32 = pWVar6[i].life;
		fVar20 = pWVar6[i].poolStart;
		fVar22 = pWVar6[i].poolSeed;
		fVar23 = pWVar6[i].poolSeconds;
		iVar3 = pWVar6[i].cell;
		bVar4 = pWVar6[i].pool;
		pUVar13[uVar7].x = fVar36 - fVar30;
		pUVar13[uVar7].y = fVar38 - fVar34;
		pUVar13[uVar7].z = fVar39 - fVar31;
		pUVar13 = this.dv;
		if (pUVar13 == null) goto LAB_02c2ddb0;
		uVar10 = uVar7 | 1;
		uVar14 = (uint)uVar10;
		if ((uint)pUVar13.Length <= uVar14) goto LAB_02c2ddac;
		pUVar13[uVar10].x = fVar30 + fVar36;
		pUVar13[uVar10].y = fVar34 + fVar38;
		pUVar13[uVar10].z = fVar31 + fVar39;
		pUVar13 = this.dv;
		if (pUVar13 == null) goto LAB_02c2ddb0;
		uVar16 = uVar7 | 2;
		uVar15 = (uint)uVar16;
		if ((uint)pUVar13.Length <= uVar15) goto LAB_02c2ddac;
		fVar24 = fVar24 + fVar35;
		fVar26 = fVar26 + fVar33;
		fVar27 = fVar27 + fVar37;
		pUVar13[uVar16].x = fVar30 + fVar24;
		pUVar13[uVar16].y = fVar34 + fVar26;
		pUVar13[uVar16].z = fVar31 + fVar27;
		pUVar13 = this.dv;
		if (pUVar13 == null) goto LAB_02c2ddb0;
		uVar18 = uVar7 | 3;
		uVar17 = (uint)uVar18;
		if ((uint)pUVar13.Length <= uVar17) goto LAB_02c2ddac;
		pUVar13[uVar18].x = fVar24 - fVar30;
		pUVar13[uVar18].y = fVar26 - fVar34;
		pUVar13[uVar18].z = fVar27 - fVar31;
		if ((bVar4 & 1U) == 0) {
			pUVar11 = this.duv;
			iVar1 = iVar3;
			if (iVar3 < 0) {
				iVar1 = iVar3 + 1;
			}
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar5) goto LAB_02c2ddac;
			fVar20 = (float)(iVar1 >> 1) * 0.5;
			fVar22 = (float)(iVar3 % 2) * 0.5;
			pUVar11[uVar7].x = fVar22;
			pUVar11[uVar7].y = fVar20;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar14) goto LAB_02c2ddac;
			pUVar11[uVar10].x = fVar22;
			pUVar11[uVar10].y = fVar20 + 0.5;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar15) goto LAB_02c2ddac;
			pUVar11[uVar16].x = fVar22 + 0.5;
			pUVar11[uVar16].y = fVar20 + 0.5;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar17) goto LAB_02c2ddac;
			pUVar11[uVar18].x = fVar22 + 0.5;
			pUVar11[uVar18].y = fVar20;
			pUVar19 = this.duv1;
			if (pUVar19 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar19.Length <= uVar17) goto LAB_02c2ddac;
			pUVar8 = UnityEngine_Vector4_TypeInfo.static_fields;
			fVar20 = (pUVar8.zeroVector).x;
			fVar22 = (pUVar8.zeroVector).y;
			fVar23 = (pUVar8.zeroVector).z;
			fVar24 = (pUVar8.zeroVector).w;
			pUVar19[uVar18].x = fVar20;
			pUVar19[uVar18].y = fVar22;
			pUVar19[uVar18].z = fVar23;
			pUVar19[uVar18].w = fVar24;
			if ((uint)pUVar19.Length <= uVar15) goto LAB_02c2ddac;
			pUVar19[uVar16].x = fVar20;
			pUVar19[uVar16].y = fVar22;
			pUVar19[uVar16].z = fVar23;
			pUVar19[uVar16].w = fVar24;
			if ((uint)pUVar19.Length <= uVar14) goto LAB_02c2ddac;
			pUVar19[uVar10].x = fVar20;
			pUVar19[uVar10].y = fVar22;
			pUVar19[uVar10].z = fVar23;
			pUVar19[uVar10].w = fVar24;
			uVar2 = (uint)pUVar19.Length;
		}
		else {
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar5) goto LAB_02c2ddac;
			pUVar11[uVar7].x = 0.0;
			pUVar11[uVar7].y = 0.0;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar14) goto LAB_02c2ddac;
			pUVar11[uVar10].x = 0.0;
			pUVar11[uVar10].y = 1.0;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar15) goto LAB_02c2ddac;
			UVar25 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
			pUVar11[uVar16] = UVar25;
			pUVar11 = this.duv;
			if (pUVar11 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar11.Length <= uVar17) goto LAB_02c2ddac;
			pUVar11[uVar18].x = 1.0;
			pUVar11[uVar18].y = 0.0;
			pUVar19 = this.duv1;
			if (pUVar19 == null) goto LAB_02c2ddb0;
			if ((uint)pUVar19.Length <= uVar17) goto LAB_02c2ddac;
			pUVar19[uVar18].x = fVar20;
			pUVar19[uVar18].y = fVar22;
			pUVar19[uVar18].z = fVar23;
			pUVar19[uVar18].w = 1.0;
			if ((uint)pUVar19.Length <= uVar15) goto LAB_02c2ddac;
			pUVar19[uVar16].x = fVar20;
			pUVar19[uVar16].y = fVar22;
			pUVar19[uVar16].z = fVar23;
			pUVar19[uVar16].w = 1.0;
			if ((uint)pUVar19.Length <= uVar14) goto LAB_02c2ddac;
			pUVar19[uVar10].x = fVar20;
			pUVar19[uVar10].y = fVar22;
			pUVar19[uVar10].z = fVar23;
			pUVar19[uVar10].w = 1.0;
			uVar2 = (uint)pUVar19.Length;
			fVar24 = 1.0;
		}
		if (uVar2 <= uVar5) goto LAB_02c2ddac;
		pUVar19[uVar7].x = fVar20;
		pUVar19[uVar7].y = fVar22;
		pUVar19[uVar7].z = fVar23;
		pUVar19[uVar7].w = fVar24;
		fVar20 = UnityEngine_Time.get_time();
		fVar22 = ((fVar28 + fVar32) - fVar20) / 3.0;
		fVar20 = fVar22;
		if (1.0 < fVar22) {
			fVar20 = 1.0;
		}
		fVar20 = fVar20 * 255.0;
		if (fVar22 < 0.0) {
			fVar20 = 0.0;
		}
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar29 = (double)fVar20;
		dVar21 = (double)func_0x05699b50(dVar29,&dStack_48);
		if (0.0 <= fVar20) {
			if (dVar21 == 0.5) {
				dVar21 = 1.0;
				goto LAB_02c2dcf0;
			}
			dStack_48 = (double)(long)(dVar29 + 0.5);
		}
		else if (dVar21 == -0.5) {
			dVar21 = -1.0;
		LAB_02c2dcf0:
			if (((long)dStack_48 & 1U) != 0) {
				dStack_48 = dStack_48 + dVar21;
			}
		}
		else {
			dStack_48 = (double)(long)(dVar29 + -0.5);
		}
		pUVar9 = this.dcol;
		uVar2 = 0xffffff;
		if (dStack_48 != INFINITY) {
			uVar2 = (int)dStack_48 << 0x18 | 0xffffff;
		}
		if (pUVar9 == null) {
		LAB_02c2ddb0:
			ThrowNullReferenceException();
		}
		if ((((uVar17 < (uint)pUVar9.Length) && ((&pUVar9[0].rgba)[uVar18] = uVar2, uVar15 < (uint)pUVar9.Length)) && ((&pUVar9[0].rgba)[uVar16] = uVar2, uVar14 < (uint)pUVar9.Length)) && ((&pUVar9[0].rgba)[uVar10] = uVar2, uVar5 < (uint)pUVar9.Length)) {
			(&pUVar9[0].rgba)[uVar7] = uVar2;
			return;
		}
		LAB_02c2ddac:
		ThrowIndexOutOfRangeException();
	}

	private void UpdateDecals()
	{
		uint uVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		UnityEngine_Mesh_o *pUVar5;
		MethodInfo *in_x2;
		UnityEngine_Vector4_array *pUVar6;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar7;
		ulong uVar8;
		long lVar9;
		float fVar10;
		float fVar11;
		float fVar12;

		fVar10 = UnityEngine_Time.get_time();
		if (this.nextDecalFade <= fVar10) {
			fVar10 = UnityEngine_Time.get_time();
			pWVar7 = this.decals;
			this.nextDecalFade = fVar10 + 0.2;
			if (pWVar7 != null) {
				lVar9 = 0;
				uVar8 = 0;
				do {
					uVar1 = (uint)pWVar7.Length;
					if ((long)(int)uVar1 <= (long)uVar8) goto LAB_02c2dde0;
					if (uVar1 <= uVar8) {
		LAB_02c2df3c:
						ThrowIndexOutOfRangeException();
					}
					if (((&pWVar7[0].live)[lVar9] != false) && (fVar10 = *(float *)((long)&pWVar7[0].life + lVar9), fVar10 < 1e+09)) {
						fVar12 = *(float *)((long)&pWVar7[0].born + lVar9);
						fVar11 = UnityEngine_Time.get_time();
						fVar11 = (fVar10 + fVar12) - fVar11;
						if (fVar11 <= 0.0) {
							pWVar7 = this.decals;
							if (pWVar7 == null) break;
							if ((uint)pWVar7.Length <= uVar8) goto LAB_02c2df3c;
							(&pWVar7[0].live)[lVar9] = false;
						}
						else if (3.0 <= fVar11) goto LAB_02c2df10;
						Wardraft_Combat_Gore_GoreFx.WriteDecal(this,(int)uVar8,in_x2);
						this.decalsDirty = true;
					}
		LAB_02c2df10:
					pWVar7 = this.decals;
					uVar8 = uVar8 + 1;
					lVar9 = lVar9 + 0x4c;
				} while (pWVar7 != null);
			}
		}
		else {
		LAB_02c2dde0:
			if (this.decalsDirty == false) {
				return;
			}
			this.decalsDirty = false;
			if (this.decalMesh != null) {
				UnityEngine_Mesh.set_vertices(this.decalMesh,this.dv);
				if (this.decalMesh != null) {
					UnityEngine_Mesh.set_uv(this.decalMesh,this.duv);
					if (this.decalMesh != null) {
						UnityEngine_Mesh.set_colors32(this.decalMesh,this.dcol);
						pUVar5 = this.decalMesh;
						if (pUVar5 != null) {
							pUVar6 = this.duv1;
							uVar4 = FUN_054652b8(pUVar6,0,pUVar6,0);
							uVar2 = FUN_05448fc0(1);
							uVar3 = FUN_054652b8(pUVar6,0);
							FUN_054490d0(pUVar5,uVar2,0,4,pUVar6,uVar3,0,uVar4,0);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void FadeOwner(int owner, float seconds = 1)
	{
		uint uVar1;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_01;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar2;
		ulong uVar3;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar4;
		bool *pbVar5;
		long lVar6;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar7;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar8;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar9;
		uint uVar10;
		ulong uVar11;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar12;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar13;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar14;
		float fVar15;
		float fVar16;
		float fVar17;

		pWVar2 = this.decals;
		if (pWVar2 != null) {
			__this_00 = this;
			if (0 < (int)pWVar2.Length) {
				lVar6 = 0;
				uVar11 = 0;
				uVar3 = pWVar2.Length & 0xffffffff;
				do {
					if (uVar3 <= uVar11) goto LAB_02c2e1c0;
					if (((&pWVar2[0].live)[lVar6] != false) && (*(int *)((long)&pWVar2[0].owner + lVar6) == owner)) {
						fVar16 = *(float *)((long)&pWVar2[0].born + lVar6);
						fVar17 = *(float *)((long)&pWVar2[0].life + lVar6);
						fVar15 = UnityEngine_Time.get_time();
						pWVar12 = this.decals;
						fVar15 = (fVar16 + fVar17) - fVar15;
						if (seconds <= fVar15) {
							fVar15 = seconds;
						}
						if (pWVar12 == null) goto LAB_02c2e1c4;
						fVar16 = UnityEngine_Time.get_time();
						pWVar2 = this.decals;
						if (pWVar2 == null) goto LAB_02c2e1c4;
						if (((uint)pWVar2.Length <= uVar11) || ((uint)pWVar12.Length <= uVar11)) goto LAB_02c2e1c0;
						if (fVar15 <= 0.01) {
							fVar15 = 0.01;
						}
						*(float *)((long)&pWVar12[0].life + lVar6) = fVar15 + (fVar16 - *(float *)((long)&pWVar2[0].born + lVar6));
						__this_00 = extraout_x0;
					}
					uVar1 = (uint)pWVar2.Length;
					uVar3 = (ulong)uVar1;
					uVar11 = uVar11 + 1;
					lVar6 = lVar6 + 0x4c;
				} while ((long)uVar11 < (long)(int)uVar1);
			}
			pWVar7 = this.gibs;
			if (pWVar7 != null) {
				uVar1 = (uint)pWVar7.Length;
				if (0 < (int)uVar1) {
					uVar10 = 0;
					do {
						if (uVar1 <= uVar10) goto LAB_02c2e1c0;
						pWVar13 = pWVar7[(int)uVar10];
						if (pWVar13 == null) goto LAB_02c2e1c4;
						if ((pWVar13.live != false) && (pWVar13.owner == owner)) {
							fVar15 = pWVar13.died;
							fVar16 = UnityEngine_Time.get_time();
							if (fVar16 + seconds <= fVar15) {
								fVar15 = fVar16 + seconds;
							}
							pWVar13.died = fVar15;
							__this_00 = extraout_x0_00;
						}
						uVar1 = (uint)pWVar7.Length;
						uVar10 = uVar10 + 1;
					} while ((int)uVar10 < (int)uVar1);
				}
				pWVar8 = this.bleeders;
				if (pWVar8 != null) {
					uVar1 = (uint)pWVar8.Length;
					if (0 < (int)uVar1) {
						uVar10 = 0;
						do {
							if (uVar1 <= uVar10) goto LAB_02c2e1c0;
							b = pWVar8[(int)uVar10];
							if (b == null) goto LAB_02c2e1c4;
							if ((b.live != false) && (b.owner == owner)) {
								Wardraft_Combat_Gore_GoreFx.StopBleeder(__this_00,b,method);
								__this_00 = extraout_x0_01;
							}
							uVar1 = (uint)pWVar8.Length;
							uVar10 = uVar10 + 1;
						} while ((int)uVar10 < (int)uVar1);
					}
					pWVar9 = this.stuck;
					if (pWVar9 != null) {
						uVar1 = (uint)pWVar9.Length;
						if (0 < (int)uVar1) {
							uVar10 = 0;
							do {
								if (uVar1 <= uVar10) goto LAB_02c2e1c0;
								pWVar14 = pWVar9[(int)uVar10];
								if (pWVar14 == null) goto LAB_02c2e1c4;
								if ((pWVar14.live != false) && (pWVar14.owner == owner)) {
									fVar15 = pWVar14.died;
									fVar16 = UnityEngine_Time.get_time();
									if (fVar16 + seconds <= fVar15) {
										fVar15 = fVar16 + seconds;
									}
									pWVar14.died = fVar15;
								}
								uVar1 = (uint)pWVar9.Length;
								uVar10 = uVar10 + 1;
							} while ((int)uVar10 < (int)uVar1);
						}
						pWVar4 = this.pools;
						if (pWVar4 != null) {
							uVar1 = (uint)pWVar4.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar11 = 0;
								pbVar5 = &pWVar4[0].live;
								do {
									if (uVar1 <= uVar11) {
		LAB_02c2e1c0:
										ThrowIndexOutOfRangeException();
									}
									if ((*pbVar5 != false) && (*(int *)(pbVar5 + -0x30) == owner)) {
										*pbVar5 = false;
									}
									uVar11 = uVar11 + 1;
									pbVar5 = pbVar5 + 0x38;
								} while ((long)uVar11 < (long)(int)uVar1);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c2e1c4:
		ThrowNullReferenceException();
	}

	public void ClearOwner(int owner)
	{
		uint uVar1;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_01;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_02;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar2;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar3;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar4;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar5;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar6;
		bool *pbVar7;
		ulong uVar8;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar9;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar10;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar11;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar12;
		uint uVar13;
		long lVar14;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar15;

		pWVar2 = this.decals;
		if (pWVar2 != null) {
			lVar14 = 0;
			uVar8 = 0;
			__this_00 = this;
			do {
				uVar1 = (uint)pWVar2.Length;
				if ((long)(int)uVar1 <= (long)uVar8) {
					pWVar5 = this.pending;
					if (pWVar5 != null) {
						uVar1 = (uint)pWVar5.Length;
						if ((long)((ulong)uVar1 << 0x20) < 1) goto LAB_02c2e30c;
						uVar8 = 0;
						pbVar7 = &pWVar5[0].live;
						goto LAB_02c2e2e4;
					}
					break;
				}
				if (uVar1 <= uVar8) goto LAB_02c2e528;
				if (((&pWVar2[0].live)[lVar14] != false) && (*(int *)((long)&pWVar2[0].owner + lVar14) == owner)) {
					(&pWVar2[0].live)[lVar14] = false;
					Wardraft_Combat_Gore_GoreFx.WriteDecal(this,(int)uVar8,method);
					pWVar2 = this.decals;
					this.decalsDirty = true;
					__this_00 = extraout_x0;
				}
				uVar8 = uVar8 + 1;
				lVar14 = lVar14 + 0x4c;
			} while (pWVar2 != null);
		}
		goto LAB_02c2e524;
		while( true ) {
			if (*(int *)(pbVar7 + -8) == owner) {
				*pbVar7 = false;
			}
			uVar8 = uVar8 + 1;
			pbVar7 = pbVar7 + 0x38;
			if ((long)(int)uVar1 <= (long)uVar8) break;
		LAB_02c2e2e4:
			if (uVar1 <= uVar8) goto LAB_02c2e528;
		}
		LAB_02c2e30c:
		pWVar9 = this.gibs;
		if (pWVar9 != null) {
			uVar1 = (uint)pWVar9.Length;
			if (0 < (int)uVar1) {
				uVar13 = 0;
				do {
					if (uVar1 <= uVar13) goto LAB_02c2e528;
					pWVar3 = pWVar9[(int)uVar13];
					if (pWVar3 == null) goto LAB_02c2e524;
					if ((pWVar3.live != false) && (pWVar3.owner == owner)) {
						pWVar3.live = false;
						if (pWVar3.go == null) goto LAB_02c2e524;
						method = 0x0;
						UnityEngine_GameObject.SetActive(pWVar3.go,false);
						__this_00 = extraout_x0_00;
					}
					uVar1 = (uint)pWVar9.Length;
					uVar13 = uVar13 + 1;
				} while ((int)uVar13 < (int)uVar1);
			}
			pWVar10 = this.bursts;
			if (pWVar10 != null) {
				uVar1 = (uint)pWVar10.Length;
				if (0 < (int)uVar1) {
					uVar13 = 0;
					do {
						if (uVar1 <= uVar13) goto LAB_02c2e528;
						pWVar15 = pWVar10[(int)uVar13];
						if (pWVar15 == null) goto LAB_02c2e524;
						if (pWVar15.owner == owner) {
							if (pWVar15.mist == null) goto LAB_02c2e524;
							UnityEngine_ParticleSystem.Stop(pWVar15.mist,true,0);
							if (pWVar15.drops == null) goto LAB_02c2e524;
							UnityEngine_ParticleSystem.Stop(pWVar15.drops,true,0);
							if (pWVar15.spray == null) goto LAB_02c2e524;
							method = 0x0;
							UnityEngine_ParticleSystem.Stop(pWVar15.spray,true,0);
							__this_00 = extraout_x0_01;
						}
						uVar1 = (uint)pWVar10.Length;
						uVar13 = uVar13 + 1;
					} while ((int)uVar13 < (int)uVar1);
				}
				pWVar11 = this.bleeders;
				if (pWVar11 != null) {
					uVar1 = (uint)pWVar11.Length;
					if (0 < (int)uVar1) {
						uVar13 = 0;
						do {
							if (uVar1 <= uVar13) goto LAB_02c2e528;
							b = pWVar11[(int)uVar13];
							if (b == null) goto LAB_02c2e524;
							if ((b.live != false) && (b.owner == owner)) {
								Wardraft_Combat_Gore_GoreFx.StopBleeder(__this_00,b,method);
								__this_00 = extraout_x0_02;
							}
							uVar1 = (uint)pWVar11.Length;
							uVar13 = uVar13 + 1;
						} while ((int)uVar13 < (int)uVar1);
					}
					pWVar12 = this.stuck;
					if (pWVar12 != null) {
						uVar1 = (uint)pWVar12.Length;
						if (0 < (int)uVar1) {
							uVar13 = 0;
							do {
								if (uVar1 <= uVar13) goto LAB_02c2e528;
								pWVar4 = pWVar12[(int)uVar13];
								if (pWVar4 == null) goto LAB_02c2e524;
								if ((pWVar4.live != false) && (pWVar4.owner == owner)) {
									pWVar4.live = false;
									if (pWVar4.go == null) goto LAB_02c2e524;
									UnityEngine_GameObject.SetActive(pWVar4.go,false);
								}
								uVar1 = (uint)pWVar12.Length;
								uVar13 = uVar13 + 1;
							} while ((int)uVar13 < (int)uVar1);
						}
						pWVar6 = this.pools;
						if (pWVar6 != null) {
							uVar1 = (uint)pWVar6.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar8 = 0;
								pbVar7 = &pWVar6[0].live;
								do {
									if (uVar1 <= uVar8) {
		LAB_02c2e528:
										ThrowIndexOutOfRangeException();
									}
									if ((*pbVar7 != false) && (*(int *)(pbVar7 + -0x30) == owner)) {
										*pbVar7 = false;
									}
									uVar8 = uVar8 + 1;
									pbVar7 = pbVar7 + 0x38;
								} while ((long)uVar8 < (long)(int)uVar1);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c2e524:
		ThrowNullReferenceException();
	}

	public void ClearAll()
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_00;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_01;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0_02;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		MethodInfo *in_x2;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar3;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar4;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar5;
		Wardraft_Combat_Gore_GoreFx_PendingDecal_array *pWVar6;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar7;
		bool *pbVar8;
		ulong uVar9;
		UnityEngine_Object_o *x;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar10;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar11;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar12;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar13;
		uint uVar14;
		long lVar15;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar16;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;

		pWVar3 = this.decals;
		if (pWVar3 != null) {
			uVar9 = 0;
			lVar15 = 0x68;
			do {
				uVar1 = (uint)pWVar3.Length;
				if ((long)(int)uVar1 <= (long)uVar9) {
					pWVar6 = this.pending;
					if (pWVar6 != null) {
						uVar1 = (uint)pWVar6.Length;
						if ((long)((ulong)uVar1 << 0x20) < 1) goto LAB_02c2e5e8;
						uVar9 = 0;
						pbVar8 = &pWVar6[0].live;
						goto LAB_02c2e5d0;
					}
					break;
				}
				if (uVar1 <= uVar9) goto LAB_02c2e804;
				*(undefined1 *)((long)pWVar3.m_Items + lVar15 + -0x20) = 0;
				Wardraft_Combat_Gore_GoreFx.WriteDecal(this,(int)uVar9,in_x2);
				pWVar3 = this.decals;
				uVar9 = uVar9 + 1;
				lVar15 = lVar15 + 0x4c;
			} while (pWVar3 != null);
		}
		goto LAB_02c2e800;
		while( true ) {
			uVar9 = uVar9 + 1;
			*pbVar8 = false;
			pbVar8 = pbVar8 + 0x38;
			if ((long)(int)uVar1 <= (long)uVar9) break;
		LAB_02c2e5d0:
			if (uVar1 <= uVar9) goto LAB_02c2e804;
		}
		LAB_02c2e5e8:
		x = this.hitDrops;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		__this_00 = (ulong)bVar2;
		if (bVar2) {
			if (this.hitDrops == null) goto LAB_02c2e800;
			UnityEngine_ParticleSystem.Clear(this.hitDrops,true);
			if (this.hitPuff == null) goto LAB_02c2e800;
			method_00 = 0x0;
			UnityEngine_ParticleSystem.Clear(this.hitPuff,true);
			__this_00 = extraout_x0;
		}
		pWVar10 = this.gibs;
		this.decalsDirty = true;
		if (pWVar10 != null) {
			uVar1 = (uint)pWVar10.Length;
			if (0 < (int)uVar1) {
				uVar14 = 0;
				do {
					if (uVar1 <= uVar14) goto LAB_02c2e804;
					pWVar4 = pWVar10[(int)uVar14];
					if (pWVar4 == null) goto LAB_02c2e800;
					pWVar4.live = false;
					if (pWVar4.go == null) goto LAB_02c2e800;
					method_00 = 0x0;
					UnityEngine_GameObject.SetActive(pWVar4.go,false);
					uVar1 = (uint)pWVar10.Length;
					uVar14 = uVar14 + 1;
					__this_00 = extraout_x0_00;
				} while ((int)uVar14 < (int)uVar1);
			}
			pWVar11 = this.bursts;
			if (pWVar11 != null) {
				uVar1 = (uint)pWVar11.Length;
				if (0 < (int)uVar1) {
					uVar14 = 0;
					do {
						if (uVar1 <= uVar14) goto LAB_02c2e804;
						pWVar16 = pWVar11[(int)uVar14];
						if ((pWVar16 == null) || (pWVar16.mist == null)) goto LAB_02c2e800;
						UnityEngine_ParticleSystem.Stop(pWVar16.mist,true,0);
						if (pWVar16.drops == null) goto LAB_02c2e800;
						UnityEngine_ParticleSystem.Stop(pWVar16.drops,true,0);
						if (pWVar16.spray == null) goto LAB_02c2e800;
						method_00 = 0x0;
						UnityEngine_ParticleSystem.Stop(pWVar16.spray,true,0);
						uVar1 = (uint)pWVar11.Length;
						uVar14 = uVar14 + 1;
						__this_00 = extraout_x0_01;
					} while ((int)uVar14 < (int)uVar1);
				}
				pWVar12 = this.bleeders;
				if (pWVar12 != null) {
					uVar1 = (uint)pWVar12.Length;
					if (0 < (int)uVar1) {
						uVar14 = 0;
						do {
							if (uVar1 <= uVar14) goto LAB_02c2e804;
							b = pWVar12[(int)uVar14];
							if (b == null) goto LAB_02c2e800;
							if (b.live != false) {
								Wardraft_Combat_Gore_GoreFx.StopBleeder(__this_00,b,method_00);
								__this_00 = extraout_x0_02;
							}
							uVar1 = (uint)pWVar12.Length;
							uVar14 = uVar14 + 1;
						} while ((int)uVar14 < (int)uVar1);
					}
					pWVar13 = this.stuck;
					if (pWVar13 != null) {
						uVar1 = (uint)pWVar13.Length;
						if (0 < (int)uVar1) {
							uVar14 = 0;
							do {
								if (uVar1 <= uVar14) goto LAB_02c2e804;
								pWVar5 = pWVar13[(int)uVar14];
								if (pWVar5 == null) goto LAB_02c2e800;
								pWVar5.live = false;
								if (pWVar5.go == null) goto LAB_02c2e800;
								UnityEngine_GameObject.SetActive(pWVar5.go,false);
								uVar1 = (uint)pWVar13.Length;
								uVar14 = uVar14 + 1;
							} while ((int)uVar14 < (int)uVar1);
						}
						pWVar7 = this.pools;
						if (pWVar7 != null) {
							uVar1 = (uint)pWVar7.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar9 = 0;
								pbVar8 = &pWVar7[0].live;
								do {
									if (uVar1 <= uVar9) {
		LAB_02c2e804:
										ThrowIndexOutOfRangeException();
									}
									uVar9 = uVar9 + 1;
									*pbVar8 = false;
									pbVar8 = pbVar8 + 0x38;
								} while ((long)uVar9 < (long)(int)uVar1);
							}
							return;
						}
					}
				}
			}
		}
		LAB_02c2e800:
		ThrowNullReferenceException();
	}

	public void Bleed(Transform at, Vector3 localPos, Vector3 localDir, bool neck, int owner)
	{
		uint uVar1;
		int iVar2;
		float life;
		undefined8 uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		bool bVar6;
		uint uVar7;
		MethodInfo *pMVar8;
		MethodInfo *method_00;
		uint uVar9;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar12;
		int iVar13;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar14;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *pWVar15;
		uint uVar16;
		long lVar17;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar18;
		float fVar19;
		undefined8 uVar20;
		float fVar21;
		float z;
		float fVar22;
		float in_s7;
		float fVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o n;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_160;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_140;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_120;
		undefined8 uStack_100;
		undefined8 uStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		UnityEngine_Transform_o *pUStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		float fStack_bc;
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_Vector3_o UStack_a8;
		UnityEngine_ParticleSystem_MainModule_o UStack_98;

		fVar21 = localDir.z;
		fVar22 = localDir.y;
		fVar19 = localDir.x;
		z = localPos.z;
		method_00 = (ulong)(uint)owner;
		UStack_98.m_ParticleSystem = 0x0;
		UStack_a8.z = 0.0;
		UStack_a8.x = 0.0;
		UStack_a8.y = 0.0;
		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		fStack_bc = 0.0;
		uStack_d0 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_d8 = 0;
		pUStack_e0 = 0x0;
		UStack_120.m_ConstantMin = 0.0;
		UStack_120.m_ConstantMax = 0.0;
		UStack_120.m_CurveMax = 0x0;
		uStack_f8 = 0;
		uStack_100 = 0;
		UStack_120.m_CurveMin = 0x0;
		UStack_120.m_Mode = 0;
		UStack_120.m_CurveMultiplier = 0.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar8 = 0x0;
		bVar6 = UnityEngine_Object.op_Equality(at,null);
		if (bVar6) {
			return;
		}
		pWVar10 = this.bleeders;
		if (pWVar10 != null) {
			iVar2 = (int)pWVar10.Length;
			if (0 < iVar2) {
				iVar13 = 0;
				do {
					if (iVar2 == iVar13) goto LAB_02c2ef1c;
					b = pWVar10[iVar13];
					if (b == null) goto LAB_02c2ef18;
					if (b.live == false) goto LAB_02c2e974;
					iVar13 = iVar13 + 1;
				} while (iVar2 != iVar13);
			}
			if (iVar2 == 0) goto LAB_02c2ef1c;
			b = pWVar10[0];
			if (iVar2 < 1) {
				Wardraft_Combat_Gore_GoreFx.StopBleeder(0x0,b,pMVar8);
				if (b == null) goto LAB_02c2ef18;
			}
			else {
				iVar13 = 0;
				pWVar15 = b;
				do {
					b = pWVar10[iVar13];
					if ((b == null) || (pWVar15 == null)) goto LAB_02c2ef18;
					iVar13 = iVar13 + 1;
					if (pWVar15.start <= b.start) {
						b = pWVar15;
					}
					pWVar15 = b;
				} while (iVar2 != iVar13);
				Wardraft_Combat_Gore_GoreFx.StopBleeder(0x0,b,pMVar8);
			}
		LAB_02c2e974:
			b.at = at;
			func_0x026009b8(&b.at,at);
			(b.localPos).x = localPos.x;
			(b.localPos).y = localPos.y;
			fVar23 = fVar21 * fVar21 + fVar19 * fVar19 + fVar22 * fVar22;
			(b.localPos).z = z;
			if (fVar23 <= 1e-06) {
				pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
				uVar20._0_4_ = (pUVar11.upVector).x;
				uVar20._4_4_ = (pUVar11.upVector).y;
				fVar21 = (pUVar11.upVector).z;
			}
			else {
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar23 = SQRT(fVar23);
				if (fVar23 <= 1e-05) {
					pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar20._0_4_ = (pUVar11.zeroVector).x;
					uVar20._4_4_ = (pUVar11.zeroVector).y;
					fVar21 = (pUVar11.zeroVector).z;
				}
				else {
					uVar20 = CONCAT44(fVar22 / fVar23,fVar19 / fVar23);
					fVar21 = fVar21 / fVar23;
				}
			}
			(b.localDir).x = (float)(int)uVar20;
			(b.localDir).y = (float)(int)((ulong)uVar20 >> 0x20);
			(b.localDir).z = fVar21;
			fVar21 = UnityEngine_Time.get_time();
			b.start = fVar21;
			pWVar12 = this.S;
			if (pWVar12 != null) {
				lVar17 = 0xd4;
				if (!neck) {
					lVar17 = 0xcc;
				}
				b.spurt = *(float *)((long)&pWVar12.klass + lVar17);
				fVar19 = pWVar12.dripSeconds;
				fVar21 = 150.0;
				if (!neck) {
					fVar21 = 42.0;
				}
				b.live = true;
				b.drip = fVar19;
				b.rate = fVar21;
				b.owner = owner;
				b.pool = -1;
				if (b.ps != null) {
					UStack_98 = UnityEngine_ParticleSystem.get_main(b.ps);
					if (neck) {
						fVar21 = 1.6;
						fVar19 = 3.4;
					}
					else {
						fVar19 = 1.4;
						fVar21 = 0.5;
					}
					UStack_140.m_ConstantMin = 0.0;
					UStack_140.m_ConstantMax = 0.0;
					UStack_140.m_CurveMax = 0x0;
					UStack_140.m_CurveMin = 0x0;
					UStack_140.m_Mode = 0;
					UStack_140.m_CurveMultiplier = 0.0;
					UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_140,fVar21,fVar19);
					UStack_120.m_CurveMin = UStack_140.m_CurveMin;
					UStack_120.m_Mode = UStack_140.m_Mode;
					UStack_120.m_CurveMultiplier = UStack_140.m_CurveMultiplier;
					UStack_120.m_ConstantMin = UStack_140.m_ConstantMin;
					UStack_120.m_ConstantMax = UStack_140.m_ConstantMax;
					UStack_120.m_CurveMax = UStack_140.m_CurveMax;
					UStack_160.m_CurveMin = UStack_140.m_CurveMin;
					UStack_160.m_Mode = UStack_140.m_Mode;
					UStack_160.m_CurveMultiplier = UStack_140.m_CurveMultiplier;
					UStack_160.m_ConstantMin = UStack_140.m_ConstantMin;
					UStack_160.m_ConstantMax = UStack_140.m_ConstantMax;
					UStack_160.m_CurveMax = UStack_140.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_98,&UStack_160);
					if ((b.ps != null) && (UnityEngine_ParticleSystem.Play(b.ps), at != null)) {
						UVar24 = UnityEngine_Transform.TransformPoint(at,localPos.x,localPos.y,z);
						if (this.S != null) {
							lVar17 = 0xf0;
							if (!neck) {
								lVar17 = 0xec;
							}
							fVar21 = *(float *)((long)&this.S.klass + lVar17);
							if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = Wardraft_Combat_Gore_GoreFx.PoolSpot(UVar24,fVar21,&UStack_a8,&UStack_b8,&fStack_bc,method_00);
							fVar22 = UStack_a8.z;
							uVar4 = UStack_a8._0_8_;
							fVar19 = UStack_b8.z;
							uVar20 = UStack_b8._0_8_;
							if (!bVar6) {
								return;
							}
							if (this.S != null) {
								fVar23 = this.S.poolGrowSeconds;
								if (cRam0000000005e09062 == '\0') {
									func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
									cRam0000000005e09062 = '\x01';
									if (this.S == null) goto LAB_02c2ef18;
								}
								life = fStack_bc;
								if (fVar23 <= 1.0) {
									fVar23 = 1.0;
								}
								UVar24 = UnityEngine_Vector3.zeroVector;
								uVar7 = UnityEngine_Random.Range(0,2);
								uVar5 = UStack_a8._0_8_;
								uVar3 = UStack_b8._0_8_;
								pMVar8 = (ulong)uVar7;
								p.z = fVar22;
								UStack_a8.x = (float)uVar4;
								UStack_a8.y = SUB84(uVar4,4);
								p.x = UStack_a8.x;
								p.y = UStack_a8.y;
								n.z = fVar19;
								UStack_b8.x = (float)uVar20;
								UStack_b8.y = SUB84(uVar20,4);
								n.x = UStack_b8.x;
								n.y = UStack_b8.y;
								UStack_b8._0_8_ = uVar3;
								UStack_a8._0_8_ = uVar5;
								uVar7 = Wardraft_Combat_Gore_GoreFx.AddDecal(this,p,n,UVar24,in_s7,owner,life,uVar7,method_00);
								b.pool = uVar7;
								pWVar18 = this.decals;
								if (pWVar18 != null) {
									if (uVar7 < (uint)pWVar18.Length) {
										pWVar18[(int)uVar7].pool = true;
										fVar19 = UnityEngine_Time.get_time();
										if (uVar7 < (uint)pWVar18.Length) {
											pWVar18[(int)uVar7].poolStart = fVar19;
											pWVar18 = this.decals;
											if (pWVar18 == null) goto LAB_02c2ef18;
											uVar7 = b.pool;
											fVar19 = UnityEngine_Random.get_value();
											if (uVar7 < (uint)pWVar18.Length) {
												pWVar18[(int)uVar7].poolSeed = fVar19;
												pWVar18 = this.decals;
												if (pWVar18 == null) goto LAB_02c2ef18;
												uVar7 = b.pool;
												if (uVar7 < (uint)pWVar18.Length) {
													pWVar18[(int)uVar7].poolSeconds = fVar23;
													Wardraft_Combat_Gore_GoreFx.WriteDecal(this,uVar7,pMVar8);
													if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													iVar2 = Wardraft_Combat_Gore_GoreFx.PoolNowId;
													fVar19 = UnityEngine_Time.get_time();
													UnityEngine_Shader.SetGlobalFloat(iVar2,fVar19);
													pWVar14 = this.pools;
													if (pWVar14 == null) goto LAB_02c2ef18;
													uVar7 = (uint)pWVar14.Length;
													if ((int)uVar7 < 1) {
														uVar1 = 0;
													}
													else {
														uVar16 = 0;
														uVar9 = 0;
														do {
															if (uVar7 <= uVar16) goto LAB_02c2ef1c;
															lVar17 = (long)(int)uVar16;
															if (pWVar14[(int)uVar16].live == false) goto LAB_02c2ee3c;
															if (uVar7 <= uVar9) goto LAB_02c2ef1c;
															uVar1 = uVar16;
															if (pWVar14[(int)uVar9].start <= pWVar14[lVar17].start) {
																uVar1 = uVar9;
															}
															uVar16 = uVar16 + 1;
															uVar9 = uVar1;
														} while ((int)uVar16 < (int)uVar7);
													}
													uVar16 = uVar1;
													lVar17 = (long)(int)uVar16;
		LAB_02c2ee3c:
													uStack_d0 = 0;
													uStack_d8 = 0;
													pUStack_e0 = 0x0;
													uStack_e8 = 0;
													uStack_f0 = 0;
													uStack_f8 = 0;
													uStack_100 = CONCAT44(owner,b.pool);
													fVar19 = UnityEngine_Time.get_time();
													uStack_f8 = CONCAT44(life,fVar19);
													uStack_f0 = CONCAT44(fVar23,life);
													pUStack_e0 = at;
													func_0x026009b8(&pUStack_e0,at);
													uStack_d8 = localPos._0_8_;
													uStack_e8 = CONCAT44(uStack_e8._4_4_,fVar21);
													uStack_d0._0_5_ = CONCAT14(1,z);
													if (uVar16 < (uint)pWVar14.Length) {
														*(undefined8 *)&pWVar14[lVar17].localPos.z = uStack_d0;
														*(undefined8 *)&pWVar14[lVar17].want = uStack_e8;
														pWVar14[lVar17].to = (float)(undefined4)uStack_f0;
														pWVar14[lVar17].seconds = (float)uStack_f0._4_4_;
														pWVar14[lVar17].localPos.x = (float)(undefined4)uStack_d8;
														pWVar14[lVar17].localPos.y = (float)uStack_d8._4_4_;
														pWVar14[lVar17].at = pUStack_e0;
														pWVar14[lVar17].start = (float)(undefined4)uStack_f8;
														pWVar14[lVar17].from = (float)uStack_f8._4_4_;
														pWVar14[lVar17].decal = (undefined4)uStack_100;
														pWVar14[lVar17].owner = uStack_100._4_4_;
														func_0x026009b8(&pWVar14[lVar17].at,0);
														return;
													}
												}
											}
										}
									}
		LAB_02c2ef1c:
									ThrowIndexOutOfRangeException();
								}
							}
						}
					}
				}
			}
		}
		LAB_02c2ef18:
		ThrowNullReferenceException();
	}

	public static bool PoolSpot(Vector3 from, float want, out Vector3 point, out Vector3 normal, out float size)
	{
		bool bVar1;
		Wardraft_Combat_Gore_GoreFx_c *pWVar2;
		UnityEngine_Vector3_StaticFields *pUVar3;
		Wardraft_Combat_Gore_GoreFx_StaticFields *pWVar4;
		int iVar5;
		undefined4 uVar6;
		undefined4 uVar8;
		undefined8 uVar7;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_RaycastHit_o UStack_d0;

		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Collider = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		point.z = 0.0;
		point.x = 0.0;
		point.y = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar12 = (pUVar3.upVector).y;
		fVar9 = (pUVar3.upVector).z;
		normal.x = (pUVar3.upVector).x;
		normal.y = fVar12;
		normal.z = fVar9;
		*size = 0.0;
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		iVar5 = 0;
		fVar12 = 4.0;
		uVar6 = (pUVar3.upVector).x;
		uVar8 = (pUVar3.upVector).y;
		bVar1 = cRam0000000005e09130 == '\0';
		uVar7 = CONCAT44(from.y + (float)uVar8 * 0.3,from.x + (float)uVar6 * 0.3);
		fVar9 = from.z + (pUVar3.upVector).z * 0.3;
		do {
			if (bVar1) {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e09130 = '\x01';
			}
			UVar13 = UnityEngine_Vector3.downVector;
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UVar14.z = fVar9;
			UVar14.x = (float)(int)uVar7;
			UVar14.y = (float)(int)((ulong)uVar7 >> 0x20);
			bVar1 = UnityEngine_Physics.Raycast(UVar14,UVar13,&UStack_d0,fVar12,1,1);
			if (!bVar1) {
				return false;
			}
			UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
			if (0.55 < UVar13.y) {
				UVar13 = UnityEngine_RaycastHit.get_point(&UStack_d0);
				UVar14 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
				pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
				if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				fVar9 = Wardraft_Combat_Gore_GoreFx.SupportedSize(UVar13,UVar14,want,pWVar2);
				if (0.12 <= fVar9) {
					UVar13 = UnityEngine_RaycastHit.get_point(&UStack_d0);
					point.x = UVar13.x;
					point.y = UVar13.y;
					point.z = UVar13.z;
					UVar13 = UnityEngine_RaycastHit.get_normal(&UStack_d0);
					normal.x = UVar13.x;
					normal.y = UVar13.y;
					normal.z = UVar13.z;
					*size = fVar9;
					if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
					pWVar4 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
					pWVar4.PoolsPlaced = pWVar4.PoolsPlaced + 1;
					if (fVar9 < want + -0.01) {
						if ((pWVar2._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields;
							pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
						}
						pWVar4.PoolsShrunk = pWVar4.PoolsShrunk + 1;
					}
					if (iVar5 != 0) {
						if ((pWVar2._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar2 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
						}
						pWVar2.static_fields.PoolsDropped = pWVar2.static_fields.PoolsDropped + 1;
					}
					return true;
				}
			}
			fVar9 = UnityEngine_RaycastHit.get_distance(&UStack_d0);
			fVar12 = fVar12 - (fVar9 + 0.05);
			if (fVar12 <= 0.1) {
				return false;
			}
			UVar13 = UnityEngine_RaycastHit.get_point(&UStack_d0);
			iVar5 = iVar5 + 1;
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			bVar1 = false;
			uVar10 = (pUVar3.downVector).x;
			uVar11 = (pUVar3.downVector).y;
			uVar7 = CONCAT44(UVar13.y + (float)uVar11 * 0.05,UVar13.x + (float)uVar10 * 0.05);
			fVar9 = UVar13.z + (pUVar3.downVector).z * 0.05;
		} while (iVar5 != 4);
		return false;
	}

	private static float SupportedSize(Vector3 p, Vector3 n, float want)
	{
		UnityEngine_Vector3_o *pUVar1;
		UnityEngine_Vector3_o *pUVar2;
		float fVar3;
		bool bVar4;
		UnityEngine_Vector3_o *pUVar5;
		ulong uVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		System_Single_array *pSVar8;
		ulong uVar9;
		uint uVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o direction;
		float fStack_d0;
		float fStack_cc;
		UnityEngine_RaycastHit_o UStack_b0;
		float fStack_38;
		float fStack_34;

		fVar17 = n.z;
		fVar16 = n.y;
		fVar15 = n.x;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Collider = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		if (0.9 <= ABS(fVar15)) {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar5 = &pUVar7.forwardVector;
			pUVar1 = &pUVar7.forwardVector;
			pUVar2 = &pUVar7.forwardVector;
		}
		else {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			pUVar5 = &pUVar7.rightVector;
			pUVar1 = &pUVar7.rightVector;
			pUVar2 = &pUVar7.rightVector;
		}
		fVar13 = pUVar1.y;
		fVar14 = pUVar5.x;
		fVar11 = pUVar2.z;
		fStack_cc = fVar16 * fVar11 - fVar17 * fVar13;
		fStack_d0 = fVar17 * fVar14 - fVar15 * fVar11;
		fVar11 = fVar15 * fVar13 - fVar16 * fVar14;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar13 = SQRT(fVar11 * fVar11 + fStack_cc * fStack_cc + fStack_d0 * fStack_d0);
		if (fVar13 <= 1e-05) {
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_cc = (pUVar7.zeroVector).x;
			fStack_d0 = (pUVar7.zeroVector).y;
			fVar11 = (pUVar7.zeroVector).z;
		}
		else {
			fStack_cc = fStack_cc / fVar13;
			fStack_d0 = fStack_d0 / fVar13;
			fVar11 = fVar11 / fVar13;
		}
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar8 = Wardraft_Combat_Gore_GoreFx.RingSteps;
		if (pSVar8 != null) {
			if (0 < (int)pSVar8.Length) {
				uVar9 = 0;
				uVar6 = pSVar8.Length & 0xffffffff;
				do {
					fVar13 = pSVar8[uVar9] * want;
					if (fVar13 <= 0.12) {
						fVar13 = 0.12;
					}
					fVar14 = want;
					if (fVar13 <= want) {
						fVar14 = fVar13;
					}
					if (fVar14 <= want + 0.0001) {
						uVar10 = 0xffffffff;
						fVar13 = fVar14 * 0.42;
						while( true ) {
							fVar12 = (float)(int)(uVar10 + 1) * 3.1415927;
							func_0x05699b70((fVar12 + fVar12) * 0.125,&fStack_34,&fStack_38);
							fVar3 = fStack_34;
							fVar12 = fStack_38;
							if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UVar18.x = fVar15 * 0.08 + p.x + fVar13 * (fStack_cc * fVar12 + (fVar16 * fVar11 - fVar17 * fStack_d0) * fVar3);
							UVar18.y = fVar16 * 0.08 + p.y + fVar13 * (fStack_d0 * fVar12 + (fVar17 * fStack_cc - fVar15 * fVar11) * fVar3);
							UVar18.z = fVar17 * 0.08 + p.z + fVar13 * (fVar11 * fVar12 + (fVar15 * fStack_d0 - fVar16 * fStack_cc) * fVar3);
							direction.y = -fVar16;
							direction.x = -fVar15;
							direction.z = -fVar17;
							bVar4 = UnityEngine_Physics.Raycast(UVar18,direction,&UStack_b0,0.105,1,1);
							if (((!bVar4) || (UVar18 = UnityEngine_RaycastHit.get_normal(&UStack_b0), fVar17 * UVar18.z + fVar15 * UVar18.x + fVar16 * UVar18.y < 0.9)) || (UVar18 = UnityEngine_RaycastHit.get_point(&UStack_b0), 0.025 < ABS(fVar17 * (UVar18.z - p.z) + fVar15 * (UVar18.x - p.x) + fVar16 * (UVar18.y - p.y)))) break;
							uVar10 = uVar10 + 1;
							if (6 < uVar10) {
								return fVar14;
							}
						}
						if (fVar14 <= 0.1201) {
							return 0.0;
						}
					}
					uVar10 = (uint)pSVar8.Length;
					uVar6 = (ulong)uVar10;
					uVar9 = uVar9 + 1;
				} while ((long)uVar9 < (long)(int)uVar10);
			}
			return 0.0;
		}
		ThrowNullReferenceException();
	}

	private void UpdatePools()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Wardraft_Combat_Gore_GoreFx_PoolGrow_array *pWVar4;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar5;
		UnityEngine_Transform_o *__this_01;
		ulong uVar6;
		long lVar7;
		float z;
		float fVar8;
		float fVar9;
		float fVar10;
		float x;
		float y;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o from;
		float fStack_c4;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Vector3_o UStack_b0;

		UStack_b0.z = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		fStack_c4 = 0.0;
		pWVar4 = this.pools;
		if (pWVar4 != null) {
			uVar6 = 0;
			bVar2 = false;
			lVar7 = 0x54;
			do {
				uVar1 = (uint)pWVar4.Length;
				if ((long)(int)uVar1 <= (long)uVar6) {
					if (bVar2) {
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar3 = Wardraft_Combat_Gore_GoreFx.PoolNowId;
						fVar10 = UnityEngine_Time.get_time();
						UnityEngine_Shader.SetGlobalFloat(iVar3,fVar10);
					}
					return;
				}
				if (uVar1 <= uVar6) goto LAB_02c2fc28;
				if (*(char *)((long)pWVar4.m_Items + lVar7 + -0x20) != '\0') {
					uVar1 = *(uint *)((long)pWVar4.m_Items + lVar7 + -0x54);
					if (-1 < (int)uVar1) {
						pWVar5 = this.decals;
						if (pWVar5 == null) break;
						if ((uint)pWVar5.Length <= uVar1) goto LAB_02c2fc28;
						if (((pWVar5[uVar1].live != false) && (pWVar5[uVar1].owner == *(int *)((long)pWVar4.m_Items + lVar7 + -0x50))) && (pWVar5[uVar1].pool != false)) {
							z = *(float *)((long)pWVar4.m_Items + lVar7 + -0x24);
							fVar11 = *(float *)((long)pWVar4.m_Items + lVar7 + -0x4c);
							fVar9 = *(float *)((long)pWVar4.m_Items + lVar7 + -0x44);
							fVar12 = *(float *)((long)pWVar4.m_Items + lVar7 + -0x40);
							fVar10 = *(float *)((long)pWVar4.m_Items + lVar7 + -0x3c);
							__this_01 = *(UnityEngine_Transform_o **)((long)pWVar4.m_Items + lVar7 + -0x34);
							x = *(float *)((long)pWVar4.m_Items + lVar7 + -0x2c);
							y = *(float *)((long)pWVar4.m_Items + lVar7 + -0x28);
							fVar8 = UnityEngine_Time.get_time();
							fVar8 = fVar8 - fVar11;
							if (fVar8 < 2.5) {
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Inequality(__this_01,null);
								if (bVar2) {
									if ((__this_01 == null) || (__this_00 = UnityEngine_Component.get_gameObject(__this_01), __this_00 == null)) break;
									bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
									if ((bVar2) && (iVar3 = UnityEngine_Time.get_frameCount(), (iVar3 * -0x55555555 + 0x2aaaaaaaU >> 1 | iVar3 * -0x80000000) < 0x2aaaaaab)) {
										from = UnityEngine_Transform.TransformPoint(__this_01,x,y,z);
										if (fVar10 <= 0.0) {
											fVar10 = fVar9;
										}
										if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										method_00 = &fStack_c4;
										bVar2 = Wardraft_Combat_Gore_GoreFx.PoolSpot(from,fVar10,&UStack_b0,&UStack_c0,(float *)method_00,in_x3);
										if (bVar2) {
											pWVar5 = this.decals;
											if (pWVar5 == null) break;
											if ((uint)pWVar5.Length <= uVar1) goto LAB_02c2fc28;
											pWVar5[uVar1].p.z = UStack_b0.z + UStack_c0.z * 0.003;
											pWVar5[uVar1].p.x = UStack_b0.x + UStack_c0.x * 0.003;
											pWVar5[uVar1].p.y = UStack_b0.y + UStack_c0.y * 0.003;
											pWVar5 = this.decals;
											if (pWVar5 == null) break;
											if ((uint)pWVar5.Length <= uVar1) goto LAB_02c2fc28;
											pWVar5[uVar1].n.z = UStack_c0.z;
											pWVar5[uVar1].n.x = UStack_c0.x;
											pWVar5[uVar1].n.y = UStack_c0.y;
											pWVar5 = this.decals;
											if (pWVar5 == null) break;
											if ((uint)pWVar5.Length <= uVar1) goto LAB_02c2fc28;
											pWVar5[uVar1].size = fStack_c4;
											pWVar4 = this.pools;
											if (pWVar4 == null) break;
											if ((uint)pWVar4.Length <= uVar6) goto LAB_02c2fc28;
											*(float *)((long)pWVar4.m_Items + lVar7 + -0x48) = fStack_c4;
											*(float *)((long)pWVar4.m_Items + lVar7 + -0x44) = fStack_c4;
											Wardraft_Combat_Gore_GoreFx.WriteDecal(this,uVar1,method_00);
											this.decalsDirty = true;
										}
									}
								}
							}
							pWVar4 = this.pools;
							if (fVar12 + 0.2 <= fVar8) {
								if (pWVar4 == null) break;
								if ((uint)pWVar4.Length <= uVar6) {
		LAB_02c2fc28:
									ThrowIndexOutOfRangeException();
								}
								*(undefined1 *)((long)pWVar4.m_Items + lVar7 + -0x20) = 0;
							}
							bVar2 = true;
							goto LAB_02c2fa28;
						}
					}
					*(undefined1 *)((long)pWVar4.m_Items + lVar7 + -0x20) = 0;
				}
		LAB_02c2fa28:
				uVar6 = uVar6 + 1;
				lVar7 = lVar7 + 0x38;
			} while (pWVar4 != null);
		}
		ThrowNullReferenceException();
	}

	public void StickBits(Transform frame, ulong before, ulong after, int owner)
	{
		UnityEngine_MaterialPropertyBlock_o **ppUVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		byte bVar5;
		int iVar6;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Mesh_array *pUVar8;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar9;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar10;
		UnityEngine_Vector3_StaticFields *pUVar11;
		int r;
		int iVar12;
		int r_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_MaterialPropertyBlock_o *pUVar13;
		UnityEngine_GameObject_o *__this_02;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar14;
		float fVar15;
		float fVar16;
		float fVar18;
		undefined8 uVar17;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		UnityEngine_Vector3_o UVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar28;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Equality(frame,null);
		if (!bVar4) {
			if (this.A == null) {
		LAB_02c304fc:
				ThrowNullReferenceException();
			}
			pUVar8 = this.A.gibs;
			if (((pUVar8 != null) && (7 < (int)pUVar8.Length)) && (this.stuck != null)) {
				iVar12 = 0;
				r = 0;
				ppUVar1 = &this.gibBlock;
				do {
					if (this.S == null) goto LAB_02c304fc;
					if (this.S.stuckBitsPerBurst <= iVar12) {
						return;
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Combat_Gore_HeadGore.StateOf(after,r);
					if (bVar5 == 2) {
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar5 = Wardraft_Combat_Gore_HeadGore.StateOf(before,r);
						if (bVar5 != 2) {
							iVar6 = 0;
							fVar16 = -2.0;
							r_00 = -1;
							do {
								if (r != iVar6) {
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar5 = Wardraft_Combat_Gore_HeadGore.StateOf(after,iVar6);
									if (bVar5 != 2) {
										if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UVar26 = Wardraft_Combat_Gore_HeadGore.Axis(r);
										UVar27 = Wardraft_Combat_Gore_HeadGore.Axis(iVar6);
										fVar15 = UVar26.z * UVar27.z + UVar26.x * UVar27.x + UVar26.y * UVar27.y;
										if (fVar16 < fVar15) {
											fVar16 = fVar15;
											r_00 = iVar6;
										}
									}
								}
								iVar6 = iVar6 + 1;
							} while (iVar6 != 0x12);
							if ((0.2 <= fVar16) && (-1 < r_00)) {
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UVar26 = Wardraft_Combat_Gore_HeadGore.Axis(r);
								UVar27 = Wardraft_Combat_Gore_HeadGore.Axis(r_00);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar16 = UVar26.z * 0.55 + UVar27.z * 0.45;
								fVar15 = UVar26.x * 0.55 + UVar27.x * 0.45;
								fVar18 = UVar26.y * 0.55 + UVar27.y * 0.45;
								fVar19 = SQRT(fVar16 * fVar16 + fVar15 * fVar15 + fVar18 * fVar18);
								if (fVar19 <= 1e-05) {
									pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
									uVar17._0_4_ = (pUVar11.zeroVector).x;
									uVar17._4_4_ = (pUVar11.zeroVector).y;
									fVar16 = (pUVar11.zeroVector).z;
								}
								else {
									uVar17 = CONCAT44(fVar18 / fVar19,fVar15 / fVar19);
									fVar16 = fVar16 / fVar19;
								}
								pWVar9 = this.stuck;
								if (pWVar9 == null) goto LAB_02c304fc;
								uVar3 = this.nextStuck;
								uVar2 = (uint)pWVar9.Length;
								if (uVar2 <= uVar3) {
		LAB_02c30500:
									ThrowIndexOutOfRangeException();
								}
								pWVar14 = pWVar9[(int)uVar3];
								iVar6 = 0;
								if (uVar2 != 0) {
									iVar6 = (int)(uVar3 + 1) / (int)uVar2;
								}
								this.nextStuck = (uVar3 + 1) - iVar6 * uVar2;
								if ((pWVar14 == null) || (this.A == null)) goto LAB_02c304fc;
								__this_01 = pWVar14.mf;
								pUVar8 = this.A.gibs;
								iVar6 = UnityEngine_Random.Range(0,3);
								if (pUVar8 == null) goto LAB_02c304fc;
								if ((uint)pUVar8.Length <= iVar6 + 5U) goto LAB_02c30500;
								if (__this_01 == null) goto LAB_02c304fc;
								UnityEngine_MeshFilter.set_sharedMesh(__this_01,pUVar8[(int)(iVar6 + 5U)]);
								pUVar13 = *ppUVar1;
								if (pUVar13 == null) {
									pUVar13 =  func_0x02600c80(UnityEngine_MaterialPropertyBlock_TypeInfo);
									UnityEngine_MaterialPropertyBlock.ctor(pUVar13);
									*ppUVar1 = pUVar13;
									func_0x026009b8(ppUVar1,pUVar13);
									pUVar13 = *ppUVar1;
								}
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (pUVar13 == null) goto LAB_02c304fc;
								UnityEngine_MaterialPropertyBlock.SetColor(pUVar13,Wardraft_Combat_Gore_GoreFx.GibTintId, (UnityEngine_Color_o)ZEXT816(0));
								if (pWVar14.mr == null) goto LAB_02c304fc;
								UnityEngine_Renderer.SetPropertyBlock(pWVar14.mr,*ppUVar1);
								pWVar14.at = frame;
								func_0x026009b8(&pWVar14.at,frame);
								if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar10 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
								uVar20 = (pWVar10.Center).x;
								uVar21 = (pWVar10.Center).y;
								fVar15 = (pWVar10.Center).z;
								(pWVar14.localPos).x = (float)uVar17 * 0.12 * 0.93 + (float)uVar20;
								(pWVar14.localPos).y = (float)((ulong)uVar17 >> 0x20) * 0.12 * 0.93 + (float)uVar21;
								(pWVar14.localPos).z = fVar16 * 0.12 * 0.93 + fVar15;
								UVar26.z = fVar16;
								UVar26.x = (float)(int)uVar17;
								UVar26.y = (float)(int)((ulong)uVar17 >> 0x20);
								UVar28 = UnityEngine_Quaternion.LookRotation(UVar26);
								fVar24 = UVar28.w;
								fVar23 = UVar28.z;
								fVar22 = UVar28.y;
								fVar16 = UVar28.x;
								fVar15 = UnityEngine_Random.Range(-40.0,40.0);
								fVar18 = UnityEngine_Random.Range(-40.0,40.0);
								fVar19 = UnityEngine_Random.Range(0.0,360.0);
								UVar27.y = fVar18 * 0.017453292;
								UVar27.z = fVar19 * 0.017453292;
								UVar27.x = fVar15 * 0.017453292;
								UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar27);
								fVar25 = UVar28.w;
								fVar19 = UVar28.z;
								fVar18 = UVar28.y;
								fVar15 = UVar28.x;
								(pWVar14.localRot).x = (fVar22 * fVar19 + fVar24 * fVar15 + fVar16 * fVar25) - fVar23 * fVar18;
								(pWVar14.localRot).y = (fVar23 * fVar15 + fVar24 * fVar18 + fVar22 * fVar25) - fVar16 * fVar19;
								(pWVar14.localRot).z = (fVar16 * fVar18 + fVar24 * fVar19 + fVar23 * fVar25) - fVar22 * fVar15;
								(pWVar14.localRot).w = ((fVar24 * fVar25 - fVar16 * fVar15) - fVar22 * fVar18) - fVar23 * fVar19;
								if (frame == null) goto LAB_02c304fc;
								__this_02 = pWVar14.go;
								__this_00 = UnityEngine_Component.get_gameObject(frame);
								if ((__this_00 == null) || (iVar6 = UnityEngine_GameObject.get_layer(__this_00), __this_02 == null)) goto LAB_02c304fc;
								UnityEngine_GameObject.set_layer(__this_02,iVar6);
								if (pWVar14.go == null) goto LAB_02c304fc;
								pUVar7 = UnityEngine_GameObject.get_transform(pWVar14.go);
								pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar15 = (pUVar11.oneVector).x;
								fVar18 = (pUVar11.oneVector).y;
								fVar19 = (pUVar11.oneVector).z;
								fVar16 = UnityEngine_Random.Range(0.38,0.6);
								if (pUVar7 == null) goto LAB_02c304fc;
								value.z = fVar19 * fVar16;
								value.y = fVar18 * fVar16;
								value.x = fVar15 * fVar16;
								UnityEngine_Transform.set_localScale(pUVar7,value);
								if (pWVar14.go == null) goto LAB_02c304fc;
								pUVar7 = UnityEngine_GameObject.get_transform(pWVar14.go);
								UVar26 = UnityEngine_Transform.TransformPoint(frame,(pWVar14.localPos).x,(pWVar14.localPos).y, (pWVar14.localPos).z);
								UVar28 = UnityEngine_Transform.get_rotation(frame);
								fVar19 = UVar28.w;
								fVar18 = UVar28.z;
								fVar15 = UVar28.y;
								fVar16 = UVar28.x;
								if (pUVar7 == null) goto LAB_02c304fc;
								fVar25 = (pWVar14.localRot).z;
								fVar22 = (pWVar14.localRot).w;
								fVar23 = (pWVar14.localRot).x;
								fVar24 = (pWVar14.localRot).y;
								UVar28.w = ((fVar19 * fVar22 - fVar16 * fVar23) - fVar15 * fVar24) - fVar18 * fVar25;
								UVar28.z = (fVar16 * fVar24 + fVar19 * fVar25 + fVar18 * fVar22) - fVar15 * fVar23;
								UVar28.y = (fVar18 * fVar23 + fVar19 * fVar24 + fVar15 * fVar22) - fVar16 * fVar25;
								UVar28.x = (fVar15 * fVar25 + fVar19 * fVar23 + fVar16 * fVar22) - fVar18 * fVar24;
								UnityEngine_Transform.SetPositionAndRotation(pUVar7,UVar26,UVar28);
								if (pWVar14.go == null) goto LAB_02c304fc;
								UnityEngine_GameObject.SetActive(pWVar14.go,true);
								fVar16 = UnityEngine_Time.get_time();
								pWVar14.born = fVar16;
								fVar16 = UnityEngine_Time.get_time();
								if (owner < 0) {
									if (this.S == null) goto LAB_02c304fc;
									fVar15 = this.S.decalLifetime;
								}
								else {
									fVar15 = 1e+09;
								}
								pWVar14.owner = owner;
								pWVar14.died = fVar16 + fVar15;
								pWVar14.live = true;
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar12 = iVar12 + 1;
								Wardraft_Combat_Gore_GoreFx.StuckPlaced = Wardraft_Combat_Gore_GoreFx.StuckPlaced + 1;
							}
						}
					}
					r = r + 1;
				} while (r != 0x12);
			}
		}
		return;
	}

	private void UpdateStuck()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_Gore_GoreFx_Stuck_array *pWVar4;
		uint uVar5;
		Wardraft_Combat_Gore_GoreFx_Stuck_o *pWVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o UVar16;

		fVar7 = UnityEngine_Time.get_time();
		pWVar4 = this.stuck;
		if (pWVar4 != null) {
			uVar1 = (uint)pWVar4.Length;
			if (0 < (int)uVar1) {
				uVar5 = 0;
				do {
					pWVar6 = pWVar4[(int)uVar5];
					if (pWVar6 == null) goto LAB_02c306fc;
					if (pWVar6.live != false) {
						if (fVar7 < pWVar6.died) {
							pUVar3 = pWVar6.at;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
							if (!bVar2) {
								if ((pWVar6.at == null) || (__this_00 = UnityEngine_Component.get_gameObject(pWVar6.at), __this_00 == null)) goto LAB_02c306fc;
								bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_00);
								if (bVar2) {
									if (pWVar6.go != null) {
										pUVar3 = UnityEngine_GameObject.get_transform(pWVar6.go);
										if (pWVar6.at != null) {
											position = UnityEngine_Transform.TransformPoint(pWVar6.at,(pWVar6.localPos).x,(pWVar6.localPos).y, (pWVar6.localPos).z);
											if (pWVar6.at != null) {
												UVar16 = UnityEngine_Transform.get_rotation(pWVar6.at);
												fVar11 = UVar16.w;
												fVar10 = UVar16.z;
												fVar9 = UVar16.y;
												fVar8 = UVar16.x;
												if (pUVar3 != null) {
													fVar15 = (pWVar6.localRot).z;
													fVar12 = (pWVar6.localRot).w;
													fVar13 = (pWVar6.localRot).x;
													fVar14 = (pWVar6.localRot).y;
													UVar16.w = ((fVar11 * fVar12 - fVar8 * fVar13) - fVar9 * fVar14) - fVar10 * fVar15;
													UVar16.z = (fVar8 * fVar14 + fVar11 * fVar15 + fVar10 * fVar12) - fVar9 * fVar13;
													UVar16.y = (fVar10 * fVar13 + fVar11 * fVar14 + fVar9 * fVar12) - fVar8 * fVar15;
													UVar16.x = (fVar9 * fVar15 + fVar11 * fVar13 + fVar8 * fVar12) - fVar10 * fVar14;
													UnityEngine_Transform.SetPositionAndRotation(pUVar3,position,UVar16);
													goto LAB_02c306d4;
												}
											}
										}
									}
									goto LAB_02c306fc;
								}
							}
						}
						pWVar6.live = false;
						if (pWVar6.go == null) goto LAB_02c306fc;
						UnityEngine_GameObject.SetActive(pWVar6.go,false);
					}
		LAB_02c306d4:
					uVar1 = (uint)pWVar4.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			return;
		}
		LAB_02c306fc:
		ThrowNullReferenceException();
	}

	private void StopBleeder(GoreFx.Bleeder b)
	{
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_60;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_38;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_18;

		if (b != null) {
			b.live = false;
			this = 0x0;
			if (b.ps != null) {
				UnityEngine_ParticleSystem.Stop(b.ps,true,1);
				this = 0x0;
				if (b.ps != null) {
					UStack_18 = UnityEngine_ParticleSystem.get_emission(b.ps);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_38,0.0);
					UStack_60.m_CurveMin = UStack_38.m_CurveMin;
					UStack_60.m_Mode = UStack_38.m_Mode;
					UStack_60.m_CurveMultiplier = UStack_38.m_CurveMultiplier;
					UStack_60.m_ConstantMin = UStack_38.m_ConstantMin;
					UStack_60.m_ConstantMax = UStack_38.m_ConstantMax;
					UStack_60.m_CurveMax = UStack_38.m_CurveMax;
					UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_18,&UStack_60);
					return;
				}
			}
		}
		ThrowNullReferenceException(this);
	}

	private void UpdateBleeders()
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_01;
		Wardraft_Combat_Gore_GoreFx_o *extraout_x0;
		MethodInfo *method_00;
		Wardraft_Combat_Gore_GoreFx_Bleeder_o *b;
		UnityEngine_Transform_o *pUVar3;
		Wardraft_Combat_Gore_GoreFx_Bleeder_array *pWVar4;
		uint uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o forward;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_a0;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_38;
		Wardraft_Combat_Gore_GoreFx_o *__this_00;

		UStack_38.m_ParticleSystem = 0x0;
		pWVar4 = this.bleeders;
		if (pWVar4 == null) {
		LAB_02c309a8:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pWVar4.Length;
		if (0 < (int)uVar1) {
			uVar5 = 0;
			do {
				b = pWVar4[(int)uVar5];
				if (b == null) goto LAB_02c309a8;
				if (b.live != false) {
					pUVar3 = b.at;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
					__this_00 = (ulong)bVar2;
					if (!bVar2) {
						if ((b.at == null) || (__this_01 = UnityEngine_Component.get_gameObject(b.at), __this_01 == null)) goto LAB_02c309a8;
						bVar2 = UnityEngine_GameObject.get_activeInHierarchy(__this_01);
						__this_00 = (ulong)bVar2;
						if (bVar2) {
							fVar6 = UnityEngine_Time.get_time();
							fVar9 = b.spurt;
							fVar6 = fVar6 - b.start;
							if (fVar9 <= fVar6) {
								fVar7 = b.drip;
								__this_00 = extraout_x0;
								if (fVar9 + fVar7 <= fVar6) goto LAB_02c30968;
								if (this.S == null) goto LAB_02c309a8;
								fVar8 = this.S.dripRate;
								fVar6 = (fVar6 - fVar9) * 0.7;
							}
							else {
								fVar7 = (float)func_0x05699af0((fVar6 * 3.1415927 + fVar6 * 3.1415927) * 1.4);
								fVar7 = (float)func_0x05699ba0(fVar7 * 0.5 + 0.5,0x40400000);
								fVar8 = (fVar7 * 0.85 + 0.15) * b.rate;
								fVar6 = fVar6 * 0.5;
								fVar7 = fVar9;
							}
							if (b.ps != null) {
								UStack_38 = UnityEngine_ParticleSystem.get_emission(b.ps);
								UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_a0,(1.0 - fVar6 / fVar7) * fVar8);
								UStack_c0.m_CurveMin = UStack_a0.m_CurveMin;
								UStack_c0.m_Mode = UStack_a0.m_Mode;
								UStack_c0.m_CurveMultiplier = UStack_a0.m_CurveMultiplier;
								UStack_c0.m_ConstantMin = UStack_a0.m_ConstantMin;
								UStack_c0.m_ConstantMax = UStack_a0.m_ConstantMax;
								UStack_c0.m_CurveMax = UStack_a0.m_CurveMax;
								UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_38,&UStack_c0);
								if (b.ps != null) {
									pUVar3 = UnityEngine_Component.get_transform(b.ps);
									if (b.at != null) {
										position = UnityEngine_Transform.TransformPoint(b.at,(b.localPos).x,(b.localPos).y,(b.localPos).z);
										if (b.at != null) {
											forward = UnityEngine_Transform.TransformDirection(b.at,(b.localDir).x,(b.localDir).y,(b.localDir).z);
											rotation = UnityEngine_Quaternion.LookRotation(forward);
											if (pUVar3 != null) {
												UnityEngine_Transform.SetPositionAndRotation(pUVar3,position,rotation);
												goto LAB_02c30970;
											}
										}
									}
								}
							}
							goto LAB_02c309a8;
						}
					}
		LAB_02c30968:
					Wardraft_Combat_Gore_GoreFx.StopBleeder(__this_00,b,method_00);
				}
		LAB_02c30970:
				uVar1 = (uint)pWVar4.Length;
				uVar5 = uVar5 + 1;
			} while ((int)uVar5 < (int)uVar1);
		}
		return;
	}

	private static bool GibGrounded(Vector3 p)
	{
		int layerMask;
		bool bVar1;
		UnityEngine_Vector3_StaticFields *pUVar2;
		uint layer2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar6;
		UnityEngine_RaycastHit_o UStack_a0;

		UStack_a0.m_UV.y = 0.0;
		UStack_a0.m_Collider = 0;
		UStack_a0.m_UV.x = 0.0;
		UStack_a0.m_Point.z = 0.0;
		UStack_a0.m_Normal.x = 0.0;
		UStack_a0.m_Point.x = 0.0;
		UStack_a0.m_Point.y = 0.0;
		UStack_a0.m_FaceID = 0;
		UStack_a0.m_Distance = 0.0;
		UStack_a0.m_Normal.y = 0.0;
		UStack_a0.m_Normal.z = 0.0;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_Gore_GoreFx.gibWorldMask == 0) {
			layer2 = 0;
			do {
				if (layer2 != 10) {
					if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Physics.GetIgnoreLayerCollision(10,layer2);
					if (!bVar1) {
						if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Combat_Gore_GoreFx.gibWorldMask = Wardraft_Combat_Gore_GoreFx.gibWorldMask | 1 << (ulong)(layer2 & 0x1f);
					}
				}
				layer2 = layer2 + 1;
			} while (layer2 != 0x20);
		}
		pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar3 = (pUVar2.upVector).x;
		fVar4 = (pUVar2.upVector).y;
		fVar5 = (pUVar2.upVector).z;
		if (cRam0000000005e09130 == '\0') {
			func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
			cRam0000000005e09130 = '\x01';
			pUVar2 = UnityEngine_Vector3_TypeInfo.static_fields;
		}
		UVar6 = pUVar2.downVector;
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		layerMask = Wardraft_Combat_Gore_GoreFx.gibWorldMask;
		if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Physics_TypeInfo);
		}
		origin.y = p.y + fVar4 * 0.02;
		origin.x = p.x + fVar3 * 0.02;
		origin.z = p.z + fVar5 * 0.02;
		bVar1 = UnityEngine_Physics.Raycast(origin,UVar6,&UStack_a0,0.06,layerMask,1);
		if (bVar1) {
			UVar6 = UnityEngine_RaycastHit.get_normal(&UStack_a0);
			bVar1 = 0.6 <= UVar6.y;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private void Update()
	{
		bool bVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		UnityEngine_Mesh_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		Wardraft_Combat_Gore_GoreFx_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		UnityEngine_Vector4_array *pUVar7;
		MethodInfo *in_x2;
		Wardraft_Combat_Gore_GoreFx_Decal_array *pWVar8;
		UnityEngine_Vector3_StaticFields *pUVar9;
		UnityEngine_Rigidbody_o *pUVar10;
		ulong uVar11;
		long lVar12;
		Wardraft_Combat_Gore_GoreFx_Gib_array *pWVar13;
		uint uVar14;
		undefined8 unaff_x29;
		Wardraft_Combat_Gore_GoreFx_Gib_o *pWVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o force;
		uint uVar20;

		fVar16 = UnityEngine_Time.get_time();
		pWVar13 = this.gibs;
		if (pWVar13 == null) {
		LAB_02c30ec8:
			ThrowNullReferenceException();
		}
		uVar20 = (uint)pWVar13.Length;
		method_01 = extraout_x1;
		if (0 < (int)uVar20) {
			uVar14 = 0;
			do {
				pWVar15 = pWVar13[(int)uVar14];
				if (pWVar15 == null) goto LAB_02c30ec8;
				if (pWVar15.live != false) {
					if (fVar16 < pWVar15.died) {
						fVar17 = pWVar15.died - fVar16;
						if (fVar17 < 0.6) {
							if (pWVar15.go == null) goto LAB_02c30ec8;
							pUVar6 = UnityEngine_GameObject.get_transform(pWVar15.go);
							if (pUVar6 == null) goto LAB_02c30ec8;
							fVar17 = fVar17 / 0.6;
							if (fVar17 <= 0.01) {
								fVar17 = 0.01;
							}
							pUVar9 = UnityEngine_Vector3_TypeInfo.static_fields;
							UVar19.z = fVar17 * (pUVar9.oneVector).z;
							UVar19.y = fVar17 * (pUVar9.oneVector).y;
							UVar19.x = fVar17 * (pUVar9.oneVector).x;
							UnityEngine_Transform.set_localScale(pUVar6,UVar19);
						}
						if (pWVar15.rb == null) goto LAB_02c30ec8;
						bVar1 = UnityEngine_Rigidbody.get_isKinematic(pWVar15.rb);
						if (!bVar1) {
							if (pWVar15.rb == null) goto LAB_02c30ec8;
							bVar1 = UnityEngine_Rigidbody.IsSleeping(pWVar15.rb);
							if (bVar1) {
								if ((pWVar15.go == null) || (pUVar6 = UnityEngine_GameObject.get_transform(pWVar15.go), pUVar6 == null)) goto LAB_02c30ec8;
								UVar19 = UnityEngine_Transform.get_position(pUVar6);
								method_00 = Wardraft_Combat_Gore_GoreFx_TypeInfo;
								if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar1 = Wardraft_Combat_Gore_GoreFx.GibGrounded(UVar19,method_00);
								pUVar10 = pWVar15.rb;
								if (pUVar10 == null) goto LAB_02c30ec8;
								if (bVar1) {
									in_x2 = 0x0;
									UnityEngine_Rigidbody.set_isKinematic(pUVar10,true);
								}
								else {
									UnityEngine_Rigidbody.WakeUp(pUVar10);
									pUVar10 = pWVar15.rb;
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UVar19 = UnityEngine_Physics.get_gravity();
									if (pUVar10 == null) goto LAB_02c30ec8;
									force.z = UVar19.z * 0.02;
									force.y = UVar19.y * 0.02;
									force.x = UVar19.x * 0.02;
									in_x2 = 0x0;
									UnityEngine_Rigidbody.AddForce(pUVar10,force,2);
									if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Combat_Gore_GoreFx.GibWallWakes = Wardraft_Combat_Gore_GoreFx.GibWallWakes + 1;
								}
							}
						}
						if ((pWVar15.go == null) || (pUVar6 = UnityEngine_GameObject.get_transform(pWVar15.go), pUVar6 == null)) goto LAB_02c30ec8;
						UVar19 = UnityEngine_Transform.get_position(pUVar6);
						method_01 = extraout_x1_00;
						if (-500.0 <= UVar19.y) goto LAB_02c30e68;
					}
					pWVar15.live = false;
					if (pWVar15.go == null) goto LAB_02c30ec8;
					in_x2 = 0x0;
					UnityEngine_GameObject.SetActive(pWVar15.go,false);
					method_01 = extraout_x1_01;
				}
		LAB_02c30e68:
				uVar20 = (uint)pWVar13.Length;
				uVar14 = uVar14 + 1;
			} while ((int)uVar14 < (int)uVar20);
		}
		Wardraft_Combat_Gore_GoreFx.UpdatePending(this,method_01);
		Wardraft_Combat_Gore_GoreFx.UpdateBleeders(this,method_02);
		Wardraft_Combat_Gore_GoreFx.UpdatePools(this,method_03);
		Wardraft_Combat_Gore_GoreFx.UpdateStuck(this,method_04);
		fVar16 = UnityEngine_Time.get_time();
		uVar20 = (uint)((ulong)unaff_x29 >> 0x20);
		if (this.nextDecalFade <= fVar16) {
			fVar16 = UnityEngine_Time.get_time();
			pWVar8 = this.decals;
			this.nextDecalFade = fVar16 + 0.2;
			if (pWVar8 != null) {
				lVar12 = 0;
				uVar11 = 0;
				do {
					uVar20 = (uint)((ulong)unaff_x29 >> 0x20);
					uVar14 = (uint)pWVar8.Length;
					if ((long)(int)uVar14 <= (long)uVar11) goto LAB_02c2dde0;
					if (uVar14 <= uVar11) {
		LAB_02c2df3c:
						ThrowIndexOutOfRangeException();
					}
					if (((&pWVar8[0].live)[lVar12] != false) && (fVar16 = *(float *)((long)&pWVar8[0].life + lVar12), fVar16 < 1e+09)) {
						fVar18 = *(float *)((long)&pWVar8[0].born + lVar12);
						fVar17 = UnityEngine_Time.get_time();
						fVar17 = (fVar16 + fVar18) - fVar17;
						if (fVar17 <= 0.0) {
							pWVar8 = this.decals;
							if (pWVar8 == null) break;
							if ((uint)pWVar8.Length <= uVar11) goto LAB_02c2df3c;
							(&pWVar8[0].live)[lVar12] = false;
						}
						else if (3.0 <= fVar17) goto LAB_02c2df10;
						Wardraft_Combat_Gore_GoreFx.WriteDecal(this,(int)uVar11,in_x2);
						this.decalsDirty = true;
					}
		LAB_02c2df10:
					pWVar8 = this.decals;
					uVar11 = uVar11 + 1;
					lVar12 = lVar12 + 0x4c;
				} while (pWVar8 != null);
			}
		}
		else {
		LAB_02c2dde0:
			if (this.decalsDirty == false) {
				return;
			}
			this.decalsDirty = false;
			if (this.decalMesh != null) {
				UnityEngine_Mesh.set_vertices(this.decalMesh,this.dv);
				if (this.decalMesh != null) {
					UnityEngine_Mesh.set_uv(this.decalMesh,this.duv);
					if (this.decalMesh != null) {
						UnityEngine_Mesh.set_colors32(this.decalMesh,this.dcol);
						pUVar5 = this.decalMesh;
						if (pUVar5 != null) {
							pUVar7 = this.duv1;
							uVar4 = FUN_054652b8(pUVar7,0,pUVar7,0);
							uVar2 = FUN_05448fc0(1);
							uVar3 = FUN_054652b8(pUVar7,0);
							FUN_054490d0(pUVar5,uVar2,0,4,pUVar7,uVar3,0,uVar4,(ulong)uVar20 << 0x20);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Prewarm()
	{
		uint uVar1;
		Il2CppObject *obj;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Transform_o *pUVar4;
		System_Collections_Generic_List_object__o *__this_00;
		long *plVar5;
		long lVar6;
		UnityEngine_Component_o *pUVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_ParticleSystem_o *pUVar9;
		UnityEngine_Object_o *obj_00;
		System_Collections_IEnumerator_o *routine;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_Mesh_array *pUVar11;
		UnityEngine_Vector3_StaticFields *pUVar12;
		ulong uVar13;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_array *pWVar14;
		Wardraft_Combat_Gore_GoreHeadAsset_o *a;
		uint uVar15;
		UnityEngine_Material_o *pUVar16;
		Wardraft_Combat_Gore_GoreFx_BurstSlot_o *pWVar17;
		UnityEngine_Mesh_o *pUVar18;
		ulong uVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		UnityEngine_Camera_o *pUStack_90;
		System_Collections_Generic_List_object__o *pSStack_88;

		pSStack_88 = 0x0;
		SStack_a8._list = 0x0;
		SStack_a8._index = 0;
		SStack_a8._version = 0;
		SStack_a8._current = 0x0;
		a = this.A;
		pUVar3 = func_0x02600c80(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar3,"GoreWarmCam");
		if (pUVar3 != null) {
			pUStack_90 =  UnityEngine_GameObject.AddComponent<object>(pUVar3, Method_UnityEngine_GameObject_AddComponent<Camera>__);
			func_0x026009b8(&pUStack_90,pUStack_90);
			if (pUStack_90 != null) {
				UnityEngine_Behaviour.set_enabled(pUStack_90,false);
				value = UnityEngine_RenderTexture.GetTemporary(0x20,0x20,0x10);
				if (pUStack_90 != null) {
					UnityEngine_Camera.set_targetTexture(pUStack_90,value);
					if (pUStack_90 != null) {
						UnityEngine_Camera.set_clearFlags(pUStack_90,2);
						if (pUStack_90 != null) {
							UnityEngine_Camera.set_cullingMask(pUStack_90,-0x80000000);
							if (pUStack_90 != null) {
								UnityEngine_Camera.set_nearClipPlane(pUStack_90,0.01);
								if (pUStack_90 != null) {
									UnityEngine_Camera.set_farClipPlane(pUStack_90,10.0);
									if (pUStack_90 != null) {
										pUVar4 = UnityEngine_Component.get_transform(pUStack_90);
										if (pUVar4 != null) {
											UnityEngine_Transform.set_position(pUVar4,(UnityEngine_Vector3_o)(ZEXT412(0xc60ca000) << 0x20));
											__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
											System_Collections_Generic_List<object>.ctor(__this_00,  Method_System_Collections_Generic_List<GameObject>__ctor__);
											pSStack_88 = __this_00;
											func_0x026009b8(&pSStack_88,__this_00);
											plVar5 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,4);
											if ((a != null) && (plVar5 != (long *)0x0)) {
												pUVar16 = a.flesh;
												if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) {
		LAB_02c31a0c:
													uVar10 = func_0x02600cac();
													FUN_02600b5c(uVar10,0);
												}
												if ((int)plVar5[3] != 0) {
													plVar5[4] = (long)pUVar16;
													func_0x026009b8(plVar5 + 4,pUVar16);
													pUVar16 = a.flesh;
													if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) goto LAB_02c31a0c;
													if (1 < *(uint *)(plVar5 + 3)) {
														plVar5[5] = (long)pUVar16;
														func_0x026009b8(plVar5 + 5,pUVar16);
														pUVar16 = a.flesh;
														if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) goto LAB_02c31a0c;
														if (2 < *(uint *)(plVar5 + 3)) {
															plVar5[6] = (long)pUVar16;
															func_0x026009b8(plVar5 + 6,pUVar16);
															pUVar16 = a.flesh;
															if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *)(*plVar5 + 0x40)), lVar6 == 0)) goto LAB_02c31a0c;
															if (3 < *(uint *)(plVar5 + 3)) {
																plVar5[7] = (long)pUVar16;
																func_0x026009b8(plVar5 + 7,pUVar16);
																lVar6 = 4;
																do {
																	pUVar11 = a.damaged;
																	if (pUVar11 == null) goto LAB_02c31a04;
																	if ((ulong)(uint)pUVar11.Length <= lVar6 - 4U) goto LAB_02c31a08;
																	pUVar18 = pUVar11[lVar6 + -4];
																	pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																	fVar20 = (pUVar12.zeroVector).x;
																	fVar21 = (pUVar12.zeroVector).y;
																	fVar22 = (pUVar12.zeroVector).z;
																	if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0)
																	{
																		func_0x02600b6c();
																	}
																	Wardraft_Combat_Gore_GoreFx.<Prewarm>g__Show_145_0(fVar20,fVar21,fVar22,pUVar18,plVar5,&pUStack_90);
																	pUVar11 = a.gone;
																	if (pUVar11 == null) goto LAB_02c31a04;
																	if ((ulong)(uint)pUVar11.Length <= lVar6 - 4U) goto LAB_02c31a08;
																	pUVar18 = pUVar11[lVar6 + -4];
																	pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																	Wardraft_Combat_Gore_GoreFx.<Prewarm>g__Show_145_0((pUVar12.zeroVector).x,(pUVar12.zeroVector).y, (pUVar12.zeroVector).z,pUVar18,plVar5,&pUStack_90);
																	lVar6 = lVar6 + 1;
																} while (lVar6 != 0x16);
																pUVar18 = a.stumpBody;
																pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																fVar20 = (pUVar12.zeroVector).x;
																fVar21 = (pUVar12.zeroVector).y;
																fVar22 = (pUVar12.zeroVector).z;
																if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																Wardraft_Combat_Gore_GoreFx.<Prewarm>g__Show_145_0(fVar20,fVar21,fVar22,pUVar18,plVar5,&pUStack_90);
																pUVar11 = a.gibs;
																if (pUVar11 != null) {
																	if (0 < (int)pUVar11.Length) {
																		uVar19 = 0;
																		uVar13 = pUVar11.Length & 0xffffffff;
																		do {
																			if (uVar13 <= uVar19) goto LAB_02c31a08;
																			pUVar18 = pUVar11[uVar19];
																			plVar5 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,1);
																			if (plVar5 == (long *)0x0) goto LAB_02c31a04;
																			pUVar16 = a.flesh;
																			if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *) (*plVar5 + 0x40)), lVar6 == 0)) goto LAB_02c31a0c;
																			if ((int)plVar5[3] == 0) goto LAB_02c31a08;
																			plVar5[4] = (long)pUVar16;
																			func_0x026009b8(plVar5 + 4,pUVar16);
																			pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																			fVar20 = (pUVar12.zeroVector).x;
																			fVar21 = (pUVar12.zeroVector).y;
																			fVar22 = (pUVar12.zeroVector).z;
																			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c();
																			}
																			Wardraft_Combat_Gore_GoreFx.<Prewarm>g__Show_145_0(fVar20,fVar21,fVar22,pUVar18,plVar5,&pUStack_90);
																			uVar1 = (uint)pUVar11.Length;
																			uVar13 = (ulong)uVar1;
																			uVar19 = uVar19 + 1;
																		} while ((long)uVar19 < (long)(int)uVar1);
																	}
																	pUVar18 = this.decalMesh;
																	plVar5 = (long *)func_0x02600adc(UnityEngine_Material___TypeInfo,1);
																	if (plVar5 != (long *)0x0) {
																		pUVar16 = a.bloodDecal;
																		if ((pUVar16 != null) && (lVar6 = func_0x02600b70(pUVar16,*(undefined8 *) (*plVar5 + 0x40)), lVar6 == 0)) goto LAB_02c31a0c;
																		if ((int)plVar5[3] == 0) goto LAB_02c31a08;
																		plVar5[4] = (long)pUVar16;
																		func_0x026009b8(plVar5 + 4,pUVar16);
																		pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																		fVar20 = (pUVar12.zeroVector).x;
																		fVar21 = (pUVar12.zeroVector).y;
																		fVar22 = (pUVar12.zeroVector).z;
																		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		Wardraft_Combat_Gore_GoreFx.<Prewarm>g__Show_145_0(fVar20,fVar21,fVar22,pUVar18,plVar5,&pUStack_90);
																		pWVar14 = this.bursts;
																		if (pWVar14 != null)
																		{
																			uVar1 = (uint)pWVar14.Length;
																			if (0 < (int)uVar1) {
																				uVar15 = 0;
																				do {
																					if (uVar1 <= uVar15) goto LAB_02c31a08;
																					pWVar17 = pWVar14[(int)uVar15];
																					if (((pWVar17 == null) || (pWVar17.mist == null)) || (pUVar3 = UnityEngine_Component.get_gameObject( pWVar17.mist), pUVar3 == null)) goto LAB_02c31a04;
																					UnityEngine_GameObject.set_layer(pUVar3,0x1f);
																					if ((pWVar17.drops == null) || (pUVar3 = UnityEngine_Component.get_gameObject( pWVar17.drops), pUVar3 == null)) goto LAB_02c31a04;
																					UnityEngine_GameObject.set_layer(pUVar3,0x1f);
																					if ((pWVar17.spray == null) || (pUVar3 = UnityEngine_Component.get_gameObject( pWVar17.spray), pUVar3 == null)) goto LAB_02c31a04;
																					UnityEngine_GameObject.set_layer(pUVar3,0x1f);
																					uVar1 = (uint)pWVar14.Length;
																					uVar15 = uVar15 + 1;
																				} while ((int)uVar15 < (int)uVar1);
																			}
																			pWVar14 = this.bursts;
																			if (pWVar14 != null) {
																				if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																				if ((pWVar14[0] != null) && (pUVar7 =  pWVar14[0].mist, pUVar7 != null)) {
																					pUVar4 = UnityEngine_Component.get_transform(pUVar7);
																					if ((pUStack_90 != null) && (pUVar8 = UnityEngine_Component.get_transform( pUStack_90), pUVar8 != null)) {
																						UVar23 = UnityEngine_Transform.get_position(pUVar8);
																						if (pUVar4 != null) {
																							pUVar12 = UnityEngine_Vector3_TypeInfo.static_fields;
																							value_00.z = UVar23.z + (pUVar12.forwardVector).z;
																							value_00.y = UVar23.y + (pUVar12.forwardVector).y;
																							value_00.x = UVar23.x + (pUVar12.forwardVector).x;
																							UnityEngine_Transform.set_position(pUVar4,value_00);
																							pWVar14 = this.bursts;
																							if (pWVar14 != null)
																							{
																								if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																								if ((pWVar14[0] != null) && (pUVar7 =  pWVar14[0].drops, pUVar7 != null)) {
																									pUVar4 = UnityEngine_Component.get_transform(pUVar7);
																									if ((pUStack_90 != null) && (pUVar8 = UnityEngine_Component.get_transform( pUStack_90), pUVar8 != null)) {
																										UVar23 = UnityEngine_Transform.get_position(pUVar8);
																										if (pUVar4 != null) {
																											pUVar12 = UnityEngine_Vector3_TypeInfo. static_fields;
																											value_01.z = UVar23.z + (pUVar12.forwardVector).z;
																											value_01.y = UVar23.y + (pUVar12.forwardVector).y;
																											value_01.x = UVar23.x + (pUVar12.forwardVector).x;
																											UnityEngine_Transform.set_position(pUVar4,value_01);
																											pWVar14 = this.bursts;
																											if (pWVar14 != null) {
																												if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																												if ((pWVar14[0] != null) && (pUVar7 =  pWVar14[0].spray, pUVar7 != null))
																												{
																													pUVar4 = UnityEngine_Component.get_transform(pUVar7);
																										if ((pUStack_90 != null) && (pUVar8 = UnityEngine_Component.get_transform(pUStack_90), pUVar8 != null)) {
																											UVar23 = UnityEngine_Transform.get_position(pUVar8);
																											if (pUVar4 != null) {
																												pUVar12 = UnityEngine_Vector3_TypeInfo. static_fields;
																												value_02.z = UVar23.z + (pUVar12.forwardVector).z;
																												value_02.y = UVar23.y + (pUVar12.forwardVector).y;
																												value_02.x = UVar23.x + (pUVar12.forwardVector).x;
																												UnityEngine_Transform.set_position(pUVar4,value_02);
																												pWVar14 = this.bursts;
																												if (pWVar14 != null)
																										{
																											if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																											if ((pWVar14[0] !=  0x0) && (pUVar9 = pWVar14[0].mist, pUVar9 != null)) {
																											UnityEngine_ParticleSystem.Emit(pUVar9,1);
																											pWVar14 = this.bursts;
																											if (pWVar14 != null) {
																												if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																												if ((pWVar14[0] != null) && (pUVar9 = pWVar14[0].drops, pUVar9 !=  0x0)) {
																													UnityEngine_ParticleSystem.Emit(pUVar9,1);
																													pWVar14 = this.bursts;
																													if (pWVar14 != null)
																										{
																											if ((int)pWVar14.Length == 0) goto LAB_02c31a08;
																											if ((pWVar14[0] !=  0x0) && (pUVar9 = pWVar14[0]. spray, pUVar9 != null)) {
																											UnityEngine_ParticleSystem.Emit(pUVar9,1);
																											if (pUStack_90 != null) {
																												UnityEngine_Camera.Render(pUStack_90);
																												pWVar14 = this.bursts;
																												if (pWVar14 != null)
																										{
																											uVar1 = (uint)pWVar14.Length;
																											if (0 < (int)uVar1) {
																												uVar15 = 0;
																												do {
																													if (uVar1 <= uVar15) goto LAB_02c31a08;
																													pWVar17 = pWVar14[(int)uVar15];
																													if ((pWVar17 == null) || (pWVar17.mist == null)) goto LAB_02c31a04;
																										UnityEngine_ParticleSystem.Stop(pWVar17.mist,true,0);
																										if (pWVar17.drops == null) goto LAB_02c31a04;
																										UnityEngine_ParticleSystem.Stop(pWVar17.drops,true,0);
																										if (pWVar17.spray == null) goto LAB_02c31a04;
																										UnityEngine_ParticleSystem.Stop(pWVar17.spray,true,0);
																										if ((pWVar17.mist == null) || (pUVar3 = UnityEngine_Component.get_gameObject(pWVar17.mist), pUVar3 == null)) goto LAB_02c31a04;
																										UnityEngine_GameObject.set_layer(pUVar3,0);
																										if ((pWVar17.drops == null) || (pUVar3 = UnityEngine_Component.get_gameObject(pWVar17.drops), pUVar3 == null)) goto LAB_02c31a04;
																										UnityEngine_GameObject.set_layer(pUVar3,0);
																										if ((pWVar17.spray == null) || (pUVar3 = UnityEngine_Component.get_gameObject(pWVar17.spray), pUVar3 == null)) goto LAB_02c31a04;
																										UnityEngine_GameObject.set_layer(pUVar3,0);
																										uVar1 = (uint)pWVar14.Length;
																										uVar15 = uVar15 + 1;
																										} while ((int)uVar15 < (int)uVar1);
																										}
																										if (pSStack_88 !=  0x0) {

																										System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,pSStack_88, 

																										Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
																										while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a8, 

																										Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), obj = SStack_a8._current, bVar2) {
																											if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																												func_0x02600b6c();
																											}
																											UnityEngine_Object.Destroy(obj);
																										}
																										System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a8, 

																										Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
																										if (pUStack_90 != null) {
																											UnityEngine_Camera.set_targetTexture(pUStack_90, 0x0);
																											UnityEngine_RenderTexture.ReleaseTemporary(value);
																											if (pUStack_90 != null) {
																												obj_00 =  UnityEngine_Component.get_gameObject(pUStack_90);
																												if ((UnityEngine_Object_TypeInfo._2). cctor_finished == 0) {
																													func_0x02600b6c(UnityEngine_Object_TypeInfo);
																												}
																												UnityEngine_Object.Destroy(obj_00);
																												this._Prewarmed_k__BackingField = true;
																												if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										Wardraft_Combat_Gore_GoreHeadView.WarmCache(a);
																										routine = Wardraft_Combat_Gore_GoreFx.RunInView(this,method_00);
																										UnityEngine_MonoBehaviour.StartCoroutine(this, routine);
																										return;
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
																	}
																}
																goto LAB_02c31a04;
															}
														}
													}
												}
		LAB_02c31a08:
												ThrowIndexOutOfRangeException();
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
		LAB_02c31a04:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_InViewRuns()
	{
		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Combat_Gore_GoreFx._InViewRuns_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_InViewRuns(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreFx._InViewRuns_k__BackingField = value;
		return;
	}

	[IteratorStateMachine(typeof(GoreFx.<RunInView>d__153))]
	private IEnumerator RunInView()
	{
		Wardraft_Combat_Gore_GoreFx__RunInView_d__153_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_<RunInView>d__153_TypeInfo,method);
		Wardraft_Combat_Gore_GoreFx_<RunInView>d__153.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private void OnSceneLoaded(Scene s, LoadSceneMode mode)
	{
		bool bVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *method_00;

		bVar1 = UnityEngine_Behaviour.get_isActiveAndEnabled(this);
		if (!bVar1) {
			return;
		}
		pSVar2 = Wardraft_Combat_Gore_GoreFx.RewarmAfterLoad(this,method_00);
		if (pSVar2 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar4,uVar5,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar3 = (*pcRam0000000005e1aed0)(this);
			if ((uVar3 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar2);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar4 = func_0x02600c80();
			uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar4,uVar5,0);
		}
		uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar4,uVar5);
	}

	[IteratorStateMachine(typeof(GoreFx.<RewarmAfterLoad>d__155))]
	private IEnumerator RewarmAfterLoad()
	{
		Wardraft_Combat_Gore_GoreFx__RewarmAfterLoad_d__155_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_<RewarmAfterLoad>d__155_TypeInfo,method);
		Wardraft_Combat_Gore_GoreFx_<RewarmAfterLoad>d__155.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GoreFx.<PrewarmInView>d__156))]
	private IEnumerator PrewarmInView()
	{
		Wardraft_Combat_Gore_GoreFx__PrewarmInView_d__156_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Combat_Gore_GoreFx_<PrewarmInView>d__156_TypeInfo,method);
		Wardraft_Combat_Gore_GoreFx_<PrewarmInView>d__156.ctor(__this_00,0);
		if (__this_00 != null) {
			__this_00.__4__this = this;
			func_0x026009b8(&__this_00.__4__this,this);
			return __this_00;
		}
		ThrowNullReferenceException();
	}

	private Mesh WarmMesh(Mesh m)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_Mesh__o *__this_00;
		UnityEngine_Mesh_array *pUVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(m,null);
		pMVar2 = Method_System_Collections_Generic_List<Mesh>_Add__;
		if (!bVar3) {
			return m;
		}
		__this_00 = this.warmMeshes;
		if (__this_00 != null) {
			pUVar4 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pUVar4 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pUVar4.Length) {
					__this_00._size = uVar1 + 1;
					pUVar4[(int)uVar1] = m;
					func_0x026009b8(pUVar4.m_Items + (int)uVar1,m);
					return m;
				}
				System_Collections_Generic_List<object>.AddWithResize(__this_00,m, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				return m;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_Prewarmed()
	{
		return this._Prewarmed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Prewarmed(bool value)
	{
		this._Prewarmed_k__BackingField = value;
		return;
	}

	private void OnEnable()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		bool bVar2;
		System_Delegate_o *b;
		System_Delegate_o *pSVar3;
		long lVar4;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;

		b =  func_0x02600c80(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo,method);
		UnityEngine_Events_UnityAction<Scene,_Int32Enum>.ctor(b,this, (longlong)Method_Wardraft_Combat_Gore_GoreFx_OnSceneLoaded__,null);
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a =  UnityEngine_SceneManagement_SceneManager.sceneLoaded;
		do {
			pSVar3 = System_Delegate.Combine(a,b);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pUVar1);
				}
			}
			if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&UnityEngine_SceneManagement_SceneManager. sceneLoaded,lVar4,a);
			bVar2 = a != pSVar3;
			a = pSVar3;
		} while (bVar2);
		return;
	}

	private void OnDisable()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		bool bVar2;
		System_Delegate_o *value;
		System_Delegate_o *pSVar3;
		long lVar4;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;

		value =  func_0x02600c80(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo,method);
		UnityEngine_Events_UnityAction<Scene,_Int32Enum>.ctor(value,this, (longlong)Method_Wardraft_Combat_Gore_GoreFx_OnSceneLoaded__,null);
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		source =  UnityEngine_SceneManagement_SceneManager.sceneLoaded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pUVar1);
				}
			}
			if ((UnityEngine_SceneManagement_SceneManager_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 =  func_0x025c3720(&UnityEngine_SceneManagement_SceneManager. sceneLoaded,lVar4,source);
			bVar2 = source != pSVar3;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Material_o *pUVar2;
		Wardraft_Combat_Gore_GoreFx_o *x;
		UnityEngine_Object_o *pUVar3;

		if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreFx_TypeInfo,method);
			method = extraout_x1_00;
		}
		x = Wardraft_Combat_Gore_GoreFx.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,this);
		if (bVar1) {
			if ((Wardraft_Combat_Gore_GoreFx_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreFx.instance = 0x0;
			func_0x026009b8(Wardraft_Combat_Gore_GoreFx_TypeInfo.static_fields,0);
		}
		pUVar3 = this.decalMesh;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar3 = this.decalMesh;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar3);
		}
		pUVar3 = this.dropMat;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
		if (bVar1) {
			pUVar2 = this.dropMat;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af70 == (code *)0x0) {
				pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af70)(0,pUVar2);
			return;
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Mesh__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<Mesh>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<Mesh>__ctor__);
		this.warmMeshes = __this_00;
		func_0x026009b8(&this.warmMeshes,__this_00);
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
		int iVar4;
		System_Int32_array *array;
		System_Int32_array **ppSVar5;

		iVar4 = UnityEngine_Shader.PropertyToID("_GorePoolNow");
		Wardraft_Combat_Gore_GoreFx.PoolNowId = iVar4;
		iVar4 = UnityEngine_Shader.PropertyToID("_FabricTint");
		Wardraft_Combat_Gore_GoreFx.GibTintId = iVar4;
		array = func_0x02600adc(int___TypeInfo,8);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_B0317B36E194E80D8455065480F07EB57BB37589EFE8317F8565053189466D46);
		ppSVar5 = &Wardraft_Combat_Gore_GoreFx.Plates;
		*ppSVar5 = array;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	internal static void <Prewarm>g__Show|145_0(Mesh m, Material[] mats, Vector3 off, ref GoreFx.<>c__DisplayClass145_0 )
	{
		ulong *puVar1;
		uint uVar2;
		char cVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		long lVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		long lVar8;
		undefined8 *puVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o value;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Equality(param_4,null);
		if (bVar5) {
			return;
		}
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"warm");
		if (this != null) {
			UnityEngine_GameObject.set_layer(this,0x1f);
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*param_6 != null) && (__this_01 = UnityEngine_Component.get_transform(*param_6), __this_01 != null)) {
				UVar10 = UnityEngine_Transform.get_position(__this_01);
				if (__this_00 != null) {
					pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
					value.z = param_3 + UVar10.z + (pUVar7.forwardVector).z;
					value.y = param_2 + UVar10.y + (pUVar7.forwardVector).y;
					value.x = param_1 + UVar10.x + (pUVar7.forwardVector).x;
					UnityEngine_Transform.set_position(__this_00,value);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					if (__this_02 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(__this_02,param_4);
						__this_03 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						if (__this_03 != null) {
							UnityEngine_Renderer.set_sharedMaterials(__this_03,param_5);
							pMVar4 = Method_System_Collections_Generic_List<GameObject>_Add__;
							lVar6 = param_6[1];
							if (lVar6 != 0) {
								lVar8 = *(long *)(lVar6 + 0x10);
								*(int *)(lVar6 + 0x1c) = *(int *)(lVar6 + 0x1c) + 1;
								if (lVar8 != 0) {
									uVar2 = *(uint *)(lVar6 + 0x18);
									if (uVar2 < *(uint *)(lVar8 + 0x18)) {
										*(uint *)(lVar6 + 0x18) = uVar2 + 1;
										puVar9 = (undefined8 *)(lVar8 + (long)(int)uVar2 * 8 + 0x20);
										*puVar9 = this;
									}
									else {
										uVar2 = *(uint *)(lVar6 + 0x18);
										FUN_03655e08(lVar6,uVar2 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
										lVar8 = *(long *)(lVar6 + 0x10);
										*(uint *)(lVar6 + 0x18) = uVar2 + 1;
										puVar9 = (undefined8 *)(lVar8 + (long)(int)uVar2 * 8 + 0x20);
										*puVar9 = this;
									}
									if (iRam0000000006032b30 != 0) {
										puVar1 = (ulong *)(((ulong)puVar9 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
										do {
											cVar3 = '\x01';
											bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
											if (bVar5) {
												*puVar1 = *puVar1 | 1L << ((ulong)puVar9 >> 0xc & 0x3f);
												cVar3 = ExclusiveMonitorsStatus();
											}
										} while (cVar3 != '\0');
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <PrewarmInView>g__Show|156_0(Mesh m, Material[] mats, ref GoreFx.<>c__DisplayClass156_0 )
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Renderer_o *__this_02;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(param_1,null);
		if (bVar1) {
			return;
		}
		this = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"w");
		if (this != null) {
			UnityEngine_GameObject.set_layer(this,*param_3);
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if ((*(UnityEngine_GameObject_o **)(param_3 + 2) != null) && (parent = UnityEngine_GameObject.get_transform(*(UnityEngine_GameObject_o **)(param_3 + 2)), __this_00 != null)) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
				if (__this_01 != null) {
					UnityEngine_MeshFilter.set_sharedMesh(__this_01,param_1);
					__this_02 =  UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					if (__this_02 != null) {
						UnityEngine_Renderer.set_sharedMaterials(__this_02,param_2);
						UnityEngine_Renderer.set_lightProbeUsage(__this_02,1);
						if (pcRam0000000005e1a200 == (code *)0x0) {
							pcRam0000000005e1a200 = (code *)func_0x026009d0(&UNK_0116c8b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
						}
						(*pcRam0000000005e1a200)(__this_02,0);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static void <PrewarmInView>g__WarmPs|156_1(ParticleSystem ps, ref GoreFx.<>c__DisplayClass156_0 )
	{
		uint uVar1;
		System_ValueTuple_object__int__o item;
		MethodInfo *pMVar2;
		bool bVar3;
		int item2;
		UnityEngine_GameObject_o *pUVar4;
		System_Object_array *pSVar5;
		System_Collections_Generic_List_T__o *this;
		undefined1 auStack_d0 [144];
		undefined1 auStack_40 [8];
		Il2CppObject *pIStack_38;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(param_1,null);
		if (bVar3) {
			return;
		}
		if (param_1 != null) {
			this = *(System_Collections_Generic_List_T__o **)(param_2 + 4);
			pUVar4 = UnityEngine_Component.get_gameObject(param_1);
			if (pUVar4 != null) {
				item2 = UnityEngine_GameObject.get_layer(pUVar4);
				auStack_40 = (undefined1  [8])0x0;
				pIStack_38 = 0x0;
				System_ValueTuple<object,_int>.ctor(auStack_40,param_1,item2, Method_System_ValueTuple<ParticleSystem,_int>__ctor__);
				pMVar2 = Method_System_Collections_Generic_List<ValueTuple<ParticleSystem,_int>>_Add__;
				if (this != null) {
					item._8_8_ = pIStack_38;
					item.Item1 = auStack_40;
					pSVar5 = this._items;
					this._version = this._version + 1;
					if (pSVar5 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pSVar5.Length) {
							this._size = uVar1 + 1;
							pSVar5[(long)(int)uVar1 * 2] = auStack_40;
							pSVar5[(long)(int)uVar1 * 2 + 1] = pIStack_38;
							func_0x026009b8(pSVar5.m_Items + (long)(int)uVar1 * 2,0);
						}
						else {
							System_Collections_Generic_List<ValueTuple<object,_int>>.AddWithResize(this,item, *(MethodInfo_3454C40 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pUVar4 = UnityEngine_Component.get_gameObject(param_1);
						if (pUVar4 != null) {
							UnityEngine_GameObject.set_layer(pUVar4,*param_2);
							func_0x05699ae0(auStack_d0,param_2 + 6,0x90);
							UnityEngine_ParticleSystem.Emit(param_1, auStack_d0,1);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

