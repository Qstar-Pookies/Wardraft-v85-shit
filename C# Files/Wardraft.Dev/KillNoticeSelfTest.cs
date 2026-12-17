// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class KillNoticeSelfTest.<>c // TypeDefIndex: 1180
{
	// Fields
	public static readonly KillNoticeSelfTest.<>c <>9; // 0x0
	public static Predicate<AudioClip> <>9__19_0; // 0x8
	public static Predicate<AudioClip> <>9__19_1; // 0x10
	public static Func<int, GunData> <>9__19_2; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillNoticeSelfTest___c_o *this;
		Wardraft_Dev_KillNoticeSelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_KillNoticeSelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__19_0(AudioClip c)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar2) {
			return false;
		}
		if ("Kill_Confirm" == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if ((pSVar4 == pSVar1) || (pSVar1._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar5 = (long *)FUN_04b03eb8(0);
		if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
			uVar3 = (**(code **)(*plVar5 + 0x1c8))(plVar5,pSVar4,pSVar1,0,*(undefined8 *)(*plVar5 + 0x1d0));
			return (bool)uVar3;
		}
		ThrowNullReferenceException();
	}

	internal bool <Test>b__19_1(AudioClip c)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined1 uVar3;
		System_String_o *pSVar4;
		long *plVar5;
		undefined8 uVar6;
		undefined8 uVar7;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(c,null);
		if (!bVar2) {
			return false;
		}
		if ("SelfHeadshot_Real_" == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if (pSVar1 == null) {
			func_0x02600a20(&System_ArgumentNullException_TypeInfo);
			uVar6 = func_0x02600c80();
			uVar7 = func_0x02600a20(&"value");
			FUN_04a9ebd0(uVar6,uVar7,0);
			uVar7 = func_0x02600a20(&Method_System_String_StartsWith__);
			FUN_02600b5c(uVar6,uVar7);
		}
		if ((pSVar4 == pSVar1) || (pSVar1._stringLength == 0)) {
			return true;
		}
		if ((System_Globalization_CultureInfo_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		plVar5 = (long *)FUN_04b03eb8(0);
		if ((plVar5 != (long *)0x0) && (plVar5 = (long *)(**(code **)(*plVar5 + 0x1f8))(plVar5,*(undefined8 *)(*plVar5 + 0x200)), plVar5 != (long *)0x0)) {
			uVar3 = (**(code **)(*plVar5 + 0x1c8))(plVar5,pSVar4,pSVar1,0,*(undefined8 *)(*plVar5 + 0x1d0));
			return (bool)uVar3;
		}
		ThrowNullReferenceException();
	}

	internal GunData <Test>b__19_2(int _)
	{
		return 0x0;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class KillNoticeSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1181
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public KillNoticeSelfTest <>4__this; // 0x20
	private CombatNetwork <core>5__2; // 0x28
	private CombatNetwork <oldMain>5__3; // 0x30
	private int <sent0>5__4; // 0x38
	private int <snd0>5__5; // 0x3C
	private int <shown0>5__6; // 0x40
	private KillNotice <kn>5__7; // 0x48
	private float <until>5__8; // 0x50
	private DeathScreenSettings <s>5__9; // 0x58
	private KillNotice <kn0>5__10; // 0x60
	private bool <fits>5__11; // 0x68
	private string <widths>5__12; // 0x70
	private float <wait>5__13; // 0x78
	private string[] <>7__wrap13; // 0x80
	private int <>7__wrap14; // 0x88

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
		uint uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Combat_CombatSettings_o *pWVar5;
		System_Predicate_AudioClip__o **ppSVar6;
		UnityEngine_Camera_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		System_Byte_array *pSVar7;
		Wardraft_Audio_GoreAudio_o *pWVar8;
		Il2CppObject *pIVar9;
		Wardraft_Combat_DeathScreenSettings_o *pWVar10;
		Il2CppObject *arg2;
		Wardraft_Combat_CombatNetwork_o **ppWVar11;
		Il2CppObject *pIVar12;
		System_String_o *pSVar13;
		Wardraft_Dev_KillNoticeSelfTest_c *pWVar14;
		System_Object_array *args;
		System_String_o *pSVar15;
		long lVar16;
		Wardraft_Dev_FakeCombatServer_o *__this_03;
		Wardraft_Dev_FakeCombatServer_Client_o *transport;
		System_Func_int__GunData__o **ppSVar17;
		System_String_array *pSVar18;
		undefined8 uVar19;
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
		MethodInfo *in_x3;
		MethodInfo *pMVar20;
		uint uVar21;
		UnityEngine_Vector3_StaticFields *pUVar22;
		Wardraft_Combat_KillNotice_o *pWVar23;
		System_String_o **ppSVar24;
		Wardraft_Combat_CombatNetwork_o *pWVar25;
		System_Text_StringBuilder_o *pSVar26;
		Wardraft_Dev_KillNoticeSelfTest_o *__this_04;
		Wardraft_Combat_KillNotice_o **ppWVar27;
		Wardraft_Combat_DeathScreenSettings_o **ppWVar28;
		UnityEngine_AudioClip_array *pUVar29;
		System_Func_int__GunData__o *__this_05;
		System_Predicate_object__o *pSVar30;
		Wardraft_Dev_KillNoticeSelfTest___c_o *pWVar31;
		System_String_o *pSVar32;
		Wardraft_Audio_SoundSet_o *pWVar33;
		float fVar34;
		float fVar35;
		float fVar36;
		float fVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		UnityEngine_Vector3_o UVar42;
		UnityEngine_Vector3_o UVar43;
		UnityEngine_Vector3_o UVar44;
		UnityEngine_Vector3_o UVar45;
		float fStack_148;
		float fStack_144;
		Wardraft_Combat_KillInfo_o WStack_140;
		Wardraft_Combat_KillInfo_o WStack_120;
		Wardraft_Combat_KillInfo_o WStack_100;
		Wardraft_Combat_KillInfo_o WStack_e0;
		Wardraft_Combat_KillInfo_o WStack_c0;

		WStack_c0.cause = 0;
		WStack_c0.self = false;
		WStack_c0.headshot = false;
		WStack_c0._11_1_ = 0;
		WStack_c0.time = 0.0;
		WStack_c0.victim = 0;
		WStack_c0.killer = 0;
		WStack_c0.thrown = false;
		WStack_c0._25_7_ = 0;
		WStack_c0.weapon = 0x0;
		if (10 < (uint)this.__1__state) {
			return false;
		}
		__this_04 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo,method);
			}
			Wardraft_Dev_KillNoticeSelfTest._Running_k__BackingField = true;
			if (__this_04 != null) {
				__this_04.failures = 0;
				pSVar26 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
				System_Text_StringBuilder.ctor(pSVar26,"=== Kill notice + kill sound self-test ===\n");
				__this_04.report = pSVar26;
				func_0x026009b8(&__this_04.report,pSVar26);
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._core_5__2 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				func_0x026009b8();
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			goto code_r0x02a200e8;
		case 1:
			this.__1__state = -1;
			pWVar5 = Wardraft_Combat_CombatSettings.Get();
			if ((pWVar5 == null) || (pWVar5.killConfirm == null)) goto code_r0x02a200e8;
			pUVar29 = pWVar5.killConfirm.clips;
			if ((pUVar29 == null) || ((int)pUVar29.Length != 2)) {
				bVar2 = false;
			}
			else {
				if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar30 =  Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_0;
				if (pSVar30 == null) {
					if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar31 = Wardraft_Dev_KillNoticeSelfTest_<>c.__9;
					pSVar30 =  func_0x02600c80(System_Predicate<AudioClip>_TypeInfo);
					in_x3 = 0x0;
					System_Predicate<object>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_KillNoticeSelfTest_<>c_<Test>b__19_0__, 0x0);
					ppSVar6 = &Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_0;
					*ppSVar6 = pSVar30;
					func_0x026009b8(ppSVar6,pSVar30);
				}
				bVar2 = System_Array.TrueForAll<object>(pUVar29,pSVar30, Method_System_Array_TrueForAll<AudioClip>__);
			}
			if (__this_04 == null) goto code_r0x02a200e8;
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,"kill sound = our 2 new clips (Kill_Confirm_01-02)",in_x3);
			pWVar8 = Wardraft_Audio_GoreAudio.Get();
			if ((pWVar8 == null) || (pWVar33 = pWVar8.selfHeadshot, pWVar33 == null)) goto code_r0x02a200e8;
			pUVar29 = pWVar33.clips;
			if ((pUVar29 == null) || ((int)pUVar29.Length != 2)) {
		joined_r0x02a200e4:
				bVar2 = false;
			}
			else {
				if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar30 =  Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_1;
				if (pSVar30 == null) {
					if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar31 = Wardraft_Dev_KillNoticeSelfTest_<>c.__9;
					pSVar30 =  func_0x02600c80(System_Predicate<AudioClip>_TypeInfo);
					in_x3 = 0x0;
					System_Predicate<object>.ctor(pSVar30,pWVar31, (longlong)Method_Wardraft_Dev_KillNoticeSelfTest_<>c_<Test>b__19_1__, 0x0);
					ppSVar6 = &Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_1;
					*ppSVar6 = pSVar30;
					func_0x026009b8(ppSVar6,pSVar30);
				}
				bVar2 = System_Array.TrueForAll<object>(pUVar29,pSVar30, Method_System_Array_TrueForAll<AudioClip>__);
				if (!bVar2) goto joined_r0x02a200e4;
				bVar2 = 15.0 <= pWVar33.maxDistance;
			}
			if (__this_04 == null) goto code_r0x02a200e8;
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,"self-headshot = the 2 real-foley gore clips (3D, heard nearby)",in_x3);
			pWVar10 = Wardraft_Combat_DeathScreenSettings.Get();
			ppWVar28 = &this._s_5__9;
			*ppWVar28 = pWVar10;
			func_0x026009b8(ppWVar28,pWVar10);
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar23 = Wardraft_Combat_KillNotice.Get();
			this._kn0_5__10 = pWVar23;
			func_0x026009b8();
			this._fits_5__11 = true;
			this._widths_5__12 = "";
			func_0x026009b8(&this._widths_5__12);
			pSVar18 = func_0x02600adc(string___TypeInfo,3);
			WStack_c0.thrown = false;
			WStack_c0._25_7_ = 0;
			WStack_c0.weapon = 0x0;
			WStack_c0.cause = 3;
			WStack_c0.self = false;
			WStack_c0.headshot = false;
			WStack_c0._11_1_ = 0;
			WStack_c0.time = 0.0;
			WStack_c0.victim = 2;
			WStack_c0.killer = 1;
			WStack_e0.cause = 3;
			WStack_e0.self = false;
			WStack_e0.headshot = false;
			WStack_e0._11_1_ = 0;
			WStack_e0.time = 0.0;
			WStack_e0.victim = 2;
			WStack_e0.killer = 1;
			WStack_e0.thrown = false;
			WStack_e0._25_7_ = 0;
			WStack_e0.weapon = 0x0;
			pWVar10 = this._s_5__9;
			if ((Wardraft_Combat_DeathMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_DeathMessages_TypeInfo);
			}
			WStack_100.cause = WStack_e0.cause;
			WStack_100.self = WStack_e0.self;
			WStack_100.headshot = WStack_e0.headshot;
			WStack_100._11_1_ = WStack_e0._11_1_;
			WStack_100.time = WStack_e0.time;
			WStack_100.victim = WStack_e0.victim;
			WStack_100.killer = WStack_e0.killer;
			WStack_100.thrown = WStack_e0.thrown;
			WStack_100._25_7_ = WStack_e0._25_7_;
			WStack_100.weapon = WStack_e0.weapon;
			pSVar13 = Wardraft_Combat_DeathMessages.ForKiller(&WStack_100,"Sgt_Snowbank_The_Third",pWVar10);
			if (pSVar18 == null) goto code_r0x02a200e8;
			if ((int)pSVar18.Length == 0) goto code_r0x02a200ec;
			pSVar18[0] = pSVar13;
			func_0x026009b8(pSVar18.m_Items,pSVar13);
			WStack_c0.thrown = false;
			WStack_c0._25_7_ = 0;
			WStack_c0.victim = 2;
			WStack_c0.killer = 1;
			WStack_c0.weapon = "MartenC5Data";
			WStack_c0.cause = 0;
			WStack_c0.self = false;
			WStack_c0.headshot = false;
			WStack_c0._11_1_ = 0;
			WStack_c0.time = 0.0;
			func_0x026009b8(&WStack_c0.weapon);
			WStack_120.cause = WStack_c0.cause;
			WStack_120.self = WStack_c0.self;
			WStack_120.headshot = WStack_c0.headshot;
			WStack_120._11_1_ = WStack_c0._11_1_;
			WStack_120.time = WStack_c0.time;
			WStack_120.victim = WStack_c0.victim;
			WStack_120.killer = WStack_c0.killer;
			WStack_120.thrown = WStack_c0.thrown;
			WStack_120._25_7_ = WStack_c0._25_7_;
			WStack_120.weapon = WStack_c0.weapon;
			pSVar13 = Wardraft_Combat_DeathMessages.ForKiller(&WStack_120,"ExtremelyLongPlayerNameHere",*ppWVar28);
			if ((uint)pSVar18.Length < 2) goto code_r0x02a200ec;
			pSVar18[1] = pSVar13;
			func_0x026009b8(pSVar18.m_Items + 1,pSVar13);
			WStack_c0.thrown = false;
			WStack_c0._25_7_ = 0;
			WStack_c0.weapon = 0x0;
			WStack_c0.cause = 2;
			WStack_c0.self = false;
			WStack_c0.headshot = false;
			WStack_c0._11_1_ = 0;
			WStack_c0.time = 0.0;
			WStack_c0.victim = 2;
			WStack_c0.killer = 1;
			WStack_140.cause = 2;
			WStack_140.self = false;
			WStack_140.headshot = false;
			WStack_140._11_1_ = 0;
			WStack_140.time = 0.0;
			WStack_140.victim = 2;
			WStack_140.killer = 1;
			WStack_140.thrown = false;
			WStack_140._25_7_ = 0;
			WStack_140.weapon = 0x0;
			pSVar13 = Wardraft_Combat_DeathMessages.ForKiller(&WStack_140,"Bob",*ppWVar28);
			if ((uint)pSVar18.Length < 3) goto code_r0x02a200ec;
			pSVar18[2] = pSVar13;
			func_0x026009b8();
			this.__7__wrap13 = pSVar18;
			func_0x026009b8(&this.__7__wrap13,pSVar18);
			uVar21 = 0;
			this.__7__wrap14 = 0;
			break;
		case 2:
			this.__1__state = -1;
			if (this._kn0_5__10 == null) goto code_r0x02a200e8;
			iVar4 = Wardraft_Combat_KillNotice.get_Count(this._kn0_5__10);
			if (this._kn0_5__10 == null) goto code_r0x02a200e8;
			iVar4 = iVar4 + -1;
			iVar3 = Wardraft_Combat_KillNotice.get_Count(this._kn0_5__10);
			if (iVar3 == 1) {
				if (this._kn0_5__10 == null) goto code_r0x02a200e8;
				fVar35 = Wardraft_Combat_KillNotice.WidthOf(this._kn0_5__10,iVar4);
				if (this._s_5__9 == null) goto code_r0x02a200e8;
				if (this._s_5__9.killNoticeMaxWidth + 0.01 < fVar35) goto code_r0x02a1ea34;
				if (this._kn0_5__10 == null) goto code_r0x02a200e8;
				iVar3 = Wardraft_Combat_KillNotice.LinesOf(this._kn0_5__10,iVar4);
				bVar2 = iVar3 < 3;
			}
			else {
		code_r0x02a1ea34:
				bVar2 = false;
			}
			pSVar13 = this._widths_5__12;
			this._fits_5__11 = (bool)(this._fits_5__11 & bVar2);
			args = func_0x02600adc(object___TypeInfo,4);
			if ((this._kn0_5__10 == null) || (pSVar15 = Wardraft_Combat_KillNotice.TextOf(this._kn0_5__10,iVar4), args == null)) goto code_r0x02a200e8;
			if ((pSVar15 != null) && (lVar16 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a200f0;
			if ((int)args.Length == 0) goto code_r0x02a200ec;
			args[0] = pSVar15;
			func_0x026009b8(args.m_Items,pSVar15);
			if (this._kn0_5__10 == null) goto code_r0x02a200e8;
			fVar35 = Wardraft_Combat_KillNotice.WidthOf(this._kn0_5__10,iVar4);
			WStack_e0.victim = (int)fVar35;
			pIVar12 = func_0x02600b74(float_TypeInfo,&WStack_e0);
			if ((pIVar12 != null) && (lVar16 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a200f0;
			if ((uint)args.Length < 2) goto code_r0x02a200ec;
			args[1] = pIVar12;
			func_0x026009b8(args.m_Items + 1,pIVar12);
			if (this._kn0_5__10 == null) goto code_r0x02a200e8;
			fStack_144 = (float)Wardraft_Combat_KillNotice.LinesOf(this._kn0_5__10,iVar4);
			pIVar12 = func_0x02600b74(int_TypeInfo,&fStack_144);
			if ((pIVar12 != null) && (lVar16 = func_0x02600b70(pIVar12,(((args.obj).klass)._1).element_class), lVar16 == 0)) {
		code_r0x02a200f0:
				uVar19 = func_0x02600cac();
				FUN_02600b5c(uVar19,0);
			}
			if ((uint)args.Length < 3) goto code_r0x02a200ec;
			args[2] = pIVar12;
			func_0x026009b8(args.m_Items + 2,pIVar12);
			pSVar15 = " \"{0}\" {1:F2} m/{2} line(s){3};";
			ppSVar24 = &"";
			if (!bVar2) {
				ppSVar24 = &" BAD";
			}
			pSVar32 = *ppSVar24;
			if ((pSVar32 != null) && (lVar16 = func_0x02600b70(pSVar32,(((args.obj).klass)._1).element_class), lVar16 == 0)) goto code_r0x02a200f0;
			if ((uint)args.Length < 4) goto code_r0x02a200ec;
			args[3] = pSVar32;
			func_0x026009b8(args.m_Items + 3,pSVar32);
			pSVar15 = System_String.Format(pSVar15,args);
			pSVar13 = System_String.Concat(pSVar13,pSVar15);
			this._widths_5__12 = pSVar13;
			func_0x026009b8(&this._widths_5__12,pSVar13);
			uVar21 = this.__7__wrap14 + 1;
			this.__7__wrap14 = uVar21;
			break;
		case 3:
			this.__1__state = -1;
			goto code_r0x02a1fcc8;
		case 4:
			this.__1__state = -1;
			if ((this._core_5__2 != null) && (bVar2 = Wardraft_Combat_CombatNetwork.get_Online(this._core_5__2), bVar2)) {
				if (this._core_5__2 != null) {
					this._sent0_5__4 = this._core_5__2._MessagesSent_k__BackingField;
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this._snd0_5__5 = Wardraft_Combat_CombatFeedback. _KillConfirmSounds_k__BackingField;
					if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar23 = Wardraft_Combat_KillNotice.Get();
					if (pWVar23 != null) {
						pWVar25 = this._core_5__2;
						this._shown0_5__6 = pWVar23._Shown_k__BackingField;
						if (pWVar25 != null) {
							iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar25);
							pMVar20 = extraout_x1_02;
							if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
								pMVar20 = extraout_x1_03;
							}
							pSVar7 = Wardraft_Dev_KillNoticeSelfTest.DeathOf(iVar4,pMVar20);
							Wardraft_Combat_CombatNetwork.OnMessage(pWVar25,0xa2,99,pSVar7);
							this.__2__current = 0x0;
							func_0x026009b8(&this.__2__current,0);
							iVar4 = 5;
							goto code_r0x02a200a8;
						}
					}
				}
				goto code_r0x02a200e8;
			}
			if (__this_04 == null) goto code_r0x02a200e8;
			ppSVar24 = &"needs the combat network online";
			goto code_r0x02a1f788;
		case 5:
			this.__2__current = 0x0;
			this.__1__state = -1;
			func_0x026009b8(&this.__2__current,0);
			iVar4 = 6;
			goto code_r0x02a200a8;
		case 6:
			this.__1__state = -1;
			if ((Wardraft_Combat_KillNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Combat_KillNotice_TypeInfo,method);
			}
			pWVar23 = Wardraft_Combat_KillNotice.Get();
			ppWVar27 = &this._kn_5__7;
			*ppWVar27 = pWVar23;
			func_0x026009b8(ppWVar27,pWVar23);
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatFeedback_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (__this_04 == null) goto code_r0x02a200e8;
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04, Wardraft_Combat_CombatFeedback. _KillConfirmSounds_k__BackingField == this._snd0_5__5 + 1,"kill sound played once (2D)", in_x3);
			if (this._core_5__2 == null) goto code_r0x02a200e8;
			iVar4 = this._core_5__2._MessagesSent_k__BackingField - this._sent0_5__4;
			WStack_e0.victim = iVar4;
			pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_e0);
			pSVar13 = System_String.Format("nothing sent over the network for it ({0} messages)",pIVar12);
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,iVar4 == 0,pSVar13,in_x3);
			pWVar23 = this._kn_5__7;
			if (pWVar23 == null) goto code_r0x02a200e8;
			if ((pWVar23._Shown_k__BackingField == this._shown0_5__6 + 1) && (iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23), 0 < iVar4)) {
				pWVar23 = *ppWVar27;
				pMVar20 = extraout_x1_04;
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar20 = extraout_x1_05;
				}
				pSVar13 = Wardraft_Dev_KillNoticeSelfTest.Last(pWVar23,pMVar20);
				if (pSVar13 == null) goto code_r0x02a200e8;
				bVar2 = System_String.StartsWith(pSVar13,"KILLED ");
				if (bVar2) {
					if (((*ppWVar27 == null) || (pSVar13 = Wardraft_Combat_KillNotice.get_WeaponText(*ppWVar27), pSVar13 == null)) || (pSVar13 = System_String.ToUpperInvariant(pSVar13), pSVar13 == null)) goto code_r0x02a200e8;
					bVar2 = System_String.Contains(pSVar13,"PISTOL");
				}
				else {
					bVar2 = false;
				}
			}
			else {
				bVar2 = false;
			}
			pSVar18 = func_0x02600adc(string___TypeInfo,5);
			if (pSVar18 == null) goto code_r0x02a200e8;
			if ((int)pSVar18.Length != 0) {
				pSVar18[0] = "notice: \"";
				func_0x026009b8();
				pWVar23 = *ppWVar27;
				pMVar20 = extraout_x1_10;
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar20 = extraout_x1_11;
				}
				pSVar13 = Wardraft_Dev_KillNoticeSelfTest.Last(pWVar23,pMVar20);
				if (1 < (uint)pSVar18.Length) {
					pSVar18[1] = pSVar13;
					func_0x026009b8(pSVar18.m_Items + 1,pSVar13);
					if (2 < (uint)pSVar18.Length) {
						pSVar18[2] = "\" + weapon \"";
						func_0x026009b8();
						if (*ppWVar27 == null) goto code_r0x02a200e8;
						pSVar13 = Wardraft_Combat_KillNotice.get_WeaponText(*ppWVar27);
						if (3 < (uint)pSVar18.Length) {
							pSVar18[3] = pSVar13;
							func_0x026009b8(pSVar18.m_Items + 3,pSVar13);
							if (4 < (uint)pSVar18.Length) {
								pSVar18[4] = "\" (the 2026-11-07 kill popup: \"KILLED [NAME]\" + the weapon's name)";
								func_0x026009b8();
								pSVar13 = System_String.Concat(pSVar18);
								if (__this_04 != null) {
									Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,pSVar13,in_x3);
									pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
									UnityEngine_WaitForSeconds.ctor(pIVar12,0.4);
									this.__2__current = pIVar12;
									func_0x026009b8(&this.__2__current,pIVar12);
									iVar4 = 7;
									goto code_r0x02a200a8;
								}
								goto code_r0x02a200e8;
							}
						}
					}
				}
			}
			goto code_r0x02a200ec;
		case 7:
			this.__1__state = -1;
			if (this._kn_5__7 == null) goto code_r0x02a200e8;
			iVar4 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__7);
			if (iVar4 != 0) {
				__this_00 = UnityEngine_Camera.get_main();
				if (__this_00 == null) goto code_r0x02a200e8;
				__this_01 = UnityEngine_Component.get_transform(__this_00);
				pWVar23 = this._kn_5__7;
				if (pWVar23 == null) goto code_r0x02a200e8;
				iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23);
				__this_02 = Wardraft_Combat_KillNotice.RowTransform(pWVar23,iVar4 + -1);
				if (__this_02 == null) goto code_r0x02a200e8;
				UVar42 = UnityEngine_Transform.get_position(__this_02);
				if (__this_01 == null) goto code_r0x02a200e8;
				UVar43 = UnityEngine_Transform.get_position(__this_01);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UVar44 = UnityEngine_Transform.get_forward(__this_01);
				fVar41 = UVar44.z;
				fVar40 = UVar44.y;
				fVar35 = UVar44.x;
				pUVar22 = UnityEngine_Vector3_TypeInfo.static_fields;
				fVar39 = (pUVar22.upVector).x;
				fVar38 = (pUVar22.upVector).y;
				fVar37 = (pUVar22.upVector).z;
				fVar34 = fVar37 * fVar37 + fVar39 * fVar39 + fVar38 * fVar38;
				if (UnityEngine_Mathf.Epsilon <= fVar34) {
					fVar36 = fVar41 * fVar37 + fVar35 * fVar39 + fVar40 * fVar38;
					fVar35 = fVar35 - (fVar39 * fVar36) / fVar34;
					fVar40 = fVar40 - (fVar38 * fVar36) / fVar34;
					fVar41 = fVar41 - (fVar37 * fVar36) / fVar34;
				}
				UVar44 = UnityEngine_Transform.get_position(__this_02);
				UVar45 = UnityEngine_Transform.get_position(__this_01);
				UnityEngine_Transform.get_forward(__this_01);
				fVar35 = (float)func_0x0290275c(fVar35,fVar40,fVar41,UVar44.x - UVar45.x,UVar44.y - UVar45.y, UVar44.z - UVar45.z,0);
				pWVar23 = this._kn_5__7;
				if (pWVar23 == null) goto code_r0x02a200e8;
				fVar40 = UVar42.x - UVar43.x;
				fVar41 = UVar42.y - UVar43.y;
				fVar37 = UVar42.z - UVar43.z;
				fVar41 = SQRT(fVar37 * fVar37 + fVar40 * fVar40 + fVar41 * fVar41);
				iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23);
				fVar40 = Wardraft_Combat_KillNotice.AlphaOf(pWVar23,iVar4 + -1);
				if (fVar40 <= 0.95) {
		code_r0x02a1f650:
					bVar2 = false;
				}
				else {
					pWVar10 = Wardraft_Combat_DeathScreenSettings.Get();
					if (pWVar10 == null) goto code_r0x02a200e8;
					if (0.15 <= ABS(fVar41 - pWVar10.killNoticeDistance)) goto code_r0x02a1f650;
					bVar2 = 10.0 < fVar35;
				}
				pWVar23 = this._kn_5__7;
				if (pWVar23 == null) goto code_r0x02a200e8;
				iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23);
				WStack_e0.victim = (int)Wardraft_Combat_KillNotice.AlphaOf(pWVar23,iVar4 + -1);
				pIVar12 = func_0x02600b74(float_TypeInfo,&WStack_e0);
				fStack_144 = fVar41;
				pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_144);
				fStack_148 = fVar35;
				arg2 = func_0x02600b74(float_TypeInfo,&fStack_148);
				pSVar13 = System_String.Format("popped in: alpha {0:F2}, {1:F2} m away, {2:F0}° below the view centre",pIVar12,pIVar9,arg2);
				if (__this_04 == null) goto code_r0x02a200e8;
				Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,pSVar13,arg2);
				pWVar25 = this._core_5__2;
				if (pWVar25 == null) goto code_r0x02a200e8;
				iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar25);
				pMVar20 = extraout_x1_08;
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
					pMVar20 = extraout_x1_09;
				}
				pSVar7 = Wardraft_Dev_KillNoticeSelfTest.DeathOf(iVar4,pMVar20);
				Wardraft_Combat_CombatNetwork.OnMessage(pWVar25,0xa2,0x62,pSVar7);
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.15);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar4 = 8;
				goto code_r0x02a200a8;
			}
			if (__this_04 == null) goto code_r0x02a200e8;
			ppSVar24 = &"no kill card to measure";
		code_r0x02a1f788:
			pSVar13 = *ppSVar24;
			bVar2 = false;
		code_r0x02a1f794:
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,pSVar13,in_x3);
			pWVar25 = this._oldMain_5__3;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppWVar11 = &Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			*ppWVar11 = pWVar25;
			func_0x026009b8(ppWVar11,pWVar25);
			pSVar26 = __this_04.report;
			pSVar13 = "ALL PASSED";
			if (__this_04.failures != 0) {
				WStack_e0.victim = __this_04.failures;
				pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_e0);
				pSVar13 = System_String.Format("{0} FAILED",pIVar12);
			}
			if (pSVar26 != null) {
				System_Text_StringBuilder.AppendLine(pSVar26,pSVar13);
				pSVar26 = __this_04.report;
				if (pSVar26 != null) {
					pSVar13 =  (*(pSVar26.klass.vtable)._3_ToString.methodPtr) (pSVar26,(pSVar26.klass.vtable)._3_ToString.method);
					if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
					}
					if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Dev_KillNoticeSelfTest._LastReport_k__BackingField = pSVar13;
					func_0x026009b8(Wardraft_Dev_KillNoticeSelfTest_TypeInfo.static_fields,pSVar13);
					iVar4 = __this_04.failures;
					if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar14 = Wardraft_Dev_KillNoticeSelfTest_TypeInfo;
					Wardraft_Dev_KillNoticeSelfTest._Failures_k__BackingField = iVar4;
					if ((pWVar14._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar14 = Wardraft_Dev_KillNoticeSelfTest_TypeInfo;
					}
					pSVar13 = pWVar14.static_fields._LastReport_k__BackingField;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar13);
					if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
					}
					Wardraft_Dev_KillNoticeSelfTest._Running_k__BackingField = false;
					return false;
				}
			}
			goto code_r0x02a200e8;
		case 8:
			pWVar25 = this._core_5__2;
			this.__1__state = -1;
			if (pWVar25 != null) {
				iVar4 = Wardraft_Combat_CombatNetwork.get_LocalActor(pWVar25);
				pMVar20 = extraout_x1_06;
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
					pMVar20 = extraout_x1_07;
				}
				pSVar7 = Wardraft_Dev_KillNoticeSelfTest.DeathOf(iVar4,pMVar20);
				Wardraft_Combat_CombatNetwork.OnMessage(pWVar25,0xa2,0x61,pSVar7);
				pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
				UnityEngine_WaitForSeconds.ctor(pIVar12,0.4);
				this.__2__current = pIVar12;
				func_0x026009b8(&this.__2__current,pIVar12);
				iVar4 = 9;
				goto code_r0x02a200a8;
			}
			goto code_r0x02a200e8;
		case 9:
			this.__1__state = -1;
			if (this._kn_5__7 == null) goto code_r0x02a200e8;
			iVar4 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__7);
			pWVar23 = this._kn_5__7;
			if (iVar4 == 1) {
				if (pWVar23 == null) goto code_r0x02a200e8;
				bVar2 = pWVar23._Shown_k__BackingField == this._shown0_5__6 + 3;
			}
			else {
				if (pWVar23 == null) goto code_r0x02a200e8;
				bVar2 = false;
			}
			iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23);
			WStack_e0.victim = iVar4;
			pIVar12 = func_0x02600b74(int_TypeInfo,&WStack_e0);
			if (this._kn_5__7 == null) goto code_r0x02a200e8;
			fStack_144 = (float)(this._kn_5__7._Shown_k__BackingField - this._shown0_5__6);
			pIVar9 = func_0x02600b74(int_TypeInfo,&fStack_144);
			in_x3 = 0x0;
			pSVar13 = System_String.Format("3 quick kills: the SAME one card shows each new kill ({0} card(s), shown +{1})",pIVar12,pIVar9);
			if (__this_04 == null) goto code_r0x02a200e8;
			Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2,pSVar13,in_x3);
			fVar35 = UnityEngine_Time.get_time();
			pWVar10 = Wardraft_Combat_DeathScreenSettings.Get();
			if (pWVar10 == null) goto code_r0x02a200e8;
			this._until_5__8 = fVar35 + pWVar10.killNoticeStay + 1.2;
			goto code_r0x02a1f5dc;
		case 10:
			this.__1__state = -1;
		code_r0x02a1f5dc:
			if (this._kn_5__7 == null) goto code_r0x02a200e8;
			iVar4 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__7);
			if ((0 < iVar4) && (fVar35 = UnityEngine_Time.get_time(), fVar35 < this._until_5__8)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar4 = 10;
				goto code_r0x02a200a8;
			}
			if ((this._kn_5__7 == null) || (iVar4 = Wardraft_Combat_KillNotice.get_Count(this._kn_5__7), __this_04 == null)) goto code_r0x02a200e8;
			bVar2 = iVar4 == 0;
			pSVar13 = "all notices faded out after ~2 s";
			goto code_r0x02a1f794;
		}
		pSVar18 = this.__7__wrap13;
		if (pSVar18 != null) {
			uVar1 = (uint)pSVar18.Length;
			if ((int)uVar21 < (int)uVar1) {
				if (uVar1 <= uVar21) {
		code_r0x02a200ec:
					ThrowIndexOutOfRangeException();
				}
				if (this._kn0_5__10 != null) {
					Wardraft_Combat_KillNotice.Show(this._kn0_5__10,pSVar18[(int)uVar21]);
					pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
					UnityEngine_WaitForSeconds.ctor(pIVar12,0.4);
					this.__2__current = pIVar12;
					func_0x026009b8(&this.__2__current,pIVar12);
					iVar4 = 2;
					goto code_r0x02a200a8;
				}
			}
			else {
				this.__7__wrap13 = 0x0;
				func_0x026009b8(&this.__7__wrap13,0);
				if (this._s_5__9 != null) {
					bVar2 = this._fits_5__11;
					WStack_e0.victim = (int)this._s_5__9.killNoticeMaxWidth;
					pIVar12 = func_0x02600b74(float_TypeInfo,&WStack_e0);
					pMVar20 = 0x0;
					pSVar13 = System_String.Format("long lines fit within {0} m on the one card (<= 2 lines):{1}",pIVar12,this._widths_5__12);
					if (__this_04 != null) {
						Wardraft_Dev_KillNoticeSelfTest.Check(__this_04,bVar2 != false,pSVar13,pMVar20);
						fVar35 = UnityEngine_Time.get_time();
						if (this._s_5__9 != null) {
							this._wait_5__13 = fVar35 + this._s_5__9.killNoticeStay + 1.2;
		code_r0x02a1fcc8:
							pWVar23 = this._kn0_5__10;
							if (pWVar23 != null) {
								iVar4 = Wardraft_Combat_KillNotice.get_Count(pWVar23);
								if ((0 < iVar4) && (fVar35 = UnityEngine_Time.get_time(), fVar35 < this._wait_5__13)) {
									this.__2__current = 0x0;
									func_0x026009b8(&this.__2__current,0);
									iVar4 = 3;
		code_r0x02a200a8:
									this.__1__state = iVar4;
									return true;
								}
								this._s_5__9 = 0x0;
								func_0x026009b8(&this._s_5__9,0);
								this._kn0_5__10 = 0x0;
								func_0x026009b8(&this._kn0_5__10,0);
								this._widths_5__12 = 0x0;
								func_0x026009b8(&this._widths_5__12,0);
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								this._oldMain_5__3 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
								func_0x026009b8();
								__this_03 =  func_0x02600c80(Wardraft_Dev_FakeCombatServer_TypeInfo);
								Wardraft_Dev_FakeCombatServer.ctor(__this_03);
								if ((__this_03 != null) && (transport = Wardraft_Dev_FakeCombatServer.AddClient(__this_03,1), transport != null)) {
									transport.Connected = true;
									pWVar25 =  func_0x02600c80(Wardraft_Combat_CombatNetwork_TypeInfo);
									Wardraft_Combat_CombatNetwork.ctor(pWVar25,transport, "KillNoticeTest");
									if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_05 = Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_2;
									if (__this_05 == null) {
										if ((Wardraft_Dev_KillNoticeSelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar31 = Wardraft_Dev_KillNoticeSelfTest_<>c.__9;
										__this_05 =  func_0x02600c80(System_Func<int,_GunData>_TypeInfo);
										System_Func<int,_object>.ctor(__this_05,pWVar31, (longlong)Method_Wardraft_Dev_KillNoticeSelfTest_<>c_<Test>b__19_2__, 0x0);
										ppSVar17 = &Wardraft_Dev_KillNoticeSelfTest_<>c.__9__19_2;
										*ppSVar17 = __this_05;
										func_0x026009b8(ppSVar17,__this_05);
									}
									if (pWVar25 != null) {
										pWVar25.GunLookup = __this_05;
										func_0x026009b8(&pWVar25.GunLookup,__this_05);
										ppWVar11 = &this._core_5__2;
										*ppWVar11 = pWVar25;
										func_0x026009b8(ppWVar11,pWVar25);
										transport.Core = *ppWVar11;
										func_0x026009b8(&transport.Core);
										pWVar25 = *ppWVar11;
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										ppWVar11 = &Wardraft_Combat_CombatNetwork. _Main_k__BackingField;
										*ppWVar11 = pWVar25;
										func_0x026009b8(ppWVar11,pWVar25);
										pIVar12 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
										UnityEngine_WaitForSeconds.ctor(pIVar12,0.3);
										this.__2__current = pIVar12;
										func_0x026009b8(&this.__2__current,pIVar12);
										iVar4 = 4;
										goto code_r0x02a200a8;
									}
								}
							}
						}
					}
				}
			}
		}
		code_r0x02a200e8:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_KillNoticeSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class KillNoticeSelfTest : MonoBehaviour // TypeDefIndex: 1182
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
	private static int seqN; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillNoticeSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillNoticeSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillNoticeSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_KillNoticeSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillNoticeSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillNoticeSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_KillNoticeSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_KillNoticeSelfTest._Failures_k__BackingField = value;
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

		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_KillNoticeSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_KillNoticeSelfTest.Test(this,method);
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
		Wardraft_Dev_KillNoticeSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_KillNoticeSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_KillNoticeSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_KillNoticeSelfTest_TypeInfo.static_fields;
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

	private static byte[] DeathOf(int killer)
	{
		int iVar1;
		System_Byte_array *dst;
		Wardraft_Network_Items_NetWriter_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo,method);
		Wardraft_Network_Items_NetWriter.ctor(this);
		if (this != null) {
			Wardraft_Network_Items_NetWriter.Byte(this,0);
			Wardraft_Network_Items_NetWriter.Int(this,killer);
			if ((Wardraft_Dev_KillNoticeSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Dev_KillNoticeSelfTest.seqN + 1;
			Wardraft_Dev_KillNoticeSelfTest.seqN = iVar1;
			Wardraft_Network_Items_NetWriter.UShort(this,(short)iVar1);
			Wardraft_Network_Items_NetWriter.Byte(this,0);
			Wardraft_Network_Items_NetWriter.Byte(this,100);
			Wardraft_Network_Items_NetWriter.Byte(this,1);
			Wardraft_Network_Items_NetWriter.SmallVector(this,UnityEngine_Vector3.zeroVector);
			Wardraft_Network_Items_NetWriter.Direction(this,UnityEngine_Vector3.upVector);
			Wardraft_Network_Items_NetWriter.Bool(this,true);
			Wardraft_Network_Items_NetWriter.Bool(this,false);
			Wardraft_Network_Items_NetWriter.Byte(this,0);
			Wardraft_Network_Items_NetWriter.Bool(this,false);
			Wardraft_Network_Items_NetWriter.ShortString(this,"PistolData");
			Wardraft_Network_Items_NetWriter.Bool(this,false);
			Wardraft_Network_Items_NetWriter.Velocity(this,UnityEngine_Vector3.zeroVector);
			dst = func_0x02600adc(byte___TypeInfo,this._Length_k__BackingField);
			System_Buffer.BlockCopy(this.buffer,0,dst,0, this._Length_k__BackingField);
			return dst;
		}
		ThrowNullReferenceException();
	}

	private static string Last(KillNotice k)
	{
		int iVar1;
		TMPro_TextMeshPro_o *pTVar2;
		System_String_o *pSVar3;
		undefined1 auVar4 [16];

		auVar4._8_8_ = method;
		auVar4._0_8_ = k;
		if (k == null) {
			ThrowNullReferenceException(auVar4._0_8_,auVar4._8_8_);
		}
		iVar1 = Wardraft_Combat_KillNotice.get_Count(k);
		if (iVar1 < 1) {
			return "";
		}
		iVar1 = Wardraft_Combat_KillNotice.get_Count(k);
		if ((iVar1 + -1 == 0) && (k.showing != false)) {
			pTVar2 = k.nameText;
			if (pTVar2 != null) {
				pSVar3 =  (*(pTVar2.klass.vtable)._65_get_text.methodPtr) (pTVar2,(pTVar2.klass.vtable)._65_get_text.method);
				return pSVar3;
			}
			ThrowNullReferenceException();
		}
		return "";
	}

	[IteratorStateMachine(typeof(KillNoticeSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_KillNoticeSelfTest_<Test>d__19_TypeInfo,method);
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
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_KillNoticeSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_KillNoticeSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_KillNoticeSelfTest_TypeInfo.static_fields;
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

