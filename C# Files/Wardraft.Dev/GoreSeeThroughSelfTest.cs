// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct GoreSeeThroughSelfTest.State // TypeDefIndex: 973
{
	// Fields
	public string name; // 0x0
	public ulong mask; // 0x8
	public int half; // 0x10
	public ulong slicedBy; // 0x18
	public bool loose; // 0x20
	public bool body; // 0x21
}

// Namespace: 
public struct GoreSeeThroughSelfTest.Variant // TypeDefIndex: 974
{
	// Fields
	public string name; // 0x0
	public int mask; // 0x8
	public string hat; // 0x10
	public bool full; // 0x18
}

// Namespace: 
[CompilerGenerated]
private struct GoreSeeThroughSelfTest.<>c__DisplayClass36_0 // TypeDefIndex: 975
{
	// Fields
	public Vector3 at; // 0x0
	public GoreSeeThroughSelfTest.Variant curVariant; // 0x10
}

// Namespace: 
[CompilerGenerated]
private struct GoreSeeThroughSelfTest.<>c__DisplayClass36_1 // TypeDefIndex: 976
{
	// Fields
	public GameObject fbx; // 0x0
	public Material[] mats; // 0x8
}

// Namespace: 
[CompilerGenerated]
private sealed class GoreSeeThroughSelfTest.<Scan>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 977
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Vector3 at; // 0x20
	private GoreSeeThroughSelfTest.<>c__DisplayClass36_0 <>8__1; // 0x30
	private GoreSeeThroughSelfTest.<>c__DisplayClass36_1 <>8__2; // 0x60
	public Action<string> done; // 0x70
	private StringBuilder <r>5__2; // 0x78
	private int <fails>5__3; // 0x80
	private float <budgetWas>5__4; // 0x84
	private Nullable<bool> <forceWas>5__5; // 0x88
	private GameObject <model>5__6; // 0x90
	private GameObject <baseModel>5__7; // 0x98
	private GameObject <cGo>5__8; // 0xA0
	private RenderTexture <rt>5__9; // 0xA8
	private Texture2D <tex>5__10; // 0xB0
	private GoreHeadView <view>5__11; // 0xB8
	private int <total>5__12; // 0xC0
	private List.Enumerator<GoreSeeThroughSelfTest.Variant> <>7__wrap12; // 0xC8
	private GoreSeeThroughSelfTest.Variant <vr>5__14; // 0xF8
	private Transform <hb>5__15; // 0x118
	private Camera <cam>5__16; // 0x120
	[TupleElementNames(new[] { "yaw", "pitch", "dist" })]
	private List<ValueTuple<float, float, float>> <views>5__17; // 0x128
	private Dictionary<int, bool[]> <baseline>5__18; // 0x130
	private Vector3 <headC>5__19; // 0x138
	private Vector3 <fwd0>5__20; // 0x144
	private List.Enumerator<GoreSeeThroughSelfTest.State> <>7__wrap20; // 0x150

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
		int iVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Action_string__o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_RenderTexture_o *pUVar7;
		UnityEngine_Texture2D_o *pUVar8;
		System_Text_StringBuilder_o *pSVar9;
		Wardraft_Combat_Gore_GoreHeadView_o *view;
		float fVar10;
		int aiStack_34 [3];

		iVar1 = this.__1__state;
		if (iVar1 + 5U < 3) {
			if (iVar1 + 5U != 2) {
				if (iVar1 == -5) goto LAB_0295daa4;
				goto LAB_0295daac;
			}
		}
		else {
			if (iVar1 != 1) {
				return;
			}
		LAB_0295daa4:
			Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally3(this,method);
			method = extraout_x1;
		LAB_0295daac:
			Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally2(this,method);
		}
		this.__1__state = -1;
		fVar10 = this._budgetWas_5__4;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_Gore_GoreHeadView.CombineBudgetMs = fVar10;
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = this._forceWas_5__5;
		pUVar6 = this._model_5__6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		view = 0x0;
		if (bVar2) {
			if (this._model_5__6 == null) goto LAB_029614d4;
			method_00 = Method_UnityEngine_GameObject_GetComponentInChildren<GoreHeadView>__;
			view =  UnityEngine_GameObject.GetComponentInChildren<object>(this._model_5__6,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GoreHeadView>__);
		}
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_GoreSeeThroughSelfTest.KillModel(pUVar6,view,method_00);
		pUVar6 = this._baseModel_5__7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._baseModel_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar6);
		}
		pUVar6 = this._cGo_5__8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._cGo_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar6);
		}
		pUVar7 = this._rt_5__9;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this._rt_5__9 == null) goto LAB_029614d4;
			UnityEngine_RenderTexture.Release(this._rt_5__9);
			pUVar7 = this._rt_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar7);
		}
		pUVar8 = this._tex_5__10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			pUVar8 = this._tex_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar8);
		}
		pSVar9 = this._r_5__2;
		pSVar3 = "ALL PASSED";
		if (this._fails_5__3 != 0) {
			aiStack_34[0] = this._fails_5__3;
			arg0 = func_0x02600b74(int_TypeInfo,aiStack_34);
			pSVar3 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar9 != null) {
			System_Text_StringBuilder.AppendLine(pSVar9,pSVar3);
			pSVar9 = this._r_5__2;
			if (pSVar9 != null) {
				pSVar3 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField = pSVar3;
				func_0x026009b8(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields,pSVar3);
				iVar1 = this._fails_5__3;
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
				Wardraft_Dev_GoreSeeThroughSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
				}
				pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				pSVar5 = this.done;
				if (pSVar5 != null) {
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					(*(code *)pSVar5.invoke_impl) (pSVar5.method_code, Wardraft_Dev_GoreSeeThroughSelfTest. _LastReport_k__BackingField,pSVar5.method);
				}
				return;
			}
		}
		LAB_029614d4:
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		UnityEngine_Vector3_o *pUVar1;
		System_String_o **ppSVar2;
		ulonglong mask;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		System_ValueTuple_float__float__float__o item;
		undefined7 uVar6;
		MethodInfo *pMVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		Wardraft_Dev_GoreSeeThroughSelfTest__Scan_d__36_o *pWVar10;
		bool bVar11;
		bool bVar12;
		uint uVar13;
		int iVar14;
		System_Text_StringBuilder_o *pSVar15;
		UnityEngine_Object_o *pUVar16;
		UnityEngine_Material_array **ppUVar17;
		System_Object_array *pSVar18;
		System_String_o *pSVar19;
		UnityEngine_Material_array *pUVar20;
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar21;
		System_Collections_Generic_List_GoreSeeThroughSelfTest_Variant__o *__this_00;
		UnityEngine_GameObject_o *pUVar22;
		UnityEngine_Camera_o *pUVar23;
		System_Collections_Generic_List_GoreSeeThroughSelfTest_State__o *__this_01;
		System_Collections_Generic_List_ValueTuple_float__float__float___o *pSVar24;
		System_Collections_Generic_Dictionary_int__bool____o *__this_02;
		System_String_o *pSVar25;
		System_String_array *pSVar26;
		System_Boolean_array *bg1;
		Il2CppObject *pIVar27;
		System_Byte_array *bytes;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x2;
		long lVar28;
		MethodInfo *in_x4;
		long lVar29;
		int iVar30;
		Wardraft_Arsenal_GorePackEntitlement_StaticFields *pWVar31;
		System_Single_array *pSVar32;
		ulong uVar33;
		System_ValueTuple_float__float__float__array *pSVar34;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar35;
		UnityEngine_Vector3_StaticFields *pUVar36;
		Wardraft_Dev_GoreSeeThroughSelfTest_StaticFields *pWVar37;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar38;
		ulonglong uVar39;
		int iVar40;
		byte bVar41;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar42;
		long lVar43;
		ulong uVar44;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar45;
		UnityEngine_RenderTexture_o *pUVar46;
		UnityEngine_Texture2D_o *pUVar47;
		UnityEngine_Transform_o *__this_03;
		System_String_o *pSVar48;
		System_String_o *pSVar49;
		int iVar50;
		System_Int32_array *pSVar51;
		ulong uVar52;
		undefined4 uVar53;
		undefined4 uVar54;
		undefined4 uVar58;
		undefined8 uVar55;
		undefined8 uVar56;
		double dVar57;
		System_String_o *in_d2;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		float fVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		float fVar65;
		double dVar66;
		undefined4 uVar67;
		undefined4 uVar68;
		undefined4 uVar69;
		undefined4 uVar70;
		float fVar71;
		float fVar72;
		undefined4 uVar73;
		undefined4 uVar74;
		undefined4 uVar75;
		undefined4 uVar76;
		float fVar77;
		float fVar78;
		float fVar79;
		UnityEngine_Vector3_o UVar80;
		UnityEngine_Vector3_o value;
		System_ValueTuple_float__float__float__o SVar81;
		UnityEngine_Vector3_o UVar82;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o worldPosition;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o pos;
		UnityEngine_Color_o value_01;
		UnityEngine_Quaternion_o UVar83;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o axis;
		undefined8 uStack_260;
		undefined8 uStack_258;
		System_Boolean_array *pSStack_250;
		UnityEngine_Color32_array *pUStack_248;
		int iStack_23c;
		float fStack_230;
		float fStack_22c;
		int iStack_21c;
		int iStack_214;
		float fStack_1dc;
		float fStack_1d8;
		float fStack_1d4;
		int iStack_1d0;
		int iStack_1cc;
		int iStack_1c8;
		int iStack_1c4;
		int iStack_1c0;
		int iStack_1bc;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_o WStack_1b8;
		UnityEngine_Ray_o UStack_190;
		undefined1 auStack_178 [16];
		System_String_o *pSStack_168;
		ulonglong uStack_160;
		System_String_o *pSStack_158;
		ulonglong uStack_150;
		undefined8 uStack_148;
		undefined1 auStack_140 [20];
		float fStack_12c;
		ulonglong uStack_128;
		System_String_o *pSStack_120;
		ulonglong uStack_118;
		undefined8 uStack_110;
		long lStack_108;
		Wardraft_Dev_GoreSeeThroughSelfTest__Scan_d__36_o **appWStack_100 [2];
		undefined4 uStack_f0;
		UnityEngine_Color32_array *pUStack_e8;
		UnityEngine_Color32_array *pUStack_e0;
		System_Boolean_array *pSStack_d8;
		UnityEngine_Color32_array *pUStack_d0;
		System_Boolean_array *pSStack_c8;
		Wardraft_Combat_Gore_GoreHit_o WStack_c0;
		undefined8 uStack_b8;
		Wardraft_Combat_Gore_GoreHeadView_o *pWStack_b0;
		Wardraft_Dev_GoreSeeThroughSelfTest__Scan_d__36_o *pWStack_a8;

		pWStack_a8 = this;
		appWStack_100[0] = &pWStack_a8;
		uStack_b8 = 0;
		pWStack_b0 = 0x0;
		pSStack_c8 = 0x0;
		WStack_c0.kind = 0;
		WStack_c0.energy = 0;
		WStack_c0.px = 0;
		WStack_c0.py = 0;
		WStack_c0.pz = 0;
		WStack_c0.dx = 0;
		WStack_c0.dy = 0;
		WStack_c0.dz = 0;
		pSStack_d8 = 0x0;
		pUStack_d0 = 0x0;
		pUStack_e8 = 0x0;
		pUStack_e0 = 0x0;
		uStack_f0 = 0;
		lStack_108 = 0;
		if (this.__1__state == 1) goto LAB_0295e9f4;
		if (this.__1__state != 0) {
			return false;
		}
		fVar71 = (this.at).x;
		fVar72 = (this.at).y;
		fVar65 = (this.at).z;
		this.__1__state = -1;
		(this.__8__1).at.x = fVar71;
		(this.__8__1).at.y = fVar72;
		(this.__8__1).at.z = fVar65;
		pSVar15 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(pSVar15,"=== v39 gore see-through (every state x cosmetic variant, 360 yaw x pitch -70..+60 (+ neck aim from below), 0.3 / 1 / 5 m) ===\n");
		pWStack_a8._r_5__2 = pSVar15;
		func_0x026009b8(&pWStack_a8._r_5__2,pSVar15);
		pWStack_a8._fails_5__3 = 0;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar38 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
		pWStack_a8._budgetWas_5__4 = pWVar38.CombineBudgetMs;
		pWVar38.CombineBudgetMs = 1e+06;
		pWStack_a8._forceWas_5__5 = Wardraft_Arsenal_GorePackEntitlement.ForceActive;
		auStack_140[0] = false;
		auStack_140[1] = false;
		System_Nullable<bool>.ctor(auStack_140,true, Method_System_Nullable<bool>__ctor__);
		pWVar31 = Wardraft_Arsenal_GorePackEntitlement_TypeInfo.static_fields;
		(pWVar31.ForceActive).hasValue = (bool)auStack_140[0];
		(pWVar31.ForceActive).value = (bool)auStack_140[1];
		pWStack_a8._model_5__6 = 0x0;
		func_0x026009b8(&pWStack_a8._model_5__6,0);
		pWStack_a8._baseModel_5__7 = 0x0;
		func_0x026009b8(&pWStack_a8._baseModel_5__7,0);
		pWStack_a8._cGo_5__8 = 0x0;
		func_0x026009b8(&pWStack_a8._cGo_5__8,0);
		pWStack_a8._rt_5__9 = 0x0;
		func_0x026009b8(&pWStack_a8._rt_5__9,0);
		pWStack_a8._tex_5__10 = 0x0;
		func_0x026009b8(&pWStack_a8._tex_5__10,0);
		pWStack_a8._view_5__11 = 0x0;
		func_0x026009b8(&pWStack_a8._view_5__11,0);
		(pWStack_a8.__8__2).fbx = 0x0;
		*(undefined8 *)&(pWStack_a8.__8__1).curVariant.mask = 0;
		(pWStack_a8.__8__1).curVariant.name = 0x0;
		*(undefined8 *)&(pWStack_a8.__8__1).curVariant.full = 0;
		(pWStack_a8.__8__1).curVariant.hat = 0x0;
		pWStack_a8.__1__state = -3;
		func_0x026009b8(&pWStack_a8.__8__2,0);
		pUVar16 =  UnityEngine_Resources.Load<object>("PhotonVR/Player", Method_UnityEngine_Resources_Load<GameObject>__);
		x = (pWStack_a8.__8__2).fbx;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar11 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar11) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar11 = UnityEngine_Object.op_Equality(pUVar16,null);
			if (!bVar11) {
				ppUVar17 = &(pWStack_a8.__8__2).mats;
				*ppUVar17 = 0x0;
				func_0x026009b8(ppUVar17,0);
				pSVar18 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar16,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<SkinnedMeshRenderer>__);
				uVar4 = (uint)pSVar18.Length;
				if (0 < (int)uVar4) {
					uVar13 = 0;
					do {
						pUVar16 = pSVar18[(int)uVar13];
						pSVar19 = UnityEngine_Object.get_name(pUVar16);
						bVar11 = System_String.op_Equality(pSVar19,"WardraftPlayer");
						pWVar10 = pWStack_a8;
						if (bVar11) {
							pUVar20 = UnityEngine_Renderer.get_sharedMaterials(pUVar16);
							ppUVar17 = &(pWVar10.__8__2).mats;
							*ppUVar17 = pUVar20;
							func_0x026009b8(ppUVar17);
						}
						uVar4 = (uint)pSVar18.Length;
						uVar13 = uVar13 + 1;
					} while ((int)uVar13 < (int)uVar4);
				}
				pWStack_a8._total_5__12 = 0;
				pWVar21 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar21 = func_0x02600b6c();
				}
				__this_00 = Wardraft_Dev_GoreSeeThroughSelfTest.Variants(pWVar21);
				System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.GetEnumerator(auStack_178,__this_00,  Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_GetEnumerator__);
				uStack_118 = uStack_150;
				pSStack_120 = pSStack_158;
				auStack_140._8_4_ = (undefined4)auStack_178._8_8_;
				auStack_140._12_4_ = SUB84(auStack_178._8_8_,4);
				auStack_140._0_2_ = (undefined2)auStack_178._0_4_;
				auStack_140._2_2_ = SUB42(auStack_178._0_4_,2);
				auStack_140._4_4_ = auStack_178._4_4_;
				uStack_128 = uStack_160;
				stack0xfffffffffffffed0 = pSStack_168;
				*(ulonglong *)&(pWStack_a8.__7__wrap12)._current.full = uStack_150;
				(pWStack_a8.__7__wrap12)._current.hat = pSStack_158;
				*(ulonglong *)&(pWStack_a8.__7__wrap12)._current.mask = uStack_160;
				(pWStack_a8.__7__wrap12)._current.name = pSStack_168;
				(pWStack_a8.__7__wrap12)._index = auStack_178._8_4_;
				(pWStack_a8.__7__wrap12)._version = auStack_178._12_4_;
				(pWStack_a8.__7__wrap12)._list = CONCAT44(auStack_178._4_4_,auStack_178._0_4_);
				func_0x026009b8(&pWStack_a8.__7__wrap12,0);
				pWStack_a8.__1__state = -4;
				do {
					bVar11 = System_Collections_Generic_List_Enumerator<GoreSeeThroughSelfTest_Variant>.MoveNext(&pWStack_a8.__7__wrap12,  Method_System_Collections_Generic_List_Enumerator<GoreSeeThroughSelfTest_Variant>_MoveNext__);
					if (!bVar11) {
						Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally2(pWStack_a8,method_01);
						*(undefined8 *)&(pWStack_a8.__7__wrap12)._current.full = 0;
						(pWStack_a8.__7__wrap12)._current.hat = 0x0;
						*(undefined8 *)&(pWStack_a8.__7__wrap12)._current.mask = 0;
						(pWStack_a8.__7__wrap12)._current.name = 0x0;
						(pWStack_a8.__7__wrap12)._index = 0;
						(pWStack_a8.__7__wrap12)._version = 0;
						(pWStack_a8.__7__wrap12)._list = 0x0;
						pSVar15 = pWStack_a8._r_5__2;
						auStack_140._0_2_ = (undefined2)pWStack_a8._total_5__12;
						auStack_140._2_2_ = (undefined2)((uint)pWStack_a8._total_5__12 >> 0x10);
						pIVar27 = func_0x02600b74(int_TypeInfo,auStack_140);
						pSVar19 = System_String.Format("  ({0} renders)",pIVar27);
						if (pSVar15 != null) {
							System_Text_StringBuilder.AppendLine(pSVar15,pSVar19);
							(pWStack_a8.__8__2).fbx = 0x0;
							(pWStack_a8.__8__2).mats = 0x0;
							Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally1(pWStack_a8,method_03);
							return false;
						}
						ThrowNullReferenceException();
					}
					uVar54 = *(undefined4 *)&(pWStack_a8.__7__wrap12)._current.field_0xc;
					pSVar19 = (pWStack_a8.__7__wrap12)._current.name;
					bVar11 = (pWStack_a8.__7__wrap12)._current.full;
					uVar6 = *(undefined7 *)&(pWStack_a8.__7__wrap12)._current.field_0x19;
					pSVar25 = (pWStack_a8.__7__wrap12)._current.hat;
					(pWStack_a8._vr_5__14).mask = (pWStack_a8.__7__wrap12)._current.mask;
					*(undefined4 *)&(pWStack_a8._vr_5__14).field_0xc = uVar54;
					(pWStack_a8._vr_5__14).name = pSVar19;
					(pWStack_a8._vr_5__14).full = bVar11;
					*(undefined7 *)&(pWStack_a8._vr_5__14).field_0x19 = uVar6;
					(pWStack_a8._vr_5__14).hat = pSVar25;
					func_0x026009b8(&pWStack_a8._vr_5__14,0);
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_GoreSeeThroughSelfTest.SkipDefault == false) || ((pWStack_a8._vr_5__14).full == false)) {
						uVar54 = *(undefined4 *)&(pWStack_a8._vr_5__14).field_0xc;
						pSVar25 = (pWStack_a8._vr_5__14).name;
						bVar11 = (pWStack_a8._vr_5__14).full;
						uVar6 = *(undefined7 *)&(pWStack_a8._vr_5__14).field_0x19;
						pSVar19 = (pWStack_a8._vr_5__14).hat;
						(pWStack_a8.__8__1).curVariant.mask = (pWStack_a8._vr_5__14).mask;
						*(undefined4 *)&(pWStack_a8.__8__1).curVariant.field_0xc = uVar54;
						(pWStack_a8.__8__1).curVariant.name = pSVar25;
						(pWStack_a8.__8__1).curVariant.full = bVar11;
						*(undefined7 *)&(pWStack_a8.__8__1).curVariant.field_0x19 = uVar6;
						(pWStack_a8.__8__1).curVariant.hat = pSVar19;
						func_0x026009b8(&(pWStack_a8.__8__1).curVariant,0);
						pUVar16 = pWStack_a8._baseModel_5__7;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(pUVar16,null);
						if (bVar11) {
							pUVar16 = pWStack_a8._baseModel_5__7;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar16);
						}
						pWVar10 = pWStack_a8;
						if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar22 =  Wardraft_Dev_GoreSeeThroughSelfTest.<Scan>g__Spawn_36_0(&pWVar10._hb_5__15,&pWStack_b0,&pWVar10.__8__1,&pWVar10.__8__2);
						pWStack_a8._baseModel_5__7 = pUVar22;
						func_0x026009b8();
						Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_b0,0,true);
						UnityEngine_GameObject.SetActive(pWStack_a8._baseModel_5__7,false);
						pWStack_a8._view_5__11 = 0x0;
						func_0x026009b8(&pWStack_a8._view_5__11,0);
						pUVar16 = pWStack_a8._cGo_5__8;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pUVar16,null);
						if (bVar11) {
							pUVar22 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar22,"[SeeThroughCam]");
							pWStack_a8._cGo_5__8 = pUVar22;
							func_0x026009b8(&pWStack_a8._cGo_5__8,pUVar22);
						}
						pUVar23 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._cGo_5__8,  Method_UnityEngine_GameObject_GetComponent<Camera>__);
						pWStack_a8._cam_5__16 = pUVar23;
						func_0x026009b8(&pWStack_a8._cam_5__16);
						pUVar23 = pWStack_a8._cam_5__16;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Equality(pUVar23,null);
						if (bVar11) {
							pUVar23 =  UnityEngine_GameObject.AddComponent<object>(pWStack_a8._cGo_5__8,  Method_UnityEngine_GameObject_AddComponent<Camera>__);
							pWStack_a8._cam_5__16 = pUVar23;
							func_0x026009b8(&pWStack_a8._cam_5__16);
						}
						UnityEngine_Behaviour.set_enabled(pWStack_a8._cam_5__16,false);
						UnityEngine_Camera.set_clearFlags(pWStack_a8._cam_5__16,2);
						value_01.b = 1.0;
						value_01.a = 1.0;
						value_01.r = 1.0;
						value_01.g = 0.0;
						UnityEngine_Camera.set_backgroundColor(pWStack_a8._cam_5__16,value_01);
						UnityEngine_Camera.set_nearClipPlane(pWStack_a8._cam_5__16,0.01);
						UnityEngine_Camera.set_farClipPlane(pWStack_a8._cam_5__16,20.0);
						UnityEngine_Camera.set_allowMSAA(pWStack_a8._cam_5__16,false);
						UnityEngine_Camera.set_allowHDR(pWStack_a8._cam_5__16,false);
						in_x2 = 0x0;
						UnityEngine_Camera.set_cullingMask(pWStack_a8._cam_5__16,-1);
						pWVar21 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
						if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
							pWVar21 = func_0x02600b6c();
						}
						__this_01 = Wardraft_Dev_GoreSeeThroughSelfTest.States(pWVar21);
						pSVar24 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<float,_float,_float>>_TypeInfo);
						System_Collections_Generic_List<ValueTuple<float,_float,_float>>.ctor(pSVar24, Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>__ctor__);
						pWStack_a8._views_5__17 = pSVar24;
						func_0x026009b8(&pWStack_a8._views_5__17,pSVar24);
						uVar44 = 0;
						while( true ) {
							if ((pWStack_a8._vr_5__14).full == false) {
								iVar30 = 2;
							}
							else {
								if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar32 = Wardraft_Dev_GoreSeeThroughSelfTest.Distances;
								iVar30 = (int)pSVar32.Length;
							}
							if ((long)iVar30 <= (long)uVar44) break;
							if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar51 = Wardraft_Dev_GoreSeeThroughSelfTest.Pitches;
							if (0 < (int)pSVar51.Length) {
								uVar52 = 0;
								uVar33 = pSVar51.Length & 0xffffffff;
								do {
									iVar50 = pSVar51[uVar52];
									iVar30 = 0;
									fVar65 = (float)iVar50;
									do {
										pSVar24 = pWStack_a8._views_5__17;
										if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar32 = Wardraft_Dev_GoreSeeThroughSelfTest.Distances;
										auStack_140._8_4_ = 0.0;
										auStack_140[0] = false;
										auStack_140[1] = false;
										auStack_140._2_2_ = 0;
										auStack_140._4_4_ = 0.0;
										System_ValueTuple<float,_float,_float>.ctor(auStack_140,(float)iVar30, fVar65,pSVar32[uVar44],  Method_System_ValueTuple<float,_float,_float>__ctor__);
										pMVar7 = Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_Add__;
										SVar81.Item1._2_2_ = auStack_140._2_2_;
										SVar81.Item1._0_2_ = auStack_140._0_2_;
										SVar81.Item2 = (float)auStack_140._4_4_;
										SVar81.Item3 = (float)auStack_140._8_4_;
										pSVar34 = pSVar24._items;
										pSVar24._version = pSVar24._version + 1;
										uVar4 = pSVar24._size;
										if (uVar4 < (uint)pSVar34.Length) {
											pSVar24._size = uVar4 + 1;
											pSVar34[(int)uVar4].Item1 = (float)CONCAT22(auStack_140._2_2_,auStack_140._0_2_);
											pSVar34[(int)uVar4].Item2 = (float)auStack_140._4_4_;
											pSVar34[(int)uVar4].Item3 = (float)auStack_140._8_4_;
										}
										else {
											System_Collections_Generic_List<ValueTuple<float,_float,_float>>.AddWithResize(pSVar24,SVar81, *(MethodInfo_349C314 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
										}
										if (iVar50 < 1) {
											pSVar24 = pWStack_a8._views_5__17;
											if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar32 = Wardraft_Dev_GoreSeeThroughSelfTest.Distances;
											auStack_140._8_4_ = 0.0;
											auStack_140[0] = false;
											auStack_140[1] = false;
											auStack_140._2_2_ = 0;
											auStack_140._4_4_ = 0.0;
											System_ValueTuple<float,_float,_float>.ctor(auStack_140, (float)(iVar30 + 1000),fVar65,pSVar32[uVar44],  Method_System_ValueTuple<float,_float,_float>__ctor__);
											pMVar7 = Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_Add__;
											item.Item1._2_2_ = auStack_140._2_2_;
											item.Item1._0_2_ = auStack_140._0_2_;
											item.Item2 = (float)auStack_140._4_4_;
											item.Item3 = (float)auStack_140._8_4_;
											pSVar34 = pSVar24._items;
											pSVar24._version = pSVar24._version + 1;
											uVar4 = pSVar24._size;
											if (uVar4 < (uint)pSVar34.Length) {
												pSVar24._size = uVar4 + 1;
												pSVar34[(int)uVar4].Item1 = (float)CONCAT22(auStack_140._2_2_,auStack_140._0_2_);
												pSVar34[(int)uVar4].Item2 = (float)auStack_140._4_4_;
												pSVar34[(int)uVar4].Item3 = (float)auStack_140._8_4_;
											}
											else {
												System_Collections_Generic_List<ValueTuple<float,_float,_float>>.AddWithResize(pSVar24,item, *(MethodInfo_349C314 **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70));
											}
										}
										if ((pWStack_a8._vr_5__14).full == false) {
											iVar14 = 0x1e;
										}
										else {
											if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar14 = Wardraft_Dev_GoreSeeThroughSelfTest.YawStep;
										}
										iVar30 = iVar14 + iVar30;
									} while (iVar30 < 0x168);
									uVar4 = (uint)pSVar51.Length;
									uVar33 = (ulong)uVar4;
									uVar52 = uVar52 + 1;
								} while ((long)uVar52 < (long)(int)uVar4);
							}
							uVar44 = uVar44 + 1;
						}
						__this_02 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_bool[]>_TypeInfo);
						System_Collections_Generic_Dictionary<int,_object>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<int,_bool[]>__ctor__);
						pWStack_a8._baseline_5__18 = __this_02;
						func_0x026009b8(&pWStack_a8._baseline_5__18,__this_02);
						pUVar42 = pWStack_a8._hb_5__15;
						if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar35 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
						UVar80 = UnityEngine_Transform.TransformPoint(pUVar42,(pWVar35.Center).x,(pWVar35.Center).y,(pWVar35.Center).z);
						(pWStack_a8._headC_5__19).x = UVar80.x;
						(pWStack_a8._headC_5__19).y = UVar80.y;
						(pWStack_a8._headC_5__19).z = UVar80.z;
						pUVar42 = pWStack_a8._hb_5__15;
						pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
						uVar54 = 0;
						UVar80 = UnityEngine_Transform.TransformDirection(pUVar42,(pUVar36.backVector).x,(pUVar36.backVector).y, (pUVar36.backVector).z);
						pWVar10 = pWStack_a8;
						fVar71 = UVar80.z;
						fVar65 = UVar80.x;
						(pWStack_a8._fwd0_5__20).x = fVar65;
						(pWStack_a8._fwd0_5__20).z = fVar71;
						(pWStack_a8._fwd0_5__20).y = 0.0;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fVar65 = SQRT(fVar71 * fVar71 + fVar65 * fVar65 + 0.0);
						pUVar1 = &pWVar10._fwd0_5__20;
						if (fVar65 <= 1e-05) {
							pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar56._0_4_ = (pUVar36.zeroVector).x;
							uVar56._4_4_ = (pUVar36.zeroVector).y;
							fVar65 = (pUVar36.zeroVector).z;
						}
						else {
							uVar53 = pUVar1.x;
							uVar58 = pUVar1.y;
							uVar56 = CONCAT44((float)uVar58 / fVar65,(float)uVar53 / fVar65);
							fVar65 = (pWVar10._fwd0_5__20).z / fVar65;
						}
						pUVar1.x = (float)(int)uVar56;
						pUVar1.y = (float)(int)((ulong)uVar56 >> 0x20);
						(pWVar10._fwd0_5__20).z = fVar65;
						System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.GetEnumerator(auStack_178,__this_01,  Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_GetEnumerator__);
						auStack_140._8_4_ = (undefined4)auStack_178._8_8_;
						auStack_140._12_4_ = SUB84(auStack_178._8_8_,4);
						auStack_140._0_2_ = (undefined2)auStack_178._0_4_;
						auStack_140._2_2_ = SUB42(auStack_178._0_4_,2);
						auStack_140._4_4_ = auStack_178._4_4_;
						uStack_128 = uStack_160;
						stack0xfffffffffffffed0 = pSStack_168;
						uStack_118 = uStack_150;
						pSStack_120 = pSStack_158;
						uStack_110 = uStack_148;
						(pWStack_a8.__7__wrap20)._current.loose = (bool)(undefined1)uStack_148;
						(pWStack_a8.__7__wrap20)._current.body = (bool)uStack_148._1_1_;
						*(undefined6 *)&(pWStack_a8.__7__wrap20)._current.field_0x22 = uStack_148._2_6_;
						(pWStack_a8.__7__wrap20)._current.mask = uStack_160;
						(pWStack_a8.__7__wrap20)._current.name = pSStack_168;
						(pWStack_a8.__7__wrap20)._current.slicedBy = uStack_150;
						*(System_String_o **)&(pWStack_a8.__7__wrap20)._current.half = pSStack_158;
						(pWStack_a8.__7__wrap20)._index = auStack_178._8_4_;
						(pWStack_a8.__7__wrap20)._version = auStack_178._12_4_;
						(pWStack_a8.__7__wrap20)._list = CONCAT44(auStack_178._4_4_,auStack_178._0_4_);
						in_d2 = pSStack_158;
						func_0x026009b8(&pWStack_a8.__7__wrap20,0);
						this = pWStack_a8;
		LAB_0295e9f4:
						this.__1__state = -5;
		LAB_0295ea2c:
						bVar11 = System_Collections_Generic_List_Enumerator<GoreSeeThroughSelfTest_State>.MoveNext(&this.__7__wrap20,  Method_System_Collections_Generic_List_Enumerator<GoreSeeThroughSelfTest_State>_MoveNext__);
						if (bVar11) {
							pSVar19 = (pWStack_a8.__7__wrap20)._current.name;
							mask = (pWStack_a8.__7__wrap20)._current.mask;
							uVar55._0_4_ = (pWStack_a8.__7__wrap20)._current.half;
							uVar55._4_4_ = *(undefined4 *)&(pWStack_a8.__7__wrap20)._current.field_0x14;
							uVar39 = (pWStack_a8.__7__wrap20)._current.slicedBy;
							uVar44._0_1_ = (pWStack_a8.__7__wrap20)._current.loose;
							uVar44._1_1_ = (pWStack_a8.__7__wrap20)._current.body;
							uVar44._2_6_ = *(undefined6 *)&(pWStack_a8.__7__wrap20)._current.field_0x22;
							if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
							}
							bVar11 = System_String.IsNullOrEmpty(Wardraft_Dev_GoreSeeThroughSelfTest.Only);
							if (!bVar11) goto code_r0x0295ea8c;
							goto LAB_0295eb20;
						}
						Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally3(pWStack_a8,method_02);
						(pWStack_a8.__7__wrap20)._current.loose = false;
						(pWStack_a8.__7__wrap20)._current.body = false;
						*(undefined6 *)&(pWStack_a8.__7__wrap20)._current.field_0x22 = 0;
						(pWStack_a8.__7__wrap20)._current.mask = 0;
						(pWStack_a8.__7__wrap20)._current.name = 0x0;
						(pWStack_a8.__7__wrap20)._current.slicedBy = 0;
						*(undefined8 *)&(pWStack_a8.__7__wrap20)._current.half = 0;
						(pWStack_a8.__7__wrap20)._index = 0;
						(pWStack_a8.__7__wrap20)._version = 0;
						(pWStack_a8.__7__wrap20)._list = 0x0;
						pWStack_a8._hb_5__15 = 0x0;
						func_0x026009b8(&pWStack_a8._hb_5__15,0);
						pWStack_a8._cam_5__16 = 0x0;
						func_0x026009b8(&pWStack_a8._cam_5__16,0);
						pWStack_a8._views_5__17 = 0x0;
						func_0x026009b8(&pWStack_a8._views_5__17,0);
						pWStack_a8._baseline_5__18 = 0x0;
						func_0x026009b8(&pWStack_a8._baseline_5__18,0);
						(pWStack_a8._headC_5__19).x = 0.0;
						(pWStack_a8._headC_5__19).y = 0.0;
						*(undefined8 *)&(pWStack_a8._headC_5__19).z = 0;
						(pWStack_a8._fwd0_5__20).y = 0.0;
						(pWStack_a8._fwd0_5__20).z = 0.0;
					}
					*(undefined8 *)&(pWStack_a8._vr_5__14).mask = 0;
					(pWStack_a8._vr_5__14).name = 0x0;
					*(undefined8 *)&(pWStack_a8._vr_5__14).full = 0;
					(pWStack_a8._vr_5__14).hat = 0x0;
				} while( true );
			}
		}
		if (pWStack_a8._r_5__2 != null) {
			System_Text_StringBuilder.AppendLine(pWStack_a8._r_5__2,"  FAIL  the player model (editor only)");
			pWStack_a8._fails_5__3 = pWStack_a8._fails_5__3 + 1;
			Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36.<>m__Finally1(pWStack_a8,method_00);
			return false;
		}
		ThrowNullReferenceException();
		code_r0x0295ea8c:
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar25 = Wardraft_Dev_GoreSeeThroughSelfTest.Only;
		in_x2 = 0x0;
		pSVar26 = System_String.Split(pSVar25,0x2c,0);
		uVar4 = (uint)pSVar26.Length;
		this = pWStack_a8;
		if (0 < (int)uVar4) {
			bVar41 = 0;
			uVar13 = 0;
			do {
				pSVar25 = pSVar26[(int)uVar13];
				if (0 < pSVar25._stringLength) {
					in_x2 = 0x0;
					bVar11 = System_String.Contains(pSVar19,pSVar25);
					bVar41 = bVar41 | bVar11;
				}
				uVar4 = (uint)pSVar26.Length;
				uVar13 = uVar13 + 1;
			} while ((int)uVar13 < (int)uVar4);
			this = pWStack_a8;
			if (bVar41 != 0) {
		LAB_0295eb20:
				pUVar22 = pWStack_a8._model_5__6;
				pWVar45 = pWStack_a8._view_5__11;
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreSeeThroughSelfTest.KillModel(pUVar22,pWVar45,in_x2);
				pUVar22 =  Wardraft_Dev_GoreSeeThroughSelfTest.<Scan>g__Spawn_36_0(&uStack_b8,&pWStack_a8._view_5__11,&pWStack_a8.__8__1, &pWStack_a8.__8__2);
				pWStack_a8._model_5__6 = pUVar22;
				func_0x026009b8();
				if ((int)uVar55 != 0) {
					Wardraft_Combat_Gore_GoreHeadView.SetHalfFace(pWStack_a8._view_5__11,(int)uVar55,false);
				}
				if (uVar39 == 0) {
					Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_a8._view_5__11,mask,true);
				}
				else {
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar35 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					fVar65 = (pWVar35.Center).x;
					fVar71 = (pWVar35.Center).y;
					fVar72 = (pWVar35.Center).z;
					pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar79 = (pUVar36.rightVector).x;
					fVar78 = (pUVar36.rightVector).y;
					fVar77 = (pUVar36.rightVector).z;
					if (cRam0000000005e091e5 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e091e5 = '\x01';
						pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					UVar80.x = fVar65 + fVar79 * 0.1;
					UVar80.y = fVar71 + fVar78 * 0.1;
					UVar80.z = fVar72 + fVar77 * 0.1;
					in_d2 = 0x0;
					WStack_c0 = Wardraft_Combat_Gore_GoreHit.Make(2,40.0,UVar80,pUVar36.leftVector);
					in_x4 = 0x0;
					Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_a8._view_5__11,mask,&WStack_c0,true);
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pUVar16 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_a8._view_5__11);
				if ((uVar44 & 1) == 0) {
					if (mask == 0x1000000000) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar11 = UnityEngine_Object.op_Inequality(pUVar16,null);
						if (bVar11) {
							UnityEngine_Rigidbody.set_isKinematic(pUVar16,true);
							pUVar42 = UnityEngine_Component.get_transform(pUVar16);
							uVar67 = (pWStack_a8.__8__1).at.x;
							uVar69 = (pWStack_a8.__8__1).at.y;
							fVar65 = (pWStack_a8.__8__1).at.z;
							pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
							uVar73 = (pUVar36.upVector).x;
							uVar75 = (pUVar36.upVector).y;
							fVar71 = (pUVar36.upVector).z;
							if (cRam0000000005e091e6 == '\0') {
								func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
								cRam0000000005e091e6 = '\x01';
								pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
							}
							uVar60 = (pUVar36.rightVector).x;
							uVar63 = (pUVar36.rightVector).y;
							fVar72 = (pUVar36.rightVector).z;
							uVar56 = NEON_fmov(0x40400000,4);
							UVar82.x = (float)uVar67 + (float)uVar73 * (float)uVar56 + (float)uVar60 + (float)uVar60;
							UVar82.z = fVar65 + fVar71 * 3.0 + fVar72 + fVar72;
							UVar82.y = (float)uVar69 + (float)uVar75 * (float)((ulong)uVar56 >> 0x20) + (float)uVar63 + (float)uVar63;
							in_d2 = 0x0;
							UnityEngine_Transform.set_position(pUVar42,UVar82);
						}
					}
					fStack_1d4 = (pWStack_a8._headC_5__19).x;
					fStack_1d8 = (pWStack_a8._headC_5__19).y;
					fStack_1dc = (pWStack_a8._headC_5__19).z;
					fStack_22c = (pWStack_a8._fwd0_5__20).x;
					fStack_230 = (pWStack_a8._fwd0_5__20).y;
					fVar65 = (pWStack_a8._fwd0_5__20).z;
					bVar11 = true;
				}
				else {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Equality(pUVar16,null);
					if (bVar11) {
						pSVar15 = pWStack_a8._r_5__2;
						pSVar19 = System_String.Concat("  FAIL  ",pSVar19,": no loose head");
						in_x2 = 0x0;
						System_Text_StringBuilder.AppendLine(pSVar15,pSVar19);
						pWStack_a8._fails_5__3 = pWStack_a8._fails_5__3 + 1;
						this = pWStack_a8;
						goto LAB_0295ea2c;
					}
					UnityEngine_Rigidbody.set_isKinematic(pUVar16,true);
					pUVar42 = UnityEngine_Component.get_transform(pUVar16);
					uVar68 = (pWStack_a8.__8__1).at.x;
					uVar70 = (pWStack_a8.__8__1).at.y;
					fVar65 = (pWStack_a8.__8__1).at.z;
					pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar74 = (pUVar36.upVector).x;
					uVar76 = (pUVar36.upVector).y;
					fVar71 = (pUVar36.upVector).z;
					if (cRam0000000005e091e6 == '\0') {
						func_0x02600a0c(&UnityEngine_Vector3_TypeInfo);
						cRam0000000005e091e6 = '\x01';
						pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
					}
					uVar61 = (pUVar36.rightVector).x;
					uVar64 = (pUVar36.rightVector).y;
					fVar72 = (pUVar36.rightVector).z;
					uVar56 = NEON_fmov(0x40400000,4);
					value.x = (float)uVar68 + (float)uVar74 * (float)uVar56 + (float)uVar61 + (float)uVar61;
					value.z = fVar65 + fVar71 * 3.0 + fVar72 + fVar72;
					value.y = (float)uVar70 + (float)uVar76 * (float)((ulong)uVar56 >> 0x20) + (float)uVar64 + (float)uVar64;
					UnityEngine_Transform.set_position(pUVar42,value);
					pUVar42 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(pWStack_a8._view_5__11);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar11 = UnityEngine_Object.op_Inequality(pUVar42,null);
					if (bVar11) {
						pUVar42 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(pWStack_a8._view_5__11);
					}
					else {
						pUVar42 = UnityEngine_Component.get_transform(pUVar16);
					}
					if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar35 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
					UVar80 = UnityEngine_Transform.TransformPoint(pUVar42,(pWVar35.Center).x,(pWVar35.Center).y,(pWVar35.Center).z);
					fStack_1dc = UVar80.z;
					fStack_1d8 = UVar80.y;
					fStack_1d4 = UVar80.x;
					pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
					UVar80 = UnityEngine_Transform.TransformDirection(pUVar42,(pUVar36.backVector).x,(pUVar36.backVector).y, (pUVar36.backVector).z);
					fVar65 = UVar80.z;
					fStack_22c = UVar80.x;
					fStack_230 = 0.0;
					if (fVar65 * fVar65 + fStack_22c * fStack_22c + 0.0 < 0.0001) {
						pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_22c = (pUVar36.forwardVector).x;
						fStack_230 = (pUVar36.forwardVector).y;
						fVar65 = (pUVar36.forwardVector).z;
					}
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_d2 = 0x0;
					fVar71 = SQRT(fVar65 * fVar65 + fStack_230 * fStack_230 + fStack_22c * fStack_22c);
					if (fVar71 <= 1e-05) {
						bVar11 = false;
						pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
						fStack_22c = (pUVar36.zeroVector).x;
						fStack_230 = (pUVar36.zeroVector).y;
						fVar65 = (pUVar36.zeroVector).z;
					}
					else {
						fStack_22c = fStack_22c / fVar71;
						in_d2 = 0x0;
						fStack_230 = fStack_230 / fVar71;
						fVar65 = fVar65 / fVar71;
						bVar11 = false;
					}
				}
				pSVar24 = pWStack_a8._views_5__17;
				if (pSVar24 == null) goto LAB_0295fe44;
				iVar30 = 0;
				iVar50 = 0;
				iStack_23c = -1;
				iStack_21c = 0;
				uStack_260 = 0;
				uStack_258 = 0;
				iStack_214 = 0;
				pSStack_250 = 0x0;
				pUStack_248 = 0x0;
				goto LAB_0295f224;
			}
		}
		goto LAB_0295ea2c;
		LAB_0295f224:
		uVar54 = (undefined4)((ulong)in_d2 >> 0x20);
		if (pSVar24._size <= iVar50) {
			pSVar25 = "";
			if (-1 < iStack_23c) {
				pSVar18 = func_0x02600adc(object___TypeInfo,4);
				SVar81 = System_Collections_Generic_List<ValueTuple<float,_float,_float>>.get_Item(pWStack_a8._views_5__17,iStack_23c,  Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_get_Item__);
				uVar56 = CONCAT44(uVar54,SVar81.Item3);
				uVar54 = FUN_05699b10(SVar81.Item1,0x447a0000,uVar56);
				uVar59 = (undefined4)((ulong)uVar56 >> 0x20);
				auStack_140._0_2_ = (undefined2)uVar54;
				auStack_140._2_2_ = (undefined2)((uint)uVar54 >> 0x10);
				pIVar27 = func_0x02600b74(float_TypeInfo,auStack_140);
				pSVar18[0] = pIVar27;
				func_0x026009b8(pSVar18.m_Items,pIVar27);
				SVar81 = System_Collections_Generic_List<ValueTuple<float,_float,_float>>.get_Item(pWStack_a8._views_5__17,iStack_23c,  Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_get_Item__);
				pSVar25 = " (worst at yaw {0}{1} pitch {2} {3} m)";
				uVar56 = CONCAT44(uVar59,SVar81.Item3);
				uVar54 = 0;
				ppSVar2 = &"";
				if (1000.0 <= SVar81.Item1) {
					ppSVar2 = &" neck-aim";
				}
				pSVar49 = *ppSVar2;
				uVar59 = (undefined4)((ulong)uVar56 >> 0x20);
				pSVar18[1] = pSVar49;
				func_0x026009b8(pSVar18.m_Items + 1,pSVar49);
				SVar81 = System_Collections_Generic_List<ValueTuple<float,_float,_float>>.get_Item(pWStack_a8._views_5__17,iStack_23c,  Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_get_Item__);
				uVar56 = CONCAT44(uVar54,SVar81.Item2);
				auStack_140._0_2_ = SVar81.Item2._0_2_;
				auStack_140._2_2_ = SVar81.Item2._2_2_;
				pIVar27 =  func_0x02600b74(SVar81.Item1,uVar56,CONCAT44(uVar59,SVar81.Item3),float_TypeInfo, auStack_140);
				uVar54 = (undefined4)((ulong)uVar56 >> 0x20);
				pSVar18[2] = pIVar27;
				func_0x026009b8(pSVar18.m_Items + 2,pIVar27);
				SVar81 = System_Collections_Generic_List<ValueTuple<float,_float,_float>>.get_Item(pWStack_a8._views_5__17,iStack_23c,  Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_get_Item__);
				auStack_178._0_4_ = SVar81.Item3;
				pIVar27 =  func_0x02600b74(SVar81.Item1,CONCAT44(uVar54,SVar81.Item2),float_TypeInfo, auStack_178);
				pSVar18[3] = pIVar27;
				func_0x026009b8(pSVar18.m_Items + 3,pIVar27);
				pSVar25 = System_String.Format(pSVar25,pSVar18);
			}
			if (iStack_21c != 0) {
				pWStack_a8._fails_5__3 = pWStack_a8._fails_5__3 + 1;
			}
			pSVar15 = pWStack_a8._r_5__2;
			pSVar18 = func_0x02600adc(object___TypeInfo,0xc);
			pSVar49 = "  {0}  {1} / {2}: {3} views ({4} inside the torso skipped), see-through pixels worst {5}, {6} view(s) with any, total {7}{8}; sub-pixel outline specks (under 75% background at 4x4 samples) {9}; background past REMOVED parts only (the outline of what is left) {10} px [{11} tris]";
			ppSVar2 = &"PASS";
			if (iStack_21c != 0) {
				ppSVar2 = &"FAIL";
			}
			pSVar48 = *ppSVar2;
			if ((pSVar48 != null) && (lVar43 = func_0x02600b70(pSVar48,(((pSVar18.obj).klass)._1).element_class), lVar43 == 0))
			{
				uVar56 = func_0x02600cac();
				FUN_02600b5c(uVar56,0);
			}
			pSVar18[0] = pSVar48;
			func_0x026009b8(pSVar18.m_Items,pSVar48);
			pSVar48 = (pWStack_a8._vr_5__14).name;
			if ((pSVar48 != null) && (lVar43 = func_0x02600b70(pSVar48,(((pSVar18.obj).klass)._1).element_class), lVar43 == 0))
			{
				uVar56 = func_0x02600cac();
				FUN_02600b5c(uVar56,0);
			}
			pSVar18[1] = pSVar48;
			func_0x026009b8(pSVar18.m_Items + 1,pSVar48);
			if ((pSVar19 != null) && (lVar43 = func_0x02600b70(pSVar19,(((pSVar18.obj).klass)._1).element_class), lVar43 == 0))
			{
				uVar56 = func_0x02600cac();
				FUN_02600b5c(uVar56,0);
			}
			pSVar18[2] = pSVar19;
			func_0x026009b8(pSVar18.m_Items + 2,pSVar19);
			auStack_140._0_4_ = pWStack_a8._views_5__17._size - (int)uStack_260;
			pIVar27 = func_0x02600b74(int_TypeInfo,auStack_140);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[3] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 3,pIVar27);
			auStack_178._0_4_ = (int)uStack_260;
			pIVar27 = func_0x02600b74(int_TypeInfo,auStack_178);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[4] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 4,pIVar27);
			iStack_1bc = iStack_21c;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1bc);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[5] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 5,pIVar27);
			iStack_1c0 = uStack_258._4_4_;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1c0);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[6] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 6,pIVar27);
			iStack_1c4 = (int)uStack_258;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1c4);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[7] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 7,pIVar27);
			if (pSVar25 != null) {
				lVar43 = func_0x02600b70(pSVar25,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[8] = pSVar25;
			func_0x026009b8(pSVar18.m_Items + 8,pSVar25);
			iStack_1c8 = iVar30;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1c8);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[9] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 9,pIVar27);
			iStack_1cc = iStack_214;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1cc);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[10] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 10,pIVar27);
			iStack_1d0 = pWStack_a8._view_5__11._ShownTriangles_k__BackingField;
			pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_1d0);
			if (pIVar27 != null) {
				lVar43 = func_0x02600b70(pIVar27,(((pSVar18.obj).klass)._1).element_class);
				if (lVar43 == 0) {
					uVar56 = func_0x02600cac();
					FUN_02600b5c(uVar56,0);
				}
			}
			pSVar18[0xb] = pIVar27;
			func_0x026009b8(pSVar18.m_Items + 0xb,pIVar27);
			pSVar25 = System_String.Format(pSVar49,pSVar18);
			System_Text_StringBuilder.AppendLine(pSVar15,pSVar25);
			if (iStack_21c != 0) {
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((pUStack_248 != null) && (pSVar25 = Wardraft_Dev_GoreSeeThroughSelfTest.ImageDir, pSVar25 != null)) {
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar25 = Wardraft_Dev_GoreSeeThroughSelfTest.ImageDir;
					}
					System_IO_Directory.CreateDirectory(pSVar25);
					uVar4 = (uint)pUStack_248.Length;
					if (0 < (long)((ulong)uVar4 << 0x20)) {
						uVar44 = 0;
						do {
							if (pSStack_250[uVar44] != false) {
								(&pUStack_248[0].rgba)[uVar44] = -0xff0100;
							}
							uVar44 = uVar44 + 1;
						} while ((long)uVar44 < (long)(int)uVar4);
					}
					pUVar47 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					UnityEngine_Texture2D.ctor(pUVar47,uStack_260._4_4_,uStack_260._4_4_,3,false);
					UnityEngine_Texture2D.SetPixels32(pUVar47,pUStack_248);
					UnityEngine_Texture2D.Apply(pUVar47);
					pSVar26 = func_0x02600adc(string___TypeInfo,5);
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar26[0] = Wardraft_Dev_GoreSeeThroughSelfTest.ImageDir;
					func_0x026009b8();
					pSVar26[1] = (pWStack_a8._vr_5__14).name;
					func_0x026009b8();
					pSVar26[2] = "_";
					func_0x026009b8();
					pSVar26[3] = pSVar19;
					func_0x026009b8(pSVar26.m_Items + 3,pSVar19);
					pSVar26[4] = ".png";
					func_0x026009b8();
					pSVar19 = System_String.Concat(pSVar26);
					bytes = UnityEngine_ImageConversion.EncodeToPNG(pUVar47);
					System_IO_File.WriteAllBytes(pSVar19,bytes);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.DestroyImmediate(pUVar47);
				}
			}
			pSVar15 = pWStack_a8._r_5__2;
			pSVar19 =  (*(pSVar15.klass.vtable)._3_ToString.methodPtr) (pSVar15,(pSVar15.klass.vtable)._3_ToString.method);
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField = pSVar19;
			func_0x026009b8(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields,pSVar19);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			lVar43 = lStack_108;
			pWStack_a8.__1__state = 1;
			if (lStack_108 != 0) {
				func_0x02291644(appWStack_100);
				FUN_025c48c0(lVar43);
			}
			return true;
		}
		SVar81 = System_Collections_Generic_List<ValueTuple<float,_float,_float>>.get_Item(pSVar24,iVar50,  Method_System_Collections_Generic_List<ValueTuple<float,_float,_float>>_get_Item__);
		fVar71 = SVar81.Item3;
		fVar72 = (float)func_0x05699be0(0.17 / fVar71);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar72 = (fVar72 + fVar72) * 57.29578;
		dVar66 = (double)(fVar72 * 20.0);
		dVar57 = (double)func_0x05699b50(dVar66,auStack_140);
		if (0.0 <= fVar72 * 20.0) {
			if (dVar57 == 0.5) {
				dVar57 = 1.0;
				goto LAB_0295f2f0;
			}
			dVar66 = (double)(long)(dVar66 + 0.5);
		}
		else if (dVar57 == -0.5) {
			dVar57 = -1.0;
		LAB_0295f2f0:
			dVar66 = (double)CONCAT44(auStack_140._4_4_,CONCAT22(auStack_140._2_2_,auStack_140._0_2_));
			if (((long)dVar66 & 1U) != 0) {
				dVar66 = dVar66 + dVar57;
			}
		}
		else {
			dVar66 = (double)(long)(dVar66 + -0.5);
		}
		uVar4 = 0x80000000;
		if (dVar66 != INFINITY) {
			uVar4 = (int)dVar66;
		}
		pUVar46 = pWStack_a8._rt_5__9;
		if (0x1ff < (int)uVar4) {
			uVar4 = 0x200;
		}
		if ((int)uVar4 < 0x81) {
			uVar4 = 0x80;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar12 = UnityEngine_Object.op_Equality(pUVar46,null);
		fVar77 = (float)FUN_05699b10(SVar81.Item1,0x447a0000);
		if (bVar12) {
		LAB_0295f3a8:
			pUVar46 = pWStack_a8._rt_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar46,null);
			if (bVar12) {
				UnityEngine_RenderTexture.Release(pWStack_a8._rt_5__9);
				pUVar46 = pWStack_a8._rt_5__9;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar46);
			}
			pUVar46 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
			UnityEngine_RenderTexture.ctor(pUVar46,uVar4,uVar4,0x18);
			UnityEngine_RenderTexture.set_antiAliasing(pUVar46,1);
			pWStack_a8._rt_5__9 = pUVar46;
			func_0x026009b8(&pWStack_a8._rt_5__9,pUVar46);
			pUVar47 = pWStack_a8._tex_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar12 = UnityEngine_Object.op_Inequality(pUVar47,null);
			if (bVar12) {
				pUVar47 = pWStack_a8._tex_5__10;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar47);
			}
			pUVar47 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
			in_x4 = 0x0;
			UnityEngine_Texture2D.ctor(pUVar47,uVar4,uVar4,3,false);
			pWStack_a8._tex_5__10 = pUVar47;
			func_0x026009b8(&pWStack_a8._tex_5__10,pUVar47);
		}
		else {
			pUVar46 = pWStack_a8._rt_5__9;
			uVar13 = (*(pUVar46.klass.vtable)._4_get_width.methodPtr) (pUVar46,(pUVar46.klass.vtable)._4_get_width.method);
			if (uVar13 != uVar4) goto LAB_0295f3a8;
		}
		UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__16,pWStack_a8._rt_5__9);
		UnityEngine_Camera.set_fieldOfView(pWStack_a8._cam_5__16,fVar72);
		UnityEngine_Camera.set_farClipPlane(pWStack_a8._cam_5__16,fVar71 + 1.0);
		UVar83 = UnityEngine_Quaternion.AngleAxis(fVar77,UnityEngine_Vector3.upVector);
		point.y = fStack_230;
		point.x = fStack_22c;
		point.z = fVar65;
		UVar80 = UnityEngine_Quaternion.op_Multiply(UVar83,point);
		pUVar36 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar77 = (pUVar36.upVector).y;
		fVar78 = (pUVar36.upVector).z;
		fVar79 = (pUVar36.upVector).x;
		axis.x = UVar80.z * fVar77 - UVar80.y * fVar78;
		axis.y = UVar80.x * fVar78 - UVar80.z * fVar79;
		axis.z = UVar80.y * fVar79 - UVar80.x * fVar77;
		UVar83 = UnityEngine_Quaternion.AngleAxis(-SVar81.Item2,axis);
		UVar80 = UnityEngine_Quaternion.op_Multiply(UVar83,UVar80);
		uVar54 = 0;
		fVar77 = fStack_1d8;
		fVar78 = fStack_1d4;
		fVar79 = fStack_1dc;
		if (1000.0 <= SVar81.Item1 && !(bool)(bVar11 ^ 1)) {
			pUVar42 = pWStack_a8._hb_5__15;
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar35 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			fVar77 = (pWVar35.Center).x;
			fVar78 = (pWVar35.Center).y;
			fVar79 = (pWVar35.Center).z;
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar37 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
			uVar54 = 0;
			UVar82 = UnityEngine_Transform.TransformPoint(pUVar42,fVar77 + (pWVar37.NeckAim).x,fVar78 + (pWVar37.NeckAim).y, fVar79 + (pWVar37.NeckAim).z);
			fVar79 = UVar82.z;
			fVar77 = UVar82.y;
			fVar78 = UVar82.x;
		}
		pUVar42 = UnityEngine_Component.get_transform(pWStack_a8._cam_5__16);
		value_00.z = fVar71 * UVar80.z + fVar79;
		value_00.y = fVar71 * UVar80.y + fVar77;
		value_00.x = fVar71 * UVar80.x + fVar78;
		UnityEngine_Transform.set_position(pUVar42,value_00);
		pUVar42 = UnityEngine_Component.get_transform(pWStack_a8._cam_5__16);
		worldPosition.y = fVar77;
		worldPosition.x = fVar78;
		worldPosition.z = fVar79;
		UnityEngine_Transform.LookAt(pUVar42,worldPosition);
		if (bVar11) {
			__this_03 = pWStack_a8._hb_5__15;
			pUVar42 = UnityEngine_Component.get_transform(pWStack_a8._cam_5__16);
			UVar80 = UnityEngine_Transform.get_position(pUVar42);
			UVar80 = UnityEngine_Transform.InverseTransformPoint(__this_03,UVar80);
			in_d2 = CONCAT44(uVar54,UVar80.z);
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar37 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
			if ((pWVar37.TorsoBox).x <= ABS(UVar80.x)) {
		LAB_0295f7f8:
				pSStack_c8 = 0x0;
				bVar12 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue( pWStack_a8._baseline_5__18,iVar50,(Il2CppObject **)&pSStack_c8,  Method_System_Collections_Generic_Dictionary<int,_bool[]>_TryGetValue__);
				if (!bVar12) {
					UnityEngine_GameObject.SetActive(pWStack_a8._model_5__6,false);
					UnityEngine_GameObject.SetActive(pWStack_a8._baseModel_5__7,true);
					pUVar23 = pWStack_a8._cam_5__16;
					pUVar46 = pWStack_a8._rt_5__9;
					pUVar47 = pWStack_a8._tex_5__10;
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSStack_c8 = Wardraft_Dev_GoreSeeThroughSelfTest.Grab(pUVar23,pUVar46,pUVar47,&pUStack_e0,in_x4);
					UnityEngine_GameObject.SetActive(pWStack_a8._baseModel_5__7,false);
					UnityEngine_GameObject.SetActive(pWStack_a8._model_5__6,true);
					System_Collections_Generic_Dictionary<int,_object>.set_Item( pWStack_a8._baseline_5__18,iVar50,&pSStack_c8.obj,  Method_System_Collections_Generic_Dictionary<int,_bool[]>_set_Item__);
				}
				goto LAB_0295f8dc;
			}
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar37 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
			}
			if ((UVar80.y <= -0.7) || ((pWVar37.TorsoBox).y <= UVar80.y)) goto LAB_0295f7f8;
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar37 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
			}
			if ((pWVar37.TorsoBox).z <= ABS(UVar80.z)) goto LAB_0295f7f8;
			uStack_260 = CONCAT44(uStack_260._4_4_,(int)uStack_260 + 1);
		}
		else {
			pSStack_c8 = 0x0;
		LAB_0295f8dc:
			pUVar23 = pWStack_a8._cam_5__16;
			pUVar46 = pWStack_a8._rt_5__9;
			pUVar47 = pWStack_a8._tex_5__10;
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bg1 = Wardraft_Dev_GoreSeeThroughSelfTest.Grab(pUVar23,pUVar46,pUVar47,&pUStack_d0,in_x4);
			position.y = fStack_1d8;
			position.x = fStack_1d4;
			position.z = fStack_1dc;
			uVar54 = 0;
			UVar80 = UnityEngine_Camera.WorldToScreenPoint(pWStack_a8._cam_5__16,position);
			if (fVar71 <= 0.05) {
				fVar71 = 0.05;
			}
			fVar77 = Wardraft_Dev_GoreSeeThroughSelfTest.HeadRadius;
			fVar72 = (float)func_0x05699b60(fVar72 * 0.5 * 0.017453292,0x3c8efa35,CONCAT44(uVar54,UVar80.z));
			in_d2 = 0x0;
			iVar14 = Wardraft_Dev_GoreSeeThroughSelfTest.Holes(bg1,pSStack_c8,uVar4,&pSStack_d8,UVar80.x,UVar80.y, ((fVar77 / fVar71) / fVar72) * (float)(int)uVar4 * 0.5,in_x4);
			if (iVar14 < 1) {
		LAB_0295fd8c:
				pWStack_a8._total_5__12 = pWStack_a8._total_5__12 + 1;
			}
			else {
				if (pSStack_d8 == null) {
		LAB_029607cc:
					ThrowNullReferenceException();
				}
				iVar14 = 0;
				lVar43 = 0x20;
				while( true ) {
					uVar13 = (uint)pSStack_d8.Length;
					uVar52 = lVar43 - 0x20;
					if ((long)(int)uVar13 <= (long)uVar52) break;
					if (pSStack_d8[lVar43 + -0x20] != false) {
						uVar13 = 0;
						if (uVar4 != 0) {
							uVar13 = (uint)uVar52 / uVar4;
						}
						pos.y = (float)(int)uVar13 + 0.5;
						pos.x = (float)(int)((uint)uVar52 - uVar13 * uVar4) + 0.5;
						pos.z = 0.0;
						UnityEngine_Camera.ScreenPointToRay(auStack_140,pWStack_a8._cam_5__16,pos);
						uVar8 = auStack_140._12_4_;
						uVar59 = auStack_140._8_4_;
						uVar54 = auStack_140._4_4_;
						fVar71 = (float)CONCAT22(auStack_140._2_2_,auStack_140._0_2_);
						uVar9 = auStack_140._16_4_;
						fVar72 = fStack_12c;
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
						}
						fVar77 = fStack_1d4 - fVar71;
						fVar78 = fStack_1d8 - (float)uVar54;
						fVar79 = fStack_1dc - (float)uVar59;
						fVar62 = fVar79 * fVar72 + fVar77 * (float)uVar8 + fVar78 * (float)uVar9;
						if (fVar62 <= 0.0) {
							fVar62 = 0.0;
						}
						fVar77 = fVar77 - (float)uVar8 * fVar62;
						fVar78 = fVar78 - (float)uVar9 * fVar62;
						fVar79 = fVar79 - fVar72 * fVar62;
						in_d2 = 0x0;
						if (SQRT(fVar79 * fVar79 + fVar77 * fVar77 + fVar78 * fVar78) <= Wardraft_Dev_GoreSeeThroughSelfTest.HeadRayRadius) {
							pUVar42 = pWStack_a8._hb_5__15;
							pWVar45 = pWStack_a8._view_5__11;
							if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
							}
							UStack_190.m_Origin.y = (float)uVar54;
							UStack_190.m_Origin.z = (float)uVar59;
							UStack_190.m_Direction.x = (float)uVar8;
							UStack_190.m_Direction.y = (float)uVar9;
							UStack_190.m_Direction.z = fVar72;
							WStack_1b8.name = pSVar19;
							WStack_1b8.mask = mask;
							WStack_1b8._16_8_ = uVar55;
							WStack_1b8.slicedBy = uVar39;
							WStack_1b8._32_8_ = uVar44;
							UStack_190.m_Origin.x = fVar71;
							bVar12 = Wardraft_Dev_GoreSeeThroughSelfTest.PastRemovedOnly(&UStack_190,pUVar42,&WStack_1b8,pWVar45,in_x4);
							if (bVar12) {
								pSStack_d8[lVar43 + -0x20] = false;
								iStack_214 = iStack_214 + 1;
							}
							else {
								iVar14 = iVar14 + 1;
							}
						}
						else {
							pSStack_d8[lVar43 + -0x20] = false;
						}
					}
					lVar43 = lVar43 + 1;
					if (pSStack_d8 == null) goto LAB_029607cc;
				}
				if (iVar14 < 1) goto LAB_0295fd8c;
				pUVar46 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				iVar14 = uVar4 << 2;
				UnityEngine_RenderTexture.ctor(pUVar46,iVar14,iVar14,0x18);
				UnityEngine_RenderTexture.set_antiAliasing(pUVar46,1);
				pUVar47 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
				in_x4 = 0x0;
				UnityEngine_Texture2D.ctor(pUVar47,iVar14,iVar14,3,false);
				UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__16,pUVar46);
				pUVar23 = pWStack_a8._cam_5__16;
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreSeeThroughSelfTest.Grab(pUVar23,pUVar46,pUVar47,&pUStack_e8,in_x4);
				UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__16,pWStack_a8._rt_5__9);
				uVar13 = (uint)pSStack_d8.Length;
				if ((long)((ulong)uVar13 << 0x20) < 1) {
					iVar14 = 0;
				}
				else {
					iVar14 = 0;
					uVar52 = 0;
					do {
						if (pSStack_d8[uVar52] != false) {
							uVar5 = 0;
							if (uVar4 != 0) {
								uVar5 = (uint)uVar52 / uVar4;
							}
							lVar43 = 0;
							iVar40 = 0;
							do {
								lVar28 = 0;
								in_x4 =  (ulong)((((uint)uVar52 - uVar5 * uVar4) + (uVar5 * 4 + (int)lVar43) * uVar4) * 4);
								lVar29 = 4;
								do {
									uVar3 = *(uint *)((long)&pUStack_e8[0].rgba + (((long)(in_x4 + lVar28) << 0x20) >> 0x1e));
									lVar28 = lVar28 + 1;
									lVar29 = lVar29 + -1;
									iVar40 = iVar40 + (uint)(0xf0 < (uVar3 >> 0x10 & 0xff) && (0xf0 < (uVar3 & 0xff) && (uVar3 & 0xff00) < 0xe01));
								} while (lVar29 != 0);
								lVar43 = lVar43 + 1;
							} while (lVar43 != 4);
							if (iVar40 < 0xc) {
								iVar30 = iVar30 + 1;
								pSStack_d8[uVar52] = false;
							}
							else {
								iVar14 = iVar14 + 1;
							}
						}
						uVar52 = uVar52 + 1;
					} while ((long)uVar52 < (long)(int)uVar13);
				}
				UnityEngine_RenderTexture.Release(pUVar46);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.DestroyImmediate(pUVar46);
				UnityEngine_Object.DestroyImmediate(pUVar47);
				pWStack_a8._total_5__12 = pWStack_a8._total_5__12 + 1;
				if (0 < iVar14) {
					uStack_258 = CONCAT44(uStack_258._4_4_ + 1,iVar14 + (int)uStack_258);
				}
			}
			if (iStack_21c < iVar14) {
				uStack_260 = CONCAT44(uVar4,(int)uStack_260);
				pSStack_250 = pSStack_d8;
				pUStack_248 = pUStack_d0;
				iStack_23c = iVar50;
				iStack_21c = iVar14;
			}
		}
		pSVar24 = pWStack_a8._views_5__17;
		iVar50 = iVar50 + 1;
		if (pSVar24 == null) {
		LAB_0295fe44:
			ThrowNullReferenceException();
		}
		goto LAB_0295f224;
	}

	private void <>m__Finally1()
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_Action_string__o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_RenderTexture_o *pUVar7;
		UnityEngine_Texture2D_o *pUVar8;
		System_Text_StringBuilder_o *pSVar9;
		Wardraft_Combat_Gore_GoreHeadView_o *view;
		float fVar10;
		int iStack_34;

		this.__1__state = -1;
		fVar10 = this._budgetWas_5__4;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Combat_Gore_GoreHeadView.CombineBudgetMs = fVar10;
		Wardraft_Arsenal_GorePackEntitlement.ForceActive = this._forceWas_5__5;
		pUVar6 = this._model_5__6;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		view = 0x0;
		if (bVar2) {
			if (this._model_5__6 == null) goto LAB_029614d4;
			method_00 = Method_UnityEngine_GameObject_GetComponentInChildren<GoreHeadView>__;
			view =  UnityEngine_GameObject.GetComponentInChildren<object>(this._model_5__6,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GoreHeadView>__);
		}
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_GoreSeeThroughSelfTest.KillModel(pUVar6,view,method_00);
		pUVar6 = this._baseModel_5__7;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._baseModel_5__7;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar6);
		}
		pUVar6 = this._cGo_5__8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._cGo_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar6);
		}
		pUVar7 = this._rt_5__9;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
		if (bVar2) {
			if (this._rt_5__9 == null) goto LAB_029614d4;
			UnityEngine_RenderTexture.Release(this._rt_5__9);
			pUVar7 = this._rt_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar7);
		}
		pUVar8 = this._tex_5__10;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
		if (bVar2) {
			pUVar8 = this._tex_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DestroyImmediate(pUVar8);
		}
		pSVar9 = this._r_5__2;
		pSVar3 = "ALL PASSED";
		if (this._fails_5__3 != 0) {
			iStack_34 = this._fails_5__3;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar3 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar9 != null) {
			System_Text_StringBuilder.AppendLine(pSVar9,pSVar3);
			pSVar9 = this._r_5__2;
			if (pSVar9 != null) {
				pSVar3 =  (*(pSVar9.klass.vtable)._3_ToString.methodPtr) (pSVar9,(pSVar9.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField = pSVar3;
				func_0x026009b8(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields,pSVar3);
				iVar1 = this._fails_5__3;
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
				Wardraft_Dev_GoreSeeThroughSelfTest._Failures_k__BackingField = iVar1;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
				}
				pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
				pSVar5 = this.done;
				if (pSVar5 != null) {
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					(*(code *)pSVar5.invoke_impl) (pSVar5.method_code, Wardraft_Dev_GoreSeeThroughSelfTest. _LastReport_k__BackingField,pSVar5.method);
				}
				return;
			}
		}
		LAB_029614d4:
		ThrowNullReferenceException();
	}

	private void <>m__Finally2()
	{
		this.__1__state = -3;
		return;
	}

	private void <>m__Finally3()
	{
		this.__1__state = -4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36_System_Collections_IEnumerator_Reset__);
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
private sealed class GoreSeeThroughSelfTest.<Test>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 978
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
		System_String_o *pSVar3;
		bool bVar4;
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar5;
		Il2CppObject *__this_00;
		System_Collections_IEnumerator_o *pSVar6;
		VirtualInvokeData *pVVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		UnityEngine_Vector3_StaticFields *pUVar8;
		System_Collections_IEnumerator_c *pSVar9;
		ulong uVar10;
		int *piVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		UnityEngine_Vector3_o at;

		iVar1 = this.__1__state;
		if (iVar1 == 2) {
			this.__1__state = -1;
		}
		else {
			if (iVar1 != 1) {
				if (iVar1 == 0) {
					this.__1__state = -1;
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
					Wardraft_Dev_GoreSeeThroughSelfTest._Running_k__BackingField = true;
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
					}
					pWVar5.static_fields._Failures_k__BackingField = 0;
					pSVar3 = "";
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
					}
					pWVar5.static_fields._LastReport_k__BackingField = pSVar3;
					func_0x026009b8(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields,pSVar3);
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
			pUVar8 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar12 = (pUVar8.upVector).x;
			fVar13 = (pUVar8.upVector).y;
			fVar14 = (pUVar8.upVector).z;
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_01;
			}
			at.y = fVar13 * 400.0;
			at.x = fVar12 * 400.0;
			at.z = fVar14 * 400.0;
			pSVar6 = Wardraft_Dev_GoreSeeThroughSelfTest.Scan(at,0x0,method);
			this._e_5__2 = pSVar6;
			func_0x026009b8();
		}
		pSVar6 = this._e_5__2;
		pSVar9 = pSVar6.klass;
		uVar2._0_1_ = (pSVar9._2).rank;
		uVar2._1_1_ = (pSVar9._2).minimumAlignment;
		uVar10 = (ulong)uVar2;
		if (uVar10 != 0) {
			piVar11 = &((pSVar9._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
					pVVar7 = pSVar9.vtable + *piVar11;
					goto LAB_029617bc;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029617bc:
		uVar10 = (*pVVar7.methodPtr)(pSVar6,pVVar7.method);
		if ((uVar10 & 1) == 0) {
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo);
			}
			bVar4 = false;
			Wardraft_Dev_GoreSeeThroughSelfTest._Running_k__BackingField = false;
		}
		else {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 2;
			bVar4 = true;
		}
		return bVar4;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_GoreSeeThroughSelfTest_<Test>d__13_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class GoreSeeThroughSelfTest : MonoBehaviour // TypeDefIndex: 979
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	public static readonly float[] Distances; // 0x10
	public static int YawStep; // 0x18
	public static int[] Pitches; // 0x20
	public static Vector3 NeckAim; // 0x28
	public static string ImageDir; // 0x38
	public static string Only; // 0x40
	public static float HeadRadius; // 0x48
	public static float HeadRayRadius; // 0x4C
	public static Vector3 TorsoBox; // 0x50
	public static bool AllCosmetics; // 0x5C
	public static bool DefaultOnly; // 0x5D
	public static bool SkipDefault; // 0x5E
	private const string HatDir = "Assets/Art/Cosmetics/Prefabs/";
	private static readonly string[] Hats; // 0x60
	private static readonly Dictionary<int, Material> maskMats; // 0x68
	[TupleElementNames(new[] { "v", "t" })]
	private static List<ValueTuple<Vector3[], int[]>> intactTris; // 0x70
	public static float NeckTopY; // 0x78
	public static float NeckRadius; // 0x7C
	public static Vector2 NeckAxis; // 0x80

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_GoreSeeThroughSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreSeeThroughSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreSeeThroughSelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_GoreSeeThroughSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_GoreSeeThroughSelfTest._Running_k__BackingField = value;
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

		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_GoreSeeThroughSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_GoreSeeThroughSelfTest.Test( Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo,method);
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

	[IteratorStateMachine(typeof(GoreSeeThroughSelfTest.<Test>d__13))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_GoreSeeThroughSelfTest_<Test>d__13_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		return __this_00;
	}

	public static List<GoreSeeThroughSelfTest.Variant> Variants()
	{
		ushort uVar1;
		MethodInfo *pMVar2;
		uint uVar3;
		System_Collections_Generic_List_GoreSeeThroughSelfTest_Variant__o *this;
		System_Collections_Generic_IEnumerable_int__o *pSVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		Wardraft_Dev_GoreSeeThroughSelfTest_Variant_array *pWVar8;
		Wardraft_Dev_GoreSeeThroughSelfTest_StaticFields *pWVar9;
		System_Collections_Generic_IEnumerable_int__c *pSVar10;
		long lVar11;
		System_String_array *pSVar12;
		ulong uVar13;
		ulong uVar14;
		int *piVar15;
		System_String_o *pSVar16;
		System_String_o *pSStack_f0;
		ulong uStack_e8;
		System_String_o *pSStack_e0;
		undefined8 uStack_d8;
		System_String_o *pSStack_d0;
		ulong uStack_c8;
		System_String_o *pSStack_c0;
		bool bStack_b8;
		undefined7 uStack_b7;
		Wardraft_Dev_GoreSeeThroughSelfTest_Variant_o WStack_b0;
		System_String_o *pSStack_90;
		ulong uStack_88;
		System_String_o *pSStack_80;
		bool bStack_78;
		undefined7 uStack_77;
		Wardraft_Dev_GoreSeeThroughSelfTest_Variant_o WStack_70;

		this =  func_0x02600c80(System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_TypeInfo);
		System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.ctor(this, Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>__ctor__);
		pSStack_f0 = "default";
		pSStack_e0 = 0x0;
		uStack_d8 = 0;
		uStack_e8 = 0;
		func_0x026009b8(&pSStack_f0);
		pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
		uStack_e8 = uStack_e8 & 0xffffffff00000000;
		uStack_d8._0_1_ = true;
		WStack_b0._8_8_ = uStack_e8;
		WStack_b0.name = pSStack_f0;
		WStack_b0.full = true;
		WStack_b0._25_7_ = uStack_d8._1_7_;
		WStack_b0.hat = pSStack_e0;
		if (this != null) {
			uStack_88 = uStack_e8;
			pSStack_90 = pSStack_f0;
			bStack_78 = true;
			uStack_77 = uStack_d8._1_7_;
			pSStack_80 = pSStack_e0;
			pWVar8 = this._items;
			this._version = this._version + 1;
			if (pWVar8 != null) {
				uVar3 = this._size;
				if (uVar3 < (uint)pWVar8.Length) {
					this._size = uVar3 + 1;
					*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
					pWVar8[(int)uVar3].name = pSStack_f0;
					pWVar8[(int)uVar3].full = true;
					*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
					pWVar8[(int)uVar3].hat = pSStack_e0;
					func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
				}
				else {
					WStack_70._8_8_ = uStack_e8;
					WStack_70.name = pSStack_f0;
					WStack_70.full = true;
					WStack_70._25_7_ = uStack_d8._1_7_;
					WStack_70.hat = pSStack_e0;
					System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
				if (pWVar9.DefaultOnly != false) {
					return this;
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
				}
				if (pWVar9.AllCosmetics == false) {
					pSStack_e0 = 0x0;
					uStack_d8._0_1_ = false;
					uStack_d8._1_7_ = 0;
					pSStack_f0 = "mask_Skull";
					uStack_e8 = 0;
					func_0x026009b8(&pSStack_f0);
					pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
					uStack_e8 = CONCAT44(uStack_e8._4_4_,0x13);
					uStack_88 = uStack_e8;
					pSStack_90 = pSStack_f0;
					bStack_78 = uStack_d8._0_1_;
					uStack_77 = uStack_d8._1_7_;
					pSStack_80 = pSStack_e0;
					pWVar8 = this._items;
					this._version = this._version + 1;
					if (pWVar8 != null) {
						uVar3 = this._size;
						if (uVar3 < (uint)pWVar8.Length) {
							this._size = uVar3 + 1;
							*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
							pWVar8[(int)uVar3].name = pSStack_f0;
							pWVar8[(int)uVar3].full = uStack_d8._0_1_;
							*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
							pWVar8[(int)uVar3].hat = pSStack_e0;
							func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
						}
						else {
							WStack_70._8_8_ = uStack_e8;
							WStack_70.name = pSStack_f0;
							WStack_70.full = uStack_d8._0_1_;
							WStack_70._25_7_ = uStack_d8._1_7_;
							WStack_70.hat = pSStack_e0;
							System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pSStack_e0 = 0x0;
						uStack_d8._0_1_ = false;
						uStack_d8._1_7_ = 0;
						pSStack_f0 = "mask_Woodland";
						uStack_e8 = 0;
						func_0x026009b8(&pSStack_f0);
						pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
						uStack_e8 = CONCAT44(uStack_e8._4_4_,0x11);
						uStack_88 = uStack_e8;
						pSStack_90 = pSStack_f0;
						bStack_78 = uStack_d8._0_1_;
						uStack_77 = uStack_d8._1_7_;
						pSStack_80 = pSStack_e0;
						pWVar8 = this._items;
						this._version = this._version + 1;
						if (pWVar8 != null) {
							uVar3 = this._size;
							if (uVar3 < (uint)pWVar8.Length) {
								this._size = uVar3 + 1;
								*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
								pWVar8[(int)uVar3].name = pSStack_f0;
								pWVar8[(int)uVar3].full = uStack_d8._0_1_;
								*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
								pWVar8[(int)uVar3].hat = pSStack_e0;
								func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
							}
							else {
								WStack_70._8_8_ = uStack_e8;
								WStack_70.name = pSStack_f0;
								WStack_70.full = uStack_d8._0_1_;
								WStack_70._25_7_ = uStack_d8._1_7_;
								WStack_70.hat = pSStack_e0;
								System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							pSStack_e0 = 0x0;
							uStack_d8._0_1_ = false;
							uStack_d8._1_7_ = 0;
							pSStack_f0 = "Wear_SantaHat";
							uStack_e8 = 0;
							func_0x026009b8(&pSStack_f0);
							pSStack_e0 = "Wear_SantaHat";
							uStack_e8 = uStack_e8 & 0xffffffff00000000;
							func_0x026009b8(&pSStack_e0);
							pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
							uStack_88 = uStack_e8;
							pSStack_90 = pSStack_f0;
							bStack_78 = uStack_d8._0_1_;
							uStack_77 = uStack_d8._1_7_;
							pSStack_80 = pSStack_e0;
							pWVar8 = this._items;
							this._version = this._version + 1;
							if (pWVar8 != null) {
								uVar3 = this._size;
								if (uVar3 < (uint)pWVar8.Length) {
									this._size = uVar3 + 1;
									*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
									pWVar8[(int)uVar3].name = pSStack_f0;
									pWVar8[(int)uVar3].full = uStack_d8._0_1_;
									*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
									pWVar8[(int)uVar3].hat = pSStack_e0;
									func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
								}
								else {
									WStack_70._8_8_ = uStack_e8;
									WStack_70.name = pSStack_f0;
									WStack_70.full = uStack_d8._0_1_;
									WStack_70._25_7_ = uStack_d8._1_7_;
									WStack_70.hat = pSStack_e0;
									System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								pSStack_e0 = 0x0;
								uStack_d8._0_1_ = false;
								uStack_d8._1_7_ = 0;
								pSStack_f0 = "Wear_Helmet_Black";
								uStack_e8 = 0;
								func_0x026009b8(&pSStack_f0);
								pSStack_e0 = "Wear_Helmet_Black";
								uStack_e8 = uStack_e8 & 0xffffffff00000000;
								func_0x026009b8(&pSStack_e0);
								pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
								uStack_88 = uStack_e8;
								pSStack_90 = pSStack_f0;
								bStack_78 = uStack_d8._0_1_;
								uStack_77 = uStack_d8._1_7_;
								pSStack_80 = pSStack_e0;
								pWVar8 = this._items;
								this._version = this._version + 1;
								if (pWVar8 != null) {
									uVar3 = this._size;
									if (uVar3 < (uint)pWVar8.Length) {
										this._size = uVar3 + 1;
										*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
										pWVar8[(int)uVar3].name = pSStack_f0;
										pWVar8[(int)uVar3].full = uStack_d8._0_1_;
										*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
										pWVar8[(int)uVar3].hat = pSStack_e0;
										func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
										return this;
									}
									WStack_70._8_8_ = uStack_e8;
									WStack_70.name = pSStack_f0;
									WStack_70.full = uStack_d8._0_1_;
									WStack_70._25_7_ = uStack_d8._1_7_;
									WStack_70.hat = pSStack_e0;
									System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									return this;
								}
							}
						}
					}
				}
				else {
					if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = Wardraft_Cosmetics_PlayerColors.Indices(true);
					if (pSVar4 != null) {
						pSVar10 = pSVar4.klass;
						uVar1._0_1_ = (pSVar10._2).rank;
						uVar1._1_1_ = (pSVar10._2).minimumAlignment;
						uVar14 = (ulong)uVar1;
						if (uVar14 != 0) {
							piVar15 = &((pSVar10._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IEnumerable<int>_TypeInfo) {
									pVVar5 = pSVar10.vtable + *piVar15;
									goto LAB_0295a7c8;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar4,System_Collections_Generic_IEnumerable<int>_TypeInfo,0);
		LAB_0295a7c8:
						plVar6 = (long *)(*pVVar5.methodPtr)(pSVar4,pVVar5.method);
						do {
							lVar11 = *plVar6;
							uVar14 = (ulong)*(ushort *)(lVar11 + 0x12e);
							if (uVar14 != 0) {
								piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar15 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar7 = (undefined8 *)(lVar11 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_0295a840;
									}
									uVar14 = uVar14 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar14 != 0);
							}
							puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_0295a840:
							uVar14 = (*(code *)*puVar7)(plVar6,puVar7[1]);
							if ((uVar14 & 1) == 0) {
								if (plVar6 == (long *)0x0) goto LAB_0295abfc;
								lVar11 = *plVar6;
								uVar14 = (ulong)*(ushort *)(lVar11 + 0x12e);
								if (uVar14 == 0) goto LAB_0295a9c8;
								piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
								goto LAB_0295a9b0;
							}
							lVar11 = *plVar6;
							uVar14 = (ulong)*(ushort *)(lVar11 + 0x12e);
							if (uVar14 != 0) {
								piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_int__c **)(piVar15 + -2) == System_Collections_Generic_IEnumerator<int>_TypeInfo) {
										puVar7 = (undefined8 *)(lVar11 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_0295a89c;
									}
									uVar14 = uVar14 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar14 != 0);
							}
							puVar7 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<int>_TypeInfo,0);
		LAB_0295a89c:
							uVar3 = (*(code *)*puVar7)(plVar6,puVar7[1]);
							if (uVar3 != 0) {
								uStack_e8 = 0;
								pSStack_f0 = 0x0;
								uStack_d8._0_1_ = false;
								uStack_d8._1_7_ = 0;
								pSStack_e0 = 0x0;
								if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar12 = Wardraft_Cosmetics_PlayerColors.Names;
								pSStack_f0 = System_String.Concat("mask_",pSVar12[(int)uVar3]);
								func_0x026009b8(&pSStack_f0);
								pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
								uStack_e8 = CONCAT44(uStack_e8._4_4_,uVar3);
								uStack_c8 = uStack_e8;
								pSStack_d0 = pSStack_f0;
								bStack_b8 = uStack_d8._0_1_;
								uStack_b7 = uStack_d8._1_7_;
								pSStack_c0 = pSStack_e0;
								pWVar8 = this._items;
								this._version = this._version + 1;
								uVar3 = this._size;
								if (uVar3 < (uint)pWVar8.Length) {
									this._size = uVar3 + 1;
									*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
									pWVar8[(int)uVar3].name = pSStack_f0;
									pWVar8[(int)uVar3].full = uStack_d8._0_1_;
									*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
									pWVar8[(int)uVar3].hat = pSStack_e0;
									func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
								}
								else {
									WStack_b0._8_8_ = uStack_e8;
									WStack_b0.name = pSStack_f0;
									WStack_b0.full = uStack_d8._0_1_;
									WStack_b0._25_7_ = uStack_d8._1_7_;
									WStack_b0.hat = pSStack_e0;
									System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_b0, *(MethodInfo_35FD734 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
							}
						} while( true );
					}
				}
			}
		}
		goto LAB_0295ad10;
		while( true ) {
			uVar14 = uVar14 - 1;
			piVar15 = piVar15 + 4;
			if (uVar14 == 0) break;
		LAB_0295a9b0:
			if (*(System_IDisposable_c **)(piVar15 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar11 + (long)*piVar15 * 0x10 + 0x138);
				goto LAB_0295abf0;
			}
		}
		LAB_0295a9c8:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0295abf0:
		(*(code *)*puVar7)(plVar6,puVar7[1]);
		LAB_0295abfc:
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar12 = Wardraft_Dev_GoreSeeThroughSelfTest.Hats;
		if (pSVar12 != null) {
			if (0 < (int)pSVar12.Length) {
				uVar14 = 0;
				uVar13 = pSVar12.Length & 0xffffffff;
				puVar7 = (undefined8 *)((ulong)&pSStack_f0 | 8);
				do {
					pSVar16 = pSVar12[uVar14];
					*puVar7 = 0;
					puVar7[1] = 0;
					puVar7[2] = 0;
					pSStack_f0 = pSVar16;
					func_0x026009b8(&pSStack_f0,pSVar16);
					uStack_e8 = uStack_e8 & 0xffffffff00000000;
					pSStack_e0 = pSVar16;
					func_0x026009b8(&pSStack_e0,pSVar16);
					pMVar2 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>_Add__;
					uStack_88 = uStack_e8;
					pSStack_90 = pSStack_f0;
					bStack_78 = uStack_d8._0_1_;
					uStack_77 = uStack_d8._1_7_;
					pSStack_80 = pSStack_e0;
					pWVar8 = this._items;
					this._version = this._version + 1;
					if (pWVar8 == null) goto LAB_0295ad10;
					uVar3 = this._size;
					if (uVar3 < (uint)pWVar8.Length) {
						this._size = uVar3 + 1;
						*(ulong *)&pWVar8[(int)uVar3].mask = uStack_e8;
						pWVar8[(int)uVar3].name = pSStack_f0;
						pWVar8[(int)uVar3].full = uStack_d8._0_1_;
						*(undefined7 *)&pWVar8[(int)uVar3].field_0x19 = uStack_d8._1_7_;
						pWVar8[(int)uVar3].hat = pSStack_e0;
						func_0x026009b8(pWVar8.m_Items + (int)uVar3,0);
					}
					else {
						WStack_70._8_8_ = uStack_e8;
						WStack_70.name = pSStack_f0;
						WStack_70.full = uStack_d8._0_1_;
						WStack_70._25_7_ = uStack_d8._1_7_;
						WStack_70.hat = pSStack_e0;
						System_Collections_Generic_List<GoreSeeThroughSelfTest_Variant>.AddWithResize(this,&WStack_70, *(MethodInfo_35FD734 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					uVar3 = (uint)pSVar12.Length;
					uVar13 = (ulong)uVar3;
					uVar14 = uVar14 + 1;
				} while ((long)uVar14 < (long)(int)uVar3);
			}
			return this;
		}
		LAB_0295ad10:
		ThrowNullReferenceException();
	}

	private static Material MaskMaterial(int i)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_Collections_Generic_Dictionary_int__Material__o *pSVar2;
		System_String_o *pSVar3;
		UnityEngine_Texture_o *pUVar4;
		UnityEngine_Object_o *pUVar5;
		MethodInfo *extraout_x1;
		System_String_array *pSVar6;
		UnityEngine_Object_o *pUStack_48;

		pUStack_48 = 0x0;
		if ((Wardraft_Cosmetics_PlayerColorMaterials_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Cosmetics_PlayerColorMaterials_TypeInfo,method);
		}
		x = Wardraft_Cosmetics_PlayerColorMaterials.Base(true);
		if (i != 0) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_GoreSeeThroughSelfTest.maskMats;
				if (pSVar2 != null) {
					bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(pSVar2,i, (Il2CppObject **)&pUStack_48,  Method_System_Collections_Generic_Dictionary<int,_Material>_TryGetValue__);
					pUVar5 = pUStack_48;
					if (bVar1) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar5,null);
						if (bVar1) {
							return pUStack_48;
						}
					}
					if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Cosmetics_PlayerColors.TexturePath(true,i);
					pUVar4 =  UnityEngine_Resources.Load<object>(pSVar3, Method_UnityEngine_Resources_Load<Texture2D>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (bVar1) {
						return x;
					}
					pUVar5 = func_0x02600c80(UnityEngine_Material_TypeInfo);
					UnityEngine_Material.ctor(pUVar5,x);
					if (x != null) {
						pSVar3 = UnityEngine_Object.get_name(x);
						if ((Wardraft_Cosmetics_PlayerColors_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Cosmetics_PlayerColors_TypeInfo);
						}
						pSVar6 = Wardraft_Cosmetics_PlayerColors.Names;
						if (pSVar6 != null) {
							pSVar3 = System_String.Concat(pSVar3,"_",pSVar6[i]);
							if (pUVar5 != null) {
								UnityEngine_Object.set_name(pUVar5,pSVar3);
								pUStack_48 = pUVar5;
								UnityEngine_Material.set_mainTexture(pUVar5,pUVar4);
								pSVar3 = Wardraft_Cosmetics_PlayerColors.TexturePath(true,i);
								pSVar3 = System_String.Concat(pSVar3,"_H");
								pUVar4 =  UnityEngine_Resources.Load<object>(pSVar3, Method_UnityEngine_Resources_Load<Texture2D>__);
								if (i == 0x1a) {
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar4,null);
									if (bVar1) {
										if ((pUStack_48 == null) || (UnityEngine_Material.SetTexture(pUStack_48,"_HeightTex",pUVar4), pUStack_48 == null)) goto LAB_0295b184;
										UnityEngine_Material.EnableKeyword(pUStack_48,"_FAULTLINE");
									}
								}
								if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar2 = Wardraft_Dev_GoreSeeThroughSelfTest.maskMats;
								if (pSVar2 != null) {
									System_Collections_Generic_Dictionary<int,_object>.set_Item(pSVar2,i, pUStack_48,  Method_System_Collections_Generic_Dictionary<int,_Material>_set_Item__);
									return pUStack_48;
								}
							}
						}
					}
				}
		LAB_0295b184:
				ThrowNullReferenceException();
			}
		}
		return x;
	}

	private static void WearHat(GameObject model, GoreHeadView view, GoreSeeThroughSelfTest.Variant v, ulong mask)
	{
		return;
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
		LAB_0295b2ec:
						ThrowIndexOutOfRangeException();
					}
					this = pSVar3[(int)uVar5];
					if (this == null) goto LAB_0295b2f0;
					if (this._stringLength != 0) {
						pSVar4 = System_String.Split(this,0x3d,0);
						if (pSVar4 == null) goto LAB_0295b2f0;
						if (((int)pSVar4.Length == 0) || (r = System_Int32.Parse(pSVar4[0]), (uint)pSVar4.Length < 2)) goto LAB_0295b2ec;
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
		LAB_0295b2f0:
		ThrowNullReferenceException();
	}

	private static List<GoreSeeThroughSelfTest.State> States()
	{
		uint uVar1;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_o *pWVar2;
		bool bVar3;
		Wardraft_Combat_Gore_GoreSettings_o *s;
		System_Collections_Generic_List_GoreSeeThroughSelfTest_State__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_array *pWVar5;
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
		Wardraft_Combat_Gore_GoreHit_o WStack_f8;
		Wardraft_Combat_Gore_GoreHit_o WStack_f0;
		System_String_o *pSStack_e8;
		ulonglong uStack_e0;
		undefined8 uStack_d8;
		ulonglong uStack_d0;
		undefined8 uStack_c8;
		System_String_o *pSStack_c0;
		ulonglong uStack_b8;
		int iStack_b0;
		undefined4 uStack_ac;
		ulonglong uStack_a8;
		bool bStack_a0;
		bool bStack_9f;
		undefined6 uStack_9e;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_o WStack_90;

		WStack_f8.kind = 0;
		WStack_f8.energy = 0;
		WStack_f8.px = 0;
		WStack_f8.py = 0;
		WStack_f8.pz = 0;
		WStack_f8.dx = 0;
		WStack_f8.dy = 0;
		WStack_f8.dz = 0;
		WStack_f0.kind = 0;
		WStack_f0.energy = 0;
		WStack_f0.px = 0;
		WStack_f0.py = 0;
		WStack_f0.pz = 0;
		WStack_f0.dx = 0;
		WStack_f0.dy = 0;
		WStack_f0.dz = 0;
		s = Wardraft_Combat_Gore_GoreSettings.Get();
		this =  func_0x02600c80(System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_TypeInfo);
		System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.ctor(this, Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>__ctor__);
		pSStack_e8 = "halfface_left";
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_c8._0_1_ = false;
		uStack_c8._1_1_ = false;
		uStack_c8._2_6_ = 0;
		uStack_d0 = 0;
		func_0x026009b8(&pSStack_e8);
		pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
		uStack_d8._0_4_ = 1;
		if (this != null) {
			uStack_b8 = uStack_e0;
			pSStack_c0 = pSStack_e8;
			uStack_a8 = uStack_d0;
			iStack_b0 = 1;
			uStack_ac = uStack_d8._4_4_;
			bStack_a0 = (bool)(undefined1)uStack_c8;
			bStack_9f = uStack_c8._1_1_;
			uStack_9e = uStack_c8._2_6_;
			pWVar5 = this._items;
			this._version = this._version + 1;
			if (pWVar5 != null) {
				uVar1 = this._size;
				if (uVar1 < (uint)pWVar5.Length) {
					this._size = uVar1 + 1;
					pWVar2 = pWVar5.m_Items + (int)uVar1;
					pWVar2.loose = (bool)(undefined1)uStack_c8;
					pWVar2.body = uStack_c8._1_1_;
					*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
					pWVar5[(int)uVar1].mask = uStack_e0;
					pWVar5[(int)uVar1].name = pSStack_e8;
					pWVar5[(int)uVar1].slicedBy = uStack_d0;
					pWVar5[(int)uVar1].half = 1;
					*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
					func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
				}
				else {
					WStack_90.mask = uStack_e0;
					WStack_90.name = pSStack_e8;
					WStack_90.slicedBy = uStack_d0;
					WStack_90.half = 1;
					WStack_90._20_4_ = uStack_d8._4_4_;
					WStack_90.loose = (bool)(undefined1)uStack_c8;
					WStack_90.body = uStack_c8._1_1_;
					WStack_90._34_6_ = uStack_c8._2_6_;
					System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
				pSStack_e8 = "halfface_right";
				uStack_d8 = 0;
				uStack_e0 = 0;
				uStack_c8._0_1_ = false;
				uStack_c8._1_1_ = false;
				uStack_c8._2_6_ = 0;
				uStack_d0 = 0;
				func_0x026009b8(&pSStack_e8);
				pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
				uStack_d8._0_4_ = 2;
				uStack_b8 = uStack_e0;
				pSStack_c0 = pSStack_e8;
				uStack_a8 = uStack_d0;
				iStack_b0 = 2;
				uStack_ac = uStack_d8._4_4_;
				bStack_a0 = (bool)(undefined1)uStack_c8;
				bStack_9f = uStack_c8._1_1_;
				uStack_9e = uStack_c8._2_6_;
				pWVar5 = this._items;
				this._version = this._version + 1;
				if (pWVar5 != null) {
					uVar1 = this._size;
					if (uVar1 < (uint)pWVar5.Length) {
						this._size = uVar1 + 1;
						pWVar2 = pWVar5.m_Items + (int)uVar1;
						pWVar2.loose = (bool)(undefined1)uStack_c8;
						pWVar2.body = uStack_c8._1_1_;
						*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
						pWVar5[(int)uVar1].mask = uStack_e0;
						pWVar5[(int)uVar1].name = pSStack_e8;
						pWVar5[(int)uVar1].slicedBy = uStack_d0;
						pWVar5[(int)uVar1].half = 2;
						*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
						func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
					}
					else {
						WStack_90.mask = uStack_e0;
						WStack_90.name = pSStack_e8;
						WStack_90.slicedBy = uStack_d0;
						WStack_90.half = 2;
						WStack_90._20_4_ = uStack_d8._4_4_;
						WStack_90.loose = (bool)(undefined1)uStack_c8;
						WStack_90.body = uStack_c8._1_1_;
						WStack_90._34_6_ = uStack_c8._2_6_;
						System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
					}
					pSStack_e8 = "halfface_jaw";
					uStack_d8 = 0;
					uStack_e0 = 0;
					uStack_c8._0_1_ = false;
					uStack_c8._1_1_ = false;
					uStack_c8._2_6_ = 0;
					uStack_d0 = 0;
					func_0x026009b8(&pSStack_e8);
					pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
					uStack_d8._0_4_ = 3;
					uStack_b8 = uStack_e0;
					pSStack_c0 = pSStack_e8;
					uStack_a8 = uStack_d0;
					iStack_b0 = 3;
					uStack_ac = uStack_d8._4_4_;
					bStack_a0 = (bool)(undefined1)uStack_c8;
					bStack_9f = uStack_c8._1_1_;
					uStack_9e = uStack_c8._2_6_;
					pWVar5 = this._items;
					this._version = this._version + 1;
					if (pWVar5 != null) {
						uVar1 = this._size;
						if (uVar1 < (uint)pWVar5.Length) {
							this._size = uVar1 + 1;
							pWVar2 = pWVar5.m_Items + (int)uVar1;
							pWVar2.loose = (bool)(undefined1)uStack_c8;
							pWVar2.body = uStack_c8._1_1_;
							*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
							pWVar5[(int)uVar1].mask = uStack_e0;
							pWVar5[(int)uVar1].name = pSStack_e8;
							pWVar5[(int)uVar1].slicedBy = uStack_d0;
							pWVar5[(int)uVar1].half = 3;
							*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
							func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
						}
						else {
							WStack_90.mask = uStack_e0;
							WStack_90.name = pSStack_e8;
							WStack_90.slicedBy = uStack_d0;
							WStack_90.half = 3;
							WStack_90._20_4_ = uStack_d8._4_4_;
							WStack_90.loose = (bool)(undefined1)uStack_c8;
							WStack_90.body = uStack_c8._1_1_;
							WStack_90._34_6_ = uStack_c8._2_6_;
							System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						}
						pSStack_e8 = "headshot";
						uStack_d8._0_4_ = 0;
						uStack_d8._4_4_ = 0;
						uStack_e0 = 0;
						uStack_c8._0_1_ = false;
						uStack_c8._1_1_ = false;
						uStack_c8._2_6_ = 0;
						uStack_d0 = 0;
						func_0x026009b8(&pSStack_e8);
						pMVar4 = extraout_x1;
						if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar4 = extraout_x1_00;
						}
						uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("1=D,12=G",pMVar4);
						pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
						pSStack_c0 = pSStack_e8;
						uStack_a8 = uStack_d0;
						iStack_b0 = (int)uStack_d8;
						uStack_ac = uStack_d8._4_4_;
						bStack_a0 = (bool)(undefined1)uStack_c8;
						bStack_9f = uStack_c8._1_1_;
						uStack_9e = uStack_c8._2_6_;
						pWVar5 = this._items;
						this._version = this._version + 1;
						uStack_b8 = uStack_e0;
						if (pWVar5 != null) {
							uVar1 = this._size;
							if (uVar1 < (uint)pWVar5.Length) {
								this._size = uVar1 + 1;
								pWVar2 = pWVar5.m_Items + (int)uVar1;
								pWVar2.loose = (bool)(undefined1)uStack_c8;
								pWVar2.body = uStack_c8._1_1_;
								*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
								pWVar5[(int)uVar1].mask = uStack_e0;
								pWVar5[(int)uVar1].name = pSStack_e8;
								pWVar5[(int)uVar1].slicedBy = uStack_d0;
								pWVar5[(int)uVar1].half = (int)uStack_d8;
								*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
								func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
							}
							else {
								WStack_90.name = pSStack_e8;
								WStack_90.slicedBy = uStack_d0;
								WStack_90.half = (int)uStack_d8;
								WStack_90._20_4_ = uStack_d8._4_4_;
								WStack_90.loose = (bool)(undefined1)uStack_c8;
								WStack_90.body = uStack_c8._1_1_;
								WStack_90._34_6_ = uStack_c8._2_6_;
								WStack_90.mask = uStack_e0;
								System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
							pSStack_e8 = "headshot_temple";
							uStack_d8._0_4_ = 0;
							uStack_d8._4_4_ = 0;
							uStack_e0 = 0;
							uStack_c8._0_1_ = false;
							uStack_c8._1_1_ = false;
							uStack_c8._2_6_ = 0;
							uStack_d0 = 0;
							func_0x026009b8(&pSStack_e8);
							uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("6=D,5=G",method_00);
							pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
							pSStack_c0 = pSStack_e8;
							uStack_a8 = uStack_d0;
							iStack_b0 = (int)uStack_d8;
							uStack_ac = uStack_d8._4_4_;
							bStack_a0 = (bool)(undefined1)uStack_c8;
							bStack_9f = uStack_c8._1_1_;
							uStack_9e = uStack_c8._2_6_;
							pWVar5 = this._items;
							this._version = this._version + 1;
							uStack_b8 = uStack_e0;
							if (pWVar5 != null) {
								uVar1 = this._size;
								if (uVar1 < (uint)pWVar5.Length) {
									this._size = uVar1 + 1;
									pWVar2 = pWVar5.m_Items + (int)uVar1;
									pWVar2.loose = (bool)(undefined1)uStack_c8;
									pWVar2.body = uStack_c8._1_1_;
									*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
									pWVar5[(int)uVar1].mask = uStack_e0;
									pWVar5[(int)uVar1].name = pSStack_e8;
									pWVar5[(int)uVar1].slicedBy = uStack_d0;
									pWVar5[(int)uVar1].half = (int)uStack_d8;
									*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
									func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
								}
								else {
									WStack_90.name = pSStack_e8;
									WStack_90.slicedBy = uStack_d0;
									WStack_90.half = (int)uStack_d8;
									WStack_90._20_4_ = uStack_d8._4_4_;
									WStack_90.loose = (bool)(undefined1)uStack_c8;
									WStack_90.body = uStack_c8._1_1_;
									WStack_90._34_6_ = uStack_c8._2_6_;
									WStack_90.mask = uStack_e0;
									System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
								}
								pSStack_e8 = "sniper";
								uStack_d8._0_4_ = 0;
								uStack_d8._4_4_ = 0;
								uStack_e0 = 0;
								uStack_c8._0_1_ = false;
								uStack_c8._1_1_ = false;
								uStack_c8._2_6_ = 0;
								uStack_d0 = 0;
								func_0x026009b8(&pSStack_e8);
								uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("1=D,12=G,10=G,14=D",method_01);
								pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
								pSStack_c0 = pSStack_e8;
								uStack_a8 = uStack_d0;
								iStack_b0 = (int)uStack_d8;
								uStack_ac = uStack_d8._4_4_;
								bStack_a0 = (bool)(undefined1)uStack_c8;
								bStack_9f = uStack_c8._1_1_;
								uStack_9e = uStack_c8._2_6_;
								pWVar5 = this._items;
								this._version = this._version + 1;
								uStack_b8 = uStack_e0;
								if (pWVar5 != null) {
									uVar1 = this._size;
									if (uVar1 < (uint)pWVar5.Length) {
										this._size = uVar1 + 1;
										pWVar2 = pWVar5.m_Items + (int)uVar1;
										pWVar2.loose = (bool)(undefined1)uStack_c8;
										pWVar2.body = uStack_c8._1_1_;
										*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
										pWVar5[(int)uVar1].mask = uStack_e0;
										pWVar5[(int)uVar1].name = pSStack_e8;
										pWVar5[(int)uVar1].slicedBy = uStack_d0;
										pWVar5[(int)uVar1].half = (int)uStack_d8;
										*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
										func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
									}
									else {
										WStack_90.name = pSStack_e8;
										WStack_90.slicedBy = uStack_d0;
										WStack_90.half = (int)uStack_d8;
										WStack_90._20_4_ = uStack_d8._4_4_;
										WStack_90.loose = (bool)(undefined1)uStack_c8;
										WStack_90.body = uStack_c8._1_1_;
										WStack_90._34_6_ = uStack_c8._2_6_;
										WStack_90.mask = uStack_e0;
										System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
									}
									pSStack_e8 = "popped";
									uStack_d8._0_4_ = 0;
									uStack_d8._4_4_ = 0;
									uStack_e0 = 0;
									uStack_c8._0_1_ = false;
									uStack_c8._1_1_ = false;
									uStack_c8._2_6_ = 0;
									uStack_d0 = 0;
									func_0x026009b8(&pSStack_e8);
									if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
									uStack_e0 = Wardraft_Combat_Gore_HeadGore.Popped;
									pSStack_c0 = pSStack_e8;
									uStack_a8 = uStack_d0;
									iStack_b0 = (int)uStack_d8;
									uStack_ac = uStack_d8._4_4_;
									bStack_a0 = (bool)(undefined1)uStack_c8;
									bStack_9f = uStack_c8._1_1_;
									uStack_9e = uStack_c8._2_6_;
									pWVar5 = this._items;
									this._version = this._version + 1;
									uStack_b8 = uStack_e0;
									if (pWVar5 != null) {
										uVar1 = this._size;
										if (uVar1 < (uint)pWVar5.Length) {
											this._size = uVar1 + 1;
											pWVar2 = pWVar5.m_Items + (int)uVar1;
											pWVar2.loose = (bool)(undefined1)uStack_c8;
											pWVar2.body = uStack_c8._1_1_;
											*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
											pWVar5[(int)uVar1].mask = uStack_e0;
											pWVar5[(int)uVar1].name = pSStack_e8;
											pWVar5[(int)uVar1].slicedBy = uStack_d0;
											pWVar5[(int)uVar1].half = (int)uStack_d8;
											*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
											func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
										}
										else {
											WStack_90.name = pSStack_e8;
											WStack_90.slicedBy = uStack_d0;
											WStack_90.half = (int)uStack_d8;
											WStack_90._20_4_ = uStack_d8._4_4_;
											WStack_90.loose = (bool)(undefined1)uStack_c8;
											WStack_90.body = uStack_c8._1_1_;
											WStack_90._34_6_ = uStack_c8._2_6_;
											WStack_90.mask = uStack_e0;
											System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
										}
										pSStack_e8 = "shotgun";
										uStack_d8._0_4_ = 0;
										uStack_d8._4_4_ = 0;
										uStack_e0 = 0;
										uStack_c8._0_1_ = false;
										uStack_c8._1_1_ = false;
										uStack_c8._2_6_ = 0;
										uStack_d0 = 0;
										func_0x026009b8(&pSStack_e8);
										uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("5=G,7=G,3=G,10=G,12=G,1=D,9=D,15=D",method_02);
										pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
										pSStack_c0 = pSStack_e8;
										uStack_a8 = uStack_d0;
										iStack_b0 = (int)uStack_d8;
										uStack_ac = uStack_d8._4_4_;
										bStack_a0 = (bool)(undefined1)uStack_c8;
										bStack_9f = uStack_c8._1_1_;
										uStack_9e = uStack_c8._2_6_;
										pWVar5 = this._items;
										this._version = this._version + 1;
										uStack_b8 = uStack_e0;
										if (pWVar5 != null) {
											uVar1 = this._size;
											if (uVar1 < (uint)pWVar5.Length) {
												this._size = uVar1 + 1;
												pWVar2 = pWVar5.m_Items + (int)uVar1;
												pWVar2.loose = (bool)(undefined1)uStack_c8;
												pWVar2.body = uStack_c8._1_1_;
												*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
												pWVar5[(int)uVar1].mask = uStack_e0;
												pWVar5[(int)uVar1].name = pSStack_e8;
												pWVar5[(int)uVar1].slicedBy = uStack_d0;
												pWVar5[(int)uVar1].half = (int)uStack_d8;
												*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
												func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
											}
											else {
												WStack_90.name = pSStack_e8;
												WStack_90.slicedBy = uStack_d0;
												WStack_90.half = (int)uStack_d8;
												WStack_90._20_4_ = uStack_d8._4_4_;
												WStack_90.loose = (bool)(undefined1)uStack_c8;
												WStack_90.body = uStack_c8._1_1_;
												WStack_90._34_6_ = uStack_c8._2_6_;
												WStack_90.mask = uStack_e0;
												System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
											}
											pSStack_e8 = "knife1";
											uStack_d8._0_4_ = 0;
											uStack_d8._4_4_ = 0;
											uStack_e0 = 0;
											uStack_c8._0_1_ = false;
											uStack_c8._1_1_ = false;
											uStack_c8._2_6_ = 0;
											uStack_d0 = 0;
											func_0x026009b8(&pSStack_e8);
											uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("5=D,9=D,12=D",method_03);
											pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
											uStack_d0 = 1;
											pSStack_c0 = pSStack_e8;
											uStack_a8 = 1;
											iStack_b0 = (int)uStack_d8;
											uStack_ac = uStack_d8._4_4_;
											bStack_a0 = (bool)(undefined1)uStack_c8;
											bStack_9f = uStack_c8._1_1_;
											uStack_9e = uStack_c8._2_6_;
											pWVar5 = this._items;
											this._version = this._version + 1;
											uStack_b8 = uStack_e0;
											if (pWVar5 != null) {
												uVar1 = this._size;
												if (uVar1 < (uint)pWVar5.Length) {
													this._size = uVar1 + 1;
													pWVar2 = pWVar5.m_Items + (int)uVar1;
													pWVar2.loose = (bool)(undefined1)uStack_c8;
													pWVar2.body = uStack_c8._1_1_;
													*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
													pWVar5[(int)uVar1].mask = uStack_e0;
													pWVar5[(int)uVar1].name = pSStack_e8;
													pWVar5[(int)uVar1].slicedBy = 1;
													pWVar5[(int)uVar1].half = (int)uStack_d8;
													*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
													func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
												}
												else {
													WStack_90.name = pSStack_e8;
													WStack_90.slicedBy = 1;
													WStack_90.half = (int)uStack_d8;
													WStack_90._20_4_ = uStack_d8._4_4_;
													WStack_90.loose = (bool)(undefined1)uStack_c8;
													WStack_90.body = uStack_c8._1_1_;
													WStack_90._34_6_ = uStack_c8._2_6_;
													WStack_90.mask = uStack_e0;
													System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
												}
												pSStack_e8 = "knife2";
												uStack_d8._0_4_ = 0;
												uStack_d8._4_4_ = 0;
												uStack_e0 = 0;
												uStack_c8._0_1_ = false;
												uStack_c8._1_1_ = false;
												uStack_c8._2_6_ = 0;
												uStack_d0 = 0;
												func_0x026009b8(&pSStack_e8);
												uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("5=G,9=G,12=D,1=D,0=D",method_04);
												pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
												uStack_d0 = 1;
												pSStack_c0 = pSStack_e8;
												uStack_a8 = 1;
												iStack_b0 = (int)uStack_d8;
												uStack_ac = uStack_d8._4_4_;
												bStack_a0 = (bool)(undefined1)uStack_c8;
												bStack_9f = uStack_c8._1_1_;
												uStack_9e = uStack_c8._2_6_;
												pWVar5 = this._items;
												this._version = this._version + 1;
												uStack_b8 = uStack_e0;
												if (pWVar5 != null) {
													uVar1 = this._size;
													if (uVar1 < (uint)pWVar5.Length) {
														this._size = uVar1 + 1;
														pWVar2 = pWVar5.m_Items + (int)uVar1;
														pWVar2.loose = (bool)(undefined1)uStack_c8;
														pWVar2.body = uStack_c8._1_1_;
														*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
														pWVar5[(int)uVar1].mask = uStack_e0;
														pWVar5[(int)uVar1].name = pSStack_e8;
														pWVar5[(int)uVar1].slicedBy = 1;
														pWVar5[(int)uVar1].half = (int)uStack_d8;
														*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
														func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
													}
													else {
														WStack_90.name = pSStack_e8;
														WStack_90.slicedBy = 1;
														WStack_90.half = (int)uStack_d8;
														WStack_90._20_4_ = uStack_d8._4_4_;
														WStack_90.loose = (bool)(undefined1)uStack_c8;
														WStack_90.body = uStack_c8._1_1_;
														WStack_90._34_6_ = uStack_c8._2_6_;
														WStack_90.mask = uStack_e0;
														System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
													}
													pSStack_e8 = "knife3";
													uStack_d8._0_4_ = 0;
													uStack_d8._4_4_ = 0;
													uStack_e0 = 0;
													uStack_c8._0_1_ = false;
													uStack_c8._1_1_ = false;
													uStack_c8._2_6_ = 0;
													uStack_d0 = 0;
													func_0x026009b8(&pSStack_e8);
													uStack_e0 = Wardraft_Dev_GoreSeeThroughSelfTest.M("5=G,9=G,10=G,12=G,1=G,3=G,15=D,7=G,0=D",method_05);
													pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
													uStack_d0 = 1;
													pSStack_c0 = pSStack_e8;
													uStack_a8 = 1;
													iStack_b0 = (int)uStack_d8;
													uStack_ac = uStack_d8._4_4_;
													bStack_a0 = (bool)(undefined1)uStack_c8;
													bStack_9f = uStack_c8._1_1_;
													uStack_9e = uStack_c8._2_6_;
													pWVar5 = this._items;
													this._version = this._version + 1;
													uStack_b8 = uStack_e0;
													if (pWVar5 != null) {
														uVar1 = this._size;
														if (uVar1 < (uint)pWVar5.Length) {
															this._size = uVar1 + 1;
															pWVar2 = pWVar5.m_Items + (int)uVar1;
															pWVar2.loose = (bool)(undefined1)uStack_c8;
															pWVar2.body = uStack_c8._1_1_;
															*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
															pWVar5[(int)uVar1].mask = uStack_e0;
															pWVar5[(int)uVar1].name = pSStack_e8;
															pWVar5[(int)uVar1].slicedBy = 1;
															pWVar5[(int)uVar1].half = (int)uStack_d8;
															*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
															func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
														}
														else {
															WStack_90.name = pSStack_e8;
															WStack_90.slicedBy = 1;
															WStack_90.half = (int)uStack_d8;
															WStack_90._20_4_ = uStack_d8._4_4_;
															WStack_90.loose = (bool)(undefined1)uStack_c8;
															WStack_90.body = uStack_c8._1_1_;
															WStack_90._34_6_ = uStack_c8._2_6_;
															WStack_90.mask = uStack_e0;
															System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
														}
														pSStack_e8 = "headoff_stump";
														uStack_d8._0_4_ = 0;
														uStack_d8._4_4_ = 0;
														uStack_e0 = 0;
														uStack_c8 = 0;
														uStack_d0 = 0;
														func_0x026009b8(&pSStack_e8);
														pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
														uStack_e0 = 0x1000000000;
														uStack_c8._1_1_ = true;
														uStack_b8 = 0x1000000000;
														pSStack_c0 = pSStack_e8;
														uStack_a8 = uStack_d0;
														iStack_b0 = (int)uStack_d8;
														uStack_ac = uStack_d8._4_4_;
														bStack_a0 = (bool)(undefined1)uStack_c8;
														bStack_9f = true;
														uStack_9e = uStack_c8._2_6_;
														pWVar5 = this._items;
														this._version = this._version + 1;
														if (pWVar5 != null) {
															uVar1 = this._size;
															if (uVar1 < (uint)pWVar5.Length) {
																this._size = uVar1 + 1;
																pWVar2 = pWVar5.m_Items + (int)uVar1;
																pWVar2.loose = (bool)(undefined1)uStack_c8;
																pWVar2.body = true;
																*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
																pWVar5[(int)uVar1].mask = 0x1000000000;
																pWVar5[(int)uVar1].name = pSStack_e8;
																pWVar5[(int)uVar1].slicedBy = uStack_d0;
																pWVar5[(int)uVar1].half = (int)uStack_d8;
																*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
																func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
															}
															else {
																WStack_90.mask = 0x1000000000;
																WStack_90.name = pSStack_e8;
																WStack_90.slicedBy = uStack_d0;
																WStack_90.half = (int)uStack_d8;
																WStack_90._20_4_ = uStack_d8._4_4_;
																WStack_90.loose = (bool)(undefined1)uStack_c8;
																WStack_90.body = true;
																WStack_90._34_6_ = uStack_c8._2_6_;
																System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
															}
															pSStack_e8 = "headoff_loose_head";
															uStack_d8._0_4_ = 0;
															uStack_d8._4_4_ = 0;
															uStack_e0 = 0;
															uStack_c8 = 0;
															uStack_d0 = 0;
															func_0x026009b8(&pSStack_e8);
															pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
															uStack_e0 = 0x1000000000;
															uStack_c8._0_1_ = true;
															uVar9 = uStack_c8;
															uStack_b8 = 0x1000000000;
															pSStack_c0 = pSStack_e8;
															uStack_a8 = uStack_d0;
															iStack_b0 = (int)uStack_d8;
															uStack_ac = uStack_d8._4_4_;
															bStack_a0 = true;
															bStack_9f = uStack_c8._1_1_;
															uStack_9e = uStack_c8._2_6_;
															pWVar5 = this._items;
															this._version = this._version + 1;
															uStack_c8 = uVar9;
															if (pWVar5 != null) {
																uVar1 = this._size;
																if (uVar1 < (uint)pWVar5.Length) {
																	this._size = uVar1 + 1;
																	pWVar2 = pWVar5.m_Items + (int)uVar1;
																	pWVar2.loose = true;
																	pWVar2.body = uStack_c8._1_1_;
																	*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
																	pWVar5[(int)uVar1].mask = 0x1000000000;
																	pWVar5[(int)uVar1].name = pSStack_e8;
																	pWVar5[(int)uVar1].slicedBy = uStack_d0;
																	pWVar5[(int)uVar1].half = (int)uStack_d8;
																	*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
																	func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
																}
																else {
																	WStack_90.mask = 0x1000000000;
																	WStack_90.name = pSStack_e8;
																	WStack_90.slicedBy = uStack_d0;
																	WStack_90.half = (int)uStack_d8;
																	WStack_90._20_4_ = uStack_d8._4_4_;
																	WStack_90.loose = true;
																	WStack_90.body = uStack_c8._1_1_;
																	WStack_90._34_6_ = uStack_c8._2_6_;
																	System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																}
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar3 = UnityEngine_Object.op_Inequality(s, 0x0);
																if (!bVar3) {
																	return this;
																}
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
																WStack_f0 = Wardraft_Combat_Gore_GoreHit.Make(4,fVar8,headLocalPoint,pUVar7.forwardVector);
																uStack_d8._0_4_ = 0;
																uStack_d8._4_4_ = 0;
																uStack_e0 = 0;
																uStack_c8._0_1_ = false;
																uStack_c8._1_1_ = false;
																uStack_c8._2_6_ = 0;
																uStack_d0 = 0;
																pSStack_e8 = "grenade_front";
																func_0x026009b8(&pSStack_e8);
																uStack_e0 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_f0,s);
																pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
																pSStack_c0 = pSStack_e8;
																uStack_a8 = uStack_d0;
																iStack_b0 = (int)uStack_d8;
																uStack_ac = uStack_d8._4_4_;
																bStack_a0 = (bool)(undefined1)uStack_c8;
																bStack_9f = uStack_c8._1_1_;
																uStack_9e = uStack_c8._2_6_;
																pWVar5 = this._items;
																this._version = this._version + 1;
																uStack_b8 = uStack_e0;
																if (pWVar5 != null)
																{
																	uVar1 = this._size;
																	if (uVar1 < (uint)pWVar5.Length) {
																		this._size = uVar1 + 1;
																		pWVar2 = pWVar5.m_Items + (int)uVar1;
																		pWVar2.loose = (bool)(undefined1)uStack_c8;
																		pWVar2.body = uStack_c8._1_1_;
																		*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
																		pWVar5[(int)uVar1].mask = uStack_e0;
																		pWVar5[(int)uVar1].name = pSStack_e8;
																		pWVar5[(int)uVar1].slicedBy = uStack_d0;
																		pWVar5[(int)uVar1].half = (int)uStack_d8;
																		*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
																		func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
																	}
																	else {
																		WStack_90.name = pSStack_e8;
																		WStack_90.slicedBy = uStack_d0;
																		WStack_90.half = (int)uStack_d8;
																		WStack_90._20_4_ = uStack_d8._4_4_;
																		WStack_90.loose = (bool)(undefined1)uStack_c8;
																		WStack_90.body = uStack_c8._1_1_;
																		WStack_90._34_6_ = uStack_c8._2_6_;
																		WStack_90.mask = uStack_e0;
																		System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
																	}
																	fVar8 = Wardraft_Combat_Gore_HeadGore.BlastEnergy(3.0,s);
																	pWVar6 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
																	uVar16 = (pWVar6.Center).x;
																	uVar18 = (pWVar6.Center).y;
																	fVar19 = (pWVar6.Center).z;
																	uVar9 = NEON_fmov(0x40400000,4);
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
																	headLocalPoint_00.z = fVar19 + fVar14 * 3.0;
																	WStack_f8 = Wardraft_Combat_Gore_GoreHit.Make(4,fVar8,headLocalPoint_00,pUVar7.leftVector);
																	uStack_d8._0_4_ = 0;
																	uStack_d8._4_4_ = 0;
																	uStack_e0 = 0;
																	uStack_c8._0_1_ = false;
																	uStack_c8._1_1_ = false;
																	uStack_c8._2_6_ = 0;
																	uStack_d0 = 0;
																	pSStack_e8 = "grenade_side";
																	func_0x026009b8(&pSStack_e8);
																	uStack_e0 = Wardraft_Combat_Gore_HeadGore.Apply(0,&WStack_f8,s);
																	pMVar4 = Method_System_Collections_Generic_List<GoreSeeThroughSelfTest_State>_Add__;
																	pSStack_c0 = pSStack_e8;
																	uStack_a8 = uStack_d0;
																	iStack_b0 = (int)uStack_d8;
																	uStack_ac = uStack_d8._4_4_;
																	bStack_a0 = (bool)(undefined1)uStack_c8;
																	bStack_9f = uStack_c8._1_1_;
																	uStack_9e = uStack_c8._2_6_;
																	pWVar5 = this._items;
																	this._version = this._version + 1;
																	uStack_b8 = uStack_e0;
																	if (pWVar5 != null) {
																		uVar1 = this._size;
																		if (uVar1 < (uint)pWVar5.Length) {
																			this._size = uVar1 + 1;
																			pWVar2 = pWVar5.m_Items + (int)uVar1;
																			pWVar2.loose = (bool)(undefined1)uStack_c8;
																			pWVar2.body = uStack_c8._1_1_;
																			*(undefined6 *)&pWVar2.field_0x22 = uStack_c8._2_6_;
																			pWVar5[(int)uVar1].mask = uStack_e0;
																			pWVar5[(int)uVar1].name = pSStack_e8;
																			pWVar5[(int)uVar1].slicedBy = uStack_d0;
																			pWVar5[(int)uVar1].half = (int)uStack_d8;
																			*(undefined4 *)&pWVar5[(int)uVar1].field_0x14 = uStack_d8._4_4_;
																			func_0x026009b8(pWVar5.m_Items + (int)uVar1,0);
																			return this;
																		}
																		WStack_90.name = pSStack_e8;
																		WStack_90.slicedBy = uStack_d0;
																		WStack_90.half = (int)uStack_d8;
																		WStack_90._20_4_ = uStack_d8._4_4_;
																		WStack_90.loose = (bool)(undefined1)uStack_c8;
																		WStack_90.body = uStack_c8._1_1_;
																		WStack_90._34_6_ = uStack_c8._2_6_;
																		WStack_90.mask = uStack_e0;
																		System_Collections_Generic_List<GoreSeeThroughSelfTest_State>.AddWithResize(this,&WStack_90, *(MethodInfo_35FA8D0 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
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
				}
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GoreSeeThroughSelfTest.<Scan>d__36))]
	public static IEnumerator Scan(Vector3 at, Action<string> done)
	{
		System_Collections_IEnumerator_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Dev_GoreSeeThroughSelfTest_<Scan>d__36_TypeInfo,method);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		*(float *)&this[1].monitor = at.x;
		*(float *)((long)&this[1].monitor + 4) = at.y;
		*(float *)&this[1].field_0x10 = at.z;
		*(System_Action_string__o **)&this[4].field_0x10 = done;
		func_0x026009b8(&this[4].field_0x10,done);
		return this;
	}

	private static bool PastRemovedOnly(Ray worldRay, Transform hb, GoreSeeThroughSelfTest.State st, GoreHeadView view)
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		MethodInfo *pMVar7;
		bool bVar8;
		Wardraft_Combat_Gore_GoreHeadAsset_o *x;
		System_Collections_Generic_List_T__o *pSVar9;
		System_Collections_Generic_List_ValueTuple_Vector3____int_____o **ppSVar10;
		UnityEngine_Vector3_array *item1;
		System_Int32_array *item2;
		UnityEngine_Transform_o *x_00;
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar12;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar14;
		Wardraft_Combat_Gore_GoreHeadView_o *method_00;
		UnityEngine_Mesh_array *pUVar15;
		System_Object_array *pSVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Dev_GoreSeeThroughSelfTest_StaticFields *pWVar18;
		uint uVar19;
		int index;
		int iVar20;
		ulong uVar21;
		UnityEngine_Object_o *x_01;
		long lVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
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
		UnityEngine_Vector3_o UVar40;
		UnityEngine_Vector3_o UVar41;
		System_ValueTuple_object__object__o SVar42;
		float fStack_138;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_o WStack_130;
		Wardraft_Dev_GoreSeeThroughSelfTest_State_o WStack_100;
		System_ValueTuple_object__object__o SStack_d0;
		int iStack_c0;
		undefined4 uStack_bc;
		ulonglong uStack_b8;
		undefined8 uStack_b0;
		Il2CppObject *pIVar11;
		Il2CppObject *pIVar13;

		method_00 = view;
		x = Wardraft_Combat_Gore_GoreHeadAsset.Get();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar8 = UnityEngine_Object.op_Equality(x,null);
		if (bVar8) {
			return false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar14 = 0x0;
		bVar8 = UnityEngine_Object.op_Equality(hb,null);
		if (bVar8) {
			return false;
		}
		if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Dev_GoreSeeThroughSelfTest.intactTris == null) {
			pSVar9 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<Vector3[],_int[]>>_TypeInfo);
			System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(pSVar9, Method_System_Collections_Generic_List<ValueTuple<Vector3[],_int[]>>__ctor__);
			if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar10 = &Wardraft_Dev_GoreSeeThroughSelfTest.intactTris;
			*ppSVar10 = pSVar9;
			func_0x026009b8(ppSVar10,pSVar9);
			lVar22 = 4;
			do {
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((x == null) || (pUVar15 = x.intact, pUVar15 == null)) goto LAB_0295cc04;
				uVar21 = lVar22 - 4;
				if ((uint)pUVar15.Length <= uVar21) goto LAB_0295cc00;
				x_01 = pUVar15[lVar22 + -4];
				pSVar9 =  Wardraft_Dev_GoreSeeThroughSelfTest.intactTris;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar8 = UnityEngine_Object.op_Inequality(x_01,null);
				if (bVar8) {
					pUVar15 = x.intact;
					if (pUVar15 == null) goto LAB_0295cc04;
					if ((uint)pUVar15.Length <= uVar21) {
		LAB_0295cc00:
						ThrowIndexOutOfRangeException();
					}
					if (pUVar15[lVar22 + -4] == null) goto LAB_0295cc04;
					item1 = UnityEngine_Mesh.get_vertices(pUVar15[lVar22 + -4]);
					pUVar15 = x.intact;
					if (pUVar15 == null) goto LAB_0295cc04;
					if ((uint)pUVar15.Length <= uVar21) goto LAB_0295cc00;
					if (pUVar15[lVar22 + -4] == null) goto LAB_0295cc04;
					item2 = UnityEngine_Mesh.get_triangles(pUVar15[lVar22 + -4]);
				}
				else {
					item1 = func_0x02600adc(UnityEngine_Vector3___TypeInfo,0);
					item2 = func_0x02600adc(int___TypeInfo,0);
				}
				SStack_d0.Item1 = 0x0;
				SStack_d0.Item2 = 0x0;
				method_00 =  Method_System_ValueTuple<Vector3[],_int[]>__ctor__;
				System_ValueTuple<object,_object>.ctor(&SStack_d0,&item1.obj,&item2.obj, Method_System_ValueTuple<Vector3[],_int[]>__ctor__);
				pMVar7 = Method_System_Collections_Generic_List<ValueTuple<Vector3[],_int[]>>_Add__;
				SVar42.Item2 = SStack_d0.Item2;
				SVar42.Item1 = SStack_d0.Item1;
				if (pSVar9 == null) goto LAB_0295cc04;
				pSVar16 = pSVar9._items;
				pSVar9._version = pSVar9._version + 1;
				if (pSVar16 == null) goto LAB_0295cc04;
				uVar3 = pSVar9._size;
				pWVar14 = SStack_d0.Item2;
				if (uVar3 < (uint)pSVar16.Length) {
					pSVar9._size = uVar3 + 1;
					pSVar16[(long)(int)uVar3 * 2] = SStack_d0.Item1;
					pSVar16[(long)(int)uVar3 * 2 + 1] = SStack_d0.Item2;
					func_0x026009b8(pSVar16.m_Items + (long)(int)uVar3 * 2,0);
				}
				else {
					method_00 = *(Wardraft_Combat_Gore_GoreHeadView_o **) (*(long *)(*(long *)(pMVar7 + 0x20) + 0xc0) + 0x70);
					System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar9,SVar42,method_00);
				}
				lVar22 = lVar22 + 1;
			} while (lVar22 != 0x16);
		}
		if ((st.loose & 1U) != 0) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar14 = 0x0;
			bVar8 = UnityEngine_Object.op_Inequality(view,null);
			if (bVar8) {
				if (view == null) goto LAB_0295cc04;
				x_00 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				pWVar14 = 0x0;
				bVar8 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar8) {
					hb = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(view);
				}
			}
		}
		if (hb != null) {
			UVar40 = UnityEngine_Transform.InverseTransformPoint(hb,worldRay.m_Origin);
			UVar41 = UnityEngine_Transform.InverseTransformDirection(hb,worldRay.m_Direction);
			fVar34 = UVar41.z;
			fVar33 = UVar41.y;
			fVar32 = UVar41.x;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar23 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar33 * fVar33);
			if (fVar23 <= 1e-05) {
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar32 = (pUVar17.zeroVector).x;
				fVar33 = (pUVar17.zeroVector).y;
				fVar34 = (pUVar17.zeroVector).z;
			}
			else {
				fVar32 = fVar32 / fVar23;
				fVar33 = fVar33 / fVar23;
				fVar34 = fVar34 / fVar23;
			}
			fStack_138 = 3.4028235e+38;
			index = 0;
			fVar23 = -1.0;
			iVar20 = -1;
			while( true ) {
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar9 =  Wardraft_Dev_GoreSeeThroughSelfTest.intactTris;
				if (pSVar9 == null) break;
				if (pSVar9._size <= index) {
					if (iVar20 < 0) {
						return (bool)(st.loose & 1);
					}
					if ((st.loose & 1U) != 0) {
						return false;
					}
					uStack_b0._0_1_ = st.loose;
					uStack_b0._1_1_ = st.body;
					uStack_b0._2_6_ = *(undefined6 *)&st.field_0x22;
					SStack_d0.Item2 = st.mask;
					SStack_d0.Item1 = st.name;
					uStack_b8 = st.slicedBy;
					iStack_c0 = st.half;
					uStack_bc = *(undefined4 *)&st.field_0x14;
					pWVar12 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar12 = func_0x02600b6c();
					}
					WStack_100.mask = (ulonglong)SStack_d0.Item2;
					WStack_100.name = SStack_d0.Item1;
					WStack_100.slicedBy = uStack_b8;
					WStack_100.half = iStack_c0;
					WStack_100._20_4_ = uStack_bc;
					WStack_100.loose = uStack_b0._0_1_;
					WStack_100.body = uStack_b0._1_1_;
					WStack_100._34_6_ = uStack_b0._2_6_;
					bVar8 = Wardraft_Dev_GoreSeeThroughSelfTest.Removed((int)pWVar12,&WStack_100,pWVar14,method_00);
					if (!bVar8) {
						return false;
					}
					uStack_b0._0_1_ = st.loose;
					uStack_b0._1_1_ = st.body;
					uStack_b0._2_6_ = *(undefined6 *)&st.field_0x22;
					SStack_d0.Item2 = st.mask;
					SStack_d0.Item1 = st.name;
					uStack_b8 = st.slicedBy;
					iStack_c0 = st.half;
					uStack_bc = *(undefined4 *)&st.field_0x14;
					pWVar12 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
					if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
						pWVar12 = func_0x02600b6c();
					}
					WStack_130.mask = (ulonglong)SStack_d0.Item2;
					WStack_130.name = SStack_d0.Item1;
					WStack_130.slicedBy = uStack_b8;
					WStack_130.half = iStack_c0;
					WStack_130._20_4_ = uStack_bc;
					WStack_130.loose = uStack_b0._0_1_;
					WStack_130.body = uStack_b0._1_1_;
					WStack_130._34_6_ = uStack_b0._2_6_;
					bVar8 = Wardraft_Dev_GoreSeeThroughSelfTest.Removed((int)pWVar12,&WStack_130,pWVar14,method_00);
					if (bVar8) {
						fVar31 = 0.005;
						pWVar12 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
						do {
							if ((pWVar12._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar12 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
							}
							pWVar18 = pWVar12.static_fields;
							fVar24 = fVar23 + fVar31;
							if (UVar40.y + fVar33 * fVar24 < pWVar18.NeckTopY) {
								if ((pWVar12._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar18 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
								}
								fVar25 = (pWVar18.NeckAxis).x;
								fVar26 = (pWVar18.NeckAxis).y;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar25 = (UVar40.x + fVar32 * fVar24) - fVar25;
								fVar26 = (UVar40.z + fVar34 * fVar24) - fVar26;
								pWVar12 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
								if (SQRT(fVar25 * fVar25 + fVar26 * fVar26) < Wardraft_Dev_GoreSeeThroughSelfTest.NeckRadius) {
									return false;
								}
							}
							fVar31 = fVar31 + 0.005;
							if (0.15 <= fVar31) {
								return true;
							}
						} while( true );
					}
					return false;
				}
				if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar9 =  Wardraft_Dev_GoreSeeThroughSelfTest.intactTris;
					if (pSVar9 == null) break;
				}
				pWVar14 =  Method_System_Collections_Generic_List<ValueTuple<Vector3[],_int[]>>_get_Item__;
				SVar42 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(pSVar9,index,  Method_System_Collections_Generic_List<ValueTuple<Vector3[],_int[]>>_get_Item__);
				pIVar13 = SVar42.Item2;
				pIVar11 = SVar42.Item1;
				if (pIVar13 == null) break;
				uVar3 = *(uint *)&pIVar13[1].monitor;
				if (0 < (int)uVar3) {
					uVar19 = 2;
					fVar31 = fVar23;
					do {
						if (uVar3 <= uVar19 - 2) goto LAB_0295cc00;
						if (pIVar11 == null) goto LAB_0295cc04;
						uVar4 = *(uint *)((long)&pIVar13[2].klass + (long)(int)(uVar19 - 2) * 4);
						uVar2 = *(uint *)&pIVar11[1].monitor;
						if ((((uVar2 <= uVar4) || (uVar3 <= uVar19 - 1)) || (uVar5 = *(uint *)((long)&pIVar13[2].klass + (long)(int)(uVar19 - 1) * 4), uVar2 <= uVar5)) || ((uVar3 <= uVar19 || (uVar6 = *(uint *)((long)&pIVar13[2].klass + (long)(int)uVar19 * 4), uVar2 <= uVar6)))) goto LAB_0295cc00;
						fVar36 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar4 * 0xc);
						fVar35 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar4 * 0xc + 4);
						fVar30 = *(float *)((long)&pIVar11[2].monitor + (long)(int)uVar4 * 0xc);
						fVar27 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar5 * 0xc) - fVar36;
						fVar28 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar5 * 0xc + 4) - fVar35;
						fVar29 = *(float *)((long)&pIVar11[2].monitor + (long)(int)uVar5 * 0xc) - fVar30;
						fVar26 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar6 * 0xc) - fVar36;
						fVar25 = *(float *)((long)&pIVar11[2].klass + (long)(int)uVar6 * 0xc + 4) - fVar35;
						fVar24 = *(float *)((long)&pIVar11[2].monitor + (long)(int)uVar6 * 0xc) - fVar30;
						fVar38 = fVar33 * fVar24 - fVar34 * fVar25;
						fVar39 = fVar34 * fVar26 - fVar32 * fVar24;
						fVar37 = fVar32 * fVar25 - fVar33 * fVar26;
						fVar23 = fVar29 * fVar37 + fVar27 * fVar38 + fVar28 * fVar39;
						if (1e-12 <= ABS(fVar23)) {
							fVar36 = UVar40.x - fVar36;
							fVar35 = UVar40.y - fVar35;
							fVar30 = UVar40.z - fVar30;
							fVar23 = 1.0 / fVar23;
							fVar37 = (fVar30 * fVar37 + fVar36 * fVar38 + fVar35 * fVar39) * fVar23;
							if ((fVar37 < 0.0) || (1.0 < fVar37)) goto LAB_0295c944;
							fVar38 = fVar35 * fVar29 - fVar30 * fVar28;
							fVar29 = fVar30 * fVar27 - fVar36 * fVar29;
							fVar27 = fVar36 * fVar28 - fVar35 * fVar27;
							fVar28 = (fVar34 * fVar27 + fVar32 * fVar38 + fVar33 * fVar29) * fVar23;
							if ((fVar28 < 0.0) || ((1.0 < fVar37 + fVar28 || (fVar23 = (fVar27 * fVar24 + fVar38 * fVar26 + fVar29 * fVar25) * fVar23, fVar23 < 0.0)))) goto LAB_0295c944;
							fVar24 = fVar23;
							iVar1 = index;
							if (fStack_138 <= fVar23) {
								fVar24 = fStack_138;
								iVar1 = iVar20;
							}
							iVar20 = iVar1;
							fStack_138 = fVar24;
							if (fVar23 <= fVar31) goto LAB_0295c944;
						}
						else {
		LAB_0295c944:
							fVar23 = fVar31;
						}
						iVar1 = uVar19 + 1;
						uVar19 = uVar19 + 3;
						fVar31 = fVar23;
					} while (iVar1 < (int)uVar3);
				}
				index = index + 1;
			}
		}
		LAB_0295cc04:
		ThrowNullReferenceException();
	}

	private static bool Removed(int r, GoreSeeThroughSelfTest.State st, GoreHeadView view)
	{
		bool bVar1;
		ulonglong mask;

		if ((st.loose & 1U) == 0) {
			mask = st.mask;
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Combat_Gore_HeadGore.Decapitated(mask);
			if (!bVar1) {
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return (Wardraft_Combat_Gore_HeadGore.AllGone & (mask ^ 0xffffffffffffffff)) == 0;
			}
			bVar1 = true;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static void KillModel(GameObject model, GoreHeadView view)
	{
		bool bVar1;
		UnityEngine_Object_o *pUVar2;
		UnityEngine_Rigidbody_o *this;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(view,null);
		if (bVar1) {
			if (view == null) {
		LAB_0295cdd8:
				ThrowNullReferenceException();
			}
			pUVar2 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(view);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
			if (bVar1) {
				this = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(view);
				if (this == null) goto LAB_0295cdd8;
				pUVar2 =  UnityEngine_Component.get_gameObject(this);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				UnityEngine_Object.DestroyImmediate(pUVar2);
			}
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(model,null);
		if (bVar1) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pcRam0000000005e1af80 == (code *)0x0) {
				pcRam0000000005e1af80 = (code *)func_0x026009d0(&UNK_0115c6b2 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam0000000005e1af80)(model,0);
			return;
		}
		return;
	}

	private static bool[] Grab(Camera cam, RenderTexture rt, Texture2D tex, out Color32[] px)
	{
		uint uVar1;
		undefined1 auVar2 [16];
		int iVar3;
		int iVar4;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Color32_array *pUVar5;
		System_Boolean_array *pSVar6;
		ulong uVar7;
		byte *pbVar8;
		bool bVar9;

		if (cam != null) {
			UnityEngine_Camera.Render(cam);
			value = UnityEngine_RenderTexture.get_active();
			UnityEngine_RenderTexture.set_active(rt);
			if (rt != null) {
				iVar3 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
				iVar4 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
				if (tex != null) {
					auVar2._4_4_ = (float)iVar4;
					auVar2._0_4_ = (float)iVar3;
					auVar2._8_8_ = 0;
					UnityEngine_Texture2D.ReadPixels(tex,(UnityEngine_Rect_o)(auVar2 << 0x40),0,0);
					UnityEngine_Texture2D.Apply(tex,false);
					UnityEngine_RenderTexture.set_active(value);
					pUVar5 = UnityEngine_Texture2D.GetPixels32(tex);
					*px = pUVar5;
					func_0x026009b8(px,pUVar5);
					if (*px != null) {
						pSVar6 = func_0x02600adc(bool_.TypeInfo,(int)(*px).Length);
						pUVar5 = *px;
						if (pUVar5 != null) {
							uVar1 = (uint)pUVar5.Length;
							if (0 < (long)((ulong)uVar1 << 0x20)) {
								uVar7 = 0;
								pbVar8 = (byte *)((long)&pUVar5[0].rgba + 2);
								do {
									if (uVar1 <= uVar7) {
		LAB_0295cf78:
										ThrowIndexOutOfRangeException();
									}
									if ((pbVar8[-2] < 0xf1) || (0xe < pbVar8[-1])) {
										bVar9 = false;
									}
									else {
										bVar9 = 0xf0 < *pbVar8;
									}
									if (pSVar6 == null) goto LAB_0295cf7c;
									if ((uint)pSVar6.Length <= (uint)uVar7) goto LAB_0295cf78;
									pSVar6[uVar7] = bVar9;
									uVar7 = uVar7 + 1;
									pbVar8 = pbVar8 + 4;
								} while ((long)uVar7 < (long)(int)uVar1);
							}
							return pSVar6;
						}
					}
				}
			}
		}
		LAB_0295cf7c:
		ThrowNullReferenceException();
	}

	private static int Holes(bool[] bg1, bool[] bg0, int W, out bool[] holes, float cx, float cy, float rad)
	{
		uint uVar1;
		uint uVar2;
		ulonglong uVar3;
		uint uVar4;
		long lVar5;
		System_Collections_Generic_Queue_int__o *this;
		System_Boolean_array *pSVar6;
		long lVar7;
		int iVar8;
		char *pcVar9;
		ulong uVar10;
		int iVar11;
		int iVar12;
		int iVar13;
		float fVar14;
		float fVar15;

		uVar2 = W * W;
		lVar5 = func_0x02600adc(bool___TypeInfo,uVar2);
		this =  func_0x02600c80(System_Collections_Generic_Queue<int>_TypeInfo);
		System_Collections_Generic_Queue<int>.ctor(this,Method_System_Collections_Generic_Queue<int>__ctor__);
		if (0 < W) {
			if (this == null) goto LAB_0295d348;
			iVar12 = 0;
			iVar13 = 0;
			do {
				System_Collections_Generic_Queue<int>.Enqueue(this,iVar13, Method_System_Collections_Generic_Queue<int>_Enqueue__);
				System_Collections_Generic_Queue<int>.Enqueue(this,(W + -1) * W + iVar13, Method_System_Collections_Generic_Queue<int>_Enqueue__);
				System_Collections_Generic_Queue<int>.Enqueue(this,iVar12, Method_System_Collections_Generic_Queue<int>_Enqueue__);
				iVar12 = W + iVar12;
				System_Collections_Generic_Queue<int>.Enqueue(this,iVar12 + -1, Method_System_Collections_Generic_Queue<int>_Enqueue__);
				iVar13 = iVar13 + 1;
			} while (W != iVar13);
		}
		if (this != null) {
			iVar13 = *(int *)(this + 0x20);
			while (0 < iVar13) {
				uVar4 = System_Collections_Generic_Queue<int>.Dequeue(this, Method_System_Collections_Generic_Queue<int>_Dequeue__);
				if ((-1 < (int)uVar4) && ((int)uVar4 < (int)uVar2)) {
					if (lVar5 == 0) goto LAB_0295d348;
					if (*(uint *)(lVar5 + 0x18) <= uVar4) goto LAB_0295d344;
					pcVar9 = (char *)(lVar5 + (ulong)uVar4 + 0x20);
					if (*pcVar9 == '\0') {
						if (bg1 == null) goto LAB_0295d348;
						if ((uint)bg1.Length <= uVar4) goto LAB_0295d344;
						if (bg1[uVar4] != false) {
							iVar13 = 0;
							if (W != 0) {
								iVar13 = (int)uVar4 / W;
							}
							iVar13 = uVar4 - iVar13 * W;
							*pcVar9 = '\x01';
							if (0 < iVar13) {
								System_Collections_Generic_Queue<int>.Enqueue(this,uVar4 - 1,  Method_System_Collections_Generic_Queue<int>_Enqueue__);
							}
							if (iVar13 < W + -1) {
								System_Collections_Generic_Queue<int>.Enqueue(this,uVar4 + 1,  Method_System_Collections_Generic_Queue<int>_Enqueue__);
							}
							System_Collections_Generic_Queue<int>.Enqueue(this,uVar4 - W, Method_System_Collections_Generic_Queue<int>_Enqueue__);
							System_Collections_Generic_Queue<int>.Enqueue(this,uVar4 + W, Method_System_Collections_Generic_Queue<int>_Enqueue__);
						}
					}
				}
				iVar13 = *(int *)(this + 0x20);
			}
			pSVar6 = func_0x02600adc(bool___TypeInfo,uVar2);
			*holes = pSVar6;
			func_0x026009b8(holes,pSVar6);
			if ((int)uVar2 < 1) {
				iVar13 = 0;
			}
			else {
				if (bg1 == null) goto LAB_0295d348;
				uVar3 = bg1.Length;
				uVar10 = 0;
				iVar13 = 0;
				do {
					if ((uint)uVar3 <= uVar10) {
		LAB_0295d344:
						ThrowIndexOutOfRangeException();
					}
					if (bg1[uVar10] != false) {
						if (lVar5 == 0) goto LAB_0295d348;
						if ((*(ulong *)(lVar5 + 0x18) & 0xffffffff) <= uVar10) goto LAB_0295d344;
						if (*(char *)(lVar5 + uVar10 + 0x20) == '\0') {
							if (bg0 != null) {
								if ((uint)bg0.Length <= uVar10) goto LAB_0295d344;
								if (bg0[uVar10] != false) goto LAB_0295d228;
							}
							iVar12 = 0;
							iVar8 = (int)uVar10;
							if (W != 0) {
								iVar12 = iVar8 / W;
							}
							fVar14 = ((float)iVar12 + 0.5) - cy;
							fVar15 = ((float)(iVar8 - iVar12 * W) + 0.5) - cx;
							if (fVar15 * fVar15 + fVar14 * fVar14 <= rad * rad) {
								iVar11 = W * (iVar12 + -1);
								uVar4 = 0xffffffff;
								do {
									lVar7 = 3;
									uVar1 = ~(iVar12 * W) + iVar8;
									do {
										if ((((int)(uVar4 + iVar12) < W) && ((int)uVar1 < W)) && (-1 < (int)(uVar1 | uVar4 + iVar12))) {
											if ((uint)*(ulong *)(lVar5 + 0x18) <= iVar11 + uVar1) goto LAB_0295d344;
											if (*(char *)(lVar5 + (int)(iVar11 + uVar1) + 0x20) != '\0') goto LAB_0295d228;
										}
										lVar7 = lVar7 + -1;
										uVar1 = uVar1 + 1;
									} while (lVar7 != 0);
									uVar4 = uVar4 + 1;
									iVar11 = iVar11 + W;
								} while (uVar4 < 2);
								pSVar6 = *holes;
								if (pSVar6 == null) goto LAB_0295d348;
								if ((uint)pSVar6.Length <= uVar10) goto LAB_0295d344;
								iVar13 = iVar13 + 1;
								pSVar6[uVar10] = true;
							}
						}
					}
		LAB_0295d228:
					uVar10 = uVar10 + 1;
				} while (uVar10 != uVar2);
			}
			return iVar13;
		}
		LAB_0295d348:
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
		Wardraft_Dev_GoreSeeThroughSelfTest_c *pWVar1;
		System_Single_array *array;
		System_Single_array **ppSVar2;
		System_Int32_array *array_00;
		System_Int32_array **ppSVar3;
		System_String_array *pSVar4;
		System_String_array **ppSVar5;
		System_Collections_Generic_Dictionary_int__Material__o *this;
		System_Collections_Generic_Dictionary_int__Material__o **ppSVar6;
		Wardraft_Dev_GoreSeeThroughSelfTest_StaticFields *pWVar7;

		Wardraft_Dev_GoreSeeThroughSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields,"");
		array = func_0x02600adc(float___TypeInfo,3);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_07B7FA1FFDEED590B3F90D58BAB2A312B90A2A33163EFB137CE734C163851511);
		ppSVar2 = &Wardraft_Dev_GoreSeeThroughSelfTest.Distances;
		*ppSVar2 = array;
		func_0x026009b8(ppSVar2,array);
		Wardraft_Dev_GoreSeeThroughSelfTest.YawStep = 0xf;
		array_00 = func_0x02600adc(int___TypeInfo,10);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array_00, _Field_<PrivateImplementationDetails>_3517472D2487EF35DAD8CF40F11B2F706683DADF58ACA8969EA0DD8C9D1D4D8E);
		ppSVar3 = &Wardraft_Dev_GoreSeeThroughSelfTest.Pitches;
		*ppSVar3 = array_00;
		func_0x026009b8(ppSVar3,array_00);
		pWVar1 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo;
		pWVar7 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
		(pWVar7.NeckAim).x = 0.0;
		(pWVar7.NeckAim).y = -0.075;
		(pWVar7.NeckAim).z = -0.035;
		pWVar1.static_fields.ImageDir = "References/v39_1130/gore_build/renders/seethrough/";
		func_0x026009b8();
		pWVar7 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
		(pWVar7.TorsoBox).x = 0.21;
		(pWVar7.TorsoBox).y = 0.0;
		pWVar7.HeadRadius = 0.2;
		pWVar7.HeadRayRadius = 0.15;
		(pWVar7.TorsoBox).z = 0.13;
		pSVar4 = func_0x02600adc(string___TypeInfo,4);
		if (pSVar4 != null) {
			if ((int)pSVar4.Length != 0) {
				pSVar4[0] = "Wear_SantaHat";
				func_0x026009b8(pSVar4.m_Items);
				if (1 < (uint)pSVar4.Length) {
					pSVar4[1] = "Wear_Helmet_Black";
					func_0x026009b8(pSVar4.m_Items + 1);
					if (2 < (uint)pSVar4.Length) {
						pSVar4[2] = "Wear_Helmet_Green";
						func_0x026009b8(pSVar4.m_Items + 2);
						if (3 < (uint)pSVar4.Length) {
							pSVar4[3] = "Wear_Helmet_Tan";
							func_0x026009b8();
							ppSVar5 = &Wardraft_Dev_GoreSeeThroughSelfTest.Hats;
							*ppSVar5 = pSVar4;
							func_0x026009b8(ppSVar5,pSVar4);
							this =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_Material>_TypeInfo);
							System_Collections_Generic_Dictionary<int,_object>.ctor(this,  Method_System_Collections_Generic_Dictionary<int,_Material>__ctor__);
							ppSVar6 = &Wardraft_Dev_GoreSeeThroughSelfTest.maskMats;
							*ppSVar6 = this;
							func_0x026009b8(ppSVar6,this);
							pWVar7 = Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo.static_fields;
							pWVar7.NeckTopY = 0.07;
							pWVar7.NeckRadius = 0.05;
							(pWVar7.NeckAxis).x = 0.0;
							(pWVar7.NeckAxis).y = 0.0;
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static GameObject <Scan>g__Spawn|36_0(out Transform hbOut, out GoreHeadView vOut, ref GoreSeeThroughSelfTest.<>c__DisplayClass36_0 , ref GoreSeeThroughSelfTest.<>c__DisplayClass36_1 )
	{
		float i;
		uint uVar1;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		Il2CppClass *pIVar2;
		bool bVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Renderer_o *__this_00;
		UnityEngine_Material_array *value;
		System_String_o *pSVar4;
		UnityEngine_Material_o *pUVar5;
		long lVar6;
		System_Object_array *pSVar7;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method;
		ulong uVar10;
		uint uVar11;
		UnityEngine_Transform_o *headBone;
		Il2CppObject *pIVar12;
		UnityEngine_Object_o *pUVar13;
		long lVar14;
		ulong uVar15;

		pIVar12 = *param_4;
		position = *param_3;
		rotation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  UnityEngine_Object.Instantiate<object>(pIVar12,position,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if (this == null) goto LAB_0295da40;
		__this_00 =  UnityEngine_GameObject.GetComponentInChildren<object>(this, Method_UnityEngine_GameObject_GetComponentInChildren<SkinnedMeshRenderer>__);
		if (param_4[1] == null) {
			if (__this_00 == null) goto LAB_0295da40;
		}
		else {
			pIVar12 = System_Array.Clone(param_4[1]);
			pIVar2 = UnityEngine_Material___TypeInfo;
			if (pIVar12 == null) goto LAB_0295da40;
			value = func_0x02600b70(pIVar12,UnityEngine_Material___TypeInfo);
			if (value == null) {
				ThrowInvalidCastException(pIVar12,pIVar2);
			}
			if (0 < (int)value.Length) {
				lVar14 = 0;
				uVar15 = 0;
				uVar10 = value.Length & 0xffffffff;
				do {
					if (uVar10 <= uVar15) goto LAB_0295da3c;
					pUVar13 = value[uVar15];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar13,null);
					if (bVar3) {
						if ((uint)value.Length <= uVar15) goto LAB_0295da3c;
						if ((value[uVar15] == null) || (pSVar4 = UnityEngine_Object.get_name(value[uVar15]), pSVar4 == null)) goto LAB_0295da40;
						bVar3 = System_String.StartsWith(pSVar4,"M_Player_Balaclava");
						if (bVar3) {
							i = param_3[2].x;
							method = extraout_x1;
							if ((Wardraft_Dev_GoreSeeThroughSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								method = extraout_x1_00;
							}
							pUVar5 = Wardraft_Dev_GoreSeeThroughSelfTest.MaskMaterial((int)i,method);
							if ((uint)value.Length <= uVar15) goto LAB_0295da3c;
							value[uVar15] = pUVar5;
							func_0x026009b8((long)value.m_Items + lVar14,pUVar5);
						}
					}
					uVar1 = (uint)value.Length;
					uVar10 = (ulong)uVar1;
					uVar15 = uVar15 + 1;
					lVar14 = lVar14 + 8;
				} while ((long)uVar15 < (long)(int)uVar1);
			}
			if (__this_00 == null) goto LAB_0295da40;
			UnityEngine_Renderer.set_sharedMaterials(__this_00,value);
		}
		UnityEngine_SkinnedMeshRenderer.set_updateWhenOffscreen(__this_00,true);
		*param_1 = 0;
		func_0x026009b8(param_1,0);
		pSVar7 = UnityEngine_GameObject.GetComponentsInChildren<object>(this, Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
		if (pSVar7 != null) {
			uVar1 = (uint)pSVar7.Length;
			if (0 < (int)uVar1) {
				uVar11 = 0;
				do {
					if (uVar1 <= uVar11) {
		LAB_0295da3c:
						ThrowIndexOutOfRangeException();
					}
					pUVar13 = pSVar7[(int)uVar11];
					if (pUVar13 == null) goto LAB_0295da40;
					pSVar4 = UnityEngine_Object.get_name(pUVar13);
					bVar3 = System_String.op_Equality(pSVar4,"Bone.032");
					if (bVar3) {
						*param_1 = pUVar13;
						func_0x026009b8(param_1,pUVar13);
					}
					uVar1 = (uint)pSVar7.Length;
					uVar11 = uVar11 + 1;
				} while ((int)uVar11 < (int)uVar1);
			}
			headBone = *param_1;
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Combat_Gore_GoreHeadView.Attach(this,__this_00,headBone,0);
			*param_2 = pWVar8;
			func_0x026009b8(param_2,pWVar8);
			return this;
		}
		LAB_0295da40:
		ThrowNullReferenceException();
	}
}

