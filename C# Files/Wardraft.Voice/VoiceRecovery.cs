// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Voice
[RequireComponent(typeof(Recorder))]
[DefaultExecutionOrder(1001)]
public sealed class VoiceRecovery : MonoBehaviour // TypeDefIndex: 184
{
	// Fields
	[CompilerGenerated]
	private static VoiceRecovery <Main>k__BackingField; // 0x0
	public static int Restarts; // 0x8
	public static int SilentRestarts; // 0xC
	public static int ResumeRestarts; // 0x10
	public static int WantedFixes; // 0x14
	public static int LiveSeconds; // 0x18
	public static string LastReason; // 0x20
	public static float SilenceSeconds; // 0x28
	public static float MinRestartGap; // 0x2C
	private static int silenceWatch; // 0x30
	private Recorder recorder; // 0x20
	private float nextCheck; // 0x28
	private float silentSince; // 0x2C
	private float lastRestart; // 0x30
	private float lastRestartReal; // 0x34
	private float resumeAt; // 0x38
	private float backstopAt; // 0x3C
	private bool away; // 0x40
	public static int SpeakerRestarts; // 0x34
	public static int StormMerged; // 0x38
	public static int MicBusyEpisodes; // 0x3C
	public static int BusySkipped; // 0x40
	[CompilerGenerated]
	private static bool <MicBusy>k__BackingField; // 0x44
	public const float MinRestartSpacing = 1.5;
	private float pendingRestartAt; // 0x44
	private string pendingRestartWhy; // 0x48
	private float nextBusyCheck; // 0x50
	private bool lastCallMode; // 0x54
	public static int CallModeChanges; // 0x48
	public static bool LegacyAnyTime; // 0x4C
	public static bool TestForceSilence; // 0x4D
	public static float MaxSilentDefer; // 0x50
	public static int SilentDeferred; // 0x54
	private float deferredSince; // 0x58
	public static Func<bool> CalmOverride; // 0x58

	// Properties
	public static VoiceRecovery Main { get; set; }
	public static bool SilenceWatch { get; set; }
	public static bool MicBusy { get; set; }

	// Methods

