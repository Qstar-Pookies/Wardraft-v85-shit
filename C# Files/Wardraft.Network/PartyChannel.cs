// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class PartyChannel.<>c // TypeDefIndex: 450
{
	// Fields
	public static readonly PartyChannel.<>c <>9; // 0x0
	public static Func<int, string> <>9__34_0; // 0x8
	public static Func<string> <>9__34_1; // 0x10
	public static Func<bool> <>9__34_2; // 0x18
	public static Comparison<PartyMember> <>9__65_0; // 0x20

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_PartyChannel___c_o *this;
		Wardraft_Network_PartyChannel___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Network_PartyChannel_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Network_PartyChannel_<>c.__9 = this;
		pWVar4 = Wardraft_Network_PartyChannel_<>c_TypeInfo.static_fields;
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

	internal string <Install>b__34_0(int a)
	{
		long lVar1;
		bool bVar2;
		System_String_o *pSVar3;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Fusion_NetworkObject_o *pFVar4;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar5 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		method_00 = (ulong)(uint)a;
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(a,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar2) {
			return "";
		}
		lVar1 = tpidr_el0;
		lStack_48 = *(long *)(lVar1 + 0x28);
		func_0x05699bf0(&FStack_d0,0,0x84);
		pFVar4 = __this_00._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar4,null);
		pSVar3 = "";
		if (bVar2) {
			pFVar4 = __this_00._object;
			if (pFVar4 == null) {
		LAB_0277dd70:
				ThrowNullReferenceException();
			}
			exists = pFVar4._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar3 = "";
			if (bVar2) {
				if (pFVar4._runner == null) goto LAB_0277dd70;
				auVar5 = func_0x026bdfb8(pFVar4._runner,pFVar4,0);
				pSVar3 = "";
				if ((auVar5._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetUid(&FStack_d0,__this_00,auVar5._8_8_);
					pSVar3 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar3;
	}

	internal string <Install>b__34_1()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Network_FusionSession_o *pWVar4;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar4 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		pSVar3 = "";
		if (bVar1) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Network_FusionSession._Main_k__BackingField;
			if (pWVar4 == null) {
		LAB_0278707c:
				ThrowNullReferenceException();
			}
			bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(pWVar4);
			pSVar3 = "";
			if (bVar1) {
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_Network_FusionSession._Main_k__BackingField;
				if (pWVar4 == null) goto LAB_0278707c;
				pSVar2 = Wardraft_Network_FusionSession.get_SessionName(pWVar4);
				pSVar3 = "";
				if (pSVar2 != null) {
					pSVar3 = pSVar2;
				}
			}
		}
		return pSVar3;
	}

	internal bool <Install>b__34_2()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Fusion_Simulation_o *pFVar2;
		Wardraft_Network_FusionSession_o *x;
		Fusion_NetworkRunner_o *pFVar3;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return false;
		}
		if (x != null) {
			pFVar3 = x._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar3,null);
			if (!bVar1) {
				return false;
			}
			if (x._Runner_k__BackingField != null) {
				bVar1 = Fusion_NetworkRunner.get_IsRunning(x._Runner_k__BackingField);
				if (!bVar1) {
					return false;
				}
				pFVar3 = x._Runner_k__BackingField;
				if (pFVar3 != null) {
					pFVar2 = pFVar3._simulation;
					if ((pFVar2 == null) || (pFVar2._mode != 2)) {
						bVar1 = false;
					}
					else {
						if (pFVar2._config == null) {
							ThrowNullReferenceException(pFVar3,0);
						}
						bVar1 = pFVar2._config.PlayerCount == 1;
					}
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	internal int <Rebuild>b__65_0(PartyMember a, PartyMember b)
	{
		if ((a != null) && (b != null)) {
			if (a.order < b.order) {
				return -1;
			}
			return (int)(b.order < a.order);
		}
		ThrowNullReferenceException();
	}
}

// Namespace: Wardraft.Network
public sealed class PartyChannel : MonoBehaviour, IPartyTransport, IConnectionCallbacks, IMatchmakingCallbacks, IInRoomCallbacks // TypeDefIndex: 451
{
	// Fields
	[CompilerGenerated]
	private static PartyChannel <Instance>k__BackingField; // 0x0
	private const string KeyLeader = "L";
	private const string KeyLeaderOrder = "LO";
	private const string KeyMode = "M";
	private const string KeySession = "S";
	private const string KeySessionMode = "SM";
	private const string PUid = "u";
	private const string PName = "n";
	private const string PStatus = "s";
	private const string PMode = "m";
	private const string PSession = "x";
	private const string PJoin = "j";
	private const string PAlive = "a";
	private const string PPhase = "p";
	private const string PLeft = "t";
	private RealtimeClient client; // 0x20
	private string want; // 0x28
	private string inRoomFor; // 0x30
	private float retryAt; // 0x38
	private int failures; // 0x3C
	private bool paused; // 0x40
	private readonly List<PartyMember> scratch; // 0x48
	[CompilerGenerated]
	private static int <Joins>k__BackingField; // 0x8
	[CompilerGenerated]
	private static string <LastError>k__BackingField; // 0x10
	private bool fusionWasOnline; // 0x50
	private string lastInFor; // 0x58
	private int fullRetries; // 0x60
	public const int MaxGhostRetries = 4;
	private float nextLinkCheck; // 0x64
	private int linkSignature; // 0x68
	private readonly NetworkedPlayer[] linkPlayers; // 0x70
	private readonly string[] linkUids; // 0x78
	[CompilerGenerated]
	private static int <LinkRefreshes>k__BackingField; // 0x18
	private readonly List<PartyMember> pool; // 0x80
	public const string FusionRoomPlugin = "FusionPlugin21";
	public static int TestCapacity; // 0x1C
	[CompilerGenerated]
	private static int <FullRefusals>k__BackingField; // 0x20
	[CompilerGenerated]
	private static int <GhostRetries>k__BackingField; // 0x24

	// Properties
	public static PartyChannel Instance { get; set; }
	public static int Joins { get; set; }
	public static string LastError { get; set; }
	public string JoinedCode { get; }
	public bool Synced { get; }
	public bool IsChannelMaster { get; }
	public static int LinkRefreshes { get; set; }
	public static int FullRefusals { get; set; }
	public static int GhostRetries { get; set; }

	// Methods

	[CompilerGenerated]
	public static PartyChannel get_Instance()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(PartyChannel value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Network_PartyChannel_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		Wardraft_Network_PartyChannel._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Network_PartyChannel_TypeInfo.static_fields;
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
	public static int get_Joins()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._Joins_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Joins(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		Wardraft_Network_PartyChannel._Joins_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_LastError()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._LastError_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastError(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_Network_PartyChannel._LastError_k__BackingField;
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

	public static void TestPause(bool on)
	{
		int iVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		Wardraft_CargoPlane_Party_StaticFields *pWVar5;
		Wardraft_CargoPlane_PartyMember_o **ppWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Collections_Generic_List_PartyMember__o *pSVar7;
		System_String_o *pSVar8;
		Wardraft_Network_PartyChannel_o *pWVar9;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Network_PartyChannel._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
		if (!bVar2) {
			return;
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_Network_PartyChannel._Instance_k__BackingField;
		if (pWVar9.paused == on) {
			return;
		}
		pWVar9.paused = on;
		if (!on) {
			pWVar9.retryAt = 0.0;
			pWVar9.failures = 0;
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log("[Party] TEST: channel connection dropped");
		if ((pWVar9.client != null) && (bVar2 = Photon_Realtime_RealtimeClient.get_IsConnected(pWVar9.client), bVar2)) {
			if (pWVar9.client == null) {
		LAB_02782878:
				ThrowNullReferenceException();
			}
			Photon_Realtime_RealtimeClient.Disconnect(pWVar9.client);
			if (pWVar9.client == null) goto LAB_02782878;
			Photon_Realtime_RealtimeClient.SendOutgoingCommands(pWVar9.client);
		}
		pWVar9.inRoomFor = "";
		func_0x026009b8(&pWVar9.inRoomFor);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_CargoPlane_Party.Members;
		if (pSVar7 != null) {
			if (pSVar7._size == 0) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				if (pSVar8 == null) goto LAB_02cb582c;
				if (pSVar8._stringLength == 0) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
					if (pSVar8 == null) goto LAB_02cb582c;
					if (pSVar8._stringLength == 0) {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 0) {
							return;
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Party.Members;
			if (pSVar7 != null) {
				iVar1 = pSVar7._size;
				pSVar7._size = 0;
				pSVar7._version = pSVar7._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar7._items,0,iVar1);
				}
				pSVar8 = "";
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar3 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = 0;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				pWVar4.static_fields._Mode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar3 = &pWVar4.static_fields._MatchSession_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._MatchMode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar3 = &pWVar4.static_fields._RecordedMatch_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				pWVar5 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
				ppWVar6 = &pWVar5.othersInMember;
				*ppWVar6 = 0x0;
				pWVar5.othersIn = false;
				func_0x026009b8(ppWVar6,0);
				Wardraft_CargoPlane_Party.lastLeader = "";
				func_0x026009b8();
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party._Version_k__BackingField = iVar1 + 1;
				return;
			}
		}
		LAB_02cb582c:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_PartyChannel_StaticFields *pWVar4;
		Wardraft_Network_PartyChannel_o *pWVar5;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Network_PartyChannel._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[PartyChannel]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<PartyChannel>__);
			if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo);
			}
			if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_PartyChannel._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_Network_PartyChannel_TypeInfo.static_fields;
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

	public string get_JoinedCode()
	{
		bool bVar1;
		System_String_o **ppSVar2;

		ppSVar2 = &"";
		if (this.client != null) {
			bVar1 = Photon_Realtime_RealtimeClient.get_InRoom(this.client);
			ppSVar2 = &this.inRoomFor;
			if (!bVar1) {
				ppSVar2 = &"";
			}
		}
		return *ppSVar2;
	}

	public bool get_Synced()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		System_String_o *pSVar9;
		long lVar10;

		if ((this.client == null) || (bVar3 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), !bVar3))
		{
			return false;
		}
		pSVar4 = this.inRoomFor;
		if (pSVar4._stringLength < 1) {
			return false;
		}
		pSVar9 = this.want;
		if (pSVar4 == pSVar9) {
			return true;
		}
		if (pSVar4 == null) {
			return false;
		}
		if (pSVar9 == null) {
			return false;
		}
		if (pSVar4._stringLength == pSVar9._stringLength) {
			puVar1 = &pSVar4._firstChar;
			puVar2 = &pSVar9._firstChar;
			lVar10 = (long)pSVar4._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar10,0);
				uVar6 = FUN_04b9ca60(lVar10,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar10 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar10,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_04b9ca78(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_04b9ca6c(uVar6,0);
				uVar8 = FUN_04b9ca6c(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_04b9ca78(lVar5,1,0);
						uVar7 = FUN_04b9ca6c(uVar6,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public bool get_IsChannelMaster()
	{
		bool bVar1;
		Photon_Realtime_Player_o *pPVar2;

		if (this.client != null) {
			bVar1 = Photon_Realtime_RealtimeClient.get_InRoom(this.client);
			if (bVar1) {
				pPVar2 = this.client.LocalPlayer;
				if (pPVar2 != null) {
					if (pPVar2._RoomReference_k__BackingField != null) {
						return pPVar2.actorNumber == pPVar2._RoomReference_k__BackingField.masterClientId;
					}
					return false;
				}
			}
		}
		return false;
	}

	public void Join(string code)
	{
		int iVar1;
		bool bVar2;
		System_String_o *message;
		Photon_Realtime_RealtimeClient_o *pPVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		Wardraft_CargoPlane_Party_StaticFields *pWVar5;
		Wardraft_CargoPlane_PartyMember_o **ppWVar6;
		System_Collections_Generic_List_PartyMember__o *pSVar7;
		System_String_o *pSVar8;
		System_String_o **ppSVar9;

		pSVar8 = "";
		if (code != null) {
			pSVar8 = code;
		}
		bVar2 = System_String.op_Equality(pSVar8,this.want);
		if (bVar2) {
			return;
		}
		this.want = pSVar8;
		func_0x026009b8(&this.want,pSVar8);
		this.retryAt = 0.0;
		this.failures = 0;
		this.lastInFor = "";
		func_0x026009b8(&this.lastInFor);
		this.fullRetries = 0;
		message = System_String.Concat("[Party] channel -> '",pSVar8,"'");
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(message);
		if (this.client == null) {
			return;
		}
		bVar2 = Photon_Realtime_RealtimeClient.get_InRoom(this.client);
		if (!bVar2) {
			return;
		}
		ppSVar9 = &this.inRoomFor;
		bVar2 = System_String.op_Inequality(*ppSVar9,pSVar8);
		if (!bVar2) {
			return;
		}
		pPVar3 = this.client;
		(*(pPVar3.klass.vtable)._19_OpLeaveRoom.methodPtr) (pPVar3,0,(pPVar3.klass.vtable)._19_OpLeaveRoom.method);
		*ppSVar9 = "";
		func_0x026009b8(ppSVar9);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_CargoPlane_Party.Members;
		if (pSVar7 != null) {
			if (pSVar7._size == 0) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				if (pSVar8 == null) goto LAB_02cb582c;
				if (pSVar8._stringLength == 0) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
					if (pSVar8 == null) goto LAB_02cb582c;
					if (pSVar8._stringLength == 0) {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 0) {
							return;
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Party.Members;
			if (pSVar7 != null) {
				iVar1 = pSVar7._size;
				pSVar7._size = 0;
				pSVar7._version = pSVar7._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar7._items,0,iVar1);
				}
				pSVar8 = "";
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar9 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				*ppSVar9 = pSVar8;
				func_0x026009b8(ppSVar9,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = 0;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				pWVar4.static_fields._Mode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar9 = &pWVar4.static_fields._MatchSession_k__BackingField;
				*ppSVar9 = pSVar8;
				func_0x026009b8(ppSVar9,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._MatchMode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar9 = &pWVar4.static_fields._RecordedMatch_k__BackingField;
				*ppSVar9 = pSVar8;
				func_0x026009b8(ppSVar9,pSVar8);
				pWVar5 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
				ppWVar6 = &pWVar5.othersInMember;
				*ppWVar6 = 0x0;
				pWVar5.othersIn = false;
				func_0x026009b8(ppWVar6,0);
				Wardraft_CargoPlane_Party.lastLeader = "";
				func_0x026009b8();
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party._Version_k__BackingField = iVar1 + 1;
				return;
			}
		}
		LAB_02cb582c:
		ThrowNullReferenceException();
	}

	public void PublishLocal(PartyMember me)
	{
		bool bVar1;
		Photon_Client_PhotonHashtable_o *__this_00;
		Il2CppObject *pIVar2;
		Photon_Realtime_Player_o *__this_01;
		Wardraft_CargoPlane_PartyMember_o *extraout_x1;
		Wardraft_CargoPlane_PartyMember_o *method_00;
		Photon_Realtime_Player_o *targetPlayer;
		Photon_Client_PhotonHashtable_o *changedProps;
		MethodInfo *method_01;
		int iStack_50;
		byte abStack_4c [4];
		int iStack_48;
		undefined1 auStack_44 [4];
		byte abStack_38 [4];
		byte abStack_34 [4];

		method_00 = me;
		bVar1 = Wardraft_Network_PartyChannel.get_Synced(this,method_00);
		if (!bVar1) {
			return;
		}
		__this_00 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
		Photon_Client_PhotonHashtable.ctor(__this_00);
		if ((me != null) && (__this_00 != null)) {
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "u",me.uid,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "n",me.name,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			abStack_34[0] = me.status;
			pIVar2 = func_0x02600b74(byte_TypeInfo,abStack_34);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "s",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			abStack_38[0] = me.mode;
			pIVar2 = func_0x02600b74(byte_TypeInfo,abStack_38);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "m",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "x",me.session,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			auStack_44[0] = me.matchJoinable;
			pIVar2 = func_0x02600b74(bool_TypeInfo,auStack_44);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "j",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			iStack_48 = me.matchAlive;
			pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_48);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "a",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			abStack_4c[0] = me.matchPhase;
			pIVar2 = func_0x02600b74(byte_TypeInfo,abStack_4c);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "p",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			iStack_50 = me.matchSecondsLeft;
			pIVar2 = func_0x02600b74(int_TypeInfo,&iStack_50);
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "t",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			if ((this.client != null) && (__this_01 = this.client.LocalPlayer, __this_01 != null)) {
				changedProps = 0x0;
				method_01 = 0x0;
				Photon_Realtime_Player.SetCustomProperties(__this_01,__this_00,null);
				Wardraft_Network_PartyChannel.Rebuild(this,targetPlayer,changedProps,method_01);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void SetLeader(string expected, string leader, int leaderOrder)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		Photon_Client_PhotonHashtable_o *__this_00;
		Il2CppObject *value;
		Photon_Client_PhotonHashtable_o *__this_01;
		Photon_Realtime_Room_o *pPVar3;
		ulong uVar4;
		System_String_array *values;
		System_String_o *pSVar5;
		System_String_o *extraout_x1;
		int iStack_44;

		pSVar5 = expected;
		bVar2 = Wardraft_Network_PartyChannel.get_Synced(this,pSVar5);
		if ((bVar2) && (bVar2 = System_String.IsNullOrEmpty(leader), !bVar2)) {
			__this_00 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
			Photon_Client_PhotonHashtable.ctor(__this_00);
			if (__this_00 != null) {
				System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "L",leader,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
				iStack_44 = leaderOrder;
				value = func_0x02600b74(int_TypeInfo,&iStack_44);
				System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "LO",value,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
				__this_01 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
				Photon_Client_PhotonHashtable.ctor(__this_01);
				if (__this_01 != null) {
					pSVar5 = "";
					if (expected != null) {
						pSVar5 = expected;
					}
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "L",pSVar5,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					if ((this.client != null) && (pPVar3 = this.client._CurrentRoom_k__BackingField, pPVar3 != null)) {
						uVar4 = (*(pPVar3.klass.vtable)._4_SetCustomProperties.methodPtr) (pPVar3,__this_00,__this_01, (pPVar3.klass.vtable)._4_SetCustomProperties.method);
						values = func_0x02600adc(string___TypeInfo,7);
						if (values != null) {
							if ((int)values.Length != 0) {
								values[0] = "[Party] set leader ";
								func_0x026009b8(values.m_Items);
								if (1 < (uint)values.Length) {
									values[1] = expected;
									func_0x026009b8(values.m_Items + 1,expected);
									if (2 < (uint)values.Length) {
										values[2] = " -> ";
										func_0x026009b8(values.m_Items + 2);
										if (3 < (uint)values.Length) {
											values[3] = leader;
											func_0x026009b8(values.m_Items + 3,leader);
											if (4 < (uint)values.Length) {
												values[4] = " (";
												func_0x026009b8(values.m_Items + 4);
												ppSVar1 = &"sent";
												if ((uVar4 & 1) == 0) {
													ppSVar1 = &"NOT sent";
												}
												if (5 < (uint)values.Length) {
													values[5] = *ppSVar1;
													func_0x026009b8(values.m_Items + 5);
													if (6 < (uint)values.Length) {
														values[6] = ")";
														func_0x026009b8();
														pSVar5 = System_String.Concat(values);
														if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
															func_0x02600b6c(UnityEngine_Debug_TypeInfo);
														}
														UnityEngine_Debug.Log(pSVar5);
														return;
													}
												}
											}
										}
									}
								}
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void SetMode(string leader, PartyMode mode)
	{
		bool bVar1;
		Photon_Client_PhotonHashtable_o *__this_00;
		Il2CppObject *value;
		Photon_Client_PhotonHashtable_o *__this_01;
		System_String_o *extraout_x1;
		System_String_o *method_00;
		Photon_Realtime_Room_o *pPVar2;
		byte abStack_34 [4];

		method_00 = leader;
		bVar1 = Wardraft_Network_PartyChannel.get_Synced(this,method_00);
		if (!bVar1) {
			return;
		}
		if (this.client != null) {
			pPVar2 = this.client._CurrentRoom_k__BackingField;
			__this_00 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
			Photon_Client_PhotonHashtable.ctor(__this_00);
			abStack_34[0] = mode;
			value = func_0x02600b74(byte_TypeInfo,abStack_34);
			if (__this_00 != null) {
				System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "M",value,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
				__this_01 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
				Photon_Client_PhotonHashtable.ctor(__this_01);
				if ((__this_01 != null) && (System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "L",leader,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__), pPVar2 != null)) {
					(*(pPVar2.klass.vtable)._4_SetCustomProperties.methodPtr) (pPVar2,__this_00,__this_01,(pPVar2.klass.vtable)._4_SetCustomProperties.method);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void SetMatch(string expectedSession, string session, PartyMode mode)
	{
		bool bVar1;
		Photon_Client_PhotonHashtable_o *__this_00;
		Photon_Client_PhotonHashtable_o *__this_01;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_String_o *extraout_x1;
		Photon_Realtime_Room_o *pPVar4;
		byte abStack_58 [4];
		byte abStack_54 [4];

		pSVar3 = expectedSession;
		bVar1 = Wardraft_Network_PartyChannel.get_Synced(this,pSVar3);
		if (!bVar1) {
			return;
		}
		__this_00 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
		Photon_Client_PhotonHashtable.ctor(__this_00);
		if (__this_00 != null) {
			pSVar3 = "";
			if (expectedSession != null) {
				pSVar3 = expectedSession;
			}
			System_Collections_Generic_Dictionary<object,_object>.Add(__this_00, "S",pSVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
			if (this.client != null) {
				pPVar4 = this.client._CurrentRoom_k__BackingField;
				__this_01 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
				Photon_Client_PhotonHashtable.ctor(__this_01);
				if (__this_01 != null) {
					pSVar3 = "";
					if (session != null) {
						pSVar3 = session;
					}
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "S",pSVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					abStack_54[0] = mode;
					pIVar2 = func_0x02600b74(byte_TypeInfo,abStack_54);
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "SM",pIVar2,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					if (pPVar4 != null) {
						(*(pPVar4.klass.vtable)._4_SetCustomProperties.methodPtr) (pPVar4,__this_01,__this_00, (pPVar4.klass.vtable)._4_SetCustomProperties.method);
						abStack_58[0] = mode;
						pIVar2 =  func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_58);
						pSVar3 = System_String.Format("[Party] claim match '{0}' -> '{1}' ({2})",expectedSession, session,pIVar2);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar3);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int iVar1;
		uint uVar2;
		bool bVar3;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		Photon_Realtime_RealtimeClient_o *pPVar5;
		Photon_Realtime_AppSettings_o *__this_00;
		Photon_Realtime_AuthenticationValues_o *pPVar6;
		ulong uVar7;
		Photon_Client_PhotonPeer_o *pPVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		System_Action_ClientState__ClientState__o *pSVar9;
		Photon_Realtime_RealtimeClient_o **ppPVar10;
		Wardraft_Network_FusionSession_o *__this_01;
		Photon_Realtime_AuthenticationValues_o **ppPVar11;
		float fVar12;
		float fVar13;
		float fStack_38;
		int iStack_34;

		ppPVar10 = &this.client;
		if (*ppPVar10 != null) {
			Photon_Realtime_RealtimeClient.Service(*ppPVar10);
			method = extraout_x1_00;
		}
		Wardraft_Network_PartyChannel.WatchActorLinks(this,method);
		if (this.paused != false) {
			return;
		}
		if (this.want == null) goto LAB_027846f8;
		if (this.want._stringLength == 0) {
			if (*ppPVar10 == null) {
				return;
			}
			bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(*ppPVar10);
			if (!bVar3) {
				return;
			}
			if (*ppPVar10 != null) {
				bVar3 = Photon_Realtime_RealtimeClient.get_InRoom(*ppPVar10);
				if (bVar3) {
					return;
				}
				pPVar5 = *ppPVar10;
				if (pPVar5 != null) {
					if (pPVar5.state != 0xf) {
						return;
					}
					FUN_04c3a930();
					uVar2 = pPVar5.state;
					if ((uVar2 < 0xf) && ((1 << (ulong)(uVar2 & 0x1f) & 0x6001U) != 0)) {
						return;
					}
					pSVar9 = pPVar5.StateChanged;
					pPVar5.state = 0xd;
					if (pSVar9 != null) {
						(*(code *)pSVar9.invoke_impl)(pSVar9.method_code,uVar2,0xd,pSVar9.method);
					}
					pPVar8 = pPVar5.RealtimePeer;
					pPVar5._DisconnectedCause_k__BackingField = 0xf;
					(*(pPVar8.klass.vtable)._8_Disconnect.methodPtr) (pPVar8,(pPVar8.klass.vtable)._8_Disconnect.method);
					return;
				}
			}
			goto LAB_027846f8;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(__this_01,null);
		if (bVar3) {
			if (__this_01 == null) goto LAB_027846f8;
			bVar3 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01);
			if (!bVar3) goto LAB_0278442c;
			if ((this.fusionWasOnline == false) && ((*ppPVar10 == 0x0 || (bVar3 = Photon_Realtime_RealtimeClient.get_InRoom(*ppPVar10), !bVar3))))
			{
				iVar1 = this.failures;
				if (iVar1 < 1) {
					fVar13 = this.retryAt;
					fVar12 = UnityEngine_Time.get_unscaledTime();
					if (fVar13 <= fVar12) goto LAB_02784424;
					iVar1 = this.failures;
				}
				iStack_34 = iVar1;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_34);
				fVar12 = this.retryAt;
				fStack_38 = UnityEngine_Time.get_unscaledTime();
				fStack_38 = fVar12 - fStack_38;
				if (fStack_38 <= 0.0) {
					fStack_38 = 0.0;
				}
				arg1 = func_0x02600b74(float_TypeInfo,&fStack_38);
				pSVar4 = System_String.Format("[Party] the game session is back online: channel backoff reset ({0} failure(s), retry was in {1:F1} s).",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar4);
				this.retryAt = 0.0;
				this.failures = 0;
			}
		LAB_02784424:
			bVar3 = true;
		}
		else {
		LAB_0278442c:
			bVar3 = false;
		}
		this.fusionWasOnline = bVar3;
		fVar12 = UnityEngine_Time.get_unscaledTime();
		if (fVar12 < this.retryAt) {
			return;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar3) {
			return;
		}
		if (__this_01 == null) goto LAB_027846f8;
		bVar3 = System_String.IsNullOrEmpty(__this_01.AppId);
		if (bVar3) {
			return;
		}
		pPVar5 = *ppPVar10;
		if (pPVar5 == null) {
			pPVar5 =  func_0x02600c80(Photon_Realtime_RealtimeClient_TypeInfo);
			Photon_Realtime_RealtimeClient.ctor(pPVar5,0);
			if (pPVar5 == null) goto LAB_027846f8;
			pPVar5._ClientType_k__BackingField = 4;
			*ppPVar10 = pPVar5;
			func_0x026009b8(ppPVar10,pPVar5);
			if (*ppPVar10 == null) goto LAB_027846f8;
			Photon_Realtime_RealtimeClient.AddCallbackTarget(*ppPVar10,this);
			pPVar5 = this.client;
			if (pPVar5 == null) goto LAB_027846f8;
		}
		bVar3 = Photon_Realtime_RealtimeClient.get_InRoom(pPVar5);
		if (bVar3) {
			return;
		}
		if (*ppPVar10 == null) {
		LAB_027846f8:
			ThrowNullReferenceException();
		}
		bVar3 = Photon_Realtime_RealtimeClient.get_IsConnected(*ppPVar10);
		if (bVar3) {
			if (*ppPVar10 != null) {
				if ((*ppPVar10).state != 0xf) {
					return;
				}
				Wardraft_Network_PartyChannel.JoinRoomNow(this,method_00);
				return;
			}
			goto LAB_027846f8;
		}
		__this_00 = func_0x02600c80(Photon_Realtime_AppSettings_TypeInfo);
		Photon_Realtime_AppSettings.ctor(__this_00);
		if (__this_00 == null) goto LAB_027846f8;
		__this_00.AppIdFusion = __this_01.AppId;
		func_0x026009b8();
		__this_00.FixedRegion = __this_01.Region;
		func_0x026009b8();
		pSVar4 = Wardraft_Network_FusionSession.get_GameVersion(__this_01);
		pSVar4 = System_String.Concat(pSVar4,"_party");
		__this_00.AppVersion = pSVar4;
		func_0x026009b8();
		pPVar5 = *ppPVar10;
		pSVar4 = Wardraft_Player_PlayerIdentity.get_Uid();
		if (pPVar5 == null) goto LAB_027846f8;
		method_01 = 0x0;
		Photon_Realtime_RealtimeClient.set_NickName(pPVar5,pSVar4);
		if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_Backend_OnlineGate.get_Allowed();
		if (bVar3) {
			if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Network_ConnectReady.Hold();
			if (bVar3) goto LAB_0278464c;
			pPVar5 = *ppPVar10;
			pSVar4 = __this_01.AppId;
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pPVar6 = Wardraft_Network_PhotonAuth.For(pSVar4,"FUSION_AUTH party channel",method_01);
			if (pPVar5 == null) goto LAB_027846f8;
			ppPVar11 = &pPVar5._AuthValues_k__BackingField;
			*ppPVar11 = pPVar6;
			func_0x026009b8(ppPVar11,pPVar6);
			pPVar5 = *ppPVar10;
			if (pPVar5 == null) goto LAB_027846f8;
			uVar7 = (*(pPVar5.klass.vtable)._10_ConnectUsingSettings.methodPtr) (pPVar5,__this_00,(pPVar5.klass.vtable)._10_ConnectUsingSettings.method);
			fVar12 = UnityEngine_Time.get_unscaledTime();
			fVar13 = 8.0;
			if ((uVar7 & 1) != 0) goto LAB_02784674;
		}
		else {
		LAB_0278464c:
			fVar12 = UnityEngine_Time.get_unscaledTime();
		}
		iVar1 = this.failures + 1;
		fVar13 = (float)iVar1 * 1.5;
		if (30.0 < fVar13) {
			fVar13 = 30.0;
		}
		this.failures = iVar1;
		LAB_02784674:
		this.retryAt = fVar12 + fVar13;
		return;
	}

	private float Backoff()
	{
		int iVar1;
		float fVar2;

		iVar1 = this.failures + 1;
		fVar2 = (float)iVar1 * 1.5;
		if (30.0 < fVar2) {
			fVar2 = 30.0;
		}
		this.failures = iVar1;
		return fVar2;
	}

	[CompilerGenerated]
	public static int get_LinkRefreshes()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._LinkRefreshes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LinkRefreshes(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		Wardraft_Network_PartyChannel._LinkRefreshes_k__BackingField = value;
		return;
	}

	private void WatchActorLinks()
	{
		undefined8 *puVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		Wardraft_Network_NetworkedPlayer_c *method_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_String_o *pSVar5;
		Il2CppObject *pIVar6;
		undefined8 uVar7;
		Photon_Realtime_Player_o *extraout_x1;
		MethodInfo *method_01;
		Photon_Realtime_Player_o *extraout_x1_00;
		Photon_Realtime_Player_o *extraout_x1_01;
		Photon_Realtime_Player_o *extraout_x1_02;
		Photon_Realtime_Player_o *extraout_x1_03;
		Photon_Realtime_Player_o *extraout_x1_04;
		Photon_Realtime_Player_o *extraout_x1_05;
		Photon_Realtime_Player_o *extraout_x1_06;
		Photon_Realtime_Player_o *targetPlayer;
		Photon_Realtime_Player_o *extraout_x1_07;
		Photon_Realtime_Player_o *extraout_x1_08;
		Photon_Realtime_Player_o *extraout_x1_09;
		Photon_Realtime_Player_o *extraout_x1_10;
		Photon_Realtime_Player_o *extraout_x1_11;
		Photon_Realtime_Player_o *extraout_x1_12;
		Photon_Client_PhotonHashtable_o *in_x2;
		MethodInfo *in_x3;
		Wardraft_Network_NetworkedPlayer_array *pWVar8;
		System_String_array *pSVar9;
		System_Func_string__bool__o *pSVar10;
		System_Collections_Generic_List_PartyMember__o *__this_01;
		uint uVar11;
		int iVar12;
		ulong uVar13;
		int iVar14;
		Wardraft_Network_NetworkedPlayer_o *x;
		ulong uVar15;
		long lVar16;
		int iVar17;
		float now;
		undefined1 auVar18 [16];
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_a8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._dictionary = 0x0;
		SStack_90._index = 0;
		SStack_90._version = 0;
		SStack_90._currentValue = 0x0;
		if ((this.client != null) && (bVar4 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), bVar4))
		{
			if (this.inRoomFor != null) {
				if (this.inRoomFor._stringLength == 0) goto LAB_02784854;
				now = UnityEngine_Time.get_unscaledTime();
				if (now < this.nextLinkCheck) {
					return;
				}
				this.nextLinkCheck = now + 0.5;
				method_00 = Wardraft_Network_NetworkedPlayer_TypeInfo;
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				__this_00 =  Wardraft_Network_NetworkedPlayer.get_All(method_00);
				if ((__this_00 == null) || (__this_00.klass !=  System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedPlayer>_TypeInfo)) {
					uVar15 = 0;
					targetPlayer = extraout_x1;
				}
				else {
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_a8,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_NetworkedPlayer>_GetEnumerator__);
					SStack_90._index = SStack_a8._index;
					SStack_90._version = SStack_a8._version;
					SStack_90._dictionary = SStack_a8._dictionary;
					SStack_90._currentValue = SStack_a8._currentValue;
					uVar15 = 0;
					while (bVar4 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedPlayer>_MoveNext__), pIVar6 = SStack_90._currentValue, bVar4) {
						pWVar8 = this.linkPlayers;
						uVar2 = (uint)pWVar8.Length;
						if ((long)(int)uVar2 <= (long)uVar15) break;
						if (pWVar8[uVar15] == SStack_90._currentValue) {
							pSVar9 = this.linkUids;
							bVar4 = System_String.IsNullOrEmpty(pSVar9[uVar15]);
							if (bVar4) {
								pWVar8 = this.linkPlayers;
								goto LAB_0278492c;
							}
						}
						else {
		LAB_0278492c:
							pWVar8[uVar15] = pIVar6;
							func_0x026009b8(pWVar8.m_Items + uVar15,pIVar6);
							pSVar9 = this.linkUids;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							in_x2 = 0x0;
							bVar4 = UnityEngine_Object.op_Inequality(pIVar6,null);
							pSVar5 = "";
							if (bVar4) {
								pSVar5 = Wardraft_Network_NetworkedPlayer.get_Uid(pIVar6,method_01);
							}
							pSVar9[uVar15] = pSVar5;
							func_0x026009b8();
						}
						uVar15 = uVar15 + 1;
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_NetworkedPlayer>_Dispose__);
					targetPlayer = extraout_x1_00;
				}
				pWVar8 = this.linkPlayers;
				if (pWVar8 != null) {
					lVar16 = (-((uVar15 & 0xffffffff) >> 0x1f) & 0xfffffff800000000 | (uVar15 & 0xffffffff) << 3) + 0x20;
					uVar13 = uVar15 & 0xffffffff;
					do {
						uVar2 = (uint)pWVar8.Length;
						uVar11 = (uint)uVar13;
						if ((int)uVar2 <= (int)uVar11) {
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								targetPlayer = extraout_x1_02;
							}
							__this_01 = Wardraft_CargoPlane_Party.Members;
							if (__this_01 != null) {
								if (__this_01._size < 1) {
									iVar17 = 0x11;
									goto LAB_02784c4c;
								}
								iVar12 = 0;
								iVar17 = 0x11;
								goto LAB_02784aa0;
							}
							break;
						}
						if (uVar2 <= uVar11) {
		LAB_02784d1c:
							ThrowIndexOutOfRangeException();
						}
						puVar1 = (undefined8 *)((long)pWVar8.m_Items + lVar16 + -0x20);
						*puVar1 = 0;
						func_0x026009b8(puVar1,0);
						pSVar9 = this.linkUids;
						if (pSVar9 == null) break;
						if ((uint)pSVar9.Length <= uVar11) goto LAB_02784d1c;
						puVar1 = (undefined8 *)((long)pSVar9.m_Items + lVar16 + -0x20);
						*puVar1 = 0;
						func_0x026009b8(puVar1,0);
						pWVar8 = this.linkPlayers;
						uVar13 = (ulong)(uVar11 + 1);
						lVar16 = lVar16 + 8;
						targetPlayer = extraout_x1_01;
					} while (pWVar8 != null);
				}
			}
		LAB_02784a44:
			ThrowNullReferenceException();
		}
		LAB_02784854:
		this.linkSignature = 0;
		return;
		LAB_02784aa0:
		in_x2 =  Method_System_Collections_Generic_List<PartyMember>_get_Item__;
		pIVar6 = System_Collections_Generic_List<object>.get_Item(__this_01,iVar12,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
		targetPlayer = extraout_x1_03;
		if (pIVar6 == null) {
		LAB_02784b80:
			iVar14 = 0;
		}
		else {
			bVar4 = System_String.IsNullOrEmpty(pIVar6[1].klass);
			targetPlayer = extraout_x1_04;
			iVar14 = 0;
			if ((!bVar4) && (0 < (int)uVar15)) {
				lVar16 = 4;
				do {
					pWVar8 = this.linkPlayers;
					if (pWVar8 == null) goto LAB_02784a44;
					uVar13 = lVar16 - 4;
					if ((uint)pWVar8.Length <= uVar13) goto LAB_02784d1c;
					x = pWVar8[lVar16 + -4];
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					in_x2 = 0x0;
					bVar4 = UnityEngine_Object.op_Inequality(x,null);
					targetPlayer = extraout_x1_05;
					if (bVar4) {
						pWVar8 = this.linkPlayers;
						if (pWVar8 == null) goto LAB_02784a44;
						if ((uint)pWVar8.Length <= uVar13) goto LAB_02784d1c;
						if (pWVar8[lVar16 + -4] == null) goto LAB_02784a44;
						if (0 < *(int *)&pWVar8[lVar16 + -4].writtenPf) {
							pSVar9 = this.linkUids;
							if (pSVar9 == null) goto LAB_02784a44;
							if ((uint)pSVar9.Length <= uVar13) goto LAB_02784d1c;
							in_x2 = 0x4;
							in_x3 = 0x0;
							bVar4 = System_String.Equals(pSVar9[lVar16 + -4],pIVar6[1].klass,4);
							targetPlayer = extraout_x1_06;
							if (bVar4) {
								pWVar8 = this.linkPlayers;
								if (pWVar8 == null) goto LAB_02784a44;
								if ((uint)pWVar8.Length <= (int)lVar16 - 4U) goto LAB_02784d1c;
								if (pWVar8[lVar16 + -4] == null) goto LAB_02784a44;
								iVar3 = *(int *)&pWVar8[lVar16 + -4].writtenPf;
								iVar14 = iVar3;
								if (iVar3 < 1) goto LAB_02784b84;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									targetPlayer = extraout_x1_07;
								}
								pSVar10 = Wardraft_CargoPlane_Party.UidExcluded;
								if (pSVar10 == null) goto LAB_02784b84;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_CargoPlane_Party.UidExcluded;
									if (pSVar10 == null) goto LAB_02784a44;
								}
								in_x2 = pSVar10.method;
								auVar18 = (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pIVar6[1].klass);
								targetPlayer = auVar18._8_8_;
								iVar14 = -iVar3;
								if ((auVar18._0_8_ & 1) == 0) {
									iVar14 = iVar3;
								}
								goto LAB_02784b84;
							}
						}
					}
					lVar16 = lVar16 + 1;
				} while (lVar16 - (uVar15 & 0xffffffff) != 4);
				goto LAB_02784b80;
			}
		}
		LAB_02784b84:
		iVar17 = iVar17 * 0x1f + iVar12;
		iVar12 = iVar12 + 1;
		iVar17 = iVar17 + iVar14 * 7;
		if (__this_01._size <= iVar12) {
		LAB_02784c4c:
			if (iVar17 != this.linkSignature) {
				this.linkSignature = iVar17;
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					targetPlayer = extraout_x1_08;
				}
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					targetPlayer = extraout_x1_10;
				}
				iVar12 = Wardraft_Network_PartyChannel._LinkRefreshes_k__BackingField;
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					targetPlayer = extraout_x1_12;
				}
				Wardraft_Network_PartyChannel._LinkRefreshes_k__BackingField = iVar12 + 1;
				Wardraft_Network_PartyChannel.Rebuild(this,targetPlayer,in_x2,in_x3);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party.Maintain(now);
			}
			return;
		}
		goto LAB_02784aa0;
	}

	private void JoinRoomNow()
	{
		bool bVar1;
		Photon_Realtime_RoomOptions_o *__this_00;
		long lVar2;
		Photon_Client_PhotonHashtable_o *__this_01;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		Photon_Realtime_EnterRoomArgs_o *__this_02;
		MethodInfo *extraout_x1;
		int iVar5;
		Photon_Realtime_RealtimeClient_o *__this_03;
		float fVar6;
		float fVar7;
		undefined1 auStack_6c [4];
		undefined1 auStack_68 [4];
		undefined4 uStack_64;

		__this_00 =  func_0x02600c80(Photon_Realtime_RoomOptions_TypeInfo,method);
		Photon_Realtime_RoomOptions.ctor(__this_00);
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar5 = Wardraft_Network_PartyChannel.TestCapacity;
		if (iVar5 < 1) {
			iVar5 = 10;
		}
		else if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			iVar5 = Wardraft_Network_PartyChannel.TestCapacity;
		}
		if (__this_00 != null) {
			*(int *)(__this_00 + 0x14) = iVar5;
			__this_00[0x10] = (Photon_Realtime_RoomOptions_o)0x0;
			*(undefined8 *)(__this_00 + 0x18) = 0;
			__this_00[0x42] = (Photon_Realtime_RoomOptions_o)0x0;
			__this_00[0x20] = (Photon_Realtime_RoomOptions_o)0x1;
			lVar2 = func_0x02600adc(string___TypeInfo,1);
			if (lVar2 != 0) {
				*(System_String_o **)(lVar2 + 0x20) = "FusionPlugin21";
				func_0x026009b8();
				*(long *)(__this_00 + 0x38) = lVar2;
				func_0x026009b8(__this_00 + 0x38,lVar2);
				__this_01 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
				Photon_Client_PhotonHashtable.ctor(__this_01);
				if (__this_01 != null) {
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "L","",  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					uStack_64 = 0;
					pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_64);
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "LO",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					auStack_68[0] = 0;
					pIVar3 = func_0x02600b74(byte_TypeInfo,auStack_68);
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "M",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "S","",  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					auStack_6c[0] = 0;
					pIVar3 = func_0x02600b74(byte_TypeInfo,auStack_6c);
					System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "SM",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
					*(Photon_Client_PhotonHashtable_o **)(__this_00 + 0x28) = __this_01;
					func_0x026009b8(__this_00 + 0x28,__this_01);
					if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar4 = UnityEngine_Application.get_version();
					pSVar4 = System_String.Concat("WDPARTY_",pSVar4,"_",this.want);
					__this_03 = this.client;
					__this_02 =  func_0x02600c80(Photon_Realtime_EnterRoomArgs_TypeInfo);
					Photon_Realtime_EnterRoomArgs.ctor(__this_02);
					if (__this_02 != null) {
						__this_02.RoomName = pSVar4;
						func_0x026009b8(&__this_02.RoomName,pSVar4);
						__this_02.RoomOptions = __this_00;
						func_0x026009b8(&__this_02.RoomOptions,__this_00);
						if (__this_03 != null) {
							bVar1 = Photon_Realtime_RealtimeClient.OpJoinOrCreateRoom(__this_03,__this_02);
							fVar6 = UnityEngine_Time.get_unscaledTime();
							fVar7 = 8.0;
							if (!bVar1) {
								iVar5 = this.failures + 1;
								fVar7 = (float)iVar5 * 1.5;
								if (30.0 < fVar7) {
									fVar7 = 30.0;
								}
								this.failures = iVar5;
							}
							this.retryAt = fVar6 + fVar7;
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnApplicationPause(bool pause)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		undefined8 uVar3;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		if (!pause) {
			this.retryAt = 0.0;
			this.failures = 0;
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = "[Party] app paused: channel kept (background keep-alive)";
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar2)(pUVar7,3,pSVar1,puVar2[1]);
		return;
	}

	private void TestDrop(bool drop)
	{
		int iVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		Wardraft_CargoPlane_Party_StaticFields *pWVar5;
		Wardraft_CargoPlane_PartyMember_o **ppWVar6;
		System_Collections_Generic_List_PartyMember__o *pSVar7;
		System_String_o *pSVar8;

		if (this.paused == drop) {
			return;
		}
		this.paused = drop;
		if (!drop) {
			this.retryAt = 0.0;
			this.failures = 0;
			return;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.Log("[Party] TEST: channel connection dropped");
		if ((this.client != null) && (bVar2 = Photon_Realtime_RealtimeClient.get_IsConnected(this.client), bVar2)) {
			if (this.client == null) {
		LAB_02782878:
				ThrowNullReferenceException();
			}
			Photon_Realtime_RealtimeClient.Disconnect(this.client);
			if (this.client == null) goto LAB_02782878;
			Photon_Realtime_RealtimeClient.SendOutgoingCommands(this.client);
		}
		this.inRoomFor = "";
		func_0x026009b8(&this.inRoomFor);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_CargoPlane_Party.Members;
		if (pSVar7 != null) {
			if (pSVar7._size == 0) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				if (pSVar8 == null) goto LAB_02cb582c;
				if (pSVar8._stringLength == 0) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar8 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
					if (pSVar8 == null) goto LAB_02cb582c;
					if (pSVar8._stringLength == 0) {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 0) {
							return;
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Party.Members;
			if (pSVar7 != null) {
				iVar1 = pSVar7._size;
				pSVar7._size = 0;
				pSVar7._version = pSVar7._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar7._items,0,iVar1);
				}
				pSVar8 = "";
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar3 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = 0;
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				pWVar4.static_fields._Mode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar3 = &pWVar4.static_fields._MatchSession_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._MatchMode_k__BackingField = 0;
				pSVar8 = "";
				if ((pWVar4._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar3 = &pWVar4.static_fields._RecordedMatch_k__BackingField;
				*ppSVar3 = pSVar8;
				func_0x026009b8(ppSVar3,pSVar8);
				pWVar5 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
				ppWVar6 = &pWVar5.othersInMember;
				*ppWVar6 = 0x0;
				pWVar5.othersIn = false;
				func_0x026009b8(ppWVar6,0);
				Wardraft_CargoPlane_Party.lastLeader = "";
				func_0x026009b8();
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party._Version_k__BackingField = iVar1 + 1;
				return;
			}
		}
		LAB_02cb582c:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		uint uVar1;
		bool bVar2;
		Photon_Realtime_RealtimeClient_o *pPVar3;
		Photon_Client_PhotonPeer_o *pPVar4;
		System_Action_ClientState__ClientState__o *pSVar5;

		if (this.client == null) {
			return;
		}
		Photon_Realtime_RealtimeClient.RemoveCallbackTarget(this.client,this);
		if (this.client != null) {
			bVar2 = Photon_Realtime_RealtimeClient.get_IsConnected(this.client);
			if (!bVar2) {
				return;
			}
			pPVar3 = this.client;
			if (pPVar3 != null) {
				FUN_04c3a930();
				uVar1 = pPVar3.state;
				if ((uVar1 < 0xf) && ((1 << (ulong)(uVar1 & 0x1f) & 0x6001U) != 0)) {
					return;
				}
				pSVar5 = pPVar3.StateChanged;
				pPVar3.state = 0xd;
				if (pSVar5 != null) {
					(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,uVar1,0xd,pSVar5.method);
				}
				pPVar4 = pPVar3.RealtimePeer;
				pPVar3._DisconnectedCause_k__BackingField = 0xf;
				(*(pPVar4.klass.vtable)._8_Disconnect.methodPtr) (pPVar4,(pPVar4.klass.vtable)._8_Disconnect.method);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Rebuild()
	{
		Il2CppClass *pIVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		byte matchMode;
		int iVar8;
		Wardraft_CargoPlane_PartyMember_o *item;
		System_String_o *pSVar9;
		char *pcVar10;
		System_Comparison_PartyMember__o **ppSVar11;
		System_String_o *matchSession;
		MethodInfo *pMVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		Il2CppClass *pIVar14;
		Wardraft_CargoPlane_PartyMember_array *pWVar15;
		Photon_Client_PhotonHashtable_o *pPVar16;
		System_Comparison_PartyMember__o *__this_00;
		System_String_o **ppSVar17;
		Wardraft_Network_PartyChannel___c_o *object;
		Photon_Realtime_Room_o *pPVar18;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		undefined8 *puStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		puStack_98 = (undefined8 *)0x0;
		if ((this.client == null) || (bVar5 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), !bVar5))
		{
			return;
		}
		if ((this.client != null) && (pSVar13 = this.scratch, pSVar13 != null))
		{
			uVar2 = pSVar13._size;
			pMVar12 = (ulong)uVar2;
			pPVar18 = this.client._CurrentRoom_k__BackingField;
			pSVar13._size = 0;
			pSVar13._version = pSVar13._version + 1;
			if (0 < (int)uVar2) {
				System_Array.Clear(pSVar13._items,0,uVar2);
			}
			if ((pPVar18 != null) && (pPVar18.players != null)) {
				System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c0,pPVar18.players, Method_System_Collections_Generic_Dictionary<int,_Player>_GetEnumerator__);
				bVar5 = false;
				SStack_90._version = SStack_c0._version;
				SStack_90._index = SStack_c0._index;
				SStack_90._dictionary = SStack_c0._dictionary;
				SStack_90._current.value = SStack_c0._current.value;
				SStack_90._current.key = SStack_c0._current.key;
				SStack_90._getEnumeratorRetType = SStack_c0._getEnumeratorRetType;
				SStack_90._36_4_ = SStack_c0._36_4_;
				while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_MoveNext__), pIVar4 = SStack_90._current.value, bVar6) {
					if (SStack_90._current.value != null) {
						pPVar16 = SStack_90._current.value[3].monitor;
						item = Wardraft_Network_PartyChannel.Pool(this,this.scratch._size,pMVar12);
						item.order = *(int *)&pIVar4[1].monitor;
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"u",pMVar12);
						ppSVar17 = &item.uid;
						*ppSVar17 = pSVar9;
						func_0x026009b8(ppSVar17);
						if ((*ppSVar17)._stringLength == 0) {
							pIVar14 = pIVar4[2].klass;
							pIVar1 = "";
							if (pIVar14 != null) {
								pIVar1 = pIVar14;
							}
							*ppSVar17 = pIVar1;
							func_0x026009b8(ppSVar17);
						}
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"n",pMVar12);
						item.name = pSVar9;
						func_0x026009b8();
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"s",pMVar12);
						item.status = bVar7;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"m",pMVar12);
						item.mode = bVar7;
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"x",pMVar12);
						item.session = pSVar9;
						func_0x026009b8();
						if (pPVar16 == null) {
							bVar7 = 0;
						}
						else {
							pMVar12 = &puStack_98;
							bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pPVar16, "j",(Il2CppObject **)pMVar12,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__);
							if (((bVar6) && (puStack_98 != (undefined8 *)0x0)) && (*puStack_98 == bool_TypeInfo)) {
								pcVar10 = (char *)func_0x02600b78();
								bVar5 = *pcVar10 != '\0';
								bVar7 = 1;
							}
							else {
								bVar7 = 0;
							}
						}
						item.matchJoinable = (bool)(bVar5 & bVar7);
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"a",pMVar12);
						item.matchAlive = iVar8;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"p",pMVar12);
						item.matchPhase = bVar7;
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"t",pMVar12);
						item.matchSecondsLeft = iVar8;
						pMVar3 = Method_System_Collections_Generic_List<PartyMember>_Add__;
						pSVar13 = this.scratch;
						pWVar15 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						uVar2 = pSVar13._size;
						if (uVar2 < (uint)pWVar15.Length) {
							pSVar13._size = uVar2 + 1;
							pWVar15[(int)uVar2] = item;
							func_0x026009b8(pWVar15.m_Items + (int)uVar2,item);
						}
						else {
							pMVar12 = *(MethodInfo **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(pSVar13,item, pMVar12);
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_Dispose__);
				pSVar13 = this.scratch;
				if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_PartyChannel_<>c.__9__65_0;
				if (__this_00 == null) {
					if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Network_PartyChannel_<>c.__9;
					__this_00 =  func_0x02600c80(System_Comparison<PartyMember>_TypeInfo);
					System_Comparison<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Network_PartyChannel_<>c_<Rebuild>b__65_0__, 0x0);
					ppSVar11 = &Wardraft_Network_PartyChannel_<>c.__9__65_0;
					*ppSVar11 = __this_00;
					func_0x026009b8(ppSVar11,__this_00);
				}
				if (pSVar13 != null) {
					pMVar12 = Method_System_Collections_Generic_List<PartyMember>_Sort__;
					System_Collections_Generic_List<object>.Sort(pSVar13, __this_00, Method_System_Collections_Generic_List<PartyMember>_Sort__);
					pPVar16 = pPVar18.customProperties;
					pSVar13 = this.scratch;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"L",pMVar12);
					iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"LO",pMVar12);
					bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"M",pMVar12);
					if (1 < bVar7) {
						bVar7 = 2;
					}
					matchSession = Wardraft_Network_PartyChannel.Str(pPVar16,"S",pMVar12);
					matchMode = Wardraft_Network_PartyChannel.Byte(pPVar16,"SM",pMVar12);
					if (1 < matchMode) {
						matchMode = 2;
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					Wardraft_CargoPlane_Party.SetState(pSVar13,pSVar9,iVar8,bVar7,matchSession,matchMode);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private PartyMember Pool(int i)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Wardraft_CargoPlane_PartyMember_o *__this_00;
		Wardraft_CargoPlane_PartyMember_array *pWVar3;
		System_Collections_Generic_List_PartyMember__o *__this_01;

		__this_01 = this.pool;
		while (__this_01 != null) {
			if (i < __this_01._size) {
				if ((uint)__this_01._size <= (uint)i) {
					FUN_04b71db8(0,i,Method_System_Collections_Generic_List<PartyMember>_get_Item__);
				}
				pWVar3 = __this_01._items;
				if (pWVar3 != null) {
					if ((uint)i < (uint)pWVar3.Length) {
						return pWVar3[i];
					}
					ThrowIndexOutOfRangeException();
				}
				ThrowNullReferenceException();
			}
			__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
			Wardraft_CargoPlane_PartyMember.ctor(__this_00);
			pMVar2 = Method_System_Collections_Generic_List<PartyMember>_Add__;
			pWVar3 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pWVar3 == null) break;
			uVar1 = __this_01._size;
			if (uVar1 < (uint)pWVar3.Length) {
				__this_01._size = uVar1 + 1;
				pWVar3[(int)uVar1] = __this_00;
				func_0x026009b8(pWVar3.m_Items + (int)uVar1,__this_00);
			}
			else {
				System_Collections_Generic_List<object>.AddWithResize(__this_01,__this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
			}
			__this_01 = this.pool;
		}
		ThrowNullReferenceException();
	}

	private static string Str(PhotonHashtable h, string k)
	{
		bool bVar1;
		System_String_o *pSStack_28;

		pSStack_28 = 0x0;
		if ((((h == null) || (bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(h, k,(Il2CppObject **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__), !bVar1)) || (pSStack_28 == null)) || (pSStack_28.klass != string_TypeInfo)) {
			pSStack_28 = "";
		}
		return pSStack_28;
	}

	private static byte Byte(PhotonHashtable h, string k)
	{
		bool bVar1;
		byte *pbVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((h != null) && (bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(h, k,&pIStack_28,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__), bVar1)) {
			if (pIStack_28 == null) {
				return 0;
			}
			if (pIStack_28.klass == byte_TypeInfo) {
				pbVar2 = (byte *)func_0x02600b78();
				return *pbVar2;
			}
		}
		return 0;
	}

	private static int Int(PhotonHashtable h, string k)
	{
		bool bVar1;
		int *piVar2;
		Il2CppObject *pIStack_28;

		pIStack_28 = 0x0;
		if ((h != null) && (bVar1 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(h, k,&pIStack_28,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__), bVar1)) {
			if (pIStack_28 == null) {
				return 0;
			}
			if (pIStack_28.klass == int_TypeInfo) {
				piVar2 = (int *)func_0x02600b78();
				return *piVar2;
			}
		}
		return 0;
	}

	public void OnConnected()
	{
		return;
	}

	public void OnConnectedToMaster()
	{
		bool bVar1;
		Photon_Realtime_RoomOptions_o *__this_00;
		long lVar2;
		Photon_Client_PhotonHashtable_o *__this_01;
		Il2CppObject *pIVar3;
		System_String_o *pSVar4;
		Photon_Realtime_EnterRoomArgs_o *__this_02;
		MethodInfo *extraout_x1;
		int iVar5;
		Photon_Realtime_RealtimeClient_o *__this_03;
		float fVar6;
		float fVar7;
		undefined1 auStack_6c [4];
		undefined1 auStack_68 [4];
		undefined4 uStack_64;

		if ((0 < this.want._stringLength) && (this.paused == false)) {
			__this_00 =  func_0x02600c80(Photon_Realtime_RoomOptions_TypeInfo,method);
			Photon_Realtime_RoomOptions.ctor(__this_00);
			if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = Wardraft_Network_PartyChannel.TestCapacity;
			if (iVar5 < 1) {
				iVar5 = 10;
			}
			else if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				iVar5 = Wardraft_Network_PartyChannel.TestCapacity;
			}
			if (__this_00 != null) {
				*(int *)(__this_00 + 0x14) = iVar5;
				__this_00[0x10] = (Photon_Realtime_RoomOptions_o)0x0;
				*(undefined8 *)(__this_00 + 0x18) = 0;
				__this_00[0x42] = (Photon_Realtime_RoomOptions_o)0x0;
				__this_00[0x20] = (Photon_Realtime_RoomOptions_o)0x1;
				lVar2 = func_0x02600adc(string___TypeInfo,1);
				if (lVar2 != 0) {
					*(System_String_o **)(lVar2 + 0x20) = "FusionPlugin21";
					func_0x026009b8();
					*(long *)(__this_00 + 0x38) = lVar2;
					func_0x026009b8(__this_00 + 0x38,lVar2);
					__this_01 =  func_0x02600c80(Photon_Client_PhotonHashtable_TypeInfo);
					Photon_Client_PhotonHashtable.ctor(__this_01);
					if (__this_01 != null) {
						System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "L","",  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
						uStack_64 = 0;
						pIVar3 = func_0x02600b74(int_TypeInfo,&uStack_64);
						System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "LO",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
						auStack_68[0] = 0;
						pIVar3 = func_0x02600b74(byte_TypeInfo,auStack_68);
						System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "M",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
						System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "S","",  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
						auStack_6c[0] = 0;
						pIVar3 = func_0x02600b74(byte_TypeInfo,auStack_6c);
						System_Collections_Generic_Dictionary<object,_object>.Add(__this_01, "SM",pIVar3,  Method_System_Collections_Generic_Dictionary<object,_object>_Add__);
						*(Photon_Client_PhotonHashtable_o **)(__this_00 + 0x28) = __this_01;
						func_0x026009b8(__this_00 + 0x28,__this_01);
						if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar4 = UnityEngine_Application.get_version();
						pSVar4 = System_String.Concat("WDPARTY_",pSVar4,"_",this.want);
						__this_03 = this.client;
						__this_02 =  func_0x02600c80(Photon_Realtime_EnterRoomArgs_TypeInfo);
						Photon_Realtime_EnterRoomArgs.ctor(__this_02);
						if (__this_02 != null) {
							__this_02.RoomName = pSVar4;
							func_0x026009b8(&__this_02.RoomName,pSVar4);
							__this_02.RoomOptions = __this_00;
							func_0x026009b8(&__this_02.RoomOptions,__this_00);
							if (__this_03 != null) {
								bVar1 = Photon_Realtime_RealtimeClient.OpJoinOrCreateRoom(__this_03,__this_02);
								fVar6 = UnityEngine_Time.get_unscaledTime();
								fVar7 = 8.0;
								if (!bVar1) {
									iVar5 = this.failures + 1;
									fVar7 = (float)iVar5 * 1.5;
									if (30.0 < fVar7) {
										fVar7 = 30.0;
									}
									this.failures = iVar5;
								}
								this.retryAt = fVar6 + fVar7;
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void OnDisconnected(DisconnectCause cause)
	{
		int iVar1;
		bool bVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_String_o **ppSVar4;
		float fVar5;
		float fVar6;
		Photon_Realtime_DisconnectCause_c *pPStack_68;
		undefined8 uStack_60;
		int iStack_58;

		ppSVar4 = &this.inRoomFor;
		if (*ppSVar4 != null) {
			if (0 < (*ppSVar4)._stringLength) {
				pPStack_68 = CONCAT44(pPStack_68._4_4_,cause);
				arg0 = func_0x02600b74(Photon_Realtime_DisconnectCause_TypeInfo,&pPStack_68);
				method = 0x0;
				pSVar3 = System_String.Format("[Party] channel disconnected ({0})",arg0);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar3);
			}
			pPStack_68 = Photon_Realtime_DisconnectCause_TypeInfo;
			uStack_60 = 0xffffffffffffffff;
			iStack_58 = cause;
			pSVar3 = System_Enum.ToString(&pPStack_68);
			method_00 = extraout_x1;
			if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_PhotonAuth_TypeInfo);
				method_00 = extraout_x1_00;
			}
			bVar2 = Wardraft_Network_PhotonAuth.IsAuthRefusal(pSVar3,method_00);
			if (bVar2) {
				pPStack_68 = Photon_Realtime_DisconnectCause_TypeInfo;
				uStack_60 = 0xffffffffffffffff;
				iStack_58 = cause;
				pSVar3 = System_Enum.ToString(&pPStack_68);
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Network_PhotonAuth_TypeInfo);
				}
				Wardraft_Network_PhotonAuth.NoteRefusal("FUSION_AUTH party channel",pSVar3,method);
			}
			*ppSVar4 = "";
			func_0x026009b8(ppSVar4);
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party.Clear();
			if (this.want != null) {
				if ((0 < this.want._stringLength) && (this.paused == false)) {
					fVar5 = UnityEngine_Time.get_unscaledTime();
					iVar1 = this.failures + 1;
					fVar6 = (float)iVar1 * 1.5;
					if (30.0 < fVar6) {
						fVar6 = 30.0;
					}
					this.failures = iVar1;
					this.retryAt = fVar5 + fVar6;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void OnRegionListReceived(RegionHandler regionHandler)
	{
		return;
	}

	public void OnCustomAuthenticationResponse(Dictionary<string, object> data)
	{
		return;
	}

	public void OnCustomAuthenticationFailed(string debugMessage)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_Network_PartyChannel._LastError_k__BackingField;
		*ppSVar4 = debugMessage;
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

	public void OnJoinedLobby()
	{
		return;
	}

	public void OnLeftLobby()
	{
		return;
	}

	public void OnRoomListUpdate(List<RoomInfo> roomList)
	{
		return;
	}

	public void OnLobbyStatisticsUpdate(List<TypedLobbyInfo> lobbyStatistics)
	{
		return;
	}

	public void OnFriendListUpdate(List<FriendInfo> friendList)
	{
		return;
	}

	public void OnCreatedRoom()
	{
		return;
	}

	public void OnCreateRoomFailed(short returnCode, string message)
	{
		int iVar1;
		System_String_o **ppSVar2;
		ulong uVar3;
		ulong extraout_x1;
		ulong extraout_x1_00;
		float fVar4;
		float fVar5;

		uVar3 = (ulong)(ushort)returnCode;
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_00;
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar2 = &Wardraft_Network_PartyChannel._LastError_k__BackingField;
		*ppSVar2 = message;
		func_0x026009b8(ppSVar2,message);
		fVar4 = UnityEngine_Time.get_unscaledTime();
		iVar1 = this.failures + 1;
		fVar5 = (float)iVar1 * 1.5;
		if (30.0 < fVar5) {
			fVar5 = 30.0;
		}
		this.failures = iVar1;
		this.retryAt = fVar4 + fVar5;
		return;
	}

	public void OnJoinedRoom()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		System_String_o *a;
		Photon_Realtime_RealtimeClient_o *pPVar4;
		Wardraft_CargoPlane_PartyMember_o *__this_00;
		Photon_Client_PhotonHashtable_o *changedProps;
		Il2CppObject *arg2;
		Photon_Realtime_Player_o *targetPlayer;
		MethodInfo *method_00;
		Photon_Realtime_Room_o *pPVar5;
		Photon_Realtime_Player_o *pPVar6;
		System_String_o *pSVar7;
		int iStack_38;
		int iStack_34;

		if (this.client != null) {
			pPVar5 = this.client._CurrentRoom_k__BackingField;
			ppSVar1 = &"";
			if (pPVar5 != null) {
				ppSVar1 = &pPVar5.name;
			}
			pSVar7 = *ppSVar1;
			if (pSVar7 != null) {
				iVar3 = System_String.LastIndexOf(pSVar7,0x5f);
				a = "";
				if (-1 < iVar3) {
					a = System_String.Substring(pSVar7,iVar3 + 1);
				}
				method_00 = 0x0;
				bVar2 = System_String.op_Inequality(a,this.want);
				if (bVar2) {
					pPVar4 = this.client;
					if (pPVar4 != null) {
						(*(pPVar4.klass.vtable)._19_OpLeaveRoom.methodPtr) (pPVar4,0,(pPVar4.klass.vtable)._19_OpLeaveRoom.method);
						return;
					}
				}
				else {
					this.inRoomFor = a;
					func_0x026009b8(&this.inRoomFor,a);
					this.lastInFor = a;
					this.failures = 0;
					func_0x026009b8(&this.lastInFor,a);
					this.fullRetries = 0;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar3 = Wardraft_Network_PartyChannel._Joins_k__BackingField;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_PartyChannel._Joins_k__BackingField = iVar3 + 1;
					__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
					Wardraft_CargoPlane_PartyMember.ctor(__this_00);
					Wardraft_CargoPlane_PartyDriver.Fill(__this_00);
					Wardraft_Network_PartyChannel.PublishLocal(this,__this_00,method_00);
					if ((this.client != null) && (pPVar6 = this.client.LocalPlayer, pPVar6 != null)) {
						iStack_34 = pPVar6.actorNumber;
						changedProps = func_0x02600b74(int_TypeInfo,&iStack_34);
						if ((this.client != null) && (pPVar5 = this.client._CurrentRoom_k__BackingField, pPVar5 != null)) {
							iStack_38 = Photon_Realtime_Room.get_PlayerCount(pPVar5);
							arg2 = func_0x02600b74(int_TypeInfo,&iStack_38);
							pSVar7 = System_String.Format("[Party] in channel '{0}' as #{1} ({2} members)",a,changedProps,arg2);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar7);
							Wardraft_Network_PartyChannel.Rebuild(this,targetPlayer,changedProps,arg2);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void OnJoinRoomFailed(short returnCode, string message)
	{
		int iVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		Il2CppObject *pIVar4;
		System_String_o *pSVar5;
		System_Object_array *args;
		long lVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		float afStack_58 [2];
		int iStack_48;
		short asStack_44 [2];

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar3 = &Wardraft_Network_PartyChannel._LastError_k__BackingField;
		*ppSVar3 = message;
		func_0x026009b8(ppSVar3,message);
		asStack_44[0] = returnCode;
		pIVar4 = func_0x02600b74(short_TypeInfo,asStack_44);
		pSVar5 = System_String.Format("[Party] channel join failed ({0}: {1})",pIVar4,message);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.LogWarning(pSVar5);
		fVar8 = UnityEngine_Time.get_unscaledTime();
		iVar1 = this.failures + 1;
		fVar9 = (float)iVar1 * 1.5;
		if (30.0 < fVar9) {
			fVar9 = 30.0;
		}
		this.failures = iVar1;
		this.retryAt = fVar8 + fVar9;
		if (returnCode == 0x7ffd) {
			pSVar5 = this.want;
			if (pSVar5 == null) {
		LAB_027868f0:
				ThrowNullReferenceException();
			}
			if (0 < pSVar5._stringLength) {
				bVar2 = System_String.op_Equality(pSVar5,this.lastInFor);
				if ((bVar2) && (this.fullRetries < 4)) {
					this.fullRetries = this.fullRetries + 1;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar1 = Wardraft_Network_PartyChannel._GhostRetries_k__BackingField;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_PartyChannel._GhostRetries_k__BackingField = iVar1 + 1;
					args = func_0x02600adc(object___TypeInfo,4);
					if (args == null) goto LAB_027868f0;
					pSVar5 = this.want;
					if ((pSVar5 != null) && (lVar6 = func_0x02600b70(pSVar5,(((args.obj).klass)._1).element_class), lVar6 == 0)) {
		LAB_027868f8:
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pSVar5;
						func_0x026009b8(args.m_Items,pSVar5);
						iStack_48 = this.fullRetries;
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_48);
						if ((pIVar4 != null) && (lVar6 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027868f8;
						if (1 < (uint)args.Length) {
							args[1] = pIVar4;
							func_0x026009b8(args.m_Items + 1,pIVar4);
							afStack_58[1] = 5.60519e-45;
							pIVar4 = func_0x02600b74(int_TypeInfo,afStack_58 + 1);
							if ((pIVar4 != null) && (lVar6 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027868f8;
							if (2 < (uint)args.Length) {
								args[2] = pIVar4;
								func_0x026009b8(args.m_Items + 2,pIVar4);
								fVar8 = this.retryAt;
								afStack_58[0] = UnityEngine_Time.get_unscaledTime();
								afStack_58[0] = fVar8 - afStack_58[0];
								if (afStack_58[0] <= 0.0) {
									afStack_58[0] = 0.0;
								}
								pIVar4 = func_0x02600b74(float_TypeInfo,afStack_58);
								if ((pIVar4 != null) && (lVar6 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar6 == 0)) goto LAB_027868f8;
								if (3 < (uint)args.Length) {
									args[3] = pIVar4;
									func_0x026009b8(args.m_Items + 3,pIVar4);
									pSVar5 = System_String.Format("[Party] channel '{0}' full right after we were in it (our dropped connection may still hold a seat): retry {1}/{2} in {3:F1} s.",args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.Log(pSVar5);
									return;
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Network_PartyChannel._FullRefusals_k__BackingField;
				if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_PartyChannel._FullRefusals_k__BackingField = iVar1 + 1;
				pSVar5 = this.want;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party.RaiseCodeFull(pSVar5);
			}
		}
		return;
	}

	[CompilerGenerated]
	public static int get_FullRefusals()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._FullRefusals_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_FullRefusals(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		Wardraft_Network_PartyChannel._FullRefusals_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_GhostRetries()
	{
		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Network_PartyChannel._GhostRetries_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_GhostRetries(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_PartyChannel_TypeInfo,method);
		}
		Wardraft_Network_PartyChannel._GhostRetries_k__BackingField = value;
		return;
	}

	public void OnJoinRandomFailed(short returnCode, string message)
	{
		return;
	}

	public void OnLeftRoom()
	{
		int iVar1;
		System_String_o **ppSVar2;
		Wardraft_CargoPlane_Party_c *pWVar3;
		Wardraft_CargoPlane_Party_StaticFields *pWVar4;
		Wardraft_CargoPlane_PartyMember_o **ppWVar5;
		System_Collections_Generic_List_PartyMember__o *pSVar6;
		System_String_o *pSVar7;

		this.inRoomFor = "";
		func_0x026009b8(&this.inRoomFor);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar6 = Wardraft_CargoPlane_Party.Members;
		if (pSVar6 != null) {
			if (pSVar6._size == 0) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar7 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				if (pSVar7 == null) goto LAB_02cb582c;
				if (pSVar7._stringLength == 0) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar7 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
					if (pSVar7 == null) goto LAB_02cb582c;
					if (pSVar7._stringLength == 0) {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 0) {
							return;
						}
					}
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_CargoPlane_Party.Members;
			if (pSVar6 != null) {
				iVar1 = pSVar6._size;
				pSVar6._size = 0;
				pSVar6._version = pSVar6._version + 1;
				if (0 < iVar1) {
					System_Array.Clear(pSVar6._items,0,iVar1);
				}
				pSVar7 = "";
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar2 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
				*ppSVar2 = pSVar7;
				func_0x026009b8(ppSVar2,pSVar7);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = 0;
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				pWVar3.static_fields._Mode_k__BackingField = 0;
				pSVar7 = "";
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar2 = &pWVar3.static_fields._MatchSession_k__BackingField;
				*ppSVar2 = pSVar7;
				func_0x026009b8(ppSVar2,pSVar7);
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
				Wardraft_CargoPlane_Party._MatchMode_k__BackingField = 0;
				pSVar7 = "";
				if ((pWVar3._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
				}
				ppSVar2 = &pWVar3.static_fields._RecordedMatch_k__BackingField;
				*ppSVar2 = pSVar7;
				func_0x026009b8(ppSVar2,pSVar7);
				pWVar4 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
				ppWVar5 = &pWVar4.othersInMember;
				*ppWVar5 = 0x0;
				pWVar4.othersIn = false;
				func_0x026009b8(ppWVar5,0);
				Wardraft_CargoPlane_Party.lastLeader = "";
				func_0x026009b8();
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_CargoPlane_Party._Version_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party._Version_k__BackingField = iVar1 + 1;
				return;
			}
		}
		LAB_02cb582c:
		ThrowNullReferenceException();
	}

	public void OnPlayerEnteredRoom(Player newPlayer)
	{
		Il2CppClass *pIVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		byte matchMode;
		int iVar8;
		Wardraft_CargoPlane_PartyMember_o *item;
		System_String_o *pSVar9;
		char *pcVar10;
		System_Comparison_PartyMember__o **ppSVar11;
		System_String_o *matchSession;
		MethodInfo *pMVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		Il2CppClass *pIVar14;
		Wardraft_CargoPlane_PartyMember_array *pWVar15;
		Photon_Client_PhotonHashtable_o *pPVar16;
		System_Comparison_PartyMember__o *__this_00;
		System_String_o **ppSVar17;
		Wardraft_Network_PartyChannel___c_o *object;
		Photon_Realtime_Room_o *pPVar18;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		undefined8 *puStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		puStack_98 = (undefined8 *)0x0;
		if ((this.client == null) || (bVar5 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), !bVar5))
		{
			return;
		}
		if ((this.client != null) && (pSVar13 = this.scratch, pSVar13 != null))
		{
			uVar2 = pSVar13._size;
			pMVar12 = (ulong)uVar2;
			pPVar18 = this.client._CurrentRoom_k__BackingField;
			pSVar13._size = 0;
			pSVar13._version = pSVar13._version + 1;
			if (0 < (int)uVar2) {
				System_Array.Clear(pSVar13._items,0,uVar2);
			}
			if ((pPVar18 != null) && (pPVar18.players != null)) {
				System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c0,pPVar18.players, Method_System_Collections_Generic_Dictionary<int,_Player>_GetEnumerator__);
				bVar5 = false;
				SStack_90._version = SStack_c0._version;
				SStack_90._index = SStack_c0._index;
				SStack_90._dictionary = SStack_c0._dictionary;
				SStack_90._current.value = SStack_c0._current.value;
				SStack_90._current.key = SStack_c0._current.key;
				SStack_90._getEnumeratorRetType = SStack_c0._getEnumeratorRetType;
				SStack_90._36_4_ = SStack_c0._36_4_;
				while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_MoveNext__), pIVar4 = SStack_90._current.value, bVar6) {
					if (SStack_90._current.value != null) {
						pPVar16 = SStack_90._current.value[3].monitor;
						item = Wardraft_Network_PartyChannel.Pool(this,this.scratch._size,pMVar12);
						item.order = *(int *)&pIVar4[1].monitor;
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"u",pMVar12);
						ppSVar17 = &item.uid;
						*ppSVar17 = pSVar9;
						func_0x026009b8(ppSVar17);
						if ((*ppSVar17)._stringLength == 0) {
							pIVar14 = pIVar4[2].klass;
							pIVar1 = "";
							if (pIVar14 != null) {
								pIVar1 = pIVar14;
							}
							*ppSVar17 = pIVar1;
							func_0x026009b8(ppSVar17);
						}
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"n",pMVar12);
						item.name = pSVar9;
						func_0x026009b8();
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"s",pMVar12);
						item.status = bVar7;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"m",pMVar12);
						item.mode = bVar7;
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"x",pMVar12);
						item.session = pSVar9;
						func_0x026009b8();
						if (pPVar16 == null) {
							bVar7 = 0;
						}
						else {
							pMVar12 = &puStack_98;
							bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pPVar16, "j",(Il2CppObject **)pMVar12,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__);
							if (((bVar6) && (puStack_98 != (undefined8 *)0x0)) && (*puStack_98 == bool_TypeInfo)) {
								pcVar10 = (char *)func_0x02600b78();
								bVar5 = *pcVar10 != '\0';
								bVar7 = 1;
							}
							else {
								bVar7 = 0;
							}
						}
						item.matchJoinable = (bool)(bVar5 & bVar7);
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"a",pMVar12);
						item.matchAlive = iVar8;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"p",pMVar12);
						item.matchPhase = bVar7;
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"t",pMVar12);
						item.matchSecondsLeft = iVar8;
						pMVar3 = Method_System_Collections_Generic_List<PartyMember>_Add__;
						pSVar13 = this.scratch;
						pWVar15 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						uVar2 = pSVar13._size;
						if (uVar2 < (uint)pWVar15.Length) {
							pSVar13._size = uVar2 + 1;
							pWVar15[(int)uVar2] = item;
							func_0x026009b8(pWVar15.m_Items + (int)uVar2,item);
						}
						else {
							pMVar12 = *(MethodInfo **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(pSVar13,item, pMVar12);
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_Dispose__);
				pSVar13 = this.scratch;
				if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_PartyChannel_<>c.__9__65_0;
				if (__this_00 == null) {
					if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Network_PartyChannel_<>c.__9;
					__this_00 =  func_0x02600c80(System_Comparison<PartyMember>_TypeInfo);
					System_Comparison<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Network_PartyChannel_<>c_<Rebuild>b__65_0__, 0x0);
					ppSVar11 = &Wardraft_Network_PartyChannel_<>c.__9__65_0;
					*ppSVar11 = __this_00;
					func_0x026009b8(ppSVar11,__this_00);
				}
				if (pSVar13 != null) {
					pMVar12 = Method_System_Collections_Generic_List<PartyMember>_Sort__;
					System_Collections_Generic_List<object>.Sort(pSVar13, __this_00, Method_System_Collections_Generic_List<PartyMember>_Sort__);
					pPVar16 = pPVar18.customProperties;
					pSVar13 = this.scratch;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"L",pMVar12);
					iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"LO",pMVar12);
					bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"M",pMVar12);
					if (1 < bVar7) {
						bVar7 = 2;
					}
					matchSession = Wardraft_Network_PartyChannel.Str(pPVar16,"S",pMVar12);
					matchMode = Wardraft_Network_PartyChannel.Byte(pPVar16,"SM",pMVar12);
					if (1 < matchMode) {
						matchMode = 2;
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					Wardraft_CargoPlane_Party.SetState(pSVar13,pSVar9,iVar8,bVar7,matchSession,matchMode);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void OnPlayerLeftRoom(Player otherPlayer)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		Wardraft_CargoPlane_PartyMember_o *pWVar7;
		Photon_Realtime_Player_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_Party_StaticFields *pWVar8;
		long lVar9;
		ulong uVar10;
		float *pfVar11;
		int *piVar12;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar13;
		System_Func_string__bool__o *pSVar14;
		System_String_o *pSVar15;
		float fVar16;
		float fVar17;
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];

		Wardraft_Network_PartyChannel.Rebuild(this,otherPlayer,method,in_x3);
		fVar16 = UnityEngine_Time.get_unscaledTime();
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Party.get_Synced(pWVar4);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		if (pWVar8.Transport == null) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		}
		if (pWVar8.Members == null) goto LAB_02cb6b80;
		if (pWVar8.Members._size == 0) {
			return;
		}
		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(pWVar4);
		pWVar13 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar13 == null) goto LAB_02cb6b80;
		lVar9 = *(long *)pWVar13;
		uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
		if (uVar10 != 0) {
			piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 3) * 0x10 + 0x138);
					goto LAB_02cb6648;
				}
				uVar10 = uVar10 - 1;
				piVar12 = piVar12 + 4;
			} while (uVar10 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,3);
		LAB_02cb6648:
		auVar18 = (*(code *)*puVar6)(pWVar13,puVar6[1]);
		method_00 = auVar18._8_8_;
		if ((auVar18._0_8_ & 1) == 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Player_PlayerIdentity.get_Uid();
			bVar3 = System_String.op_Equality(pSVar5,pSVar15);
			if (!bVar3) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_CargoPlane_Party.UidExcluded;
			if (pSVar14 == null) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar14 = Wardraft_CargoPlane_Party.UidExcluded;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar14 == null) goto LAB_02cb6b80;
			auVar19 = (*(code *)pSVar14.invoke_impl) (pSVar14.method_code, Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField,pSVar14.method);
			method_00 = auVar19._8_8_;
			if ((auVar19._0_8_ & 1) == 0) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pWVar7 = Wardraft_CargoPlane_Party.Find(pSVar5,method_00);
		if (pWVar7 != null) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField);
			if (!bVar3) {
				iVar1 = pWVar7.order;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar1 == Wardraft_CargoPlane_Party. _RecordedLeaderOrder_k__BackingField) goto LAB_02cb68ac;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_CargoPlane_Party.Transport;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar13 == null) goto LAB_02cb6b80;
			lVar9 = *(long *)pWVar13;
			iVar1 = pWVar7.order;
			pSVar15 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 5) * 0x10 + 0x138);
						goto LAB_02cb6894;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,5);
		LAB_02cb6894:
			(*(code *)*puVar6)(pWVar13,pSVar15,pSVar5,iVar1,puVar6[1]);
		}
		LAB_02cb68ac:
		if ((auVar18._0_8_ & 1) == 0) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		if (pSVar5 == null) {
		LAB_02cb6b80:
			ThrowNullReferenceException();
		}
		if (pSVar5._stringLength != 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Equality(pSVar5,Wardraft_CargoPlane_Party. _MatchSession_k__BackingField);
			if (!bVar3) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					fVar17 = pWVar8.orphanSince;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
						pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					}
					pfVar11 = &pWVar8.orphanSince;
				}
				else {
					pfVar11 = &Wardraft_CargoPlane_Party.orphanSince;
					fVar17 = *pfVar11;
				}
				if (fVar17 < 0.0) {
					*pfVar11 = fVar16;
					return;
				}
				if (fVar16 - *pfVar11 <= 4.0) {
					return;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pWVar13 = Wardraft_CargoPlane_Party.Transport;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar15 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				if (pWVar13 == null) goto LAB_02cb6b80;
				lVar9 = *(long *)pWVar13;
				bVar2 = Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 7) * 0x10 + 0x138);
							goto LAB_02cb6b3c;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb6b3c:
				(*(code *)*puVar6)(pWVar13,pSVar5,pSVar15,bVar2,puVar6[1]);
				goto LAB_02cb6b58;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		LAB_02cb6b58:
		Wardraft_CargoPlane_Party.orphanSince = -1.0;
		return;
	}

	public void OnRoomPropertiesUpdate(PhotonHashtable propertiesThatChanged)
	{
		Il2CppClass *pIVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		byte matchMode;
		int iVar8;
		Wardraft_CargoPlane_PartyMember_o *item;
		System_String_o *pSVar9;
		char *pcVar10;
		System_Comparison_PartyMember__o **ppSVar11;
		System_String_o *matchSession;
		MethodInfo *pMVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		Il2CppClass *pIVar14;
		Wardraft_CargoPlane_PartyMember_array *pWVar15;
		Photon_Client_PhotonHashtable_o *pPVar16;
		System_Comparison_PartyMember__o *__this_00;
		System_String_o **ppSVar17;
		Wardraft_Network_PartyChannel___c_o *object;
		Photon_Realtime_Room_o *pPVar18;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		undefined8 *puStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		puStack_98 = (undefined8 *)0x0;
		if ((this.client == null) || (bVar5 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), !bVar5))
		{
			return;
		}
		if ((this.client != null) && (pSVar13 = this.scratch, pSVar13 != null))
		{
			uVar2 = pSVar13._size;
			pMVar12 = (ulong)uVar2;
			pPVar18 = this.client._CurrentRoom_k__BackingField;
			pSVar13._size = 0;
			pSVar13._version = pSVar13._version + 1;
			if (0 < (int)uVar2) {
				System_Array.Clear(pSVar13._items,0,uVar2);
			}
			if ((pPVar18 != null) && (pPVar18.players != null)) {
				System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c0,pPVar18.players, Method_System_Collections_Generic_Dictionary<int,_Player>_GetEnumerator__);
				bVar5 = false;
				SStack_90._version = SStack_c0._version;
				SStack_90._index = SStack_c0._index;
				SStack_90._dictionary = SStack_c0._dictionary;
				SStack_90._current.value = SStack_c0._current.value;
				SStack_90._current.key = SStack_c0._current.key;
				SStack_90._getEnumeratorRetType = SStack_c0._getEnumeratorRetType;
				SStack_90._36_4_ = SStack_c0._36_4_;
				while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_MoveNext__), pIVar4 = SStack_90._current.value, bVar6) {
					if (SStack_90._current.value != null) {
						pPVar16 = SStack_90._current.value[3].monitor;
						item = Wardraft_Network_PartyChannel.Pool(this,this.scratch._size,pMVar12);
						item.order = *(int *)&pIVar4[1].monitor;
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"u",pMVar12);
						ppSVar17 = &item.uid;
						*ppSVar17 = pSVar9;
						func_0x026009b8(ppSVar17);
						if ((*ppSVar17)._stringLength == 0) {
							pIVar14 = pIVar4[2].klass;
							pIVar1 = "";
							if (pIVar14 != null) {
								pIVar1 = pIVar14;
							}
							*ppSVar17 = pIVar1;
							func_0x026009b8(ppSVar17);
						}
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"n",pMVar12);
						item.name = pSVar9;
						func_0x026009b8();
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"s",pMVar12);
						item.status = bVar7;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"m",pMVar12);
						item.mode = bVar7;
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"x",pMVar12);
						item.session = pSVar9;
						func_0x026009b8();
						if (pPVar16 == null) {
							bVar7 = 0;
						}
						else {
							pMVar12 = &puStack_98;
							bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pPVar16, "j",(Il2CppObject **)pMVar12,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__);
							if (((bVar6) && (puStack_98 != (undefined8 *)0x0)) && (*puStack_98 == bool_TypeInfo)) {
								pcVar10 = (char *)func_0x02600b78();
								bVar5 = *pcVar10 != '\0';
								bVar7 = 1;
							}
							else {
								bVar7 = 0;
							}
						}
						item.matchJoinable = (bool)(bVar5 & bVar7);
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"a",pMVar12);
						item.matchAlive = iVar8;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"p",pMVar12);
						item.matchPhase = bVar7;
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"t",pMVar12);
						item.matchSecondsLeft = iVar8;
						pMVar3 = Method_System_Collections_Generic_List<PartyMember>_Add__;
						pSVar13 = this.scratch;
						pWVar15 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						uVar2 = pSVar13._size;
						if (uVar2 < (uint)pWVar15.Length) {
							pSVar13._size = uVar2 + 1;
							pWVar15[(int)uVar2] = item;
							func_0x026009b8(pWVar15.m_Items + (int)uVar2,item);
						}
						else {
							pMVar12 = *(MethodInfo **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(pSVar13,item, pMVar12);
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_Dispose__);
				pSVar13 = this.scratch;
				if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_PartyChannel_<>c.__9__65_0;
				if (__this_00 == null) {
					if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Network_PartyChannel_<>c.__9;
					__this_00 =  func_0x02600c80(System_Comparison<PartyMember>_TypeInfo);
					System_Comparison<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Network_PartyChannel_<>c_<Rebuild>b__65_0__, 0x0);
					ppSVar11 = &Wardraft_Network_PartyChannel_<>c.__9__65_0;
					*ppSVar11 = __this_00;
					func_0x026009b8(ppSVar11,__this_00);
				}
				if (pSVar13 != null) {
					pMVar12 = Method_System_Collections_Generic_List<PartyMember>_Sort__;
					System_Collections_Generic_List<object>.Sort(pSVar13, __this_00, Method_System_Collections_Generic_List<PartyMember>_Sort__);
					pPVar16 = pPVar18.customProperties;
					pSVar13 = this.scratch;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"L",pMVar12);
					iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"LO",pMVar12);
					bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"M",pMVar12);
					if (1 < bVar7) {
						bVar7 = 2;
					}
					matchSession = Wardraft_Network_PartyChannel.Str(pPVar16,"S",pMVar12);
					matchMode = Wardraft_Network_PartyChannel.Byte(pPVar16,"SM",pMVar12);
					if (1 < matchMode) {
						matchMode = 2;
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					Wardraft_CargoPlane_Party.SetState(pSVar13,pSVar9,iVar8,bVar7,matchSession,matchMode);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void OnPlayerPropertiesUpdate(Player targetPlayer, PhotonHashtable changedProps)
	{
		Il2CppClass *pIVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		Il2CppObject *pIVar4;
		bool bVar5;
		bool bVar6;
		byte bVar7;
		byte matchMode;
		int iVar8;
		Wardraft_CargoPlane_PartyMember_o *item;
		System_String_o *pSVar9;
		char *pcVar10;
		System_Comparison_PartyMember__o **ppSVar11;
		System_String_o *matchSession;
		MethodInfo *pMVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		Il2CppClass *pIVar14;
		Wardraft_CargoPlane_PartyMember_array *pWVar15;
		Photon_Client_PhotonHashtable_o *pPVar16;
		System_Comparison_PartyMember__o *__this_00;
		System_String_o **ppSVar17;
		Wardraft_Network_PartyChannel___c_o *object;
		Photon_Realtime_Room_o *pPVar18;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_c0;
		undefined8 *puStack_98;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_90;

		SStack_90._getEnumeratorRetType = 0;
		SStack_90._36_4_ = 0;
		SStack_90._version = 0;
		SStack_90._index = 0;
		SStack_90._dictionary = 0x0;
		SStack_90._current.value = 0x0;
		SStack_90._current.key = 0x0;
		puStack_98 = (undefined8 *)0x0;
		if ((this.client == null) || (bVar5 = Photon_Realtime_RealtimeClient.get_InRoom(this.client), !bVar5))
		{
			return;
		}
		if ((this.client != null) && (pSVar13 = this.scratch, pSVar13 != null))
		{
			uVar2 = pSVar13._size;
			pMVar12 = (ulong)uVar2;
			pPVar18 = this.client._CurrentRoom_k__BackingField;
			pSVar13._size = 0;
			pSVar13._version = pSVar13._version + 1;
			if (0 < (int)uVar2) {
				System_Array.Clear(pSVar13._items,0,uVar2);
			}
			if ((pPVar18 != null) && (pPVar18.players != null)) {
				System_Collections_Generic_Dictionary<int,_object>.GetEnumerator(&SStack_c0,pPVar18.players, Method_System_Collections_Generic_Dictionary<int,_Player>_GetEnumerator__);
				bVar5 = false;
				SStack_90._version = SStack_c0._version;
				SStack_90._index = SStack_c0._index;
				SStack_90._dictionary = SStack_c0._dictionary;
				SStack_90._current.value = SStack_c0._current.value;
				SStack_90._current.key = SStack_c0._current.key;
				SStack_90._getEnumeratorRetType = SStack_c0._getEnumeratorRetType;
				SStack_90._36_4_ = SStack_c0._36_4_;
				while (bVar6 = System_Collections_Generic_Dictionary_Enumerator<int,_object>.MoveNext(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_MoveNext__), pIVar4 = SStack_90._current.value, bVar6) {
					if (SStack_90._current.value != null) {
						pPVar16 = SStack_90._current.value[3].monitor;
						item = Wardraft_Network_PartyChannel.Pool(this,this.scratch._size,pMVar12);
						item.order = *(int *)&pIVar4[1].monitor;
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"u",pMVar12);
						ppSVar17 = &item.uid;
						*ppSVar17 = pSVar9;
						func_0x026009b8(ppSVar17);
						if ((*ppSVar17)._stringLength == 0) {
							pIVar14 = pIVar4[2].klass;
							pIVar1 = "";
							if (pIVar14 != null) {
								pIVar1 = pIVar14;
							}
							*ppSVar17 = pIVar1;
							func_0x026009b8(ppSVar17);
						}
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"n",pMVar12);
						item.name = pSVar9;
						func_0x026009b8();
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"s",pMVar12);
						item.status = bVar7;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"m",pMVar12);
						item.mode = bVar7;
						pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"x",pMVar12);
						item.session = pSVar9;
						func_0x026009b8();
						if (pPVar16 == null) {
							bVar7 = 0;
						}
						else {
							pMVar12 = &puStack_98;
							bVar6 = System_Collections_Generic_Dictionary<object,_object>.TryGetValue(pPVar16, "j",(Il2CppObject **)pMVar12,  Method_System_Collections_Generic_Dictionary<object,_object>_TryGetValue__);
							if (((bVar6) && (puStack_98 != (undefined8 *)0x0)) && (*puStack_98 == bool_TypeInfo)) {
								pcVar10 = (char *)func_0x02600b78();
								bVar5 = *pcVar10 != '\0';
								bVar7 = 1;
							}
							else {
								bVar7 = 0;
							}
						}
						item.matchJoinable = (bool)(bVar5 & bVar7);
						if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"a",pMVar12);
						item.matchAlive = iVar8;
						bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"p",pMVar12);
						item.matchPhase = bVar7;
						iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"t",pMVar12);
						item.matchSecondsLeft = iVar8;
						pMVar3 = Method_System_Collections_Generic_List<PartyMember>_Add__;
						pSVar13 = this.scratch;
						pWVar15 = pSVar13._items;
						pSVar13._version = pSVar13._version + 1;
						uVar2 = pSVar13._size;
						if (uVar2 < (uint)pWVar15.Length) {
							pSVar13._size = uVar2 + 1;
							pWVar15[(int)uVar2] = item;
							func_0x026009b8(pWVar15.m_Items + (int)uVar2,item);
						}
						else {
							pMVar12 = *(MethodInfo **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70);
							System_Collections_Generic_List<object>.AddWithResize(pSVar13,item, pMVar12);
						}
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<int,_object>.Dispose(&SStack_90,  Method_System_Collections_Generic_Dictionary_Enumerator<int,_Player>_Dispose__);
				pSVar13 = this.scratch;
				if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_00 = Wardraft_Network_PartyChannel_<>c.__9__65_0;
				if (__this_00 == null) {
					if ((Wardraft_Network_PartyChannel_<>c_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					object = Wardraft_Network_PartyChannel_<>c.__9;
					__this_00 =  func_0x02600c80(System_Comparison<PartyMember>_TypeInfo);
					System_Comparison<object>.ctor(__this_00,object, (longlong)Method_Wardraft_Network_PartyChannel_<>c_<Rebuild>b__65_0__, 0x0);
					ppSVar11 = &Wardraft_Network_PartyChannel_<>c.__9__65_0;
					*ppSVar11 = __this_00;
					func_0x026009b8(ppSVar11,__this_00);
				}
				if (pSVar13 != null) {
					pMVar12 = Method_System_Collections_Generic_List<PartyMember>_Sort__;
					System_Collections_Generic_List<object>.Sort(pSVar13, __this_00, Method_System_Collections_Generic_List<PartyMember>_Sort__);
					pPVar16 = pPVar18.customProperties;
					pSVar13 = this.scratch;
					if ((Wardraft_Network_PartyChannel_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = Wardraft_Network_PartyChannel.Str(pPVar16,"L",pMVar12);
					iVar8 = Wardraft_Network_PartyChannel.Int(pPVar16,"LO",pMVar12);
					bVar7 = Wardraft_Network_PartyChannel.Byte(pPVar16,"M",pMVar12);
					if (1 < bVar7) {
						bVar7 = 2;
					}
					matchSession = Wardraft_Network_PartyChannel.Str(pPVar16,"S",pMVar12);
					matchMode = Wardraft_Network_PartyChannel.Byte(pPVar16,"SM",pMVar12);
					if (1 < matchMode) {
						matchMode = 2;
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					Wardraft_CargoPlane_Party.SetState(pSVar13,pSVar9,iVar8,bVar7,matchSession,matchMode);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void OnMasterClientSwitched(Player newMasterClient)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		Wardraft_CargoPlane_PartyMember_o *pWVar7;
		Photon_Realtime_Player_o *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *in_x3;
		Wardraft_CargoPlane_Party_StaticFields *pWVar8;
		long lVar9;
		ulong uVar10;
		float *pfVar11;
		int *piVar12;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar13;
		System_Func_string__bool__o *pSVar14;
		System_String_o *pSVar15;
		float fVar16;
		float fVar17;
		undefined1 auVar18 [16];
		undefined1 auVar19 [16];

		Wardraft_Network_PartyChannel.Rebuild(this,newMasterClient,method,in_x3);
		fVar16 = UnityEngine_Time.get_unscaledTime();
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Party.get_Synced(pWVar4);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		if (pWVar8.Transport == null) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		}
		if (pWVar8.Members == null) goto LAB_02cb6b80;
		if (pWVar8.Members._size == 0) {
			return;
		}
		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(pWVar4);
		pWVar13 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar13 == null) goto LAB_02cb6b80;
		lVar9 = *(long *)pWVar13;
		uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
		if (uVar10 != 0) {
			piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 3) * 0x10 + 0x138);
					goto LAB_02cb6648;
				}
				uVar10 = uVar10 - 1;
				piVar12 = piVar12 + 4;
			} while (uVar10 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,3);
		LAB_02cb6648:
		auVar18 = (*(code *)*puVar6)(pWVar13,puVar6[1]);
		method_00 = auVar18._8_8_;
		if ((auVar18._0_8_ & 1) == 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar15 = Wardraft_Player_PlayerIdentity.get_Uid();
			bVar3 = System_String.op_Equality(pSVar5,pSVar15);
			if (!bVar3) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_CargoPlane_Party.UidExcluded;
			if (pSVar14 == null) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar14 = Wardraft_CargoPlane_Party.UidExcluded;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar14 == null) goto LAB_02cb6b80;
			auVar19 = (*(code *)pSVar14.invoke_impl) (pSVar14.method_code, Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField,pSVar14.method);
			method_00 = auVar19._8_8_;
			if ((auVar19._0_8_ & 1) == 0) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_00;
		}
		pWVar7 = Wardraft_CargoPlane_Party.Find(pSVar5,method_00);
		if (pWVar7 != null) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField);
			if (!bVar3) {
				iVar1 = pWVar7.order;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (iVar1 == Wardraft_CargoPlane_Party. _RecordedLeaderOrder_k__BackingField) goto LAB_02cb68ac;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_CargoPlane_Party.Transport;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar13 == null) goto LAB_02cb6b80;
			lVar9 = *(long *)pWVar13;
			iVar1 = pWVar7.order;
			pSVar15 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 5) * 0x10 + 0x138);
						goto LAB_02cb6894;
					}
					uVar10 = uVar10 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar10 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,5);
		LAB_02cb6894:
			(*(code *)*puVar6)(pWVar13,pSVar15,pSVar5,iVar1,puVar6[1]);
		}
		LAB_02cb68ac:
		if ((auVar18._0_8_ & 1) == 0) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		if (pSVar5 == null) {
		LAB_02cb6b80:
			ThrowNullReferenceException();
		}
		if (pSVar5._stringLength != 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Equality(pSVar5,Wardraft_CargoPlane_Party. _MatchSession_k__BackingField);
			if (!bVar3) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					fVar17 = pWVar8.orphanSince;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
						pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					}
					pfVar11 = &pWVar8.orphanSince;
				}
				else {
					pfVar11 = &Wardraft_CargoPlane_Party.orphanSince;
					fVar17 = *pfVar11;
				}
				if (fVar17 < 0.0) {
					*pfVar11 = fVar16;
					return;
				}
				if (fVar16 - *pfVar11 <= 4.0) {
					return;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pWVar13 = Wardraft_CargoPlane_Party.Transport;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar5 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar15 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				if (pWVar13 == null) goto LAB_02cb6b80;
				lVar9 = *(long *)pWVar13;
				bVar2 = Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar12 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar12 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)(*piVar12 + 7) * 0x10 + 0x138);
							goto LAB_02cb6b3c;
						}
						uVar10 = uVar10 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb6b3c:
				(*(code *)*puVar6)(pWVar13,pSVar5,pSVar15,bVar2,puVar6[1]);
				goto LAB_02cb6b58;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		LAB_02cb6b58:
		Wardraft_CargoPlane_Party.orphanSince = -1.0;
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_PartyMember__o *pSVar1;
		Wardraft_Network_NetworkedPlayer_array *pWVar2;
		System_String_array *pSVar3;

		this.want = "";
		func_0x026009b8();
		this.inRoomFor = "";
		func_0x026009b8();
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1,0x10, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		this.scratch = pSVar1;
		func_0x026009b8(&this.scratch,pSVar1);
		this.lastInFor = "";
		func_0x026009b8();
		pWVar2 =  func_0x02600adc(Wardraft_Network_NetworkedPlayer___TypeInfo,0x20);
		this.linkPlayers = pWVar2;
		func_0x026009b8();
		pSVar3 = func_0x02600adc(string___TypeInfo,0x20);
		this.linkUids = pSVar3;
		func_0x026009b8();
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar1,0x10, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		this.pool = pSVar1;
		func_0x026009b8(&this.pool,pSVar1);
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

		ppSVar4 = &Wardraft_Network_PartyChannel._LastError_k__BackingField;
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

