// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct HandSurfaceTapSelfTest.Heard // TypeDefIndex: 1054
{
	// Fields
	public Vector3 pos; // 0x0
	public SoundSet set; // 0x10
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class HandSurfaceTapSelfTest.<>c // TypeDefIndex: 1055
{
	// Fields
	public static readonly HandSurfaceTapSelfTest.<>c <>9; // 0x0
	public static Func<bool> <>9__25_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandSurfaceTapSelfTest___c_o *this;
		Wardraft_Dev_HandSurfaceTapSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_HandSurfaceTapSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_HandSurfaceTapSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_HandSurfaceTapSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__25_0()
	{
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class HandSurfaceTapSelfTest.<Test>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1056
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandSurfaceTapSelfTest <>4__this; // 0x20
	private Player <loco>5__2; // 0x28
	private HandTapSounds <local>5__3; // 0x30
	private float <wait>5__4; // 0x38
	private SurfaceAudio <lib>5__5; // 0x40
	private NetworkDemoDriver <demo>5__6; // 0x48
	private Transform <left>5__7; // 0x50
	private Transform <right>5__8; // 0x58
	private Behaviour[] <tracking>5__9; // 0x60
	private Vector3 <oldL>5__10; // 0x68
	private Vector3 <oldR>5__11; // 0x74
	private Vector3 <oldHead>5__12; // 0x80
	private Quaternion <oldLr>5__13; // 0x8C
	private Quaternion <oldRr>5__14; // 0x9C
	private float <oldYaw>5__15; // 0xAC
	private Random <rng>5__16; // 0xB0
	private int <ci>5__17; // 0xB8
	[TupleElementNames(new[] { "label", "l", "r", "ground" })]
	private List.Enumerator<ValueTuple<string, Nullable<SurfaceType>, Nullable<SurfaceType>, SurfaceType>> <>7__wrap17; // 0xC0
	[TupleElementNames(new[] { "label", "l", "r", "ground" })]
	private ValueTuple<string, Nullable<SurfaceType>, Nullable<SurfaceType>, SurfaceType> <cs>5__19; // 0xF0
	private Vector3 <c>5__20; // 0x110
	private int <good>5__21; // 0x11C
	private int <sameFrame>5__22; // 0x120
	private int <contacts>5__23; // 0x124
	private int <apart>5__24; // 0x128
	private int <apartWrong>5__25; // 0x12C
	private float <minGapL>5__26; // 0x130
	private float <maxGapL>5__27; // 0x134
	private float <minGapR>5__28; // 0x138
	private float <maxGapR>5__29; // 0x13C
	private Dictionary<string, int> <wrong>5__30; // 0x140
	private int <trial>5__31; // 0x148
	private float <speed>5__32; // 0x14C
	private int <seenL>5__33; // 0x150
	private int <seenR>5__34; // 0x154
	private Vector3 <palmL>5__35; // 0x158
	private Vector3 <palmR>5__36; // 0x164
	private int <i>5__37; // 0x170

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
		if ((4 < this.__1__state - 2U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		return;
	}

	private bool MoveNext()
	{
		Wardraft_Dev_HandSurfaceTapSelfTest_c *pWVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		undefined8 uVar5;
		System_Collections_Generic_Dictionary_string__int__o *pSVar6;
		ulong uVar7;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar8;
		Il2CppObject *pIVar9;
		System_Nullable_SurfaceType__o *__this_00;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_Action_AudioSource__SoundSet__o *pSVar12;
		Wardraft_Dev_HandSurfaceTapSelfTest_o *__this_01;
		System_Random_o *pSVar13;
		System_Text_StringBuilder_o *pSVar14;
		System_Object_array *pSVar15;
		long lVar16;
		System_String_o *str0;
		System_Func_bool__o **ppSVar17;
		UnityEngine_Component_o *__this_02;
		UnityEngine_Behaviour_o *pUVar18;
		System_String_o *pSVar19;
		System_String_o *pSVar20;
		UnityEngine_Transform_o *pUVar21;
		undefined8 uVar22;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		System_Nullable_SurfaceType__o in_x2;
		System_Nullable_Int32Enum__o in_x3;
		MethodInfo *pMVar23;
		MethodInfo *in_x5;
		Wardraft_Dev_HandSurfaceTapSelfTest_StaticFields *pWVar24;
		System_Collections_Generic_List_HandSurfaceTapSelfTest_Heard__o *pSVar25;
		UnityEngine_Vector3_StaticFields *pUVar26;
		System_Collections_Generic_List_GameObject__o *pSVar27;
		ulong uVar28;
		System_Nullable_SurfaceType__o SVar29;
		long lVar30;
		uint uVar31;
		Wardraft_Dev_HandSurfaceTapSelfTest_o *__this_03;
		UnityEngine_Transform_o *pUVar32;
		GorillaLocomotion_Player_o *pGVar33;
		UnityEngine_Object_o *pUVar34;
		Wardraft_Dev_NetworkDemoDriver_o *pWVar35;
		Wardraft_Player_HandTapSounds_o *pWVar36;
		Wardraft_Audio_SurfaceAudio_o *pWVar37;
		UnityEngine_Behaviour_array *pUVar38;
		System_Func_bool__o *__this_04;
		Wardraft_Dev_HandSurfaceTapSelfTest___c_o *object;
		System_Nullable_SurfaceType__o set;
		int iVar39;
		uint uVar40;
		System_Nullable_SurfaceType__o SVar41;
		undefined4 uVar42;
		undefined4 uVar48;
		undefined4 uVar46;
		double dVar43;
		double dVar44;
		double dVar45;
		undefined4 uVar47;
		undefined8 in_d1;
		undefined4 uVar50;
		System_Nullable_SurfaceType__o SVar49;
		undefined4 uVar51;
		undefined4 uVar52;
		undefined4 uVar53;
		undefined8 in_d2;
		undefined4 uVar54;
		undefined4 uVar55;
		float fVar56;
		float fVar57;
		undefined4 uVar58;
		undefined4 uVar59;
		undefined4 uVar60;
		undefined4 uVar61;
		float fVar62;
		undefined4 uVar63;
		undefined4 uVar64;
		undefined4 uVar65;
		undefined4 uVar66;
		float fVar67;
		float fVar68;
		float fVar69;
		UnityEngine_Vector3_o UVar70;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o headPosition;
		UnityEngine_Vector3_o headPosition_00;
		UnityEngine_Quaternion_o UVar71;
		UnityEngine_Vector3_o size;
		undefined1 auVar72 [16];
		System_Collections_Generic_Dictionary_TKey__TValue__o *apSStack_300 [2];
		System_String_o *pSStack_2f0;
		System_Nullable_SurfaceType__o SStack_2e8;
		System_Nullable_SurfaceType__o SStack_2e0;
		undefined8 uStack_2d8;
		undefined1 auStack_2d0 [40];
		undefined8 uStack_2a8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_2a0;
		undefined8 uStack_298;
		System_String_o *pSStack_290;
		System_Nullable_SurfaceType__o SStack_288;
		System_Nullable_Int32Enum__o SStack_280;
		System_Nullable_Int32Enum__o SStack_278;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_270;
		undefined8 uStack_268;
		System_String_o *pSStack_260;
		System_Nullable_SurfaceType__o SStack_258;
		System_Nullable_Int32Enum__o SStack_250;
		System_Nullable_Int32Enum__o SStack_248;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_240;
		undefined8 uStack_238;
		System_String_o *pSStack_230;
		System_Nullable_SurfaceType__o SStack_228;
		System_Nullable_Int32Enum__o SStack_220;
		System_Nullable_Int32Enum__o SStack_218;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_210;
		undefined8 uStack_208;
		System_String_o *pSStack_200;
		System_Nullable_SurfaceType__o SStack_1f8;
		System_Nullable_Int32Enum__o SStack_1f0;
		System_Nullable_Int32Enum__o SStack_1e8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_1e0;
		undefined8 uStack_1d8;
		System_String_o *pSStack_1d0;
		System_Nullable_SurfaceType__o SStack_1c8;
		System_Nullable_Int32Enum__o SStack_1c0;
		System_Nullable_Int32Enum__o SStack_1b8;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_1b0;
		undefined8 uStack_1a8;
		System_String_o *pSStack_1a0;
		System_Nullable_SurfaceType__o SStack_198;
		System_Nullable_Int32Enum__o SStack_190;
		System_Nullable_Int32Enum__o SStack_188;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_180;
		undefined8 uStack_178;
		System_String_o *pSStack_170;
		System_Nullable_SurfaceType__o SStack_168;
		System_Nullable_Int32Enum__o SStack_160;
		System_Nullable_Int32Enum__o SStack_158;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_150;
		undefined8 uStack_148;
		System_String_o *pSStack_140;
		System_Nullable_SurfaceType__o SStack_138;
		System_Nullable_Int32Enum__o SStack_130;
		System_Nullable_Int32Enum__o SStack_128;
		undefined8 uStack_120;
		Wardraft_Dev_HandSurfaceTapSelfTest__Test_d__25_o **ppWStack_118;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		undefined1 auStack_f0 [32];
		undefined8 uStack_d0;
		int iStack_c4;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		System_Nullable_SurfaceType__o SStack_a8;
		System_Nullable_SurfaceType__o SStack_a0;
		Wardraft_Dev_HandSurfaceTapSelfTest__Test_d__25_o *pWStack_98;

		auVar72._8_8_ = method;
		auVar72._0_8_ = this;
		pWStack_98 = this;
		uVar22 = auVar72._8_8_;
		uVar5 = auVar72._0_8_;
		ppWStack_118 = &pWStack_98;
		SStack_a0.hasValue = false;
		SStack_a0._1_3_ = 0;
		SStack_a0.value = 0;
		iStack_c4 = 0;
		uStack_d0._0_4_ = 0;
		uStack_d0._4_4_ = 0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		uStack_b8._0_4_ = 0;
		uStack_b8._4_4_ = 0;
		pSStack_c0 = 0x0;
		SStack_a8.hasValue = false;
		SStack_a8._1_3_ = 0;
		SStack_a8.value = 0;
		uStack_b0 = 0x0;
		auStack_f0._8_4_ = 0;
		auStack_f0._12_4_ = 0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._24_8_ = 0x0;
		auStack_f0._16_8_ = 0x0;
		uStack_120 = 0;
		if (0xb < (uint)this.__1__state) {
			return false;
		}
		__this_03 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar22 = extraout_x1;
			}
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar22 = extraout_x1_01;
			}
			pWVar1 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo;
			Wardraft_Dev_HandSurfaceTapSelfTest._Running_k__BackingField = true;
			if (__this_03 == null) {
				ThrowNullReferenceException(pWVar1,uVar22);
			}
			__this_03.failures = 0;
			pSVar14 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar14,"=== Hand surface tap self-test (both hands, same frame) ===\n");
			__this_03.report = pSVar14;
			func_0x026009b8(&__this_03.report,pSVar14);
			pWStack_98._loco_5__2 = GorillaLocomotion_Player._instance;
			func_0x026009b8();
			pWStack_98._local_5__3 = 0x0;
			func_0x026009b8(&pWStack_98._local_5__3,0);
			pWStack_98._wait_5__4 = 0.0;
			this = pWStack_98;
			break;
		case 1:
			in_d1 = 0;
			this.__1__state = -1;
			this._wait_5__4 = this._wait_5__4 + 0.5;
			break;
		case 2:
			this.__1__state = -3;
			goto code_r0x029aa50c;
		case 3:
			this.__1__state = -3;
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			pSVar25 = __this_03.heard;
			if (pSVar25 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			iVar4 = pSVar25._size;
			pSVar25._size = 0;
			pSVar25._version = pSVar25._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar25._items,0,iVar4);
				this = pWStack_98;
			}
			this._seenL_5__33 = -1;
			this._seenR_5__34 = -1;
			this._i_5__37 = 0;
		code_r0x029a9330:
			if ((this._seenL_5__33 < 0) || (this._seenR_5__34 < 0)) {
				fVar67 = this._speed_5__32;
				fVar62 = UnityEngine_Time.get_deltaTime();
				fVar67 = fVar67 * fVar62;
				if (pWStack_98._seenL_5__33 < 0) {
					pUVar32 = pWStack_98._left_5__7;
					UVar70 = UnityEngine_Transform.get_localPosition(pUVar32);
					pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
					value_01.x = UVar70.x + fVar67 * (pUVar26.downVector).x;
					value_01.y = UVar70.y + fVar67 * (pUVar26.downVector).y;
					value_01.z = UVar70.z + fVar67 * (pUVar26.downVector).z;
					UnityEngine_Transform.set_localPosition(pUVar32,value_01);
				}
				if (pWStack_98._seenR_5__34 < 0) {
					pUVar32 = pWStack_98._right_5__8;
					UVar70 = UnityEngine_Transform.get_localPosition(pUVar32);
					pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
					value_02.x = UVar70.x + fVar67 * (pUVar26.downVector).x;
					value_02.y = UVar70.y + fVar67 * (pUVar26.downVector).y;
					value_02.z = UVar70.z + fVar67 * (pUVar26.downVector).z;
					UnityEngine_Transform.set_localPosition(pUVar32,value_02);
				}
				pWStack_98.__2__current = 0x0;
				func_0x026009b8(&pWStack_98.__2__current,0);
				iVar4 = 4;
				goto code_r0x029aae58;
			}
			goto code_r0x029a9340;
		case 4:
			this.__1__state = -3;
			if (this._seenL_5__33 < 0) {
				if (this._loco_5__2 == null) {
					ThrowNullReferenceException(uVar5,uVar22);
				}
				if (this._loco_5__2.wasLeftHandTouching != false) {
					iVar4 = UnityEngine_Time.get_frameCount();
					pWStack_98._seenL_5__33 = iVar4;
					this = pWStack_98;
				}
			}
			if (this._seenR_5__34 < 0) {
				if (this._loco_5__2.wasRightHandTouching != false) {
					iVar4 = UnityEngine_Time.get_frameCount();
					pWStack_98._seenR_5__34 = iVar4;
					this = pWStack_98;
				}
			}
			iVar4 = this._i_5__37 + 1;
			this._i_5__37 = iVar4;
			if (iVar4 < 400) goto code_r0x029a9330;
		code_r0x029a9340:
			pGVar33 = this._loco_5__2;
			uVar47 = (pGVar33.lastLeftHandPosition).y;
			uVar50 = (pGVar33.lastLeftHandPosition).z;
			(this._palmL_5__35).x = (pGVar33.lastLeftHandPosition).x;
			(this._palmL_5__35).y = (float)uVar47;
			(this._palmL_5__35).z = (float)uVar50;
			uVar53 = (pGVar33.lastRightHandPosition).y;
			uVar54 = (pGVar33.lastRightHandPosition).z;
			(this._palmR_5__36).x = (pGVar33.lastRightHandPosition).x;
			(this._palmR_5__36).y = (float)uVar53;
			(this._palmR_5__36).z = (float)uVar54;
			fVar62 = pGVar33.minimumRaycastDistance;
			this.__2__current = 0x0;
			fVar67 = (this._c_5__20).y;
			fVar68 = ((float)uVar47 - fVar62) - fVar67;
			fVar67 = ((float)uVar53 - fVar62) - fVar67;
			fVar62 = this._minGapL_5__26;
			if (fVar68 <= this._minGapL_5__26) {
				fVar62 = fVar68;
			}
			this._minGapL_5__26 = fVar62;
			fVar62 = this._maxGapL_5__27;
			if (this._maxGapL_5__27 <= fVar68) {
				fVar62 = fVar68;
			}
			this._maxGapL_5__27 = fVar62;
			fVar62 = this._minGapR_5__28;
			if (fVar67 <= this._minGapR_5__28) {
				fVar62 = fVar67;
			}
			fVar68 = this._maxGapR_5__29;
			if (this._maxGapR_5__29 <= fVar67) {
				fVar68 = fVar67;
			}
			this._minGapR_5__28 = fVar62;
			this._maxGapR_5__29 = fVar68;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 5;
			goto code_r0x029aae58;
		case 5:
			this.__1__state = -3;
			if (this._seenL_5__33 < 0) {
				bVar2 = false;
			}
			else {
				if (-1 < this._seenR_5__34) {
					this._contacts_5__23 = this._contacts_5__23 + 1;
				}
				bVar2 = this._seenL_5__33 == this._seenR_5__34;
			}
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			if (__this_03.heard == null)
			{
				ThrowNullReferenceException(0,uVar22);
			}
			FUN_03709718(auStack_2d0,__this_03.heard, Method_System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>_GetEnumerator__);
			iVar39 = 0;
			uStack_b8._0_4_ = auStack_2d0._8_4_;
			uStack_b8._4_4_ = auStack_2d0._12_4_;
			pSStack_c0 = auStack_2d0._0_8_;
			SStack_a8.hasValue = (bool)auStack_2d0[0x18];
			SStack_a8._1_3_ = auStack_2d0._25_3_;
			SStack_a8.value = auStack_2d0._28_4_;
			uStack_b0 = auStack_2d0._16_8_;
			SStack_a0.hasValue = (bool)auStack_2d0[0x20];
			SStack_a0._1_3_ = auStack_2d0._33_3_;
			SStack_a0.value = auStack_2d0._36_4_;
			iVar4 = 0;
			SVar49.hasValue = false;
			SVar49._1_3_ = 0;
			SVar49.value = 0;
			set.hasValue = false;
			set._1_3_ = 0;
			set.value = 0;
			while (uVar7 = FUN_04474110(&pSStack_c0, Method_System_Collections_Generic_List_Enumerator<HandSurfaceTapSelfTest_Heard>_MoveNext__), (uVar7 & 1) != 0) {
				fVar69 = (float)uStack_b0 - (pWStack_98._palmL_5__35).x;
				fVar62 = (float)uStack_b0 - (pWStack_98._palmR_5__36).x;
				fVar56 = uStack_b0._4_4_ - (pWStack_98._palmL_5__35).y;
				fVar67 = uStack_b0._4_4_ - (pWStack_98._palmR_5__36).y;
				fVar57 = (float)SStack_a8._0_4_ - (pWStack_98._palmL_5__35).z;
				fVar68 = (float)SStack_a8._0_4_ - (pWStack_98._palmR_5__36).z;
				if (fVar62 * fVar62 + fVar67 * fVar67 + fVar68 * fVar68 < fVar69 * fVar69 + fVar56 * fVar56 + fVar57 * fVar57) {
					iVar39 = iVar39 + 1;
					SVar49 = SStack_a0;
				}
				else {
					iVar4 = iVar4 + 1;
					set = SStack_a0;
				}
			}
			FUN_0447410c(&pSStack_c0, Method_System_Collections_Generic_List_Enumerator<HandSurfaceTapSelfTest_Heard>_Dispose__);
			__this_00 = &(pWStack_98._cs_5__19).Item2;
			if (__this_00.hasValue == false) {
				SVar41.hasValue = false;
				SVar41._1_3_ = 0;
				SVar41.value = 0;
			}
			else {
				pWVar37 = pWStack_98._lib_5__5;
				iVar3 = System_Nullable<Int32Enum>.get_Value(__this_00, Method_System_Nullable<SurfaceType>_get_Value__);
				in_x2.hasValue = false;
				in_x2._1_3_ = 0;
				in_x2.value = 0;
				pWVar8 = Wardraft_Audio_SurfaceAudio.Find(pWVar37,iVar3);
				SVar41 = (System_Nullable_SurfaceType__o)pWVar8.tap;
			}
			if ((pWStack_98._cs_5__19).Item3.hasValue == false) {
				SVar29.hasValue = false;
				SVar29._1_3_ = 0;
				SVar29.value = 0;
			}
			else {
				pWVar37 = pWStack_98._lib_5__5;
				iVar3 = System_Nullable<Int32Enum>.get_Value(&(pWStack_98._cs_5__19).Item3, Method_System_Nullable<SurfaceType>_get_Value__);
				in_x2.hasValue = false;
				in_x2._1_3_ = 0;
				in_x2.value = 0;
				pWVar8 = Wardraft_Audio_SurfaceAudio.Find(pWVar37,iVar3);
				SVar29 = (System_Nullable_SurfaceType__o)pWVar8.tap;
			}
			if (bVar2) {
				pWStack_98._sameFrame_5__22 = pWStack_98._sameFrame_5__22 + 1;
				if (((iVar39 != 1 || iVar4 != 1) || set != SVar41) || SVar49 != SVar29) {
					pSVar15 = func_0x02600adc(object___TypeInfo,4);
					pSVar11 = Wardraft_Dev_HandSurfaceTapSelfTest.Name(pSVar15, set,pWStack_98._lib_5__5, in_x3);
					pSVar15[0] = pSVar11;
					func_0x026009b8(pSVar15.m_Items,pSVar11);
					auStack_2d0._0_4_ = iVar4;
					pIVar9 = func_0x02600b74(int_TypeInfo,auStack_2d0);
					pSVar15[1] = pIVar9;
					__this_01 =  func_0x026009b8(pSVar15.m_Items + 1,pIVar9);
					pSVar11 = Wardraft_Dev_HandSurfaceTapSelfTest.Name(__this_01,SVar49,pWStack_98._lib_5__5, in_x3);
					pSVar15[2] = pSVar11;
					func_0x026009b8(pSVar15.m_Items + 2,pSVar11);
					apSStack_300[0] =  CONCAT44(apSStack_300[0]._4_4_,iVar39);
					pIVar9 = func_0x02600b74(int_TypeInfo,apSStack_300);
					pSVar15[3] = pIVar9;
					func_0x026009b8(pSVar15.m_Items + 3,pIVar9);
					pSVar11 = System_String.Format("L {0} x{1} / R {2} x{3}",pSVar15);
					pSVar6 = pWStack_98._wrong_5__30;
					bVar2 = System_Collections_Generic_Dictionary<object,_int>.TryGetValue(pSVar6, pSVar11,&iStack_c4,  Method_System_Collections_Generic_Dictionary<string,_int>_TryGetValue__);
					uVar31 = 1;
					if (bVar2) {
						uVar31 = iStack_c4 + 1;
					}
					in_x2.value = 0;
					in_x2._0_4_ = uVar31;
					System_Collections_Generic_Dictionary<object,_int>.set_Item(pSVar6, pSVar11,uVar31,  Method_System_Collections_Generic_Dictionary<string,_int>_set_Item__);
				}
				else {
					pWStack_98._good_5__21 = pWStack_98._good_5__21 + 1;
				}
				(pWStack_98._palmL_5__35).x = 0.0;
				(pWStack_98._palmL_5__35).y = 0.0;
				*(undefined8 *)&(pWStack_98._palmL_5__35).z = 0;
				(pWStack_98._palmR_5__36).y = 0.0;
				(pWStack_98._palmR_5__36).z = 0.0;
			}
			else {
				pWStack_98._apart_5__24 = pWStack_98._apart_5__24 + 1;
				if (((iVar39 != 1 || iVar4 != 1) || set != SVar41) || SVar49 != SVar29) {
					pWStack_98._apartWrong_5__25 = pWStack_98._apartWrong_5__25 + 1;
				}
			}
			iVar4 = pWStack_98._trial_5__31 + 1;
			pWStack_98._trial_5__31 = iVar4;
			goto code_r0x029aa4d0;
		case 6:
			(this._c_5__20).x = 0.0;
			(this._c_5__20).y = 0.0;
			(this._c_5__20).z = 0.0;
			this.__1__state = -3;
			this._wrong_5__30 = 0x0;
			func_0x026009b8(&this._wrong_5__30,0);
			(pWStack_98._cs_5__19).Item2.hasValue = false;
			*(undefined3 *)&(pWStack_98._cs_5__19).Item2.field_0x1 = 0;
			(pWStack_98._cs_5__19).Item2.value = 0;
			(pWStack_98._cs_5__19).Item1 = 0x0;
			*(undefined8 *)&(pWStack_98._cs_5__19).Item4 = 0;
			(pWStack_98._cs_5__19).Item3.hasValue = false;
			*(undefined3 *)&(pWStack_98._cs_5__19).Item3.field_0x1 = 0;
			(pWStack_98._cs_5__19).Item3.value = 0;
			goto code_r0x029a9670;
		case 7:
			this._apart_5__24 = 0;
			this._apartWrong_5__25 = 0;
			this.__1__state = -1;
			this._contacts_5__23 = 0;
			goto code_r0x029a9ad8;
		case 8:
			this.__1__state = -1;
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			pSVar25 = __this_03.heard;
			if (pSVar25 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			iVar4 = pSVar25._size;
			pSVar25._size = 0;
			pSVar25._version = pSVar25._version + 1;
			if (0 < iVar4) {
				System_Array.Clear(pSVar25._items,0,iVar4);
				this = pWStack_98;
			}
			iVar4 = 0;
			uVar31 = 0;
			this._sameFrame_5__22 = 0;
			goto code_r0x029a98c8;
		case 9:
			pGVar33 = this._loco_5__2;
			this.__1__state = -1;
			if (pGVar33 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			uVar31 = (uint)pGVar33.wasRightHandTouching + (uint)pGVar33.wasLeftHandTouching;
			iVar4 = this._sameFrame_5__22 + 1;
			this._sameFrame_5__22 = iVar4;
		code_r0x029a98c8:
			if ((uVar31 < 2) && (iVar4 < 400)) {
				pUVar32 = this._left_5__7;
				UVar70 = UnityEngine_Transform.get_localPosition(pUVar32);
				pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar67 = (pUVar26.downVector).x;
				fVar68 = (pUVar26.downVector).y;
				fVar69 = (pUVar26.downVector).z;
				fVar62 = UnityEngine_Time.get_deltaTime();
				value.x = UVar70.x + fVar67 * 1.6 * fVar62;
				value.y = UVar70.y + fVar68 * 1.6 * fVar62;
				value.z = UVar70.z + fVar69 * 1.6 * fVar62;
				UnityEngine_Transform.set_localPosition(pUVar32,value);
				pUVar32 = pWStack_98._right_5__8;
				UVar70 = UnityEngine_Transform.get_localPosition(pUVar32);
				pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar67 = (pUVar26.downVector).x;
				fVar68 = (pUVar26.downVector).y;
				fVar69 = (pUVar26.downVector).z;
				fVar62 = UnityEngine_Time.get_deltaTime();
				value_00.x = UVar70.x + fVar67 * 1.6 * fVar62;
				value_00.y = UVar70.y + fVar68 * 1.6 * fVar62;
				value_00.z = UVar70.z + fVar69 * 1.6 * fVar62;
				UnityEngine_Transform.set_localPosition(pUVar32,value_00);
				pWStack_98.__2__current = 0x0;
				func_0x026009b8(&pWStack_98.__2__current,0);
				iVar4 = 9;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 10;
			}
			goto code_r0x029aae58;
		case 10:
			this.__1__state = -1;
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			if (__this_03.heard == null)
			{
				ThrowNullReferenceException(0,uVar22);
			}
			FUN_03709718(auStack_2d0,__this_03.heard, Method_System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>_GetEnumerator__);
			uStack_b8._0_4_ = auStack_2d0._8_4_;
			uStack_b8._4_4_ = auStack_2d0._12_4_;
			pSStack_c0 = auStack_2d0._0_8_;
			SStack_a8.hasValue = (bool)auStack_2d0[0x18];
			SStack_a8._1_3_ = auStack_2d0._25_3_;
			SStack_a8.value = auStack_2d0._28_4_;
			uStack_b0 = auStack_2d0._16_8_;
			SStack_a0.hasValue = (bool)auStack_2d0[0x20];
			SStack_a0._1_3_ = auStack_2d0._33_3_;
			SStack_a0.value = auStack_2d0._36_4_;
			while( true ) {
				uVar7 = FUN_04474110(&pSStack_c0, Method_System_Collections_Generic_List_Enumerator<HandSurfaceTapSelfTest_Heard>_MoveNext__);
				SVar49 = SStack_a0;
				if ((uVar7 & 1) == 0) break;
				pWStack_98._apart_5__24 = pWStack_98._apart_5__24 + 1;
				in_x2.hasValue = false;
				in_x2._1_3_ = 0;
				in_x2.value = 0;
				pWVar8 = Wardraft_Audio_SurfaceAudio.Find(pWStack_98._lib_5__5,4);
				if (SVar49 == (System_Nullable_SurfaceType__o)pWVar8.tap) {
					pWStack_98._apartWrong_5__25 = pWStack_98._apartWrong_5__25 + 1;
				}
			}
			FUN_0447410c(&pSStack_c0, Method_System_Collections_Generic_List_Enumerator<HandSurfaceTapSelfTest_Heard>_Dispose__);
			iVar4 = pWStack_98._contacts_5__23 + 1;
			pWStack_98._contacts_5__23 = iVar4;
			this = pWStack_98;
			if (9 < iVar4) {
				iVar4 = pWStack_98._apartWrong_5__25;
				auStack_2d0._0_4_ = iVar4;
				pIVar9 = func_0x02600b74(int_TypeInfo,auStack_2d0);
				apSStack_300[0] =  CONCAT44(apSStack_300[0]._4_4_,pWStack_98._apart_5__24);
				pIVar10 = func_0x02600b74(int_TypeInfo,apSStack_300);
				pMVar23 = 0x0;
				pSVar11 = System_String.Format("unknown surface (no ImpactSurface): {0} snow taps of {1} sounds (none / neutral expected)",pIVar9,pIVar10);
				Wardraft_Dev_HandSurfaceTapSelfTest.Check(__this_03,iVar4 == 0,pSVar11,pMVar23);
				pSVar12 =  func_0x02600c80(System_Action<AudioSource,_SoundSet>_TypeInfo);
				System_Action<object,_object>.ctor(pSVar12,__this_03, (longlong)Method_Wardraft_Dev_HandSurfaceTapSelfTest_OnPlayed__, 0x0);
				Wardraft_Audio_SfxPool.remove_Played(pSVar12);
				UnityEngine_Transform.set_localPosition(pWStack_98._left_5__7,pWStack_98._oldL_5__10);
				UnityEngine_Transform.set_localPosition(pWStack_98._right_5__8,pWStack_98._oldR_5__11);
				UnityEngine_Transform.set_localRotation(pWStack_98._left_5__7,pWStack_98._oldLr_5__13);
				UnityEngine_Transform.set_localRotation(pWStack_98._right_5__8,pWStack_98._oldRr_5__14);
				pGVar33 = pWStack_98._loco_5__2;
				UVar70 = pWStack_98._oldHead_5__12;
				fVar62 = pWStack_98._oldYaw_5__15;
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar33,UVar70,fVar62);
				pUVar38 = pWStack_98._tracking_5__9;
				if (0 < (int)pUVar38.Length) {
					uVar7 = 0;
					uVar28 = pUVar38.Length & 0xffffffff;
					do {
						pUVar34 = pUVar38[uVar7];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar34,null);
						if (bVar2) {
							UnityEngine_Behaviour.set_enabled(pUVar34,true);
						}
						uVar31 = (uint)pUVar38.Length;
						uVar28 = (ulong)uVar31;
						uVar7 = uVar7 + 1;
					} while ((long)uVar7 < (long)(int)uVar31);
				}
				pWVar35 = pWStack_98._demo_5__6;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pWVar35,null);
				if (bVar2) {
					UnityEngine_Behaviour.set_enabled(pWStack_98._demo_5__6,true);
				}
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,0.3);
				pWStack_98.__2__current = pIVar9;
				func_0x026009b8(&pWStack_98.__2__current,pIVar9);
				iVar4 = 0xb;
				goto code_r0x029aae58;
			}
		code_r0x029a9ad8:
			pUVar32 = this._left_5__7;
			pUVar21 = this._right_5__8;
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_HandSurfaceTapSelfTest.HandsUp(pUVar32,pUVar21,0.0,0.0,in_x2);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.35);
			pWStack_98.__2__current = pIVar9;
			func_0x026009b8(&pWStack_98.__2__current,pIVar9);
			iVar4 = 8;
			goto code_r0x029aae58;
		case 0xb:
			this.__1__state = -1;
			if (__this_03 == null) {
				ThrowNullReferenceException(uVar5,uVar22);
			}
			if (__this_03.temp != null) {
				System_Collections_Generic_List<object>.GetEnumerator(auStack_2d0, __this_03.temp,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
				SStack_110._index = auStack_2d0._8_4_;
				SStack_110._version = auStack_2d0._12_4_;
				SStack_110._list = auStack_2d0._0_8_;
				SStack_110._current = auStack_2d0._16_8_;
				while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar9 = SStack_110._current, bVar2) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pIVar9,null);
					if (bVar2) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(pIVar9);
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
				pSVar27 = __this_03.temp;
				if (pSVar27 != null) {
					iVar4 = pSVar27._size;
					pSVar27._size = 0;
					pSVar27._version = pSVar27._version + 1;
					pMVar23 = extraout_x1_02;
					if (0 < iVar4) {
						System_Array.Clear(pSVar27._items,0,iVar4);
						pMVar23 = extraout_x1_03;
					}
					Wardraft_Dev_HandSurfaceTapSelfTest.Finish(__this_03,pMVar23);
					return false;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException(0,uVar22);
		}
		while( true ) {
			pWVar36 = this._local_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar36,null);
			if ((!bVar2) || (15.0 <= pWStack_98._wait_5__4)) break;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
			uVar31 = (uint)pSVar15.Length;
			if (0 < (int)uVar31) {
				uVar40 = 0;
				do {
					pWVar36 = pSVar15[(int)uVar40];
					pUVar34 =  UnityEngine_Component.GetComponent<object>(pWVar36,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar34,null);
					if (bVar2) {
						if (*(char *)((long)&pUVar34[2].monitor + 4) != '\0') {
							pWStack_98._local_5__3 = pWVar36;
							func_0x026009b8(&pWStack_98._local_5__3,pWVar36);
						}
					}
					uVar31 = (uint)pSVar15.Length;
					uVar40 = uVar40 + 1;
				} while ((int)uVar40 < (int)uVar31);
			}
			pWVar36 = pWStack_98._local_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar36,null);
			this = pWStack_98;
			if (bVar2) {
				pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar9,0.5);
				pWStack_98.__2__current = pIVar9;
				func_0x026009b8(&pWStack_98.__2__current,pIVar9);
				pWStack_98.__1__state = 1;
				return true;
			}
		}
		if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar37 = Wardraft_Audio_SurfaceAudio.Get();
		pWStack_98._lib_5__5 = pWVar37;
		func_0x026009b8();
		pGVar33 = pWStack_98._loco_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pGVar33,null);
		if (bVar2) {
		code_r0x029a95ec:
			if (__this_03 != null) {
				Wardraft_Dev_HandSurfaceTapSelfTest.Check(__this_03,false,"needs the gtag rig, the local player model and SurfaceAudio",in_x3);
				Wardraft_Dev_HandSurfaceTapSelfTest.Finish(__this_03,method_00);
				return false;
			}
			ThrowNullReferenceException();
		}
		pWVar36 = pWStack_98._local_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar36,null);
		if (bVar2) goto code_r0x029a95ec;
		pWVar37 = pWStack_98._lib_5__5;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar37,null);
		if (bVar2) goto code_r0x029a95ec;
		pWStack_98._local_5__3._Muted_k__BackingField = false;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar35 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<NetworkDemoDriver>__);
		pWStack_98._demo_5__6 = pWVar35;
		func_0x026009b8();
		bVar2 = UnityEngine_Object.op_Inequality(pWStack_98._demo_5__6,null);
		if (bVar2) {
			UnityEngine_Behaviour.set_enabled(pWStack_98._demo_5__6,false);
		}
		__this_03.keepGuard = Wardraft_Maps_MapBoundsGuard.ModeSuppressed;
		func_0x026009b8();
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_04 = Wardraft_Dev_HandSurfaceTapSelfTest_<>c.__9__25_0;
		if (__this_04 == null) {
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			object = Wardraft_Dev_HandSurfaceTapSelfTest_<>c.__9;
			__this_04 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(__this_04,object, (longlong)Method_Wardraft_Dev_HandSurfaceTapSelfTest_<>c_<Test>b__25_0__, 0x0);
			ppSVar17 = &Wardraft_Dev_HandSurfaceTapSelfTest_<>c.__9__25_0;
			*ppSVar17 = __this_04;
			func_0x026009b8(ppSVar17,__this_04);
		}
		Wardraft_Maps_MapBoundsGuard.ModeSuppressed = __this_04;
		func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields,__this_04);
		pWStack_98._left_5__7 = pWStack_98._loco_5__2.leftHandTransform;
		func_0x026009b8();
		pWStack_98._right_5__8 = pWStack_98._loco_5__2.rightHandTransform;
		func_0x026009b8();
		__this_02 = pWStack_98._loco_5__2.headCollider;
		pUVar32 = UnityEngine_Component.get_transform(__this_02);
		pUVar38 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
		pUVar18 = FUN_05461088(pWStack_98._left_5__7,"XRController",0);
		if (pUVar18 == null) {
		code_r0x029aac0c:
			pUVar18 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar18.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar16 = func_0x02600b70(pUVar18,(((pUVar38.obj).klass)._1).element_class), lVar16 == 0))
			{
				uVar22 = func_0x02600cac();
				FUN_02600b5c(uVar22,0);
			}
			if ((byte)pUVar18.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029aac0c;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar18 = 0x0;
			}
		}
		pUVar38[0] = pUVar18;
		func_0x026009b8();
		pUVar18 = FUN_05461088(pWStack_98._right_5__8,"XRController",0);
		if (pUVar18 == null) {
		code_r0x029aaf04:
			pUVar18 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar18.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar16 = func_0x02600b70(pUVar18,(((pUVar38.obj).klass)._1).element_class), lVar16 == 0))
			{
				uVar22 = func_0x02600cac();
				FUN_02600b5c(uVar22,0);
			}
			if ((byte)pUVar18.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029aaf04;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar18 = 0x0;
			}
		}
		pUVar38[1] = pUVar18;
		func_0x026009b8();
		pUVar18 = FUN_05461088(pUVar32,"TrackedPoseDriver",0);
		if (pUVar18 == null) {
		code_r0x029aafb4:
			pUVar18 = 0x0;
		}
		else {
			if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar18.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar16 = func_0x02600b70(pUVar18,(((pUVar38.obj).klass)._1).element_class), lVar16 == 0))
			{
				uVar22 = func_0x02600cac();
				FUN_02600b5c(uVar22,0);
			}
			if ((byte)pUVar18.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029aafb4;
			if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar18.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
				pUVar18 = 0x0;
			}
		}
		pUVar38[2] = pUVar18;
		func_0x026009b8();
		pWStack_98._tracking_5__9 = pUVar38;
		func_0x026009b8(&pWStack_98._tracking_5__9,pUVar38);
		uVar55 = (undefined4)((ulong)in_d2 >> 0x20);
		uVar52 = (undefined4)((ulong)in_d1 >> 0x20);
		pUVar38 = pWStack_98._tracking_5__9;
		if (0 < (int)pUVar38.Length) {
			uVar7 = 0;
			uVar28 = pUVar38.Length & 0xffffffff;
			do {
				pUVar34 = pUVar38[uVar7];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar34,null);
				if (bVar2) {
					UnityEngine_Behaviour.set_enabled(pUVar34,false);
				}
				uVar55 = (undefined4)((ulong)in_d2 >> 0x20);
				uVar52 = (undefined4)((ulong)in_d1 >> 0x20);
				uVar31 = (uint)pUVar38.Length;
				uVar28 = (ulong)uVar31;
				uVar7 = uVar7 + 1;
			} while ((long)uVar7 < (long)(int)uVar31);
		}
		UVar70 = UnityEngine_Transform.get_localPosition(pWStack_98._left_5__7);
		pUVar21 = pWStack_98._right_5__8;
		(pWStack_98._oldL_5__10).x = UVar70.x;
		(pWStack_98._oldL_5__10).y = UVar70.y;
		(pWStack_98._oldL_5__10).z = UVar70.z;
		UVar70 = UnityEngine_Transform.get_localPosition(pUVar21);
		(pWStack_98._oldR_5__11).x = UVar70.x;
		(pWStack_98._oldR_5__11).y = UVar70.y;
		(pWStack_98._oldR_5__11).z = UVar70.z;
		UVar70 = UnityEngine_Transform.get_position(pUVar32);
		pUVar21 = pWStack_98._left_5__7;
		(pWStack_98._oldHead_5__12).x = UVar70.x;
		(pWStack_98._oldHead_5__12).y = UVar70.y;
		(pWStack_98._oldHead_5__12).z = UVar70.z;
		UVar71 = UnityEngine_Transform.get_localRotation(pUVar21);
		pUVar21 = pWStack_98._right_5__8;
		(pWStack_98._oldLr_5__13).x = UVar71.x;
		(pWStack_98._oldLr_5__13).y = UVar71.y;
		(pWStack_98._oldLr_5__13).z = UVar71.z;
		(pWStack_98._oldLr_5__13).w = UVar71.w;
		UVar71 = UnityEngine_Transform.get_localRotation(pUVar21);
		(pWStack_98._oldRr_5__14).x = UVar71.x;
		(pWStack_98._oldRr_5__14).y = UVar71.y;
		(pWStack_98._oldRr_5__14).z = UVar71.z;
		(pWStack_98._oldRr_5__14).w = UVar71.w;
		UVar70 = UnityEngine_Transform.get_eulerAngles(pUVar32);
		pWStack_98._oldYaw_5__15 = UVar70.y;
		pSVar12 =  func_0x02600c80(UVar70.x,CONCAT44(uVar52,UVar70.y),CONCAT44(uVar55,UVar70.z), System_Action<AudioSource,_SoundSet>_TypeInfo);
		System_Action<object,_object>.ctor(pSVar12,__this_03, (longlong)Method_Wardraft_Dev_HandSurfaceTapSelfTest_OnPlayed__, 0x0);
		Wardraft_Audio_SfxPool.add_Played(pSVar12);
		lVar16 = func_0x02600c80(System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_TypeInfo);
		FUN_035a6938(lVar16, Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>__ctor__);
		SStack_128.hasValue = false;
		SStack_128._1_3_ = 0;
		SStack_128.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_128,2,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_130.hasValue = false;
		SStack_130._1_3_ = 0;
		SStack_130.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_130,2,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_148._0_4_ = 0;
		uStack_148._4_4_ = 0;
		pSStack_150 = 0x0;
		SStack_138.hasValue = false;
		SStack_138._1_3_ = 0;
		SStack_138.value = 0;
		pSStack_140 = 0x0;
		FUN_03cfe838(&pSStack_150,"Wood",SStack_128,SStack_130,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_148;
		apSStack_300[0] = pSStack_150;
		SStack_2e8 = SStack_138;
		pSStack_2f0 = pSStack_140;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_148;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_150;
			*(lVar30 + 0x38) = SStack_138;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_140;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_148;
			auStack_2d0._12_4_ = uStack_148._4_4_;
			auStack_2d0._0_8_ = pSStack_150;
			auStack_2d0[0x18] = SStack_138.hasValue;
			auStack_2d0._25_3_ = SStack_138._1_3_;
			auStack_2d0._28_4_ = SStack_138.value;
			auStack_2d0._16_8_ = pSStack_140;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_158.hasValue = false;
		SStack_158._1_3_ = 0;
		SStack_158.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_158,1,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_160.hasValue = false;
		SStack_160._1_3_ = 0;
		SStack_160.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_160,1,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_178._0_4_ = 0;
		uStack_178._4_4_ = 0;
		pSStack_180 = 0x0;
		SStack_168.hasValue = false;
		SStack_168._1_3_ = 0;
		SStack_168.value = 0;
		pSStack_170 = 0x0;
		FUN_03cfe838(&pSStack_180,"Concrete",SStack_158,SStack_160,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_178;
		apSStack_300[0] = pSStack_180;
		SStack_2e8 = SStack_168;
		pSStack_2f0 = pSStack_170;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_178;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_180;
			*(lVar30 + 0x38) = SStack_168;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_170;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_178;
			auStack_2d0._12_4_ = uStack_178._4_4_;
			auStack_2d0._0_8_ = pSStack_180;
			auStack_2d0[0x18] = SStack_168.hasValue;
			auStack_2d0._25_3_ = SStack_168._1_3_;
			auStack_2d0._28_4_ = SStack_168.value;
			auStack_2d0._16_8_ = pSStack_170;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_188.hasValue = false;
		SStack_188._1_3_ = 0;
		SStack_188.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_188,6,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_190.hasValue = false;
		SStack_190._1_3_ = 0;
		SStack_190.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_190,6,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_1a8._0_4_ = 0;
		uStack_1a8._4_4_ = 0;
		pSStack_1b0 = 0x0;
		SStack_198.hasValue = false;
		SStack_198._1_3_ = 0;
		SStack_198.value = 0;
		pSStack_1a0 = 0x0;
		FUN_03cfe838(&pSStack_1b0,"Tile",SStack_188,SStack_190,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_1a8;
		apSStack_300[0] = pSStack_1b0;
		SStack_2e8 = SStack_198;
		pSStack_2f0 = pSStack_1a0;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_1a8;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_1b0;
			*(lVar30 + 0x38) = SStack_198;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_1a0;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_1a8;
			auStack_2d0._12_4_ = uStack_1a8._4_4_;
			auStack_2d0._0_8_ = pSStack_1b0;
			auStack_2d0[0x18] = SStack_198.hasValue;
			auStack_2d0._25_3_ = SStack_198._1_3_;
			auStack_2d0._28_4_ = SStack_198.value;
			auStack_2d0._16_8_ = pSStack_1a0;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_1b8.hasValue = false;
		SStack_1b8._1_3_ = 0;
		SStack_1b8.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_1b8,3,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_1c0.hasValue = false;
		SStack_1c0._1_3_ = 0;
		SStack_1c0.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_1c0,3,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_1d8._0_4_ = 0;
		uStack_1d8._4_4_ = 0;
		pSStack_1e0 = 0x0;
		SStack_1c8.hasValue = false;
		SStack_1c8._1_3_ = 0;
		SStack_1c8.value = 0;
		pSStack_1d0 = 0x0;
		FUN_03cfe838(&pSStack_1e0,"Metal",SStack_1b8,SStack_1c0,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_1d8;
		apSStack_300[0] = pSStack_1e0;
		SStack_2e8 = SStack_1c8;
		pSStack_2f0 = pSStack_1d0;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_1d8;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_1e0;
			*(lVar30 + 0x38) = SStack_1c8;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_1d0;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_1d8;
			auStack_2d0._12_4_ = uStack_1d8._4_4_;
			auStack_2d0._0_8_ = pSStack_1e0;
			auStack_2d0[0x18] = SStack_1c8.hasValue;
			auStack_2d0._25_3_ = SStack_1c8._1_3_;
			auStack_2d0._28_4_ = SStack_1c8.value;
			auStack_2d0._16_8_ = pSStack_1d0;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_1e8.hasValue = false;
		SStack_1e8._1_3_ = 0;
		SStack_1e8.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_1e8,4,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_1f0.hasValue = false;
		SStack_1f0._1_3_ = 0;
		SStack_1f0.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_1f0,4,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_208._0_4_ = 0;
		uStack_208._4_4_ = 0;
		pSStack_210 = 0x0;
		SStack_1f8.hasValue = false;
		SStack_1f8._1_3_ = 0;
		SStack_1f8.value = 0;
		pSStack_200 = 0x0;
		FUN_03cfe838(&pSStack_210,"Snow",SStack_1e8,SStack_1f0,1, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_208;
		apSStack_300[0] = pSStack_210;
		SStack_2e8 = SStack_1f8;
		pSStack_2f0 = pSStack_200;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_208;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_210;
			*(lVar30 + 0x38) = SStack_1f8;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_200;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_208;
			auStack_2d0._12_4_ = uStack_208._4_4_;
			auStack_2d0._0_8_ = pSStack_210;
			auStack_2d0[0x18] = SStack_1f8.hasValue;
			auStack_2d0._25_3_ = SStack_1f8._1_3_;
			auStack_2d0._28_4_ = SStack_1f8.value;
			auStack_2d0._16_8_ = pSStack_200;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_218.hasValue = false;
		SStack_218._1_3_ = 0;
		SStack_218.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_218,2,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_220.hasValue = false;
		SStack_220._1_3_ = 0;
		SStack_220.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_220,3,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_238._0_4_ = 0;
		uStack_238._4_4_ = 0;
		pSStack_240 = 0x0;
		SStack_228.hasValue = false;
		SStack_228._1_3_ = 0;
		SStack_228.value = 0;
		pSStack_230 = 0x0;
		FUN_03cfe838(&pSStack_240,"Wood | Metal",SStack_218,SStack_220,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_238;
		apSStack_300[0] = pSStack_240;
		SStack_2e8 = SStack_228;
		pSStack_2f0 = pSStack_230;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_238;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_240;
			*(lVar30 + 0x38) = SStack_228;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_230;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_238;
			auStack_2d0._12_4_ = uStack_238._4_4_;
			auStack_2d0._0_8_ = pSStack_240;
			auStack_2d0[0x18] = SStack_228.hasValue;
			auStack_2d0._25_3_ = SStack_228._1_3_;
			auStack_2d0._28_4_ = SStack_228.value;
			auStack_2d0._16_8_ = pSStack_230;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_248.hasValue = false;
		SStack_248._1_3_ = 0;
		SStack_248.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_248,6,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_250.hasValue = false;
		SStack_250._1_3_ = 0;
		SStack_250.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_250,1,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_268._0_4_ = 0;
		uStack_268._4_4_ = 0;
		pSStack_270 = 0x0;
		SStack_258.hasValue = false;
		SStack_258._1_3_ = 0;
		SStack_258.value = 0;
		pSStack_260 = 0x0;
		FUN_03cfe838(&pSStack_270,"Tile | Concrete",SStack_248,SStack_250,4, Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_268;
		apSStack_300[0] = pSStack_270;
		SStack_2e8 = SStack_258;
		pSStack_2f0 = pSStack_260;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_268;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_270;
			*(lVar30 + 0x38) = SStack_258;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_260;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_268;
			auStack_2d0._12_4_ = uStack_268._4_4_;
			auStack_2d0._0_8_ = pSStack_270;
			auStack_2d0[0x18] = SStack_258.hasValue;
			auStack_2d0._25_3_ = SStack_258._1_3_;
			auStack_2d0._28_4_ = SStack_258.value;
			auStack_2d0._16_8_ = pSStack_260;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		SStack_278.hasValue = false;
		SStack_278._1_3_ = 0;
		SStack_278.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_278,4,Method_System_Nullable<SurfaceType>__ctor__);
		SStack_280.hasValue = false;
		SStack_280._1_3_ = 0;
		SStack_280.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_280,2,Method_System_Nullable<SurfaceType>__ctor__);
		uStack_298._0_4_ = 0;
		uStack_298._4_4_ = 0;
		pSStack_2a0 = 0x0;
		SStack_288.hasValue = false;
		SStack_288._1_3_ = 0;
		SStack_288.value = 0;
		pSStack_290 = 0x0;
		in_x3 = SStack_280;
		in_x5 = Method_System_ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>__ctor__;
		FUN_03cfe838(&pSStack_2a0,"Snow | Wood",SStack_278,SStack_280,1);
		pMVar23 = Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_Add__;
		apSStack_300[1] = uStack_298;
		apSStack_300[0] = pSStack_2a0;
		SStack_2e8 = SStack_288;
		pSStack_2f0 = pSStack_290;
		lVar30 = *(long *)(lVar16 + 0x10);
		*(int *)(lVar16 + 0x1c) = *(int *)(lVar16 + 0x1c) + 1;
		uVar31 = *(uint *)(lVar16 + 0x18);
		if (uVar31 < *(uint *)(lVar30 + 0x18)) {
			*(uint *)(lVar16 + 0x18) = uVar31 + 1;
			lVar30 = lVar30 + (long)(int)uVar31 * 0x20;
			*(undefined8 *)(lVar30 + 0x28) = uStack_298;
			*(System_Collections_Generic_Dictionary_TKey__TValue__o **)(lVar30 + 0x20) = pSStack_2a0;
			*(lVar30 + 0x38) = SStack_288;
			*(System_String_o **)(lVar30 + 0x30) = pSStack_290;
			func_0x026009b8(lVar30 + 0x20,0);
		}
		else {
			auStack_2d0._8_4_ = (int)uStack_298;
			auStack_2d0._12_4_ = uStack_298._4_4_;
			auStack_2d0._0_8_ = pSStack_2a0;
			auStack_2d0[0x18] = SStack_288.hasValue;
			auStack_2d0._25_3_ = SStack_288._1_3_;
			auStack_2d0._28_4_ = SStack_288.value;
			auStack_2d0._16_8_ = pSStack_290;
			FUN_035a720c(lVar16,auStack_2d0, *(undefined8 *)(*(long *)(*(long *)(pMVar23 + 0x20) + 0xc0) + 0x70));
		}
		pSVar13 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(pSVar13,0x1092);
		pWStack_98._rng_5__16 = pSVar13;
		func_0x026009b8(&pWStack_98._rng_5__16,pSVar13);
		pWStack_98._ci_5__17 = 0;
		FUN_035a7ea8(apSStack_300,lVar16, Method_System_Collections_Generic_List<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_GetEnumerator__);
		auStack_2d0._8_8_ = apSStack_300[1];
		auStack_2d0._0_8_ = apSStack_300[0];
		auStack_2d0[0x18] = SStack_2e8.hasValue;
		auStack_2d0._25_3_ = SStack_2e8._1_3_;
		auStack_2d0._28_4_ = SStack_2e8.value;
		auStack_2d0._16_8_ = pSStack_2f0;
		uStack_2a8 = uStack_2d8;
		auStack_2d0[0x20] = SStack_2e0.hasValue;
		auStack_2d0._33_3_ = SStack_2e0._1_3_;
		auStack_2d0._36_4_ = SStack_2e0.value;
		(pWStack_98.__7__wrap17)._current.Item2 = SStack_2e8;
		(pWStack_98.__7__wrap17)._current.Item1 = pSStack_2f0;
		*(undefined8 *)&(pWStack_98.__7__wrap17)._current.Item4 = uStack_2d8;
		(pWStack_98.__7__wrap17)._current.Item3 = SStack_2e0;
		*(System_Collections_Generic_Dictionary_TKey__TValue__o **)&(pWStack_98.__7__wrap17)._index = apSStack_300[1];
		(pWStack_98.__7__wrap17)._list = apSStack_300[0];
		func_0x026009b8(&pWStack_98.__7__wrap17,0);
		pWStack_98.__1__state = -3;
		code_r0x029a9670:
		auVar72 = FUN_0444f2b8(&pWStack_98.__7__wrap17, Method_System_Collections_Generic_List_Enumerator<ValueTuple<string,_Nullable<SurfaceType>,_Nullable<SurfaceType>,_SurfaceType>>_MoveNext__);
		if ((auVar72._0_8_ & 1) == 0) {
			Wardraft_Dev_HandSurfaceTapSelfTest_<Test>d__25.<>m__Finally1(pWStack_98,auVar72._8_8_);
			(pWStack_98.__7__wrap17)._current.Item2.hasValue = false;
			*(undefined3 *)&(pWStack_98.__7__wrap17)._current.Item2.field_0x1 = 0;
			(pWStack_98.__7__wrap17)._current.Item2.value = 0;
			(pWStack_98.__7__wrap17)._current.Item1 = 0x0;
			*(undefined8 *)&(pWStack_98.__7__wrap17)._current.Item4 = 0;
			(pWStack_98.__7__wrap17)._current.Item3.hasValue = false;
			*(undefined3 *)&(pWStack_98.__7__wrap17)._current.Item3.field_0x1 = 0;
			(pWStack_98.__7__wrap17)._current.Item3.value = 0;
			(pWStack_98.__7__wrap17)._index = 0;
			(pWStack_98.__7__wrap17)._version = 0;
			(pWStack_98.__7__wrap17)._list = 0x0;
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar24 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields;
			iVar4 = pWStack_98._ci_5__17;
			fVar62 = (pWVar24.Site).x;
			uVar58 = (pWVar24.Site).y;
			uVar60 = (pWVar24.Site).z;
			fVar62 = fVar62 + (float)iVar4 * 12.0;
			pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar22 = NEON_fmov(0x3e800000,4);
			uVar48 = (pUVar26.downVector).y;
			uVar51 = (pUVar26.downVector).z;
			UVar70.y = (float)uVar58 + 0.0 + (float)uVar48 * (float)uVar22;
			UVar70.x = fVar62 + (pUVar26.downVector).x * 0.25;
			pMVar23 = 0x0;
			UVar70.z = (float)uVar60 + 0.0 + (float)uVar51 * (float)((ulong)uVar22 >> 0x20);
			size.z = 4.0;
			size.x = 4.0;
			size.y = 0.5;
			Wardraft_Dev_HandSurfaceTapSelfTest.Box(__this_03,"__TapPad_Unknown",UVar70,size,(System_Nullable_SurfaceType__o)0x0, in_x3);
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pGVar33 = pWStack_98._loco_5__2;
			pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar67 = (pUVar26.upVector).x;
			uVar63 = (pUVar26.upVector).y;
			uVar64 = (pUVar26.upVector).z;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			headPosition.y = (float)uVar58 + 0.0 + (float)uVar63 * 0.5;
			headPosition.x = fVar62 + fVar67 * 0.5;
			headPosition.z = (float)uVar60 + 0.0 + (float)uVar64 * 0.5;
			Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar33,headPosition,0.0);
			Wardraft_Dev_HandSurfaceTapSelfTest.HandsUp(pWStack_98._left_5__7,pWStack_98._right_5__8,0.0,0.0,pMVar23);
			pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar9,0.6);
			pWStack_98.__2__current = pIVar9;
			func_0x026009b8(&pWStack_98.__2__current,pIVar9);
			iVar4 = 7;
		}
		else {
			pSVar11 = (pWStack_98.__7__wrap17)._current.Item1;
			iVar4 = (pWStack_98.__7__wrap17)._current.Item4;
			uVar52 = *(undefined4 *)&(pWStack_98.__7__wrap17)._current.field_0x1c;
			SVar49 = (pWStack_98.__7__wrap17)._current.Item3;
			(pWStack_98._cs_5__19).Item2 = (pWStack_98.__7__wrap17)._current.Item2;
			(pWStack_98._cs_5__19).Item1 = pSVar11;
			(pWStack_98._cs_5__19).Item4 = iVar4;
			*(undefined4 *)&(pWStack_98._cs_5__19).field_0x1c = uVar52;
			(pWStack_98._cs_5__19).Item3 = SVar49;
			func_0x026009b8(&pWStack_98._cs_5__19,0);
			if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar24 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields;
			uVar42 = (pWVar24.Site).x;
			uVar46 = (pWVar24.Site).y;
			fVar62 = (pWVar24.Site).z;
			(pWStack_98._c_5__20).x = (float)uVar42 + (float)pWStack_98._ci_5__17 * 12.0;
			(pWStack_98._c_5__20).y = (float)uVar46 + 0.0;
			(pWStack_98._c_5__20).z = fVar62 + 0.0;
			pSVar11 = System_Int32.ToString((int)&pWStack_98._ci_5__17);
			pSVar11 = System_String.Concat("__TapPad_",pSVar11);
			in_x2 = (pWStack_98._cs_5__19).Item2;
			Wardraft_Dev_HandSurfaceTapSelfTest.Pad(__this_03,pSVar11,pWStack_98._c_5__20,in_x2,(pWStack_98._cs_5__19).Item3, (pWStack_98._cs_5__19).Item4,in_x5);
			pWStack_98._ci_5__17 = pWStack_98._ci_5__17 + 1;
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			pWStack_98._contacts_5__23 = 0;
			pWStack_98._apart_5__24 = 0;
			pWStack_98._good_5__21 = 0;
			pWStack_98._sameFrame_5__22 = 0;
			pWStack_98._apartWrong_5__25 = 0;
			pWStack_98._minGapR_5__28 = 9.0;
			pWStack_98._maxGapR_5__29 = -9.0;
			pWStack_98._minGapL_5__26 = 9.0;
			pWStack_98._maxGapL_5__27 = -9.0;
			pSVar6 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_int>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_int>.ctor(pSVar6,  Method_System_Collections_Generic_Dictionary<string,_int>__ctor__);
			pWStack_98._wrong_5__30 = pSVar6;
			func_0x026009b8(&pWStack_98._wrong_5__30,pSVar6);
			iVar4 = 0;
			pWStack_98._trial_5__31 = 0;
		code_r0x029aa4d0:
			if ((pWStack_98._sameFrame_5__22 < __this_03.trialsPerCase) && (iVar4 < __this_03.trialsPerCase * 3)) {
				this = pWStack_98;
				if ((iVar4 * -0x33333333 + 0x19999998U >> 1 | iVar4 * -0x80000000) < 0x19999999) {
					pGVar33 = pWStack_98._loco_5__2;
					uVar59 = (pWStack_98._c_5__20).x;
					uVar61 = (pWStack_98._c_5__20).y;
					fVar62 = (pWStack_98._c_5__20).z;
					pUVar26 = UnityEngine_Vector3_TypeInfo.static_fields;
					uVar65 = (pUVar26.upVector).x;
					uVar66 = (pUVar26.upVector).y;
					fVar67 = (pUVar26.upVector).z;
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					headPosition_00.x = (float)uVar59 + (float)uVar65 * 0.5;
					headPosition_00.z = fVar62 + fVar67 * 0.5;
					headPosition_00.y = (float)uVar61 + (float)uVar66 * 0.5;
					Wardraft_Player_LocomotionTeleport.TeleportHead(pGVar33,headPosition_00,0.0);
					pUVar32 = pWStack_98._left_5__7;
					pUVar21 = pWStack_98._right_5__8;
					if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HandSurfaceTapSelfTest.HandsUp(pUVar32,pUVar21,0.0,0.0,in_x2);
					pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar9,0.6);
					pWStack_98.__2__current = pIVar9;
					func_0x026009b8(&pWStack_98.__2__current,pIVar9);
					iVar4 = 2;
				}
				else {
		code_r0x029aa50c:
					pSVar13 = this._rng_5__16;
					dVar43 = (double)(*(pSVar13.klass.vtable)._8_NextDouble.methodPtr) (pSVar13,(pSVar13.klass.vtable)._8_NextDouble.method);
					pSVar13 = pWStack_98._rng_5__16;
					dVar44 = (double)(*(pSVar13.klass.vtable)._8_NextDouble.methodPtr) (pSVar13,(pSVar13.klass.vtable)._8_NextDouble.method);
					pSVar13 = pWStack_98._rng_5__16;
					dVar45 = (double)(*(pSVar13.klass.vtable)._8_NextDouble.methodPtr) (pSVar13,(pSVar13.klass.vtable)._8_NextDouble.method);
					pWStack_98._speed_5__32 = (float)dVar45 * 1.6 + 1.0;
					pUVar32 = pWStack_98._left_5__7;
					pUVar21 = pWStack_98._right_5__8;
					if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_HandSurfaceTapSelfTest.HandsUp(pUVar32,pUVar21,(float)(dVar43 * 0.16 + -0.08),(float)(dVar44 * 0.16 + -0.08), in_x2);
					pIVar9 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar9,0.35);
					pWStack_98.__2__current = pIVar9;
					func_0x026009b8(&pWStack_98.__2__current,pIVar9);
					iVar4 = 3;
				}
			}
			else {
				pSVar14 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar14);
				System_Collections_Generic_Dictionary<object,_int>.GetEnumerator(auStack_2d0, pWStack_98._wrong_5__30,  Method_System_Collections_Generic_Dictionary<string,_int>_GetEnumerator__);
				auStack_f0._8_8_ = auStack_2d0._8_8_;
				auStack_f0._0_8_ = auStack_2d0._0_8_;
				auStack_f0._24_8_ = auStack_2d0._24_8_;
				auStack_f0._16_8_ = auStack_2d0._16_8_;
				uStack_d0._0_1_ = (bool)auStack_2d0[0x20];
				uStack_d0._1_3_ = auStack_2d0._33_3_;
				uStack_d0._4_4_ = auStack_2d0._36_4_;
				while (bVar2 = System_Collections_Generic_Dictionary_Enumerator<object,_int>.MoveNext( auStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_MoveNext__), uVar22 = auStack_f0._16_8_, bVar2) {
					auStack_2d0._0_4_ = (int)auStack_f0._24_8_;
					pIVar9 = func_0x02600b74(int_TypeInfo,auStack_2d0);
					pSVar11 = System_String.Format(" [{0}: {1}x]",uVar22,pIVar9);
					System_Text_StringBuilder.Append(pSVar14,pSVar11);
				}
				System_Collections_Generic_Dictionary_Enumerator<object,_int>.Dispose(auStack_f0,  Method_System_Collections_Generic_Dictionary_Enumerator<string,_int>_Dispose__);
				if ((pWStack_98._good_5__21 == __this_03.trialsPerCase) && (pWStack_98._sameFrame_5__22 == pWStack_98._good_5__21)) {
					bVar2 = pWStack_98._apartWrong_5__25 == 0;
				}
				else {
					bVar2 = false;
				}
				pSVar15 = func_0x02600adc(object___TypeInfo,4);
				pSVar11 = (pWStack_98._cs_5__19).Item1;
				pSVar15[0] = pSVar11;
				func_0x026009b8(pSVar15.m_Items,pSVar11);
				auStack_2d0._0_4_ = (pWStack_98._cs_5__19).Item4;
				pIVar9 = func_0x02600b74(Wardraft_Effects_SurfaceType_TypeInfo,auStack_2d0);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[1] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 1,pIVar9);
				apSStack_300[0] =  CONCAT44(apSStack_300[0]._4_4_,pWStack_98._good_5__21);
				pIVar9 = func_0x02600b74(int_TypeInfo,apSStack_300);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[2] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 2,pIVar9);
				pSStack_150 =  CONCAT44(pSStack_150._4_4_,__this_03.trialsPerCase);
				pIVar9 = func_0x02600b74(int_TypeInfo,&pSStack_150);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[3] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 3,pIVar9);
				str0 = System_String.Format("{0,-16} (on {1}): {2}/{3} same-frame hits correct",pSVar15);
				pSVar11 = "";
				if (0 < pWStack_98._apart_5__24) {
					auStack_2d0._0_4_ = pWStack_98._apart_5__24;
					pIVar9 = func_0x02600b74(int_TypeInfo,auStack_2d0);
					apSStack_300[0] =  CONCAT44(apSStack_300[0]._4_4_,pWStack_98._apart_5__24 - pWStack_98._apartWrong_5__25);
					pIVar10 = func_0x02600b74(int_TypeInfo,apSStack_300);
					pSVar11 = System_String.Format(" (+{0} landings a frame apart, {1} correct)",pIVar9,pIVar10);
				}
				iVar4 = System_Text_StringBuilder.get_Length(pSVar14);
				pSVar20 = ", wrong:";
				pSVar19 = "";
				if (0 < iVar4) {
					pSVar19 =  (*(pSVar14.klass.vtable)._3_ToString.methodPtr) (pSVar14,(pSVar14.klass.vtable)._3_ToString.method);
					pSVar19 = System_String.Concat(pSVar20,pSVar19);
				}
				pSVar15 = func_0x02600adc(object___TypeInfo,4);
				auStack_2d0._0_4_ = pWStack_98._minGapL_5__26 * 1000.0;
				pIVar9 = func_0x02600b74(float_TypeInfo,auStack_2d0);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[0] = pIVar9;
				func_0x026009b8(pSVar15.m_Items,pIVar9);
				apSStack_300[0] =  CONCAT44(apSStack_300[0]._4_4_,pWStack_98._maxGapL_5__27 * 1000.0);
				pIVar9 = func_0x02600b74(float_TypeInfo,apSStack_300);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[1] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 1,pIVar9);
				pSStack_150 =  CONCAT44(pSStack_150._4_4_,pWStack_98._minGapR_5__28 * 1000.0);
				pIVar9 = func_0x02600b74(float_TypeInfo,&pSStack_150);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[2] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 2,pIVar9);
				pSStack_180 =  CONCAT44(pSStack_180._4_4_,pWStack_98._maxGapR_5__29 * 1000.0);
				pIVar9 = func_0x02600b74(float_TypeInfo,&pSStack_180);
				if ((pIVar9 != null) && (lVar16 = func_0x02600b70(pIVar9,(((pSVar15.obj).klass)._1).element_class), lVar16 == 0))
				{
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				pSVar15[3] = pIVar9;
				func_0x026009b8(pSVar15.m_Items + 3,pIVar9);
				pSVar20 = System_String.Format("  | hand sphere bottom above the floor at contact: L {0:F1}..{1:F1} mm, R {2:F1}..{3:F1} mm",pSVar15);
				pSVar11 = System_String.Concat(str0,pSVar11,pSVar19,pSVar20);
				Wardraft_Dev_HandSurfaceTapSelfTest.Check(__this_03,bVar2,pSVar11,pSVar20);
				pWStack_98.__2__current = 0x0;
				func_0x026009b8(&pWStack_98.__2__current,0);
				iVar4 = 6;
			}
		}
		code_r0x029aae58:
		pWStack_98.__1__state = iVar4;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandSurfaceTapSelfTest_<Test>d__25_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HandSurfaceTapSelfTest : MonoBehaviour // TypeDefIndex: 1057
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	public int trialsPerCase; // 0x20
	private StringBuilder report; // 0x28
	private int failures; // 0x30
	private readonly List<GameObject> temp; // 0x38
	private static readonly Vector3 Site; // 0x10
	private readonly List<HandSurfaceTapSelfTest.Heard> heard; // 0x40
	private Func<bool> keepGuard; // 0x48

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandSurfaceTapSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandSurfaceTapSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandSurfaceTapSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandSurfaceTapSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandSurfaceTapSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandSurfaceTapSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandSurfaceTapSelfTest._Failures_k__BackingField = value;
		return;
	}

	[ContextMenu("Run Test")]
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

		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HandSurfaceTapSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HandSurfaceTapSelfTest.Test(this,method);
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

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_HandSurfaceTapSelfTest_StaticFields *pWVar6;
		System_Text_StringBuilder_o *pSVar7;

		ppSVar2 = &"  PASS  ";
		if (!ok) {
			ppSVar2 = &"  FAIL  ";
		}
		pSVar7 = this.report;
		pSVar5 = System_String.Concat(*ppSVar2,what);
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar5);
			if (!ok) {
				this.failures = this.failures + 1;
			}
			pSVar7 = this.report;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandSurfaceTapSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields;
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

	private GameObject Box(string name, Vector3 center, Vector3 size, Nullable<SurfaceType> surface)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		int iVar3;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Renderer_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		Il2CppObject *pIVar5;
		System_Collections_Generic_List_GameObject__o *__this_02;
		UnityEngine_GameObject_array *pUVar6;
		System_Nullable_SurfaceType__o SStack_68;

		SStack_68 = surface;
		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			UnityEngine_GameObject.set_layer(__this_00,0);
			__this_01 =  UnityEngine_GameObject.GetComponent<object>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
			if (__this_01 != null) {
				UnityEngine_Renderer.set_enabled(__this_01,false);
				pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar4 != null) {
					UnityEngine_Transform.set_position(pUVar4,center);
					pUVar4 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar4 != null) {
						UnityEngine_Transform.set_localScale(pUVar4,size);
						if (((ulong)surface & 0xff) != 0) {
							pIVar5 = UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<ImpactSurface>__);
							iVar3 = System_Nullable<Int32Enum>.get_Value(&SStack_68, Method_System_Nullable<SurfaceType>_get_Value__);
							if (pIVar5 == null) goto LAB_029a81ec;
							*(int *)&pIVar5[2].klass = iVar3;
						}
						pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
						__this_02 = this.temp;
						if (__this_02 != null) {
							pUVar6 = __this_02._items;
							__this_02._version = __this_02._version + 1;
							if (pUVar6 != null) {
								uVar1 = __this_02._size;
								if (uVar1 < (uint)pUVar6.Length) {
									__this_02._size = uVar1 + 1;
									pUVar6[(int)uVar1] = __this_00;
									func_0x026009b8(pUVar6.m_Items + (int)uVar1,__this_00);
								}
								else {
									System_Collections_Generic_List<object>.AddWithResize(__this_02, __this_00, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
								}
								return __this_00;
							}
						}
					}
				}
			}
		}
		LAB_029a81ec:
		ThrowNullReferenceException();
	}

	private void Pad(string name, Vector3 c, Nullable<SurfaceType> leftTop, Nullable<SurfaceType> rightTop, SurfaceType ground)
	{
		bool bVar1;
		System_String_o *pSVar2;
		Il2CppObject *other;
		System_Nullable_SurfaceType__o method_00;
		UnityEngine_Vector3_StaticFields *pUVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		UnityEngine_Vector3_o center;
		UnityEngine_Vector3_o center_00;
		UnityEngine_Vector3_o center_01;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		System_Nullable_SurfaceType__o SStack_a0;
		System_Nullable_Int32Enum__o SStack_98;
		System_Nullable_SurfaceType__o SStack_58;

		fVar8 = c.z;
		fVar6 = c.y;
		fVar4 = c.x;
		method_00 = rightTop;
		SStack_58 = leftTop;
		pSVar2 = System_String.Concat(name,"_Ground");
		pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
		fVar5 = (pUVar3.downVector).x;
		fVar7 = (pUVar3.downVector).y;
		fVar9 = (pUVar3.downVector).z;
		SStack_98.hasValue = false;
		SStack_98._1_3_ = 0;
		SStack_98.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_98,ground,Method_System_Nullable<SurfaceType>__ctor__);
		center.y = fVar6 + fVar7 * 0.26;
		center.x = fVar4 + fVar5 * 0.26;
		center.z = fVar8 + fVar9 * 0.26;
		size.z = 4.0;
		size.x = 4.0;
		size.y = 0.5;
		Wardraft_Dev_HandSurfaceTapSelfTest.Box(this,pSVar2,center,size,(System_Nullable_SurfaceType__o)SStack_98, method_00);
		SStack_a0 = rightTop;
		other = func_0x02600b74(System_Nullable<SurfaceType>_TypeInfo,&SStack_a0);
		bVar1 = System_Nullable<Int32Enum>.Equals(&SStack_58,other, Method_System_Nullable<SurfaceType>_Equals__);
		if (bVar1) {
			pSVar2 = System_String.Concat(name,"_Finish");
			pUVar3 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar4 = fVar4 + (pUVar3.downVector).x * 0.005;
			fVar6 = fVar6 + (pUVar3.downVector).y * 0.005;
			fVar8 = fVar8 + (pUVar3.downVector).z * 0.005;
			uVar10 = 0x40800000;
			rightTop = SStack_58;
		}
		else {
			pSVar2 = System_String.Concat(name,"_FinishL");
			fVar6 = fVar6 + -0.005;
			fVar8 = fVar8 + 0.0;
			center_00.x = fVar4 + -1.0;
			center_00.y = fVar6;
			center_00.z = fVar8;
			size_00.z = 4.0;
			size_00.x = 2.0;
			size_00.y = 0.01;
			Wardraft_Dev_HandSurfaceTapSelfTest.Box(this,pSVar2,center_00,size_00,SStack_58,method_00);
			pSVar2 = System_String.Concat(name,"_FinishR");
			fVar4 = fVar4 + 1.0;
			uVar10 = 0x40000000;
		}
		center_01.y = fVar6;
		center_01.x = fVar4;
		center_01.z = fVar8;
		size_01.y = 0.01;
		size_01.x = (float)uVar10;
		size_01.z = 4.0;
		Wardraft_Dev_HandSurfaceTapSelfTest.Box(this,pSVar2,center_01,size_01,rightTop,method_00);
		return;
	}

	private void OnPlayed(AudioSource s, SoundSet set)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		UnityEngine_Transform_o *__this_00;
		Wardraft_Audio_SoundSet_o **ppWVar3;
		Wardraft_Dev_HandSurfaceTapSelfTest_Heard_array *pWVar4;
		System_Collections_Generic_List_HandSurfaceTapSelfTest_Heard__o *__this_01;
		UnityEngine_Vector3_o UVar5;
		undefined1 auStack_88 [16];
		Wardraft_Audio_SoundSet_o *pWStack_78;
		undefined1 auStack_70 [16];
		Wardraft_Audio_SoundSet_o *pWStack_60;
		Wardraft_Dev_HandSurfaceTapSelfTest_Heard_o WStack_50;

		__this_01 = this.heard;
		if ((s != null) && (__this_00 = UnityEngine_Component.get_transform(s), __this_00 != null)) {
			UVar5 = UnityEngine_Transform.get_position(__this_00);
			auStack_88._0_8_ = UVar5._0_8_;
			auStack_88._12_4_ = 0;
			auStack_88._8_4_ = UVar5.z;
			pWStack_78 = set;
			func_0x026009b8(&pWStack_78,set);
			pMVar2 = Method_System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>_Add__;
			if (__this_01 != null) {
				auStack_70._8_8_ = auStack_88._8_8_;
				auStack_70._0_8_ = auStack_88._0_8_;
				pWStack_60 = pWStack_78;
				pWVar4 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pWVar4 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pWVar4.Length) {
						__this_01._size = uVar1 + 1;
						ppWVar3 = &pWVar4[(int)uVar1].set;
						*ppWVar3 = pWStack_78;
						*(undefined8 *)&pWVar4[(int)uVar1].pos.z = auStack_88._8_8_;
						pWVar4[(int)uVar1].pos.x = (float)auStack_88._0_4_;
						pWVar4[(int)uVar1].pos.y = (float)auStack_88._4_4_;
						func_0x026009b8(ppWVar3,0);
					}
					else {
						WStack_50._8_8_ = auStack_88._8_8_;
						WStack_50.pos.x = (float)auStack_88._0_4_;
						WStack_50.pos.y = (float)auStack_88._4_4_;
						WStack_50.set = pWStack_78;
						System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>.AddWithResize(__this_01,&WStack_50, *(MethodInfo_3608984 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private string Name(SoundSet set, SurfaceAudio lib)
	{
		int iVar1;
		System_String_o *pSVar2;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar3;
		System_String_o **ppSVar4;
		int iVar5;
		Wardraft_Audio_SurfaceAudio_Entry_o *pWVar6;
		Wardraft_Effects_SurfaceType_c *pWStack_38;
		undefined8 uStack_30;
		int iStack_28;

		if (set == null) {
			ppSVar4 = &"null";
		}
		else {
			if ((lib == null) || (pWVar3 = lib.surfaces, pWVar3 == null)) {
		LAB_029a8708:
				ThrowNullReferenceException();
			}
			iVar1 = (int)pWVar3.Length;
			if (0 < iVar1) {
				iVar5 = 0;
				do {
					if (iVar1 == iVar5) {
						ThrowIndexOutOfRangeException(this);
					}
					pWVar6 = pWVar3[iVar5];
					if (pWVar6 == null) goto LAB_029a8708;
					if (pWVar6.tap == set) {
						pWStack_38 = Wardraft_Effects_SurfaceType_TypeInfo;
						uStack_30 = 0xffffffffffffffff;
						iStack_28 = pWVar6.surface;
						pSVar2 = System_Enum.ToString(&pWStack_38);
						return pSVar2;
					}
					iVar5 = iVar5 + 1;
				} while (iVar1 != iVar5);
			}
			ppSVar4 = &"other";
		}
		return *ppSVar4;
	}

	[IteratorStateMachine(typeof(HandSurfaceTapSelfTest.<Test>d__25))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandSurfaceTapSelfTest_<Test>d__25_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static void HandsUp(Transform left, Transform right, float jx, float jz)
	{
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o value_01;

		if (left != null) {
			value.x = jx + -0.3;
			value.y = 0.2;
			value.z = jz + 0.25;
			UnityEngine_Transform.set_localPosition(left,value);
			if (right != null) {
				value_00.x = jx + 0.3;
				value_00.y = 0.2;
				value_00.z = jz + 0.25;
				UnityEngine_Transform.set_localPosition(right,value_00);
				value_01 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbfc90fdb) << 0x40));
				UnityEngine_Transform.set_localRotation(left,value_01);
				UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
				if (pcRam0000000005e1b358 == (code *)0x0) {
					pcRam0000000005e1b358 = (code *)func_0x026009d0(&UNK_0117696c /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b358)(right,&stack0xffffffffffffffd0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Finish()
	{
		int iVar1;
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		System_Text_StringBuilder_o *pSVar3;
		int iStack_24;

		Wardraft_Maps_MapBoundsGuard.ModeSuppressed = this.keepGuard;
		func_0x026009b8(Wardraft_Maps_MapBoundsGuard_TypeInfo.static_fields);
		iVar1 = this.failures;
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_HandSurfaceTapSelfTest._Failures_k__BackingField = iVar1;
		pSVar3 = this.report;
		pSVar2 = "ALL PASSED";
		if (this.failures != 0) {
			iStack_24 = this.failures;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
			pSVar2 = System_String.Format("{0} FAILED",arg0);
		}
		if (pSVar3 != null) {
			System_Text_StringBuilder.AppendLine(pSVar3,pSVar2);
			pSVar3 = this.report;
			if (pSVar3 != null) {
				pSVar2 =  (*(pSVar3.klass.vtable)._3_ToString.methodPtr) (pSVar3,(pSVar3.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandSurfaceTapSelfTest._LastReport_k__BackingField = pSVar2;
				func_0x026009b8(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields,pSVar2);
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar2 = Wardraft_Dev_HandSurfaceTapSelfTest. _LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar2);
				if ((Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandSurfaceTapSelfTest._Running_k__BackingField = false;
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GameObject__o *__this_00;
		System_Collections_Generic_List_HandSurfaceTapSelfTest_Heard__o *__this_01;
		MethodInfo *extraout_x1;

		this.trialsPerCase = 0x32;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.temp = __this_00;
		func_0x026009b8(&this.temp,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>_TypeInfo);
		System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>.ctor(__this_01,  Method_System_Collections_Generic_List<HandSurfaceTapSelfTest_Heard>__ctor__);
		this.heard = __this_01;
		func_0x026009b8(&this.heard,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Dev_HandSurfaceTapSelfTest_StaticFields *pWVar1;

		Wardraft_Dev_HandSurfaceTapSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields,"");
		pWVar1 = Wardraft_Dev_HandSurfaceTapSelfTest_TypeInfo.static_fields;
		(pWVar1.Site).x = 400.0;
		(pWVar1.Site).y = 160.0;
		(pWVar1.Site).z = 400.0;
		return;
	}
}