	[CompilerGenerated]
	public static VoiceRecovery get_Main()
	{
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(VoiceRecovery value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
		}
		Wardraft_Voice_VoiceRecovery._Main_k__BackingField = value;
		pWVar4 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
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

	public static bool get_SilenceWatch()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Voice_VoiceRecovery_c *pWVar3;
		uint uVar4;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Voice_VoiceRecovery_TypeInfo;
		if (Wardraft_Voice_VoiceRecovery.silenceWatch < 0) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_platform();
			if (iVar2 == 0xb) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Application.get_isEditor();
				uVar4 = ~(uint)bVar1 & 1;
			}
			else {
				uVar4 = 0;
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Voice_VoiceRecovery_TypeInfo;
			Wardraft_Voice_VoiceRecovery.silenceWatch = uVar4;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Voice_VoiceRecovery_TypeInfo;
		}
		return pWVar3.static_fields.silenceWatch == 1;
	}

	public static void set_SilenceWatch(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
		}
		Wardraft_Voice_VoiceRecovery.silenceWatch = (uint)value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void AutoAdd()
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *this;
		UnityEngine_Component_o *__this_00;
		uint uVar4;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(true, Method_UnityEngine_Object_FindObjectsOfType<Recorder>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					__this_00 = pSVar3[(int)uVar4];
					if (__this_00 == null) goto LAB_029bf584;
					x =  UnityEngine_Component.GetComponent<object>(__this_00,  Method_UnityEngine_Component_GetComponent<VoiceRecovery>__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						this = UnityEngine_Component.get_gameObject(__this_00);
						if (this == null) goto LAB_029bf584;
						UnityEngine_GameObject.AddComponent<object>(this, Method_UnityEngine_GameObject_AddComponent<VoiceRecovery>__);
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return;
		}
		LAB_029bf584:
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		bool bVar1;
		int iVar2;
		Photon_Voice_Unity_Recorder_o *pPVar3;
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler_o *__this_00;
		System_Action_string__o *value;
		Wardraft_Voice_VoiceRecovery_o *x;

		pPVar3 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Recorder>__);
		this.recorder = pPVar3;
		func_0x026009b8();
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Voice_VoiceRecovery._Main_k__BackingField = this;
			func_0x026009b8(Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields,this);
		}
		__this_00 =  func_0x02600c80(UnityEngine_AudioSettings_AudioConfigurationChangeHandler_TypeInfo);
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler.ctor(__this_00,this, (longlong)Method_Wardraft_Voice_VoiceRecovery_OnAudioConfig__);
		UnityEngine_AudioSettings.add_OnAudioConfigurationChanged(__this_00);
		value = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Voice_VoiceRecovery_OnOutputReset__,null);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioRecovery.add_OutputReset(value);
		pPVar3 = this.recorder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pPVar3,null);
		if (!bVar1) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Application.get_isEditor();
			if (!bVar1) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = UnityEngine_Application.get_platform();
				if (iVar2 == 0xb) {
					if (this.recorder.sourceType == 0) {
						UnityEngine_Microphone.GetDeviceCaps(0x0,(int *)&stack0xffffffffffffffcc, (int *)&stack0xffffffffffffffc8);
					}
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler_o *__this_00;
		System_Action_string__o *value;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Voice_VoiceRecovery_o *x;

		__this_00 =  func_0x02600c80(UnityEngine_AudioSettings_AudioConfigurationChangeHandler_TypeInfo, method);
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler.ctor(__this_00,this, (longlong)Method_Wardraft_Voice_VoiceRecovery_OnAudioConfig__);
		UnityEngine_AudioSettings.remove_OnAudioConfigurationChanged(__this_00);
		value = func_0x02600c80(System_Action<string>_TypeInfo);
		System_Action<object>.ctor(value,this, (longlong)Method_Wardraft_Voice_VoiceRecovery_OnOutputReset__,null);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioRecovery.remove_OutputReset(value);
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Voice_VoiceRecovery._Main_k__BackingField = 0x0;
			pWVar4 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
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
		return;
	}

	private void OnAudioConfig(bool deviceWasChanged)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		pSVar2 = "audio route changed";
		if (!deviceWasChanged) {
			return;
		}
		fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
		this.resumeAt = fVar9 + 0.6;
		fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
		this.backstopAt = fVar9 + 3.6;
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar1 = &Wardraft_Voice_VoiceRecovery.LastReason;
		*ppSVar1 = pSVar2;
		func_0x026009b8(ppSVar1,pSVar2);
		pSVar2 = System_String.Concat("[VoiceRecovery] ",pSVar2,": the microphone will be restarted");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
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
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
		return;
	}

	[CompilerGenerated]
	public static bool get_MicBusy()
	{
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Voice_VoiceRecovery._MicBusy_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MicBusy(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
		}
		Wardraft_Voice_VoiceRecovery._MicBusy_k__BackingField = value;
		return;
	}

	private void OnOutputReset(string why)
	{
		uint uVar1;
		bool bVar2;
		System_Object_array *pSVar3;
		Il2CppObject *arg1;
		System_String_o *message;
		ulong uVar4;
		Photon_Voice_Unity_Speaker_o *__this_00;
		ulong uVar5;
		int iStack_44;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = UnityEngine_Object.FindObjectsOfType<object>(Method_UnityEngine_Object_FindObjectsOfType<Speaker>__);
		if (pSVar3 != null) {
			if (0 < (int)pSVar3.Length) {
				uVar5 = 0;
				uVar4 = pSVar3.Length & 0xffffffff;
				do {
					__this_00 = pSVar3[uVar5];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
					if (bVar2) {
						if (__this_00 == null) goto LAB_029c02c0;
						Photon_Voice_Unity_Speaker.RestartPlayback(__this_00);
						if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Voice_VoiceRecovery.SpeakerRestarts = Wardraft_Voice_VoiceRecovery.SpeakerRestarts + 1;
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = (ulong)uVar1;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar1);
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_44 = Wardraft_Voice_VoiceRecovery.SpeakerRestarts;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_44);
			message = System_String.Format("[Audio] voice restarted after the output re-open ({0}): {1} speaker restarts so far, mic in 0.6 s",why,arg1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
			Wardraft_Voice_VoiceRecovery.ScheduleResume(this,"audio output re-opened",arg1);
			return;
		}
		LAB_029c02c0:
		ThrowNullReferenceException();
	}

	private void MatchMicRate()
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		System_Array_o *array;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o *message;
		undefined8 uVar6;
		MethodInfo *extraout_x1;
		uint uVar7;
		Photon_Voice_Unity_Recorder_o *x;
		int iStack_48;
		int iStack_44;
		int iStack_40;
		int iStack_3c;
		int aiStack_38 [2];

		aiStack_38[0] = 0;
		aiStack_38[1] = 0;
		x = this.recorder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar2) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Application.get_isEditor();
			if (!bVar2) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar3 = UnityEngine_Application.get_platform();
				if (iVar3 == 0xb) {
					if (this.recorder.sourceType == 0) {
						UnityEngine_Microphone.GetDeviceCaps(0x0,aiStack_38 + 1,aiStack_38);
						if (0 < aiStack_38[0]) {
							array = func_0x02600adc(int___TypeInfo,5);
							System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(array, _Field_<PrivateImplementationDetails>_4C860430D71AD1A40D50027B2886DBB49C7B57B89FF9EE42D2E955B353F6BC68);
							uVar1 = *(uint *)(array + 0x18);
							if (0 < (int)uVar1) {
								uVar7 = 0;
								do {
									iVar3 = *(int *)(array + (long)(int)uVar7 * 4 + 0x20);
									if (iVar3 <= aiStack_38[0]) {
										if (iVar3 < 1) {
											return;
										}
										if (this.recorder.samplingRate <= iVar3) {
											return;
										}
										args = func_0x02600adc(object___TypeInfo,4);
										iStack_3c = aiStack_38[1];
										pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_3c);
										args[0] = pIVar4;
										func_0x026009b8(args.m_Items,pIVar4);
										iStack_40 = aiStack_38[0];
										pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_40);
										args[1] = pIVar4;
										func_0x026009b8(args.m_Items + 1,pIVar4);
										iStack_44 = this.recorder.samplingRate;
										pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_44);
										args[2] = pIVar4;
										func_0x026009b8(args.m_Items + 2,pIVar4);
										iStack_48 = iVar3;
										pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_48);
										args[3] = pIVar4;
										func_0x026009b8(args.m_Items + 3,pIVar4);
										message = System_String.Format("[Audio] voice: mic supports {0}-{1} Hz, encoder rate {2} -> {3}",args);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										UnityEngine_Debug.Log(message);
										if (this.recorder != null) {
											Photon_Voice_Unity_Recorder.set_SamplingRate(this.recorder,iVar3);
											return;
										}
										ThrowNullReferenceException();
									}
									uVar7 = uVar7 + 1;
								} while (uVar1 != uVar7);
							}
						}
					}
				}
			}
		}
		return;
	}

	private void CheckMicBusy()
	{
		bool bVar1;
		bool bVar2;
		undefined2 uVar3;
		Wardraft_Voice_VoiceRecovery_c *pWVar4;
		bool bVar5;
		System_String_o **ppSVar6;
		Il2CppObject *arg0;
		System_String_o *pSVar7;
		undefined8 *puVar8;
		undefined8 uVar9;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *in_x2;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar10;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		UnityEngine_ILogger_o *pUVar15;
		float fVar16;
		undefined8 uVar17;
		undefined8 uStack_68;
		undefined8 uStack_60;
		byte bStack_58;
		byte bStack_57;
		undefined2 uStack_56;

		fVar16 = UnityEngine_Time.get_unscaledTime();
		if (this.nextBusyCheck <= fVar16) {
			fVar16 = UnityEngine_Time.get_unscaledTime();
			this.nextBusyCheck = fVar16 + 1.0;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar10 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
			uVar9._0_4_ = (pWVar10._LastDevice_k__BackingField).nativeRate;
			uVar9._4_4_ = (pWVar10._LastDevice_k__BackingField).burst;
			uVar17._0_4_ = (pWVar10._LastDevice_k__BackingField).mode;
			uVar17._4_4_ = (pWVar10._LastDevice_k__BackingField).recorders;
			bVar1 = (pWVar10._LastDevice_k__BackingField).ourCaptureSilenced;
			bVar2 = (pWVar10._LastDevice_k__BackingField).valid;
			uVar3 = *(undefined2 *)&(pWVar10._LastDevice_k__BackingField).field_0x12;
			if ((bVar2 & 1U) == 0) {
				if (this.lastCallMode == false) {
					bVar5 = false;
				}
				else {
					bVar5 = false;
					this.lastCallMode = false;
				}
			}
			else {
				bVar5 = Wardraft_Audio_AudioDevice.IsCallMode((undefined4)uVar17);
				if (this.lastCallMode != bVar5) {
					this.lastCallMode = bVar5;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Voice_VoiceRecovery.CallModeChanges = Wardraft_Voice_VoiceRecovery.CallModeChanges + 1;
					ppSVar6 = &"a call app started (mic kept, restarted on the new route)";
					if (!bVar5) {
						ppSVar6 = &"the call ended";
					}
					Wardraft_Voice_VoiceRecovery.ScheduleResume(this,*ppSVar6,in_x2);
				}
				bVar5 = (bool)(bVar1 & 1);
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (bVar5 != (Wardraft_Voice_VoiceRecovery._MicBusy_k__BackingField != false)) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Voice_VoiceRecovery_TypeInfo;
				pWVar11 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				pWVar11._MicBusy_k__BackingField = bVar5;
				if (bVar5 == false) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[Audio] mic free again: restarting the microphone.");
					pSVar7 = "mic free again";
					fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
					this.resumeAt = fVar16 + 0.6;
					fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
					this.backstopAt = fVar16 + 3.6;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_Voice_VoiceRecovery.LastReason;
					*ppSVar6 = pSVar7;
					func_0x026009b8(ppSVar6,pSVar7);
					pSVar7 = System_String.Concat("[VoiceRecovery] ",pSVar7,": the microphone will be restarted");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					uVar9 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar9 = extraout_x1_00;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar15 = UnityEngine_Debug.s_Logger;
					lVar12 = *(long *)pUVar15;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar14 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar8 = (undefined8 *)(lVar12 + (long)(*piVar14 + 3) * 0x10 + 0x138);
								goto LAB_05438b74;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(pUVar15,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar8)(pUVar15,3,pSVar7,puVar8[1]);
					return;
				}
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar11 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				}
				pWVar11.MicBusyEpisodes = pWVar11.MicBusyEpisodes + 1;
				uStack_68 = uVar9;
				uStack_60 = uVar17;
				bStack_58 = bVar1;
				bStack_57 = bVar2;
				uStack_56 = uVar3;
				arg0 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,&uStack_68);
				pSVar7 = System_String.Format("[Audio] mic in use by another app ({0}): voice chat paused for us, game audio unaffected; no mic restarts until it is free.",arg0);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar7);
				if ((Wardraft_Loading_NetNotice_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Loading_NetNotice.Show("MIC IN USE BY ANOTHER APP",5.0);
			}
		}
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		if (paused) {
			this.away = true;
		}
		else if (this.away != false) {
			this.away = false;
			pSVar2 = "app resumed";
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			this.resumeAt = fVar9 + 0.6;
			fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
			this.backstopAt = fVar9 + 3.6;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar1 = &Wardraft_Voice_VoiceRecovery.LastReason;
			*ppSVar1 = pSVar2;
			func_0x026009b8(ppSVar1,pSVar2);
			pSVar2 = System_String.Concat("[VoiceRecovery] ",pSVar2,": the microphone will be restarted");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar4 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar4 = extraout_x1_00;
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
						puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
			return;
		}
		return;
	}

	private void OnApplicationFocus(bool focus)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		if (focus) {
			if (this.away != false) {
				this.away = false;
				pSVar2 = "focus back";
				fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
				this.resumeAt = fVar9 + 0.6;
				fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
				this.backstopAt = fVar9 + 3.6;
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar1 = &Wardraft_Voice_VoiceRecovery.LastReason;
				*ppSVar1 = pSVar2;
				func_0x026009b8(ppSVar1,pSVar2);
				pSVar2 = System_String.Concat("[VoiceRecovery] ",pSVar2,": the microphone will be restarted");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				uVar4 = 0;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					uVar4 = extraout_x1_00;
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
							puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
							goto LAB_05438b74;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
				(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
				return;
			}
		}
		else {
			this.away = true;
		}
		return;
	}

	public static void TestResume()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceRecovery_o *pWVar9;
		UnityEngine_ILogger_o *pUVar10;
		float fVar11;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = "test resume";
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar9.resumeAt = fVar11 + 0.6;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar9.backstopAt = fVar11 + 3.6;
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Voice_VoiceRecovery.LastReason;
		*ppSVar2 = pSVar3;
		func_0x026009b8(ppSVar2,pSVar3);
		pSVar3 = System_String.Concat("[VoiceRecovery] ",pSVar3,": the microphone will be restarted");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar6 = *(long *)pUVar10;
		uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar7 != 0) {
			piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar10,3,pSVar3,puVar4[1]);
		return;
	}

	public static void RequestRestart(string why)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_String_o *pSVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceRecovery_o *pWVar9;
		UnityEngine_ILogger_o *pUVar10;
		float fVar11;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar9.resumeAt = fVar11 + 0.6;
		fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
		pWVar9.backstopAt = fVar11 + 3.6;
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Voice_VoiceRecovery.LastReason;
		*ppSVar2 = why;
		func_0x026009b8(ppSVar2,why);
		pSVar3 = System_String.Concat("[VoiceRecovery] ",why,": the microphone will be restarted");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar5 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar5 = extraout_x1_04;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar6 = *(long *)pUVar10;
		uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar7 != 0) {
			piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar7 = uVar7 - 1;
				piVar8 = piVar8 + 4;
			} while (uVar7 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar10,3,pSVar3,puVar4[1]);
		return;
	}

	private void ScheduleResume(string why)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
		this.resumeAt = fVar9 + 0.6;
		fVar9 = UnityEngine_Time.get_realtimeSinceStartup();
		this.backstopAt = fVar9 + 3.6;
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar1 = &Wardraft_Voice_VoiceRecovery.LastReason;
		*ppSVar1 = why;
		func_0x026009b8(ppSVar1,why);
		pSVar2 = System_String.Concat("[VoiceRecovery] ",why,": the microphone will be restarted");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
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
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
		return;
	}

	private bool ShouldSend()
	{
		bool bVar1;
		Wardraft_Voice_VoiceSelfMute_c *method_00;
		MethodInfo *extraout_x1;
		Wardraft_Voice_VoiceTransmitGate_o *x;

		x = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
		method_00 = Wardraft_Voice_VoiceSelfMute_TypeInfo;
		if ((Wardraft_Voice_VoiceSelfMute_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Voice_VoiceSelfMute.get_Muted(method_00);
		if (bVar1) {
		LAB_029c0b04:
			bVar1 = false;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x.State._Blocked_k__BackingField != false) goto LAB_029c0b04;
			}
			bVar1 = true;
		}
		return bVar1;
	}

	public static void TestRestart(string why)
	{
		bool bVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar4;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Voice_VoiceRecovery_o *pWVar9;
		UnityEngine_ILogger_o *pUVar10;
		Photon_Voice_Unity_Recorder_o *pPVar11;
		float fVar12;
		float fVar13;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Voice_VoiceRecovery_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar1) {
			return;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Voice_VoiceRecovery._Main_k__BackingField;
		pPVar11 = pWVar9.recorder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pPVar11,null);
		if (!bVar1) {
			fVar12 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar13 = pWVar9.lastRestartReal;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (1.5 <= fVar12 - fVar13) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				if (pWVar5._MicBusy_k__BackingField == false) {
					pPVar11 = pWVar9.recorder;
					pWVar9.lastRestartReal = fVar12;
					pWVar9.pendingRestartAt = -1.0;
					if (pPVar11.recordingEnabled == false) {
						Photon_Voice_Unity_Recorder.set_RecordingEnabled(pPVar11,true);
					}
					else {
						Photon_Voice_Unity_Recorder.RestartRecording(pPVar11);
					}
					fVar12 = UnityEngine_Time.get_unscaledTime();
					pWVar9.lastRestart = fVar12;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Voice_VoiceRecovery.Restarts = Wardraft_Voice_VoiceRecovery.Restarts + 1;
					pWVar9.silentSince = -1.0;
					pSVar2 = System_String.Concat("[VoiceRecovery] microphone restarted (",why,")");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					uVar4 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar4 = extraout_x1_04;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar10 = UnityEngine_Debug.s_Logger;
					lVar6 = *(long *)pUVar10;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar3 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
								goto LAB_05438b74;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar3 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar3)(pUVar10,3,pSVar2,puVar3[1]);
					return;
				}
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				}
				pWVar5.BusySkipped = pWVar5.BusySkipped + 1;
			}
			else {
				Wardraft_Voice_VoiceRecovery.StormMerged = Wardraft_Voice_VoiceRecovery.StormMerged + 1;
				pWVar9.pendingRestartWhy = why;
				func_0x026009b8(&pWVar9.pendingRestartWhy,why);
				if (pWVar9.pendingRestartAt < 0.0) {
					pWVar9.pendingRestartAt = pWVar9.lastRestartReal + 1.5;
				}
			}
		}
		return;
	}

	private void Restart(string why)
	{
		bool bVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		UnityEngine_ILogger_o *pUVar9;
		Photon_Voice_Unity_Recorder_o *pPVar10;
		float fVar11;
		float fVar12;

		pPVar10 = this.recorder;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pPVar10,null);
		if (!bVar1) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar12 = this.lastRestartReal;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (1.5 <= fVar11 - fVar12) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				if (pWVar5._MicBusy_k__BackingField == false) {
					pPVar10 = this.recorder;
					this.lastRestartReal = fVar11;
					this.pendingRestartAt = -1.0;
					if (pPVar10.recordingEnabled == false) {
						Photon_Voice_Unity_Recorder.set_RecordingEnabled(pPVar10,true);
					}
					else {
						Photon_Voice_Unity_Recorder.RestartRecording(pPVar10);
					}
					fVar11 = UnityEngine_Time.get_unscaledTime();
					this.lastRestart = fVar11;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Voice_VoiceRecovery.Restarts = Wardraft_Voice_VoiceRecovery.Restarts + 1;
					this.silentSince = -1.0;
					pSVar2 = System_String.Concat("[VoiceRecovery] microphone restarted (",why,")");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					uVar4 = 0;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						uVar4 = extraout_x1_00;
					}
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pUVar9 = UnityEngine_Debug.s_Logger;
					lVar6 = *(long *)pUVar9;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
								puVar3 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x138);
								goto LAB_05438b74;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar3 = (undefined8 *)func_0x025e35b8(pUVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
					(*(code *)*puVar3)(pUVar9,3,pSVar2,puVar3[1]);
					return;
				}
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
				}
				pWVar5.BusySkipped = pWVar5.BusySkipped + 1;
			}
			else {
				Wardraft_Voice_VoiceRecovery.StormMerged = Wardraft_Voice_VoiceRecovery.StormMerged + 1;
				this.pendingRestartWhy = why;
				func_0x026009b8(&this.pendingRestartWhy,why);
				if (this.pendingRestartAt < 0.0) {
					this.pendingRestartAt = this.lastRestartReal + 1.5;
				}
			}
		}
		return;
	}

	private void Update()
	{
		bool bVar1;
		bool calm;
		System_String_o *pSVar2;
		Wardraft_Voice_VoiceRecovery_o *extraout_x0;
		Wardraft_Voice_VoiceRecovery_o *extraout_x0_00;
		Wardraft_Voice_VoiceRecovery_o *__this_00;
		Wardraft_Voice_VoiceRecovery_o *__this_01;
		Photon_Voice_AudioUtil_ILevelMeter_o *pPVar3;
		undefined8 *puVar4;
		Wardraft_Voice_VoiceRecovery_c *pWVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		MethodInfo *pMVar8;
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar9;
		Wardraft_Voice_VoiceTransmitState_o *pWVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Photon_Voice_Unity_Recorder_o **ppPVar14;
		Photon_Voice_Unity_Recorder_o *pPVar15;
		Wardraft_Voice_VoiceTransmitGate_o *x;
		float fVar16;
		float fVar17;
		float fStack_44;

		fStack_44 = 0.0;
		ppPVar14 = &this.recorder;
		pPVar15 = *ppPVar14;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		pMVar8 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(pPVar15,null);
		if (bVar1) {
			pPVar15 =  UnityEngine_Component.GetComponent<object>(this, Method_UnityEngine_Component_GetComponent<Recorder>__);
			this.recorder = pPVar15;
			func_0x026009b8(ppPVar14,pPVar15);
			pPVar15 = this.recorder;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar8 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pPVar15,null);
			if (bVar1) {
				return;
			}
		}
		fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
		pMVar7 = extraout_x1_00;
		if ((0.0 < this.pendingRestartAt) && (this.pendingRestartAt <= fVar16)) {
			this.pendingRestartAt = -1.0;
			pMVar8 = 0x0;
			pSVar2 = System_String.Concat(this.pendingRestartWhy," (merged)");
			Wardraft_Voice_VoiceRecovery.Restart(this,pSVar2,pMVar8);
			pMVar7 = extraout_x1_01;
		}
		Wardraft_Voice_VoiceRecovery.CheckMicBusy(this,pMVar7);
		__this_00 = extraout_x0;
		pMVar7 = extraout_x1_02;
		if ((0.0 < this.resumeAt) && (this.resumeAt <= fVar16)) {
			this.resumeAt = -1.0;
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
			pWVar9.ResumeRestarts = pWVar9.ResumeRestarts + 1;
			Wardraft_Voice_VoiceRecovery.Restart(this,pWVar9.LastReason,pMVar8);
			__this_00 = extraout_x0_00;
			pMVar7 = extraout_x1_03;
		}
		if ((0.0 < this.backstopAt) && (this.backstopAt <= fVar16)) {
			this.backstopAt = -1.0;
			bVar1 = Wardraft_Voice_VoiceRecovery.ShouldSend(__this_00,pMVar7);
			if (bVar1) {
				if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = 0x0;
				pSVar2 = System_String.Concat(Wardraft_Voice_VoiceRecovery.LastReason, ", backstop");
				Wardraft_Voice_VoiceRecovery.Restart(this,pSVar2,pMVar8);
			}
		}
		fVar16 = UnityEngine_Time.get_unscaledTime();
		if (fVar16 < this.nextCheck) {
			return;
		}
		this.nextCheck = fVar16 + 1.0;
		bVar1 = Wardraft_Voice_VoiceRecovery.ShouldSend(__this_01,method_00);
		if (bVar1) {
			x = Wardraft_Voice_VoiceTransmitGate._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if ((x == null) || (pWVar10 = x.State, pWVar10 == null)) goto LAB_029c1620;
				if (pWVar10._Wanted_k__BackingField == false) {
					pWVar10._Wanted_k__BackingField = true;
					pWVar10.initialized = true;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Voice_VoiceRecovery.WantedFixes = Wardraft_Voice_VoiceRecovery.WantedFixes + 1;
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[VoiceRecovery] transmit was off without a mute: back on");
				}
			}
			pPVar15 = *ppPVar14;
			if (pPVar15 == null) {
		LAB_029c1620:
				ThrowNullReferenceException();
			}
			if (pPVar15.transmitEnabled != false) {
				pSVar6 = "recording was off";
				if (pPVar15.recordingEnabled != false) {
					pPVar3 = Photon_Voice_Unity_Recorder.get_LevelMeter(pPVar15);
					if (pPVar3 == null) {
						fVar17 = 0.0;
					}
					else {
						lVar11 = *(long *)pPVar3;
						uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
						if (uVar12 != 0) {
							piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
							do {
								if (*(Photon_Voice_AudioUtil_ILevelMeter_c **)(piVar13 + -2) == Photon_Voice_AudioUtil_ILevelMeter_TypeInfo) {
									puVar4 = (undefined8 *)(lVar11 + (long)(*piVar13 + 1) * 0x10 + 0x138);
									goto LAB_029c1370;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pSVar2 = 0x1;
						puVar4 = (undefined8 *)func_0x025e35b8(pPVar3);
		LAB_029c1370:
						fVar17 = (float)(*(code *)*puVar4)(pPVar3,puVar4[1]);
					}
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Voice_VoiceRecovery.TestForceSilence != false) {
						fVar17 = 0.0;
					}
					if (0.0 < fVar17) {
						this.silentSince = -1.0;
						if (this.recorder != null) {
							bVar1 = Photon_Voice_Unity_Recorder.get_IsCurrentlyTransmitting(this.recorder);
							if (fVar17 <= 0.002) {
								return;
							}
							if (!bVar1) {
								return;
							}
							if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Voice_VoiceRecovery.LiveSeconds = Wardraft_Voice_VoiceRecovery.LiveSeconds + 1;
							return;
						}
						goto LAB_029c1620;
					}
					pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					bVar1 = Wardraft_Voice_VoiceRecovery.get_SilenceWatch(pWVar5);
					if (!bVar1) {
						return;
					}
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo;
					pWVar9 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
					if (pWVar9._MicBusy_k__BackingField != false) goto LAB_029c14b4;
					fVar17 = this.silentSince;
					if (this.silentSince < 0.0) {
						this.silentSince = fVar16;
						fVar17 = fVar16;
					}
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar9 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
						pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo;
					}
					if (fVar16 - fVar17 < pWVar9.SilenceSeconds) {
						return;
					}
					fVar17 = this.lastRestart;
					if ((pWVar5._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar9 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
						pWVar5 = Wardraft_Voice_VoiceRecovery_TypeInfo;
					}
					if (fVar16 - fVar17 < pWVar9.MinRestartGap) {
						return;
					}
					if (this.deferredSince < 0.0) {
						this.deferredSince = fVar16;
					}
					if ((pWVar5._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
						pWVar9 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
					}
					bVar1 = pWVar9.LegacyAnyTime;
					calm = Wardraft_Voice_VoiceRecovery.CalmMoment(pWVar5);
					bVar1 = Wardraft_Voice_VoiceRecovery.SilentRestartNow(bVar1,calm,fVar16 - this.deferredSince,pSVar2);
					if (!bVar1) {
						if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Voice_VoiceRecovery.SilentDeferred = Wardraft_Voice_VoiceRecovery.SilentDeferred + 1;
						return;
					}
					this.deferredSince = -1.0;
					if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Voice_VoiceRecovery.SilentRestarts = Wardraft_Voice_VoiceRecovery.SilentRestarts + 1;
					fStack_44 = fVar16 - this.silentSince;
					pSVar6 = System_Single.ToString(fStack_44,&fStack_44, "F0");
					pSVar2 = " s";
					pSVar6 = System_String.Concat("pure silence from the mic for ",pSVar6," s");
				}
				Wardraft_Voice_VoiceRecovery.Restart(this,pSVar6,pSVar2);
				return;
			}
		}
		LAB_029c14b4:
		this.silentSince = -1.0;
		return;
	}

	public static bool SilentRestartNow(bool legacy, bool calm, float waited)
	{
		bool bVar1;

		bVar1 = true;
		if ((!legacy) && (!calm)) {
			if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Voice_VoiceRecovery.MaxSilentDefer <= waited;
		}
		return bVar1;
	}

	public static bool CalmMoment()
	{
		undefined1 uVar1;
		bool bVar2;
		System_Func_bool__o *pSVar3;
		Wardraft_Combat_CombatNetwork_o *pWVar4;
		Wardraft_Match_MatchDirector_o *x;

		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Voice_VoiceRecovery.CalmOverride;
		if (pSVar3 == null) {
			bVar2 = Wardraft_Maps_MapState.get_NoDamage();
			if (!bVar2) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if ((pWVar4 != null) && (pWVar4._LocalDead_k__BackingField == false)) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					x = Wardraft_Match_MatchDirector._Instance_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (!bVar2) {
						return false;
					}
					if (x != null) {
						return x._Phase_k__BackingField != 2;
					}
		LAB_029c1830:
					ThrowNullReferenceException();
				}
			}
			return true;
		}
		if ((Wardraft_Voice_VoiceRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pSVar3 = Wardraft_Voice_VoiceRecovery.CalmOverride;
			if (pSVar3 == null) goto LAB_029c1830;
		}
		uVar1 = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
		return (bool)uVar1;
	}

	public void .ctor()
	{
		this.backstopAt = -1.0;
		this.pendingRestartAt = -1.0;
		this.lastRestartReal = -100.0;
		this.resumeAt = -1.0;
		this.silentSince = -1.0;
		this.lastRestart = -100.0;
		this.deferredSince = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Voice_VoiceRecovery_StaticFields *pWVar1;

		Wardraft_Voice_VoiceRecovery.LastReason = "";
		func_0x026009b8();
		pWVar1 = Wardraft_Voice_VoiceRecovery_TypeInfo.static_fields;
		pWVar1.SilenceSeconds = 30.0;
		pWVar1.MinRestartGap = 60.0;
		pWVar1.silenceWatch = -1;
		pWVar1.MaxSilentDefer = 600.0;
		return;
	}
}

