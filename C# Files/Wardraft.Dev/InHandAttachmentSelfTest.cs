// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class InHandAttachmentSelfTest.<>c // TypeDefIndex: 1149
{
	// Fields
	public static readonly InHandAttachmentSelfTest.<>c <>9; // 0x0
	[TupleElementNames(new[] { "name", "mat" })]
	public static Converter<ValueTuple<string, Material>, string> <>9__20_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_InHandAttachmentSelfTest___c_o *this;
		Wardraft_Dev_InHandAttachmentSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_InHandAttachmentSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_InHandAttachmentSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_InHandAttachmentSelfTest_<>c_TypeInfo.static_fields;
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

	internal string <Test>b__20_0(ValueTuple<string, Material> s)
	{
		return s.Item1;
	}
}

// Namespace: 
[CompilerGenerated]
private struct InHandAttachmentSelfTest.<>c__DisplayClass25_0 // TypeDefIndex: 1150
{
	// Fields
	public List<Transform> attRoots; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class InHandAttachmentSelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1151
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public InHandAttachmentSelfTest <>4__this; // 0x20
	private ItemPrefabLibrary <lib>5__2; // 0x28
	private AttachmentLibrary <alib>5__3; // 0x30
	private HandGrabber <hand>5__4; // 0x38
	private NetworkDemoDriver <driver>5__5; // 0x40
	private Dictionary<string, Loadout> <savedLoadouts>5__6; // 0x48
	[TupleElementNames(new[] { "name", "mat" })]
	private List<ValueTuple<string, Material>> <skins>5__7; // 0x50
	private Camera <cam>5__8; // 0x58
	private RenderTexture <rt>5__9; // 0x60
	private string[] <>7__wrap9; // 0x68
	private int <>7__wrap10; // 0x70
	private string <key>5__12; // 0x78
	private GameObject <prefab>5__13; // 0x80
	private GunSpec <spec>5__14; // 0x88
	private List<Loadout> <loadouts>5__15; // 0x90
	private int <okCases>5__16; // 0x98
	private int <nCases>5__17; // 0x9C
	private string <firstWhy>5__18; // 0xA0
	[TupleElementNames(new[] { "label", "tex" })]
	private List<ValueTuple<string, Texture2D>> <tiles>5__19; // 0xA8
	[TupleElementNames(new[] { "mesh", "lp", "lr" })]
	private Dictionary<string, ValueTuple<Mesh, Vector3, Quaternion>> <bodyPaths>5__20; // 0xB0
	private HashSet<Mesh> <gunMeshes>5__21; // 0xB8
	private int <bareVisible>5__22; // 0xC0
	private GameObject <bare>5__23; // 0xC8
	[TupleElementNames(new[] { "name", "mat" })]
	private List.Enumerator<ValueTuple<string, Material>> <>7__wrap23; // 0xD0
	[TupleElementNames(new[] { "name", "mat" })]
	private ValueTuple<string, Material> <skin>5__25; // 0xF0
	private List.Enumerator<Loadout> <>7__wrap25; // 0x100
	private Loadout <l>5__27; // 0x118
	private int <copy>5__28; // 0x11C
	private bool <held>5__29; // 0x120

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

		iVar1 = this.__1__state;
		if (2 < iVar1 - 2U) {
			if (iVar1 == -3) goto LAB_02a03d5c;
			if (iVar1 != -4) {
				return;
			}
		}
		Wardraft_Dev_InHandAttachmentSelfTest_<Test>d__20.<>m__Finally2(this,method);
		LAB_02a03d5c:
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		System_Collections_Generic_HashSet_Mesh__o *gunMeshes;
		ushort uVar2;
		System_ValueTuple_object__object__o item;
		System_ValueTuple_object__object__o item_00;
		System_ValueTuple_object__object__o item_01;
		Wardraft_Dev_InHandAttachmentSelfTest_c *pWVar3;
		UnityEngine_Vector2_o UVar4;
		Wardraft_Dev_InHandAttachmentSelfTest__Test_d__20_o *pWVar5;
		byte bVar6;
		bool bVar7;
		Wardraft_Weapons_Attachments_Loadout_o WVar8;
		ushort uVar9;
		int iVar10;
		System_Collections_Generic_Dictionary_string__Loadout__o *pSVar11;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_Weapons_Attachments_GunAttachments_o *__this_01;
		Wardraft_Interaction_IHandInteractable_o *item_02;
		System_String_o *pSVar12;
		System_Collections_Generic_IEnumerable_Material__o *pSVar13;
		VirtualInvokeData *pVVar14;
		UnityEngine_Texture2D_o *item2;
		long *plVar15;
		undefined8 *puVar16;
		System_Collections_Generic_List_ValueTuple_string__Material___o *pSVar17;
		System_Converter_ValueTuple_string__Material___string__o **ppSVar18;
		System_Collections_Generic_IEnumerable_string__o *values;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar19;
		UnityEngine_Object_o *pUVar20;
		ulong uVar21;
		System_Collections_Generic_List_Loadout__o *pSVar22;
		System_Collections_Generic_Dictionary_string__ValueTuple_Mesh__Vector3__Quaternion___o *pSVar23;
		UnityEngine_Object_o *pUVar24;
		UnityEngine_Transform_o *root;
		UnityEngine_Mesh_o *item1;
		System_Collections_Generic_HashSet_object__o *__this_02;
		System_Collections_Generic_List_AttachmentLibrary_StripEntry__o *__this_03;
		System_Collections_Generic_List_AttachmentLibrary_IronsEntry__o *__this_04;
		System_Object_array *pSVar25;
		long lVar26;
		Il2CppObject *pIVar27;
		UnityEngine_Transform_o *pUVar28;
		System_String_o *pSVar29;
		undefined8 uVar30;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *in_x2;
		MethodInfo *pMVar31;
		System_Collections_Generic_List_HandGrabber__o *__this_05;
		System_Collections_Generic_IEnumerable_Material__c *pSVar32;
		System_ValueTuple_string__Texture2D__array *pSVar33;
		System_ValueTuple_string__Material__array *pSVar34;
		UnityEngine_Vector3_StaticFields *pUVar35;
		Wardraft_Interaction_HandGrabber_o *pWVar36;
		System_String_array **ppSVar37;
		uint uVar38;
		int *piVar39;
		System_String_array *pSVar40;
		Wardraft_Dev_InHandAttachmentSelfTest_o *pWVar41;
		UnityEngine_GameObject_o *pUVar42;
		System_Text_StringBuilder_o **ppSVar43;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar44;
		UnityEngine_Camera_o *pUVar45;
		UnityEngine_RenderTexture_o *pUVar46;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar47;
		System_Text_StringBuilder_o *pSVar48;
		System_Collections_Generic_List_ValueTuple_string__Texture2D___o *pSVar49;
		Wardraft_Interaction_HandGrabber_o **ppWVar50;
		UnityEngine_GameObject_o *prefab;
		System_String_o *pSVar51;
		Wardraft_Weapons_Attachments_AttachmentLibrary_o *pWVar52;
		System_Converter_ValueTuple_string__Material___string__o *pSVar53;
		uint uVar54;
		Wardraft_Dev_InHandAttachmentSelfTest___c_o *pWVar55;
		float fVar56;
		float fVar57;
		float fVar58;
		UnityEngine_Vector3_o UVar59;
		UnityEngine_Vector3_o UVar60;
		UnityEngine_Vector3_o at;
		UnityEngine_Color_o value;
		UnityEngine_Quaternion_o UVar61;
		MethodInfo *in_stack_fffffffffffffdc8;
		int iStack_218;
		int iStack_214;
		undefined1 auStack_210 [4];
		float fStack_20c;
		UnityEngine_Texture2D_o *pUStack_208;
		UnityEngine_Vector2_o UStack_200;
		UnityEngine_Material_o *pUStack_1f8;
		float fStack_1f0;
		undefined4 uStack_1ec;
		undefined1 auStack_1c0 [4];
		float fStack_1bc;
		float fStack_1b8;
		float fStack_1b4;
		float fStack_1b0;
		float fStack_1ac;
		UnityEngine_Material_o *pUStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_190;
		Wardraft_Dev_InHandAttachmentSelfTest__Test_d__20_o **ppWStack_188;
		undefined8 uStack_180;
		UnityEngine_Material_o *pUStack_178;
		UnityEngine_Vector2_o UStack_170;
		UnityEngine_Material_o *pUStack_168;
		undefined8 uStack_160;
		undefined1 auStack_150 [8];
		undefined8 uStack_148;
		UnityEngine_Vector2_o UStack_140;
		undefined1 auStack_130 [8];
		undefined8 uStack_128;
		UnityEngine_Vector2_o UStack_120;
		undefined8 uStack_110;
		undefined8 uStack_108;
		undefined8 uStack_100;
		Il2CppObject *pIStack_f8;
		undefined8 uStack_f0;
		undefined8 uStack_e8;
		undefined8 uStack_e0;
		undefined8 uStack_d8;
		undefined8 uStack_d0;
		undefined1 auStack_c0 [8];
		UnityEngine_Texture2D_o *pUStack_b8;
		UnityEngine_Vector2_o UStack_b0;
		Wardraft_Dev_InHandAttachmentSelfTest__Test_d__20_o *pWStack_a8;

