// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class HandTapSelfTest.<Finish>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1058
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandTapSelfTest <>4__this; // 0x20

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
		Il2CppObject *arg0;
		System_String_o *pSVar2;
		Wardraft_Dev_HandTapSelfTest_c *pWVar3;
		System_Text_StringBuilder_o *pSVar4;
		Wardraft_Dev_HandTapSelfTest_o *pWVar5;
		int iStack_24;

		if (this.__1__state == 0) {
			pWVar5 = this.__4__this;
			this.__1__state = -1;
			if (pWVar5 != null) {
				pSVar4 = pWVar5.report;
				pSVar2 = "ALL PASSED";
				if (pWVar5.failures != 0) {
					iStack_24 = pWVar5.failures;
					arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
					pSVar2 = System_String.Format("{0} FAILED",arg0);
				}
				if (pSVar4 != null) {
					System_Text_StringBuilder.AppendLine(pSVar4,pSVar2);
					pSVar4 = pWVar5.report;
					if (pSVar4 != null) {
						pSVar2 =  (*(pSVar4.klass.vtable)._3_ToString.methodPtr) (pSVar4,(pSVar4.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HandTapSelfTest._LastReport_k__BackingField = pSVar2;
						func_0x026009b8(Wardraft_Dev_HandTapSelfTest_TypeInfo.static_fields,pSVar2);
						iVar1 = pWVar5.failures;
						if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_Dev_HandTapSelfTest_TypeInfo;
						Wardraft_Dev_HandTapSelfTest._Failures_k__BackingField = iVar1;
						if ((pWVar3._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar3 = Wardraft_Dev_HandTapSelfTest_TypeInfo;
						}
						pSVar2 = pWVar3.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar2);
						if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_HandTapSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandTapSelfTest_<Finish>d__22_System_Collections_IEnumerator_Reset__);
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
private sealed class HandTapSelfTest.<Test>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1059
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public HandTapSelfTest <>4__this; // 0x20
	private Player <loco>5__2; // 0x28
	private HandTapSounds <local>5__3; // 0x30
	private float <wait>5__4; // 0x38
	private Transform <left>5__5; // 0x40
	private Transform <right>5__6; // 0x48
	private Behaviour[] <tracking>5__7; // 0x50
	private Vector3 <oldL>5__8; // 0x58
	private Vector3 <oldR>5__9; // 0x64
	private Quaternion <oldLr>5__10; // 0x70
	private Quaternion <oldRr>5__11; // 0x80
	private string[] <>7__wrap11; // 0x90
	private int <>7__wrap12; // 0x98
	private string <mode>5__14; // 0xA0
	private int <tapsL>5__15; // 0xA8
	private int <tapsR>5__16; // 0xAC
	private int <haptics>5__17; // 0xB0
	private bool <moveL>5__18; // 0xB4
	private bool <moveR>5__19; // 0xB5
	private int <seenL>5__20; // 0xB8
	private int <seenR>5__21; // 0xBC
	private int <i>5__22; // 0xC0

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
		byte bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_Text_StringBuilder_o *__this_00;
		System_Object_array *pSVar5;
		long lVar6;
		Il2CppObject *pIVar7;
		Il2CppObject *pIVar8;
		Wardraft_Audio_SurfaceAudio_o *pWVar9;
		UnityEngine_Component_o *__this_01;
		UnityEngine_Behaviour_o *pUVar10;
		System_Action_bool__float__o *pSVar11;
		System_Collections_IEnumerator_o *pSVar12;
		undefined8 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *in_x3;
		MethodInfo *pMVar14;
		uint uVar15;
		Wardraft_Player_HandTapSounds_StaticFields *pWVar16;
		UnityEngine_Vector3_StaticFields *pUVar17;
		Wardraft_Audio_SoundSet_o *pWVar18;
		Wardraft_Player_HandTapSounds_o *pWVar19;
		ulong uVar20;
		System_String_array *pSVar21;
		Wardraft_Dev_HandTapSelfTest_o *__this_02;
		UnityEngine_Transform_o *pUVar22;
		GorillaLocomotion_Player_o *x;
		UnityEngine_AudioClip_o *__this_03;
		UnityEngine_Transform_o **ppUVar23;
		UnityEngine_Object_o *pUVar24;
		Wardraft_Player_HandTapSounds_o **ppWVar25;
		Wardraft_Audio_SurfaceAudio_Entry_array *pWVar26;
		UnityEngine_Behaviour_array *pUVar27;
		System_String_o *pSVar28;
		UnityEngine_Behaviour_array **ppUVar29;
		ulong uVar30;
		UnityEngine_Transform_o **ppUVar31;
		UnityEngine_AudioClip_array *pUVar32;
		uint uVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar37;
		int iStack_9c;
		UnityEngine_AudioConfiguration_o UStack_98;
		float fStack_58;
		float fStack_54;

		bVar2 = false;
		if (6 < (uint)this.__1__state) {
			return false;
		}
		__this_02 = this.__4__this;
		iVar4 = -1;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_HandTapSelfTest._Running_k__BackingField = true;
			if (__this_02 == null) goto code_r0x029adfd0;
			__this_02.failures = 0;
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00,"=== Hand tap self-test ===\n");
			__this_02.report = __this_00;
			func_0x026009b8(&__this_02.report,__this_00);
			this._loco_5__2 = GorillaLocomotion_Player._instance;
			func_0x026009b8();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
			ppWVar25 = &this._local_5__3;
			*ppWVar25 = 0x0;
			func_0x026009b8(ppWVar25,0);
			if (pSVar5 == null) goto code_r0x029adfd0;
			uVar15 = (uint)pSVar5.Length;
			if (0 < (int)uVar15) {
				uVar33 = 0;
				do {
					if (uVar15 <= uVar33) goto code_r0x029adfcc;
					pWVar19 = pSVar5[(int)uVar33];
					if (pWVar19 == null) goto code_r0x029adfd0;
					pUVar24 =  UnityEngine_Component.GetComponent<object>(pWVar19,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar24,null);
					if (bVar2) {
						if (pUVar24 == null) goto code_r0x029adfd0;
						if (*(char *)((long)&pUVar24[2].monitor + 4) != '\0') {
							*ppWVar25 = pWVar19;
							func_0x026009b8(ppWVar25,pWVar19);
						}
					}
					uVar15 = (uint)pSVar5.Length;
					uVar33 = uVar33 + 1;
				} while ((int)uVar33 < (int)uVar15);
			}
			this._wait_5__4 = 0.0;
			break;
		case 1:
			this.__1__state = -1;
			this._wait_5__4 = this._wait_5__4 + 0.5;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			pSVar5 = UnityEngine_Object.FindObjectsOfType<object>( Method_UnityEngine_Object_FindObjectsOfType<HandTapSounds>__);
			if (pSVar5 == null) goto code_r0x029adfd0;
			uVar15 = (uint)pSVar5.Length;
			if (0 < (int)uVar15) {
				uVar33 = 0;
				do {
					if (uVar15 <= uVar33) goto code_r0x029adfcc;
					pWVar19 = pSVar5[(int)uVar33];
					if (pWVar19 == null) goto code_r0x029adfd0;
					pUVar24 =  UnityEngine_Component.GetComponent<object>(pWVar19,  Method_UnityEngine_Component_GetComponent<FirstPersonVisibility>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pUVar24,null);
					if (bVar2) {
						if (pUVar24 == null) goto code_r0x029adfd0;
						if (*(char *)((long)&pUVar24[2].monitor + 4) != '\0') {
							this._local_5__3 = pWVar19;
							func_0x026009b8(&this._local_5__3,pWVar19);
						}
					}
					uVar15 = (uint)pSVar5.Length;
					uVar33 = uVar33 + 1;
				} while ((int)uVar33 < (int)uVar15);
			}
			break;
		default:
			goto code_r0x029adfa0;
		case 3:
			this.__1__state = -1;
			if (__this_02 == null) goto code_r0x029adfd0;
			__this_02.contactFrameLeft = -1;
			__this_02.contactFrameRight = -1;
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
			}
			pWVar16 = Wardraft_Player_HandTapSounds_TypeInfo.static_fields;
			iVar4 = pWVar16.LocalRightTaps;
			this._tapsL_5__15 = pWVar16.LocalLeftTaps;
			this._tapsR_5__16 = iVar4;
			this._haptics_5__17 = pWVar16.LocalHaptics;
			bVar2 = System_String.op_Inequality(this._mode_5__14,"right");
			this._moveL_5__18 = bVar2;
			bVar2 = System_String.op_Inequality(this._mode_5__14,"left");
			this._moveR_5__19 = bVar2;
			this._seenL_5__20 = -1;
			this._seenR_5__21 = -1;
			this._i_5__22 = 0;
			goto code_r0x029ad004;
		case 4:
			this.__1__state = -1;
			if (this._seenL_5__20 < 0) {
				if (this._loco_5__2 == null) goto code_r0x029adfd0;
				if (this._loco_5__2.wasLeftHandTouching != false) {
					iVar4 = UnityEngine_Time.get_frameCount();
					this._seenL_5__20 = iVar4;
				}
			}
			iVar4 = this._seenR_5__21;
			if (iVar4 < 0) {
				if (this._loco_5__2 == null) goto code_r0x029adfd0;
				if (this._loco_5__2.wasRightHandTouching != false) {
					iVar4 = UnityEngine_Time.get_frameCount();
					this._seenR_5__21 = iVar4;
				}
			}
			if ((((this._moveL_5__18 == false) || (-1 < this._seenL_5__20)) && ((this._moveR_5__19 == false || (-1 < iVar4)))) || (iVar4 = this._i_5__22 + 1, this._i_5__22 = iVar4, 299 < iVar4)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				bVar2 = true;
				iVar4 = 5;
				goto code_r0x029adfa0;
			}
		code_r0x029ad004:
			fVar34 = UnityEngine_Time.get_deltaTime();
			fVar34 = fVar34 * 1.6;
			if ((this._moveL_5__18 != false) && (this._seenL_5__20 < 0)) {
				pUVar22 = this._left_5__5;
				if (pUVar22 == null) goto code_r0x029adfd0;
				UVar36 = UnityEngine_Transform.get_localPosition(pUVar22);
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				value.x = UVar36.x + fVar34 * (pUVar17.downVector).x;
				value.y = UVar36.y + fVar34 * (pUVar17.downVector).y;
				value.z = UVar36.z + fVar34 * (pUVar17.downVector).z;
				UnityEngine_Transform.set_localPosition(pUVar22,value);
			}
			if ((this._moveR_5__19 != false) && (this._seenR_5__21 < 0)) {
				pUVar22 = this._right_5__6;
				if (pUVar22 == null) goto code_r0x029adfd0;
				UVar36 = UnityEngine_Transform.get_localPosition(pUVar22);
				pUVar17 = UnityEngine_Vector3_TypeInfo.static_fields;
				value_00.x = UVar36.x + fVar34 * (pUVar17.downVector).x;
				value_00.y = UVar36.y + fVar34 * (pUVar17.downVector).y;
				value_00.z = UVar36.z + fVar34 * (pUVar17.downVector).z;
				UnityEngine_Transform.set_localPosition(pUVar22,value_00);
			}
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			bVar2 = true;
			iVar4 = 4;
			goto code_r0x029adfa0;
		case 5:
			this.__1__state = -1;
			if (this._moveL_5__18 != false) {
				if (this._seenL_5__20 < 0) {
		code_r0x029ad1c8:
					bVar2 = false;
				}
				else {
					if (__this_02 == null) goto code_r0x029adfd0;
					if (__this_02.contactFrameLeft != this._seenL_5__20) goto code_r0x029ad1c8;
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Player_HandTapSounds_TypeInfo,method);
					}
					bVar2 = Wardraft_Player_HandTapSounds.LocalLeftTaps == this._tapsL_5__15 + 1;
				}
				pSVar5 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar5 == null) goto code_r0x029adfd0;
				pSVar28 = this._mode_5__14;
				if ((pSVar28 != null) && (lVar6 = func_0x02600b70(pSVar28,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((int)pSVar5.Length == 0) goto code_r0x029adfcc;
				pSVar5[0] = pSVar28;
				func_0x026009b8(pSVar5.m_Items,pSVar28);
				UStack_98.speakerMode = this._seenL_5__20;
				pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_98);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 2) goto code_r0x029adfcc;
				pSVar5[1] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 1,pIVar7);
				if (__this_02 == null) goto code_r0x029adfd0;
				fStack_54 = (float)__this_02.contactFrameLeft;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_54);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 3) goto code_r0x029adfcc;
				pSVar5[2] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 2,pIVar7);
				fStack_58 = __this_02.contactSpeedLeft;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_58);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 4) goto code_r0x029adfcc;
				pSVar5[3] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 3,pIVar7);
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iStack_9c = Wardraft_Player_HandTapSounds.LocalLeftTaps - this._tapsL_5__15;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_9c);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 5) goto code_r0x029adfcc;
				pSVar5[4] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 4,pIVar7);
				pSVar28 = System_String.Format("{0}: LEFT hand tap on the contact frame (contact {1}, tap {2}, {3:F2} m/s, taps +{4})",pSVar5);
				Wardraft_Dev_HandTapSelfTest.Check(__this_02,bVar2,pSVar28,in_x3);
			}
			bVar1 = 0;
			if (this._moveR_5__19 != false) {
				if (this._seenR_5__21 < 0) {
		code_r0x029ad408:
					bVar2 = false;
				}
				else {
					if (__this_02 == null) goto code_r0x029adfd0;
					if (__this_02.contactFrameRight != this._seenR_5__21) goto code_r0x029ad408;
					if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Player_HandTapSounds.LocalRightTaps == this._tapsR_5__16 + 1;
				}
				pSVar5 = func_0x02600adc(object___TypeInfo,5);
				if (pSVar5 == null) goto code_r0x029adfd0;
				pSVar28 = this._mode_5__14;
				if ((pSVar28 != null) && (lVar6 = func_0x02600b70(pSVar28,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((int)pSVar5.Length == 0) goto code_r0x029adfcc;
				pSVar5[0] = pSVar28;
				func_0x026009b8(pSVar5.m_Items,pSVar28);
				UStack_98.speakerMode = this._seenR_5__21;
				pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_98);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 2) goto code_r0x029adfcc;
				pSVar5[1] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 1,pIVar7);
				if (__this_02 == null) goto code_r0x029adfd0;
				fStack_54 = (float)__this_02.contactFrameRight;
				pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_54);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 3) goto code_r0x029adfcc;
				pSVar5[2] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 2,pIVar7);
				fStack_58 = __this_02.contactSpeedRight;
				pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_58);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 4) goto code_r0x029adfcc;
				pSVar5[3] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 3,pIVar7);
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iStack_9c = Wardraft_Player_HandTapSounds.LocalRightTaps - this._tapsR_5__16;
				pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_9c);
				if ((pIVar7 != null) && (lVar6 = func_0x02600b70(pIVar7,(((pSVar5.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
				if ((uint)pSVar5.Length < 5) goto code_r0x029adfcc;
				pSVar5[4] = pIVar7;
				func_0x026009b8(pSVar5.m_Items + 4,pIVar7);
				pSVar28 = System_String.Format("{0}: RIGHT hand tap on the contact frame (contact {1}, tap {2}, {3:F2} m/s, taps +{4})",pSVar5);
				Wardraft_Dev_HandTapSelfTest.Check(__this_02,bVar2,pSVar28,in_x3);
				bVar1 = this._moveR_5__19;
			}
			fVar34 = (float)((uint)bVar1 + (uint)this._moveL_5__18);
			if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar28 = this._mode_5__14;
			fVar35 = (float)(Wardraft_Player_HandTapSounds.LocalHaptics - this._haptics_5__17);
			UStack_98.speakerMode = (int)fVar35;
			pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_98);
			fStack_54 = fVar34;
			pIVar8 = func_0x02600b74(int_TypeInfo,&fStack_54);
			pSVar28 = System_String.Format("{0}: haptic on the touching hand(s) ({1}/{2})",pSVar28,pIVar7,pIVar8);
			if (__this_02 == null) goto code_r0x029adfd0;
			Wardraft_Dev_HandTapSelfTest.Check(__this_02,fVar35 == fVar34,pSVar28,pIVar8);
			this._mode_5__14 = 0x0;
			func_0x026009b8(&this._mode_5__14,0);
			uVar15 = this.__7__wrap12 + 1;
			this.__7__wrap12 = uVar15;
			goto code_r0x029adc9c;
		}
		pWVar19 = this._local_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
		if ((bVar2) && (this._wait_5__4 < 15.0)) {
			pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar7,0.5);
			this.__2__current = pIVar7;
			func_0x026009b8(&this.__2__current,pIVar7);
			iVar4 = 1;
			bVar2 = true;
			goto code_r0x029adfa0;
		}
		x = this._loco_5__2;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			pWVar19 = this._local_5__3;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(pWVar19,null);
			if (!bVar2) {
				if (this._local_5__3 == null) goto code_r0x029adfd0;
				this._local_5__3._Muted_k__BackingField = false;
				UnityEngine_AudioSettings.GetConfiguration(&UStack_98);
				iVar4 = UStack_98.dspBufferSize;
				UnityEngine_AudioSettings.GetConfiguration(&UStack_98);
				UStack_98.speakerMode = UStack_98.dspBufferSize;
				pIVar7 = func_0x02600b74(int_TypeInfo,&UStack_98);
				pSVar28 = System_String.Format("low-latency audio buffer ({0} samples)",pIVar7);
				if (__this_02 == null) goto code_r0x029adfd0;
				Wardraft_Dev_HandTapSelfTest.Check(__this_02,iVar4 < 0x101,pSVar28,in_x3);
				if ((Wardraft_Audio_SurfaceAudio_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Audio_SurfaceAudio.Get();
				if ((pWVar9 == null) || (pWVar26 = pWVar9.surfaces, pWVar26 == null)) goto code_r0x029adfd0;
				uVar15 = (uint)pWVar26.Length;
				if ((int)uVar15 < 1) {
					bVar2 = true;
				}
				else {
					uVar33 = 0;
					bVar2 = true;
					do {
						if (uVar15 <= uVar33) goto code_r0x029adfcc;
						if (((pWVar26[(int)uVar33] == null) || (pWVar18 = pWVar26[(int)uVar33].tap, pWVar18 == null)) || (pUVar32 = pWVar18.clips, pUVar32 == null)) goto code_r0x029adfd0;
						if (0 < (int)pUVar32.Length) {
							uVar30 = 0;
							uVar20 = pUVar32.Length & 0xffffffff;
							do {
								if (uVar20 <= uVar30) goto code_r0x029adfcc;
								__this_03 = pUVar32[uVar30];
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar3 = UnityEngine_Object.op_Inequality(__this_03,null);
								if (bVar3) {
									if (__this_03 == null) goto code_r0x029adfd0;
									iVar4 = UnityEngine_AudioClip.get_loadState(__this_03);
									bVar2 = (bool)(bVar2 & iVar4 == 2);
								}
								uVar15 = (uint)pUVar32.Length;
								uVar20 = (ulong)uVar15;
								uVar30 = uVar30 + 1;
							} while ((long)uVar30 < (long)(int)uVar15);
						}
						uVar15 = (uint)pWVar26.Length;
						uVar33 = uVar33 + 1;
					} while ((int)uVar33 < (int)uVar15);
				}
				Wardraft_Dev_HandTapSelfTest.Check(__this_02,bVar2,"all tap clips already in memory (preloaded)",in_x3);
				if (this._loco_5__2 == null) goto code_r0x029adfd0;
				ppUVar23 = &this._left_5__5;
				*ppUVar23 = this._loco_5__2.leftHandTransform;
				func_0x026009b8(ppUVar23);
				if (this._loco_5__2 == null) goto code_r0x029adfd0;
				ppUVar31 = &this._right_5__6;
				*ppUVar31 = this._loco_5__2.rightHandTransform;
				func_0x026009b8(ppUVar31);
				if ((this._loco_5__2 == null) || (__this_01 = this._loco_5__2.headCollider, __this_01 == null)) goto code_r0x029adfd0;
				pUVar22 = UnityEngine_Component.get_transform(__this_01);
				pUVar27 = func_0x02600adc(UnityEngine_Behaviour___TypeInfo,3);
				if ((*ppUVar23 == null) || (pUVar10 = FUN_05461088(*ppUVar23,"XRController",0), pUVar27 == null)) goto code_r0x029adfd0;
				if (pUVar10 == null) {
		code_r0x029ad934:
					pUVar10 = 0x0;
				}
				else {
					if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar6 = func_0x02600b70(pUVar10,(((pUVar27.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
					if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029ad934;
					if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
						pUVar10 = 0x0;
					}
				}
				if ((int)pUVar27.Length == 0) goto code_r0x029adfcc;
				pUVar27[0] = pUVar10;
				func_0x026009b8();
				if (*ppUVar31 == null) goto code_r0x029adfd0;
				pUVar10 = FUN_05461088(*ppUVar31,"XRController",0);
				if (pUVar10 == null) {
		code_r0x029ad9d8:
					pUVar10 = 0x0;
				}
				else {
					if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar6 = func_0x02600b70(pUVar10,(((pUVar27.obj).klass)._1).element_class), lVar6 == 0)) goto code_r0x029adfd4;
					if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029ad9d8;
					if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
						pUVar10 = 0x0;
					}
				}
				if ((uint)pUVar27.Length < 2) goto code_r0x029adfcc;
				pUVar27[1] = pUVar10;
				func_0x026009b8();
				if (pUVar22 == null) goto code_r0x029adfd0;
				pUVar10 = FUN_05461088(pUVar22,"TrackedPoseDriver",0);
				if (pUVar10 == null) {
		code_r0x029ada88:
					pUVar10 = 0x0;
				}
				else {
					if ((((byte)UnityEngine_Behaviour_TypeInfo[0x130] <= (byte)pUVar10.klass[0x130]) && (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) == UnityEngine_Behaviour_TypeInfo)) && (lVar6 = func_0x02600b70(pUVar10,(((pUVar27.obj).klass)._1).element_class), lVar6 == 0)) {
		code_r0x029adfd4:
						uVar13 = func_0x02600cac();
						FUN_02600b5c(uVar13,0);
					}
					if ((byte)pUVar10.klass[0x130] < (byte)UnityEngine_Behaviour_TypeInfo[0x130]) goto code_r0x029ada88;
					if (*(UnityEngine_Behaviour_c **) (*(long *)(pUVar10.klass + 200) + (ulong)(byte)UnityEngine_Behaviour_TypeInfo[0x130] * 8 + -8) != UnityEngine_Behaviour_TypeInfo) {
						pUVar10 = 0x0;
					}
				}
				if ((uint)pUVar27.Length < 3) goto code_r0x029adfcc;
				pUVar27[2] = pUVar10;
				func_0x026009b8();
				ppUVar29 = &this._tracking_5__7;
				*ppUVar29 = pUVar27;
				func_0x026009b8(ppUVar29,pUVar27);
				pUVar27 = *ppUVar29;
				if (pUVar27 == null) goto code_r0x029adfd0;
				if (0 < (int)pUVar27.Length) {
					uVar30 = 0;
					uVar20 = pUVar27.Length & 0xffffffff;
					do {
						if (uVar20 <= uVar30) goto code_r0x029adfcc;
						pUVar24 = pUVar27[uVar30];
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Inequality(pUVar24,null);
						if (bVar2) {
							if (pUVar24 == null) goto code_r0x029adfd0;
							UnityEngine_Behaviour.set_enabled(pUVar24,false);
						}
						uVar15 = (uint)pUVar27.Length;
						uVar20 = (ulong)uVar15;
						uVar30 = uVar30 + 1;
					} while ((long)uVar30 < (long)(int)uVar15);
				}
				pSVar11 = func_0x02600c80(System_Action<bool,_float>_TypeInfo);
				FUN_0443ab14(pSVar11,__this_02,Method_Wardraft_Dev_HandTapSelfTest_OnContact__,0);
				if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_HandTapSounds.add_LocalHandContact(pSVar11);
				if (*ppUVar23 == null) goto code_r0x029adfd0;
				UVar36 = UnityEngine_Transform.get_localPosition(*ppUVar23);
				pUVar22 = this._right_5__6;
				(this._oldL_5__8).x = UVar36.x;
				(this._oldL_5__8).y = UVar36.y;
				(this._oldL_5__8).z = UVar36.z;
				if (pUVar22 == null) goto code_r0x029adfd0;
				UVar36 = UnityEngine_Transform.get_localPosition(pUVar22);
				pUVar22 = this._left_5__5;
				(this._oldR_5__9).x = UVar36.x;
				(this._oldR_5__9).y = UVar36.y;
				(this._oldR_5__9).z = UVar36.z;
				if (pUVar22 == null) goto code_r0x029adfd0;
				UVar37 = UnityEngine_Transform.get_localRotation(pUVar22);
				pUVar22 = this._right_5__6;
				(this._oldLr_5__10).x = UVar37.x;
				(this._oldLr_5__10).y = UVar37.y;
				(this._oldLr_5__10).z = UVar37.z;
				(this._oldLr_5__10).w = UVar37.w;
				if (pUVar22 == null) goto code_r0x029adfd0;
				UVar37 = UnityEngine_Transform.get_localRotation(pUVar22);
				(this._oldRr_5__11).x = UVar37.x;
				(this._oldRr_5__11).y = UVar37.y;
				(this._oldRr_5__11).z = UVar37.z;
				(this._oldRr_5__11).w = UVar37.w;
				pSVar21 = func_0x02600adc(string___TypeInfo,3);
				if (pSVar21 == null) goto code_r0x029adfd0;
				if ((int)pSVar21.Length == 0) {
		code_r0x029adfcc:
					ThrowIndexOutOfRangeException();
				}
				pSVar21[0] = "left";
				func_0x026009b8(pSVar21.m_Items);
				if ((uint)pSVar21.Length < 2) goto code_r0x029adfcc;
				pSVar21[1] = "right";
				func_0x026009b8(pSVar21.m_Items + 1);
				if ((uint)pSVar21.Length < 3) goto code_r0x029adfcc;
				pSVar21[2] = "both";
				func_0x026009b8();
				this.__7__wrap11 = pSVar21;
				func_0x026009b8(&this.__7__wrap11,pSVar21);
				uVar15 = 0;
				this.__7__wrap12 = 0;
		code_r0x029adc9c:
				pSVar21 = this.__7__wrap11;
				if (pSVar21 == null) goto code_r0x029adfd0;
				uVar33 = (uint)pSVar21.Length;
				if ((int)uVar33 <= (int)uVar15) {
					this.__7__wrap11 = 0x0;
					func_0x026009b8(&this.__7__wrap11,0);
					pWVar19 = this._local_5__3;
					if (pWVar19 != null) {
						UStack_98.speakerMode = (int)pWVar19.hapticMin;
						fVar35 = pWVar19.hapticMax;
						fVar34 = fVar35 - (float)UStack_98.speakerMode;
						pIVar7 = func_0x02600b74(float_TypeInfo,&UStack_98);
						if (this._local_5__3 != null) {
							fStack_54 = this._local_5__3.hapticMax;
							pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_54);
							pMVar14 = 0x0;
							pSVar28 = System_String.Format("haptic {0:F2}..{1:F2} by speed (subtle)",pIVar7,pIVar8);
							if (__this_02 != null) {
								Wardraft_Dev_HandTapSelfTest.Check(__this_02,fVar35 <= 0.3 && 0.05 < ABS(fVar34),pSVar28,pMVar14);
								pSVar11 =  func_0x02600c80(System_Action<bool,_float>_TypeInfo);
								FUN_0443ab14(pSVar11,__this_02,Method_Wardraft_Dev_HandTapSelfTest_OnContact__,0);
								if ((Wardraft_Player_HandTapSounds_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Player_HandTapSounds.remove_LocalHandContact(pSVar11);
								if (this._left_5__5 != null) {
									UnityEngine_Transform.set_localPosition(this._left_5__5,this._oldL_5__8);
									if (this._right_5__6 != null) {
										UnityEngine_Transform.set_localPosition(this._right_5__6,this._oldR_5__9);
										if (this._left_5__5 != null) {
											UnityEngine_Transform.set_localRotation(this._left_5__5,this._oldLr_5__10);
											if (this._right_5__6 != null) {
												UnityEngine_Transform.set_localRotation(this._right_5__6,this._oldRr_5__11);
												pUVar27 = this._tracking_5__7;
												if (pUVar27 != null) {
													pMVar14 = extraout_x1_02;
													if (0 < (int)pUVar27.Length) {
														uVar30 = 0;
														uVar20 = pUVar27.Length & 0xffffffff;
														do {
															if (uVar20 <= uVar30) goto code_r0x029adfcc;
															pUVar24 = pUVar27[uVar30];
															if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															bVar2 = UnityEngine_Object.op_Inequality(pUVar24,null);
															pMVar14 = extraout_x1_03;
															if (bVar2) {
																if (pUVar24 == null) goto code_r0x029adfd0;
																UnityEngine_Behaviour.set_enabled(pUVar24,true);
																pMVar14 = extraout_x1_04;
															}
															uVar15 = (uint)pUVar27.Length;
															uVar20 = (ulong)uVar15;
															uVar30 = uVar30 + 1;
														} while ((long)uVar30 < (long)(int)uVar15);
													}
													pSVar12 = Wardraft_Dev_HandTapSelfTest.Finish(__this_02,pMVar14);
													this.__2__current = pSVar12;
													func_0x026009b8();
													bVar2 = true;
													iVar4 = 6;
													goto code_r0x029adfa0;
												}
											}
										}
									}
								}
							}
						}
					}
					goto code_r0x029adfd0;
				}
				if (uVar33 <= uVar15) goto code_r0x029adfcc;
				this._mode_5__14 = pSVar21[(int)uVar15];
				func_0x026009b8(&this._mode_5__14);
				if (this._left_5__5 == null) goto code_r0x029adfd0;
				UVar36.z = 0.2;
				UVar36.x = -0.3;
				UVar36.y = 0.2;
				UnityEngine_Transform.set_localPosition(this._left_5__5,UVar36);
				if (this._right_5__6 == null) goto code_r0x029adfd0;
				value_01.z = 0.2;
				value_01.x = 0.3;
				value_01.y = 0.2;
				UnityEngine_Transform.set_localPosition(this._right_5__6,value_01);
				pUVar22 = this._left_5__5;
				UVar37 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0xbfc90fdb) << 0x40));
				if (pUVar22 == null) goto code_r0x029adfd0;
				UnityEngine_Transform.set_localRotation(pUVar22,UVar37);
				pUVar22 = this._right_5__6;
				UVar37 = UnityEngine_Quaternion.Internal_FromEulerRad((UnityEngine_Vector3_o)(ZEXT412(0x3fc90fdb) << 0x40));
				if (pUVar22 == null) goto code_r0x029adfd0;
				UnityEngine_Transform.set_localRotation(pUVar22,UVar37);
				pIVar7 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar7,0.5);
				this.__2__current = pIVar7;
				func_0x026009b8(&this.__2__current,pIVar7);
				bVar2 = true;
				iVar4 = 3;
				goto code_r0x029adfa0;
			}
		}
		if (__this_02 == null) {
		code_r0x029adfd0:
			ThrowNullReferenceException();
		}
		Wardraft_Dev_HandTapSelfTest.Check(__this_02,false,"needs the gtag rig + the local player model",in_x3);
		pSVar12 = Wardraft_Dev_HandTapSelfTest.Finish(__this_02,method_00);
		this.__2__current = pSVar12;
		func_0x026009b8();
		bVar2 = true;
		iVar4 = 2;
		code_r0x029adfa0:
		this.__1__state = iVar4;
		return bVar2;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_HandTapSelfTest_<Test>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class HandTapSelfTest : MonoBehaviour // TypeDefIndex: 1060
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
	private int contactFrameLeft; // 0x2C
	private int contactFrameRight; // 0x30
	private float contactSpeedLeft; // 0x34
	private float contactSpeedRight; // 0x38

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandTapSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_HandTapSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandTapSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_HandTapSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandTapSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandTapSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_HandTapSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_HandTapSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_HandTapSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_HandTapSelfTest.Test(this,method);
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
		Wardraft_Dev_HandTapSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_HandTapSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_HandTapSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_HandTapSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_HandTapSelfTest_TypeInfo.static_fields;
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

	private void OnContact(bool left, float speed)
	{
		int iVar1;

		iVar1 = UnityEngine_Time.get_frameCount();
		if (left) {
			this.contactFrameLeft = iVar1;
			this.contactSpeedLeft = speed;
		}
		else {
			this.contactFrameRight = iVar1;
			this.contactSpeedRight = speed;
		}
		return;
	}

	[IteratorStateMachine(typeof(HandTapSelfTest.<Test>d__21))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandTapSelfTest_<Test>d__21_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(HandTapSelfTest.<Finish>d__22))]
	private IEnumerator Finish()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_HandTapSelfTest_<Finish>d__22_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		this.contactFrameLeft = -1;
		this.contactFrameRight = -1;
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
		Wardraft_Dev_HandTapSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_HandTapSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_HandTapSelfTest_TypeInfo.static_fields;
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

