// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class SeveredHeadStaySelfTest.<Test>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1460
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SeveredHeadStaySelfTest <>4__this; // 0x20
	private bool <legacyWas>5__2; // 0x28
	private GameObject <hostA>5__3; // 0x30
	private GameObject <hostB>5__4; // 0x38
	private GoreHeadView <view>5__5; // 0x40
	private Transform <boneA>5__6; // 0x48
	private GoreSettings <s>5__7; // 0x50
	private GoreHit <hit>5__8; // 0x58
	private ulong <mask>5__9; // 0x60
	private float <t0>5__10; // 0x68
	private Vector3 <p0>5__11; // 0x6C
	private ulong <mask2>5__12; // 0x78
	private Rigidbody <lh>5__13; // 0x80
	private Vector3 <farP>5__14; // 0x88
	private bool <took>5__15; // 0x94
	private GoreHeadView <viewB>5__16; // 0x98
	private Vector3 <target>5__17; // 0xA0
	private bool <tookB>5__18; // 0xAC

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
		System_String_o *pSVar3;
		Wardraft_Dev_SeveredHeadStaySelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Text_StringBuilder_o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		int *piVar7;
		Wardraft_Dev_SeveredHeadStaySelfTest_o *pWVar8;

		if ((this.__1__state != -3) && (8 < this.__1__state - 1U)) {
			return;
		}
		this.__1__state = -1;
		pWVar8 = this.__4__this;
		bVar2 = this._legacyWas_5__2;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Combat_Gore_GoreHeadView.RestPoseAlways = bVar2;
		pUVar6 = this._hostA_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._hostA_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar6);
		}
		pUVar6 = this._hostB_5__4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._hostB_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar6);
		}
		if (pWVar8 != null) {
			pUVar6 = pWVar8.floor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				pUVar6 = pWVar8.floor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar6);
			}
			piVar7 = &pWVar8.failures;
			pSVar5 = pWVar8.r;
			pSVar3 = "ALL PASS";
			if (*piVar7 != 0) {
				pSVar3 = System_Int32.ToString((int)piVar7);
				pSVar3 = System_String.Concat(pSVar3," FAILED");
			}
			if (pSVar5 != null) {
				System_Text_StringBuilder.AppendLine(pSVar5,pSVar3);
				pSVar5 = pWVar8.r;
				if (pSVar5 != null) {
					pSVar3 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField = pSVar3;
					func_0x026009b8(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields,pSVar3);
					iVar1 = *piVar7;
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo;
					Wardraft_Dev_SeveredHeadStaySelfTest._Failures_k__BackingField = iVar1;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo;
					}
					pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField = false;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		bool bVar1;
		bool bVar2;
		System_Text_StringBuilder_o *__this_00;
		Wardraft_Combat_Gore_GoreHeadAsset_o *x;
		UnityEngine_Rigidbody_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		System_Object_array *args;
		long lVar9;
		ulonglong uVar10;
		UnityEngine_GameObject_o *pUVar11;
		Wardraft_Combat_Gore_GoreSettings_o *pWVar12;
		Wardraft_Combat_Gore_GoreHit_o WVar13;
		Il2CppObject *arg2;
		undefined8 uVar14;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_13;
		MethodInfo *extraout_x1_14;
		MethodInfo *extraout_x1_15;
		MethodInfo *extraout_x1_16;
		MethodInfo *extraout_x1_17;
		MethodInfo *extraout_x1_18;
		MethodInfo *extraout_x1_19;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_20;
		MethodInfo *extraout_x1_21;
		MethodInfo *extraout_x1_22;
		MethodInfo *in_x3;
		MethodInfo *pMVar15;
		undefined1 uVar16;
		Wardraft_Combat_Gore_GoreHeadView_StaticFields *pWVar17;
		UnityEngine_Vector3_StaticFields *pUVar18;
		Wardraft_Dev_SeveredHeadStaySelfTest_StaticFields *pWVar19;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar20;
		int iVar21;
		Wardraft_Dev_SeveredHeadStaySelfTest_o *__this_01;
		ulonglong mask;
		Wardraft_Combat_Gore_GoreHeadView_o *pWVar22;
		UnityEngine_GameObject_o **ppUVar23;
		byte bVar24;
		char cVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o at;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar38;
		undefined1 auVar39 [16];
		UnityEngine_Vector3_o headLocalPoint;
		UnityEngine_Vector3_o headLocalPoint_00;
		undefined1 auStack_c8 [4];
		float fStack_c4;
		ulonglong uStack_c0;
		ulonglong uStack_b8;
		float fStack_b0;
		undefined8 uStack_a8;
		Wardraft_Dev_SeveredHeadStaySelfTest__Test_d__20_o **ppWStack_a0;
		UnityEngine_Transform_o *pUStack_98;
		Wardraft_Combat_Gore_GoreHit_o WStack_90;
		Wardraft_Dev_SeveredHeadStaySelfTest__Test_d__20_o *pWStack_88;

		pWStack_88 = this;
		ppWStack_a0 = &pWStack_88;
		pUStack_98 = 0x0;
		WStack_90.kind = 0;
		WStack_90.energy = 0;
		WStack_90.px = 0;
		WStack_90.py = 0;
		WStack_90.pz = 0;
		WStack_90.dx = 0;
		WStack_90.dy = 0;
		WStack_90.dz = 0;
		uStack_a8 = 0;
		if (9 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField = true;
			__this_01.failures = 0;
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00,"=== v58 C3 severed head stays self-test ===\n");
			__this_01.r = __this_00;
			func_0x026009b8(&__this_01.r,__this_00);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_Combat_Gore_GoreHeadView_TypeInfo.static_fields;
			pWStack_88._legacyWas_5__2 = pWVar17.RestPoseAlways;
			pWVar17.RestPoseAlways = false;
			pWStack_88._hostA_5__3 = 0x0;
			func_0x026009b8(&pWStack_88._hostA_5__3,0);
			pWStack_88._hostB_5__4 = 0x0;
			func_0x026009b8(&pWStack_88._hostB_5__4,0);
			pWStack_88.__1__state = -3;
			x = Wardraft_Combat_Gore_GoreHeadAsset.Get();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (bVar1) {
				Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,false,"GoreHeadAsset exists",in_x3);
				pMVar15 = extraout_x1_00;
		code_r0x02b12aa4:
				Wardraft_Dev_SeveredHeadStaySelfTest_<Test>d__20.<>m__Finally1(pWStack_88,pMVar15);
				return false;
			}
			pUVar11 = UnityEngine_GameObject.CreatePrimitive(3);
			ppUVar23 = &__this_01.floor;
			*ppUVar23 = pUVar11;
			func_0x026009b8(ppUVar23);
			UnityEngine_Object.set_name(*ppUVar23,"V58HeadFloor");
			UnityEngine_GameObject.set_layer(*ppUVar23,0);
			pUVar4 = UnityEngine_GameObject.get_transform(*ppUVar23);
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields;
			uVar28 = (pWVar19.Origin).x;
			uVar29 = (pWVar19.Origin).y;
			fVar34 = (pWVar19.Origin).z;
			pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
			uVar26 = (pUVar18.downVector).x;
			uVar27 = (pUVar18.downVector).y;
			value.z = fVar34 + (pUVar18.downVector).z * 0.5;
			value.x = (float)uVar28 + (float)uVar26 * 0.5;
			value.y = (float)uVar29 + (float)uVar27 * 0.5;
			UnityEngine_Transform.set_position(pUVar4,value);
			pUVar4 = UnityEngine_GameObject.get_transform(*ppUVar23);
			value_00.z = 40.0;
			value_00.x = 40.0;
			value_00.y = 1.0;
			UnityEngine_Transform.set_localScale(pUVar4,value_00);
			pUVar8 =  UnityEngine_GameObject.GetComponent<object>(*ppUVar23, Method_UnityEngine_GameObject_GetComponent<Renderer>__);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar1) {
				UnityEngine_Renderer.set_enabled(pUVar8,false);
			}
			if ((UnityEngine_Physics_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Physics.SyncTransforms();
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar22 = Wardraft_Dev_SeveredHeadStaySelfTest.MakeBody("V58HeadBodyA", Wardraft_Dev_SeveredHeadStaySelfTest.Origin, &pWStack_88._boneA_5__6,&pWStack_88._hostA_5__3,in_x3);
			pWStack_88._view_5__5 = pWVar22;
			func_0x026009b8();
			pWVar12 = Wardraft_Combat_Gore_GoreSettings.Get();
			pWStack_88._s_5__7 = pWVar12;
			func_0x026009b8();
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar20 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			fVar34 = (pWVar20.Center).x;
			fVar32 = (pWVar20.Center).y;
			fVar30 = (pWVar20.Center).z;
			headLocalPoint_00.x = fVar34 + 0.0;
			headLocalPoint_00.y = fVar32 + 0.0;
			headLocalPoint_00.z = fVar30 + -0.09;
			WVar13 = Wardraft_Combat_Gore_GoreHit.Make(1,200.0,headLocalPoint_00, UnityEngine_Vector3.forwardVector);
			pWStack_88._hit_5__8 = WVar13;
			uVar10 = Wardraft_Combat_Gore_HeadGore.Apply(0,&pWStack_88._hit_5__8,pWStack_88._s_5__7);
			pWStack_88._mask_5__9 = uVar10;
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_88._view_5__5,uVar10,&pWStack_88._hit_5__8,false);
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._view_5__5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar1) {
				cVar25 = pWStack_88._view_5__5._ShotOff_k__BackingField;
			}
			else {
				cVar25 = '\0';
			}
			uStack_b8 = pWStack_88._mask_5__9;
			pIVar5 = func_0x02600b74(ulong_TypeInfo,&uStack_b8);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,pWStack_88._view_5__5._ShotOff_k__BackingField);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._view_5__5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			fStack_c4 = (float)CONCAT31(fStack_c4._1_3_,bVar1);
			arg2 = func_0x02600b74(bool_TypeInfo,&fStack_c4);
			pSVar7 = System_String.Format("setup: a .50 head shot pops the head off (mask {0:X}, shot off {1}, loose {2})",pIVar5,pIVar6,arg2);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,cVar25 != '\0',pSVar7,arg2);
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._view_5__5);
			bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
			pMVar15 = extraout_x1_22;
			if (bVar1) goto code_r0x02b12aa4;
			pWVar22 = pWStack_88._view_5__5;
			if (pWVar22.flying == false) {
				cVar25 = '\0';
			}
			else {
				cVar25 = pWVar22.thrownHere;
			}
			uStack_b8 = CONCAT71(uStack_b8._1_7_,pWVar22.flying);
			pIVar5 = func_0x02600b74(bool_TypeInfo,&uStack_b8);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,pWStack_88._view_5__5.thrownHere);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("setup: the head is thrown here (flying {0}, thrownHere {1})",pIVar5,pIVar6);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,cVar25 != '\0',pSVar7,pMVar15);
			fVar34 = UnityEngine_Time.get_time();
			pWStack_88._t0_5__10 = fVar34;
			this = pWStack_88;
			goto code_r0x02b119e0;
		case 1:
			this.__1__state = -3;
		code_r0x02b119e0:
			pWVar22 = this._view_5__5;
			if (((pWVar22.flying != false) || (pWVar22.dropping != false)) && (fVar34 = UnityEngine_Time.get_time(), fVar34 - pWStack_88._t0_5__10 < 4.0)) {
				pWStack_88.__2__current = 0x0;
				func_0x026009b8(&pWStack_88.__2__current,0);
				pWStack_88.__1__state = 1;
				return true;
			}
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = Wardraft_Combat_Gore_GoreHeadView.ClearSeconds;
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,fVar34 + 0.3);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 2;
			break;
		case 2:
			this.__1__state = -3;
			pWVar22 = this._view_5__5;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_03;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,method);
			pWVar22 = pWStack_88._view_5__5;
			(pWStack_88._p0_5__11).x = UVar36.x;
			(pWStack_88._p0_5__11).y = UVar36.y;
			(pWStack_88._p0_5__11).z = UVar36.z;
			bVar1 = pWVar22.flying;
			uStack_b8._0_4_ = (pWStack_88._p0_5__11).x;
			uStack_b8._4_4_ = (pWStack_88._p0_5__11).y;
			fStack_b0 = (pWStack_88._p0_5__11).z;
			pIVar5 = func_0x02600b74(UnityEngine_Vector3_TypeInfo,&uStack_b8);
			fVar34 = (pWStack_88._p0_5__11).x;
			fVar32 = (pWStack_88._p0_5__11).y;
			fVar30 = (pWStack_88._p0_5__11).z;
			UVar36 = UnityEngine_Transform.get_position(pWStack_88._boneA_5__6);
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = fVar34 - UVar36.x;
			fVar32 = fVar32 - UVar36.y;
			fVar30 = fVar30 - UVar36.z;
			uStack_c0 = CONCAT44(uStack_c0._4_4_,SQRT(fVar30 * fVar30 + fVar34 * fVar34 + fVar32 * fVar32));
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_c0);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("setup: landed at {0:F2} ({1:F2} m from the neck)",pIVar5,pIVar6);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar1 == false,pSVar7,pMVar15);
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_88._view_5__5,pWStack_88._mask_5__9,&pWStack_88._hit_5__8,false);
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_88._view_5__5,pWStack_88._mask_5__9,&pWStack_88._hit_5__8,true);
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.3);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 3;
			break;
		case 3:
			this.__1__state = -3;
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(this._view_5__5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar1) {
				pWVar22 = pWStack_88._view_5__5;
				pMVar15 = extraout_x1_04;
				if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar15 = extraout_x1_05;
				}
				UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,pMVar15);
				fVar34 = (pWStack_88._p0_5__11).x;
				fVar32 = (pWStack_88._p0_5__11).y;
				fVar30 = (pWStack_88._p0_5__11).z;
				pMVar15 = extraout_x1_06;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar15 = extraout_x1_08;
				}
				fVar34 = UVar36.x - fVar34;
				fVar32 = UVar36.y - fVar32;
				fVar30 = UVar36.z - fVar30;
				bVar1 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30) < 0.5;
			}
			else {
				bVar1 = false;
				pMVar15 = extraout_x1_04;
			}
			pWVar22 = pWStack_88._view_5__5;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_19;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,pMVar15);
			fVar34 = (pWStack_88._p0_5__11).x;
			fVar32 = (pWStack_88._p0_5__11).y;
			fVar30 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = UVar36.x - fVar34;
			fVar32 = UVar36.y - fVar32;
			fVar30 = UVar36.z - fVar30;
			uStack_b8 = CONCAT44(uStack_b8._4_4_,SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30));
			pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._view_5__5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar8,null);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,bVar2);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("A. same hit re-applied (plain + forced): head moved {0:F3} m, loose {1}",pIVar5,pIVar6);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar1,pSVar7,pMVar15);
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar20 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
			fVar30 = (pWVar20.Center).x;
			fVar34 = (pWVar20.Center).y;
			fVar32 = (pWVar20.Center).z;
			headLocalPoint.x = fVar30 + 0.08;
			headLocalPoint.y = fVar34 + 0.0;
			headLocalPoint.z = fVar32 + 0.0;
			WStack_90 = Wardraft_Combat_Gore_GoreHit.Make(1,120.0,headLocalPoint, UnityEngine_Vector3.leftVector);
			mask = pWStack_88._mask_5__9;
			uVar10 = Wardraft_Combat_Gore_HeadGore.Apply(mask,&WStack_90,pWStack_88._s_5__7);
			uVar10 = Wardraft_Combat_Gore_HeadGore.Merge(mask,uVar10);
			pWStack_88._mask2_5__12 = uVar10;
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_88._view_5__5,uVar10,&WStack_90,false);
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.3);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 4;
			break;
		case 4:
			this.__1__state = -3;
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(this._view_5__5);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar1) {
				pWVar22 = pWStack_88._view_5__5;
				pMVar15 = extraout_x1_01;
				if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar15 = extraout_x1_02;
				}
				UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,pMVar15);
				fVar34 = (pWStack_88._p0_5__11).x;
				fVar32 = (pWStack_88._p0_5__11).y;
				fVar30 = (pWStack_88._p0_5__11).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = UVar36.x - fVar34;
				fVar32 = UVar36.y - fVar32;
				fVar30 = UVar36.z - fVar30;
				bVar1 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30) < 0.5;
			}
			else {
				bVar1 = false;
			}
			args = func_0x02600adc(object___TypeInfo,4);
			uStack_b8 = pWStack_88._mask_5__9;
			pIVar5 = func_0x02600b74(ulong_TypeInfo,&uStack_b8);
			args[0] = pIVar5;
			func_0x026009b8(args.m_Items,pIVar5);
			uStack_c0 = pWStack_88._mask2_5__12;
			pIVar5 = func_0x02600b74(ulong_TypeInfo,&uStack_c0);
			args[1] = pIVar5;
			func_0x026009b8(args.m_Items + 1,pIVar5);
			pWVar22 = pWStack_88._view_5__5;
			pMVar15 = extraout_x1_17;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_18;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,pMVar15);
			fVar34 = (pWStack_88._p0_5__11).x;
			fVar32 = (pWStack_88._p0_5__11).y;
			fVar30 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = UVar36.x - fVar34;
			fVar32 = UVar36.y - fVar32;
			fVar30 = UVar36.z - fVar30;
			fStack_c4 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30);
			pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_c4);
			args[2] = pIVar5;
			func_0x026009b8(args.m_Items + 2,pIVar5);
			auStack_c8[0] = pWStack_88._view_5__5.flying;
			pIVar5 = func_0x02600b74(bool_TypeInfo,auStack_c8);
			args[3] = pIVar5;
			func_0x026009b8(args.m_Items + 3,pIVar5);
			pSVar7 = System_String.Format("B. a later hit merged ({0:X} -> {1:X}): head moved {2:F3} m, flying again {3}",args);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar1,pSVar7,in_x3);
			Wardraft_Combat_Gore_GoreHeadView.SettleAtFinalPose(pWStack_88._view_5__5);
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.8);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 5;
			break;
		case 5:
			this.__1__state = -3;
			pWVar22 = this._view_5__5;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_13;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,method);
			fVar32 = (pWStack_88._p0_5__11).x;
			fVar30 = (pWStack_88._p0_5__11).y;
			fVar34 = (pWStack_88._p0_5__11).z;
			pMVar15 = extraout_x1_14;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_16;
			}
			UVar37 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWStack_88._view_5__5,pMVar15);
			fVar31 = (pWStack_88._p0_5__11).x;
			fVar33 = (pWStack_88._p0_5__11).y;
			fVar35 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = UVar37.x - fVar31;
			fVar33 = UVar37.y - fVar33;
			fVar35 = UVar37.z - fVar35;
			uStack_b8 = CONCAT44(uStack_b8._4_4_,SQRT(fVar31 * fVar31 + fVar33 * fVar33 + fVar35 * fVar35));
			pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pSVar7 = System_String.Format("C. final pose locked (settle): head moved {0:F3} m",pIVar5);
			fVar32 = UVar36.x - fVar32;
			fVar30 = UVar36.y - fVar30;
			fVar34 = UVar36.z - fVar34;
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,SQRT(fVar32 * fVar32 + fVar30 * fVar30 + fVar34 * fVar34) < 0.5,pSVar7, in_x3);
			pUVar3 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._view_5__5);
			pWStack_88._lh_5__13 = pUVar3;
			func_0x026009b8();
			UVar36 = UnityEngine_Rigidbody.get_position(pWStack_88._lh_5__13);
			fVar34 = UVar36.x + 1.5;
			pUVar3 = pWStack_88._lh_5__13;
			fVar32 = UVar36.y + 0.0;
			fVar30 = UVar36.z + 0.0;
			(pWStack_88._farP_5__14).x = fVar34;
			(pWStack_88._farP_5__14).y = fVar32;
			(pWStack_88._farP_5__14).z = fVar30;
			pWVar22 = pWStack_88._view_5__5;
			UVar38 = UnityEngine_Rigidbody.get_rotation(pUVar3);
			position.y = fVar32;
			position.x = fVar34;
			position.z = fVar30;
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.ApplyRestPose(pWVar22,position,UVar38);
			pWStack_88._took_5__15 = bVar1;
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.2);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 6;
			break;
		case 6:
			this.__1__state = -3;
			if (this._took_5__15 == false) {
				pWVar22 = this._view_5__5;
				if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method = extraout_x1_20;
				}
				UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,method);
				fVar34 = (pWStack_88._p0_5__11).x;
				fVar32 = (pWStack_88._p0_5__11).y;
				fVar30 = (pWStack_88._p0_5__11).z;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar34 = UVar36.x - fVar34;
				fVar32 = UVar36.y - fVar32;
				fVar30 = UVar36.z - fVar30;
				uVar16 = pWStack_88._took_5__15;
				bVar1 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30) < 0.5;
			}
			else {
				bVar1 = false;
				uVar16 = 1;
			}
			uStack_c0 = CONCAT71(uStack_c0._1_7_,uVar16);
			auVar39 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			pMVar15 = auVar39._8_8_;
			pWVar22 = pWStack_88._view_5__5;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_21;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,pMVar15);
			fVar34 = (pWStack_88._p0_5__11).x;
			fVar32 = (pWStack_88._p0_5__11).y;
			fVar30 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = UVar36.x - fVar34;
			fVar32 = UVar36.y - fVar32;
			fVar30 = UVar36.z - fVar30;
			uStack_b8 = CONCAT44(uStack_b8._4_4_,SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30));
			pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("D. network rest pose 1.5 m away REFUSED (taken {0}): head moved {1:F3} m",auVar39._0_8_,pIVar5);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar1,pSVar7,pMVar15);
			pUVar4 = UnityEngine_GameObject.get_transform(pWStack_88._hostA_5__3);
			UVar36 = UnityEngine_Transform.get_position(pUVar4);
			value_01.x = UVar36.x + 0.0;
			value_01.y = UVar36.y + 0.0;
			value_01.z = UVar36.z + 1.0;
			UnityEngine_Transform.set_position(pUVar4,value_01);
			pIVar5 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar5,0.5);
			pWStack_88.__2__current = pIVar5;
			func_0x026009b8(&pWStack_88.__2__current,pIVar5);
			iVar21 = 7;
			break;
		case 7:
			this.__1__state = -3;
			pWVar22 = this._view_5__5;
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_09;
			}
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWVar22,method);
			fVar32 = (pWStack_88._p0_5__11).x;
			fVar30 = (pWStack_88._p0_5__11).y;
			fVar34 = (pWStack_88._p0_5__11).z;
			pMVar15 = extraout_x1_10;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_12;
			}
			UVar37 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWStack_88._view_5__5,pMVar15);
			fVar31 = (pWStack_88._p0_5__11).x;
			fVar33 = (pWStack_88._p0_5__11).y;
			fVar35 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar31 = UVar37.x - fVar31;
			fVar33 = UVar37.y - fVar33;
			fVar35 = UVar37.z - fVar35;
			uStack_b8 = CONCAT44(uStack_b8._4_4_,SQRT(fVar31 * fVar31 + fVar33 * fVar33 + fVar35 * fVar35));
			pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pSVar7 = System_String.Format("E. body moved 1 m: head moved {0:F3} m",pIVar5);
			fVar32 = UVar36.x - fVar32;
			fVar30 = UVar36.y - fVar30;
			fVar34 = UVar36.z - fVar34;
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,SQRT(fVar32 * fVar32 + fVar30 * fVar30 + fVar34 * fVar34) < 0.5,pSVar7, in_x3);
			if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_Gore_GoreHeadView.RestPoseAlways = true;
			pWVar22 = pWStack_88._view_5__5;
			UVar36 = pWStack_88._farP_5__14;
			UVar38 = UnityEngine_Rigidbody.get_rotation(pWStack_88._lh_5__13);
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.ApplyRestPose(pWVar22,UVar36,UVar38);
			UVar36 = Wardraft_Dev_SeveredHeadStaySelfTest.HeadPos(pWStack_88._view_5__5,method_00);
			fVar34 = (pWStack_88._p0_5__11).x;
			fVar32 = (pWStack_88._p0_5__11).y;
			fVar30 = (pWStack_88._p0_5__11).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = UVar36.x - fVar34;
			fVar32 = UVar36.y - fVar32;
			fVar30 = UVar36.z - fVar30;
			Wardraft_Combat_Gore_GoreHeadView.RestPoseAlways = false;
			fVar34 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30);
			uStack_b8 = CONCAT44(uStack_b8._4_4_,fVar34);
			pIVar5 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pSVar7 = System_String.Format("G. fix-off detector: the pre-v58 rule teleports the thrown head {0:F2} m (the bug this test catches)",pIVar5);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar1 && 1.0 < fVar34,pSVar7,in_x3);
			if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar19 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields;
			at.x = (pWVar19.Origin).x + 5.0;
			at.y = (pWVar19.Origin).y + 0.0;
			at.z = (pWVar19.Origin).z + 0.0;
			pWVar22 = Wardraft_Dev_SeveredHeadStaySelfTest.MakeBody("V58HeadBodyB",at,&pUStack_98,&pWStack_88._hostB_5__4,in_x3);
			pWStack_88._viewB_5__16 = pWVar22;
			func_0x026009b8();
			Wardraft_Combat_Gore_GoreHeadView.Apply(pWStack_88._viewB_5__16,pWStack_88._mask_5__9,false);
			pWStack_88.__2__current = 0x0;
			func_0x026009b8(&pWStack_88.__2__current,0);
			iVar21 = 8;
			break;
		case 8:
			this.__1__state = -3;
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(this._viewB_5__16);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			pWVar22 = pWStack_88._viewB_5__16;
			if (bVar1) {
				bVar24 = pWVar22.thrownHere ^ 1;
			}
			else {
				bVar24 = 0;
			}
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWVar22);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			uStack_b8 = CONCAT71(uStack_b8._1_7_,bVar1);
			pIVar5 = func_0x02600b74(bool_TypeInfo,&uStack_b8);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,pWStack_88._viewB_5__16.thrownHere);
			pIVar6 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("F. late joiner: head off without a throw (loose {0}, thrown {1})",pIVar5,pIVar6);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,bVar24 != 0,pSVar7,pMVar15);
			pUVar8 =  Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._viewB_5__16);
			bVar1 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (!bVar1) goto code_r0x02b12410;
			pUVar3 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(pWStack_88._viewB_5__16);
			UVar36 = UnityEngine_Rigidbody.get_position(pUVar3);
			fVar30 = UVar36.x + 0.8;
			fVar32 = UVar36.y + -1.2;
			fVar34 = UVar36.z + 0.4;
			(pWStack_88._target_5__17).x = fVar30;
			(pWStack_88._target_5__17).y = fVar32;
			(pWStack_88._target_5__17).z = fVar34;
			pWVar22 = pWStack_88._viewB_5__16;
			UVar37.y = fVar32;
			UVar37.x = fVar30;
			UVar37.z = fVar34;
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.ApplyRestPose(pWVar22,UVar37, UnityEngine_Quaternion.identityQuaternion);
			pWStack_88.__2__current = 0x0;
			pWStack_88._tookB_5__18 = bVar1;
			func_0x026009b8(&pWStack_88.__2__current,0);
			iVar21 = 9;
			break;
		case 9:
			this.__1__state = -3;
			pUVar3 = Wardraft_Combat_Gore_GoreHeadView.get_LooseHead(this._viewB_5__16);
			pUVar4 = UnityEngine_Component.get_transform(pUVar3);
			UVar36 = UnityEngine_Transform.get_position(pUVar4);
			fVar34 = (pWStack_88._target_5__17).x;
			fVar32 = (pWStack_88._target_5__17).y;
			fVar30 = (pWStack_88._target_5__17).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar34 = UVar36.x - fVar34;
			fVar32 = UVar36.y - fVar32;
			bVar1 = pWStack_88._tookB_5__18;
			fVar30 = UVar36.z - fVar30;
			fVar34 = SQRT(fVar34 * fVar34 + fVar32 * fVar32 + fVar30 * fVar30);
			uStack_c0 = CONCAT71(uStack_c0._1_7_,bVar1);
			pIVar5 = func_0x02600b74(bool_TypeInfo,&uStack_c0);
			uStack_b8 = CONCAT44(uStack_b8._4_4_,fVar34);
			pIVar6 = func_0x02600b74(float_TypeInfo,&uStack_b8);
			pMVar15 = 0x0;
			pSVar7 = System_String.Format("F. late joiner takes the owner's rest pose (taken {0}, off {1:F3} m)",pIVar5,pIVar6);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,fVar34 < 0.01 && bVar1 != false,pSVar7,pMVar15);
			pWVar22 = pWStack_88._viewB_5__16;
			fVar34 = (pWStack_88._target_5__17).x;
			fVar32 = (pWStack_88._target_5__17).y;
			fVar30 = (pWStack_88._target_5__17).z;
			pUVar18 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar31 = (pUVar18.rightVector).x;
			fVar33 = (pUVar18.rightVector).y;
			fVar35 = (pUVar18.rightVector).z;
			UVar36.x = fVar34 + fVar31;
			UVar36.y = fVar32 + fVar33;
			UVar36.z = fVar30 + fVar35;
			bVar1 = Wardraft_Combat_Gore_GoreHeadView.ApplyRestPose(pWVar22,UVar36, UnityEngine_Quaternion.identityQuaternion);
			fStack_c4 = (float)CONCAT31(fStack_c4._1_3_,bVar1);
			pIVar5 = func_0x02600b74(bool_TypeInfo,&fStack_c4);
			pSVar7 = System_String.Format("F. ...only once (second taken {0})",pIVar5);
			Wardraft_Dev_SeveredHeadStaySelfTest.Check(__this_01,(bool)(~bVar1 & 1),pSVar7,pMVar15);
			(pWStack_88._target_5__17).z = 0.0;
			(pWStack_88._target_5__17).x = 0.0;
			(pWStack_88._target_5__17).y = 0.0;
		code_r0x02b12410:
			pWStack_88._view_5__5 = 0x0;
			func_0x026009b8(&pWStack_88._view_5__5,0);
			pWStack_88._boneA_5__6 = 0x0;
			func_0x026009b8(&pWStack_88._boneA_5__6,0);
			pWStack_88._s_5__7 = 0x0;
			func_0x026009b8(&pWStack_88._s_5__7,0);
			pWStack_88._lh_5__13 = 0x0;
			(pWStack_88._p0_5__11).z = 0.0;
			(pWStack_88._p0_5__11).x = 0.0;
			(pWStack_88._p0_5__11).y = 0.0;
			func_0x026009b8(&pWStack_88._lh_5__13,0);
			pWStack_88._viewB_5__16 = 0x0;
			(pWStack_88._farP_5__14).z = 0.0;
			(pWStack_88._farP_5__14).x = 0.0;
			(pWStack_88._farP_5__14).y = 0.0;
			func_0x026009b8(&pWStack_88._viewB_5__16,0);
			Wardraft_Dev_SeveredHeadStaySelfTest_<Test>d__20.<>m__Finally1(pWStack_88,method_01);
			return false;
		}
		pWStack_88.__1__state = iVar21;
		return true;
	}

	private void <>m__Finally1()
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Wardraft_Dev_SeveredHeadStaySelfTest_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Text_StringBuilder_o *pSVar5;
		UnityEngine_Object_o *pUVar6;
		int *piVar7;
		Wardraft_Dev_SeveredHeadStaySelfTest_o *pWVar8;

		this.__1__state = -1;
		pWVar8 = this.__4__this;
		bVar2 = this._legacyWas_5__2;
		if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_Gore_GoreHeadView_TypeInfo,method);
			method = extraout_x1_00;
		}
		Wardraft_Combat_Gore_GoreHeadView.RestPoseAlways = bVar2;
		pUVar6 = this._hostA_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._hostA_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar6);
		}
		pUVar6 = this._hostB_5__4;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
		if (bVar2) {
			pUVar6 = this._hostB_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar6);
		}
		if (pWVar8 != null) {
			pUVar6 = pWVar8.floor;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
			if (bVar2) {
				pUVar6 = pWVar8.floor;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Object.Destroy(pUVar6);
			}
			piVar7 = &pWVar8.failures;
			pSVar5 = pWVar8.r;
			pSVar3 = "ALL PASS";
			if (*piVar7 != 0) {
				pSVar3 = System_Int32.ToString((int)piVar7);
				pSVar3 = System_String.Concat(pSVar3," FAILED");
			}
			if (pSVar5 != null) {
				System_Text_StringBuilder.AppendLine(pSVar5,pSVar3);
				pSVar5 = pWVar8.r;
				if (pSVar5 != null) {
					pSVar3 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField = pSVar3;
					func_0x026009b8(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields,pSVar3);
					iVar1 = *piVar7;
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo;
					Wardraft_Dev_SeveredHeadStaySelfTest._Failures_k__BackingField = iVar1;
					if ((pWVar4._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo;
					}
					pSVar3 = pWVar4.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField = false;
					return;
				}
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SeveredHeadStaySelfTest_<Test>d__20_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SeveredHeadStaySelfTest : MonoBehaviour // TypeDefIndex: 1461
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x8
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int failures; // 0x28
	private static readonly Vector3 Origin; // 0x10
	private GameObject floor; // 0x30

	// Properties
	public static string LastReport { get; set; }
	public static int Failures { get; set; }
	public static bool Running { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SeveredHeadStaySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SeveredHeadStaySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SeveredHeadStaySelfTest._Failures_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_SeveredHeadStaySelfTest_StaticFields *pWVar6;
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
				this.failures = this.failures + 1;
			}
			pSVar7 = this.r;
			if (pSVar7 != null) {
				pSVar5 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields;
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

		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SeveredHeadStaySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_SeveredHeadStaySelfTest.Test(this,method);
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

	private static GoreHeadView MakeBody(string name, Vector3 at, out Transform headBone, out GameObject host)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Component_o *this;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Combat_Gore_GoreHeadView_o *__this_00;
		MethodInfo *method_00;

		pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar2,name);
		*host = pUVar2;
		func_0x026009b8(host,pUVar2);
		if ((*host != null) && (pUVar3 = UnityEngine_GameObject.get_transform(*host), pUVar3 != null)) {
			UnityEngine_Transform.set_position(pUVar3,at);
			pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar2,"Body");
			if ((pUVar2 != null) && (this =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<SkinnedMeshRenderer>__), this != null)) {
				pUVar3 = UnityEngine_Component.get_transform(this);
				if ((*host != null) && (pUVar4 = UnityEngine_GameObject.get_transform(*host), pUVar3 != null)) {
					UnityEngine_Transform.SetParent(pUVar3,pUVar4,false);
					pUVar2 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(pUVar2,"Head");
					if (pUVar2 != null) {
						pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
						*headBone = pUVar3;
						func_0x026009b8(headBone,pUVar3);
						if (*host != null) {
							pUVar4 = *headBone;
							pUVar3 = UnityEngine_GameObject.get_transform(*host);
							if (pUVar4 != null) {
								UnityEngine_Transform.SetParent(pUVar4,pUVar3,false);
								if (*headBone != null) {
									UnityEngine_Transform.set_localPosition(*headBone,(UnityEngine_Vector3_o)(ZEXT412(0x3fc66666) << 0x20));
									pUVar2 = *host;
									pUVar3 = *headBone;
									if ((Wardraft_Combat_Gore_GoreHeadView_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									method_00 = 0x0;
									if (pUVar2 != null) {
										__this_00 =  UnityEngine_GameObject.GetComponent<object>(pUVar2, Method_UnityEngine_GameObject_GetComponent<GoreHeadView>__);
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
										if (bVar1) {
											__this_00 =  UnityEngine_GameObject.AddComponent<object>(pUVar2, Method_UnityEngine_GameObject_AddComponent<GoreHeadView>__);
										}
										if (__this_00 != null) {
											Wardraft_Combat_Gore_GoreHeadView.Bind(__this_00,this,pUVar3,0xe, method_00);
											return __this_00;
										}
									}
									ThrowNullReferenceException();
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static Vector3 HeadPos(GoreHeadView v)
	{
		UnityEngine_Vector3_o UVar1;
		UnityEngine_Transform_o *pUVar2;
		Wardraft_Combat_Gore_HeadGore_StaticFields *pWVar3;
		undefined8 uStack_40;
		float fStack_38;
		float fStack_30;
		float fStack_2c;
		float fStack_28;

		if (v != null) {
			pUVar2 = Wardraft_Combat_Gore_GoreHeadView.get_CurrentHeadFrame(v);
			if ((Wardraft_Combat_Gore_HeadGore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_Gore_HeadGore_TypeInfo);
			}
			if (pUVar2 != null) {
				pWVar3 = Wardraft_Combat_Gore_HeadGore_TypeInfo.static_fields;
				fStack_2c = (pWVar3.Center).y;
				fStack_28 = (pWVar3.Center).z;
				fStack_30 = (pWVar3.Center).x;
				fStack_38 = 0.0;
				uStack_40 = 0;
				if (pcRam0000000005e1b3c0 == (code *)0x0) {
					pcRam0000000005e1b3c0 = (code *)func_0x026009d0(&UNK_011769b7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */,0);
				}
				(*pcRam0000000005e1b3c0)(pUVar2,&fStack_30,&uStack_40);
				UVar1.z = fStack_38;
				UVar1.x = (float)(undefined4)uStack_40;
				UVar1.y = (float)uStack_40._4_4_;
				return UVar1;
			}
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(SeveredHeadStaySelfTest.<Test>d__20))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SeveredHeadStaySelfTest_<Test>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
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
		Wardraft_Dev_SeveredHeadStaySelfTest_StaticFields *pWVar1;

		Wardraft_Dev_SeveredHeadStaySelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields,"");
		pWVar1 = Wardraft_Dev_SeveredHeadStaySelfTest_TypeInfo.static_fields;
		(pWVar1.Origin).x = 0.0;
		(pWVar1.Origin).y = -600.0;
		(pWVar1.Origin).z = 0.0;
		return;
	}
}

