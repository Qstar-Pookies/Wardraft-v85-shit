// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct KillStreakSelfTest.<>c__DisplayClass17_0 // TypeDefIndex: 1183
{
	// Fields
	public CombatNetwork core; // 0x0
	public PropertyInfo lastKill; // 0x8
	public MethodInfo onKill; // 0x10
	public CombatFeedback fb; // 0x18
}

// Namespace: 
[CompilerGenerated]
private sealed class KillStreakSelfTest.<Test>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1184
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillStreakSelfTest <>4__this; // 0x20
	private KillStreakSelfTest.<>c__DisplayClass17_0 <>8__1; // 0x28
	private DeathScreenSettings <s>5__2; // 0x48
	private KillNotice <kn>5__3; // 0x50
	private int <msgs>5__4; // 0x58
	private int <itemMsgs>5__5; // 0x5C
	private int <snd>5__6; // 0x60
	private int <layers>5__7; // 0x64
	private DeathScreen <screen>5__8; // 0x68
	private float <f1>5__9; // 0x70
	private int <i>5__10; // 0x74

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
		Il2CppType *handle;
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		Wardraft_Combat_CombatSettings_o *pWVar6;
		Wardraft_Combat_CombatFeedback_c *pWVar7;
		System_String_o *pSVar8;
		System_Object_array *pSVar9;
		System_String_o *pSVar10;
		long lVar11;
		Il2CppObject *pIVar12;
		UnityEngine_Transform_o *pUVar13;
		UnityEngine_Camera_o *pUVar14;
		UnityEngine_Transform_o *__this_00;
		undefined8 uVar15;
		System_String_array *values;
		Wardraft_Audio_SoundSet_o *pWVar16;
		Wardraft_Combat_CombatFeedback_o *pWVar17;
		System_Type_o *pSVar18;
		System_Reflection_MethodInfo_o *pSVar19;
		System_Reflection_PropertyInfo_o *pSVar20;
		Il2CppObject *pIVar21;
		Il2CppObject *arg2;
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
		MethodInfo *in_x3;
		MethodInfo *pMVar22;
		Wardraft_Dev_KillStreakSelfTest_StaticFields *pWVar23;
		Wardraft_Combat_KillNotice_o *pWVar24;
		Wardraft_Combat_KillStreak_o *pWVar25;
		Wardraft_Combat_CombatNetwork_o *pWVar26;
		System_String_o **ppSVar27;
		Wardraft_Network_Items_ItemNetwork_o *pWVar28;
		Wardraft_Combat_CombatNetwork_StaticFields *pWVar29;
		System_Text_StringBuilder_o *pSVar30;
		Wardraft_Dev_KillStreakSelfTest_o *__this_01;
		Wardraft_Combat_KillNotice_o **ppWVar31;
		Wardraft_Combat_DeathScreen_o *pWVar32;
		Wardraft_Combat_CombatFeedback_o **ppWVar33;
		Wardraft_Combat_DeathScreenSettings_o **ppWVar34;
		Wardraft_Combat_DeathScreenSettings_o *pWVar35;
		System_Reflection_MethodInfo_o **ppSVar36;
		System_Reflection_PropertyInfo_o **ppSVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		double dVar41;
		float fVar42;
		float fVar43;
		float fVar44;
		float fVar45;
		float fVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o UVar48;
		System_Nullable_float__o SStack_b8;
		int iStack_b0;
		int iStack_ac;
		float fStack_a8;
		float fStack_a4;

		if (0x14 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
				method = extraout_x1_02;
			}
			pWVar23 = Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields;
			pWVar23._Running_k__BackingField = true;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
				pWVar23 = Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields;
			}
			pWVar29 = Wardraft_Combat_CombatNetwork_TypeInfo.static_fields;
			pWVar23.keepSanity = pWVar29.HitSanityChecks;
			pWVar29.HitSanityChecks = false;
			if (__this_01 == null) break;
			__this_01.failures = 0;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Combat_KillNotice.DeferCard = false;
			pSVar30 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar30,"=== Kill streak self-test ===\n");
			__this_01.report = pSVar30;
			func_0x026009b8(&__this_01.report,pSVar30);
			pWVar35 = Wardraft_Combat_DeathScreenSettings.Get();
			ppWVar34 = &this._s_5__2;
			*ppWVar34 = pWVar35;
			func_0x026009b8(ppWVar34,pWVar35);
			pWVar6 = Wardraft_Combat_CombatSettings.Get();
			pWVar25 = func_0x02600c80(Wardraft_Combat_KillStreak_TypeInfo);
			Wardraft_Combat_KillStreak.ctor(pWVar25);
			if (pWVar25 == null) break;
			pWVar25.Window = 4.0;
			iVar5 = Wardraft_Combat_KillStreak.RegisterKill(pWVar25,10.0);
			fVar38 = (float)Wardraft_Combat_KillStreak.RegisterKill(pWVar25,13.9);
			fVar40 = (float)Wardraft_Combat_KillStreak.RegisterKill(pWVar25,17.9);
			iVar3 = Wardraft_Combat_KillStreak.RegisterKill(pWVar25,21.0);
			iVar4 = Wardraft_Combat_KillStreak.RegisterKill(pWVar25,24.5);
			if ((iVar5 == 1) && (fVar38 == 2.8026e-45)) {
				if (fVar40 == 4.2039e-45) {
					if (iVar3 == 4) {
						bVar1 = iVar4 == 5;
					}
					else {
						bVar1 = false;
					}
				}
				else {
					bVar1 = false;
				}
			}
			else {
				bVar1 = false;
			}
			pSVar9 = func_0x02600adc(object___TypeInfo,5);
			SStack_b8._0_4_ = iVar5;
			pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
			if (pSVar9 == null) break;
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((int)pSVar9.Length == 0) goto code_r0x02a238d8;
			pSVar9[0] = pIVar21;
			func_0x026009b8(pSVar9.m_Items,pIVar21);
			fStack_a4 = fVar38;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_a4);
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 2) goto code_r0x02a238d8;
			pSVar9[1] = pIVar21;
			func_0x026009b8(pSVar9.m_Items + 1,pIVar21);
			fStack_a8 = fVar40;
			pIVar21 = func_0x02600b74(int_TypeInfo,&fStack_a8);
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 3) goto code_r0x02a238d8;
			pSVar9[2] = pIVar21;
			func_0x026009b8(pSVar9.m_Items + 2,pIVar21);
			iStack_ac = iVar3;
			pIVar21 = func_0x02600b74(int_TypeInfo,&iStack_ac);
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 4) goto code_r0x02a238d8;
			pSVar9[3] = pIVar21;
			func_0x026009b8(pSVar9.m_Items + 3,pIVar21);
			iStack_b0 = iVar4;
			pIVar21 = func_0x02600b74(int_TypeInfo,&iStack_b0);
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 5) goto code_r0x02a238d8;
			pSVar9[4] = pIVar21;
			func_0x026009b8(pSVar9.m_Items + 4,pIVar21);
			pSVar8 = System_String.Format("kills 3.9 / 4.0 / 3.1 / 3.5 s apart: streak {0} {1} {2} {3} {4}",pSVar9);
			if (__this_01 == null) break;
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
			iVar5 = Wardraft_Combat_KillStreak.RegisterKill(pWVar25,28.6);
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,iVar5 == 1,"a kill 4.1 s after the last one starts a new streak",in_x3);
			Wardraft_Combat_KillStreak.RegisterKill(pWVar25,30.0);
			Wardraft_Combat_KillStreak.Reset(pWVar25);
			if (pWVar25._Count_k__BackingField == 0) {
				iVar5 = Wardraft_Combat_KillStreak.RegisterKill(pWVar25,30.5);
				bVar1 = iVar5 == 1;
			}
			else {
				bVar1 = false;
			}
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"reset (death): the next kill is a single kill",in_x3);
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,1);
			bVar1 = System_String.op_Equality(pSVar8,"");
			if (bVar1) {
				if (*ppWVar34 == null) break;
				pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,2);
				bVar1 = System_String.op_Equality(pSVar8,"DOUBLE KILL");
				if (!bVar1) goto code_r0x02a22d54;
				if (*ppWVar34 == null) break;
				pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,3);
				bVar1 = System_String.op_Equality(pSVar8,"TRIPLE KILL");
				if (bVar1) {
					if (*ppWVar34 == null) break;
					pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,4);
					bVar1 = System_String.op_Equality(pSVar8,"QUAD KILL");
					if (bVar1) {
						if (*ppWVar34 == null) break;
						pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,5);
						bVar1 = System_String.op_Equality(pSVar8,"5X KILL");
						if (bVar1) {
							if (*ppWVar34 == null) break;
							pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,6);
							bVar1 = System_String.op_Equality(pSVar8,"6X KILL");
							if (!bVar1) goto code_r0x02a231f8;
							if (*ppWVar34 == null) break;
							pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,0xb);
							bVar1 = System_String.op_Equality(pSVar8,"11X KILL");
						}
						else {
							bVar1 = false;
						}
					}
					else {
						bVar1 = false;
					}
				}
				else {
		code_r0x02a231f8:
					bVar1 = false;
				}
			}
			else {
		code_r0x02a22d54:
				bVar1 = false;
			}
			values = func_0x02600adc(string___TypeInfo,0xb);
			if (values == null) break;
			if ((int)values.Length == 0) goto code_r0x02a238d8;
			values[0] = "labels: '";
			func_0x026009b8();
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,2);
			if ((uint)values.Length < 2) goto code_r0x02a238d8;
			values[1] = pSVar8;
			func_0x026009b8(values.m_Items + 1,pSVar8);
			if ((uint)values.Length < 3) goto code_r0x02a238d8;
			values[2] = "' '";
			func_0x026009b8();
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,3);
			if ((uint)values.Length < 4) goto code_r0x02a238d8;
			values[3] = pSVar8;
			func_0x026009b8(values.m_Items + 3,pSVar8);
			if ((uint)values.Length < 5) goto code_r0x02a238d8;
			values[4] = "' '";
			func_0x026009b8();
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,4);
			if ((uint)values.Length < 6) goto code_r0x02a238d8;
			values[5] = pSVar8;
			func_0x026009b8(values.m_Items + 5,pSVar8);
			if ((uint)values.Length < 7) goto code_r0x02a238d8;
			values[6] = "' '";
			func_0x026009b8();
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,5);
			if ((uint)values.Length < 8) goto code_r0x02a238d8;
			values[7] = pSVar8;
			func_0x026009b8(values.m_Items + 7,pSVar8);
			if ((uint)values.Length < 9) goto code_r0x02a238d8;
			values[8] = "' '";
			func_0x026009b8();
			if (*ppWVar34 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(*ppWVar34,6);
			if ((uint)values.Length < 10) goto code_r0x02a238d8;
			values[9] = pSVar8;
			func_0x026009b8(values.m_Items + 9,pSVar8);
			if ((uint)values.Length < 0xb) goto code_r0x02a238d8;
			values[10] = "'";
			func_0x026009b8();
			pSVar8 = System_String.Concat(values);
			if (__this_01 == null) break;
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
			pWVar35 = *ppWVar34;
			if (pWVar35 == null) break;
			fVar38 = pWVar35.killStreakWindow;
			if (cRam0000000005e092c3 == '\0') {
				func_0x02600a0c(&UnityEngine_Mathf_TypeInfo);
				cRam0000000005e092c3 = '\x01';
				pWVar35 = *ppWVar34;
			}
			if (pWVar35 == null) break;
			fVar40 = ABS(fVar38);
			if (fVar40 <= 4.0) {
				fVar40 = 4.0;
			}
			SStack_b8._0_4_ = pWVar35.killStreakWindow;
			fVar43 = UnityEngine_Mathf.Epsilon * 8.0;
			fVar42 = fVar40 * 1e-06;
			if (fVar40 * 1e-06 <= fVar43) {
				fVar42 = fVar43;
			}
			pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_b8);
			pSVar8 = System_String.Format("streak window {0} s",pIVar21);
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,ABS(4.0 - fVar38) < fVar42,pSVar8,in_x3);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Combat_CombatFeedback.StreakLayer(1);
			if (pWVar16 == null) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar16 = Wardraft_Combat_CombatFeedback.StreakLayer(2);
				if (pWVar6 == null) break;
				if (pWVar16 == pWVar6.streakDouble) {
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar16 = Wardraft_Combat_CombatFeedback.StreakLayer(3);
					if (pWVar16 != pWVar6.streakTriple) goto code_r0x02a23230;
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar16 = Wardraft_Combat_CombatFeedback.StreakLayer(4);
					if (pWVar16 == pWVar6.streakQuad) {
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar16 = Wardraft_Combat_CombatFeedback.StreakLayer(9);
						bVar1 = pWVar16 == pWVar6.streakQuad;
					}
					else {
						bVar1 = false;
					}
				}
				else {
		code_r0x02a23230:
					bVar1 = false;
				}
				if (__this_01 == null) break;
			}
			else {
				bVar1 = false;
			}
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"sound layer per step: none / double / triple / quad (quad+)",in_x3);
			if (pWVar6 == null) break;
			pWVar16 = pWVar6.streakDouble;
			pMVar22 = extraout_x1_03;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar22 = extraout_x1_04;
			}
			bVar1 = Wardraft_Dev_KillStreakSelfTest.Has(pWVar16,pMVar22);
			if (bVar1) {
				pWVar16 = pWVar6.streakTriple;
				pMVar22 = extraout_x1_05;
				if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_06;
				}
				bVar1 = Wardraft_Dev_KillStreakSelfTest.Has(pWVar16,pMVar22);
				if (!bVar1) goto code_r0x02a232bc;
				pWVar16 = pWVar6.streakQuad;
				pMVar22 = extraout_x1_07;
				if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar22 = extraout_x1_08;
				}
				bVar1 = Wardraft_Dev_KillStreakSelfTest.Has(pWVar16,pMVar22);
			}
			else {
		code_r0x02a232bc:
				bVar1 = false;
			}
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"streak layer clips assigned",in_x3);
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			(this.__8__1).core = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			func_0x026009b8(&this.__8__1);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 =  UnityEngine_Object.FindObjectOfType<object>( Method_UnityEngine_Object_FindObjectOfType<CombatFeedback>__);
			ppWVar33 = &(this.__8__1).fb;
			*ppWVar33 = pWVar17;
			func_0x026009b8(ppWVar33,pWVar17);
			handle = Wardraft_Combat_CombatFeedback_var;
			if ((System_Type_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
			if (pSVar18 == null) break;
			in_x3 = 0x0;
			pSVar19 = System_Type.GetMethod(pSVar18,"OnKill",0x24);
			ppSVar36 = &(this.__8__1).onKill;
			*ppSVar36 = pSVar19;
			func_0x026009b8(ppSVar36,pSVar19);
			pSVar18 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)Wardraft_Combat_CombatNetwork_var);
			if (pSVar18 == null) break;
			pSVar20 = System_Type.GetProperty(pSVar18,"LastConfirmedKill");
			ppSVar37 = &(this.__8__1).lastKill;
			*ppSVar37 = pSVar20;
			func_0x026009b8(ppSVar37,pSVar20);
			if ((this.__8__1).core != null) {
				pWVar17 = *ppWVar33;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Equality(pWVar17,null);
				if (((!bVar1) && (bVar1 = System_Reflection_MethodInfo.op_Equality(*ppSVar36,null), !bVar1)) && (bVar1 = System_Reflection_PropertyInfo.op_Equality(*ppSVar37,null), !bVar1)) goto code_r0x02a21068;
			}
			ppSVar27 = &"needs the combat network + CombatFeedback";
			bVar1 = false;
			goto code_r0x02a23478;
		case 1:
			this.__1__state = -1;
		code_r0x02a21068:
			pWVar26 = (this.__8__1).core;
			if (pWVar26 != null) {
				bVar1 = pWVar26._LocalDead_k__BackingField;
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				if (bVar1 == false) {
					this.__1__state = 2;
					return true;
				}
				this.__1__state = 1;
				return true;
			}
			break;
		case 2:
			this.__1__state = -1;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
			}
			pWVar24 = Wardraft_Combat_KillNotice.Get();
			ppWVar31 = &this._kn_5__3;
			*ppWVar31 = pWVar24;
			func_0x026009b8(ppWVar31,pWVar24);
			if (*ppWVar31 != null) {
				Wardraft_Combat_KillNotice.ResetStreak(*ppWVar31);
				pWVar26 = (this.__8__1).core;
				if (pWVar26 != null) {
					this._msgs_5__4 = pWVar26._MessagesSent_k__BackingField;
					pWVar28 = Wardraft_Network_Items_ItemNetwork._Main_k__BackingField;
					iVar5 = 0;
					if (pWVar28 != null) {
						iVar5 = pWVar28._MessagesSent_k__BackingField;
					}
					this._itemMsgs_5__5 = iVar5;
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar7 = Wardraft_Combat_CombatFeedback_TypeInfo;
					this._snd_5__6 = Wardraft_Combat_CombatFeedback. _KillConfirmSounds_k__BackingField;
					if ((pWVar7._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar7 = Wardraft_Combat_CombatFeedback_TypeInfo;
					}
					this._layers_5__7 = pWVar7.static_fields._StreakSounds_k__BackingField;
					if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("MartenC5Data",0,0,&this.__8__1);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 3;
					goto code_r0x02a237f8;
				}
			}
			break;
		case 3:
			pWVar26 = (this.__8__1).core;
			this.__1__state = -1;
			if (pWVar26 == null) break;
			pSVar8 = Wardraft_Combat_CombatNetwork.PlayerName(pWVar26,9);
			if ((pSVar8 == null) || (bVar1 = System_String.op_Inequality(pSVar8,""), !bVar1)) {
				pSVar8 = "Player 9";
			}
			pWVar35 = this._s_5__2;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar8 = Wardraft_Combat_DeathMessages.PopupName(pSVar8,pWVar35);
			if (this._kn_5__3 == null) break;
			iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3);
			if (iVar5 == 1) {
				if (this._kn_5__3 == null) break;
				pSVar10 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
				bVar1 = System_String.op_Equality(pSVar10,"");
				if (!bVar1) goto code_r0x02a21f18;
				if (this._kn_5__3 == null) break;
				pSVar10 = Wardraft_Combat_KillNotice.TextOf(this._kn_5__3,0);
				bVar1 = System_String.op_Equality(pSVar10,pSVar8);
				if (bVar1) {
					if (this._kn_5__3 == null) break;
					pSVar8 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
					if ((this._s_5__2 == null) || (pSVar10 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(this._s_5__2,"MartenC5Data"), pSVar10 == null)) break;
					pSVar10 = System_String.ToUpperInvariant(pSVar10);
					bVar1 = System_String.op_Equality(pSVar8,pSVar10);
					if (bVar1) {
						if (this._kn_5__3 == null) break;
						bVar1 = Wardraft_Combat_KillNotice.get_WeaponIconShown(this._kn_5__3);
					}
					else {
						bVar1 = false;
					}
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x02a21f18:
				bVar1 = false;
			}
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			if ((this._kn_5__3 == null) || (pSVar8 = Wardraft_Combat_KillNotice.TextOf(this._kn_5__3,0), pSVar9 == null)) break;
			if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((int)pSVar9.Length != 0) {
				pSVar9[0] = pSVar8;
				func_0x026009b8(pSVar9.m_Items,pSVar8);
				if (this._kn_5__3 == null) break;
				pSVar8 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
				if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
				if ((uint)pSVar9.Length < 2) goto code_r0x02a238d8;
				pSVar9[1] = pSVar8;
				func_0x026009b8(pSVar9.m_Items + 1,pSVar8);
				if (this._kn_5__3 == null) break;
				bVar2 = Wardraft_Combat_KillNotice.get_WeaponIconShown(this._kn_5__3);
				SStack_b8.hasValue = bVar2;
				pIVar21 = func_0x02600b74(bool_TypeInfo,&SStack_b8);
				if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
				if ((uint)pSVar9.Length < 3) goto code_r0x02a238d8;
				pSVar9[2] = pIVar21;
				func_0x026009b8(pSVar9.m_Items + 2,pIVar21);
				if (this._kn_5__3 == null) break;
				pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
				if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
				if ((uint)pSVar9.Length < 4) goto code_r0x02a238d8;
				pSVar9[3] = pSVar8;
				func_0x026009b8(pSVar9.m_Items + 3,pSVar8);
				pSVar8 = System_String.Format("first kill: '{0}' / '{1}', icon {2}, no streak line ('{3}')",pSVar9);
				if (__this_01 != null) {
					Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Combat_CombatFeedback. _KillConfirmSounds_k__BackingField == this._snd_5__6 + 1) {
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = Wardraft_Combat_CombatFeedback. _StreakSounds_k__BackingField == this._layers_5__7;
					}
					else {
						bVar1 = false;
					}
					if (__this_01 != null) {
						Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"first kill: the normal kill sound, no streak layer",in_x3);
						if (this._kn_5__3 != null) {
							pUVar13 = Wardraft_Combat_KillNotice.RowTransform(this._kn_5__3,0);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pUVar13,null);
							fVar38 = 0.0;
							if (bVar1) {
								pUVar14 = UnityEngine_Camera.get_main();
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								bVar1 = UnityEngine_Object.op_Inequality(pUVar14,null);
								fVar38 = 0.0;
								if (bVar1) {
									pUVar14 = UnityEngine_Camera.get_main();
									if ((pUVar14 == null) || (__this_00 = UnityEngine_Component.get_transform(pUVar14), __this_00 == null)) break;
									UVar47 = UnityEngine_Transform.get_forward(__this_00);
									fVar43 = UVar47.z;
									fVar42 = UVar47.y;
									fVar40 = UVar47.x;
									if (pUVar13 == null) break;
									UVar47 = UnityEngine_Transform.get_position(pUVar13);
									pUVar14 = UnityEngine_Camera.get_main();
									if ((pUVar14 == null) || (pUVar13 = UnityEngine_Component.get_transform(pUVar14), pUVar13 == null)) break;
									UVar48 = UnityEngine_Transform.get_position(pUVar13);
									fVar46 = UVar47.x - UVar48.x;
									fVar45 = UVar47.y - UVar48.y;
									fVar44 = UVar47.z - UVar48.z;
									if ((System_Math_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									fVar39 = SQRT((fVar43 * fVar43 + fVar40 * fVar40 + fVar42 * fVar42) * (fVar44 * fVar44 + fVar46 * fVar46 + fVar45 * fVar45));
									if (1e-15 <= fVar39) {
										fVar39 = (fVar43 * fVar44 + fVar40 * fVar46 + fVar42 * fVar45) / fVar39;
										if (fVar39 < -1.0) {
											fVar39 = -1.0;
										}
										if ((System_Math_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										dVar41 = (double)FUN_05699c10((double)fVar39);
										fVar38 = (float)dVar41 * 57.29578;
									}
								}
							}
							pWVar24 = this._kn_5__3;
							if (pWVar24 != null) {
								fVar40 = (pWVar24.cardSize).x;
								if ((0.5 <= fVar40) || (0.2 <= (pWVar24.cardSize).y)) {
									bVar1 = false;
								}
								else if (fVar38 <= 6.0) {
									bVar1 = false;
								}
								else {
									bVar1 = fVar38 < 25.0;
								}
								SStack_b8._0_4_ = fVar40;
								pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_b8);
								if (this._kn_5__3 != null) {
									fStack_a4 = (this._kn_5__3.cardSize).y;
									pIVar12 = func_0x02600b74(float_TypeInfo,&fStack_a4);
									fStack_a8 = fVar38;
									arg2 = func_0x02600b74(float_TypeInfo,&fStack_a8);
									pSVar8 = System_String.Format("small card {0:F2} x {1:F2} m, {2:F0}° from the view centre (below the sights)",pIVar21,pIVar12,arg2);
									if (__this_01 != null) {
										Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,arg2);
										pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar21,1.5);
										this.__2__current = pIVar21;
										func_0x026009b8(&this.__2__current,pIVar21);
										iVar5 = 4;
										goto code_r0x02a237f8;
									}
								}
							}
						}
					}
				}
				break;
			}
			goto code_r0x02a238d8;
		case 4:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("PistolData",0,0,&this.__8__1);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 5;
			goto code_r0x02a237f8;
		case 5:
			this.__1__state = -1;
			if (this._kn_5__3 == null) break;
			iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3);
			if (iVar5 == 1) {
				pWVar24 = this._kn_5__3;
				if (pWVar24 == null) break;
				if (pWVar24._CardsBuilt_k__BackingField != 1) goto code_r0x02a21b08;
				pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(pWVar24);
				bVar1 = System_String.op_Equality(pSVar8,"DOUBLE KILL");
				if (bVar1) {
					if (this._kn_5__3 == null) break;
					pSVar8 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
					if ((this._s_5__2 == null) || (pSVar10 = Wardraft_Combat_DeathScreenSettings.GunDisplayName(this._s_5__2,"PistolData"), pSVar10 == null)) break;
					pSVar10 = System_String.ToUpperInvariant(pSVar10);
					bVar1 = System_String.op_Equality(pSVar8,pSVar10);
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x02a21b08:
				bVar1 = false;
			}
			if (this._kn_5__3 != null) {
				pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
				if (this._kn_5__3 != null) {
					SStack_b8._0_4_ = this._kn_5__3._CardsBuilt_k__BackingField;
					pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
					if (this._kn_5__3 != null) {
						pSVar10 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
						pSVar8 = System_String.Format("2nd kill 1.5 s later: '{0}' on the SAME card (cards {1}), weapon '{2}'",pSVar8,pIVar21, pSVar10);
						if (__this_01 != null) {
							Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,pSVar10);
							if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_Combat_CombatFeedback. _StreakSounds_k__BackingField == this._layers_5__7 + 1) {
								if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_Combat_CombatFeedback. _LastStreakSound_k__BackingField == 2;
							}
							else {
								bVar1 = false;
							}
							if (__this_01 != null) {
								Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"double kill: kill sound + the double layer",pSVar10);
								pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar21,3.9);
								this.__2__current = pIVar21;
								func_0x026009b8(&this.__2__current,pIVar21);
								iVar5 = 6;
								goto code_r0x02a237f8;
							}
						}
					}
				}
			}
			break;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("",1,0,&this.__8__1);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 7;
			return true;
		case 7:
			this.__1__state = -1;
			if (this._kn_5__3 == null) break;
			pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
			bVar1 = System_String.op_Equality(pSVar8,"TRIPLE KILL");
			if (bVar1) {
				if (this._kn_5__3 == null) break;
				pSVar8 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
				if (this._s_5__2 == null) break;
				bVar1 = System_String.op_Equality(pSVar8,this._s_5__2.killPopupKnife);
				if (!bVar1) goto code_r0x02a21c50;
				if (this._kn_5__3 == null) break;
				bVar1 = Wardraft_Combat_KillNotice.get_WeaponIconShown(this._kn_5__3);
				if (bVar1) {
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Combat_CombatFeedback. _LastStreakSound_k__BackingField == 3;
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x02a21c50:
				bVar1 = false;
			}
			if (this._kn_5__3 == null) break;
			pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
			if (this._kn_5__3 == null) break;
			pSVar10 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
			if (this._kn_5__3 == null) break;
			bVar2 = Wardraft_Combat_KillNotice.get_WeaponIconShown(this._kn_5__3);
			SStack_b8.hasValue = bVar2;
			pIVar21 = func_0x02600b74(bool_TypeInfo,&SStack_b8);
			pSVar8 = System_String.Format("3rd kill 3.9 s later (knife): '{0}', '{1}', icon {2}",pSVar8,pSVar10,pIVar21);
			if (__this_01 == null) break;
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,pIVar21);
			this._i_5__10 = 4;
			goto code_r0x02a222dc;
		case 8:
			this.__1__state = -1;
			bVar1 = this._i_5__10 == 5;
			ppSVar27 = &"";
			if (!bVar1) {
				ppSVar27 = &"Taiga39Data";
			}
			pSVar8 = *ppSVar27;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0(pSVar8,(ulong)bVar1 << 1,0,&this.__8__1);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 9;
			goto code_r0x02a237f8;
		case 9:
			this.__1__state = -1;
			if (this._s_5__2 == null) break;
			pSVar8 = Wardraft_Combat_DeathScreenSettings.StreakLabel(this._s_5__2,this._i_5__10);
			if (this._kn_5__3 == null) break;
			pSVar10 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
			bVar1 = System_String.op_Equality(pSVar10,pSVar8);
			if (bVar1) {
				if (this._kn_5__3 == null) break;
				iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3);
				if (iVar5 != 1) goto code_r0x02a22168;
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Combat_CombatFeedback. _LastStreakSound_k__BackingField == this._i_5__10;
			}
			else {
		code_r0x02a22168:
				bVar1 = false;
			}
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			SStack_b8._0_4_ = this._i_5__10;
			pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
			if (pSVar9 == null) break;
			if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((int)pSVar9.Length == 0) goto code_r0x02a238d8;
			pSVar9[0] = pIVar21;
			func_0x026009b8(pSVar9.m_Items,pIVar21);
			if (this._kn_5__3 == null) break;
			pSVar10 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
			if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 2) goto code_r0x02a238d8;
			pSVar9[1] = pSVar10;
			func_0x026009b8(pSVar9.m_Items + 1,pSVar10);
			if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 3) goto code_r0x02a238d8;
			pSVar9[2] = pSVar8;
			func_0x026009b8(pSVar9.m_Items + 2,pSVar8);
			if (this._kn_5__3 == null) break;
			pSVar8 = Wardraft_Combat_KillNotice.get_WeaponText(this._kn_5__3);
			if ((pSVar8 != null) && (lVar11 = func_0x02600b70(pSVar8,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			if ((uint)pSVar9.Length < 4) goto code_r0x02a238d8;
			pSVar9[3] = pSVar8;
			func_0x026009b8(pSVar9.m_Items + 3,pSVar8);
			pSVar8 = System_String.Format("kill {0}: '{1}' (want '{2}'), weapon '{3}'",pSVar9);
			if (__this_01 == null) break;
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
			iVar5 = this._i_5__10 + 1;
			this._i_5__10 = iVar5;
			if (6 < iVar5) {
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CombatFeedback._KillConfirmSounds_k__BackingField == this._snd_5__6 + 6) {
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_Combat_CombatFeedback. _StreakSounds_k__BackingField == this._layers_5__7 + 5;
				}
				else {
					bVar1 = false;
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SStack_b8._0_4_ = Wardraft_Combat_CombatFeedback. _KillConfirmSounds_k__BackingField - this._snd_5__6;
				pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
				if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fStack_a4 = (float)(Wardraft_Combat_CombatFeedback. _StreakSounds_k__BackingField - this._layers_5__7);
				pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_a4);
				pMVar22 = 0x0;
				pSVar8 = System_String.Format("6 kills = 6 kill sounds + 5 streak layers ({0} / {1})",pIVar21,pIVar12);
				Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,pMVar22);
				pWVar26 = (this.__8__1).core;
				if (pWVar26 != null) {
					if (pWVar26._MessagesSent_k__BackingField == this._msgs_5__4) {
						pWVar28 = Wardraft_Network_Items_ItemNetwork. _Main_k__BackingField;
						if (pWVar28 == null) {
							bVar1 = true;
						}
						else {
							bVar1 = pWVar28._MessagesSent_k__BackingField == this._itemMsgs_5__5;
						}
					}
					else {
						bVar1 = false;
					}
					Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,"no network messages (local only)",pMVar22);
					pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar21,2.0);
					this.__2__current = pIVar21;
					func_0x026009b8(&this.__2__current,pIVar21);
					iVar5 = 10;
					goto code_r0x02a237f8;
				}
				break;
			}
		code_r0x02a222dc:
			pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar21,0.4);
			this.__2__current = pIVar21;
			func_0x026009b8(&this.__2__current,pIVar21);
			iVar5 = 8;
			goto code_r0x02a237f8;
		case 10:
			this.__1__state = -1;
			if (this._kn_5__3 != null) {
				iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3);
				if (iVar5 == 1) {
					if (this._kn_5__3 == null) break;
					fVar38 = Wardraft_Combat_KillNotice.AlphaOf(this._kn_5__3,0);
					bVar1 = 0.95 < fVar38;
				}
				else {
					bVar1 = false;
				}
				if (this._kn_5__3 != null) {
					fVar38 = Wardraft_Combat_KillNotice.AlphaOf(this._kn_5__3,0);
					SStack_b8._0_4_ = fVar38;
					pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_b8);
					pSVar8 = System_String.Format("2.0 s after the last kill the card still shows (alpha {0:F2})",pIVar21);
					if (__this_01 != null) {
						Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
						pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
						UnityEngine_WaitForSeconds.ctor(pIVar21,1.2);
						this.__2__current = pIVar21;
						func_0x026009b8(&this.__2__current,pIVar21);
						iVar5 = 0xb;
						goto code_r0x02a237f8;
					}
				}
			}
			break;
		case 0xb:
			this.__1__state = -1;
			if ((this._kn_5__3 != null) && (iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3), __this_01 != null)) {
				Wardraft_Dev_KillStreakSelfTest.Check(__this_01,iVar5 == 0,"...and has faded out ~3 s after the last kill",in_x3);
				pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar21,1.3);
				this.__2__current = pIVar21;
				func_0x026009b8(&this.__2__current,pIVar21);
				iVar5 = 0xc;
				goto code_r0x02a237f8;
			}
			break;
		case 0xc:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("TEC9Data",0,0,&this.__8__1);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 0xd;
			goto code_r0x02a237f8;
		case 0xd:
			this.__1__state = -1;
			if (this._kn_5__3 != null) {
				pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
				bVar1 = System_String.op_Equality(pSVar8,"");
				pWVar24 = this._kn_5__3;
				if (bVar1) {
					if ((pWVar24 == null) || (pWVar24.Streak == null)) break;
					bVar1 = pWVar24.Streak._Count_k__BackingField == 1;
				}
				else {
					if (pWVar24 == null) break;
					bVar1 = false;
				}
				if (pWVar24.Streak != null) {
					SStack_b8._0_4_ = pWVar24.Streak._Count_k__BackingField;
					pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
					pSVar8 = System_String.Format("a kill 4.5 s after the last: single kill again (streak {0})",pIVar21);
					if (__this_01 != null) {
						Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
						if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("TEC9Data",0,0,&this.__8__1);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar5 = 0xe;
						goto code_r0x02a237f8;
					}
				}
			}
			break;
		case 0xe:
			this.__1__state = -1;
			if (((this._kn_5__3 != null) && (pWVar25 = this._kn_5__3.Streak, pWVar25 != null)) && (__this_01 != null)) {
				Wardraft_Dev_KillStreakSelfTest.Check(__this_01,pWVar25._Count_k__BackingField == 2,"double kill before dying",in_x3);
				pWVar26 = (this.__8__1).core;
				if (pWVar26 != null) {
					Wardraft_Combat_CombatNetwork.DebugDamageLocal(pWVar26,500);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 0xf;
					goto code_r0x02a237f8;
				}
			}
			break;
		case 0xf:
			pWVar26 = (this.__8__1).core;
			this.__1__state = -1;
			if (pWVar26 != null) {
				pWVar24 = this._kn_5__3;
				if (pWVar26._LocalDead_k__BackingField == false) {
					if (pWVar24 == null) break;
					bVar1 = false;
				}
				else {
					if ((pWVar24 == null) || (pWVar24.Streak == null)) break;
					bVar1 = pWVar24.Streak._Count_k__BackingField == 0;
				}
				if (pWVar24.Streak != null) {
					SStack_b8._0_4_ = pWVar24.Streak._Count_k__BackingField;
					pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
					pSVar8 = System_String.Format("local death: streak reset ({0})",pIVar21);
					if (__this_01 != null) {
						Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
						if (this._kn_5__3 != null) {
							iVar5 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__3);
							Wardraft_Dev_KillStreakSelfTest.Check(__this_01,iVar5 == 0,"local death: the kill card is gone at once (never over the death screen)",in_x3);
							if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_DeathScreen_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							this._screen_5__8 = Wardraft_Combat_DeathScreen._Instance_k__BackingField;
							func_0x026009b8();
							pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
							UnityEngine_WaitForSeconds.ctor(pIVar21,0.5);
							this.__2__current = pIVar21;
							func_0x026009b8(&this.__2__current,pIVar21);
							iVar5 = 0x10;
							goto code_r0x02a237f8;
						}
					}
				}
			}
			break;
		case 0x10:
			this.__1__state = -1;
			pWVar32 = this._screen_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar32,null);
			if (bVar1) {
				if (this._screen_5__8 == null) break;
				bVar1 = Wardraft_Combat_DeathScreen.get_Visible(this._screen_5__8);
				if (!bVar1) goto code_r0x02a21aa8;
				if (this._screen_5__8 == null) break;
				pSVar8 = Wardraft_Combat_DeathScreen.get_Heading(this._screen_5__8);
				if (this._s_5__2 == null) break;
				bVar1 = System_String.op_Equality(pSVar8,this._s_5__2.deathHeading);
				if (bVar1) {
					if (this._screen_5__8 == null) break;
					fVar38 = this._screen_5__8.ringFraction;
					if (fVar38 <= 0.8) {
						bVar1 = false;
					}
					else {
						bVar1 = fVar38 < 1.0;
					}
				}
				else {
					bVar1 = false;
				}
			}
			else {
		code_r0x02a21aa8:
				bVar1 = false;
			}
			pSVar9 = func_0x02600adc(object___TypeInfo,4);
			pSVar8 = "death screen: '{0}', '{1}', ring {2:F2}, '{3}'";
			if (this._screen_5__8 == null) {
				if (pSVar9 == null) break;
				pSVar10 = 0x0;
			}
			else {
				pSVar10 = Wardraft_Combat_DeathScreen.get_Heading(this._screen_5__8);
				if (pSVar9 == null) break;
				if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
			}
			if ((int)pSVar9.Length != 0) {
				pSVar9[0] = pSVar10;
				func_0x026009b8(pSVar9.m_Items,pSVar10);
				if (this._screen_5__8 == null) {
					pSVar10 = 0x0;
				}
				else {
					pSVar10 = Wardraft_Combat_DeathScreen.get_Title(this._screen_5__8);
					if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
				}
				if (1 < (uint)pSVar9.Length) {
					pSVar9[1] = pSVar10;
					func_0x026009b8(pSVar9.m_Items + 1,pSVar10);
					SStack_b8.hasValue = false;
					SStack_b8._1_3_ = 0;
					SStack_b8.value = 0.0;
					if (this._screen_5__8 != null) {
						SStack_b8.hasValue = false;
						SStack_b8._1_3_ = 0;
						SStack_b8.value = 0.0;
						System_Nullable<float>.ctor(&SStack_b8,this._screen_5__8.ringFraction, Method_System_Nullable<float>__ctor__);
					}
					pIVar21 = func_0x02600b74(System_Nullable<float>_TypeInfo,&SStack_b8);
					if ((pIVar21 != null) && (lVar11 = func_0x02600b70(pIVar21,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) {
		code_r0x02a22b08:
						uVar15 = func_0x02600cac();
						FUN_02600b5c(uVar15,0);
					}
					if (2 < (uint)pSVar9.Length) {
						pSVar9[2] = pIVar21;
						func_0x026009b8(pSVar9.m_Items + 2,pIVar21);
						if (this._screen_5__8 == null) {
							pSVar10 = 0x0;
						}
						else {
							pSVar10 = Wardraft_Combat_DeathScreen.get_CountdownText(this._screen_5__8);
							if ((pSVar10 != null) && (lVar11 = func_0x02600b70(pSVar10,(((pSVar9.obj).klass)._1).element_class), lVar11 == 0)) goto code_r0x02a22b08;
						}
						if (3 < (uint)pSVar9.Length) {
							pSVar9[3] = pSVar10;
							func_0x026009b8(pSVar9.m_Items + 3,pSVar10);
							pSVar8 = System_String.Format(pSVar8,pSVar9);
							if (__this_01 != null) {
								Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,in_x3);
								pWVar32 = this._screen_5__8;
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = UnityEngine_Object.op_Inequality(pWVar32,null);
								fVar38 = 0.0;
								if (bVar1) {
									if (this._screen_5__8 == null) break;
									fVar38 = this._screen_5__8.ringFraction;
								}
								this._f1_5__9 = fVar38;
								pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
								UnityEngine_WaitForSeconds.ctor(pIVar21,1.0);
								this.__2__current = pIVar21;
								func_0x026009b8(&this.__2__current,pIVar21);
								iVar5 = 0x11;
								goto code_r0x02a237f8;
							}
							break;
						}
					}
				}
			}
		code_r0x02a238d8:
			ThrowIndexOutOfRangeException();
		case 0x11:
			this.__1__state = -1;
			pWVar32 = this._screen_5__8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar32,null);
			if (bVar1) {
				if (this._screen_5__8 == null) break;
				fVar38 = this._f1_5__9;
				bVar1 = this._screen_5__8.ringFraction < fVar38 + -0.1;
			}
			else {
				fVar38 = this._f1_5__9;
				bVar1 = false;
			}
			SStack_b8._0_4_ = fVar38;
			pIVar21 = func_0x02600b74(float_TypeInfo,&SStack_b8);
			pSVar8 = "ring drains smoothly ({0:F2} -> {1:F2})";
			SStack_b8.hasValue = false;
			SStack_b8._1_3_ = 0;
			SStack_b8.value = 0.0;
			if (this._screen_5__8 != null) {
				SStack_b8.hasValue = false;
				SStack_b8._1_3_ = 0;
				SStack_b8.value = 0.0;
				System_Nullable<float>.ctor(&SStack_b8,this._screen_5__8.ringFraction, Method_System_Nullable<float>__ctor__);
			}
			pIVar12 = func_0x02600b74(System_Nullable<float>_TypeInfo,&SStack_b8);
			pMVar22 = 0x0;
			pSVar8 = System_String.Format(pSVar8,pIVar21,pIVar12);
			if (__this_01 == null) break;
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,pSVar8,pMVar22);
			goto code_r0x02a223b0;
		case 0x12:
			this.__1__state = -1;
		code_r0x02a223b0:
			pWVar26 = (this.__8__1).core;
			if (pWVar26 != null) {
				if (pWVar26._LocalDead_k__BackingField == false) {
					pIVar21 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar21,0.5);
					this.__2__current = pIVar21;
					func_0x026009b8(&this.__2__current,pIVar21);
					iVar5 = 0x13;
				}
				else {
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar5 = 0x12;
				}
				goto code_r0x02a237f8;
			}
			break;
		case 0x13:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillStreakSelfTest.<Test>g__Kill_17_0("PistolData",0,0,&this.__8__1);
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar5 = 0x14;
		code_r0x02a237f8:
			this.__1__state = iVar5;
			return true;
		case 0x14:
			this.__1__state = -1;
			if (this._kn_5__3 == null) break;
			pSVar8 = Wardraft_Combat_KillNotice.get_StreakText(this._kn_5__3);
			bVar1 = System_String.op_Equality(pSVar8,"");
			if (bVar1) {
				if ((this._kn_5__3 == null) || (pWVar25 = this._kn_5__3.Streak, pWVar25 == null)) break;
				bVar1 = pWVar25._Count_k__BackingField == 1;
			}
			else {
				bVar1 = false;
			}
			if (__this_01 == null) break;
			ppSVar27 = &"first kill after respawn: single kill (no streak carried over)";
		code_r0x02a23478:
			Wardraft_Dev_KillStreakSelfTest.Check(__this_01,bVar1,*ppSVar27,in_x3);
			iVar5 = __this_01.failures;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_KillStreakSelfTest._Failures_k__BackingField = iVar5;
			pSVar30 = __this_01.report;
			pSVar8 = "ALL PASSED";
			if (__this_01.failures != 0) {
				SStack_b8._0_4_ = __this_01.failures;
				pIVar21 = func_0x02600b74(int_TypeInfo,&SStack_b8);
				pSVar8 = System_String.Format("{0} FAILED",pIVar21);
			}
			if (pSVar30 != null) {
				System_Text_StringBuilder.AppendLine(pSVar30,pSVar8);
				pSVar30 = __this_01.report;
				if (pSVar30 != null) {
					pSVar8 =  (*(pSVar30.klass.vtable)._3_ToString.methodPtr) (pSVar30,(pSVar30.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_KillStreakSelfTest._LastReport_k__BackingField = pSVar8;
					func_0x026009b8(Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields,pSVar8);
					if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_Dev_KillStreakSelfTest. _LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar8);
					bVar1 = Wardraft_Dev_KillStreakSelfTest.keepSanity;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_CombatNetwork.HitSanityChecks = bVar1;
					if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Combat_KillNotice.DeferCard = true;
					if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_KillStreakSelfTest._Running_k__BackingField = false;
					return false;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KillStreakSelfTest_<Test>d__17_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class KillStreakSelfTest : MonoBehaviour // TypeDefIndex: 1185
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	private static bool keepSanity; // 0x9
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
		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillStreakSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillStreakSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillStreakSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillStreakSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillStreakSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillStreakSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillStreakSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_KillStreakSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_KillStreakSelfTest.Test(this,method);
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
		Wardraft_Dev_KillStreakSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillStreakSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_KillStreakSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields;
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

	[IteratorStateMachine(typeof(KillStreakSelfTest.<Test>d__17))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillStreakSelfTest_<Test>d__17_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private static bool Has(SoundSet set)
	{
		byte bVar1;
		UnityEngine_AudioClip_array *pUVar2;
		UnityEngine_AudioClip_o *pUVar3;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = set;
		if (((set != null) && (pUVar2 = set.clips, pUVar2 != null)) && (pUVar2.Length != 0)) {
			if ((int)pUVar2.Length != 0) {
				pUVar3 = pUVar2[0];
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = FUN_0546718c(pUVar3,0);
				return (bool)(~bVar1 & 1);
			}
			ThrowIndexOutOfRangeException(auVar4._0_8_,auVar4._8_8_);
		}
		return false;
	}

	private static void SetLastKill(CombatNetwork core, PropertyInfo prop, KillInfo k)
	{
		Il2CppType *handle;
		bool bVar1;
		System_Reflection_MethodInfo_o *left;
		System_Object_array *parameters;
		Il2CppObject *pIVar2;
		long lVar3;
		System_Type_o *pSVar4;
		System_Reflection_FieldInfo_o *this;
		undefined8 uVar5;
		undefined8 uStack_50;
		undefined8 uStack_48;
		System_String_o *pSStack_40;
		undefined8 uStack_38;

		if (prop != null) {
			left =  (*(prop.klass.vtable)._25_unknown.methodPtr) (prop,1,(prop.klass.vtable)._25_unknown.method);
			bVar1 = System_Reflection_MethodInfo.op_Inequality(left,null);
			handle = Wardraft_Combat_CombatNetwork_var;
			if (bVar1) {
				parameters = func_0x02600adc(object___TypeInfo,1);
				uStack_48._0_1_ = k.cause;
				uStack_48._1_1_ = k.self;
				uStack_48._2_1_ = k.headshot;
				uStack_48._3_1_ = k.field_0xb;
				uStack_48._4_4_ = k.time;
				uStack_50._0_4_ = k.victim;
				uStack_50._4_4_ = k.killer;
				uStack_38 = *(undefined8 *)&k.thrown;
				pSStack_40 = k.weapon;
				pIVar2 = func_0x02600b74(Wardraft_Combat_KillInfo_TypeInfo,&uStack_50);
				if (parameters != null) {
					parameters[0] = pIVar2;
					func_0x026009b8(parameters.m_Items,pIVar2);
					if (left != null) {
						System_Reflection_MethodBase.Invoke(left,core,parameters);
						return;
					}
				}
			}
			else {
				if ((System_Type_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = System_Type.GetTypeFromHandle((System_RuntimeTypeHandle_o)handle);
				if (pSVar4 != null) {
					this =  (*(pSVar4.klass.vtable)._87_unknown.methodPtr) (pSVar4,"<LastConfirmedKill>k__BackingField",0x24, (pSVar4.klass.vtable)._87_unknown.method);
					if (this != null) {
						uStack_48._0_1_ = k.cause;
						uStack_48._1_1_ = k.self;
						uStack_48._2_1_ = k.headshot;
						uStack_48._3_1_ = k.field_0xb;
						uStack_48._4_4_ = k.time;
						uStack_50._0_4_ = k.victim;
						uStack_50._4_4_ = k.killer;
						uStack_38 = *(undefined8 *)&k.thrown;
						pSStack_40 = k.weapon;
						pIVar2 = func_0x02600b74(Wardraft_Combat_KillInfo_TypeInfo,&uStack_50);
						System_Reflection_FieldInfo.SetValue(this,core,pIVar2);
					}
					return;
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
		Wardraft_Dev_KillStreakSelfTest._LastReport_k__BackingField = "";
		func_0x026009b8(Wardraft_Dev_KillStreakSelfTest_TypeInfo.static_fields,"");
		Wardraft_Dev_KillStreakSelfTest.keepSanity = true;
		return;
	}

	[CompilerGenerated]
	internal static void <Test>g__Kill|17_0(string weapon, DamageCause cause, bool thrown = False, ref KillStreakSelfTest.<>c__DisplayClass17_0 )
	{
		Wardraft_Combat_CombatNetwork_o *this;
		System_Reflection_MethodBase_o *__this_00;
		System_Reflection_PropertyInfo_o *prop;
		Il2CppObject *obj;
		System_Object_array *parameters;
		Il2CppObject *pIVar1;
		long lVar2;
		undefined8 uVar3;
		MethodInfo *method;
		Wardraft_Combat_KillInfo_o WStack_c0;
		Wardraft_Combat_KillInfo_o WStack_a0;
		Wardraft_Combat_KillInfo_o WStack_80;
		undefined1 auStack_58 [4];
		undefined4 uStack_54;

		method = param_4;
		this = *(Wardraft_Combat_CombatNetwork_o **)param_4;
		prop = *(System_Reflection_PropertyInfo_o **)(param_4 + 8);
		WStack_80.cause = 0;
		WStack_80.self = false;
		WStack_80.headshot = false;
		WStack_80._11_1_ = 0;
		WStack_80.time = 0.0;
		WStack_80.victim = 0;
		WStack_80.killer = 0;
		WStack_80._24_8_ = 0;
		WStack_80.weapon = 0x0;
		if (this != null) {
			WStack_80.killer = Wardraft_Combat_CombatNetwork.get_LocalActor(this);
			WStack_80.victim = 9;
			WStack_80.cause = param_2;
			WStack_80.weapon = param_1;
			func_0x026009b8(&WStack_80.weapon,param_1);
			WStack_80._24_8_ = CONCAT71(WStack_80._25_7_,param_3) & 0xffffffffffffff01;
			WStack_a0.cause = WStack_80.cause;
			WStack_a0.self = WStack_80.self;
			WStack_a0.headshot = WStack_80.headshot;
			WStack_a0._11_1_ = WStack_80._11_1_;
			WStack_a0.time = WStack_80.time;
			WStack_a0.victim = WStack_80.victim;
			WStack_a0.killer = WStack_80.killer;
			WStack_a0.thrown = WStack_80.thrown;
			WStack_a0._25_7_ = WStack_80._25_7_;
			WStack_a0.weapon = WStack_80.weapon;
			if ((Wardraft_Dev_KillStreakSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			WStack_c0.cause = WStack_a0.cause;
			WStack_c0.self = WStack_a0.self;
			WStack_c0.headshot = WStack_a0.headshot;
			WStack_c0._11_1_ = WStack_a0._11_1_;
			WStack_c0.time = WStack_a0.time;
			WStack_c0.victim = WStack_a0.victim;
			WStack_c0.killer = WStack_a0.killer;
			WStack_c0.thrown = WStack_a0.thrown;
			WStack_c0._25_7_ = WStack_a0._25_7_;
			WStack_c0.weapon = WStack_a0.weapon;
			Wardraft_Dev_KillStreakSelfTest.SetLastKill(this,prop,&WStack_c0,method);
			__this_00 = *(System_Reflection_MethodBase_o **)(param_4 + 0x10);
			obj = *(Il2CppObject **)(param_4 + 0x18);
			parameters = func_0x02600adc(object___TypeInfo,2);
			uStack_54 = 9;
			pIVar1 = func_0x02600b74(int_TypeInfo,&uStack_54);
			if (parameters != null) {
				if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) {
		LAB_02a20ac0:
					uVar3 = func_0x02600cac();
					FUN_02600b5c(uVar3,0);
				}
				if ((int)parameters.Length != 0) {
					parameters[0] = pIVar1;
					func_0x026009b8(parameters.m_Items,pIVar1);
					auStack_58[0] = 0;
					pIVar1 = func_0x02600b74(bool_TypeInfo,auStack_58);
					if ((pIVar1 != null) && (lVar2 = func_0x02600b70(pIVar1,(((parameters.obj).klass)._1).element_class), lVar2 == 0)) goto LAB_02a20ac0;
					if (1 < (uint)parameters.Length) {
						parameters[1] = pIVar1;
						func_0x026009b8(parameters.m_Items + 1,pIVar1);
						if (__this_00 != null) {
							System_Reflection_MethodBase.Invoke(__this_00,obj,parameters);
							return;
						}
						goto LAB_02a20ab8;
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02a20ab8:
		ThrowNullReferenceException();
	}
}

