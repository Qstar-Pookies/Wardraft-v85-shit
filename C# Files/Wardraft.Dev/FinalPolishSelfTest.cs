// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct FinalPolishSelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 937
{
	// Fields
	public Player loco; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class FinalPolishSelfTest.<SmoothTurnPart>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 938
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FinalPolishSelfTest <>4__this; // 0x20
	private FinalPolishSelfTest.<>c__DisplayClass17_0 <>8__1; // 0x28
	private bool <on0>5__2; // 0x30
	private float <sp0>5__3; // 0x34
	private Transform <head>5__4; // 0x38
	private float <y0>5__5; // 0x40
	private Vector3 <h0>5__6; // 0x44
	private float <t0>5__7; // 0x50
	private float <turned0>5__8; // 0x54
	private float <maxHead>5__9; // 0x58
	private int <mode>5__10; // 0x5C
	private float <ya>5__11; // 0x60
	private float <ta>5__12; // 0x64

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
		MethodInfo *extraout_x1;

		if ((6 < this.__1__state - 1U) && (this.__1__state != -3)) {
			return;
		}
		this.__1__state = -1;
		if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
		}
		Wardraft_Player_SmoothTurn.TestStickX = NAN;
		Wardraft_Player_SmoothTurn.set_Enabled(this._on0_5__2);
		Wardraft_Player_SmoothTurn.set_Speed(this._sp0_5__3);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;
		Wardraft_Dev_FinalPolishSelfTest__SmoothTurnPart_d__17_o *pWVar3;
		bool bVar4;
		bool bVar5;
		Il2CppObject *pIVar6;
		System_String_o *pSVar7;
		System_Object_array *args;
		long lVar8;
		UnityEngine_WaitForSecondsRealtime_o *pUVar9;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *pUVar10;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		uint uVar12;
		Wardraft_Player_SmoothTurn_StaticFields *pWVar13;
		int iVar14;
		Wardraft_Dev_FinalPolishSelfTest_o *__this_01;
		GorillaLocomotion_Player_o *pGVar15;
		System_String_o *pSVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float afStack_94 [3];
		Wardraft_Dev_FinalPolishSelfTest__SmoothTurnPart_d__17_o **ppWStack_88;
		Wardraft_Dev_FinalPolishSelfTest__SmoothTurnPart_d__17_o *pWStack_78;

		pWStack_78 = this;
		ppWStack_88 = &pWStack_78;
		afStack_94[1] = 0.0;
		afStack_94[2] = 0.0;
		if (7 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			(this.__8__1).loco = GorillaLocomotion_Player._instance;
			func_0x026009b8(&this.__8__1);
			pGVar15 = (pWStack_78.__8__1).loco;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(pGVar15,null);
			if (bVar5) {
				Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,false,"14 needs the locomotion",in_x3);
				return false;
			}
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = Wardraft_Player_SmoothTurn.get_Enabled();
			pWStack_78._on0_5__2 = bVar5;
			fVar17 = Wardraft_Player_SmoothTurn.get_Speed();
			pGVar15 = (pWStack_78.__8__1).loco;
			pWStack_78._sp0_5__3 = fVar17;
			pWStack_78.__1__state = -3;
			__this_00 = pGVar15.headCollider;
			pUVar10 = UnityEngine_Component.get_transform(__this_00);
			pWStack_78._head_5__4 = pUVar10;
			func_0x026009b8();
			Wardraft_Player_SmoothTurn.set_Enabled(false);
			pWVar3 = pWStack_78;
			Wardraft_Player_SmoothTurn.TestStickX = 1.0;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar17 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWVar3.__8__1);
			pWStack_78._y0_5__5 = fVar17;
			pUVar9 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar9,0.5);
			pWStack_78.__2__current = pUVar9;
			func_0x026009b8(&pWStack_78.__2__current,pUVar9);
			pWStack_78.__1__state = 1;
			return true;
		case 1:
			this.__1__state = -3;
			fVar17 = this._y0_5__5;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
			}
			fVar20 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&this.__8__1);
			fVar20 = fVar20 - fVar17;
			fVar20 = fVar20 + (float)(int)(fVar20 / 360.0) * -360.0;
			fVar17 = pWStack_78._y0_5__5;
			if (fVar20 < 0.0) {
				fVar20 = 0.0;
			}
			fVar21 = fVar20 + -360.0;
			if (fVar20 <= 180.0) {
				fVar21 = fVar20;
			}
			fVar20 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWStack_78.__8__1);
			fVar20 = fVar20 - fVar17;
			fVar20 = fVar20 + (float)(int)(fVar20 / 360.0) * -360.0;
			if (fVar20 < 0.0) {
				fVar20 = 0.0;
			}
			afStack_94[0] = fVar20 + -360.0;
			if (fVar20 <= 180.0) {
				afStack_94[0] = fVar20;
			}
			pIVar6 = func_0x02600b74(float_TypeInfo,afStack_94);
			pSVar7 = System_String.Format("14 OFF (default): the stick turns nothing ({0:F2} deg)",pIVar6);
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,ABS(fVar21) < 0.01,pSVar7,in_x3);
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_SmoothTurn.set_Enabled(true);
			Wardraft_Player_SmoothTurn.set_Speed(120.0);
			Wardraft_Player_SmoothTurn.TestStickX = 0.3;
			fVar17 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWStack_78.__8__1);
			pWStack_78._y0_5__5 = fVar17;
			pUVar9 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar9,0.4);
			pWStack_78.__2__current = pUVar9;
			func_0x026009b8(&pWStack_78.__2__current,pUVar9);
			iVar14 = 2;
			break;
		case 2:
			this.__1__state = -3;
			fVar17 = this._y0_5__5;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
			}
			fVar20 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&this.__8__1);
			fVar20 = fVar20 - fVar17;
			fVar20 = fVar20 - (float)(int)(fVar20 / 360.0) * 360.0;
			if (fVar20 < 0.0) {
				fVar20 = 0.0;
			}
			fVar17 = fVar20 + -360.0;
			if (fVar20 <= 180.0) {
				fVar17 = fVar20;
			}
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,ABS(fVar17) < 0.01,"14 ON, stick inside the deadzone: no turn",in_x3);
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_SmoothTurn.TestStickX = 1.0;
			fVar17 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWStack_78.__8__1);
			pWStack_78._y0_5__5 = fVar17;
			UVar22 = UnityEngine_Transform.get_position(pWStack_78._head_5__4);
			(pWStack_78._h0_5__6).x = UVar22.x;
			(pWStack_78._h0_5__6).y = UVar22.y;
			(pWStack_78._h0_5__6).z = UVar22.z;
			fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
			pWStack_78._t0_5__7 = fVar17;
			pWStack_78._turned0_5__8 = Wardraft_Player_SmoothTurn.TurnedDegrees;
			fVar17 = 0.0;
			goto code_r0x0293c77c;
		case 3:
			this.__1__state = -3;
			fVar17 = this._maxHead_5__9;
			UVar22 = UnityEngine_Transform.get_position(this._head_5__4);
			if (pWStack_78._head_5__4 == null) {
				ThrowNullReferenceException(UVar22.x,UVar22.y,UVar22.z);
			}
			UVar23 = UnityEngine_Transform.get_position(pWStack_78._head_5__4);
			fVar20 = (pWStack_78._h0_5__6).x;
			fVar21 = (pWStack_78._h0_5__6).z;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar20 = UVar22.x - fVar20;
			fVar21 = UVar23.z - fVar21;
			fVar20 = SQRT(fVar21 * fVar21 + fVar20 * fVar20 + 0.0);
			if (fVar17 <= fVar20) {
				fVar17 = fVar20;
			}
		code_r0x0293c77c:
			pWStack_78._maxHead_5__9 = fVar17;
			fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
			if (1.0 <= fVar17 - pWStack_78._t0_5__7) {
				fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
				fVar20 = pWStack_78._t0_5__7;
				if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = pWStack_78;
				fVar17 = fVar17 - fVar20;
				bVar5 = false;
				fVar21 = Wardraft_Player_SmoothTurn.TurnedDegrees - pWStack_78._turned0_5__8;
				fVar20 = fVar21 / fVar17;
				if ((100.0 < fVar20) && (fVar20 < 130.0)) {
					fVar18 = pWStack_78._y0_5__5;
					if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar19 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWVar3.__8__1);
					fVar19 = fVar19 - (fVar21 + fVar18);
					fVar19 = fVar19 + (float)(int)(fVar19 / 360.0) * -360.0;
					if (fVar19 < 0.0) {
						fVar19 = 0.0;
					}
					fVar21 = fVar19 + -360.0;
					if (fVar19 <= 180.0) {
						fVar21 = fVar19;
					}
					bVar5 = ABS(fVar21) < 2.0;
				}
				afStack_94[0] = fVar20;
				pIVar6 = func_0x02600b74(float_TypeInfo,afStack_94);
				pWVar3 = pWStack_78;
				fVar20 = pWStack_78._y0_5__5;
				if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar21 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWVar3.__8__1);
				fVar21 = fVar21 - fVar20;
				fVar21 = fVar21 + (float)(int)(fVar21 / 360.0) * -360.0;
				if (fVar21 < 0.0) {
					fVar21 = 0.0;
				}
				fStack_98 = fVar21 + -360.0;
				if (fVar21 <= 180.0) {
					fStack_98 = fVar21;
				}
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_98);
				fStack_9c = fVar17;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_9c);
				pSVar7 = System_String.Format("14 ON + full right stick: {0:F0} deg/s (set 120), rig yaw follows ({1:F1} deg in {2:F2} s)",pIVar6,arg1,arg2);
				Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,bVar5,pSVar7,arg2);
				fVar17 = pWStack_78._maxHead_5__9;
				fStack_a0 = fVar17 * 100.0;
				pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_a0);
				pSVar7 = System_String.Format("14 the turn is about the HEAD: head moved {0:F1} cm sideways",pIVar6);
				Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,fVar17 < 0.03,pSVar7,arg2);
				iVar14 = 0;
				pWStack_78._mode_5__10 = 0;
				uVar12 = (Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished;
		code_r0x0293d090:
				if (uVar12 == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Player_SmoothTurn_TypeInfo.static_fields;
				pWVar13.RbMode = iVar14;
				pWVar13.TestStickX = 1.0;
				Wardraft_Player_SmoothTurn.set_Speed(120.0);
				pWStack_78.__2__current = 0x0;
				func_0x026009b8(&pWStack_78.__2__current,0);
				iVar14 = 4;
			}
			else {
				pWStack_78.__2__current = 0x0;
				func_0x026009b8(&pWStack_78.__2__current,0);
				iVar14 = 3;
			}
			break;
		case 4:
			this.__1__state = -3;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
			}
			fVar17 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&this.__8__1);
			pWStack_78._ya_5__11 = fVar17;
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWStack_78._ta_5__12 = Wardraft_Player_SmoothTurn.TurnedDegrees;
			pUVar9 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar9,0.8);
			pWStack_78.__2__current = pUVar9;
			func_0x026009b8(&pWStack_78.__2__current,pUVar9);
			iVar14 = 5;
			break;
		case 5:
			this.__1__state = -3;
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
			}
			Wardraft_Player_SmoothTurn.TestStickX = 0.0;
			pUVar9 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar9,0.1);
			pWStack_78.__2__current = pUVar9;
			func_0x026009b8(&pWStack_78.__2__current,pUVar9);
			iVar14 = 6;
			break;
		case 6:
			this.__1__state = -3;
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
				method = extraout_x1_00;
				this = pWStack_78;
			}
			fVar17 = this._ya_5__11;
			fVar21 = this._ta_5__12;
			fVar20 = Wardraft_Player_SmoothTurn.TurnedDegrees;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
			}
			fVar18 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&this.__8__1);
			fVar18 = fVar18 - fVar17;
			fVar18 = fVar18 + (float)(int)(fVar18 / 360.0) * -360.0;
			fVar17 = 0.0;
			if (fVar18 < 0.0) {
				fVar18 = 0.0;
			}
			fVar20 = fVar20 - fVar21;
			fVar21 = fVar18 + -360.0;
			if (fVar18 <= 180.0) {
				fVar21 = fVar18;
			}
			if (1.0 < fVar20) {
				fVar17 = (1.0 - fVar21 / fVar20) * 100.0;
			}
			iVar14 = pWStack_78._mode_5__10;
			args = func_0x02600adc(object___TypeInfo,5);
			afStack_94[0] = (float)pWStack_78._mode_5__10;
			pIVar6 = func_0x02600b74(int_TypeInfo,afStack_94);
			args[0] = pIVar6;
			func_0x026009b8(args.m_Items,pIVar6);
			pSVar7 = "14 turn applied as mode {0} ({1}): commanded {2:F1} deg, rig turned {3:F1} deg ({4:F0} % lost)";
			ppSVar1 = &"+ SyncTransforms";
			if (pWStack_78._mode_5__10 != 1) {
				ppSVar1 = &"+ Rigidbody pose, the one used";
			}
			ppSVar2 = &"stock transform only";
			if (pWStack_78._mode_5__10 != 0) {
				ppSVar2 = ppSVar1;
			}
			pSVar16 = *ppSVar2;
			args[1] = pSVar16;
			func_0x026009b8(args.m_Items + 1,pSVar16);
			afStack_94[0] = fVar20;
			pIVar6 = func_0x02600b74(float_TypeInfo,afStack_94);
			args[2] = pIVar6;
			func_0x026009b8(args.m_Items + 2,pIVar6);
			fStack_98 = fVar21;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_98);
			args[3] = pIVar6;
			func_0x026009b8(args.m_Items + 3,pIVar6);
			fStack_9c = fVar17;
			pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_9c);
			args[4] = pIVar6;
			func_0x026009b8(args.m_Items + 4,pIVar6);
			pSVar7 = System_String.Format(pSVar7,args);
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,ABS(fVar17) < 3.0 || iVar14 != 2,pSVar7,in_x3);
			iVar14 = pWStack_78._mode_5__10 + 1;
			pWStack_78._mode_5__10 = iVar14;
			uVar12 = (Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished;
			if (2 < iVar14) {
				if (uVar12 == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_Player_SmoothTurn_TypeInfo.static_fields;
				pWVar13.RbMode = 2;
				pWVar13.TestStickX = -1.0;
				Wardraft_Player_SmoothTurn.set_Speed(270.0);
				pWVar3 = pWStack_78;
				if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar17 = (float)Wardraft_Dev_FinalPolishSelfTest.<SmoothTurnPart>g__Yaw_17_0(&pWVar3.__8__1);
				pWStack_78._y0_5__5 = fVar17;
				pWStack_78._turned0_5__8 = Wardraft_Player_SmoothTurn.TurnedDegrees;
				fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
				pWStack_78._t0_5__7 = fVar17;
				pUVar9 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar9,0.5);
				pWStack_78.__2__current = pUVar9;
				func_0x026009b8(&pWStack_78.__2__current,pUVar9);
				iVar14 = 7;
				break;
			}
			goto code_r0x0293d090;
		case 7:
			this.__1__state = -3;
			if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
				this = pWStack_78;
			}
			fVar21 = this._turned0_5__8;
			fVar20 = Wardraft_Player_SmoothTurn.TurnedDegrees;
			fVar17 = UnityEngine_Time.get_realtimeSinceStartup();
			afStack_94[0] = (fVar20 - fVar21) / (fVar17 - pWStack_78._t0_5__7);
			bVar4 = afStack_94[0] < -230.0;
			bVar5 = -290.0 < afStack_94[0];
			pIVar6 = func_0x02600b74(float_TypeInfo,afStack_94);
			pSVar7 = System_String.Format("14 left stick at 270 deg/s: {0:F0} deg/s (the slider's top)",pIVar6);
			if (__this_01 != null) {
				Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,bVar4 && bVar5,pSVar7,in_x3);
				pWStack_78._head_5__4 = 0x0;
				func_0x026009b8(&pWStack_78._head_5__4,0);
				(pWStack_78._h0_5__6).z = 0.0;
				(pWStack_78._h0_5__6).x = 0.0;
				(pWStack_78._h0_5__6).y = 0.0;
				Wardraft_Dev_FinalPolishSelfTest_<SmoothTurnPart>d__17.<>m__Finally1(pWStack_78,method_00);
				return false;
			}
			ThrowNullReferenceException();
		}
		pWStack_78.__1__state = iVar14;
		return true;
	}

	private void <>m__Finally1()
	{
		MethodInfo *extraout_x1;

		this.__1__state = -1;
		if ((Wardraft_Player_SmoothTurn_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_SmoothTurn_TypeInfo,method);
		}
		Wardraft_Player_SmoothTurn.TestStickX = NAN;
		Wardraft_Player_SmoothTurn.set_Enabled(this._on0_5__2);
		Wardraft_Player_SmoothTurn.set_Speed(this._sp0_5__3);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FinalPolishSelfTest_<SmoothTurnPart>d__17_System_Collections_IEnumerator_Reset__);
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
private sealed class FinalPolishSelfTest.<Test>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 939
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FinalPolishSelfTest <>4__this; // 0x20
	private int <r0>5__2; // 0x28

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
		int iVar2;
		byte bVar3;
		bool bVar4;
		System_Text_StringBuilder_o *pSVar5;
		System_Collections_IEnumerator_o *pSVar6;
		Il2CppObject *arg0;
		System_String_o *pSVar7;
		UnityEngine_Object_o *pUVar8;
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		System_String_o **ppSVar9;
		Wardraft_Dev_FinalPolishSelfTest_c *pWVar10;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		System_Func_bool__o *pSVar11;
		Wardraft_Dev_FinalPolishSelfTest_o *__this_01;
		int *piVar12;
		int iStack_34;

		iVar1 = this.__1__state;
		__this_01 = this.__4__this;
		if (iVar1 == 2) {
			this.__1__state = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = this._r0_5__2;
			iVar2 = Wardraft_Voice_VoiceRecovery.ResumeRestarts;
			iStack_34 = iVar2 - iVar1;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pSVar7 = System_String.Format("10 a resume restarts the microphone ({0})",arg0);
			if (__this_01 != null) {
				Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,iVar2 == iVar1 + 1,pSVar7,in_x3);
				piVar12 = &__this_01.failures;
				pSVar5 = __this_01.report;
				pSVar7 = "ALL PASSED";
				if (*piVar12 != 0) {
					pSVar7 = System_Int32.ToString((int)piVar12);
					pSVar7 = System_String.Concat(pSVar7," FAILED");
				}
				if (pSVar5 != null) {
					System_Text_StringBuilder.AppendLine(pSVar5,pSVar7);
					pSVar5 = __this_01.report;
					if (pSVar5 != null) {
						pSVar7 =  (*(pSVar5.klass.vtable)._3_ToString.methodPtr) (pSVar5,(pSVar5.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar9 = &Wardraft_Dev_FinalPolishSelfTest. _LastReport_k__BackingField;
						*ppSVar9 = pSVar7;
						func_0x026009b8(ppSVar9,pSVar7);
						iVar1 = *piVar12;
						if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Dev_FinalPolishSelfTest_TypeInfo;
						Wardraft_Dev_FinalPolishSelfTest._Failures_k__BackingField = iVar1;
						if ((pWVar10._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar10 = Wardraft_Dev_FinalPolishSelfTest_TypeInfo;
						}
						pSVar7 = pWVar10.static_fields._LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar7);
						if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_FinalPolishSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		LAB_0293db18:
			ThrowNullReferenceException();
		}
		if (iVar1 == 1) {
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_0293db18;
			Wardraft_Dev_FinalPolishSelfTest.VoicePart(__this_01,method);
			pSVar11 = Wardraft_Player_RemoteMovementSound.SilencedHere;
			bVar3 = 0;
			if (pSVar11 != null) {
				bVar3 = (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
				bVar3 = bVar3 ^ 1;
			}
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,(bool)(bVar3 & 1),"13 movement wind of other players: NOT silenced in a match (plane only)",in_x3);
			pUVar8 =  UnityEngine_GameObject.Find("[FusionOnlineCount]");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar4 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar4) {
				if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_OnlineCount_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_CargoPlane_OnlineCount._Wanted_k__BackingField == false;
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,bVar4,"4 (v55) no player count: the online counter is not running and nothing asks for the number",in_x3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar8 =  UnityEngine_Object.FindObjectOfType<object>(true, Method_UnityEngine_Object_FindObjectOfType<Recorder>__);
			bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
			if (bVar4) {
				if (pUVar8 == null) goto LAB_0293db18;
				pUVar8 =  UnityEngine_Component.GetComponent<object>(pUVar8,  Method_UnityEngine_Component_GetComponent<VoiceRecovery>__);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(pUVar8,null);
			}
			else {
				bVar4 = false;
			}
			Wardraft_Dev_FinalPolishSelfTest.Check(__this_01,bVar4,"10 VoiceRecovery installed next to the Recorder",in_x3);
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._r0_5__2 = Wardraft_Voice_VoiceRecovery.ResumeRestarts;
			Wardraft_Voice_VoiceRecovery.TestResume();
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,1.0);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			this.__1__state = 2;
			bVar4 = true;
		}
		else if (iVar1 == 0) {
			this.__1__state = -1;
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = true;
			Wardraft_Dev_FinalPolishSelfTest._Running_k__BackingField = true;
			if (__this_01 == null) goto LAB_0293db18;
			__this_01.failures = 0;
			pSVar5 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar5,"=== FinalPolishSelfTest ===\n");
			__this_01.report = pSVar5;
			func_0x026009b8(&__this_01.report,pSVar5);
			pSVar6 = Wardraft_Dev_FinalPolishSelfTest.SmoothTurnPart(__this_01,method_00);
			this.__2__current = pSVar6;
			func_0x026009b8(&this.__2__current,pSVar6);
			this.__1__state = 1;
		}
		else {
			bVar4 = false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_FinalPolishSelfTest_<Test>d__16_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public sealed class FinalPolishSelfTest : MonoBehaviour // TypeDefIndex: 940
{
	// Fields
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x0
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0x10
	private int failures; // 0x20
	private StringBuilder report; // 0x28

	// Properties
	public static bool Running { get; set; }
	public static string LastReport { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static bool get_Running()
	{
		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FinalPolishSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FinalPolishSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FinalPolishSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Dev_FinalPolishSelfTest._LastReport_k__BackingField;
		*ppSVar4 = value;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_FinalPolishSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_FinalPolishSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_FinalPolishSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_FinalPolishSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		System_String_o **ppSVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		if (ok) {
			ppSVar4 = &"PASS ";
		}
		else {
			this.failures = this.failures + 1;
			ppSVar4 = &"FAIL ";
		}
		pSVar1 = System_String.Concat(*ppSVar4,what);
		System_Text_StringBuilder.AppendLine(this.report,pSVar1);
		pSVar1 = System_String.Concat("[FinalPolishSelfTest] ",pSVar1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar2)(pUVar8,3,pSVar1,puVar2[1]);
		return;
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;

		pSVar1 = Wardraft_Dev_FinalPolishSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(FinalPolishSelfTest.<Test>d__16))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FinalPolishSelfTest_<Test>d__16_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(FinalPolishSelfTest.<SmoothTurnPart>d__17))]
	private IEnumerator SmoothTurnPart()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_FinalPolishSelfTest_<SmoothTurnPart>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void VoicePart()
	{
		bool bVar1;
		bool bVar2;
		int d;
		UnityEngine_Object_o *obj;
		UnityEngine_AudioSource_o *__this_00;
		Wardraft_Voice_VoiceSpeakerSetup_o *__this_01;
		Il2CppObject *pIVar3;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		float fVar5;
		float fVar6;
		float fStack_5c;
		float fStack_58;
		int iStack_54;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		d = Wardraft_CargoPlane_Destinations.get_Current();
		bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(d);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		if (bVar1) {
			bVar1 = Wardraft_CargoPlane_Destinations.MatchPrivate;
			obj = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(obj,"[FP11 speaker]");
			__this_00 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			__this_01 =  UnityEngine_GameObject.AddComponent<object>(obj,  Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerSetup>__);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.MatchPrivate = false;
			Wardraft_Voice_VoiceSpeakerSetup.Apply(__this_01);
			fVar5 = UnityEngine_AudioSource.get_spatialBlend(__this_00);
			Wardraft_CargoPlane_Destinations.MatchPrivate = true;
			Wardraft_Voice_VoiceSpeakerSetup.Apply(__this_01);
			fVar6 = UnityEngine_AudioSource.get_spatialBlend(__this_00);
			bVar2 = false;
			if ((0.9 < fVar5) && (fVar6 == 0.0)) {
				bVar2 = UnityEngine_AudioSource.get_mute(__this_00);
				bVar2 = (bool)(~bVar2 & 1);
			}
			fStack_58 = fVar5;
			pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_58);
			fStack_5c = fVar6;
			arg1 = func_0x02600b74(float_TypeInfo,&fStack_5c);
			method_00 = 0x0;
			pSVar4 = System_String.Format("11 voice: public match = 3D ({0:F2}), private (code) match = everyone at full volume, no distance ({1:F2})",pIVar3,arg1);
			Wardraft_Dev_FinalPolishSelfTest.Check(this,bVar2,pSVar4,method_00);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Destinations.MatchPrivate = bVar1;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(obj);
		}
		else {
			iStack_54 = Wardraft_CargoPlane_Destinations.get_Current();
			pIVar3 = func_0x02600b74(Wardraft_CargoPlane_Destination_TypeInfo,&iStack_54);
			pSVar4 = System_String.Format("11 needs a match destination (now {0})",pIVar3);
			Wardraft_Dev_FinalPolishSelfTest.Check(this,false,pSVar4,in_x3);
		}
		return;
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Dev_FinalPolishSelfTest._LastReport_k__BackingField;
		*ppSVar4 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar4 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar4 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	[CompilerGenerated]
	internal static float <SmoothTurnPart>g__Yaw|17_0(ref FinalPolishSelfTest.<>c__DisplayClass17_0 )
	{
		UnityEngine_Transform_o *this;
		undefined1 auVar1 [16];
		undefined4 uVar2;
		undefined8 uVar3;
		UnityEngine_Vector3_o UVar4;

		uVar3 = param_2._8_8_;
		uVar2 = param_2._4_4_;
		if ((*param_3 != null) && (this = UnityEngine_Component.get_transform(*param_3), this != null)) {
			UVar4 = UnityEngine_Transform.get_eulerAngles(this);
			auVar1._4_4_ = uVar2;
			auVar1._0_4_ = UVar4.y;
			auVar1._8_8_ = uVar3;
			return auVar1;
		}
		ThrowNullReferenceException();
	}
}

