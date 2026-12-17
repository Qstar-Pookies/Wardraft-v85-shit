// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct AttachmentSystemSelfTest.<>c__DisplayClass29_0 // TypeDefIndex: 764
{
	// Fields
	public int probe; // 0x0
}

// Namespace: 
[CompilerGenerated]
private struct AttachmentSystemSelfTest.<>c__DisplayClass29_1 // TypeDefIndex: 765
{
	// Fields
	public GameObject go; // 0x0
	public List<GameObject> made; // 0x8
}

// Namespace: 
[CompilerGenerated]
private struct AttachmentSystemSelfTest.<>c__DisplayClass35_0 // TypeDefIndex: 766
{
	// Fields
	public GunRecoil rc; // 0x0
	public GunData baseData; // 0x8
	[TupleElementNames(new[] { "pitch", "yaw" })]
	public ValueTuple<float, float> b; // 0x10
	public AttachmentSystemSelfTest <>4__this; // 0x18
}

// Namespace: 
[CompilerGenerated]
private sealed class AttachmentSystemSelfTest.<MeasureRecoil>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 767
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GunData baseData; // 0x20
	public AttachmentSystemSelfTest <>4__this; // 0x28
	public Gun gun; // 0x30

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
		Wardraft_Dev_AttachmentSystemSelfTest_o *__this_00;
		Wardraft_Weapons_GunRecoil_o *x;
		bool bVar1;
		MethodInfo *in_x3;
		undefined4 uVar2;
		undefined4 in_s1;
		Wardraft_Weapons_GunRecoil_o *pWStack_50;
		Wardraft_Weapons_GunData_o *pWStack_48;
		undefined8 uStack_40;
		Wardraft_Dev_AttachmentSystemSelfTest_o *pWStack_38;

		pWStack_50 = 0x0;
		pWStack_38 = 0x0;
		uStack_40 = 0;
		if (this.__1__state == 1) {
			this.__1__state = -1;
		}
		else if (this.__1__state == 0) {
			pWStack_48 = this.baseData;
			__this_00 = this.__4__this;
			this.__1__state = -1;
			func_0x026009b8((ulong)&pWStack_50 | 8);
			pWStack_38 = this.__4__this;
			func_0x026009b8(&pWStack_38);
			if (this.gun != null) {
				pWStack_50 = this.gun.recoil;
				func_0x026009b8(&pWStack_50);
				x = pWStack_50;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar1) {
					if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = System_Reflection_FieldInfo.op_Equality(Wardraft_Dev_AttachmentSystemSelfTest.FPitch, 0x0);
					if (!bVar1) {
						if (__this_00 != null) {
							uVar2 = Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__M_35_0(bVar1,pWStack_48,&pWStack_50);
							uStack_40 = CONCAT44(in_s1,uVar2);
							Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__Line_35_1(0x3f47ae14,__this_00,"vertical kick",1,0xd,1,&pWStack_50);
							Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__Line_35_1(0x3f19999a,__this_00,"horizontal kick",1,0xe,0,&pWStack_50);
							Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__Line_35_1(0x3f51eb85,__this_00,"vertical kick",2,0x11,1,&pWStack_50);
							Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__Line_35_1(0x3f59999a,__this_00,"horizontal kick",2,0x11,0,&pWStack_50);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							this.__1__state = 1;
							return true;
						}
						goto LAB_028b24b0;
					}
				}
				if (__this_00 != null) {
					Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_00,false,"recoil: GunRecoil fields not found",in_x3);
					return false;
				}
			}
		LAB_028b24b0:
			ThrowNullReferenceException();
		}
		return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AttachmentSystemSelfTest_<MeasureRecoil>d__35_System_Collections_IEnumerator_Reset__);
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
private sealed class AttachmentSystemSelfTest.<Test>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 768
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AttachmentSystemSelfTest <>4__this; // 0x20
	private AttachmentSystemSelfTest.<>c__DisplayClass29_1 <>8__1; // 0x28
	private AttachmentSystemSelfTest.<>c__DisplayClass29_0 <>8__2; // 0x38
	private ItemPrefabLibrary <lib>5__2; // 0x40
	private HandGrabber <hand>5__3; // 0x48
	private NetworkDemoDriver <driver>5__4; // 0x50
	private Vector3 <O>5__5; // 0x58
	private int <bareOk>5__6; // 0x64
	private string[] <>7__wrap6; // 0x68
	private int <>7__wrap7; // 0x70
	private string <key>5__9; // 0x78
	private GameObject <go>5__10; // 0x80
	private Gun <gun>5__11; // 0x88
	private GunAttachments <att>5__12; // 0x90
	private GunSpec <spec>5__13; // 0x98
	private GameObject <copy>5__14; // 0xA0
	private GunAttachments <catt>5__15; // 0xA8
	private GameObject <holoRoot>5__16; // 0xB0
	private GameObject <holo>5__17; // 0xB8
	private List<Loadout> <combos>5__18; // 0xC0
	private int <budget>5__19; // 0xC8
	private List.Enumerator<Loadout> <>7__wrap19; // 0xD0
	private GunData <baseData>5__21; // 0xE8
	private Loadout <l>5__22; // 0xF0
	private Loadout <other>5__23; // 0xF2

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
		if ((this.__1__state != 5) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		uint uVar1;
		int iVar2;
		Wardraft_Weapons_Attachments_AttachmentId_array *b;
		uint uVar3;
		byte id;
		Il2CppType *handle;
		Wardraft_Dev_AttachmentSystemSelfTest_c *pWVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		UnityEngine_Vector2_o UVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		Wardraft_Dev_AttachmentSystemSelfTest__Test_d__29_o *pWVar15;
		byte bVar16;
		byte bVar17;
		bool bVar18;
		byte bVar19;
		bool bVar20;
		bool bVar21;
		ushort uVar22;
		ushort uVar23;
		ushort c;
		Wardraft_Weapons_Attachments_Loadout_o WVar24;
		int iVar25;
		int iVar26;
		int iVar27;
		UnityEngine_Transform_o *pUVar28;
		Wardraft_Interaction_IHandInteractable_o *pWVar29;
		Wardraft_Weapons_Attachments_GunAttachments_o *pWVar30;
		Wardraft_Weapons_Gun_o *pWVar31;
		long lVar32;
		UnityEngine_Object_o *pUVar33;
		Wardraft_Weapons_Attachments_GunAttachments_Mount_o *pWVar34;
		UnityEngine_Transform_o *pUVar35;
		System_Object_array *pSVar36;
		long lVar37;
		Il2CppObject *pIVar38;
		Wardraft_Weapons_GunData_o *pWVar39;
		Wardraft_Weapons_GunAudio_o *pWVar40;
		UnityEngine_AudioClip_o *pUVar41;
		System_Collections_IEnumerator_o *pSVar42;
		UnityEngine_AnimationCurve_o *__this_00;
		Il2CppObject *pIVar43;
		System_Collections_Generic_List_GameObject__o *pSVar44;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar45;
		UnityEngine_Mesh_o *__this_01;
		UnityEngine_Vector3_array *pUVar46;
		System_String_o *pSVar47;
		System_Type_o *pSVar48;
		long *plVar49;
		undefined8 *puVar50;
		long *plVar51;
		byte *pbVar52;
		System_Collections_Generic_List_object__o *__this_02;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWVar53;
		System_Collections_Generic_List_Collider__o *__this_03;
		System_Collections_Generic_List_Collider__o *__this_04;
		System_Array_o *array;
		Wardraft_Network_Items_NetWriter_o *__this_05;
		System_Byte_array *data;
		Wardraft_Weapons_Attachments_GunSpec_o *pWVar54;
		System_String_o *pSVar55;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *extraout_x1_20;
		MethodInfo *method_01;
		Il2CppObject *in_x3;
		MethodInfo *pMVar56;
		char cVar57;
		uint uVar58;
		System_Collections_Generic_List_HandGrabber__o *__this_06;
		UnityEngine_Vector3_StaticFields *pUVar59;
		ulong uVar60;
		Wardraft_Interaction_HandGrabber_o *pWVar61;
		System_String_o **ppSVar62;
		System_String_array *pSVar63;
		System_Collections_Generic_List_GunSpec__o *pSVar64;
		ulong uVar65;
		System_Collections_Generic_List_Loadout__o *pSVar66;
		System_String_array **ppSVar67;
		Wardraft_Dev_AttachmentSystemSelfTest_o *__this_07;
		int *piVar68;
		System_String_array *pSVar69;
		UnityEngine_GameObject_o *pUVar70;
		System_ValueTuple_string__AttachmentId____AttachmentId____AttachmentId____array *pSVar71;
		Wardraft_Network_Items_ItemPrefabLibrary_o *pWVar72;
		System_Collections_Generic_List_GameObject__o **ppSVar73;
		UnityEngine_Object_o *pUVar74;
		Wardraft_Interaction_HandGrabber_o **ppWVar75;
		Il2CppClass *b_00;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar76;
		UnityEngine_AudioClip_array *array_00;
		System_Text_StringBuilder_o *pSVar77;
		ulong uVar78;
		Wardraft_Weapons_GunData_o *pWVar79;
		Il2CppClass *b_01;
		UnityEngine_Object_o *x;
		Wardraft_Weapons_Attachments_AttachmentId_array *a;
		Il2CppObject *pIVar80;
		System_String_o *pSVar81;
		UnityEngine_GameObject_o *pUVar82;
		Wardraft_Weapons_Attachments_AttachmentId_array **ppWVar83;
		uint uVar84;
		undefined4 uVar85;
		double dVar86;
		System_Collections_Generic_List_T__o *pSVar87;
		undefined4 uVar88;
		undefined4 uVar89;
		undefined8 uVar90;
		float fVar91;
		undefined4 uVar92;
		double dVar93;
		undefined4 uVar94;
		float fVar95;
		float fVar96;
		float fVar97;
		float fVar98;
		float fVar99;
		UnityEngine_Vector3_o UVar100;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o at_00;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o UVar101;
		UnityEngine_Vector3_o at_01;
		UnityEngine_Quaternion_o UVar102;
		UnityEngine_Quaternion_o UVar103;
		System_String_o *pSStack_2a8;
		int iStack_29c;
		float fStack_288;
		float fStack_284;
		System_String_o *pSStack_280;
		int iStack_274;
		undefined8 uStack_268;
		ushort auStack_250 [2];
		undefined1 auStack_24c [4];
		undefined1 auStack_248 [4];
		float fStack_244;
		float fStack_240;
		float fStack_23c;
		float fStack_238;
		float fStack_234;
		undefined1 auStack_230 [16];
		UnityEngine_Vector2_o UStack_220;
		int iStack_204;
		ushort uStack_200;
		undefined6 uStack_1fe;
		System_String_array *pSStack_1f8;
		undefined4 uStack_1e0;
		long lStack_1d8;
		Wardraft_Dev_AttachmentSystemSelfTest__Test_d__29_o **ppWStack_1d0;
		float fStack_1c4;
		System_Collections_Generic_List_Enumerator_T__o SStack_1c0;
		System_Collections_Generic_List_Enumerator_T__o SStack_1a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_180;
		float fStack_15c;
		UnityEngine_Vector3_o UStack_158;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_148 [4];
		Wardraft_Network_Items_GunNetState_o WStack_140;
		Wardraft_Network_Items_NetReader_o WStack_100;
		System_Collections_Generic_List_Enumerator_T__o SStack_f0;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_d8 [4];
		ushort auStack_d0 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_c8 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_c0 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_b8 [4];
		Wardraft_Weapons_Attachments_Loadout_o aWStack_b0 [4];
		Wardraft_Dev_AttachmentSystemSelfTest__Test_d__29_o *pWStack_a8;

		pWStack_a8 = this;
		ppWStack_1d0 = &pWStack_a8;
		aWStack_b0[0].code = 0;
		aWStack_b8[0].code = 0;
		aWStack_c0[0].code = 0;
		aWStack_c8[0].code = 0;
		auStack_d0[0] = 0;
		aWStack_d8[0].code = 0;
		SStack_f0._8_8_ = 0;
		WStack_100.position = 0;
		WStack_100.failed = false;
		WStack_100._13_3_ = 0;
		SStack_f0._list = 0x0;
		SStack_f0._current = 0x0;
		WStack_100.data = 0x0;
		WStack_140._48_4_ = 0;
		aWStack_148[0].code = 0;
		UStack_158.z = 0.0;
		UStack_158.x = 0.0;
		UStack_158.y = 0.0;
		fStack_15c = 0.0;
		SStack_180._list = 0x0;
		SStack_180._8_8_ = 0;
		SStack_180._current = 0x0;
		SStack_1a0._list = 0x0;
		SStack_1a0._8_8_ = 0;
		SStack_1a0._current = 0x0;
		SStack_1c0._list = 0x0;
		SStack_1c0._8_8_ = 0;
		SStack_1c0._current = 0x0;
		fStack_1c4 = 0.0;
		WStack_140.foregripPoint.z = 0.0;
		WStack_140.spent = false;
		WStack_140.hasTube = false;
		WStack_140._30_2_ = 0;
		WStack_140.foregripPoint.x = 0.0;
		WStack_140.foregripPoint.y = 0.0;
		WStack_140.hasRevolver = false;
		WStack_140._41_1_ = 0;
		WStack_140.revolver = 0;
		WStack_140.reserve = 0;
		WStack_140.tubeRounds = 0;
		WStack_140.selector = 0;
		WStack_140.magId = 0;
		WStack_140.magRounds = 0;
		WStack_140.chambered = false;
		WStack_140.slideLocked = false;
		WStack_140.slideHeld = false;
		WStack_140.foregripHeld = false;
		WStack_140.hasMag = false;
		WStack_140._5_3_ = 0;
		lStack_1d8 = 0;
		if (0x10 < (uint)pWStack_a8.__1__state) {
		LAB_028b8ee8:
			bVar21 = false;
			goto LAB_028b9f60;
		}
		__this_07 = pWStack_a8.__4__this;
		switch(pWStack_a8.__1__state) {
		case 0:
			pWStack_a8.__1__state = -1;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			pWVar4 = Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo;
			Wardraft_Dev_AttachmentSystemSelfTest._Running_k__BackingField = true;
			if (__this_07 == null) {
				ThrowNullReferenceException(pWVar4,method);
			}
			__this_07.fails = 0;
			pSVar77 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar77,"=== Attachment system self-test (final 9, 2026-11-17) ===\n");
			__this_07.r = pSVar77;
			func_0x026009b8(&__this_07.r,pSVar77);
			pWVar72 = Wardraft_Network_Items_ItemPrefabLibrary.Get();
			pWStack_a8._lib_5__2 = pWVar72;
			func_0x026009b8();
			Wardraft_Weapons_Attachments_AttachmentLibrary.Get();
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar15 = pWStack_a8;
			__this_06 = Wardraft_Interaction_HandGrabber.All;
			if (__this_06._size < 1) {
				pWVar61 = 0x0;
			}
			else {
				if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					__this_06 = Wardraft_Interaction_HandGrabber.All;
				}
				pWVar61 =  System_Collections_Generic_List<object>.get_Item(__this_06,0,  Method_System_Collections_Generic_List<HandGrabber>_get_Item__);
			}
			ppWVar75 = &pWVar15._hand_5__3;
			*ppWVar75 = pWVar61;
			func_0x026009b8(ppWVar75);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar76 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
			pWStack_a8._driver_5__4 = pWVar76;
			func_0x026009b8();
			bVar21 = UnityEngine_Object.op_Inequality(pWStack_a8._driver_5__4,null);
			if (bVar21) {
				UnityEngine_Behaviour.set_enabled(pWStack_a8._driver_5__4,false);
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("MartenC5Data",0x7a6);
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("Taiga39Data",0x24d);
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("PistolData",0x29);
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw("Harrow12Data",0x433);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.TestRemigrate(2);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar24 = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
			aWStack_b0[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get("Taiga39Data");
			aWStack_b8[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get("PistolData");
			aWStack_c0[0] = Wardraft_Weapons_Attachments_LoadoutStore.Get("Harrow12Data");
			if (WVar24.code == 0x100) {
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar25 = Wardraft_Weapons_Attachments_LoadoutStore.TestReadRaw("MartenC5Data");
				bVar21 = iVar25 == 0x100;
			}
			else {
				bVar21 = false;
			}
			auStack_230._0_2_ = WVar24.code;
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
			pSVar55 = System_String.Format("migration C5 (3x + brake + angled grip + laser + ext mag + bayonet) -> {0} (only the laser kept)",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_b0,0xc);
			if (bVar21) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_b0,4);
				if (bVar21) {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_b0,0x11);
					if (bVar21) {
						bVar21 = aWStack_b0[0].code == 0x4d;
						goto code_r0x028b5c54;
					}
				}
				bVar21 = false;
			}
			else {
				bVar21 = false;
			}
		code_r0x028b5c54:
			auStack_230._0_2_ = aWStack_b0[0].code;
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
			pSVar55 = System_String.Format("migration JRACO (2.5x + can + vertical grip + ext mag) -> {0} (ext mag dropped, rest kept)",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_b8,10);
			if (bVar21) {
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar16 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_b8,1);
				bVar21 = bVar16 == 0;
			}
			else {
				bVar21 = false;
			}
			auStack_230._0_2_ = aWStack_b8[0].code;
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
			pSVar55 = System_String.Format("migration OG PISTOL (reflex + ext barrel) -> {0}",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar18 = Wardraft_Weapons_Attachments_Loadout.Has(aWStack_c0,2);
			bVar21 = aWStack_c0[0].code == 3;
			auStack_230._0_2_ = aWStack_c0[0].code;
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
			pSVar55 = System_String.Format("migration WREN 12 (holo + choke + bayonet) -> {0}",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar18 && bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
			bVar21 = System_String.Contains(pSVar55,"Taiga39Data 0");
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = "migration log: ";
			pSVar47 = Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
			if (pSVar47._stringLength < 1) {
				ppSVar62 = &"(none)";
			}
			else {
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar62 = &Wardraft_Weapons_Attachments_LoadoutStore. _LastMigration_k__BackingField;
			}
			pSVar55 = System_String.Concat(pSVar55,*ppSVar62);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,!bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_Loadout.ctor(aWStack_c8,0x7a6);
			WVar24.code = aWStack_c8[0].code;
			auStack_230._0_4_ = 0x7a6;
			pIVar43 = func_0x02600b74(int_TypeInfo,auStack_230);
			auStack_248[0] = (byte)aWStack_c8[0].code;
			auStack_248[1] = (undefined1)(aWStack_c8[0].code >> 8);
			pIVar38 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_248);
			pMVar56 = 0x0;
			pSVar55 = System_String.Format("an old code {0} from the network decodes to {1} (cut bits ignored)",pIVar43,pIVar38);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,WVar24.code == 0x100,pSVar55,pMVar56);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.ClearAll();
			pWVar61 = pWStack_a8._hand_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = UnityEngine_Object.op_Equality(pWVar61,null);
			if (bVar21) {
				Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,false,"no local hand (play the core scene)",pMVar56);
				goto code_r0x028b61ec;
			}
			pWStack_a8._bareOk_5__6 = 0;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
			}
			pWStack_a8.__7__wrap6 = Wardraft_Dev_AttachmentSystemSelfTest.Keys;
			func_0x026009b8();
			uVar58 = 0;
			pWStack_a8.__7__wrap7 = 0;
			goto code_r0x028b5fe4;
		case 1:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._go_5__10 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar31 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._go_5__10, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pWStack_a8._gun_5__11 = pWVar31;
			func_0x026009b8();
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._go_5__10,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_a8._att_5__12 = pWVar30;
			func_0x026009b8();
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0x3f80;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			pWVar61 = pWStack_a8._hand_5__3;
			pWVar29 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._go_5__10,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar61,pWVar29);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 2;
			break;
		case 2:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._att_5__12 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._att_5__12);
			if (uVar22 == 0) {
				pWVar31 = pWStack_a8._gun_5__11;
				pWVar79 = pWVar31.data;
				pWVar39 = Wardraft_Weapons_Gun.get_BaseData(pWVar31);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pWVar79,pWVar39);
				if (!bVar21) goto code_r0x028b4b5c;
				pUVar28 = pWStack_a8._gun_5__11._OpticRear_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pUVar28,null);
				if (!bVar21) goto code_r0x028b4b5c;
				pUVar74 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWStack_a8._go_5__10,true,  Method_UnityEngine_GameObject_GetComponentInChildren<GunLaser>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pUVar74,null);
			}
			else {
		code_r0x028b4b5c:
				bVar21 = false;
			}
			iVar25 = 0;
			do {
				pUVar74 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,(byte)iVar25);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar18 = UnityEngine_Object.op_Equality(pUVar74,null);
				iVar25 = iVar25 + 1;
				bVar21 = (bool)(bVar21 & bVar18);
			} while (iVar25 != 5);
			bVar18 = System_String.op_Inequality(pWStack_a8._key_5__9,"Osprey50");
			if (bVar18) {
				bVar18 = true;
			}
			else {
				pUVar74 =  UnityEngine_GameObject.GetComponentInChildren<object>(pWStack_a8._go_5__10,true,  Method_UnityEngine_GameObject_GetComponentInChildren<ScopeView>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar18 = UnityEngine_Object.op_Inequality(pUVar74,null);
			}
			if ((bVar21 & bVar18) == 0) {
				pSVar77 = __this_07.r;
				pSVar55 = System_String.Concat("     ",pWStack_a8._key_5__9,": not bare when grabbed with fresh prefs");
				System_Text_StringBuilder.AppendLine(pSVar77,pSVar55);
			}
			else {
				pWStack_a8._bareOk_5__6 = pWStack_a8._bareOk_5__6 + 1;
			}
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			Wardraft_Interaction_HandGrabber.DropHeld(pWStack_a8._hand_5__3);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 3;
			break;
		case 3:
			pWStack_a8.__1__state = -1;
			pUVar74 = pWStack_a8._go_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar74);
			pWStack_a8._go_5__10 = 0x0;
			func_0x026009b8(&pWStack_a8._go_5__10,0);
			pWStack_a8._gun_5__11 = 0x0;
			func_0x026009b8(&pWStack_a8._gun_5__11,0);
			pWStack_a8._att_5__12 = 0x0;
			func_0x026009b8(&pWStack_a8._att_5__12,0);
			pWStack_a8._key_5__9 = 0x0;
			func_0x026009b8(&pWStack_a8._key_5__9,0);
			uVar58 = pWStack_a8.__7__wrap7 + 1;
			pWStack_a8.__7__wrap7 = uVar58;
		code_r0x028b5fe4:
			ppSVar67 = &pWStack_a8.__7__wrap6;
			pSVar69 = *ppSVar67;
			uVar84 = (uint)pSVar69.Length;
			if ((int)uVar84 <= (int)uVar58) {
				*ppSVar67 = 0x0;
				func_0x026009b8(ppSVar67,0);
				pWVar61 = pWStack_a8._hand_5__3;
				auStack_230._0_8_ = 0x0;
				auStack_230._8_4_ = 0.0;
				auStack_230[0xc] = false;
				auStack_230[0xd] = false;
				auStack_230._14_2_ = 0;
				UStack_220.x = 0.0;
				UStack_220.y = 0.0;
				(pWVar61._Simulated_k__BackingField).value.stick.x = 0.0;
				(pWVar61._Simulated_k__BackingField).value.stick.y = 0.0;
				(pWVar61._Simulated_k__BackingField).value.trigger = 0.0;
				(pWVar61._Simulated_k__BackingField).value.primary = false;
				(pWVar61._Simulated_k__BackingField).value.secondary = false;
				*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = 0;
				(pWVar61._Simulated_k__BackingField).hasValue = false;
				*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = 0;
				(pWVar61._Simulated_k__BackingField).value.grip = 0.0;
				iVar25 = pWStack_a8._bareOk_5__6;
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar69 = Wardraft_Dev_AttachmentSystemSelfTest.Keys;
				iVar26 = pWStack_a8._bareOk_5__6;
				auStack_248[0] = (byte)iVar26;
				auStack_248[1] = (undefined1)((uint)iVar26 >> 8);
				auStack_248._2_2_ = (undefined2)((uint)iVar26 >> 0x10);
				pIVar43 = func_0x02600b74(int_TypeInfo,auStack_248);
				pSVar63 = Wardraft_Dev_AttachmentSystemSelfTest.Keys;
				uStack_1e0 = (float)pSVar63.Length;
				pIVar38 = func_0x02600b74(int_TypeInfo,&uStack_1e0);
				pMVar56 = 0x0;
				pSVar55 = System_String.Format("fresh prefs: {0}/{1} guns grabbed bare (iron sights, no laser; the Osprey keeps its 5x)",pIVar43,pIVar38);
				Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,iVar25 == (int)pSVar69.Length,pSVar55,pMVar56);
		code_r0x028b61ec:
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar64 = Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
				iVar25 = *(int *)(pSVar64 + 0x18);
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar71 = Wardraft_Dev_AttachmentSystemSelfTest.Table;
				iVar26 = (int)pSVar71.Length;
				bVar21 = iVar25 == iVar26;
				if (0 < iVar26) {
					uVar78 = 0;
					uVar60 = pSVar71.Length & 0xffffffff;
					ppWVar83 = &pSVar71[0].Item4;
					do {
						pSVar55 = ( (ppWVar83 + -3)).Item1;
						pWVar53 = ppWVar83[-2];
						pWVar45 = ppWVar83[-1];
						b = *ppWVar83;
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar54 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar55);
						method_01 = 0x0;
						bVar18 = System_String.op_Equality(pSVar55,"StoatA2Data");
						if (bVar18) {
		code_r0x028b62d8:
							bVar18 = true;
							if (pWVar54 == null) goto code_r0x028b63a0;
		code_r0x028b6304:
							a = pWVar54.optics;
							if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar20 = Wardraft_Dev_AttachmentSystemSelfTest.Same(a,pWVar53,method_01);
							if (!bVar20) goto code_r0x028b63a0;
							pWVar53 = pWVar54.muzzles;
							if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar20 = Wardraft_Dev_AttachmentSystemSelfTest.Same(pWVar53,pWVar45,method_01);
							if (!bVar20) goto code_r0x028b63a0;
							pWVar45 = pWVar54.grips;
							if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar20 = Wardraft_Dev_AttachmentSystemSelfTest.Same(pWVar45,b,method_01);
							if (((!bVar20) || (pWVar54.laser == false)) || ((bVar18 ^ pWVar54.fireSwitch) == 1)) goto code_r0x028b63a0;
						}
						else {
							method_01 = 0x0;
							bVar18 = System_String.op_Equality(pSVar55,"WrenPDWData");
							if (bVar18) goto code_r0x028b62d8;
							method_01 = 0x0;
							bVar18 = System_String.op_Equality(pSVar55,"Hornet50Data");
							if (pWVar54 != null) goto code_r0x028b6304;
		code_r0x028b63a0:
							pSVar77 = __this_07.r;
							pMVar56 = 0x0;
							pSVar55 = System_String.Concat("     ",pSVar55,": the catalog differs from the table");
							System_Text_StringBuilder.AppendLine(pSVar77,pSVar55);
							bVar21 = false;
						}
						uVar58 = (uint)pSVar71.Length;
						uVar60 = (ulong)uVar58;
						uVar78 = uVar78 + 1;
						ppWVar83 = ppWVar83 + 4;
					} while ((long)uVar78 < (long)(int)uVar58);
				}
				Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,"the per-gun compatibility table is exactly the brief's (10 guns, 9 attachments, laser on every gun) + (v39) the FIRE SWITCH on 18C / PD7 / P60 only",pMVar56);
				handle = Wardraft_Weapons_Attachments_AttachmentId_var;
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar48 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if ((System_Enum_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar32 = FUN_04b850ec(pSVar48,0);
				plVar49 = (long *)FUN_04b763b4(lVar32,0);
				iVar25 = 0;
				bVar16 = 1;
				do {
					lVar32 = *plVar49;
					uVar78 = (ulong)*(ushort *)(lVar32 + 0x12e);
					if (uVar78 != 0) {
						piVar68 = (int *)(*(long *)(lVar32 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar68 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar50 = (undefined8 *)(lVar32 + (long)*piVar68 * 0x10 + 0x138);
								goto code_r0x028b64ec;
							}
							uVar78 = uVar78 - 1;
							piVar68 = piVar68 + 4;
						} while (uVar78 != 0);
					}
					puVar50 = (undefined8 *)func_0x025e35b8(plVar49,System_Collections_IEnumerator_TypeInfo,0);
		code_r0x028b64ec:
					uVar78 = (*(code *)*puVar50)(plVar49,puVar50[1]);
					if ((uVar78 & 1) == 0) {
						plVar49 = (long *)func_0x02600b70(plVar49,System_IDisposable_TypeInfo);
						if (plVar49 == (long *)0x0) goto code_r0x028b6678;
						lVar32 = *plVar49;
						uVar78 = (ulong)*(ushort *)(lVar32 + 0x12e);
						if (uVar78 == 0) goto code_r0x028b6650;
						piVar68 = (int *)(*(long *)(lVar32 + 0xb0) + 8);
						goto code_r0x028b6638;
					}
					lVar32 = *plVar49;
					uVar78 = (ulong)*(ushort *)(lVar32 + 0x12e);
					if (uVar78 != 0) {
						piVar68 = (int *)(*(long *)(lVar32 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar68 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar50 = (undefined8 *)(lVar32 + (long)(*piVar68 + 1) * 0x10 + 0x138);
								goto code_r0x028b654c;
							}
							uVar78 = uVar78 - 1;
							piVar68 = piVar68 + 4;
						} while (uVar78 != 0);
					}
					puVar50 = (undefined8 *)func_0x025e35b8(plVar49,System_Collections_IEnumerator_TypeInfo,1);
		code_r0x028b654c:
					plVar51 = (long *)(*(code *)*puVar50)(plVar49,puVar50[1]);
					if (*(long *)(*plVar51 + 0x40) != *(long *)(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo + 0x40)) {
						ThrowInvalidCastException();
					}
					pbVar52 = (byte *)func_0x02600b78();
					bVar17 = *pbVar52;
					if (bVar17 != 0) {
						iVar25 = iVar25 + 1;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
						bVar19 = Wardraft_Weapons_Attachments_Loadout.SlotOf(bVar17);
						pMVar56 = 0x0;
						aWStack_d8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,bVar19,bVar17);
						bVar19 = Wardraft_Weapons_Attachments_Loadout.SlotOf(bVar17);
						bVar19 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_d8,bVar19);
						bVar16 = bVar16 & bVar17 == bVar19;
					}
				} while( true );
			}
			pWStack_a8._key_5__9 = pSVar69[(int)uVar58];
			func_0x026009b8(&pWStack_a8._key_5__9);
			pWVar72 = pWStack_a8._lib_5__2;
			iVar25 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar72,pWStack_a8._key_5__9);
			pUVar70 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar72,iVar25);
			pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__3);
			UVar100 = UnityEngine_Transform.get_position(pUVar28);
			pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__3);
			UVar101 = UnityEngine_Transform.get_forward(pUVar28);
			pMVar56 = extraout_x1_10;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_11;
			}
			at.x = UVar100.x + UVar101.x * 0.3;
			at.y = UVar100.y + UVar101.y * 0.3;
			at.z = UVar100.z + UVar101.z * 0.3;
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,at,pMVar56);
			pWStack_a8._go_5__10 = pUVar70;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			bVar21 = true;
			pWStack_a8.__1__state = 1;
			goto LAB_028b9f60;
		case 4:
			pUVar70 = (pWStack_a8.__8__1).go;
			pWStack_a8.__1__state = -1;
			if (pUVar70 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar31 =  UnityEngine_GameObject.GetComponent<object>(pUVar70, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pWStack_a8._gun_5__11 = pWVar31;
			func_0x026009b8();
			pWVar54 = pWStack_a8._spec_5__13;
			if ((Wardraft_Dev_InHandAttachmentSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar66 = Wardraft_Dev_InHandAttachmentSelfTest.AllCombos(pWVar54,true);
			pWStack_a8._combos_5__18 = pSVar66;
			func_0x026009b8();
			pWStack_a8._key_5__9 = 0x0;
			pWStack_a8.__7__wrap7 = 0;
			func_0x026009b8(&pWStack_a8._key_5__9,0);
			pWStack_a8._budget_5__19 = 0;
			System_Collections_Generic_List<Loadout>.GetEnumerator(auStack_248, pWStack_a8._combos_5__18, Method_System_Collections_Generic_List<Loadout>_GetEnumerator__);
			auStack_230._12_4_ = fStack_23c;
			auStack_230._8_4_ = fStack_240;
			auStack_230._0_8_ = CONCAT44(fStack_244,CONCAT22(auStack_248._2_2_,CONCAT11(auStack_248[1],auStack_248[0])));
			UStack_220.y = fStack_234;
			UStack_220.x = fStack_238;
			*&(pWStack_a8.__7__wrap19)._current = UStack_220;
			*(undefined8 *)&(pWStack_a8.__7__wrap19)._index = auStack_230._8_8_;
			(pWStack_a8.__7__wrap19)._list = auStack_230._0_8_;
			func_0x026009b8(&pWStack_a8.__7__wrap19,0);
		case 5:
			pWStack_a8.__1__state = -3;
			do {
				bVar21 = System_Collections_Generic_List_Enumerator<Loadout>.MoveNext(&pWStack_a8.__7__wrap19,  Method_System_Collections_Generic_List_Enumerator<Loadout>_MoveNext__);
				if (!bVar21) {
					Wardraft_Dev_AttachmentSystemSelfTest_<Test>d__29.<>m__Finally1(pWStack_a8,method_00);
					pSVar66 = pWStack_a8._combos_5__18;
					(pWStack_a8.__7__wrap19)._list = 0x0;
					(pWStack_a8.__7__wrap19)._index = 0;
					(pWStack_a8.__7__wrap19)._version = 0;
					*(undefined8 *)&(pWStack_a8.__7__wrap19)._current = 0;
					iVar25 = pWStack_a8.__7__wrap7;
					iVar26 = pSVar66._size;
					pSVar36 = func_0x02600adc(object___TypeInfo,5);
					pSVar55 = pWStack_a8._spec_5__13.display;
					pSVar36[0] = pSVar55;
					func_0x026009b8(pSVar36.m_Items,pSVar55);
					auStack_230._0_4_ = pWStack_a8._combos_5__18._size;
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_230);
					pSVar36[1] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 1,pIVar43);
					iVar27 = pWStack_a8.__7__wrap7;
					auStack_248[0] = (byte)iVar27;
					auStack_248[1] = (undefined1)((uint)iVar27 >> 8);
					auStack_248._2_2_ = (undefined2)((uint)iVar27 >> 0x10);
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_248);
					pSVar36[2] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
					uStack_1e0 = (float)pWStack_a8._combos_5__18._size;
					pIVar43 = func_0x02600b74(int_TypeInfo,&uStack_1e0);
					pSVar36[3] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 3,pIVar43);
					pSVar47 = "{0,-10} {1} combos: held + remote copy + hologram on their mounts, no duplicates, stats applied, saved / loaded: {2}/{3}{4}";
					pSVar55 = "";
					if (pWStack_a8._key_5__9 != null) {
						in_x3 = 0x0;
						pSVar55 = System_String.Concat(" (first: ",pWStack_a8._key_5__9,")");
					}
					pSVar36[4] = pSVar55;
					func_0x026009b8(pSVar36.m_Items + 4,pSVar55);
					pSVar55 = System_String.Format(pSVar47,pSVar36);
					Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,iVar25 == iVar26,pSVar55,in_x3);
					pSVar55 = pWStack_a8._spec_5__13.dataName;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					WVar24.code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
					if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo);
					}
					Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar55,WVar24);
					pWVar15 = pWStack_a8;
					pSVar44 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar44, Method_System_Collections_Generic_List<GameObject>__ctor__);
					ppSVar73 = &(pWVar15.__8__1).made;
					*ppSVar73 = pSVar44;
					func_0x026009b8(ppSVar73,pSVar44);
					iStack_274 = 0;
					uStack_268 = 0;
					pSStack_280 = "";
					do {
						pWVar45 = Wardraft_Weapons_Attachments_GunSpec.Options(pWStack_a8._spec_5__13,(byte)((ulong)uStack_268 >> 0x20));
						if (0 < (int)pWVar45.Length) {
							uVar78 = 0;
							uVar60 = pWVar45.Length & 0xffffffff;
							do {
								bVar16 = pWVar45[uVar78];
								if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0)
								{
									func_0x02600b6c();
								}
								bVar21 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(bVar16);
								if (bVar21) {
									pWVar30 = pWStack_a8._att_5__12;
									if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
									in_x3 = 0x0;
									bVar17 = (byte)((ulong)uStack_268 >> 0x20);
									WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,bVar17,bVar16);
									Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar30,WVar24);
									pWVar15 = pWStack_a8;
									if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__ProbeGun_29_1(&pWVar15.__8__2,&pWVar15.__8__1);
									if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									UnityEngine_Physics.SyncTransforms();
									if (pWStack_a8._att_5__12 == null)
									{
										ThrowNullReferenceException();
									}
									pUVar70 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,bVar17);
									pSVar36 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar70,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__);
									uVar58 = (uint)pSVar36.Length;
									if ((int)uVar58 < 1) {
										fVar95 = 1.0;
									}
									else {
										uVar84 = 0;
										fVar95 = 1.0;
										do {
											pUVar74 = pSVar36[(int)uVar84];
											pSVar55 = UnityEngine_Object.get_name(pUVar74);
											bVar21 = System_String.op_Inequality(pSVar55,"Body");
											if (!bVar21) {
												pUVar33 =  UnityEngine_MeshFilter.get_sharedMesh(pUVar74);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar21 = UnityEngine_Object.op_Equality(pUVar33,null);
												if (!bVar21) {
													__this_01 = UnityEngine_MeshFilter.get_sharedMesh(pUVar74);
													pUVar46 = UnityEngine_Mesh.get_vertices(__this_01);
													if ((0.0005 < fVar95) && (0 < (int)pUVar46.Length)) {
														uVar58 = 0;
														fVar96 = fVar95;
														do {
															pUVar28 = UnityEngine_Component.get_transform(pUVar74);
															UVar100 = UnityEngine_Transform.TransformPoint(pUVar28,pUVar46[(int)uVar58].x, pUVar46[(int)uVar58].y, pUVar46[(int)uVar58].z);
															fVar97 = 0.0005;
															do {
																uVar1 = (pWStack_a8.__8__2).probe;
																if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																bVar21 = UnityEngine_Physics.CheckSphere(UVar100,fVar97,1 << (ulong)(uVar1 & 0x1f),2);
																fVar95 = fVar97;
															} while (((!bVar21) && (fVar97 = fVar97 + 0.0005, fVar95 = fVar96, fVar97 <= 0.004)) && (fVar97 < fVar96));
														} while ((0.0005 < fVar95) && (uVar58 = uVar58 + 2, fVar96 = fVar95, (int)uVar58 < (int)pUVar46.Length));
													}
												}
											}
											uVar58 = (uint)pSVar36.Length;
											uVar84 = uVar84 + 1;
										} while ((int)uVar84 < (int)uVar58);
									}
									if (fVar95 <= 0.0015) {
										iStack_274 = iStack_274 + 1;
									}
									else {
										auStack_230[0] = bVar16;
										pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo, auStack_230);
										pSVar55 = " {0}:{1}mm";
										pSVar47 = ">4";
										if (fVar95 < 1.0) {
											fStack_15c = fVar95 * 1000.0;
											pSVar47 = System_Single.ToString(fStack_15c,&fStack_15c, "0.0");
										}
										in_x3 = 0x0;
										pSVar55 = System_String.Format(pSVar55,pIVar43,pSVar47);
										pSStack_280 = System_String.Concat(pSStack_280,pSVar55);
									}
									pSVar44 = (pWStack_a8.__8__1).made;
									System_Collections_Generic_List<object>.GetEnumerator(auStack_230, pSVar44,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
									uStack_268 = CONCAT44(uStack_268._4_4_,(int)uStack_268 + 1);
									SStack_180._index = auStack_230._8_4_;
									SStack_180._version = auStack_230._12_4_;
									SStack_180._list = auStack_230._0_8_;
									SStack_180._current = UStack_220;
									while (bVar21 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar43 = SStack_180._current, bVar21) {
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Object.DestroyImmediate(pIVar43);
									}
									System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
									pSVar44 = (pWStack_a8.__8__1).made;
									iVar25 = pSVar44._size;
									pSVar44._size = 0;
									pSVar44._version = pSVar44._version + 1;
									if (0 < iVar25) {
										in_x3 = 0x0;
										System_Array.Clear(pSVar44._items,0,iVar25);
									}
								}
								uVar58 = (uint)pWVar45.Length;
								uVar60 = (ulong)uVar58;
								uVar78 = uVar78 + 1;
							} while ((long)uVar78 < (long)(int)uVar58);
						}
						uVar90 = uStack_268;
						iVar25 = uStack_268._4_4_ + 1;
						uStack_268 = CONCAT44(iVar25,(int)uStack_268);
					} while (iVar25 != 5);
					pSVar36 = func_0x02600adc(object___TypeInfo,4);
					pSVar55 = pWStack_a8._spec_5__13.display;
					pSVar36[0] = pSVar55;
					func_0x026009b8(pSVar36.m_Items,pSVar55);
					auStack_230._0_4_ = iStack_274;
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_230);
					pSVar36[1] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 1,pIVar43);
					auStack_248[0] = (byte)uVar90;
					auStack_248[1] = (undefined1)((ulong)uVar90 >> 8);
					auStack_248._2_2_ = (undefined2)((ulong)uVar90 >> 0x10);
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_248);
					pSVar36[2] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
					pSVar55 = "{0,-10} seated: {1}/{2} attachments touch the gun (<= 1.5 mm, nothing floating){3}";
					pSVar47 = "";
					if (0 < pSStack_280._stringLength) {
						pSVar47 = System_String.Concat(" BAD:",pSStack_280);
					}
					pSVar36[3] = pSVar47;
					func_0x026009b8(pSVar36.m_Items + 3,pSVar47);
					pSVar55 = System_String.Format(pSVar55,pSVar36);
					Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,iStack_274 == (int)uStack_268,pSVar55,in_x3);
					iVar25 = System_Array.IndexOf<ByteEnum>(pWStack_a8._spec_5__13.grips,0x11, Method_System_Array_IndexOf<AttachmentId>__);
					if (-1 < iVar25) {
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
						WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,2,0x11);
						Wardraft_Weapons_Attachments_GunAttachments.Apply(pWStack_a8._att_5__12,WVar24);
						Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWStack_a8._catt_5__15,WVar24.code);
						pUVar70 = pWStack_a8._holo_5__17;
						pWVar54 = pWStack_a8._spec_5__13;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar70,pWVar54,WVar24);
						in_x3 = 0x11;
						pUVar74 =  Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(pWStack_a8._go_5__10,pWStack_a8._holo_5__17,2,0x11, 0x0);
						pUVar70 = (pWStack_a8.__8__1).go;
						pUVar33 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar33,null);
						if (bVar21) {
							pUVar82 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,2);
							pUVar28 = UnityEngine_GameObject.get_transform(pUVar82);
						}
						else {
							pUVar28 = 0x0;
						}
						Wardraft_Dev_GripGapCheck.MeasureMounted(auStack_230,pUVar70,pUVar28);
						UVar11 = UStack_220;
						uVar85 = auStack_230._0_4_;
						uVar7 = auStack_230._8_4_;
						uVar8 = auStack_230._12_4_;
						pUVar70 = pWStack_a8._copy_5__14;
						pUVar33 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._catt_5__15,2);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar33,null);
						if (bVar21) {
							pUVar82 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._catt_5__15,2);
							pUVar28 = UnityEngine_GameObject.get_transform(pUVar82);
						}
						else {
							pUVar28 = 0x0;
						}
						Wardraft_Dev_GripGapCheck.MeasureMounted(auStack_230,pUVar70,pUVar28);
						uVar5 = auStack_230._0_4_;
						uVar9 = auStack_230._12_4_;
						pUVar70 = pWStack_a8._holo_5__17;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
						if (bVar21) {
							pUVar28 = UnityEngine_GameObject.get_transform(pUVar74);
						}
						else {
							pUVar28 = 0x0;
						}
						Wardraft_Dev_GripGapCheck.MeasureMounted(auStack_230,pUVar70,pUVar28);
						uVar6 = auStack_230._0_4_;
						uVar10 = auStack_230._12_4_;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
						if (bVar21) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar74);
						}
						if ((int)uVar7 < 0x15) {
		code_r0x028b7000:
							bVar21 = false;
						}
						else if ((float)uVar85 <= 0.0003) {
							if (0.0003 < (float)uVar5) goto code_r0x028b7000;
							if ((float)uVar6 <= 0.0003) {
								if ((float)uVar8 != 0.0 || (float)uVar9 != 0.0) goto code_r0x028b7020;
								bVar21 = (float)uVar10 == 0.0;
							}
							else {
								bVar21 = false;
							}
						}
						else {
		code_r0x028b7020:
							bVar21 = false;
						}
						pSVar36 = func_0x02600adc(object___TypeInfo,4);
						pSVar55 = pWStack_a8._spec_5__13.display;
						pSVar36[0] = pSVar55;
						func_0x026009b8(pSVar36.m_Items,pSVar55);
						*(pSVar36.m_Items + 1) = UVar11;
						func_0x026009b8((pSVar36.m_Items + 1),UVar11);
						auStack_230._0_4_ = (float)uVar5 * 1000.0;
						pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
						pSVar36[2] = pIVar43;
						func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
						fVar95 = (float)uVar6 * 1000.0;
						auStack_248[0] = SUB41(fVar95,0);
						auStack_248[1] = (undefined1)((uint)fVar95 >> 8);
						auStack_248._2_2_ = (undefined2)((uint)fVar95 >> 0x10);
						pIVar43 = func_0x02600b74(float_TypeInfo,auStack_248);
						pSVar36[3] = pIVar43;
						func_0x026009b8(pSVar36.m_Items + 3,pIVar43);
						pSVar55 = System_String.Format("{0,-10} vertical grip VISIBLE gap 0: held {1} | remote {2:F2} mm | hologram {3:F2} mm",pSVar36);
						Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,in_x3);
						pWVar30 = pWStack_a8._att_5__12;
						if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar30,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare). code);
						Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWStack_a8._catt_5__15,0);
					}
					iStack_29c = 0;
					iVar25 = 0;
					pSStack_2a8 = "";
					uVar58 = 0;
					do {
						uVar84 = uVar58 + 1;
						uVar1 = uVar84;
						if (uVar58 < 4) {
							do {
								bVar16 = (byte)uVar58;
								pWVar45 = Wardraft_Weapons_Attachments_GunSpec.Options(pWStack_a8._spec_5__13,bVar16);
								if (0 < (int)pWVar45.Length) {
									uVar78 = 0;
									uVar60 = pWVar45.Length & 0xffffffff;
									do {
										bVar17 = pWVar45[uVar78];
										bVar19 = (byte)uVar1;
										pWVar53 = Wardraft_Weapons_Attachments_GunSpec.Options(pWStack_a8._spec_5__13,bVar19);
										if (0 < (int)pWVar53.Length) {
											uVar60 = 0;
											uVar65 = pWVar53.Length & 0xffffffff;
											do {
												id = pWVar53[uVar60];
												if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2). cctor_finished == 0) {
													func_0x02600b6c();
												}
												bVar21 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(bVar17);
												if (bVar21) {
													if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2). cctor_finished == 0) {
														func_0x02600b6c();
													}
													bVar21 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(id);
													if (bVar21) {
														pWVar30 = pWStack_a8._att_5__12;
														if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare). code;
														aWStack_d8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,bVar16,bVar17);
														in_x3 = 0x0;
														WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,bVar19,id);
														Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar30,WVar24);
														pUVar70 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,bVar16);
														iVar26 = (pWStack_a8.__8__2).probe;
														pSVar44 = (pWStack_a8.__8__1).made;
														if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														__this_03 = Wardraft_Dev_AttachmentSystemSelfTest.Hull(pUVar70,iVar26,pSVar44,in_x3);
														pUVar70 = Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,bVar19);
														__this_04 = Wardraft_Dev_AttachmentSystemSelfTest.Hull(pUVar70,(pWStack_a8.__8__2).probe, (pWStack_a8.__8__1).made,in_x3);
														if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														UnityEngine_Physics.SyncTransforms();
														System_Collections_Generic_List<object>.GetEnumerator(auStack_230, __this_03,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
														SStack_1a0._index = auStack_230._8_4_;
														SStack_1a0._version = auStack_230._12_4_;
														SStack_1a0._list = auStack_230._0_8_;
														SStack_1a0._current = UStack_220;
														fStack_288 = 0.0;
														do {
															bVar21 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__);
															pIVar43 = SStack_1a0._current;
															if (!bVar21) {
																iVar26 = 0xac;
																break;
															}
															System_Collections_Generic_List<object>.GetEnumerator( auStack_230, __this_04,  Method_System_Collections_Generic_List<Collider>_GetEnumerator__);
															SStack_1c0._index = auStack_230._8_4_;
															SStack_1c0._version = auStack_230._12_4_;
															SStack_1c0._list = auStack_230._0_8_;
															SStack_1c0._current = UStack_220;
															fStack_284 = fStack_288;
															while (bVar21 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_1c0, 

																										Method_System_Collections_Generic_List_Enumerator<Collider>_MoveNext__), pIVar38 = SStack_1c0._current, bVar21) {
																pUVar28 = UnityEngine_Component.get_transform(pIVar43);
																UVar100 = UnityEngine_Transform.get_position(pUVar28);
																pUVar28 = UnityEngine_Component.get_transform(pIVar43);
																UVar102 = UnityEngine_Transform.get_rotation(pUVar28);
																pUVar28 = UnityEngine_Component.get_transform(pIVar38);
																UVar101 = UnityEngine_Transform.get_position(pUVar28);
																pUVar28 = UnityEngine_Component.get_transform(pIVar38);
																UVar103 = UnityEngine_Transform.get_rotation(pUVar28);
																if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c();
																}
																in_x3 = &fStack_1c4;
																bVar21 = UnityEngine_Physics.ComputePenetration(pIVar43,UVar100,UVar102, pIVar38,UVar101,UVar103, &UStack_158,(float *)in_x3);
																iVar26 = 0;
																if (!bVar21) {
																	iVar26 = 0xaa;
																}
																if (iVar26 != 0xaa) {
																	if (iVar26 != 0) goto code_r0x028b75ec;
																	if (fStack_284 <= fStack_1c4) {
																		fStack_284 = fStack_1c4;
																	}
																}
															}
															iVar26 = 0xa8;
		code_r0x028b75ec:
															fStack_288 = fStack_284;
															System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_1c0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
														} while ((iVar26 == 0xa8) || (iVar26 == 0));
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_1a0,  Method_System_Collections_Generic_List_Enumerator<Collider>_Dispose__);
														if ((iVar26 != 0xac) && (iVar26 != 0)) goto LAB_028b8ee8;
														if (fStack_288 <= 0.0005) {
															iStack_29c = iStack_29c + 1;
														}
														else {
															auStack_248[0] = bVar17;
															pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,auStack_248);
															uStack_1e0 = (float)CONCAT31(uStack_1e0._1_3_,id);
															pIVar38 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,&uStack_1e0);
															auStack_230._0_4_ = fStack_288 * 1000.0;
															in_x3 = func_0x02600b74(float_TypeInfo,auStack_230);
															pSVar55 = System_String.Format(" {0}+{1}:{2:F1}mm",pIVar43,pIVar38,in_x3);
															pSStack_2a8 = System_String.Concat(pSStack_2a8,pSVar55);
														}
														pSVar44 = (pWStack_a8.__8__1).made;
														System_Collections_Generic_List<object>.GetEnumerator(auStack_230, pSVar44,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
														iVar25 = iVar25 + 1;
														SStack_180._index = auStack_230._8_4_;
														SStack_180._version = auStack_230._12_4_;
														SStack_180._list = auStack_230._0_8_;
														SStack_180._current = UStack_220;
														while (bVar21 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_180, 

																										Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar43 = SStack_180._current, bVar21) {
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															UnityEngine_Object.DestroyImmediate(pIVar43);
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_180,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
														pSVar44 = (pWStack_a8.__8__1).made;
														iVar26 = pSVar44._size;
														pSVar44._size = 0;
														pSVar44._version = pSVar44._version + 1;
														if (0 < iVar26) {
															in_x3 = 0x0;
															System_Array.Clear(pSVar44._items,0,iVar26);
														}
													}
												}
												uVar3 = (uint)pWVar53.Length;
												uVar65 = (ulong)uVar3;
												uVar60 = uVar60 + 1;
											} while ((long)uVar60 < (long)(int)uVar3);
										}
										uVar3 = (uint)pWVar45.Length;
										uVar60 = (ulong)uVar3;
										uVar78 = uVar78 + 1;
									} while ((long)uVar78 < (long)(int)uVar3);
								}
								uVar1 = uVar1 + 1;
							} while (uVar1 != 5);
						}
						uVar58 = uVar84;
					} while (uVar84 != 5);
					pSVar36 = func_0x02600adc(object___TypeInfo,4);
					pSVar55 = pWStack_a8._spec_5__13.display;
					pSVar36[0] = pSVar55;
					func_0x026009b8(pSVar36.m_Items,pSVar55);
					auStack_230._0_4_ = iStack_29c;
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_230);
					pSVar36[1] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 1,pIVar43);
					auStack_248[0] = (byte)iVar25;
					auStack_248[1] = (undefined1)((uint)iVar25 >> 8);
					auStack_248._2_2_ = (undefined2)((uint)iVar25 >> 0x10);
					pIVar43 = func_0x02600b74(int_TypeInfo,auStack_248);
					pSVar36[2] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
					pSVar55 = "{0,-10} no clipping: {1}/{2} attachment pairs apart (convex hulls overlap <= 0.5 mm){3}";
					pSVar47 = "";
					if (0 < pSStack_2a8._stringLength) {
						pSVar47 = System_String.Concat(" BAD:",pSStack_2a8);
					}
					pSVar36[3] = pSVar47;
					func_0x026009b8(pSVar36.m_Items + 3,pSVar47);
					pSVar55 = System_String.Format(pSVar55,pSVar36);
					Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,iStack_29c == iVar25,pSVar55,in_x3);
					pWVar30 = pWStack_a8._att_5__12;
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Weapons_Attachments_GunAttachments.Apply(pWVar30,(Wardraft_Weapons_Attachments_Loadout_o) (Wardraft_Weapons_Attachments_Loadout.Bare).code);
					pUVar74 = (pWStack_a8.__8__1).go;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar74);
					UnityEngine_Object.Destroy(pWStack_a8._copy_5__14);
					UnityEngine_Object.Destroy(pWStack_a8._holoRoot_5__16);
					pWStack_a8.__2__current = 0x0;
					func_0x026009b8(&pWStack_a8.__2__current,0);
					iVar25 = 6;
					goto code_r0x028b9f58;
				}
				aWStack_148[0].code = (pWStack_a8.__7__wrap19)._current.code;
				Wardraft_Weapons_Attachments_GunAttachments.Apply(pWStack_a8._att_5__12,aWStack_148[0]);
				Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWStack_a8._catt_5__15,aWStack_148[0].code);
				WVar24.code = aWStack_148[0].code;
				pUVar70 = pWStack_a8._holo_5__17;
				pWVar54 = pWStack_a8._spec_5__13;
				if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				in_x3 = 0x0;
				Wardraft_Weapons_Attachments_AttachmentVisuals.SetStripped(pUVar70,pWVar54,WVar24);
				lVar32 = func_0x02600adc(UnityEngine_GameObject___TypeInfo,5);
				uVar78 = 0;
				puVar50 = (undefined8 *)(lVar32 + 0x20);
				do {
					if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar16 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_148,(byte)uVar78);
					pIVar43 = (ulong)bVar16;
					if (bVar16 != 0) {
						pUVar70 = pWStack_a8._go_5__10;
						pUVar82 = pWStack_a8._holo_5__17;
						if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pUVar70 = Wardraft_Weapons_Attachments_AttachmentVisuals.AttachOne(pUVar70,pUVar82,(byte)uVar78,bVar16,null);
						*puVar50 = pUVar70;
						func_0x026009b8(puVar50);
						in_x3 = pIVar43;
					}
					uVar78 = uVar78 + 1;
					puVar50 = puVar50 + 1;
				} while (uVar78 != 5);
				uVar78 = 0;
		code_r0x028b37bc:
				if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar16 = (byte)uVar78;
				bVar17 = Wardraft_Weapons_Attachments_Loadout.Get(aWStack_148,bVar16);
				pUVar74 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._att_5__12,bVar16);
				pUVar33 =  Wardraft_Weapons_Attachments_GunAttachments.Instance(pWStack_a8._catt_5__15,bVar16);
				x = *(UnityEngine_Object_o **)(lVar32 + uVar78 * 8 + 0x20);
				if (bVar17 == 0) {
		code_r0x028b3d24:
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
					if (!bVar21) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar33,null);
						if (!bVar21) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar21 = UnityEngine_Object.op_Inequality(x,null);
							if (!bVar21) {
								pSVar55 = 0x0;
								goto code_r0x028b3e04;
							}
						}
					}
					auStack_230[0] = bVar16;
					pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,auStack_230);
					pSVar55 = System_String.Format("{0}: a model with no attachment / for a model-less one",pIVar43);
		code_r0x028b3e04:
					if ((3 < uVar78) || (uVar78 = uVar78 + 1, pSVar55 != null)) goto joined_r0x028b4380;
					goto code_r0x028b37bc;
				}
				if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = Wardraft_Weapons_Attachments_AttachmentCatalog.HasModel(bVar17);
				if (!bVar21) goto code_r0x028b3d24;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pUVar74,null);
				if (bVar21) {
		code_r0x028b3e1c:
					pSVar36 = func_0x02600adc(object___TypeInfo,5);
					auStack_230[0] = bVar16;
					pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,auStack_230);
					pSVar36[0] = pIVar43;
					func_0x026009b8(pSVar36.m_Items,pIVar43);
					auStack_248[0] = bVar17;
					pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,auStack_248);
					pSVar36[1] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 1,pIVar43);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
					uStack_1e0 = (float)CONCAT31(uStack_1e0._1_3_,bVar21);
					pIVar43 = func_0x02600b74(bool_TypeInfo,&uStack_1e0);
					pSVar36[2] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
					bVar21 = UnityEngine_Object.op_Inequality(pUVar33,null);
					auStack_250[0] = CONCAT11(auStack_250[0]._1_1_,bVar21);
					pIVar43 = func_0x02600b74(bool_TypeInfo,auStack_250);
					pSVar36[3] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 3,pIVar43);
					auStack_24c[0] = UnityEngine_Object.op_Inequality(x,null);
					pIVar43 = func_0x02600b74(bool_TypeInfo,auStack_24c);
					pSVar36[4] = pIVar43;
					func_0x026009b8(pSVar36.m_Items + 4,pIVar43);
					pSVar55 = System_String.Format("{0} {1}: missing (held {2}, remote {3}, hologram {4})",pSVar36);
					goto joined_r0x028b4380;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pUVar33,null);
				if (bVar21) goto code_r0x028b3e1c;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(x,null);
				if (bVar21) goto code_r0x028b3e1c;
				in_x3 = 0x0;
				pWVar34 = Wardraft_Weapons_Attachments_GunAttachments.MountFor(pWStack_a8._att_5__12,bVar16,bVar17);
				pUVar28 = UnityEngine_GameObject.get_transform(pUVar74);
				UVar100 = UnityEngine_Transform.get_position(pUVar28);
				UVar101 = UnityEngine_Transform.get_position(pWVar34.point);
				UStack_158.x = UVar100.x - UVar101.x;
				UStack_158.y = UVar100.y - UVar101.y;
				UStack_158.z = UVar100.z - UVar101.z;
				fVar97 = UStack_158.z;
				fVar96 = UStack_158.y;
				fVar95 = UStack_158.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (0.0001 < SQRT(fVar95 * fVar95 + fVar96 * fVar96 + fVar97 * fVar97)) {
		code_r0x028b42b0:
					auStack_230[0] = bVar16;
					pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,auStack_230);
					auStack_248[0] = bVar17;
					pIVar38 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,auStack_248);
					in_x3 = 0x0;
					pSVar55 = System_String.Format("{0} {1}: off its mount",pIVar43,pIVar38);
					goto joined_r0x028b4380;
				}
				pUVar28 = UnityEngine_GameObject.get_transform(pUVar74);
				UVar102 = UnityEngine_Transform.get_rotation(pUVar28);
				UVar103 = UnityEngine_Transform.get_rotation(pWVar34.point);
				fVar95 = (float)NEON_fminnm(ABS(UVar102.w * UVar103.w + UVar102.z * UVar103.z + UVar102.x * UVar103.x + UVar102.y * UVar103.y),0x3f800000);
				if ((fVar95 <= 0.999999) && (fVar95 = (float)func_0x05699b20(), 0.05 < (fVar95 + fVar95) * 57.29578)) goto code_r0x028b42b0;
				pUVar70 = (pWStack_a8.__8__1).go;
				pUVar28 = UnityEngine_GameObject.get_transform(pUVar70);
				pUVar35 = UnityEngine_GameObject.get_transform(pUVar74);
				UVar100 = UnityEngine_Transform.get_position(pUVar35);
				UVar100 = UnityEngine_Transform.InverseTransformPoint(pUVar28,UVar100);
				fVar97 = UVar100.z;
				fVar96 = UVar100.y;
				fVar95 = UVar100.x;
				pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._copy_5__14);
				pUVar35 = UnityEngine_GameObject.get_transform(pUVar33);
				UVar100 = UnityEngine_Transform.get_position(pUVar35);
				UVar100 = UnityEngine_Transform.InverseTransformPoint(pUVar28,UVar100);
				pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._holo_5__17);
				pUVar35 = UnityEngine_GameObject.get_transform(x);
				UVar101 = UnityEngine_Transform.get_position(pUVar35);
				UVar101 = UnityEngine_Transform.InverseTransformPoint(pUVar28,UVar101);
				fVar99 = fVar95 - UVar100.x;
				fVar91 = fVar96 - UVar100.y;
				fVar98 = fVar97 - UVar100.z;
				UStack_158.z = fVar98;
				UStack_158.x = fVar99;
				UStack_158.y = fVar91;
				fVar14 = UStack_158.z;
				fVar13 = UStack_158.y;
				fVar12 = UStack_158.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (SQRT(fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14) <= 0.0001) {
					UStack_158.x = fVar95 - UVar101.x;
					UStack_158.y = fVar96 - UVar101.y;
					UStack_158.z = fVar97 - UVar101.z;
					fVar14 = UStack_158.z;
					fVar13 = UStack_158.y;
					fVar12 = UStack_158.x;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (0.0001 < SQRT(fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14)) goto code_r0x028b4040;
					pUVar70 = (pWStack_a8.__8__1).go;
					pSVar36 = UnityEngine_GameObject.GetComponentsInChildren<object>(pUVar70,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__);
					uVar58 = (uint)pSVar36.Length;
					if ((int)uVar58 < 1) {
						iVar25 = 0;
					}
					else {
						iVar25 = 0;
						uVar84 = 0;
						do {
							pUVar33 = pSVar36[(int)uVar84];
							pSVar55 = UnityEngine_Object.get_name(pUVar33);
							pSVar47 = UnityEngine_Object.get_name(pUVar74);
							bVar21 = System_String.op_Equality(pSVar55,pSVar47);
							if (bVar21) {
								pUVar33 =  UnityEngine_Component.GetComponent<object>(pUVar33,  Method_UnityEngine_Component_GetComponent<AttachmentInfo>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar21 = UnityEngine_Object.op_Inequality(pUVar33,null);
								iVar25 = iVar25 + (uint)bVar21;
							}
							uVar58 = (uint)pSVar36.Length;
							uVar84 = uVar84 + 1;
						} while ((int)uVar84 < (int)uVar58);
					}
					if (iVar25 != 1) {
						auStack_248[0] = bVar16;
						pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,auStack_248);
						uStack_1e0 = (float)CONCAT31(uStack_1e0._1_3_,bVar17);
						pIVar38 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,&uStack_1e0);
						auStack_230._0_4_ = iVar25;
						in_x3 = func_0x02600b74(int_TypeInfo,auStack_230);
						pSVar55 = System_String.Format("{0} {1}: {2} copies",pIVar43,pIVar38,in_x3);
						goto joined_r0x028b4380;
					}
					pSVar55 = 0x0;
					goto code_r0x028b3e04;
				}
		code_r0x028b4040:
				pSVar36 = func_0x02600adc(object___TypeInfo,4);
				uStack_1e0 = (float)CONCAT31(uStack_1e0._1_3_,bVar16);
				pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentSlot_TypeInfo,&uStack_1e0);
				pSVar36[0] = pIVar43;
				func_0x026009b8(pSVar36.m_Items,pIVar43);
				auStack_250[0] = CONCAT11(auStack_250[0]._1_1_,bVar17);
				pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,auStack_250);
				pSVar36[1] = pIVar43;
				func_0x026009b8(pSVar36.m_Items + 1,pIVar43);
				UStack_158.z = fVar98;
				UStack_158.x = fVar99;
				UStack_158.y = fVar91;
				fVar99 = UStack_158.z;
				fVar98 = UStack_158.y;
				fVar91 = UStack_158.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_230._0_4_ = SQRT(fVar91 * fVar91 + fVar98 * fVar98 + fVar99 * fVar99) * 1000.0;
				pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
				pSVar36[2] = pIVar43;
				func_0x026009b8(pSVar36.m_Items + 2,pIVar43);
				UStack_158.x = fVar95 - UVar101.x;
				UStack_158.y = fVar96 - UVar101.y;
				UStack_158.z = fVar97 - UVar101.z;
				fVar97 = UStack_158.z;
				fVar96 = UStack_158.y;
				fVar95 = UStack_158.x;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar95 = SQRT(fVar95 * fVar95 + fVar96 * fVar96 + fVar97 * fVar97) * 1000.0;
				auStack_248[0] = SUB41(fVar95,0);
				auStack_248[1] = (undefined1)((uint)fVar95 >> 8);
				auStack_248._2_2_ = (undefined2)((uint)fVar95 >> 0x10);
				pIVar43 = func_0x02600b74(float_TypeInfo,auStack_248);
				pSVar36[3] = pIVar43;
				func_0x026009b8(pSVar36.m_Items + 3,pIVar43);
				pSVar55 = System_String.Format("{0} {1}: held / remote / hologram poses differ ({2:F2} / {3:F2} mm)",pSVar36);
		joined_r0x028b4380:
				if (pSVar55 == null) {
					pWVar31 = pWStack_a8._gun_5__11;
					pWVar79 = pWVar31.data;
					pWVar39 = Wardraft_Weapons_Gun.get_BaseData(pWVar31);
					WVar24.code = aWStack_148[0].code;
					if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar39 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar39,WVar24);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = UnityEngine_Object.op_Inequality(pWVar79,pWVar39);
					WVar24.code = aWStack_148[0].code;
					if (("stats not applied (gun data != Derive)" == null) || (pSVar55 = "stats not applied (gun data != Derive)", !bVar21)) {
						pSVar55 = pWStack_a8._spec_5__13.dataName;
						if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_LoadoutStore.Set(pSVar55,WVar24);
						WVar24 = Wardraft_Weapons_Attachments_LoadoutStore.Get(pWStack_a8._spec_5__13.dataName);
						if (aWStack_148[0].code == WVar24.code) {
							pSVar55 = 0x0;
						}
						else {
							pSVar55 = pWStack_a8._spec_5__13.dataName;
							if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							WVar24 = Wardraft_Weapons_Attachments_LoadoutStore.Get(pSVar55);
							auStack_230._0_2_ = WVar24.code;
							pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
							pSVar55 = System_String.Format("save / load: {0}",pIVar43);
						}
					}
				}
				if (0 < (int)*(ulong *)(lVar32 + 0x18)) {
					uVar78 = 0;
					uVar60 = *(ulong *)(lVar32 + 0x18) & 0xffffffff;
					do {
						pUVar74 = ((undefined8 *)(lVar32 + 0x20))[uVar78];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
						if (bVar21) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.DestroyImmediate(pUVar74);
						}
						uVar60 = (ulong)*(uint *)(lVar32 + 0x18);
						uVar78 = uVar78 + 1;
					} while ((long)uVar78 < (long)(int)*(uint *)(lVar32 + 0x18));
				}
				if (pSVar55 == null) {
					pWStack_a8.__7__wrap7 = pWStack_a8.__7__wrap7 + 1;
				}
				else if (pWStack_a8._key_5__9 == null) {
					auStack_230._0_2_ = aWStack_148[0].code;
					pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_230);
					in_x3 = 0x0;
					pSVar55 = System_String.Format("{0}: {1}",pIVar43,pSVar55);
					pWStack_a8._key_5__9 = pSVar55;
					func_0x026009b8();
				}
				uVar58 = pWStack_a8._budget_5__19 + 1;
				pWStack_a8._budget_5__19 = uVar58;
			} while ((uVar58 & 7) != 0);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 5;
			break;
		case 6:
			pWStack_a8._go_5__10 = 0x0;
			pWStack_a8.__1__state = -1;
			(pWStack_a8.__8__1).go = 0x0;
			(pWStack_a8.__8__1).made = 0x0;
			func_0x026009b8(&pWStack_a8._go_5__10,0);
			pWStack_a8._spec_5__13 = 0x0;
			func_0x026009b8(&pWStack_a8._spec_5__13,0);
			pWStack_a8._copy_5__14 = 0x0;
			func_0x026009b8(&pWStack_a8._copy_5__14,0);
			pWStack_a8._att_5__12 = 0x0;
			func_0x026009b8(&pWStack_a8._att_5__12,0);
			pWStack_a8._catt_5__15 = 0x0;
			func_0x026009b8(&pWStack_a8._catt_5__15,0);
			pWStack_a8._holoRoot_5__16 = 0x0;
			func_0x026009b8(&pWStack_a8._holoRoot_5__16,0);
			pWStack_a8._holo_5__17 = 0x0;
			func_0x026009b8(&pWStack_a8._holo_5__17,0);
			pWStack_a8._gun_5__11 = 0x0;
			func_0x026009b8(&pWStack_a8._gun_5__11,0);
			pWStack_a8._combos_5__18 = 0x0;
			func_0x026009b8(&pWStack_a8._combos_5__18,0);
			pWStack_a8._key_5__9 = 0x0;
			func_0x026009b8(&pWStack_a8._key_5__9,0);
			uVar58 = pWStack_a8._bareOk_5__6 + 1;
			pWStack_a8._bareOk_5__6 = uVar58;
			goto code_r0x028b9a34;
		case 7:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holoRoot_5__16 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar31 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._holoRoot_5__16, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pWStack_a8._gun_5__11 = pWVar31;
			func_0x026009b8();
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._holoRoot_5__16,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_a8._catt_5__15 = pWVar30;
			func_0x026009b8();
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0x3f80;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			pWVar61 = pWStack_a8._hand_5__3;
			pWVar29 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._holoRoot_5__16,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar61,pWVar29);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 8;
			break;
		case 8:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._catt_5__15 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			uVar23 = (pWStack_a8._l_5__22).code;
			c = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			auStack_230._0_8_ = auStack_230._0_8_ & 0xffffffffffff0000;
			Wardraft_Weapons_Attachments_Loadout.ctor(auStack_230,c);
			auStack_248[0] = (byte)auStack_230._0_8_;
			auStack_248[1] = SUB81(auStack_230._0_8_,1);
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_248);
			pSVar55 = System_String.Format("grabbed = the saved loadout ({0})",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,uVar23 == uVar22,pSVar55,in_x3);
			pSVar42 = Wardraft_Dev_AttachmentSystemSelfTest.MeasureRecoil(__this_07,pWStack_a8._gun_5__11,pWStack_a8._baseData_5__21, in_x3);
			pWStack_a8.__2__current = pSVar42;
			func_0x026009b8();
			iVar25 = 9;
			break;
		case 9:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._gun_5__11 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar40 =  UnityEngine_Component.GetComponent<object>(pWStack_a8._gun_5__11, Method_UnityEngine_Component_GetComponent<GunAudio>__);
			Wardraft_Weapons_GunAudio.PlayShot(pWVar40,pWStack_a8._gun_5__11.data);
			pUVar70 = pWStack_a8._holoRoot_5__16;
			pMVar56 = extraout_x1_06;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_07;
			}
			pUVar74 =  Wardraft_Dev_AttachmentSystemSelfTest.FirstPlayingShot(pUVar70,pMVar56);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
			if (bVar21) {
				pWVar39 = pWStack_a8._gun_5__11.data;
				array_00 = pWVar39.shotSounds;
				pUVar41 = UnityEngine_AudioSource.get_clip(pUVar74);
				iVar25 = System_Array.IndexOf<object>(array_00,pUVar41, Method_System_Array_IndexOf<AudioClip>__);
				if (iVar25 < 0) goto code_r0x028b4be0;
				pUVar41 = UnityEngine_AudioSource.get_clip(pUVar74);
				pSVar55 = UnityEngine_Object.get_name(pUVar41);
				bVar21 = System_String.Contains(pSVar55,"Suppressed");
			}
			else {
		code_r0x028b4be0:
				bVar21 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar18 = UnityEngine_Object.op_Inequality(pUVar74,null);
			fVar95 = 1.0;
			if (bVar18) {
				__this_00 = FUN_054301dc(pUVar74,0,0);
				fVar95 = UnityEngine_AnimationCurve.Evaluate(__this_00,1.0);
			}
			bVar18 = false;
			if (bVar21 != false) {
				iVar25 = UnityEngine_AudioSource.get_rolloffMode(pUVar74);
				if (iVar25 == 2) {
					fVar96 = UnityEngine_AudioSource.get_maxDistance(pUVar74);
					if (20.0 < fVar96) {
						bVar18 = false;
					}
					else {
						bVar18 = fVar95 < 0.001;
					}
				}
				else {
					bVar18 = false;
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
			pSVar55 = "suppressed: own clip '{0}', silent at {1:F0} m";
			pSVar47 = "-";
			if (bVar21) {
				pUVar41 = UnityEngine_AudioSource.get_clip(pUVar74);
				pSVar47 = UnityEngine_Object.get_name(pUVar41);
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
			auStack_230._0_4_ = 0.0;
			if (bVar21) {
				auStack_230._0_4_ = UnityEngine_AudioSource.get_maxDistance(pUVar74);
			}
			pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
			pMVar56 = 0x0;
			pSVar55 = System_String.Format(pSVar55,pSVar47,pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar18,pSVar55,pMVar56);
			pUVar70 = pWStack_a8._holo_5__17;
			pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._holoRoot_5__16);
			UVar100 = UnityEngine_Transform.get_position(pUVar28);
			pMVar56 = extraout_x1_12;
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar97 = (pUVar59.rightVector).x;
			fVar96 = (pUVar59.rightVector).y;
			fVar95 = (pUVar59.rightVector).z;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_14;
			}
			at_00.x = UVar100.x + fVar97 + fVar97;
			at_00.y = UVar100.y + fVar96 + fVar96;
			at_00.z = UVar100.z + fVar95 + fVar95;
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,at_00,pMVar56);
			pWStack_a8._copy_5__14 = pUVar70;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 10;
			break;
		case 10:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._copy_5__14 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._copy_5__14,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWVar30,uVar22);
			pWVar40 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._copy_5__14,  Method_UnityEngine_GameObject_GetComponent<GunAudio>__);
			pIVar43 = UnityEngine_GameObject.GetComponent<object>(pWStack_a8._copy_5__14, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			Wardraft_Weapons_GunAudio.PlayShot(pWVar40,pIVar43[2].klass);
			pUVar70 = pWStack_a8._copy_5__14;
			pMVar56 = extraout_x1_08;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_09;
			}
			pUVar74 =  Wardraft_Dev_AttachmentSystemSelfTest.FirstPlayingShot(pUVar70,pMVar56);
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWVar30);
			uVar23 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			if (uVar22 == uVar23) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Inequality(pUVar74,null);
				if (bVar21) {
					pUVar41 = UnityEngine_AudioSource.get_clip(pUVar74);
					pSVar55 = UnityEngine_Object.get_name(pUVar41);
					bVar21 = System_String.Contains(pSVar55,"Suppressed");
					if (!bVar21) goto code_r0x028b4c84;
					fVar95 = UnityEngine_AudioSource.get_maxDistance(pUVar74);
					bVar21 = fVar95 <= 20.0;
				}
				else {
					bVar21 = false;
				}
			}
			else {
		code_r0x028b4c84:
				bVar21 = false;
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar18 = UnityEngine_Object.op_Inequality(pUVar74,null);
			pSVar55 = "remote copy: same loadout, suppressed clip '";
			pSVar47 = "-";
			if (bVar18) {
				pUVar41 = UnityEngine_AudioSource.get_clip(pUVar74);
				pSVar47 = UnityEngine_Object.get_name(pUVar41);
			}
			pMVar56 = 0x0;
			pSVar55 = System_String.Concat(pSVar55,pSVar47,"'");
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pMVar56);
			pUVar74 = pWStack_a8._copy_5__14;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar74);
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			Wardraft_Interaction_HandGrabber.DropHeld(pWStack_a8._hand_5__3);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 0xb;
			break;
		case 0xb:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._catt_5__15 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			if (uVar22 == (pWStack_a8._l_5__22).code) {
				pWVar30 = pWStack_a8._catt_5__15;
				if (pWVar30._Dressed_k__BackingField == false) {
					bVar21 = false;
				}
				else {
					uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_NetCode(pWVar30);
					bVar21 = (bool)((byte)(uVar22 >> 0xe) & 1);
				}
			}
			else {
				bVar21 = false;
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_NetCode(pWStack_a8._catt_5__15);
			auStack_230._0_2_ = uVar22;
			pIVar43 = func_0x02600b74(ushort_TypeInfo,auStack_230);
			pSVar55 = System_String.Format("let go: the last holder's attachments stay (net code {0})",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,in_x3);
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,0,1);
			(pWStack_a8._other_5__23).code = WVar24.code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar24);
			pIVar43 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar43,1.5);
			pWStack_a8.__2__current = pIVar43;
			func_0x026009b8(&pWStack_a8.__2__current,pIVar43);
			iVar25 = 0xc;
			break;
		case 0xc:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._catt_5__15 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,(pWStack_a8._l_5__22).code == uVar22,"lying on the ground: still the last holder's attachments", in_x3);
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0x3f80;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			pWVar61 = pWStack_a8._hand_5__3;
			pWVar29 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._holoRoot_5__16,  Method_UnityEngine_GameObject_GetComponent<Grabbable>__);
			Wardraft_Interaction_HandGrabber.ForceGrab(pWVar61,pWVar29);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 0xd;
			break;
		case 0xd:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._catt_5__15 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			if ((pWStack_a8._other_5__23).code == uVar22) {
				pWVar39 = pWStack_a8._gun_5__11.data;
				pSVar55 = UnityEngine_Object.get_name(pWVar39);
				bVar21 = System_String.Contains(pSVar55,"@");
			}
			else {
				bVar21 = false;
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			uStack_1e0 = (float)((uint)uStack_1e0._2_2_ << 0x10);
			Wardraft_Weapons_Attachments_Loadout.ctor(&uStack_1e0,uVar22);
			auStack_250[0] = uStack_1e0._0_2_;
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_250);
			pWVar39 = pWStack_a8._gun_5__11.data;
			pSVar55 = UnityEngine_Object.get_name(pWVar39);
			pMVar56 = 0x0;
			pSVar55 = System_String.Format("picked up with another saved loadout: the GRABBER's own at once ({0}, data {1})",pIVar43,pSVar55);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pMVar56);
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WVar24 = Wardraft_Weapons_Attachments_LoadoutStore.Get("MartenC5Data");
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,(pWStack_a8._other_5__23).code == WVar24.code,"the picker's own saved loadout is untouched", pMVar56);
			Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWStack_a8._catt_5__15,(pWStack_a8._l_5__22).code | 0x4000);
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,(pWStack_a8._other_5__23).code == uVar22,"while held here a stale network state of the previous holder is ignored",pMVar56);
			pWVar61 = pWStack_a8._hand_5__3;
			(pWStack_a8._l_5__22).code = (pWStack_a8._other_5__23).code;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			auStack_248[0] = 0;
			auStack_248[1] = 0;
			auStack_248._2_2_ = 0;
			fStack_244 = 0.0;
			fStack_240 = 0.0;
			fStack_23c = 0.0;
			fStack_238 = 0.0;
			System_Nullable<HandGrabber_SimulatedInput>.ctor(auStack_230, auStack_248, Method_System_Nullable<HandGrabber_SimulatedInput>__ctor__);
			(pWVar61._Simulated_k__BackingField).value.stick = UStack_220;
			(pWVar61._Simulated_k__BackingField).value.trigger = (float)auStack_230._8_4_;
			(pWVar61._Simulated_k__BackingField).value.primary = (bool)auStack_230[0xc];
			(pWVar61._Simulated_k__BackingField).value.secondary = (bool)auStack_230[0xd];
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = auStack_230._14_2_;
			(pWVar61._Simulated_k__BackingField).hasValue = (bool)auStack_230[0];
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = auStack_230._1_3_;
			(pWVar61._Simulated_k__BackingField).value.grip = (float)auStack_230._4_4_;
			Wardraft_Interaction_HandGrabber.DropHeld(pWStack_a8._hand_5__3);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 0xe;
			break;
		case 0xe:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._holoRoot_5__16 == null) {
				ThrowNullReferenceException(0,method);
			}
			pUVar70 = pWStack_a8._holo_5__17;
			pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._holoRoot_5__16);
			UVar100 = UnityEngine_Transform.get_position(pUVar28);
			pMVar56 = extraout_x1_03;
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar97 = (pUVar59.rightVector).x;
			fVar96 = (pUVar59.rightVector).y;
			fVar95 = (pUVar59.rightVector).z;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_05;
			}
			UVar101.x = UVar100.x + fVar97 + fVar97;
			UVar101.y = UVar100.y + fVar96 + fVar96;
			UVar101.z = UVar100.z + fVar95 + fVar95;
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,UVar101,pMVar56);
			pWStack_a8._go_5__10 = pUVar70;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 0xf;
			break;
		case 0xf:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._go_5__10 == null) {
				ThrowNullReferenceException(0,method);
			}
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._go_5__10,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_NetCode(pWStack_a8._catt_5__15);
			Wardraft_Weapons_Attachments_GunAttachments.ApplyFromNetwork(pWVar30,uVar22);
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWVar30);
			if ((pWStack_a8._l_5__22).code == uVar22) {
				cVar57 = pWVar30._Dressed_k__BackingField;
			}
			else {
				cVar57 = '\0';
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWVar30);
			auStack_230._0_8_ = auStack_230._0_8_ & 0xffffffffffff0000;
			Wardraft_Weapons_Attachments_Loadout.ctor(auStack_230,uVar22);
			auStack_248[0] = (byte)auStack_230._0_8_;
			auStack_248[1] = SUB81(auStack_230._0_8_,1);
			pIVar43 =  func_0x02600b74(Wardraft_Weapons_Attachments_Loadout_TypeInfo,auStack_248);
			pSVar55 = System_String.Format("late joiner's copy: same attachments, dressed ({0})",pIVar43);
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,cVar57 != '\0',pSVar55,in_x3);
			pUVar74 = pWStack_a8._go_5__10;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar74);
			UnityEngine_GameObject.SetActive(pWStack_a8._holoRoot_5__16,false);
			UnityEngine_GameObject.SetActive(pWStack_a8._holoRoot_5__16,true);
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 0x10;
			break;
		case 0x10:
			pWStack_a8.__1__state = -1;
			if (pWStack_a8._catt_5__15 == null) {
				ThrowNullReferenceException(0,method);
			}
			uVar22 = Wardraft_Weapons_Attachments_GunAttachments.get_Code(pWStack_a8._catt_5__15);
			if (uVar22 == 0) {
				bVar16 = pWStack_a8._catt_5__15._Dressed_k__BackingField ^ 1;
			}
			else {
				bVar16 = 0;
			}
			Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar16 != 0,"despawned: the gun comes back fresh and bare",in_x3);
			pUVar74 = pWStack_a8._holoRoot_5__16;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar74);
			pWVar61 = pWStack_a8._hand_5__3;
			auStack_230._0_8_ = 0x0;
			auStack_230._8_4_ = 0.0;
			auStack_230[0xc] = false;
			auStack_230[0xd] = false;
			auStack_230._14_2_ = 0;
			UStack_220.x = 0.0;
			UStack_220.y = 0.0;
			(pWVar61._Simulated_k__BackingField).value.stick.x = 0.0;
			(pWVar61._Simulated_k__BackingField).value.stick.y = 0.0;
			(pWVar61._Simulated_k__BackingField).value.trigger = 0.0;
			(pWVar61._Simulated_k__BackingField).value.primary = false;
			(pWVar61._Simulated_k__BackingField).value.secondary = false;
			*(undefined2 *)&(pWVar61._Simulated_k__BackingField).value.field_0xa = 0;
			(pWVar61._Simulated_k__BackingField).hasValue = false;
			*(undefined3 *)&(pWVar61._Simulated_k__BackingField).field_0x1 = 0;
			(pWVar61._Simulated_k__BackingField).value.grip = 0.0;
			pWStack_a8._holo_5__17 = 0x0;
			func_0x026009b8(&pWStack_a8._holo_5__17,0);
			pWStack_a8._baseData_5__21 = 0x0;
			func_0x026009b8(&pWStack_a8._baseData_5__21,0);
			pWStack_a8._holoRoot_5__16 = 0x0;
			func_0x026009b8(&pWStack_a8._holoRoot_5__16,0);
			pWStack_a8._gun_5__11 = 0x0;
			func_0x026009b8(&pWStack_a8._gun_5__11,0);
			pWStack_a8._catt_5__15 = 0x0;
			func_0x026009b8(&pWStack_a8._catt_5__15,0);
			pWStack_a8._copy_5__14 = 0x0;
			func_0x026009b8(&pWStack_a8._copy_5__14,0);
			pWStack_a8._go_5__10 = 0x0;
			func_0x026009b8(&pWStack_a8._go_5__10,0);
			goto code_r0x028b9f98;
		}
		code_r0x028b9f58:
		pWStack_a8.__1__state = iVar25;
		bVar21 = true;
		LAB_028b9f60:
		lVar32 = lStack_1d8;
		if (lStack_1d8 == 0) {
			return bVar21;
		}
		func_0x022909ac(&ppWStack_1d0);
		FUN_025c48c0(lVar32);
		while( true ) {
			uVar78 = uVar78 - 1;
			piVar68 = piVar68 + 4;
			if (uVar78 == 0) break;
		code_r0x028b6638:
			if (*(System_IDisposable_c **)(piVar68 + -2) == System_IDisposable_TypeInfo) {
				puVar50 = (undefined8 *)(lVar32 + (long)*piVar68 * 0x10 + 0x138);
				goto code_r0x028b666c;
			}
		}
		code_r0x028b6650:
		puVar50 = (undefined8 *)func_0x025e35b8(plVar49,System_IDisposable_TypeInfo,0);
		code_r0x028b666c:
		(*(code *)*puVar50)(plVar49,puVar50[1]);
		code_r0x028b6678:
		auStack_248[0] = (byte)iVar25;
		auStack_248[1] = (undefined1)((uint)iVar25 >> 8);
		auStack_248._2_2_ = (undefined2)((uint)iVar25 >> 0x10);
		pIVar43 = func_0x02600b74(int_TypeInfo,auStack_248);
		pSVar55 = System_String.Format("{0} attachments (9 + v39 FIRE SWITCH), 5 slots, every attachment round-trips through its slot's bits",pIVar43);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,(bool)(bVar16 & iVar25 == 10),pSVar55,pMVar56);
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 =  Wardraft_Weapons_Attachments_AttachmentCatalog.Ordered;
		System_Collections_Generic_List<object>.GetEnumerator(auStack_230,__this_02, Method_System_Collections_Generic_List<GunSpec>_GetEnumerator__);
		bVar18 = true;
		SStack_f0._current = UStack_220;
		SStack_f0._index = auStack_230._8_4_;
		SStack_f0._version = auStack_230._12_4_;
		SStack_f0._list = auStack_230._0_8_;
		bVar21 = true;
		while (bVar20 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_MoveNext__), pIVar43 = SStack_f0._current, bVar20) {
			iVar25 = 0;
			do {
				pWVar45 = Wardraft_Weapons_Attachments_GunSpec.Options(pIVar43,(byte)iVar25);
				if (0 < (int)pWVar45.Length) {
					uVar78 = 0;
					uVar60 = pWVar45.Length & 0xffffffff;
					do {
						bVar16 = pWVar45[uVar78];
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Weapons_Attachments_AttachmentCatalog.Mods(auStack_230, pIVar43,bVar16);
						if (((pSStack_1f8 == null) || (CONCAT62(uStack_1fe,uStack_200) == 0)) || ((pSStack_1f8.Length == 0 || (*(long *)(CONCAT62(uStack_1fe,uStack_200) + 0x18) == 0)))) {
							pIVar80 = *(Il2CppObject **)((long)pIVar43 + 0x18);
							pSVar77 = __this_07.r;
							auStack_230[0] = bVar16;
							pIVar38 =  func_0x02600b74(Wardraft_Weapons_Attachments_AttachmentId_TypeInfo,auStack_230);
							pMVar56 = 0x0;
							pSVar55 = System_String.Format("     {0} {1}: no pro or no con",pIVar80,pIVar38);
							System_Text_StringBuilder.AppendLine(pSVar77,pSVar55);
							bVar21 = false;
						}
						if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar55 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(bVar16);
						lVar32 = func_0x02600adc(string___TypeInfo,4);
						*(System_String_o **)(lVar32 + 0x20) = "ACOG";
						func_0x026009b8();
						*(System_String_o **)(lVar32 + 0x28) = "EOTECH";
						func_0x026009b8();
						*(System_String_o **)(lVar32 + 0x30) = "AIMPOINT";
						func_0x026009b8();
						*(System_String_o **)(lVar32 + 0x38) = "RMR";
						func_0x026009b8();
						if (0 < (int)*(ulong *)(lVar32 + 0x18)) {
							uVar60 = 0;
							uVar65 = *(ulong *)(lVar32 + 0x18) & 0xffffffff;
							do {
								pSVar81 = *(System_String_o **)(lVar32 + 0x20 + uVar60 * 8);
								pSVar47 = System_String.ToUpperInvariant(pSVar55);
								bVar20 = System_String.Contains(pSVar47,pSVar81);
								uVar65 = (ulong)*(uint *)(lVar32 + 0x18);
								uVar60 = uVar60 + 1;
								bVar18 = (bool)(bVar18 & !bVar20);
							} while ((long)uVar60 < (long)(int)*(uint *)(lVar32 + 0x18));
						}
						uVar58 = (uint)pWVar45.Length;
						uVar60 = (ulong)uVar58;
						uVar78 = uVar78 + 1;
					} while ((long)uVar78 < (long)(int)uVar58);
				}
				iVar25 = iVar25 + 1;
			} while (iVar25 != 5);
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_f0,  Method_System_Collections_Generic_List_Enumerator<GunSpec>_Dispose__);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,"every option has a pro AND a con",pMVar56);
		if (bVar18) {
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(0xc);
			bVar21 = System_String.op_Equality(pSVar55,"1.5x");
			if (!bVar21) goto joined_r0x028b97cc;
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(10);
			bVar21 = System_String.op_Equality(pSVar55,"REFLEX");
			if (!bVar21) goto joined_r0x028b97cc;
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(1);
			bVar21 = System_String.op_Equality(pSVar55,"RED DOT");
			if (!bVar21) goto joined_r0x028b97cc;
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar55 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(2);
			bVar21 = System_String.op_Equality(pSVar55,"HOLO");
		}
		else {
		joined_r0x028b97cc:
			bVar21 = false;
		}
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,"in-game names REFLEX / RED DOT / HOLO / 1.5x (2026-11-19), no trademarks",pMVar56);
		pWVar72 = pWStack_a8._lib_5__2;
		iVar25 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar72,"MartenC5");
		pUVar70 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar72,iVar25);
		pIVar43 = UnityEngine_GameObject.GetComponent<object>(pUVar70, Method_UnityEngine_GameObject_GetComponent<Gun>__);
		b_00 = pIVar43[2].klass;
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
		}
		pWVar39 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_00,1,4,pMVar56);
		iVar25 = Wardraft_Combat_WeaponDamage.Compute(b_00,0,1,5.0);
		iVar26 = Wardraft_Combat_WeaponDamage.Compute(pWVar39,0,1,5.0);
		iVar27 = Wardraft_Combat_WeaponDamage.Compute(pWVar39,1,0,5.0);
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar93 = (double)((float)iVar25 * 0.95);
		dVar86 = (double)func_0x05699b50(dVar93,auStack_230);
		if (0.0 <= (float)iVar25 * 0.95) {
			if (dVar86 == 0.5) {
				dVar86 = 1.0;
				goto code_r0x028b90b8;
			}
			pSVar87 = (long)(dVar93 + 0.5);
		}
		else if (dVar86 == -0.5) {
			dVar86 = -1.0;
		code_r0x028b90b8:
			pSVar87 = auStack_230._0_8_;
			if (((long)(double)auStack_230._0_8_ & 1U) != 0) {
				pSVar87 = ((double)auStack_230._0_8_ + dVar86);
			}
		}
		else {
			pSVar87 = (long)(dVar93 + -0.5);
		}
		iVar2 = -0x80000000;
		if ((double)pSVar87 != INFINITY) {
			iVar2 = (int)(double)pSVar87;
		}
		if ((iVar26 == iVar2) && (99 < iVar27)) {
			if (14.0 < pWVar39.audibleRange) {
				if (21.0 <= pWVar39.audibleRange) {
					bVar21 = false;
				}
				else {
					pUVar41 = pWVar39.distantShot;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = UnityEngine_Object.op_Equality(pUVar41,null);
					if (!bVar21) goto code_r0x028b911c;
					bVar21 = (pWVar39.muzzleFlashSize).y < *(float *)((long)&b_00.vtable[2].method + 4);
				}
			}
			else {
				bVar21 = false;
			}
		}
		else {
		code_r0x028b911c:
			bVar21 = false;
		}
		auStack_230._0_4_ = pWVar39.audibleRange;
		pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
		auStack_248[0] = (byte)iVar25;
		auStack_248[1] = (undefined1)((uint)iVar25 >> 8);
		auStack_248._2_2_ = (undefined2)((uint)iVar25 >> 0x10);
		pIVar38 = func_0x02600b74(int_TypeInfo,auStack_248);
		uStack_1e0 = (float)iVar26;
		pIVar80 = func_0x02600b74(int_TypeInfo,&uStack_1e0);
		pSVar55 = System_String.Format("SUPPRESSOR: quiet (heard to {0:F0} m, no far boom), small flash, torso {1} -> {2} (-5%), head still a kill",pIVar43,pIVar38,pIVar80);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pIVar80);
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar39 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_00,1,0xd,pIVar80);
		fVar95 = pWVar39.recoilPitch / *(float *)&b_00.vtable[6].method;
		if ((0.001 <= ABS(fVar95 + -0.78)) || (*(float *)((long)&b_00.vtable[2].method + 4) <= (pWVar39.muzzleFlashSize).y)) {
			bVar21 = false;
		}
		else {
			bVar21 = ABS(pWVar39.recoilYawRandom - *(float *)&b_00.vtable[7].methodPtr) < 1e-05;
		}
		auStack_230._0_4_ = fVar95;
		pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
		pSVar55 = System_String.Format("FLASH HIDER: vertical kick x{0:F2}, smaller flash, sideways unchanged",pIVar43);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pIVar80);
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar39 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_00,1,0xe,pIVar80);
		fVar95 = pWVar39.recoilYawRandom / *(float *)&b_00.vtable[7].methodPtr;
		if (0.001 <= ABS(fVar95 + -0.6)) {
			bVar21 = false;
		}
		else if ((1e-05 <= ABS(pWVar39.recoilPitch - *(float *)&b_00.vtable[6].method)) || (pWVar39.shotMaxDistance <= *(float *)((long)&b_00.vtable[1].method + 4))) {
			bVar21 = false;
		}
		else {
			bVar21 = *(float *)((long)&b_00.vtable[2].method + 4) < (pWVar39.muzzleFlashSize).y;
		}
		auStack_230._0_4_ = fVar95;
		pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
		uVar85 = *(undefined4 *)((long)&b_00.vtable[1].method + 4);
		auStack_248[0] = (byte)uVar85;
		auStack_248[1] = (undefined1)((uint)uVar85 >> 8);
		auStack_248._2_2_ = (undefined2)((uint)uVar85 >> 0x10);
		pIVar38 = func_0x02600b74(float_TypeInfo,auStack_248);
		uStack_1e0 = pWVar39.shotMaxDistance;
		pIVar80 = func_0x02600b74(float_TypeInfo,&uStack_1e0);
		pSVar55 = System_String.Format("COMPENSATOR: horizontal kick x{0:F2}, vertical unchanged, louder ({1:F0} -> {2:F0} m), bigger flash",pIVar43,pIVar38,pIVar80);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pIVar80);
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar39 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_00,2,0x11,pIVar80);
		fVar95 = pWVar39.recoilPitch / *(float *)&b_00.vtable[6].method;
		if ((0.001 <= ABS(fVar95 + -0.82)) || (0.001 <= ABS(pWVar39.recoilYawRandom / *(float *)&b_00.vtable[7].methodPtr + -0.85))) {
			bVar21 = false;
		}
		else {
			bVar21 = 0.0 < pWVar39.aimInertia;
		}
		auStack_230._0_4_ = fVar95;
		pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
		fVar95 = pWVar39.recoilYawRandom / *(float *)&b_00.vtable[7].methodPtr;
		auStack_248[0] = SUB41(fVar95,0);
		auStack_248[1] = (undefined1)((uint)fVar95 >> 8);
		auStack_248._2_2_ = (undefined2)((uint)fVar95 >> 0x10);
		pIVar38 = func_0x02600b74(float_TypeInfo,auStack_248);
		pMVar56 = 0x0;
		pSVar55 = System_String.Format("VERTICAL GRIP: vertical x{0:F2}, sideways x{1:F2}, heavier",pIVar43,pIVar38);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pMVar56);
		pWVar72 = pWStack_a8._lib_5__2;
		iVar25 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar72,"Harrow12");
		pUVar70 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar72,iVar25);
		pIVar43 = UnityEngine_GameObject.GetComponent<object>(pUVar70, Method_UnityEngine_GameObject_GetComponent<Gun>__);
		b_01 = pIVar43[2].klass;
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
		}
		pWVar39 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_01,3,6,pMVar56);
		pWVar79 = Wardraft_Dev_AttachmentSystemSelfTest.<Test>g__D_29_0(b_00,3,6,pMVar56);
		fVar95 = *(float *)&(b_01._1).generic_class;
		if (fVar95 <= pWVar39.pelletSpread) {
		code_r0x028b9594:
			bVar21 = false;
		}
		else {
			if (1e-05 <= ABS(pWVar79.recoilPitch - *(float *)&b_00.vtable[6].method)) goto code_r0x028b9594;
			bVar21 = 0.0 < pWVar79.aimInertia;
		}
		auStack_230._0_4_ = fVar95;
		pIVar43 = func_0x02600b74(float_TypeInfo,auStack_230);
		fVar95 = pWVar39.pelletSpread;
		auStack_248[0] = SUB41(fVar95,0);
		auStack_248[1] = (undefined1)((uint)fVar95 >> 8);
		auStack_248._2_2_ = (undefined2)((uint)fVar95 >> 0x10);
		pIVar38 = func_0x02600b74(float_TypeInfo,auStack_248);
		pMVar56 = 0x0;
		pSVar55 = System_String.Format("LASER: shotgun pellets {0:F2} -> {1:F2} deg; nothing else but a little weight (no hip spread exists to cut)",pIVar43,pIVar38);
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,bVar21,pSVar55,pMVar56);
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		aWStack_d8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,0,0xc);
		aWStack_d8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,1,4);
		aWStack_d8[0] = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,2,0x11);
		pMVar56 = 0x0;
		WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,3,6);
		auStack_d0[0] = WVar24.code;
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar39 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(b_00,WVar24);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar21 = UnityEngine_Object.op_Inequality(pWVar39,b_00);
		cVar57 = '\0';
		if (bVar21) {
			pSVar55 = UnityEngine_Object.get_name(pWVar39);
			pSVar47 = UnityEngine_Object.get_name(b_00);
			pSVar81 = System_UInt16.ToString((ushort)auStack_d0);
			pMVar56 = 0x0;
			pSVar47 = System_String.Concat(pSVar47,"@",pSVar81);
			bVar21 = System_String.op_Equality(pSVar55,pSVar47);
			cVar57 = '\0';
			if (bVar21) {
				pWVar79 = Wardraft_Weapons_GunData.get_Root(pWVar39);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Equality(pWVar79,b_00);
				if (bVar21) {
					pSVar55 = UnityEngine_Object.get_name(pWVar39);
					pWVar79 = Wardraft_Combat_GunDataIndex.Find(pSVar55);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar21 = UnityEngine_Object.op_Equality(pWVar79,pWVar39);
					if (bVar21) {
						cVar57 = pWVar39.scopeStabilize;
					}
					else {
						cVar57 = '\0';
					}
				}
				else {
					cVar57 = '\0';
				}
			}
		}
		Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,cVar57 != '\0',"derived data <gun>@<code>; the victim resolves the hit name to the SAME copy; 2.5x = scope stabilizing",pMVar56);
		array = func_0x02600adc(ushort___TypeInfo,5);
		System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_CC328BF2ECB945261804B87D202281C6088FFE0E757C14ACF92DF16930832917);
		uVar58 = (uint)*(ulong *)(array + 0x18);
		*(ushort *)(array + 0x26) = auStack_d0[0];
		if (0 < (int)uVar58) {
			uVar78 = 0;
			uVar60 = *(ulong *)(array + 0x18) & 0xffffffff;
			do {
				uVar22 = *(ushort *)(array + uVar78 * 2 + 0x20);
				__this_05 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
				Wardraft_Network_Items_NetWriter.ctor(__this_05);
				WStack_140.foregripPoint.z = 0.0;
				WStack_140.spent = false;
				WStack_140.hasTube = false;
				WStack_140._30_2_ = 0;
				WStack_140.foregripPoint.x = 0.0;
				WStack_140.foregripPoint.y = 0.0;
				WStack_140.tubeRounds = 0;
				WStack_140.selector = 0;
				WStack_140.magId = 0;
				WStack_140.magRounds = 0;
				uVar85 = 1;
				WStack_140.chambered = true;
				WStack_140.slideLocked = false;
				WStack_140.slideHeld = false;
				WStack_140.foregripHeld = false;
				WStack_140.hasMag = false;
				WStack_140._5_3_ = 0;
				WStack_140._50_2_ = 0;
				WStack_140.loadout = uVar22;
				WStack_140.hasRevolver = false;
				WStack_140._41_1_ = 0;
				WStack_140.revolver = 0;
				WStack_140.reserve = 0x1e;
				Wardraft_Network_Items_GunNetState.Write(&WStack_140,__this_05);
				data = Wardraft_Network_Items_NetWriter.ToArray(__this_05);
				Wardraft_Network_Items_NetReader.ctor(&WStack_100,data);
				Wardraft_Network_Items_GunNetState.Read(auStack_230,&WStack_100);
				bVar21 = (bool)auStack_230[0];
				bVar18 = uVar22 == uStack_200;
				bVar20 = iStack_204 == 0x1e;
				auStack_230._0_2_ = uVar22;
				pIVar43 = func_0x02600b74(ushort_TypeInfo,auStack_230);
				pSVar55 = "network state carries loadout {0} in {1} byte(s)";
				if (0x7f < uVar22) {
					uVar85 = 2;
				}
				auStack_230._0_4_ = uVar85;
				pIVar38 = func_0x02600b74(int_TypeInfo,auStack_230);
				pMVar56 = 0x0;
				pSVar55 = System_String.Format(pSVar55,pIVar43,pIVar38);
				Wardraft_Dev_AttachmentSystemSelfTest.Check(__this_07,(bool)(bVar21 & bVar18 & bVar20),pSVar55,pMVar56);
				uVar60 = (ulong)*(uint *)(array + 0x18);
				uVar78 = uVar78 + 1;
			} while ((long)uVar78 < (long)(int)*(uint *)(array + 0x18));
		}
		(pWStack_a8.__8__2).probe = 0x1f;
		uVar58 = 0x1f;
		do {
			pSVar55 = UnityEngine_LayerMask.LayerToName(uVar58);
			bVar21 = System_String.IsNullOrEmpty(pSVar55);
			if (bVar21) {
				(pWStack_a8.__8__2).probe = uVar58;
				break;
			}
			bVar21 = 8 < uVar58;
			uVar58 = uVar58 - 1;
		} while (bVar21);
		(pWStack_a8._O_5__5).z = 0.0;
		(pWStack_a8._O_5__5).x = 40.0;
		(pWStack_a8._O_5__5).y = 330.0;
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
		}
		pWStack_a8.__7__wrap6 = Wardraft_Dev_AttachmentSystemSelfTest.Keys;
		func_0x026009b8();
		uVar58 = 0;
		pWStack_a8._bareOk_5__6 = 0;
		code_r0x028b9a34:
		ppSVar67 = &pWStack_a8.__7__wrap6;
		pSVar69 = *ppSVar67;
		uVar84 = (uint)pSVar69.Length;
		if ((int)uVar58 < (int)uVar84) {
			pWVar72 = pWStack_a8._lib_5__2;
			iVar25 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar72,pSVar69[(int)uVar58]);
			pUVar70 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar72,iVar25);
			pWStack_a8._go_5__10 = pUVar70;
			func_0x026009b8();
			pIVar43 = UnityEngine_GameObject.GetComponent<object>(pWStack_a8._go_5__10, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pSVar55 = UnityEngine_Object.get_name(pIVar43[2].klass);
			if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar54 = Wardraft_Weapons_Attachments_AttachmentCatalog.Find(pSVar55);
			pWStack_a8._spec_5__13 = pWVar54;
			func_0x026009b8();
			pWVar15 = pWStack_a8;
			pUVar70 = pWStack_a8._go_5__10;
			UVar100 = pWStack_a8._O_5__5;
			pMVar56 = extraout_x1_15;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_16;
			}
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,UVar100,pMVar56);
			(pWVar15.__8__1).go = pUVar70;
			func_0x026009b8(&pWVar15.__8__1);
			pUVar70 = pWStack_a8._go_5__10;
			fVar97 = (pWStack_a8._O_5__5).x;
			fVar96 = (pWStack_a8._O_5__5).y;
			fVar95 = (pWStack_a8._O_5__5).z;
			pMVar56 = extraout_x1_17;
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			UVar100.x = fVar97 + (pUVar59.rightVector).x * 3.0;
			UVar100.y = fVar96 + (pUVar59.rightVector).y * 3.0;
			UVar100.z = fVar95 + (pUVar59.rightVector).z * 3.0;
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,UVar100,pMVar56);
			pWStack_a8._copy_5__14 = pUVar70;
			func_0x026009b8();
			pUVar70 = (pWStack_a8.__8__1).go;
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pUVar70, Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_a8._att_5__12 = pWVar30;
			func_0x026009b8();
			UnityEngine_Behaviour.set_enabled(pWStack_a8._att_5__12,false);
			pWVar30 =  UnityEngine_GameObject.GetComponent<object>(pWStack_a8._copy_5__14,  Method_UnityEngine_GameObject_GetComponent<GunAttachments>__);
			pWStack_a8._catt_5__15 = pWVar30;
			func_0x026009b8();
			UnityEngine_Behaviour.set_enabled(pWStack_a8._catt_5__15,false);
			pUVar70 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar70,"__Holo");
			pWStack_a8._holoRoot_5__16 = pUVar70;
			func_0x026009b8(&pWStack_a8._holoRoot_5__16,pUVar70);
			pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._holoRoot_5__16);
			uVar92 = (pWStack_a8._O_5__5).x;
			uVar94 = (pWStack_a8._O_5__5).y;
			fVar95 = (pWStack_a8._O_5__5).z;
			uVar90 = NEON_fmov(0x40c00000,4);
			pUVar59 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar88 = (pUVar59.rightVector).x;
			uVar89 = (pUVar59.rightVector).y;
			value.z = fVar95 + (pUVar59.rightVector).z * 6.0;
			value.x = (float)uVar92 + (float)uVar88 * (float)uVar90;
			value.y = (float)uVar94 + (float)uVar89 * (float)((ulong)uVar90 >> 0x20);
			UnityEngine_Transform.set_position(pUVar28,value);
			pUVar70 = pWStack_a8._go_5__10;
			pUVar28 = UnityEngine_GameObject.get_transform(pWStack_a8._holoRoot_5__16);
			if ((Wardraft_Weapons_Attachments_AttachmentVisuals_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar70 = Wardraft_Weapons_Attachments_AttachmentVisuals.MeshCopy(pUVar70,pUVar28,null);
			pWStack_a8._holo_5__17 = pUVar70;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 4;
		}
		else {
			*ppSVar67 = 0x0;
			func_0x026009b8(ppSVar67,0);
			pWVar61 = pWStack_a8._hand_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar21 = UnityEngine_Object.op_Inequality(pWVar61,null);
			if (!bVar21) {
		code_r0x028b9f98:
				if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Weapons_Attachments_LoadoutStore.ClearAll();
				UnityEngine_PlayerPrefs.Save();
				pWVar76 = pWStack_a8._driver_5__4;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar21 = UnityEngine_Object.op_Inequality(pWVar76,null);
				if (bVar21) {
					UnityEngine_Behaviour.set_enabled(pWStack_a8._driver_5__4,true);
				}
				iVar25 = __this_07.fails;
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AttachmentSystemSelfTest._Failures_k__BackingField = iVar25;
				pSVar77 = __this_07.r;
				pSVar55 = "ALL PASSED";
				if (__this_07.fails != 0) {
					pSVar55 = System_Int32.ToString((int)&__this_07.fails);
					pSVar55 = System_String.Concat(pSVar55," FAILED");
				}
				System_Text_StringBuilder.AppendLine(pSVar77,pSVar55);
				pSVar77 = __this_07.r;
				pSVar55 =  (*(pSVar77.klass.vtable)._3_ToString.methodPtr) (pSVar77,(pSVar77.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AttachmentSystemSelfTest._LastReport_k__BackingField = pSVar55;
				func_0x026009b8(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo.static_fields,pSVar55);
				System_IO_Directory.CreateDirectory("Logs");
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText("Logs/attachment_system.txt", Wardraft_Dev_AttachmentSystemSelfTest. _LastReport_k__BackingField);
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar55 = Wardraft_Dev_AttachmentSystemSelfTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar55);
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
				}
				bVar21 = false;
				Wardraft_Dev_AttachmentSystemSelfTest._Running_k__BackingField = false;
				goto LAB_028b9f60;
			}
			pWVar72 = pWStack_a8._lib_5__2;
			iVar25 = Wardraft_Network_Items_ItemPrefabLibrary.IndexOf(pWVar72,"MartenC5");
			pUVar70 = Wardraft_Network_Items_ItemPrefabLibrary.Prefab(pWVar72,iVar25);
			pWStack_a8._holo_5__17 = pUVar70;
			func_0x026009b8();
			pIVar43 = UnityEngine_GameObject.GetComponent<object>(pWStack_a8._holo_5__17, Method_UnityEngine_GameObject_GetComponent<Gun>__);
			pWStack_a8._baseData_5__21 = pIVar43[2].klass;
			func_0x026009b8();
			if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			aWStack_d8[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
			WVar24 = Wardraft_Weapons_Attachments_Loadout.With(aWStack_d8,1,4);
			(pWStack_a8._l_5__22).code = WVar24.code;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.Set("MartenC5Data",WVar24);
			pUVar70 = pWStack_a8._holo_5__17;
			pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__3);
			UVar100 = UnityEngine_Transform.get_position(pUVar28);
			pUVar28 = UnityEngine_Component.get_transform(pWStack_a8._hand_5__3);
			UVar101 = UnityEngine_Transform.get_forward(pUVar28);
			pMVar56 = extraout_x1_19;
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar56 = extraout_x1_20;
			}
			at_01.x = UVar100.x + UVar101.x * 0.3;
			at_01.y = UVar100.y + UVar101.y * 0.3;
			at_01.z = UVar100.z + UVar101.z * 0.3;
			pUVar70 = Wardraft_Dev_AttachmentSystemSelfTest.Spawn(pUVar70,at_01,pMVar56);
			pWStack_a8._holoRoot_5__16 = pUVar70;
			func_0x026009b8();
			pWStack_a8.__2__current = 0x0;
			func_0x026009b8(&pWStack_a8.__2__current,0);
			iVar25 = 7;
		}
		goto code_r0x028b9f58;
	}

	private void <>m__Finally1()
	{
		this.__1__state = -1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AttachmentSystemSelfTest_<Test>d__29_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AttachmentSystemSelfTest : MonoBehaviour // TypeDefIndex: 769
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public bool skipDropWait; // 0x20
	private StringBuilder r; // 0x28
	private int fails; // 0x30
	private static readonly string[] Keys; // 0x10
	private const AttachmentId R = 10;
	private const AttachmentId RD = 1;
	private const AttachmentId HO = 2;
	private const AttachmentId S25 = 12;
	private const AttachmentId SUP = 4;
	private const AttachmentId FH = 13;
	private const AttachmentId CMP = 14;
	private const AttachmentId VG = 17;
	[TupleElementNames(new[] { "data", "o", "m", "g" })]
	private static readonly ValueTuple<string, AttachmentId[], AttachmentId[], AttachmentId[]>[] Table; // 0x18
	private static readonly FieldInfo FPitch; // 0x20
	private static readonly FieldInfo FYaw; // 0x28
	private static readonly FieldInfo FKick; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentSystemSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AttachmentSystemSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentSystemSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentSystemSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentSystemSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AttachmentSystemSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AttachmentSystemSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_AttachmentSystemSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.r;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AttachmentSystemSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar6 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar4) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar6 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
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

		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AttachmentSystemSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_AttachmentSystemSelfTest.Test(this,method);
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

	private static GameObject Spawn(GameObject prefab, Vector3 at)
	{
		uint uVar1;
		UnityEngine_Quaternion_o rotation;
		bool bVar2;
		UnityEngine_GameObject_o *this;
		System_Object_array *pSVar3;
		System_Type_o *pSVar4;
		long lVar5;
		System_String_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Object_o *obj;
		UnityEngine_Rigidbody_o *__this_01;
		uint uVar6;

		rotation = UnityEngine_Quaternion.identityQuaternion;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  UnityEngine_Object.Instantiate<object>(prefab,at,rotation, Method_UnityEngine_Object_Instantiate<GameObject>__);
		if ((this != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<MonoBehaviour>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar6 = 0;
				do {
					if (uVar1 <= uVar6) goto LAB_028b05dc;
					obj = pSVar3[(int)uVar6];
					if ((obj == null) || (pSVar4 = System_Object.GetType(obj), pSVar4 == null)) goto LAB_028b05d8;
					lVar5 = (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
					if (lVar5 != 0) {
						pSVar4 = System_Object.GetType(obj);
						if (pSVar4 == null) goto LAB_028b05d8;
						__this_00 =  (*(pSVar4.klass.vtable)._24_unknown.methodPtr) (pSVar4,(pSVar4.klass.vtable)._24_unknown.method);
						if (__this_00 == null) goto LAB_028b05d8;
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
			pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(this,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Rigidbody>__);
			if (pSVar3 != null) {
				uVar1 = (uint)pSVar3.Length;
				if (0 < (int)uVar1) {
					uVar6 = 0;
					do {
						if (uVar1 <= uVar6) {
		LAB_028b05dc:
							ThrowIndexOutOfRangeException();
						}
						__this_01 = pSVar3[(int)uVar6];
						if (__this_01 == null) goto LAB_028b05d8;
						UnityEngine_Rigidbody.set_isKinematic(__this_01,true);
						UnityEngine_Rigidbody.set_useGravity(__this_01,false);
						uVar1 = (uint)pSVar3.Length;
						uVar6 = uVar6 + 1;
					} while ((int)uVar6 < (int)uVar1);
				}
				return this;
			}
		}
		LAB_028b05d8:
		ThrowNullReferenceException();
	}

	private static bool Same(AttachmentId[] a, AttachmentId[] b)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		ulong uVar5;

		iVar3 = (int)a.Length;
		if (iVar3 == (int)b.Length) {
			if (iVar3 < 1) {
				bVar2 = true;
			}
			else {
				uVar5 = 0;
				uVar4 = a.Length & 0xffffffff;
				do {
					iVar3 = System_Array.IndexOf<ByteEnum>(b,a[uVar5], Method_System_Array_IndexOf<AttachmentId>__);
					bVar2 = (bool)((byte)~(byte)((uint)iVar3 >> 0x18) >> 7);
					if (iVar3 < 0) {
						return bVar2;
					}
					uVar1 = (uint)a.Length;
					uVar4 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
		}
		else {
			bVar2 = false;
		}
		return bVar2;
	}

	[IteratorStateMachine(typeof(AttachmentSystemSelfTest.<Test>d__29))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AttachmentSystemSelfTest_<Test>d__29_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static List<Collider> Hull(GameObject inst, int layer, List<GameObject> made)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_Collider__o *this;
		System_Object_array *pSVar4;
		UnityEngine_Object_o *x;
		System_String_o *a;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshCollider_o *__this_02;
		UnityEngine_Mesh_o *value;
		UnityEngine_GameObject_array *pUVar5;
		UnityEngine_Collider_array *pUVar6;
		UnityEngine_Object_o *__this_03;
		uint uVar7;

		this =  func_0x02600c80(System_Collections_Generic_List<Collider>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<Collider>__ctor__);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(inst,null);
		if (!bVar3) {
			if ((inst == null) || (pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(inst,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar4 == null)) {
		LAB_028b0a28:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar7 = 0;
				do {
					__this_03 = pSVar4[(int)uVar7];
					if (__this_03 == null) goto LAB_028b0a28;
					x =  UnityEngine_MeshFilter.get_sharedMesh(__this_03);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar3) {
						a = UnityEngine_Object.get_name(__this_03);
						bVar3 = System_String.op_Inequality(a,"Body");
						if (!bVar3) {
							__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(__this_00,"__hull");
							if (__this_00 == null) goto LAB_028b0a28;
							UnityEngine_GameObject.set_layer(__this_00,layer);
							__this_01 = UnityEngine_GameObject.get_transform(__this_00);
							parent = UnityEngine_Component.get_transform(__this_03);
							if (__this_01 == null) goto LAB_028b0a28;
							UnityEngine_Transform.SetParent(__this_01,parent,false);
							__this_02 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
							if (__this_02 == null) goto LAB_028b0a28;
							UnityEngine_MeshCollider.set_convex(__this_02,true);
							value = UnityEngine_MeshFilter.get_sharedMesh(__this_03);
							UnityEngine_MeshCollider.set_sharedMesh(__this_02,value);
							pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
							if (made == null) goto LAB_028b0a28;
							pUVar5 = made._items;
							made._version = made._version + 1;
							if (pUVar5 == null) goto LAB_028b0a28;
							uVar1 = made._size;
							if (uVar1 < (uint)pUVar5.Length) {
								made._size = uVar1 + 1;
								pUVar5[(int)uVar1] = __this_00;
								func_0x026009b8(pUVar5.m_Items + (int)uVar1,__this_00);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(made,__this_00,*(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
							pMVar2 = Method_System_Collections_Generic_List<Collider>_Add__;
							if (this == null) goto LAB_028b0a28;
							pUVar6 = this._items;
							this._version = this._version + 1;
							if (pUVar6 == null) goto LAB_028b0a28;
							uVar1 = this._size;
							if (uVar1 < (uint)pUVar6.Length) {
								this._size = uVar1 + 1;
								pUVar6[(int)uVar1] = __this_02;
								func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_02);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(this, __this_02, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
		}
		return this;
	}

	private static AudioSource FirstPlayingShot(GameObject go)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		System_String_o *a;
		UnityEngine_Object_o *this;
		uint uVar4;

		if ((go != null) && (pSVar3 = UnityEngine_GameObject.GetComponentsInChildren<object>(go,true, Method_UnityEngine_GameObject_GetComponentsInChildren<AudioSource>__), pSVar3 != null)) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					this = pSVar3[(int)uVar4];
					if (this == null) goto LAB_028b0b10;
					a = UnityEngine_Object.get_name(this);
					bVar2 = System_String.op_Equality(a,"Shot");
					if ((bVar2) && (bVar2 = UnityEngine_AudioSource.get_isPlaying(this), bVar2)) {
						return this;
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return 0x0;
		}
		LAB_028b0b10:
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(AttachmentSystemSelfTest.<MeasureRecoil>d__35))]
	private IEnumerator MeasureRecoil(Gun gun, GunData baseData)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AttachmentSystemSelfTest_<MeasureRecoil>d__35_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(Wardraft_Dev_AttachmentSystemSelfTest_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[2].klass = gun;
		func_0x026009b8(__this_00 + 2,gun);
		__this_00[1].monitor = baseData;
		func_0x026009b8(&__this_00[1].monitor,baseData);
		return __this_00;
	}

	public void .ctor()
	{
		this.skipDropWait = true;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;
		Il2CppType *handle;
		System_String_array *pSVar2;
		System_String_array **ppSVar3;
		System_ValueTuple_string__AttachmentId____AttachmentId____AttachmentId____array *pSVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *pIVar7;
		System_ValueTuple_string__AttachmentId____AttachmentId____AttachmentId____array **ppSVar8;
		System_Type_o *pSVar9;
		System_Reflection_FieldInfo_o *pSVar10;
		System_Reflection_FieldInfo_o **ppSVar11;
		System_ValueTuple_object__object__object__object__o SStack_2c0;
		System_String_o *pSStack_2a0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_298;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_290;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_288;
		System_ValueTuple_object__object__object__object__o SStack_280;
		System_String_o *pSStack_260;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_258;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_250;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_248;
		System_ValueTuple_object__object__object__object__o SStack_240;
		System_String_o *pSStack_220;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_218;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_210;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_208;
		System_ValueTuple_object__object__object__object__o SStack_200;
		System_String_o *pSStack_1e0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_1d8;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_1d0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_1c8;
		System_ValueTuple_object__object__object__object__o SStack_1c0;
		System_String_o *pSStack_1a0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_198;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_190;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_188;
		System_ValueTuple_object__object__object__object__o SStack_180;
		System_String_o *pSStack_160;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_158;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_150;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_148;
		System_ValueTuple_object__object__object__object__o SStack_140;
		System_String_o *pSStack_120;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_118;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_110;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_108;
		System_ValueTuple_object__object__object__object__o SStack_100;
		System_String_o *pSStack_e0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_d8;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_d0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_c8;
		System_ValueTuple_object__object__object__object__o SStack_c0;
		System_String_o *pSStack_a0;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_98;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_90;
		Wardraft_Weapons_Attachments_AttachmentId_array *pWStack_88;
		System_ValueTuple_object__object__object__object__o SStack_80;

		Wardraft_Dev_AttachmentSystemSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo.static_fields, "");
		pSVar2 = func_0x02600adc(string___TypeInfo,10);
		if (pSVar2 == null) goto LAB_028b17a4;
		if ((int)pSVar2.Length != 0) {
			pSVar2[0] = "Glock";
			func_0x026009b8(pSVar2.m_Items);
			if (1 < (uint)pSVar2.Length) {
				pSVar2[1] = "TEC9";
				func_0x026009b8(pSVar2.m_Items + 1);
				if (2 < (uint)pSVar2.Length) {
					pSVar2[2] = "StoatA2";
					func_0x026009b8(pSVar2.m_Items + 2);
					if (3 < (uint)pSVar2.Length) {
						pSVar2[3] = "WrenPDW";
						func_0x026009b8(pSVar2.m_Items + 3);
						if (4 < (uint)pSVar2.Length) {
							pSVar2[4] = "Hornet50";
							func_0x026009b8(pSVar2.m_Items + 4);
							if (5 < (uint)pSVar2.Length) {
								pSVar2[5] = "MartenC5";
								func_0x026009b8(pSVar2.m_Items + 5);
								if (6 < (uint)pSVar2.Length) {
									pSVar2[6] = "Taiga39";
									func_0x026009b8(pSVar2.m_Items + 6);
									if (7 < (uint)pSVar2.Length) {
										pSVar2[7] = "Harrow12";
										func_0x026009b8(pSVar2.m_Items + 7);
										if (8 < (uint)pSVar2.Length) {
											pSVar2[8] = "Osprey50";
											func_0x026009b8(pSVar2.m_Items + 8);
											if (9 < (uint)pSVar2.Length) {
												pSVar2[9] = "Badger";
												func_0x026009b8();
												ppSVar3 = &Wardraft_Dev_AttachmentSystemSelfTest.Keys;
												*ppSVar3 = pSVar2;
												func_0x026009b8(ppSVar3,pSVar2);
												pSVar4 = func_0x02600adc(System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>___TypeInfo,10);
												pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo, 2);
												if (pIVar5 == null) {
		LAB_028b17a4:
													ThrowNullReferenceException();
												}
												iVar1 = *(int *)&pIVar5[1].monitor;
												if ((iVar1 != 0) && (*(undefined1 *)&pIVar5[2].klass = 10, iVar1 != 1)) {
													*(undefined1 *)((long)&pIVar5[2].klass + 1) = 1;
													pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
													if (pIVar6 == null) goto LAB_028b17a4;
													iVar1 = *(int *)&pIVar6[1].monitor;
													if ((iVar1 != 0) && (*(undefined1 *)&pIVar6[2].klass = 4, iVar1 != 1)) {
														*(undefined1 *)((long)&pIVar6[2].klass + 1) = 0xe;
														pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
														SStack_80.Item2 = 0x0;
														SStack_80.Item1 = 0x0;
														SStack_80.Item4 = 0x0;
														SStack_80.Item3 = 0x0;
														System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_80,"PistolData",pIVar5,pIVar6, pIVar7, Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
														if (pSVar4 == null) goto LAB_028b17a4;
														pWStack_98 =  SStack_80.Item2;
														pSStack_a0 = SStack_80.Item1;
														pWStack_88 =  SStack_80.Item4;
														pWStack_90 =  SStack_80.Item3;
														if ((int)pSVar4.Length != 0) {
															pSVar4[0].Item2 = SStack_80.Item2;
															pSVar4[0].Item1 = SStack_80.Item1;
															pSVar4[0].Item4 = SStack_80.Item4;
															pSVar4[0].Item3 = SStack_80.Item3;
															func_0x026009b8(pSVar4.m_Items,0);
															pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
															if (pIVar5 == null) goto LAB_028b17a4;
															iVar1 = *(int *)&pIVar5[1].monitor;
															if ((iVar1 != 0) && (*(undefined1 *)&pIVar5[2].klass = 10, iVar1 != 1))
															{
																*(undefined1 *)((long)&pIVar5[2].klass + 1) = 1;
																pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																SStack_c0.Item2 = 0x0;
																SStack_c0.Item1 = 0x0;
																SStack_c0.Item4 = 0x0;
																SStack_c0.Item3 = 0x0;
																System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_c0,"TEC9Data",pIVar5, pIVar6,pIVar7,  Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																pWStack_d8 =  SStack_c0.Item2;
																pSStack_e0 = SStack_c0.Item1;
																pWStack_c8 =  SStack_c0.Item4;
																pWStack_d0 =  SStack_c0.Item3;
																if (1 < (uint)pSVar4.Length) {
																	pSVar4[1].Item2 =  SStack_c0.Item2;
																	pSVar4[1].Item1 = SStack_c0.Item1;
																	pSVar4[1].Item4 =  SStack_c0.Item4;
																	pSVar4[1].Item3 =  SStack_c0.Item3;
																	func_0x026009b8(pSVar4.m_Items + 1,0);
																	pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,4);
																	System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar5, _Field_<PrivateImplementationDetails>_0B6A994536E34DCD28CF3D85C1582ABCEE557DB02360DB7485A89B8A81C7D092);
																	pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																	System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																	pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,1);
																	if (pIVar7 == null) goto LAB_028b17a4;
																	if (*(int *)&pIVar7[1].monitor != 0) {
																		*(undefined1 *)&pIVar7[2].klass = 0x11;
																		SStack_100.Item2 = 0x0;
																		SStack_100.Item1 = 0x0;
																		SStack_100.Item4 = 0x0;
																		SStack_100.Item3 = 0x0;
																		System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_100,"Taiga39Data", pIVar5,pIVar6,pIVar7,  Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																		pWStack_118 =  SStack_100.Item2;
																		pSStack_120 = SStack_100.Item1;
																		pWStack_108 =  SStack_100.Item4;
																		pWStack_110 =  SStack_100.Item3;
																		if (2 < (uint)pSVar4.Length) {
																			pSVar4[2].Item2 =  SStack_100.Item2;
																			pSVar4[2].Item1 = SStack_100.Item1;
																			pSVar4[2].Item4 =  SStack_100.Item4;
																			pSVar4[2].Item3 =  SStack_100.Item3;
																			func_0x026009b8(pSVar4.m_Items + 2,0);
																			pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,4);
																			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar5, _Field_<PrivateImplementationDetails>_0B6A994536E34DCD28CF3D85C1582ABCEE557DB02360DB7485A89B8A81C7D092);
																			pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																			System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6, _Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																			pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,1);
																			if (pIVar7 == null) goto LAB_028b17a4;
																			if (*(int *)&pIVar7[1].monitor != 0) {
																				*(undefined1 *)&pIVar7[2].klass = 0x11;
																				SStack_140.Item2 = 0x0;
																				SStack_140.Item1 = 0x0;
																				SStack_140.Item4 = 0x0;
																				SStack_140.Item3 = 0x0;
																				System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_140,"MartenC5Data", pIVar5,pIVar6,pIVar7,  Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																				pWStack_158 = SStack_140.Item2;
																				pSStack_160 = SStack_140.Item1;
																				pWStack_148 = SStack_140.Item4;
																				pWStack_150 = SStack_140.Item3;
																				if (3 < (uint)pSVar4.Length) {
																					pSVar4[3].Item2 =  SStack_140.Item2;
																					pSVar4[3].Item1 = SStack_140.Item1;
																					pSVar4[3].Item4 =  SStack_140.Item4;
																					pSVar4[3].Item3 =  SStack_140.Item3;
																					func_0x026009b8(pSVar4.m_Items + 3,0);
																					pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
																					if (pIVar5 == null) goto LAB_028b17a4;
																					iVar1 = *(int *)&pIVar5[1].monitor;
																					if ((iVar1 != 0) && (*(undefined1 *)&pIVar5[2].klass = 10, iVar1 != 1)) {
																						*(undefined1 *)((long)&pIVar5[2].klass + 1) = 1;
																						pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6,

																										_Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																						pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																						SStack_180.Item2 = 0x0;
																						SStack_180.Item1 = 0x0;
																						SStack_180.Item4 = 0x0;
																						SStack_180.Item3 = 0x0;
																						System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_180, "StoatA2Data",pIVar5, pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																						pWStack_198 =  SStack_180.Item2;
																						pSStack_1a0 = SStack_180.Item1;
																						pWStack_188 =  SStack_180.Item4;
																						pWStack_190 =  SStack_180.Item3;
																						if (4 < (uint)pSVar4.Length) {
																							pSVar4[4].Item2 =  SStack_180.Item2;
																							pSVar4[4].Item1 = SStack_180.Item1;
																							pSVar4[4].Item4 =  SStack_180.Item4;
																							pSVar4[4].Item3 =  SStack_180.Item3;
																							func_0x026009b8(pSVar4.m_Items + 4,0);
																							pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar5,

																										_Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
																							pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6,

																										_Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																							pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																							SStack_1c0.Item2 = 0x0;
																							SStack_1c0.Item1 = 0x0;
																							SStack_1c0.Item4 = 0x0;
																							SStack_1c0.Item3 = 0x0;
																							System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_1c0, "WrenPDWData",pIVar5, pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																							pWStack_1d8 =  SStack_1c0.Item2;
																							pSStack_1e0 = SStack_1c0.Item1;
																							pWStack_1c8 =  SStack_1c0.Item4;
																							pWStack_1d0 =  SStack_1c0.Item3;
																							if (5 < (uint)pSVar4.Length) {
																								pSVar4[5].Item2 = SStack_1c0.Item2;
																								pSVar4[5].Item1 = SStack_1c0.Item1;
																								pSVar4[5].Item4 = SStack_1c0.Item4;
																								pSVar4[5].Item3 = SStack_1c0.Item3;
																								func_0x026009b8(pSVar4.m_Items + 5,0);
																								pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar5,

																										_Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
																								pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																								System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar6,

																										_Field_<PrivateImplementationDetails>_89BCF99F9EFAE1BBA3FA9A3C0C3470D32C0F7D17A2D13B574370A365803BF883);
																								pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																								SStack_200.Item2 = 0x0;
																								SStack_200.Item1 = 0x0;
																								SStack_200.Item4 = 0x0;
																								SStack_200.Item3 = 0x0;
																								System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_200, "Hornet50Data", pIVar5,pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																								pWStack_218 =  SStack_200.Item2;
																								pSStack_220 = SStack_200.Item1;
																								pWStack_208 =  SStack_200.Item4;
																								pWStack_210 =  SStack_200.Item3;
																								if (6 < (uint)pSVar4.Length) {
																									pSVar4[6].Item2 =  SStack_200.Item2;
																									pSVar4[6].Item1 = SStack_200.Item1;
																									pSVar4[6].Item4 =  SStack_200.Item4;
																									pSVar4[6].Item3 =  SStack_200.Item3;
																									func_0x026009b8(pSVar4.m_Items + 6,0);
																									pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																									pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
																									if (pIVar6 == null) goto LAB_028b17a4;
																									iVar1 = *(int *)&pIVar6[1].monitor;
																									if ((iVar1 != 0) && (*(undefined1 *)&pIVar6[2].klass = 4, iVar1 != 1)) {
																										*(undefined1 *)((long)&pIVar6[2].klass + 1) = 0xe;
																										pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																										SStack_240.Item2 = 0x0;
																										SStack_240.Item1 = 0x0;
																										SStack_240.Item4 = 0x0;
																										SStack_240.Item3 = 0x0;
																										System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_240, "Osprey50Data", pIVar5,pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																										pWStack_258 =  SStack_240.Item2;
																										pSStack_260 = SStack_240.Item1;
																										pWStack_248 =  SStack_240.Item4;
																										pWStack_250 =  SStack_240.Item3;
																										if (7 < (uint)pSVar4.Length) {
																											pSVar4[7].Item2 =  SStack_240.Item2;
																										pSVar4[7].Item1 = SStack_240.Item1;
																										pSVar4[7].Item4 =  SStack_240.Item4;
																										pSVar4[7].Item3 =  SStack_240.Item3;
																										func_0x026009b8(pSVar4.m_Items + 7,0);
																										pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,2);
																										if (pIVar5 == null) goto LAB_028b17a4;
																										iVar1 = *(int *)&pIVar5[1].monitor;
																										if ((iVar1 != 0) && (*(undefined1 *)&pIVar5[2].klass = 10, iVar1 != 1)) {
																											*(undefined1 *)((long)&pIVar5[2].klass + 1) = 1;
																											pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																										pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																										SStack_280.Item2 = 0x0;
																										SStack_280.Item1 = 0x0;
																										SStack_280.Item4 = 0x0;
																										SStack_280.Item3 = 0x0;
																										System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_280, "BadgerData", pIVar5,pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																										pWStack_298 =  SStack_280.Item2;
																										pSStack_2a0 = SStack_280.Item1;
																										pWStack_288 =  SStack_280.Item4;
																										pWStack_290 =  SStack_280.Item3;
																										if (8 < (uint)pSVar4.Length) {
																											pSVar4[8].Item2 =  SStack_280.Item2;
																										pSVar4[8].Item1 = SStack_280.Item1;
																										pSVar4[8].Item4 =  SStack_280.Item4;
																										pSVar4[8].Item3 =  SStack_280.Item3;
																										func_0x026009b8(pSVar4.m_Items + 8,0);
																										pIVar5 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,3);
																										System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar5,

																										_Field_<PrivateImplementationDetails>_5FECE03A6D0CF50AF31FB93C8643ADEDDCC1F57AAE2F500793717C5DD489445E);
																										pIVar6 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																										pIVar7 =  func_0x02600adc(Wardraft_Weapons_Attachments_AttachmentId___TypeInfo,0);
																										SStack_2c0.Item2 = 0x0;
																										SStack_2c0.Item1 = 0x0;
																										SStack_2c0.Item4 = 0x0;
																										SStack_2c0.Item3 = 0x0;
																										System_ValueTuple<object,_object,_object,_object>.ctor(&SStack_2c0, "Harrow12Data", pIVar5,pIVar6,pIVar7, 

																										Method_System_ValueTuple<string,_AttachmentId[],_AttachmentId[],_AttachmentId[]>__ctor__);
																										if (9 < (uint)pSVar4.Length) {
																											pSVar4[9].Item2 =  SStack_2c0.Item2;
																										pSVar4[9].Item1 = SStack_2c0.Item1;
																										pSVar4[9].Item4 =  SStack_2c0.Item4;
																										pSVar4[9].Item3 =  SStack_2c0.Item3;
																										func_0x026009b8(pSVar4.m_Items + 9,0);
																										ppSVar8 = & Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo. static_fields.Table;
																										*ppSVar8 = pSVar4;
																										func_0x026009b8(ppSVar8,pSVar4);
																										handle = Wardraft_Weapons_GunRecoil_var;
																										if ((System_Type_TypeInfo._2).cctor_finished == 0) {
																											func_0x02600b6c();
																										}
																										pSVar9 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) handle);
																										if (pSVar9 != null) {
																											pSVar10 =  (*(pSVar9.klass.vtable)._87_unknown. methodPtr)(pSVar9, "pitch",0x24, (pSVar9.klass.vtable)._87_unknown.method);
																										ppSVar11 = & Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo. static_fields.FPitch;
																										*ppSVar11 = pSVar10;
																										func_0x026009b8(ppSVar11,pSVar10);
																										pSVar9 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_GunRecoil_var);
																										if (pSVar9 != null) {
																											pSVar10 =  (*(pSVar9.klass.vtable)._87_unknown. methodPtr)(pSVar9, "yaw",0x24, (pSVar9.klass.vtable)._87_unknown.method);
																										ppSVar11 = & Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo. static_fields.FYaw;
																										*ppSVar11 = pSVar10;
																										func_0x026009b8(ppSVar11,pSVar10);
																										pSVar9 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o) Wardraft_Weapons_GunRecoil_var);
																										if (pSVar9 != null) {
																											pSVar10 =  (*(pSVar9.klass.vtable)._87_unknown. methodPtr)(pSVar9, "kick",0x24, (pSVar9.klass.vtable)._87_unknown.method);
																										ppSVar11 = & Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo. static_fields.FKick;
																										*ppSVar11 = pSVar10;
																										func_0x026009b8(ppSVar11,pSVar10);
																										return;
																										}
																										}
																										}
																										goto LAB_028b17a4;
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
			}
		}
		ThrowIndexOutOfRangeException();
	}

	[CompilerGenerated]
	internal static GunData <Test>g__D|29_0(GunData b, AttachmentSlot s, AttachmentId id)
	{
		Wardraft_Weapons_Attachments_Loadout_o l;
		Wardraft_Weapons_GunData_o *pWVar1;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_38 [4];

		aWStack_38[0].code = 0;
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aWStack_38[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_38,s,id);
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
		}
		pWVar1 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(b,l);
		return pWVar1;
	}

	[CompilerGenerated]
	internal static void <Test>g__ProbeGun|29_1(ref AttachmentSystemSelfTest.<>c__DisplayClass29_0 , ref AttachmentSystemSelfTest.<>c__DisplayClass29_1 )
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Object_array *pSVar4;
		UnityEngine_Object_o *pUVar5;
		System_String_o *pSVar6;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_MeshCollider_o *__this_01;
		UnityEngine_Mesh_o *value;
		System_Collections_Generic_List_object__o *__this_02;
		System_Object_array *pSVar7;
		UnityEngine_Object_o *__this_03;
		uint uVar8;

		if ((*param_2 != null) && (pSVar4 = UnityEngine_GameObject.GetComponentsInChildren<object>(*param_2,false,  Method_UnityEngine_GameObject_GetComponentsInChildren<MeshFilter>__), pSVar4 != null)) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				uVar8 = 0;
				do {
					__this_03 = pSVar4[(int)uVar8];
					if (__this_03 == null) goto LAB_028b1c70;
					pUVar5 =  UnityEngine_MeshFilter.get_sharedMesh(__this_03);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
					if (!bVar3) {
						pSVar6 = UnityEngine_Object.get_name(__this_03);
						bVar3 = System_String.op_Equality(pSVar6,"Flash");
						if (!bVar3) {
							pSVar6 = UnityEngine_Object.get_name(__this_03);
							bVar3 = System_String.op_Equality(pSVar6,"Beam");
							if (!bVar3) {
								pSVar6 = UnityEngine_Object.get_name(__this_03);
								bVar3 = System_String.op_Equality(pSVar6,"Dot");
								if (!bVar3) {
									pUVar5 =  UnityEngine_Component.GetComponentInParent<object>(__this_03,  Method_UnityEngine_Component_GetComponentInParent<AttachmentInfo>__);
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Object_TypeInfo);
									}
									bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
									if (!bVar3) {
										pSVar6 = UnityEngine_Object.get_name(__this_03);
										if (pSVar6 == null) goto LAB_028b1c70;
										bVar3 = System_String.StartsWith(pSVar6,"Round");
										if (!bVar3) {
											pUVar5 =  UnityEngine_Component.GetComponentInParent<object>(__this_03,  Method_UnityEngine_Component_GetComponentInParent<Magazine>__);
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
											if (!bVar3) {
												pUVar5 =  UnityEngine_Component.GetComponent<object>(__this_03,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar3 = UnityEngine_Object.op_Equality(pUVar5,null);
												if (!bVar3) {
													this =  func_0x02600c80(UnityEngine_GameObject_TypeInfo);
													UnityEngine_GameObject.ctor(this,"__seat");
													if (this == null) goto LAB_028b1c70;
													UnityEngine_GameObject.set_layer(this,*param_1);
													__this_00 = UnityEngine_GameObject.get_transform(this);
													parent = UnityEngine_Component.get_transform(__this_03);
													if (__this_00 == null) goto LAB_028b1c70;
													UnityEngine_Transform.SetParent(__this_00,parent,false);
													__this_01 =  UnityEngine_GameObject.AddComponent<object>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshCollider>__);
													value = UnityEngine_MeshFilter.get_sharedMesh(__this_03);
													if (__this_01 == null) goto LAB_028b1c70;
													UnityEngine_MeshCollider.set_sharedMesh(__this_01,value);
													pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
													__this_02 = param_2[1];
													if (__this_02 == null) goto LAB_028b1c70;
													pSVar7 = __this_02._items;
													__this_02._version = __this_02._version + 1;
													if (pSVar7 == null) goto LAB_028b1c70;
													uVar1 = __this_02._size;
													if (uVar1 < (uint)pSVar7.Length) {
														__this_02._size = uVar1 + 1;
														pSVar7[(int)uVar1] = this;
														func_0x026009b8(pSVar7.m_Items + (int)uVar1,this);
													}
													else {
														System_Collections_Generic_List<object>.AddWithResize(__this_02,this, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
													}
												}
											}
										}
									}
								}
							}
						}
					}
					uVar1 = (uint)pSVar4.Length;
					uVar8 = uVar8 + 1;
				} while ((int)uVar8 < (int)uVar1);
			}
			return;
		}
		LAB_028b1c70:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private ValueTuple<float, float> <MeasureRecoil>g__M|35_0(GunData data, ref AttachmentSystemSelfTest.<>c__DisplayClass35_0 )
	{
		Il2CppObject *pIVar1;
		long *plVar2;
		float *pfVar3;
		Il2CppObject *pIVar4;
		System_Reflection_FieldInfo_o *pSVar5;
		int iVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		undefined4 uStack_7c;
		undefined4 uStack_78;
		float fStack_74;
		System_ValueTuple_float__float__o SStack_48;

		fVar7 = 0.0;
		iVar6 = 300;
		fVar8 = 0.0;
		do {
			if ((Wardraft_Dev_AttachmentSystemSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pIVar4 = *param_3;
			pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FPitch;
			if (iVar6 == 0) {
				fStack_74 = 0.0;
				pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_74);
				if (pSVar5 != null) {
					System_Reflection_FieldInfo.SetValue(pSVar5,pIVar4,pIVar1);
					pIVar1 = *param_3;
					pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FYaw;
					uStack_78 = 0;
					pIVar4 = func_0x02600b74(float_TypeInfo,&uStack_78);
					if (pSVar5 != null) {
						System_Reflection_FieldInfo.SetValue(pSVar5,pIVar1,pIVar4);
						pIVar1 = *param_3;
						pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FKick;
						uStack_7c = 0;
						pIVar4 = func_0x02600b74(float_TypeInfo,&uStack_7c);
						if (pSVar5 != null) {
							System_Reflection_FieldInfo.SetValue(pSVar5,pIVar1,pIVar4);
							SStack_48.Item1 = 0.0;
							SStack_48.Item2 = 0.0;
							System_ValueTuple<float,_float>.ctor(&SStack_48,fVar8 / 300.0,fVar7 / 300.0, Method_System_ValueTuple<float,_float>__ctor__);
							return SStack_48.Item1;
						}
					}
				}
		LAB_028b1f6c:
				ThrowNullReferenceException();
			}
			if (param_2 == null) goto LAB_028b1f6c;
			fStack_74 = param_2.recoilPitch + param_2.recoilPitch;
			pIVar1 = func_0x02600b74(float_TypeInfo,&fStack_74);
			if (pSVar5 == null) goto LAB_028b1f6c;
			System_Reflection_FieldInfo.SetValue(pSVar5,pIVar4,pIVar1);
			pIVar1 = *param_3;
			pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FYaw;
			uStack_78 = 0;
			pIVar4 = func_0x02600b74(float_TypeInfo,&uStack_78);
			if (pSVar5 == null) goto LAB_028b1f6c;
			System_Reflection_FieldInfo.SetValue(pSVar5,pIVar1,pIVar4);
			pIVar1 = *param_3;
			pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FKick;
			uStack_7c = 0;
			pIVar4 = func_0x02600b74(float_TypeInfo,&uStack_7c);
			if (pSVar5 == null) goto LAB_028b1f6c;
			System_Reflection_FieldInfo.SetValue(pSVar5,pIVar1,pIVar4);
			if (*param_3 == null) goto LAB_028b1f6c;
			Wardraft_Weapons_GunRecoil.Kick(*param_3,param_2);
			pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FPitch;
			if (pSVar5 == null) goto LAB_028b1f6c;
			plVar2 = (long *)(*(pSVar5.klass.vtable)._25_unknown.methodPtr) (pSVar5,*param_3,(pSVar5.klass.vtable)._25_unknown.method);
			if (plVar2 == (long *)0x0) goto LAB_028b1f6c;
			if (*(long *)(*plVar2 + 0x40) != *(long *)(float_TypeInfo + 0x40)) {
		LAB_028b1f70:
				ThrowInvalidCastException();
			}
			fVar9 = param_2.recoilPitch;
			pfVar3 = (float *)func_0x02600b78();
			pSVar5 = Wardraft_Dev_AttachmentSystemSelfTest.FYaw;
			if (pSVar5 == null) goto LAB_028b1f6c;
			fVar10 = *pfVar3;
			plVar2 = (long *)(*(pSVar5.klass.vtable)._25_unknown.methodPtr) (pSVar5,*param_3,(pSVar5.klass.vtable)._25_unknown.method);
			if (plVar2 == (long *)0x0) goto LAB_028b1f6c;
			if (*(long *)(*plVar2 + 0x40) != *(long *)(float_TypeInfo + 0x40)) goto LAB_028b1f70;
			fVar8 = fVar8 + (fVar10 - (fVar9 + fVar9));
			pfVar3 = (float *)func_0x02600b78();
			iVar6 = iVar6 + -1;
			fVar7 = fVar7 + ABS(*pfVar3);
		} while( true );
	}

	[CompilerGenerated]
	private void <MeasureRecoil>g__Line|35_1(string what, AttachmentSlot s, AttachmentId id, bool vertical, float expect, ref AttachmentSystemSelfTest.<>c__DisplayClass35_0 )
	{
		bool bVar1;
		Wardraft_Weapons_Attachments_Loadout_o l;
		System_Object_array *args;
		System_String_o *pSVar2;
		long lVar3;
		Il2CppObject *pIVar4;
		undefined8 uVar5;
		MethodInfo *method;
		Wardraft_Weapons_GunData_o *pWVar6;
		float fVar7;
		float fVar8;
		float fStack_80;
		float fStack_7c;
		Wardraft_Weapons_Attachments_Loadout_o aWStack_78 [4];

		aWStack_78[0].code = 0;
		pWVar6 = *(Wardraft_Weapons_GunData_o **)(param_8 + 8);
		if ((Wardraft_Weapons_Attachments_Loadout_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		aWStack_78[0].code = (Wardraft_Weapons_Attachments_Loadout.Bare).code;
		method = 0x0;
		l = Wardraft_Weapons_Attachments_Loadout.With(aWStack_78,param_5,param_6);
		if ((Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentStats_TypeInfo);
		}
		pWVar6 = Wardraft_Weapons_Attachments_AttachmentStats.Derive(pWVar6,l);
		fVar7 = (float)Wardraft_Dev_AttachmentSystemSelfTest.<MeasureRecoil>g__M_35_0(pWVar6,pWVar6,param_8);
		bVar1 = (param_7 & 1) == 0;
		lVar3 = 0x10;
		if (bVar1) {
			lVar3 = 0x14;
		}
		fVar8 = *(float *)(param_8 + lVar3);
		if (bVar1) {
			fVar7 = param_2;
		}
		args = func_0x02600adc(object___TypeInfo,4);
		if ((Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Weapons_Attachments_AttachmentCatalog_TypeInfo);
		}
		pSVar2 = Wardraft_Weapons_Attachments_AttachmentCatalog.Name(param_6);
		if ((pSVar2 != null) && (lVar3 = func_0x02600b70(pSVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		code_r0x028b2260:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar2;
			func_0x026009b8(args.m_Items,pSVar2);
			if ((param_4 != null) && (lVar3 = func_0x02600b70(param_4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x028b2260;
			if (1 < (uint)args.Length) {
				args[1] = param_4;
				fVar7 = fVar7 / fVar8;
				func_0x026009b8(args.m_Items + 1,param_4);
				fStack_7c = fVar7;
				pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_7c);
				if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x028b2260;
				if (2 < (uint)args.Length) {
					args[2] = pIVar4;
					func_0x026009b8(args.m_Items + 2,pIVar4);
					fStack_80 = param_1;
					pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_80);
					if ((pIVar4 != null) && (lVar3 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto code_r0x028b2260;
					if (3 < (uint)args.Length) {
						args[3] = pIVar4;
						func_0x026009b8(args.m_Items + 3,pIVar4);
						pSVar2 = System_String.Format("recoil measured (C5, {0}): {1} x{2:F2} (table x{3:F2})",args);
						Wardraft_Dev_AttachmentSystemSelfTest.Check(param_3,ABS(fVar7 - param_1) < 0.08,pSVar2,method);
						return;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}
}

