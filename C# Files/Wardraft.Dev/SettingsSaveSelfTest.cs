// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct SettingsSaveSelfTest.Snap // TypeDefIndex: 1457
{
	// Fields
	public float master; // 0x0
	public float sfx; // 0x4
	public float voice; // 0x8
	public float music; // 0xC
	public bool musicOn; // 0x10
	public bool sb; // 0x11
	public bool gore; // 0x12
	public bool mute; // 0x13
	public string name; // 0x18
	public string equipped; // 0x20
	public int loadout; // 0x28
}

// Namespace: 
[CompilerGenerated]
private sealed class SettingsSaveSelfTest.<Test>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1458
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public SettingsSaveSelfTest <>4__this; // 0x20
	private string <gun>5__2; // 0x28
	private Dictionary<string, string> <keep>5__3; // 0x30
	private string <keepCloud>5__4; // 0x38
	private int <keepLoadout>5__5; // 0x40
	private SettingsSaveSelfTest.Snap <want>5__6; // 0x48
	private string <cloudJson>5__7; // 0x78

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
		uint uVar1;
		int raw;
		bool bVar2;
		Wardraft_Backend_CloudSave_o *__this_00;
		System_Action_o *pSVar3;
		System_Action_o **ppSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		ulong uVar5;
		System_String_o *pSVar6;
		Wardraft_Backend_BackendBoot___c_o *object;
		System_String_array *pSVar7;
		ulong uVar8;

		uVar1 = this.__1__state + 3;
		if ((6 < uVar1) || ((1 << (ulong)(uVar1 & 0x1f) & 0x61U) == 0)) {
			return;
		}
		this.__1__state = -1;
		pSVar6 = this._keepCloud_5__4;
		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo,method);
		}
		__this_00 = Wardraft_Backend_CloudSave.FromJson(pSVar6);
		if (__this_00 != null) {
			Wardraft_Backend_CloudSave.ApplyToLocal(__this_00);
		}
		pSVar6 = this._gun_5__2;
		raw = this._keepLoadout_5__5;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw(pSVar6,raw);
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Dev_SettingsSaveSelfTest.Keys;
		if (pSVar7 != null) {
			if (0 < (int)pSVar7.Length) {
				uVar8 = 0;
				uVar5 = pSVar7.Length & 0xffffffff;
				do {
					if (this._keep_5__3 == null) goto LAB_02b1054c;
					pSVar6 = pSVar7[uVar8];
					bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( this._keep_5__3,pSVar6,  Method_System_Collections_Generic_Dictionary<string,_string>_ContainsKey__);
					if ((!bVar2) && ((bVar2 = System_String.op_Equality(pSVar6,"wd_music_vol"), bVar2 || (bVar2 = System_String.op_Equality(pSVar6,"wd_music_on"), bVar2))))
					{
						UnityEngine_PlayerPrefs.DeleteKey(pSVar6);
					}
					uVar1 = (uint)pSVar7.Length;
					uVar5 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			UnityEngine_PlayerPrefs.Save();
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Arsenal_Achievements_Reload__);
			method_00 = extraout_x1_00;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_00);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Arsenal_ArsenalStore_ReloadForTests__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_01);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Player_PlayerProfile_ReloadFromPrefs__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_02);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_CargoPlane_TabletSettings_ReloadFromPrefs__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_03);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Voice_VoiceSelfMute_Reload__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_04);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Arsenal_GorePackEntitlement_RaiseChanged__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_05);
			if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Backend_BackendBoot_<>c.__9__39_1;
			if (pSVar3 == null) {
				if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Backend_BackendBoot_<>c.__9;
				pSVar3 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar3,object, (longlong)Method_Wardraft_Backend_BackendBoot_<>c_<ReloadCaches>b__39_1__);
				ppSVar4 = &Wardraft_Backend_BackendBoot_<>c.__9__39_1;
				*ppSVar4 = pSVar3;
				func_0x026009b8(ppSVar4,pSVar3);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				return;
			}
			ThrowNullReferenceException();
		}
		LAB_02b1054c:
		ThrowNullReferenceException();
	}

	private bool MoveNext()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		long lVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		System_String_o *pSVar7;
		Wardraft_Backend_CloudSave_o *pWVar8;
		System_Collections_Generic_Dictionary_string__string__o *pSVar9;
		Wardraft_Backend_CloudSave_o *cloud;
		Il2CppObject *pIVar10;
		System_String_array *pSVar11;
		System_Text_StringBuilder_o *pSVar12;
		System_String_o *pSVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_05;
		MethodInfo *in_x2;
		MethodInfo *pMVar14;
		ulong uVar15;
		Wardraft_Dev_SettingsSaveSelfTest_o *__this_00;
		int *piVar16;
		System_String_o *pSVar17;
		ulong uVar18;
		float fVar19;
		float __this_01;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_3a0;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_370;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_340;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_310;
		undefined1 auStack_2e0 [25];
		undefined7 uStack_2c7;
		undefined1 uStack_2c0;
		undefined7 uStack_2bf;
		undefined8 uStack_2b8;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_2b0;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_280;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_250;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_220;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_1f0;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_1c0;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_190;
		undefined8 uStack_160;
		Wardraft_Dev_SettingsSaveSelfTest__Test_d__21_o **ppWStack_158;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_150;
		undefined1 auStack_120 [24];
		undefined8 uStack_108;
		undefined8 uStack_100;
		System_String_o *pSStack_f8;
		System_String_o *pSStack_f0;
		undefined8 uStack_e8;
		undefined1 auStack_e0 [8];
		Wardraft_Dev_SettingsSaveSelfTest__Test_d__21_o *pWStack_d8;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_d0;
		Wardraft_Dev_SettingsSaveSelfTest_Snap_o WStack_a0;

		lVar3 = tpidr_el0;
		WStack_a0._40_8_ = *(long *)(lVar3 + 0x28);
		pWStack_d8 = this;
		ppWStack_158 = &pWStack_d8;
		auStack_e0 = (undefined1  [8])0x0;
		auStack_120._0_4_ = 0.0;
		auStack_120._4_4_ = 0.0;
		auStack_120._8_4_ = 0.0;
		WStack_a0.musicOn = false;
		WStack_a0.sb = false;
		WStack_a0.gore = false;
		WStack_a0.mute = false;
		WStack_a0._20_3_ = 0;
		WStack_a0.master = 0.0;
		WStack_a0.sfx = 0.0;
		WStack_a0._8_7_ = 0;
		WStack_a0.music._3_1_ = 0;
		WStack_a0._23_1_ = 0;
		WStack_a0.name._0_7_ = 0;
		pSStack_f8 = 0x0;
		uStack_100._0_1_ = false;
		uStack_100._1_1_ = false;
		uStack_100._2_1_ = false;
		uStack_100._3_1_ = false;
		uStack_100._4_4_ = 0;
		uStack_e8._0_4_ = 0;
		uStack_e8._4_4_ = 0;
		pSStack_f0 = 0x0;
		uStack_108._0_4_ = 0.0;
		uStack_108._4_4_ = 0.0;
		auStack_120._16_4_ = 0.0;
		auStack_120._20_4_ = 0.0;
		WStack_150.name = 0x0;
		WStack_150.musicOn = false;
		WStack_150.sb = false;
		WStack_150.gore = false;
		WStack_150.mute = false;
		WStack_150._20_4_ = 0;
		WStack_150.loadout = 0;
		WStack_150._44_4_ = 0;
		WStack_150.equipped = 0x0;
		WStack_150.voice = 0.0;
		WStack_150.music = 0.0;
		WStack_150.master = 0.0;
		WStack_150.sfx = 0.0;
		uStack_160 = 0;
		if (3 < (uint)this.__1__state) {
			bVar5 = false;
			goto code_r0x02b102d4;
		}
		__this_00 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SettingsSaveSelfTest._Running_k__BackingField = true;
			__this_00.fails = 0;
			pSVar12 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(pSVar12,"=== Settings save self-test (polish_1121) ===\n");
			__this_00.r = pSVar12;
			func_0x026009b8(&__this_00.r,pSVar12);
			pIVar10 = func_0x02600c80(UnityEngine_WaitForSeconds_TypeInfo);
			UnityEngine_WaitForSeconds.ctor(pIVar10,1.0);
			pWStack_d8.__2__current = pIVar10;
			func_0x026009b8(&pWStack_d8.__2__current,pIVar10);
			bVar5 = true;
			pWStack_d8.__1__state = 1;
			goto code_r0x02b102d4;
		case 1:
			this.__1__state = -1;
			this._gun_5__2 = "PistolData";
			func_0x026009b8(&this._gun_5__2);
			pSVar9 =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_string>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(pSVar9,  Method_System_Collections_Generic_Dictionary<string,_string>__ctor__);
			pWStack_d8._keep_5__3 = pSVar9;
			func_0x026009b8(&pWStack_d8._keep_5__3,pSVar9);
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar11 = Wardraft_Dev_SettingsSaveSelfTest.Keys;
			if (0 < (int)pSVar11.Length) {
				uVar18 = 0;
				uVar15 = pSVar11.Length & 0xffffffff;
				do {
					pSVar17 = pSVar11[uVar18];
					bVar5 = UnityEngine_PlayerPrefs.HasKey(pSVar17);
					if (bVar5) {
						pSVar9 = pWStack_d8._keep_5__3;
						pSVar7 = UnityEngine_PlayerPrefs.GetString(pSVar17,null);
						if (pSVar7 == null) {
							fVar19 = UnityEngine_PlayerPrefs.GetFloat(pSVar17,NAN);
							auStack_e0._4_4_ = fVar19;
							pSVar7 = System_Single.ToString(fVar19,(auStack_e0 + 4), "R");
							auStack_e0._0_4_ = UnityEngine_PlayerPrefs.GetInt(pSVar17,-0x80000000);
							pSVar13 = System_Int32.ToString((int)auStack_e0);
							pSVar7 = System_String.Concat(pSVar7,"|",pSVar13);
						}
						System_Collections_Generic_Dictionary<object,_object>.set_Item(pSVar9, pSVar17,pSVar7,  Method_System_Collections_Generic_Dictionary<string,_string>_set_Item__);
					}
					uVar2 = (uint)pSVar11.Length;
					uVar15 = (ulong)uVar2;
					uVar18 = uVar18 + 1;
				} while ((long)uVar18 < (long)(int)uVar2);
			}
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Backend_CloudSave.Capture();
			pSVar17 = Wardraft_Backend_CloudSave.ToJson(pWVar8);
			pWStack_d8._keepCloud_5__4 = pSVar17;
			func_0x026009b8();
			pSVar17 = pWStack_d8._gun_5__2;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar6 = Wardraft_Weapons_Attachments_LoadoutStore.TestReadRaw(pSVar17);
			pWStack_d8._keepLoadout_5__5 = iVar6;
			pWStack_d8.__1__state = -3;
			UnityEngine_PlayerPrefs.DeleteKey("wd_music_vol");
			UnityEngine_PlayerPrefs.DeleteKey("wd_music_on");
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.ReloadCaches();
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = Wardraft_CargoPlane_TabletSettings.get_Music();
			if (0.001 <= ABS(fVar19 + -0.25)) {
				bVar5 = false;
			}
			else {
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar19 = Wardraft_CargoPlane_TabletSettings.get_Music();
			WStack_d0.master = fVar19 * 100.0;
			pIVar10 = func_0x02600b74(float_TypeInfo,&WStack_d0);
			bVar4 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
			ppSVar1 = &"ON";
			if (!bVar4) {
				ppSVar1 = &"OFF";
			}
			pMVar14 = 0x0;
			pSVar17 = System_String.Format("A defaults: MUSIC {0:F0} % {1} (want 25 % ON)",pIVar10,*ppSVar1);
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar5,pSVar17,pMVar14);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSettings.Set(0,0.61,true);
			Wardraft_CargoPlane_TabletSettings.Set(1,0.42,true);
			Wardraft_CargoPlane_TabletSettings.Set(2,0.83,true);
			Wardraft_CargoPlane_TabletSettings.Set(3,0.37,true);
			Wardraft_CargoPlane_TabletSettings.set_MusicOn(false);
			if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Soundboard_Soundboard.set_HearOthers(false);
			Wardraft_Arsenal_GorePackEntitlement.set_SwitchOn(false);
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Voice_VoiceSelfMute.set_Muted(true);
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_PlayerProfile.TrySetName("SNOWFOX");
			pSVar17 = pWStack_d8._gun_5__2;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw(pSVar17,0x25);
			UnityEngine_PlayerPrefs.SetString("wd_arsenal_equipped","1=santa_hat|3=xmas_outfit");
			UnityEngine_PlayerPrefs.Save();
			pSVar17 = pWStack_d8._gun_5__2;
			pMVar14 = extraout_x1_06;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar14 = extraout_x1_07;
			}
			Wardraft_Dev_SettingsSaveSelfTest.Read(&WStack_190,pSVar17,pMVar14);
			WStack_d0.voice = WStack_190.voice;
			WStack_d0.music = WStack_190.music;
			WStack_d0.master = WStack_190.master;
			WStack_d0.sfx = WStack_190.sfx;
			WStack_d0.name._0_1_ = SUB81(WStack_190.name,0);
			WStack_d0.name._1_6_ = (undefined6)((ulong)WStack_190.name >> 8);
			WStack_d0.name._7_1_ = (undefined1)((ulong)WStack_190.name >> 0x38);
			WStack_d0.musicOn = WStack_190.musicOn;
			WStack_d0._17_6_ = WStack_190._17_6_;
			WStack_d0._23_1_ = WStack_190._23_1_;
			WStack_d0.loadout = WStack_190.loadout;
			WStack_d0._44_4_ = WStack_190._44_4_;
			WStack_d0.equipped._0_1_ = SUB81(WStack_190.equipped,0);
			WStack_d0.equipped._1_7_ = (undefined7)((ulong)WStack_190.equipped >> 8);
			(pWStack_d8._want_5__6).loadout = WStack_190.loadout;
			*(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c = WStack_190._44_4_;
			(pWStack_d8._want_5__6).equipped = WStack_190.equipped;
			(pWStack_d8._want_5__6).name = WStack_190.name;
			(pWStack_d8._want_5__6).musicOn = WStack_190.musicOn;
			(pWStack_d8._want_5__6).sb = WStack_190.sb;
			(pWStack_d8._want_5__6).gore = WStack_190.gore;
			(pWStack_d8._want_5__6).mute = WStack_190.mute;
			*(undefined4 *)&(pWStack_d8._want_5__6).field_0x14 = WStack_190._20_4_;
			(pWStack_d8._want_5__6).voice = WStack_190.voice;
			(pWStack_d8._want_5__6).music = WStack_190.music;
			(pWStack_d8._want_5__6).master = WStack_190.master;
			(pWStack_d8._want_5__6).sfx = WStack_190.sfx;
			func_0x026009b8(&(pWStack_d8._want_5__6).name,0);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.ReloadCaches();
			pWStack_d8.__2__current = 0x0;
			func_0x026009b8(&pWStack_d8.__2__current,0);
			iVar6 = 2;
			break;
		case 2:
			this.__1__state = -3;
			pSVar17 = this._gun_5__2;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_00;
			}
			Wardraft_Dev_SettingsSaveSelfTest.Read(&WStack_d0,pSVar17,method);
			uStack_108._4_4_ = WStack_d0.music;
			uStack_108._0_4_ = WStack_d0.voice;
			pSStack_f8 =  CONCAT17(WStack_d0.name._7_1_,CONCAT61(WStack_d0.name._1_6_,WStack_d0.name._0_1_));
			uStack_100._1_1_ = WStack_d0.sb;
			uStack_100._2_1_ = WStack_d0.gore;
			uStack_100._3_1_ = WStack_d0.mute;
			uStack_100._4_3_ = WStack_d0._20_3_;
			uStack_100._0_1_ = WStack_d0.musicOn;
			uStack_100._7_1_ = WStack_d0._23_1_;
			pSStack_f0 = CONCAT71(WStack_d0.equipped._1_7_,WStack_d0.equipped._0_1_);
			auStack_120._16_4_ = WStack_d0.master;
			auStack_120._20_4_ = WStack_d0.sfx;
			uStack_e8._0_4_ = WStack_d0.loadout;
			uStack_e8._4_4_ = WStack_d0._44_4_;
			WStack_1c0.voice = (pWStack_d8._want_5__6).voice;
			WStack_1c0.music = (pWStack_d8._want_5__6).music;
			WStack_1c0.master = (pWStack_d8._want_5__6).master;
			WStack_1c0.sfx = (pWStack_d8._want_5__6).sfx;
			WStack_1c0.name = (pWStack_d8._want_5__6).name;
			WStack_1c0.musicOn = (pWStack_d8._want_5__6).musicOn;
			WStack_1c0.sb = (pWStack_d8._want_5__6).sb;
			WStack_1c0.gore = (pWStack_d8._want_5__6).gore;
			WStack_1c0.mute = (pWStack_d8._want_5__6).mute;
			WStack_1c0._20_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x14;
			WStack_1c0.loadout = (pWStack_d8._want_5__6).loadout;
			WStack_1c0._44_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c;
			WStack_1c0.equipped = (pWStack_d8._want_5__6).equipped;
			WStack_1f0.master = WStack_d0.master;
			WStack_1f0.sfx = WStack_d0.sfx;
			WStack_1f0.loadout = WStack_d0.loadout;
			WStack_1f0._44_4_ = WStack_d0._44_4_;
			bVar5 = Wardraft_Dev_SettingsSaveSelfTest.Same(&WStack_1c0,&WStack_1f0,in_x2);
			WStack_220.voice = (pWStack_d8._want_5__6).voice;
			WStack_220.music = (pWStack_d8._want_5__6).music;
			WStack_220.master = (pWStack_d8._want_5__6).master;
			WStack_220.sfx = (pWStack_d8._want_5__6).sfx;
			WStack_220.name = (pWStack_d8._want_5__6).name;
			WStack_220.musicOn = (pWStack_d8._want_5__6).musicOn;
			WStack_220.sb = (pWStack_d8._want_5__6).sb;
			WStack_220.gore = (pWStack_d8._want_5__6).gore;
			WStack_220.mute = (pWStack_d8._want_5__6).mute;
			WStack_220._20_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x14;
			WStack_220.loadout = (pWStack_d8._want_5__6).loadout;
			WStack_220._44_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c;
			WStack_220.equipped = (pWStack_d8._want_5__6).equipped;
			pSVar17 = Wardraft_Dev_SettingsSaveSelfTest.Str(&WStack_220,method_00);
			WStack_250.voice = (float)uStack_108;
			WStack_250.music = uStack_108._4_4_;
			WStack_250.master = (float)auStack_120._16_4_;
			WStack_250.sfx = (float)auStack_120._20_4_;
			WStack_250.name = pSStack_f8;
			WStack_250.musicOn = uStack_100._0_1_;
			WStack_250.sb = uStack_100._1_1_;
			WStack_250.gore = uStack_100._2_1_;
			WStack_250.mute = uStack_100._3_1_;
			WStack_250._20_4_ = uStack_100._4_4_;
			WStack_250.loadout = (int)uStack_e8;
			WStack_250._44_4_ = uStack_e8._4_4_;
			WStack_250.equipped = pSStack_f0;
			pSVar7 = Wardraft_Dev_SettingsSaveSelfTest.Str(&WStack_250,method_01);
			pSVar17 = System_String.Concat("B close + reopen: every setting back\n         set   ",pSVar17,"\n         read  ",pSVar7);
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar5,pSVar17,pSVar7);
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Backend_CloudSave.Capture();
			pSVar17 = Wardraft_Backend_CloudSave.ToJson(pWVar8);
			pWStack_d8._cloudJson_5__7 = pSVar17;
			func_0x026009b8();
			pSVar11 = Wardraft_Dev_SettingsSaveSelfTest.Keys;
			if (0 < (int)pSVar11.Length) {
				uVar18 = 0;
				uVar15 = pSVar11.Length & 0xffffffff;
				do {
					UnityEngine_PlayerPrefs.DeleteKey(pSVar11[uVar18]);
					uVar2 = (uint)pSVar11.Length;
					uVar15 = (ulong)uVar2;
					uVar18 = uVar18 + 1;
				} while ((long)uVar18 < (long)(int)uVar2);
			}
			pSVar17 = pWStack_d8._gun_5__2;
			if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar14 = 0x0;
			Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw(pSVar17,0);
			UnityEngine_PlayerPrefs.Save();
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.ReloadCaches();
			pSVar17 = pWStack_d8._gun_5__2;
			method_02 = extraout_x1_01;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_02 = extraout_x1_02;
			}
			Wardraft_Dev_SettingsSaveSelfTest.Read(&WStack_d0,pSVar17,method_02);
			bVar5 = WStack_d0.musicOn;
			fVar19 = WStack_d0.music;
			WStack_a0._8_7_ = CONCAT16(WStack_d0.name._7_1_,WStack_d0.name._1_6_);
			WStack_a0.sfx._2_1_ = WStack_d0._23_1_;
			WStack_a0._0_6_ = WStack_d0._17_6_;
			WStack_a0.sfx._3_1_ = WStack_d0.name._0_1_;
			auStack_120._8_4_ = WStack_d0.voice;
			WStack_280.voice = WStack_d0.voice;
			auStack_120._0_4_ = WStack_d0.master;
			auStack_120._4_4_ = WStack_d0.sfx;
			WStack_a0._23_1_ = WStack_d0.loadout._0_1_;
			WStack_a0.name._0_7_ = WStack_d0._41_7_;
			WStack_a0.music._3_1_ = WStack_d0.equipped._0_1_;
			WStack_a0.musicOn = (bool)WStack_d0.equipped._1_1_;
			WStack_a0.sb = (bool)WStack_d0.equipped._2_1_;
			WStack_a0.gore = (bool)WStack_d0.equipped._3_1_;
			WStack_a0.mute = (bool)WStack_d0.equipped._4_1_;
			WStack_a0._20_3_ = WStack_d0.equipped._5_3_;
			WStack_280.master = WStack_d0.master;
			WStack_280.sfx = WStack_d0.sfx;
			WStack_2b0.name = (pWStack_d8._want_5__6).name;
			WStack_2b0.musicOn = (pWStack_d8._want_5__6).musicOn;
			WStack_2b0.sb = (pWStack_d8._want_5__6).sb;
			WStack_2b0.gore = (pWStack_d8._want_5__6).gore;
			WStack_2b0.mute = (pWStack_d8._want_5__6).mute;
			WStack_2b0._20_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x14;
			WStack_2b0.loadout = (pWStack_d8._want_5__6).loadout;
			WStack_2b0._44_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c;
			WStack_2b0.equipped = (pWStack_d8._want_5__6).equipped;
			WStack_2b0.voice = (pWStack_d8._want_5__6).voice;
			WStack_2b0.music = (pWStack_d8._want_5__6).music;
			WStack_2b0.master = (pWStack_d8._want_5__6).master;
			WStack_2b0.sfx = (pWStack_d8._want_5__6).sfx;
			WStack_280.music = WStack_d0.music;
			WStack_280.musicOn = WStack_d0.musicOn;
			bVar4 = Wardraft_Dev_SettingsSaveSelfTest.Same(&WStack_280,&WStack_2b0,pMVar14);
			if ((bVar4) || (0.001 <= ABS(WStack_d0.music + -0.25))) {
				bVar4 = false;
			}
			else {
				bVar4 = (bool)(WStack_d0.musicOn & 1);
			}
			WStack_190.voice = (float)auStack_120._8_4_;
			WStack_190.master = (float)auStack_120._0_4_;
			WStack_190.sfx = (float)auStack_120._4_4_;
			WStack_d0.voice = WStack_a0.voice;
			WStack_d0.master = WStack_a0.master;
			WStack_d0.sfx = WStack_a0.sfx;
			WStack_d0._23_1_ = WStack_a0._23_1_;
			WStack_d0.name._0_1_ = (undefined1)WStack_a0.name._0_7_;
			WStack_d0.name._1_6_ = (undefined6)((uint7)WStack_a0.name._0_7_ >> 8);
			WStack_d0.music = (float)CONCAT13(WStack_a0.music._3_1_,WStack_a0.music._0_3_);
			WStack_d0.musicOn = WStack_a0.musicOn;
			WStack_d0._17_6_ = WStack_a0._17_6_;
			pMVar14 = extraout_x1_03;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar14 = extraout_x1_05;
			}
			uStack_2b8._1_1_ = WStack_d0.name._0_1_;
			uStack_2b8._0_1_ = WStack_d0._23_1_;
			uStack_2b8._2_6_ = WStack_d0.name._1_6_;
			auStack_2e0._12_4_ = fVar19;
			auStack_2e0[0x10] = bVar5;
			auStack_2e0._0_4_ = WStack_190.master;
			auStack_2e0._4_4_ = WStack_190.sfx;
			auStack_2e0._8_4_ = WStack_190.voice;
			uStack_2c7 = (undefined7)CONCAT44(WStack_d0.music,WStack_d0.voice);
			auStack_2e0._17_4_ = WStack_d0.master;
			auStack_2e0._21_4_ = WStack_d0.sfx;
			uStack_2c0 = WStack_d0.music._3_1_;
			uStack_2bf = (undefined7) (CONCAT62(WStack_d0._17_6_,CONCAT11(WStack_d0.musicOn,WStack_d0.music._3_1_)) >> 8);
			pSVar17 = Wardraft_Dev_SettingsSaveSelfTest.Str(auStack_2e0,pMVar14);
			pMVar14 = 0x0;
			pSVar17 = System_String.Concat("C the wiped install shows the defaults first (",pSVar17,")");
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar4,pSVar17,pMVar14);
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Backend_CloudSave.Capture();
			cloud = Wardraft_Backend_CloudSave.FromJson(pWStack_d8._cloudJson_5__7);
			pWVar8 = Wardraft_Backend_CloudSave.Merge(pWVar8,cloud,null);
			Wardraft_Backend_CloudSave.ApplyToLocal(pWVar8);
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Backend_BackendBoot.ReloadCaches();
			pWStack_d8.__2__current = 0x0;
			func_0x026009b8(&pWStack_d8.__2__current,0);
			iVar6 = 3;
			break;
		case 3:
			this.__1__state = -3;
			pSVar17 = this._gun_5__2;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method = extraout_x1_04;
			}
			Wardraft_Dev_SettingsSaveSelfTest.Read(&WStack_d0,pSVar17,method);
			WStack_150.music = WStack_d0.music;
			WStack_150.voice = WStack_d0.voice;
			WStack_150.name =  CONCAT17(WStack_d0.name._7_1_,CONCAT61(WStack_d0.name._1_6_,WStack_d0.name._0_1_));
			WStack_150.sb = WStack_d0.sb;
			WStack_150.gore = WStack_d0.gore;
			WStack_150.mute = WStack_d0.mute;
			WStack_150._20_3_ = WStack_d0._20_3_;
			WStack_150.musicOn = WStack_d0.musicOn;
			WStack_150._23_1_ = WStack_d0._23_1_;
			WStack_150.equipped = CONCAT71(WStack_d0.equipped._1_7_,WStack_d0.equipped._0_1_);
			WStack_150.master = WStack_d0.master;
			WStack_150.sfx = WStack_d0.sfx;
			WStack_150.loadout = WStack_d0.loadout;
			WStack_150._44_4_ = WStack_d0._44_4_;
			WStack_310.voice = (pWStack_d8._want_5__6).voice;
			WStack_310.music = (pWStack_d8._want_5__6).music;
			WStack_310.master = (pWStack_d8._want_5__6).master;
			WStack_310.sfx = (pWStack_d8._want_5__6).sfx;
			WStack_310.name = (pWStack_d8._want_5__6).name;
			WStack_310.musicOn = (pWStack_d8._want_5__6).musicOn;
			WStack_310.sb = (pWStack_d8._want_5__6).sb;
			WStack_310.gore = (pWStack_d8._want_5__6).gore;
			WStack_310.mute = (pWStack_d8._want_5__6).mute;
			WStack_310._20_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x14;
			WStack_310.loadout = (pWStack_d8._want_5__6).loadout;
			WStack_310._44_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c;
			WStack_310.equipped = (pWStack_d8._want_5__6).equipped;
			WStack_340.master = WStack_d0.master;
			WStack_340.sfx = WStack_d0.sfx;
			WStack_340.loadout = WStack_d0.loadout;
			WStack_340._44_4_ = WStack_d0._44_4_;
			bVar5 = Wardraft_Dev_SettingsSaveSelfTest.Same(&WStack_310,&WStack_340,in_x2);
			WStack_370.voice = (pWStack_d8._want_5__6).voice;
			WStack_370.music = (pWStack_d8._want_5__6).music;
			WStack_370.master = (pWStack_d8._want_5__6).master;
			WStack_370.sfx = (pWStack_d8._want_5__6).sfx;
			WStack_370.name = (pWStack_d8._want_5__6).name;
			WStack_370.musicOn = (pWStack_d8._want_5__6).musicOn;
			WStack_370.sb = (pWStack_d8._want_5__6).sb;
			WStack_370.gore = (pWStack_d8._want_5__6).gore;
			WStack_370.mute = (pWStack_d8._want_5__6).mute;
			WStack_370._20_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x14;
			WStack_370.loadout = (pWStack_d8._want_5__6).loadout;
			WStack_370._44_4_ = *(undefined4 *)&(pWStack_d8._want_5__6).field_0x2c;
			WStack_370.equipped = (pWStack_d8._want_5__6).equipped;
			pSVar17 = Wardraft_Dev_SettingsSaveSelfTest.Str(&WStack_370,method_03);
			WStack_3a0.voice = WStack_150.voice;
			WStack_3a0.music = WStack_150.music;
			WStack_3a0.master = WStack_150.master;
			WStack_3a0.sfx = WStack_150.sfx;
			WStack_3a0.name = WStack_150.name;
			WStack_3a0.musicOn = WStack_150.musicOn;
			WStack_3a0.sb = WStack_150.sb;
			WStack_3a0.gore = WStack_150.gore;
			WStack_3a0.mute = WStack_150.mute;
			WStack_3a0._20_4_ = WStack_150._20_4_;
			WStack_3a0.loadout = WStack_150.loadout;
			WStack_3a0._44_4_ = WStack_150._44_4_;
			WStack_3a0.equipped = WStack_150.equipped;
			pSVar7 = Wardraft_Dev_SettingsSaveSelfTest.Str(&WStack_3a0,method_04);
			pSVar17 = System_String.Concat("C fresh install + the cloud save = every setting restored\n         want  ",pSVar17,"\n         got   ",pSVar7);
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar5,pSVar17,pSVar7);
			pSVar17 = System_String.Replace(pWStack_d8._cloudJson_5__7,"\"v\":2","\"v\":1");
			pSVar17 = System_String.Replace(pSVar17,"\"v\":3","\"v\":1");
			pSVar17 = System_String.Replace(pSVar17,"\"musicOn\":0","\"musicOn\":0");
			if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar8 = Wardraft_Backend_CloudSave.FromJson(pSVar17);
			pSVar17 = "D a v1 cloud save reads as music 25 % ON, soundboard ON (got ";
			if (pWVar8 == null) {
				bVar5 = false;
				pSVar7 = "null";
			}
			else {
				if (pWVar8.musicOn == 1) {
					if (0.001 <= ABS(pWVar8.music + -0.25)) {
						bVar5 = false;
					}
					else {
						bVar5 = pWVar8.soundboardOn == 1;
					}
				}
				else {
					bVar5 = false;
				}
				pSVar11 = func_0x02600adc(string___TypeInfo,5);
				pSVar7 = System_Single.ToString(__this_01,&pWVar8.music);
				pSVar11[0] = pSVar7;
				func_0x026009b8();
				pSVar11[1] = " / ";
				func_0x026009b8();
				pSVar7 = System_Int32.ToString((int)pWVar8 + 0x90);
				pSVar11[2] = pSVar7;
				func_0x026009b8();
				pSVar11[3] = " / ";
				func_0x026009b8();
				pSVar7 = System_Int32.ToString((int)pWVar8 + 0x94);
				pSVar11[4] = pSVar7;
				func_0x026009b8();
				pSVar7 = System_String.Concat(pSVar11);
			}
			pMVar14 = 0x0;
			pSVar17 = System_String.Concat(pSVar17,pSVar7,")");
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar5,pSVar17,pMVar14);
			bVar5 = System_String.Contains(pWStack_d8._cloudJson_5__7,"\"music\":");
			if (bVar5) {
				bVar5 = System_String.Contains(pWStack_d8._cloudJson_5__7,"\"musicOn\":");
				if (bVar5) {
					bVar5 = System_String.Contains(pWStack_d8._cloudJson_5__7,"\"soundboardOn\":");
					if (!bVar5) goto joined_r0x02b0fe48;
					bVar5 = System_String.Contains(pWStack_d8._cloudJson_5__7,"\"vol\":");
				}
				else {
		joined_r0x02b0fe48:
					bVar5 = false;
				}
			}
			else {
				bVar5 = false;
			}
			Wardraft_Dev_SettingsSaveSelfTest.Check(__this_00,bVar5,"C the cloud save JSON holds music / musicOn / soundboardOn / volumes / gore / mute / name / loadouts / equipped",pMVar14);
			pWStack_d8._cloudJson_5__7 = 0x0;
			(pWStack_d8._want_5__6).name = 0x0;
			(pWStack_d8._want_5__6).musicOn = false;
			(pWStack_d8._want_5__6).sb = false;
			(pWStack_d8._want_5__6).gore = false;
			(pWStack_d8._want_5__6).mute = false;
			*(undefined4 *)&(pWStack_d8._want_5__6).field_0x14 = 0;
			*(undefined8 *)&(pWStack_d8._want_5__6).loadout = 0;
			(pWStack_d8._want_5__6).equipped = 0x0;
			(pWStack_d8._want_5__6).voice = 0.0;
			(pWStack_d8._want_5__6).music = 0.0;
			(pWStack_d8._want_5__6).master = 0.0;
			(pWStack_d8._want_5__6).sfx = 0.0;
			func_0x026009b8(&pWStack_d8._cloudJson_5__7,0);
			Wardraft_Dev_SettingsSaveSelfTest_<Test>d__21.<>m__Finally1(pWStack_d8,method_05);
			pSVar12 = __this_00.r;
			pSVar13 =  (*(pSVar12.klass.vtable)._3_ToString.methodPtr) (pSVar12,(pSVar12.klass.vtable)._3_ToString.method);
			pSVar17 = "=== ";
			piVar16 = &__this_00.fails;
			pSVar7 = "PASS";
			if (*piVar16 != 0) {
				pSVar7 = System_Int32.ToString((int)piVar16);
				pSVar7 = System_String.Concat(pSVar7," FAIL");
			}
			pSVar17 = System_String.Concat(pSVar13,pSVar17,pSVar7," ===\n");
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SettingsSaveSelfTest._LastReport_k__BackingField = pSVar17;
			func_0x026009b8(Wardraft_Dev_SettingsSaveSelfTest_TypeInfo.static_fields,pSVar17);
			iVar6 = *piVar16;
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Dev_SettingsSaveSelfTest._Failures_k__BackingField = iVar6;
			System_IO_Directory.CreateDirectory("Logs");
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_IO_File.WriteAllText("Logs/settings_save_selftest.txt", Wardraft_Dev_SettingsSaveSelfTest. _LastReport_k__BackingField);
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar17 = Wardraft_Dev_SettingsSaveSelfTest._LastReport_k__BackingField;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar17);
			if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_SettingsSaveSelfTest_TypeInfo);
			}
			bVar5 = false;
			Wardraft_Dev_SettingsSaveSelfTest._Running_k__BackingField = false;
			goto code_r0x02b102d4;
		}
		pWStack_d8.__1__state = iVar6;
		bVar5 = true;
		code_r0x02b102d4:
		if (*(long *)(lVar3 + 0x28) == WStack_a0._40_8_) {
			return bVar5;
		}
		FUN_05699c00();
	}

	private void <>m__Finally1()
	{
		int raw;
		uint uVar1;
		bool bVar2;
		Wardraft_Backend_CloudSave_o *__this_00;
		System_Action_o *pSVar3;
		System_Action_o **ppSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		ulong uVar5;
		System_String_o *pSVar6;
		Wardraft_Backend_BackendBoot___c_o *object;
		System_String_array *pSVar7;
		ulong uVar8;

		this.__1__state = -1;
		pSVar6 = this._keepCloud_5__4;
		if ((Wardraft_Backend_CloudSave_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Backend_CloudSave_TypeInfo,method);
		}
		__this_00 = Wardraft_Backend_CloudSave.FromJson(pSVar6);
		if (__this_00 != null) {
			Wardraft_Backend_CloudSave.ApplyToLocal(__this_00);
		}
		pSVar6 = this._gun_5__2;
		raw = this._keepLoadout_5__5;
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Weapons_Attachments_LoadoutStore.TestWriteRaw(pSVar6,raw);
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Dev_SettingsSaveSelfTest.Keys;
		if (pSVar7 != null) {
			if (0 < (int)pSVar7.Length) {
				uVar8 = 0;
				uVar5 = pSVar7.Length & 0xffffffff;
				do {
					if (this._keep_5__3 == null) goto LAB_02b1054c;
					pSVar6 = pSVar7[uVar8];
					bVar2 = System_Collections_Generic_Dictionary<object,_object>.ContainsKey( this._keep_5__3,pSVar6,  Method_System_Collections_Generic_Dictionary<string,_string>_ContainsKey__);
					if ((!bVar2) && ((bVar2 = System_String.op_Equality(pSVar6,"wd_music_vol"), bVar2 || (bVar2 = System_String.op_Equality(pSVar6,"wd_music_on"), bVar2))))
					{
						UnityEngine_PlayerPrefs.DeleteKey(pSVar6);
					}
					uVar1 = (uint)pSVar7.Length;
					uVar5 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			UnityEngine_PlayerPrefs.Save();
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Arsenal_Achievements_Reload__);
			method_00 = extraout_x1_00;
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_00);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Arsenal_ArsenalStore_ReloadForTests__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_01);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Player_PlayerProfile_ReloadFromPrefs__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_02);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_CargoPlane_TabletSettings_ReloadFromPrefs__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_03);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0,(longlong)Method_Wardraft_Voice_VoiceSelfMute_Reload__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_04);
			pSVar3 = func_0x02600c80(System_Action_TypeInfo);
			System_Action.ctor(pSVar3,0x0, (longlong)Method_Wardraft_Arsenal_GorePackEntitlement_RaiseChanged__);
			Wardraft_Backend_BackendBoot.<ReloadCaches>g__Safe_39_0(pSVar3,method_05);
			if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_Backend_BackendBoot_<>c.__9__39_1;
			if (pSVar3 == null) {
				if ((Wardraft_Backend_BackendBoot_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				object = Wardraft_Backend_BackendBoot_<>c.__9;
				pSVar3 = func_0x02600c80(System_Action_TypeInfo);
				System_Action.ctor(pSVar3,object, (longlong)Method_Wardraft_Backend_BackendBoot_<>c_<ReloadCaches>b__39_1__);
				ppSVar4 = &Wardraft_Backend_BackendBoot_<>c.__9__39_1;
				*ppSVar4 = pSVar3;
				func_0x026009b8(ppSVar4,pSVar3);
			}
			if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar3 != null) {
				(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
				return;
			}
			ThrowNullReferenceException();
		}
		LAB_02b1054c:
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
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_SettingsSaveSelfTest_<Test>d__21_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class SettingsSaveSelfTest : MonoBehaviour // TypeDefIndex: 1459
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
	private static readonly string[] Keys; // 0x10

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SettingsSaveSelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_SettingsSaveSelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SettingsSaveSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SettingsSaveSelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_SettingsSaveSelfTest_TypeInfo.static_fields;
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
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SettingsSaveSelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SettingsSaveSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SettingsSaveSelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_SettingsSaveSelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_SettingsSaveSelfTest_TypeInfo,method);
		}
		Wardraft_Dev_SettingsSaveSelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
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

		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_SettingsSaveSelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_SettingsSaveSelfTest._Running_k__BackingField != false)
		{
			return;
		}
		pSVar1 = Wardraft_Dev_SettingsSaveSelfTest.Test(this,method);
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

	private static SettingsSaveSelfTest.Snap Read(string gun)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		MethodInfo *extraout_x1;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined8 uStack_70;
		undefined8 uStack_68;
		undefined8 uStack_60;
		System_String_o *pSStack_58;
		System_String_o *pSStack_50;
		undefined8 uStack_48;

		pSStack_58 = 0x0;
		uStack_48 = 0;
		pSStack_50 = 0x0;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
		}
		fVar6 = Wardraft_CargoPlane_TabletSettings.Get(0);
		fVar7 = Wardraft_CargoPlane_TabletSettings.Get(1);
		fVar8 = Wardraft_CargoPlane_TabletSettings.Get(2);
		fVar9 = Wardraft_CargoPlane_TabletSettings.Get(3);
		bVar1 = Wardraft_CargoPlane_TabletSettings.get_MusicOn();
		if ((Wardraft_Soundboard_Soundboard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Soundboard_Soundboard_TypeInfo);
		}
		bVar2 = Wardraft_Soundboard_Soundboard.get_HearOthers();
		bVar3 = Wardraft_Arsenal_GorePackEntitlement.get_SwitchOn();
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo);
		}
		bVar4 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		uStack_60 = (ulong)CONCAT13(bVar4,CONCAT12(bVar3,CONCAT11(bVar2,bVar1)));
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_PlayerProfile_TypeInfo);
		}
		pSStack_58 = Wardraft_Player_PlayerProfile.get_Name();
		func_0x026009b8(&pSStack_58);
		pSStack_50 = UnityEngine_PlayerPrefs.GetString("wd_arsenal_equipped","");
		func_0x026009b8(&pSStack_50);
		if ((Wardraft_Weapons_Attachments_LoadoutStore_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar5 = Wardraft_Weapons_Attachments_LoadoutStore.TestReadRaw(gun);
		uStack_48 = CONCAT44(uStack_48._4_4_,iVar5);
		__return_storage_ptr__.name = pSStack_58;
		__return_storage_ptr__.musicOn = (bool)(undefined1)uStack_60;
		__return_storage_ptr__.sb = (bool)uStack_60._1_1_;
		__return_storage_ptr__.gore = (bool)uStack_60._2_1_;
		__return_storage_ptr__.mute = (bool)uStack_60._3_1_;
		*(undefined4 *)&__return_storage_ptr__.field_0x14 = uStack_60._4_4_;
		*(undefined8 *)&__return_storage_ptr__.loadout = uStack_48;
		__return_storage_ptr__.equipped = pSStack_50;
		__return_storage_ptr__.voice = fVar8;
		__return_storage_ptr__.music = fVar9;
		__return_storage_ptr__.master = fVar6;
		__return_storage_ptr__.sfx = fVar7;
		return;
	}

	private static string Str(SettingsSaveSelfTest.Snap s)
	{
		System_String_o **ppSVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		System_String_o *pSVar4;
		undefined8 uVar5;
		System_String_o *pSVar6;
		float fStack_48;
		float fStack_44;
		float fStack_38;
		float fStack_34;

		args = func_0x02600adc(object___TypeInfo,0xb);
		fStack_34 = s.master;
		pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_34);
		if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_02b0e9d4:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar2;
			func_0x026009b8(args.m_Items,pIVar2);
			fStack_38 = s.sfx;
			pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_38);
			if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
			if (1 < (uint)args.Length) {
				args[1] = pIVar2;
				func_0x026009b8(args.m_Items + 1,pIVar2);
				fStack_44 = s.voice;
				pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_44);
				if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
				if (2 < (uint)args.Length) {
					args[2] = pIVar2;
					func_0x026009b8(args.m_Items + 2,pIVar2);
					fStack_48 = s.music;
					pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_48);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
					if (3 < (uint)args.Length) {
						args[3] = pIVar2;
						func_0x026009b8(args.m_Items + 3,pIVar2);
						pSVar4 = "vol {0:F2}/{1:F2}/{2:F2} music {3:F2} {4} sb {5} gore {6} mute {7} name '{8}' loadout {9} equipped '{10}'";
						ppSVar1 = &"OFF";
						if ((s.musicOn & 1U) != 0) {
							ppSVar1 = &"ON";
						}
						pSVar6 = *ppSVar1;
						if ((pSVar6 != null) && (lVar3 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
						if (4 < (uint)args.Length) {
							args[4] = pSVar6;
							func_0x026009b8(args.m_Items + 4,pSVar6);
							fStack_38 = (float)(CONCAT31(fStack_38._1_3_,s.sb) & 0xffffff01);
							pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_38);
							if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
							if (5 < (uint)args.Length) {
								args[5] = pIVar2;
								func_0x026009b8(args.m_Items + 5,pIVar2);
								fStack_44 = (float)(CONCAT31(fStack_44._1_3_,s.gore) & 0xffffff01);
								pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_44);
								if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
								if (6 < (uint)args.Length) {
									args[6] = pIVar2;
									func_0x026009b8(args.m_Items + 6,pIVar2);
									fStack_48 = (float)(CONCAT31(fStack_48._1_3_,s.mute) & 0xffffff01);
									pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_48);
									if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
									if (7 < (uint)args.Length) {
										args[7] = pIVar2;
										func_0x026009b8(args.m_Items + 7,pIVar2);
										pSVar6 = s.name;
										if ((pSVar6 != null) && (lVar3 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
										if (8 < (uint)args.Length) {
											args[8] = pSVar6;
											func_0x026009b8(args.m_Items + 8,pSVar6);
											fStack_34 = (float)s.loadout;
											pIVar2 = func_0x02600b74(int_TypeInfo,&fStack_34);
											if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
											if (9 < (uint)args.Length) {
												args[9] = pIVar2;
												func_0x026009b8(args.m_Items + 9,pIVar2);
												pSVar6 = s.equipped;
												if ((pSVar6 != null) && (lVar3 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02b0e9d4;
												if (10 < (uint)args.Length) {
													args[10] = pSVar6;
													func_0x026009b8(args.m_Items + 10,pSVar6);
													pSVar4 = System_String.Format(pSVar4,args);
													return pSVar4;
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

	private static bool Same(SettingsSaveSelfTest.Snap a, SettingsSaveSelfTest.Snap b)
	{
		bool bVar1;

		if ((((((0.005 <= ABS(a.master - b.master)) || (0.005 <= ABS(a.sfx - b.sfx))) || (0.005 <= ABS(a.voice - b.voice))) || ((0.005 <= ABS(a.music - b.music) || (((b.musicOn ^ a.musicOn) & 1U) != 0)))) || ((((b.sb ^ a.sb) & 1U) != 0 || ((((b.gore ^ a.gore) & 1U) != 0 || (((b.mute ^ a.mute) & 1U) != 0)))))) || ((bVar1 = System_String.op_Equality(a.name,b.name), !bVar1 || (bVar1 = System_String.op_Equality(a.equipped,b.equipped), !bVar1)))) {
			bVar1 = false;
		}
		else {
			bVar1 = a.loadout == b.loadout;
		}
		return bVar1;
	}

	[IteratorStateMachine(typeof(SettingsSaveSelfTest.<Test>d__21))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_SettingsSaveSelfTest_<Test>d__21_TypeInfo,method);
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
		Wardraft_Dev_SettingsSaveSelfTest_StaticFields *pWVar4;

		Wardraft_Dev_SettingsSaveSelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_SettingsSaveSelfTest_TypeInfo.static_fields;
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

