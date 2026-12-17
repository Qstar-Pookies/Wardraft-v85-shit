// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class AudioRecovery.<>c // TypeDefIndex: 1913
{
	// Fields
	public static readonly AudioRecovery.<>c <>9; // 0x0
	public static Func<string> <>9__126_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Audio_AudioRecovery___c_o *this;
		Wardraft_Audio_AudioRecovery___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Audio_AudioRecovery_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Audio_AudioRecovery_<>c.__9 = this;
		pWVar4 = Wardraft_Audio_AudioRecovery_<>c_TypeInfo.static_fields;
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

	internal string <TickRoutes>b__126_0()
	{
		uint uVar1;
		int port;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *str1;
		System_String_o *str2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		ulong uVar4;
		System_Int32_array *pSVar5;
		ulong uVar6;
		int aiStack_34 [3];

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
			method = extraout_x1_05;
		}
		aiStack_34[0] = 0;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		bVar2 = Wardraft_Audio_AudioRecovery.routeKnown;
		func_0x02600a90();
		if (bVar2 == false) {
			method_00 = extraout_x1_00;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			pSVar5 = Wardraft_Audio_AudioRecovery.Routes;
			if (0 < (int)pSVar5.Length) {
				uVar6 = 0;
				uVar4 = pSVar5.Length & 0xffffffff;
				do {
					port = pSVar5[uVar6];
					aiStack_34[0] = port;
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_02;
					}
					bVar2 = Wardraft_Audio_AudioRecovery.RouteAnswers(port,method_00);
					if (bVar2) {
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						func_0x02600a90();
						Wardraft_Audio_AudioRecovery.routeKnown = true;
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Loading_DeviceSetup.Text("KQ4FCgIV7eX1ucnUjtnVsL60traIitSUbCl8eH1EQBNKLjo7dg==");
						str1 = System_Int32.ToString((int)aiStack_34);
						str2 = Wardraft_Loading_DeviceSetup.Text("ekkdAR8L4fnh+MyHw9rY476+t7PP");
						pSVar3 = System_String.Concat(pSVar3,str1,str2);
						return pSVar3;
					}
					uVar1 = (uint)pSVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
					method_00 = extraout_x1_03;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
		}
		return 0x0;
	}

	internal bool <.cctor>b__131_0(AudioSource s)
	{
		byte bVar1;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (s == null) {
			bVar1 = 1;
		}
		else {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = FUN_05467298(s);
			bVar1 = bVar1 ^ 1;
		}
		return (bool)(bVar1 & 1);
	}
}

// Namespace: Wardraft.Audio
public sealed class AudioRecovery : MonoBehaviour // TypeDefIndex: 1914
{
	// Fields
	[CompilerGenerated]
	private static AudioRecovery <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Recoveries>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <LastReason>k__BackingField; // 0x10
	[CompilerGenerated]
	private static Action<string> OutputReset; // 0x18
	[CompilerGenerated]
	private static int <Coalesced>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <Escalation>k__BackingField; // 0x24
	[CompilerGenerated]
	private static string <LastConfigLine>k__BackingField; // 0x28
	[CompilerGenerated]
	private static AudioDevice.Snapshot <LastDevice>k__BackingField; // 0x30
	private const float StallSeconds = 0.75;
	private const float CheckEvery = 0.25;
	public const float MinResetGap = 2;
	public const int MaxResetsPerMinute = 6;
	private const float DevicePollSeconds = 5;
	private float nextWatchdog; // 0x20
	private float lastSlowReadLog; // 0x24
	[CompilerGenerated]
	private static float <LastDeviceReadMs>k__BackingField; // 0x44
	[CompilerGenerated]
	private static float <MaxDeviceReadMs>k__BackingField; // 0x48
	private const int LatePerSecond = 8;
	private const int LateSecondsInRow = 3;
	private const int MaxEscalation = 2;
	private double lastDsp; // 0x28
	private float lastDspAdvance; // 0x30
	private float nextCheck; // 0x34
	private float resumedAt; // 0x38
	private bool focused; // 0x3C
	private bool paused; // 0x3D
	private bool pendingReset; // 0x3E
	private float backoffUntil; // 0x40
	private float stallWindowStart; // 0x44
	private int stallResets; // 0x48
	private string pendingReason; // 0x50
	private readonly List<AudioSource> loops; // 0x58
	private int projectBuffer; // 0x60
	private int lastMode; // 0x64
	private float nextDevicePoll; // 0x68
	private float lastResetAt; // 0x6C
	private float resetWindowStart; // 0x70
	private float recheckAt; // 0x74
	private int resetsInWindow; // 0x78
	private bool resetting; // 0x7C
	private int lastLate; // 0x80
	private int lateRun; // 0x84
	private static int watchdog; // 0x4C
	public static bool TestIgnoreFocus; // 0x50
	public static bool TestNoMinuteCap; // 0x51
	private bool stormPending; // 0x88
	private string stormReason; // 0x90
	[CompilerGenerated]
	private static int <LastRequestedRate>k__BackingField; // 0x54
	[CompilerGenerated]
	private static int <LastRequestedBuffer>k__BackingField; // 0x58
	private int achievedRate; // 0x98
	private int achievedBuffer; // 0x9C
	private static readonly HashSet<AudioSource> tracked; // 0x60
	private static readonly Predicate<AudioSource> isGone; // 0x68
	private readonly List<AudioSource> playingLoops; // 0xA0
	private float nextSnapshot; // 0xA8
	private float nextPrune; // 0xAC
	private readonly List<AudioSource> verify; // 0xB0
	private float verifyAt; // 0xB8
	private float verifyAgainAt; // 0xBC
	[CompilerGenerated]
	private static int <LoopsReStarted>k__BackingField; // 0x70
	private static readonly int[] Routes; // 0x78
	private static bool routeKnown; // 0x80
	private readonly Random routeRandom; // 0xC0
	private float nextRoute; // 0xC8
	private Task<string> routeJob; // 0xD0

	// Properties
	public static AudioRecovery Instance { get; set; }
	public static int Recoveries { get; set; }
	public static string LastReason { get; set; }
	public static int Coalesced { get; set; }
	public static int Escalation { get; set; }
	public static string LastConfigLine { get; set; }
	public static AudioDevice.Snapshot LastDevice { get; set; }
	public static float LastDeviceReadMs { get; set; }
	public static float MaxDeviceReadMs { get; set; }
	public static bool WatchdogActive { get; set; }
	public static int ProjectBuffer { get; }
	public static int LastRequestedRate { get; set; }
	public static int LastRequestedBuffer { get; set; }
	public static int LoopsReStarted { get; set; }

	// Methods

