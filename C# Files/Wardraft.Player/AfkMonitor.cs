// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class AfkMonitor.<>c // TypeDefIndex: 207
{
	// Fields
	public static readonly AfkMonitor.<>c <>9; // 0x0
	public static Func<bool> <>9__48_0; // 0x8

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_AfkMonitor___c_o *this;
		Wardraft_Player_AfkMonitor___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Player_AfkMonitor_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Player_AfkMonitor_<>c.__9 = this;
		pWVar4 = Wardraft_Player_AfkMonitor_<>c_TypeInfo.static_fields;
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

	internal bool <Install>b__48_0()
	{
		bool bVar1;
		Wardraft_Player_AfkMonitor_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Player_AfkMonitor_o *x;
		float fVar3;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
			method = extraout_x1_01;
		}
		pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			pWVar2 =  func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		bVar1 = Wardraft_Player_AfkMonitor.get_Active(pWVar2);
		if (bVar1) {
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo;
				if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				fVar3 = Wardraft_Player_AfkMonitor.get_IdleSeconds(pWVar2);
				return Wardraft_Player_AfkMonitor.RespawnIdleSeconds <= fVar3;
			}
		}
		return false;
	}
}

// Namespace: Wardraft.Player
[DefaultExecutionOrder(-1000)]
public sealed class AfkMonitor : MonoBehaviour // TypeDefIndex: 208
{
	// Fields
	[CompilerGenerated]
	private static AfkMonitor <Instance>k__BackingField; // 0x0
	public static bool Enabled; // 0x8
	public static float MatchSeconds; // 0xC
	public static float PlaneSeconds; // 0x10
	public static float RespawnIdleSeconds; // 0x14
	public const float MovePosition = 0.03;
	public const float MoveAngle = 6;
	public const float ResumeGrace = 3;
	[CompilerGenerated]
	private static int <SentBack>k__BackingField; // 0x18
	[CompilerGenerated]
	private static int <WentOffline>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static string <LastAction>k__BackingField; // 0x20
	public static bool RequireHeadset; // 0x28
	private readonly Stopwatch clock; // 0x20
	private float lastMove; // 0x28
	private float planeSince; // 0x2C
	private float resumedAt; // 0x30
	private bool havePose; // 0x34
	private bool sentThisMatch; // 0x35
	private bool offline; // 0x36
	private bool inputSeen; // 0x37
	private readonly Vector2[] lastInput; // 0x38
	private Vector3 aHead; // 0x40
	private Vector3 aL; // 0x4C
	private Vector3 aR; // 0x58
	private Quaternion qHead; // 0x64
	private Quaternion qL; // 0x74
	private Quaternion qR; // 0x84
	private float nextWhy; // 0x94
	[CompilerGenerated]
	private static string <LastMoveReason>k__BackingField; // 0x30
	private static Transform headCache; // 0x38

	// Properties
	public static AfkMonitor Instance { get; set; }
	public static float IdleSeconds { get; }
	public static int SentBack { get; set; }
	public static int WentOffline { get; set; }
	public static string LastAction { get; set; }
	public static bool HoldRespawn { get; }
	public static bool Active { get; }
	private float Now { get; }
	public static string LastMoveReason { get; set; }

	// Methods

