// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum TabletSettings.Channel // TypeDefIndex: 362
{
	// Fields
	public int value__; // 0x0
	public const TabletSettings.Channel Master = 0;
	public const TabletSettings.Channel Sfx = 1;
	public const TabletSettings.Channel Voice = 2;
	public const TabletSettings.Channel Music = 3;
}

// Namespace: Wardraft.CargoPlane
public static class TabletSettings // TypeDefIndex: 363
{
	// Fields
	public const string MusicVolKey = "wd_music_vol";
	public const string MusicOnKey = "wd_music_on";
	public const float MusicDefault = 0.25;
	private static readonly string[] Keys; // 0x0
	private static readonly float[] Defaults; // 0x8
	private static readonly float[] values; // 0x10
	private static int musicOn; // 0x18
	private static readonly string[] SfxParams; // 0x20
	private const string MasterParam = "WD_Master";
	private const string VoiceParam = "WD_Voice";
	private static readonly float[] sfxBase; // 0x28
	private static float masterBase; // 0x30
	private static float voiceBase; // 0x34
	private static bool basesRead; // 0x38
	private static bool haveMaster; // 0x39
	private const int UiIndex = 2;
	private static float loadGate; // 0x3C

	// Properties
	public static bool MusicOn { get; set; }
	public static float Music { get; }
	public static bool MicOn { get; set; }
	public static float LoadGate { get; }

	// Methods

