// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Player
[DefaultExecutionOrder(-1100)]
public sealed class FocusGuard : MonoBehaviour // TypeDefIndex: 214
{
	// Fields
	[CompilerGenerated]
	private static FocusGuard <Instance>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Freezes>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Restores>k__BackingField; // 0xC
	public const float SettleSeconds = 0.2;
	private bool hasFocus; // 0x20
	private bool paused; // 0x21
	private bool frozen; // 0x22
	private bool frozeLoco; // 0x23
	private float focusBackAt; // 0x24
	public static bool TestDriven; // 0x10
	private static float overlayUntil; // 0x14
	private int frozeAt; // 0x28
	private float holdSince; // 0x2C
	private bool holdLogged; // 0x30
	private int calmFrames; // 0x34
	private const int CalmFrames = 30;
	public const float ResumeWaitSeconds = 10;
	private int awayFrames; // 0x38
	private int awayLong; // 0x3C
	private float awayLongest; // 0x40
	[CompilerGenerated]
	private static float <LastAwayLongestMs>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <LastAwayFrames>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static int <LastAwayLongFrames>k__BackingField; // 0x20

	// Properties
	public static FocusGuard Instance { get; set; }
	public static bool Active { get; }
	public static int Freezes { get; set; }
	public static int Restores { get; set; }
	public static bool OverlayExpected { get; }
	private static bool Applies { get; }
	public static float LastAwayLongestMs { get; set; }
	public static int LastAwayFrames { get; set; }
	public static int LastAwayLongFrames { get; set; }

	// Methods

