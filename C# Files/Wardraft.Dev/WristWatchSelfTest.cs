// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class WristWatchSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1587
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WristWatchSelfTest <>4__this; // 0x20
	private HealthWatch <watch>5__2; // 0x28
	private PlayerModelRig <rig>5__3; // 0x30
	private Transform <ctrl>5__4; // 0x38
	private Vector3 <p0>5__5; // 0x40
	private Quaternion <q0>5__6; // 0x4C
	private SkinnedMeshRenderer <smr>5__7; // 0x60
	private Mesh <baked>5__8; // 0x68
	[TupleElementNames(new[] { "euler", "move", "what" })]
	private ValueTuple<Vector3, Vector3, string>[] <>7__wrap8; // 0x70
	private int <>7__wrap9; // 0x78
	[TupleElementNames(new[] { "euler", "move", "what" })]
	private ValueTuple<Vector3, Vector3, string> <pose>5__11; // 0x80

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
		Wardraft_Dev_WristWatchSelfTest_o *pWVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		bool bVar4;
		Wardraft_Combat_HealthWatch_o *pWVar5;
		UnityEngine_SkinnedMeshRenderer_o *pUVar6;
		UnityEngine_Mesh_o *__this_00;
		Wardraft_Player_ArmIK_o *pWVar7;
		UnityEngine_WaitForEndOfFrame_o *pUVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		Wardraft_Dev_WristWatchSelfTest_c *pWVar11;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Transform_o *pUVar13;
		System_Object_array *pSVar14;
		long lVar15;
		undefined8 uVar16;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		int iVar17;
		uint uVar18;
		UnityEngine_Vector3_StaticFields *pUVar19;
		ulong uVar20;
		System_ValueTuple_Vector3__Vector3__string__array *pSVar21;
		System_Text_StringBuilder_o *pSVar22;
		Wardraft_Dev_WristWatchSelfTest_o *__this_01;
		UnityEngine_Transform_o **ppUVar23;
		Wardraft_Player_PlayerModelRig_o **ppWVar24;
		Wardraft_Combat_HealthWatch_o **ppWVar25;
		UnityEngine_Transform_o *pUVar26;
		UnityEngine_Object_o *pUVar27;
		Wardraft_Player_PlayerModelRig_o *pWVar28;
		ulong uVar29;
		float *pfVar30;
		uint uVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o UVar48;
		UnityEngine_Vector3_o UVar49;
		UnityEngine_Vector3_o UVar50;
		UnityEngine_Quaternion_o UVar51;
		undefined1 auStack_280 [24];
		System_String_o *pSStack_268;
		float fStack_260;
		float fStack_25c;
		float fStack_258;
		float fStack_254;
		float fStack_250;
		float fStack_24c;
		float fStack_248;
		float fStack_244;
		undefined8 uStack_240;
		undefined8 uStack_238;
		undefined8 uStack_230;
		System_String_o *pSStack_228;
		undefined8 uStack_220;
		undefined8 uStack_218;
		undefined8 uStack_210;
		System_String_o *pSStack_208;
		undefined8 uStack_200;
		undefined8 uStack_1f8;
		undefined8 uStack_1f0;
		System_String_o *pSStack_1e8;
		undefined8 uStack_1e0;
		undefined8 uStack_1d8;
		undefined8 uStack_1d0;
		System_String_o *pSStack_1c8;
		undefined8 uStack_1c0;
		undefined8 uStack_1b8;
		undefined8 uStack_1b0;
		System_String_o *pSStack_1a8;
		undefined8 uStack_1a0;
		undefined8 uStack_198;
		undefined8 uStack_190;
		System_String_o *pSStack_188;
		undefined8 uStack_180;
		undefined8 uStack_178;
		undefined8 uStack_170;
		System_String_o *pSStack_168;
		undefined8 uStack_160;
		undefined8 uStack_158;
		undefined8 uStack_150;
		System_String_o *pSStack_148;
		undefined8 uStack_140;
		undefined8 uStack_138;
		undefined8 uStack_130;
		System_String_o *pSStack_128;
		undefined8 uStack_120;
		undefined8 uStack_118;
		undefined8 uStack_110;
		System_String_o *pSStack_108;
		undefined1 auStack_100 [32];
		undefined1 auStack_e0 [24];
		System_String_o *pSStack_c8;
		undefined8 uStack_c0;
		undefined8 uStack_b8;
		undefined8 uStack_b0;
		undefined8 uStack_a8;

		uStack_b8._0_4_ = 0.0;
		uStack_b8._4_4_ = 0.0;
		uStack_c0._0_4_ = 0.0;
		uStack_c0._4_4_ = 0.0;
		uStack_a8._0_4_ = 0.0;
		uStack_a8._4_4_ = 0.0;
		uStack_b0._0_4_ = 0.0;
		uStack_b0._4_4_ = 0.0;
		auStack_e0._8_4_ = 0.0;
		auStack_e0._12_4_ = 0.0;
		auStack_e0._0_4_ = 0.0;
		auStack_e0._4_4_ = 0.0;
		pSStack_c8 = 0x0;
		auStack_e0._16_4_ = 0.0;
		auStack_e0._20_4_ = 0.0;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_WristWatchSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) goto code_r0x02b91a18;
			__this_01.failures = 0;
			pSVar22 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
			System_Text_StringBuilder.ctor(pSVar22,"=== Wrist watch self-test ===\n");
			__this_01.report = pSVar22;
			func_0x026009b8(&__this_01.report,pSVar22);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<HealthWatch>__);
			ppWVar25 = &this._watch_5__2;
			*ppWVar25 = pWVar5;
			func_0x026009b8(ppWVar25,pWVar5);
			ppWVar24 = &this._rig_5__3;
			*ppWVar24 = 0x0;
			func_0x026009b8(ppWVar24,0);
			pSVar14 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<PlayerModelRig>__);
			if (pSVar14 == null) goto code_r0x02b91a18;
			uVar18 = (uint)pSVar14.Length;
			if (0 < (int)uVar18) {
				uVar31 = 0;
				do {
					if (uVar18 <= uVar31) goto code_r0x02b91a1c;
					pWVar28 = pSVar14[(int)uVar31];
					if (pWVar28 == null) goto code_r0x02b91a18;
					pUVar27 =  UnityEngine_Component.GetComponent<object>(pWVar28,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar27,null);
					if (bVar4) {
						if (pUVar27 == null) goto code_r0x02b91a18;
						if (*(char *)((long)&pUVar27[2].monitor + 4) != '\0') {
							*ppWVar24 = pWVar28;
							func_0x026009b8(ppWVar24,pWVar28);
						}
					}
					uVar18 = (uint)pSVar14.Length;
					uVar31 = uVar31 + 1;
				} while ((int)uVar31 < (int)uVar18);
			}
			pWVar5 = *ppWVar25;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pWVar5,null);
			if (!bVar4) {
				pWVar28 = *ppWVar24;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(pWVar28,null);
				if (!bVar4) {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					this.__1__state = 1;
					return true;
				}
			}
			Wardraft_Dev_WristWatchSelfTest.Check(__this_01,false,"needs the HealthWatch and a spawned local player model",in_x3);
			break;
		case 1:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar17 = 2;
			goto code_r0x02b919e0;
		case 2:
			this.__1__state = -1;
			if (this._rig_5__3 == null) goto code_r0x02b91a18;
			pUVar26 = Wardraft_Player_PlayerModelRig.HandController(this._rig_5__3,true);
			ppUVar23 = &this._ctrl_5__4;
			*ppUVar23 = pUVar26;
			func_0x026009b8(ppUVar23,pUVar26);
			if (*ppUVar23 == null) goto code_r0x02b91a18;
			UVar47 = UnityEngine_Transform.get_localPosition(*ppUVar23);
			pUVar26 = this._ctrl_5__4;
			(this._p0_5__5).x = UVar47.x;
			(this._p0_5__5).y = UVar47.y;
			(this._p0_5__5).z = UVar47.z;
			if (pUVar26 == null) goto code_r0x02b91a18;
			UVar51 = UnityEngine_Transform.get_localRotation(pUVar26);
			(this._q0_5__6).x = UVar51.x;
			(this._q0_5__6).y = UVar51.y;
			(this._q0_5__6).z = UVar51.z;
			(this._q0_5__6).w = UVar51.w;
			pSVar21 =  func_0x02600adc(System_ValueTuple<Vector3,_Vector3,_string>___TypeInfo,6);
			auStack_280._8_4_ = 0.0;
			auStack_280._12_4_ = 0.0;
			auStack_280._0_4_ = 0.0;
			auStack_280._4_4_ = 0.0;
			pSStack_268 = 0x0;
			auStack_280._16_4_ = 0.0;
			auStack_280._20_4_ = 0.0;
			FUN_03ced270(auStack_280,"rest", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			if (pSVar21 == null) goto code_r0x02b91a18;
			auStack_100._8_8_ = auStack_280._8_8_;
			auStack_100._0_8_ = auStack_280._0_8_;
			auStack_100._24_8_ = pSStack_268;
			auStack_100._16_8_ = auStack_280._16_8_;
			if ((int)pSVar21.Length == 0) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[0].Item1.z = auStack_280._8_8_;
			pSVar21[0].Item1.x = (float)auStack_280._0_4_;
			pSVar21[0].Item1.y = (float)auStack_280._4_4_;
			pSVar21[0].Item3 = pSStack_268;
			pSVar21[0].Item2.y = (float)auStack_280._16_4_;
			pSVar21[0].Item2.z = (float)auStack_280._20_4_;
			func_0x026009b8(&pSVar21[0].Item3,0);
			pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_118 = 0;
			uStack_120 = 0;
			pSStack_108 = 0x0;
			uStack_110 = 0;
			FUN_03ced270(0,0,0x42b40000,(pUVar19.zeroVector).x,(pUVar19.zeroVector).y, (pUVar19.zeroVector).z,&uStack_120,"wrist turned 90°", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			uStack_138 = uStack_118;
			uStack_140 = uStack_120;
			pSStack_128 = pSStack_108;
			uStack_130 = uStack_110;
			if ((uint)pSVar21.Length < 2) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[1].Item1.z = uStack_118;
			pSVar21[1].Item1.x = (float)(undefined4)uStack_120;
			pSVar21[1].Item1.y = (float)uStack_120._4_4_;
			pSVar21[1].Item3 = pSStack_108;
			pSVar21[1].Item2.y = (float)(undefined4)uStack_110;
			pSVar21[1].Item2.z = (float)uStack_110._4_4_;
			func_0x026009b8(&pSVar21[1].Item3,0);
			pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
			uStack_158 = 0;
			uStack_160 = 0;
			pSStack_148 = 0x0;
			uStack_150 = 0;
			FUN_03ced270(0,0,0xc2b40000,(pUVar19.zeroVector).x,(pUVar19.zeroVector).y, (pUVar19.zeroVector).z,&uStack_160,"wrist turned -90°", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			uStack_178 = uStack_158;
			uStack_180 = uStack_160;
			pSStack_168 = pSStack_148;
			uStack_170 = uStack_150;
			if ((uint)pSVar21.Length < 3) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[2].Item1.z = uStack_158;
			pSVar21[2].Item1.x = (float)(undefined4)uStack_160;
			pSVar21[2].Item1.y = (float)uStack_160._4_4_;
			pSVar21[2].Item3 = pSStack_148;
			pSVar21[2].Item2.y = (float)(undefined4)uStack_150;
			pSVar21[2].Item2.z = (float)uStack_150._4_4_;
			func_0x026009b8(&pSVar21[2].Item3,0);
			uStack_198 = 0;
			uStack_1a0 = 0;
			pSStack_188 = 0x0;
			uStack_190 = 0;
			FUN_03ced270(0xc2700000,0,0,0,0x3e99999a,0x3e4ccccd,&uStack_1a0,"arm raised, looking at the watch", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			uStack_1b8 = uStack_198;
			uStack_1c0 = uStack_1a0;
			pSStack_1a8 = pSStack_188;
			uStack_1b0 = uStack_190;
			if ((uint)pSVar21.Length < 4) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[3].Item1.z = uStack_198;
			pSVar21[3].Item1.x = (float)(undefined4)uStack_1a0;
			pSVar21[3].Item1.y = (float)uStack_1a0._4_4_;
			pSVar21[3].Item3 = pSStack_188;
			pSVar21[3].Item2.y = (float)(undefined4)uStack_190;
			pSVar21[3].Item2.z = (float)uStack_190._4_4_;
			func_0x026009b8(&pSVar21[3].Item3,0);
			uStack_1d8 = 0;
			uStack_1e0 = 0;
			pSStack_1c8 = 0x0;
			uStack_1d0 = 0;
			FUN_03ced270(0x42200000,0x41f00000,0,0x3e4ccccd,0xbe99999a,0x3e99999a,&uStack_1e0, "arm down / across",Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			uStack_1f8 = uStack_1d8;
			uStack_200 = uStack_1e0;
			pSStack_1e8 = pSStack_1c8;
			uStack_1f0 = uStack_1d0;
			if ((uint)pSVar21.Length < 5) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[4].Item1.z = uStack_1d8;
			pSVar21[4].Item1.x = (float)(undefined4)uStack_1e0;
			pSVar21[4].Item1.y = (float)uStack_1e0._4_4_;
			pSVar21[4].Item3 = pSStack_1c8;
			pSVar21[4].Item2.y = (float)(undefined4)uStack_1d0;
			pSVar21[4].Item2.z = (float)uStack_1d0._4_4_;
			func_0x026009b8(&pSVar21[4].Item3,0);
			uStack_218 = 0;
			uStack_220 = 0;
			pSStack_208 = 0x0;
			uStack_210 = 0;
			FUN_03ced270(0,0,0x43340000,0xbe4ccccd,0,0x3ecccccd,&uStack_220,"arm stretched out, palm up", Method_System_ValueTuple<Vector3,_Vector3,_string>__ctor__);
			uStack_238 = uStack_218;
			uStack_240 = uStack_220;
			pSStack_228 = pSStack_208;
			uStack_230 = uStack_210;
			if ((uint)pSVar21.Length < 6) goto code_r0x02b91a1c;
			*(undefined8 *)&pSVar21[5].Item1.z = uStack_218;
			pSVar21[5].Item1.x = (float)(undefined4)uStack_220;
			pSVar21[5].Item1.y = (float)uStack_220._4_4_;
			pSVar21[5].Item3 = pSStack_208;
			pSVar21[5].Item2.y = (float)(undefined4)uStack_210;
			pSVar21[5].Item2.z = (float)uStack_210._4_4_;
			func_0x026009b8(&pSVar21[5].Item3,0);
			if (this._rig_5__3 == null) goto code_r0x02b91a18;
			pUVar6 =  UnityEngine_Component.GetComponentInChildren<object>(this._rig_5__3,  Method_UnityEngine_Component_GetComponentInChildren<SkinnedMeshRenderer>__);
			this._smr_5__7 = pUVar6;
			func_0x026009b8();
			__this_00 = func_0x02600c80(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_00);
			this._baked_5__8 = __this_00;
			func_0x026009b8(&this._baked_5__8,__this_00);
			this.__7__wrap8 = pSVar21;
			func_0x026009b8(&this.__7__wrap8,pSVar21);
			uVar18 = 0;
			this.__7__wrap9 = 0;
			goto code_r0x02b91864;
		case 3:
			this.__1__state = -1;
			pUVar8 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo,method);
			UnityEngine_WaitForEndOfFrame.ctor(pUVar8);
			this.__2__current = pUVar8;
			func_0x026009b8(&this.__2__current,pUVar8);
			iVar17 = 4;
			goto code_r0x02b90e00;
		case 4:
			this.__1__state = -1;
			if (this._watch_5__2 == null) goto code_r0x02b91a18;
			pUVar26 = this._watch_5__2.watch;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar26,null);
			if (bVar4) {
		code_r0x02b90e6c:
				pSVar10 = System_String.Concat((this._pose_5__11).Item3,": watch not on the model's wrist");
				if (__this_01 == null) goto code_r0x02b91a18;
				Wardraft_Dev_WristWatchSelfTest.Check(__this_01,false,pSVar10,in_x3);
			}
			else {
				if (this._watch_5__2 == null) goto code_r0x02b91a18;
				if (this._watch_5__2._OnModelWrist_k__BackingField == false) goto code_r0x02b90e6c;
				if (((this._rig_5__3 == null) || (pWVar7 = Wardraft_Player_PlayerModelRig.Arm(this._rig_5__3,true), pWVar7 == null)) || (pWVar7.hand == null)) goto code_r0x02b91a18;
				UVar47 = UnityEngine_Transform.get_position(pWVar7.hand);
				if (pWVar7.foreArm == null) goto code_r0x02b91a18;
				UVar48 = UnityEngine_Transform.get_position(pWVar7.foreArm);
				fVar44 = UVar47.x - UVar48.x;
				fVar40 = UVar47.y - UVar48.y;
				fVar39 = UVar47.z - UVar48.z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar32 = SQRT(fVar39 * fVar39 + fVar44 * fVar44 + fVar40 * fVar40);
				if (fVar32 <= 1e-05) {
					pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar44 = (pUVar19.zeroVector).x;
					fVar40 = (pUVar19.zeroVector).y;
					fVar39 = (pUVar19.zeroVector).z;
				}
				else {
					fVar44 = fVar44 / fVar32;
					fVar40 = fVar40 / fVar32;
					fVar39 = fVar39 / fVar32;
				}
				if (this._rig_5__3 == null) goto code_r0x02b91a18;
				UVar51 = Wardraft_Player_PlayerModelRig.HandAnatomyRotation(this._rig_5__3,true);
				UVar47 = UnityEngine_Quaternion.op_Multiply(UVar51,UnityEngine_Vector3.leftVector);
				fVar43 = UVar47.z;
				fVar41 = UVar47.y;
				fVar32 = UVar47.x;
				fVar46 = fVar39 * fVar39 + fVar44 * fVar44 + fVar40 * fVar40;
				if (UnityEngine_Mathf.Epsilon <= fVar46) {
					fVar33 = fVar39 * fVar43 + fVar44 * fVar32 + fVar40 * fVar41;
					fVar32 = fVar32 - (fVar44 * fVar33) / fVar46;
					fVar41 = fVar41 - (fVar40 * fVar33) / fVar46;
					fVar43 = fVar43 - (fVar39 * fVar33) / fVar46;
				}
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar33 = SQRT(fVar43 * fVar43 + fVar32 * fVar32 + fVar41 * fVar41);
				if (fVar33 <= 1e-05) {
					pUVar19 = UnityEngine_Vector3_TypeInfo.static_fields;
					fVar32 = (pUVar19.zeroVector).x;
					fVar41 = (pUVar19.zeroVector).y;
					fVar43 = (pUVar19.zeroVector).z;
				}
				else {
					fVar32 = fVar32 / fVar33;
					fVar41 = fVar41 / fVar33;
					fVar43 = fVar43 / fVar33;
				}
				if (pUVar26 == null) goto code_r0x02b91a18;
				UVar47 = UnityEngine_Transform.get_position(pUVar26);
				if (pWVar7.hand == null) goto code_r0x02b91a18;
				UVar48 = UnityEngine_Transform.get_position(pWVar7.hand);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar49 = UnityEngine_Transform.get_position(pUVar26);
				if (pWVar7.foreArm == null) goto code_r0x02b91a18;
				UVar50 = UnityEngine_Transform.get_position(pWVar7.foreArm);
				fVar33 = UVar49.x - UVar50.x;
				fVar42 = UVar49.y - UVar50.y;
				fVar45 = UVar49.z - UVar50.z;
				if (UnityEngine_Mathf.Epsilon <= fVar46) {
					fVar34 = fVar39 * fVar45 + fVar44 * fVar33 + fVar40 * fVar42;
					fVar33 = fVar33 - (fVar44 * fVar34) / fVar46;
					fVar42 = fVar42 - (fVar40 * fVar34) / fVar46;
					fVar45 = fVar45 - (fVar39 * fVar34) / fVar46;
				}
				UVar49 = UnityEngine_Transform.get_up(pUVar26);
				pUVar27 = this._smr_5__7;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar27,null);
				if (bVar4) {
					if (this._smr_5__7 == null) goto code_r0x02b91a18;
					in_x3 = 0x0;
					UnityEngine_SkinnedMeshRenderer.BakeMesh(this._smr_5__7,this._baked_5__8,true);
					if (this._baked_5__8 == null) goto code_r0x02b91a18;
					pUVar12 = UnityEngine_Mesh.get_vertices(this._baked_5__8);
					if ((this._smr_5__7 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._smr_5__7), pUVar13 == null)) goto code_r0x02b91a18;
					UVar50 = UnityEngine_Transform.get_position(pUVar13);
					if ((this._smr_5__7 == null) || (pUVar13 = UnityEngine_Component.get_transform(this._smr_5__7), pUVar13 == null)) goto code_r0x02b91a18;
					UVar51 = UnityEngine_Transform.get_rotation(pUVar13);
					UnityEngine_Matrix4x4.TRS(auStack_280,UVar50,UVar51, UnityEngine_Vector3.oneVector);
					auStack_e0._8_8_ = auStack_280._8_8_;
					auStack_e0._0_8_ = auStack_280._0_8_;
					pSStack_c8 = pSStack_268;
					auStack_e0._16_8_ = auStack_280._16_8_;
					uStack_b8._0_4_ = fStack_258;
					uStack_b8._4_4_ = fStack_254;
					uStack_c0._0_4_ = fStack_260;
					uStack_c0._4_4_ = fStack_25c;
					uStack_a8._0_4_ = fStack_248;
					uStack_a8._4_4_ = fStack_244;
					uStack_b0._0_4_ = fStack_250;
					uStack_b0._4_4_ = fStack_24c;
					if (pUVar12 == null) goto code_r0x02b91a18;
					iVar17 = 0;
					if (0 < (int)pUVar12.Length) {
						uVar29 = 0;
						uVar20 = pUVar12.Length & 0xffffffff;
						pfVar30 = &pUVar12[0].z;
						do {
							if (uVar20 <= uVar29) goto code_r0x02b91a1c;
							uVar2 = ((pfVar30 + -2)).x;
							uVar3 = ((pfVar30 + -2)).y;
							UVar50.y = (float)uVar3;
							UVar50.x = (float)uVar2;
							UVar50.z = *pfVar30;
							UVar50 = UnityEngine_Matrix4x4.MultiplyPoint3x4(auStack_e0,UVar50);
							UVar50 = UnityEngine_Transform.InverseTransformPoint(pUVar26,UVar50);
							if ((-0.0045 < UVar50.y) && (UVar50.y < 0.03)) {
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (SQRT(UVar50.x * UVar50.x + UVar50.z * UVar50.z) < 0.019) {
									iVar17 = iVar17 + 1;
								}
							}
							uVar18 = (uint)pUVar12.Length;
							uVar20 = (ulong)uVar18;
							uVar29 = uVar29 + 1;
							pfVar30 = pfVar30 + 3;
						} while ((long)uVar29 < (long)(int)uVar18);
					}
				}
				else {
					iVar17 = 0;
				}
				fVar39 = UVar47.x - UVar48.x;
				fVar40 = UVar47.y - UVar48.y;
				fVar44 = UVar47.z - UVar48.z;
				fVar40 = SQRT(fVar44 * fVar44 + fVar39 * fVar39 + fVar40 * fVar40);
				fVar39 = fVar43 * UVar49.z + fVar32 * UVar49.x + fVar41 * UVar49.y;
				pWVar1 = __this_01;
				if (0.08 <= fVar40) {
					pWVar1 = 0x0;
				}
				if (0.08 <= fVar40) {
		code_r0x02b91640:
					bVar4 = false;
				}
				else {
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (SQRT(fVar33 * fVar33 + fVar42 * fVar42 + fVar45 * fVar45) <= 0.04) goto code_r0x02b91640;
					bVar4 = 0.95 < fVar39 && iVar17 == 0;
					__this_01 = pWVar1;
				}
				pSVar14 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar14 == null) goto code_r0x02b91a18;
				pSVar10 = (this._pose_5__11).Item3;
				if ((pSVar10 != null) && (lVar15 = func_0x02600b70(pSVar10,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) {
		code_r0x02b91a20:
					uVar16 = func_0x02600cac();
					FUN_02600b5c(uVar16,0);
				}
				if ((int)pSVar14.Length == 0) goto code_r0x02b91a1c;
				pSVar14[0] = pSVar10;
				func_0x026009b8(pSVar14.m_Items,pSVar10);
				auStack_280._0_4_ = fVar40 * 100.0;
				pIVar9 = func_0x02600b74(float_TypeInfo,auStack_280);
				if ((pIVar9 != null) && (lVar15 = func_0x02600b70(pIVar9,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b91a20;
				if ((uint)pSVar14.Length < 2) goto code_r0x02b91a1c;
				pSVar14[1] = pIVar9;
				func_0x026009b8(pSVar14.m_Items + 1,pIVar9);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uStack_120 = CONCAT44(uStack_120._4_4_, SQRT(fVar33 * fVar33 + fVar42 * fVar42 + fVar45 * fVar45) * 100.0);
				pIVar9 = func_0x02600b74(float_TypeInfo,&uStack_120);
				if ((pIVar9 != null) && (lVar15 = func_0x02600b70(pIVar9,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b91a20;
				if ((uint)pSVar14.Length < 3) goto code_r0x02b91a1c;
				pSVar14[2] = pIVar9;
				func_0x026009b8(pSVar14.m_Items + 2,pIVar9);
				uStack_160 = CONCAT44(uStack_160._4_4_,fVar39);
				pIVar9 = func_0x02600b74(float_TypeInfo,&uStack_160);
				if ((pIVar9 != null) && (lVar15 = func_0x02600b70(pIVar9,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b91a20;
				if ((uint)pSVar14.Length < 4) goto code_r0x02b91a1c;
				pSVar14[3] = pIVar9;
				func_0x026009b8(pSVar14.m_Items + 3,pIVar9);
				uStack_1a0 = CONCAT44(uStack_1a0._4_4_,iVar17);
				pIVar9 = func_0x02600b74(int_TypeInfo,&uStack_1a0);
				if ((pIVar9 != null) && (lVar15 = func_0x02600b70(pIVar9,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x02b91a20;
				if ((uint)pSVar14.Length < 5) goto code_r0x02b91a1c;
				pSVar14[4] = pIVar9;
				func_0x026009b8(pSVar14.m_Items + 4,pIVar9);
				pSVar10 = System_String.Format("{0}: on the wrist ({1:F1} cm), {2:F1} cm out from the bone, face out ({3:F2}), {4} arm vertices over it",pSVar14);
				if (__this_01 == null) goto code_r0x02b91a18;
				Wardraft_Dev_WristWatchSelfTest.Check(__this_01,bVar4,pSVar10,in_x3);
				*(undefined8 *)&(this._pose_5__11).Item1.z = 0;
				(this._pose_5__11).Item1.x = 0.0;
				(this._pose_5__11).Item1.y = 0.0;
				(this._pose_5__11).Item3 = 0x0;
				(this._pose_5__11).Item2.y = 0.0;
				(this._pose_5__11).Item2.z = 0.0;
			}
			uVar18 = this.__7__wrap9 + 1;
			this.__7__wrap9 = uVar18;
		code_r0x02b91864:
			pSVar21 = this.__7__wrap8;
			if (pSVar21 != null) {
				uVar31 = (uint)pSVar21.Length;
				if ((int)uVar18 < (int)uVar31) {
					if (uVar31 <= uVar18) {
		code_r0x02b91a1c:
						ThrowIndexOutOfRangeException();
					}
					fVar44 = pSVar21[(int)uVar18].Item1.x;
					fVar32 = pSVar21[(int)uVar18].Item1.y;
					pSVar10 = pSVar21[(int)uVar18].Item3;
					fVar39 = pSVar21[(int)uVar18].Item2.y;
					fVar40 = pSVar21[(int)uVar18].Item2.z;
					*(undefined8 *)&(this._pose_5__11).Item1.z = *(undefined8 *)&pSVar21[(int)uVar18].Item1.z;
					(this._pose_5__11).Item1.x = fVar44;
					(this._pose_5__11).Item1.y = fVar32;
					(this._pose_5__11).Item3 = pSVar10;
					(this._pose_5__11).Item2.y = fVar39;
					(this._pose_5__11).Item2.z = fVar40;
					func_0x026009b8(&(this._pose_5__11).Item3,0);
					if (this._ctrl_5__4 != null) {
						uVar35 = (this._p0_5__5).x;
						uVar36 = (this._p0_5__5).y;
						uVar37 = (this._pose_5__11).Item2.x;
						uVar38 = (this._pose_5__11).Item2.y;
						UVar47.z = (this._p0_5__5).z + (this._pose_5__11).Item2.z;
						UVar47.x = (float)uVar35 + (float)uVar37;
						UVar47.y = (float)uVar36 + (float)uVar38;
						UnityEngine_Transform.set_localPosition(this._ctrl_5__4,UVar47);
						pUVar26 = this._ctrl_5__4;
						fVar41 = (this._q0_5__6).x;
						fVar43 = (this._q0_5__6).y;
						fVar46 = (this._q0_5__6).z;
						fVar33 = (this._q0_5__6).w;
						UVar48.x = (this._pose_5__11).Item1.x * 0.017453292;
						UVar48.y = (this._pose_5__11).Item1.y * 0.017453292;
						UVar48.z = (this._pose_5__11).Item1.z * 0.017453292;
						UVar51 = UnityEngine_Quaternion.Internal_FromEulerRad(UVar48);
						fVar32 = UVar51.w;
						fVar44 = UVar51.z;
						fVar40 = UVar51.y;
						fVar39 = UVar51.x;
						if (pUVar26 != null) {
							UVar51.w = ((fVar33 * fVar32 - fVar41 * fVar39) - fVar43 * fVar40) - fVar46 * fVar44;
							UVar51.z = (fVar41 * fVar40 + fVar33 * fVar44 + fVar46 * fVar32) - fVar43 * fVar39;
							UVar51.y = (fVar46 * fVar39 + fVar33 * fVar40 + fVar43 * fVar32) - fVar41 * fVar44;
							UVar51.x = (fVar43 * fVar44 + fVar33 * fVar39 + fVar41 * fVar32) - fVar46 * fVar40;
							UnityEngine_Transform.set_localRotation(pUVar26,UVar51);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar17 = 3;
							goto code_r0x02b919e0;
						}
					}
				}
				else {
					this.__7__wrap8 = 0x0;
					func_0x026009b8(&this.__7__wrap8,0);
					if (this._ctrl_5__4 != null) {
						UnityEngine_Transform.set_localPosition(this._ctrl_5__4,this._p0_5__5);
						if (this._ctrl_5__4 != null) {
							UnityEngine_Transform.set_localRotation(this._ctrl_5__4,this._q0_5__6);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar17 = 5;
		code_r0x02b919e0:
							this.__1__state = iVar17;
							return true;
						}
					}
				}
			}
			goto code_r0x02b91a18;
		case 5:
			this.__1__state = -1;
			pUVar8 =  func_0x02600c80(UnityEngine_WaitForEndOfFrame_TypeInfo,method);
			UnityEngine_WaitForEndOfFrame.ctor(pUVar8);
			this.__2__current = pUVar8;
			func_0x026009b8(&this.__2__current,pUVar8);
			iVar17 = 6;
		code_r0x02b90e00:
			this.__1__state = iVar17;
			return true;
		case 6:
			this.__1__state = -1;
			if (__this_01 == null) goto code_r0x02b91a18;
			Wardraft_Dev_WristWatchSelfTest.RenderChecks(__this_01,this._watch_5__2,in_x2);
		}
		pSVar22 = __this_01.report;
		pSVar10 = "ALL PASSED";
		if ((float)__this_01.failures != 0.0) {
			auStack_280._0_4_ = __this_01.failures;
			pIVar9 = func_0x02600b74(int_TypeInfo,auStack_280);
			pSVar10 = System_String.Format("{0} FAILED",pIVar9);
		}
		if (pSVar22 != null) {
			System_Text_StringBuilder.AppendLine(pSVar22,pSVar10);
			pSVar22 = __this_01.report;
			if (pSVar22 != null) {
				pSVar10 =  (*(pSVar22.klass.vtable)._3_ToString.methodPtr) (pSVar22,(pSVar22.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField = pSVar10;
				func_0x026009b8(Wardraft_Dev_WristWatchSelfTest_TypeInfo.static_fields,pSVar10);
				iVar17 = __this_01.failures;
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Dev_WristWatchSelfTest_TypeInfo;
				Wardraft_Dev_WristWatchSelfTest._Failures_k__BackingField = iVar17;
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_Dev_WristWatchSelfTest_TypeInfo;
				}
				pSVar10 = pWVar11.static_fields._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar10);
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo);
				}
				Wardraft_Dev_WristWatchSelfTest._Running_k__BackingField = false;
				return false;
			}
		}
		code_r0x02b91a18:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_WristWatchSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class WristWatchSelfTest : MonoBehaviour // TypeDefIndex: 1588
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder report; // 0x20
	private int failures; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WristWatchSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_WristWatchSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WristWatchSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WristWatchSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_WristWatchSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_WristWatchSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_WristWatchSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_WristWatchSelfTest.Test(this,method);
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
		Wardraft_Dev_WristWatchSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_WristWatchSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(WristWatchSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_WristWatchSelfTest_<Test>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void RenderChecks(HealthWatch watch)
	{
		ulong *puVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		uint depth;
		byte bVar5;
		byte bVar6;
		char cVar7;
		int iVar8;
		bool bVar9;
		System_String_o *pSVar10;
		Wardraft_Dev_WristWatchSelfTest_StaticFields *pWVar11;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Texture2D_o *__this_01;
		long lVar13;
		UnityEngine_RenderTexture_o *__this_02;
		System_Array_o *array;
		long lVar14;
		long lVar15;
		UnityEngine_GameObject_o *pUVar16;
		UnityEngine_Color32_array *pUVar17;
		UnityEngine_Color32_array *pUVar18;
		long *plVar19;
		undefined8 uVar20;
		MethodInfo *method_00;
		int iVar21;
		uint uVar22;
		ulong uVar23;
		ulong uVar24;
		ulong uVar25;
		ulong uVar26;
		UnityEngine_Vector3_StaticFields *pUVar27;
		ulong uVar28;
		ulong uVar29;
		int iVar30;
		System_Text_StringBuilder_o *pSVar31;
		byte *pbVar32;
		UnityEngine_Transform_o *x;
		byte *pbVar33;
		int iVar34;
		UnityEngine_Transform_o *pUVar35;
		float value;
		float fVar36;
		float angle;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar41;
		float fVar43;
		float fVar44;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o UVar45;
		UnityEngine_Vector3_o UVar46;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o UVar47;
		UnityEngine_Vector3_o axis;
		uint uStack_a4;
		float fVar40;
		float fVar42;

		if (watch == null) goto LAB_02b9032c;
		pUVar35 = watch.watch;
		__this_00 = UnityEngine_Camera.get_main();
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar9 = UnityEngine_Object.op_Inequality(pUVar35,null);
		x = 0x0;
		if (bVar9) {
			if (pUVar35 == null) goto LAB_02b9032c;
			x = UnityEngine_Transform.Find(pUVar35,"Display");
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar9) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar9 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar9) {
				if ((__this_00 == null) || (pUVar12 = UnityEngine_Component.get_transform(__this_00), pUVar12 == null)) {
		LAB_02b9032c:
					ThrowNullReferenceException();
				}
				rotation = UnityEngine_Transform.get_rotation(pUVar12);
				pUVar12 = UnityEngine_Component.get_transform(__this_00);
				if (pUVar12 == null) goto LAB_02b9032c;
				position = UnityEngine_Transform.get_position(pUVar12);
				value = UnityEngine_Camera.get_fieldOfView(__this_00);
				__this_01 = func_0x02600c80(UnityEngine_Texture2D_TypeInfo);
				UnityEngine_Texture2D.ctor(__this_01,400,400,4,false);
				lVar13 = func_0x02600adc(int___TypeInfo,2);
				if (lVar13 == 0) goto LAB_02b9032c;
				iVar21 = (int)*(ulong *)(lVar13 + 0x18);
				if ((iVar21 == 0) || (*(undefined4 *)(lVar13 + 0x20) = 0x18, iVar21 == 1)) {
		LAB_02b90088:
					ThrowIndexOutOfRangeException();
				}
				*(undefined4 *)(lVar13 + 0x24) = 0x10;
				if (iVar21 < 1) {
					iVar30 = 0;
					iVar21 = 0;
				}
				else {
					uVar29 = 0;
					iVar21 = 0;
					iVar30 = 0;
					uVar23 = *(ulong *)(lVar13 + 0x18) & 0xffffffff;
					do {
						if (uVar23 <= uVar29) goto LAB_02b90088;
						depth = *(uint *)(lVar13 + uVar29 * 4 + 0x20);
						__this_02 =  func_0x02600c80(UnityEngine_RenderTexture_TypeInfo);
						method_00 = (ulong)depth;
						UnityEngine_RenderTexture.ctor(__this_02,400,400,depth);
						array = func_0x02600adc(float___TypeInfo,3);
						System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_D5E16E6C68A90175391129CAC21482B704B052101CBC9DFB20DD57BE2EDDA091);
						if (array == null) goto LAB_02b9032c;
						if (0 < (int)*(ulong *)(array + 0x18)) {
							uVar23 = 0;
							uVar24 = *(ulong *)(array + 0x18) & 0xffffffff;
							do {
								if (uVar24 <= uVar23) goto LAB_02b90088;
								fVar36 = *(float *)(array + uVar23 * 4 + 0x20);
								lVar14 = func_0x02600adc(float___TypeInfo,3);
								if (lVar14 == 0) goto LAB_02b9032c;
								uVar22 = (uint)*(ulong *)(lVar14 + 0x18);
								if ((uVar22 < 2) || (*(undefined4 *)(lVar14 + 0x24) = 0x41f00000, uVar22 == 2)) goto LAB_02b90088;
								*(undefined4 *)(lVar14 + 0x28) = 0x425c0000;
								if (0 < (int)uVar22) {
									uVar24 = 0;
									uVar25 = *(ulong *)(lVar14 + 0x18) & 0xffffffff;
									do {
										if (uVar25 <= uVar24) goto LAB_02b90088;
										angle = *(float *)(lVar14 + uVar24 * 4 + 0x20);
										lVar15 = func_0x02600adc(float___TypeInfo,3);
										if (lVar15 == 0) goto LAB_02b9032c;
										uVar22 = (uint)*(ulong *)(lVar15 + 0x18);
										if ((uVar22 < 2) || (*(undefined4 *)(lVar15 + 0x24) = 0x41c80000, uVar22 == 2)) goto LAB_02b90088;
										*(undefined4 *)(lVar15 + 0x28) = 0x42200000;
										if (0 < (int)uVar22) {
											uVar25 = 0;
											uVar26 = *(ulong *)(lVar15 + 0x18) & 0xffffffff;
											do {
												if (uVar26 <= uVar25) goto LAB_02b90088;
												if (pUVar35 == null) goto LAB_02b9032c;
												fVar44 = *(float *)(lVar15 + uVar25 * 4 + 0x20);
												UVar45 = UnityEngine_Transform.get_up(pUVar35);
												UVar46 = UnityEngine_Transform.get_right(pUVar35);
												if ((System_Math_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar37 = UVar45.y * UVar46.z - UVar45.z * UVar46.y;
												fVar39 = UVar45.z * UVar46.x - UVar45.x * UVar46.z;
												fVar38 = UVar45.x * UVar46.y - UVar45.y * UVar46.x;
												fVar41 = SQRT(fVar38 * fVar38 + fVar37 * fVar37 + fVar39 * fVar39);
												if (fVar41 <= 1e-05) {
													pUVar27 = UnityEngine_Vector3_TypeInfo.static_fields;
													fVar37 = (pUVar27.zeroVector).x;
													fVar39 = (pUVar27.zeroVector).y;
													fVar38 = (pUVar27.zeroVector).z;
												}
												else {
													fVar37 = fVar37 / fVar41;
													fVar39 = fVar39 / fVar41;
													fVar38 = fVar38 / fVar41;
												}
												UVar46 = UnityEngine_Transform.get_right(pUVar35);
												UVar47 = UnityEngine_Quaternion.AngleAxis(angle,UVar46);
												UVar45 = UnityEngine_Quaternion.op_Multiply(UVar47,UVar45);
												UnityEngine_Camera.set_fieldOfView(__this_00,90.0);
												pUVar12 = UnityEngine_Component.get_transform(__this_00);
												UVar46 = UnityEngine_Transform.get_position(pUVar35);
												if (pUVar12 == null) goto LAB_02b9032c;
												value_00.z = fVar36 * UVar45.z + UVar46.z;
												value_00.y = fVar36 * UVar45.y + UVar46.y;
												value_00.x = fVar36 * UVar45.x + UVar46.x;
												UnityEngine_Transform.set_position(pUVar12,value_00);
												pUVar12 = UnityEngine_Component.get_transform(__this_00);
												axis.y = fVar39;
												axis.x = fVar37;
												axis.z = fVar38;
												UVar47 = UnityEngine_Quaternion.AngleAxis(fVar44,axis);
												fVar42 = UVar47.w;
												fVar40 = UVar47.z;
												fVar41 = UVar47.y;
												fVar44 = UVar47.x;
												UVar46.x = -UVar45.x;
												UVar46.y = -UVar45.y;
												UVar46.z = -UVar45.z;
												UVar45.y = fVar39;
												UVar45.x = fVar37;
												UVar45.z = fVar38;
												UVar47 = UnityEngine_Quaternion.LookRotation(UVar46,UVar45);
												fVar43 = UVar47.w;
												fVar39 = UVar47.z;
												fVar38 = UVar47.y;
												fVar37 = UVar47.x;
												if (((pUVar12 == null) || (UVar47.w = ((fVar42 * fVar43 - fVar44 * fVar37) - fVar41 * fVar38) - fVar40 * fVar39, UVar47.z = (fVar44 * fVar38 + fVar42 * fVar39 + fVar40 * fVar43) - fVar41 * fVar37, UVar47.y = (fVar40 * fVar37 + fVar42 * fVar38 + fVar41 * fVar43) - fVar44 * fVar39, UVar47.x = (fVar41 * fVar39 + fVar42 * fVar37 + fVar44 * fVar43) - fVar40 * fVar38, UnityEngine_Transform.set_rotation(pUVar12,UVar47), x == null)) || (pUVar16 = UnityEngine_Component.get_gameObject(x), pUVar16 == null)) goto LAB_02b9032c;
												UnityEngine_GameObject.SetActive(pUVar16,true);
												if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pUVar17 = Wardraft_Dev_WristWatchSelfTest.Shot(__this_00,__this_02,__this_01,method_00);
												pUVar16 = UnityEngine_Component.get_gameObject(x);
												if (pUVar16 == null) goto LAB_02b9032c;
												UnityEngine_GameObject.SetActive(pUVar16,false);
												pUVar18 = Wardraft_Dev_WristWatchSelfTest.Shot(__this_00,__this_02,__this_01,method_00);
												pUVar16 = UnityEngine_Component.get_gameObject(x);
												if ((pUVar16 == null) || (UnityEngine_GameObject.SetActive(pUVar16,true), pUVar17 == null)) goto LAB_02b9032c;
												if ((int)pUVar17.Length < 1) {
													iVar34 = 0;
												}
												else {
													iVar34 = 0;
													uVar26 = 0;
													uVar28 = pUVar17.Length & 0xffffffff;
													pbVar33 = (byte *)((long)&pUVar18[0].rgba + 2);
													pbVar32 = (byte *)((long)&pUVar17[0].rgba + 2);
													do {
														if (uVar28 <= uVar26) goto LAB_02b90088;
														if (pUVar18 == null) goto LAB_02b9032c;
														if ((uint)pUVar18.Length <= uVar26) goto LAB_02b90088;
														bVar5 = pbVar32[-2];
														bVar6 = pbVar33[-2];
														iVar8 = (uint)bVar5 - (uint)bVar6;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														iVar2 = -iVar8;
														if (-1 < iVar8) {
															iVar2 = iVar8;
														}
														if (((uint)pUVar17.Length <= uVar26) || ((uint)pUVar18.Length <= uVar26)) goto LAB_02b90088;
														bVar5 = pbVar32[-1];
														bVar6 = pbVar33[-1];
														iVar8 = (uint)bVar5 - (uint)bVar6;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														iVar3 = -iVar8;
														if (-1 < iVar8) {
															iVar3 = iVar8;
														}
														if (((uint)pUVar17.Length <= uVar26) || ((uint)pUVar18.Length <= uVar26)) goto LAB_02b90088;
														bVar5 = *pbVar32;
														bVar6 = *pbVar33;
														iVar8 = (uint)bVar5 - (uint)bVar6;
														if ((System_Math_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														uVar22 = (uint)pUVar17.Length;
														uVar28 = (ulong)uVar22;
														iVar4 = -iVar8;
														if (-1 < iVar8) {
															iVar4 = iVar8;
														}
														uVar26 = uVar26 + 1;
														pbVar33 = pbVar33 + 4;
														if (0x1e < (uint)(iVar3 + iVar2 + iVar4)) {
															iVar34 = iVar34 + 1;
														}
														pbVar32 = pbVar32 + 4;
													} while ((long)uVar26 < (long)(int)uVar22);
												}
												if (iVar34 < 0xc) {
													iVar30 = iVar30 + 1;
												}
												if (iVar34 < 0x7fffffff) {
													plVar19 = (long *)func_0x02600adc(object___TypeInfo,4);
													uStack_a4 = depth;
													pSVar10 = func_0x02600b74(int_TypeInfo,&uStack_a4);
													if (plVar19 == (long *)0x0) goto LAB_02b9032c;
													if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,*(undefined8 *)(*plVar19 + 0x40)), lVar13 == 0)) goto LAB_02b90338;
													if ((int)plVar19[3] == 0) goto LAB_02b90088;
													pWVar11 = (Wardraft_Dev_WristWatchSelfTest_StaticFields *)(plVar19 + 4);
													pWVar11._LastReport_k__BackingField = pSVar10;
													goto code_r0x026009b8;
												}
												uVar26 = (ulong)*(uint *)(lVar15 + 0x18);
												uVar25 = uVar25 + 1;
												iVar21 = iVar21 + 1;
											} while ((long)uVar25 < (long)(int)*(uint *)(lVar15 + 0x18));
										}
										uVar24 = uVar24 + 1;
										uVar25 = (ulong)*(uint *)(lVar14 + 0x18);
									} while ((long)uVar24 < (long)(int)*(uint *)(lVar14 + 0x18));
								}
								uVar23 = uVar23 + 1;
								uVar24 = (ulong)*(uint *)(array + 0x18);
							} while ((long)uVar23 < (long)(int)*(uint *)(array + 0x18));
						}
						if (__this_02 == null) goto LAB_02b9032c;
						UnityEngine_RenderTexture.Release(__this_02);
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.Destroy(__this_02);
						uVar23 = (ulong)*(uint *)(lVar13 + 0x18);
						uVar29 = uVar29 + 1;
					} while ((long)uVar29 < (long)(int)*(uint *)(lVar13 + 0x18));
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(__this_01);
				pUVar35 = UnityEngine_Component.get_transform(__this_00);
				if (pUVar35 == null) goto LAB_02b9032c;
				UnityEngine_Transform.SetPositionAndRotation(pUVar35,position,rotation);
				UnityEngine_Camera.set_fieldOfView(__this_00,value);
				plVar19 = (long *)func_0x02600adc(object___TypeInfo,4);
				uStack_a4 = iVar21 - iVar30;
				pSVar10 = func_0x02600b74(int_TypeInfo,&uStack_a4);
				if (plVar19 == (long *)0x0) goto LAB_02b9032c;
				if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,*(undefined8 *)(*plVar19 + 0x40)), lVar13 == 0)) {
		LAB_02b90338:
					uVar20 = func_0x02600cac();
					FUN_02600b5c(uVar20,0);
				}
				if ((int)plVar19[3] == 0) goto LAB_02b90088;
				pWVar11 = (Wardraft_Dev_WristWatchSelfTest_StaticFields *)(plVar19 + 4);
				pWVar11._LastReport_k__BackingField = pSVar10;
				goto code_r0x026009b8;
			}
		}
		pSVar10 = "render check needs the main camera + the watch display";
		pSVar31 = this.report;
		pSVar10 = System_String.Concat("  FAIL  ",pSVar10);
		if (pSVar31 != null) {
			System_Text_StringBuilder.AppendLine(pSVar31,pSVar10);
			this.failures = this.failures + 1;
			pSVar31 = this.report;
			if (pSVar31 != null) {
				pSVar10 =  (*(pSVar31.klass.vtable)._3_ToString.methodPtr) (pSVar31,(pSVar31.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_WristWatchSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_WristWatchSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField = pSVar10;
				pWVar11 = Wardraft_Dev_WristWatchSelfTest_TypeInfo.static_fields;
		code_r0x026009b8:
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar11 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar7 = '\x01';
						bVar9 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar9) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar11 >> 0xc & 0x3f);
							cVar7 = ExclusiveMonitorsStatus();
						}
					} while (cVar7 != '\0');
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private static Color32[] Shot(Camera cam, RenderTexture rt, Texture2D tex)
	{
		undefined1 auVar1 [16];
		int iVar2;
		int iVar3;
		UnityEngine_RenderTexture_o *pUVar4;
		UnityEngine_Color32_array *pUVar5;

		if (cam != null) {
			pUVar4 = UnityEngine_Camera.get_targetTexture(cam);
			UnityEngine_Camera.set_targetTexture(cam,rt);
			UnityEngine_Camera.Render(cam);
			UnityEngine_Camera.set_targetTexture(cam,pUVar4);
			pUVar4 = UnityEngine_RenderTexture.get_active();
			UnityEngine_RenderTexture.set_active(rt);
			if (rt != null) {
				iVar2 = (*(rt.klass.vtable)._4_get_width.methodPtr) (rt,(rt.klass.vtable)._4_get_width.method);
				iVar3 = (*(rt.klass.vtable)._6_get_height.methodPtr) (rt,(rt.klass.vtable)._6_get_height.method);
				if (tex != null) {
					auVar1._4_4_ = (float)iVar3;
					auVar1._0_4_ = (float)iVar2;
					auVar1._8_8_ = 0;
					UnityEngine_Texture2D.ReadPixels(tex,(UnityEngine_Rect_o)(auVar1 << 0x40),0,0);
					UnityEngine_Texture2D.Apply(tex);
					UnityEngine_RenderTexture.set_active(pUVar4);
					if (pcRam0000000005e1a858 == (code *)0x0) {
						pcRam0000000005e1a858 = (code *)func_0x026009d0(&UNK_011613ff /* constant table: int[] {1953066581, 1735279993, 778399337, 1954047316} */,0);
					}
					pUVar5 = (*pcRam0000000005e1a858)(tex,0);
					return pUVar5;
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_WristWatchSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_WristWatchSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_WristWatchSelfTest_TypeInfo.static_fields;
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

