// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct GoreMaskIntegrityTest.St // TypeDefIndex: 966
{
	// Fields
	public string name; // 0x0
	public ulong mask; // 0x8
	public int half; // 0x10
	public bool stab; // 0x14
}

// Namespace: 
[CompilerGenerated]
private struct GoreMaskIntegrityTest.<>c__DisplayClass27_0 // TypeDefIndex: 967
{
	// Fields
	public Vector3 at; // 0x0
	public List<Object> made; // 0x10
}

// Namespace: 
[CompilerGenerated]
private struct GoreMaskIntegrityTest.<>c__DisplayClass27_1 // TypeDefIndex: 968
{
	// Fields
	public GameObject fbx; // 0x0
	public Material[] baseMats; // 0x8
	public MethodInfo maskMat; // 0x10
}

// Namespace: 
[CompilerGenerated]
private struct GoreMaskIntegrityTest.<>c__DisplayClass27_2 // TypeDefIndex: 969
{
	// Fields
	[TupleElementNames(new[] { "name", "mask", "hat" })]
	public ValueTuple<string, int, string> vr; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreMaskIntegrityTest.<Scan>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 970
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 at; // 0x20
	private GoreMaskIntegrityTest.<>c__DisplayClass27_0 <>8__1; // 0x30
	private GoreMaskIntegrityTest.<>c__DisplayClass27_1 <>8__2; // 0x48
	private StringBuilder <r>5__2; // 0x60
	private int <fails>5__3; // 0x68
	private int <views>5__4; // 0x6C
	private float <budgetWas>5__5; // 0x70
	private Nullable<bool> <forceWas>5__6; // 0x74
	private Camera <cam>5__7; // 0x78
	private RenderTexture <rt>5__8; // 0x80
	private Texture2D <tex>5__9; // 0x88
	private GoreHeadAsset <a>5__10; // 0x90
	private Material <flat>5__11; // 0x98
	[TupleElementNames(new[] { "name", "mask", "hat" })]
	private List<ValueTuple<string, int, string>> <variants>5__12; // 0xA0
	private MethodInfo <wear>5__13; // 0xA8
	private Type <variantT>5__14; // 0xB0
	private StringBuilder <table>5__15; // 0xB8
	private Dictionary<int, bool[]> <eyeSets>5__16; // 0xC0
	private List.Enumerator<GoreMaskIntegrityTest.St> <>7__wrap16; // 0xC8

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
		uint uVar1;
		int iVar2;
		bool bVar3;
		System_Collections_Generic_List_Object__o *__this_00;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_GoreMaskIntegrityTest_c *pWVar6;
		UnityEngine_RenderTexture_o *pUVar7;
		UnityEngine_Texture2D_o *pUVar8;
		System_Text_StringBuilder_o *pSVar9;
		float fVar10;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		uVar1 = this.__1__state;
		if ((uVar1 & 0xfffffffe) == 0xfffffffc) {
			if (uVar1 == 0xfffffffc) goto LAB_02954d84;
		}
		else {
			if (uVar1 != 1) {
				return;
			}
		LAB_02954d84:
			Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27.<>m__Finally2(this,method);
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		this.__1__state = -1;
		fVar10 = this._budgetWas_5__5;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreHeadView.CombineBudgetMs = fVar10;
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = this._forceWas_5__6;
		__this_00 = (this.__8__1).made;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00, Method_System_Collections_Generic_List<Object>_GetEnumerator__);
			SStack_80._list =  CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._current = SStack_98._current;
			while (bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Object>_MoveNext__), pIVar4 = SStack_80._current, bVar3) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
				if (bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(pIVar4);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Object>_Dispose__);
			pUVar7 = this._rt_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar3) {
				if (this._rt_5__8 == null) goto LAB_02959d7c;
				UnityEngine_RenderTexture.Release(this._rt_5__8);
				pUVar7 = this._rt_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar7);
			}
			pUVar8 = this._tex_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar3) {
				pUVar8 = this._tex_5__9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar8);
			}
			pSVar9 = this._r_5__2;
			pSVar5 = "ALL PASSED";
			if (this._fails_5__3 != 0) {
				SStack_98._list._0_4_ = this._fails_5__3;
				pIVar4 = func_0x02600b74(int_TypeInfo,&SStack_98);
				pSVar5 = System_String.Format("{0} FAILED",pIVar4);
			}
			if (pSVar9 != null) {
				System_Text_StringBuilder.AppendLine(pSVar9,pSVar5);
				pSVar9 = this._r_5__2;
				if (pSVar9 != null) {
					pSVar5 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
					}
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_GoreMaskIntegrityTest._LastReport_k__BackingField = pSVar5;
					func_0x026009b8(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields,pSVar5);
					iVar2 = this._fails_5__3;
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					Wardraft_Dev_GoreMaskIntegrityTest._Failures_k__BackingField = iVar2;
					if ((pWVar6._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar6 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					}
					pSVar5 = pWVar6.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar5);
					return;
				}
			}
		}
		LAB_02959d7c:
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		System_String_o **ppSVar3;
		System_ValueTuple_float__float__o mask;
		uint uVar4;
		byte bVar5;
		ushort uVar6;
		byte bVar7;
		int iVar8;
		Il2CppType *handle;
		Il2CppClass *pIVar9;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar10;
		Wardraft_Dev_GoreMaskIntegrityTest__Scan_d__27_o *pWVar11;
		bool bVar12;
		byte bVar13;
		bool bVar14;
		int iVar15;
		int iVar16;
		int iVar17;
		uint uVar18;
		System_Object_array *pSVar19;
		Il2CppObject *pIVar20;
		long lVar21;
		System_String_o *pSVar22;
		System_Text_StringBuilder_o *pSVar23;
		System_Collections_Generic_List_Object__o *pSVar24;
		UnityEngine_Object_o *pUVar25;
		UnityEngine_Material_array **ppUVar26;
		UnityEngine_Material_array *pUVar27;
		Wardraft_Combat_Gore_GoreHeadAsset_o *pWVar28;
		UnityEngine_GameObject_o *pUVar29;
		UnityEngine_Camera_o *pUVar30;
		UnityEngine_RenderTexture_o *__this_00;
		UnityEngine_Texture2D_o *__this_01;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *pUVar31;
		System_Collections_Generic_List_ValueTuple_string__int__string___o *pSVar32;
		System_Type_o *pSVar33;
		System_Reflection_MethodInfo_o *pSVar34;
		System_Collections_Generic_Dictionary_int__bool____o *__this_02;
		Wardraft_Dev_GoreMaskIntegrityTest_c *pWVar35;
		System_Collections_Generic_List_GoreMaskIntegrityTest_St__o *__this_03;
		System_Reflection_FieldInfo_o *pSVar36;
		Il2CppObject *pIVar37;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar38;
		UnityEngine_Mesh_array *pUVar39;
		System_String_o *pSVar40;
		UnityEngine_Transform_o *pUVar41;
		UnityEngine_MeshFilter_o *pUVar42;
		UnityEngine_Renderer_o *pUVar43;
		UnityEngine_Color32_array *pUVar44;
		UnityEngine_Color32_array *px;
		UnityEngine_Color32_array *px_00;
		UnityEngine_Rigidbody_o *pUVar45;
		long lVar46;
		System_String_o *pSVar47;
		System_Text_StringBuilder_o *pSVar48;
		System_Collections_Generic_IEnumerable_int__o *pSVar49;
		VirtualInvokeData *pVVar50;
		long *plVar51;
		undefined8 *puVar52;
		undefined8 uVar53;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar54;
		UnityEngine_Object_array *pUVar55;
		System_ValueTuple_string__int__string__array *pSVar56;
		UnityEngine_Mesh_array *pUVar57;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar58;
		UnityEngine_Vector3_StaticFields *pUVar59;
		ulong uVar60;
		Wardraft_Dev_GoreMaskIntegrityTest_StaticFields *pWVar61;
		System_Collections_Generic_IEnumerable_int__c *pSVar62;
		System_String_array *pSVar63;
		int iVar64;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar65;
		System_ValueTuple_float__float__array *pSVar66;
		UnityEngine_Color32_o *pUVar67;
		byte *pbVar68;
		int *piVar69;
		System_Collections_Generic_List_Object__o **ppSVar70;
		System_Reflection_MethodInfo_o **ppSVar71;
		UnityEngine_Object_o *pUVar72;
		System_ValueTuple_float__float__array *array;
		byte *pbVar73;
		float fVar74;
		UnityEngine_Object_o *pUVar75;
		uint uVar76;
		ulong uVar77;
		uint uVar78;
		byte *pbVar79;
		float fVar80;
		int iVar81;
		float fVar82;
		int iVar83;
		uint uVar84;
		float fVar85;
		float fVar86;
		float fVar87;
		float fVar88;
		undefined4 uVar89;
		float fVar90;
		float fVar91;
		UnityEngine_Vector3_o UVar92;
		UnityEngine_Vector3_o UVar93;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Quaternion_o UVar94;
		UnityEngine_Color_o value_02;
		UnityEngine_Vector3_o axis;
		float fStack_2c0;
		float fStack_2bc;
		float fStack_268;
		float fStack_258;
		System_String_o *pSStack_230;
		System_Collections_Generic_List_Enumerator_T__o SStack_200;
		ulonglong uStack_1e8;
		Il2CppObject *pIStack_1e0;
		System_Collections_Generic_List_Enumerator_T__o SStack_1d0;
		ulonglong uStack_1b8;
		Il2CppObject *pIStack_1b0;
		System_ValueTuple_object__int__object__o SStack_1a0;
		System_Nullable_bool__o aSStack_188 [2];
		float fStack_184;
		float fStack_180;
		float fStack_17c;
		long lStack_178;
		Wardraft_Dev_GoreMaskIntegrityTest__Scan_d__27_o **ppWStack_170;
		Il2CppObject *pIStack_168;
		uint uStack_15c;
		Wardraft_Combat_Gore_GoreHit_o WStack_158;
		Wardraft_Combat_Gore_GoreHeadView_o *pWStack_150;
		UnityEngine_Transform_o *pUStack_148;
		Wardraft_Combat_Gore_GoreHeadView_o *pWStack_140;
		undefined8 uStack_138;
		System_String_o *pSStack_130;
		ulonglong uStack_128;
		Il2CppObject *pIStack_120;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		ulonglong uStack_f8;
		Il2CppObject *pIStack_f0;
		Wardraft_Dev_GoreMaskIntegrityTest__Scan_d__27_o *pWStack_e8;
		System_ValueTuple_float__float__o aSStack_e0 [2];
		System_String_o *pSStack_d0;
		System_ValueTuple_object__int__object__o SStack_c0;

		pWStack_e8 = this;
		ppWStack_170 = &pWStack_e8;
		pIStack_f0 = 0x0;
		pSStack_130 = 0x0;
		uStack_128 = 0;
		pIStack_120 = 0x0;
		pWStack_140 = 0x0;
		uStack_138 = 0;
		pWStack_150 = 0x0;
		pUStack_148 = 0x0;
		WStack_158.kind = 0;
		WStack_158.energy = 0;
		WStack_158.px = 0;
		WStack_158.py = 0;
		WStack_158.pz = 0;
		WStack_158.dx = 0;
		WStack_158.dy = 0;
		WStack_158.dz = 0;
		uStack_15c = 0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._list = 0x0;
		uStack_f8 = 0;
		SStack_110._current = 0x0;
		lStack_178 = 0;
		pIStack_168 = 0x0;
		if (this.__1__state == 1) goto LAB_02955e0c;
		bVar12 = false;
		if (this.__1__state != 0) goto LAB_029597b4;
		fVar82 = (this.at).x;
		fVar74 = (this.at).y;
		fVar80 = (this.at).z;
		this.__1__state = -1;
		(this.__8__1).at.x = fVar82;
		(this.__8__1).at.y = fVar74;
		(this.__8__1).at.z = fVar80;
		pSVar19 = func_0x02600adc(object___TypeInfo,8);
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_1d0._list =  CONCAT44(SStack_1d0._list._4_4_, Wardraft_Dev_GoreMaskIntegrityTest.DilatePx);
		pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1d0);
		pSVar19[0] = pIVar20;
		func_0x026009b8(pSVar19.m_Items,pIVar20);
		SStack_200._list =  CONCAT44(SStack_200._list._4_4_, Wardraft_Dev_GoreMaskIntegrityTest.DripPx);
		pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_200);
		pSVar19[1] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 1,pIVar20);
		SStack_c0.Item1 =  CONCAT44(SStack_c0.Item1._4_4_, Wardraft_Dev_GoreMaskIntegrityTest.Delta);
		pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_c0);
		pSVar19[2] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 2,pIVar20);
		aSStack_e0[0].Item1 = (float)Wardraft_Dev_GoreMaskIntegrityTest.MaxChangedPx;
		pIVar20 = func_0x02600b74(int_TypeInfo,aSStack_e0);
		pSVar19[3] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 3,pIVar20);
		SStack_1a0.Item1 =  CONCAT44(SStack_1a0.Item1._4_4_, Wardraft_Dev_GoreMaskIntegrityTest.EyeDelta);
		pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
		pSVar19[4] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 4,pIVar20);
		fStack_17c = (float)Wardraft_Dev_GoreMaskIntegrityTest.Size;
		pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_17c);
		pSVar19[5] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 5,pIVar20);
		fStack_180 = Wardraft_Dev_GoreMaskIntegrityTest.Dist;
		pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_180);
		pSVar19[6] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 6,pIVar20);
		fStack_184 = Wardraft_Dev_GoreMaskIntegrityTest.Fov;
		pIVar20 = func_0x02600b74(float_TypeInfo,&fStack_184);
		pSVar19[7] = pIVar20;
		func_0x026009b8(pSVar19.m_Items + 7,pIVar20);
		pSVar22 = System_String.Format("=== gore mask integrity (user update 5): gored vs unhurt, outside the gore zone (intact-piece footprint of the broken regions + {0} px + {1} px down) a pixel CHANGES at > {2}/255 in any channel; a view fails above {3} changed px or any intact eye-window pixel (the painted eyes found on the BLACK unhurt head) off by > {4}/255; outline pixels (next to the background in either render) not compared; {5} px, {6} m, {7} deg, 5 angles ===\n",pSVar19);
		pSVar23 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar23,pSVar22);
		pWStack_e8._r_5__2 = pSVar23;
		func_0x026009b8(&pWStack_e8._r_5__2,pSVar23);
		pWStack_e8._fails_5__3 = 0;
		pWStack_e8._views_5__4 = 0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar65 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		pWStack_e8._budgetWas_5__5 = pWVar65.CombineBudgetMs;
		pWVar65.CombineBudgetMs = 1e+06;
		pWStack_e8._forceWas_5__6 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
		aSStack_188[0].hasValue = false;
		aSStack_188[0].value = false;
		System_Nullable<bool>.ctor(aSStack_188,true,Method_System_Nullable<bool>__ctor__);
		pWVar11 = pWStack_e8;
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = aSStack_188[0];
		pSVar24 =  func_0x02600c80(System_Collections_Generic_List<Object>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar24, Method_System_Collections_Generic_List<Object>__ctor__);
		ppSVar70 = &(pWVar11.__8__1).made;
		*ppSVar70 = pSVar24;
		func_0x026009b8(ppSVar70,pSVar24);
		pWStack_e8._cam_5__7 = 0x0;
		func_0x026009b8(&pWStack_e8._cam_5__7,0);
		pWStack_e8._rt_5__8 = 0x0;
		func_0x026009b8(&pWStack_e8._rt_5__8,0);
		pWStack_e8._tex_5__9 = 0x0;
		func_0x026009b8(&pWStack_e8._tex_5__9,0);
		(pWStack_e8.__8__2).fbx = 0x0;
		pWStack_e8.__1__state = -3;
		func_0x026009b8(&pWStack_e8.__8__2,0);
		pUVar25 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		pUVar75 = (pWStack_e8.__8__2).fbx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Equality(pUVar75,null);
		if (!bVar12) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Equality(pUVar25,null);
			if (!bVar12) {
				ppUVar26 = &(pWStack_e8.__8__2).baseMats;
				*ppUVar26 = 0x0;
				func_0x026009b8(ppUVar26,0);
				pSVar19 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar25,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
				uVar18 = (uint)pSVar19.Length;
				if (0 < (int)uVar18) {
					uVar76 = 0;
					do {
						pUVar25 = pSVar19[(int)uVar76];
						pSVar22 = UnityEngine_Object.get_name(pUVar25);
						bVar12 = System_String.op_Equality(pSVar22,"WardraftPlayer");
						pWVar11 = pWStack_e8;
						if (bVar12) {
							pUVar27 = UnityEngine_Renderer.get_sharedMaterials(pUVar25);
							ppUVar26 = &(pWVar11.__8__2).baseMats;
							*ppUVar26 = pUVar27;
							func_0x026009b8(ppUVar26);
						}
						uVar18 = (uint)pSVar19.Length;
						uVar76 = uVar76 + 1;
					} while ((int)uVar76 < (int)uVar18);
				}
				pWVar28 = Wardraft_Combat_Gore_GoreHeadAsset.Get();
				pWStack_e8._a_5__10 = pWVar28;
				func_0x026009b8();
				pUVar29 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar29,"[MaskIntegrityCam]");
				pUVar30 =  UnityEngine_GameObject.AddComponent<object>(pUVar29, Method_UnityEngine_GameObject_AddComponent<Camera>__);
				pWStack_e8._cam_5__7 = pUVar30;
				func_0x026009b8();
				pSVar24 = (pWStack_e8.__8__1).made;
				pUVar25 =  UnityEngine_Component.get_gameObject(pWStack_e8._cam_5__7);
				pMVar54 = Method_System_Collections_Generic_List<Object>_Add__;
				pUVar55 = pSVar24._items;
				pSVar24._version = pSVar24._version + 1;
				uVar18 = pSVar24._size;
				if (uVar18 < (uint)pUVar55.Length) {
					pSVar24._size = uVar18 + 1;
					pUVar55[(int)uVar18] = pUVar25;
					func_0x026009b8();
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar24,pUVar25, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
				}
				UnityEngine_Behaviour.set_enabled(pWStack_e8._cam_5__7,false);
				UnityEngine_Camera.set_clearFlags(pWStack_e8._cam_5__7,2);
				value_00.b = 1.0;
				value_00.a = 1.0;
				value_00.r = 1.0;
				value_00.g = 0.0;
				UnityEngine_Camera.set_backgroundColor(pWStack_e8._cam_5__7,value_00);
				UnityEngine_Camera.set_nearClipPlane(pWStack_e8._cam_5__7,0.02);
				UnityEngine_Camera.set_farClipPlane(pWStack_e8._cam_5__7,3.0);
				pUVar30 = pWStack_e8._cam_5__7;
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Camera.set_fieldOfView(pUVar30,Wardraft_Dev_GoreMaskIntegrityTest.Fov);
				UnityEngine_Camera.set_allowMSAA(pWStack_e8._cam_5__7,false);
				UnityEngine_Camera.set_allowHDR(pWStack_e8._cam_5__7,false);
				iVar17 = Wardraft_Dev_GoreMaskIntegrityTest.Size;
				__this_00 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(__this_00,iVar17,iVar17,0x18);
				UnityEngine_RenderTexture.set_antiAliasing(__this_00,1);
				pWStack_e8._rt_5__8 = __this_00;
				func_0x026009b8(&pWStack_e8._rt_5__8,__this_00);
				UnityEngine_Camera.set_targetTexture(pWStack_e8._cam_5__7,pWStack_e8._rt_5__8);
				iVar17 = Wardraft_Dev_GoreMaskIntegrityTest.Size;
				__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
				UnityEngine_Texture2D.ctor(__this_01,iVar17,iVar17,3,false);
				pWStack_e8._tex_5__9 = __this_01;
				func_0x026009b8(&pWStack_e8._tex_5__9,__this_01);
				shader = UnityEngine_Shader.Find("Unlit/Color");
				pUVar31 = func_0x02600c80(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar31,shader);
				value_01.b = 1.0;
				value_01.a = 1.0;
				value_01.r = 1.0;
				value_01.g = 1.0;
				UnityEngine_Material.set_color(pUVar31,value_01);
				pWStack_e8._flat_5__11 = pUVar31;
				func_0x026009b8(&pWStack_e8._flat_5__11,pUVar31);
				pMVar54 = Method_System_Collections_Generic_List<Object>_Add__;
				pSVar24 = (pWStack_e8.__8__1).made;
				pUVar25 = pWStack_e8._flat_5__11;
				pUVar55 = pSVar24._items;
				pSVar24._version = pSVar24._version + 1;
				uVar18 = pSVar24._size;
				if (uVar18 < (uint)pUVar55.Length) {
					pSVar24._size = uVar18 + 1;
					pUVar55[(int)uVar18] = pUVar25;
					func_0x026009b8(pUVar55.m_Items + (int)uVar18);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar24,pUVar25, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
				}
				pSVar32 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_int,_string>>_TypeInfo);
				System_Collections_Generic_List<ValueTuple<object,_int,_object>>.ctor(pSVar32,  Method_System_Collections_Generic_List<ValueTuple<string,_int,_string>>__ctor__);
				SStack_c0.Item2 = 0;
				SStack_c0._12_4_ = 0;
				SStack_c0.Item1 = 0x0;
				SStack_c0.Item3 = 0x0;
				System_ValueTuple<object,_int,_object>.ctor(&SStack_c0,"BLACK",0,0x0, Method_System_ValueTuple<string,_int,_string>__ctor__);
				pMVar54 = Method_System_Collections_Generic_List<ValueTuple<string,_int,_string>>_Add__;
				SStack_200._index = SStack_c0.Item2;
				SStack_200._version = SStack_c0._12_4_;
				SStack_200._list = SStack_c0.Item1;
				SStack_200._current = SStack_c0.Item3;
				pSVar56 = pSVar32._items;
				pSVar32._version = pSVar32._version + 1;
				uVar18 = pSVar32._size;
				if (uVar18 < (uint)pSVar56.Length) {
					pSVar32._size = uVar18 + 1;
					pSVar56[(int)uVar18].Item3 = SStack_c0.Item3;
					pSVar56[(int)uVar18].Item2 = SStack_c0.Item2;
					*(undefined4 *)&pSVar56[(int)uVar18].field_0xc = SStack_c0._12_4_;
					*(Il2CppObject **)(pSVar56.m_Items + (int)uVar18) = SStack_c0.Item1;
					func_0x026009b8(pSVar56.m_Items + (int)uVar18,0);
				}
				else {
					SStack_1d0._index = SStack_c0.Item2;
					SStack_1d0._version = SStack_c0._12_4_;
					SStack_1d0._list = SStack_c0.Item1;
					SStack_1d0._current = SStack_c0.Item3;
					System_Collections_Generic_List<ValueTuple<object,_int,_object>>.AddWithResize(pSVar32, &SStack_1d0, *(MethodInfo_3480568 **)(*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
				}
				pWStack_e8._variants_5__12 = pSVar32;
				func_0x026009b8(&pWStack_e8._variants_5__12,pSVar32);
				if (Wardraft_Dev_GoreMaskIntegrityTest.BlackOnly == false) {
					if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar49 = Wardraft_Cosmetics_PlayerColors.Indices(true);
					pSVar62 = pSVar49.klass;
					uVar6._0_1_ = (pSVar62._2).rank;
					uVar6._1_1_ = (pSVar62._2).minimumAlignment;
					uVar77 = (ulong)uVar6;
					if (uVar77 != 0) {
						piVar69 = &((pSVar62._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar69 + -2)).interfaceType == System_Collections_Generic_IEnumerable<int>_TypeInfo) {
								pVVar50 = pSVar62.vtable + *piVar69;
								goto LAB_02958450;
							}
							uVar77 = uVar77 - 1;
							piVar69 = piVar69 + 4;
						} while (uVar77 != 0);
					}
					pVVar50 = (VirtualInvokeData *) func_0x025e35b8(pSVar49,System_Collections_Generic_IEnumerable<int>_TypeInfo,0);
		LAB_02958450:
					plVar51 = (long *)(*pVVar50.methodPtr)(pSVar49,pVVar50.method);
					do {
						lVar21 = *plVar51;
						uVar77 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar77 != 0) {
							piVar69 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar69 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar52 = (undefined8 *)(lVar21 + (long)*piVar69 * 0x10 + 0x138);
									goto LAB_029584c4;
								}
								uVar77 = uVar77 - 1;
								piVar69 = piVar69 + 4;
							} while (uVar77 != 0);
						}
						puVar52 = (undefined8 *)func_0x025e35b8(plVar51,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029584c4:
						uVar77 = (*(code *)*puVar52)(plVar51,puVar52[1]);
						if ((uVar77 & 1) == 0) {
							if (plVar51 == (long *)0x0) goto LAB_02958690;
							lVar21 = *plVar51;
							uVar77 = (ulong)*(ushort *)(lVar21 + 0x12e);
							if (uVar77 == 0) goto LAB_02958668;
							piVar69 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							goto LAB_02958650;
						}
						lVar21 = *plVar51;
						uVar77 = (ulong)*(ushort *)(lVar21 + 0x12e);
						if (uVar77 != 0) {
							piVar69 = (int *)(*(long *)(lVar21 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_int__c **)(piVar69 + -2) == System_Collections_Generic_IEnumerator<int>_TypeInfo) {
									puVar52 = (undefined8 *)(lVar21 + (long)*piVar69 * 0x10 + 0x138);
									goto LAB_02958520;
								}
								uVar77 = uVar77 - 1;
								piVar69 = piVar69 + 4;
							} while (uVar77 != 0);
						}
						puVar52 = (undefined8 *) func_0x025e35b8(plVar51,System_Collections_Generic_IEnumerator<int>_TypeInfo,0);
		LAB_02958520:
						uVar18 = (*(code *)*puVar52)(plVar51,puVar52[1]);
						if (uVar18 != 0) {
							pSVar32 = pWStack_e8._variants_5__12;
							if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar63 = Wardraft_Cosmetics_PlayerColors.Names;
							SStack_1d0._list = 0x0;
							SStack_1d0._index = 0;
							SStack_1d0._version = 0;
							SStack_1d0._current = 0x0;
							System_ValueTuple<object,_int,_object>.ctor(&SStack_1d0, pSVar63[(int)uVar18],uVar18,0x0, Method_System_ValueTuple<string,_int,_string>__ctor__);
							pMVar54 = Method_System_Collections_Generic_List<ValueTuple<string,_int,_string>>_Add__;
							aSStack_e0[1].Item1 = (float)SStack_1d0._index;
							aSStack_e0[1].Item2 = (float)SStack_1d0._version;
							aSStack_e0[0] = (System_ValueTuple_float__float__o)SStack_1d0._list;
							pSStack_d0 = SStack_1d0._current;
							pSVar56 = pSVar32._items;
							pSVar32._version = pSVar32._version + 1;
							uVar18 = pSVar32._size;
							if (uVar18 < (uint)pSVar56.Length) {
								pSVar32._size = uVar18 + 1;
								pSVar56[(int)uVar18].Item3 = SStack_1d0._current;
								pSVar56[(int)uVar18].Item2 = SStack_1d0._index;
								*(int *)&pSVar56[(int)uVar18].field_0xc = SStack_1d0._version;
								*(System_Collections_Generic_List_T__o **)(pSVar56.m_Items + (int)uVar18) = SStack_1d0._list;
								func_0x026009b8(pSVar56.m_Items + (int)uVar18,0);
							}
							else {
								SStack_c0.Item2 = SStack_1d0._index;
								SStack_c0._12_4_ = SStack_1d0._version;
								SStack_c0.Item1 = SStack_1d0._list;
								SStack_c0.Item3 = SStack_1d0._current;
								System_Collections_Generic_List<ValueTuple<object,_int,_object>>.AddWithResize(pSVar32,&SStack_c0, *(MethodInfo_3480568 **) (*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
							}
						}
					} while( true );
				}
				goto LAB_02955c8c;
			}
		}
		System_Text_StringBuilder.AppendLine(pWStack_e8._r_5__2,"  FAIL  the player model (editor only)");
		pWStack_e8._fails_5__3 = pWStack_e8._fails_5__3 + 1;
		Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27.<>m__Finally1(pWStack_e8,method_00);
		goto LAB_029597b0;
		code_r0x02955f24:
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = Wardraft_Combat_Gore_HeadGore.Decapitated((ulonglong)mask);
		if (bVar12) goto LAB_02955eec;
		LAB_02955f4c:
		pIVar20 = System_Activator.CreateInstance(pWStack_e8._variantT_5__14);
		pSVar36 = System_Type.GetField(pWStack_e8._variantT_5__14,"name");
		System_Reflection_FieldInfo.SetValue(pSVar36,pIVar20,pSStack_130);
		pSVar36 = System_Type.GetField(pWStack_e8._variantT_5__14,"mask");
		SStack_1d0._list = CONCAT44(SStack_1d0._list._4_4_,(float)uStack_128);
		pIVar37 = func_0x02600b74(int_TypeInfo,&SStack_1d0);
		System_Reflection_FieldInfo.SetValue(pSVar36,pIVar20,pIVar37);
		pSVar36 = System_Type.GetField(pWStack_e8._variantT_5__14,"hat");
		System_Reflection_FieldInfo.SetValue(pSVar36,pIVar20,pIStack_120);
		pWVar11 = pWStack_e8;
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar25 =  Wardraft_Dev_GoreMaskIntegrityTest.<Scan>g__Spawn_27_0(&uStack_138,&pWStack_140,&pWVar11.__8__1,&pWVar11.__8__2,&pSStack_130);
		if (iVar17 != 0) {
			Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(pWStack_140,iVar17,false);
		}
		pWVar10 = pWStack_140;
		if ((uVar18 & 1) == 0) {
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_140,(ulonglong)mask,true);
		}
		else {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar58 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			fVar86 = (pWVar58.Center).x;
			fVar85 = (pWVar58.Center).y;
			fVar91 = (pWVar58.Center).z;
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar90 = (pUVar59.rightVector).x;
			fVar88 = (pUVar59.rightVector).y;
			fVar87 = (pUVar59.rightVector).z;
			if (cRam0000000005e091e5 == '\0') {
				func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
				cRam0000000005e091e5 = '\x01';
				pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			}
			UVar92.x = fVar86 + fVar90 * 0.1;
			UVar92.y = fVar85 + fVar88 * 0.1;
			UVar92.z = fVar91 + fVar87 * 0.1;
			WStack_158 = Wardraft_Combat_Gore_GoreHit.Make(2,40.0,UVar92,pUVar59.leftVector);
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWVar10,(ulonglong)mask,&WStack_158,true);
		}
		if (pIStack_120 != null) {
			pSVar34 = pWStack_e8._wear_5__13;
			pSVar19 = func_0x02600adc(object___TypeInfo,4);
			if ((pUVar25 != null) && (lVar21 = func_0x02600b70(pUVar25,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[0] = pUVar25;
			func_0x026009b8();
			pWVar10 = pWStack_140;
			pSVar19[1] = pWVar10;
			func_0x026009b8(pSVar19.m_Items + 1,pWVar10);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[2] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 2,pIVar20);
			SStack_1d0._list = mask;
			pIVar37 = func_0x02600b74(ulong_TypeInfo,&SStack_1d0);
			if ((pIVar37 != null) && (lVar21 = func_0x02600b70(pIVar37,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[3] = pIVar37;
			func_0x026009b8(pSVar19.m_Items + 3,pIVar37);
			System_Reflection_MethodBase.Invoke(pSVar34,0x0,pSVar19);
		}
		pWVar11 = pWStack_e8;
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar75 =  Wardraft_Dev_GoreMaskIntegrityTest.<Scan>g__Spawn_27_0(&pUStack_148,&pWStack_150,&pWVar11.__8__1,&pWVar11.__8__2,&pSStack_130);
		Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_150,0,true);
		if (pIStack_120 != null) {
			pSVar34 = pWStack_e8._wear_5__13;
			pSVar19 = func_0x02600adc(object___TypeInfo,4);
			if ((pUVar75 != null) && (lVar21 = func_0x02600b70(pUVar75,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[0] = pUVar75;
			func_0x026009b8();
			pWVar10 = pWStack_140;
			pSVar19[1] = pWVar10;
			func_0x026009b8(pSVar19.m_Items + 1,pWVar10);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[2] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 2,pIVar20);
			SStack_1d0._list = mask;
			pIVar20 = func_0x02600b74(ulong_TypeInfo,&SStack_1d0);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[3] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 3,pIVar20);
			System_Reflection_MethodBase.Invoke(pSVar34,0x0,pSVar19);
		}
		obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(obj,"[Zone]");
		pMVar54 = Method_System_Collections_Generic_List<Object>_Add__;
		pSVar24 = (pWStack_e8.__8__1).made;
		pUVar55 = pSVar24._items;
		pSVar24._version = pSVar24._version + 1;
		uVar76 = pSVar24._size;
		if (uVar76 < (uint)pUVar55.Length) {
			pSVar24._size = uVar76 + 1;
			pUVar55[(int)uVar76] = obj;
			func_0x026009b8(pUVar55.m_Items + (int)uVar76,obj);
		}
		else {
			System_Collections_Generic_List<object>.AddWithResize(pSVar24,obj, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
		}
		pUVar38 = UnityEngine_GameObject.get_transform(obj);
		pIVar20 = 0x0;
		UnityEngine_Transform.SetParent(pUVar38,pUStack_148,false);
		pWVar28 = pWStack_e8._a_5__10;
		if (iVar17 == 0) {
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar15 = Wardraft_Combat_Gore_GoreHeadView.BlastSide(pWVar28,(ulonglong)mask);
			if (iVar15 == 0) {
				pUVar39 = 0x0;
			}
			else {
				pUVar39 = Wardraft_Combat_Gore_GoreHeadAsset.HalfFacePieces(pWStack_e8._a_5__10,iVar15);
			}
		}
		else {
			pUVar39 = Wardraft_Combat_Gore_GoreHeadAsset.HalfFacePieces(pWVar28,iVar17);
		}
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = Wardraft_Combat_Gore_HeadGore.Decapitated((ulonglong)mask);
		if (!bVar12) {
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = Wardraft_Combat_Gore_HeadGore.Obliterated((ulonglong)mask);
			if (!bVar12) {
				if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = Wardraft_Combat_Gore_GoreHeadView.IsPopped((ulonglong)mask);
				goto LAB_029565ec;
			}
		}
		bVar12 = true;
		LAB_029565ec:
		uStack_15c = 0;
		do {
			uVar76 = uStack_15c;
			if (bVar12 == false) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar13 = Wardraft_Combat_Gore_HeadGore.StateOf((ulonglong)mask,uVar76);
				if (bVar13 != 0) goto LAB_02956628;
				if (pUVar39 != null) {
					pUVar72 = pUVar39[(int)uStack_15c];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar14 = UnityEngine_Object.op_Inequality(pUVar72,null);
					if (bVar14) goto LAB_02956628;
				}
			}
			else {
		LAB_02956628:
				pUVar57 = pWStack_e8._a_5__10.intact;
				pUVar72 = pUVar57[(int)uStack_15c];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar14 = UnityEngine_Object.op_Equality(pUVar72,null);
				if (!bVar14) {
					pSVar40 = System_Int32.ToString((int)&uStack_15c);
					pSVar40 = System_String.Concat("z",pSVar40);
					pUVar29 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar29,pSVar40);
					UnityEngine_GameObject.set_layer(pUVar29,0x1f);
					pUVar38 = UnityEngine_GameObject.get_transform(pUVar29);
					pUVar41 = UnityEngine_GameObject.get_transform(obj);
					pIVar20 = 0x0;
					UnityEngine_Transform.SetParent(pUVar38,pUVar41,false);
					pUVar42 =  UnityEngine_GameObject.AddComponent<object>(pUVar29, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					pUVar57 = pWStack_e8._a_5__10.intact;
					UnityEngine_MeshFilter.set_sharedMesh(pUVar42,pUVar57[(int)uStack_15c]);
					pUVar43 =  UnityEngine_GameObject.AddComponent<object>(pUVar29, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
					pUVar27 = func_0x02600adc(UnityEngine_Material___TypeInfo,4);
					pUVar31 = pWStack_e8._flat_5__11;
					pUVar27[0] = pUVar31;
					func_0x026009b8(pUVar27.m_Items,pUVar31);
					pUVar31 = pWStack_e8._flat_5__11;
					pUVar27[1] = pUVar31;
					func_0x026009b8(pUVar27.m_Items + 1,pUVar31);
					pUVar31 = pWStack_e8._flat_5__11;
					pUVar27[2] = pUVar31;
					func_0x026009b8(pUVar27.m_Items + 2,pUVar31);
					pUVar31 = pWStack_e8._flat_5__11;
					pUVar27[3] = pUVar31;
					func_0x026009b8(pUVar27.m_Items + 3,pUVar31);
					UnityEngine_Renderer.set_sharedMaterials(pUVar43,pUVar27);
				}
			}
			uStack_15c = uStack_15c + 1;
		} while ((int)uStack_15c < 0x12);
		if (bVar12 != false) {
			pUVar29 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar29,"zneck");
			UnityEngine_GameObject.set_layer(pUVar29,0x1f);
			pUVar38 = UnityEngine_GameObject.get_transform(pUVar29);
			pUVar41 = UnityEngine_GameObject.get_transform(obj);
			pIVar20 = 0x0;
			UnityEngine_Transform.SetParent(pUVar38,pUVar41,false);
			pUVar42 =  UnityEngine_GameObject.AddComponent<object>(pUVar29, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
			UnityEngine_MeshFilter.set_sharedMesh(pUVar42,pWStack_e8._a_5__10.stumpBody);
			pUVar43 =  UnityEngine_GameObject.AddComponent<object>(pUVar29, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
			pUVar27 = func_0x02600adc(UnityEngine_Material___TypeInfo,4);
			pUVar31 = pWStack_e8._flat_5__11;
			if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((pUVar27.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pUVar27[0] = pUVar31;
			func_0x026009b8(pUVar27.m_Items,pUVar31);
			pUVar31 = pWStack_e8._flat_5__11;
			if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((pUVar27.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pUVar27[1] = pUVar31;
			func_0x026009b8(pUVar27.m_Items + 1,pUVar31);
			pUVar31 = pWStack_e8._flat_5__11;
			if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((pUVar27.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pUVar27[2] = pUVar31;
			func_0x026009b8(pUVar27.m_Items + 2,pUVar31);
			pUVar31 = pWStack_e8._flat_5__11;
			if ((pUVar31 != null) && (lVar21 = func_0x02600b70(pUVar31,(((pUVar27.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pUVar27[3] = pUVar31;
			func_0x026009b8(pUVar27.m_Items + 3,pUVar31);
			UnityEngine_Renderer.set_sharedMaterials(pUVar43,pUVar27);
		}
		pUVar38 = pUStack_148;
		if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar58 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
		UVar92 = UnityEngine_Transform.TransformPoint(pUVar38,(pWVar58.Center).x,(pWVar58.Center).y,(pWVar58.Center).z);
		pUVar38 = pUStack_148;
		pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
		uVar89 = 0;
		UVar93 = UnityEngine_Transform.TransformDirection(pUVar38,(pUVar59.backVector).x,(pUVar59.backVector).y, (pUVar59.backVector).z);
		fVar86 = UVar93.z;
		fStack_2bc = UVar93.x;
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar85 = SQRT(fVar86 * fVar86 + fStack_2bc * fStack_2bc + 0.0);
		if (fVar85 <= 1e-05) {
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			fStack_2bc = (pUVar59.zeroVector).x;
			fStack_2c0 = (pUVar59.zeroVector).y;
			fVar86 = (pUVar59.zeroVector).z;
		}
		else {
			fStack_2bc = fStack_2bc / fVar85;
			fStack_2c0 = 0.0 / fVar85;
			fVar86 = fVar86 / fVar85;
		}
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar66 = Wardraft_Dev_GoreMaskIntegrityTest.Views;
		if (0 < (int)pSVar66.Length) {
			uVar77 = 0;
			uVar60 = pSVar66.Length & 0xffffffff;
			do {
				fVar91 = pSVar66[uVar77].Item1;
				fVar85 = pSVar66[uVar77].Item2;
				UVar94 = UnityEngine_Quaternion.AngleAxis(fVar91,UnityEngine_Vector3.upVector);
				UVar93.y = fStack_2c0;
				UVar93.x = fStack_2bc;
				UVar93.z = fVar86;
				UVar93 = UnityEngine_Quaternion.op_Multiply(UVar94,UVar93);
				pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar87 = (pUVar59.upVector).y;
				fVar88 = (pUVar59.upVector).z;
				fVar90 = (pUVar59.upVector).x;
				axis.x = UVar93.z * fVar87 - UVar93.y * fVar88;
				axis.y = UVar93.x * fVar88 - UVar93.z * fVar90;
				axis.z = UVar93.y * fVar90 - UVar93.x * fVar87;
				UVar94 = UnityEngine_Quaternion.AngleAxis(-fVar85,axis);
				UVar93 = UnityEngine_Quaternion.op_Multiply(UVar94,UVar93);
				pUVar38 = UnityEngine_Component.get_transform(pWStack_e8._cam_5__7);
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar87 = Wardraft_Dev_GoreMaskIntegrityTest.Dist;
				value.z = UVar92.z + UVar93.z * fVar87;
				value.y = UVar92.y + UVar93.y * fVar87;
				value.x = UVar92.x + UVar93.x * fVar87;
				UnityEngine_Transform.set_position(pUVar38,value);
				pUVar38 = UnityEngine_Component.get_transform(pWStack_e8._cam_5__7);
				UnityEngine_Transform.LookAt(pUVar38,UVar92);
				UnityEngine_Camera.set_cullingMask(pWStack_e8._cam_5__7,-0x80000000);
				UnityEngine_Camera.set_backgroundColor(pWStack_e8._cam_5__7,(UnityEngine_Color_o)(ZEXT816(0x3f80000000000000) << 0x40));
				UnityEngine_GameObject.SetActive(pUVar75,true);
				pUVar44 = Wardraft_Dev_GoreMaskIntegrityTest.Grab(pWStack_e8._cam_5__7,pWStack_e8._rt_5__8,pWStack_e8._tex_5__9, pIVar20);
				UnityEngine_Camera.set_cullingMask(pWStack_e8._cam_5__7,0x7fffffff);
				value_02.b = 1.0;
				value_02.a = 1.0;
				value_02.r = 1.0;
				value_02.g = 0.0;
				UnityEngine_Camera.set_backgroundColor(pWStack_e8._cam_5__7,value_02);
				UnityEngine_GameObject.SetActive(pUVar25,false);
				UnityEngine_GameObject.SetActive(pUVar75,true);
				px = Wardraft_Dev_GoreMaskIntegrityTest.Grab(pWStack_e8._cam_5__7,pWStack_e8._rt_5__8,pWStack_e8._tex_5__9, pIVar20);
				UnityEngine_GameObject.SetActive(pUVar75,false);
				UnityEngine_GameObject.SetActive(pUVar25,true);
				px_00 = Wardraft_Dev_GoreMaskIntegrityTest.Grab(pWStack_e8._cam_5__7,pWStack_e8._rt_5__8,pWStack_e8._tex_5__9, pIVar20);
				pUVar72 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_140);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
				if (bVar12) {
					pUVar45 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_140);
					pUVar29 = UnityEngine_Component.get_gameObject(pUVar45);
					UnityEngine_GameObject.SetActive(pUVar29,true);
				}
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
				}
				pSVar40 = Wardraft_Dev_GoreMaskIntegrityTest.DebugDir;
				if ((pSVar40 != null) && (pWStack_e8._views_5__4 == 0)) {
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
						pSVar40 = Wardraft_Dev_GoreMaskIntegrityTest.DebugDir;
					}
					pMVar54 = 0x0;
					pSVar40 = System_String.Concat(pSVar40,"dbg_zone.png");
					Wardraft_Dev_GoreMaskIntegrityTest.Save(pSVar40,pUVar44,pMVar54);
					pMVar54 = 0x0;
					pSVar40 = System_String.Concat(Wardraft_Dev_GoreMaskIntegrityTest.DebugDir, "dbg_unhurt.png");
					Wardraft_Dev_GoreMaskIntegrityTest.Save(pSVar40,px,pMVar54);
					pMVar54 = 0x0;
					pSVar40 = System_String.Concat(Wardraft_Dev_GoreMaskIntegrityTest.DebugDir, "dbg_gore.png");
					Wardraft_Dev_GoreMaskIntegrityTest.Save(pSVar40,px_00,pMVar54);
				}
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
				}
				iVar15 = Wardraft_Dev_GoreMaskIntegrityTest.Size;
				uVar76 = iVar15 * iVar15;
				lVar21 = func_0x02600adc(bool___TypeInfo,uVar76);
				if (0 < (int)uVar76) {
					uVar60 = 0;
					pUVar67 = pUVar44.m_Items;
					do {
						if (0x80 < (byte)pUVar67.rgba) {
							*(undefined1 *)(lVar21 + 0x20 + uVar60) = 1;
						}
						uVar60 = uVar60 + 1;
						pUVar67 = &pUVar67.r;
					} while (uVar76 != uVar60);
				}
				lVar46 = func_0x02600adc(bool___TypeInfo,uVar76);
				if (0 < (int)uVar76) {
					uVar60 = 0;
					iVar16 = iVar15 + -1;
					do {
						if (*(char *)(lVar21 + uVar60 + 0x20) != '\0') {
							if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
							}
							iVar81 = 0;
							if (iVar15 != 0) {
								iVar81 = (int)uVar60 / iVar15;
							}
							iVar8 = (int)uVar60 - iVar81 * iVar15;
							uVar84 = (iVar81 - Wardraft_Dev_GoreMaskIntegrityTest.DilatePx) - Wardraft_Dev_GoreMaskIntegrityTest.DripPx;
							uVar84 = uVar84 & ((int)uVar84 >> 0x1f ^ 0xffffffffU);
							iVar83 = iVar15 * uVar84;
							pWVar35 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
							while( true ) {
								if ((pWVar35._2).cctor_finished == 0) {
									func_0x02600b6c(pWVar35);
									pWVar35 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
								}
								iVar64 = pWVar35.static_fields.DilatePx;
								iVar1 = iVar16;
								if (iVar64 + iVar81 <= iVar16) {
									iVar1 = iVar64 + iVar81;
								}
								if (iVar1 < (int)uVar84) break;
								if ((pWVar35._2).cctor_finished == 0) {
									func_0x02600b6c(pWVar35);
									iVar64 = Wardraft_Dev_GoreMaskIntegrityTest.DilatePx;
									pWVar35 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
								}
								uVar78 = iVar8 - iVar64;
								uVar78 = uVar78 & ((int)uVar78 >> 0x1f ^ 0xffffffffU);
								while( true ) {
									if ((pWVar35._2).cctor_finished == 0) {
										func_0x02600b6c(pWVar35);
										pWVar35 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
									}
									iVar1 = pWVar35.static_fields.DilatePx + iVar8;
									iVar64 = iVar16;
									if (iVar1 <= iVar16) {
										iVar64 = iVar1;
									}
									if (iVar64 < (int)uVar78) break;
									uVar2 = iVar83 + uVar78;
									uVar78 = uVar78 + 1;
									*(undefined1 *)(lVar46 + (int)uVar2 + 0x20) = 1;
								}
								uVar84 = uVar84 + 1;
								iVar83 = iVar83 + iVar15;
							}
						}
						uVar60 = uVar60 + 1;
					} while (uVar60 != uVar76);
				}
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				array = Wardraft_Dev_GoreMaskIntegrityTest.Views;
				SStack_1d0._list = 0x0;
				System_ValueTuple<float,_float>.ctor(&SStack_1d0,fVar91,fVar85, Method_System_ValueTuple<float,_float>__ctor__);
				iVar16 = System_Array.IndexOf<ValueTuple<float,_float>>(array,(System_ValueTuple_float__float__o)SStack_1d0._list,  Method_System_Array_IndexOf<ValueTuple<float,_float>>__);
				if (pWStack_e8._eyeSets_5__16 == null)
				{
					ThrowNullReferenceException();
				}
				pIVar20 =  Method_System_Collections_Generic_Dictionary<int,_bool[]>_TryGetValue__;
				bVar12 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( pWStack_e8._eyeSets_5__16,iVar16,&pIStack_168,  Method_System_Collections_Generic_Dictionary<int,_bool[]>_TryGetValue__);
				if ((!bVar12) && (bVar12 = System_String.op_Equality(pSStack_130,"BLACK"), bVar12)) {
					pIStack_168 = func_0x02600adc(bool___TypeInfo,uVar76);
					if (0 < (int)uVar76) {
						uVar60 = 0;
						pbVar68 = (byte *)((long)&px[0].rgba + 2);
						do {
							bVar13 = pbVar68[-2];
							uVar84 = (uint)uVar60;
							if ((bVar13 < 0x97) || (bVar7 = pbVar68[-1], bVar7 < 0x6a)) {
								bVar12 = false;
							}
							else {
								bVar5 = *pbVar68;
								if (bVar5 < 0x51) {
									bVar12 = false;
								}
								else if (bVar7 < bVar13) {
									if (bVar5 < bVar7) {
										if (bVar13 < 0xf1) {
											bVar12 = true;
										}
										else {
											bVar12 = bVar5 < 0xf1;
										}
									}
									else {
										bVar12 = false;
									}
								}
								else {
									bVar12 = false;
								}
							}
							uVar60 = uVar60 + 1;
							pbVar68 = pbVar68 + 4;
							*(bool *)((long)&pIStack_168[2].klass + (long)(int)uVar84) = bVar12;
						} while (uVar76 != uVar60);
					}
					pIVar20 =  Method_System_Collections_Generic_Dictionary<int,_bool[]>_set_Item__;
					System_Collections_Generic_Dictionary<int,_object>.set_Item( pWStack_e8._eyeSets_5__16,iVar16,pIStack_168,  Method_System_Collections_Generic_Dictionary<int,_bool[]>_set_Item__);
				}
				if ((int)uVar76 < 1) {
					fStack_268 = 0.0;
					fStack_258 = 0.0;
				}
				else {
					uVar60 = 0;
					fStack_258 = 0.0;
					fStack_268 = 0.0;
					do {
						if (*(char *)(lVar46 + uVar60 + 0x20) == '\0') {
							iVar16 = 0;
							if (iVar15 != 0) {
								iVar16 = (int)uVar60 / iVar15;
							}
							iVar81 = iVar15 * (iVar16 + -1);
							uVar84 = 0xffffffff;
							do {
								lVar21 = 3;
								uVar78 = ~(iVar16 * iVar15) + (int)uVar60;
								do {
									if ((((int)(uVar84 + iVar16) < iVar15) && ((int)uVar78 < iVar15)) && (-1 < (int)(uVar78 | uVar84 + iVar16))) {
										uVar2 = iVar81 + uVar78;
										uVar4 = (&px[0].rgba)[(int)uVar2];
										if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (((0xf00000 < (uVar4 & 0xff0000)) && (0xf0 < (uVar4 & 0xff))) && ((uVar4 & 0xff00) < 0xe01)) goto LAB_02957818;
										uVar2 = (&px_00[0].rgba)[(int)uVar2];
										if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if (((0xf00000 < (uVar2 & 0xff0000)) && (0xf0 < (uVar2 & 0xff))) && ((uVar2 & 0xff00) < 0xe01)) goto LAB_02957818;
									}
									lVar21 = lVar21 + -1;
									uVar78 = uVar78 + 1;
								} while (lVar21 != 0);
								iVar81 = iVar81 + iVar15;
								uVar84 = uVar84 + 1;
							} while (uVar84 < 2);
							iVar16 = (&px[0].rgba)[uVar60];
							iVar81 = (&px_00[0].rgba)[uVar60];
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar78 = (uint)(byte)iVar16 - (uint)(byte)iVar81;
							uVar84 = -uVar78;
							if (-1 < (int)uVar78) {
								uVar84 = uVar78;
							}
							bVar13 = *(byte *)((long)&px[0].rgba + uVar60 * 4 + 1);
							bVar7 = *(byte *)((long)&px_00[0].rgba + uVar60 * 4 + 1);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar2 = (uint)bVar13 - (uint)bVar7;
							uVar78 = -uVar2;
							if (-1 < (int)uVar2) {
								uVar78 = uVar2;
							}
							bVar13 = *(byte *)((long)&px[0].rgba + uVar60 * 4 + 2);
							bVar7 = *(byte *)((long)&px_00[0].rgba + uVar60 * 4 + 2);
							if ((System_Math_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							uVar4 = (uint)bVar13 - (uint)bVar7;
							uVar2 = -uVar4;
							if (-1 < (int)uVar4) {
								uVar2 = uVar4;
							}
							if (uVar78 <= uVar2) {
								uVar78 = uVar2;
							}
							if ((int)uVar84 <= (int)uVar78) {
								uVar84 = uVar78;
							}
							if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar61 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
							if (pWVar61.Delta < (int)uVar84) {
								fStack_258 = (float)((int)fStack_258 + 1);
							}
							if (pIStack_168 != null) {
								if (*(char *)((long)&pIStack_168[2].klass + uVar60) != '\0') {
									if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar61 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
									}
									if (pWVar61.EyeDelta < (int)uVar84) {
										fStack_268 = (float)((int)fStack_268 + 1);
									}
								}
							}
						}
		LAB_02957818:
						uVar60 = uVar60 + 1;
					} while (uVar60 != uVar76);
				}
				pWStack_e8._views_5__4 = pWStack_e8._views_5__4 + 1;
				if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar61 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
				if ((fStack_268 != 0.0) || (pWVar61.MaxChangedPx < (int)fStack_258)) {
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar61 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
					}
					if (pWVar61.DebugDir != null) {
						pIVar37 = System_Array.Clone(px_00);
						pIVar9 = UnityEngine_Color32___TypeInfo;
						if (pIVar37 == null) {
							pUVar44 = 0x0;
						}
						else {
							pUVar44 =  func_0x02600b70(pIVar37,UnityEngine_Color32___TypeInfo);
							if (pUVar44 == null) {
								ThrowInvalidCastException(pIVar37,pIVar9);
							}
						}
						if (0 < (int)uVar76) {
							uVar60 = 0;
							pbVar68 = (byte *)((long)&pUVar44[0].rgba + 2);
							pbVar79 = (byte *)((long)&px[0].rgba + 2);
							pbVar73 = (byte *)((long)&px_00[0].rgba + 2);
							do {
								if (*(char *)(lVar46 + 0x20 + uVar60) == '\0') {
									bVar13 = pbVar79[-2];
									bVar7 = pbVar73[-2];
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar78 = (uint)bVar13 - (uint)bVar7;
									uVar84 = -uVar78;
									if (-1 < (int)uVar78) {
										uVar84 = uVar78;
									}
									bVar13 = pbVar79[-1];
									bVar7 = pbVar73[-1];
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar2 = (uint)bVar13 - (uint)bVar7;
									uVar78 = -uVar2;
									if (-1 < (int)uVar2) {
										uVar78 = uVar2;
									}
									bVar13 = *pbVar79;
									bVar7 = *pbVar73;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uVar4 = (uint)bVar13 - (uint)bVar7;
									uVar2 = -uVar4;
									if (-1 < (int)uVar4) {
										uVar2 = uVar4;
									}
									if (uVar78 <= uVar2) {
										uVar78 = uVar2;
									}
									if ((int)uVar84 <= (int)uVar78) {
										uVar84 = uVar78;
									}
									if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (Wardraft_Dev_GoreMaskIntegrityTest.Delta < (int)uVar84)
									{
										pbVar68[-2] = 0;
										pbVar68[-1] = 0xff;
										pbVar68[0] = 0;
										pbVar68[1] = 0xff;
									}
								}
								else {
									uVar84 = *pbVar68 + 0x3c;
									if (0xfe < uVar84) {
										uVar84 = 0xff;
									}
									*pbVar68 = (byte)uVar84;
								}
								uVar60 = uVar60 + 1;
								pbVar68 = pbVar68 + 4;
								pbVar79 = pbVar79 + 4;
								pbVar73 = pbVar73 + 4;
							} while (uVar76 != uVar60);
						}
						if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar40 = Wardraft_Dev_GoreMaskIntegrityTest.DebugDir;
						pSVar19 = func_0x02600adc(object___TypeInfo,4);
						pSVar19[0] = pSVar22;
						func_0x026009b8();
						pSVar47 = pSStack_130;
						pSVar19[1] = pSVar47;
						func_0x026009b8(pSVar19.m_Items + 1,pSVar47);
						SStack_1d0._list = CONCAT44(SStack_1d0._list._4_4_,fVar91);
						pIVar37 = func_0x02600b74(float_TypeInfo,&SStack_1d0);
						pSVar19[2] = pIVar37;
						func_0x026009b8(pSVar19.m_Items + 2,pIVar37);
						SStack_200._list = CONCAT44(SStack_200._list._4_4_,fVar85);
						pIVar37 = func_0x02600b74(float_TypeInfo,&SStack_200);
						pSVar19[3] = pIVar37;
						func_0x026009b8(pSVar19.m_Items + 3,pIVar37);
						pSVar47 = System_String.Format("mi_{0}_{1}_{2}_{3}.png",pSVar19);
						pMVar54 = 0x0;
						pSVar40 = System_String.Concat(pSVar40,pSVar47);
						Wardraft_Dev_GoreMaskIntegrityTest.Save(pSVar40,pUVar44,pMVar54);
					}
					fVar80 = (float)((int)fVar80 + 1);
					pSVar23 = pWStack_e8._r_5__2;
					pWStack_e8._fails_5__3 = pWStack_e8._fails_5__3 + 1;
					pSVar19 = func_0x02600adc(object___TypeInfo,6);
					pSVar19[0] = pSVar22;
					func_0x026009b8();
					pSVar40 = pSStack_130;
					pSVar19[1] = pSVar40;
					func_0x026009b8(pSVar19.m_Items + 1,pSVar40);
					SStack_1d0._list = CONCAT44(SStack_1d0._list._4_4_,fVar91);
					pIVar37 = func_0x02600b74(float_TypeInfo,&SStack_1d0);
					pSVar19[2] = pIVar37;
					func_0x026009b8(pSVar19.m_Items + 2,pIVar37);
					SStack_200._list = CONCAT44(SStack_200._list._4_4_,fVar85);
					pIVar37 = func_0x02600b74(float_TypeInfo,&SStack_200);
					pSVar19[3] = pIVar37;
					func_0x026009b8(pSVar19.m_Items + 3,pIVar37);
					SStack_1a0.Item1 = CONCAT44(SStack_1a0.Item1._4_4_,fStack_258);
					pIVar37 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
					pSVar19[4] = pIVar37;
					func_0x026009b8(pSVar19.m_Items + 4,pIVar37);
					fStack_17c = fStack_268;
					pIVar37 = func_0x02600b74(int_TypeInfo,&fStack_17c);
					pSVar19[5] = pIVar37;
					func_0x026009b8(pSVar19.m_Items + 5,pIVar37);
					pSVar40 = System_String.Format("  FAIL  {0} / {1} @ yaw {2} pitch {3}: {4} changed px outside the gore zone, {5} eye-window px off",pSVar19);
					System_Text_StringBuilder.AppendLine(pSVar23,pSVar40);
				}
				pSVar40 = pSStack_130;
				if ((int)fVar74 < (int)fStack_258) {
					SStack_1d0._list = CONCAT44(SStack_1d0._list._4_4_,fVar91);
					pIVar37 = func_0x02600b74(float_TypeInfo,&SStack_1d0);
					SStack_200._list = CONCAT44(SStack_200._list._4_4_,fVar85);
					pIVar20 = func_0x02600b74(float_TypeInfo,&SStack_200);
					pSStack_230 = System_String.Format("{0} yaw {1} pitch {2}",pSVar40,pIVar37,pIVar20);
					fVar74 = fStack_258;
				}
				uVar77 = uVar77 + 1;
				uVar76 = (uint)pSVar66.Length;
				uVar60 = (ulong)uVar76;
				if ((int)fVar82 <= (int)fStack_268) {
					fVar82 = fStack_268;
				}
			} while ((long)uVar77 < (long)(int)uVar76);
		}
		pUVar72 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_140);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
		if (bVar12) {
			pSVar24 = (pWStack_e8.__8__1).made;
			pUVar45 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_140);
			pUVar29 = UnityEngine_Component.get_gameObject(pUVar45);
			System_Collections_Generic_List<object>.Remove(pSVar24,pUVar29, Method_System_Collections_Generic_List<Object>_Remove__);
			pUVar45 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_140);
			pUVar72 =  UnityEngine_Component.get_gameObject(pUVar45);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar72);
		}
		pUVar72 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_150);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Inequality(pUVar72,null);
		if (bVar12) {
			pSVar24 = (pWStack_e8.__8__1).made;
			pUVar45 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_150);
			pUVar29 = UnityEngine_Component.get_gameObject(pUVar45);
			System_Collections_Generic_List<object>.Remove(pSVar24,pUVar29, Method_System_Collections_Generic_List<Object>_Remove__);
			pUVar45 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_150);
			pUVar72 =  UnityEngine_Component.get_gameObject(pUVar45);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar72);
		}
		pSVar24 = (pWStack_e8.__8__1).made;
		System_Collections_Generic_List<object>.Remove(pSVar24,obj, Method_System_Collections_Generic_List<Object>_Remove__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DestroyImmediate(obj);
		pSVar24 = (pWStack_e8.__8__1).made;
		System_Collections_Generic_List<object>.Remove(pSVar24,pUVar25, Method_System_Collections_Generic_List<Object>_Remove__);
		UnityEngine_Object.DestroyImmediate(pUVar25);
		pSVar24 = (pWStack_e8.__8__1).made;
		System_Collections_Generic_List<object>.Remove(pSVar24,pUVar75, Method_System_Collections_Generic_List<Object>_Remove__);
		UnityEngine_Object.DestroyImmediate(pUVar75);
		goto LAB_02955eec;
		while( true ) {
			uVar77 = uVar77 - 1;
			piVar69 = piVar69 + 4;
			if (uVar77 == 0) break;
		LAB_02958650:
			if (*(System_IDisposable_c **)(piVar69 + -2) == System_IDisposable_TypeInfo) {
				puVar52 = (undefined8 *)(lVar21 + (long)*piVar69 * 0x10 + 0x138);
				goto LAB_02958684;
			}
		}
		LAB_02958668:
		puVar52 = (undefined8 *)func_0x025e35b8(plVar51,System_IDisposable_TypeInfo,0);
		LAB_02958684:
		(*(code *)*puVar52)(plVar51,puVar52[1]);
		LAB_02958690:
		lVar21 = func_0x02600adc(string___TypeInfo,4);
		*(System_String_o **)(lVar21 + 0x20) = "Wear_SantaHat";
		func_0x026009b8();
		*(System_String_o **)(lVar21 + 0x28) = "Wear_Helmet_Black";
		func_0x026009b8();
		*(System_String_o **)(lVar21 + 0x30) = "Wear_Helmet_Green";
		func_0x026009b8();
		*(System_String_o **)(lVar21 + 0x38) = "Wear_Helmet_Tan";
		func_0x026009b8();
		if (0 < (int)*(ulong *)(lVar21 + 0x18)) {
			uVar77 = 0;
			uVar60 = *(ulong *)(lVar21 + 0x18) & 0xffffffff;
			do {
				pIVar20 = *(Il2CppObject **)(lVar21 + 0x20 + uVar77 * 8);
				pSVar32 = pWStack_e8._variants_5__12;
				SStack_1a0.Item1 = 0x0;
				SStack_1a0.Item2 = 0;
				SStack_1a0._12_4_ = 0;
				SStack_1a0.Item3 = 0x0;
				System_ValueTuple<object,_int,_object>.ctor(&SStack_1a0,pIVar20,0,pIVar20, Method_System_ValueTuple<string,_int,_string>__ctor__);
				pMVar54 = Method_System_Collections_Generic_List<ValueTuple<string,_int,_string>>_Add__;
				SStack_200._index = SStack_1a0.Item2;
				SStack_200._version = SStack_1a0._12_4_;
				SStack_200._list = SStack_1a0.Item1;
				SStack_200._current = SStack_1a0.Item3;
				pSVar56 = pSVar32._items;
				pSVar32._version = pSVar32._version + 1;
				uVar18 = pSVar32._size;
				if (uVar18 < (uint)pSVar56.Length) {
					pSVar32._size = uVar18 + 1;
					pSVar56[(int)uVar18].Item3 = SStack_1a0.Item3;
					pSVar56[(int)uVar18].Item2 = SStack_1a0.Item2;
					*(undefined4 *)&pSVar56[(int)uVar18].field_0xc = SStack_1a0._12_4_;
					*(Il2CppObject **)(pSVar56.m_Items + (int)uVar18) = SStack_1a0.Item1;
					func_0x026009b8(pSVar56.m_Items + (int)uVar18,0);
				}
				else {
					SStack_1d0._index = SStack_1a0.Item2;
					SStack_1d0._version = SStack_1a0._12_4_;
					SStack_1d0._list = SStack_1a0.Item1;
					SStack_1d0._current = SStack_1a0.Item3;
					System_Collections_Generic_List<ValueTuple<object,_int,_object>>.AddWithResize(pSVar32, &SStack_1d0, *(MethodInfo_3480568 **)(*(long *)(*(long *)(pMVar54 + 0x20) + 0xc0) + 0x70));
				}
				uVar60 = (ulong)*(uint *)(lVar21 + 0x18);
				uVar77 = uVar77 + 1;
			} while ((long)uVar77 < (long)(int)*(uint *)(lVar21 + 0x18));
		}
		LAB_02955c8c:
		handle = Wardraft_Dev_GoreSeeThroughSelfTest_var;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar33 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
		pSVar34 = System_Type.GetMethod(pSVar33,"WearHat",0x28);
		pWStack_e8._wear_5__13 = pSVar34;
		func_0x026009b8();
		pWVar11 = pWStack_e8;
		pSVar33 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Dev_GoreSeeThroughSelfTest_var);
		pSVar34 = System_Type.GetMethod(pSVar33,"MaskMaterial",0x28);
		ppSVar71 = &(pWVar11.__8__2).maskMat;
		*ppSVar71 = pSVar34;
		func_0x026009b8(ppSVar71);
		pSVar33 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Dev_GoreSeeThroughSelfTest_var);
		pSVar33 = System_Type.GetNestedType(pSVar33,"Variant");
		pWStack_e8._variantT_5__14 = pSVar33;
		func_0x026009b8();
		pSVar23 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar23);
		pWStack_e8._table_5__15 = pSVar23;
		func_0x026009b8(&pWStack_e8._table_5__15,pSVar23);
		__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_bool[]>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_02, Method_System_Collections_Generic_Dictionary<int,_bool[]>__ctor__);
		pWStack_e8._eyeSets_5__16 = __this_02;
		func_0x026009b8(&pWStack_e8._eyeSets_5__16,__this_02);
		pWVar35 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			pWVar35 = func_0x02600b6c();
		}
		__this_03 = Wardraft_Dev_GoreMaskIntegrityTest.States(pWVar35);
		System_Collections_Generic_List<GoreMaskIntegrityTest_St>.GetEnumerator(&SStack_200,__this_03,  Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_GetEnumerator__);
		SStack_1d0._index = SStack_200._index;
		SStack_1d0._version = SStack_200._version;
		SStack_1d0._list = SStack_200._list;
		uStack_1b8 = uStack_1e8;
		SStack_1d0._current = SStack_200._current;
		pIStack_1b0 = pIStack_1e0;
		*(Il2CppObject **)&(pWStack_e8.__7__wrap16)._current.half = pIStack_1e0;
		(pWStack_e8.__7__wrap16)._current.mask = uStack_1e8;
		(pWStack_e8.__7__wrap16)._current.name = SStack_200._current;
		(pWStack_e8.__7__wrap16)._index = SStack_200._index;
		(pWStack_e8.__7__wrap16)._version = SStack_200._version;
		(pWStack_e8.__7__wrap16)._list = SStack_200._list;
		func_0x026009b8(&pWStack_e8.__7__wrap16,0);
		this = pWStack_e8;
		LAB_02955e0c:
		this.__1__state = -4;
		bVar12 = System_Collections_Generic_List_Enumerator<GoreMaskIntegrityTest_St>.MoveNext(&this.__7__wrap16,  Method_System_Collections_Generic_List_Enumerator<GoreMaskIntegrityTest_St>_MoveNext__);
		pSStack_230 = "";
		if (bVar12) {
			pSVar22 = (pWStack_e8.__7__wrap16)._current.name;
			mask = (System_ValueTuple_float__float__o)(pWStack_e8.__7__wrap16)._current.mask;
			iVar17 = (pWStack_e8.__7__wrap16)._current.half;
			uVar18 = *(uint *)&(pWStack_e8.__7__wrap16)._current.stab;
			System_Collections_Generic_List<ValueTuple<object,_int,_object>>.GetEnumerator(&SStack_1d0,pWStack_e8._variants_5__12,  Method_System_Collections_Generic_List<ValueTuple<string,_int,_string>>_GetEnumerator__);
			fVar80 = 0.0;
			fVar82 = 0.0;
			fVar74 = 0.0;
			pIStack_f0 = pIStack_1b0;
			SStack_110._index = SStack_1d0._index;
			SStack_110._version = SStack_1d0._version;
			SStack_110._list = SStack_1d0._list;
			uStack_f8 = uStack_1b8;
			SStack_110._current = SStack_1d0._current;
		LAB_02955eec:
			bVar12 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_int,_object>>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_int,_string>>_MoveNext__);
			if (bVar12) {
				pIStack_120 = pIStack_f0;
				uStack_128 = uStack_f8;
				pSStack_130 = SStack_110._current;
				func_0x026009b8(&pSStack_130,0);
				if (pIStack_120 != null) goto code_r0x02955f24;
				goto LAB_02955f4c;
			}
			System_Collections_Generic_List_Enumerator<ValueTuple<object,_int,_object>>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_int,_string>>_Dispose__);
			pSVar23 = pWStack_e8._table_5__15;
			pSVar19 = func_0x02600adc(object___TypeInfo,6);
			pSVar40 = "  {0}  {1,-15} worst {2,4} changed px ({3}), worst eye-window px off {4}, failing views {5}";
			ppSVar3 = &"PASS";
			if (fVar80 != 0.0) {
				ppSVar3 = &"FAIL";
			}
			pSVar47 = *ppSVar3;
			if ((pSVar47 != null) && (lVar21 = func_0x02600b70(pSVar47,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[0] = pSVar47;
			func_0x026009b8(pSVar19.m_Items,pSVar47);
			if ((pSVar22 != null) && (lVar21 = func_0x02600b70(pSVar22,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[1] = pSVar22;
			func_0x026009b8();
			SStack_1d0._list = CONCAT44(SStack_1d0._list._4_4_,fVar74);
			pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1d0);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[2] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 2,pIVar20);
			pSVar19[3] = pSStack_230;
			func_0x026009b8();
			SStack_200._list = CONCAT44(SStack_200._list._4_4_,fVar82);
			pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_200);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[4] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 4,pIVar20);
			SStack_1a0.Item1 = CONCAT44(SStack_1a0.Item1._4_4_,fVar80);
			pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1a0);
			if ((pIVar20 != null) && (lVar21 = func_0x02600b70(pIVar20,(((pSVar19.obj).klass)._1).element_class), lVar21 == 0))
			{
				uVar53 = func_0x02600cac();
				FUN_02600b5c(uVar53,0);
			}
			pSVar19[5] = pIVar20;
			func_0x026009b8(pSVar19.m_Items + 5,pIVar20);
			pSVar22 = System_String.Format(pSVar40,pSVar19);
			System_Text_StringBuilder.AppendLine(pSVar23,pSVar22);
			pWStack_e8.__2__current = 0x0;
			func_0x026009b8(&pWStack_e8.__2__current,0);
			bVar12 = true;
			pWStack_e8.__1__state = 1;
			goto LAB_029597b4;
		}
		Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27.<>m__Finally2(pWStack_e8,method_01);
		pSVar23 = pWStack_e8._r_5__2;
		(pWStack_e8.__7__wrap16)._current.half = 0;
		(pWStack_e8.__7__wrap16)._current.stab = false;
		*(undefined3 *)&(pWStack_e8.__7__wrap16)._current.field_0x15 = 0;
		(pWStack_e8.__7__wrap16)._current.mask = 0;
		(pWStack_e8.__7__wrap16)._current.name = 0x0;
		(pWStack_e8.__7__wrap16)._index = 0;
		(pWStack_e8.__7__wrap16)._version = 0;
		(pWStack_e8.__7__wrap16)._list = 0x0;
		pSVar22 =  (*(pSVar23.klass.vtable)._3_ToString.methodPtr) (pSVar23,(pSVar23.klass.vtable)._3_ToString.method);
		iVar17 = System_String.IndexOf(pSVar22,10);
		pSVar48 = pWStack_e8._table_5__15;
		pSVar22 =  (*(pSVar48.klass.vtable)._3_ToString.methodPtr) (pSVar48,(pSVar48.klass.vtable)._3_ToString.method);
		System_Text_StringBuilder.Insert(pSVar23,iVar17 + 1,pSVar22);
		pSVar23 = pWStack_e8._r_5__2;
		SStack_1d0._list =  CONCAT44(SStack_1d0._list._4_4_,pWStack_e8._views_5__4);
		pIVar20 = func_0x02600b74(int_TypeInfo,&SStack_1d0);
		SStack_200._list =  CONCAT44(SStack_200._list._4_4_,pWStack_e8._variants_5__12._size);
		pIVar37 = func_0x02600b74(int_TypeInfo,&SStack_200);
		pSVar22 = System_String.Format("  ({0} gored / unhurt view pairs, {1} mask / hat variants)",pIVar20,pIVar37);
		System_Text_StringBuilder.AppendLine(pSVar23,pSVar22);
		pWStack_e8._a_5__10 = 0x0;
		(pWStack_e8.__8__2).fbx = 0x0;
		(pWStack_e8.__8__2).baseMats = 0x0;
		(pWStack_e8.__8__2).maskMat = 0x0;
		func_0x026009b8(&pWStack_e8._a_5__10,0);
		pWStack_e8._flat_5__11 = 0x0;
		func_0x026009b8(&pWStack_e8._flat_5__11,0);
		pWStack_e8._variants_5__12 = 0x0;
		func_0x026009b8(&pWStack_e8._variants_5__12,0);
		pWStack_e8._wear_5__13 = 0x0;
		func_0x026009b8(&pWStack_e8._wear_5__13,0);
		pWStack_e8._variantT_5__14 = 0x0;
		func_0x026009b8(&pWStack_e8._variantT_5__14,0);
		pWStack_e8._table_5__15 = 0x0;
		func_0x026009b8(&pWStack_e8._table_5__15,0);
		pWStack_e8._eyeSets_5__16 = 0x0;
		func_0x026009b8(&pWStack_e8._eyeSets_5__16,0);
		Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27.<>m__Finally1(pWStack_e8,method_02);
		LAB_029597b0:
		bVar12 = false;
		LAB_029597b4:
		lVar21 = lStack_178;
		if (lStack_178 == 0) {
			return bVar12;
		}
		func_0x02291638(&ppWStack_170);
		FUN_025c48c0(lVar21);
	}

	private void <>m__Finally1()
	{
		int iVar1;
		bool bVar2;
		System_Collections_Generic_List_Object__o *__this_00;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_GoreMaskIntegrityTest_c *pWVar5;
		MethodInfo *extraout_x1;
		UnityEngine_RenderTexture_o *pUVar6;
		UnityEngine_Texture2D_o *pUVar7;
		System_Text_StringBuilder_o *pSVar8;
		float fVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;

		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		this.__1__state = -1;
		fVar9 = this._budgetWas_5__5;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
		}
		Wardraft_Combat_Gore_GoreHeadView.CombineBudgetMs = fVar9;
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = this._forceWas_5__6;
		__this_00 = (this.__8__1).made;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_98,__this_00, Method_System_Collections_Generic_List<Object>_GetEnumerator__);
			SStack_80._list =  CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
			SStack_80._index = SStack_98._index;
			SStack_80._version = SStack_98._version;
			SStack_80._current = SStack_98._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Object>_MoveNext__), pIVar3 = SStack_80._current, bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
				if (bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(pIVar3);
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<Object>_Dispose__);
			pUVar6 = this._rt_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				if (this._rt_5__8 == null) goto LAB_02959d7c;
				UnityEngine_RenderTexture.Release(this._rt_5__8);
				pUVar6 = this._rt_5__8;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar6);
			}
			pUVar7 = this._tex_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
			if (bVar2) {
				pUVar7 = this._tex_5__9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar7);
			}
			pSVar8 = this._r_5__2;
			pSVar4 = "ALL PASSED";
			if (this._fails_5__3 != 0) {
				SStack_98._list._0_4_ = this._fails_5__3;
				pIVar3 = func_0x02600b74(int_TypeInfo,&SStack_98);
				pSVar4 = System_String.Format("{0} FAILED",pIVar3);
			}
			if (pSVar8 != null) {
				System_Text_StringBuilder.AppendLine(pSVar8,pSVar4);
				pSVar8 = this._r_5__2;
				if (pSVar8 != null) {
					pSVar4 =  (*(pSVar8.klass.vtable)._3_ToString.methodPtr) (pSVar8,(pSVar8.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
					}
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_GoreMaskIntegrityTest._LastReport_k__BackingField = pSVar4;
					func_0x026009b8(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields,pSVar4);
					iVar1 = this._fails_5__3;
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					Wardraft_Dev_GoreMaskIntegrityTest._Failures_k__BackingField = iVar1;
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					}
					pSVar4 = pWVar5.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar4);
					return;
				}
			}
		}
		LAB_02959d7c:
		ThrowNullReferenceException();
	}

	private void <>m__Finally2()
	{
		this.__1__state = -3;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27_System_Collections_IEnumerator_Reset__);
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
private sealed class GoreMaskIntegrityTest.<Test>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 971
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private IEnumerator <e>5__2; // 0x20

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
		int iVar1;
		ushort uVar2;
		bool bVar3;
		Il2CppObject *__this_00;
		Wardraft_Dev_GoreMaskIntegrityTest_c *pWVar4;
		System_Collections_IEnumerator_o *pSVar5;
		VirtualInvokeData *pVVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		UnityEngine_Vector3_StaticFields *pUVar7;
		System_Collections_IEnumerator_c *pSVar8;
		ulong uVar9;
		int *piVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o at;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 == 0) {
					this.__1__state = -1;
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_00;
					}
					if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method = extraout_x1_02;
					}
					pWVar4 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					Wardraft_Dev_GoreMaskIntegrityTest._Running_k__BackingField = true;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
					}
					pWVar4.static_fields._Failures_k__BackingField = 0;
					__this_00 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(__this_00,0.5);
					this.__2__current = __this_00;
					func_0x026009b8(&this.__2__current,__this_00);
					this.__1__state = 1;
					return true;
				}
				return false;
			}
			this.__1__state = -1;
			pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar11 = (pUVar7.upVector).x;
			fVar12 = (pUVar7.upVector).y;
			fVar13 = (pUVar7.upVector).z;
			pWVar4 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo;
			if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			at.y = fVar12 * 450.0;
			at.x = fVar11 * 450.0;
			at.z = fVar13 * 450.0;
			pSVar5 = Wardraft_Dev_GoreMaskIntegrityTest.Scan(at,pWVar4);
			this._e_5__2 = pSVar5;
			func_0x026009b8();
		}
		pSVar5 = this._e_5__2;
		pSVar8 = pSVar5.klass;
		uVar2._0_1_ = (pSVar8._2).rank;
		uVar2._1_1_ = (pSVar8._2).minimumAlignment;
		uVar9 = (ulong)uVar2;
		if (uVar9 != 0) {
			piVar10 = &((pSVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar6 = pSVar8.vtable + *piVar10;
					goto LAB_0295a070;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0295a070:
		uVar9 = (*pVVar6.methodPtr)(pSVar5,pVVar6.method);
		if ((uVar9 & 1) == 0) {
			if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo);
			}
			bVar3 = false;
			Wardraft_Dev_GoreMaskIntegrityTest._Running_k__BackingField = false;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			bVar3 = true;
		}
		return bVar3;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreMaskIntegrityTest_<Test>d__22_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GoreMaskIntegrityTest : MonoBehaviour // TypeDefIndex: 972
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	public static int Size; // 0x10
	public static int DilatePx; // 0x14
	public static int DripPx; // 0x18
	public static int Delta; // 0x1C
	public static int MaxChangedPx; // 0x20
	public static int EyeDelta; // 0x24
	public static float Dist; // 0x28
	public static float Fov; // 0x2C
	public static bool BlackOnly; // 0x30
	[TupleElementNames(new[] { "yaw", "pitch" })]
	private static readonly ValueTuple<float, float>[] Views; // 0x38
	public static string DebugDir; // 0x40

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreMaskIntegrityTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GoreMaskIntegrityTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreMaskIntegrityTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreMaskIntegrityTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreMaskIntegrityTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreMaskIntegrityTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreMaskIntegrityTest._Running_k__BackingField = value;
		return;
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GoreMaskIntegrityTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_GoreMaskIntegrityTest.Test( Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(GoreMaskIntegrityTest.<Test>d__22))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GoreMaskIntegrityTest_<Test>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	private static ulong M(string spec)
	{
		uint uVar1;
		bool bVar2;
		int r;
		System_String_array *pSVar3;
		System_String_o *this;
		System_String_array *pSVar4;
		ulonglong mask;
		uint uVar5;
		byte s;

		if ((spec != null) && (pSVar3 = System_String.Split(spec,0x2c,0), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if ((int)uVar1 < 1) {
				mask = 0;
			}
			else {
				uVar5 = 0;
				mask = 0;
				do {
					if (uVar1 <= uVar5) {
		LAB_029534dc:
						ThrowIndexOutOfRangeException();
					}
					this = pSVar3[(int)uVar5];
					if (this == null) goto LAB_029534e0;
					if (this._stringLength != 0) {
						pSVar4 = System_String.Split(this,0x3d,0);
						if (pSVar4 == null) goto LAB_029534e0;
						if (((int)pSVar4.Length == 0) || (r = System_Int32.Parse(pSVar4[0]), (uint)pSVar4.Length < 2)) goto LAB_029534dc;
						bVar2 = System_String.op_Equality(pSVar4[1],"G");
						s = 1;
						if (bVar2) {
							s = 2;
						}
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
						}
						mask = Wardraft_Combat_Gore_HeadGore.WithState(mask,r,s);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar5 = uVar5 + 1;
				} while ((int)uVar5 < (int)uVar1);
			}
			return mask;
		}
		LAB_029534e0:
		ThrowNullReferenceException();
	}

	private static List<GoreMaskIntegrityTest.St> States()
	{
		uint uVar1;
		Wardraft_Dev_GoreMaskIntegrityTest_St_o *pWVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		System_Collections_Generic_List_GoreMaskIntegrityTest_St__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Dev_GoreMaskIntegrityTest_St_array *pWVar5;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar6;
		UnityEngine_Vector3_StaticFields *pUVar7;
		float fVar8;
		undefined8 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		undefined4 uVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		float fVar19;
		UnityEngine_Vector3_o headLocalPoint;
		UnityEngine_Vector3_o headLocalPoint_00;
		Wardraft_Combat_Gore_GoreHit_o WStack_c0;
		System_String_o *pSStack_b8;
		ulonglong uStack_b0;
		undefined8 uStack_a8;
		System_String_o *pSStack_a0;
		ulonglong uStack_98;
		int iStack_90;
		bool bStack_8c;
		undefined3 uStack_8b;
		Wardraft_Dev_GoreMaskIntegrityTest_St_o WStack_80;

		WStack_c0.kind = 0;
		WStack_c0.energy = 0;
		WStack_c0.px = 0;
		WStack_c0.py = 0;
		WStack_c0.pz = 0;
		WStack_c0.dx = 0;
		WStack_c0.dy = 0;
		WStack_c0.dz = 0;
		s = Wardraft_Combat_Gore_GoreSettings.Get();
		this =  func_0x02600c80(System_Collections_Generic_List<GoreMaskIntegrityTest_St>_TypeInfo);
		System_Collections_Generic_List<GoreMaskIntegrityTest_St>.ctor(this, Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>__ctor__);
		pSStack_b8 = "halfface_left";
		uStack_b0 = 0;
		uStack_a8 = 0;
		func_0x026009b8(&pSStack_b8);
		pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
		uStack_a8._0_4_ = 1;
		if (this != null) {
			uStack_98 = uStack_b0;
			pSStack_a0 = pSStack_b8;
			iStack_90 = 1;
			bStack_8c = uStack_a8._4_1_;
			uStack_8b = uStack_a8._5_3_;
			pWVar5 = this._items;
			this._version = this._version + 1;
			if (pWVar5 != null) {
				uVar1 = this._size;
				if (uVar1 < (uint)pWVar5.Length) {
					this._size = uVar1 + 1;
					pWVar2 = pWVar5.m_Items + (int)uVar1;
					pWVar2.half = 1;
					pWVar2.stab = uStack_a8._4_1_;
					*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
					pWVar5[(int)uVar1].mask = uStack_b0;
					pWVar5[(int)uVar1].name = pSStack_b8;
					func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
				}
				else {
					WStack_80.mask = uStack_b0;
					WStack_80.name = pSStack_b8;
					WStack_80.half = 1;
					WStack_80.stab = uStack_a8._4_1_;
					WStack_80._21_3_ = uStack_a8._5_3_;
					System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				pSStack_b8 = "halfface_right";
				uStack_b0 = 0;
				uStack_a8 = 0;
				func_0x026009b8(&pSStack_b8);
				pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
				uStack_a8._0_4_ = 2;
				uVar9 = uStack_a8;
				uStack_98 = uStack_b0;
				pSStack_a0 = pSStack_b8;
				iStack_90 = 2;
				bStack_8c = uStack_a8._4_1_;
				uStack_8b = uStack_a8._5_3_;
				pWVar5 = this._items;
				this._version = this._version + 1;
				uStack_a8 = uVar9;
				if (pWVar5 != null) {
					uVar1 = this._size;
					if (uVar1 < (uint)pWVar5.Length) {
						this._size = uVar1 + 1;
						pWVar2 = pWVar5.m_Items + (int)uVar1;
						pWVar2.half = 2;
						pWVar2.stab = uStack_a8._4_1_;
						*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
						pWVar5[(int)uVar1].mask = uStack_b0;
						pWVar5[(int)uVar1].name = pSStack_b8;
						func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
					}
					else {
						WStack_80.mask = uStack_b0;
						WStack_80.name = pSStack_b8;
						WStack_80.half = 2;
						WStack_80.stab = uStack_a8._4_1_;
						WStack_80._21_3_ = uStack_a8._5_3_;
						System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pSStack_b8 = "halfface_jaw";
					uStack_b0 = 0;
					uStack_a8 = 0;
					func_0x026009b8(&pSStack_b8);
					pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
					uStack_a8._0_4_ = 3;
					uVar9 = uStack_a8;
					uStack_98 = uStack_b0;
					pSStack_a0 = pSStack_b8;
					iStack_90 = 3;
					bStack_8c = uStack_a8._4_1_;
					uStack_8b = uStack_a8._5_3_;
					pWVar5 = this._items;
					this._version = this._version + 1;
					uStack_a8 = uVar9;
					if (pWVar5 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pWVar5.Length) {
							this._size = uVar1 + 1;
							pWVar2 = pWVar5.m_Items + (int)uVar1;
							pWVar2.half = 3;
							pWVar2.stab = uStack_a8._4_1_;
							*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
							pWVar5[(int)uVar1].mask = uStack_b0;
							pWVar5[(int)uVar1].name = pSStack_b8;
							func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
						}
						else {
							WStack_80.mask = uStack_b0;
							WStack_80.name = pSStack_b8;
							WStack_80.half = 3;
							WStack_80.stab = uStack_a8._4_1_;
							WStack_80._21_3_ = uStack_a8._5_3_;
							System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
						pSStack_b8 = "headshot";
						uStack_b0 = 0;
						uStack_a8._0_4_ = 0;
						uStack_a8._4_1_ = false;
						uStack_a8._5_3_ = 0;
						func_0x026009b8(&pSStack_b8);
						pMVar4 = extraout_x1;
						if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_00;
						}
						uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("1=D,12=G",pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
						pSStack_a0 = pSStack_b8;
						iStack_90 = (int)uStack_a8;
						bStack_8c = uStack_a8._4_1_;
						uStack_8b = uStack_a8._5_3_;
						pWVar5 = this._items;
						this._version = this._version + 1;
						uStack_98 = uStack_b0;
						if (pWVar5 != null) {
							uVar1 = this._size;
							if (uVar1 < (uint)pWVar5.Length) {
								this._size = uVar1 + 1;
								pWVar2 = pWVar5.m_Items + (int)uVar1;
								pWVar2.half = (int)uStack_a8;
								pWVar2.stab = uStack_a8._4_1_;
								*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
								pWVar5[(int)uVar1].mask = uStack_b0;
								pWVar5[(int)uVar1].name = pSStack_b8;
								func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
							}
							else {
								WStack_80.name = pSStack_b8;
								WStack_80.half = (int)uStack_a8;
								WStack_80.stab = uStack_a8._4_1_;
								WStack_80._21_3_ = uStack_a8._5_3_;
								WStack_80.mask = uStack_b0;
								System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
							pSStack_b8 = "temple";
							uStack_b0 = 0;
							uStack_a8._0_4_ = 0;
							uStack_a8._4_1_ = false;
							uStack_a8._5_3_ = 0;
							func_0x026009b8(&pSStack_b8);
							uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("6=D,5=G",method_00);
							pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
							pSStack_a0 = pSStack_b8;
							iStack_90 = (int)uStack_a8;
							bStack_8c = uStack_a8._4_1_;
							uStack_8b = uStack_a8._5_3_;
							pWVar5 = this._items;
							this._version = this._version + 1;
							uStack_98 = uStack_b0;
							if (pWVar5 != null) {
								uVar1 = this._size;
								if (uVar1 < (uint)pWVar5.Length) {
									this._size = uVar1 + 1;
									pWVar2 = pWVar5.m_Items + (int)uVar1;
									pWVar2.half = (int)uStack_a8;
									pWVar2.stab = uStack_a8._4_1_;
									*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
									pWVar5[(int)uVar1].mask = uStack_b0;
									pWVar5[(int)uVar1].name = pSStack_b8;
									func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
								}
								else {
									WStack_80.name = pSStack_b8;
									WStack_80.half = (int)uStack_a8;
									WStack_80.stab = uStack_a8._4_1_;
									WStack_80._21_3_ = uStack_a8._5_3_;
									WStack_80.mask = uStack_b0;
									System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								pSStack_b8 = "sniper";
								uStack_b0 = 0;
								uStack_a8._0_4_ = 0;
								uStack_a8._4_1_ = false;
								uStack_a8._5_3_ = 0;
								func_0x026009b8(&pSStack_b8);
								uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("1=D,12=G,10=G,14=D",method_01);
								pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
								pSStack_a0 = pSStack_b8;
								iStack_90 = (int)uStack_a8;
								bStack_8c = uStack_a8._4_1_;
								uStack_8b = uStack_a8._5_3_;
								pWVar5 = this._items;
								this._version = this._version + 1;
								uStack_98 = uStack_b0;
								if (pWVar5 != null) {
									uVar1 = this._size;
									if (uVar1 < (uint)pWVar5.Length) {
										this._size = uVar1 + 1;
										pWVar2 = pWVar5.m_Items + (int)uVar1;
										pWVar2.half = (int)uStack_a8;
										pWVar2.stab = uStack_a8._4_1_;
										*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
										pWVar5[(int)uVar1].mask = uStack_b0;
										pWVar5[(int)uVar1].name = pSStack_b8;
										func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
									}
									else {
										WStack_80.name = pSStack_b8;
										WStack_80.half = (int)uStack_a8;
										WStack_80.stab = uStack_a8._4_1_;
										WStack_80._21_3_ = uStack_a8._5_3_;
										WStack_80.mask = uStack_b0;
										System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
									}
									pSStack_b8 = "popped";
									uStack_b0 = 0;
									uStack_a8._0_4_ = 0;
									uStack_a8._4_1_ = false;
									uStack_a8._5_3_ = 0;
									func_0x026009b8(&pSStack_b8);
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
									uStack_b0 = Wardraft_Combat_Gore_HeadGore.Popped;
									pSStack_a0 = pSStack_b8;
									iStack_90 = (int)uStack_a8;
									bStack_8c = uStack_a8._4_1_;
									uStack_8b = uStack_a8._5_3_;
									pWVar5 = this._items;
									this._version = this._version + 1;
									uStack_98 = uStack_b0;
									if (pWVar5 != null) {
										uVar1 = this._size;
										if (uVar1 < (uint)pWVar5.Length) {
											this._size = uVar1 + 1;
											pWVar2 = pWVar5.m_Items + (int)uVar1;
											pWVar2.half = (int)uStack_a8;
											pWVar2.stab = uStack_a8._4_1_;
											*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
											pWVar5[(int)uVar1].mask = uStack_b0;
											pWVar5[(int)uVar1].name = pSStack_b8;
											func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
										}
										else {
											WStack_80.name = pSStack_b8;
											WStack_80.half = (int)uStack_a8;
											WStack_80.stab = uStack_a8._4_1_;
											WStack_80._21_3_ = uStack_a8._5_3_;
											WStack_80.mask = uStack_b0;
											System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
										pSStack_b8 = "shotgun";
										uStack_b0 = 0;
										uStack_a8._0_4_ = 0;
										uStack_a8._4_1_ = false;
										uStack_a8._5_3_ = 0;
										func_0x026009b8(&pSStack_b8);
										uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("5=G,7=G,3=G,10=G,12=G,1=D,9=D,15=D",method_02);
										pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
										pSStack_a0 = pSStack_b8;
										iStack_90 = (int)uStack_a8;
										bStack_8c = uStack_a8._4_1_;
										uStack_8b = uStack_a8._5_3_;
										pWVar5 = this._items;
										this._version = this._version + 1;
										uStack_98 = uStack_b0;
										if (pWVar5 != null) {
											uVar1 = this._size;
											if (uVar1 < (uint)pWVar5.Length) {
												this._size = uVar1 + 1;
												pWVar2 = pWVar5.m_Items + (int)uVar1;
												pWVar2.half = (int)uStack_a8;
												pWVar2.stab = uStack_a8._4_1_;
												*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
												pWVar5[(int)uVar1].mask = uStack_b0;
												pWVar5[(int)uVar1].name = pSStack_b8;
												func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
											}
											else {
												WStack_80.name = pSStack_b8;
												WStack_80.half = (int)uStack_a8;
												WStack_80.stab = uStack_a8._4_1_;
												WStack_80._21_3_ = uStack_a8._5_3_;
												WStack_80.mask = uStack_b0;
												System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
											}
											pSStack_b8 = "knife1";
											uStack_b0 = 0;
											uStack_a8 = 0;
											func_0x026009b8(&pSStack_b8);
											uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("5=D,9=D,12=D",method_03);
											pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
											uStack_a8._4_1_ = true;
											pSStack_a0 = pSStack_b8;
											iStack_90 = (int)uStack_a8;
											bStack_8c = true;
											uStack_8b = uStack_a8._5_3_;
											pWVar5 = this._items;
											this._version = this._version + 1;
											uStack_98 = uStack_b0;
											if (pWVar5 != null) {
												uVar1 = this._size;
												if (uVar1 < (uint)pWVar5.Length) {
													this._size = uVar1 + 1;
													pWVar2 = pWVar5.m_Items + (int)uVar1;
													pWVar2.half = (int)uStack_a8;
													pWVar2.stab = true;
													*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
													pWVar5[(int)uVar1].mask = uStack_b0;
													pWVar5[(int)uVar1].name = pSStack_b8;
													func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
												}
												else {
													WStack_80.name = pSStack_b8;
													WStack_80.half = (int)uStack_a8;
													WStack_80.stab = true;
													WStack_80._21_3_ = uStack_a8._5_3_;
													WStack_80.mask = uStack_b0;
													System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
												pSStack_b8 = "knife2";
												uStack_b0 = 0;
												uStack_a8 = 0;
												func_0x026009b8(&pSStack_b8);
												uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("5=G,9=G,12=D,1=D,0=D",method_04);
												pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
												uStack_a8._4_1_ = true;
												pSStack_a0 = pSStack_b8;
												iStack_90 = (int)uStack_a8;
												bStack_8c = true;
												uStack_8b = uStack_a8._5_3_;
												pWVar5 = this._items;
												this._version = this._version + 1;
												uStack_98 = uStack_b0;
												if (pWVar5 != null) {
													uVar1 = this._size;
													if (uVar1 < (uint)pWVar5.Length) {
														this._size = uVar1 + 1;
														pWVar2 = pWVar5.m_Items + (int)uVar1;
														pWVar2.half = (int)uStack_a8;
														pWVar2.stab = true;
														*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
														pWVar5[(int)uVar1].mask = uStack_b0;
														pWVar5[(int)uVar1].name = pSStack_b8;
														func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
													}
													else {
														WStack_80.name = pSStack_b8;
														WStack_80.half = (int)uStack_a8;
														WStack_80.stab = true;
														WStack_80._21_3_ = uStack_a8._5_3_;
														WStack_80.mask = uStack_b0;
														System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
													}
													pSStack_b8 = "knife3";
													uStack_b0 = 0;
													uStack_a8 = 0;
													func_0x026009b8(&pSStack_b8);
													uStack_b0 = Wardraft_Dev_GoreMaskIntegrityTest.M("5=G,9=G,10=G,12=G,1=G,3=G,15=D,7=G,0=D",method_05);
													pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
													uStack_a8._4_1_ = true;
													pSStack_a0 = pSStack_b8;
													iStack_90 = (int)uStack_a8;
													bStack_8c = true;
													uStack_8b = uStack_a8._5_3_;
													pWVar5 = this._items;
													this._version = this._version + 1;
													uStack_98 = uStack_b0;
													if (pWVar5 != null) {
														uVar1 = this._size;
														if (uVar1 < (uint)pWVar5.Length) {
															this._size = uVar1 + 1;
															pWVar2 = pWVar5.m_Items + (int)uVar1;
															pWVar2.half = (int)uStack_a8;
															pWVar2.stab = true;
															*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
															pWVar5[(int)uVar1].mask = uStack_b0;
															pWVar5[(int)uVar1].name = pSStack_b8;
															func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
														}
														else {
															WStack_80.name = pSStack_b8;
															WStack_80.half = (int)uStack_a8;
															WStack_80.stab = true;
															WStack_80._21_3_ = uStack_a8._5_3_;
															WStack_80.mask = uStack_b0;
															System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
														}
														pSStack_b8 = "headoff";
														uStack_b0 = 0;
														uStack_a8._0_4_ = 0;
														uStack_a8._4_1_ = false;
														uStack_a8._5_3_ = 0;
														func_0x026009b8(&pSStack_b8);
														pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
														uStack_b0 = 0x1000000000;
														uStack_98 = 0x1000000000;
														pSStack_a0 = pSStack_b8;
														iStack_90 = (int)uStack_a8;
														bStack_8c = uStack_a8._4_1_;
														uStack_8b = uStack_a8._5_3_;
														pWVar5 = this._items;
														this._version = this._version + 1;
														if (pWVar5 != null) {
															uVar1 = this._size;
															if (uVar1 < (uint)pWVar5.Length) {
																this._size = uVar1 + 1;
																pWVar2 = pWVar5.m_Items + (int)uVar1;
																pWVar2.half = (int)uStack_a8;
																pWVar2.stab = uStack_a8._4_1_;
																*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
																pWVar5[(int)uVar1].mask = 0x1000000000;
																pWVar5[(int)uVar1].name = pSStack_b8;
																func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
															}
															else {
																WStack_80.mask = 0x1000000000;
																WStack_80.name = pSStack_b8;
																WStack_80.half = (int)uStack_a8;
																WStack_80.stab = uStack_a8._4_1_;
																WStack_80._21_3_ = uStack_a8._5_3_;
																System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
															}
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(s,null);
															if (bVar3) {
																uStack_b0 = 0;
																uStack_a8._0_4_ = 0;
																uStack_a8._4_1_ = false;
																uStack_a8._5_3_ = 0;
																pSStack_b8 = "grenade_front";
																func_0x026009b8(&pSStack_b8);
																if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																fVar8 = Wardraft_Combat_Gore_HeadGore.BlastEnergy(4.5,s);
																pWVar6 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
																uVar15 = (pWVar6.Center).x;
																uVar17 = (pWVar6.Center).y;
																fVar19 = (pWVar6.Center).z;
																uVar9 = NEON_fmov(0x40900000,4);
																pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
																uVar10 = (pUVar7.backVector).x;
																uVar12 = (pUVar7.backVector).y;
																fVar14 = (pUVar7.backVector).z;
																headLocalPoint.x = (float)uVar15 + (float)uVar10 * (float)uVar9;
																headLocalPoint.y = (float)uVar17 + (float)uVar12 * (float)((ulong)uVar9 >> 0x20);
																if (cRam0000000005e09133 == '\0') {
																	func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																	cRam0000000005e09133 = '\x01';
																	pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
																}
																headLocalPoint.z = fVar19 + fVar14 * 4.5;
																WStack_c0 = Wardraft_Combat_Gore_GoreHit.Make(4,fVar8,headLocalPoint,pUVar7.forwardVector);
																uStack_b0 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_c0,s);
																pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
																pSStack_a0 = pSStack_b8;
																iStack_90 = (int)uStack_a8;
																bStack_8c = uStack_a8._4_1_;
																uStack_8b = uStack_a8._5_3_;
																pWVar5 = this._items;
																this._version = this._version + 1;
																uStack_98 = uStack_b0;
																if (pWVar5 == null) goto LAB_02954364;
																uVar1 = this._size;
																if (uVar1 < (uint)pWVar5.Length) {
																	this._size = uVar1 + 1;
																	pWVar2 = pWVar5.m_Items + (int)uVar1;
																	pWVar2.half = (int)uStack_a8;
																	pWVar2.stab = uStack_a8._4_1_;
																	*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
																	pWVar5[(int)uVar1].mask = uStack_b0;
																	pWVar5[(int)uVar1].name = pSStack_b8;
																	func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
																}
																else {
																	WStack_80.name = pSStack_b8;
																	WStack_80.half = (int)uStack_a8;
																	WStack_80.stab = uStack_a8._4_1_;
																	WStack_80._21_3_ = uStack_a8._5_3_;
																	WStack_80.mask = uStack_b0;
																	System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																}
															}
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(s,null);
															if (bVar3) {
																uStack_b0 = 0;
																uStack_a8._0_4_ = 0;
																uStack_a8._4_1_ = false;
																uStack_a8._5_3_ = 0;
																pSStack_b8 = "grenade_side";
																func_0x026009b8(&pSStack_b8);
																if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0)
																{
																	func_0x02600b6c();
																}
																fVar8 = Wardraft_Combat_Gore_HeadGore.BlastEnergy(3.5,s);
																pWVar6 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
																uVar16 = (pWVar6.Center).x;
																uVar18 = (pWVar6.Center).y;
																fVar19 = (pWVar6.Center).z;
																uVar9 = NEON_fmov(0x40600000,4);
																pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
																uVar11 = (pUVar7.rightVector).x;
																uVar13 = (pUVar7.rightVector).y;
																fVar14 = (pUVar7.rightVector).z;
																headLocalPoint_00.x = (float)uVar16 + (float)uVar11 * (float)uVar9;
																headLocalPoint_00.y = (float)uVar18 + (float)uVar13 * (float)((ulong)uVar9 >> 0x20);
																if (cRam0000000005e091e5 == '\0') {
																	func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
																	cRam0000000005e091e5 = '\x01';
																	pUVar7 = UnityEngine_Vector3_TypeInfo.static_fields;
																}
																headLocalPoint_00.z = fVar19 + fVar14 * 3.5;
																WStack_c0 = Wardraft_Combat_Gore_GoreHit.Make(4,fVar8,headLocalPoint_00,pUVar7.leftVector);
																uStack_b0 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_c0,s);
																pMVar4 = Method_System_Collections_Generic_List<GoreMaskIntegrityTest_St>_Add__;
																pSStack_a0 = pSStack_b8;
																iStack_90 = (int)uStack_a8;
																bStack_8c = uStack_a8._4_1_;
																uStack_8b = uStack_a8._5_3_;
																pWVar5 = this._items;
																this._version = this._version + 1;
																uStack_98 = uStack_b0;
																if (pWVar5 == null) goto LAB_02954364;
																uVar1 = this._size;
																if (uVar1 < (uint)pWVar5.Length) {
																	this._size = uVar1 + 1;
																	pWVar2 = pWVar5.m_Items + (int)uVar1;
																	pWVar2.half = (int)uStack_a8;
																	pWVar2.stab = uStack_a8._4_1_;
																	*(undefined3 *)&pWVar2.field_0x15 = uStack_a8._5_3_;
																	pWVar5[(int)uVar1].mask = uStack_b0;
																	pWVar5[(int)uVar1].name = pSStack_b8;
																	func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
																}
																else {
																	WStack_80.name = pSStack_b8;
																	WStack_80.half = (int)uStack_a8;
																	WStack_80.stab = uStack_a8._4_1_;
																	WStack_80._21_3_ = uStack_a8._5_3_;
																	WStack_80.mask = uStack_b0;
																	System_Collections_Generic_List<GoreMaskIntegrityTest_St>.AddWithResize(this,&WStack_80, *(MethodInfo_35F7A44 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																}
															}
															return this;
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
		LAB_02954364:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GoreMaskIntegrityTest.<Scan>d__27))]
	public static IEnumerator Scan(Vector3 at)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02600c80(Wardraft_Dev_GoreMaskIntegrityTest_<Scan>d__27_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = at.x;
		*(float *)((long)&this[1].monitor + 4) = at.y;
		*(float *)&this[1].field_0x10 = at.z;
		return this;
	}

	private static void Save(string f, Color32[] px)
	{
		int width;
		UnityEngine_Texture2D_o *this;
		System_Byte_array *bytes;

		if ((Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		width = Wardraft_Dev_GoreMaskIntegrityTest.Size;
		this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,width,width,3,false);
		if (this != null) {
			UnityEngine_Texture2D.SetPixels32(this,px);
			UnityEngine_Texture2D.Apply(this);
			bytes = UnityEngine_ImageConversion.EncodeToPNG(this);
			System_IO_File.WriteAllBytes(f,bytes);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af80 == (code *)0x0) {
				pcRam0000000005e1af80 = (code *)func_0x026009d0(&UNK_0115c6b2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af80)(this,0);
			return;
		}
		ThrowNullReferenceException();
	}

	private static Color32[] Grab(Camera cam, RenderTexture rt, Texture2D tex)
	{
		undefined1 auVar1 [16];
		int iVar2;
		int iVar3;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Color32_array *pUVar4;

		if (cam != null) {
			UnityEngine_Camera.Render(cam);
			value = UnityEngine_RenderTexture.get_active();
			UnityEngine_RenderTexture.set_active(rt);
			if (rt != null) {
				iVar2 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
				iVar3 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
				if (tex != null) {
					auVar1._4_4_ = (float)iVar3;
					auVar1._0_4_ = (float)iVar2;
					auVar1._8_8_ = 0;
					UnityEngine_Texture2D.ReadPixels(tex,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
					UnityEngine_Texture2D.Apply(tex,false);
					UnityEngine_RenderTexture.set_active(value);
					if (pcRam0000000005e1a858 == (code *)0x0) {
						pcRam0000000005e1a858 = (code *)func_0x026009d0(&UNK_011613ff /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */,0);
					}
					pUVar4 = (*pcRam0000000005e1a858)(tex,0);
					return pUVar4;
				}
			}
		}
		ThrowNullReferenceException();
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
		System_ValueTuple_float__float__array *pSVar1;
		System_ValueTuple_float__float__array **ppSVar2;
		Wardraft_Dev_GoreMaskIntegrityTest_StaticFields *pWVar3;
		System_ValueTuple_float__float__o SStack_58;
		System_ValueTuple_float__float__o SStack_50;
		System_ValueTuple_float__float__o SStack_48;
		System_ValueTuple_float__float__o SStack_40;
		System_ValueTuple_float__float__o SStack_38;

		Wardraft_Dev_GoreMaskIntegrityTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields,"");
		pWVar3 = Wardraft_Dev_GoreMaskIntegrityTest_TypeInfo.static_fields;
		pWVar3.DripPx = 0x2c;
		pWVar3.Delta = 0x18;
		pWVar3.Size = 0x100;
		pWVar3.DilatePx = 0x24;
		pWVar3.MaxChangedPx = 0x1e;
		pWVar3.EyeDelta = 10;
		pWVar3.Dist = 0.6;
		pWVar3.Fov = 40.0;
		pSVar1 =  func_0x02600adc(System_ValueTuple<float,_float>___TypeInfo,5);
		SStack_38.Item1 = 0.0;
		SStack_38.Item2 = 0.0;
		System_ValueTuple<float,_float>.ctor(&SStack_38,0.0,5.0,Method_System_ValueTuple<float,_float>__ctor__);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = SStack_38;
				SStack_40.Item1 = 0.0;
				SStack_40.Item2 = 0.0;
				System_ValueTuple<float,_float>.ctor(&SStack_40,60.0,5.0, Method_System_ValueTuple<float,_float>__ctor__);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = SStack_40;
					SStack_48.Item1 = 0.0;
					SStack_48.Item2 = 0.0;
					System_ValueTuple<float,_float>.ctor(&SStack_48,-60.0,5.0, Method_System_ValueTuple<float,_float>__ctor__);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = SStack_48;
						SStack_50.Item1 = 0.0;
						SStack_50.Item2 = 0.0;
						System_ValueTuple<float,_float>.ctor(&SStack_50,180.0,10.0, Method_System_ValueTuple<float,_float>__ctor__);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = SStack_50;
							SStack_58.Item1 = 0.0;
							SStack_58.Item2 = 0.0;
							System_ValueTuple<float,_float>.ctor(&SStack_58,25.0,-35.0, Method_System_ValueTuple<float,_float>__ctor__);
							if (4 < (uint)pSVar1.Length) {
								pSVar1[4] = SStack_58;
								ppSVar2 = &Wardraft_Dev_GoreMaskIntegrityTest.Views;
								*ppSVar2 = pSVar1;
								func_0x026009b8(ppSVar2,pSVar1);
								return;
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static GameObject <Scan>g__Spawn|27_0(out Transform hb, out GoreHeadView v, ref GoreMaskIntegrityTest.<>c__DisplayClass27_0 , ref GoreMaskIntegrityTest.<>c__DisplayClass27_1 , ref GoreMaskIntegrityTest.<>c__DisplayClass27_2 )
	{
		byte bVar1;
		uint uVar2;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		Il2CppClass *pIVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_GameObject_o *this;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Material_array *value;
		System_String_o *pSVar6;
		long lVar7;
		UnityEngine_Material_o *pUVar8;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar9;
		undefined8 uVar10;
		System_Collections_Generic_List_object__o *__this_01;
		ulong uVar11;
		System_Object_array *pSVar12;
		uint uVar13;
		long lVar14;
		UnityEngine_Transform_o *headBone;
		Il2CppObject *pIVar15;
		ulong uVar16;
		UnityEngine_Object_o *pUVar17;
		System_Reflection_MethodBase_o *__this_02;
		undefined4 uStack_94;

		pIVar15 = *param_4;
		position = *param_3;
		rotation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  UnityEngine_Object.Instantiate<object>(pIVar15,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
		pMVar4 = Method_System_Collections_Generic_List<Object>_Add__;
		__this_01 = *(System_Collections_Generic_List_object__o **)&param_3[1].y;
		if (__this_01 != null) {
			pSVar12 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pSVar12 != null) {
				uVar2 = __this_01._size;
				if (uVar2 < (uint)pSVar12.Length) {
					__this_01._size = uVar2 + 1;
					pSVar12[(int)uVar2] = this;
					func_0x026009b8(pSVar12.m_Items + (int)uVar2,this);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(__this_01,this, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				if (this != null) {
					__this_00 =  UnityEngine_GameObject.GetComponentInChildren<object>(this, Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__);
					if ((param_4[1] != null) && (pIVar15 = System_Array.Clone(param_4[1]), pIVar3 = UnityEngine_Material___TypeInfo, pIVar15 != null)) {
						value =  func_0x02600b70(pIVar15,UnityEngine_Material___TypeInfo);
						if (value == null) {
							ThrowInvalidCastException(pIVar15,pIVar3);
						}
						if (0 < (int)value.Length) {
							lVar14 = 0;
							uVar16 = 0;
							uVar11 = value.Length & 0xffffffff;
							do {
								if (uVar11 <= uVar16) goto LAB_02954cfc;
								pUVar17 = value[uVar16];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar5 = UnityEngine_Object.op_Inequality(pUVar17,null);
								if (bVar5) {
									if ((uint)value.Length <= uVar16) goto LAB_02954cfc;
									if ((value[uVar16] == null) || (pSVar6 = UnityEngine_Object.get_name(value[uVar16]), pSVar6 == null)) goto LAB_02954d00;
									bVar5 = System_String.StartsWith(pSVar6,"M_Player_Balaclava");
									if (bVar5) {
										__this_02 = param_4[2];
										pSVar12 = func_0x02600adc(object___TypeInfo,1);
										uStack_94 = *(undefined4 *)(param_5 + 8);
										pIVar15 = func_0x02600b74(int_TypeInfo,&uStack_94);
										if (pSVar12 == null) goto LAB_02954d00;
										if ((pIVar15 != null) && (lVar7 = func_0x02600b70(pIVar15,(((pSVar12.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_02954d0c:
											uVar10 = func_0x02600cac();
											FUN_02600b5c(uVar10,0);
										}
										if ((int)pSVar12.Length == 0) goto LAB_02954cfc;
										pSVar12[0] = pIVar15;
										func_0x026009b8(pSVar12.m_Items,pIVar15);
										if (__this_02 == null) goto LAB_02954d00;
										pUVar8 =  System_Reflection_MethodBase.Invoke(__this_02,0x0,pSVar12);
										if (pUVar8 != null) {
											bVar1 = (UnityEngine_Material_TypeInfo._2).naturalAligment;
											if (((pUVar8.klass._2).naturalAligment < bVar1) || ((pUVar8.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Material_TypeInfo)) {
		LAB_02954d04:
												ThrowInvalidCastException(pUVar8);
											}
											lVar7 = func_0x02600b70(pUVar8,(((value.obj).klass)._1).element_class);
											if (lVar7 == 0) goto LAB_02954d0c;
											bVar1 = (UnityEngine_Material_TypeInfo._2).naturalAligment;
											if (((pUVar8.klass._2).naturalAligment < bVar1) || ((pUVar8.klass._2).typeHierarchy[(ulong)bVar1 - 1] != UnityEngine_Material_TypeInfo)) goto LAB_02954d04;
										}
										if ((uint)value.Length <= uVar16) goto LAB_02954cfc;
										value[uVar16] = pUVar8;
										func_0x026009b8((long)value.m_Items + lVar14,pUVar8);
									}
								}
								uVar2 = (uint)value.Length;
								uVar11 = (ulong)uVar2;
								uVar16 = uVar16 + 1;
								lVar14 = lVar14 + 8;
							} while ((long)uVar16 < (long)(int)uVar2);
						}
						if (__this_00 != null) {
							UnityEngine_Renderer.set_sharedMaterials(__this_00,value);
							UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_00,true);
							*param_1 = 0;
							func_0x026009b8(param_1,0);
							pSVar12 = UnityEngine_GameObject.GetComponentsInChildren<object>(this, Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
							if (pSVar12 != null) {
								uVar2 = (uint)pSVar12.Length;
								if (0 < (int)uVar2) {
									uVar13 = 0;
									do {
										if (uVar2 <= uVar13) {
		LAB_02954cfc:
											ThrowIndexOutOfRangeException();
										}
										pUVar17 = pSVar12[(int)uVar13];
										if (pUVar17 == null) goto LAB_02954d00;
										pSVar6 = UnityEngine_Object.get_name(pUVar17);
										bVar5 = System_String.op_Equality(pSVar6,"Bone.032");
										if (bVar5) {
											*param_1 = pUVar17;
											func_0x026009b8(param_1,pUVar17);
										}
										uVar2 = (uint)pSVar12.Length;
										uVar13 = uVar13 + 1;
									} while ((int)uVar13 < (int)uVar2);
								}
								headBone = *param_1;
								if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar9 = Wardraft_Combat_Gore_GoreHeadView.Attach(this,__this_00,headBone,0);
								*param_2 = pWVar9;
								func_0x026009b8();
								return this;
							}
						}
					}
				}
			}
		}
		LAB_02954d00:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static bool <Scan>g__Bg|27_1(Color32 p)
	{
		bool bVar1;

		bVar1 = false;
		if ((0xf0 < ((ulong)p & 0xff)) && (((ulong)p & 0xff00) < 0xe01)) {
			bVar1 = 0xf00000 < ((ulong)p & 0xff0000);
		}
		return bVar1;
	}
}