	[CompilerGenerated]
	public static AudioRecovery get_Instance()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(AudioRecovery value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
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
	public static int get_Recoveries()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Recoveries(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastReason()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LastReason_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Audio_AudioRecovery._LastReason_k__BackingField;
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
	public static void add_OutputReset(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		a = Wardraft_Audio_AudioRecovery.OutputReset;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Audio_AudioRecovery.OutputReset, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_OutputReset(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		source = Wardraft_Audio_AudioRecovery.OutputReset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<string>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Audio_AudioRecovery.OutputReset, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static int get_Coalesced()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Coalesced(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Escalation()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Escalation(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastConfigLine()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LastConfigLine_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastConfigLine(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Audio_AudioRecovery._LastConfigLine_k__BackingField;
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
	public static AudioDevice.Snapshot get_LastDevice()
	{
		bool bVar1;
		undefined2 uVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar7;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		bVar1 = (pWVar7._LastDevice_k__BackingField).valid;
		uVar2 = *(undefined2 *)&(pWVar7._LastDevice_k__BackingField).field_0x12;
		iVar3 = (pWVar7._LastDevice_k__BackingField).mode;
		iVar4 = (pWVar7._LastDevice_k__BackingField).recorders;
		iVar5 = (pWVar7._LastDevice_k__BackingField).nativeRate;
		iVar6 = (pWVar7._LastDevice_k__BackingField).burst;
		__return_storage_ptr__.ourCaptureSilenced = (pWVar7._LastDevice_k__BackingField).ourCaptureSilenced;
		__return_storage_ptr__.valid = bVar1;
		*(undefined2 *)&__return_storage_ptr__.field_0x12 = uVar2;
		__return_storage_ptr__.mode = iVar3;
		__return_storage_ptr__.recorders = iVar4;
		__return_storage_ptr__.nativeRate = iVar5;
		__return_storage_ptr__.burst = iVar6;
		return;
	}

	[CompilerGenerated]
	private static void set_LastDevice(AudioDevice.Snapshot value)
	{
		bool bVar1;
		bool bVar2;
		undefined2 uVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		MethodInfo *extraout_x1;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar8;

		bVar1 = value.ourCaptureSilenced;
		bVar2 = value.valid;
		uVar3 = *(undefined2 *)&value.field_0x12;
		iVar4 = value.mode;
		iVar5 = value.recorders;
		iVar6 = value.nativeRate;
		iVar7 = value.burst;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		pWVar8 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar8._LastDevice_k__BackingField).ourCaptureSilenced = bVar1;
		(pWVar8._LastDevice_k__BackingField).valid = bVar2;
		*(undefined2 *)&(pWVar8._LastDevice_k__BackingField).field_0x12 = uVar3;
		(pWVar8._LastDevice_k__BackingField).mode = iVar4;
		(pWVar8._LastDevice_k__BackingField).recorders = iVar5;
		(pWVar8._LastDevice_k__BackingField).nativeRate = iVar6;
		(pWVar8._LastDevice_k__BackingField).burst = iVar7;
		return;
	}

	[CompilerGenerated]
	public static float get_LastDeviceReadMs()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LastDeviceReadMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastDeviceReadMs(float value)
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioRecovery._LastDeviceReadMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static float get_MaxDeviceReadMs()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._MaxDeviceReadMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MaxDeviceReadMs(float value)
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioRecovery._MaxDeviceReadMs_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		System_Type_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		long lVar6;
		longlong *plVar7;
		Wardraft_Audio_AudioRecovery_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[AudioRecovery]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<AudioRecovery>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<AudioRecovery>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02600a0c(&System_Type_TypeInfo);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
			if (plVar7 == (longlong *)0x0) {
				func_0x025e3510(pMVar1);
				plVar7 = *(longlong **)(pMVar1 + 0x38);
			}
		}
		handle.value = *plVar7;
		if ((System_Type_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = System_Type.GetTypeFromHandle(handle);
		uVar4 = FUN_054637c4(target,pSVar3,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4(lVar6);
		}
		lVar6 = func_0x02600b70(uVar4,lVar6);
		lVar8 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
			lVar8 = func_0x025e34b4(lVar8);
		}
		if ((lVar6 != 0) && (lVar5 = func_0x02600b70(lVar6,lVar8), lVar5 == 0)) {
			ThrowInvalidCastException(lVar6,lVar8);
		}
		return;
	}

	private void Awake()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler_o *__this_00;
		MethodInfo *method_00;
		Wardraft_Audio_AudioRecovery_c *pWVar6;
		System_Object_array *args;
		Il2CppObject *pIVar7;
		long lVar8;
		System_String_o *pSVar9;
		System_String_o **ppSVar10;
		undefined8 uVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar12;
		float fVar13;
		double dVar14;
		int iStack_ac;
		int iStack_a8;
		int iStack_a4;
		Wardraft_Audio_AudioDevice_Snapshot_o WStack_a0;
		Wardraft_Audio_AudioDevice_Snapshot_o WStack_80;
		int iStack_58;
		int iStack_54;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._Instance_k__BackingField = this;
		func_0x026009b8(Wardraft_Audio_AudioRecovery_TypeInfo.static_fields,this);
		__this_00 =  func_0x02600c80(UnityEngine_AudioSettings_AudioConfigurationChangeHandler_TypeInfo);
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler.ctor(__this_00,this, (longlong)Method_Wardraft_Audio_AudioRecovery_OnConfigChanged__);
		UnityEngine_AudioSettings.add_OnAudioConfigurationChanged(__this_00);
		dVar14 = UnityEngine_AudioSettings.get_dspTime();
		this.lastDsp = dVar14;
		fVar13 = UnityEngine_Time.get_unscaledTime();
		this.lastDspAdvance = fVar13;
		UnityEngine_AudioSettings.GetConfiguration(&WStack_80);
		uVar4 = WStack_80._16_4_;
		iVar1 = WStack_80.nativeRate;
		iVar2 = WStack_80.burst;
		iVar3 = WStack_80.recorders;
		this.projectBuffer = WStack_80.burst;
		Wardraft_Audio_AudioDevice.Read(&WStack_80,method_00);
		WStack_a0.mode = WStack_80.mode;
		WStack_a0.recorders = WStack_80.recorders;
		WStack_a0.nativeRate = WStack_80.nativeRate;
		WStack_a0.burst = WStack_80.burst;
		WStack_a0.ourCaptureSilenced = WStack_80.ourCaptureSilenced;
		WStack_a0.valid = WStack_80.valid;
		WStack_a0._18_2_ = WStack_80._18_2_;
		WStack_80.mode = WStack_a0.mode;
		WStack_80.recorders = WStack_a0.recorders;
		WStack_80.nativeRate = WStack_a0.nativeRate;
		WStack_80.burst = WStack_a0.burst;
		WStack_80.ourCaptureSilenced = WStack_a0.ourCaptureSilenced;
		WStack_80.valid = WStack_a0.valid;
		WStack_80._18_2_ = WStack_a0._18_2_;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_Audio_AudioRecovery_TypeInfo;
		pWVar12 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar12._LastDevice_k__BackingField).ourCaptureSilenced = WStack_80.ourCaptureSilenced;
		(pWVar12._LastDevice_k__BackingField).valid = WStack_80.valid;
		*(undefined2 *)&(pWVar12._LastDevice_k__BackingField).field_0x12 = WStack_80._18_2_;
		(pWVar12._LastDevice_k__BackingField).mode = WStack_80.mode;
		(pWVar12._LastDevice_k__BackingField).recorders = WStack_80.recorders;
		(pWVar12._LastDevice_k__BackingField).nativeRate = WStack_80.nativeRate;
		(pWVar12._LastDevice_k__BackingField).burst = WStack_80.burst;
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar6 = Wardraft_Audio_AudioRecovery_TypeInfo;
		}
		this.lastMode = (pWVar6.static_fields._LastDevice_k__BackingField).mode;
		args = func_0x02600adc(object___TypeInfo,6);
		iStack_54 = UnityEngine_AudioSettings.get_outputSampleRate();
		pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_54);
		if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_02c7ac88:
			uVar11 = func_0x02600cac();
			FUN_02600b5c(uVar11,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar7;
			func_0x026009b8(args.m_Items,pIVar7);
			iStack_58 = iVar2;
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_58);
			if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c7ac88;
			if (1 < (uint)args.Length) {
				args[1] = pIVar7;
				func_0x026009b8(args.m_Items + 1,pIVar7);
				iStack_a4 = iVar1;
				pIVar7 = func_0x02600b74(UnityEngine_AudioSpeakerMode_TypeInfo,&iStack_a4);
				if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c7ac88;
				if (2 < (uint)args.Length) {
					args[2] = pIVar7;
					func_0x026009b8(args.m_Items + 2,pIVar7);
					iStack_a8 = iVar3;
					pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_a8);
					if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c7ac88;
					if (3 < (uint)args.Length) {
						args[3] = pIVar7;
						func_0x026009b8(args.m_Items + 3,pIVar7);
						uVar5 = WStack_80._16_4_;
						WStack_80.ourCaptureSilenced = SUB41(uVar4,0);
						WStack_80.valid = SUB41(uVar4,1);
						WStack_80._18_2_ = SUB42(uVar4,2);
						iStack_ac._0_1_ = WStack_80.ourCaptureSilenced;
						iStack_ac._1_1_ = WStack_80.valid;
						iStack_ac._2_2_ = WStack_80._18_2_;
						WStack_80._16_4_ = uVar5;
						pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_ac);
						if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c7ac88;
						if (4 < (uint)args.Length) {
							args[4] = pIVar7;
							func_0x026009b8(args.m_Items + 4,pIVar7);
							if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar12 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
							WStack_80.ourCaptureSilenced = (pWVar12._LastDevice_k__BackingField).ourCaptureSilenced;
							WStack_80.valid = (pWVar12._LastDevice_k__BackingField).valid;
							WStack_80._18_2_ = *(undefined2 *)&(pWVar12._LastDevice_k__BackingField).field_0x12;
							WStack_80.mode = (pWVar12._LastDevice_k__BackingField).mode;
							WStack_80.recorders = (pWVar12._LastDevice_k__BackingField).recorders;
							WStack_80.nativeRate = (pWVar12._LastDevice_k__BackingField).nativeRate;
							WStack_80.burst = (pWVar12._LastDevice_k__BackingField).burst;
							pIVar7 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,&WStack_80);
							if ((pIVar7 != null) && (lVar8 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_02c7ac88;
							if (5 < (uint)args.Length) {
								args[5] = pIVar7;
								func_0x026009b8(args.m_Items + 5,pIVar7);
								pSVar9 = System_String.Format("[Audio] start: rate {0} Hz, buffer {1}, speakers {2}, voices {3}/{4}; device: {5}",args);
								if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppSVar10 = &Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
								*ppSVar10 = pSVar9;
								func_0x026009b8(ppSVar10,pSVar9);
								if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar9 = Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar9);
								fVar13 = UnityEngine_Time.get_realtimeSinceStartup();
								this.recheckAt = fVar13 + 0.5;
								if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								Wardraft_Audio_MasterLimiter.Ensure();
								return;
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler_o *__this_00;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Audio_AudioRecovery_o *x;

		__this_00 =  func_0x02600c80(UnityEngine_AudioSettings_AudioConfigurationChangeHandler_TypeInfo, method);
		UnityEngine_AudioSettings_AudioConfigurationChangeHandler.ctor(__this_00,this, (longlong)Method_Wardraft_Audio_AudioRecovery_OnConfigChanged__);
		UnityEngine_AudioSettings.remove_OnAudioConfigurationChanged(__this_00);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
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

	private void OnConfigChanged(bool deviceWasChanged)
	{
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		MethodInfo *method_00;
		System_Action_string__o *pSVar1;
		UnityEngine_AudioConfiguration_o UStack_50;
		int iStack_38;
		undefined1 auStack_34 [4];

		if (this.resetting == false) {
			auStack_34[0] = deviceWasChanged;
			arg0 = func_0x02600b74(bool_TypeInfo,auStack_34);
			iStack_38 = UnityEngine_AudioSettings.get_outputSampleRate();
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
			UnityEngine_AudioSettings.GetConfiguration(&UStack_50);
			UStack_50.speakerMode = UStack_50.dspBufferSize;
			arg2 = func_0x02600b74(int_TypeInfo,&UStack_50);
			message = System_String.Format("[Audio] configuration changed (device changed: {0}), rate now {1} Hz, buffer {2}.",arg0,arg1,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
			if (deviceWasChanged) {
				this.pendingReset = true;
				this.pendingReason = "output device / route changed";
				func_0x026009b8(&this.pendingReason);
			}
			else {
				Wardraft_Audio_AudioRecovery.RestartLoops(this,method_00);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar1 = Wardraft_Audio_AudioRecovery.OutputReset;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,"audio settings reset elsewhere",pSVar1.method);
				}
			}
		}
		return;
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		float fVar11;
		double dVar12;
		UnityEngine_AudioConfiguration_o UStack_58;
		int aiStack_44 [3];

		this.focused = hasFocus;
		pSVar4 = "focus back";
		if (hasFocus) {
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.resumedAt = fVar11;
			dVar12 = UnityEngine_AudioSettings.get_dspTime();
			this.lastDsp = dVar12;
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.lastDspAdvance = fVar11;
			this.lateRun = 0;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Audio_MasterLimiter.LateCallbacks;
			func_0x02600a90();
			this.lastLate = iVar1;
			bVar2 = UnityEngine_AudioListener.get_pause();
			if (bVar2) {
				UnityEngine_AudioListener.set_pause(false);
				pSVar3 = System_String.Concat("[Audio] Listener was paused (",pSVar4,"): un-paused.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
			fVar11 = UnityEngine_AudioListener.get_volume();
			if (fVar11 < 0.999) {
				UnityEngine_AudioListener.set_volume(1.0);
				pSVar3 = System_String.Concat("[Audio] Listener volume restored (",pSVar4,").");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			this.recheckAt = fVar11 + 0.7;
			aiStack_44[0] = UnityEngine_AudioSettings.get_outputSampleRate();
			arg1 = func_0x02600b74(int_TypeInfo,aiStack_44);
			UnityEngine_AudioSettings.GetConfiguration(&UStack_58);
			UStack_58.speakerMode = UStack_58.dspBufferSize;
			arg2 = func_0x02600b74(int_TypeInfo,&UStack_58);
			pSVar4 = System_String.Format("[Audio] {0}: rate {1} Hz, buffer {2}; device re-checked in 0.7 s.",pSVar4,arg1,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar4);
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = "[Audio] focus lost (Quest menu / overlay / another app): audio kept as is, checked on return.";
		uVar6 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar6 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar7 = *(long *)pUVar10;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar5)(pUVar10,3,pSVar4,puVar5[1]);
		return;
	}

	private void OnApplicationPause(bool isPaused)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		undefined8 uVar6;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;
		float fVar11;
		double dVar12;
		UnityEngine_AudioConfiguration_o UStack_58;
		int aiStack_44 [3];

		this.paused = isPaused;
		pSVar4 = "resumed";
		if (!isPaused) {
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.resumedAt = fVar11;
			dVar12 = UnityEngine_AudioSettings.get_dspTime();
			this.lastDsp = dVar12;
			fVar11 = UnityEngine_Time.get_unscaledTime();
			this.lastDspAdvance = fVar11;
			this.lateRun = 0;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Audio_MasterLimiter.LateCallbacks;
			func_0x02600a90();
			this.lastLate = iVar1;
			bVar2 = UnityEngine_AudioListener.get_pause();
			if (bVar2) {
				UnityEngine_AudioListener.set_pause(false);
				pSVar3 = System_String.Concat("[Audio] Listener was paused (",pSVar4,"): un-paused.");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
			fVar11 = UnityEngine_AudioListener.get_volume();
			if (fVar11 < 0.999) {
				UnityEngine_AudioListener.set_volume(1.0);
				pSVar3 = System_String.Concat("[Audio] Listener volume restored (",pSVar4,").");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar3);
			}
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			this.recheckAt = fVar11 + 0.7;
			aiStack_44[0] = UnityEngine_AudioSettings.get_outputSampleRate();
			arg1 = func_0x02600b74(int_TypeInfo,aiStack_44);
			UnityEngine_AudioSettings.GetConfiguration(&UStack_58);
			UStack_58.speakerMode = UStack_58.dspBufferSize;
			arg2 = func_0x02600b74(int_TypeInfo,&UStack_58);
			pSVar4 = System_String.Format("[Audio] {0}: rate {1} Hz, buffer {2}; device re-checked in 0.7 s.",pSVar4,arg1,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar4);
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = "[Audio] paused (headset off / sleep): checked on resume.";
		uVar6 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar6 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar7 = *(long *)pUVar10;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar5)(pUVar10,3,pSVar4,puVar5[1]);
		return;
	}

	private void Resume(string why)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		float fVar4;
		double dVar5;
		UnityEngine_AudioConfiguration_o UStack_58;
		int iStack_44;

		fVar4 = UnityEngine_Time.get_unscaledTime();
		this.resumedAt = fVar4;
		dVar5 = UnityEngine_AudioSettings.get_dspTime();
		this.lastDsp = dVar5;
		fVar4 = UnityEngine_Time.get_unscaledTime();
		this.lastDspAdvance = fVar4;
		this.lateRun = 0;
		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Audio_MasterLimiter.LateCallbacks;
		func_0x02600a90();
		this.lastLate = iVar1;
		bVar2 = UnityEngine_AudioListener.get_pause();
		if (bVar2) {
			UnityEngine_AudioListener.set_pause(false);
			pSVar3 = System_String.Concat("[Audio] Listener was paused (",why,"): un-paused.");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
		}
		fVar4 = UnityEngine_AudioListener.get_volume();
		if (fVar4 < 0.999) {
			UnityEngine_AudioListener.set_volume(1.0);
			pSVar3 = System_String.Concat("[Audio] Listener volume restored (",why,").");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
		}
		fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
		this.recheckAt = fVar4 + 0.7;
		iStack_44 = UnityEngine_AudioSettings.get_outputSampleRate();
		arg1 = func_0x02600b74(int_TypeInfo,&iStack_44);
		UnityEngine_AudioSettings.GetConfiguration(&UStack_58);
		UStack_58.speakerMode = UStack_58.dspBufferSize;
		arg2 = func_0x02600b74(int_TypeInfo,&UStack_58);
		pSVar3 = System_String.Format("[Audio] {0}: rate {1} Hz, buffer {2}; device re-checked in 0.7 s.",why,arg1,arg2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar3);
		return;
	}

	private void Update()
	{
		uint uVar1;
		int *piVar2;
		int projectBuffer;
		undefined1 auVar3 [4];
		int iVar4;
		bool bVar5;
		uint uVar6;
		int iVar7;
		longlong lVar8;
		longlong lVar9;
		System_String_o **ppSVar10;
		Wardraft_Audio_AudioRecovery_c *pWVar11;
		System_Object_array *args;
		long lVar12;
		Il2CppObject *pIVar13;
		System_String_o *pSVar14;
		Wardraft_Audio_MasterLimiter_o *__this_00;
		undefined8 uVar15;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		System_String_o *pSVar16;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar17;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		int iVar18;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar19;
		UnityEngine_AudioConfiguration_o *pUVar20;
		System_Action_string__o *pSVar21;
		undefined1 auVar22 [4];
		byte bVar23;
		int iVar24;
		int *piVar25;
		System_String_o *pSVar26;
		float fVar27;
		double dVar28;
		int iStack_fc;
		int iStack_f8;
		int iStack_f4;
		int iStack_f0;
		uint uStack_ec;
		UnityEngine_AudioConfiguration_o UStack_e8;
		UnityEngine_AudioConfiguration_o UStack_d0;
		uint uStack_b0;
		undefined1 uStack_ac;
		undefined1 auStack_a8 [4];
		int iStack_a4;
		int iStack_a0;
		uint uStack_9c;
		bool bStack_98;
		bool bStack_97;
		undefined2 uStack_96;
		UnityEngine_AudioConfiguration_o aUStack_90 [2];
		uint uStack_68;
		undefined1 uStack_64;

		fVar27 = UnityEngine_Time.get_realtimeSinceStartup();
		Wardraft_Audio_AudioRecovery.TickRoutes(this,method_00);
		Wardraft_Audio_AudioRecovery.VerifyLoops(this,method_01);
		if (this.pendingReset != false) {
			pSVar16 = this.pendingReason;
			this.pendingReset = false;
			aUStack_90[0].speakerMode = 0;
			aUStack_90[0].dspBufferSize = 0;
			aUStack_90[0].sampleRate = 0;
			aUStack_90[0].numRealVoices = 0;
			aUStack_90[0].numVirtualVoices = 0;
			uStack_64 = 0;
			uStack_68 = 0;
			fVar27 = UnityEngine_Time.get_realtimeSinceStartup();
			if (60.0 < fVar27 - this.resetWindowStart) {
				this.resetWindowStart = fVar27;
				this.resetsInWindow = 0;
			}
			if (fVar27 - this.lastResetAt < 2.0) {
		LAB_02c7c3d4:
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar18 = Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField = iVar18 + 1;
				if (this.stormPending == false) {
					this.stormReason = pSVar16;
					this.stormPending = true;
					func_0x026009b8(&this.stormReason,pSVar16);
				}
				return;
			}
			iVar18 = this.resetsInWindow;
			if (5 < iVar18) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Audio_AudioRecovery.TestNoMinuteCap == false) goto LAB_02c7c3d4;
				iVar18 = this.resetsInWindow;
			}
			pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			this.stormPending = false;
			this.lastResetAt = fVar27;
			this.resetsInWindow = iVar18 + 1;
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar18 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField = iVar18 + 1;
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			ppSVar10 = &pWVar11.static_fields._LastReason_k__BackingField;
			*ppSVar10 = pSVar16;
			func_0x026009b8(ppSVar10,pSVar16);
			Wardraft_Audio_AudioRecovery.CollectLoops(this,method_02);
			UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
			aUStack_90[0].numRealVoices = uStack_9c;
			aUStack_90[0].sampleRate = iStack_a0;
			aUStack_90[0].speakerMode = (int)auStack_a8;
			aUStack_90[0].dspBufferSize = iStack_a4;
			aUStack_90[0].numVirtualVoices = CONCAT22(uStack_96,CONCAT11(bStack_97,bStack_98));
			uVar6 = UnityEngine_AudioSettings.get_outputSampleRate();
			iVar4 = aUStack_90[0].dspBufferSize;
			Wardraft_Audio_AudioDevice.Read(auStack_a8,(ulong)uVar6);
			iVar18 = iStack_a4;
			auVar3 = auStack_a8;
			uStack_64 = bStack_98;
			uStack_68 = uStack_9c;
			uStack_b0 = uStack_9c;
			uStack_ac = bStack_98;
			auStack_a8 = (undefined1  [4])uStack_b0;
			iStack_a4 = CONCAT31(iStack_a4._1_3_,uStack_ac);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			pWVar19 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
			(pWVar19._LastDevice_k__BackingField).nativeRate = (int)auVar3;
			(pWVar19._LastDevice_k__BackingField).burst = iVar18;
			(pWVar19._LastDevice_k__BackingField).valid = bStack_97;
			*(undefined2 *)&(pWVar19._LastDevice_k__BackingField).field_0x12 = uStack_96;
			(pWVar19._LastDevice_k__BackingField).ourCaptureSilenced = iStack_a4._0_1_;
			(pWVar19._LastDevice_k__BackingField).mode = iStack_a0;
			(pWVar19._LastDevice_k__BackingField).recorders = (int)auStack_a8;
			if ((bStack_97 & 1U) == 0) {
				pUVar20 = aUStack_90;
				piVar25 = (int *)0x8;
				iVar7 = 0;
				auVar22 = (undefined1  [4])0;
				iVar24 = -1;
			}
			else {
				piVar25 = (int *)((ulong)aUStack_90 | 8);
				if ((iStack_a0 != this.lastMode) && (this.lastMode != -1)) {
					if ((pWVar11._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
					if (0 < Wardraft_Audio_AudioRecovery._Escalation_k__BackingField) {
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
						Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
						this.lateRun = 0;
					}
				}
				pUVar20 = 0x0;
				this.lastMode = iStack_a0;
				iVar7 = iVar18;
				auVar22 = auVar3;
				iVar24 = iStack_a0;
			}
			uVar1 = uVar6;
			if ((int)auVar22 - 16000U < 0x13881) {
				uVar1 = (uint)auVar22;
			}
			piVar2 = &pUVar20.sampleRate;
			if ((bStack_97 & 1U) != 0) {
				piVar2 = piVar25;
			}
			*piVar2 = uVar1;
			projectBuffer = this.projectBuffer;
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar7 = Wardraft_Audio_AudioDevice.ChooseBuffer(projectBuffer,iVar7,iVar24, Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField,in_x4);
			aUStack_90[0].dspBufferSize = iVar7;
			this.resetting = true;
			UStack_d0.numVirtualVoices = aUStack_90[0].numVirtualVoices;
			UStack_d0.sampleRate = aUStack_90[0].sampleRate;
			UStack_d0.numRealVoices = aUStack_90[0].numRealVoices;
			UStack_d0.speakerMode = aUStack_90[0].speakerMode;
			UStack_d0.dspBufferSize = iVar7;
			bVar5 = UnityEngine_AudioSettings.Reset(&UStack_d0);
			this.resetting = false;
			if (bVar5) {
				bVar5 = true;
			}
			else {
				UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
				UStack_e8.dspBufferSize = this.projectBuffer;
				this.resetting = true;
				UStack_e8.speakerMode = (int)auStack_a8;
				UStack_e8.sampleRate = uVar6;
				bVar5 = UnityEngine_AudioSettings.Reset(&UStack_e8);
				this.resetting = false;
			}
			UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
			iVar24 = iStack_a4;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			Wardraft_Audio_AudioRecovery._LastRequestedRate_k__BackingField = aUStack_90[0].sampleRate;
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			pWVar11.static_fields._LastRequestedBuffer_k__BackingField = iVar7;
			iVar7 = UnityEngine_AudioSettings.get_outputSampleRate();
			this.achievedRate = iVar7;
			this.achievedBuffer = iVar24;
			args = func_0x02600adc(object___TypeInfo,9);
			if (args == null) goto LAB_02c7cdc4;
			if ((pSVar16 != null) && (lVar12 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02c7cdb8:
				uVar15 = func_0x02600cac();
				FUN_02600b5c(uVar15,0);
			}
			if ((int)args.Length != 0) {
				args[0] = pSVar16;
				func_0x026009b8(args.m_Items,pSVar16);
				pSVar14 = "[Audio] output re-opened ({0}): {1}, rate {2} -> {3} Hz, buffer {4} -> {5}, mode {6}, {7} loops restarted, voice restart requested; device: {8}";
				ppSVar10 = &"ok";
				if (bVar5 == false) {
					ppSVar10 = &"FAILED";
				}
				pSVar26 = *ppSVar10;
				if ((pSVar26 != null) && (lVar12 = func_0x02600b70(pSVar26,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
				if (1 < (uint)args.Length) {
					args[1] = pSVar26;
					func_0x026009b8(args.m_Items + 1,pSVar26);
					uStack_ec = uVar6;
					pIVar13 = func_0x02600b74(int_TypeInfo,&uStack_ec);
					if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
					if (2 < (uint)args.Length) {
						args[2] = pIVar13;
						func_0x026009b8(args.m_Items + 2,pIVar13);
						iStack_f0 = UnityEngine_AudioSettings.get_outputSampleRate();
						pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_f0);
						if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
						if (3 < (uint)args.Length) {
							args[3] = pIVar13;
							func_0x026009b8(args.m_Items + 3,pIVar13);
							iStack_f4 = iVar4;
							pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_f4);
							if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
							if (4 < (uint)args.Length) {
								args[4] = pIVar13;
								func_0x026009b8(args.m_Items + 4,pIVar13);
								iStack_f8 = iVar24;
								pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_f8);
								if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
								if (5 < (uint)args.Length) {
									args[5] = pIVar13;
									func_0x026009b8(args.m_Items + 5,pIVar13);
									pSVar26 = Wardraft_Audio_AudioDevice.ModeName(iStack_a0,method_03);
									if ((pSVar26 != null) && (lVar12 = func_0x02600b70(pSVar26,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
									if (6 < (uint)args.Length) {
										args[6] = pSVar26;
										func_0x026009b8(args.m_Items + 6,pSVar26);
										if (this.loops == null) {
		LAB_02c7cdc4:
											ThrowNullReferenceException();
										}
										iStack_fc = this.loops._size;
										pIVar13 = func_0x02600b74(int_TypeInfo,&iStack_fc);
										if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
										if (7 < (uint)args.Length) {
											args[7] = pIVar13;
											func_0x026009b8(args.m_Items + 7,pIVar13);
											bStack_98 = (bool)uStack_64;
											uStack_9c = uStack_68;
											auStack_a8 = auVar3;
											iStack_a4 = iVar18;
											pIVar13 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo, auStack_a8);
											if ((pIVar13 != null) && (lVar12 = func_0x02600b70(pIVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7cdb8;
											if (8 < (uint)args.Length) {
												args[8] = pIVar13;
												func_0x026009b8(args.m_Items + 8,pIVar13);
												pSVar14 = System_String.Format(pSVar14,args);
												if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo);
												}
												if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												ppSVar10 = &Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
												*ppSVar10 = pSVar14;
												func_0x026009b8(ppSVar10,pSVar14);
												if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar14 = Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogWarning(pSVar14);
												dVar28 = UnityEngine_AudioSettings.get_dspTime();
												this.lastDsp = dVar28;
												fVar27 = UnityEngine_Time.get_unscaledTime();
												this.lastDspAdvance = fVar27;
												bVar5 = UnityEngine_AudioListener.get_pause();
												pMVar17 = extraout_x1_02;
												if (bVar5) {
													UnityEngine_AudioListener.set_pause(false);
													pMVar17 = extraout_x1_03;
												}
												Wardraft_Audio_AudioRecovery.RestartLoops(this,pMVar17);
												if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												__this_00 = Wardraft_Audio_MasterLimiter.Ensure();
												if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Object_TypeInfo);
												}
												bVar5 = UnityEngine_Object.op_Inequality(__this_00, 0x0);
												if (bVar5) {
													if (__this_00 == null) goto LAB_02c7cdc4;
													Wardraft_Audio_MasterLimiter.Configure(__this_00);
												}
												if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar21 = Wardraft_Audio_AudioRecovery.OutputReset;
												if (pSVar21 == null) {
													return;
												}
												(*(code *)pSVar21.invoke_impl)(pSVar21.method_code,pSVar16,pSVar21.method);
												return;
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
		pMVar17 = extraout_x1;
		if ((0.0 < this.recheckAt) && (this.recheckAt <= fVar27)) {
			this.recheckAt = -1.0;
			in_x2 = 0x1;
			Wardraft_Audio_AudioRecovery.CheckDevice(this,"re-check",true,true,in_x4);
			pMVar17 = extraout_x1_00;
		}
		if (this.focused == false) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar17 = extraout_x1_01;
			}
			if (Wardraft_Audio_AudioRecovery.TestIgnoreFocus == false) {
				bVar23 = 0;
				goto LAB_02c7b7c8;
			}
		}
		bVar23 = this.paused ^ 1;
		LAB_02c7b7c8:
		if ((this.nextWatchdog <= fVar27) && (this.nextWatchdog = fVar27 + 1.0, bVar23 != 0)) {
			Wardraft_Audio_AudioRecovery.Watchdog(this,pMVar17);
		}
		if (this.nextDevicePoll <= fVar27) {
			this.nextDevicePoll = fVar27 + 5.0;
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar8 = System_Diagnostics_Stopwatch.GetTimestamp();
			in_x2 = 0x0;
			Wardraft_Audio_AudioRecovery.CheckDevice(this,"poll",false,bVar23 != 0,in_x4);
			lVar9 = System_Diagnostics_Stopwatch.GetTimestamp();
			lVar12 = System_Diagnostics_Stopwatch.Frequency;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar28 = ((double)(lVar9 - lVar8) * 1000.0) / (double)lVar12;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			Wardraft_Audio_AudioRecovery._LastDeviceReadMs_k__BackingField = (float)dVar28;
			if ((pWVar11._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar11 = Wardraft_Audio_AudioRecovery_TypeInfo;
			}
			if ((double)pWVar11.static_fields._MaxDeviceReadMs_k__BackingField < dVar28) {
				if ((pWVar11._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery._MaxDeviceReadMs_k__BackingField = (float)dVar28;
			}
			if ((4.0 < dVar28) && (10.0 < fVar27 - this.lastSlowReadLog)) {
				this.lastSlowReadLog = fVar27;
				pIVar13 = func_0x02600b74(double_TypeInfo,&stack0xffffffffffffffb8);
				in_x2 = 0x0;
				pSVar16 = System_String.Format("[Audio] device read took {0:F1} ms (main thread)",pIVar13);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar16);
			}
		}
		fVar27 = UnityEngine_Time.get_unscaledTime();
		if (fVar27 < this.nextCheck) {
			return;
		}
		fVar27 = UnityEngine_Time.get_unscaledTime();
		this.nextCheck = fVar27 + 0.25;
		dVar28 = UnityEngine_AudioSettings.get_dspTime();
		if (dVar28 <= this.lastDsp) {
			if (((this.focused != false) && (this.paused == false)) && (bVar5 = UnityEngine_AudioListener.get_pause(), !bVar5)) {
				if ((0.0 < this.resumedAt) && (fVar27 = UnityEngine_Time.get_unscaledTime(), fVar27 - this.resumedAt < 1.0)) {
					return;
				}
				fVar27 = UnityEngine_Time.get_unscaledTime();
				if (fVar27 < this.backoffUntil) {
					return;
				}
				fVar27 = UnityEngine_Time.get_unscaledTime();
				if (fVar27 - this.lastDspAdvance <= 0.75) {
					return;
				}
				fVar27 = UnityEngine_Time.get_unscaledTime();
				if (fVar27 - this.stallWindowStart <= 30.0) {
					iVar18 = this.stallResets + 1;
					this.stallResets = iVar18;
					if (3 < iVar18) {
						fVar27 = UnityEngine_Time.get_unscaledTime();
						this.backoffUntil = fVar27 + 30.0;
						return;
					}
				}
				else {
					fVar27 = UnityEngine_Time.get_unscaledTime();
					this.stallWindowStart = fVar27;
					this.stallResets = 1;
				}
				Wardraft_Audio_AudioRecovery.Recover(this,"audio clock stalled",in_x2);
				return;
			}
		}
		else {
			this.lastDsp = dVar28;
		}
		fVar27 = UnityEngine_Time.get_unscaledTime();
		this.lastDspAdvance = fVar27;
		return;
	}

	private void CheckDevice(string why, bool always, bool act = True)
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [4];
		int burst;
		int iVar3;
		bool bVar4;
		bool bVar5;
		undefined1 auVar6 [4];
		int iVar7;
		int iVar8;
		int iVar9;
		Wardraft_Audio_AudioRecovery_o *method_00;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		long lVar12;
		System_Object_array *pSVar13;
		undefined8 uVar14;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar15;
		System_String_o *pSVar16;
		undefined1 auVar17 [16];
		int iStack_98;
		int iStack_94;
		int iStack_90;
		undefined1 uStack_8c;
		int iStack_88;
		undefined1 uStack_84;
		undefined1 auStack_80 [4];
		int iStack_7c;
		int iStack_78;
		int iStack_74;
		bool bStack_70;
		bool bStack_6f;
		undefined2 uStack_6e;
		int iStack_68;
		undefined1 uStack_64;

		method_00 = this;
		Wardraft_Audio_AudioDevice.Read(auStack_80,method_00);
		burst = iStack_7c;
		auVar2 = auStack_80;
		uStack_64 = bStack_70;
		iStack_68 = iStack_74;
		iStack_88 = iStack_74;
		uStack_84 = bStack_70;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_90 = iStack_88;
		uStack_8c = uStack_84;
		auStack_80 = (undefined1  [4])iStack_90;
		iStack_7c = CONCAT31(iStack_7c._1_3_,uStack_8c);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar15 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar15._LastDevice_k__BackingField).nativeRate = (int)auVar2;
		(pWVar15._LastDevice_k__BackingField).burst = burst;
		(pWVar15._LastDevice_k__BackingField).valid = bStack_6f;
		*(undefined2 *)&(pWVar15._LastDevice_k__BackingField).field_0x12 = uStack_6e;
		(pWVar15._LastDevice_k__BackingField).ourCaptureSilenced = iStack_7c._0_1_;
		(pWVar15._LastDevice_k__BackingField).mode = iStack_78;
		(pWVar15._LastDevice_k__BackingField).recorders = (int)auStack_80;
		if ((bStack_6f & 1U) == 0) {
			if (!always) {
				return;
			}
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			pSVar11 = System_String.Format("[Audio] {0}: {1}",why,pIVar10);
		LAB_02c7d0a4:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar11);
			return;
		}
		if (!act) {
			return;
		}
		if (iStack_78 != this.lastMode) {
			auVar17 = func_0x02600adc(object___TypeInfo,4);
			pSVar13 = auVar17._0_8_;
			pSVar11 = Wardraft_Audio_AudioDevice.ModeName(this.lastMode,auVar17._8_8_);
			if (pSVar13 == null) goto LAB_02c7d94c;
			if ((pSVar11 != null) && (lVar12 = func_0x02600b70(pSVar11,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
			if ((int)pSVar13.Length == 0) goto LAB_02c7d93c;
			pSVar13[0] = pSVar11;
			func_0x026009b8(pSVar13.m_Items,pSVar11);
			pSVar11 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_01);
			if ((pSVar11 != null) && (lVar12 = func_0x02600b70(pSVar11,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar13.Length < 2) goto LAB_02c7d93c;
			pSVar13[1] = pSVar11;
			func_0x026009b8(pSVar13.m_Items + 1,pSVar11);
			pSVar11 = "[Audio] device audio mode {0} -> {1} ({2}); {3}";
			ppSVar1 = &"a call / voice app owns the audio";
			if (2 < iStack_78 - 2U) {
				ppSVar1 = &"no call";
			}
			pSVar16 = *ppSVar1;
			if ((pSVar16 != null) && (lVar12 = func_0x02600b70(pSVar16,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar13.Length < 3) goto LAB_02c7d93c;
			pSVar13[2] = pSVar16;
			func_0x026009b8(pSVar13.m_Items + 2,pSVar16);
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			auStack_80 = auVar2;
			iStack_7c = burst;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar13.Length < 4) goto LAB_02c7d93c;
			pSVar13[3] = pIVar10;
			func_0x026009b8(pSVar13.m_Items + 3,pIVar10);
			pSVar11 = System_String.Format(pSVar11,pSVar13);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar11);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((0 < Wardraft_Audio_AudioRecovery._Escalation_k__BackingField) && (this.lastMode != -1)) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_80 = (undefined1  [4]) Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
				pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
				pSVar11 = System_String.Format("[Audio] mode changed: buffer step {0} undone",pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar11);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
				this.lateRun = 0;
			}
		}
		this.lastMode = iStack_78;
		UnityEngine_AudioSettings.GetConfiguration(auStack_80);
		iVar3 = iStack_7c;
		auVar6 = (undefined1  [4])UnityEngine_AudioSettings.get_outputSampleRate();
		iVar7 = this.projectBuffer;
		if ((int)auVar2 - 16000U < 0x13881) {
			auVar6 = auVar2;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_Audio_AudioDevice.ChooseBuffer(iVar7,burst,iStack_78, Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField,method);
		iVar8 = UnityEngine_AudioSettings.get_outputSampleRate();
		bVar4 = auVar6 != (undefined1  [4])iVar8;
		bVar5 = iVar7 != iVar3;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (auVar6 == (undefined1  [4]) Wardraft_Audio_AudioRecovery. _LastRequestedRate_k__BackingField) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((iVar7 == Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField) && (iVar9 = UnityEngine_AudioSettings.get_outputSampleRate(), iVar9 == this.achievedRate)) {
				bVar4 = iVar3 != this.achievedBuffer;
				bVar5 = iVar7 != iVar3 && bVar4;
				bVar4 = auVar6 != (undefined1  [4])iVar8 && bVar4;
			}
		}
		if ((bVar5) || (bVar4)) {
			pSVar13 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar13 != null) {
				if ((why == null) || (lVar12 = func_0x02600b70(why,(((pSVar13.obj).klass)._1).element_class), lVar12 != 0)) {
					if ((int)pSVar13.Length != 0) {
						pSVar13[0] = why;
						func_0x026009b8(pSVar13.m_Items,why);
						auStack_80 = auVar6;
						pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
						if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
						if (1 < (uint)pSVar13.Length) {
							pSVar13[1] = pIVar10;
							func_0x026009b8(pSVar13.m_Items + 1,pIVar10);
							iStack_88 = iVar7;
							pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
							if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
							if (2 < (uint)pSVar13.Length) {
								pSVar13[2] = pIVar10;
								func_0x026009b8(pSVar13.m_Items + 2,pIVar10);
								iStack_94 = UnityEngine_AudioSettings.get_outputSampleRate();
								pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
								if (3 < (uint)pSVar13.Length) {
									pSVar13[3] = pIVar10;
									func_0x026009b8(pSVar13.m_Items + 3,pIVar10);
									iStack_98 = iVar3;
									pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_98);
									if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
									if (4 < (uint)pSVar13.Length) {
										pSVar13[4] = pIVar10;
										func_0x026009b8(pSVar13.m_Items + 4,pIVar10);
										pSVar11 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_02);
										if ((pSVar11 != null) && (lVar12 = func_0x02600b70(pSVar11,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
										if (5 < (uint)pSVar13.Length) {
											pSVar13[5] = pSVar11;
											func_0x026009b8(pSVar13.m_Items + 5,pSVar11);
											method_03 = 0x0;
											pSVar11 = System_String.Format("{0}: device wants rate {1} / buffer {2} (running {3} / {4}, mode {5})",pSVar13);
											Wardraft_Audio_AudioRecovery.Recover(this,pSVar11,method_03);
											return;
										}
									}
								}
							}
						}
					}
					goto LAB_02c7d93c;
				}
				goto LAB_02c7d940;
			}
		}
		else {
			if (!always) {
				return;
			}
			pSVar13 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar13 != null) {
				if ((why != null) && (lVar12 = func_0x02600b70(why,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_02c7d940:
					uVar14 = func_0x02600cac();
					FUN_02600b5c(uVar14,0);
				}
				if ((int)pSVar13.Length != 0) {
					pSVar13[0] = why;
					func_0x026009b8(pSVar13.m_Items,why);
					iStack_88 = UnityEngine_AudioSettings.get_outputSampleRate();
					pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
					if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
					if (1 < (uint)pSVar13.Length) {
						pSVar13[1] = pIVar10;
						func_0x026009b8(pSVar13.m_Items + 1,pIVar10);
						iStack_94 = iVar3;
						pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
						if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
						if (2 < (uint)pSVar13.Length) {
							pSVar13[2] = pIVar10;
							func_0x026009b8(pSVar13.m_Items + 2,pIVar10);
							iStack_74 = iStack_68;
							bStack_70 = (bool)uStack_64;
							auStack_80 = auVar2;
							iStack_7c = burst;
							pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
							if ((pIVar10 != null) && (lVar12 = func_0x02600b70(pIVar10,(((pSVar13.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_02c7d940;
							if (3 < (uint)pSVar13.Length) {
								pSVar13[3] = pIVar10;
								func_0x026009b8(pSVar13.m_Items + 3,pIVar10);
								pSVar11 = System_String.Format("[Audio] {0}: OK, rate {1} Hz, buffer {2}; {3}",pSVar13);
								goto LAB_02c7d0a4;
							}
						}
					}
				}
		LAB_02c7d93c:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02c7d94c:
		ThrowNullReferenceException();
	}

	private void Watchdog()
	{
		int iVar1;
		int iVar2;
		bool bVar3;
		Wardraft_Audio_AudioRecovery_c *pWVar4;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		float fVar5;
		int iStack_54;
		float fStack_48;
		int iStack_44;

		if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_MasterLimiter_TypeInfo,method);
		}
		iVar1 = Wardraft_Audio_MasterLimiter.LateCallbacks;
		func_0x02600a90();
		iVar2 = this.lastLate;
		this.lastLate = iVar1;
		pWVar4 = Wardraft_Audio_AudioRecovery_TypeInfo;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Audio_AudioRecovery.get_WatchdogActive(pWVar4);
		if (bVar3) {
			if (((0.0 < this.resumedAt) && (fVar5 = UnityEngine_Time.get_unscaledTime(), fVar5 - this.resumedAt < 3.0)) || (iVar1 = iVar1 - iVar2, iVar1 < 8)) {
				this.lateRun = 0;
			}
			else {
				iVar2 = this.lateRun + 1;
				this.lateRun = iVar2;
				if (2 < iVar2) {
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar4 = Wardraft_Audio_AudioRecovery_TypeInfo;
					if (Wardraft_Audio_AudioRecovery._Escalation_k__BackingField < 2) {
						this.lateRun = 0;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = iVar2 + 1;
						iStack_44 = iVar1;
						arg0 = func_0x02600b74(int_TypeInfo,&iStack_44);
						if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Audio_MasterLimiter_TypeInfo);
						}
						fVar5 = Wardraft_Audio_MasterLimiter.MaxGapMs;
						func_0x02600a90();
						fStack_48 = fVar5;
						arg1 = func_0x02600b74(float_TypeInfo,&fStack_48);
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iStack_54 = Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField;
						arg2 = func_0x02600b74(int_TypeInfo,&iStack_54);
						method_00 = 0x0;
						message = System_String.Format("[Audio] output starving ({0} late DSP callbacks / s, longest gap {1:F1} ms): buffer step {2}.",arg0,arg1,arg2);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(message);
						Wardraft_Audio_AudioRecovery.CheckDevice(this,"underrun watchdog",true,true,method_00);
					}
				}
			}
		}
		return;
	}

	public static bool get_WatchdogActive()
	{
		bool bVar1;
		int iVar2;
		Wardraft_Audio_AudioRecovery_c *pWVar3;
		uint uVar4;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Audio_AudioRecovery_TypeInfo;
		if (Wardraft_Audio_AudioRecovery.watchdog < 0) {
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
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Audio_AudioRecovery_TypeInfo;
			Wardraft_Audio_AudioRecovery.watchdog = uVar4;
		}
		if ((pWVar3._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar3 = Wardraft_Audio_AudioRecovery_TypeInfo;
		}
		return pWVar3.static_fields.watchdog == 1;
	}

	public static void set_WatchdogActive(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery.watchdog = (uint)value;
		return;
	}

	public static void TestEscalate()
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [4];
		int iVar3;
		bool bVar4;
		bool bVar5;
		undefined1 auVar6 [4];
		int iVar7;
		int iVar8;
		int iVar9;
		Wardraft_Audio_AudioRecovery_o *method_00;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *pSVar12;
		long lVar13;
		System_Object_array *pSVar14;
		undefined8 uVar15;
		Wardraft_Audio_AudioRecovery_c *pWVar16;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar17;
		int iVar18;
		Wardraft_Audio_AudioRecovery_o *pWVar19;
		System_String_o *pSVar20;
		undefined1 auVar21 [16];
		int iStack_98;
		int iStack_94;
		int iStack_90;
		undefined1 uStack_8c;
		int iStack_88;
		undefined1 uStack_84;
		undefined1 auStack_80 [4];
		int iStack_7c;
		int iStack_78;
		int iStack_74;
		bool bStack_70;
		bool bStack_6f;
		undefined2 uStack_6e;
		int iStack_68;
		undefined1 uStack_64;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
		iVar18 = 2;
		if (iVar7 + 1 < 2) {
			iVar18 = iVar7 + 1;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar16 = Wardraft_Audio_AudioRecovery_TypeInfo;
		Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = iVar18;
		if ((pWVar16._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar16 = Wardraft_Audio_AudioRecovery_TypeInfo;
		}
		pWVar19 = pWVar16.static_fields._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar19,null);
		if (!bVar5) {
			return;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = "test escalation";
		pWVar19 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		method_00 = pWVar19;
		Wardraft_Audio_AudioDevice.Read(auStack_80,method_00);
		iVar18 = iStack_7c;
		auVar2 = auStack_80;
		uStack_64 = bStack_70;
		iStack_68 = iStack_74;
		iStack_88 = iStack_74;
		uStack_84 = bStack_70;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_90 = iStack_88;
		uStack_8c = uStack_84;
		auStack_80 = (undefined1  [4])iStack_90;
		iStack_7c = CONCAT31(iStack_7c._1_3_,uStack_8c);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar17._LastDevice_k__BackingField).nativeRate = (int)auVar2;
		(pWVar17._LastDevice_k__BackingField).burst = iVar18;
		(pWVar17._LastDevice_k__BackingField).valid = bStack_6f;
		*(undefined2 *)&(pWVar17._LastDevice_k__BackingField).field_0x12 = uStack_6e;
		(pWVar17._LastDevice_k__BackingField).ourCaptureSilenced = iStack_7c._0_1_;
		(pWVar17._LastDevice_k__BackingField).mode = iStack_78;
		(pWVar17._LastDevice_k__BackingField).recorders = (int)auStack_80;
		if ((bStack_6f & 1U) == 0) {
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			pSVar11 = System_String.Format("[Audio] {0}: {1}",pSVar11,pIVar10);
		LAB_02c7d0a4:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar11);
			return;
		}
		if (iStack_78 != pWVar19.lastMode) {
			auVar21 = func_0x02600adc(object___TypeInfo,4);
			pSVar14 = auVar21._0_8_;
			pSVar12 = Wardraft_Audio_AudioDevice.ModeName(pWVar19.lastMode,auVar21._8_8_);
			if (pSVar14 == null) goto LAB_02c7d94c;
			if ((pSVar12 != null) && (lVar13 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((int)pSVar14.Length == 0) goto LAB_02c7d93c;
			pSVar14[0] = pSVar12;
			func_0x026009b8(pSVar14.m_Items,pSVar12);
			pSVar12 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_01);
			if ((pSVar12 != null) && (lVar13 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 2) goto LAB_02c7d93c;
			pSVar14[1] = pSVar12;
			func_0x026009b8(pSVar14.m_Items + 1,pSVar12);
			pSVar12 = "[Audio] device audio mode {0} -> {1} ({2}); {3}";
			ppSVar1 = &"a call / voice app owns the audio";
			if (2 < iStack_78 - 2U) {
				ppSVar1 = &"no call";
			}
			pSVar20 = *ppSVar1;
			if ((pSVar20 != null) && (lVar13 = func_0x02600b70(pSVar20,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 3) goto LAB_02c7d93c;
			pSVar14[2] = pSVar20;
			func_0x026009b8(pSVar14.m_Items + 2,pSVar20);
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			auStack_80 = auVar2;
			iStack_7c = iVar18;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 4) goto LAB_02c7d93c;
			pSVar14[3] = pIVar10;
			func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
			pSVar12 = System_String.Format(pSVar12,pSVar14);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar12);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((0 < Wardraft_Audio_AudioRecovery._Escalation_k__BackingField) && (pWVar19.lastMode != -1)) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_80 = (undefined1  [4]) Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
				pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
				pSVar12 = System_String.Format("[Audio] mode changed: buffer step {0} undone",pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
				pWVar19.lateRun = 0;
			}
		}
		pWVar19.lastMode = iStack_78;
		UnityEngine_AudioSettings.GetConfiguration(auStack_80);
		iVar3 = iStack_7c;
		auVar6 = (undefined1  [4])UnityEngine_AudioSettings.get_outputSampleRate();
		iVar7 = pWVar19.projectBuffer;
		if ((int)auVar2 - 16000U < 0x13881) {
			auVar6 = auVar2;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_Audio_AudioDevice.ChooseBuffer(iVar7,iVar18,iStack_78, Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField,in_x4);
		iVar8 = UnityEngine_AudioSettings.get_outputSampleRate();
		bVar4 = auVar6 != (undefined1  [4])iVar8;
		bVar5 = iVar7 != iVar3;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (auVar6 == (undefined1  [4]) Wardraft_Audio_AudioRecovery. _LastRequestedRate_k__BackingField) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((iVar7 == Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField) && (iVar9 = UnityEngine_AudioSettings.get_outputSampleRate(), iVar9 == pWVar19.achievedRate)) {
				bVar4 = iVar3 != pWVar19.achievedBuffer;
				bVar5 = iVar7 != iVar3 && bVar4;
				bVar4 = auVar6 != (undefined1  [4])iVar8 && bVar4;
			}
		}
		if ((bVar5) || (bVar4)) {
			pSVar14 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar14 != null) {
				if ((pSVar11 == null) || (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 != 0)) {
					if ((int)pSVar14.Length != 0) {
						pSVar14[0] = pSVar11;
						func_0x026009b8(pSVar14.m_Items,pSVar11);
						auStack_80 = auVar6;
						pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
						if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
						if (1 < (uint)pSVar14.Length) {
							pSVar14[1] = pIVar10;
							func_0x026009b8(pSVar14.m_Items + 1,pIVar10);
							iStack_88 = iVar7;
							pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
							if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
							if (2 < (uint)pSVar14.Length) {
								pSVar14[2] = pIVar10;
								func_0x026009b8(pSVar14.m_Items + 2,pIVar10);
								iStack_94 = UnityEngine_AudioSettings.get_outputSampleRate();
								pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
								if (3 < (uint)pSVar14.Length) {
									pSVar14[3] = pIVar10;
									func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
									iStack_98 = iVar3;
									pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_98);
									if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
									if (4 < (uint)pSVar14.Length) {
										pSVar14[4] = pIVar10;
										func_0x026009b8(pSVar14.m_Items + 4,pIVar10);
										pSVar11 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_02);
										if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
										if (5 < (uint)pSVar14.Length) {
											pSVar14[5] = pSVar11;
											func_0x026009b8(pSVar14.m_Items + 5,pSVar11);
											method_03 = 0x0;
											pSVar11 = System_String.Format("{0}: device wants rate {1} / buffer {2} (running {3} / {4}, mode {5})",pSVar14);
											Wardraft_Audio_AudioRecovery.Recover(pWVar19,pSVar11,method_03);
											return;
										}
									}
								}
							}
						}
					}
					goto LAB_02c7d93c;
				}
				goto LAB_02c7d940;
			}
		}
		else {
			pSVar14 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar14 != null) {
				if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_02c7d940:
					uVar15 = func_0x02600cac();
					FUN_02600b5c(uVar15,0);
				}
				if ((int)pSVar14.Length != 0) {
					pSVar14[0] = pSVar11;
					func_0x026009b8(pSVar14.m_Items,pSVar11);
					iStack_88 = UnityEngine_AudioSettings.get_outputSampleRate();
					pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
					if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
					if (1 < (uint)pSVar14.Length) {
						pSVar14[1] = pIVar10;
						func_0x026009b8(pSVar14.m_Items + 1,pIVar10);
						iStack_94 = iVar3;
						pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
						if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
						if (2 < (uint)pSVar14.Length) {
							pSVar14[2] = pIVar10;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar10);
							iStack_74 = iStack_68;
							bStack_70 = (bool)uStack_64;
							auStack_80 = auVar2;
							iStack_7c = iVar18;
							pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
							if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
							if (3 < (uint)pSVar14.Length) {
								pSVar14[3] = pIVar10;
								func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
								pSVar11 = System_String.Format("[Audio] {0}: OK, rate {1} Hz, buffer {2}; {3}",pSVar14);
								goto LAB_02c7d0a4;
							}
						}
					}
				}
		LAB_02c7d93c:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02c7d94c:
		ThrowNullReferenceException();
	}

	public static void TestResetEscalation()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
		return;
	}

	public static int get_ProjectBuffer()
	{
		bool bVar1;
		Wardraft_Audio_AudioRecovery_o *pWVar2;
		UnityEngine_AudioConfiguration_o UStack_38;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
			UStack_38.dspBufferSize = pWVar2.projectBuffer;
		}
		else {
			UnityEngine_AudioSettings.GetConfiguration(&UStack_38);
		}
		return UStack_38.dspBufferSize;
	}

	public static void TestCheckDevice()
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [4];
		int burst;
		int iVar3;
		bool bVar4;
		bool bVar5;
		undefined1 auVar6 [4];
		int iVar7;
		int iVar8;
		int iVar9;
		Wardraft_Audio_AudioRecovery_o *method_00;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *pSVar12;
		long lVar13;
		System_Object_array *pSVar14;
		undefined8 uVar15;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x4;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar16;
		Wardraft_Audio_AudioRecovery_o *pWVar17;
		System_String_o *pSVar18;
		undefined1 auVar19 [16];
		int iStack_98;
		int iStack_94;
		int iStack_90;
		undefined1 uStack_8c;
		int iStack_88;
		undefined1 uStack_84;
		undefined1 auStack_80 [4];
		int iStack_7c;
		int iStack_78;
		int iStack_74;
		bool bStack_70;
		bool bStack_6f;
		undefined2 uStack_6e;
		int iStack_68;
		undefined1 uStack_64;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Inequality(pWVar17,null);
		if (!bVar5) {
			return;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = "test";
		pWVar17 = Wardraft_Audio_AudioRecovery._Instance_k__BackingField;
		method_00 = pWVar17;
		Wardraft_Audio_AudioDevice.Read(auStack_80,method_00);
		burst = iStack_7c;
		auVar2 = auStack_80;
		uStack_64 = bStack_70;
		iStack_68 = iStack_74;
		iStack_88 = iStack_74;
		uStack_84 = bStack_70;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iStack_90 = iStack_88;
		uStack_8c = uStack_84;
		auStack_80 = (undefined1  [4])iStack_90;
		iStack_7c = CONCAT31(iStack_7c._1_3_,uStack_8c);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar16 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar16._LastDevice_k__BackingField).nativeRate = (int)auVar2;
		(pWVar16._LastDevice_k__BackingField).burst = burst;
		(pWVar16._LastDevice_k__BackingField).valid = bStack_6f;
		*(undefined2 *)&(pWVar16._LastDevice_k__BackingField).field_0x12 = uStack_6e;
		(pWVar16._LastDevice_k__BackingField).ourCaptureSilenced = iStack_7c._0_1_;
		(pWVar16._LastDevice_k__BackingField).mode = iStack_78;
		(pWVar16._LastDevice_k__BackingField).recorders = (int)auStack_80;
		if ((bStack_6f & 1U) == 0) {
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			pSVar11 = System_String.Format("[Audio] {0}: {1}",pSVar11,pIVar10);
		LAB_02c7d0a4:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar11);
			return;
		}
		if (iStack_78 != pWVar17.lastMode) {
			auVar19 = func_0x02600adc(object___TypeInfo,4);
			pSVar14 = auVar19._0_8_;
			pSVar12 = Wardraft_Audio_AudioDevice.ModeName(pWVar17.lastMode,auVar19._8_8_);
			if (pSVar14 == null) goto LAB_02c7d94c;
			if ((pSVar12 != null) && (lVar13 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((int)pSVar14.Length == 0) goto LAB_02c7d93c;
			pSVar14[0] = pSVar12;
			func_0x026009b8(pSVar14.m_Items,pSVar12);
			pSVar12 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_01);
			if ((pSVar12 != null) && (lVar13 = func_0x02600b70(pSVar12,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 2) goto LAB_02c7d93c;
			pSVar14[1] = pSVar12;
			func_0x026009b8(pSVar14.m_Items + 1,pSVar12);
			pSVar12 = "[Audio] device audio mode {0} -> {1} ({2}); {3}";
			ppSVar1 = &"a call / voice app owns the audio";
			if (2 < iStack_78 - 2U) {
				ppSVar1 = &"no call";
			}
			pSVar18 = *ppSVar1;
			if ((pSVar18 != null) && (lVar13 = func_0x02600b70(pSVar18,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 3) goto LAB_02c7d93c;
			pSVar14[2] = pSVar18;
			func_0x026009b8(pSVar14.m_Items + 2,pSVar18);
			iStack_74 = iStack_68;
			bStack_70 = (bool)uStack_64;
			auStack_80 = auVar2;
			iStack_7c = burst;
			pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
			if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
			if ((uint)pSVar14.Length < 4) goto LAB_02c7d93c;
			pSVar14[3] = pIVar10;
			func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
			pSVar12 = System_String.Format(pSVar12,pSVar14);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar12);
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((0 < Wardraft_Audio_AudioRecovery._Escalation_k__BackingField) && (pWVar17.lastMode != -1)) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				auStack_80 = (undefined1  [4]) Wardraft_Audio_AudioRecovery._Escalation_k__BackingField;
				pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
				pSVar12 = System_String.Format("[Audio] mode changed: buffer step {0} undone",pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
				pWVar17.lateRun = 0;
			}
		}
		pWVar17.lastMode = iStack_78;
		UnityEngine_AudioSettings.GetConfiguration(auStack_80);
		iVar3 = iStack_7c;
		auVar6 = (undefined1  [4])UnityEngine_AudioSettings.get_outputSampleRate();
		iVar7 = pWVar17.projectBuffer;
		if ((int)auVar2 - 16000U < 0x13881) {
			auVar6 = auVar2;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_Audio_AudioDevice.ChooseBuffer(iVar7,burst,iStack_78, Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField,in_x4);
		iVar8 = UnityEngine_AudioSettings.get_outputSampleRate();
		bVar4 = auVar6 != (undefined1  [4])iVar8;
		bVar5 = iVar7 != iVar3;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (auVar6 == (undefined1  [4]) Wardraft_Audio_AudioRecovery. _LastRequestedRate_k__BackingField) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((iVar7 == Wardraft_Audio_AudioRecovery. _LastRequestedBuffer_k__BackingField) && (iVar9 = UnityEngine_AudioSettings.get_outputSampleRate(), iVar9 == pWVar17.achievedRate)) {
				bVar4 = iVar3 != pWVar17.achievedBuffer;
				bVar5 = iVar7 != iVar3 && bVar4;
				bVar4 = auVar6 != (undefined1  [4])iVar8 && bVar4;
			}
		}
		if ((bVar5) || (bVar4)) {
			pSVar14 = func_0x02600adc(object___TypeInfo,6);
			if (pSVar14 != null) {
				if ((pSVar11 == null) || (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 != 0)) {
					if ((int)pSVar14.Length != 0) {
						pSVar14[0] = pSVar11;
						func_0x026009b8(pSVar14.m_Items,pSVar11);
						auStack_80 = auVar6;
						pIVar10 = func_0x02600b74(int_TypeInfo,auStack_80);
						if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
						if (1 < (uint)pSVar14.Length) {
							pSVar14[1] = pIVar10;
							func_0x026009b8(pSVar14.m_Items + 1,pIVar10);
							iStack_88 = iVar7;
							pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
							if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
							if (2 < (uint)pSVar14.Length) {
								pSVar14[2] = pIVar10;
								func_0x026009b8(pSVar14.m_Items + 2,pIVar10);
								iStack_94 = UnityEngine_AudioSettings.get_outputSampleRate();
								pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
								if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
								if (3 < (uint)pSVar14.Length) {
									pSVar14[3] = pIVar10;
									func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
									iStack_98 = iVar3;
									pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_98);
									if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
									if (4 < (uint)pSVar14.Length) {
										pSVar14[4] = pIVar10;
										func_0x026009b8(pSVar14.m_Items + 4,pIVar10);
										pSVar11 = Wardraft_Audio_AudioDevice.ModeName(iStack_78,method_02);
										if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
										if (5 < (uint)pSVar14.Length) {
											pSVar14[5] = pSVar11;
											func_0x026009b8(pSVar14.m_Items + 5,pSVar11);
											method_03 = 0x0;
											pSVar11 = System_String.Format("{0}: device wants rate {1} / buffer {2} (running {3} / {4}, mode {5})",pSVar14);
											Wardraft_Audio_AudioRecovery.Recover(pWVar17,pSVar11,method_03);
											return;
										}
									}
								}
							}
						}
					}
					goto LAB_02c7d93c;
				}
				goto LAB_02c7d940;
			}
		}
		else {
			pSVar14 = func_0x02600adc(object___TypeInfo,4);
			if (pSVar14 != null) {
				if ((pSVar11 != null) && (lVar13 = func_0x02600b70(pSVar11,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_02c7d940:
					uVar15 = func_0x02600cac();
					FUN_02600b5c(uVar15,0);
				}
				if ((int)pSVar14.Length != 0) {
					pSVar14[0] = pSVar11;
					func_0x026009b8(pSVar14.m_Items,pSVar11);
					iStack_88 = UnityEngine_AudioSettings.get_outputSampleRate();
					pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_88);
					if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
					if (1 < (uint)pSVar14.Length) {
						pSVar14[1] = pIVar10;
						func_0x026009b8(pSVar14.m_Items + 1,pIVar10);
						iStack_94 = iVar3;
						pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_94);
						if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
						if (2 < (uint)pSVar14.Length) {
							pSVar14[2] = pIVar10;
							func_0x026009b8(pSVar14.m_Items + 2,pIVar10);
							iStack_74 = iStack_68;
							bStack_70 = (bool)uStack_64;
							auStack_80 = auVar2;
							iStack_7c = burst;
							pIVar10 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_80);
							if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((pSVar14.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_02c7d940;
							if (3 < (uint)pSVar14.Length) {
								pSVar14[3] = pIVar10;
								func_0x026009b8(pSVar14.m_Items + 3,pIVar10);
								pSVar11 = System_String.Format("[Audio] {0}: OK, rate {1} Hz, buffer {2}; {3}",pSVar14);
								goto LAB_02c7d0a4;
							}
						}
					}
				}
		LAB_02c7d93c:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_02c7d94c:
		ThrowNullReferenceException();
	}

	public void Recover(string why)
	{
		uint uVar1;
		int *piVar2;
		int projectBuffer;
		undefined1 auVar3 [4];
		int iVar4;
		bool bVar5;
		uint uVar6;
		int iVar7;
		System_String_o **ppSVar8;
		Wardraft_Audio_AudioRecovery_c *pWVar9;
		System_Object_array *args;
		long lVar10;
		Il2CppObject *pIVar11;
		System_String_o *pSVar12;
		Wardraft_Audio_MasterLimiter_o *__this_00;
		undefined8 uVar13;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		int iVar14;
		Wardraft_Audio_AudioRecovery_StaticFields *pWVar15;
		UnityEngine_AudioConfiguration_o *pUVar16;
		System_Action_string__o *pSVar17;
		undefined1 auVar18 [4];
		int iVar19;
		int *piVar20;
		System_String_o *pSVar21;
		float fVar22;
		double dVar23;
		int iStack_fc;
		int iStack_f8;
		int iStack_f4;
		int iStack_f0;
		uint uStack_ec;
		UnityEngine_AudioConfiguration_o UStack_e8;
		UnityEngine_AudioConfiguration_o UStack_d0;
		uint uStack_b0;
		undefined1 uStack_ac;
		undefined1 auStack_a8 [4];
		int iStack_a4;
		int iStack_a0;
		uint uStack_9c;
		bool bStack_98;
		bool bStack_97;
		undefined2 uStack_96;
		UnityEngine_AudioConfiguration_o UStack_90;

		UStack_90.speakerMode = 0;
		UStack_90.dspBufferSize = 0;
		UStack_90.sampleRate = 0;
		UStack_90.numRealVoices = 0;
		UStack_90.numVirtualVoices = 0;
		fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
		if (60.0 < fVar22 - this.resetWindowStart) {
			this.resetWindowStart = fVar22;
			this.resetsInWindow = 0;
		}
		if (fVar22 - this.lastResetAt < 2.0) {
		LAB_02c7c3d4:
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery._Coalesced_k__BackingField = iVar14 + 1;
			if (this.stormPending == false) {
				this.stormReason = why;
				this.stormPending = true;
				func_0x026009b8(&this.stormReason,why);
			}
			return;
		}
		iVar14 = this.resetsInWindow;
		if (5 < iVar14) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Audio_AudioRecovery.TestNoMinuteCap == false) goto LAB_02c7c3d4;
			iVar14 = this.resetsInWindow;
		}
		pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		this.stormPending = false;
		this.lastResetAt = fVar22;
		this.resetsInWindow = iVar14 + 1;
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar14 = Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		Wardraft_Audio_AudioRecovery._Recoveries_k__BackingField = iVar14 + 1;
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		}
		ppSVar8 = &pWVar9.static_fields._LastReason_k__BackingField;
		*ppSVar8 = why;
		func_0x026009b8(ppSVar8,why);
		Wardraft_Audio_AudioRecovery.CollectLoops(this,method_00);
		UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
		UStack_90.numRealVoices = uStack_9c;
		UStack_90.sampleRate = iStack_a0;
		UStack_90.speakerMode = (int)auStack_a8;
		UStack_90.dspBufferSize = iStack_a4;
		UStack_90.numVirtualVoices = CONCAT22(uStack_96,CONCAT11(bStack_97,bStack_98));
		uVar6 = UnityEngine_AudioSettings.get_outputSampleRate();
		iVar4 = UStack_90.dspBufferSize;
		Wardraft_Audio_AudioDevice.Read(auStack_a8,(ulong)uVar6);
		iVar14 = iStack_a4;
		auVar3 = auStack_a8;
		uStack_b0 = uStack_9c;
		uStack_ac = bStack_98;
		auStack_a8 = (undefined1  [4])uStack_b0;
		iStack_a4 = CONCAT31(iStack_a4._1_3_,uStack_ac);
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		pWVar15 = Wardraft_Audio_AudioRecovery_TypeInfo.static_fields;
		(pWVar15._LastDevice_k__BackingField).nativeRate = (int)auVar3;
		(pWVar15._LastDevice_k__BackingField).burst = iVar14;
		(pWVar15._LastDevice_k__BackingField).valid = bStack_97;
		*(undefined2 *)&(pWVar15._LastDevice_k__BackingField).field_0x12 = uStack_96;
		(pWVar15._LastDevice_k__BackingField).ourCaptureSilenced = iStack_a4._0_1_;
		(pWVar15._LastDevice_k__BackingField).mode = iStack_a0;
		(pWVar15._LastDevice_k__BackingField).recorders = (int)auStack_a8;
		if ((bStack_97 & 1U) == 0) {
			pUVar16 = &UStack_90;
			piVar20 = (int *)0x8;
			iVar7 = 0;
			auVar18 = (undefined1  [4])0;
			iVar19 = -1;
		}
		else {
			piVar20 = (int *)((ulong)&UStack_90 | 8);
			if ((iStack_a0 != this.lastMode) && (this.lastMode != -1)) {
				if ((pWVar9._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
				if (0 < Wardraft_Audio_AudioRecovery._Escalation_k__BackingField) {
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
					Wardraft_Audio_AudioRecovery._Escalation_k__BackingField = 0;
					this.lateRun = 0;
				}
			}
			pUVar16 = 0x0;
			this.lastMode = iStack_a0;
			iVar7 = iVar14;
			auVar18 = auVar3;
			iVar19 = iStack_a0;
		}
		uVar1 = uVar6;
		if ((int)auVar18 - 16000U < 0x13881) {
			uVar1 = (uint)auVar18;
		}
		piVar2 = &pUVar16.sampleRate;
		if ((bStack_97 & 1U) != 0) {
			piVar2 = piVar20;
		}
		*piVar2 = uVar1;
		projectBuffer = this.projectBuffer;
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar7 = Wardraft_Audio_AudioDevice.ChooseBuffer(projectBuffer,iVar7,iVar19, Wardraft_Audio_AudioRecovery. _Escalation_k__BackingField,in_x4);
		UStack_90.dspBufferSize = iVar7;
		this.resetting = true;
		UStack_d0.numVirtualVoices = UStack_90.numVirtualVoices;
		UStack_d0.sampleRate = UStack_90.sampleRate;
		UStack_d0.numRealVoices = UStack_90.numRealVoices;
		UStack_d0.speakerMode = UStack_90.speakerMode;
		UStack_d0.dspBufferSize = iVar7;
		bVar5 = UnityEngine_AudioSettings.Reset(&UStack_d0);
		this.resetting = false;
		if (bVar5) {
			bVar5 = true;
		}
		else {
			UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
			UStack_e8.dspBufferSize = this.projectBuffer;
			this.resetting = true;
			UStack_e8.speakerMode = (int)auStack_a8;
			UStack_e8.sampleRate = uVar6;
			bVar5 = UnityEngine_AudioSettings.Reset(&UStack_e8);
			this.resetting = false;
		}
		UnityEngine_AudioSettings.GetConfiguration(auStack_a8);
		iVar19 = iStack_a4;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		Wardraft_Audio_AudioRecovery._LastRequestedRate_k__BackingField = UStack_90.sampleRate;
		if ((pWVar9._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar9 = Wardraft_Audio_AudioRecovery_TypeInfo;
		}
		pWVar9.static_fields._LastRequestedBuffer_k__BackingField = iVar7;
		iVar7 = UnityEngine_AudioSettings.get_outputSampleRate();
		this.achievedRate = iVar7;
		this.achievedBuffer = iVar19;
		args = func_0x02600adc(object___TypeInfo,9);
		if (args == null) goto LAB_02c7cdc4;
		if ((why != null) && (lVar10 = func_0x02600b70(why,(((args.obj).klass)._1).element_class), lVar10 == 0)) {
		LAB_02c7cdb8:
			uVar13 = func_0x02600cac();
			FUN_02600b5c(uVar13,0);
		}
		if ((int)args.Length != 0) {
			args[0] = why;
			func_0x026009b8(args.m_Items,why);
			pSVar12 = "[Audio] output re-opened ({0}): {1}, rate {2} -> {3} Hz, buffer {4} -> {5}, mode {6}, {7} loops restarted, voice restart requested; device: {8}";
			ppSVar8 = &"ok";
			if (bVar5 == false) {
				ppSVar8 = &"FAILED";
			}
			pSVar21 = *ppSVar8;
			if ((pSVar21 != null) && (lVar10 = func_0x02600b70(pSVar21,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
			if (1 < (uint)args.Length) {
				args[1] = pSVar21;
				func_0x026009b8(args.m_Items + 1,pSVar21);
				uStack_ec = uVar6;
				pIVar11 = func_0x02600b74(int_TypeInfo,&uStack_ec);
				if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
				if (2 < (uint)args.Length) {
					args[2] = pIVar11;
					func_0x026009b8(args.m_Items + 2,pIVar11);
					iStack_f0 = UnityEngine_AudioSettings.get_outputSampleRate();
					pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_f0);
					if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
					if (3 < (uint)args.Length) {
						args[3] = pIVar11;
						func_0x026009b8(args.m_Items + 3,pIVar11);
						iStack_f4 = iVar4;
						pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_f4);
						if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
						if (4 < (uint)args.Length) {
							args[4] = pIVar11;
							func_0x026009b8(args.m_Items + 4,pIVar11);
							iStack_f8 = iVar19;
							pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_f8);
							if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
							if (5 < (uint)args.Length) {
								args[5] = pIVar11;
								func_0x026009b8(args.m_Items + 5,pIVar11);
								pSVar21 = Wardraft_Audio_AudioDevice.ModeName(iStack_a0,method_01);
								if ((pSVar21 != null) && (lVar10 = func_0x02600b70(pSVar21,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
								if (6 < (uint)args.Length) {
									args[6] = pSVar21;
									func_0x026009b8(args.m_Items + 6,pSVar21);
									if (this.loops == null) {
		LAB_02c7cdc4:
										ThrowNullReferenceException();
									}
									iStack_fc = this.loops._size;
									pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_fc);
									if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
									if (7 < (uint)args.Length) {
										args[7] = pIVar11;
										func_0x026009b8(args.m_Items + 7,pIVar11);
										auStack_a8 = auVar3;
										iStack_a4 = iVar14;
										pIVar11 =  func_0x02600b74(Wardraft_Audio_AudioDevice_Snapshot_TypeInfo,auStack_a8);
										if ((pIVar11 != null) && (lVar10 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_02c7cdb8;
										if (8 < (uint)args.Length) {
											args[8] = pIVar11;
											func_0x026009b8(args.m_Items + 8,pIVar11);
											pSVar12 = System_String.Format(pSVar12,args);
											if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo);
											}
											if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppSVar8 = &Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
											*ppSVar8 = pSVar12;
											func_0x026009b8(ppSVar8,pSVar12);
											if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar12 = Wardraft_Audio_AudioRecovery. _LastConfigLine_k__BackingField;
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.LogWarning(pSVar12);
											dVar23 = UnityEngine_AudioSettings.get_dspTime();
											this.lastDsp = dVar23;
											fVar22 = UnityEngine_Time.get_unscaledTime();
											this.lastDspAdvance = fVar22;
											bVar5 = UnityEngine_AudioListener.get_pause();
											method_02 = extraout_x1;
											if (bVar5) {
												UnityEngine_AudioListener.set_pause(false);
												method_02 = extraout_x1_00;
											}
											Wardraft_Audio_AudioRecovery.RestartLoops(this,method_02);
											if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											__this_00 = Wardraft_Audio_MasterLimiter.Ensure();
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
											if (bVar5) {
												if (__this_00 == null) goto LAB_02c7cdc4;
												Wardraft_Audio_MasterLimiter.Configure(__this_00);
											}
											if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar17 = Wardraft_Audio_AudioRecovery.OutputReset;
											if (pSVar17 == null) {
												return;
											}
											(*(code *)pSVar17.invoke_impl)(pSVar17.method_code,why,pSVar17.method);
											return;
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

	[CompilerGenerated]
	public static int get_LastRequestedRate()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LastRequestedRate_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastRequestedRate(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._LastRequestedRate_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastRequestedBuffer()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LastRequestedBuffer_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastRequestedBuffer(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._LastRequestedBuffer_k__BackingField = value;
		return;
	}

	public static void Track(AudioSource s)
	{
		ushort uVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_HashSet_AudioSource__o *pSVar5;
		VirtualInvokeData *pVVar6;
		Il2CppObject **ppIVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar8;
		long lVar9;
		System_Int32_array *pSVar10;
		ulonglong uVar11;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar12;
		ulong uVar13;
		int *piVar14;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar15;
		Il2CppObject *pIVar16;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar17;
		uint uVar18;
		uint uVar19;
		int iVar20;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Inequality(s,null);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar5 = Wardraft_Audio_AudioRecovery.tracked;
		lVar9 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_HashSet<AudioSource>_Add__ + 0x20) + 0xc0) + 0xa8);
		if (pSVar5._buckets == null) {
			FUN_0469aa24(pSVar5,0,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x70));
		}
		iVar4 = FUN_0469ccb8(pSVar5,s,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0xb0));
		pSVar10 = pSVar5._buckets;
		if (pSVar10 == null) goto LAB_0469afcc;
		uVar19 = (uint)pSVar10.Length;
		iVar20 = 0;
		if (uVar19 != 0) {
			iVar20 = iVar4 / (int)uVar19;
		}
		uVar18 = iVar4 - iVar20 * uVar19;
		if (uVar18 < uVar19) {
			pSVar17 = pSVar5._slots;
			uVar19 = pSVar10[(int)uVar18] - 1;
			if (-1 < (int)uVar19) {
				if (pSVar17 == null) goto LAB_0469afcc;
				uVar11 = pSVar17.Length;
				iVar20 = 0;
				do {
					if ((uint)uVar11 <= uVar19) goto LAB_0469af8c;
					if (pSVar17[uVar19].hashCode == iVar4) {
						pSVar15 = pSVar5._comparer;
						if (pSVar15 == null) goto LAB_0469afcc;
						pIVar8 = *(Il2CppClass **)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x20);
						pIVar16 = pSVar17[uVar19].value;
						if (((pIVar8._2).field_0x6d & 1) == 0) {
							pIVar8 = func_0x025e34b4(pIVar8);
						}
						pSVar12 = pSVar15.klass;
						uVar1._0_1_ = (pSVar12._2).rank;
						uVar1._1_1_ = (pSVar12._2).minimumAlignment;
						uVar13 = (ulong)uVar1;
						if (uVar13 != 0) {
							piVar14 = &((pSVar12._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == pIVar8) {
									pVVar6 = pSVar12.vtable + *piVar14;
									goto LAB_0469ae28;
								}
								uVar13 = uVar13 - 1;
								piVar14 = piVar14 + 4;
							} while (uVar13 != 0);
						}
						pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar15,pIVar8,0);
		LAB_0469ae28:
						uVar13 = (*pVVar6.methodPtr)(pSVar15,pIVar16,s,pVVar6.method);
						if ((uVar13 & 1) != 0) {
							return;
						}
						uVar11 = pSVar17.Length;
					}
					if ((int)(uint)uVar11 <= iVar20) {
						func_0x02600a20(&System_InvalidOperationException_TypeInfo);
						this = func_0x02600c80();
						message = func_0x02600a20(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(this,message);
						FUN_02600b5c(this,lVar9);
					}
					if ((uint)uVar11 <= uVar19) goto LAB_0469af8c;
					uVar19 = pSVar17[uVar19].next;
					iVar20 = iVar20 + 1;
				} while (-1 < (int)uVar19);
			}
			uVar19 = pSVar5._freeList;
			if ((int)uVar19 < 0) {
				if (pSVar17 == null) goto LAB_0469afcc;
				uVar19 = pSVar5._lastIndex;
				if (uVar19 == (uint)pSVar17.Length) {
					FUN_0469aafc(pSVar5,*(undefined8 *)(*(long *)(*(long *)(lVar9 + 0x20) + 0xc0) + 0x1a8));
					if (pSVar5._buckets == null) goto LAB_0469afcc;
					uVar19 = pSVar5._lastIndex;
					pSVar17 = pSVar5._slots;
					iVar20 = (int)pSVar5._buckets.Length;
					pSVar5._lastIndex = uVar19 + 1;
					if (pSVar17 == null) goto LAB_0469afcc;
					iVar2 = 0;
					if (iVar20 != 0) {
						iVar2 = iVar4 / iVar20;
					}
					uVar18 = iVar4 - iVar2 * iVar20;
				}
				else {
					pSVar5._lastIndex = uVar19 + 1;
				}
			}
			else {
				if (pSVar17 == null) goto LAB_0469afcc;
				if ((uint)pSVar17.Length <= uVar19) goto LAB_0469af8c;
				pSVar5._freeList = pSVar17[uVar19].next;
			}
			if (uVar19 < (uint)pSVar17.Length) {
				ppIVar7 = &pSVar17[(int)uVar19].value;
				*ppIVar7 = s;
				pSVar17[(int)uVar19].hashCode = iVar4;
				func_0x026009b8(ppIVar7,s);
				pSVar10 = pSVar5._buckets;
				if (pSVar10 == null) {
		LAB_0469afcc:
					ThrowNullReferenceException();
				}
				if ((uVar18 < (uint)pSVar10.Length) && (uVar19 < (uint)pSVar17.Length)) {
					pSVar17[(int)uVar19].next = pSVar10[(int)uVar18] + -1;
					pSVar10[(int)uVar18] = uVar19 + 1;
					pSVar5._count = pSVar5._count + 1;
					pSVar5._version = pSVar5._version + 1;
					return;
				}
			}
		}
		LAB_0469af8c:
		ThrowIndexOutOfRangeException();
	}

	private void LateUpdate()
	{
		int length;
		uint uVar1;
		Il2CppObject *x;
		bool bVar2;
		System_String_o *why;
		System_Collections_Generic_HashSet_object__o *pSVar3;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_AudioSource__o *pSVar5;
		UnityEngine_AudioSource_array *pUVar6;
		float fVar7;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_68;
		System_Collections_Generic_HashSet_Enumerator_T__o SStack_50;

		SStack_50._set = 0x0;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._current = 0x0;
		if ((this.stormPending != false) && (fVar7 = UnityEngine_Time.get_realtimeSinceStartup(), 2.0 <= fVar7 - this.lastResetAt)) {
			if (5 < this.resetsInWindow) {
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Audio_AudioRecovery.TestNoMinuteCap == false) goto LAB_02c7e6b0;
			}
			pMVar4 = 0x0;
			why = System_String.Concat(this.stormReason," (merged)");
			Wardraft_Audio_AudioRecovery.Recover(this,why,pMVar4);
		}
		LAB_02c7e6b0:
		fVar7 = UnityEngine_Time.get_unscaledTime();
		if (this.nextSnapshot <= fVar7) {
			fVar7 = UnityEngine_Time.get_unscaledTime();
			this.nextSnapshot = fVar7 + 2.0;
			if ((Wardraft_Audio_MasterLimiter_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_MasterLimiter.Ensure();
			fVar7 = UnityEngine_Time.get_unscaledTime();
			if (this.nextPrune <= fVar7) {
				fVar7 = UnityEngine_Time.get_unscaledTime();
				this.nextPrune = fVar7 + 30.0;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 =  Wardraft_Audio_AudioRecovery.tracked;
				if (pSVar3 == null) goto LAB_02c7e8ec;
				System_Collections_Generic_HashSet<object>.RemoveWhere(pSVar3, Wardraft_Audio_AudioRecovery.isGone,  Method_System_Collections_Generic_HashSet<AudioSource>_RemoveWhere__);
			}
			if ((this.focused != false) && (this.paused == false)) {
				pSVar5 = this.playingLoops;
				if (pSVar5 != null) {
					length = pSVar5._size;
					pSVar5._size = 0;
					pSVar5._version = pSVar5._version + 1;
					if (0 < length) {
						System_Array.Clear(pSVar5._items,0,length);
					}
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 =  Wardraft_Audio_AudioRecovery.tracked;
					if (pSVar3 != null) {
						System_Collections_Generic_HashSet<object>.GetEnumerator(&SStack_68,pSVar3,  Method_System_Collections_Generic_HashSet<AudioSource>_GetEnumerator__);
						SStack_50._index = SStack_68._index;
						SStack_50._version = SStack_68._version;
						SStack_50._set = SStack_68._set;
						SStack_50._current = SStack_68._current;
						while( true ) {
							do {
								do {
									bVar2 = System_Collections_Generic_HashSet_Enumerator<object>.MoveNext(&SStack_50,  Method_System_Collections_Generic_HashSet_Enumerator<AudioSource>_MoveNext__);
									x = SStack_50._current;
									if (!bVar2) {
										System_Collections_Generic_HashSet_Enumerator<object>.Dispose(&SStack_50,  Method_System_Collections_Generic_HashSet_Enumerator<AudioSource>_Dispose__);
										return;
									}
									if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									bVar2 = UnityEngine_Object.op_Inequality(x,null);
								} while (!bVar2);
								bVar2 = UnityEngine_AudioSource.get_loop(x);
							} while ((!bVar2) || (bVar2 = UnityEngine_AudioSource.get_isPlaying(x), pMVar4 = Method_System_Collections_Generic_List<AudioSource>_Add__, !bVar2));
							pSVar5 = this.playingLoops;
							pUVar6 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pUVar6 == null) break;
							uVar1 = pSVar5._size;
							if (uVar1 < (uint)pUVar6.Length) {
								pSVar5._size = uVar1 + 1;
								pUVar6[(int)uVar1] = x;
								func_0x026009b8(pUVar6.m_Items + (int)uVar1,x);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(pSVar5,x, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							}
						}
						ThrowNullReferenceException();
					}
				}
		LAB_02c7e8ec:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void CollectLoops()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Object_o *x;
		UnityEngine_AudioSource_o *item;
		System_Collections_Generic_List_AudioSource__o *pSVar4;
		UnityEngine_AudioSource_array *pUVar5;
		int iVar6;

		pSVar4 = this.loops;
		if (pSVar4 != null) {
			iVar6 = pSVar4._size;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < iVar6) {
				System_Array.Clear(pSVar4._items,0,iVar6);
			}
			pSVar4 = this.playingLoops;
			if (pSVar4 != null) {
				iVar6 = 0;
				do {
					if (pSVar4._size <= iVar6) {
						return;
					}
					x =  System_Collections_Generic_List<object>.get_Item(pSVar4,iVar6,  Method_System_Collections_Generic_List<AudioSource>_get_Item__);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar3 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar3) {
						if (this.playingLoops == null) break;
						pSVar4 = this.loops;
						item =  System_Collections_Generic_List<object>.get_Item(this.playingLoops,iVar6,  Method_System_Collections_Generic_List<AudioSource>_get_Item__);
						pMVar2 = Method_System_Collections_Generic_List<AudioSource>_Add__;
						if (pSVar4 == null) break;
						pUVar5 = pSVar4._items;
						pSVar4._version = pSVar4._version + 1;
						if (pUVar5 == null) break;
						uVar1 = pSVar4._size;
						if (uVar1 < (uint)pUVar5.Length) {
							pSVar4._size = uVar1 + 1;
							pUVar5[(int)uVar1] = item;
							func_0x026009b8();
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(pSVar4,item, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
						}
					}
					pSVar4 = this.playingLoops;
					iVar6 = iVar6 + 1;
				} while (pSVar4 != null);
			}
		}
		ThrowNullReferenceException();
	}

	private void RestartLoops()
	{
		int iVar1;
		Il2CppObject *x;
		bool bVar2;
		System_Collections_Generic_List_AudioSource__o *pSVar3;
		MethodInfo *extraout_x1;
		float fVar4;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		pSVar3 = this.loops;
		if (pSVar3 != null) {
			if (pSVar3._size == 0) {
				Wardraft_Audio_AudioRecovery.CollectLoops(this,method);
				pSVar3 = this.loops;
				if (pSVar3 == null) goto LAB_02c7b21c;
			}
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,pSVar3,  Method_System_Collections_Generic_List<AudioSource>_GetEnumerator__);
			SStack_60._index = SStack_78._index;
			SStack_60._version = SStack_78._version;
			SStack_60._list = SStack_78._list;
			SStack_60._current = SStack_78._current;
			while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_MoveNext__), x = SStack_60._current, bVar2) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar2) {
					bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
					if (((bVar2) && (bVar2 = UnityEngine_AudioSource.get_loop(x), bVar2)) && (bVar2 = UnityEngine_AudioSource.get_isPlaying(x), !bVar2)) {
						UnityEngine_AudioSource.Play(x);
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_Dispose__);
			pSVar3 = this.verify;
			if (pSVar3 != null) {
				iVar1 = pSVar3._size;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar3._items,0,iVar1);
					pSVar3 = this.verify;
					if (pSVar3 == null) goto LAB_02c7b21c;
				}
				System_Collections_Generic_List<object>.AddRange(pSVar3, this.loops,  Method_System_Collections_Generic_List<AudioSource>_AddRange__);
				fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
				this.verifyAt = fVar4 + 0.25;
				fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
				pSVar3 = this.loops;
				this.verifyAgainAt = fVar4 + 1.0;
				if (pSVar3 != null) {
					iVar1 = pSVar3._size;
					pSVar3._size = 0;
					pSVar3._version = pSVar3._version + 1;
					if (0 < iVar1) {
						System_Array.Clear(pSVar3._items,0,iVar1);
					}
					return;
				}
			}
		}
		LAB_02c7b21c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_LoopsReStarted()
	{
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Audio_AudioRecovery._LoopsReStarted_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LoopsReStarted(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo,method);
		}
		Wardraft_Audio_AudioRecovery._LoopsReStarted_k__BackingField = value;
		return;
	}

	private void VerifyLoops()
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *pIVar3;
		System_String_o *message;
		System_Collections_Generic_List_AudioSource__o *pSVar4;
		int iVar5;
		float fVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_78;
		System_Collections_Generic_List_Enumerator_T__o SStack_60;

		SStack_60._list = 0x0;
		SStack_60._index = 0;
		SStack_60._version = 0;
		SStack_60._current = 0x0;
		fVar6 = UnityEngine_Time.get_realtimeSinceStartup();
		if ((fVar6 < this.verifyAt) || (this.verifyAt <= 0.0)) {
			if (this.verifyAgainAt <= 0.0) {
				return;
			}
			if (fVar6 < this.verifyAgainAt) {
				return;
			}
			this.verifyAgainAt = -1.0;
		}
		else {
			this.verifyAt = -1.0;
		}
		if (this.verify == null) {
		LAB_02c7c230:
			ThrowNullReferenceException();
		}
		System_Collections_Generic_List<object>.GetEnumerator(&SStack_78,this.verify,  Method_System_Collections_Generic_List<AudioSource>_GetEnumerator__);
		SStack_60._list = CONCAT44(SStack_78._list._4_4_,(int)SStack_78._list);
		iVar5 = 0;
		SStack_60._index = SStack_78._index;
		SStack_60._version = SStack_78._version;
		SStack_60._current = SStack_78._current;
		while (bVar2 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_MoveNext__), pIVar3 = SStack_60._current, bVar2) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (bVar2) {
				bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(pIVar3);
				if (((bVar2) && (bVar2 = UnityEngine_AudioSource.get_loop(pIVar3), bVar2)) && (bVar2 = UnityEngine_AudioSource.get_isPlaying(pIVar3), !bVar2)) {
					UnityEngine_AudioSource.Play(pIVar3);
					iVar5 = iVar5 + 1;
				}
			}
		}
		System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_List_Enumerator<AudioSource>_Dispose__);
		if (0 < iVar5) {
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Audio_AudioRecovery._LoopsReStarted_k__BackingField;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Audio_AudioRecovery._LoopsReStarted_k__BackingField = iVar1 + iVar5;
			SStack_78._list._0_4_ = iVar5;
			pIVar3 = func_0x02600b74(int_TypeInfo,&SStack_78);
			message = System_String.Format("[Audio] {0} loops started again after the re-open (verification pass)",pIVar3);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(message);
		}
		if ((this.verifyAt < 0.0) && (this.verifyAgainAt < 0.0)) {
			pSVar4 = this.verify;
			if (pSVar4 == null) goto LAB_02c7c230;
			iVar5 = pSVar4._size;
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			if (0 < iVar5) {
				System_Array.Clear(pSVar4._items,0,iVar5);
			}
		}
		return;
	}

	public static bool RouteAnswers(int port)
	{
		bool bVar1;
		ushort uVar2;
		System_Net_Sockets_TcpClient_o *this;
		System_IAsyncResult_o *asyncResult;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		System_IAsyncResult_c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		this =  func_0x02600c80(System_Net_Sockets_TcpClient_TypeInfo,method);
		System_Net_Sockets_TcpClient.ctor(this);
		asyncResult = System_Net_Sockets_TcpClient.BeginConnect(this,"127.0.0.1",port,0x0, 0x0);
		pSVar6 = asyncResult.klass;
		uVar2._0_1_ = (pSVar6._2).rank;
		uVar2._1_1_ = (pSVar6._2).minimumAlignment;
		uVar8 = (ulong)uVar2;
		if (uVar8 != 0) {
			piVar9 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_IAsyncResult_TypeInfo) {
					pVVar3 = pSVar6.vtable + (*piVar9 + 1);
					goto LAB_02c7eb3c;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar3 = (VirtualInvokeData *)func_0x025e35b8(asyncResult,System_IAsyncResult_TypeInfo,1);
		LAB_02c7eb3c:
		plVar4 = (long *)(*pVVar3.methodPtr)(asyncResult,pVVar3.method);
		uVar8 = (**(code **)(*plVar4 + 0x1e8))(plVar4,200,*(undefined8 *)(*plVar4 + 0x1f0));
		bVar1 = (uVar8 & 1) != 0;
		if (bVar1) {
			System_Net_Sockets_TcpClient.EndConnect(this,asyncResult);
		}
		if (this != null) {
			lVar7 = *(long *)this;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_02c7ebe0;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(this,System_IDisposable_TypeInfo,0);
		LAB_02c7ebe0:
			(*(code *)*puVar5)(this,puVar5[1]);
		}
		return bVar1;
	}

	public static string ReadRoutes()
	{
		uint uVar1;
		int port;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *str1;
		System_String_o *str2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		ulong uVar4;
		System_Int32_array *pSVar5;
		ulong uVar6;
		int iStack_34;

		iStack_34 = 0;
		if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Audio_AudioRecovery.routeKnown;
		func_0x02600a90();
		if (bVar2 == false) {
			method_00 = extraout_x1;
			if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			pSVar5 = Wardraft_Audio_AudioRecovery.Routes;
			if (0 < (int)pSVar5.Length) {
				uVar6 = 0;
				uVar4 = pSVar5.Length & 0xffffffff;
				do {
					port = pSVar5[uVar6];
					iStack_34 = port;
					if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_01;
					}
					bVar2 = Wardraft_Audio_AudioRecovery.RouteAnswers(port,method_00);
					if (bVar2) {
						if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						func_0x02600a90();
						Wardraft_Audio_AudioRecovery.routeKnown = true;
						if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar3 = Wardraft_Loading_DeviceSetup.Text("KQ4FCgIV7eX1ucnUjtnVsL60traIitSUbCl8eH1EQBNKLjo7dg==");
						str1 = System_Int32.ToString((int)&iStack_34);
						str2 = Wardraft_Loading_DeviceSetup.Text("ekkdAR8L4fnh+MyHw9rY476+t7PP");
						pSVar3 = System_String.Concat(pSVar3,str1,str2);
						return pSVar3;
					}
					uVar1 = (uint)pSVar5.Length;
					uVar4 = (ulong)uVar1;
					uVar6 = uVar6 + 1;
					method_00 = extraout_x1_02;
				} while ((long)uVar6 < (long)(int)uVar1);
			}
		}
		return 0x0;
	}

	private void TickRoutes()
	{
		ulong *puVar1;
		ushort uVar2;
		char cVar3;
		double dVar4;
		bool bVar5;
		int iVar6;
		System_Func_string__o **ppSVar7;
		System_Random_o *pSVar8;
		VirtualInvokeData *pVVar9;
		System_Threading_Tasks_Task_TResult__o *pSVar10;
		Wardraft_Backend_IAccountService_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Backend_IAccountService_o *pWVar14;
		System_Func_string__o *pSVar15;
		Wardraft_Audio_AudioRecovery___c_o *object;
		float fVar16;
		float fVar17;

		ppSVar7 = (System_Func_string__o **)&this.routeJob;
		if (*ppSVar7 == null) {
			fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar17 = this.nextRoute;
			if (fVar17 < 0.0) {
				pSVar8 = this.routeRandom;
				if (pSVar8 == null) goto LAB_02c7bf0c;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				fVar17 = fVar16 + 4.0 + (float)dVar4 * 8.0;
				this.nextRoute = fVar17;
			}
			if (fVar17 <= fVar16) {
				pSVar8 = this.routeRandom;
				if (pSVar8 == null) goto LAB_02c7bf0c;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				this.nextRoute = fVar16 + 6.0 + (float)dVar4 * 12.0;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if ((Wardraft_Audio_AudioRecovery_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Audio_AudioRecovery_TypeInfo);
				}
				bVar5 = Wardraft_Audio_AudioRecovery.routeKnown;
				func_0x02600a90();
				if (bVar5 == false) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Debug.get_isDebugBuild();
					if ((pWVar14 != null) && (!bVar5)) {
						pWVar11 = pWVar14.klass;
						uVar2._0_1_ = (pWVar11._2).rank;
						uVar2._1_1_ = (pWVar11._2).minimumAlignment;
						uVar12 = (ulong)uVar2;
						if (uVar12 != 0) {
							piVar13 = &((pWVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Backend_IAccountService_TypeInfo) {
									pVVar9 = pWVar11.vtable + (*piVar13 + 1);
									goto LAB_02c7be3c;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_02c7be3c:
						uVar12 = (*pVVar9.methodPtr)(pWVar14,pVVar9.method);
						if ((uVar12 & 1) != 0) {
							if ((Wardraft_Audio_AudioRecovery_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar15 = Wardraft_Audio_AudioRecovery_<>c.__9__126_0;
							if (pSVar15 == null) {
								if ((Wardraft_Audio_AudioRecovery_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								object = Wardraft_Audio_AudioRecovery_<>c.__9;
								pSVar15 = func_0x02600c80(System_Func<string>_TypeInfo);
								System_Func<object>.ctor(pSVar15,object, (longlong)Method_Wardraft_Audio_AudioRecovery_<>c_<TickRoutes>b__126_0__, 0x0);
								ppSVar7 = &Wardraft_Audio_AudioRecovery_<>c.__9__126_0;
								*ppSVar7 = pSVar15;
							}
							else {
								if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar10 = System_Threading_Tasks_Task.Run<object>(pSVar15,  Method_System_Threading_Tasks_Task_Run<string>__);
								if (this == null) goto LAB_02c7bf0c;
								*ppSVar7 = pSVar10;
							}
							goto code_r0x026009b8;
						}
					}
				}
			}
		}
		else {
			bVar5 = System_Threading_Tasks_Task.get_IsCompleted(*ppSVar7);
			if (bVar5) {
				if (*ppSVar7 == null) {
		LAB_02c7bf0c:
					ThrowNullReferenceException();
				}
				iVar6 = System_Threading_Tasks_Task.get_Status(*ppSVar7);
				if (iVar6 == 5) {
					if (*ppSVar7 == null) goto LAB_02c7bf0c;
					System_Threading_Tasks_Task<object>.get_Result(*ppSVar7, Method_System_Threading_Tasks_Task<string>_get_Result__);
					*ppSVar7 = 0x0;
				}
				else {
					*ppSVar7 = 0x0;
				}
		code_r0x026009b8:
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppSVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar5) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppSVar7 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_AudioSource__o *pSVar1;
		System_Random_o *__this_00;
		MethodInfo *extraout_x1;
		undefined8 uVar2;

		this.lastSlowReadLog = -100.0;
		this.resumedAt = -1.0;
		this.focused = true;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<AudioSource>__ctor__);
		this.loops = pSVar1;
		func_0x026009b8(&this.loops,pSVar1);
		this.recheckAt = -1.0;
		this.lastMode = -1;
		this.lastResetAt = -100.0;
		this.resetWindowStart = -100.0;
		this.achievedRate = -1;
		this.achievedBuffer = -1;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1,0x40, Method_System_Collections_Generic_List<AudioSource>__ctor__);
		this.playingLoops = pSVar1;
		func_0x026009b8(&this.playingLoops,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<AudioSource>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1, Method_System_Collections_Generic_List<AudioSource>__ctor__);
		this.verify = pSVar1;
		func_0x026009b8(&this.verify,pSVar1);
		uVar2 = NEON_fmov(0xbf800000,4);
		this.verifyAt = (float)(int)uVar2;
		this.verifyAgainAt = (float)(int)((ulong)uVar2 >> 0x20);
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00);
		this.routeRandom = __this_00;
		func_0x026009b8(&this.routeRandom,__this_00);
		this.nextRoute = -1.0;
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

		ppSVar4 = &Wardraft_Audio_AudioRecovery._LastReason_k__BackingField;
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
}