	[CompilerGenerated]
	public static AfkMonitor get_Instance()
	{
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_AfkMonitor._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(AfkMonitor value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Player_AfkMonitor_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		Wardraft_Player_AfkMonitor._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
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

	public static float get_IdleSeconds()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Wardraft_Player_AfkMonitor_o *pWVar2;
		float fVar3;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0.0;
		}
		method_00 = extraout_x1;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_02;
		}
		pWVar2 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
		if (pWVar2 != null) {
			fVar3 = Wardraft_Player_AfkMonitor.get_Now(pWVar2,method_00);
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
			if (pWVar2 != null) {
				return fVar3 - pWVar2.lastMove;
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_SentBack()
	{
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_AfkMonitor._SentBack_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_SentBack(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		Wardraft_Player_AfkMonitor._SentBack_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_WentOffline()
	{
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_AfkMonitor._WentOffline_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_WentOffline(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		Wardraft_Player_AfkMonitor._WentOffline_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastAction()
	{
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_AfkMonitor._LastAction_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastAction(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Player_AfkMonitor._LastAction_k__BackingField;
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

	public static bool get_HoldRespawn()
	{
		bool bVar1;
		Wardraft_Player_AfkMonitor_c *pWVar2;
		Wardraft_Player_AfkMonitor_o *x;
		float fVar3;

		pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Player_AfkMonitor.get_Active(pWVar2);
		if (bVar1) {
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo;
				if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
					pWVar2 = func_0x02600b6c();
				}
				fVar3 = Wardraft_Player_AfkMonitor.get_IdleSeconds(pWVar2);
				return Wardraft_Player_AfkMonitor.RespawnIdleSeconds <= fVar3;
			}
		}
		return false;
	}

	public static bool get_Active()
	{
		bool bVar1;
		Wardraft_Player_AfkMonitor_StaticFields *pWVar2;
		UnityEngine_XR_InputDevice_o UStack_30;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
		if (pWVar2.Enabled != false) {
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
			}
			if (pWVar2.RequireHeadset == false) {
				return true;
			}
			if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Application.get_isEditor();
			if (!bVar1) {
				if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				UStack_30 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(3);
				bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_30);
				return bVar1;
			}
		}
		return false;
	}

	private static bool HeadsetTracking()
	{
		bool bVar1;
		UnityEngine_XR_InputDevice_o UStack_20;

		UStack_20 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(3);
		bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_20);
		return bVar1;
	}

	private float get_Now()
	{
		MethodInfo *extraout_x1;
		double dVar1;
		System_TimeSpan_o SStack_18;

		if (this.clock != null) {
			SStack_18 = System_Diagnostics_Stopwatch.get_Elapsed(this.clock);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar1 = System_TimeSpan.get_TotalSeconds(&SStack_18);
			return (float)dVar1;
		}
		ThrowNullReferenceException(0,method);
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Player_AfkMonitor_StaticFields *pWVar4;
		Wardraft_Player_AfkMonitor_o *pWVar5;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[AfkMonitor]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<AfkMonitor>__);
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo);
			}
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_AfkMonitor._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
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

	[CompilerGenerated]
	public static string get_LastMoveReason()
	{
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Player_AfkMonitor._LastMoveReason_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastMoveReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Player_AfkMonitor._LastMoveReason_k__BackingField;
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

	private void Why(string s)
	{
		System_String_o **ppSVar1;
		System_String_o *pSVar2;
		undefined8 *puVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;
		float fVar9;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar1 = &Wardraft_Player_AfkMonitor._LastMoveReason_k__BackingField;
		*ppSVar1 = s;
		func_0x026009b8(ppSVar1,s);
		fVar9 = Wardraft_Player_AfkMonitor.get_Now(this,method_00);
		if (fVar9 < this.nextWhy) {
			return;
		}
		fVar9 = Wardraft_Player_AfkMonitor.get_Now(this,method_01);
		this.nextWhy = fVar9 + 5.0;
		pSVar2 = System_String.Concat("[AFK] movement: ",s);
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

	private string Head(Vector3 h, Quaternion qh, Vector3 l, Quaternion ql, Vector3 r, Quaternion qr)
	{
		undefined8 uVar1;
		undefined8 extraout_x1;
		System_String_o **ppSVar2;
		float fVar3;
		float extraout_s0;
		float fVar4;
		float fVar5;
		undefined1 auVar6 [16];

		auVar6._8_8_ = method;
		auVar6._0_8_ = this;
		fVar3 = h.x - (this.aHead).x;
		fVar4 = h.y - (this.aHead).y;
		fVar5 = h.z - (this.aHead).z;
		if (0.0009 < fVar3 * fVar3 + fVar4 * fVar4 + fVar5 * fVar5) {
		LAB_02aa38f0:
			ppSVar2 = &"head";
		}
		else {
			fVar3 = (float)NEON_fminnm(ABS(qh.w * (this.qHead).w + qh.z * (this.qHead).z + qh.x * (this.qHead).x + qh.y * (this.qHead).y),0x3f800000);
			if (fVar3 <= 0.999999) {
				uVar1 = func_0x05699b20(auVar6._0_8_,auVar6._8_8_);
				auVar6._8_8_ = extraout_x1;
				auVar6._0_8_ = uVar1;
				if (6.0 < (extraout_s0 + extraout_s0) * 57.29578) goto LAB_02aa38f0;
			}
			fVar5 = l.x - (this.aL).x;
			fVar4 = l.y - (this.aL).y;
			fVar3 = l.z - (this.aL).z;
			if ((0.0009 < fVar5 * fVar5 + fVar4 * fVar4 + fVar3 * fVar3) || ((fVar3 = (float)NEON_fminnm(ABS(ql.w * (this.qL).w + ql.z * (this.qL).z + ql.x * (this.qL).x + ql.y * (this.qL).y),0x3f800000), fVar3 <= 0.999999 && (fVar3 = (float)func_0x05699b20(auVar6._0_8_,auVar6._8_8_), 6.0 < (fVar3 + fVar3) * 57.29578)))) {
				ppSVar2 = &"left hand";
			}
			else {
				ppSVar2 = &"right hand";
			}
		}
		return *ppSVar2;
	}

	public static void Touch()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x3;
		Wardraft_Player_AfkMonitor_o *pWVar8;
		Wardraft_CargoPlane_PlaneFlow_o *this;
		float fVar9;

		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar8,null);
		if (!bVar2) {
			return;
		}
		method_01 = extraout_x1;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_00;
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_01 = extraout_x1_02;
		}
		pWVar8 = Wardraft_Player_AfkMonitor._Instance_k__BackingField;
		if (pWVar8 != null) {
			fVar9 = Wardraft_Player_AfkMonitor.get_Now(pWVar8,method_01);
			pWVar8.lastMove = fVar9;
			if (0.0 <= pWVar8.planeSince) {
				fVar9 = Wardraft_Player_AfkMonitor.get_Now(pWVar8,method_02);
				pWVar8.planeSince = fVar9;
			}
			if (pWVar8.offline != false) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
				if (bVar2) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
					if (!bVar2) {
						pWVar8.offline = false;
						if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar1 = "back online";
						if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar3 = &Wardraft_Player_AfkMonitor._LastAction_k__BackingField;
						*ppSVar3 = pSVar1;
						func_0x026009b8(ppSVar3,pSVar1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log("[AFK] moving again: your own plane online again.");
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
						}
						Wardraft_CargoPlane_Destinations.ForceOffline = false;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar2 = UnityEngine_Object.op_Equality(this,null);
						if (!bVar2) {
							if (this.travelling == false) {
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_CargoPlane_Destinations.Switcher != null) {
									method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										method_00 = func_0x02600b6c();
									}
									bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane(method_00);
									if (bVar2) {
										pSVar4 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(this,0,false,in_x3);
										if (pSVar4 == null) {
											func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
											uVar6 = func_0x02600c80();
											uVar7 = func_0x02600a20(&"routine is null");
											FUN_04b526d4(uVar6,uVar7,0);
										}
										else {
											if (pcRam0000000005e1aed0 == (code *)0x0) {
												pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
											}
											uVar5 = (*pcRam0000000005e1aed0)(this);
											if ((uVar5 & 1) != 0) {
												if (pcRam0000000005e1aee0 == (code *)0x0) {
													pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
												}
												(*pcRam0000000005e1aee0)(this,pSVar4);
												return;
											}
											func_0x02600a20(&System_ArgumentException_TypeInfo);
											uVar6 = func_0x02600c80();
											uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
											FUN_04aa56bc(uVar6,uVar7,0);
										}
										uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
										FUN_02600b5c(uVar6,uVar7);
									}
								}
							}
						}
						return;
					}
				}
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void Moved()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_Collections_IEnumerator_o *pSVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_PlaneFlow_o *__this_00;
		float fVar8;

		fVar8 = Wardraft_Player_AfkMonitor.get_Now(this,method);
		this.lastMove = fVar8;
		if (0.0 <= this.planeSince) {
			fVar8 = Wardraft_Player_AfkMonitor.get_Now(this,method_01);
			this.planeSince = fVar8;
		}
		if (this.offline != false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (bVar2) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (!bVar2) {
					this.offline = false;
					if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar1 = "back online";
					if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar3 = &Wardraft_Player_AfkMonitor._LastAction_k__BackingField;
					*ppSVar3 = pSVar1;
					func_0x026009b8(ppSVar3,pSVar1);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[AFK] moving again: your own plane online again.");
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_00 = Wardraft_CargoPlane_PlaneFlow._Instance_k__BackingField;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					}
					Wardraft_CargoPlane_Destinations.ForceOffline = false;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar2) {
						if (__this_00.travelling == false) {
							if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_CargoPlane_Destinations.Switcher != null) {
								method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									method_00 = func_0x02600b6c();
								}
								bVar2 = Wardraft_CargoPlane_Destinations.get_InPlane(method_00);
								if (bVar2) {
									pSVar4 = Wardraft_CargoPlane_PlaneFlow.SeamlessRoutine(__this_00,0,false,in_x3);
									if (pSVar4 == null) {
										func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
										uVar6 = func_0x02600c80();
										uVar7 = func_0x02600a20(&"routine is null");
										FUN_04b526d4(uVar6,uVar7,0);
									}
									else {
										if (pcRam0000000005e1aed0 == (code *)0x0) {
											pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
										}
										uVar5 = (*pcRam0000000005e1aed0)(__this_00);
										if ((uVar5 & 1) != 0) {
											if (pcRam0000000005e1aee0 == (code *)0x0) {
												pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
											}
											(*pcRam0000000005e1aee0)(__this_00,pSVar4);
											return;
										}
										func_0x02600a20(&System_ArgumentException_TypeInfo);
										uVar6 = func_0x02600c80();
										uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
										FUN_04aa56bc(uVar6,uVar7,0);
									}
									uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
									FUN_02600b5c(uVar6,uVar7);
								}
							}
						}
					}
					return;
				}
			}
		}
		return;
	}

	private void OnApplicationPause(bool paused)
	{
		float fVar1;

		if (!paused) {
			fVar1 = Wardraft_Player_AfkMonitor.get_Now(this);
			this.resumedAt = fVar1;
		}
		return;
	}

	private void Update()
	{
		int iVar1;
		UnityEngine_Vector3_o l;
		UnityEngine_Quaternion_o ql;
		UnityEngine_Quaternion_o qh;
		undefined8 uVar2;
		undefined8 uVar3;
		bool bVar4;
		bool bVar5;
		Wardraft_Player_AfkMonitor_c *pWVar6;
		System_String_o *pSVar7;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		System_String_o **ppSVar8;
		Il2CppObject *pIVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		UnityEngine_Vector3_o *l_00;
		MethodInfo *pMVar10;
		MethodInfo *in_x6;
		UnityEngine_Vector2_array *pUVar11;
		uint uVar12;
		Wardraft_Match_MatchDirector_o *__this_01;
		uint uVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		UnityEngine_Vector3_o h;
		UnityEngine_Vector3_o in_stack_fffffffffffffeb0;
		UnityEngine_Quaternion_o in_stack_fffffffffffffec0;
		System_Collections_Generic_List_Enumerator_T__o SStack_128;
		System_Collections_Generic_List_Enumerator_T__o SStack_110;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_Quaternion_o UStack_d0;
		UnityEngine_Vector3_o UStack_c0;
		UnityEngine_Quaternion_o UStack_b0;
		UnityEngine_Vector3_o UStack_a0;

		UStack_a0.z = 0.0;
		UStack_b0.z = 0.0;
		UStack_b0.w = 0.0;
		UStack_a0.x = 0.0;
		UStack_a0.y = 0.0;
		UStack_b0.x = 0.0;
		UStack_b0.y = 0.0;
		UStack_c0.z = 0.0;
		UStack_d0.z = 0.0;
		UStack_d0.w = 0.0;
		UStack_c0.x = 0.0;
		UStack_c0.y = 0.0;
		UStack_d0.x = 0.0;
		UStack_d0.y = 0.0;
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		SStack_110._list = 0x0;
		SStack_110._index = 0;
		SStack_110._version = 0;
		SStack_110._current = 0x0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
		if (bVar4) {
			this.sentThisMatch = false;
		}
		pWVar6 = Wardraft_Player_AfkMonitor_TypeInfo;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			pWVar6 = func_0x02600b6c();
		}
		bVar4 = Wardraft_Player_AfkMonitor.get_Active(pWVar6);
		if (!bVar4) {
			fVar15 = Wardraft_Player_AfkMonitor.get_Now(this,method_00);
			this.lastMove = fVar15;
			this.havePose = false;
			return;
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		l_00 = &UStack_c0;
		bVar4 = Wardraft_Player_AfkMonitor.Sample(&UStack_a0,&UStack_b0,l_00,&UStack_d0,&UStack_e0,&UStack_f0,in_x6);
		fVar15 = UStack_a0.z;
		uVar2 = UStack_a0._0_8_;
		if (bVar4) {
			bVar4 = this.havePose;
			pSVar7 = "";
			if (bVar4 != false) {
				fVar14 = UStack_a0.x - (this.aHead).x;
				fVar16 = UStack_a0.y - (this.aHead).y;
				fVar17 = UStack_a0.z - (this.aHead).z;
				qh.y = UStack_b0.y;
				qh.x = UStack_b0.x;
				qh.z = UStack_b0.z;
				qh.w = UStack_b0.w;
				pMVar10 = extraout_x1_00;
				if ((((fVar14 * fVar14 + fVar16 * fVar16 + fVar17 * fVar17 <= 0.0009) && ((((fVar14 = (float)NEON_fminnm(ABS(UStack_b0.w * (this.qHead).w + UStack_b0.z * (this.qHead).z + UStack_b0.x * (this.qHead).x + UStack_b0.y * (this.qHead).y),0x3f800000), 0.999999 < fVar14 || (fVar14 = (float)func_0x05699b20(), pMVar10 = extraout_x1_01, (fVar14 + fVar14) * 57.29578 <= 6.0)) && (uVar22 = (this.aL).y, uVar26 = (this.aL).z, fVar14 = UStack_c0.x - (this.aL).x, fVar14 * fVar14 + (UStack_c0.y - (float)uVar22) * (UStack_c0.y - (float)uVar22) + (UStack_c0.z - (float)uVar26) * (UStack_c0.z - (float)uVar26) <= 0.0009)) && ((uVar18 = (this.qL).x, uVar20 = (this.qL).y, uVar23 = (this.qL).z, uVar27 = (this.qL).w, fVar14 = (float)NEON_fminnm(ABS(UStack_d0.w * (float)uVar27 + UStack_d0.z * (float)uVar23 + UStack_d0.x * (float)uVar18 + UStack_d0.y * (float)uVar20),0x3f800000), 0.999999 < fVar14 || (fVar14 = (float)func_0x05699b20(), pMVar10 = extraout_x1_02, (fVar14 + fVar14) * 57.29578 <= 6.0)))))) && (uVar24 = (this.aR).y, uVar28 = (this.aR).z, fVar14 = UStack_e0.x - (this.aR).x, fVar14 * fVar14 + (UStack_e0.y - (float)uVar24) * (UStack_e0.y - (float)uVar24) + (UStack_e0.z - (float)uVar28) * (UStack_e0.z - (float)uVar28) <= 0.0009)) && ((uVar19 = (this.qR).x, uVar21 = (this.qR).y, uVar25 = (this.qR).z, uVar29 = (this.qR).w, fVar14 = (float)NEON_fminnm(ABS(UStack_f0.w * (float)uVar29 + UStack_f0.z * (float)uVar25 + UStack_f0.x * (float)uVar19 + UStack_f0.y * (float)uVar21),0x3f800000), 0.999999 < fVar14 || (fVar14 = (float)func_0x05699b20(), pMVar10 = extraout_x1_06, (fVar14 + fVar14) * 57.29578 <= 6.0)))) goto LAB_02aa4178;
				uVar3 = UStack_a0._0_8_;
				l.y = UStack_c0.y;
				l.x = UStack_c0.x;
				ql.z = UStack_d0.z;
				ql.y = UStack_d0.y;
				l.z = UStack_c0.z;
				ql.x = UStack_d0.x;
				ql.w = UStack_d0.w;
				h.z = fVar15;
				UStack_a0.x = (float)uVar2;
				UStack_a0.y = SUB84(uVar2,4);
				h.x = UStack_a0.x;
				h.y = UStack_a0.y;
				UStack_a0._0_8_ = uVar3;
				pSVar7 = Wardraft_Player_AfkMonitor.Head(this,h,qh,l,ql,in_stack_fffffffffffffeb0,in_stack_fffffffffffffec0, pMVar10);
			}
			this.havePose = true;
			(this.aHead).z = UStack_a0.z;
			(this.aHead).x = UStack_a0.x;
			(this.aHead).y = UStack_a0.y;
			(this.qHead).z = UStack_b0.z;
			(this.qHead).w = UStack_b0.w;
			(this.qHead).x = UStack_b0.x;
			(this.qHead).y = UStack_b0.y;
			(this.aL).z = UStack_c0.z;
			(this.aL).x = UStack_c0.x;
			(this.aL).y = UStack_c0.y;
			(this.qL).z = UStack_d0.z;
			(this.qL).w = UStack_d0.w;
			(this.qL).x = UStack_d0.x;
			(this.qL).y = UStack_d0.y;
			(this.aR).z = UStack_e0.z;
			(this.aR).x = UStack_e0.x;
			(this.aR).y = UStack_e0.y;
			(this.qR).z = UStack_f0.z;
			(this.qR).w = UStack_f0.w;
			(this.qR).x = UStack_f0.x;
			(this.qR).y = UStack_f0.y;
			if (bVar4 == true) {
				Wardraft_Player_AfkMonitor.Why(this,pSVar7,l_00);
				Wardraft_Player_AfkMonitor.Moved(this,method_01);
			}
			else {
				fVar15 = Wardraft_Player_AfkMonitor.get_Now(this,pSVar7);
				this.lastMove = fVar15;
			}
		}
		LAB_02aa4178:
		if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Interaction_HandGrabber.All;
		if (__this_00 != null) {
			System_Collections_Generic_List<object>.GetEnumerator(&SStack_128,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
			SStack_110._list =  CONCAT44(SStack_128._list._4_4_,SStack_128._list._0_4_);
			SStack_110._index = SStack_128._index;
			SStack_110._version = SStack_128._version;
			SStack_110._current = SStack_128._current;
			uVar13 = 0;
			while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), pIVar9 = SStack_110._current, bVar4) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar10 = 0x0;
				bVar4 = UnityEngine_Object.op_Equality(pIVar9,null);
				if (!bVar4) {
					pUVar11 = this.lastInput;
					uVar12 = (uint)pUVar11.Length;
					if ((int)uVar13 < (int)uVar12) {
						fVar14 = *(float *)((long)&(((long)pIVar9 + 0x30)).m_CachedPtr + 4);
						fVar15 = *(float *)&(((long)pIVar9 + 0x48)).klass;
						if ((0.3 < ABS(fVar14 - pUVar11[(int)uVar13].x)) || (0.3 < ABS(fVar15 - pUVar11[(int)uVar13].y))) {
							pUVar11[(int)uVar13].x = fVar14;
							pUVar11[(int)uVar13].y = fVar15;
							if (this.inputSeen != false) {
								Wardraft_Player_AfkMonitor.Why(this,"input",pMVar10);
								Wardraft_Player_AfkMonitor.Moved(this,method_02);
							}
						}
						uVar13 = uVar13 + 1;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_110,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
			this.inputSeen = true;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = Wardraft_CargoPlane_Destinations.get_InPlane();
			pMVar10 = method_03;
			if (bVar4) {
				if (this.planeSince < 0.0) {
					fVar15 = Wardraft_Player_AfkMonitor.get_Now(this,method_03);
					this.planeSince = fVar15;
					pMVar10 = extraout_x1_03;
				}
			}
			else {
				this.planeSince = -1.0;
				this.offline = false;
			}
			fVar15 = Wardraft_Player_AfkMonitor.get_Now(this,pMVar10);
			if (3.0 <= fVar15 - this.resumedAt) {
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_CargoPlane_PlaneFlow.get_Busy();
				if (!bVar5) {
					if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_CargoPlane_PlaneFlow.get_Jumping();
					if (!bVar5) {
						fVar15 = Wardraft_Player_AfkMonitor.get_Now(this,method_04);
						fVar15 = fVar15 - this.lastMove;
						if (bVar4) {
							this.sentThisMatch = false;
							if (this.offline == false) {
								fVar14 = Wardraft_Player_AfkMonitor.get_Now(this,method_05);
								fVar16 = this.planeSince;
								if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar17 = Wardraft_Player_AfkMonitor.PlaneSeconds;
								if (fVar17 <= fVar14 - fVar16) {
									if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										fVar17 = Wardraft_Player_AfkMonitor.PlaneSeconds;
									}
									if ((fVar17 <= fVar15) && (bVar4 = Wardraft_CargoPlane_PlaneEvents.get_Online(), bVar4))
									{
										this.offline = true;
										if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Player_AfkMonitor. _WentOffline_k__BackingField;
										if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar6 = Wardraft_Player_AfkMonitor_TypeInfo;
										Wardraft_Player_AfkMonitor._WentOffline_k__BackingField = iVar1 + 1;
										pSVar7 = "plane: offline";
										if ((pWVar6._2).cctor_finished == 0) {
											func_0x02600b6c();
											pWVar6 = Wardraft_Player_AfkMonitor_TypeInfo;
										}
										ppSVar8 = &pWVar6.static_fields._LastAction_k__BackingField;
										*ppSVar8 = pSVar7;
										func_0x026009b8(ppSVar8,pSVar7);
										SStack_128._list._0_4_ = Wardraft_Player_AfkMonitor.PlaneSeconds;
										pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_128);
										pSVar7 = System_String.Format("[AFK] {0:F0} s still in the plane: out of the code / room, your own plane offline until you move.",pIVar9);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar7);
										if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_CargoPlane_PlaneFlow.GoOfflineHome();
									}
								}
							}
						}
						else {
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_01 = Wardraft_Match_MatchDirector. _Instance_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
							if (!bVar4) {
								if (__this_01 == null) goto LAB_02aa46c4;
								bVar4 = Wardraft_Match_MatchDirector.get_Running(__this_01);
								if (bVar4) {
									pMVar10 = extraout_x1_04;
									if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar10 = extraout_x1_05;
									}
									if (fVar15 < Wardraft_Player_AfkMonitor.MatchSeconds) {
										return;
									}
									if (this.sentThisMatch != false) {
										return;
									}
									Wardraft_Player_AfkMonitor.SendBackToPlane(this,fVar15,pMVar10);
									return;
								}
							}
							this.sentThisMatch = false;
						}
					}
				}
			}
			return;
		}
		LAB_02aa46c4:
		ThrowNullReferenceException();
	}

	private void SendBackToPlane(float idle)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *leaderUid;
		Il2CppObject *pIVar4;
		System_String_o **ppSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Func_string__o *pSVar6;
		System_Collections_Generic_List_PartyMember__o *members;
		float fVar7;
		float fStack_48;
		float fStack_44;

		this.sentThisMatch = true;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo,method);
		}
		iVar1 = Wardraft_Player_AfkMonitor._SentBack_k__BackingField;
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_AfkMonitor._SentBack_k__BackingField = iVar1 + 1;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = Wardraft_CargoPlane_Party.get_Synced();
		if (bVar2) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
			if (bVar2) {
				pSVar6 = Wardraft_CargoPlane_PartyDriver.SessionName;
				pSVar3 = "";
				if (pSVar6 != null) {
					pSVar3 =  (*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				members = Wardraft_CargoPlane_Party.Members;
				leaderUid = Wardraft_CargoPlane_Party.get_LocalUid();
				bVar2 = System_String.IsNullOrEmpty(pSVar3);
				if (bVar2) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
				}
				pSVar3 = Wardraft_CargoPlane_PartyRules.AfkSuccessor(members, leaderUid,pSVar3);
				if (0 < pSVar3._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party.HandOff(pSVar3);
					pSVar3 = System_String.Concat("[AFK] leader sent back: the crown goes to ",pSVar3," (longest present in the match).");
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
				}
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.LastPubOffer = false;
		if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_PlaneFlow.SkipNextRejoinOffer = true;
		fVar7 = UnityEngine_Time.get_realtimeSinceStartup();
		Wardraft_CargoPlane_PlaneFlow.SkipNextRejoinOfferAt = fVar7;
		fStack_44 = idle;
		pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_44);
		pSVar3 = System_String.Format("match: sent back after {0:F0} s",pIVar4);
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo);
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar5 = &Wardraft_Player_AfkMonitor._LastAction_k__BackingField;
		*ppSVar5 = pSVar3;
		func_0x026009b8(ppSVar5,pSVar3);
		fStack_48 = idle;
		pIVar4 = func_0x02600b74(float_TypeInfo,&fStack_48);
		pSVar3 = System_String.Format("[AFK] {0:F0} s without moving in a match: back to the plane (code / pub kept).",pIVar4);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar3);
		Wardraft_CargoPlane_PlaneFlow.TravelBackToPlane();
		return;
	}

	private static bool Sample(out Vector3 head, out Quaternion qh, out Vector3 l, out Quaternion ql, out Vector3 r, out Quaternion qr)
	{
		Il2CppObject *x;
		bool bVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Camera_o *x_00;
		UnityEngine_Transform_o **ppUVar2;
		System_Collections_Generic_List_HandGrabber__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		Wardraft_Interaction_HandGrabber_o *__;
		MethodInfo *method_00;
		UnityEngine_Quaternion_StaticFields *pUVar3;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		undefined4 uVar13;
		undefined4 uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Quaternion_o UVar20;
		UnityEngine_Quaternion_o UVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o point_00;
		System_Collections_Generic_List_Enumerator_T__o SStack_148;
		System_Collections_Generic_List_Enumerator_T__o SStack_130;
		UnityEngine_Quaternion_o UStack_110;
		UnityEngine_Vector3_o UStack_100;
		UnityEngine_Quaternion_o UStack_f0;
		UnityEngine_Vector3_o UStack_e0;
		UnityEngine_XR_InputDevice_o UStack_d0;
		UnityEngine_XR_InputDevice_o UStack_c0;
		UnityEngine_XR_InputDevice_o UStack_b0;

		UStack_b0 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_c0 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_d0 = (UnityEngine_XR_InputDevice_o)ZEXT816(0);
		UStack_e0.z = 0.0;
		UStack_f0.z = 0.0;
		UStack_f0.w = 0.0;
		UStack_e0.x = 0.0;
		UStack_e0.y = 0.0;
		UStack_f0.x = 0.0;
		UStack_f0.y = 0.0;
		UStack_100.z = 0.0;
		UStack_110.z = 0.0;
		UStack_110.w = 0.0;
		UStack_100.x = 0.0;
		UStack_100.y = 0.0;
		UStack_110.x = 0.0;
		UStack_110.y = 0.0;
		SStack_130._list = 0x0;
		SStack_130._index = 0;
		SStack_130._version = 0;
		SStack_130._current = 0x0;
		r.z = 0.0;
		r.x = 0.0;
		r.y = 0.0;
		l.z = 0.0;
		l.x = 0.0;
		l.y = 0.0;
		head.z = 0.0;
		head.x = 0.0;
		head.y = 0.0;
		pUVar3 = UnityEngine_Quaternion_TypeInfo.static_fields;
		fVar5 = (pUVar3.identityQuaternion).x;
		fVar7 = (pUVar3.identityQuaternion).y;
		fVar9 = (pUVar3.identityQuaternion).z;
		fVar15 = (pUVar3.identityQuaternion).w;
		qr.x = fVar5;
		qr.y = fVar7;
		qr.z = fVar9;
		qr.w = fVar15;
		ql.x = fVar5;
		ql.y = fVar7;
		ql.z = fVar9;
		ql.w = fVar15;
		qh.x = fVar5;
		qh.y = fVar7;
		qh.z = fVar9;
		qh.w = fVar15;
		UStack_b0 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(3);
		bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_b0);
		if (bVar1) {
			if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_b0, (UnityEngine_XR_CommonUsages.devicePosition). _name_k__BackingField,head);
			if (bVar1) {
				if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_b0, (UnityEngine_XR_CommonUsages.deviceRotation). _name_k__BackingField,qh);
				if (bVar1) {
					UStack_c0 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(4);
					UStack_d0 = UnityEngine_XR_InputDevices.GetDeviceAtXRNode(5);
					UVar20 = UnityEngine_Quaternion.Inverse(*qh);
					fVar15 = UVar20.w;
					fVar9 = UVar20.z;
					fVar7 = UVar20.y;
					fVar5 = UVar20.x;
					bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_c0);
					if (bVar1) {
						if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_c0, (UnityEngine_XR_CommonUsages.devicePosition). _name_k__BackingField,&UStack_e0);
						if (bVar1) {
							if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_c0, (UnityEngine_XR_CommonUsages.deviceRotation) ._name_k__BackingField,&UStack_f0);
							if (bVar1) {
								uVar10 = head.x;
								uVar13 = head.y;
								UVar22.x = UStack_e0.x - (float)uVar10;
								UVar22.z = UStack_e0.z - head.z;
								UVar22.y = UStack_e0.y - (float)uVar13;
								UVar22 = UnityEngine_Quaternion.op_Multiply(UVar20,UVar22);
								l.x = UVar22.x;
								l.y = UVar22.y;
								l.z = UVar22.z;
								ql.x = (fVar7 * UStack_f0.z + fVar15 * UStack_f0.x + fVar5 * UStack_f0.w) - fVar9 * UStack_f0.y;
								ql.y = (fVar9 * UStack_f0.x + fVar15 * UStack_f0.y + fVar7 * UStack_f0.w) - fVar5 * UStack_f0.z;
								ql.z = (fVar5 * UStack_f0.y + fVar15 * UStack_f0.z + fVar9 * UStack_f0.w) - fVar7 * UStack_f0.x;
								ql.w = ((fVar15 * UStack_f0.w - fVar5 * UStack_f0.x) - fVar7 * UStack_f0.y) - fVar9 * UStack_f0.z;
							}
						}
					}
					bVar1 = UnityEngine_XR_InputDevice.get_isValid(&UStack_d0);
					if (!bVar1) {
						return true;
					}
					if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_d0, (UnityEngine_XR_CommonUsages.devicePosition). _name_k__BackingField,&UStack_100);
					if (!bVar1) {
						return true;
					}
					if ((UnityEngine_XR_CommonUsages_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_XR_InputDevice.TryGetFeatureValue(&UStack_d0, (UnityEngine_XR_CommonUsages.deviceRotation). _name_k__BackingField,&UStack_110);
					if (!bVar1) {
						return true;
					}
					uVar11 = head.x;
					uVar14 = head.y;
					UVar23.x = UStack_100.x - (float)uVar11;
					UVar23.z = UStack_100.z - head.z;
					UVar23.y = UStack_100.y - (float)uVar14;
					UVar22 = UnityEngine_Quaternion.op_Multiply(UVar20,UVar23);
					r.x = UVar22.x;
					r.y = UVar22.y;
					r.z = UVar22.z;
					fVar18 = (fVar7 * UStack_110.z + fVar15 * UStack_110.x + fVar5 * UStack_110.w) - fVar9 * UStack_110.y;
					fVar19 = (fVar9 * UStack_110.x + fVar15 * UStack_110.y + fVar7 * UStack_110.w) - fVar5 * UStack_110.z;
					fVar6 = (fVar5 * UStack_110.y + fVar15 * UStack_110.z + fVar9 * UStack_110.w) - fVar7 * UStack_110.x;
					fVar5 = ((fVar15 * UStack_110.w - fVar5 * UStack_110.x) - fVar7 * UStack_110.y) - fVar9 * UStack_110.z;
					goto LAB_02aa5044;
				}
			}
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Player_AfkMonitor.headCache;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
		LAB_02aa4c50:
			x_00 = UnityEngine_Camera.get_main();
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar1) {
				if (x_00 == null) goto LAB_02aa5084;
				pUVar4 = UnityEngine_Component.get_transform(x_00);
			}
			else {
				pUVar4 = Wardraft_Weapons_LocalPlayerHead.Get(0x0,__,method_00);
			}
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppUVar2 = &Wardraft_Player_AfkMonitor.headCache;
			*ppUVar2 = pUVar4;
			func_0x026009b8(ppUVar2,pUVar4);
		}
		else {
			if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar4 = Wardraft_Player_AfkMonitor.headCache;
			if ((pUVar4 == null) || (this = UnityEngine_Component.get_gameObject(pUVar4), this == null)) goto LAB_02aa5084;
			bVar1 = UnityEngine_GameObject.get_activeInHierarchy(this);
			if (!bVar1) goto LAB_02aa4c50;
		}
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar4 = Wardraft_Player_AfkMonitor.headCache;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar4,null);
		if (bVar1) {
			return false;
		}
		if (pUVar4 != null) {
			UVar22 = UnityEngine_Transform.get_localPosition(pUVar4);
			head.x = UVar22.x;
			head.y = UVar22.y;
			head.z = UVar22.z;
			UVar20 = UnityEngine_Transform.get_localRotation(pUVar4);
			qh.x = UVar20.x;
			qh.y = UVar20.y;
			qh.z = UVar20.z;
			qh.w = UVar20.w;
			if ((Wardraft_Interaction_HandGrabber_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Interaction_HandGrabber.All;
			if (__this_00 != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_148,__this_00,  Method_System_Collections_Generic_List<HandGrabber>_GetEnumerator__);
				__this_01 = 0x0;
				SStack_130._index = SStack_148._index;
				SStack_130._version = SStack_148._version;
				SStack_130._list = SStack_148._list;
				SStack_130._current = SStack_148._current;
				__this_02 = 0x0;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_MoveNext__), x = SStack_130._current, bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						if (*(int *)&(((long)x + 0x18)).monitor == 4) {
							__this_02 = UnityEngine_Component.get_transform(x);
						}
						else if (*(int *)&(((long)x + 0x18)).monitor == 5) {
							__this_01 = UnityEngine_Component.get_transform(x);
						}
					}
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_130,  Method_System_Collections_Generic_List_Enumerator<HandGrabber>_Dispose__);
				UVar20 = UnityEngine_Transform.get_rotation(pUVar4);
				UVar20 = UnityEngine_Quaternion.Inverse(UVar20);
				fVar15 = UVar20.w;
				fVar9 = UVar20.z;
				fVar7 = UVar20.y;
				fVar5 = UVar20.x;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_02,null);
				if (bVar1) {
					if (__this_02 == null) goto LAB_02aa5084;
					UVar22 = UnityEngine_Transform.get_position(__this_02);
					UVar23 = UnityEngine_Transform.get_position(pUVar4);
					point.x = UVar22.x - UVar23.x;
					point.y = UVar22.y - UVar23.y;
					point.z = UVar22.z - UVar23.z;
					UVar22 = UnityEngine_Quaternion.op_Multiply(UVar20,point);
					l.x = UVar22.x;
					l.y = UVar22.y;
					l.z = UVar22.z;
					UVar21 = UnityEngine_Transform.get_rotation(__this_02);
					fVar16 = UVar21.w;
					fVar19 = UVar21.z;
					fVar18 = UVar21.y;
					fVar6 = UVar21.x;
					ql.x = (fVar7 * fVar19 + fVar15 * fVar6 + fVar5 * fVar16) - fVar9 * fVar18;
					ql.y = (fVar9 * fVar6 + fVar15 * fVar18 + fVar7 * fVar16) - fVar5 * fVar19;
					ql.z = (fVar5 * fVar18 + fVar15 * fVar19 + fVar9 * fVar16) - fVar7 * fVar6;
					ql.w = ((fVar15 * fVar16 - fVar5 * fVar6) - fVar7 * fVar18) - fVar9 * fVar19;
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(__this_01,null);
				if (!bVar1) {
					return true;
				}
				if (__this_01 != null) {
					UVar22 = UnityEngine_Transform.get_position(__this_01);
					UVar23 = UnityEngine_Transform.get_position(pUVar4);
					point_00.x = UVar22.x - UVar23.x;
					point_00.y = UVar22.y - UVar23.y;
					point_00.z = UVar22.z - UVar23.z;
					UVar22 = UnityEngine_Quaternion.op_Multiply(UVar20,point_00);
					r.x = UVar22.x;
					r.y = UVar22.y;
					r.z = UVar22.z;
					UVar20 = UnityEngine_Transform.get_rotation(__this_01);
					fVar17 = UVar20.w;
					fVar12 = UVar20.z;
					fVar8 = UVar20.y;
					fVar16 = UVar20.x;
					fVar18 = (fVar7 * fVar12 + fVar15 * fVar16 + fVar5 * fVar17) - fVar9 * fVar8;
					fVar19 = (fVar9 * fVar16 + fVar15 * fVar8 + fVar7 * fVar17) - fVar5 * fVar12;
					fVar6 = (fVar5 * fVar8 + fVar15 * fVar12 + fVar9 * fVar17) - fVar7 * fVar16;
					fVar5 = ((fVar15 * fVar17 - fVar5 * fVar16) - fVar7 * fVar8) - fVar9 * fVar12;
		LAB_02aa5044:
					qr.x = fVar18;
					qr.y = fVar19;
					qr.z = fVar6;
					qr.w = fVar5;
					return true;
				}
			}
		}
		LAB_02aa5084:
		ThrowNullReferenceException();
	}

	public static string Report()
	{
		bool bVar1;
		System_Object_array *args;
		Il2CppObject *pIVar2;
		long lVar3;
		MethodInfo *pMVar4;
		undefined8 uVar5;
		System_String_o *pSVar6;
		Wardraft_Player_AfkMonitor_o *pWVar7;
		System_String_o *pSVar8;
		int iStack_58;
		int iStack_54;
		undefined1 auStack_50 [4];
		float fStack_4c;
		float fStack_48;
		float fStack_44;
		undefined1 auStack_38 [4];
		undefined1 auStack_34 [4];

		args = func_0x02600adc(object___TypeInfo,0xb);
		if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Player_AfkMonitor_TypeInfo);
		}
		auStack_34[0] = Wardraft_Player_AfkMonitor.Enabled;
		pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_34);
		if (args == null) {
		LAB_02aa5b70:
			ThrowNullReferenceException();
		}
		if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) {
		LAB_02aa5b64:
			uVar5 = func_0x02600cac();
			FUN_02600b5c(uVar5,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar2;
			pMVar4 = func_0x026009b8(args.m_Items,pIVar2);
			auStack_38[0] = Wardraft_Player_AfkMonitor.get_Active(pMVar4);
			pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_38);
			if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
			if (1 < (uint)args.Length) {
				args[1] = pIVar2;
				func_0x026009b8(args.m_Items + 1,pIVar2);
				if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Player_AfkMonitor._LastMoveReason_k__BackingField;
				if ((pSVar6 != null) && (lVar3 = func_0x02600b70(pSVar6,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
				if (2 < (uint)args.Length) {
					args[2] = pSVar6;
					pMVar4 = func_0x026009b8(args.m_Items + 2,pSVar6);
					fStack_44 = Wardraft_Player_AfkMonitor.get_IdleSeconds(pMVar4);
					pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_44);
					if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
					if (3 < (uint)args.Length) {
						args[3] = pIVar2;
						func_0x026009b8(args.m_Items + 3,pIVar2);
						fStack_48 = Wardraft_Player_AfkMonitor.MatchSeconds;
						pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_48);
						if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
						if (4 < (uint)args.Length) {
							args[4] = pIVar2;
							func_0x026009b8(args.m_Items + 4,pIVar2);
							fStack_4c = Wardraft_Player_AfkMonitor.PlaneSeconds;
							pIVar2 = func_0x02600b74(float_TypeInfo,&fStack_4c);
							if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
							if (5 < (uint)args.Length) {
								args[5] = pIVar2;
								pMVar4 = func_0x026009b8(args.m_Items + 5,pIVar2);
								auStack_50[0] = Wardraft_Player_AfkMonitor.get_HoldRespawn(pMVar4);
								pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_50);
								if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
								if (6 < (uint)args.Length) {
									args[6] = pIVar2;
									func_0x026009b8(args.m_Items + 6,pIVar2);
									if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iStack_54 = Wardraft_Player_AfkMonitor. _SentBack_k__BackingField;
									pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_54);
									if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
									if (7 < (uint)args.Length) {
										args[7] = pIVar2;
										func_0x026009b8(args.m_Items + 7,pIVar2);
										if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iStack_58 = Wardraft_Player_AfkMonitor. _WentOffline_k__BackingField;
										pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_58);
										if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
										if (8 < (uint)args.Length) {
											args[8] = pIVar2;
											func_0x026009b8(args.m_Items + 8,pIVar2);
											if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar7 = Wardraft_Player_AfkMonitor. _Instance_k__BackingField;
											if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Object_TypeInfo);
											}
											bVar1 = UnityEngine_Object.op_Inequality(pWVar7,null);
											pSVar6 = "afk enabled={0} active={1} why='{2}' idle={3:F1}s match={4:F0}s plane={5:F0}s holdRespawn={6} sentBack={7} offline={8} offlineNow={9} last='{10}'";
											if (bVar1) {
												if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pWVar7 = Wardraft_Player_AfkMonitor. _Instance_k__BackingField;
												if (pWVar7 == null) goto LAB_02aa5b70;
												bVar1 = pWVar7.offline != false;
											}
											else {
												bVar1 = false;
											}
											fStack_44 = (float)CONCAT31(fStack_44._1_3_,bVar1);
											pIVar2 = func_0x02600b74(bool_TypeInfo,&fStack_44);
											if ((pIVar2 != null) && (lVar3 = func_0x02600b70(pIVar2,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
											if (9 < (uint)args.Length) {
												args[9] = pIVar2;
												func_0x026009b8(args.m_Items + 9,pIVar2);
												if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												if ((Wardraft_Player_AfkMonitor_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
												}
												pSVar8 = Wardraft_Player_AfkMonitor. _LastAction_k__BackingField;
												if ((pSVar8 != null) && (lVar3 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar3 == 0)) goto LAB_02aa5b64;
												if (10 < (uint)args.Length) {
													args[10] = pSVar8;
													func_0x026009b8(args.m_Items + 10,pSVar8);
													pSVar6 = System_String.Format(pSVar6,args);
													return pSVar6;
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

	public void .ctor()
	{
		System_Diagnostics_Stopwatch_o *pSVar1;
		UnityEngine_Vector2_array *pUVar2;
		MethodInfo *extraout_x1;

		if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(System_Diagnostics_Stopwatch_TypeInfo,method);
		}
		pSVar1 = System_Diagnostics_Stopwatch.StartNew();
		this.clock = pSVar1;
		func_0x026009b8();
		this.planeSince = -1.0;
		this.resumedAt = -100.0;
		pUVar2 = func_0x02600adc(UnityEngine_Vector2___TypeInfo,4);
		this.lastInput = pUVar2;
		func_0x026009b8();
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
		Wardraft_Player_AfkMonitor_StaticFields *pWVar4;
		System_String_o **ppSVar5;

		pWVar4 = Wardraft_Player_AfkMonitor_TypeInfo.static_fields;
		pWVar4.Enabled = true;
		pWVar4.MatchSeconds = 120.0;
		pWVar4.PlaneSeconds = 600.0;
		pWVar4.RespawnIdleSeconds = 20.0;
		ppSVar5 = &pWVar4._LastAction_k__BackingField;
		*ppSVar5 = "";
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}
}