	[CompilerGenerated]
	public static FocusGuard get_Instance()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(FocusGuard value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_FocusGuard_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		Wardraft_Player_FocusGuard._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Player_FocusGuard_TypeInfo.static_fields;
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

	public static bool get_Active()
	{
		bool bVar1;
		Wardraft_Player_FocusGuard_o *pWVar2;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_FocusGuard._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_FocusGuard._Instance_k__BackingField;
			bVar1 = pWVar2.frozen != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public static int get_Freezes()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._Freezes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Freezes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		Wardraft_Player_FocusGuard._Freezes_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Restores()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._Restores_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Restores(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		Wardraft_Player_FocusGuard._Restores_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Player_FocusGuard_StaticFields *pWVar4;
		Wardraft_Player_FocusGuard_o *pWVar5;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Player_FocusGuard._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FocusGuard]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FocusGuard>__);
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo);
			}
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_FocusGuard._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Player_FocusGuard_TypeInfo.static_fields;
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
		ThrowNullReferenceException();
	}

	private void OnApplicationFocus(bool focus)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Player_FocusGuard_c *method_00;
		Wardraft_Player_FocusHandHold_c *method_01;
		System_String_o *message;
		System_String_o **ppSVar5;
		byte bVar6;
		GorillaLocomotion_Player_o *player;
		float fVar7;
		UnityEngine_XR_InputDevice_o UStack_40;

		bVar3 = this.paused;
		bVar2 = (bool)(bVar3 & 1);
		method_00 = Wardraft_Player_FocusGuard_TypeInfo;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Player_FocusGuard.get_Applies(method_00);
		if (!bVar4) {
			this.hasFocus = focus;
			this.paused = bVar2;
			return;
		}
		if (this.hasFocus == false) {
			this.hasFocus = focus;
			this.paused = bVar2;
			bVar6 = (bVar3 ^ 1U) & focus;
			bVar3 = true;
		LAB_02aab148:
			if ((bVar6 != 0) && (bVar3)) {
				fVar7 = UnityEngine_Time.get_unscaledTime();
				this.focusBackAt = fVar7;
			}
			return;
		}
		bVar4 = this.paused;
		bVar6 = (bVar3 ^ 1U) & focus;
		this.hasFocus = focus;
		bVar3 = bVar4 != false;
		this.paused = bVar2;
		if ((bVar6 != 0) || (bVar4 != false)) goto LAB_02aab148;
		UStack_40 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		this.focusBackAt = -1.0;
		if (this.frozen != false) {
			return;
		}
		this.frozen = true;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_FocusGuard._Freezes_k__BackingField;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._Freezes_k__BackingField = iVar1 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber.set_FocusFrozen(true);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		this.awayLongest = 0.0;
		this.awayFrames = 0;
		this.awayLong = 0;
		Wardraft_Player_LocalAvatar.ForceHidden = false;
		method_01 = Wardraft_Player_FocusHandHold_TypeInfo;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.Begin(method_01);
		this.holdSince = -1.0;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar3) {
			bVar3 = UnityEngine_Behaviour.get_enabled(player);
			this.frozeLoco = bVar3;
			if (bVar3) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				Wardraft_Player_LocomotionTeleport.SuspendHands(player);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				if (this.frozeLoco != false) {
					ppSVar5 = &", hands stopped, body falls with gravity.";
					goto LAB_02aab6c8;
				}
			}
		}
		else {
			this.frozeLoco = false;
		}
		ppSVar5 = &".";
		LAB_02aab6c8:
		message = System_String.Concat("[Focus] Focus lost (Meta menu / pause): arms crossed on the chest (fixes_1126b), input frozen",*ppSVar5);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	private void OnApplicationPause(bool p)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Player_FocusGuard_c *method_00;
		Wardraft_Player_FocusHandHold_c *method_01;
		System_String_o *message;
		System_String_o **ppSVar5;
		byte bVar6;
		GorillaLocomotion_Player_o *player;
		float fVar7;
		UnityEngine_XR_InputDevice_o UStack_40;

		bVar3 = this.hasFocus;
		bVar2 = (bool)(bVar3 & 1);
		method_00 = Wardraft_Player_FocusGuard_TypeInfo;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Player_FocusGuard.get_Applies(method_00);
		if (!bVar4) {
			this.hasFocus = bVar2;
			this.paused = p;
			return;
		}
		if (this.hasFocus == false) {
			this.hasFocus = bVar2;
			this.paused = p;
			bVar6 = !p & bVar3;
			bVar3 = true;
		LAB_02aab148:
			if ((bVar6 != 0) && (bVar3)) {
				fVar7 = UnityEngine_Time.get_unscaledTime();
				this.focusBackAt = fVar7;
			}
			return;
		}
		bVar4 = this.paused;
		bVar6 = !p & bVar3;
		this.hasFocus = bVar2;
		bVar3 = bVar4 != false;
		this.paused = p;
		if ((bVar6 != 0) || (bVar4 != false)) goto LAB_02aab148;
		UStack_40 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		this.focusBackAt = -1.0;
		if (this.frozen != false) {
			return;
		}
		this.frozen = true;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_FocusGuard._Freezes_k__BackingField;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._Freezes_k__BackingField = iVar1 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber.set_FocusFrozen(true);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		this.awayLongest = 0.0;
		this.awayFrames = 0;
		this.awayLong = 0;
		Wardraft_Player_LocalAvatar.ForceHidden = false;
		method_01 = Wardraft_Player_FocusHandHold_TypeInfo;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.Begin(method_01);
		this.holdSince = -1.0;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar3) {
			bVar3 = UnityEngine_Behaviour.get_enabled(player);
			this.frozeLoco = bVar3;
			if (bVar3) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				Wardraft_Player_LocomotionTeleport.SuspendHands(player);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				if (this.frozeLoco != false) {
					ppSVar5 = &", hands stopped, body falls with gravity.";
					goto LAB_02aab6c8;
				}
			}
		}
		else {
			this.frozeLoco = false;
		}
		ppSVar5 = &".";
		LAB_02aab6c8:
		message = System_String.Concat("[Focus] Focus lost (Meta menu / pause): arms crossed on the chest (fixes_1126b), input frozen",*ppSVar5);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	public static void TestSetFocus(bool focus, bool pause)
	{
		bool bVar1;
		Wardraft_Player_FocusGuard_c *pWVar2;
		MethodInfo *in_x3;
		Wardraft_Player_FocusGuard_o *pWVar3;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = Wardraft_Player_FocusGuard._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_FocusGuard_TypeInfo;
			bVar1 = Wardraft_Player_FocusGuard.TestDriven;
			Wardraft_Player_FocusGuard.TestDriven = true;
			if ((pWVar2._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Player_FocusGuard_TypeInfo;
			}
			pWVar3 = pWVar2.static_fields._Instance_k__BackingField;
			Wardraft_Player_FocusGuard.SetFocus(pWVar3,focus,pause,in_x3);
			Wardraft_Player_FocusGuard.TestDriven = bVar1;
		}
		return;
	}

	private void SetFocus(bool focus, bool pause)
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		Wardraft_Player_FocusGuard_c *method_00;
		Wardraft_Player_FocusHandHold_c *method_01;
		System_String_o *message;
		System_String_o **ppSVar5;
		GorillaLocomotion_Player_o *player;
		float fVar6;
		UnityEngine_XR_InputDevice_o UStack_40;

		method_00 = Wardraft_Player_FocusGuard_TypeInfo;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Player_FocusGuard.get_Applies(method_00);
		if (!bVar4) {
			this.hasFocus = focus;
			this.paused = pause;
			return;
		}
		if (this.hasFocus == false) {
			this.hasFocus = focus;
			this.paused = pause;
			bVar4 = !pause && focus;
			bVar3 = true;
		LAB_02aab148:
			if ((bVar4) && (bVar3)) {
				fVar6 = UnityEngine_Time.get_unscaledTime();
				this.focusBackAt = fVar6;
			}
			return;
		}
		bVar2 = this.paused;
		bVar4 = !pause && focus;
		this.hasFocus = focus;
		bVar3 = bVar2 != false;
		this.paused = pause;
		if ((!pause && focus) || (bVar2 != false)) goto LAB_02aab148;
		UStack_40 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		this.focusBackAt = -1.0;
		if (this.frozen != false) {
			return;
		}
		this.frozen = true;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_FocusGuard._Freezes_k__BackingField;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._Freezes_k__BackingField = iVar1 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber.set_FocusFrozen(true);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		this.awayLongest = 0.0;
		this.awayFrames = 0;
		this.awayLong = 0;
		Wardraft_Player_LocalAvatar.ForceHidden = false;
		method_01 = Wardraft_Player_FocusHandHold_TypeInfo;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.Begin(method_01);
		this.holdSince = -1.0;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar4) {
			bVar4 = UnityEngine_Behaviour.get_enabled(player);
			this.frozeLoco = bVar4;
			if (bVar4) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				Wardraft_Player_LocomotionTeleport.SuspendHands(player);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				if (this.frozeLoco != false) {
					ppSVar5 = &", hands stopped, body falls with gravity.";
					goto LAB_02aab6c8;
				}
			}
		}
		else {
			this.frozeLoco = false;
		}
		ppSVar5 = &".";
		LAB_02aab6c8:
		message = System_String.Concat("[Focus] Focus lost (Meta menu / pause): arms crossed on the chest (fixes_1126b), input frozen",*ppSVar5);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	public static void ExpectOverlay(bool on)
	{
		float fVar1;

		fVar1 = -1.0;
		if (on) {
			fVar1 = UnityEngine_Time.get_unscaledTime();
			fVar1 = fVar1 + 300.0;
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard.overlayUntil = fVar1;
		return;
	}

	public static bool get_OverlayExpected()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_unscaledTime();
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return fVar1 < Wardraft_Player_FocusGuard.overlayUntil;
	}

	private static bool get_Applies()
	{
		bool bVar1;
		int iVar2;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Player_FocusGuard.TestDriven == false) {
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = UnityEngine_Application.get_platform();
			if (iVar2 == 0xb) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Application.get_isEditor();
				bVar1 = !bVar1;
			}
			else {
				bVar1 = false;
			}
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	private void Freeze()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Player_FocusHandHold_c *method_00;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_String_o **ppSVar3;
		GorillaLocomotion_Player_o *player;
		UnityEngine_XR_InputDevice_o UStack_40;

		UStack_40 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		this.focusBackAt = -1.0;
		if (this.frozen != false) {
			return;
		}
		this.frozen = true;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		iVar1 = Wardraft_Player_FocusGuard._Freezes_k__BackingField;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._Freezes_k__BackingField = iVar1 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber.set_FocusFrozen(true);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		UStack_40 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
		UnityEngine_XR_InputDevice.StopHaptics(&UStack_40);
		this.awayLongest = 0.0;
		this.awayFrames = 0;
		this.awayLong = 0;
		Wardraft_Player_LocalAvatar.ForceHidden = false;
		method_00 = Wardraft_Player_FocusHandHold_TypeInfo;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		Wardraft_Player_FocusHandHold.Begin(method_00);
		this.holdSince = -1.0;
		player = GorillaLocomotion_Player._instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(player,null);
		if (bVar2) {
			bVar2 = UnityEngine_Behaviour.get_enabled(player);
			this.frozeLoco = bVar2;
			if (bVar2) {
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				Wardraft_Player_LocomotionTeleport.SuspendHands(player);
				if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this.frozeAt = Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField;
				if (this.frozeLoco != false) {
					ppSVar3 = &", hands stopped, body falls with gravity.";
					goto LAB_02aab6c8;
				}
			}
		}
		else {
			this.frozeLoco = false;
		}
		ppSVar3 = &".";
		LAB_02aab6c8:
		message = System_String.Concat("[Focus] Focus lost (Meta menu / pause): arms crossed on the chest (fixes_1126b), input frozen",*ppSVar3);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	private void Restore(bool reachable = True)
	{
		int iVar1;
		UnityEngine_Vector3_o held;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		MethodInfo *method_00;
		Wardraft_Player_FocusGuard_c *pWVar5;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar6;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		GorillaLocomotion_Player_o *player;
		Wardraft_Combat_LocalPlayerLife_o *pWVar7;
		float fVar8;
		float fVar10;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o left;
		UnityEngine_Vector3_o right;
		int iStack_a4;
		UnityEngine_Vector3_o UStack_a0;
		UnityEngine_Vector3_o UStack_90;
		float fStack_48;
		int iStack_44;
		float fVar9;
		float fVar11;

		UStack_90.z = 0.0;
		UStack_90.x = 0.0;
		UStack_90.y = 0.0;
		UStack_a0.z = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_Player_FocusHandHold.HeldSpheres(&UStack_90,&UStack_a0,method);
		if (bVar2) {
			UVar14.y = UStack_90.y;
			UVar14.x = UStack_90.x;
			UVar14.z = UStack_90.z;
			pMVar6 = extraout_x1;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_00;
			}
			UVar14 = Wardraft_Player_FocusHandHold.ResumeSphere(true,UVar14,pMVar6);
			fVar11 = UVar14.z;
			fVar9 = UVar14.y;
			fVar13 = UVar14.x;
			held.y = UStack_a0.y;
			held.x = UStack_a0.x;
			held.z = UStack_a0.z;
			pMVar6 = extraout_x1_01;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_02;
			}
			UVar14 = Wardraft_Player_FocusHandHold.ResumeSphere(false,held,pMVar6);
			fVar12 = UVar14.z;
			fVar10 = UVar14.y;
			fVar8 = UVar14.x;
		}
		else {
			pMVar6 = extraout_x1;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_03;
			}
			UVar14 = Wardraft_Player_FocusHandHold.SafeSphere(true,pMVar6);
			fVar11 = UVar14.z;
			fVar9 = UVar14.y;
			fVar13 = UVar14.x;
			pMVar6 = extraout_x1_04;
			if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar6 = extraout_x1_05;
			}
			UVar14 = Wardraft_Player_FocusHandHold.SafeSphere(false,pMVar6);
			fVar12 = UVar14.z;
			fVar10 = UVar14.y;
			fVar8 = UVar14.x;
		}
		if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.frozen = false;
		this.focusBackAt = -1.0;
		this.holdSince = -1.0;
		this.holdLogged = false;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Player_FocusGuard._Restores_k__BackingField;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._Restores_k__BackingField = iVar1 + 1;
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Interaction_HandGrabber.set_FocusFrozen(false);
		Wardraft_Player_LocalAvatar.ForceHidden = false;
		Wardraft_Player_FocusHandHold.End(method_00);
		player = GorillaLocomotion_Player._instance;
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar3) {
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_LocalPlayerLife_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar7 = Wardraft_Combat_LocalPlayerLife._Instance_k__BackingField;
			if (pWVar7 == null) goto LAB_02aac274;
			bVar3 = Wardraft_Combat_LocalPlayerLife.get_IsDead(pWVar7);
		}
		else {
			bVar3 = false;
		}
		if (this.frozeLoco != false) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(player,null);
			if (bVar4) {
				if (player == null) {
		LAB_02aac274:
					ThrowNullReferenceException();
				}
				bVar4 = UnityEngine_Behaviour.get_enabled(player);
				if ((bVar3 == false) && (!bVar4)) {
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField == this.frozeAt) {
						if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar3 = Wardraft_Loading_PlayerReady.get_Frozen();
						if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Player_LocomotionTeleport_TypeInfo);
						}
						if (bVar3) {
							Wardraft_Player_LocomotionTeleport.FreezeForLoad(player);
						}
						else {
							Wardraft_Player_LocomotionTeleport.ResumeHands(player);
							left.y = fVar9;
							left.x = fVar13;
							left.z = fVar11;
							right.y = fVar10;
							right.x = fVar8;
							right.z = fVar12;
							Wardraft_Player_LocomotionTeleport.SetHandSpheres(player,left,right);
							if (bVar2) {
								if ((fVar13 - UStack_90.x) * (fVar13 - UStack_90.x) + (fVar9 - UStack_90.y) * (fVar9 - UStack_90.y) + (fVar11 - UStack_90.z) * (fVar11 - UStack_90.z) < 1e-08) {
									player.wasLeftHandTouching = false;
								}
								if ((fVar8 - UStack_a0.x) * (fVar8 - UStack_a0.x) + (fVar10 - UStack_a0.y) * (fVar10 - UStack_a0.y) + (fVar12 - UStack_a0.z) * (fVar12 - UStack_a0.z) < 1e-08) {
									player.wasRightHandTouching = false;
								}
							}
							this.calmFrames = 0x1e;
							if ((Wardraft_Player_VisibleHands_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Player_VisibleHands.SnapFrames = 2;
						}
						goto LAB_02aabff4;
					}
				}
			}
			if (this.frozeLoco != false) {
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UnityEngine_Debug.Log("[Focus] the body's freeze belongs to another system now: left as it is.");
			}
		}
		LAB_02aabff4:
		this.frozeLoco = false;
		fVar13 = this.awayLongest;
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Player_FocusGuard_TypeInfo;
		Wardraft_Player_FocusGuard._LastAwayLongestMs_k__BackingField = fVar13 * 1000.0;
		iVar1 = this.awayFrames;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Player_FocusGuard_TypeInfo;
		}
		pWVar5.static_fields._LastAwayFrames_k__BackingField = iVar1;
		iVar1 = this.awayLong;
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar5 = Wardraft_Player_FocusGuard_TypeInfo;
		}
		pWVar5.static_fields._LastAwayLongFrames_k__BackingField = iVar1;
		iStack_44 = this.awayFrames;
		arg0 = func_0x02600b74(int_TypeInfo,&iStack_44);
		fStack_48 = this.awayLongest * 1000.0;
		arg1 = func_0x02600b74(float_TypeInfo,&fStack_48);
		iStack_a4 = this.awayLong;
		arg2 = func_0x02600b74(int_TypeInfo,&iStack_a4);
		message = System_String.Format("[Focus] Focus back: hands shown, input restored (triggers re-armed). While unfocused: {0} frames, longest {1:F0} ms, {2} over 100 ms.",arg0,arg1,arg2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		return;
	}

	[CompilerGenerated]
	public static float get_LastAwayLongestMs()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._LastAwayLongestMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastAwayLongestMs(float value)
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_FocusGuard._LastAwayLongestMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastAwayFrames()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._LastAwayFrames_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastAwayFrames(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		Wardraft_Player_FocusGuard._LastAwayFrames_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastAwayLongFrames()
	{
		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_FocusGuard._LastAwayLongFrames_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastAwayLongFrames(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_FocusGuard_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_FocusGuard_TypeInfo,method);
		}
		Wardraft_Player_FocusGuard._LastAwayLongFrames_k__BackingField = value;
		return;
	}

	private void Update()
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System_String_array *values;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		GorillaLocomotion_Player_o *pGVar3;
		float fVar4;
		undefined4 uStack_34;
		System_String_o *pSStack_28;

		pSStack_28 = 0x0;
		uStack_34 = 0;
		if (0 < this.calmFrames) {
			this.calmFrames = this.calmFrames + -1;
			pGVar3 = GorillaLocomotion_Player._instance;
			if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_LocomotionTeleport.ClearVelocity(pGVar3);
		}
		if (this.frozen != false) {
			if (this.paused == false) {
				fVar4 = UnityEngine_Time.get_unscaledDeltaTime();
				if (0 < this.awayFrames) {
					if (this.awayLongest < fVar4) {
						this.awayLongest = fVar4;
					}
					if (0.1 < fVar4) {
						this.awayLong = this.awayLong + 1;
					}
				}
				this.awayFrames = this.awayFrames + 1;
				if (this.frozen == false) {
					return;
				}
			}
			if (this.frozeLoco != false) {
				if ((Wardraft_Loading_PlayerReady_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_Loading_PlayerReady.get_Frozen();
				if (bVar1) {
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Player_LocomotionTeleport. _FreezeChanges_k__BackingField == this.frozeAt) {
						pGVar3 = GorillaLocomotion_Player._instance;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						in_x2 = 0x0;
						bVar1 = UnityEngine_Object.op_Inequality(pGVar3,null);
						if (bVar1) {
							if (pGVar3 == null) goto LAB_02aad01c;
							bVar1 = UnityEngine_Behaviour.get_enabled(pGVar3);
							if (!bVar1) {
								x =  UnityEngine_Component.GetComponent<object>(pGVar3,  Method_UnityEngine_Component_GetComponent<Rigidbody>__);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Object_TypeInfo);
								}
								in_x2 = 0x0;
								bVar1 = UnityEngine_Object.op_Inequality(x,null);
								if (bVar1) {
									if (x == null) goto LAB_02aad01c;
									bVar1 = UnityEngine_Rigidbody.get_isKinematic(x);
									if (!bVar1) {
										if ((Wardraft_Player_LocomotionTeleport_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Player_LocomotionTeleport.FreezeForLoad(pGVar3);
									}
								}
							}
						}
					}
				}
			}
			if (((this.frozen != false) && (0.0 <= this.focusBackAt)) && (fVar4 = UnityEngine_Time.get_unscaledTime(), 0.2 <= fVar4 - this.focusBackAt)) {
				method_00 = extraout_x1_00;
				if (this.holdSince < 0.0) {
					fVar4 = UnityEngine_Time.get_unscaledTime();
					this.holdSince = fVar4;
					method_00 = extraout_x1_01;
				}
				if ((Wardraft_Player_FocusHandHold_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_02;
				}
				bVar1 = Wardraft_Player_FocusHandHold.HandsReachable(&pSStack_28,method_00);
				if (!bVar1) {
					fVar4 = UnityEngine_Time.get_unscaledTime();
					if (fVar4 - this.holdSince <= 10.0) {
						if (this.holdLogged != false) {
							return;
						}
						this.holdLogged = true;
						pSVar2 = System_String.Concat("[Focus] focus back: hands held until the controllers are back on your side (",pSStack_28,")");
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar2);
						return;
					}
					values = func_0x02600adc(string___TypeInfo,5);
					if (values == null) {
		LAB_02aad01c:
						ThrowNullReferenceException();
					}
					if ((int)values.Length == 0) {
		LAB_02aad018:
						ThrowIndexOutOfRangeException();
					}
					values[0] = "[Focus] hands still not reachable after ";
					fVar4 = (float)func_0x026009b8(values.m_Items);
					uStack_34 = 0x41200000;
					pSVar2 = System_Single.ToString(fVar4,&uStack_34);
					if ((uint)values.Length < 2) goto LAB_02aad018;
					values[1] = pSVar2;
					func_0x026009b8(values.m_Items + 1,pSVar2);
					if ((uint)values.Length < 3) goto LAB_02aad018;
					values[2] = " s (";
					func_0x026009b8(values.m_Items + 2);
					if ((uint)values.Length < 4) goto LAB_02aad018;
					values[3] = pSStack_28;
					func_0x026009b8(values.m_Items + 3);
					if ((uint)values.Length < 5) goto LAB_02aad018;
					values[4] = "): resumed anyway";
					func_0x026009b8();
					pSVar2 = System_String.Concat(values);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar2);
				}
				Wardraft_Player_FocusGuard.Restore(this,false,in_x2);
			}
		}
		return;
	}

	public void .ctor()
	{
		this.hasFocus = true;
		this.focusBackAt = -1.0;
		this.holdSince = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Player_FocusGuard.overlayUntil = -1.0;
		return;
	}
}