		pWStack_a8 = this;
		ppWStack_188 = &pWStack_a8;
		auStack_c0 = (undefined1  [8])0x0;
		pUStack_b8 = 0x0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		uStack_d0 = 0;
		auStack_130 = (undefined1  [8])0x0;
		uStack_128._0_4_ = 0;
		uStack_128._4_4_ = 0;
		UStack_120 = (UnityEngine_Vector2_o)0x0;
		auStack_150 = (undefined1  [8])0x0;
		uStack_148._0_4_ = 0;
		uStack_148._4_4_ = 0;
		UStack_140 = (UnityEngine_Vector2_o)0x0;
		uStack_160 = 0;
		uStack_e8 = 0;
		uStack_f0 = 0;
		uStack_d8 = 0;
		uStack_e0 = 0;
		uStack_108 = 0;
		uStack_110 = 0;
		pIStack_f8 = 0x0;
		uStack_100 = 0;
		pUStack_178 = 0x0;
		uStack_180 = 0;
		pUStack_168 = 0x0;
		UStack_170.x = 0.0;
		UStack_170.y = 0.0;
		uStack_190 = 0;
		if (4 < (uint)pWStack_a8.__1__state) {
			return false;
		}
		pWVar41 = pWStack_a8.__4__this;
		switch(pWStack_a8.__1__state) {
		case 0:
			pWStack_a8.__1__state = -1;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			pWVar3 = Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo;
			Wardraft_Dev_InHandAttachmentSelfTest._Running_k__BackingField = true;
			if (pWVar41 == null) {
				ThrowNullReferenceException(pWVar3,method);
			}
			pWVar41.fails = 0;
			pWVar41.cases = 0;
			pSVar48 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar48,"=== In-hand attachments (every gun x attachment x skin, held + remote) ===\n");
			ppSVar43 = &pWVar41.r;
			*ppSVar43 = pSVar48;
			func_0x026009b8(ppSVar43,pSVar48);
			pWVar44 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_a8._lib_5__2 = pWVar44;
			func_0x026009b8();
			pWVar52 = Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
			pWStack_a8._alib_5__3 = pWVar52;
			func_0x026009b8();
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = pWStack_a8;
			__this_05 = Wardraft_Interaction_HandGrabber.All;
			if (__this_05._size < 1) {
				pWVar36 = 0x0;
			}
			else {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					__this_05 = Wardraft_Interaction_HandGrabber.All;
				}
				pWVar36 =  System_Collections_Generic_List<object>.get_Item(__this_05,0,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
			}
			ppWVar50 = &pWVar5._hand_5__4;
			*ppWVar50 = pWVar36;
			func_0x026009b8(ppWVar50);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar47 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			pWStack_a8._driver_5__5 = pWVar47;
			func_0x026009b8();
			bVar7 = UnityEngine_Object.op_Inequality(pWStack_a8._driver_5__5,null);
			if (bVar7) {
				UnityEngine_Behaviour.set_enabled(pWStack_a8._driver_5__5,false);
			}
			pSVar11 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_Loadout>_TypeInfo);
			FUN_04300e8c(pSVar11,Method_System_Collections_Generic_Dictionary<string,_Loadout>__ctor__);
			pWStack_a8._savedLoadouts_5__6 = pSVar11;
			func_0x026009b8(&pWStack_a8._savedLoadouts_5__6,pSVar11);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
			System_Collections_Generic_List<object>.GetEnumerator(auStack_210,__this_00, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
			auStack_c0 = (undefined1  [8])CONCAT44(fStack_20c,auStack_210);
			pUStack_b8 = pUStack_208;
			UStack_b0 = UStack_200;
			while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), bVar7) {
				pSVar29 = *(System_String_o **)((long)UStack_b0 + 0x10);
				pSVar11 = pWStack_a8._savedLoadouts_5__6;
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WVar8 = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar29);
				FUN_04301764(pSVar11,pSVar29,WVar8.code, Method_System_Collections_Generic_Dictionary<string,_Loadout>_set_Item__);
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
			pUVar20 =  UnityEngine_Resources.Load<object>("GunAtlasTan", Method_UnityEngine_Resources_Load<Material>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Equality(pUVar20,null);
			if (bVar7) {
				pSVar13 = Wardraft_Dev_UnityEngineAssets.FindMaterials(0x1,method_00);
				pSVar32 = pSVar13.klass;
				uVar2._0_1_ = (pSVar32._2).rank;
				uVar2._1_1_ = (pSVar32._2).minimumAlignment;
				uVar21 = (ulong)uVar2;
				if (uVar21 != 0) {
					piVar39 = &((pSVar32._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar39 + -2)).interfaceType == System_Collections_Generic_IEnumerable<Material>_TypeInfo) {
							pVVar14 = pSVar32.vtable + *piVar39;
							goto code_r0x02a04e90;
						}
						uVar21 = uVar21 - 1;
						piVar39 = piVar39 + 4;
					} while (uVar21 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar13,System_Collections_Generic_IEnumerable<Material>_TypeInfo,0);
		code_r0x02a04e90:
				plVar15 = (long *)(*pVVar14.methodPtr)(pSVar13,pVVar14.method);
				do {
					lVar26 = *plVar15;
					uVar21 = (ulong)*(ushort *)(lVar26 + 0x12e);
					if (uVar21 != 0) {
						piVar39 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar39 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar16 = (undefined8 *)(lVar26 + (long)*piVar39 * 0x10 + 0x138);
								goto code_r0x02a04f08;
							}
							uVar21 = uVar21 - 1;
							piVar39 = piVar39 + 4;
						} while (uVar21 != 0);
					}
					puVar16 = (undefined8 *)func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x02a04f08:
					uVar21 = (*(code *)*puVar16)(plVar15,puVar16[1]);
					if ((uVar21 & 1) == 0) {
						if (plVar15 == (long *)0x0) break;
						lVar26 = *plVar15;
						uVar21 = (ulong)*(ushort *)(lVar26 + 0x12e);
						if (uVar21 == 0) goto code_r0x02a04fb8;
						piVar39 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
						goto code_r0x02a04fa0;
					}
					lVar26 = *plVar15;
					uVar21 = (ulong)*(ushort *)(lVar26 + 0x12e);
					if (uVar21 != 0) {
						piVar39 = (int *)(*(long *)(lVar26 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_Material__c **)(piVar39 + -2) == System_Collections_Generic_IEnumerator<Material>_TypeInfo) {
								puVar16 = (undefined8 *)(lVar26 + (long)*piVar39 * 0x10 + 0x138);
								goto code_r0x02a04f64;
							}
							uVar21 = uVar21 - 1;
							piVar39 = piVar39 + 4;
						} while (uVar21 != 0);
					}
					puVar16 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_Generic_IEnumerator<Material>_TypeInfo, 0);
		code_r0x02a04f64:
					pUVar20 = (*(code *)*puVar16)(plVar15,puVar16[1]);
				} while( true );
			}
			goto code_r0x02a04ff0;
		case 1:
			pWStack_a8.__1__state = -1;
			pUVar42 = pWStack_a8._bare_5__23;
			pSVar23 = pWStack_a8._bodyPaths_5__20;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo);
			}
			iVar10 = Wardraft_Dev_InHandAttachmentSelfTest.CountBody(pUVar42,pSVar23,in_x2);
			pWStack_a8._bareVisible_5__22 = iVar10;
			UnityEngine_GameObject.SetActive(pWStack_a8._bare_5__23,false);
			pUVar20 = pWStack_a8._bare_5__23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar20);
			pWStack_a8._bare_5__23 = 0x0;
			func_0x026009b8(&pWStack_a8._bare_5__23,0);
			System_Collections_Generic_List<ValueTuple<object,_object>>.GetEnumerator(auStack_1c0, pWStack_a8._skins_5__7,  Method_System_Collections_Generic_List<ValueTuple<string,_Material>>_GetEnumerator__);
			pUStack_1f8 = pUStack_1a8;
			(pWStack_a8.__7__wrap23)._index = (int)fStack_1b8;
			(pWStack_a8.__7__wrap23)._version = (int)fStack_1b4;
			(pWStack_a8.__7__wrap23)._list = CONCAT44(fStack_1bc,auStack_1c0);
			(pWStack_a8.__7__wrap23)._current.Item2 = pUStack_1a8;
			(pWStack_a8.__7__wrap23)._current.Item1 = CONCAT44(fStack_1ac,fStack_1b0);
			func_0x026009b8(&pWStack_a8.__7__wrap23,0);
			pWStack_a8.__1__state = -3;
			while( true ) {
				bVar7 = System_Collections_Generic_List_Enumerator<ValueTuple<object,_object>>.MoveNext(&pWStack_a8.__7__wrap23, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Material>>_MoveNext__);
				if (!bVar7) {
					Wardraft_Dev_InHandAttachmentSelfTest_<Test>d__20.<>m__Finally1(pWStack_a8,method_02);
					pWVar36 = pWStack_a8._hand_5__4;
					(pWStack_a8.__7__wrap23)._index = 0;
					(pWStack_a8.__7__wrap23)._version = 0;
					(pWStack_a8.__7__wrap23)._list = 0x0;
					(pWStack_a8.__7__wrap23)._current.Item2 = 0x0;
					(pWStack_a8.__7__wrap23)._current.Item1 = 0x0;
					auStack_210 = (undefined1  [4])0x0;
					fStack_20c = 0.0;
					pUStack_208 = 0x0;
					UStack_200.x = 0.0;
					UStack_200.y = 0.0;
					(pWVar36._Simulated_k__BackingField).value.stick.x = 0.0;
					(pWVar36._Simulated_k__BackingField).value.stick.y = 0.0;
					(pWVar36._Simulated_k__BackingField).value.trigger = 0.0;
					(pWVar36._Simulated_k__BackingField).value.primary = false;
					(pWVar36._Simulated_k__BackingField).value.secondary = false;
					*(undefined2 *)&(pWVar36._Simulated_k__BackingField).value.field_0xa = 0;
					(pWVar36._Simulated_k__BackingField).hasValue = false;
					*(undefined3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = 0;
					(pWVar36._Simulated_k__BackingField).value.grip = 0.0;
					pSVar48 = pWVar41.r;
					pSVar25 = func_0x02600adc(object___TypeInfo,7);
					pSVar29 = "  {0}  {1,-10}: {2}/{3} cases ({4} loadouts x {5} skins x held + remote){6}";
					ppSVar1 = &"PASS";
					if (pWStack_a8._okCases_5__16 != pWStack_a8._nCases_5__17) {
						ppSVar1 = &"FAIL";
					}
					pSVar51 = *ppSVar1;
					pSVar25[0] = pSVar51;
					func_0x026009b8(pSVar25.m_Items,pSVar51);
					pSVar51 = pWStack_a8._spec_5__14.display;
					pSVar25[1] = pSVar51;
					func_0x026009b8(pSVar25.m_Items + 1,pSVar51);
					auStack_210 = (undefined1  [4])pWStack_a8._okCases_5__16;
					pIVar27 = func_0x02600b74(int_TypeInfo,auStack_210);
					pSVar25[2] = pIVar27;
					func_0x026009b8(pSVar25.m_Items + 2,pIVar27);
					auStack_1c0 = (undefined1  [4])pWStack_a8._nCases_5__17;
					pIVar27 = func_0x02600b74(int_TypeInfo,auStack_1c0);
					pSVar25[3] = pIVar27;
					func_0x026009b8(pSVar25.m_Items + 3,pIVar27);
					if (pWStack_a8._loadouts_5__15 != null) {
						iStack_214 = pWStack_a8._loadouts_5__15._size;
						pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_214);
						pSVar25[4] = pIVar27;
						func_0x026009b8(pSVar25.m_Items + 4,pIVar27);
						iStack_218 = pWStack_a8._skins_5__7._size;
						pIVar27 = func_0x02600b74(int_TypeInfo,&iStack_218);
						pSVar25[5] = pIVar27;
						func_0x026009b8(pSVar25.m_Items + 5,pIVar27);
						pSVar51 = "";
						if (pWStack_a8._firstWhy_5__18 != null) {
							pSVar51 = System_String.Concat("  first: ",pWStack_a8._firstWhy_5__18);
						}
						pSVar25[6] = pSVar51;
						func_0x026009b8(pSVar25.m_Items + 6,pSVar51);
						pSVar29 = System_String.Format(pSVar29,pSVar25);
						if (pSVar48 != null) {
							System_Text_StringBuilder.AppendLine(pSVar48,pSVar29);
							if (pWVar41.render != false) {
								pSVar49 = pWStack_a8._tiles_5__19;
								if (0 < pSVar49._size) {
									pSVar51 = pWVar41.renderDir;
									pSVar29 = System_String.Concat("inhand_",pWStack_a8._key_5__12, ".png");
									if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									pMVar31 = 0x0;
									pSVar29 = System_IO_Path.Combine(pSVar51,pSVar29);
									if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_InHandAttachmentSelfTest.Sheet(pSVar49,pSVar29,pMVar31);
								}
							}
							pWStack_a8._prefab_5__13 = 0x0;
							func_0x026009b8(&pWStack_a8._prefab_5__13,0);
							pWStack_a8._spec_5__14 = 0x0;
							func_0x026009b8(&pWStack_a8._spec_5__14,0);
							pWStack_a8._loadouts_5__15 = 0x0;
							func_0x026009b8(&pWStack_a8._loadouts_5__15,0);
							pWStack_a8._firstWhy_5__18 = 0x0;
							func_0x026009b8(&pWStack_a8._firstWhy_5__18,0);
							pWStack_a8._tiles_5__19 = 0x0;
							func_0x026009b8(&pWStack_a8._tiles_5__19,0);
							pWStack_a8._bodyPaths_5__20 = 0x0;
							func_0x026009b8(&pWStack_a8._bodyPaths_5__20,0);
							pWStack_a8._gunMeshes_5__21 = 0x0;
							func_0x026009b8(&pWStack_a8._gunMeshes_5__21,0);
							pWStack_a8._key_5__12 = 0x0;
							func_0x026009b8(&pWStack_a8._key_5__12,0);
							goto code_r0x02a05908;
						}
						ThrowNullReferenceException();
					}
					ThrowNullReferenceException();
				}
				pSVar29 = (pWStack_a8.__7__wrap23)._current.Item1;
				(pWStack_a8._skin_5__25).Item2 = (pWStack_a8.__7__wrap23)._current.Item2;
				(pWStack_a8._skin_5__25).Item1 = pSVar29;
				func_0x026009b8(&pWStack_a8._skin_5__25,0);
				System_Collections_Generic_List<Loadout>.GetEnumerator(auStack_1c0, pWStack_a8._loadouts_5__15,  Method_System_Collections_Generic_List<Loadout>_GetEnumerator__);
				*(ulong *)&(pWStack_a8.__7__wrap25)._current = CONCAT44(fStack_1ac,fStack_1b0);
				(pWStack_a8.__7__wrap25)._index = (int)fStack_1b8;
				(pWStack_a8.__7__wrap25)._version = (int)fStack_1b4;
				(pWStack_a8.__7__wrap25)._list = CONCAT44(fStack_1bc,auStack_1c0);
				func_0x026009b8(&pWStack_a8.__7__wrap25,0);
				pWStack_a8.__1__state = -4;
		code_r0x02a068dc:
				bVar7 = System_Collections_Generic_List_Enumerator<Loadout>.MoveNext(&pWStack_a8.__7__wrap25,  Method_System_Collections_Generic_List_Enumerator<Loadout>_MoveNext__);
				if (bVar7) break;
				Wardraft_Dev_InHandAttachmentSelfTest_<Test>d__20.<>m__Finally2(pWStack_a8,method_01);
				*(undefined8 *)&(pWStack_a8.__7__wrap25)._current = 0;
				(pWStack_a8._skin_5__25).Item2 = 0x0;
				(pWStack_a8._skin_5__25).Item1 = 0x0;
				(pWStack_a8.__7__wrap25)._index = 0;
				(pWStack_a8.__7__wrap25)._version = 0;
				(pWStack_a8.__7__wrap25)._list = 0x0;
			}
			WVar8.code = (pWStack_a8.__7__wrap25)._current.code;
			pWVar19 = pWStack_a8._spec_5__14;
			(pWStack_a8._l_5__27).code = WVar8.code;
			pSVar29 = pWVar19.dataName;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			in_x2 = 0x0;
			Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar29,WVar8);
			iVar10 = 0;
			pWStack_a8._copy_5__28 = 0;
			break;
		case 2:
			pWStack_a8.__1__state = -4;
			if (pWStack_a8._bare_5__23 == null) {
				ThrowNullReferenceException(pWStack_a8,method);
			}
			__this_01 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._bare_5__23,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			if (pWStack_a8._held_5__29 == false) {
				WVar8 = Wardraft_Weapons_Attachments_GunSpec.Clean(pWStack_a8._spec_5__14,(pWStack_a8._l_5__27).code);
				Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(__this_01,WVar8.code);
			}
			else {
				pWVar36 = pWStack_a8._hand_5__4;
				auStack_210 = (undefined1  [4])0x0;
				fStack_20c = 0.0;
				pUStack_208 = 0x0;
				UStack_200.x = 0.0;
				UStack_200.y = 0.0;
				fStack_1b4 = 0.0;
				fStack_1b0 = 0.0;
				fStack_1bc = 0.0;
				fStack_1b8 = 0.0;
				auStack_1c0 = (undefined1  [4])0x3f800000;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_210, auStack_1c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				(pWVar36._Simulated_k__BackingField).value.stick = UStack_200;
				*(UnityEngine_Texture2D_o **)&(pWVar36._Simulated_k__BackingField).value.trigger = pUStack_208;
				(pWVar36._Simulated_k__BackingField).hasValue = (bool)auStack_210[0];
				*(int3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = auStack_210._1_3_;
				(pWVar36._Simulated_k__BackingField).value.grip = fStack_20c;
				pWVar36 = pWStack_a8._hand_5__4;
				item_02 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._bare_5__23,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
				Wardraft_Interaction_HandGrabber.ForceGrab(pWVar36,item_02);
			}
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 3;
			goto code_r0x02a06d2c;
		case 3:
			pWVar19 = pWStack_a8._spec_5__14;
			pWStack_a8.__1__state = -4;
			if (pWVar19 == null) {
				ThrowNullReferenceException(pWStack_a8,method);
			}
			pUVar42 = pWStack_a8._bare_5__23;
			prefab = pWStack_a8._prefab_5__13;
			WVar8 = Wardraft_Weapons_Attachments_GunSpec.Clean(pWVar19,(pWStack_a8._l_5__27).code);
			pWVar36 = (pWStack_a8._skin_5__25).Item2;
			pSVar23 = pWStack_a8._bodyPaths_5__20;
			gunMeshes = pWStack_a8._gunMeshes_5__21;
			pWVar52 = pWStack_a8._alib_5__3;
			iVar10 = pWStack_a8._bareVisible_5__22;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar29 = Wardraft_Dev_InHandAttachmentSelfTest.Inspect(pUVar42,prefab,pWVar19,WVar8,pWVar36,pSVar23, gunMeshes,pWVar52,iVar10,in_stack_fffffffffffffdc8);
			pSVar40 = func_0x02600adc(string___TypeInfo,7);
			pSVar40[0] = pWStack_a8._spec_5__14.display;
			func_0x026009b8();
			pSVar40[1] = " ";
			func_0x026009b8();
			ppSVar1 = &"REMOTE";
			if (pWStack_a8._held_5__29 != false) {
				ppSVar1 = &"HELD";
			}
			pSVar40[2] = *ppSVar1;
			func_0x026009b8();
			pSVar40[3] = " [";
			func_0x026009b8();
			pSVar40[4] = (pWStack_a8._skin_5__25).Item1;
			func_0x026009b8();
			pSVar40[5] = "] ";
			func_0x026009b8();
			WVar8 = Wardraft_Weapons_Attachments_GunSpec.Clean(pWStack_a8._spec_5__14,(pWStack_a8._l_5__27).code);
			pMVar31 = extraout_x1_03;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar31 = extraout_x1_04;
			}
			pSVar51 = Wardraft_Dev_InHandAttachmentSelfTest.LoadoutText(WVar8,pMVar31);
			pSVar40[6] = pSVar51;
			func_0x026009b8();
			pSVar51 = System_String.Concat(pSVar40);
			if (pSVar29 == null) {
				pWStack_a8._okCases_5__16 = pWStack_a8._okCases_5__16 + 1;
			}
			else {
				iVar10 = pWVar41.fails + 1;
				pWVar41.fails = iVar10;
				if (pWStack_a8._firstWhy_5__18 == null) {
					pSVar12 = System_String.Concat(pSVar51,": ",pSVar29);
					pWStack_a8._firstWhy_5__18 = pSVar12;
					func_0x026009b8();
					iVar10 = pWVar41.fails;
				}
				if (iVar10 < 0x29) {
					pSVar48 = pWVar41.r;
					pWVar36 = 0x0;
					pSVar29 = System_String.Concat("  FAIL  ",pSVar51,": ",pSVar29);
					System_Text_StringBuilder.AppendLine(pSVar48,pSVar29);
				}
			}
			if ((pWStack_a8._held_5__29 & pWVar41.render) != 0) {
				pSVar22 = pWStack_a8._loadouts_5__15;
				uVar2 = (pWStack_a8._l_5__27).code;
				uVar9 = FUN_0360fde8(pSVar22,pSVar22._size + -1, Method_System_Collections_Generic_List<Loadout>_get_Item__);
				pWVar5 = pWStack_a8;
				if (uVar2 == uVar9) {
					pSVar49 = pWStack_a8._tiles_5__19;
		code_r0x02a04cec:
					pSVar29 = System_String.Concat(pWStack_a8._spec_5__14.display," ");
					pWVar41 =  System_String.Replace(pSVar51,pSVar29,"");
					item2 = Wardraft_Dev_InHandAttachmentSelfTest.Shot(pWVar41,pWStack_a8._cam_5__8,pWStack_a8._rt_5__9, pWStack_a8._bare_5__23,pWVar36,pSVar23);
					auStack_210 = (undefined1  [4])0x0;
					fStack_20c = 0.0;
					pUStack_208 = 0x0;
					System_ValueTuple<object,_object>.ctor(auStack_210,pWVar41, item2, Method_System_ValueTuple<string,_Texture2D>__ctor__);
					pMVar31 = Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_Add__;
					item.Item1._4_4_ = fStack_20c;
					item.Item1._0_4_ = auStack_210;
					item.Item2 = pUStack_208;
					pSVar33 = pSVar49._items;
					pSVar49._version = pSVar49._version + 1;
					uVar38 = pSVar49._size;
					if (uVar38 < (uint)pSVar33.Length) {
						pSVar49._size = uVar38 + 1;
						pSVar33[(int)uVar38].Item1 = CONCAT44(fStack_20c,auStack_210);
						pSVar33[(int)uVar38].Item2 = pUStack_208;
						func_0x026009b8(pSVar33.m_Items + (int)uVar38,0);
					}
					else {
						System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar49,item, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
					}
				}
				else {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = Wardraft_Weapons_Attachments_Loadout.Get(&pWVar5._l_5__27,1);
					pWVar5 = pWStack_a8;
					if (bVar6 != 0) {
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = Wardraft_Weapons_Attachments_Loadout.Get(&pWVar5._l_5__27,0);
						pWVar5 = pWStack_a8;
						if (bVar6 == 0) {
							if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = Wardraft_Weapons_Attachments_Loadout.Get(&pWVar5._l_5__27,3);
							if (bVar6 == 0) goto code_r0x02a04dc4;
						}
						pSVar49 = pWStack_a8._tiles_5__19;
						if (pSVar49._size < 10) goto code_r0x02a04cec;
					}
				}
			}
		code_r0x02a04dc4:
			if (pWStack_a8._held_5__29 != false) {
				pWVar36 = pWStack_a8._hand_5__4;
				auStack_210 = (undefined1  [4])0x0;
				fStack_20c = 0.0;
				pUStack_208 = 0x0;
				UStack_200.x = 0.0;
				UStack_200.y = 0.0;
				auStack_1c0 = (undefined1  [4])0x0;
				fStack_1bc = 0.0;
				fStack_1b8 = 0.0;
				fStack_1b4 = 0.0;
				fStack_1b0 = 0.0;
				System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_210, auStack_1c0, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
				(pWVar36._Simulated_k__BackingField).value.stick = UStack_200;
				*(UnityEngine_Texture2D_o **)&(pWVar36._Simulated_k__BackingField).value.trigger = pUStack_208;
				(pWVar36._Simulated_k__BackingField).hasValue = (bool)auStack_210[0];
				*(int3 *)&(pWVar36._Simulated_k__BackingField).field_0x1 = auStack_210._1_3_;
				(pWVar36._Simulated_k__BackingField).value.grip = fStack_20c;
				Wardraft_Interaction_HandGrabber.DropHeld(pWStack_a8._hand_5__4);
			}
			UnityEngine_GameObject.SetActive(pWStack_a8._bare_5__23,false);
			pUVar20 = pWStack_a8._bare_5__23;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar20);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar10 = 4;
			goto code_r0x02a06d2c;
		case 4:
			pWStack_a8._bare_5__23 = 0x0;
			pWStack_a8.__1__state = -4;
			func_0x026009b8(&pWStack_a8._bare_5__23,0);
			iVar10 = pWStack_a8._copy_5__28 + 1;
			pWStack_a8._copy_5__28 = iVar10;
			if (1 < iVar10) goto code_r0x02a068dc;
		}
		pWStack_a8._nCases_5__17 = pWStack_a8._nCases_5__17 + 1;
		pWVar41.cases = pWVar41.cases + 1;
		pWStack_a8._held_5__29 = iVar10 == 0;
		pUVar42 = pWStack_a8._prefab_5__13;
		pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__4);
		UVar59 = UnityEngine_Transform.get_position(pUVar28);
		pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__4);
		UVar60 = UnityEngine_Transform.get_forward(pUVar28);
		pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__4);
		UVar61 = UnityEngine_Transform.get_rotation(pUVar28);
		pMVar31 = extraout_x1_09;
		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar31 = extraout_x1_10;
		}
		at.x = UVar59.x + UVar60.x * 0.25;
		at.y = UVar59.y + UVar60.y * 0.25;
		at.z = UVar59.z + UVar60.z * 0.25;
		pUVar42 = Wardraft_Dev_InHandAttachmentSelfTest.Spawn(pUVar42,at,UVar61,pMVar31);
		pWStack_a8._bare_5__23 = pUVar42;
		func_0x026009b8();
		Wardraft_Dev_InHandAttachmentSelfTest.ApplySkin(pWStack_a8._bare_5__23,(pWStack_a8._skin_5__25).Item2,in_x2);
		pWStack_a8.__2__current = 0x0;
		func_0x026009b8(&pWStack_a8.__2__current,0);
		iVar10 = 2;
		code_r0x02a06d2c:
		pWStack_a8.__1__state = iVar10;
		return true;
		while( true ) {
			uVar21 = uVar21 - 1;
			piVar39 = piVar39 + 4;
			if (uVar21 == 0) break;
		code_r0x02a04fa0:
			if (*(System_IDisposable_c **)(piVar39 + -2) == System_IDisposable_TypeInfo) {
				puVar16 = (undefined8 *)(lVar26 + (long)*piVar39 * 0x10 + 0x138);
				goto code_r0x02a04fd4;
			}
		}
		code_r0x02a04fb8:
		puVar16 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		code_r0x02a04fd4:
		(*(code *)*puVar16)(plVar15,puVar16[1]);
		code_r0x02a04ff0:
		pSVar17 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Material>>_TypeInfo);
		System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(pSVar17,  Method_System_Collections_Generic_List<ValueTuple<string,_Material>>__ctor__);
		auStack_210 = (undefined1  [4])0x0;
		fStack_20c = 0.0;
		pUStack_208 = 0x0;
		System_ValueTuple<object,_object>.ctor(auStack_210, "no skin",0x0, Method_System_ValueTuple<string,_Material>__ctor__);
		pMVar31 = Method_System_Collections_Generic_List<ValueTuple<string,_Material>>_Add__;
		item_00.Item1._4_4_ = fStack_20c;
		item_00.Item1._0_4_ = auStack_210;
		item_00.Item2 = pUStack_208;
		pSVar34 = pSVar17._items;
		pSVar17._version = pSVar17._version + 1;
		uVar38 = pSVar17._size;
		if (uVar38 < (uint)pSVar34.Length) {
			pSVar17._size = uVar38 + 1;
			pSVar34[(int)uVar38].Item1 = CONCAT44(fStack_20c,auStack_210);
			pSVar34[(int)uVar38].Item2 = pUStack_208;
			func_0x026009b8(pSVar34.m_Items + (int)uVar38,0);
		}
		else {
			System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar17,item_00, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
		}
		pWStack_a8._skins_5__7 = pSVar17;
		func_0x026009b8(&pWStack_a8._skins_5__7,pSVar17);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pUVar20,null);
		if (bVar7) {
			pSVar17 = pWStack_a8._skins_5__7;
			auStack_210 = (undefined1  [4])0x0;
			fStack_20c = 0.0;
			pUStack_208 = 0x0;
			System_ValueTuple<object,_object>.ctor(auStack_210, "stand-in skin (tan atlas)",pUVar20, Method_System_ValueTuple<string,_Material>__ctor__);
			pMVar31 = Method_System_Collections_Generic_List<ValueTuple<string,_Material>>_Add__;
			item_01.Item1._4_4_ = fStack_20c;
			item_01.Item1._0_4_ = auStack_210;
			item_01.Item2 = pUStack_208;
			pSVar34 = pSVar17._items;
			pSVar17._version = pSVar17._version + 1;
			uVar38 = pSVar17._size;
			if (uVar38 < (uint)pSVar34.Length) {
				pSVar17._size = uVar38 + 1;
				pSVar34[(int)uVar38].Item1 = CONCAT44(fStack_20c,auStack_210);
				pSVar34[(int)uVar38].Item2 = pUStack_208;
				func_0x026009b8(pSVar34.m_Items + (int)uVar38,0);
			}
			else {
				System_Collections_Generic_List<ValueTuple<object,_object>>.AddWithResize(pSVar17,item_01, *(MethodInfo_3459F68 **)(*(long *)(*(long *)(pMVar31 + 0x20) + 0xc0) + 0x70));
			}
		}
		pSVar48 = *ppSVar43;
		pSVar17 = pWStack_a8._skins_5__7;
		if ((Wardraft_Dev_InHandAttachmentSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar51 = ", ";
		pSVar29 = "  skins: ";
		pSVar53 = Wardraft_Dev_InHandAttachmentSelfTest_<>c.__9__20_0;
		if (pSVar53 == null) {
			if ((Wardraft_Dev_InHandAttachmentSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar55 = Wardraft_Dev_InHandAttachmentSelfTest_<>c.__9;
			pSVar53 =  func_0x02600c80(System_Converter<ValueTuple<string,_Material>,_string>_TypeInfo);
			FUN_041c3690(pSVar53,pWVar55,Method_Wardraft_Dev_InHandAttachmentSelfTest_<>c_<Test>b__20_0__,0);
			ppSVar18 = &Wardraft_Dev_InHandAttachmentSelfTest_<>c.__9__20_0;
			*ppSVar18 = pSVar53;
			func_0x026009b8(ppSVar18,pSVar53);
		}
		values =  FUN_0319eb50(pSVar17,pSVar53, Method_System_Collections_Generic_List<ValueTuple<string,_Material>>_ConvertAll<string>__);
		pSVar51 = System_String.Join(pSVar51,values);
		pSVar29 = System_String.Concat(pSVar29,pSVar51," (the Arsenal lists no gun skins yet)");
		System_Text_StringBuilder.AppendLine(pSVar48,pSVar29);
		pWVar36 = pWStack_a8._hand_5__4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar31 = 0x0;
		bVar7 = UnityEngine_Object.op_Equality(pWVar36,null);
		if (bVar7) {
			Wardraft_Dev_InHandAttachmentSelfTest.Fail(pWVar41,"no local hand (play the core scene)",pMVar31);
		}
		else {
			pWStack_a8._cam_5__8 = 0x0;
			func_0x026009b8(&pWStack_a8._cam_5__8,0);
			pWStack_a8._rt_5__9 = 0x0;
			func_0x026009b8(&pWStack_a8._rt_5__9,0);
			if (pWVar41.render != false) {
				System_IO_Directory.CreateDirectory(pWVar41.renderDir);
				pUVar42 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar42,"__InHandCam");
				pUVar45 =  UnityEngine_GameObject.AddComponent<object>(pUVar42, Method_UnityEngine_GameObject_AddComponent<Camera>__);
				pWStack_a8._cam_5__8 = pUVar45;
				func_0x026009b8();
				UnityEngine_Behaviour.set_enabled(pWStack_a8._cam_5__8,false);
				UnityEngine_Camera.set_nearClipPlane(pWStack_a8._cam_5__8,0.01);
				UnityEngine_Camera.set_fieldOfView(pWStack_a8._cam_5__8,34.0);
				UnityEngine_Camera.set_clearFlags(pWStack_a8._cam_5__8,2);
				value.b = 0.42;
				value.a = 1.0;
				value.r = 0.36;
				value.g = 0.38;
				UnityEngine_Camera.set_backgroundColor(pWStack_a8._cam_5__8,value);
				pUVar46 = func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
				UnityEngine_RenderTexture.ctor(pUVar46,0x180,0x120,0x18);
				UnityEngine_RenderTexture.set_antiAliasing(pUVar46,4);
				pWStack_a8._rt_5__9 = pUVar46;
				func_0x026009b8(&pWStack_a8._rt_5__9,pUVar46);
				UnityEngine_Camera.set_targetTexture(pWStack_a8._cam_5__8,pWStack_a8._rt_5__9);
			}
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_a8.__7__wrap9 = Wardraft_Dev_InHandAttachmentSelfTest.Keys;
			func_0x026009b8();
			uVar38 = 0;
			pWStack_a8.__7__wrap10 = 0;
			while( true ) {
				ppSVar37 = &pWStack_a8.__7__wrap9;
				pSVar40 = *ppSVar37;
				uVar54 = (uint)pSVar40.Length;
				if ((int)uVar54 <= (int)uVar38) break;
				pWStack_a8._key_5__12 = pSVar40[(int)uVar38];
				func_0x026009b8(&pWStack_a8._key_5__12);
				pWVar44 = pWStack_a8._lib_5__2;
				iVar10 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar44,pWStack_a8._key_5__12);
				pMVar31 = 0x0;
				pUVar42 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar44,iVar10);
				pWStack_a8._prefab_5__13 = pUVar42;
				func_0x026009b8();
				pIVar27 = UnityEngine_GameObject.GetComponent<object>(pWStack_a8._prefab_5__13, Method_UnityEngine_GameObject_GetComponent<Gun>__);
				pSVar29 = UnityEngine_Object.get_name(pIVar27[2].klass);
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar19 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar29);
				pWStack_a8._spec_5__14 = pWVar19;
				func_0x026009b8();
				pWVar19 = pWStack_a8._spec_5__14;
				if (pWVar19 != null) {
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar22 = Wardraft_Dev_InHandAttachmentSelfTest.AllCombos(pWVar19,false,pMVar31);
					pWStack_a8._loadouts_5__15 = pSVar22;
					func_0x026009b8();
					pWStack_a8._firstWhy_5__18 = 0x0;
					pWStack_a8._okCases_5__16 = 0;
					pWStack_a8._nCases_5__17 = 0;
					func_0x026009b8(&pWStack_a8._firstWhy_5__18,0);
					pSVar49 =  func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_TypeInfo);
					System_Collections_Generic_List<ValueTuple<object,_object>>.ctor(pSVar49,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>__ctor__);
					pWStack_a8._tiles_5__19 = pSVar49;
					func_0x026009b8(&pWStack_a8._tiles_5__19,pSVar49);
					pSVar23 = func_0x02600c80(System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_TypeInfo);
					FUN_042da1e0(pSVar23, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>__ctor__);
					pWStack_a8._bodyPaths_5__20 = pSVar23;
					func_0x026009b8(&pWStack_a8._bodyPaths_5__20,pSVar23);
					pSVar25 = UnityEngine_GameObject.GetComponentsInChildren<object>(pWStack_a8._prefab_5__13,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
					uVar38 = (uint)pSVar25.Length;
					if (0 < (int)uVar38) {
						uVar54 = 0;
						do {
							pUVar20 = pSVar25[(int)uVar54];
							pUVar24 =  UnityEngine_Component.GetComponent<object>(pUVar20,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(pUVar24,null);
							if (bVar7) {
								pUVar24 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar20);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Inequality(pUVar24,null);
								if (bVar7) {
									pSVar29 = UnityEngine_Object.get_name(pUVar20);
									bVar7 = System_String.op_Inequality(pSVar29,"Flash");
									if (bVar7) {
										pSVar23 = pWStack_a8._bodyPaths_5__20;
										pUVar28 = UnityEngine_Component.get_transform(pUVar20);
										root = UnityEngine_GameObject.get_transform(pWStack_a8._prefab_5__13);
										pSVar29 = Wardraft_Weapons_Attachments_GunAttachments.PathUnder(pUVar28,root);
										item1 = UnityEngine_MeshFilter.get_sharedMesh(pUVar20);
										pUVar28 = UnityEngine_Component.get_transform(pUVar20);
										UVar59 = UnityEngine_Transform.get_localPosition(pUVar28);
										pUVar28 = UnityEngine_Component.get_transform(pUVar20);
										UVar61 = UnityEngine_Transform.get_localRotation(pUVar28);
										uStack_1a0._0_4_ = 0.0;
										uStack_1a0._4_4_ = 0;
										fStack_1b8 = 0.0;
										fStack_1b4 = 0.0;
										auStack_1c0 = (undefined1  [4])0x0;
										fStack_1bc = 0.0;
										pUStack_1a8 = 0x0;
										fStack_1b0 = 0.0;
										fStack_1ac = 0.0;
										System_ValueTuple<object,_Vector3,_Quaternion>.ctor(auStack_1c0, item1,UVar59,UVar61,  Method_System_ValueTuple<Mesh,_Vector3,_Quaternion>__ctor__);
										pUStack_208 = CONCAT44(fStack_1b4,fStack_1b8);
										UStack_200.y = fStack_1ac;
										UStack_200.x = fStack_1b0;
										auStack_210 = auStack_1c0;
										fStack_20c = fStack_1bc;
										pUStack_1f8 = pUStack_1a8;
										fStack_1f0 = (float)uStack_1a0;
										uStack_1ec = uStack_1a0._4_4_;
										FUN_042dab1c(pSVar23,pSVar29,auStack_210, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_set_Item__);
									}
								}
							}
							uVar38 = (uint)pSVar25.Length;
							uVar54 = uVar54 + 1;
						} while ((int)uVar54 < (int)uVar38);
					}
					__this_02 =  func_0x02600c80(System_Collections_Generic_HashSet<Mesh>_TypeInfo);
					System_Collections_Generic_HashSet<object>.ctor(__this_02, Method_System_Collections_Generic_HashSet<Mesh>__ctor__);
					pWStack_a8._gunMeshes_5__21 = __this_02;
					func_0x026009b8(&pWStack_a8._gunMeshes_5__21,__this_02);
					FUN_042db0f0(auStack_210,pWStack_a8._bodyPaths_5__20, Method_System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_GetEnumerator__);
					func_0x05699ae0(&uStack_110,auStack_210,0x48);
					while (uVar21 = FUN_044a3bf8(&uStack_110, Method_System_Collections_Generic_Dictionary_Enumerator<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_MoveNext__), (uVar21 & 1) != 0) {
						System_Collections_Generic_HashSet<object>.Add(pWStack_a8._gunMeshes_5__21, pIStack_f8, Method_System_Collections_Generic_HashSet<Mesh>_Add__);
					}
					FUN_044a3d50(&uStack_110, Method_System_Collections_Generic_Dictionary_Enumerator<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_Dispose__);
					__this_03 = pWStack_a8._alib_5__3.muzzleStripped;
					System_Collections_Generic_List<object>.GetEnumerator(auStack_210, __this_03,  Method_System_Collections_Generic_List<AttachmentLibrary_StripEntry>_GetEnumerator__);
					auStack_130 = (undefined1  [8])CONCAT44(fStack_20c,auStack_210);
					uStack_128 = pUStack_208;
					UStack_120 = UStack_200;
					while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_130,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_StripEntry>_MoveNext__), UVar4 = UStack_120, bVar7) {
						if (UStack_120 != (UnityEngine_Vector2_o)0x0) {
							pUVar20 = *(UnityEngine_Object_o **)((long)UStack_120 + 0x20);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(pUVar20,null);
							if (bVar7) {
								System_Collections_Generic_HashSet<object>.Add( pWStack_a8._gunMeshes_5__21,*(Il2CppObject **)((long)UVar4 + 0x20), Method_System_Collections_Generic_HashSet<Mesh>_Add__);
							}
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_130,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_StripEntry>_Dispose__);
					if (pWStack_a8._alib_5__3 != null) {
						__this_04 = pWStack_a8._alib_5__3.ironsFolded;
						System_Collections_Generic_List<object>.GetEnumerator(auStack_210, __this_04,  Method_System_Collections_Generic_List<AttachmentLibrary_IronsEntry>_GetEnumerator__);
						auStack_150 = (undefined1  [8])CONCAT44(fStack_20c,auStack_210);
						uStack_148 = pUStack_208;
						UStack_140 = UStack_200;
						while (bVar7 = System_Collections_Generic_List_Enumerator<object>.MoveNext(auStack_150,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_MoveNext__), UVar4 = UStack_140, bVar7) {
							if (UStack_140 != (UnityEngine_Vector2_o)0x0) {
								pUVar20 = *(UnityEngine_Object_o **)((long)UStack_140 + 0x20);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (bVar7) {
									System_Collections_Generic_HashSet<object>.Add( pWStack_a8._gunMeshes_5__21,*(Il2CppObject **)((long)UVar4 + 0x20),  Method_System_Collections_Generic_HashSet<Mesh>_Add__);
								}
								pUVar20 = *(UnityEngine_Object_o **)((long)UVar4 + 0x28);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar7 = UnityEngine_Object.op_Inequality(pUVar20,null);
								if (bVar7) {
									System_Collections_Generic_HashSet<object>.Add( pWStack_a8._gunMeshes_5__21,*(Il2CppObject **)((long)UVar4 + 0x28),  Method_System_Collections_Generic_HashSet<Mesh>_Add__);
								}
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(auStack_150,  Method_System_Collections_Generic_List_Enumerator<AttachmentLibrary_IronsEntry>_Dispose__);
						if (pWStack_a8._hand_5__4 != null) {
							pUVar42 = pWStack_a8._prefab_5__13;
							pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__4);
							if (pUVar28 != null) {
								UVar59 = UnityEngine_Transform.get_position(pUVar28);
								pMVar31 = extraout_x1_05;
								pUVar35 = UnityEngine_Vector3_TypeInfo.static_fields;
								fVar58 = (pUVar35.upVector).x;
								fVar56 = (pUVar35.upVector).y;
								fVar57 = (pUVar35.upVector).z;
								UVar61 = UnityEngine_Quaternion.identityQuaternion;
								if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar31 = extraout_x1_08;
								}
								UVar60.x = UVar59.x + fVar58 * 3.0;
								UVar60.y = UVar59.y + fVar56 * 3.0;
								UVar60.z = UVar59.z + fVar57 * 3.0;
								pUVar42 = Wardraft_Dev_InHandAttachmentSelfTest.Spawn(pUVar42,UVar60,UVar61,pMVar31);
								pWStack_a8._bare_5__23 = pUVar42;
								func_0x026009b8();
								pWStack_a8.__2__current = 0x0;
								func_0x026009b8(&pWStack_a8.__2__current,0);
								pWStack_a8.__1__state = 1;
								return true;
							}
							ThrowNullReferenceException();
						}
						ThrowNullReferenceException();
					}
					ThrowNullReferenceException();
				}
				pMVar31 = 0x0;
				pSVar29 = System_String.Concat(pWStack_a8._key_5__12,": no spec");
				Wardraft_Dev_InHandAttachmentSelfTest.Fail(pWVar41,pSVar29,pMVar31);
		code_r0x02a05908:
				uVar38 = pWStack_a8.__7__wrap10 + 1;
				pWStack_a8.__7__wrap10 = uVar38;
			}
			*ppSVar37 = 0x0;
			func_0x026009b8(ppSVar37,0);
			pUVar45 = pWStack_a8._cam_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar45,null);
			if (bVar7) {
				pUVar20 =  UnityEngine_Component.get_gameObject(pWStack_a8._cam_5__8);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar20);
			}
			pUVar46 = pWStack_a8._rt_5__9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar7 = UnityEngine_Object.op_Inequality(pUVar46,null);
			if (bVar7) {
				UnityEngine_RenderTexture.Release(pWStack_a8._rt_5__9);
			}
		}
		FUN_04301b74(auStack_210,pWStack_a8._savedLoadouts_5__6, Method_System_Collections_Generic_Dictionary<string,_Loadout>_GetEnumerator__);
		uStack_180 = CONCAT44(fStack_20c,auStack_210);
		pUStack_178 = pUStack_208;
		pUStack_168 = pUStack_1f8;
		UStack_170 = UStack_200;
		uStack_160._0_4_ = fStack_1f0;
		uStack_160._4_4_ = uStack_1ec;
		while (uVar21 = FUN_044a9f54(&uStack_180, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_MoveNext__), UVar4 = UStack_170, (uVar21 & 1) != 0) {
			WVar8.code = pUStack_168._0_2_;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set(UVar4,WVar8);
		}
		FUN_044aa078(&uStack_180, Method_System_Collections_Generic_Dictionary_Enumerator<string,_Loadout>_Dispose__);
		pWVar47 = pWStack_a8._driver_5__5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar7 = UnityEngine_Object.op_Inequality(pWVar47,null);
		if (bVar7) {
			UnityEngine_Behaviour.set_enabled(pWStack_a8._driver_5__5,true);
		}
		if (pWVar41 != null) {
			piVar39 = &pWVar41.fails;
			iVar10 = *piVar39;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_InHandAttachmentSelfTest._Failures_k__BackingField = iVar10;
			pSVar48 = pWVar41.r;
			auStack_210 = (undefined1  [4])pWVar41.cases;
			pIVar27 = func_0x02600b74(int_TypeInfo,auStack_210);
			pSVar51 = System_String.Format("{0} cases, ",pIVar27);
			pSVar29 = "ALL PASSED";
			if (*piVar39 != 0) {
				pSVar29 = System_Int32.ToString((int)piVar39);
				pSVar29 = System_String.Concat(pSVar29," FAILED");
			}
			pSVar29 = System_String.Concat(pSVar51,pSVar29);
			if (pSVar48 != null) {
				System_Text_StringBuilder.AppendLine(pSVar48,pSVar29);
				pSVar48 = pWVar41.r;
				if (pSVar48 != null) {
					pSVar29 =  (*(pSVar48.klass.vtable)._3_ToString.methodPtr) (pSVar48,(pSVar48.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_InHandAttachmentSelfTest._LastReport_k__BackingField = pSVar29;
					func_0x026009b8(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo.static_fields,pSVar29);
					System_IO_Directory.CreateDirectory("Logs");
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_IO_File.WriteAllText("Logs/inhand_attachments.txt", Wardraft_Dev_InHandAttachmentSelfTest. _LastReport_k__BackingField);
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar29 = Wardraft_Dev_InHandAttachmentSelfTest. _LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar29);
					if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo);
					}
					Wardraft_Dev_InHandAttachmentSelfTest._Running_k__BackingField = false;
					return false;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
		return;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_InHandAttachmentSelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class InHandAttachmentSelfTest : MonoBehaviour // TypeDefIndex: 1152
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public bool render; // 0x20
	public string renderDir; // 0x28
	private StringBuilder r; // 0x30
	private int fails; // 0x38
	private int cases; // 0x3C
	private static readonly string[] Keys; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_InHandAttachmentSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_InHandAttachmentSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_InHandAttachmentSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_InHandAttachmentSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_InHandAttachmentSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_InHandAttachmentSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_InHandAttachmentSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_InHandAttachmentSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_InHandAttachmentSelfTest.Test(this,method);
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

	private static GameObject Spawn(GameObject prefab, Vector3 at, Quaternion rot)
	{
		uint uVar1;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		System_Object_array *pSVar3;
		System_Type_o *pSVar4;
		long lVar5;
		System_String_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *obj;
		uint uVar6;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		this =  UnityEngine_Object.Instantiate<object>(prefab,at,rot, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if ((this != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					obj = pSVar3[(int)uVar6];
					if ((obj == null) || (pSVar4 = System_Object.GetType(obj), pSVar4 == null)) goto LAB_02a00678;
					lVar5 = (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
					if (lVar5 != 0) {
						pSVar4 = System_Object.GetType(obj);
						if (pSVar4 == null) goto LAB_02a00678;
						__this_00 =  (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
						if (__this_00 == null) goto LAB_02a00678;
						bVar2 = System_String.StartsWith(__this_00,"Wardraft.Network");
						if (bVar2) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(obj);
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
			return this;
		}
		LAB_02a00678:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(InHandAttachmentSelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_InHandAttachmentSelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void Fail(string s)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_String_o *pSVar5;
		System_Text_StringBuilder_o *__this_00;
		System_Char_array *pSVar6;

		this.fails = this.fails + 1;
		__this_00 = this.r;
		pSVar5 = System_String.Concat("  FAIL  ",s);
		System_Text_StringBuilder.Append(__this_00,pSVar5);
		pSVar5 = FUN_04b97924(0);
		if (pSVar5 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = pSVar5._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(pSVar5,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(pSVar5,1);
							if ((uint)pSVar6.Length <= uVar2 + 1) goto LAB_049bf2fc;
							pSVar6[(int)(uVar2 + 1)] = uVar3;
						}
					}
				}
				else {
					iVar4 = FUN_04a69330(0);
					if ((uint)pSVar6.Length <= uVar2) goto LAB_049bf2fc;
				}
				__this_00.m_ChunkLength = iVar1 + uVar2;
			}
			else {
				FUN_049bf300(__this_00,pSVar5);
			}
		}
		return;
	}

	private static string LoadoutText(Loadout l)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		byte bVar3;
		System_Collections_Generic_List_object__o *this;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar5;
		int iVar6;
		Wardraft_Weapons_Attachments_AttachmentId_c *pWStack_60;
		undefined8 uStack_58;
		byte bStack_50;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_48 [4];

		aWStack_48[0].code = l.code;
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		iVar6 = 0;
		do {
			while( true ) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_48,(byte)iVar6);
				if (bVar3 != 0) break;
				iVar6 = iVar6 + 1;
				if (iVar6 == 5) {
					if (this == null) {
		LAB_02a00900:
						ThrowNullReferenceException();
					}
					goto LAB_02a008c0;
				}
			}
			pWStack_60 = Wardraft_Weapons_Attachments_AttachmentId_TypeInfo;
			uStack_58 = 0xffffffffffffffff;
			bStack_50 = bVar3;
			pSVar4 = System_Enum.ToString(&pWStack_60);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) goto LAB_02a00900;
			pSVar5 = this._items;
			this._version = this._version + 1;
			if (pSVar5 == null) goto LAB_02a00900;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar5.Length) {
				this._size = uVar1 + 1;
				pSVar5[(int)uVar1] = pSVar4;
				func_0x026009b8();
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(this,pSVar4, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
			iVar6 = iVar6 + 1;
		} while (iVar6 != 5);
		LAB_02a008c0:
		pSVar4 = "bare";
		if (this._size != 0) {
			pSVar4 = System_String.Join("+", this);
		}
		return pSVar4;
	}

	public static List<Loadout> AllCombos(GunSpec spec, bool withFunctions = False)
	{
		byte id;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		Wardraft_Weapons_Attachments_Loadout_o WVar4;
		System_Collections_Generic_List_Loadout__o *this;
		System_Collections_Generic_List_Loadout__o *__this_00;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar5;
		Wardraft_Weapons_Attachments_Loadout_array *pWVar6;
		ulong uVar7;
		int iVar8;
		ulong uVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_88 [4];
		undefined1 auStack_80 [16];
		Il2CppObject *pIStack_70;

		auStack_80._0_8_ = 0x0;
		auStack_80._8_4_ = 0;
		auStack_80._12_4_ = 0;
		pIStack_70 = 0x0;
		aWStack_88[0].code = 0;
		this =  func_0x02600c80(System_Collections_Generic_List<Loadout>_TypeInfo);
		System_Collections_Generic_List<Loadout>.ctor(this,Method_System_Collections_Generic_List<Loadout>__ctor__);
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar2 = Method_System_Collections_Generic_List<Loadout>_Add__;
		if (this != null) {
			pWVar6 = this._items;
			WVar4.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			this._version = this._version + 1;
			if (pWVar6 != null) {
				uVar1 = this._size;
				if (uVar1 < (uint)pWVar6.Length) {
					this._size = uVar1 + 1;
					pWVar6[(int)uVar1].code = WVar4.code;
				}
				else {
					System_Collections_Generic_List<Loadout>.AddWithResize(this,WVar4, *(MethodInfo_35100DC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
				}
				iVar8 = 0;
				do {
					__this_00 =  func_0x02600c80(System_Collections_Generic_List<Loadout>_TypeInfo);
					System_Collections_Generic_List<Loadout>.ctor(__this_00, Method_System_Collections_Generic_List<Loadout>__ctor__);
					if (this == null) goto LAB_02a00d28;
					System_Collections_Generic_List<Loadout>.GetEnumerator(&SStack_a0,this,  Method_System_Collections_Generic_List<Loadout>_GetEnumerator__);
					auStack_80._8_4_ = SStack_a0._index;
					auStack_80._12_4_ = SStack_a0._version;
					auStack_80._0_8_ = SStack_a0._list;
					pIStack_70 = SStack_a0._current;
					while (bVar3 = System_Collections_Generic_List_Enumerator<Loadout>.MoveNext( auStack_80,  Method_System_Collections_Generic_List_Enumerator<Loadout>_MoveNext__), pMVar2 = Method_System_Collections_Generic_List<Loadout>_Add__, bVar3) {
						aWStack_88[0].code = pIStack_70._0_2_;
						pWVar6 = __this_00._items;
						__this_00._version = __this_00._version + 1;
						uVar1 = __this_00._size;
						if (uVar1 < (uint)pWVar6.Length) {
							__this_00._size = uVar1 + 1;
							pWVar6[(int)uVar1].code = pIStack_70._0_2_;
						}
						else {
							System_Collections_Generic_List<Loadout>.AddWithResize(__this_00,pIStack_70._0_2_, *(MethodInfo_35100DC **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
						pWVar5 = Wardraft_Weapons_Attachments_GunSpec.Options(spec,(byte)iVar8);
						if (0 < (int)pWVar5.Length) {
							uVar9 = 0;
							uVar7 = pWVar5.Length & 0xffffffff;
							do {
								id = pWVar5[uVar9];
								if (withFunctions) {
		LAB_02a00b98:
									if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									WVar4 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_88,(byte)iVar8,id);
									pMVar2 = Method_System_Collections_Generic_List<Loadout>_Add__;
									pWVar6 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									uVar1 = __this_00._size;
									if (uVar1 < (uint)pWVar6.Length) {
										__this_00._size = uVar1 + 1;
										pWVar6[(int)uVar1].code = WVar4.code;
									}
									else {
										System_Collections_Generic_List<Loadout>.AddWithResize(__this_00,WVar4, *(MethodInfo_35100DC **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
								else {
									if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
									if (bVar3) goto LAB_02a00b98;
								}
								uVar1 = (uint)pWVar5.Length;
								uVar7 = (ulong)uVar1;
								uVar9 = uVar9 + 1;
							} while ((long)uVar9 < (long)(int)uVar1);
						}
					}
					System_Collections_Generic_List_Enumerator<Loadout>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<Loadout>_Dispose__);
					iVar8 = iVar8 + 1;
					this = __this_00;
				} while (iVar8 != 5);
				if (__this_00 != null) {
					System_Collections_Generic_List<Loadout>.RemoveAt(__this_00,0, Method_System_Collections_Generic_List<Loadout>_RemoveAt__);
					return __this_00;
				}
			}
		}
		LAB_02a00d28:
		ThrowNullReferenceException();
	}

	private static void ApplySkin(GameObject go, Material skin)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		System_String_o *a;
		UnityEngine_Object_o *x;
		UnityEngine_Material_array *value;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		UnityEngine_Object_o *this;
		UnityEngine_Material_o **ppUVar7;
		uint uVar8;
		ulong uVar9;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(skin,null);
		if (!bVar2) {
			if ((go == null) || (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,true, Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__), pSVar3 == null)) {
		LAB_02a00f64:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar8 = 0;
				do {
					if (uVar1 <= uVar8) {
		LAB_02a00f54:
						ThrowIndexOutOfRangeException();
					}
					this = pSVar3[(int)uVar8];
					if (this == null) goto LAB_02a00f64;
					a = UnityEngine_Object.get_name(this);
					bVar2 = System_String.op_Equality(a,"Flash");
					if (!bVar2) {
						x =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar2) {
							value = UnityEngine_Renderer.get_sharedMaterials(this);
							if (value == null) goto LAB_02a00f64;
							if (0 < (int)value.Length) {
								uVar9 = 0;
								uVar6 = value.Length & 0xffffffff;
								ppUVar7 = value.m_Items;
								do {
									if (skin != null) {
										lVar4 = func_0x02600b70(skin,(((value.obj).klass)._1).element_class);
										if (lVar4 == 0) {
											uVar5 = func_0x02600cac();
											FUN_02600b5c(uVar5,0);
										}
										uVar6 = (ulong)(uint)value.Length;
									}
									if (uVar6 <= uVar9) goto LAB_02a00f54;
									*ppUVar7 = skin;
									func_0x026009b8(ppUVar7,skin);
									uVar1 = (uint)value.Length;
									uVar6 = (ulong)uVar1;
									uVar9 = uVar9 + 1;
									ppUVar7 = ppUVar7 + 1;
								} while ((long)uVar9 < (long)(int)uVar1);
							}
							UnityEngine_Renderer.set_sharedMaterials(this,value);
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar8 = uVar8 + 1;
				} while ((int)uVar8 < (int)uVar1);
			}
		}
		return;
	}

	private static string Inspect(GameObject go, GameObject prefab, GunSpec spec, Loadout l, Material skin, Dictionary<string, ValueTuple<Mesh, Vector3, Quaternion>> body, HashSet<Mesh> gunMeshes, AttachmentLibrary alib, int bareVisible)
	{
		ushort uVar1;
		uint uVar2;
		ushort uVar6;
		bool bVar3;
		byte bVar4;
		byte bVar5;
		Wardraft_Weapons_Attachments_GunAttachments_o *this;
		System_Collections_Generic_List_object__o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		System_String_array *pSVar10;
		UnityEngine_Object_o *pUVar11;
		System_String_o *pSVar12;
		UnityEngine_Mesh_o *item;
		Wardraft_Weapons_Attachments_AttachmentLibrary_IronsEntry_o *pWVar13;
		UnityEngine_Object_o *x;
		System_String_o *__this_00;
		System_String_array *pSVar14;
		System_String_array *pSVar15;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar16;
		UnityEngine_Transform_o *copyRoot;
		UnityEngine_GameObject_o *pUVar17;
		System_Collections_IEnumerator_o *pSVar18;
		VirtualInvokeData *pVVar19;
		UnityEngine_Component_o *__this_01;
		long *plVar20;
		undefined8 *puVar21;
		Il2CppObject *arg2;
		System_String_array *pSVar22;
		Il2CppObject *pIVar23;
		Il2CppObject *pIVar24;
		undefined8 uVar25;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar26;
		System_Object_array *pSVar27;
		ulong uVar28;
		System_Collections_IEnumerator_c *pSVar29;
		long lVar30;
		System_String_o **ppSVar31;
		ulong uVar32;
		int *piVar33;
		UnityEngine_Transform_o *pUVar34;
		int iVar35;
		UnityEngine_Object_o *pUVar36;
		uint uVar37;
		System_String_o *pSVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Quaternion_o UVar44;
		UnityEngine_Quaternion_o UVar45;
		float fStack_104;
		byte abStack_f0 [4];
		byte abStack_ec [4];
		float fStack_e8;
		float fStack_e4;
		System_ValueTuple_object__Vector3__Quaternion__o SStack_e0;
		System_Collections_Generic_List_object__o *pSStack_b0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_a8 [4];

		aWStack_a8[0].code = l.code;
		pSStack_b0 = 0x0;
		SStack_e0.Item3.w = 0.0;
		SStack_e0._36_4_ = 0;
		SStack_e0.Item2.x = 0.0;
		SStack_e0.Item2.y = 0.0;
		SStack_e0.Item1 = 0x0;
		SStack_e0.Item3.y = 0.0;
		SStack_e0.Item3.z = 0.0;
		SStack_e0.Item2.z = 0.0;
		SStack_e0.Item3.x = 0.0;
		if ((go != null) && (this =  UnityEngine_GameObject.GetComponent<object>(go, Method_UnityEngine_GameObject_GetComponent<GunAttachments>__), this != null)) {
			uVar6 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(this);
			if (uVar6 == l.code) {
				pSVar7 =  func_0x02600c80(System_Collections_Generic_List<Transform>_TypeInfo);
				System_Collections_Generic_List<object>.ctor(pSVar7, Method_System_Collections_Generic_List<Transform>__ctor__);
				pSStack_b0 = pSVar7;
				func_0x026009b8(&pSStack_b0,pSVar7);
				iVar35 = 0;
				do {
					pUVar8 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(this,(byte)iVar35);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
					pSVar7 = pSStack_b0;
					if (bVar3) {
						if ((pUVar8 == null) || (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pMVar26 = Method_System_Collections_Generic_List<Transform>_Add__, pSVar7 == null)) goto LAB_02a02884;
						pSVar27 = pSVar7._items;
						pSVar7._version = pSVar7._version + 1;
						if (pSVar27 == null) goto LAB_02a02884;
						uVar2 = pSVar7._size;
						if (uVar2 < (uint)pSVar27.Length) {
							pSVar7._size = uVar2 + 1;
							pSVar27[(int)uVar2] = pUVar9;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar7,pUVar9, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar26 + 0x20) + 0xc0) + 0x70));
						}
					}
					iVar35 = iVar35 + 1;
				} while (iVar35 != 5);
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_a8,1);
				pSVar10 =  UnityEngine_GameObject.GetComponentsInChildren<object>(go,false, Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
				if (pSVar10 == null) goto LAB_02a02884;
				uVar2 = (uint)pSVar10.Length;
				if ((int)uVar2 < 1) {
					fStack_104 = 0.0;
				}
				else {
					fStack_104 = 0.0;
					uVar37 = 0;
					pSVar22 = pSVar10;
					do {
						if (uVar2 <= uVar37) goto LAB_02a02888;
						pSVar38 = pSVar10[(int)uVar37];
						if (pSVar38 == null) goto LAB_02a02884;
						pUVar8 =  UnityEngine_Component.GetComponent<object>(pSVar38,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
						pSVar22 = (ulong)bVar3;
						if (!bVar3) {
							if (pUVar8 == null) goto LAB_02a02884;
							bVar3 = UnityEngine_Renderer.get_enabled(pUVar8);
							pSVar22 = (ulong)bVar3;
							if (bVar3) {
								pUVar11 =  UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
								pSVar22 = (ulong)bVar3;
								if (!bVar3) {
									pSVar12 = UnityEngine_Object.get_name(pSVar38);
									bVar3 = System_String.op_Equality(pSVar12,"Flash");
									pSVar22 = (ulong)bVar3;
									if (!bVar3) {
										pUVar9 = UnityEngine_Component.get_transform(pSVar38);
										pMVar26 = extraout_x1;
										if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo);
											pMVar26 = extraout_x1_00;
										}
										bVar3 = Wardraft_Dev_InHandAttachmentSelfTest.<Inspect>g__UnderMag_25_1(pUVar9,pMVar26);
										pSVar22 = (ulong)bVar3;
										if (!bVar3) {
											pUVar9 = UnityEngine_Component.get_transform(pSVar38);
											if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo);
											}
											uVar32 = Wardraft_Dev_InHandAttachmentSelfTest.<Inspect>g__UnderAttachment_25_0(pUVar9,&pSStack_b0);
											if ((uVar32 & 1) == 0) {
												pUVar9 = UnityEngine_Component.get_transform(pSVar38);
												pUVar34 = UnityEngine_GameObject.get_transform(go);
												pSVar12 = Wardraft_Weapons_Attachments_GunAttachments.PathUnder(pUVar9,pUVar34);
												if (body == null) goto LAB_02a02884;
												bVar3 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_Vector3,_Quaternion>>.TryGetValue( body,pSVar12,&SStack_e0,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_TryGetValue__);
												if (!bVar3) {
													pSVar10 = func_0x02600adc(string___TypeInfo,5);
													if (pSVar10 == null) goto LAB_02a02884;
													pSVar22 = pSVar10;
													if ((int)pSVar10.Length == 0) goto LAB_02a02888;
													pSVar10[0] = "an extra visible mesh '";
													pSVar22 = func_0x026009b8(pSVar10.m_Items);
													if ((uint)pSVar10.Length < 2) goto LAB_02a02888;
													pSVar10[1] = pSVar12;
													pSVar22 =  func_0x026009b8(pSVar10.m_Items + 1,pSVar12);
													if ((uint)pSVar10.Length < 3) goto LAB_02a02888;
													pSVar10[2] = "' (";
													func_0x026009b8();
													pUVar8 =  UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
													if (pUVar8 == null) goto LAB_02a02884;
													pSVar22 =  UnityEngine_Object.get_name(pUVar8);
													if (3 < (uint)pSVar10.Length) {
														pSVar10[3] = pSVar22;
														pSVar22 =  func_0x026009b8(pSVar10.m_Items + 3,pSVar22);
														if (4 < (uint)pSVar10.Length) {
															ppSVar31 = &") on the gun";
															goto LAB_02a02730;
														}
													}
													goto LAB_02a02888;
												}
												if ((spec == null) || (alib == null)) goto LAB_02a02884;
												pUVar11 =  Wardraft_Weapons_Attachments_AttachmentLibrary.Stripped(alib,spec.dataName,pSVar12);
												if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Weapons_Attachments_Loadout_TypeInfo);
												}
												bVar5 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_a8,0);
												if (bVar5 == 0) {
		LAB_02a016cc:
													pIVar24 = SStack_e0.Item1;
													pUVar36 = pIVar24;
													if (bVar4 != 0) {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
														pUVar36 = pUVar11;
														if (!bVar3) {
															pUVar36 = pIVar24;
														}
													}
												}
												else {
													pWVar13 = Wardraft_Weapons_Attachments_AttachmentLibrary.Irons(alib,spec.dataName,pSVar12);
													if ((bVar4 == 0) || (pWVar13 == null)) {
														if (pWVar13 == null) goto LAB_02a016cc;
													}
													else {
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
														if (bVar3) {
															pUVar36 = pWVar13.both;
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pUVar36,null);
															pUVar36 = pUVar11;
															if (bVar3) {
																pUVar36 = pWVar13.both;
															}
															goto LAB_02a01704;
														}
													}
													pUVar36 = pWVar13.mesh;
												}
		LAB_02a01704:
												x =  UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar3 = UnityEngine_Object.op_Inequality(x,pUVar36);
												if (bVar3) {
													pSVar10 = func_0x02600adc(string___TypeInfo,7);
													if (pSVar10 == null) goto LAB_02a02884;
													pSVar22 = pSVar10;
													if ((int)pSVar10.Length == 0) goto LAB_02a02888;
													pSVar10[0] = "body part '";
													pSVar22 = func_0x026009b8(pSVar10.m_Items);
													if ((uint)pSVar10.Length < 2) goto LAB_02a02888;
													pSVar10[1] = pSVar12;
													pSVar22 = func_0x026009b8(pSVar10.m_Items + 1);
													if ((uint)pSVar10.Length < 3) goto LAB_02a02888;
													pSVar10[2] = "' shows '";
													func_0x026009b8();
													pUVar8 =  UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
													if (pUVar8 == null) goto LAB_02a02884;
													pSVar22 =  UnityEngine_Object.get_name(pUVar8);
													if ((uint)pSVar10.Length < 4) goto LAB_02a02888;
													pSVar10[3] = pSVar22;
													pSVar22 =  func_0x026009b8(pSVar10.m_Items + 3,pSVar22);
													if ((uint)pSVar10.Length < 5) goto LAB_02a02888;
													pSVar10[4] = "' (want ";
													func_0x026009b8();
													if (pUVar36 == null) goto LAB_02a02884;
													pSVar22 =  UnityEngine_Object.get_name(pUVar36);
													if (5 < (uint)pSVar10.Length) {
														pSVar10[5] = pSVar22;
														pSVar22 =  func_0x026009b8(pSVar10.m_Items + 5,pSVar22);
														if (6 < (uint)pSVar10.Length) {
															pSVar10[6] = ")";
															goto LAB_02a02870;
														}
													}
													goto LAB_02a02888;
												}
												bVar3 = System_String.op_Equality(pSVar12,"Body");
												if (bVar3) {
		LAB_02a01784:
													pUVar9 = UnityEngine_Component.get_transform(pSVar38);
													if (pUVar9 == null) goto LAB_02a02884;
													UVar42 = UnityEngine_Transform.get_localPosition(pUVar9);
													fVar39 = UVar42.x - SStack_e0.Item2.x;
													fVar40 = UVar42.y - SStack_e0.Item2.y;
													fVar41 = UVar42.z - SStack_e0.Item2.z;
													if (1e-10 < fVar39 * fVar39 + fVar40 * fVar40 + fVar41 * fVar41) {
		LAB_02a02558:
														pSVar38 = System_String.Concat("body part '",pSVar12,"' moved");
														return pSVar38;
													}
													pUVar9 = UnityEngine_Component.get_transform(pSVar38);
													if (pUVar9 == null) goto LAB_02a02884;
													UVar44 = UnityEngine_Transform.get_localRotation(pUVar9);
													fVar39 = (float)NEON_fminnm(ABS(UVar44.w * SStack_e0.Item3.w + UVar44.z * SStack_e0.Item3.z + UVar44.x * SStack_e0.Item3.x + UVar44.y * SStack_e0.Item3.y),0x3f800000);
													if ((fVar39 <= 0.999999) && (fVar39 = (float)func_0x05699b20(), 0.01 < (fVar39 + fVar39) * 57.29578)) goto LAB_02a02558;
												}
												else {
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar3 = UnityEngine_Object.op_Inequality(pUVar11,null);
													if (bVar3) goto LAB_02a01784;
													pUVar9 = UnityEngine_Component.get_transform(pSVar38);
													if (pUVar9 == null) goto LAB_02a02884;
													pUVar9 = UnityEngine_Transform.get_parent(pUVar9);
													pUVar34 = UnityEngine_GameObject.get_transform(go);
													if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Object_TypeInfo);
													}
													bVar3 = UnityEngine_Object.op_Equality(pUVar9, pUVar34);
													if (bVar3) {
														pUVar11 =  UnityEngine_Component.GetComponent<object>(pSVar38,  Method_UnityEngine_Component_GetComponent<GunSlide>__);
														if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Object_TypeInfo);
														}
														bVar3 = UnityEngine_Object.op_Equality(pUVar11,null);
														if (bVar3) {
															__this_00 = UnityEngine_Object.get_name(pSVar38);
															if (__this_00 == null) goto LAB_02a02884;
															bVar3 = System_String.Contains(__this_00,"Body");
															if (bVar3) goto LAB_02a01784;
														}
													}
												}
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fStack_104 = (float)((int)fStack_104 + 1);
												bVar3 = UnityEngine_Object.op_Inequality(skin,null);
												pSVar22 = (ulong)bVar3;
												if (bVar3) {
													pSVar14 =  UnityEngine_Renderer.get_sharedMaterials(pUVar8);
													if (pSVar14 == null) goto LAB_02a02884;
													pSVar22 = pSVar14;
													if (0 < (int)pSVar14.Length) {
														uVar32 = 0;
														uVar28 = pSVar14.Length & 0xffffffff;
														pSVar15 = pSVar14;
														do {
															pSVar22 = pSVar15;
															if (uVar28 <= uVar32) goto LAB_02a02888;
															pSVar38 = pSVar14[uVar32];
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar3 = UnityEngine_Object.op_Inequality(pSVar38, skin);
															if (bVar3) {
																pSVar10 = func_0x02600adc(string___TypeInfo,5);
																if (pSVar10 == null) goto LAB_02a02884;
																pSVar22 = pSVar10;
																if ((int)pSVar10.Length == 0) goto LAB_02a02888;
																pSVar10[0] = "body part '";
																pSVar22 = func_0x026009b8(pSVar10.m_Items);
																if ((uint)pSVar10.Length < 2) goto LAB_02a02888;
																pSVar10[1] = pSVar12;
																pSVar22 =  func_0x026009b8(pSVar10.m_Items + 1,pSVar12);
																if ((uint)pSVar10.Length < 3) goto LAB_02a02888;
																pSVar10[2] = "' lost the skin ('";
																func_0x026009b8();
																if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar3 = UnityEngine_Object.op_Inequality(pSVar38, 0x0);
																pSVar22 = (ulong)bVar3;
																pSVar14 = "null";
																if (bVar3) {
																	if (pSVar38 == null) goto LAB_02a02884;
																	pSVar22 =  UnityEngine_Object.get_name(pSVar38);
																	pSVar14 = pSVar22;
																}
																if ((uint)pSVar10.Length < 4) goto LAB_02a02888;
																pSVar10[3] = pSVar14;
																pSVar22 = func_0x026009b8(pSVar10.m_Items + 3);
																if ((uint)pSVar10.Length < 5) goto LAB_02a02888;
																pSVar10[4] = "')";
																func_0x026009b8();
																goto LAB_02a02878;
															}
															uVar2 = (uint)pSVar14.Length;
															uVar28 = (ulong)uVar2;
															uVar32 = uVar32 + 1;
															pSVar22 = 0x0;
															pSVar15 = 0x0;
														} while ((long)uVar32 < (long)(int)uVar2);
													}
												}
											}
											else {
												item = UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
												if (gunMeshes == null) goto LAB_02a02884;
												bVar3 = System_Collections_Generic_HashSet<object>.Contains(gunMeshes, item,  Method_System_Collections_Generic_HashSet<Mesh>_Contains__);
												pSVar22 = (ulong)bVar3;
												if (bVar3) {
													pSVar10 = func_0x02600adc(string___TypeInfo,5);
													if (pSVar10 == null) goto LAB_02a02884;
													pSVar22 = pSVar10;
													if ((int)pSVar10.Length == 0) goto LAB_02a02888;
													pSVar10[0] = "an ATTACHMENT part '";
													func_0x026009b8(pSVar10.m_Items);
													pSVar22 =  UnityEngine_Object.get_name(pSVar38);
													if ((uint)pSVar10.Length < 2) goto LAB_02a02888;
													pSVar10[1] = pSVar22;
													pSVar22 =  func_0x026009b8(pSVar10.m_Items + 1,pSVar22);
													if ((uint)pSVar10.Length < 3) goto LAB_02a02888;
													pSVar10[2] = "' shows a GUN mesh '";
													func_0x026009b8();
													pUVar8 =  UnityEngine_MeshFilter.get_sharedMesh(pSVar38);
													if (pUVar8 == null) goto LAB_02a02884;
													pSVar22 =  UnityEngine_Object.get_name(pUVar8);
													if (3 < (uint)pSVar10.Length) {
														pSVar10[3] = pSVar22;
														pSVar22 =  func_0x026009b8(pSVar10.m_Items + 3,pSVar22);
														if (4 < (uint)pSVar10.Length) {
															ppSVar31 = &"' (a second gun body)";
		LAB_02a02730:
															pSVar10[4] = *ppSVar31;
		LAB_02a02870:
															func_0x026009b8();
		LAB_02a02878:
															pSVar38 = System_String.Concat(pSVar10);
															return pSVar38;
														}
													}
													goto LAB_02a02888;
												}
											}
										}
									}
								}
							}
						}
						uVar2 = (uint)pSVar10.Length;
						uVar37 = uVar37 + 1;
					} while ((int)uVar37 < (int)uVar2);
				}
				if (fStack_104 == (float)bareVisible) {
					iVar35 = 0;
		LAB_02a01a60:
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = (byte)iVar35;
					bVar4 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_a8,bVar5);
					pUVar8 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(this,bVar5);
					if (bVar4 != 0) {
						pWVar16 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(this,bVar5,bVar4);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						if (pWVar16 == null) {
							bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
							if (bVar3) {
								fStack_e4 = (float)CONCAT31(fStack_e4._1_3_,bVar5);
								pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo, &fStack_e4);
								ppSVar31 = &"{0}: model without a mount";
								goto LAB_02a024ec;
							}
							goto LAB_02a01fb0;
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
						if (bVar3) {
							fStack_e4 = (float)CONCAT31(fStack_e4._1_3_,bVar5);
							pIVar23 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo, &fStack_e4);
							fStack_e8 = (float)CONCAT31(fStack_e8._1_3_,bVar4);
							pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,&fStack_e8);
							ppSVar31 = &"{0}: {1} not mounted";
							goto LAB_02a02068;
						}
						pUVar34 = pWVar16.point;
						pUVar9 = UnityEngine_GameObject.get_transform(go);
						if (prefab == null) goto LAB_02a02884;
						copyRoot = UnityEngine_GameObject.get_transform(prefab);
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo);
						}
						pUVar9 = Wardraft_Weapons_Attachments_AttachmentVisuals.Mirror(pUVar34,pUVar9,copyRoot);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
						if (!bVar3) {
							if (pUVar9 == null) goto LAB_02a02884;
							UVar42 = UnityEngine_Transform.get_localPosition(pUVar9);
							if (pWVar16.point == null) goto LAB_02a02884;
							UVar43 = UnityEngine_Transform.get_localPosition(pWVar16.point);
							fVar39 = UVar42.x - UVar43.x;
							fVar40 = UVar42.y - UVar43.y;
							fVar41 = UVar42.z - UVar43.z;
							if (fVar41 * fVar41 + fVar39 * fVar39 + fVar40 * fVar40 <= 1e-10) {
								if ((pUVar8 == null) || (pUVar9 = UnityEngine_GameObject.get_transform(pUVar8), pUVar9 == null)) goto LAB_02a02884;
								UVar42 = UnityEngine_Transform.get_position(pUVar9);
								if (pWVar16.point == null) goto LAB_02a02884;
								UVar43 = UnityEngine_Transform.get_position(pWVar16.point);
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar39 = UVar42.x - UVar43.x;
								fVar40 = UVar42.y - UVar43.y;
								fVar41 = UVar42.z - UVar43.z;
								if (SQRT(fVar41 * fVar41 + fVar39 * fVar39 + fVar40 * fVar40) <= 0.0001) {
									pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
									if (pUVar9 == null) goto LAB_02a02884;
									UVar44 = UnityEngine_Transform.get_rotation(pUVar9);
									if (pWVar16.point == null) goto LAB_02a02884;
									UVar45 = UnityEngine_Transform.get_rotation(pWVar16.point);
									fVar39 = (float)NEON_fminnm(ABS(UVar44.w * UVar45.w + UVar44.z * UVar45.z + UVar44.x * UVar45.x + UVar44.y * UVar45.y), 0x3f800000);
									if ((0.999999 < fVar39) || (fVar39 = (float)func_0x05699b20(), (fVar39 + fVar39) * 57.29578 <= 0.05)) {
										if ((alib == null) || ((pUVar17 = Wardraft_Weapons_Attachments_AttachmentLibrary.Prefab(alib,bVar4,pWVar16.variant), pUVar17 == 0x0 || (pSVar10 =  UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar17,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__), pSVar10 == null)))) goto LAB_02a02884;
										fVar39 = *(float *)&pSVar10.Length;
										if ((int)fVar39 < 1) {
											fVar40 = 0.0;
										}
										else {
											fVar40 = 0.0;
											pSVar22 = pSVar10;
											do {
												if ((uint)fVar39 <= (uint)fVar40) goto LAB_02a02888;
												if ((pSVar10[(int)fVar40] == null) || (pUVar17 = UnityEngine_Component.get_gameObject( pSVar10[(int)fVar40]), pUVar17 == null)) goto LAB_02a02884;
												bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar17);
												pSVar22 = (ulong)bVar3;
												fVar39 = *(float *)&pSVar10.Length;
												fVar40 = (float)((int)fVar40 + 1);
											} while ((int)fVar40 < (int)fVar39);
										}
										pSVar27 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar8,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshRenderer>__);
										if (pSVar27 == null) goto LAB_02a02884;
										fVar39 = (float)pSVar27.Length;
										if (fVar40 == fVar39) {
											if (pWVar16.point != null) {
												pSVar18 = UnityEngine_Transform.GetEnumerator(pWVar16.point);
												fVar39 = 0.0;
												do {
													pSVar29 = pSVar18.klass;
													uVar6._0_1_ = (pSVar29._2).rank;
													uVar6._1_1_ = (pSVar29._2).minimumAlignment;
													uVar32 = (ulong)uVar6;
													if (uVar32 != 0) {
														piVar33 = &((pSVar29._1).interfaceOffsets).offset;
														do {
															if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
																pVVar19 = pSVar29.vtable + *piVar33;
																goto LAB_02a01e58;
															}
															uVar32 = uVar32 - 1;
															piVar33 = piVar33 + 4;
														} while (uVar32 != 0);
													}
													pVVar19 = (VirtualInvokeData *) func_0x025e35b8(pSVar18,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02a01e58:
													uVar32 = (*pVVar19.methodPtr)(pSVar18,pVVar19.method);
													if ((uVar32 & 1) == 0) goto LAB_02a01f14;
													pSVar29 = pSVar18.klass;
													uVar1._0_1_ = (pSVar29._2).rank;
													uVar1._1_1_ = (pSVar29._2).minimumAlignment;
													uVar32 = (ulong)uVar1;
													if (uVar32 != 0) {
														piVar33 = &((pSVar29._1).interfaceOffsets).offset;
														do {
															if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar33 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
																pVVar19 = pSVar29.vtable + (*piVar33 + 1);
																goto LAB_02a01eb8;
															}
															uVar32 = uVar32 - 1;
															piVar33 = piVar33 + 4;
														} while (uVar32 != 0);
													}
													pVVar19 = (VirtualInvokeData *) func_0x025e35b8(pSVar18,System_Collections_IEnumerator_TypeInfo,1);
		LAB_02a01eb8:
													__this_01 =  (*pVVar19.methodPtr)(pSVar18,pVVar19.method);
													bVar4 = (UnityEngine_Transform_TypeInfo._2).naturalAligment;
													if (((__this_01.klass._2).naturalAligment < bVar4) || ((__this_01.klass._2).typeHierarchy[(ulong)bVar4 - 1] != UnityEngine_Transform_TypeInfo)) {
														ThrowInvalidCastException();
													}
													pUVar17 = UnityEngine_Component.get_gameObject(__this_01);
													bVar3 = UnityEngine_GameObject.get_activeSelf(pUVar17);
													fVar39 = (float)((int)fVar39 + (uint)bVar3);
												} while( true );
											}
											goto LAB_02a02884;
										}
										pSVar27 = func_0x02600adc(object___TypeInfo,4);
										abStack_ec[0] = bVar5;
										pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo, abStack_ec);
										if (pSVar27 == null) goto LAB_02a02884;
										pSVar22 = 0x0;
										if ((pIVar24 == null) || (pSVar22 =  func_0x02600b70(pIVar24,(((pSVar27.obj).klass)._1).element_class), pSVar22 != null)) {
											if ((int)pSVar27.Length == 0) goto LAB_02a02888;
											pSVar27[0] = pIVar24;
											func_0x026009b8(pSVar27.m_Items,pIVar24);
											abStack_f0[0] = bVar4;
											pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo, abStack_f0);
											pSVar22 = 0x0;
											if ((pIVar24 == null) || (pSVar22 =  func_0x02600b70(pIVar24,(((pSVar27.obj).klass)._1).element_class), pSVar22 != null)) {
												if ((uint)pSVar27.Length < 2) goto LAB_02a02888;
												pSVar27[1] = pIVar24;
												func_0x026009b8(pSVar27.m_Items + 1,pIVar24);
												fStack_e4 = fVar39;
												pIVar24 = func_0x02600b74(int_TypeInfo,&fStack_e4);
												pSVar22 = 0x0;
												if ((pIVar24 == null) || (pSVar22 =  func_0x02600b70(pIVar24,(((pSVar27.obj).klass)._1). element_class), pSVar22 != null)) {
													if ((uint)pSVar27.Length < 3) goto LAB_02a02888;
													pSVar27[2] = pIVar24;
													func_0x026009b8(pSVar27.m_Items + 2,pIVar24);
													fStack_e8 = fVar40;
													pIVar24 = func_0x02600b74(int_TypeInfo,&fStack_e8);
													pSVar22 = 0x0;
													if ((pIVar24 == null) || (pSVar22 =  func_0x02600b70(pIVar24,(((pSVar27.obj).klass)._1). element_class), pSVar22 != null)) {
														if (3 < (uint)pSVar27.Length) {
															pSVar27[3] = pIVar24;
															func_0x026009b8(pSVar27.m_Items + 3,pIVar24);
															pSVar38 = System_String.Format("{0}: {1} has {2} renderers (prefab {3})",pSVar27);
															return pSVar38;
														}
		LAB_02a02888:
														ThrowIndexOutOfRangeException(pSVar22);
													}
												}
											}
										}
										uVar25 = func_0x02600cac();
										FUN_02600b5c(uVar25,0);
									}
								}
								fStack_e8 = (float)CONCAT31(fStack_e8._1_3_,bVar5);
								pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo, &fStack_e8);
								abStack_ec[0] = bVar4;
								pIVar23 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo, abStack_ec);
								pUVar9 = UnityEngine_GameObject.get_transform(pUVar8);
								if (pUVar9 != null) {
									UVar42 = UnityEngine_Transform.get_position(pUVar9);
									if (pWVar16.point != null) {
										UVar43 = UnityEngine_Transform.get_position(pWVar16.point);
										fVar41 = UVar42.x - UVar43.x;
										fVar40 = UVar42.y - UVar43.y;
										fVar39 = UVar42.z - UVar43.z;
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										fStack_e4 = SQRT(fVar39 * fVar39 + fVar41 * fVar41 + fVar40 * fVar40) * 1000.0;
										arg2 = func_0x02600b74(float_TypeInfo,&fStack_e4);
										pSVar38 = System_String.Format("{0}: {1} off its mount by {2:F2} mm",pIVar24,pIVar23,arg2);
										return pSVar38;
									}
								}
								goto LAB_02a02884;
							}
						}
						fStack_e4 = (float)CONCAT31(fStack_e4._1_3_,bVar5);
						pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,&fStack_e4);
						ppSVar31 = &"{0}: mount moved";
		LAB_02a024ec:
						pSVar38 = System_String.Format(*ppSVar31,pIVar24);
						return pSVar38;
					}
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar8,null);
					if (bVar3) {
						fStack_e4 = (float)CONCAT31(fStack_e4._1_3_,bVar5);
						pIVar24 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,&fStack_e4);
						ppSVar31 = &"{0}: a model without an attachment";
						goto LAB_02a024ec;
					}
					goto LAB_02a01fb0;
				}
				fStack_e4 = fStack_104;
				pIVar23 = func_0x02600b74(int_TypeInfo,&fStack_e4);
				fStack_e8 = (float)bareVisible;
				pIVar24 = func_0x02600b74(int_TypeInfo,&fStack_e8);
				ppSVar31 = &"{0} body parts visible (a bare copy shows {1})";
			}
			else {
				uVar6 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(this);
				fStack_e4 = (float)CONCAT22(fStack_e4._2_2_,uVar6);
				pIVar23 = func_0x02600b74(ushort_TypeInfo,&fStack_e4);
				fStack_e8 = (float)CONCAT22(fStack_e8._2_2_,aWStack_a8[0].code);
				pIVar24 = func_0x02600b74(ushort_TypeInfo,&fStack_e8);
				ppSVar31 = &"loadout {0} != {1}";
			}
		LAB_02a02068:
			pSVar38 = System_String.Format(*ppSVar31,pIVar23,pIVar24);
			return pSVar38;
		}
		LAB_02a02884:
		ThrowNullReferenceException();
		LAB_02a01f14:
		plVar20 = (long *)func_0x02600b70(pSVar18,System_IDisposable_TypeInfo);
		if (plVar20 != (long *)0x0) {
			lVar30 = *plVar20;
			uVar32 = (ulong)*(ushort *)(lVar30 + 0x12e);
			if (uVar32 != 0) {
				piVar33 = (int *)(*(long *)(lVar30 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar33 + -2) == System_IDisposable_TypeInfo) {
						puVar21 = (undefined8 *)(lVar30 + (long)*piVar33 * 0x10 + 0x138);
						goto LAB_02a01f8c;
					}
					uVar32 = uVar32 - 1;
					piVar33 = piVar33 + 4;
				} while (uVar32 != 0);
			}
			puVar21 = (undefined8 *)func_0x025e35b8(plVar20,System_IDisposable_TypeInfo,0);
		LAB_02a01f8c:
			(*(code *)*puVar21)(plVar20,puVar21[1]);
		}
		if (fVar39 != 1.4013e-45) {
			fStack_e8 = (float)CONCAT31(fStack_e8._1_3_,bVar5);
			pIVar23 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,&fStack_e8);
			fStack_e4 = fVar39;
			pIVar24 = func_0x02600b74(int_TypeInfo,&fStack_e4);
			ppSVar31 = &"{0}: {1} models on the mount (duplicated)";
			goto LAB_02a02068;
		}
		LAB_02a01fb0:
		iVar35 = iVar35 + 1;
		if (iVar35 == 5) {
			return 0x0;
		}
		goto LAB_02a01a60;
	}

	private static int CountBody(GameObject go, Dictionary<string, ValueTuple<Mesh, Vector3, Quaternion>> body)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *pUVar4;
		System_String_o *pSVar5;
		UnityEngine_Transform_o *t;
		UnityEngine_Transform_o *root;
		int iVar6;
		UnityEngine_Object_o *this;
		uint uVar7;

		if ((go != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,false, Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if ((int)uVar1 < 1) {
				iVar6 = 0;
			}
			else {
				uVar7 = 0;
				iVar6 = 0;
				do {
					this = pSVar3[(int)uVar7];
					if (this == null) goto LAB_02a02d84;
					pUVar4 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
					if (!bVar2) {
						if (pUVar4 == null) goto LAB_02a02d84;
						bVar2 = UnityEngine_Renderer.get_enabled(pUVar4);
						if (bVar2) {
							pUVar4 =  UnityEngine_MeshFilter.get_sharedMesh(this);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar2) {
								pSVar5 = UnityEngine_Object.get_name(this);
								bVar2 = System_String.op_Equality(pSVar5,"Flash");
								if (!bVar2) {
									pUVar4 =  UnityEngine_Component.GetComponentInParent<object>(this,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
									if (!bVar2) {
										t = UnityEngine_Component.get_transform(this);
										root = UnityEngine_GameObject.get_transform(go);
										pSVar5 = Wardraft_Weapons_Attachments_GunAttachments.PathUnder(t,root);
										if (body == null) goto LAB_02a02d84;
										bVar2 = System_Collections_Generic_Dictionary<object,_ValueTuple<object,_Vector3,_Quaternion>>.ContainsKey(body, pSVar5,  Method_System_Collections_Generic_Dictionary<string,_ValueTuple<Mesh,_Vector3,_Quaternion>>_ContainsKey__);
										iVar6 = iVar6 + (uint)bVar2;
									}
								}
							}
						}
					}
					uVar1 = (uint)pSVar3.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			return iVar6;
		}
		LAB_02a02d84:
		ThrowNullReferenceException();
	}

	private Texture2D Shot(Camera cam, RenderTexture rt, GameObject go, HandGrabber hand)
	{
		undefined1 auVar1 [16];
		bool bVar2;
		uint uVar3;
		uint uVar4;
		int iVar5;
		int iVar6;
		UnityEngine_Transform_o *pUVar7;
		System_Object_array *pSVar8;
		System_String_o *pSVar9;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_RenderTexture_o *value;
		UnityEngine_Texture2D_o *__this_01;
		UnityEngine_Vector3_StaticFields *pUVar11;
		UnityEngine_Object_o *pUVar12;
		uint uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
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
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Bounds_o UStack_b8;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(cam,null);
		if (bVar2) {
			return 0x0;
		}
		if ((go != null) && (pUVar7 = UnityEngine_GameObject.get_transform(go), pUVar7 != null)) {
			UVar30 = UnityEngine_Transform.get_position(pUVar7);
			fVar21 = UVar30.z;
			fVar20 = UVar30.y;
			fVar26 = UVar30.x;
			pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar23 = (pUVar11.zeroVector).x;
			fVar22 = (pUVar11.zeroVector).y;
			fVar24 = (pUVar11.zeroVector).z;
			pSVar8 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,false, Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__);
			if (pSVar8 != null) {
				uVar3 = (uint)pSVar8.Length;
				fVar24 = fVar24 * 0.5;
				fVar22 = fVar22 * 0.5;
				fVar23 = fVar23 * 0.5;
				if (0 < (int)uVar3) {
					uVar4 = 0;
					do {
						if (uVar3 <= uVar4) goto LAB_02a035b0;
						pUVar12 = pSVar8[(int)uVar4];
						if (pUVar12 == null) goto LAB_02a035ac;
						pSVar9 = UnityEngine_Object.get_name(pUVar12);
						bVar2 = System_String.op_Inequality(pSVar9,"Flash");
						if (bVar2) {
							pSVar9 = UnityEngine_Object.get_name(pUVar12);
							bVar2 = System_String.op_Inequality(pSVar9,"Beam");
							if (bVar2) {
								pSVar9 = UnityEngine_Object.get_name(pUVar12);
								bVar2 = System_String.op_Inequality(pSVar9,"Dot");
								if (bVar2) {
									UnityEngine_Renderer.get_bounds(&UStack_b8,pUVar12);
									fVar27 = UStack_b8.m_Center.x - UStack_b8.m_Extents.x;
									fVar28 = UStack_b8.m_Center.y - UStack_b8.m_Extents.y;
									fVar29 = UStack_b8.m_Center.z - UStack_b8.m_Extents.z;
									fVar14 = UStack_b8.m_Center.x + UStack_b8.m_Extents.x;
									fVar25 = fVar26 - fVar23;
									if (fVar27 <= fVar26 - fVar23) {
										fVar25 = fVar27;
									}
									fVar15 = UStack_b8.m_Center.y + UStack_b8.m_Extents.y;
									fVar17 = fVar20 - fVar22;
									if (fVar28 <= fVar20 - fVar22) {
										fVar17 = fVar28;
									}
									fVar16 = UStack_b8.m_Center.z + UStack_b8.m_Extents.z;
									fVar18 = fVar21 - fVar24;
									if (fVar29 <= fVar21 - fVar24) {
										fVar18 = fVar29;
									}
									fVar19 = fVar23 + fVar26;
									if (fVar23 + fVar26 <= fVar27) {
										fVar19 = fVar27;
									}
									fVar26 = fVar22 + fVar20;
									if (fVar22 + fVar20 <= fVar28) {
										fVar26 = fVar28;
									}
									fVar20 = fVar24 + fVar21;
									if (fVar24 + fVar21 <= fVar29) {
										fVar20 = fVar29;
									}
									fVar22 = (fVar19 - fVar25) * 0.5;
									fVar27 = (fVar26 - fVar17) * 0.5;
									fVar24 = (fVar20 - fVar18) * 0.5;
									fVar26 = (fVar25 + fVar22) - fVar22;
									fVar22 = fVar22 + fVar25 + fVar22;
									fVar20 = (fVar17 + fVar27) - fVar27;
									fVar27 = fVar27 + fVar17 + fVar27;
									fVar21 = (fVar18 + fVar24) - fVar24;
									if (fVar14 <= fVar26) {
										fVar26 = fVar14;
									}
									if (fVar15 <= fVar20) {
										fVar20 = fVar15;
									}
									if (fVar16 <= fVar21) {
										fVar21 = fVar16;
									}
									fVar24 = fVar24 + fVar18 + fVar24;
									if (fVar22 <= fVar14) {
										fVar22 = fVar14;
									}
									if (fVar27 <= fVar15) {
										fVar27 = fVar15;
									}
									if (fVar24 <= fVar16) {
										fVar24 = fVar16;
									}
									fVar23 = (fVar22 - fVar26) * 0.5;
									fVar22 = (fVar27 - fVar20) * 0.5;
									fVar24 = (fVar24 - fVar21) * 0.5;
									fVar26 = fVar26 + fVar23;
									fVar20 = fVar20 + fVar22;
									fVar21 = fVar21 + fVar24;
								}
							}
						}
						uVar3 = (uint)pSVar8.Length;
						uVar4 = uVar4 + 1;
					} while ((int)uVar4 < (int)uVar3);
				}
				pUVar7 = UnityEngine_GameObject.get_transform(go);
				if (pUVar7 != null) {
					UVar30 = UnityEngine_Transform.get_right(pUVar7);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (cam != null) {
						pUVar7 = UnityEngine_Component.get_transform(cam);
						pUVar10 = UnityEngine_GameObject.get_transform(go);
						if (pUVar10 != null) {
							UVar31 = UnityEngine_Transform.get_up(pUVar10);
							pUVar10 = UnityEngine_GameObject.get_transform(go);
							if (pUVar10 != null) {
								UVar32 = UnityEngine_Transform.get_forward(pUVar10);
								fVar25 = (UVar30.x * 0.9 + UVar31.x * 0.35) - UVar32.x * 0.25;
								fVar14 = (UVar30.y * 0.9 + UVar31.y * 0.35) - UVar32.y * 0.25;
								fVar27 = (UVar30.z * 0.9 + UVar31.z * 0.35) - UVar32.z * 0.25;
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar28 = SQRT(fVar27 * fVar27 + fVar25 * fVar25 + fVar14 * fVar14);
								if (fVar28 <= 1e-05) {
									pUVar11 = UnityEngine_Vector3_TypeInfo.static_fields;
									fVar25 = (pUVar11.zeroVector).x;
									fVar14 = (pUVar11.zeroVector).y;
									fVar27 = (pUVar11.zeroVector).z;
								}
								else {
									fVar25 = fVar25 / fVar28;
									fVar14 = fVar14 / fVar28;
									fVar27 = fVar27 / fVar28;
								}
								if (pUVar7 != null) {
									fVar22 = SQRT(fVar24 * fVar24 + fVar22 * fVar22 + fVar23 * fVar23) * 2.6;
									if (fVar22 <= 0.35) {
										fVar22 = 0.35;
									}
									UVar30.z = fVar21 + fVar22 * fVar27;
									UVar30.y = fVar20 + fVar22 * fVar14;
									UVar30.x = fVar26 + fVar22 * fVar25;
									UnityEngine_Transform.set_position(pUVar7,UVar30);
									pUVar7 = UnityEngine_Component.get_transform(cam);
									if (pUVar7 != null) {
										UVar31.y = fVar20;
										UVar31.x = fVar26;
										UVar31.z = fVar21;
										UnityEngine_Transform.LookAt(pUVar7,UVar31,UnityEngine_Vector3.upVector);
										uVar3 = UnityEngine_GameObject.get_layer(go);
										uVar3 = 1 << (ulong)(uVar3 & 0x1f);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pUVar12 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<LocalAvatar>__);
										bVar2 = UnityEngine_Object.op_Inequality(pUVar12,null);
										if (bVar2) {
											if ((pUVar12 == null) || (pSVar8 = UnityEngine_Component.GetComponentsInChildren<object>(pUVar12,false,  Method_UnityEngine_Component_GetComponentsInChildren<SkinnedMeshRenderer>__), pSVar8 == null)) goto LAB_02a035ac;
											uVar4 = (uint)pSVar8.Length;
											if (0 < (int)uVar4) {
												uVar13 = 0;
												do {
													if (uVar4 <= uVar13) {
		LAB_02a035b0:
														ThrowIndexOutOfRangeException();
													}
													pUVar12 = pSVar8[(int)uVar13];
													if (((pUVar12 == null) || (pSVar9 = UnityEngine_Object.get_name(pUVar12), pSVar9 == null)) || (pSVar9 = System_String.ToLower(pSVar9), pSVar9 == null)) goto LAB_02a035ac;
													bVar2 = System_String.Contains(pSVar9,"hand");
													if (bVar2) {
		LAB_02a03454:
														__this_00 = UnityEngine_Component.get_gameObject(pUVar12);
														if (__this_00 == null) goto LAB_02a035ac;
														uVar4 = UnityEngine_GameObject.get_layer(__this_00);
														uVar3 = 1 << (ulong)(uVar4 & 0x1f) | uVar3;
													}
													else {
														pSVar9 = UnityEngine_Object.get_name(pUVar12);
														if ((pSVar9 == null) || (pSVar9 = System_String.ToLower(pSVar9), pSVar9 == null)) goto LAB_02a035ac;
														bVar2 = System_String.Contains(pSVar9,"arm");
														if (bVar2) goto LAB_02a03454;
														pSVar9 = UnityEngine_Object.get_name(pUVar12);
														if ((pSVar9 == null) || (pSVar9 = System_String.ToLower(pSVar9), pSVar9 == null)) goto LAB_02a035ac;
														bVar2 = System_String.Contains(pSVar9,"glove");
														if (bVar2) goto LAB_02a03454;
													}
													uVar4 = (uint)pSVar8.Length;
													uVar13 = uVar13 + 1;
												} while ((int)uVar13 < (int)uVar4);
											}
										}
										UnityEngine_Camera.set_cullingMask(cam,uVar3);
										UnityEngine_Camera.Render(cam);
										value = UnityEngine_RenderTexture.get_active();
										UnityEngine_RenderTexture.set_active(rt);
										if (rt != null) {
											iVar5 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
											iVar6 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
											__this_01 =  func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
											UnityEngine_Texture2D.ctor(__this_01,iVar5,iVar6,3,false);
											iVar5 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
											iVar6 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
											if (__this_01 != null) {
												auVar1._4_4_ = (float)iVar6;
												auVar1._0_4_ = (float)iVar5;
												auVar1._8_8_ = 0;
												UnityEngine_Texture2D.ReadPixels(__this_01,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
												UnityEngine_Texture2D.Apply(__this_01);
												UnityEngine_RenderTexture.set_active(value);
												return __this_01;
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
		LAB_02a035ac:
		ThrowNullReferenceException();
	}

	private static void Sheet(List<ValueTuple<string, Texture2D>> tiles, string path)
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		int blockWidth;
		int blockHeight;
		UnityEngine_Color32_array *colors;
		UnityEngine_Texture2D_o *this;
		UnityEngine_Color_array *colors_00;
		System_Byte_array *bytes;
		System_Text_StringBuilder_o *__this_00;
		Il2CppObject *pIVar4;
		Il2CppObject *arg1;
		System_String_o *contents;
		ulong uVar5;
		uint uVar6;
		System_ValueTuple_object__object__o SVar7;
		uint uStack_68;
		uint uStack_64;

		colors = tiles;
		if (tiles != null) {
			SVar7 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(tiles,0,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_get_Item__);
			pIVar4 = SVar7.Item2;
			colors = SVar7.Item1;
			if (pIVar4 != null) {
				blockWidth = (*pIVar4.klass.vtable[4].methodPtr)(pIVar4,pIVar4.klass.vtable[4].method);
				SVar7 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(tiles,0,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_get_Item__);
				pIVar4 = SVar7.Item2;
				colors = SVar7.Item1;
				if (pIVar4 != null) {
					blockHeight = (*pIVar4.klass.vtable[6].methodPtr)(pIVar4,pIVar4.klass.vtable[6].method);
					iVar1 = tiles._size + 3;
					iVar2 = tiles._size + 6;
					if (-1 < iVar1) {
						iVar2 = iVar1;
					}
					this = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
					iVar1 = (iVar2 >> 2) * blockHeight;
					UnityEngine_Texture2D.ctor(this,blockWidth * 4,iVar1,3,false);
					colors =  func_0x02600adc(UnityEngine_Color32___TypeInfo,iVar1 * blockWidth * 4);
					if (colors != null) {
						uVar6 = (uint)colors.Length;
						if (0 < (long)((ulong)uVar6 << 0x20)) {
							uVar5 = 0;
							do {
								(&colors[0].rgba)[uVar5] = -0xedeff0;
								uVar5 = uVar5 + 1;
							} while ((long)uVar5 < (long)(int)uVar6);
						}
						if (this != null) {
							UnityEngine_Texture2D.SetPixels32(this,colors);
							if (0 < tiles._size) {
								uVar6 = 0;
								do {
									SVar7 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(tiles,uVar6,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_get_Item__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar3 = UnityEngine_Object.op_Inequality(SVar7.Item2,null);
									if (bVar3) {
										SVar7 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(tiles,uVar6,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_get_Item__);
										colors = SVar7.Item1;
										if (SVar7.Item2 == null) goto LAB_02a03990;
										colors_00 = UnityEngine_Texture2D.GetPixels(SVar7.Item2);
										UnityEngine_Texture2D.SetPixels(this,(uVar6 & 3) * blockWidth, ((iVar2 >> 2) + (uVar6 >> 2 ^ 0xffffffff)) * blockHeight,blockWidth, blockHeight,colors_00);
									}
									uVar6 = uVar6 + 1;
								} while ((int)uVar6 < tiles._size);
							}
							UnityEngine_Texture2D.Apply(this);
							bytes = UnityEngine_ImageConversion.EncodeToPNG(this);
							System_IO_File.WriteAllBytes(path,bytes);
							__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo);
							System_Text_StringBuilder.ctor(__this_00);
							if (0 < tiles._size) {
								uVar6 = 0;
								do {
									uStack_64 = uVar6 & 3;
									pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_64);
									uStack_68 = uVar6 >> 2;
									arg1 = func_0x02600b74(int_TypeInfo,&uStack_68);
									SVar7 = System_Collections_Generic_List<ValueTuple<object,_object>>.get_Item(tiles,uVar6,  Method_System_Collections_Generic_List<ValueTuple<string,_Texture2D>>_get_Item__);
									colors =  System_String.Format("{0},{1}: {2}",pIVar4,arg1,SVar7.Item1);
									if (__this_00 == null) goto LAB_02a03990;
									System_Text_StringBuilder.AppendLine(__this_00,colors);
									uVar6 = uVar6 + 1;
								} while ((int)uVar6 < tiles._size);
							}
							if ((System_IO_Path_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							colors =  System_IO_Path.ChangeExtension(path,".txt");
							if (__this_00 != null) {
								contents =  (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method);
								System_IO_File.WriteAllText(colors,contents);
								return;
							}
						}
					}
				}
			}
		}
		LAB_02a03990:
		ThrowNullReferenceException(colors);
	}

	public void .ctor()
	{
		this.render = true;
		this.renderDir = "References/attachments_v4/inhand";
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
		Wardraft_Dev_InHandAttachmentSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_InHandAttachmentSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo.static_fields;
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
	internal static bool <Inspect>g__UnderAttachment|25_0(Transform t, ref InHandAttachmentSelfTest.<>c__DisplayClass25_0 )
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,*param_2, Method_System_Collections_Generic_List<Transform>_GetEnumerator__);
		do {
			bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Transform>_MoveNext__);
			if (!bVar1) {
				iVar3 = 5;
				goto LAB_02a02a94;
			}
			bVar2 = UnityEngine_Transform.IsChildOf(param_1,SStack_48._current);
		} while (!bVar2);
		iVar3 = 4;
		LAB_02a02a94:
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<Transform>_Dispose__);
		return bVar1 && iVar3 == 4;
	}

	[CompilerGenerated]
	internal static bool <Inspect>g__UnderMag|25_1(Transform t)
	{
		byte bVar1;
		Il2CppObject *pIVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = t;
		if (t != null) {
			pIVar2 = UnityEngine_Component.GetComponentInParent<object>(t,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = FUN_0546718c(pIVar2,0);
			return (bool)(~bVar1 & 1);
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}
}

