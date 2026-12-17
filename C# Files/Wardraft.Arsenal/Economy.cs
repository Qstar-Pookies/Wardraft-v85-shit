// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class Economy.<>c // TypeDefIndex: 1956
{
	// Fields
	public static readonly Economy.<>c <>9; // 0x0
	public static Action<EconomyAnswer> <>9__55_0; // 0x8
	public static Action<EconomyAnswer> <>9__64_0; // 0x10

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_Economy___c_o *this;
		Wardraft_Arsenal_Economy___c_StaticFields *pWVar4;

		this = func_0x02600c80(Wardraft_Arsenal_Economy_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Arsenal_Economy_<>c.__9 = this;
		pWVar4 = Wardraft_Arsenal_Economy_<>c_TypeInfo.static_fields;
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

	internal void <RefreshNow>b__55_0(EconomyAnswer r)
	{
		MethodInfo *method_00;
		Wardraft_Arsenal_Economy_c *pWVar1;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
		}
		pWVar1 = Wardraft_Arsenal_Economy_TypeInfo;
		Wardraft_Arsenal_Economy.refreshing = false;
		if ((r.ok & 1U) == 0) {
			r.code = "Refreshing";
			func_0x026009b8();
			pWVar1 = Wardraft_Arsenal_Economy_TypeInfo;
		}
		func_0x05699ae0(auStack_80,r,0x60);
		if ((pWVar1._2).cctor_finished == 0) {
			func_0x02600b6c(pWVar1);
		}
		func_0x05699ae0(&WStack_e0,auStack_80,0x60);
		Wardraft_Arsenal_Economy.Apply(&WStack_e0,method_00);
		return;
	}

	internal void <Apply>b__64_0(EconomyAnswer r)
	{
		MethodInfo *method_00;
		Wardraft_Arsenal_EconomyAnswer_o WStack_e0;
		undefined1 auStack_80 [96];

		if ((r.ok & 1U) == 0) {
			r.code = "Refreshing";
			func_0x026009b8();
		}
		func_0x05699ae0(auStack_80,r,0x60);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		func_0x05699ae0(&WStack_e0,auStack_80,0x60);
		Wardraft_Arsenal_Economy.Apply(&WStack_e0,method_00);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Economy.<>c__DisplayClass52_0 // TypeDefIndex: 1957
{
	// Fields
	public string why; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Poll>b__0(GrantPollAnswer p)
	{
		Wardraft_Arsenal_GrantPollAnswer_o WStack_50;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy.polling = false;
		WStack_50.rev = p.rev;
		WStack_50.pending = p.pending;
		WStack_50.code = p.code;
		WStack_50.reached = p.reached;
		WStack_50.ok = p.ok;
		WStack_50.missing = p.missing;
		WStack_50._3_5_ = *(undefined5 *)&p.field_0x3;
		Wardraft_Arsenal_Economy.OnPoll(&WStack_50,this.why,method);
		return;
	}
}

// Namespace: Wardraft.Arsenal
public static class Economy // TypeDefIndex: 1958
{
	// Fields
	[CompilerGenerated]
	private static IEconomyServer <Server>k__BackingField; // 0x0
	[CompilerGenerated]
	private static int <Applied>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <LastCode>k__BackingField; // 0x10
	[CompilerGenerated]
	private static Action<EconomyAnswer> Answered; // 0x18
	private const string KServerBacked = "wd_econ_server";
	public const float PollSeconds = 25;
	public const float FallbackPollSeconds = 240;
	public const float MaxPollSeconds = 600;
	public const int StuckGiveUp = 3;
	public static bool PollEnabled; // 0x20
	[CompilerGenerated]
	private static bool <PollUnsupported>k__BackingField; // 0x21
	[CompilerGenerated]
	private static int <Polls>k__BackingField; // 0x24
	[CompilerGenerated]
	private static int <PollRefreshes>k__BackingField; // 0x28
	private static bool polling; // 0x2C
	private static bool refreshing; // 0x2D
	private static bool stuckReported; // 0x2E
	private static float lastPoll; // 0x30
	private static int stuckTries; // 0x34
	private static string lastReadSig; // 0x38
	private static readonly Dictionary<string, float> repairAt; // 0x40
	private static float lastSoon; // 0x48
	[CompilerGenerated]
	private static int <AppliedRev>k__BackingField; // 0x4C
	[CompilerGenerated]
	private static string[] <LastArrivedItems>k__BackingField; // 0x50
	[CompilerGenerated]
	private static string[] <LastArrivedSkus>k__BackingField; // 0x58

	// Properties
	public static IEconomyServer Server { get; set; }
	public static bool Active { get; }
	public static int Applied { get; set; }
	public static string LastCode { get; set; }
	public static bool ServerBacked { get; }
	public static float PollInterval { get; }
	public static bool PollUnsupported { get; set; }
	public static int Polls { get; set; }
	public static int PollRefreshes { get; set; }
	public static int StuckTries { get; }
	public static bool StuckGaveUp { get; }
	public static int AppliedRev { get; set; }
	public static string[] LastArrivedItems { get; set; }
	public static string[] LastArrivedSkus { get; set; }

	// Methods

	[CompilerGenerated]
	public static IEconomyServer get_Server()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._Server_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Server(IEconomyServer value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_Economy_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._Server_k__BackingField = value;
		pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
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
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._Server_k__BackingField != 0x0;
	}

	[CompilerGenerated]
	public static int get_Applied()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._Applied_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Applied(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._Applied_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastCode()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._LastCode_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastCode(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Arsenal_Economy._LastCode_k__BackingField;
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
	public static void add_Answered(Action<EconomyAnswer> value)
	{
		System_Action_EconomyAnswer__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_EconomyAnswer__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_EconomyAnswer__o *a;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		a = Wardraft_Arsenal_Economy.Answered;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<EconomyAnswer>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<EconomyAnswer>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Arsenal_Economy.Answered,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Answered(Action<EconomyAnswer> value)
	{
		System_Action_EconomyAnswer__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_EconomyAnswer__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_EconomyAnswer__o *source;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		source = Wardraft_Arsenal_Economy.Answered;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<EconomyAnswer>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<EconomyAnswer>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Arsenal_Economy.Answered,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static bool get_ServerBacked()
	{
		int iVar1;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_econ_server",0);
		return iVar1 == 1;
	}

	public static void Use(IEconomyServer server, EconomyAnswer first)
	{
		MethodInfo *method_00;
		Wardraft_Arsenal_EconomyAnswer_o WStack_90;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy._Server_k__BackingField = server;
		func_0x026009b8(Wardraft_Arsenal_Economy_TypeInfo.static_fields,server);
		UnityEngine_PlayerPrefs.SetInt("wd_econ_server",1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log("[Economy] SERVER economy ON (DRAFTS / items / grants decided by the server).");
		func_0x05699ae0(&WStack_90,first,0x60);
		Wardraft_Arsenal_Economy.Apply(&WStack_90,method_00);
		return;
	}

	public static void Stop()
	{
		Wardraft_Arsenal_Economy_StaticFields *pWVar1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField != null) {
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log("[Economy] server economy OFF (local behaviour).");
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy._Server_k__BackingField = 0x0;
		func_0x026009b8(Wardraft_Arsenal_Economy_TypeInfo.static_fields,0);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		pWVar1._AppliedRev_k__BackingField = -1;
		pWVar1.polling = false;
		pWVar1.refreshing = false;
		return;
	}

	public static float get_PollInterval()
	{
		uint uVar1;
		Wardraft_Arsenal_Economy_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		if (pWVar2._PollUnsupported_k__BackingField == false) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			uVar1 = pWVar2.stuckTries;
			if (4 < (int)uVar1) {
				uVar1 = 5;
			}
			fVar3 = (float)(1 << (ulong)(uVar1 & 0x1f)) * 25.0;
			if (600.0 < fVar3) {
				fVar3 = 600.0;
			}
		}
		else {
			fVar3 = 240.0;
		}
		return fVar3;
	}

	[CompilerGenerated]
	public static bool get_PollUnsupported()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._PollUnsupported_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PollUnsupported(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._PollUnsupported_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Polls()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._Polls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Polls(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._Polls_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_PollRefreshes()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._PollRefreshes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_PollRefreshes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._PollRefreshes_k__BackingField = value;
		return;
	}

	public static int get_StuckTries()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy.stuckTries;
	}

	public static bool get_StuckGaveUp()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy.stuckReported;
	}

	public static void TestResetPoll()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Arsenal_Economy_c *pWVar4;
		System_String_o **ppSVar5;
		Wardraft_Arsenal_Economy_StaticFields *pWVar6;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
		pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		pWVar6.lastPoll = -999.0;
		pWVar6.lastSoon = -999.0;
		pWVar6.polling = false;
		pWVar6.refreshing = false;
		if ((pWVar4._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
		}
		pWVar6 = pWVar4.static_fields;
		ppSVar5 = &pWVar6.lastReadSig;
		*ppSVar5 = 0x0;
		pWVar6._PollUnsupported_k__BackingField = false;
		pWVar6.stuckTries = 0;
		pWVar6.stuckReported = false;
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

	public static void Poll(string why)
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		Il2CppObject *this;
		Wardraft_Arsenal_Economy_c *pWVar4;
		long *plVar5;
		System_Action_GrantPollAnswer__o *__this_00;
		undefined8 *puVar6;
		System_Action_EconomyAnswer__o **ppSVar7;
		VirtualInvokeData *pVVar8;
		MethodInfo *extraout_x1;
		Wardraft_Arsenal_Economy_StaticFields *pWVar9;
		long lVar10;
		Wardraft_Arsenal_IEconomyServer_c *pWVar11;
		ulong uVar12;
		int *piVar13;
		Il2CppClass *a;
		Wardraft_Arsenal_IEconomyServer_o *pWVar14;
		System_Action_EconomyAnswer__o *__this_01;
		Il2CppObject *pIVar15;
		Wardraft_Arsenal_Economy___c_o *object;
		float fVar16;

		this =  func_0x02600c80(Wardraft_Arsenal_Economy_<>c__DisplayClass52_0_TypeInfo,method);
		System_Object.ctor(this);
		pIVar15 = this + 1;
		pIVar15.klass = why;
		func_0x026009b8(pIVar15,why);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		if (pWVar9._Server_k__BackingField != null) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			if (pWVar9.polling == false) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				if (pWVar9.refreshing == false) {
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
					}
					if (pWVar9.PollEnabled != false) {
						fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
						if (5.0 <= fVar16 - pWVar9.lastPoll) {
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
							}
							pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							pWVar9.lastPoll = fVar16;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							iVar1 = pWVar4.static_fields._Polls_k__BackingField;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							pWVar4.static_fields._Polls_k__BackingField = iVar1 + 1;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
							}
							plVar5 = (long *)func_0x02600b70(pWVar4.static_fields._Server_k__BackingField, Wardraft_Arsenal_IGrantPoll_TypeInfo);
							if (plVar5 != (long *)0x0) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
								}
								pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
								if (pWVar9._PollUnsupported_k__BackingField == false) {
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
										pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
									}
									pWVar9.polling = true;
									__this_00 =  func_0x02600c80(System_Action<GrantPollAnswer>_TypeInfo);
									System_Action<GrantPollAnswer>.ctor(__this_00,this, (longlong) Method_Wardraft_Arsenal_Economy_<>c__DisplayClass52_0_<Poll>b__0__, 0x0);
									lVar10 = *plVar5;
									uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
									if (uVar12 != 0) {
										piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
										do {
											if (*(Wardraft_Arsenal_IGrantPoll_c **)(piVar13 + -2) == Wardraft_Arsenal_IGrantPoll_TypeInfo) {
												puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
												goto LAB_02c8f8d4;
											}
											uVar12 = uVar12 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar12 != 0);
									}
									puVar6 = (undefined8 *) func_0x025e35b8(plVar5,Wardraft_Arsenal_IGrantPoll_TypeInfo,0);
		LAB_02c8f8d4:
									(*(code *)*puVar6)(plVar5,__this_00,puVar6[1]);
									return;
								}
							}
							a = pIVar15.klass;
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
							}
							bVar3 = System_String.op_Equality(a,"resume");
							if (bVar3) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_Arsenal_Economy._Server_k__BackingField != null) {
									fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (20.0 <= fVar16 - Wardraft_Arsenal_Economy.lastSoon) {
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										goto Wardraft_Arsenal_Economy__RefreshNow;
									}
								}
								return;
							}
							fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (fVar16 - Wardraft_Arsenal_Economy.lastSoon < 240.0) {
								return;
							}
							System_String.Concat(a," (full read: no poll on the server)");
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
		Wardraft_Arsenal_Economy__RefreshNow:
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
							if (pWVar9._Server_k__BackingField != null) {
								if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
								}
								if (pWVar9.refreshing == false) {
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pWVar9 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
									}
									pWVar9.refreshing = true;
									fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
									pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
									Wardraft_Arsenal_Economy.lastSoon = fVar16;
									if ((pWVar4._2).cctor_finished == 0) {
										func_0x02600b6c(pWVar4);
										pWVar4 = Wardraft_Arsenal_Economy_TypeInfo;
									}
									pWVar14 = pWVar4.static_fields._Server_k__BackingField;
									if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_01 = Wardraft_Arsenal_Economy_<>c.__9__55_0;
									if (__this_01 == null) {
										if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										object = Wardraft_Arsenal_Economy_<>c.__9;
										__this_01 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
										System_Action<EconomyAnswer>.ctor(__this_01,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<RefreshNow>b__55_0__, 0x0);
										ppSVar7 = &Wardraft_Arsenal_Economy_<>c.__9__55_0;
										*ppSVar7 = __this_01;
										func_0x026009b8(ppSVar7,__this_01);
									}
									pWVar11 = pWVar14.klass;
									uVar2._0_1_ = (pWVar11._2).rank;
									uVar2._1_1_ = (pWVar11._2).minimumAlignment;
									uVar12 = (ulong)uVar2;
									if (uVar12 != 0) {
										piVar13 = &((pWVar11._1).interfaceOffsets).offset;
										do {
											if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
												pVVar8 = pWVar11.vtable + (*piVar13 + 3);
												goto LAB_02c8fd30;
											}
											uVar12 = uVar12 - 1;
											piVar13 = piVar13 + 4;
										} while (uVar12 != 0);
									}
									pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8fd30:
									(*pVVar8.methodPtr)(pWVar14,__this_01,pVVar8.method);
									return;
								}
							}
							return;
						}
					}
				}
			}
		}
		return;
	}

	private static void FallbackRead(string why)
	{
		ushort uVar1;
		bool bVar2;
		System_Action_EconomyAnswer__o **ppSVar3;
		VirtualInvokeData *pVVar4;
		Wardraft_Arsenal_Economy_StaticFields *pWVar5;
		Wardraft_Arsenal_Economy_c *pWVar6;
		Wardraft_Arsenal_IEconomyServer_c *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Arsenal_IEconomyServer_o *pWVar10;
		System_Action_EconomyAnswer__o *this;
		Wardraft_Arsenal_Economy___c_o *object;
		float fVar11;

		bVar2 = System_String.op_Equality(why,"resume");
		if (!bVar2) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (fVar11 - Wardraft_Arsenal_Economy.lastSoon < 240.0) {
				return;
			}
			System_String.Concat(why," (full read: no poll on the server)");
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		Wardraft_Arsenal_Economy__RefreshNow:
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			if (pWVar5._Server_k__BackingField != null) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar5 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				if (pWVar5.refreshing == false) {
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar5 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
					}
					pWVar5.refreshing = true;
					fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
					pWVar6 = Wardraft_Arsenal_Economy_TypeInfo;
					Wardraft_Arsenal_Economy.lastSoon = fVar11;
					if ((pWVar6._2).cctor_finished == 0) {
						func_0x02600b6c(pWVar6);
						pWVar6 = Wardraft_Arsenal_Economy_TypeInfo;
					}
					pWVar10 = pWVar6.static_fields._Server_k__BackingField;
					if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					this = Wardraft_Arsenal_Economy_<>c.__9__55_0;
					if (this == null) {
						if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						object = Wardraft_Arsenal_Economy_<>c.__9;
						this =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
						System_Action<EconomyAnswer>.ctor(this,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<RefreshNow>b__55_0__, 0x0);
						ppSVar3 = &Wardraft_Arsenal_Economy_<>c.__9__55_0;
						*ppSVar3 = this;
						func_0x026009b8(ppSVar3,this);
					}
					pWVar7 = pWVar10.klass;
					uVar1._0_1_ = (pWVar7._2).rank;
					uVar1._1_1_ = (pWVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar1;
					if (uVar8 != 0) {
						piVar9 = &((pWVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
								pVVar4 = pWVar7.vtable + (*piVar9 + 3);
								goto LAB_02c8fd30;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pWVar10,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8fd30:
					(*pVVar4.methodPtr)(pWVar10,this,pVVar4.method);
					return;
				}
			}
			return;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField != null) {
			fVar11 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (20.0 <= fVar11 - Wardraft_Arsenal_Economy.lastSoon) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				goto Wardraft_Arsenal_Economy__RefreshNow;
			}
		}
		return;
	}

	private static void OnPoll(GrantPollAnswer p, string why)
	{
		bool bVar1;
		int this;
		System_String_o *str2;
		System_String_o **ppSVar2;
		System_String_array *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		undefined8 extraout_x1;
		int iVar5;
		Wardraft_Arsenal_Economy_StaticFields *pWVar6;
		Wardraft_Arsenal_Economy_c *pWVar7;
		float in_s0;
		undefined1 auVar8 [16];
		undefined8 uStack_48;
		int __this_00;

		uStack_48 = 0;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			in_s0 = (float)func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			in_s0 = (float)func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField == null) {
			return;
		}
		if ((p.missing & 1U) != 0) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				in_s0 = (float)func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				in_s0 = (float)func_0x02600b6c();
			}
			Wardraft_Arsenal_Economy._PollUnsupported_k__BackingField = true;
			uStack_48 = CONCAT44(0x43700000,(undefined4)uStack_48);
			pSVar4 = System_Single.ToString(in_s0,((long)&uStack_48 + 4));
			pSVar4 = System_String.Concat("[Economy] the live CloudScript has no wdGrantPoll (upload the new Tools/playfab/cloudscript.js): inventory reads only on resume / store open / every ",pSVar4," s");
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar4);
			Wardraft_Arsenal_Economy.FallbackRead(why,method_00);
			return;
		}
		if ((p.reached & 1U) == 0) {
			return;
		}
		if ((p.ok & 1U) == 0) {
			return;
		}
		iVar5 = p.rev;
		this = (int)&p.pending;
		__this_00 = (int)&p.rev;
		if (iVar5 < 1) {
		LAB_02c90020:
			if (p.pending < 1) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				pWVar6.lastReadSig = 0x0;
				pWVar6.stuckTries = 0;
				pWVar6.stuckReported = false;
				func_0x026009b8(&pWVar6.lastReadSig,0);
				return;
			}
			pSVar4 = System_Int32.ToString(this);
			str2 = System_Int32.ToString(__this_00);
			pSVar4 = System_String.Concat(pSVar4,"@",str2);
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
			}
			bVar1 = System_String.op_Equality(pSVar4,Wardraft_Arsenal_Economy.lastReadSig);
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
			}
			pWVar7 = Wardraft_Arsenal_Economy_TypeInfo;
			pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			if (bVar1) {
				iVar5 = pWVar6.stuckTries + 1;
				pWVar6.stuckTries = iVar5;
				if ((pWVar7._2).cctor_finished == 0) goto LAB_02c90110;
				if (iVar5 < 3) goto LAB_02c90144;
		LAB_02c90474:
				if (pWVar6.stuckReported != false) {
					return;
				}
				if ((pWVar7._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar7);
					pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				pWVar6.stuckReported = true;
				pSVar3 = func_0x02600adc(string___TypeInfo,5);
				if (pSVar3 == null) goto LAB_02c905c0;
				if ((int)pSVar3.Length != 0) {
					pSVar3[0] = "[Economy] GRANT_POLL gave up: the server keeps reporting ";
					func_0x026009b8(pSVar3.m_Items);
					pSVar4 = System_Int32.ToString(this);
					if (1 < (uint)pSVar3.Length) {
						pSVar3[1] = pSVar4;
						func_0x026009b8(pSVar3.m_Items + 1,pSVar4);
						if (2 < (uint)pSVar3.Length) {
							pSVar3[2] = " waiting grant(s) that a read does not clear (rev ";
							func_0x026009b8(pSVar3.m_Items + 2);
							pSVar4 = System_Int32.ToString(__this_00);
							if (3 < (uint)pSVar3.Length) {
								pSVar3[3] = pSVar4;
								func_0x026009b8(pSVar3.m_Items + 3,pSVar4);
								if (4 < (uint)pSVar3.Length) {
									pSVar3[4] = "); no more reads for this state";
									func_0x026009b8();
									pSVar4 = System_String.Concat(pSVar3);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(pSVar4);
									return;
								}
							}
						}
					}
				}
				goto LAB_02c905bc;
			}
			pWVar6.stuckTries = 0;
			if ((pWVar7._2).cctor_finished == 0) {
		LAB_02c90110:
				func_0x02600b6c(pWVar7);
				pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				iVar5 = pWVar6.stuckTries;
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
					pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				pWVar7 = Wardraft_Arsenal_Economy_TypeInfo;
				if (2 < iVar5) goto LAB_02c90474;
			}
		LAB_02c90144:
			ppSVar2 = &pWVar6.lastReadSig;
			*ppSVar2 = pSVar4;
		}
		else {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			if (iVar5 <= pWVar6._AppliedRev_k__BackingField) goto LAB_02c90020;
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			ppSVar2 = &pWVar6.lastReadSig;
			*ppSVar2 = 0x0;
			pSVar4 = 0x0;
			pWVar6.stuckTries = 0;
			pWVar6.stuckReported = false;
		}
		func_0x026009b8(ppSVar2,pSVar4);
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar5 = Wardraft_Arsenal_Economy._PollRefreshes_k__BackingField;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Arsenal_Economy._PollRefreshes_k__BackingField = iVar5 + 1;
		pSVar3 = func_0x02600adc(string___TypeInfo,10);
		if (pSVar3 == null) {
		LAB_02c905c0:
			ThrowNullReferenceException();
		}
		if ((int)pSVar3.Length != 0) {
			pSVar3[0] = "[Economy] GRANT_POLL ";
			func_0x026009b8(pSVar3.m_Items);
			if (1 < (uint)pSVar3.Length) {
				pSVar3[1] = why;
				func_0x026009b8(pSVar3.m_Items + 1,why);
				if (2 < (uint)pSVar3.Length) {
					pSVar3[2] = ": ";
					func_0x026009b8(pSVar3.m_Items + 2);
					pSVar4 = System_Int32.ToString(this);
					if (3 < (uint)pSVar3.Length) {
						pSVar3[3] = pSVar4;
						func_0x026009b8(pSVar3.m_Items + 3,pSVar4);
						if (4 < (uint)pSVar3.Length) {
							pSVar3[4] = " waiting, rev ";
							func_0x026009b8(pSVar3.m_Items + 4);
							pSVar4 = System_Int32.ToString(__this_00);
							if (5 < (uint)pSVar3.Length) {
								pSVar3[5] = pSVar4;
								func_0x026009b8(pSVar3.m_Items + 5,pSVar4);
								if (6 < (uint)pSVar3.Length) {
									pSVar3[6] = " (have ";
									func_0x026009b8();
									if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									uStack_48 = CONCAT44(uStack_48._4_4_, Wardraft_Arsenal_Economy. _AppliedRev_k__BackingField);
									pSVar4 = System_Int32.ToString((int)&uStack_48);
									if (7 < (uint)pSVar3.Length) {
										pSVar3[7] = pSVar4;
										func_0x026009b8(pSVar3.m_Items + 7,pSVar4);
										if (8 < (uint)pSVar3.Length) {
											pSVar3[8] = ") -> reading the inventory";
											func_0x026009b8();
											iVar5 = Wardraft_Arsenal_Economy.stuckTries;
											pSVar4 = "";
											if (0 < iVar5) {
												if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c();
													iVar5 = Wardraft_Arsenal_Economy.stuckTries;
												}
												uStack_48 = CONCAT44(uStack_48._4_4_,iVar5 + 1);
												pSVar4 = System_Int32.ToString((int)&uStack_48);
												pSVar4 = System_String.Concat(" (try ",pSVar4,")");
											}
											if (9 < (uint)pSVar3.Length) {
												pSVar3[9] = pSVar4;
												func_0x026009b8();
												pSVar4 = System_String.Concat(pSVar3);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.Log(pSVar4);
												auVar8._8_8_ = extraout_x1;
												auVar8._0_8_ = Wardraft_Arsenal_Economy_TypeInfo;
												if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
													auVar8 = func_0x02600b6c();
												}
												Wardraft_Arsenal_Economy.RefreshNow(auVar8._0_8_,auVar8._8_8_);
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
		}
		LAB_02c905bc:
		ThrowIndexOutOfRangeException();
	}

	public static void RefreshNow(string why)
	{
		ushort uVar1;
		System_Action_EconomyAnswer__o **ppSVar2;
		VirtualInvokeData *pVVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Arsenal_Economy_StaticFields *pWVar4;
		Wardraft_Arsenal_Economy_c *pWVar5;
		Wardraft_Arsenal_IEconomyServer_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Arsenal_IEconomyServer_o *pWVar9;
		System_Action_EconomyAnswer__o *this;
		Wardraft_Arsenal_Economy___c_o *object;
		float fVar10;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
		if (pWVar4._Server_k__BackingField != null) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
				pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
			}
			if (pWVar4.refreshing == false) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				}
				pWVar4.refreshing = true;
				fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
				pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
				Wardraft_Arsenal_Economy.lastSoon = fVar10;
				if ((pWVar5._2).cctor_finished == 0) {
					func_0x02600b6c(pWVar5);
					pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
				}
				pWVar9 = pWVar5.static_fields._Server_k__BackingField;
				if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this = Wardraft_Arsenal_Economy_<>c.__9__55_0;
				if (this == null) {
					if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Arsenal_Economy_<>c.__9;
					this =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
					System_Action<EconomyAnswer>.ctor(this,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<RefreshNow>b__55_0__, 0x0);
					ppSVar2 = &Wardraft_Arsenal_Economy_<>c.__9__55_0;
					*ppSVar2 = this;
					func_0x026009b8(ppSVar2,this);
				}
				pWVar6 = pWVar9.klass;
				uVar1._0_1_ = (pWVar6._2).rank;
				uVar1._1_1_ = (pWVar6._2).minimumAlignment;
				uVar7 = (ulong)uVar1;
				if (uVar7 != 0) {
					piVar8 = &((pWVar6._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
							pVVar3 = pWVar6.vtable + (*piVar8 + 3);
							goto LAB_02c8fd30;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8fd30:
				(*pVVar3.methodPtr)(pWVar9,this,pVVar3.method);
				return;
			}
		}
		return;
	}

	public static void RepairOwnedBundles()
	{
		uint uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		Wardraft_Arsenal_BundleGrants_c *method_00;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Arsenal_BundleDefinition_o *b;
		Wardraft_Arsenal_IEntitlements_o *pWVar9;
		System_Collections_Generic_Dictionary_string__float__o *pSVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar11;
		System_Collections_Generic_IEnumerable_BundleDefinition__c *pSVar12;
		long lVar13;
		Wardraft_Arsenal_IEntitlements_c *pWVar14;
		ulong uVar15;
		ulong uVar16;
		int *piVar17;
		System_String_o *pSVar18;
		System_String_array *pSVar19;
		float fVar20;
		float fStack_74;

		fStack_74 = 0.0;
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField == null) {
			return;
		}
		fVar20 = UnityEngine_Time.get_realtimeSinceStartup();
		method_00 = Wardraft_Arsenal_BundleGrants_TypeInfo;
		if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar5 = Wardraft_Arsenal_BundleGrants.All(method_00);
		pSVar12 = pSVar5.klass;
		uVar2._0_1_ = (pSVar12._2).rank;
		uVar2._1_1_ = (pSVar12._2).minimumAlignment;
		uVar16 = (ulong)uVar2;
		if (uVar16 != 0) {
			piVar17 = &((pSVar12._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo) {
					pVVar6 = pSVar12.vtable + *piVar17;
					goto LAB_02c90780;
				}
				uVar16 = uVar16 - 1;
				piVar17 = piVar17 + 4;
			} while (uVar16 != 0);
		}
		pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar5,System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo, 0);
		LAB_02c90780:
		plVar7 = (long *)(*pVVar6.methodPtr)(pSVar5,pVVar6.method);
		do {
			lVar13 = *plVar7;
			uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_02c9080c;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c9080c:
			uVar16 = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((uVar16 & 1) == 0) {
				if (plVar7 == (long *)0x0) {
					return;
				}
				lVar13 = *plVar7;
				uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
				if (uVar16 == 0) goto LAB_02c90ae0;
				piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				break;
			}
			lVar13 = *plVar7;
			uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar16 != 0) {
				piVar17 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_BundleDefinition__c **)(piVar17 + -2) == System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)*piVar17 * 0x10 + 0x138);
						goto LAB_02c90868;
					}
					uVar16 = uVar16 - 1;
					piVar17 = piVar17 + 4;
				} while (uVar16 != 0);
			}
			puVar8 = (undefined8 *) func_0x025e35b8(plVar7, System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo,0);
		LAB_02c90868:
			b = (*(code *)*puVar8)(plVar7,puVar8[1]);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(b,null);
			if (!bVar4) {
				if ((((b.comingSoon == false) && (bVar4 = System_String.IsNullOrEmpty(b.sku), !bVar4)) && (b.grantItems != null)) && (b.grantItems.Length != 0)) {
					pWVar9 = Wardraft_Arsenal_Entitlements.get_Current();
					pWVar14 = pWVar9.klass;
					pSVar18 = b.sku;
					uVar3._0_1_ = (pWVar14._2).rank;
					uVar3._1_1_ = (pWVar14._2).minimumAlignment;
					uVar16 = (ulong)uVar3;
					if (uVar16 != 0) {
						piVar17 = &((pWVar14._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)).interfaceType == Wardraft_Arsenal_IEntitlements_TypeInfo) {
								pVVar6 = pWVar14.vtable + *piVar17;
								goto LAB_02c9092c;
							}
							uVar16 = uVar16 - 1;
							piVar17 = piVar17 + 4;
						} while (uVar16 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Arsenal_IEntitlements_TypeInfo,0);
		LAB_02c9092c:
					uVar16 = (*pVVar6.methodPtr)(pWVar9,pSVar18,pVVar6.method);
					if ((uVar16 & 1) != 0) {
						pSVar19 = b.grantItems;
						if (0 < (int)pSVar19.Length) {
							uVar16 = 0;
							uVar15 = pSVar19.Length & 0xffffffff;
							do {
								pSVar18 = pSVar19[uVar16];
								bVar4 = System_String.IsNullOrEmpty(pSVar18);
								if (!bVar4) {
									pMVar11 = extraout_x1;
									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pMVar11 = extraout_x1_00;
									}
									bVar4 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar18,pMVar11);
									if (!bVar4) {
										if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pSVar10 = Wardraft_Arsenal_Economy.repairAt;
										bVar4 = System_Collections_Generic_Dictionary<object,_float>.TryGetValue( pSVar10,b.sku,&fStack_74,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
										if (!bVar4 || fStack_74 <= fVar20) {
											if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pSVar10 = Wardraft_Arsenal_Economy.repairAt;
											System_Collections_Generic_Dictionary<object,_float>.set_Item(pSVar10, b.sku,fVar20 + 600.0,  Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__);
											pSVar18 = System_String.Concat("[Economy] '",b.sku,"' is owned in the Meta store but the locker misses items: asking the server to verify + grant");
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Debug.Log(pSVar18);
											pMVar11 = extraout_x1_01;
											if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
												pMVar11 = extraout_x1_02;
											}
											Wardraft_Arsenal_BundleGrants.Apply(b,pMVar11);
										}
										break;
									}
								}
								uVar1 = (uint)pSVar19.Length;
								uVar15 = (ulong)uVar1;
								uVar16 = uVar16 + 1;
							} while ((long)uVar16 < (long)(int)uVar1);
						}
					}
				}
			}
		} while( true );
		while( true ) {
			uVar16 = uVar16 - 1;
			piVar17 = piVar17 + 4;
			if (uVar16 == 0) break;
			if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar13 + (long)*piVar17 * 0x10 + 0x138);
				goto LAB_02c90afc;
			}
		}
		LAB_02c90ae0:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_02c90afc:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		return;
	}

	public static void RefreshSoon()
	{
		ushort uVar1;
		System_Action_EconomyAnswer__o **ppSVar2;
		VirtualInvokeData *pVVar3;
		Wardraft_Arsenal_Economy_StaticFields *pWVar4;
		Wardraft_Arsenal_Economy_c *pWVar5;
		Wardraft_Arsenal_IEconomyServer_c *pWVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Arsenal_IEconomyServer_o *pWVar9;
		System_Action_EconomyAnswer__o *this;
		Wardraft_Arsenal_Economy___c_o *object;
		float fVar10;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Arsenal_Economy._Server_k__BackingField != null) {
			fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (20.0 <= fVar10 - Wardraft_Arsenal_Economy.lastSoon) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
				if (pWVar4._Server_k__BackingField != null) {
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
					}
					if (pWVar4.refreshing == false) {
						if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_Arsenal_Economy_TypeInfo.static_fields;
						}
						pWVar4.refreshing = true;
						fVar10 = UnityEngine_Time.get_realtimeSinceStartup();
						pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
						Wardraft_Arsenal_Economy.lastSoon = fVar10;
						if ((pWVar5._2).cctor_finished == 0) {
							func_0x02600b6c(pWVar5);
							pWVar5 = Wardraft_Arsenal_Economy_TypeInfo;
						}
						pWVar9 = pWVar5.static_fields._Server_k__BackingField;
						if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this = Wardraft_Arsenal_Economy_<>c.__9__55_0;
						if (this == null) {
							if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							object = Wardraft_Arsenal_Economy_<>c.__9;
							this =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
							System_Action<EconomyAnswer>.ctor(this,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<RefreshNow>b__55_0__, 0x0);
							ppSVar2 = &Wardraft_Arsenal_Economy_<>c.__9__55_0;
							*ppSVar2 = this;
							func_0x026009b8(ppSVar2,this);
						}
						pWVar6 = pWVar9.klass;
						uVar1._0_1_ = (pWVar6._2).rank;
						uVar1._1_1_ = (pWVar6._2).minimumAlignment;
						uVar7 = (ulong)uVar1;
						if (uVar7 != 0) {
							piVar8 = &((pWVar6._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar8 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
									pVVar3 = pWVar6.vtable + (*piVar8 + 3);
									goto LAB_02c8fd30;
								}
								uVar7 = uVar7 - 1;
								piVar8 = piVar8 + 4;
							} while (uVar7 != 0);
						}
						pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pWVar9,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8fd30:
						(*pVVar3.methodPtr)(pWVar9,this,pVVar3.method);
						return;
					}
				}
				return;
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_AppliedRev()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._AppliedRev_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_AppliedRev(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		Wardraft_Arsenal_Economy._AppliedRev_k__BackingField = value;
		return;
	}

	public static void Apply(EconomyAnswer a)
	{
		int iVar1;
		int iVar2;
		ushort uVar3;
		bool bVar4;
		int draftsBefore;
		System_String_o **ppSVar5;
		System_Action_EconomyAnswer__o **ppSVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Arsenal_Economy_c *pWVar8;
		System_Collections_Generic_IReadOnlyList_string__o *collection;
		System_Collections_Generic_HashSet_object__o *this;
		MethodInfo *method_00;
		System_Collections_Generic_HashSet_string__o *collection_00;
		System_Collections_Generic_HashSet_object__o *__this_00;
		MethodInfo *method_01;
		System_String_o *pSVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *in_x5;
		Wardraft_Arsenal_IEconomyServer_c *pWVar10;
		ulong uVar11;
		int *piVar12;
		longlong lVar13;
		Wardraft_Arsenal_IEconomyServer_o *pWVar14;
		code *pcVar15;
		System_Action_EconomyAnswer__o *pSVar16;
		Wardraft_Arsenal_Economy___c_o *object;
		System_String_array *serverOwned;
		uint uVar17;
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];
		Wardraft_Arsenal_EconomyAnswer_o WStack_180;
		undefined1 auStack_120 [96];
		undefined1 auStack_c0 [96];

		pSVar9 = "";
		if (a.code != null) {
			pSVar9 = a.code;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		ppSVar5 = &Wardraft_Arsenal_Economy._LastCode_k__BackingField;
		*ppSVar5 = pSVar9;
		func_0x026009b8(ppSVar5,pSVar9);
		if (((a.hasInventory & 1U) != 0) && (iVar1 = a.rev, 0 < iVar1)) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar1 < Wardraft_Arsenal_Economy._AppliedRev_k__BackingField) {
				a.hasInventory = false;
			}
		}
		if (((a.ok & 1U) == 0) && ((a.hasInventory & 1U) == 0)) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy._Server_k__BackingField != null) && (bVar4 = System_String.op_Inequality(a.code,"Refreshing"), bVar4)) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
				}
				pWVar14 = Wardraft_Arsenal_Economy._Server_k__BackingField;
				if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar16 = Wardraft_Arsenal_Economy_<>c.__9__64_0;
				if (pSVar16 == null) {
					if ((Wardraft_Arsenal_Economy_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Arsenal_Economy_<>c.__9;
					pSVar16 =  func_0x02600c80(System_Action<EconomyAnswer>_TypeInfo);
					System_Action<EconomyAnswer>.ctor(pSVar16,object, (longlong)Method_Wardraft_Arsenal_Economy_<>c_<Apply>b__64_0__, 0x0);
					ppSVar6 = &Wardraft_Arsenal_Economy_<>c.__9__64_0;
					*ppSVar6 = pSVar16;
					func_0x026009b8(ppSVar6,pSVar16);
				}
				pWVar10 = pWVar14.klass;
				uVar3._0_1_ = (pWVar10._2).rank;
				uVar3._1_1_ = (pWVar10._2).minimumAlignment;
				uVar11 = (ulong)uVar3;
				if (uVar11 != 0) {
					piVar12 = &((pWVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == Wardraft_Arsenal_IEconomyServer_TypeInfo) {
							pVVar7 = pWVar10.vtable + (*piVar12 + 3);
							goto LAB_02c8bfb4;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Arsenal_IEconomyServer_TypeInfo,3);
		LAB_02c8bfb4:
				(*pVVar7.methodPtr)(pWVar14,pSVar16,pVVar7.method);
			}
		}
		if ((a.hasInventory & 1U) != 0) {
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Arsenal_Economy._AppliedRev_k__BackingField;
			pWVar8 = Wardraft_Arsenal_Economy_TypeInfo;
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				pWVar8 = func_0x02600b6c(Wardraft_Arsenal_ArsenalStore_TypeInfo);
			}
			collection = Wardraft_Arsenal_ArsenalStore.get_Owned(pWVar8);
			this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			System_Collections_Generic_HashSet<object>.ctor(this,collection, Method_System_Collections_Generic_HashSet<string>__ctor__);
			collection_00 = Wardraft_Arsenal_Entitlements.get_SrvSet(method_00);
			__this_00 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
			method_02 = Method_System_Collections_Generic_HashSet<string>__ctor__;
			System_Collections_Generic_HashSet<object>.ctor(__this_00,collection_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
			draftsBefore = Wardraft_Arsenal_ArsenalStore.get_Credits(method_01);
			iVar2 = a.rev;
			if (0 < iVar2) {
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Arsenal_Economy._AppliedRev_k__BackingField = iVar2;
			}
			serverOwned = a.owned;
			iVar2 = a.drafts;
			if (serverOwned == null) {
				serverOwned = func_0x02600adc(string___TypeInfo,0);
			}
			if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Arsenal_ArsenalStore.ApplyServerInventory(iVar2,serverOwned,method_02);
			auVar18._8_8_ = extraout_x1_02;
			auVar18._0_8_ = a.grants;
			if (a.grants == null) {
				auVar18 = func_0x02600adc(string___TypeInfo,0);
			}
			Wardraft_Arsenal_Wallet.ApplyServerGrants(auVar18._0_8_,auVar18._8_8_);
			auVar19._8_8_ = extraout_x1_03;
			auVar19._0_8_ = a.skus;
			if (a.skus == null) {
				auVar19 = func_0x02600adc(string___TypeInfo,0);
			}
			Wardraft_Arsenal_Entitlements.SetServerSkus(auVar19._0_8_,auVar19._8_8_);
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
			}
			iVar2 = Wardraft_Arsenal_Economy._Applied_k__BackingField;
			uVar17 = (Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished;
			if (uVar17 == 0) {
				func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
				uVar17 = (Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished;
			}
			pWVar8 = Wardraft_Arsenal_Economy_TypeInfo;
			Wardraft_Arsenal_Economy._Applied_k__BackingField = iVar2 + 1;
			func_0x05699ae0(auStack_c0,a,0x60);
			if (uVar17 == 0) {
				func_0x02600b6c(pWVar8);
			}
			func_0x05699ae0(&WStack_180,auStack_c0,0x60);
			Wardraft_Arsenal_Economy.OnArrivals(&WStack_180,SUB41((uint)iVar1 >> 0x1f,0), this, __this_00,draftsBefore,in_x5);
		}
		if ((a.ok & 1U) == 0) {
			pSVar9 = System_String.Concat("[Economy] server refused: ",a.code);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar9);
		}
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar16 = Wardraft_Arsenal_Economy.Answered;
		if (pSVar16 != null) {
			func_0x05699ae0(auStack_120,a,0x60);
			pcVar15 = (code *)pSVar16.invoke_impl;
			lVar13 = pSVar16.method_code;
			func_0x05699ae0(auStack_c0,auStack_120,0x60);
			(*pcVar15)(lVar13,auStack_c0,pSVar16.method);
		}
		return;
	}

	[CompilerGenerated]
	public static string[] get_LastArrivedItems()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._LastArrivedItems_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastArrivedItems(string[] value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_array **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Arsenal_Economy._LastArrivedItems_k__BackingField;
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
	public static string[] get_LastArrivedSkus()
	{
		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Arsenal_Economy._LastArrivedSkus_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastArrivedSkus(string[] value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_array **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Arsenal_Economy._LastArrivedSkus_k__BackingField;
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

	private static void OnArrivals(EconomyAnswer a, bool first, HashSet<string> ownedBefore, HashSet<string> skusBefore, int draftsBefore)
	{
		ushort uVar1;
		bool bVar2;
		uint uVar3;
		System_String_o *str1;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_List_object__o *__this_00;
		System_String_array **ppSVar6;
		MethodInfo *method_00;
		Wardraft_Arsenal_ArsenalCatalog_o *__this_01;
		Wardraft_Arsenal_ArsenalCatalog_o *method_01;
		System_Collections_Generic_IEnumerable_BundleDefinition__o *pSVar7;
		VirtualInvokeData *pVVar8;
		long *plVar9;
		undefined8 *puVar10;
		UnityEngine_Object_o *x;
		Wardraft_Arsenal_ArsenalItemDefinition_o *item;
		System_String_array *pSVar11;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar12;
		MethodInfo *pMVar13;
		System_Object_array *pSVar14;
		System_Collections_Generic_IEnumerable_BundleDefinition__c *pSVar15;
		ulong uVar16;
		int *piVar17;
		long lVar18;
		UnityEngine_Object_c *pUVar19;
		uint uStack_68;
		int iStack_64;

		iStack_64 = draftsBefore;
		uStack_68 = 0;
		pSVar11 = a.legacy;
		if ((pSVar11 != null) && (pSVar11.Length != 0)) {
			str1 = System_String.Join(", ",pSVar11);
			pSVar5 = "[Economy] DASHBOARD_GRANT absorbed: ";
			pSVar4 = "";
			if (0 < a.legacyDrafts) {
				pSVar4 = System_Int32.ToString((int)&a.legacyDrafts);
				pSVar4 = System_String.Concat(" (+",pSVar4," DRAFTS)");
			}
			pSVar5 = System_String.Concat(pSVar5,str1,pSVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar5);
		}
		pSVar11 = a.legacyNoop;
		if ((pSVar11 != null) && (pSVar11.Length != 0)) {
			pSVar5 = System_String.Join(", ",pSVar11);
			pSVar5 = System_String.Concat("[Economy] DASHBOARD_GRANT added nothing (already owned; a bundle's DRAFTS are paid once per bundle): ",pSVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar5);
		}
		pSVar11 = a.legacyUnknown;
		if ((pSVar11 != null) && (pSVar11.Length != 0)) {
			pSVar5 = System_String.Join(", ",pSVar11);
			pSVar5 = System_String.Concat("[Economy] DASHBOARD_GRANT not a game item (left in PlayFab, nothing given): ",pSVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar5);
		}
		pSVar11 = a.filled;
		if ((pSVar11 != null) && (pSVar11.Length != 0)) {
			pSVar5 = System_String.Join(", ",pSVar11);
			pSVar5 = System_String.Concat("[Economy] bundle items completed by the server: ",pSVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar5);
		}
		this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		pSVar11 = a.owned;
		if ((pSVar11 != null) || (pSVar11 = func_0x02600adc(string___TypeInfo,0), pSVar11 != null)) {
			uVar3 = (uint)pSVar11.Length;
			if (0 < (int)uVar3) {
				lVar18 = 0;
				do {
					if (uVar3 <= (uint)lVar18) goto LAB_02c9206c;
					pSVar5 = pSVar11[lVar18];
					bVar2 = System_String.IsNullOrEmpty(pSVar5);
					if (!bVar2) {
						if (ownedBefore == null) goto LAB_02c92070;
						bVar2 = System_Collections_Generic_HashSet<object>.Contains(ownedBefore, pSVar5,  Method_System_Collections_Generic_HashSet<string>_Contains__);
						pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
						if (!bVar2) {
							if (this == null) goto LAB_02c92070;
							pSVar14 = this._items;
							this._version = this._version + 1;
							if (pSVar14 == null) goto LAB_02c92070;
							uVar3 = this._size;
							if (uVar3 < (uint)pSVar14.Length) {
								this._size = uVar3 + 1;
								pSVar14[(int)uVar3] = pSVar5;
								func_0x026009b8(pSVar14.m_Items + (int)uVar3,pSVar5);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(this,pSVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					lVar18 = lVar18 + 1;
					uStack_68 = (uint)lVar18;
					uVar3 = (uint)pSVar11.Length;
				} while ((int)uStack_68 < (int)uVar3);
			}
			__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<string>__ctor__);
			pSVar11 = a.skus;
			if (pSVar11 == null) {
				pSVar11 = func_0x02600adc(string___TypeInfo,0);
				uStack_68 = 0;
				if (pSVar11 == null) goto LAB_02c92070;
			}
			uStack_68 = 0;
			uVar3 = (uint)pSVar11.Length;
			if (0 < (int)uVar3) {
				lVar18 = 0;
				do {
					if (uVar3 <= (uint)lVar18) goto LAB_02c9206c;
					pSVar5 = pSVar11[lVar18];
					bVar2 = System_String.IsNullOrEmpty(pSVar5);
					if (!bVar2) {
						if (skusBefore == null) goto LAB_02c92070;
						bVar2 = System_Collections_Generic_HashSet<object>.Contains(skusBefore, pSVar5,  Method_System_Collections_Generic_HashSet<string>_Contains__);
						pMVar13 = Method_System_Collections_Generic_List<string>_Add__;
						if (!bVar2) {
							if (__this_00 == null) goto LAB_02c92070;
							pSVar14 = __this_00._items;
							__this_00._version = __this_00._version + 1;
							if (pSVar14 == null) goto LAB_02c92070;
							uVar3 = __this_00._size;
							if (uVar3 < (uint)pSVar14.Length) {
								__this_00._size = uVar3 + 1;
								pSVar14[(int)uVar3] = pSVar5;
								func_0x026009b8(pSVar14.m_Items + (int)uVar3,pSVar5);
							}
							else {
								System_Collections_Generic_List<object>.AddWithResize(__this_00,pSVar5, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar13 + 0x20) + 0xc0) + 0x70));
							}
						}
					}
					lVar18 = lVar18 + 1;
					uStack_68 = (uint)lVar18;
					uVar3 = (uint)pSVar11.Length;
				} while ((int)uStack_68 < (int)uVar3);
			}
			if (first) {
				return;
			}
			if (this != null) {
				pSVar11 =  System_Collections_Generic_List<object>.ToArray(this, Method_System_Collections_Generic_List<string>_ToArray__);
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Arsenal_Economy_TypeInfo);
				}
				if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar6 = &Wardraft_Arsenal_Economy._LastArrivedItems_k__BackingField;
				*ppSVar6 = pSVar11;
				func_0x026009b8(ppSVar6,pSVar11);
				if (__this_00 != null) {
					pSVar11 =  System_Collections_Generic_List<object>.ToArray(__this_00,  Method_System_Collections_Generic_List<string>_ToArray__);
					if ((Wardraft_Arsenal_Economy_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar6 = &Wardraft_Arsenal_Economy. _LastArrivedSkus_k__BackingField;
					*ppSVar6 = pSVar11;
					func_0x026009b8(ppSVar6,pSVar11);
					if (((this._size == 0) && (__this_00._size == 0)) && (a.drafts == draftsBefore)) {
						return;
					}
					pSVar11 = func_0x02600adc(string___TypeInfo,10);
					if (pSVar11 != null) {
						if ((int)pSVar11.Length != 0) {
							pSVar11[0] = "[Economy] GRANT_ARRIVED items +";
							func_0x026009b8(pSVar11.m_Items);
							uStack_68 = this._size;
							pSVar5 = System_Int32.ToString((int)&uStack_68);
							if (1 < (uint)pSVar11.Length) {
								pSVar11[1] = pSVar5;
								func_0x026009b8();
								pSVar5 = "";
								if (0 < this._size) {
									pSVar5 = System_String.Join(", ",  this);
									pSVar5 = System_String.Concat(" (",pSVar5,")");
								}
								if (2 < (uint)pSVar11.Length) {
									pSVar11[2] = pSVar5;
									func_0x026009b8(pSVar11.m_Items + 2);
									if (3 < (uint)pSVar11.Length) {
										pSVar11[3] = ", bundles +";
										func_0x026009b8(pSVar11.m_Items + 3);
										uStack_68 = __this_00._size;
										pSVar5 = System_Int32.ToString((int)&uStack_68);
										if (4 < (uint)pSVar11.Length) {
											pSVar11[4] = pSVar5;
											func_0x026009b8();
											pSVar5 = "";
											if (0 < __this_00._size) {
												pSVar5 = System_String.Join(", ", __this_00);
												pSVar5 = System_String.Concat(" (",pSVar5,")");
											}
											if (5 < (uint)pSVar11.Length) {
												pSVar11[5] = pSVar5;
												func_0x026009b8(pSVar11.m_Items + 5);
												if (6 < (uint)pSVar11.Length) {
													pSVar11[6] = ", DRAFTS ";
													func_0x026009b8(pSVar11.m_Items + 6);
													pSVar5 = System_Int32.ToString((int)&iStack_64);
													if (7 < (uint)pSVar11.Length) {
														pSVar11[7] = pSVar5;
														func_0x026009b8(pSVar11.m_Items + 7,pSVar5);
														if (8 < (uint)pSVar11.Length) {
															pSVar11[8] = " -> ";
															func_0x026009b8(pSVar11.m_Items + 8);
															pSVar5 = System_Int32.ToString((int)a + 0x14);
															if (9 < (uint)pSVar11.Length) {
																pSVar11[9] = pSVar5;
																func_0x026009b8();
																pSVar5 = System_String.Concat(pSVar11);
																if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																	func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																}
																UnityEngine_Debug.Log(pSVar5);
																if (this._size == 0) {
																	return;
																}
																__this_01 = Wardraft_Arsenal_ArsenalCatalog.Get(method_00);
																method_01 = __this_01;
																if ((Wardraft_Arsenal_BundleGrants_TypeInfo._2).cctor_finished == 0)
																{
																	method_01 =  func_0x02600b6c(Wardraft_Arsenal_BundleGrants_TypeInfo);
																}
																pSVar7 = Wardraft_Arsenal_BundleGrants.All(method_01);
																if (pSVar7 != null) {
																	pSVar15 = pSVar7.klass;
																	uVar1._0_1_ = (pSVar15._2).rank;
																	uVar1._1_1_ = (pSVar15._2).minimumAlignment;
																	uVar16 = (ulong)uVar1;
																	if (uVar16 != 0) {
																		piVar17 = &((pSVar15._1).interfaceOffsets).offset;
																		do {
																			if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar17 + -2)). interfaceType ==  System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo) {
																				pVVar8 = pSVar15.vtable + *piVar17;
																				goto LAB_02c91d84;
																			}
																			uVar16 = uVar16 - 1;
																			piVar17 = piVar17 + 4;
																		} while (uVar16 != 0);
																	}
																	pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar7, System_Collections_Generic_IEnumerable<BundleDefinition>_TypeInfo,0);
		LAB_02c91d84:
																	plVar9 = (long *)(*pVVar8.methodPtr)(pSVar7,pVVar8.method);
																	do {
																		lVar18 = *plVar9;
																		uVar16 = (ulong)*(ushort *)(lVar18 + 0x12e);
																		if (uVar16 != 0) {
																			piVar17 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
																			do {
																				if (*(System_Collections_IEnumerator_c **)(piVar17 + -2) == System_Collections_IEnumerator_TypeInfo) {
																					puVar10 = (undefined8 *) (lVar18 + (long)*piVar17 * 0x10 + 0x138);
																					goto LAB_02c91e0c;
																				}
																				uVar16 = uVar16 - 1;
																				piVar17 = piVar17 + 4;
																			} while (uVar16 != 0);
																		}
																		puVar10 = (undefined8 *) func_0x025e35b8(plVar9, System_Collections_IEnumerator_TypeInfo,0);
		LAB_02c91e0c:
																		uVar16 = (*(code *)*puVar10)(plVar9,puVar10[1]);
																		if ((uVar16 & 1) == 0) {
																			if (plVar9 == (long *)0x0) {
																				return;
																			}
																			lVar18 = *plVar9;
																			uVar16 = (ulong)*(ushort *)(lVar18 + 0x12e);
																			if (uVar16 == 0) goto LAB_02c92020;
																			piVar17 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
																			goto LAB_02c92008;
																		}
																		lVar18 = *plVar9;
																		uVar16 = (ulong)*(ushort *)(lVar18 + 0x12e);
																		if (uVar16 != 0) {
																			piVar17 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
																			do {
																				if (*(System_Collections_Generic_IEnumerator_BundleDefinition__c **)(piVar17 + -2) == System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo) {
																					puVar10 = (undefined8 *) (lVar18 + (long)*piVar17 * 0x10 + 0x138);
																					goto LAB_02c91e68;
																				}
																				uVar16 = uVar16 - 1;
																				piVar17 = piVar17 + 4;
																			} while (uVar16 != 0);
																		}
																		puVar10 = (undefined8 *) func_0x025e35b8(plVar9, System_Collections_Generic_IEnumerator<BundleDefinition>_TypeInfo,0);
		LAB_02c91e68:
																		x = (*(code *)*puVar10)(plVar9,puVar10[1]);
																		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																			func_0x02600b6c();
																		}
																		bVar2 = UnityEngine_Object.op_Equality(x,null);
																		if (!bVar2) {
																			if (((x[5].klass != null) && (bVar2 = System_String.IsNullOrEmpty(x[3].m_CachedPtr), !bVar2)) && (bVar2 = Wardraft_Arsenal_Entitlements.Owns(x[3].m_CachedPtr, method_02), bVar2)) {
																				pUVar19 = x[5].klass;
																				uStack_68 = 0;
																				uVar3 = *(uint *)&(pUVar19._1).namespaze;
																				if (0 < (int)uVar3) {
																					pSVar5 = 0x1;
																					do {
																						if (uVar3 <= uStack_68) {
																							ThrowIndexOutOfRangeException(pSVar5);
																						}
																						pSVar4 = (&(pUVar19._1).byval_arg.data)[(int)uStack_68];
																						bVar2 = System_Collections_Generic_List<object>.Contains(this,pSVar4, 

																										Method_System_Collections_Generic_List<string>_Contains__);
																						pSVar5 = (ulong)bVar2;
																						if (bVar2) {
																							pMVar13 = extraout_x1;
																							if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2). cctor_finished == 0) {
																								func_0x02600b6c();
																								pMVar13 = extraout_x1_00;
																							}
																							bVar2 = Wardraft_Arsenal_ArsenalStore.IsOwned(pSVar4,pMVar13);
																							pSVar5 = (ulong)bVar2;
																							if (bVar2) {
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								pMVar13 = 0x0;
																								bVar2 = UnityEngine_Object.op_Inequality(__this_01, 0x0);
																								if (bVar2) {
																									item = Wardraft_Arsenal_ArsenalCatalog.Find(__this_01,pSVar4,pMVar13);
																								}
																								else {
																									item =  0x0;
																								}
																								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
																									func_0x02600b6c();
																								}
																								pMVar13 = 0x0;
																								bVar2 = UnityEngine_Object.op_Inequality(item, 0x0);
																								pSVar5 = (ulong)bVar2;
																								if (bVar2) {
																									pMVar12 = extraout_x1_01;
																									if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2). cctor_finished == 0) {
																										func_0x02600b6c();
																										pMVar12 = extraout_x1_02;
																									}
																									pSVar5 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
																									pSVar5 = Wardraft_Arsenal_ArsenalStore.EquippedInSlot(pSVar5,method_03);
																									if (pSVar5 == null) {
																										pMVar12 = extraout_x1_03;
																										if ((Wardraft_Arsenal_ArsenalStore_TypeInfo._2). cctor_finished == 0) {
																											func_0x02600b6c();
																											pMVar12 = extraout_x1_04;
																										}
																										pSVar5 = Wardraft_Arsenal_ArsenalStore.SlotOf(item,pMVar12);
																										uVar3 = Wardraft_Arsenal_ArsenalStore.EquipSlot(pSVar5,pSVar4,pMVar13);
																										pSVar5 = (ulong)uVar3;
																									}
																								}
																							}
																						}
																						uStack_68 = uStack_68 + 1;
																						uVar3 = *(uint *)&(pUVar19._1).namespaze;
																					} while ((int)uStack_68 < (int)uVar3);
																				}
																			}
																		}
																	} while( true );
																}
																goto LAB_02c92070;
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
		LAB_02c9206c:
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		LAB_02c92070:
		ThrowNullReferenceException();
		while( true ) {
			uVar16 = uVar16 - 1;
			piVar17 = piVar17 + 4;
			if (uVar16 == 0) break;
		LAB_02c92008:
			if (*(System_IDisposable_c **)(piVar17 + -2) == System_IDisposable_TypeInfo) {
				puVar10 = (undefined8 *)(lVar18 + (long)*piVar17 * 0x10 + 0x138);
				goto LAB_02c9203c;
			}
		}
		LAB_02c92020:
		puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_IDisposable_TypeInfo,0);
		LAB_02c9203c:
		(*(code *)*puVar10)(plVar9,puVar10[1]);
		return;
	}

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_Arsenal_Economy._LastCode_k__BackingField;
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

