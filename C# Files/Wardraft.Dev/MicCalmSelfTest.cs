// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MicCalmSelfTest.<>c // TypeDefIndex: 1281
{
	// Fields
	public static readonly MicCalmSelfTest.<>c <>9; // 0x0
	public static Func<bool> <>9__15_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MicCalmSelfTest___c_o *this;
		Wardraft_Dev_MicCalmSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_MicCalmSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_MicCalmSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_MicCalmSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Go>b__15_0()
	{
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class MicCalmSelfTest.<Go>d__15 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1282
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public MicCalmSelfTest <>4__this; // 0x20
	private float <t0>5__2; // 0x28
	private MatchDirector <dir>5__3; // 0x30
	private CombatNetwork <core>5__4; // 0x38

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
		bool bVar1;
		Wardraft_Dev_MicCalmSelfTest_c *pWVar2;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		System_Func_bool__o **ppSVar5;
		System_Text_StringBuilder_o *pSVar6;
		System_String_o *str1;
		System_String_o *pSVar7;
		Il2CppObject *arg1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Il2CppObject *in_x3;
		int iVar8;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		System_Func_bool__o *__this_00;
		Wardraft_Dev_MicCalmSelfTest_o *__this_01;
		Wardraft_Match_MatchDirector_o *pWVar10;
		Wardraft_Match_MatchDirector_o **ppWVar11;
		Wardraft_Dev_MicCalmSelfTest___c_o *object;
		Wardraft_Combat_CombatNetwork_o **ppWVar12;
		float __this_02;
		float fVar13;
		byte abStack_64 [4];
		byte abStack_60 [4];
		undefined1 auStack_5c [4];
		byte abStack_58 [4];
		undefined1 auStack_54 [4];
		undefined8 uStack_48;

		uStack_48 = 0;
		if (5 < (uint)this.__1__state) {
			return false;
		}
		__this_01 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo,method);
			}
			pWVar2 = Wardraft_Dev_MicCalmSelfTest_TypeInfo;
			Wardraft_Dev_MicCalmSelfTest._Running_k__BackingField = true;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Dev_MicCalmSelfTest_TypeInfo;
			}
			pWVar2.static_fields._Failures_k__BackingField = 0;
			if ((__this_01 == null) || (__this_01.sb == null)) goto code_r0x02a6ee00;
			System_Text_StringBuilder.Clear(__this_01.sb);
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar13 = Wardraft_Voice_VoiceRecovery.MaxSilentDefer;
			uStack_48 = CONCAT44(fVar13,(undefined4)uStack_48);
			bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(false,false,0.0);
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,(bool)(~bVar1 & 1),"A1 mid-fight, just silent: waits",in_x3);
			bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(false,false,fVar13 + -1.0);
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,(bool)(~bVar1 & 1),"A2 mid-fight, waited under the cap: still waits",in_x3);
			bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(false,false,fVar13);
			pSVar4 = System_Single.ToString(__this_02,((long)&uStack_48 + 4));
			in_x3 = 0x0;
			pSVar4 = System_String.Concat("A3 waited the whole cap (",pSVar4," s): restarts anyway");
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,pSVar4,in_x3);
			bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(false,true,0.0);
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,"A4 calm moment: restarts at once",in_x3);
			bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(true,false,0.0);
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,"A5 legacy (v63): restarts mid-fight",in_x3);
			fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__2 = fVar13;
			break;
		case 1:
			this.__1__state = -1;
			break;
		case 2:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 3;
			goto code_r0x02a6e86c;
		case 3:
			this.__1__state = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			}
			bVar1 = Wardraft_Voice_VoiceRecovery.CalmMoment();
			if (this._dir_5__3 != null) {
				abStack_60[0] = this._dir_5__3._Phase_k__BackingField;
				pIVar3 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_60);
				pSVar4 = System_String.Format("C1 results screen = calm (phase {0})",pIVar3);
				if (__this_01 != null) {
					Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,pSVar4,in_x3);
					if (this._dir_5__3 != null) {
						Wardraft_Match_MatchDirector.TestSetPhase(this._dir_5__3,2,600.0);
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar8 = 4;
						goto code_r0x02a6e86c;
					}
				}
			}
			goto code_r0x02a6ee00;
		case 4:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar8 = 5;
			goto code_r0x02a6e86c;
		case 5:
			this.__1__state = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			}
			bVar1 = Wardraft_Voice_VoiceRecovery.CalmMoment();
			if (bVar1) {
				if (this._core_5__4 == null) goto code_r0x02a6ee00;
				bVar1 = this._core_5__4._LocalDead_k__BackingField != false;
			}
			else {
				bVar1 = true;
			}
			if (this._dir_5__3 == null) goto code_r0x02a6ee00;
			abStack_64[0] = this._dir_5__3._Phase_k__BackingField;
			pIVar3 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_64);
			pSVar4 = System_String.Format("C2 back to a playing round = not calm (phase {0})",pIVar3);
			if (__this_01 == null) goto code_r0x02a6ee00;
			goto code_r0x02a6e990;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar10 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar10,null);
		if ((bVar1) && (fVar13 = UnityEngine_Time.get_realtimeSinceStartup(), fVar13 - this._t0_5__2 < 20.0)) {
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			this.__1__state = 1;
			return true;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar11 = &this._dir_5__3;
		*ppWVar11 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		func_0x026009b8(ppWVar11);
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppWVar12 = &this._core_5__4;
		*ppWVar12 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		func_0x026009b8(ppWVar12);
		pWVar10 = this._dir_5__3;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if (bVar1) {
			bVar1 = *ppWVar12 != 0x0;
		}
		else {
			bVar1 = false;
		}
		if (__this_01 == null) goto code_r0x02a6ee00;
		Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,"B0 match director + combat core present",in_x3);
		pWVar10 = *ppWVar11;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar10,null);
		if ((!bVar1) || (pWVar9 = *ppWVar12, pWVar9 == null)) goto code_r0x02a6e994;
		if (pWVar9._LocalDead_k__BackingField == false) {
			if (*ppWVar11 == null) goto code_r0x02a6ee00;
			if ((*ppWVar11)._Phase_k__BackingField != 2) goto code_r0x02a6ecc4;
			bVar1 = Wardraft_Maps_MapState.get_NoDamage();
			pWVar9 = *ppWVar12;
			if (pWVar9 == null) goto code_r0x02a6ee00;
			bVar1 = !bVar1;
		}
		else {
		code_r0x02a6ecc4:
			bVar1 = false;
		}
		auStack_54[0] = pWVar9._LocalDead_k__BackingField;
		pIVar3 = func_0x02600b74(bool_TypeInfo,auStack_54);
		if (*ppWVar11 != null) {
			abStack_58[0] = (*ppWVar11)._Phase_k__BackingField;
			arg1 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_58);
			auStack_5c[0] = Wardraft_Maps_MapState.get_NoDamage();
			in_x3 = func_0x02600b74(bool_TypeInfo,auStack_5c);
			pSVar4 = System_String.Format("B1 alive in a playing round (dead {0}, phase {1}, noDamage {2})",pIVar3,arg1,in_x3);
			Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,pSVar4,in_x3);
			if (bVar1 != false) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Voice_VoiceRecovery.CalmMoment();
				Wardraft_Dev_MicCalmSelfTest.Check(__this_01,(bool)(~bVar1 & 1),"B2 alive in a playing round = NOT calm (no mic restart mid-fight)",in_x3);
			}
			if (*ppWVar11 != null) {
				bVar1 = Wardraft_Match_MatchDirector.get_IsAuthority(*ppWVar11);
				if (!bVar1) {
					bVar1 = false;
					pSVar4 = "C0 offline director should be the authority";
		code_r0x02a6e990:
					Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,pSVar4,in_x3);
		code_r0x02a6e994:
					if ((Wardraft_Dev_MicCalmSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_Dev_MicCalmSelfTest_<>c.__9__15_0;
					if (__this_00 == null) {
						if ((Wardraft_Dev_MicCalmSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Dev_MicCalmSelfTest_<>c.__9;
						__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
						in_x3 = 0x0;
						System_Func<bool>.ctor(__this_00,object, (longlong)Method_Wardraft_Dev_MicCalmSelfTest_<>c_<Go>b__15_0__, 0x0);
						ppSVar5 = &Wardraft_Dev_MicCalmSelfTest_<>c.__9__15_0;
						*ppSVar5 = __this_00;
						func_0x026009b8(ppSVar5,__this_00);
					}
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar5 = &Wardraft_Voice_VoiceRecovery.CalmOverride;
					*ppSVar5 = __this_00;
					func_0x026009b8(ppSVar5,__this_00);
					bVar1 = Wardraft_Voice_VoiceRecovery.CalmMoment();
					Wardraft_Dev_MicCalmSelfTest.Check(__this_01,bVar1,"D1 override hook works",in_x3);
					ppSVar5 = &Wardraft_Voice_VoiceRecovery.CalmOverride;
					*ppSVar5 = 0x0;
					func_0x026009b8(ppSVar5,0);
					pSVar4 = "=== MicCalmSelfTest (overnight_1205 B1) ===\n";
					pSVar6 = __this_01.sb;
					if (pSVar6 == null) {
						str1 = 0x0;
					}
					else {
						str1 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
					}
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = "ALL PASSED\n";
					if (Wardraft_Dev_MicCalmSelfTest._Failures_k__BackingField != 0) {
						if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uStack_48 = CONCAT44(uStack_48._4_4_, Wardraft_Dev_MicCalmSelfTest. _Failures_k__BackingField);
						pSVar7 = System_Int32.ToString((int)&uStack_48);
						pSVar7 = System_String.Concat(pSVar7," FAILED\n");
					}
					pSVar4 = System_String.Concat(pSVar4,str1,pSVar7);
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_MicCalmSelfTest._LastReport_k__BackingField = pSVar4;
					func_0x026009b8(Wardraft_Dev_MicCalmSelfTest_TypeInfo.static_fields,pSVar4);
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = System_String.Concat("[MicCalmSelfTest]\n", Wardraft_Dev_MicCalmSelfTest. _LastReport_k__BackingField);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar4);
					if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo);
					}
					Wardraft_Dev_MicCalmSelfTest._Running_k__BackingField = false;
					return false;
				}
				if (*ppWVar11 != null) {
					Wardraft_Match_MatchDirector.TestSetPhase(*ppWVar11,4,30.0);
					this.__2__current = 0x0;
					func_0x026009b8(&this.__2__current,0);
					iVar8 = 2;
		code_r0x02a6e86c:
					this.__1__state = iVar8;
					return true;
				}
			}
		}
		code_r0x02a6ee00:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_MicCalmSelfTest_<Go>d__15_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public sealed class MicCalmSelfTest : MonoBehaviour // TypeDefIndex: 1283
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private readonly StringBuilder sb; // 0x20

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MicCalmSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_MicCalmSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MicCalmSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_MicCalmSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MicCalmSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MicCalmSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_MicCalmSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_MicCalmSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_MicCalmSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		int iVar1;
		uint uVar2;
		ushort uVar3;
		int iVar4;
		System_Text_StringBuilder_o *__this_00;
		System_String_o *__this_01;
		System_String_o **ppSVar5;
		System_Char_array *pSVar6;

		if (ok) {
			ppSVar5 = &"PASS ";
		}
		else {
			if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_MicCalmSelfTest._Failures_k__BackingField;
			if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_MicCalmSelfTest._Failures_k__BackingField = iVar1 + 1;
			ppSVar5 = &"FAIL ";
		}
		System_Text_StringBuilder.Append(__this_00,what);
		__this_01 = FUN_04b97924(0);
		if (__this_01 != null) {
			pSVar6 = __this_00.m_ChunkChars;
			uVar2 = __this_00.m_ChunkLength;
			iVar1 = __this_01._stringLength;
			if ((int)(iVar1 + uVar2) < (int)pSVar6.Length) {
				if (iVar1 < 3) {
					if (0 < iVar1) {
						uVar3 = System_String.get_Chars(__this_01,0);
						if ((uint)pSVar6.Length <= uVar2) {
		LAB_049bf2fc:
							ThrowIndexOutOfRangeException();
						}
						pSVar6[(int)uVar2] = uVar3;
						if (1 < iVar1) {
							uVar3 = System_String.get_Chars(__this_01,1);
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
				FUN_049bf300(__this_00,__this_01);
			}
		}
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

		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_MicCalmSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_MicCalmSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_MicCalmSelfTest.Go(this,method);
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

	[IteratorStateMachine(typeof(MicCalmSelfTest.<Go>d__15))]
	private IEnumerator Go()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_MicCalmSelfTest_<Go>d__15_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
		System_Text_StringBuilder_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(__this_00);
		this.sb = __this_00;
		func_0x026009b8(&this.sb,__this_00);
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
		Wardraft_Dev_MicCalmSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_MicCalmSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_MicCalmSelfTest_TypeInfo.static_fields;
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