	public static bool get_MusicOn()
	{
		int iVar1;
		Wardraft_CargoPlane_TabletSettings_c *pWVar2;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		if (Wardraft_CargoPlane_TabletSettings.musicOn < 0) {
			iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_music_on",1);
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			}
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			Wardraft_CargoPlane_TabletSettings.musicOn = (uint)(iVar1 == 1);
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar2);
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		}
		return pWVar2.static_fields.musicOn == 1;
	}

	public static void set_MusicOn(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
		}
		Wardraft_CargoPlane_TabletSettings.musicOn = (uint)value;
		UnityEngine_PlayerPrefs.SetInt("wd_music_on",(uint)value);
		if (pcRam0000000005e1ac40 == (code *)0x0) {
			pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam0000000005e1ac40)();
		return;
	}

	public static float Get(TabletSettings.Channel c)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar2;
		System_Single_array *pSVar3;
		System_String_array *pSVar4;
		System_Single_array *pSVar5;
		float fVar6;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
		pSVar5 = pWVar2.values;
		if (pSVar5 == null) goto LAB_02703fb8;
		if ((uint)pSVar5.Length <= (uint)c) goto LAB_02703fbc;
		if (pSVar5[c] < 0.0) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				pSVar5 = pWVar2.values;
			}
			pSVar4 = pWVar2.Keys;
			if (pSVar4 == null) goto LAB_02703fb8;
			if ((uint)pSVar4.Length <= (uint)c) goto LAB_02703fbc;
			pSVar3 = pWVar2.Defaults;
			if (pSVar3 == null) goto LAB_02703fb8;
			if ((uint)pSVar3.Length <= (uint)c) goto LAB_02703fbc;
			fVar6 = UnityEngine_PlayerPrefs.GetFloat(pSVar4[c],pSVar3[c]);
			bVar1 = fVar6 < 0.0;
			if (1.0 < fVar6) {
				fVar6 = 1.0;
			}
			if (bVar1) {
				fVar6 = 0.0;
			}
			if (pSVar5 == null) goto LAB_02703fb8;
			if ((uint)pSVar5.Length <= (uint)c) goto LAB_02703fbc;
			pSVar5[c] = fVar6;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_TabletSettings.values;
		if (pSVar5 != null) {
			if ((uint)c < (uint)pSVar5.Length) {
				return pSVar5[c];
			}
		LAB_02703fbc:
			ThrowIndexOutOfRangeException();
		}
		LAB_02703fb8:
		ThrowNullReferenceException();
	}

	public static void Set(TabletSettings.Channel c, float v, bool save)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		System_Single_array *pSVar4;
		System_String_array *pSVar5;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar6;
		System_String_o *pSVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float extraout_s0;
		float fVar11;

		if (v < 0.0) {
			v = 0.0;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		pSVar4 = Wardraft_CargoPlane_TabletSettings.values;
		if (pSVar4 == null) {
		LAB_027040c0:
			ThrowNullReferenceException();
		}
		if ((uint)pSVar4.Length <= (uint)c) {
		LAB_027040c4:
			ThrowIndexOutOfRangeException();
		}
		pSVar4[c] = v;
		if (save) {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			}
			pSVar5 = pWVar2.static_fields.Keys;
			if (pSVar5 == null) goto LAB_027040c0;
			if ((uint)pSVar5.Length <= (uint)c) goto LAB_027040c4;
			UnityEngine_PlayerPrefs.SetFloat(pSVar5[c],v);
			UnityEngine_PlayerPrefs.Save();
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		}
		if ((pWVar2._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_AudioMix.get_Mixer();
		pMVar3 = extraout_x1;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			pMVar3 = extraout_x1_00;
		}
		fVar9 = Wardraft_CargoPlane_TabletSettings.Get(c,pMVar3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			if (c != 0) {
				return;
			}
		LAB_027041ac:
			if (pcRam0000000005e19700 == (code *)0x0) {
				pcRam0000000005e19700 = (code *)func_0x026009d0(&UNK_01186aa8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19700)(fVar9);
			return;
		}
		pMVar3 = extraout_x1_01;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_02;
		}
		Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
		if (c == 0) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			if (pWVar6.haveMaster == false) goto LAB_027041ac;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			}
			fVar10 = pWVar6.masterBase;
			if (fVar9 <= 0.0001) {
				fVar9 = -80.0;
			}
			else {
				fVar9 = (float)func_0x05699bb0(fVar9);
				fVar9 = fVar9 * 20.0;
			}
			if (x != null) {
				fVar10 = fVar10 + fVar9;
				pSVar7 = "WD_Master";
				if (fVar10 <= -80.0) {
					fVar10 = -80.0;
				}
				goto LAB_02704460;
			}
		}
		else {
			if (c != 2) {
				if (c != 1) {
					return;
				}
				fVar10 = (float)func_0x05699bb0(fVar9);
				fVar10 = fVar10 * 20.0;
				uVar8 = 0;
				if (fVar9 <= 0.0001) {
					fVar10 = -80.0;
				}
				do {
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					if (pWVar6.SfxParams == null) goto LAB_02704480;
					if ((long)(int)pWVar6.SfxParams.Length <= (long)uVar8) {
						return;
					}
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					pSVar4 = pWVar6.sfxBase;
					if (pSVar4 == null) goto LAB_02704480;
					if ((uint)pSVar4.Length <= uVar8) goto LAB_02704484;
					if ((uint)ABS(pSVar4[uVar8]) < 0x7f800001) {
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						pSVar5 = pWVar6.SfxParams;
						if (pSVar5 == null) goto LAB_02704480;
						if ((uint)pSVar5.Length <= uVar8) {
		LAB_02704484:
							ThrowIndexOutOfRangeException();
						}
						pSVar4 = pWVar6.sfxBase;
						if (pSVar4 == null) goto LAB_02704480;
						if ((uint)pSVar4.Length <= uVar8) goto LAB_02704484;
						pSVar7 = pSVar5[uVar8];
						fVar11 = pSVar4[uVar8];
						fVar9 = 1.0;
						if (uVar8 != 2) {
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
							}
							fVar9 = pWVar6.loadGate;
						}
						pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						fVar9 = Wardraft_CargoPlane_TabletSettings.Gated(fVar11 + fVar10,fVar9,pWVar2);
						if (x == null) goto LAB_02704480;
						UnityEngine_Audio_AudioMixer.SetFloat(x,pSVar7,fVar9);
					}
					uVar8 = uVar8 + 1;
				} while( true );
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			if (0x7f800000 < (uint)ABS(pWVar6.voiceBase)) {
				return;
			}
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			}
			fVar10 = pWVar6.voiceBase;
			if (fVar9 <= 0.0001) {
				fVar9 = -80.0;
			}
			else {
				pWVar2 = func_0x05699bb0(fVar9);
				fVar9 = extraout_s0 * 20.0;
			}
			fVar10 = Wardraft_CargoPlane_TabletSettings.Gated(fVar10 + fVar9,pWVar6.loadGate,pWVar2);
			pSVar7 = "WD_Voice";
			if (x != null) {
		LAB_02704460:
				if (pcRam0000000005e198f8 == (code *)0x0) {
					pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam0000000005e198f8)(fVar10,x,pSVar7);
				return;
			}
		}
		LAB_02704480:
		ThrowNullReferenceException();
	}

	public static void ReloadFromPrefs()
	{
		ulonglong uVar1;
		Wardraft_CargoPlane_TabletSettings_c *pWVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		System_Single_array *pSVar3;
		int c;
		ulong uVar4;

		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
		uVar4 = 0;
		while( true ) {
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				in_x1 = extraout_x1_00;
			}
			pSVar3 = pWVar2.static_fields.values;
			if (pSVar3 == null) break;
			uVar1 = pSVar3.Length;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
				in_x1 = extraout_x1_01;
			}
			if ((long)(int)uVar1 <= (long)uVar4) {
				pWVar2.static_fields.musicOn = -1;
				c = 0;
				while( true ) {
					if ((pWVar2._2).cctor_finished == 0) {
						func_0x02600b6c();
						in_x1 = extraout_x1_02;
					}
					Wardraft_CargoPlane_TabletSettings.Apply(c,in_x1);
					if (c == 3) break;
					c = c + 1;
					pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					in_x1 = extraout_x1_03;
				}
				return;
			}
			pSVar3 = pWVar2.static_fields.values;
			if (pSVar3 == null) break;
			pSVar3[uVar4] = -1.0;
			uVar4 = uVar4 + 1;
		}
		ThrowNullReferenceException();
	}

	public static void Save()
	{
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar1;
		System_Single_array *pSVar2;
		System_String_array *pSVar3;
		ulong uVar4;

		uVar4 = 0;
		do {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar1 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			if (pWVar1.Keys == null) {
		LAB_0270471c:
				ThrowNullReferenceException();
			}
			if ((long)(int)pWVar1.Keys.Length <= (long)uVar4) {
				if (pcRam0000000005e1ac40 == (code *)0x0) {
					pcRam0000000005e1ac40 = (code *)func_0x026009d0(&UNK_011614a8 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
				}
				(*pcRam0000000005e1ac40)();
				return;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar1 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			}
			pSVar2 = pWVar1.values;
			if (pSVar2 == null) goto LAB_0270471c;
			if ((uint)pSVar2.Length <= uVar4) goto LAB_02704720;
			if (0.0 <= pSVar2[uVar4]) {
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar1 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				}
				pSVar3 = pWVar1.Keys;
				if (pSVar3 == null) goto LAB_0270471c;
				if ((uint)pSVar3.Length <= uVar4) {
		LAB_02704720:
					ThrowIndexOutOfRangeException();
				}
				pSVar2 = pWVar1.values;
				if (pSVar2 == null) goto LAB_0270471c;
				if ((uint)pSVar2.Length <= uVar4) goto LAB_02704720;
				UnityEngine_PlayerPrefs.SetFloat(pSVar3[uVar4],pSVar2[uVar4]);
			}
			uVar4 = uVar4 + 1;
		} while( true );
	}

	public static float get_Music()
	{
		bool bVar1;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar2;
		System_Single_array *pSVar3;
		System_String_array *pSVar4;
		System_Single_array *pSVar5;
		float fVar6;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
		pSVar5 = pWVar2.values;
		if (pSVar5 == null) goto LAB_02703fb8;
		if ((uint)pSVar5.Length < 4) goto LAB_02703fbc;
		if (pSVar5[3] < 0.0) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				pSVar5 = pWVar2.values;
			}
			pSVar4 = pWVar2.Keys;
			if (pSVar4 == null) goto LAB_02703fb8;
			if ((uint)pSVar4.Length < 4) goto LAB_02703fbc;
			pSVar3 = pWVar2.Defaults;
			if (pSVar3 == null) goto LAB_02703fb8;
			if ((uint)pSVar3.Length < 4) goto LAB_02703fbc;
			fVar6 = UnityEngine_PlayerPrefs.GetFloat(pSVar4[3],pSVar3[3]);
			bVar1 = fVar6 < 0.0;
			if (1.0 < fVar6) {
				fVar6 = 1.0;
			}
			if (bVar1) {
				fVar6 = 0.0;
			}
			if (pSVar5 == null) goto LAB_02703fb8;
			if ((uint)pSVar5.Length < 4) goto LAB_02703fbc;
			pSVar5[3] = fVar6;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_TabletSettings.values;
		if (pSVar5 != null) {
			if (3 < (uint)pSVar5.Length) {
				return pSVar5[3];
			}
		LAB_02703fbc:
			ThrowIndexOutOfRangeException();
		}
		LAB_02703fb8:
		ThrowNullReferenceException();
	}

	public static bool get_MicOn()
	{
		bool bVar1;

		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_Voice_VoiceSelfMute.get_Muted();
		return (bool)(~bVar1 & 1);
	}

	public static void set_MicOn(bool value)
	{
		char cVar1;
		bool bVar2;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *net;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceTransmitGate_o *this;
		Photon_Voice_Unity_Recorder_o **ppPVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;

		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceSelfMute_TypeInfo,method);
		}
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Voice_VoiceSelfMute.cached = ~(uint)value & 1;
		UnityEngine_PlayerPrefs.SetInt("wd_self_mute",~(uint)value & 1);
		UnityEngine_PlayerPrefs.Save();
		this = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_02 = 0x0;
		bVar3 = UnityEngine_Object.op_Inequality(this,null);
		if (!bVar3) {
			return;
		}
		method_01 = extraout_x1_01;
		net = Wardraft_Voice_VoiceTransmitGate.get_Network(this,method_01);
		if (net != this.subscribed) {
			Wardraft_Voice_VoiceTransmitGate.Subscribe(this,net,method_02);
		}
		pWVar10 = this.State;
		if ((net == null) || (net._LocalDead_k__BackingField == false))
		{
			method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
			if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		}
		else {
			bVar3 = true;
		}
		if (pWVar10 != null) {
			pWVar10._Blocked_k__BackingField = bVar3;
			ppPVar9 = &this.recorder;
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				pPVar11 =  UnityEngine_Component.GetComponent<object>(this,  Method_UnityEngine_Component_GetComponent<Recorder>__);
				this.recorder = pPVar11;
				func_0x026009b8(ppPVar9,pPVar11);
			}
			pPVar11 = *ppPVar9;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(pPVar11,null);
			if (bVar3) {
				return;
			}
			pPVar11 = this.recorder;
			if ((pPVar11 != null) && (pWVar10 = this.State, pWVar10 != null)) {
				bVar3 = pPVar11.transmitEnabled;
				cVar1 = bVar3;
				if (pWVar10.initialized == false) {
					pWVar10._Wanted_k__BackingField = bVar3;
					pWVar10.initialized = true;
				}
				else if (pWVar10.lastApplied == bVar3) {
					cVar1 = pWVar10._Wanted_k__BackingField;
				}
				else {
					pWVar10._Wanted_k__BackingField = bVar3;
				}
				if (cVar1 == '\0') {
					fVar12 = 0.0;
					pWVar10.lastApplied = false;
					if (bVar3 != false) {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,false);
					}
				}
				else {
					bVar2 = pWVar10._Blocked_k__BackingField;
					pWVar10.lastApplied = (bool)(bVar2 ^ 1);
					if ((bVar3 != false) == (bVar2 == false)) {
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
					}
					else {
						Photon_Voice_Unity_Recorder.set_TransmitEnabled(pPVar11,bVar2 == false);
						fVar12 = 0.0;
						if (bVar2 != false) goto LAB_029c1cc0;
						pPVar11 = *ppPVar9;
						if (pPVar11 == null) goto LAB_029c1c34;
					}
					fVar12 = 0.0;
					if ((pPVar11.recordingEnabled != false) && (pPVar4 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar11), pPVar4 != null)) {
						lVar6 = *(long *)pPVar4;
						uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
						if (uVar7 != 0) {
							piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar8 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar5 = (undefined8 *)(lVar6 + (long)*piVar8 * 0x10 + 0x138);
									goto LAB_029c1cb0;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						puVar5 = (undefined8 *) func_0x025e35b8(pPVar4,Photon_Voice_AudioUtil_ILevelMeter_TypeInfo,0);
		LAB_029c1cb0:
						fVar12 = (float)(*(code *)*puVar5)(pPVar4,puVar5[1]);
					}
				}
		LAB_029c1cc0:
				if ((Wardraft_Voice_VoiceActivity_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Voice_VoiceActivity.LocalLevel = fVar12;
				return;
			}
		}
		LAB_029c1c34:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void ApplyAtStart()
	{
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int c;

		c = 0;
		do {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				in_x1 = extraout_x1_00;
			}
			Wardraft_CargoPlane_TabletSettings.Apply(c,in_x1);
			c = c + 1;
			in_x1 = extraout_x1_01;
		} while (c != 4);
		return;
	}

	private static float Db(float v)
	{
		float fVar1;

		if (v <= 0.0001) {
			fVar1 = -80.0;
		}
		else {
			fVar1 = (float)func_0x05699bb0();
			fVar1 = fVar1 * 20.0;
		}
		return fVar1;
	}

	private static void ReadBases(AudioMixer m)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar2;
		System_String_array *pSVar3;
		System_Single_array *pSVar4;
		long lVar5;
		long lVar6;
		ulong uVar7;

		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
		if (pWVar2.basesRead != false) {
			return;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo,method);
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
		}
		pWVar2.basesRead = true;
		if (m == null) {
		LAB_02704aa4:
			ThrowNullReferenceException();
		}
		bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(m,"WD_Master",&pWVar2.masterBase);
		pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
		pWVar2.haveMaster = bVar1;
		bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(m,"WD_Voice",&pWVar2.voiceBase);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_TabletSettings.voiceBase = NAN;
		}
		lVar5 = 4;
		lVar6 = 0x20;
		while( true ) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			pSVar3 = pWVar2.SfxParams;
			if (pSVar3 == null) goto LAB_02704aa4;
			uVar7 = lVar5 - 4;
			if ((long)(int)pSVar3.Length <= (long)uVar7) {
				return;
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				pSVar3 = pWVar2.SfxParams;
				if (pSVar3 == null) goto LAB_02704aa4;
			}
			if ((uint)pSVar3.Length <= uVar7) break;
			pSVar4 = pWVar2.sfxBase;
			if (pSVar4 == null) goto LAB_02704aa4;
			if ((uint)pSVar4.Length <= uVar7) break;
			bVar1 = UnityEngine_Audio_AudioMixer.GetFloat(m,pSVar3[lVar5 + -4], (float *)((long)pSVar4.m_Items + lVar6 + -0x20));
			if (!bVar1) {
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_CargoPlane_TabletSettings.sfxBase;
				if (pSVar4 == null) goto LAB_02704aa4;
				if ((uint)pSVar4.Length <= uVar7) break;
				*(undefined4 *)((long)pSVar4.m_Items + lVar6 + -0x20) = 0x7fc00000;
			}
			lVar5 = lVar5 + 1;
			lVar6 = lVar6 + 4;
		}
		ThrowIndexOutOfRangeException();
	}

	public static float get_LoadGate()
	{
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_TabletSettings.loadGate;
	}

	private static float Gated(float db, float gate)
	{
		float fVar1;
		undefined4 in_register_00005024;

		if (gate <= 0.0001) {
			fVar1 = -80.0;
		}
		else {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar1 = (float)func_0x05699bb0(CONCAT44(in_register_00005024,gate));
			fVar1 = fVar1 * 20.0 + db;
			if (fVar1 <= -80.0) {
				fVar1 = -80.0;
			}
		}
		return fVar1;
	}

	public static void SetLoadGate(float k)
	{
		System_String_o *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar3;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar4;
		float extraout_s0;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		if (k < 0.0) {
			k = 0.0;
		}
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_04;
		}
		fVar8 = Wardraft_CargoPlane_TabletSettings.loadGate;
		fVar6 = ABS(fVar8);
		fVar7 = ABS(k);
		if (ABS(k) <= fVar6) {
			fVar7 = fVar6;
		}
		fVar5 = UnityEngine_Mathf.Epsilon * 8.0;
		fVar6 = fVar7 * 1e-06;
		if (fVar7 * 1e-06 <= fVar5) {
			fVar6 = fVar5;
		}
		if (fVar6 <= ABS(fVar8 - k)) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				in_x1 = extraout_x1_06;
			}
			Wardraft_CargoPlane_TabletSettings.loadGate = k;
			Wardraft_CargoPlane_TabletSettings.Apply(1,in_x1);
			if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Audio_AudioMix.get_Mixer();
			pMVar3 = extraout_x1;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
				pMVar3 = extraout_x1_00;
			}
			fVar8 = Wardraft_CargoPlane_TabletSettings.Get(2,pMVar3);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar2) {
				pMVar3 = extraout_x1_01;
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar3 = extraout_x1_02;
				}
				Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
				if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
				if ((uint)ABS(pWVar4.voiceBase) < 0x7f800001) {
					method_00 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
						pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					fVar7 = pWVar4.voiceBase;
					if (fVar8 <= 0.0001) {
						fVar8 = -80.0;
					}
					else {
						method_00 = func_0x05699bb0(fVar8);
						fVar8 = extraout_s0 * 20.0;
					}
					fVar8 = Wardraft_CargoPlane_TabletSettings.Gated(fVar7 + fVar8,pWVar4.loadGate,method_00);
					pSVar1 = "WD_Voice";
					if (pcRam0000000005e198f8 == (code *)0x0) {
						pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam0000000005e198f8)(fVar8,x,pSVar1);
					return;
				}
			}
			return;
		}
		return;
	}

	public static void Apply(TabletSettings.Channel c)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		Wardraft_CargoPlane_TabletSettings_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar3;
		Wardraft_CargoPlane_TabletSettings_StaticFields *pWVar4;
		System_Single_array *pSVar5;
		System_String_array *pSVar6;
		System_String_o *pSVar7;
		ulong uVar8;
		float fVar9;
		float fVar10;
		float extraout_s0;
		float fVar11;

		if ((Wardraft_Audio_AudioMix_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioMix_TypeInfo,method);
		}
		x = Wardraft_Audio_AudioMix.get_Mixer();
		pMVar3 = extraout_x1_00;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_TabletSettings_TypeInfo);
			pMVar3 = extraout_x1_01;
		}
		fVar9 = Wardraft_CargoPlane_TabletSettings.Get(c,pMVar3);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			if (c != 0) {
				return;
			}
		LAB_027041ac:
			if (pcRam0000000005e19700 == (code *)0x0) {
				pcRam0000000005e19700 = (code *)func_0x026009d0(&UNK_01186aa8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
			}
			(*pcRam0000000005e19700)(fVar9);
			return;
		}
		pMVar3 = extraout_x1_02;
		if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar3 = extraout_x1_03;
		}
		Wardraft_CargoPlane_TabletSettings.ReadBases(x,pMVar3);
		if (c == 0) {
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			if (pWVar4.haveMaster == false) goto LAB_027041ac;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			}
			fVar10 = pWVar4.masterBase;
			if (fVar9 <= 0.0001) {
				fVar9 = -80.0;
			}
			else {
				fVar9 = (float)func_0x05699bb0(fVar9);
				fVar9 = fVar9 * 20.0;
			}
			if (x != null) {
				fVar10 = fVar10 + fVar9;
				pSVar7 = "WD_Master";
				if (fVar10 <= -80.0) {
					fVar10 = -80.0;
				}
				goto LAB_02704460;
			}
		}
		else {
			if (c != 2) {
				if (c != 1) {
					return;
				}
				fVar10 = (float)func_0x05699bb0(fVar9);
				fVar10 = fVar10 * 20.0;
				uVar8 = 0;
				if (fVar9 <= 0.0001) {
					fVar10 = -80.0;
				}
				do {
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					if (pWVar4.SfxParams == null) goto LAB_02704480;
					if ((long)(int)pWVar4.SfxParams.Length <= (long)uVar8) {
						return;
					}
					if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
					}
					pSVar5 = pWVar4.sfxBase;
					if (pSVar5 == null) goto LAB_02704480;
					if ((uint)pSVar5.Length <= uVar8) goto LAB_02704484;
					if ((uint)ABS(pSVar5[uVar8]) < 0x7f800001) {
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
						}
						pSVar6 = pWVar4.SfxParams;
						if (pSVar6 == null) goto LAB_02704480;
						if ((uint)pSVar6.Length <= uVar8) {
		LAB_02704484:
							ThrowIndexOutOfRangeException();
						}
						pSVar5 = pWVar4.sfxBase;
						if (pSVar5 == null) goto LAB_02704480;
						if ((uint)pSVar5.Length <= uVar8) goto LAB_02704484;
						pSVar7 = pSVar6[uVar8];
						fVar11 = pSVar5[uVar8];
						fVar9 = 1.0;
						if (uVar8 != 2) {
							if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
							}
							fVar9 = pWVar4.loadGate;
						}
						pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
						if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						fVar9 = Wardraft_CargoPlane_TabletSettings.Gated(fVar11 + fVar10,fVar9,pWVar2);
						if (x == null) goto LAB_02704480;
						UnityEngine_Audio_AudioMixer.SetFloat(x,pSVar7,fVar9);
					}
					uVar8 = uVar8 + 1;
				} while( true );
			}
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			if (0x7f800000 < (uint)ABS(pWVar4.voiceBase)) {
				return;
			}
			pWVar2 = Wardraft_CargoPlane_TabletSettings_TypeInfo;
			if ((Wardraft_CargoPlane_TabletSettings_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
				pWVar4 = Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields;
			}
			fVar10 = pWVar4.voiceBase;
			if (fVar9 <= 0.0001) {
				fVar9 = -80.0;
			}
			else {
				pWVar2 = func_0x05699bb0(fVar9);
				fVar9 = extraout_s0 * 20.0;
			}
			fVar10 = Wardraft_CargoPlane_TabletSettings.Gated(fVar10 + fVar9,pWVar4.loadGate,pWVar2);
			pSVar7 = "WD_Voice";
			if (x != null) {
		LAB_02704460:
				if (pcRam0000000005e198f8 == (code *)0x0) {
					pcRam0000000005e198f8 = (code *)func_0x026009d0(&UNK_0117142e /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam0000000005e198f8)(fVar10,x,pSVar7);
				return;
			}
		}
		LAB_02704480:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		System_String_array *pSVar1;
		System_Single_array *pSVar2;
		System_Single_array **ppSVar3;
		System_String_array **ppSVar4;

		pSVar1 = func_0x02600adc(string___TypeInfo,4);
		if (pSVar1 != null) {
			if ((int)pSVar1.Length != 0) {
				pSVar1[0] = "wd_vol_master";
				func_0x026009b8(pSVar1.m_Items);
				if (1 < (uint)pSVar1.Length) {
					pSVar1[1] = "wd_vol_sfx";
					func_0x026009b8(pSVar1.m_Items + 1);
					if (2 < (uint)pSVar1.Length) {
						pSVar1[2] = "wd_vol_voice";
						func_0x026009b8(pSVar1.m_Items + 2);
						if (3 < (uint)pSVar1.Length) {
							pSVar1[3] = "wd_music_vol";
							func_0x026009b8();
							Wardraft_CargoPlane_TabletSettings.Keys = pSVar1;
							func_0x026009b8(Wardraft_CargoPlane_TabletSettings_TypeInfo.static_fields,pSVar1);
							pSVar2 = func_0x02600adc(float___TypeInfo,4);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar2, _Field_<PrivateImplementationDetails>_909318D85A8BD4FDB9A07FCC165D30E26DD52D71179725F1FE683852EF64F99C);
							ppSVar3 = &Wardraft_CargoPlane_TabletSettings.Defaults;
							*ppSVar3 = pSVar2;
							func_0x026009b8(ppSVar3,pSVar2);
							pSVar2 = func_0x02600adc(float___TypeInfo,4);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pSVar2, _Field_<PrivateImplementationDetails>_E74125E44E9343A83C86395EC81731B98F9AEFBE35B61529FE730DE3C82A8AAB);
							ppSVar3 = &Wardraft_CargoPlane_TabletSettings.values;
							*ppSVar3 = pSVar2;
							func_0x026009b8(ppSVar3,pSVar2);
							Wardraft_CargoPlane_TabletSettings.musicOn = -1;
							pSVar1 = func_0x02600adc(string___TypeInfo,4);
							if (pSVar1 == null) goto LAB_02704fdc;
							if ((int)pSVar1.Length != 0) {
								pSVar1[0] = "WD_Guns";
								func_0x026009b8(pSVar1.m_Items);
								if (1 < (uint)pSVar1.Length) {
									pSVar1[1] = "WD_Impacts";
									func_0x026009b8(pSVar1.m_Items + 1);
									if (2 < (uint)pSVar1.Length) {
										pSVar1[2] = "WD_UI";
										func_0x026009b8(pSVar1.m_Items + 2);
										if (3 < (uint)pSVar1.Length) {
											pSVar1[3] = "WD_Ambience";
											func_0x026009b8();
											ppSVar4 = &Wardraft_CargoPlane_TabletSettings.SfxParams;
											*ppSVar4 = pSVar1;
											func_0x026009b8(ppSVar4,pSVar1);
											pSVar2 = func_0x02600adc(float___TypeInfo,4);
											ppSVar3 = &Wardraft_CargoPlane_TabletSettings.sfxBase;
											*ppSVar3 = pSVar2;
											func_0x026009b8(ppSVar3,pSVar2);
											Wardraft_CargoPlane_TabletSettings.loadGate = 1.0;
											return;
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
		LAB_02704fdc:
		ThrowNullReferenceException();
	}
}

