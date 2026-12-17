// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class AudioRobustSelfTest.<>c__DisplayClass19_0 // TypeDefIndex: 770
{
	// Fields
	public string evt; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Test>b__0(string why)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this.evt;
		*ppSVar4 = why;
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
}

// Namespace: 
[CompilerGenerated]
private sealed class AudioRobustSelfTest.<Continuity>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 771
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioRobustSelfTest <>4__this; // 0x20
	public string what; // 0x28
	private double <dsp0>5__2; // 0x30
	private float <t0>5__3; // 0x38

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
		bool bVar2;
		int iVar3;
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_01;
		System_String_o *pSVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		int iVar11;
		float fVar12;
		double dVar13;
		int iStack_7c;
		float fStack_78;
		float fStack_74;
		double dStack_70;
		float fStack_68;
		int iStack_64;

		if (this.__1__state != 1) {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Application_TypeInfo,method);
			}
			bVar2 = UnityEngine_Application.get_isBatchMode();
			if (bVar2) {
				return false;
			}
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_MasterLimiter.ResetStats();
			dVar9 = UnityEngine_AudioSettings.get_dspTime();
			this._dsp0_5__2 = dVar9;
			fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__3 = fVar8;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,1.5);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			this.__1__state = 1;
			return true;
		}
		__this_01 = this.__4__this;
		this.__1__state = -1;
		fVar8 = UnityEngine_Time.get_realtimeSinceStartup();
		fVar10 = this._t0_5__3;
		dVar9 = UnityEngine_AudioSettings.get_dspTime();
		dVar13 = this._dsp0_5__2;
		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar8 = fVar8 - fVar10;
		iVar1 = Wardraft_Audio_MasterLimiter.Callbacks;
		func_0x02600a90();
		iVar3 = Wardraft_Audio_MasterLimiter.BlockFrames;
		func_0x02600a90();
		if (iVar3 < 1) {
			fVar10 = 0.0;
		}
		else {
			iVar3 = UnityEngine_AudioSettings.get_outputSampleRate();
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Audio_MasterLimiter_TypeInfo);
			}
			iVar11 = Wardraft_Audio_MasterLimiter.BlockFrames;
			func_0x02600a90();
			fVar10 = (fVar8 * (float)iVar3) / (float)iVar11;
		}
		dVar9 = dVar9 - dVar13;
		if ((iVar1 < 1) || (dVar9 <= (double)(fVar8 * 0.8))) {
		LAB_028bbec8:
			bVar2 = false;
		}
		else {
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar12 = Wardraft_Audio_MasterLimiter.MaxGapMs;
			func_0x02600a90();
			if ((120.0 <= fVar12) || ((float)iVar1 < fVar10 * 0.6)) goto LAB_028bbec8;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Audio_MasterLimiter.NonFinite;
			func_0x02600a90();
			bVar2 = iVar3 == 0;
		}
		args = func_0x02600adc(object___TypeInfo,7);
		if (args == null) {
		LAB_028bc1a0:
			ThrowNullReferenceException();
		}
		pSVar7 = this.what;
		if ((pSVar7 != null) && (lVar4 = func_0x02600b70(pSVar7,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_028bc194:
			uVar6 = func_0x02600cac();
			FUN_02600b5c(uVar6,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar7;
			func_0x026009b8(args.m_Items,pSVar7);
			iStack_64 = iVar1;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_64);
			if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
			if (1 < (uint)args.Length) {
				args[1] = pIVar5;
				func_0x026009b8(args.m_Items + 1,pIVar5);
				fStack_68 = fVar10;
				pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_68);
				if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
				if (2 < (uint)args.Length) {
					args[2] = pIVar5;
					func_0x026009b8(args.m_Items + 2,pIVar5);
					dStack_70 = dVar9;
					pIVar5 = func_0x02600b74(double_TypeInfo,&dStack_70);
					if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
					if (3 < (uint)args.Length) {
						args[3] = pIVar5;
						func_0x026009b8(args.m_Items + 3,pIVar5);
						fStack_74 = fVar8;
						pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_74);
						if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
						if (4 < (uint)args.Length) {
							args[4] = pIVar5;
							func_0x026009b8(args.m_Items + 4,pIVar5);
							if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							fVar8 = Wardraft_Audio_MasterLimiter.MaxGapMs;
							func_0x02600a90();
							fStack_78 = fVar8;
							pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_78);
							if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
							if (5 < (uint)args.Length) {
								args[5] = pIVar5;
								func_0x026009b8(args.m_Items + 5,pIVar5);
								iVar1 = Wardraft_Audio_MasterLimiter.NonFinite;
								func_0x02600a90();
								iStack_7c = iVar1;
								pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_7c);
								if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_028bc194;
								if (6 < (uint)args.Length) {
									args[6] = pIVar5;
									func_0x026009b8(args.m_Items + 6,pIVar5);
									pSVar7 = System_String.Format("{0}: output flowing (callbacks {1} / ~{2:F0} expected, audio clock {3:F2} s in {4:F2} s, longest gap {5:F1} ms, NaN {6})",args);
									if (__this_01 != null) {
										Wardraft_Dev_AudioRobustSelfTest.Check(__this_01,bVar2,pSVar7,in_x3);
										return false;
									}
									goto LAB_028bc1a0;
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioRobustSelfTest_<Continuity>d__21_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioRobustSelfTest.<Settle>d__20 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 772
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float s; // 0x20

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
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		MethodInfo *extraout_x1;
		int iVar2;
		float time;

		bVar1 = false;
		if (this.__1__state == 1) {
			iVar2 = -1;
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			time = this.s;
			__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo,method);
			UnityEngine_WaitForSecondsRealtime.ctor(__this_00,time);
			this.__2__current = __this_00;
			func_0x026009b8(&this.__2__current,__this_00);
			iVar2 = 1;
			bVar1 = true;
		}
		this.__1__state = iVar2;
		return bVar1;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioRobustSelfTest_<Settle>d__20_System_Collections_IEnumerator_Reset__);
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
private sealed class AudioRobustSelfTest.<Test>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 773
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public AudioRobustSelfTest <>4__this; // 0x20
	private AudioRobustSelfTest.<>c__DisplayClass19_0 <>8__1; // 0x28
	private AudioConfiguration <cfg0>5__2; // 0x30
	private int <rate0>5__3; // 0x44
	private bool <hasOutput>5__4; // 0x48
	private float[] <mix0>5__5; // 0x50
	private AudioClip <normal>5__6; // 0x58
	private AudioSource <amb>5__7; // 0x60
	private AudioSource <gun>5__8; // 0x68
	private List<AudioSource> <many>5__9; // 0x70
	private int <clamped0>5__10; // 0x78
	private AudioSource <loop>5__11; // 0x80
	private AudioSource <vloop>5__12; // 0x88
	private AudioDevice.Sim <sim>5__13; // 0x90
	private int <recE2>5__14; // 0x98
	private int <recF>5__15; // 0x9C
	private int <recG>5__16; // 0xA0
	private GameObject <tempRec>5__17; // 0xA8
	private Recorder <recorder>5__18; // 0xB0
	private int <ep0>5__19; // 0xB8
	private int <shown0>5__20; // 0xBC
	private AudioSource <g2>5__21; // 0xC0
	private int <rs0>5__22; // 0xC8
	private int <ri0>5__23; // 0xCC
	private int <sm0>5__24; // 0xD0
	private float <t0>5__25; // 0xD4
	private float <span>5__26; // 0xD8
	private AudioClip <holoOld>5__27; // 0xE0
	private AudioClip <whooshOld>5__28; // 0xE8
	private int <rb0>5__29; // 0xF0
	private AudioSource <jsrc>5__30; // 0xF8
	private int <escCall>5__31; // 0x100
	private float <w0>5__32; // 0x104
	private int <i>5__33; // 0x108
	private bool <before>5__34; // 0x10C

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
		Wardraft_Dev_AudioRobustSelfTest_o *clip;
		uint uVar1;
		undefined1 uVar2;
		uint uVar3;
		undefined4 uVar4;
		undefined1 auVar5 [8];
		bool bVar6;
		bool bVar7;
		int iVar8;
		int iVar9;
		Wardraft_Audio_AudioDevice_Sim_o *pWVar10;
		System_String_o **ppSVar11;
		System_Action_string__o *value;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_00;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_01;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_02;
		Wardraft_Audio_AudioRecovery_o *pWVar12;
		Wardraft_Audio_AudioRecovery_c *pWVar13;
		UnityEngine_GameObject_o *__this_03;
		System_Object_array *pSVar14;
		long lVar15;
		UnityEngine_AudioClip_o *pUVar16;
		UnityEngine_AudioClip_o *c;
		UnityEngine_AudioClip_o *c_00;
		Il2CppObject *pIVar17;
		Il2CppObject *pIVar18;
		System_String_o *pSVar19;
		Wardraft_Dev_AudioRobustSelfTest_c *pWVar20;
		System_Single_array *pSVar21;
		Wardraft_Audio_MasterLimiter_o *x;
		System_String_o *pSVar22;
		System_Collections_IEnumerator_o *pSVar23;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_04;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_05;
		Wardraft_Dev_AudioRobustSelfTest_o *pWVar24;
		Wardraft_Dev_AudioRobustSelfTest_o *pWVar25;
		System_Array_o *array;
		System_Collections_Generic_List_AudioSource__o *pSVar26;
		undefined8 extraout_x0;
		Il2CppObject *pIVar27;
		UnityEngine_WaitForSecondsRealtime_o *pUVar28;
		Wardraft_Dev_AudioRobustSelfTest_o *__this_06;
		undefined8 uVar29;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_05;
		undefined8 extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *method_07;
		MethodInfo *in_x2;
		Il2CppObject *in_x3;
		MethodInfo *pMVar30;
		MethodInfo *in_x6;
		int *piVar31;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar32;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar33;
		Wardraft_Audio_LobbyMusic_StaticFields *pWVar34;
		UnityEngine_AudioSource_array *pUVar35;
		System_Collections_Generic_List_GameObject__o *pSVar36;
		System_Single_array *pSVar37;
		Wardraft_Dev_AudioRobustSelfTest_o *pWVar38;
		UnityEngine_AudioSource_o **ppUVar39;
		Wardraft_Audio_AudioDevice_Sim_o **ppWVar40;
		UnityEngine_AudioClip_o **ppUVar41;
		Wardraft_Audio_LobbyMusic_o *x_00;
		UnityEngine_GameObject_o **ppUVar42;
		Photon_Voice_Unity_Recorder_o *pPVar43;
		System_Text_StringBuilder_o *pSVar44;
		System_Single_array **ppSVar45;
		System_Collections_Generic_List_AudioSource__o **ppSVar46;
		UnityEngine_Object_o *pUVar47;
		UnityEngine_AudioSource_o *pUVar48;
		UnityEngine_AudioClip_o **ppUVar49;
		Wardraft_Voice_VoiceRecovery_o *x_01;
		Wardraft_Dev_AudioRobustSelfTest___c__DisplayClass19_0_o *pWVar50;
		char cVar51;
		float fVar52;
		float fVar53;
		float fVar54;
		undefined1 auVar55 [16];
		UnityEngine_AudioConfiguration_o UStack_118;
		undefined1 auStack_100 [8];
		int iStack_f8;
		int iStack_f4;
		int iStack_f0;
		undefined4 uStack_ec;
		int iStack_e4;
		int iStack_e0;
		float fStack_dc;
		UnityEngine_AudioConfiguration_o UStack_d8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		int iStack_9c;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		int iStack_78;
		uint uStack_74;

		iStack_78 = 0;
		uStack_74 = 0;
		SStack_98._list = 0x0;
		SStack_98._index = 0;
		SStack_98._version = 0;
		SStack_98._current = 0x0;
		iStack_9c = 0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		piVar31 = &this.__1__state;
		if (0x2e < (uint)*piVar31) {
			return false;
		}
		pWVar38 = this.__4__this;
		switch(*piVar31) {
		case 0:
			this.__1__state = -1;
			pWVar50 =  func_0x02600c80(Wardraft_Dev_AudioRobustSelfTest_<>c__DisplayClass19_0_TypeInfo);
			System_Object.ctor(pWVar50);
			this.__8__1 = pWVar50;
			func_0x026009b8(&this.__8__1,pWVar50);
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_AudioRobustSelfTest._Running_k__BackingField = true;
			if (pWVar38 == null) goto code_r0x028c16a4;
			pWVar38.fails = 0;
			fVar52 = UnityEngine_Time.get_realtimeSinceStartup();
			this._w0_5__32 = fVar52;
			goto code_r0x028bdf70;
		case 1:
			*piVar31 = -1;
		code_r0x028bdf70:
			if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = Wardraft_Loading_PlayerReady.get_Frozen();
			if ((bVar6) && (fVar52 = UnityEngine_Time.get_realtimeSinceStartup(), fVar52 - this._w0_5__32 < 30.0)) {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.5);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 2;
			break;
		case 2:
			*piVar31 = -1;
			pSVar44 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar44,"=== v39 audio robustness (limiter, recovery, device changes, voice) ===\n");
			if (pWVar38 != null) {
				pWVar38.r = pSVar44;
				func_0x026009b8(&pWVar38.r,pSVar44);
				UnityEngine_AudioSettings.GetConfiguration(&UStack_d8);
				auStack_100 = (undefined1  [8])CONCAT44(UStack_d8.dspBufferSize,UStack_d8.speakerMode);
				iStack_f0 = UStack_d8.numVirtualVoices;
				iStack_f8 = UStack_d8.sampleRate;
				iStack_f4 = UStack_d8.numRealVoices;
				(this._cfg0_5__2).numVirtualVoices = UStack_d8.numVirtualVoices;
				(this._cfg0_5__2).sampleRate = UStack_d8.sampleRate;
				(this._cfg0_5__2).numRealVoices = UStack_d8.numRealVoices;
				*(undefined1 (*) [8])&this._cfg0_5__2 = auStack_100;
				iVar9 = UnityEngine_AudioSettings.get_outputSampleRate();
				this._rate0_5__3 = iVar9;
				pSVar14 = func_0x02600adc(object___TypeInfo,4);
				UStack_d8.speakerMode = this._rate0_5__3;
				pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_d8);
				if (pSVar14 != null) {
					if ((pIVar17 == null) || (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 != 0)) {
						if ((int)pSVar14.Length != 0) {
							pSVar14[0] = pIVar17;
							func_0x026009b8(pSVar14.m_Items,pIVar17);
							fStack_dc = (float)(this._cfg0_5__2).dspBufferSize;
							pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_dc);
							if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
							if (1 < (uint)pSVar14.Length) {
								pSVar14[1] = pIVar17;
								func_0x026009b8(pSVar14.m_Items + 1,pIVar17);
								if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iStack_e0 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
								pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e0);
								if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
								if (2 < (uint)pSVar14.Length) {
									pSVar14[2] = pIVar17;
									func_0x026009b8(pSVar14.m_Items + 2,pIVar17);
									iStack_e4 = (this._cfg0_5__2).numRealVoices;
									pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e4);
									if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
									if (3 < (uint)pSVar14.Length) {
										pSVar14[3] = pIVar17;
										func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
										pMVar30 = 0x0;
										pSVar19 = System_String.Format("start: rate {0} Hz, buffer {1}, project buffer {2}, voices {3}",pSVar14);
										Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
										if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Application.get_isBatchMode();
										if (bVar6) {
											bVar6 = false;
										}
										else {
											bVar6 = 0 < this._rate0_5__3;
										}
										this._hasOutput_5__4 = bVar6;
										pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
										if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
											pWVar20 = func_0x02600b6c();
										}
										pSVar37 = Wardraft_Dev_AudioRobustSelfTest.MixLevels(pWVar20);
										ppSVar45 = &this._mix0_5__5;
										*ppSVar45 = pSVar37;
										func_0x026009b8(ppSVar45,pSVar37);
										pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Fmt(*ppSVar45,method_03);
										pMVar30 = 0x0;
										pSVar19 = System_String.Concat("mixer: ",pSVar19);
										Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
										Wardraft_Audio_AudioDevice.Simulated = 0x0;
										func_0x026009b8(Wardraft_Audio_AudioDevice_TypeInfo.static_fields,0);
										if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Audio_AudioRecovery.TestResetEscalation();
										pWVar33 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
										pWVar33.TestIgnoreFocus = true;
										pWVar33.TestNoMinuteCap = true;
										if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										x = Wardraft_Audio_MasterLimiter.Ensure();
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar6 = UnityEngine_Object.op_Inequality(x,null);
										if (bVar6) {
											if (x == null) goto code_r0x028c16a4;
											bVar6 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
										}
										else {
											bVar6 = false;
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar7 = UnityEngine_Object.op_Inequality(x,null);
										pSVar19 = "A master limiter sits on the active AudioListener";
										pSVar22 = "";
										if (bVar7) {
											if (x == null) goto code_r0x028c16a4;
											pSVar22 = UnityEngine_Object.get_name(x);
											in_x3 = 0x0;
											pSVar22 = System_String.Concat(" ('",pSVar22,"')");
										}
										pSVar19 = System_String.Concat(pSVar19,pSVar22);
										Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,in_x3);
										if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										auVar55 = func_0x02600a90();
										Wardraft_Audio_MasterLimiter.Enabled = true;
										pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(auVar55._0_8_,0.5,auVar55._8_8_);
										this.__2__current = pSVar23;
										func_0x026009b8(&this.__2__current,pSVar23);
										iVar9 = 3;
										goto code_r0x028bfef8;
									}
								}
							}
						}
						goto code_r0x028c16a8;
					}
					goto code_r0x028c16ac;
				}
			}
			goto code_r0x028c16a4;
		case 3:
			*piVar31 = -1;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_Audio_MasterLimiter.Callbacks;
			func_0x02600a90();
			iVar8 = Wardraft_Audio_MasterLimiter.Callbacks;
			func_0x02600a90();
			auStack_100._0_4_ = iVar8;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			fVar52 = (float)Wardraft_Audio_MasterLimiter.BlockFrames;
			func_0x02600a90();
			UStack_d8.speakerMode = (int)fVar52;
			pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			fVar52 = (float)Wardraft_Audio_MasterLimiter.Channels;
			func_0x02600a90();
			fStack_dc = fVar52;
			pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_dc);
			pSVar19 = System_String.Format("A the limiter sees the output ({0} DSP callbacks in 0.5 s, block {1} x {2} ch)",pIVar17,pIVar18,pIVar27);
			if (pWVar38 != null) {
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,10 < iVar9,pSVar19,pIVar27);
				pUVar16 = Wardraft_Dev_AudioRobustSelfTest.Tone(__this_01,"normal",220.0,0.25,false,pIVar27);
				ppUVar41 = &this._normal_5__6;
				*ppUVar41 = pUVar16;
				func_0x026009b8(ppUVar41,pUVar16);
				pMVar30 = 0x6;
				pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"B ambience loop",*ppUVar41,6,true,0.8,false,in_x6);
				this._amb_5__7 = pUVar48;
				pWVar24 = func_0x026009b8();
				pUVar16 = Wardraft_Dev_AudioRobustSelfTest.Tone(pWVar24,"shot",90.0,0.5,true,pMVar30);
				pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"B gun",pUVar16,0,true,0.7,false,in_x6);
				this._gun_5__8 = pUVar48;
				auVar55 = func_0x026009b8();
				pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(auVar55._0_8_,0.4,auVar55._8_8_);
				this.__2__current = pSVar23;
				func_0x026009b8(&this.__2__current,pSVar23);
				iVar9 = 4;
		code_r0x028bfef8:
				this.__1__state = iVar9;
				return true;
			}
			goto code_r0x028c16a4;
		case 4:
			*piVar31 = -1;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_MasterLimiter.ResetStats();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.0);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 5;
			break;
		case 5:
			*piVar31 = -1;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar52 = Wardraft_Audio_MasterLimiter.get_RmsInDb();
			fVar53 = Wardraft_Audio_MasterLimiter.get_RmsOutDb();
			pSVar14 = func_0x02600adc(object___TypeInfo,6);
			fVar54 = Wardraft_Audio_MasterLimiter.PeakIn;
			func_0x02600a90();
			pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar20 = func_0x02600b6c();
			}
			pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar54,pWVar20);
			if (pSVar14 != null) {
				if ((pSVar19 != null) && (lVar15 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) {
		code_r0x028c16ac:
					uVar29 = func_0x02600cac();
					FUN_02600b5c(uVar29,0);
				}
				if ((int)pSVar14.Length != 0) {
					pSVar14[0] = pSVar19;
					func_0x026009b8(pSVar14.m_Items,pSVar19);
					fVar54 = Wardraft_Audio_MasterLimiter.PeakOut;
					pMVar30 = func_0x02600a90();
					pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar54,pMVar30);
					if ((pSVar19 != null) && (lVar15 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
					if (1 < (uint)pSVar14.Length) {
						pSVar14[1] = pSVar19;
						func_0x026009b8(pSVar14.m_Items + 1,pSVar19);
						auStack_100._0_4_ = fVar52;
						pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
						if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
						if (2 < (uint)pSVar14.Length) {
							pSVar14[2] = pIVar17;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar17);
							UStack_d8.speakerMode = (int)fVar53;
							pIVar17 = func_0x02600b74(float_TypeInfo,&UStack_d8);
							if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
							if (3 < (uint)pSVar14.Length) {
								pSVar14[3] = pIVar17;
								func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
								fVar54 = Wardraft_Audio_MasterLimiter.MinGain;
								func_0x02600a90();
								fStack_dc = fVar54;
								pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_dc);
								if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
								if (4 < (uint)pSVar14.Length) {
									pSVar14[4] = pIVar17;
									func_0x026009b8(pSVar14.m_Items + 4,pIVar17);
									iVar9 = Wardraft_Audio_MasterLimiter.LimitedBlocks;
									func_0x02600a90();
									iStack_e0 = iVar9;
									pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e0);
									if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
									if (5 < (uint)pSVar14.Length) {
										pSVar14[5] = pIVar17;
										func_0x026009b8(pSVar14.m_Items + 5,pIVar17);
										pMVar30 = 0x0;
										pSVar19 = System_String.Format("B normal scene + test loops: peak in {0} out {1}, RMS in {2:F2} out {3:F2} dBFS, min gain {4:F4}, limited blocks {5}",pSVar14);
										if (pWVar38 != null) {
											Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
											pMVar30 = extraout_x1_00;
											if (this._hasOutput_5__4 != false) {
												if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												fVar54 = Wardraft_Audio_MasterLimiter.PeakIn;
												func_0x02600a90();
												Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,0.01 < fVar54,"B the normal mix reaches the limiter (mixer groups included)",in_x3);
												pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
												UStack_d8.speakerMode = (int)fVar53;
												pIVar18 = func_0x02600b74(float_TypeInfo,&UStack_d8);
												fStack_dc = ABS(fVar52 - fVar53);
												in_x3 = func_0x02600b74(float_TypeInfo,&fStack_dc);
												pSVar19 = System_String.Format("B normal mix unchanged: RMS before vs after the limiter {0:F2} / {1:F2} dBFS (|d| {2:F3} <= 0.5 dB)",pIVar17,pIVar18,in_x3);
												Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,ABS(fVar52 - fVar53) <= 0.5,pSVar19,in_x3);
												fVar52 = Wardraft_Audio_MasterLimiter.PeakIn;
												func_0x02600a90();
												if (fVar52 <= 0.9440609) {
													if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													fVar52 = Wardraft_Audio_MasterLimiter.MinGain;
													func_0x02600a90();
													bVar6 = 1.0 <= fVar52;
												}
												else {
													bVar6 = true;
												}
												Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"B below the ceiling the gain is exactly 1 (bit-identical)",in_x3);
												pMVar30 = extraout_x1_05;
											}
											pUVar48 = this._amb_5__7;
											if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar30 = extraout_x1_06;
											}
											Wardraft_Dev_AudioRobustSelfTest.Kill(pUVar48,pMVar30);
											Wardraft_Dev_AudioRobustSelfTest.Kill(this._gun_5__8,method_05);
											pWVar24 =  Wardraft_Dev_AudioRobustSelfTest.Tone(__this_05,"hot",140.0,0.98,false, in_x3);
											pWVar25 =  Wardraft_Dev_AudioRobustSelfTest.Tone(pWVar24,"burst",60.0,0.98,true, in_x3);
											array =  func_0x02600adc(Wardraft_Audio_AudioChannel___TypeInfo,6);
											System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_8B431AC4B71E084E508CDB9FC1928B88FC2BBA91D09316628BA5E7E7CE6A04B8);
											pSVar26 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo);
											System_Collections_Generic_List<object>.ctor(pSVar26,  Method_System_Collections_Generic_List<AudioSource>__ctor__);
											ppSVar46 = &this._many_5__9;
											*ppSVar46 = pSVar26;
											func_0x026009b8(ppSVar46,pSVar26);
											uStack_74 = 0;
											do {
												pSVar19 = System_Int32.ToString((int)&uStack_74);
												pSVar19 = System_String.Concat("C sfx ",pSVar19);
												clip = pWVar24;
												if ((uStack_74 & 1) != 0) {
													clip = pWVar25;
												}
												if (array == null) goto code_r0x028c16a4;
												uVar1 = *(uint *)(array + 0x18);
												iVar9 = 0;
												if (uVar1 != 0) {
													iVar9 = (int)uStack_74 / (int)uVar1;
												}
												uVar3 = uStack_74 - iVar9 * uVar1;
												if (uVar1 <= uVar3) goto code_r0x028c16a8;
												pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,pSVar19,clip, *(int *)(array + (long)(int)uVar3 * 4 + 0x20),true,1.0, false,in_x6);
												if (pUVar48 == null) goto code_r0x028c16a4;
												UnityEngine_AudioSource.set_priority(pUVar48,0x40);
												pMVar30 = Method_System_Collections_Generic_List<AudioSource>_Add__;
												pSVar26 = *ppSVar46;
												if (pSVar26 == null) goto code_r0x028c16a4;
												pUVar35 = pSVar26._items;
												pSVar26._version = pSVar26._version + 1;
												if (pUVar35 == null) goto code_r0x028c16a4;
												uVar1 = pSVar26._size;
												if (uVar1 < (uint)pUVar35.Length) {
													pSVar26._size = uVar1 + 1;
													pUVar35[(int)uVar1] = pUVar48;
													auVar55 = func_0x026009b8(pUVar35.m_Items + (int)uVar1,pUVar48);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar26, pUVar48, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar30 + 0x20) + 0xc0) + 0x70));
													auVar55._8_8_ = extraout_x1_07;
													auVar55._0_8_ = extraout_x0;
												}
												uStack_74 = uStack_74 + 1;
											} while ((int)uStack_74 < 0x38);
											pUVar16 = Wardraft_Dev_AudioRobustSelfTest.VoiceHot(auVar55._0_8_,auVar55._8_8_);
											iStack_78 = 0;
											do {
												pSVar19 = System_Int32.ToString((int)&iStack_78);
												pSVar19 = System_String.Concat("C voice ",pSVar19);
												pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,pSVar19,pUVar16,3,true,1.0,true,in_x6);
												if (pUVar48 == null) goto code_r0x028c16a4;
												UnityEngine_AudioSource.set_priority(pUVar48,0);
												pMVar30 = Method_System_Collections_Generic_List<AudioSource>_Add__;
												pSVar26 = *ppSVar46;
												if (pSVar26 == null) goto code_r0x028c16a4;
												pUVar35 = pSVar26._items;
												pSVar26._version = pSVar26._version + 1;
												if (pUVar35 == null) goto code_r0x028c16a4;
												uVar1 = pSVar26._size;
												if (uVar1 < (uint)pUVar35.Length) {
													pSVar26._size = uVar1 + 1;
													pUVar35[(int)uVar1] = pUVar48;
													func_0x026009b8(pUVar35.m_Items + (int)uVar1,pUVar48);
												}
												else {
													System_Collections_Generic_List<object>.AddWithResize(pSVar26, pUVar48, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar30 + 0x20) + 0xc0) + 0x70));
												}
												iStack_78 = iStack_78 + 1;
											} while (iStack_78 < 8);
											iVar9 = Wardraft_Voice_VoiceSpeakerCeiling.Clamped;
											auVar55 = func_0x02600a90();
											this._clamped0_5__10 = iVar9;
											pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(auVar55._0_8_,0.3,auVar55._8_8_);
											this.__2__current = pSVar23;
											func_0x026009b8(&this.__2__current,pSVar23);
											iVar9 = 6;
											break;
										}
										goto code_r0x028c16a4;
									}
								}
							}
						}
					}
				}
		code_r0x028c16a8:
				ThrowIndexOutOfRangeException();
			}
			goto code_r0x028c16a4;
		case 6:
			*piVar31 = -1;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_MasterLimiter.ResetStats();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.0);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 7;
			break;
		case 7:
			*piVar31 = -1;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar52 = Wardraft_Audio_MasterLimiter.PeakOut;
			func_0x02600a90();
			pSVar14 = func_0x02600adc(object___TypeInfo,7);
			fVar53 = Wardraft_Audio_MasterLimiter.PeakIn;
			func_0x02600a90();
			pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar20 = func_0x02600b6c();
			}
			pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar53,pWVar20);
			if (pSVar14 != null) {
				if ((pSVar19 == null) || (lVar15 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar15 != 0)) {
					if ((int)pSVar14.Length != 0) {
						pSVar14[0] = pSVar19;
						func_0x026009b8(pSVar14.m_Items,pSVar19);
						fVar53 = Wardraft_Audio_MasterLimiter.PeakIn;
						func_0x02600a90();
						auStack_100._0_4_ = fVar53;
						pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
						if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
						if (1 < (uint)pSVar14.Length) {
							pSVar14[1] = pIVar17;
							pMVar30 = func_0x026009b8(pSVar14.m_Items + 1,pIVar17);
							pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar52,pMVar30);
							if ((pSVar19 != null) && (lVar15 = func_0x02600b70(pSVar19,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
							if (2 < (uint)pSVar14.Length) {
								pSVar14[2] = pSVar19;
								func_0x026009b8(pSVar14.m_Items + 2,pSVar19);
								fVar53 = Wardraft_Audio_MasterLimiter.MinGain;
								func_0x02600a90();
								UStack_d8.speakerMode = (int)fVar53;
								pIVar17 = func_0x02600b74(float_TypeInfo,&UStack_d8);
								if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
								if (3 < (uint)pSVar14.Length) {
									pSVar14[3] = pIVar17;
									func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
									fVar53 = (float)Wardraft_Audio_MasterLimiter.LimitedBlocks;
									func_0x02600a90();
									fStack_dc = fVar53;
									pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_dc);
									if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
									if (4 < (uint)pSVar14.Length) {
										pSVar14[4] = pIVar17;
										func_0x026009b8(pSVar14.m_Items + 4,pIVar17);
										iVar9 = Wardraft_Audio_MasterLimiter.NonFinite;
										func_0x02600a90();
										iStack_e0 = iVar9;
										pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e0);
										if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
										if (5 < (uint)pSVar14.Length) {
											pSVar14[5] = pIVar17;
											func_0x026009b8(pSVar14.m_Items + 5,pIVar17);
											iVar9 = Wardraft_Voice_VoiceSpeakerCeiling.Clamped;
											func_0x02600a90();
											iStack_e4 = iVar9 - this._clamped0_5__10;
											pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e4);
											if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
											if (6 < (uint)pSVar14.Length) {
												pSVar14[6] = pIVar17;
												func_0x026009b8(pSVar14.m_Items + 6,pIVar17);
												pMVar30 = 0x0;
												pSVar19 = System_String.Format("C 64 sources: peak in {0} ({1:F2}), out {2}, min gain {3:F3}, limited blocks {4}, NaN/inf replaced {5}, voice samples clamped {6}",pSVar14);
												if (pWVar38 != null) {
													Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
													if (this._hasOutput_5__4 != false) {
														if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														fVar53 = Wardraft_Audio_MasterLimiter.PeakIn;
														func_0x02600a90();
														fVar54 = Wardraft_Audio_MasterLimiter.PeakIn;
														func_0x02600a90();
														auStack_100._0_4_ = fVar54;
														pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
														pSVar19 = System_String.Format("C the stacked mix WOULD clip without the ceiling (input peak {0:F2} > 1.0)",pIVar17);
														Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,1.0 < fVar53,pSVar19,in_x3);
														auStack_100._0_4_ = fVar52;
														pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
														UStack_d8.speakerMode = 0x3f71adfa;
														pIVar18 = func_0x02600b74(float_TypeInfo,&UStack_d8);
														pMVar30 = 0x0;
														pSVar19 = System_String.Format("C output peak {0:F4} <= ceiling {1:F4} (-0.5 dBFS), finite",pIVar17,pIVar18);
														Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,fVar52 <= 0.94416094 && (((uint)fVar52 ^ 0xffffffff) & 0x7f800000) != 0,pSVar19,pMVar30);
														iVar9 = Wardraft_Voice_VoiceSpeakerCeiling. Clamped;
														func_0x02600a90();
														if (iVar9 - this._clamped0_5__10 < 1) {
															iVar9 = Wardraft_Voice_VoiceSpeakerCeiling. NonFinite;
															func_0x02600a90();
															bVar6 = 0 < iVar9;
														}
														else {
															bVar6 = true;
														}
														Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"C hot voice streams are clamped to full scale before the +6 dB Voice group (speaker ceiling)",pMVar30);
														if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c();
														}
														iVar9 = Wardraft_Audio_MasterLimiter.NonFinite;
														func_0x02600a90();
														Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,fVar52 <= 0.9440609 || iVar9 == 0,"C no NaN / inf reaches the output",pMVar30);
													}
													if (this._many_5__9 != null) {
														System_Collections_Generic_List<object>.GetEnumerator(&SStack_98, this._many_5__9, Method_System_Collections_Generic_List<AudioSource>_GetEnumerator__);
														while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_98, 

																										Method_System_Collections_Generic_List_Enumerator<AudioSource>_MoveNext__), pIVar17 = SStack_98._current, bVar6) {
															pMVar30 = extraout_x1_11;
															if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0)
															{
																func_0x02600b6c();
																pMVar30 = extraout_x1_12;
															}
															Wardraft_Dev_AudioRobustSelfTest.Kill(pIVar17,pMVar30);
														}
														System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_98,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_Dispose__);
														pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(__this_06,0.3,method_07);
														this.__2__current = pSVar23;
														func_0x026009b8(&this.__2__current,pSVar23);
														iVar9 = 8;
														break;
													}
												}
												goto code_r0x028c16a4;
											}
										}
									}
								}
							}
						}
					}
					goto code_r0x028c16a8;
				}
				goto code_r0x028c16ac;
			}
			goto code_r0x028c16a4;
		case 8:
			*piVar31 = -1;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Inequality(0x0,null);
			if (!bVar6) {
				pMVar30 = 0x0;
				pSVar19 = System_String.Concat("D loop clip: ","none found (runtime tone)");
				if (pWVar38 != null) {
					Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(0x0,null);
					pUVar16 = 0x0;
					if (!bVar6) {
						pUVar16 = this._normal_5__6;
					}
					pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"D ambience loop",pUVar16,6,true,0.3,false,in_x6);
					this._loop_5__11 = pUVar48;
					func_0x026009b8();
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar6 = UnityEngine_Object.op_Inequality(0x0,null);
					pUVar16 = 0x0;
					if (!bVar6) {
						pUVar16 = this._normal_5__6;
					}
					pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"D voice loop",pUVar16,3,true,0.2,true,in_x6);
					this._vloop_5__12 = pUVar48;
					func_0x026009b8();
					pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
					UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.5);
					this.__2__current = pUVar28;
					func_0x026009b8(&this.__2__current,pUVar28);
					iVar9 = 9;
					goto code_r0x028bfef8;
				}
			}
			goto code_r0x028c16a4;
		case 9:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo);
			}
			if (this.__8__1 != null) {
				ppSVar11 = &this.__8__1.evt;
				*ppSVar11 = 0x0;
				func_0x026009b8(ppSVar11,0);
				pWVar50 = this.__8__1;
				value = func_0x02600c80(System_Action<string>_TypeInfo);
				System_Action<object>.ctor(value,pWVar50, (longlong) Method_Wardraft_Dev_AudioRobustSelfTest_<>c__DisplayClass19_0_<Test>b__0__, 0x0);
				Wardraft_Audio_AudioRecovery.add_OutputReset(value);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
				if (pWVar12 != null) {
					Wardraft_Audio_AudioRecovery.Recover(pWVar12,"self-test: output re-open");
					Wardraft_Audio_AudioRecovery.remove_OutputReset(value);
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar8 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar30 = 0x0;
					pSVar19 = System_String.Concat("D the output was re-opened (", Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField,")");
					if (pWVar38 != null) {
						Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9 + 1,pSVar19,pMVar30);
						if (this.__8__1 != null) {
							Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,this.__8__1.evt != 0x0,"D the voice was told to restart (OutputReset event)", pMVar30);
							pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(__this_00,0.6,method_01);
							this.__2__current = pSVar23;
							func_0x026009b8(&this.__2__current,pSVar23);
							iVar9 = 10;
							break;
						}
					}
				}
			}
			goto code_r0x028c16a4;
		case 10:
			this.__1__state = -1;
			if (this._loop_5__11 != null) {
				bVar6 = UnityEngine_AudioSource.get_isPlaying(this._loop_5__11);
				if (bVar6) {
					if (this._vloop_5__12 == null) goto code_r0x028c16a4;
					bVar6 = UnityEngine_AudioSource.get_isPlaying(this._vloop_5__12);
				}
				else {
					bVar6 = false;
				}
				if (this._loop_5__11 != null) {
					bVar7 = UnityEngine_AudioSource.get_isPlaying(this._loop_5__11);
					UStack_d8.speakerMode = CONCAT31(UStack_d8.speakerMode._1_3_,bVar7);
					pIVar17 = func_0x02600b74(bool_TypeInfo,&UStack_d8);
					if (this._vloop_5__12 != null) {
						bVar7 = UnityEngine_AudioSource.get_isPlaying(this._vloop_5__12);
						fStack_dc = (float)CONCAT31(fStack_dc._1_3_,bVar7);
						pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_dc);
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo);
						}
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						auStack_100._0_4_ = Wardraft_Audio_AudioRecovery._LoopsReStarted_k__BackingField;
						pIVar27 = func_0x02600b74(int_TypeInfo,auStack_100);
						pSVar19 = System_String.Format("D ambience loop + voice-group loop play again after the reset (ambience {0}, voice {1}; re-started by the verification pass so far {2})",pIVar17,pIVar18,pIVar27);
						if (pWVar38 != null) {
							Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pIVar27);
							pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"D after the re-open",pSVar19);
							this.__2__current = pSVar23;
							func_0x026009b8(&this.__2__current,pSVar23);
							iVar9 = 0xb;
							break;
						}
					}
				}
			}
			goto code_r0x028c16a4;
		case 0xb:
			this.__1__state = -1;
			pSVar37 = this._mix0_5__5;
			pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				pWVar20 = func_0x02600b6c();
			}
			pSVar21 = Wardraft_Dev_AudioRobustSelfTest.MixLevels(pWVar20);
			bVar6 = Wardraft_Dev_AudioRobustSelfTest.Same(pSVar37,pSVar21,in_x2);
			pSVar37 = Wardraft_Dev_AudioRobustSelfTest.MixLevels((ulong)bVar6);
			pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Fmt(pSVar37,method_00);
			pSVar19 = System_String.Concat("D mixer levels identical after the re-open: ",pSVar19);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,in_x3);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0xc;
			break;
		case 0xc:
			*piVar31 = -1;
			pWVar10 =  func_0x02600c80(Wardraft_Audio_AudioDevice_Sim_TypeInfo);
			Wardraft_Audio_AudioDevice_Sim.ctor(pWVar10);
			if (pWVar10 != null) {
				pWVar10.rate = this._rate0_5__3;
				pWVar10.burst = 0xc0;
				pWVar10.mode = 0;
				ppWVar40 = &this._sim_5__13;
				*ppWVar40 = pWVar10;
				func_0x026009b8(ppWVar40,pWVar10);
				Wardraft_Audio_AudioDevice.Simulated = *ppWVar40;
				func_0x026009b8(Wardraft_Audio_AudioDevice_TypeInfo.static_fields);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar9 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
				Wardraft_Audio_AudioRecovery.TestCheckDevice();
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pWVar38 != null) {
					Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,Wardraft_Audio_AudioRecovery. _Recoveries_k__BackingField == iVar9,"E device = what we run (normal mode): nothing re-opened (normal play untouched)", in_x3);
					if (*ppWVar40 != null) {
						(*ppWVar40).mode = 3;
						Wardraft_Audio_AudioRecovery.TestCheckDevice();
						UnityEngine_AudioSettings.GetConfiguration(auStack_100);
						uVar4 = auStack_100._4_4_;
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar9 = iVar9 + 1;
						bVar6 = false;
						iVar8 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
						pWVar24 = pWVar38;
						if (iVar8 != iVar9) {
							pWVar24 = 0x0;
						}
						if ((0x1ff < (int)uVar4) && (iVar8 == iVar9)) {
							if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar9 = Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField;
							pWVar38 = pWVar24;
							if ((iVar9 * -0x55555555 + 0x2aaaaa80U >> 6 | iVar9 * -0x54000000) < 0x1555555) {
								if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar6 = Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField < 0x400;
							}
							else {
								bVar6 = false;
							}
						}
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						auStack_100._0_4_ = Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField;
						pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
						UStack_d8.speakerMode = 0x200;
						pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_d8);
						fStack_dc = (float)uVar4;
						pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_dc);
						pSVar19 = System_String.Format("E a call / voice app owns the device (IN_COMMUNICATION): requested {0} (>= {1}, < 1024, whole 192-frame bursts), running {2}",pIVar17,pIVar18,pIVar27);
						if (pWVar38 != null) {
							Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pIVar27);
							if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							this._recE2_5__14 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
							pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
							UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,3.5);
							this.__2__current = pUVar28;
							func_0x026009b8(&this.__2__current,pUVar28);
							iVar9 = 0xd;
							break;
						}
					}
				}
			}
			goto code_r0x028c16a4;
		case 0xd:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar6 = cRam0000000005e09eb4 == '\0';
			}
			else {
				bVar6 = false;
			}
			iVar9 = this._recE2_5__14;
			iVar8 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if (bVar6) {
				func_0x02600a0c(&Wardraft_Audio_AudioRecovery_TypeInfo);
				cRam0000000005e09eb4 = '\x01';
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100._0_4_ = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField - this._recE2_5__14;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("E the device's answer is accepted: no repeated re-opens while the mode lasts ({0} extra)",pIVar17);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9,pSVar19,in_x3);
			pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(__this_04,0.5,method_04);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar9 = 0xe;
			break;
		case 0xe:
			*piVar31 = -1;
			if (pWVar38 == null) goto code_r0x028c16a4;
			pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"E in call mode",in_x2);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar9 = 0xf;
			break;
		case 0xf:
			this.__1__state = -1;
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			this.__1__state = 0x10;
			return true;
		case 0x10:
			this.__1__state = -1;
			if (this._sim_5__13 != null) {
				this._sim_5__13.mode = 0;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery.TestCheckDevice();
				UnityEngine_AudioSettings.GetConfiguration(auStack_100);
				uVar4 = auStack_100._4_4_;
				iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
				UnityEngine_AudioSettings.GetConfiguration(auStack_100);
				auStack_100._0_4_ = auStack_100._4_4_;
				pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
				pSVar19 = System_String.Format("E call ended: back to the project buffer ({0})",pIVar17);
				if (pWVar38 != null) {
					Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,uVar4 == iVar9,pSVar19,in_x3);
					pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
					UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
					this.__2__current = pUVar28;
					func_0x026009b8(&this.__2__current,pUVar28);
					iVar9 = 0x11;
					break;
				}
			}
			goto code_r0x028c16a4;
		case 0x11:
			this.__1__state = -1;
			iVar9 = 48000;
			if (this._rate0_5__3 != 0xac44) {
				iVar9 = 0xac44;
			}
			if (this._sim_5__13 != null) {
				this._sim_5__13.rate = iVar9;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery.TestCheckDevice();
				iVar8 = UnityEngine_AudioSettings.get_outputSampleRate();
				auStack_100._0_4_ = iVar9;
				pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
				UStack_d8.speakerMode = UnityEngine_AudioSettings.get_outputSampleRate();
				pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_d8);
				pMVar30 = 0x0;
				pSVar19 = System_String.Format("E the device's native rate changed to {0}: output runs at it ({1} Hz; never the old rate)",pIVar17,pIVar18);
				if (pWVar38 != null) {
					Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9,pSVar19,pMVar30);
					pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Settle(__this_02,0.5,method_02);
					this.__2__current = pSVar23;
					func_0x026009b8(&this.__2__current,pSVar23);
					iVar9 = 0x12;
					break;
				}
			}
			goto code_r0x028c16a4;
		case 0x12:
			*piVar31 = -1;
			if (pWVar38 == null) goto code_r0x028c16a4;
			pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"E after the rate change",in_x2);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar9 = 0x13;
			break;
		case 0x13:
			this.__1__state = -1;
			if ((this._loop_5__11 == null) || (bVar6 = UnityEngine_AudioSource.get_isPlaying(this._loop_5__11), pWVar38 == null)) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"E loops still play after the rate change",in_x3);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x14;
			break;
		case 0x14:
			this.__1__state = -1;
			if (this._sim_5__13 != null) {
				this._sim_5__13.rate = this._rate0_5__3;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery.TestCheckDevice();
				iVar8 = UnityEngine_AudioSettings.get_outputSampleRate();
				iVar9 = this._rate0_5__3;
				auStack_100._0_4_ = iVar9;
				pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
				pSVar19 = System_String.Format("E back to {0} Hz",pIVar17);
				if (pWVar38 != null) {
					Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9,pSVar19,in_x3);
					pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
					UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
					this.__2__current = pUVar28;
					func_0x026009b8(&this.__2__current,pUVar28);
					iVar9 = 0x15;
					break;
				}
			}
			goto code_r0x028c16a4;
		case 0x15:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestEscalate();
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			uVar4 = auStack_100._4_4_;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar52 = (float)Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField;
			iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
			if (iVar9 < (int)uVar4) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
				if ((int)fVar52 < iVar9 * 2) goto code_r0x028be6f0;
				bVar6 = ((int)fVar52 * -0x55555555 + 0x2aaaaa80U >> 6 | (int)fVar52 * -0x54000000) < 0x1555555;
			}
			else {
		code_r0x028be6f0:
				bVar6 = false;
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100._0_4_ = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			UStack_d8.speakerMode = (int)fVar52;
			pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			fStack_dc = (float)uVar4;
			pIVar27 = func_0x02600b74(int_TypeInfo,&fStack_dc);
			pSVar19 = System_String.Format("E underrun watchdog step: buffer {0} -> requested {1}, running {2}",pIVar17,pIVar18,pIVar27);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pIVar27);
			Wardraft_Audio_AudioRecovery.TestResetEscalation();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x16;
			break;
		case 0x16:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestCheckDevice();
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			uVar4 = auStack_100._4_4_;
			iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,uVar4 == iVar9,"E watchdog step undone (test)",in_x3);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x17;
			break;
		case 0x17:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Audio_AudioRecovery_TypeInfo;
			this._recF_5__15 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if ((pWVar13._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar13 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			iVar9 = 0;
			iVar8 = pWVar13.static_fields._Coalesced_k__BackingField;
			while( true ) {
				iStack_9c = iVar9;
				if ((pWVar13._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (9 < iVar9) break;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
				pSVar19 = System_Int32.ToString((int)&iStack_9c);
				pSVar19 = System_String.Concat("self-test storm ",pSVar19);
				if (pWVar12 == null) goto code_r0x028c16a4;
				Wardraft_Audio_AudioRecovery.Recover(pWVar12,pSVar19);
				iVar9 = iStack_9c + 1;
				pWVar13 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField == this._recF_5__15 + 1) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = iVar8 + 9 <= Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField;
			}
			else {
				bVar6 = false;
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100._0_4_ = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField - this._recF_5__15;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_d8.speakerMode = Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField - iVar8;
			pIVar18 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			pMVar30 = 0x0;
			pSVar19 = System_String.Format("F 10 re-opens in one frame = 1 now + merged ({0} re-opens, {1} merged)",pIVar17,pIVar18);
			if (pWVar38 != null) {
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pMVar30);
				pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.5);
				this.__2__current = pUVar28;
				func_0x026009b8(&this.__2__current,pUVar28);
				iVar9 = 0x18;
				break;
			}
			goto code_r0x028c16a4;
		case 0x18:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar6 = cRam0000000005e09eb4 == '\0';
			}
			else {
				bVar6 = false;
			}
			iVar9 = this._recF_5__15;
			iVar8 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if (bVar6) {
				func_0x02600a0c(&Wardraft_Audio_AudioRecovery_TypeInfo);
				cRam0000000005e09eb4 = '\x01';
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100._0_4_ = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField - this._recF_5__15;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("F the merged request ran once afterwards ({0} total)",pIVar17);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9 + 2,pSVar19,in_x3);
			pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"F after the storm",pSVar19);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar9 = 0x19;
			break;
		case 0x19:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_Audio_AudioRecovery_TypeInfo;
			this._recG_5__16 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if ((pWVar13._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar13 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			pWVar12 = pWVar13.static_fields._Instance_k__BackingField;
			auStack_100 = (undefined1  [8])((ulong)auStack_100 & 0xffffffffffffff00);
			uVar29 = func_0x02600b74(bool_TypeInfo,auStack_100);
			if (pWVar12 == null) goto code_r0x028c16a4;
			FUN_054613e8(pWVar12,"OnApplicationFocus",uVar29,0);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.5);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x1a;
			break;
		case 0x1a:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
			auStack_100[0] = 1;
			uVar29 = func_0x02600b74(bool_TypeInfo,auStack_100);
			if (pWVar12 != null) {
				FUN_054613e8(pWVar12,"OnApplicationFocus",uVar29,0);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
				UStack_d8.speakerMode = CONCAT31(UStack_d8.speakerMode._1_3_,1);
				uVar29 = func_0x02600b74(bool_TypeInfo,&UStack_d8);
				if (pWVar12 != null) {
					FUN_054613e8(pWVar12,"OnApplicationPause",uVar29,0);
					pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
					UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.5);
					this.__2__current = pUVar28;
					func_0x026009b8(&this.__2__current,pUVar28);
					iVar9 = 0x1b;
					break;
				}
			}
			goto code_r0x028c16a4;
		case 0x1b:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
			auStack_100 = (undefined1  [8])((ulong)auStack_100 & 0xffffffffffffff00);
			uVar29 = func_0x02600b74(bool_TypeInfo,auStack_100);
			if (pWVar12 == null) goto code_r0x028c16a4;
			FUN_054613e8(pWVar12,"OnApplicationPause",uVar29,0);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,1.2);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x1c;
			break;
		case 0x1c:
			*piVar31 = -1;
			bVar6 = UnityEngine_AudioListener.get_pause();
			if (bVar6) {
				bVar6 = false;
			}
			else {
				fVar52 = UnityEngine_AudioListener.get_volume();
				bVar6 = 0.99 < fVar52;
			}
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"G focus lost / back + pause / resume: listener on, full volume",in_x3);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				bVar6 = cRam0000000005e09eb4 == '\0';
			}
			else {
				bVar6 = false;
			}
			iVar9 = this._recG_5__16;
			iVar8 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if (bVar6) {
				func_0x02600a0c(&Wardraft_Audio_AudioRecovery_TypeInfo);
				cRam0000000005e09eb4 = '\x01';
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100._0_4_ = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField - this._recG_5__16;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("G nothing changed on the device = no re-open ({0})",pIVar17);
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,iVar8 == iVar9,pSVar19,in_x3);
			pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"G after focus / pause",pSVar19);
			this.__2__current = pSVar23;
			func_0x026009b8(&this.__2__current,pSVar23);
			iVar9 = 0x1d;
			break;
		case 0x1d:
			*piVar31 = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_01 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
			ppUVar42 = &this._tempRec_5__17;
			*ppUVar42 = 0x0;
			func_0x026009b8(ppUVar42,0);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = UnityEngine_Object.op_Equality(x_01,null);
			if (bVar6) {
				__this_03 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
				pMVar30 = 0x0;
				UnityEngine_GameObject.ctor(__this_03,"AudioRobust Recorder");
				*ppUVar42 = __this_03;
				func_0x026009b8(ppUVar42,__this_03);
				if ((*ppUVar42 == null) || (pIVar17 = UnityEngine_GameObject.AddComponent<object>(*ppUVar42,  Method_UnityEngine_GameObject_AddComponent<Recorder>__), pIVar17 == null)) goto code_r0x028c16a4;
				*(undefined1 *)((long)&pIVar17[10].monitor + 7) = 0;
				if ((*ppUVar42 == null) || (x_01 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar42,  Method_UnityEngine_GameObject_AddComponent<VoiceRecovery>__), pWVar38 == null)) goto code_r0x028c16a4;
				Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,"H no Recorder in this environment: a temporary one is used (offline, no voice connection)",pMVar30);
			}
			if (x_01 != null) {
				pPVar43 =  UnityEngine_Component.GetComponent<object>(x_01,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this._recorder_5__18 = pPVar43;
				func_0x026009b8();
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._ep0_5__19 = Wardraft_Voice_VoiceRecovery.MicBusyEpisodes;
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar10 = this._sim_5__13;
				this._shown0_5__20 = Wardraft_Loading_NetNotice._Shown_k__BackingField;
				if (pWVar10 != null) {
					pWVar10.mode = 3;
					pWVar10.silenced = true;
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Audio_AudioRecovery.TestCheckDevice();
					pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
					UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.5);
					this.__2__current = pUVar28;
					func_0x026009b8(&this.__2__current,pUVar28);
					iVar9 = 0x1e;
					break;
				}
			}
			goto code_r0x028c16a4;
		case 0x1e:
			*piVar31 = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar32 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
			if (pWVar32._MicBusy_k__BackingField == false) {
				bVar6 = false;
			}
			else {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar32 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				}
				bVar6 = pWVar32.MicBusyEpisodes == this._ep0_5__19 + 1;
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			auStack_100[0] = Wardraft_Voice_VoiceRecovery._MicBusy_k__BackingField;
			pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("H another app holds the mic: voice knows (MicBusy {0})",pIVar17);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,in_x3);
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar6 = System_String.op_Equality(Wardraft_Loading_NetNotice._Last_k__BackingField, "MIC IN USE BY ANOTHER APP");
			if (bVar6) {
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
				}
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
				}
				bVar6 = this._shown0_5__20 < Wardraft_Loading_NetNotice._Shown_k__BackingField;
			}
			else {
				bVar6 = false;
			}
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Loading_NetNotice_TypeInfo);
			}
			if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar30 = 0x0;
			pSVar19 = System_String.Concat("H notice shown: '", Wardraft_Loading_NetNotice._Last_k__BackingField, "'");
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pMVar30);
			pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"H game sound while the mic is busy",this._normal_5__6,0,true,0.5,false,in_x6);
			this._g2_5__21 = pUVar48;
			func_0x026009b8();
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_MasterLimiter.ResetStats();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.8);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x1f;
			break;
		case 0x1f:
			this.__1__state = -1;
			if (this._hasOutput_5__4 != false) {
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar52 = Wardraft_Audio_MasterLimiter.PeakIn;
				func_0x02600a90();
				if (fVar52 <= 0.01) {
					bVar6 = false;
				}
				else {
					if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					fVar52 = Wardraft_Audio_MasterLimiter.PeakOut;
					func_0x02600a90();
					bVar6 = fVar52 <= 0.94416094;
				}
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar52 = Wardraft_Audio_MasterLimiter.PeakIn;
				func_0x02600a90();
				pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar20 = func_0x02600b6c();
				}
				pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar52,pWVar20);
				pMVar30 = 0x0;
				pSVar19 = System_String.Concat("H game audio unaffected while the mic is busy (peak ",pSVar19,")");
				if (pWVar38 == null) goto code_r0x028c16a4;
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pMVar30);
				method = extraout_x1_03;
			}
			pUVar48 = this._g2_5__21;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_04;
			}
			Wardraft_Dev_AudioRobustSelfTest.Kill(pUVar48,method);
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = this._sim_5__13;
			this._rs0_5__22 = Wardraft_Voice_VoiceRecovery.Restarts;
			if (pWVar10 == null) goto code_r0x028c16a4;
			pWVar10.mode = 0;
			pWVar10.silenced = false;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestCheckDevice();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,4.5);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x20;
			break;
		case 0x20:
			*piVar31 = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar32 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
			if (pWVar32._MicBusy_k__BackingField == false) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar32 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				}
				bVar6 = this._rs0_5__22 < pWVar32.Restarts;
			}
			else {
				bVar6 = false;
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UStack_d8.speakerMode = Wardraft_Voice_VoiceRecovery.Restarts - this._rs0_5__22;
			pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			pSVar19 = System_String.Format("H mic free again: voice back, mic restarted ({0})",pIVar17);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,in_x3);
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			uVar4 = auStack_100._4_4_;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			auStack_100._0_4_ = auStack_100._4_4_;
			pIVar17 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("H call over: buffer back to {0}",pIVar17);
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,uVar4 == iVar9,pSVar19,in_x3);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,1.6);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x21;
			break;
		case 0x21:
			*piVar31 = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar32 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
			this._ri0_5__23 = pWVar32.Restarts;
			this._sm0_5__24 = pWVar32.StormMerged;
			fVar52 = UnityEngine_Time.get_realtimeSinceStartup();
			this._t0_5__25 = fVar52;
			this._i_5__33 = 0;
			goto code_r0x028bcfc8;
		case 0x22:
			this.__1__state = -1;
			iVar9 = this._i_5__33 + 1;
			this._i_5__33 = iVar9;
			if (0x13 < iVar9) {
				fVar52 = UnityEngine_Time.get_realtimeSinceStartup();
				this._span_5__26 = fVar52 - this._t0_5__25;
				pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,1.8);
				this.__2__current = pUVar28;
				func_0x026009b8(&this.__2__current,pUVar28);
				iVar9 = 0x23;
				break;
			}
		code_r0x028bcfc8:
			pSVar19 = System_Int32.ToString((int)this + 0x108);
			pSVar19 = System_String.Concat("self-test storm ",pSVar19);
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo);
			}
			Wardraft_Voice_VoiceRecovery.TestRestart(pSVar19);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.5);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x22;
			break;
		case 0x23:
			*piVar31 = -1;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar52 = this._span_5__26;
			iVar9 = Wardraft_Voice_VoiceRecovery.Restarts;
			iVar8 = this._ri0_5__23;
			fVar53 = (float)(iVar9 - iVar8);
			fVar52 = (fVar52 + 1.5 + 0.3) / 1.5;
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar54 = -1.4013e-45;
			if ((float)(int)fVar52 != INFINITY) {
				fVar54 = (float)((int)fVar52 + 1);
			}
			if ((int)fVar54 < (int)fVar53) {
				bVar6 = false;
			}
			else {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = this._sm0_5__24 < Wardraft_Voice_VoiceRecovery.StormMerged;
			}
			pSVar14 = func_0x02600adc(object___TypeInfo,4);
			auStack_100._0_4_ = this._span_5__26;
			pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
			if (pSVar14 != null) {
				if ((pIVar17 == null) || (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 != 0)) {
					if ((int)pSVar14.Length != 0) {
						pSVar14[0] = pIVar17;
						func_0x026009b8(pSVar14.m_Items,pIVar17);
						UStack_d8.speakerMode = (int)fVar53;
						pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_d8);
						if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
						if (1 < (uint)pSVar14.Length) {
							pSVar14[1] = pIVar17;
							func_0x026009b8(pSVar14.m_Items + 1,pIVar17);
							fStack_dc = fVar54;
							pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_dc);
							if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
							if (2 < (uint)pSVar14.Length) {
								pSVar14[2] = pIVar17;
								func_0x026009b8(pSVar14.m_Items + 2,pIVar17);
								if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iStack_e0 = Wardraft_Voice_VoiceRecovery.StormMerged - this._sm0_5__24;
								pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e0);
								if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
								if (3 < (uint)pSVar14.Length) {
									pSVar14[3] = pIVar17;
									func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
									pSVar19 = System_String.Format("I 20 mic restarts in {0:F1} s -> {1} re-opens (<= {2}), {3} merged",pSVar14);
									if (pWVar38 != null) {
										Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,in_x3);
										pPVar43 = this._recorder_5__18;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Inequality(pPVar43,null);
										if (bVar6) {
											pPVar43 = this._recorder_5__18;
											if (pPVar43 == null) goto code_r0x028c16a4;
											cVar51 = pPVar43.recordingEnabled;
										}
										else {
											pPVar43 = this._recorder_5__18;
											cVar51 = '\0';
										}
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										bVar6 = UnityEngine_Object.op_Inequality(pPVar43,null);
										pSVar19 = "I the recorder is recording again after the storm (RecordingEnabled {0}, transmit {1})";
										if (bVar6) {
											if (this._recorder_5__18 == null) goto code_r0x028c16a4;
											bVar6 = this._recorder_5__18.recordingEnabled != false;
										}
										else {
											bVar6 = false;
										}
										auStack_100[0] = bVar6;
										pIVar17 = func_0x02600b74(bool_TypeInfo,auStack_100);
										pPVar43 = this._recorder_5__18;
										if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Object_TypeInfo);
										}
										bVar6 = UnityEngine_Object.op_Inequality(pPVar43,null);
										if (bVar6) {
											if (this._recorder_5__18 == null) goto code_r0x028c16a4;
											bVar6 = this._recorder_5__18.transmitEnabled != false;
										}
										else {
											bVar6 = false;
										}
										auStack_100[0] = bVar6;
										pIVar18 = func_0x02600b74(bool_TypeInfo,auStack_100);
										pMVar30 = 0x0;
										pSVar19 = System_String.Format(pSVar19,pIVar17,pIVar18);
										Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,cVar51 != '\0',pSVar19,pMVar30);
										pSVar23 = Wardraft_Dev_AudioRobustSelfTest.Continuity(pWVar38,"I after the mic storm (game audio)",pSVar19);
										this.__2__current = pSVar23;
										func_0x026009b8(&this.__2__current,pSVar23);
										iVar9 = 0x24;
										break;
									}
									goto code_r0x028c16a4;
								}
							}
						}
					}
					goto code_r0x028c16a8;
				}
				goto code_r0x028c16ac;
			}
			goto code_r0x028c16a4;
		case 0x24:
			this.__1__state = -1;
			pUVar16 = Wardraft_CargoPlane_HoloSfx.get_Tick();
			ppUVar49 = &this._holoOld_5__27;
			*ppUVar49 = pUVar16;
			func_0x026009b8(ppUVar49,pUVar16);
			pUVar16 = Wardraft_Player_RemoteMovementSound.Clip();
			ppUVar41 = &this._whooshOld_5__28;
			*ppUVar41 = pUVar16;
			func_0x026009b8(ppUVar41,pUVar16);
			bVar6 = Wardraft_Audio_RuntimeClip.Alive(*ppUVar49);
			if (bVar6) {
				bVar6 = Wardraft_Audio_RuntimeClip.Alive(*ppUVar41);
			}
			else {
				bVar6 = false;
			}
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"J synthesised clips (HoloSfx, movement whoosh) built",in_x3);
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x25;
			break;
		case 0x25:
			this.__1__state = -1;
			this._rb0_5__29 = Wardraft_Audio_RuntimeClip.Rebuilds;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
			if (pWVar12 == null) goto code_r0x028c16a4;
			Wardraft_Audio_AudioRecovery.Recover(pWVar12,"self-test: synthesised clips");
			this.__2__current = 0x0;
			func_0x026009b8(&this.__2__current,0);
			iVar9 = 0x26;
			break;
		case 0x26:
			this.__1__state = -1;
			pSVar14 = func_0x02600adc(object___TypeInfo,4);
			bVar6 = Wardraft_Audio_RuntimeClip.Alive(this._holoOld_5__27);
			fStack_dc = (float)CONCAT31(fStack_dc._1_3_,bVar6);
			pIVar17 = func_0x02600b74(bool_TypeInfo,&fStack_dc);
			if (pSVar14 != null) {
				if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
				if ((int)pSVar14.Length == 0) goto code_r0x028c16a8;
				pSVar14[0] = pIVar17;
				func_0x026009b8(pSVar14.m_Items,pIVar17);
				if (this._holoOld_5__27 == null) goto code_r0x028c16a4;
				fVar52 = UnityEngine_AudioClip.get_length(this._holoOld_5__27);
				auStack_100._0_4_ = fVar52;
				pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
				if ((pIVar17 == null) || (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 != 0)) {
					if (1 < (uint)pSVar14.Length) {
						pSVar14[1] = pIVar17;
						func_0x026009b8(pSVar14.m_Items + 1,pIVar17);
						bVar6 = Wardraft_Audio_RuntimeClip.Alive(this._whooshOld_5__28);
						iStack_e0 = CONCAT31(iStack_e0._1_3_,bVar6);
						pIVar17 = func_0x02600b74(bool_TypeInfo,&iStack_e0);
						if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
						if (2 < (uint)pSVar14.Length) {
							pSVar14[2] = pIVar17;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar17);
							if (this._whooshOld_5__28 == null) goto code_r0x028c16a4;
							UStack_d8.speakerMode = (int)UnityEngine_AudioClip.get_length(this._whooshOld_5__28);
							pIVar17 = func_0x02600b74(float_TypeInfo,&UStack_d8);
							if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
							if ((uint)pSVar14.Length < 4) goto code_r0x028c16a8;
							pSVar14[3] = pIVar17;
							func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
							pMVar30 = 0x0;
							pSVar19 = System_String.Format("J after the re-open: old HoloTick alive {0} (len {1:F3}), old whoosh alive {2} (len {3:F3})",pSVar14);
							if (pWVar38 != null) {
								Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,pSVar19,pMVar30);
								pUVar16 = Wardraft_CargoPlane_HoloSfx.get_Tick();
								c = Wardraft_Player_RemoteMovementSound.Clip();
								c_00 = Wardraft_CargoPlane_HoloSfx.get_PowerUp();
								bVar6 = Wardraft_Audio_RuntimeClip.Alive(c_00);
								bVar7 = Wardraft_Audio_RuntimeClip.Alive(pUVar16);
								if (bVar7) {
									bVar7 = Wardraft_Audio_RuntimeClip.Alive(c);
								}
								else {
									bVar7 = false;
								}
								pSVar14 = func_0x02600adc(object___TypeInfo,4);
								if (pUVar16 != null) {
									fVar52 = UnityEngine_AudioClip.get_length(pUVar16);
									auStack_100._0_4_ = fVar52;
									pIVar17 = func_0x02600b74(float_TypeInfo,auStack_100);
									if (pSVar14 != null) {
										if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
										if ((int)pSVar14.Length != 0) {
											pSVar14[0] = pIVar17;
											func_0x026009b8(pSVar14.m_Items,pIVar17);
											iStack_e0 = CONCAT31(iStack_e0._1_3_,bVar6);
											pIVar17 = func_0x02600b74(bool_TypeInfo,&iStack_e0);
											if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1).element_class), lVar15 == 0)) goto code_r0x028c16ac;
											if (1 < (uint)pSVar14.Length) {
												pSVar14[1] = pIVar17;
												func_0x026009b8(pSVar14.m_Items + 1,pIVar17);
												if (c == null) goto code_r0x028c16a4;
												UStack_d8.speakerMode = (int)UnityEngine_AudioClip.get_length(c);
												pIVar17 = func_0x02600b74(float_TypeInfo,&UStack_d8);
												if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x028c16ac;
												if (2 < (uint)pSVar14.Length) {
													pSVar14[2] = pIVar17;
													func_0x026009b8(pSVar14.m_Items + 2,pIVar17);
													fStack_dc = (float)(Wardraft_Audio_RuntimeClip. Rebuilds - this._rb0_5__29);
													pIVar17 = func_0x02600b74(int_TypeInfo,&fStack_dc);
													if ((pIVar17 != null) && (lVar15 = func_0x02600b70(pIVar17,(((pSVar14.obj).klass)._1). element_class), lVar15 == 0)) goto code_r0x028c16ac;
													if (3 < (uint)pSVar14.Length) {
														pSVar14[3] = pIVar17;
														func_0x026009b8(pSVar14.m_Items + 3,pIVar17);
														pSVar19 = System_String.Format("J after the re-open every synthesised clip is usable again (tick {0:F3} s, power-up {1}, whoosh {2:F2} s; rebuilt {3})",pSVar14);
														Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,(bool)(bVar7 & bVar6),pSVar19,in_x3);
														pUVar48 = Wardraft_Dev_AudioRobustSelfTest.Src(pWVar38,"J holo tick + whoosh",c,1,true,0.6,false, in_x6);
														ppUVar39 = &this._jsrc_5__30;
														*ppUVar39 = pUVar48;
														func_0x026009b8(ppUVar39,pUVar48);
														if (*ppUVar39 != null) {
															UnityEngine_AudioSource.PlayOneShot(*ppUVar39,pUVar16,1.0);
															if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
																func_0x02600b6c();
															}
															Wardraft_Audio_MasterLimiter.ResetStats();
															pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
															UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.6);
															this.__2__current = pUVar28;
															func_0x026009b8(&this.__2__current,pUVar28);
															iVar9 = 0x27;
															break;
														}
														goto code_r0x028c16a4;
													}
												}
											}
										}
										goto code_r0x028c16a8;
									}
								}
							}
							goto code_r0x028c16a4;
						}
					}
					goto code_r0x028c16a8;
				}
				goto code_r0x028c16ac;
			}
			goto code_r0x028c16a4;
		case 0x27:
			this.__1__state = -1;
			if (this._hasOutput_5__4 != false) {
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				fVar53 = Wardraft_Audio_MasterLimiter.PeakIn;
				func_0x02600a90();
				fVar52 = Wardraft_Audio_MasterLimiter.PeakIn;
				func_0x02600a90();
				pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar20 = func_0x02600b6c();
				}
				pSVar19 = Wardraft_Dev_AudioRobustSelfTest.Db(fVar52,pWVar20);
				pMVar30 = 0x0;
				pSVar19 = System_String.Concat("J the rebuilt clips are heard (peak ",pSVar19,")");
				if (pWVar38 == null) goto code_r0x028c16a4;
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,0.01 < fVar53,pSVar19,pMVar30);
				method = extraout_x1_01;
			}
			pUVar48 = this._jsrc_5__30;
			if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_02;
			}
			Wardraft_Dev_AudioRobustSelfTest.Kill(pUVar48,method);
			x_00 = Wardraft_Audio_LobbyMusic._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar30 = 0x0;
			bVar6 = UnityEngine_Object.op_Inequality(x_00,null);
			if (!bVar6) {
				if (pWVar38 == null) goto code_r0x028c16a4;
				Wardraft_Dev_AudioRobustSelfTest.Note(pWVar38,"K no LobbyMusic in this environment",pMVar30);
				goto code_r0x028c08f4;
			}
			auStack_100 = (undefined1  [8])((ulong)auStack_100 & 0xffffffffffff0000);
			System_Nullable<bool>.ctor(auStack_100,true, Method_System_Nullable<bool>__ctor__);
			auVar5 = auStack_100;
			pWVar34 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
			(pWVar34.TestWant).hasValue = (bool)auStack_100[0];
			(pWVar34.TestWant).value = (bool)auStack_100[1];
			auStack_100 = auVar5;
			fVar52 = UnityEngine_Time.get_realtimeSinceStartup();
			this._w0_5__32 = fVar52;
			goto code_r0x028bed2c;
		case 0x28:
			*piVar31 = -1;
		code_r0x028bed2c:
			bVar6 = Wardraft_Audio_LobbyMusic.get_Playing();
			if ((bVar6) || (fVar52 = UnityEngine_Time.get_realtimeSinceStartup(), 5.0 <= fVar52 - this._w0_5__32)) {
				bVar6 = Wardraft_Audio_LobbyMusic.get_Playing();
				this._before_5__34 = bVar6;
				this._i_5__33 = Wardraft_Audio_LobbyMusic.Restarts;
				pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
				this.__2__current = pUVar28;
				func_0x026009b8(&this.__2__current,pUVar28);
				iVar9 = 0x29;
			}
			else {
				this.__2__current = 0x0;
				func_0x026009b8(&this.__2__current,0);
				iVar9 = 0x28;
			}
			break;
		case 0x29:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
			if (pWVar12 == null) goto code_r0x028c16a4;
			Wardraft_Audio_AudioRecovery.Recover(pWVar12,"self-test: music after a re-open");
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,0.5);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x2a;
			break;
		case 0x2a:
			this.__1__state = -1;
			if (this._before_5__34 == false) {
				bVar6 = true;
				uVar2 = 0;
			}
			else {
				bVar6 = Wardraft_Audio_LobbyMusic.get_Playing();
				uVar2 = this._before_5__34;
			}
			UStack_d8.speakerMode = CONCAT31(UStack_d8.speakerMode._1_3_,uVar2);
			pIVar17 = func_0x02600b74(bool_TypeInfo,&UStack_d8);
			bVar7 = Wardraft_Audio_LobbyMusic.get_Playing();
			fStack_dc = (float)CONCAT31(fStack_dc._1_3_,bVar7);
			pIVar18 = func_0x02600b74(bool_TypeInfo,&fStack_dc);
			auStack_100._0_4_ = Wardraft_Audio_LobbyMusic.Restarts - this._i_5__33;
			pIVar27 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("K lobby music plays again after an output re-open (before {0}, now {1}, restarts {2})",pIVar17,pIVar18,pIVar27);
			if (pWVar38 == null) goto code_r0x028c16a4;
			Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pIVar27);
			pWVar34 = Wardraft_Audio_LobbyMusic_TypeInfo.static_fields;
			(pWVar34.TestWant).hasValue = false;
			(pWVar34.TestWant).value = false;
		code_r0x028c08f4:
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x2b;
			break;
		case 0x2b:
			*piVar31 = -1;
			pWVar10 =  func_0x02600c80(Wardraft_Audio_AudioDevice_Sim_TypeInfo);
			Wardraft_Audio_AudioDevice_Sim.ctor(pWVar10);
			if (pWVar10 == null) goto code_r0x028c16a4;
			pWVar10.rate = this._rate0_5__3;
			pWVar10.burst = 0xc0;
			pWVar10.mode = 3;
			ppWVar40 = &this._sim_5__13;
			*ppWVar40 = pWVar10;
			func_0x026009b8(ppWVar40,pWVar10);
			Wardraft_Audio_AudioDevice.Simulated = *ppWVar40;
			func_0x026009b8(Wardraft_Audio_AudioDevice_TypeInfo.static_fields);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestCheckDevice();
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x2c;
			break;
		case 0x2c:
			*piVar31 = -1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestEscalate();
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			this._escCall_5__31 = Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
			pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
			UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
			this.__2__current = pUVar28;
			func_0x026009b8(&this.__2__current,pUVar28);
			iVar9 = 0x2d;
			break;
		case 0x2d:
			this.__1__state = -1;
			if (this._sim_5__13 == null) goto code_r0x028c16a4;
			this._sim_5__13.mode = 0;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery.TestCheckDevice();
			if (this._escCall_5__31 < 1) {
		code_r0x028beb1c:
				bVar6 = false;
			}
			else {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Audio_AudioRecovery._Escalation_k__BackingField != 0) goto code_r0x028beb1c;
				UnityEngine_AudioSettings.GetConfiguration(auStack_100);
				uVar4 = auStack_100._4_4_;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar9 = Wardraft_Audio_AudioRecovery.get_ProjectBuffer();
				bVar6 = uVar4 == iVar9;
			}
			UStack_d8.speakerMode = this._escCall_5__31;
			pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo);
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fStack_dc = (float)Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField;
			pIVar18 = func_0x02600b74(int_TypeInfo,&fStack_dc);
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			auStack_100._0_4_ = auStack_100._4_4_;
			pIVar27 = func_0x02600b74(int_TypeInfo,auStack_100);
			pSVar19 = System_String.Format("K a buffer step made during a call is undone when the call ends (step {0} -> {1}, buffer {2})",pIVar17,pIVar18,pIVar27);
			if (pWVar38 != null) {
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pIVar27);
				Wardraft_Audio_AudioDevice.Simulated = 0x0;
				func_0x026009b8(Wardraft_Audio_AudioDevice_TypeInfo.static_fields,0);
				Wardraft_Audio_AudioRecovery.TestResetEscalation();
				pUVar47 = this._tempRec_5__17;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar6 = UnityEngine_Object.op_Inequality(pUVar47,null);
				pMVar30 = extraout_x1_08;
				if (bVar6) {
					pUVar47 = this._tempRec_5__17;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Object.Destroy(pUVar47);
					pMVar30 = extraout_x1_09;
				}
				pUVar48 = this._loop_5__11;
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar30 = extraout_x1_10;
				}
				Wardraft_Dev_AudioRobustSelfTest.Kill(pUVar48,pMVar30);
				Wardraft_Dev_AudioRobustSelfTest.Kill(this._vloop_5__12,method_06);
				if (pWVar38.made != null) {
					System_Collections_Generic_List<object>.GetEnumerator(auStack_100, pWVar38.made,  Method_System_Collections_Generic_List<GameObject>_GetEnumerator__);
					SStack_c0._version = iStack_f4;
					SStack_c0._index = iStack_f8;
					SStack_c0._current = CONCAT44(uStack_ec,iStack_f0);
					SStack_c0._list = auStack_100;
					while (bVar6 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_MoveNext__), pIVar17 = SStack_c0._current, bVar6) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar6 = UnityEngine_Object.op_Inequality(pIVar17,null);
						if (bVar6) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Object.Destroy(pIVar17);
						}
					}
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<GameObject>_Dispose__);
					pSVar36 = pWVar38.made;
					if (pSVar36 != null) {
						iVar9 = pSVar36._size;
						pSVar36._size = 0;
						pSVar36._version = pSVar36._version + 1;
						if (0 < iVar9) {
							System_Array.Clear(pSVar36._items,0,iVar9);
						}
						pUVar28 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
						UnityEngine_WaitForSecondsRealtime.ctor(pUVar28,2.1);
						this.__2__current = pUVar28;
						func_0x026009b8(&this.__2__current,pUVar28);
						iVar9 = 0x2e;
						break;
					}
				}
			}
			goto code_r0x028c16a4;
		case 0x2e:
			this.__1__state = -1;
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			uVar4 = auStack_100._0_4_;
			iVar9 = (this._cfg0_5__2).dspBufferSize;
			if (auStack_100._4_4_ == iVar9) {
				iVar9 = UnityEngine_AudioSettings.get_outputSampleRate();
				iVar8 = this._rate0_5__3;
				if (iVar9 != iVar8) {
					iVar9 = (this._cfg0_5__2).dspBufferSize;
					goto code_r0x028bf908;
				}
			}
			else {
				iVar8 = this._rate0_5__3;
		code_r0x028bf908:
				UStack_118.speakerMode = uVar4;
				UStack_118.dspBufferSize = iVar9;
				UStack_118.sampleRate = iVar8;
				UnityEngine_AudioSettings.Reset(&UStack_118);
			}
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			if (auStack_100._4_4_ == (this._cfg0_5__2).dspBufferSize) {
				iVar9 = UnityEngine_AudioSettings.get_outputSampleRate();
				bVar6 = iVar9 == this._rate0_5__3;
			}
			else {
				bVar6 = false;
			}
			UStack_d8.speakerMode = UnityEngine_AudioSettings.get_outputSampleRate();
			pIVar17 = func_0x02600b74(int_TypeInfo,&UStack_d8);
			UnityEngine_AudioSettings.GetConfiguration(auStack_100);
			auStack_100._0_4_ = auStack_100._4_4_;
			pIVar18 = func_0x02600b74(int_TypeInfo,auStack_100);
			pMVar30 = 0x0;
			pSVar19 = System_String.Format("restored: rate {0} Hz, buffer {1}",pIVar17,pIVar18);
			if (pWVar38 != null) {
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,pSVar19,pMVar30);
				pSVar37 = this._mix0_5__5;
				pWVar20 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo;
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					pWVar20 = func_0x02600b6c();
				}
				pSVar21 = Wardraft_Dev_AudioRobustSelfTest.MixLevels(pWVar20);
				bVar6 = Wardraft_Dev_AudioRobustSelfTest.Same(pSVar37,pSVar21,pSVar19);
				Wardraft_Dev_AudioRobustSelfTest.Check(pWVar38,bVar6,"mixer levels identical at the end",pMVar30);
				if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				func_0x02600a90();
				Wardraft_Audio_MasterLimiter.Enabled = true;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar33 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
				pWVar33.TestIgnoreFocus = false;
				pWVar33.TestNoMinuteCap = false;
				iVar9 = pWVar38.fails;
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AudioRobustSelfTest._Failures_k__BackingField = iVar9;
				pSVar44 = pWVar38.r;
				pSVar19 = "ALL PASSED";
				if (pWVar38.fails != 0) {
					pSVar19 = System_Int32.ToString((int)&pWVar38.fails);
					pSVar19 = System_String.Concat(pSVar19," FAILED");
				}
				if (pSVar44 != null) {
					System_Text_StringBuilder.AppendLine(pSVar44,pSVar19);
					pSVar44 = pWVar38.r;
					if (pSVar44 != null) {
						pSVar19 =  (*(pSVar44.klass.vtable)._3_ToString.methodPtr) (pSVar44,(pSVar44.klass.vtable)._3_ToString.method);
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo);
						}
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField = pSVar19;
						func_0x026009b8(Wardraft_Dev_AudioRobustSelfTest_TypeInfo.static_fields,pSVar19);
						System_IO_Directory.CreateDirectory("Logs");
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_IO_File.WriteAllText("Logs/audio_robust.txt", Wardraft_Dev_AudioRobustSelfTest. _LastReport_k__BackingField);
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar19 = Wardraft_Dev_AudioRobustSelfTest. _LastReport_k__BackingField;
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar19);
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Dev_AudioRobustSelfTest._Running_k__BackingField = false;
						return false;
					}
				}
			}
		code_r0x028c16a4:
			ThrowNullReferenceException();
		}
		this.__1__state = iVar9;
		return true;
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_AudioRobustSelfTest_<Test>d__19_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class AudioRobustSelfTest : MonoBehaviour // TypeDefIndex: 774
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28
	private readonly List<GameObject> made; // 0x30
	private static readonly string[] MixParams; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_AudioRobustSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioRobustSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AudioRobustSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_AudioRobustSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_AudioRobustSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		ulong *puVar1;
		System_String_o **ppSVar2;
		char cVar3;
		bool bVar4;
		System_String_o *pSVar5;
		Wardraft_Dev_AudioRobustSelfTest_StaticFields *pWVar6;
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
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField = pSVar5;
				pWVar6 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo.static_fields;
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

	private void Note(string what)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o *pSVar4;
		Wardraft_Dev_AudioRobustSelfTest_StaticFields *pWVar5;
		System_Text_StringBuilder_o *pSVar6;

		pSVar6 = this.r;
		pSVar4 = System_String.Concat("        ",what);
		if (pSVar6 != null) {
			System_Text_StringBuilder.AppendLine(pSVar6,pSVar4);
			pSVar6 = this.r;
			if (pSVar6 != null) {
				pSVar4 =  (*(pSVar6.klass.vtable)._3_ToString.methodPtr) (pSVar6,(pSVar6.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField = pSVar4;
				pWVar5 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo.static_fields;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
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

		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_AudioRobustSelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_AudioRobustSelfTest.Test(this,method);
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

	[IteratorStateMachine(typeof(AudioRobustSelfTest.<Test>d__19))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioRobustSelfTest_<Test>d__19_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	[IteratorStateMachine(typeof(AudioRobustSelfTest.<Settle>d__20))]
	private IEnumerator Settle(float s)
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioRobustSelfTest_<Settle>d__20_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(float *)&__this_00[1].monitor = s;
		return __this_00;
	}

	[IteratorStateMachine(typeof(AudioRobustSelfTest.<Continuity>d__21))]
	private IEnumerator Continuity(string what)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(Wardraft_Dev_AudioRobustSelfTest_<Continuity>d__21_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		*(System_String_o **)&__this_00[1].field_0x10 = what;
		func_0x026009b8(&__this_00[1].field_0x10,what);
		return __this_00;
	}

	private AudioClip Tone(string name, float hz, float amp, bool decay)
	{
		int Seed;
		System_Single_array *data;
		System_Random_o *__this_00;
		System_String_o *name_00;
		UnityEngine_AudioClip_o *__this_01;
		ulong uVar1;
		float fVar2;
		double dVar3;
		float fVar4;
		float fVar5;
		float fVar6;

		data = func_0x02600adc(float___TypeInfo,48000);
		if (name != null) {
			Seed = (*(name.klass.vtable)._2_GetHashCode.methodPtr) (name,(name.klass.vtable)._2_GetHashCode.method);
			__this_00 = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(__this_00,Seed);
			uVar1 = 0;
			do {
				fVar6 = 0.0;
				fVar4 = 1.0;
				fVar5 = (float)(int)uVar1 / 48000.0;
				fVar2 = 1.0;
				if (decay) {
					if (__this_00 == null) goto LAB_028bb018;
					fVar2 = (float)FUN_05699b10(fVar5 * 4.0,0x3f800000);
					fVar2 = (float)func_0x05699b80(fVar2 * -6.0);
					dVar3 = (double)(*(__this_00.klass.vtable)._8_NextDouble.methodPtr) (__this_00,(__this_00.klass.vtable)._8_NextDouble.method);
					fVar4 = 0.5;
					fVar6 = (float)(dVar3 + dVar3 + -1.0) * 0.5;
				}
				fVar5 = (float)func_0x05699af0(hz * 6.2831855 * fVar5);
				fVar2 = fVar2 * (fVar5 * fVar4 + fVar6) * amp;
				if (fVar2 < -1.0) {
					fVar2 = -1.0;
				}
				if (data == null) goto LAB_028bb018;
				data[uVar1] = fVar2;
				uVar1 = uVar1 + 1;
			} while (uVar1 != 48000);
			name_00 = System_String.Concat("AudioRobust_",name);
			__this_01 = UnityEngine_AudioClip.Create(name_00,48000,1,48000,false);
			if (__this_01 != null) {
				UnityEngine_AudioClip.SetData(__this_01,data,0);
				return __this_01;
			}
		}
		LAB_028bb018:
		ThrowNullReferenceException();
	}

	private AudioClip VoiceHot()
	{
		ulonglong uVar1;
		System_Single_array *data;
		UnityEngine_AudioClip_o *__this_00;
		ulong uVar2;
		float fVar3;

		data = func_0x02600adc(float___TypeInfo,24000);
		if (data != null) {
			uVar1 = data.Length;
			uVar2 = 0;
			do {
				fVar3 = (float)func_0x05699af0(((float)(int)uVar2 / 24000.0) * 1884.9557);
				fVar3 = fVar3 * 1.6;
				if ((uint)((int)uVar2 + (int)((uVar2 & 0xffffffff) / 0x12c0) * -0x12c0) < 3) {
					fVar3 = NAN;
				}
				data[uVar2] = fVar3;
				uVar2 = uVar2 + 1;
			} while (uVar2 != 24000);
			__this_00 = UnityEngine_AudioClip.Create("AudioRobust_voicehot",24000,1,24000,false);
			if (__this_00 != null) {
				UnityEngine_AudioClip.SetData(__this_00,data,0);
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private AudioSource Src(string name, AudioClip clip, AudioChannel channel, bool loop, float vol, bool voice = False)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_String_o *name_00;
		UnityEngine_GameObject_o *__this_00;
		Wardraft_Audio_MasterLimiter_o *x;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *pUVar4;
		System_Collections_Generic_List_GameObject__o *__this_02;
		UnityEngine_AudioSource_o *__this_03;
		UnityEngine_Vector3_StaticFields *pUVar5;
		UnityEngine_GameObject_array *pUVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;

		name_00 = System_String.Concat("AudioRobust ",name);
		__this_00 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name_00);
		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_MasterLimiter.Ensure();
		if (__this_00 == null) goto LAB_028bb4bc;
		__this_01 = UnityEngine_GameObject.get_transform(__this_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if ((x == null) || (pUVar4 = UnityEngine_Component.get_transform(x), pUVar4 == null)) goto LAB_028bb4bc;
			UVar10 = UnityEngine_Transform.get_position(pUVar4);
			pUVar4 = UnityEngine_Component.get_transform(x);
			if (pUVar4 == null) goto LAB_028bb4bc;
			UVar11 = UnityEngine_Transform.get_forward(pUVar4);
			fVar7 = UVar10.x + UVar11.x * 0.5;
			fVar8 = UVar10.y + UVar11.y * 0.5;
			fVar9 = UVar10.z + UVar11.z * 0.5;
		}
		else {
			pUVar5 = UnityEngine_Vector3_TypeInfo.static_fields;
			fVar7 = (pUVar5.zeroVector).x;
			fVar8 = (pUVar5.zeroVector).y;
			fVar9 = (pUVar5.zeroVector).z;
		}
		if (__this_01 != null) {
			UVar10.y = fVar8;
			UVar10.x = fVar7;
			UVar10.z = fVar9;
			UnityEngine_Transform.set_position(__this_01,UVar10);
			pMVar2 = Method_System_Collections_Generic_List<GameObject>_Add__;
			__this_02 = this.made;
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
						System_Collections_Generic_List<object>.AddWithResize(__this_02, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					__this_03 =  UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
					if (__this_03 != null) {
						UnityEngine_AudioSource.set_playOnAwake(__this_03,false);
						if (voice) {
							UnityEngine_GameObject.AddComponent<object>(__this_00,  Method_UnityEngine_GameObject_AddComponent<VoiceSpeakerSetup>__);
						}
						if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioMix.Route(__this_03,channel);
						UnityEngine_AudioSource.set_spatialBlend(__this_03,0.0);
						UnityEngine_AudioSource.set_clip(__this_03,clip);
						UnityEngine_AudioSource.set_loop(__this_03,loop);
						UnityEngine_AudioSource.set_volume(__this_03,vol);
						UnityEngine_AudioSource.Play(__this_03);
						return __this_03;
					}
				}
			}
		}
		LAB_028bb4bc:
		ThrowNullReferenceException();
	}

	private static AudioClip AssetLoopClip()
	{
		return 0x0;
	}

	private static void Kill(AudioSource s)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(s,null);
		if (bVar1) {
			if (s != null) {
				UnityEngine_AudioSource.Stop(s);
				pUVar2 = UnityEngine_Component.get_gameObject(s);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (pcRam0000000005e1af70 == (code *)0x0) {
					pcRam0000000005e1af70 = (code *)func_0x026009d0(&UNK_0117b31e /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
				}
				(*pcRam0000000005e1af70)(0,pUVar2);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private static float[] MixLevels()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_Single_array *pSVar2;
		System_String_array *pSVar3;
		ulong uVar4;
		float fVar5;
		float fStack_44;

		fStack_44 = 0.0;
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_AudioMix.get_Mixer();
		if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_AudioRobustSelfTest_TypeInfo);
		}
		pSVar3 = Wardraft_Dev_AudioRobustSelfTest.MixParams;
		if ((pSVar3 != null) && (pSVar2 = func_0x02600adc(float_.TypeInfo,(int)pSVar3.Length), pSVar2 != null)) {
			if (0 < (int)pSVar2.Length) {
				uVar4 = 0;
				do {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar1) {
						if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Dev_AudioRobustSelfTest.MixParams;
						if (pSVar3 == null) goto LAB_028bb728;
						if ((uint)pSVar3.Length <= uVar4) goto LAB_028bb724;
						if (x == null) goto LAB_028bb728;
						bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(x,pSVar3[uVar4],&fStack_44);
						fVar5 = fStack_44;
						if (!bVar1) {
							fVar5 = NAN;
						}
					}
					else {
						fVar5 = NAN;
					}
					if ((uint)pSVar2.Length <= (uint)uVar4) {
		LAB_028bb724:
						ThrowIndexOutOfRangeException();
					}
					pSVar2[uVar4] = fVar5;
					uVar4 = uVar4 + 1;
				} while ((long)uVar4 < (long)(int)pSVar2.Length);
			}
			return pSVar2;
		}
		LAB_028bb728:
		ThrowNullReferenceException();
	}

	private static bool Same(float[] a, float[] b)
	{
		ulong uVar1;
		ulong uVar2;

		if (a == null) {
		LAB_028bb7dc:
			ThrowNullReferenceException();
		}
		if ((0 < (int)a.Length) && (uVar2 = a.Length & 0xffffffff, uVar2 != 0)) {
			uVar1 = 0;
			do {
				if (uVar2 == uVar1) {
		LAB_028bb7d8:
					ThrowIndexOutOfRangeException();
				}
				if (b == null) goto LAB_028bb7dc;
				if ((uint)b.Length <= uVar1) goto LAB_028bb7d8;
				if ((0.01 <= ABS(a[uVar1] - b[uVar1])) && (((uint)ABS(a[uVar1]) < 0x7f800001 || ((uint)ABS(b[uVar1]) < 0x7f800001)))) {
					return false;
				}
				uVar1 = uVar1 + 1;
			} while (uVar2 != uVar1);
		}
		return true;
	}

	private static string Fmt(float[] v)
	{
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o *pSVar1;
		System_String_o *value;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		System_String_array *pSVar3;
		ulong uVar4;
		float __this_00;

		this = func_0x02600c80(System_Text_StringBuilder_TypeInfo,method);
		System_Text_StringBuilder.ctor(this);
		if (v != null) {
			if (0 < (int)v.Length) {
				uVar4 = 0;
				pSVar2 = v.m_Items;
				do {
					if ((Wardraft_Dev_AudioRobustSelfTest_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Dev_AudioRobustSelfTest.MixParams;
					if (pSVar3 == null) goto LAB_028bb940;
					if ((uint)pSVar3.Length <= uVar4) {
		LAB_028bb944:
						ThrowIndexOutOfRangeException();
					}
					if ((this == null) || (pSVar1 = System_Text_StringBuilder.Append(this,pSVar3[uVar4]), pSVar1 == null)) goto LAB_028bb940;
					pSVar1 = System_Text_StringBuilder.Append(pSVar1,0x3d);
					if ((uint)v.Length <= uVar4) goto LAB_028bb944;
					value = System_Single.ToString(__this_00,pSVar2,"F1");
					if ((pSVar1 == null) || (pSVar1 = System_Text_StringBuilder.Append(pSVar1,value), pSVar1 == null)) goto LAB_028bb940;
					System_Text_StringBuilder.Append(pSVar1,0x20);
					uVar4 = uVar4 + 1;
					pSVar2 = ((long)&pSVar2.klass + 4);
				} while ((long)uVar4 < (long)(int)v.Length);
			}
			if (this != null) {
				pSVar2 =  (*(this.klass.vtable)._3_ToString.methodPtr) (this,(this.klass.vtable)._3_ToString.method);
				return pSVar2;
			}
		}
		LAB_028bb940:
		ThrowNullReferenceException();
	}

	private static string Db(float a)
	{
		System_String_o *pSVar1;
		float fStack_24;

		fStack_24 = (float)func_0x05699bb0(a,method);
		fStack_24 = fStack_24 * 20.0;
		pSVar1 = System_Single.ToString(fStack_24,&fStack_24,"F2");
		pSVar1 = System_String.Concat(pSVar1," dBFS");
		return pSVar1;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_GameObject__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<GameObject>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<GameObject>__ctor__);
		this.made = __this_00;
		func_0x026009b8(&this.made,__this_00);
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
		Wardraft_Dev_AudioRobustSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_AudioRobustSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_AudioRobustSelfTest_TypeInfo.static_fields;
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

