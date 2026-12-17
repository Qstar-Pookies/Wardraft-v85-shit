// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private struct MatchDirector.SeenState // TypeDefIndex: 507
{
	// Fields
	public int hp; // 0x0
	public bool dead; // 0x4
	public float damagedAt; // 0x8
}

// Namespace: 
private sealed class MatchDirector.GrantJob // TypeDefIndex: 508
{
	// Fields
	public int actor; // 0x10
	public int requestId; // 0x14
	public int frames; // 0x18
	public List<Vector3> heads; // 0x20
	public List<Vector3> forwards; // 0x28
	public SpawnSelector.PickResult res; // 0x30
	public IEnumerator steps; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class MatchDirector.<>c // TypeDefIndex: 509
{
	// Fields
	public static readonly MatchDirector.<>c <>9; // 0x0
	public static Func<int, bool> <>9__218_0; // 0x8
	public static Func<bool> <>9__219_0; // 0x10
	public static Func<bool> <>9__219_1; // 0x18
	public static Func<bool> <>9__219_2; // 0x20
	public static Func<bool> <>9__219_3; // 0x28
	public static Func<int, bool> <>9__219_4; // 0x30
	public static Func<string> <>9__419_0; // 0x38

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchDirector___c_o *this;
		Wardraft_Match_MatchDirector___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Match_MatchDirector_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Match_MatchDirector_<>c.__9 = this;
		pWVar4 = Wardraft_Match_MatchDirector_<>c_TypeInfo.static_fields;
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

	internal bool <Awake>b__218_0(int a)
	{
		bool bVar1;
		undefined1 uVar2;
		undefined8 *puVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Match_IMatchTransport_o *pWVar7;

		bVar1 = Wardraft_Match_MatchNet.get_Online(this);
		if ((!bVar1) || (pWVar7 = Wardraft_Match_MatchNet.Transport, pWVar7 == null)) {
			return true;
		}
		lVar4 = *(long *)pWVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar6 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar3 = (undefined8 *)(lVar4 + (long)(*piVar6 + 4) * 0x10 + 0x138);
					goto LAB_027f333c;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027f333c:
		uVar2 = (*(code *)*puVar3)(pWVar7,a,puVar3[1]);
		return (bool)uVar2;
	}

	internal bool <Init>b__219_0()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchDirector_o *pWVar2;
		Wardraft_Maps_MapDefinition_o *pWVar3;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
			bVar1 = Wardraft_Match_MatchDirector.get_DamageBlocked(pWVar2);
			if (bVar1) {
				return true;
			}
		}
		pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
			bVar1 = pWVar3.noDamage != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	internal bool <Init>b__219_1()
	{
		bool bVar1;
		Wardraft_Maps_MapDefinition_o *x;

		bVar1 = Wardraft_Maps_MapState.get_NoDamage();
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane();
			if (!bVar1) {
				return false;
			}
			x = Wardraft_Maps_MapState._Current_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				return Wardraft_Maps_MapState.Pending != false;
			}
		}
		return true;
	}

	internal bool <Init>b__219_2()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Match_IMatchTransport_o *pWVar8;

		bVar1 = Wardraft_Match_MatchNet.get_Online(this);
		if (!bVar1) {
			return true;
		}
		pWVar8 = Wardraft_Match_MatchNet.Transport;
		if (pWVar8 != null) {
			lVar5 = *(long *)pWVar8;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 2) * 0x10 + 0x138);
						goto LAB_027f3704;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027f3704:
			iVar2 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
			pWVar8 = Wardraft_Match_MatchNet.Transport;
			if (pWVar8 != null) {
				lVar5 = *(long *)pWVar8;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 1) * 0x10 + 0x138);
							goto LAB_027f3774;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,1);
		LAB_027f3774:
				iVar3 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
				return iVar2 == iVar3;
			}
		}
		ThrowNullReferenceException();
	}

	internal bool <Init>b__219_3()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchDirector_o *pWVar2;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar2 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if (pWVar2 != null) {
			bVar1 = Wardraft_Match_MatchDirector.get_Running(pWVar2);
			if (!bVar1) {
				return false;
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
			if (pWVar2 != null) {
				return pWVar2._Phase_k__BackingField == 2;
			}
		}
		ThrowNullReferenceException();
	}

	internal bool <Init>b__219_4(int a)
	{
		bool bVar1;
		Wardraft_Combat_CombatNetwork_o *pWVar2;
		System_Collections_Generic_Dictionary_int__CombatNetwork_Body__o *__this_00;
		Il2CppObject *pIStack_28;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == null) {
			return false;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		pIStack_28 = 0x0;
		__this_00 = pWVar2.bodies;
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(__this_00,a, &pIStack_28,  Method_System_Collections_Generic_Dictionary<int,_CombatNetwork_Body>_TryGetValue__);
			if (bVar1) {
				if (pIStack_28 == null) goto LAB_02bd48c0;
				bVar1 = *(char *)&pIStack_28[4].monitor == '\0';
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_02bd48c0:
		ThrowNullReferenceException();
	}

	internal string <TickMemory>b__419_0()
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_IO_Stream_o *s;
		Wardraft_Match_MatchDirector_c *method_00;
		System_String_array *names;
		VirtualInvokeData *pVVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		bool bVar9;
		System_IO_Stream_c *pSVar10;
		ulong uVar11;
		int *piVar12;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_01;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar9 = Wardraft_Match_MatchDirector.loadedKnown;
		func_0x02600a90();
		if (bVar9 == false) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Loading_DeviceSetup.Text("dREaABVS9+7+/4/Kz8XP");
			s = func_0x02600c80(System_IO_FileStream_TypeInfo);
			method_01 = 0x3;
			System_IO_FileStream.ctor(s,pSVar4,3,1,3,1);
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			names = Wardraft_Match_MatchDirector.LoadedNames(method_00);
			pSVar4 = Wardraft_Match_MatchDirector.FindName(s,names,method_01);
			if (s != null) {
				pSVar10 = s.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar11 = (ulong)uVar2;
				if (uVar11 != 0) {
					piVar12 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar5 = &(pSVar10.vtable)._0_Equals + *piVar12;
							goto LAB_027f21b8;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(s,System_IDisposable_TypeInfo,0);
		LAB_027f21b8:
				(*pVVar5.methodPtr)(s,pVVar5.method);
			}
			if (pSVar4 != null) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				func_0x02600a90();
				Wardraft_Match_MatchDirector.loadedKnown = true;
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Loading_DeviceSetup.Text("Mw8CChUJ4e+y9M/Djp0=");
				pSVar3 = ")";
				pSVar8 = pSVar4;
				pSVar7 = ")";
				if (((((pSVar6 != null) && (pSVar6._stringLength != 0)) && (pSVar8 = pSVar6, pSVar4 != null)) && ((pSVar4._stringLength != 0 && (pSVar7 = pSVar4, ")" != null)))) && (")"._stringLength != 0)) {
					pSVar7 =  func_0x026167fc(pSVar4._stringLength + pSVar6._stringLength + ")"._stringLength);
					FUN_049b0c54(pSVar7,0,pSVar6);
					FUN_049b0c54(pSVar7,pSVar6._stringLength,pSVar4);
					FUN_049b0c54(pSVar7,pSVar4._stringLength + pSVar6._stringLength,pSVar3);
					return pSVar7;
				}
				if ((pSVar8 == null) || (pSVar8._stringLength == 0)) {
					bVar9 = true;
				}
				else {
					bVar9 = false;
				}
				if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
					pSVar7 = pSVar8;
					if (bVar9) {
						pSVar7 = string.Empty;
					}
				}
				else if (!bVar9) {
					iVar1 = pSVar8._stringLength;
					pSVar4 = func_0x026167fc(pSVar7._stringLength + iVar1);
					FUN_049b0c54(pSVar4,0,pSVar8);
					FUN_049b0c54(pSVar4,iVar1,pSVar7);
					pSVar7 = pSVar4;
				}
				return pSVar7;
			}
		}
		return 0x0;
	}
}

// Namespace: Wardraft.Match
[DefaultExecutionOrder(-200)]
public sealed class MatchDirector : MonoBehaviour // TypeDefIndex: 510
{
	// Fields
	[CompilerGenerated]
	private static MatchDirector <Instance>k__BackingField; // 0x0
	public static bool TestDisabled; // 0x8
	[CompilerGenerated]
	private string <MoveTarget>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <MoveRound>k__BackingField; // 0x28
	[CompilerGenerated]
	private static int <MoveSends>k__BackingField; // 0xC
	[CompilerGenerated]
	private static int <MoveResendsSeen>k__BackingField; // 0x10
	private float moveSentAt; // 0x2C
	private float nextMoveSend; // 0x30
	private string droppedTarget; // 0x38
	private int droppedRound; // 0x40
	[CompilerGenerated]
	private int <LateJoinsAllowed>k__BackingField; // 0x44
	public static int Capacity; // 0x14
	[CompilerGenerated]
	private int <PendingRejoinHp>k__BackingField; // 0x48
	[CompilerGenerated]
	private Action RejoinRefused; // 0x50
	[CompilerGenerated]
	private int <RejoinsAllowed>k__BackingField; // 0x58
	[CompilerGenerated]
	private int <RejoinsRefused>k__BackingField; // 0x5C
	private readonly Dictionary<int, int> leaverUid; // 0x60
	public static Func<int, bool> LeaverBodyPending; // 0x18
	public static Func<bool> SessionRejoining; // 0x20
	private bool rejoinPending; // 0x68
	public static bool SessionSwitching; // 0x28
	public static MapDefinition TestMap; // 0x30
	public static float TestClock; // 0x38
	[CompilerGenerated]
	private MatchPhase <Phase>k__BackingField; // 0x69
	[CompilerGenerated]
	private int <PhaseEndMs>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <MatchStartMs>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <MatchId>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <WavesDone>k__BackingField; // 0x78
	public readonly MatchRoster Roster; // 0x80
	private readonly Dictionary<int, DropRecord> drops; // 0x88
	private int nextDropId; // 0x90
	[CompilerGenerated]
	private int <LocalUid>k__BackingField; // 0x94
	[CompilerGenerated]
	private Action<MatchPhase, MatchPhase> PhaseChanged; // 0x98
	[CompilerGenerated]
	private Action MatchReset; // 0xA0
	[CompilerGenerated]
	private Action StateChanged; // 0xA8
	[CompilerGenerated]
	private Action<DropRecord> DropAdded; // 0xB0
	[CompilerGenerated]
	private Action<DropRecord> DropChanged; // 0xB8
	[CompilerGenerated]
	private Action LobbyJoin; // 0xC0
	private bool stateKnown; // 0xC8
	public const int MaxInheritAsks = 3;
	[CompilerGenerated]
	private static int <InheritAdoptions>k__BackingField; // 0x3C
	[CompilerGenerated]
	private static int <InheritFreshStarts>k__BackingField; // 0x40
	private float inheritSince; // 0xCC
	private float inheritAskAt; // 0xD0
	private int inheritAsks; // 0xD4
	private bool inheritCopy; // 0xD8
	private readonly HashSet<int> inheritAnswered; // 0xE0
	private int stateFrom; // 0xE8
	private int admissionAnsweredActor; // 0xEC
	private readonly NetWriter w; // 0xF0
	private readonly List<int> actorScratch; // 0xF8
	private readonly List<Vector3> headScratch; // 0x100
	private bool dirty; // 0x108
	private float nextHeartbeat; // 0x10C
	private float nextSend; // 0x110
	private float nextHello; // 0x114
	private bool wasAuthority; // 0x118
	private bool wasOnline; // 0x119
	private bool helloAcked; // 0x11A
	public static float SilentAuthoritySeconds; // 0x44
	public static float PastEndSeconds; // 0x48
	public static float AuthorityAskInterval; // 0x4C
	[CompilerGenerated]
	private static int <AuthorityRequests>k__BackingField; // 0x50
	[CompilerGenerated]
	private static int <ForeignStatesIgnored>k__BackingField; // 0x54
	private float lastAuthorityStateAt; // 0x11C
	private float stallSince; // 0x120
	private float nextAuthorityAsk; // 0x124
	private float authorityHoldUntil; // 0x128
	private float lastFrameReal; // 0x12C
	private float lastForeignLog; // 0x130
	private bool resumeRequestPending; // 0x134
	private int currentAuthority; // 0x138
	private int previousAuthority; // 0x13C
	[CompilerGenerated]
	private static int <StaleStatesIgnored>k__BackingField; // 0x58
	public static bool StaleStateGuard; // 0x5C
	private float lastStaleLog; // 0x140
	private float lastFreshStateAt; // 0x144
	private SpawnSelector spawns; // 0x148
	private Random rng; // 0x150
	private CombatNetwork hookedCombat; // 0x158
	private bool wasRunning; // 0x160
	private float nextRejoinSnap; // 0x164
	private float nextSync; // 0x168
	private float nextSeen; // 0x16C
	private readonly Dictionary<int, MatchDirector.SeenState> lastSeen; // 0x170
	private readonly List<Vector3> forwardScratch; // 0x178
	private readonly Dictionary<int, Vector3> lastGrantOf; // 0x180
	private int spawnRequestId; // 0x188
	[CompilerGenerated]
	private bool <HasGrant>k__BackingField; // 0x18C
	[CompilerGenerated]
	private Vector3 <GrantPosition>k__BackingField; // 0x190
	[CompilerGenerated]
	private float <GrantYaw>k__BackingField; // 0x19C
	private float requestedAt; // 0x1A0
	[CompilerGenerated]
	private int <GrantRefreshes>k__BackingField; // 0x1A4
	public static bool LegacySyncGrant; // 0x5D
	public static float GrantBudgetMs; // 0x60
	public static double GrantWorstSliceMs; // 0x68
	public static double GrantWorstSyncMs; // 0x70
	public static int GrantsServed; // 0x78
	public static int GrantFramesMax; // 0x7C
	private readonly Queue<MatchDirector.GrantJob> grantQueue; // 0x1A8
	private MatchDirector.GrantJob grantJob; // 0x1B0
	private readonly Stopwatch grantWatch; // 0x1B8
	[CompilerGenerated]
	private static Action<int> MergedInSeen; // 0x80
	private float lastCollisionLog; // 0x1C0
	public static float LocalEndGraceSeconds; // 0x88
	public static float DeputyGraceSeconds; // 0x8C
	public static float DeputyStepSeconds; // 0x90
	public static float TooFastWindowSeconds; // 0x94
	[CompilerGenerated]
	private static int <LocalClockEnds>k__BackingField; // 0x98
	[CompilerGenerated]
	private static int <DeputyTakeovers>k__BackingField; // 0x9C
	[CompilerGenerated]
	private static int <DeputyStepDowns>k__BackingField; // 0xA0
	[CompilerGenerated]
	private static int <DeputyAdoptions>k__BackingField; // 0xA4
	[CompilerGenerated]
	private static int <RoundSpoofsIgnored>k__BackingField; // 0xA8
	[CompilerGenerated]
	private static int <RoundSpoofFlags>k__BackingField; // 0xAC
	[CompilerGenerated]
	private static int <TooFastIgnored>k__BackingField; // 0xB0
	[CompilerGenerated]
	private static int <AuthorityTickErrors>k__BackingField; // 0xB4
	[CompilerGenerated]
	private static int <AuthorityHandoffs>k__BackingField; // 0xB8
	[CompilerGenerated]
	private static int <RoundEndsSeen>k__BackingField; // 0xBC
	[CompilerGenerated]
	private static int <DoubleRoundEnds>k__BackingField; // 0xC0
	[CompilerGenerated]
	private static int <LastRoundEndLateMs>k__BackingField; // 0xC4
	private int deputyActor; // 0x1C4
	private float deputySeenAt; // 0x1C8
	private int unconfirmedEndMs; // 0x1CC
	private int unconfirmedRoundStart; // 0x1D0
	private float tickFailSince; // 0x1D4
	private float lastTickErrorLog; // 0x1D8
	private float nextHandoff; // 0x1DC
	private float lastSpoofLog; // 0x1E0
	private float lastDeputyLog; // 0x1E4
	private readonly List<int> candidateScratch; // 0x1E8
	private readonly Dictionary<int, int> spoofsOf; // 0x1F0
	private readonly HashSet<int> flaggedOf; // 0x1F8
	private readonly Dictionary<int, float[]> newRoundTimes; // 0x200
	private int spoofRound; // 0x208
	private MatchPhase trackPhase; // 0x20C
	private int trackEnd; // 0x210
	private int trackStart; // 0x214
	private int lastEndedStart; // 0x218
	private static bool loadedKnown; // 0xC8
	private readonly Random memoryRandom; // 0x220
	private float nextMemory; // 0x228
	private Task<string> memoryJob; // 0x230
	[CompilerGenerated]
	private static int <ScoreCorrectionsSent>k__BackingField; // 0xCC
	[CompilerGenerated]
	private static int <ScoreValuesRaised>k__BackingField; // 0xD0
	[CompilerGenerated]
	private static int <ScoreSpoofFlags>k__BackingField; // 0xD4
	private const int MaxCorrectionsPerAuthority = 6;
	private float nextCorrectionAt; // 0x238
	private int correctionAuthority; // 0x23C
	private int correctionsToAuthority; // 0x240
	private readonly List<RosterEntry> foreignScratch; // 0x248
	private float scoresBehindSince; // 0x250
	public static float BehindBeforeCorrection; // 0xD8

	// Properties
	public static MatchDirector Instance { get; set; }
	public static bool ModeActive { get; }
	public static bool IsDeathmatch { get; }
	public bool Joinable { get; }
	public bool LateJoinOpen { get; }
	public string MoveTarget { get; set; }
	public int MoveRound { get; set; }
	public bool Moving { get; }
	public static int MoveSends { get; set; }
	public static int MoveResendsSeen { get; set; }
	public int LateJoinsAllowed { get; set; }
	public static bool PubDraftZone { get; }
	public float LobbyElapsed { get; }
	public int ConnectedCount { get; }
	public bool ReadyAllowed { get; }
	public bool RejoinWindowOpen { get; }
	public int PendingRejoinHp { get; set; }
	public int RejoinsAllowed { get; set; }
	public int RejoinsRefused { get; set; }
	private float MatchLength { get; }
	public bool Running { get; }
	public static bool Rejoining { get; }
	public static MapDefinition Map { get; }
	private static float Clock { get; }
	public MatchPhase Phase { get; set; }
	public int PhaseEndMs { get; set; }
	public int MatchStartMs { get; set; }
	public int MatchId { get; set; }
	public int WavesDone { get; set; }
	public IReadOnlyDictionary<int, DropRecord> Drops { get; }
	public int LocalUid { get; set; }
	public bool IsAuthority { get; }
	public int NowMs { get; }
	public float SecondsLeft { get; }
	public RosterEntry LocalEntry { get; }
	public bool LocalInMatch { get; }
	public bool LocalReady { get; }
	public bool DamageBlocked { get; }
	public bool PhaseKnown { get; }
	public bool Inheriting { get; }
	public static int InheritAdoptions { get; set; }
	public static int InheritFreshStarts { get; set; }
	private static DeathmatchSettings S { get; }
	public static int AuthorityRequests { get; set; }
	public static int ForeignStatesIgnored { get; set; }
	public static int StaleStatesIgnored { get; set; }
	public bool AwaitingAdmission { get; }
	public bool HasGrant { get; set; }
	public Vector3 GrantPosition { get; set; }
	public float GrantYaw { get; set; }
	public int GrantRefreshes { get; set; }
	public SpawnSelector Spawns { get; }
	public static int LocalClockEnds { get; set; }
	public static int DeputyTakeovers { get; set; }
	public static int DeputyStepDowns { get; set; }
	public static int DeputyAdoptions { get; set; }
	public static int RoundSpoofsIgnored { get; set; }
	public static int RoundSpoofFlags { get; set; }
	public static int TooFastIgnored { get; set; }
	public static int AuthorityTickErrors { get; set; }
	public static int AuthorityHandoffs { get; set; }
	public static int RoundEndsSeen { get; set; }
	public static int DoubleRoundEnds { get; set; }
	public static int LastRoundEndLateMs { get; set; }
	public int DeputyActor { get; }
	public bool IsDeputy { get; }
	public bool ActsAsAuthority { get; }
	public static int ScoreCorrectionsSent { get; set; }
	public static int ScoreValuesRaised { get; set; }
	public static int ScoreSpoofFlags { get; set; }

	// Methods

	[CompilerGenerated]
	public static MatchDirector get_Instance()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(MatchDirector value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchDirector_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._Instance_k__BackingField = value;
		pWVar4 = Wardraft_Match_MatchDirector_TypeInfo.static_fields;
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

	public static bool get_ModeActive()
	{
		int iVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Match_MatchDirector.TestDisabled == false) {
			pWVar2 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar2.enabled != false) {
				if (pWVar2.winterOnly != false) {
					iVar1 = Wardraft_Maps_StartMapSettings.Resolve();
					return iVar1 == 1;
				}
				return true;
			}
		}
		return false;
	}

	public static bool get_IsDeathmatch()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		return iVar1 == 4;
	}

	public bool get_Joinable()
	{
		byte bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_CargoPlane_Destinations_c *method_00;
		Wardraft_Match_MatchDirector_c *method_01;
		Wardraft_Match_DeathmatchSettings_o *pWVar6;
		float fVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = this;
		if (this._MoveTarget_k__BackingField == null) {
			ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
		}
		if (0 < this._MoveTarget_k__BackingField._stringLength) {
			return false;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Destinations.MatchPrivate;
		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
		bVar1 = this._Phase_k__BackingField;
		Wardraft_Match_MatchNet.get_NowMs();
		iVar5 = this._PhaseEndMs_k__BackingField;
		if ((this._Phase_k__BackingField == 0) && (iVar5 == 0)) {
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar7 = Wardraft_Match_DzPubLobby.get_Window();
			method_01 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c();
			}
			iVar5 = Wardraft_Match_MatchDirector.Ms(fVar7,method_01);
		}
		else {
			iVar4 = Wardraft_Match_MatchNet.get_NowMs();
			iVar5 = iVar5 - iVar4;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (bVar3 == false) {
			pWVar6 = Wardraft_Match_DeathmatchSettings.Get();
			if (bVar2) {
				if ((bVar1 & 0xfe) != 2) goto LAB_027de2a8;
				fVar7 = pWVar6.dmNoJoinLastSeconds;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar6 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
				}
			}
			else {
				pWVar6 = Wardraft_Match_MatchDirector_TypeInfo;
				if (bVar1 == 0) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					fVar7 = 4.0;
				}
				else {
					if (bVar1 != 2) {
						return false;
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					fVar7 = 210.0;
				}
			}
			iVar4 = Wardraft_Match_MatchDirector.Ms(fVar7,pWVar6);
			bVar3 = iVar4 < iVar5;
		}
		else {
		LAB_027de2a8:
			bVar3 = true;
		}
		return bVar3;
	}

	public static bool JoinableAt(bool privateMatch, bool deathmatch, MatchPhase phase, int sinceStartMs, int leftMs)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		float s;

		if (privateMatch) {
		LAB_027de2a8:
			bVar1 = true;
		}
		else {
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if (deathmatch) {
				if ((phase & 0xfe) != 2) goto LAB_027de2a8;
				s = pWVar3.dmNoJoinLastSeconds;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar3 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
				}
			}
			else {
				pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
				if (phase == 0) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					s = 4.0;
				}
				else {
					if (phase != 2) {
						return false;
					}
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					s = 210.0;
				}
			}
			iVar2 = Wardraft_Match_MatchDirector.Ms(s,pWVar3);
			bVar1 = iVar2 < leftMs;
		}
		return bVar1;
	}

	public bool get_LateJoinOpen()
	{
		int iVar1;
		bool bVar2;
		uint uVar3;
		int iVar4;
		Wardraft_Match_MatchDirector_c *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;

		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
		if ((bVar2) && (this._Phase_k__BackingField == 2)) {
			iVar1 = this._PhaseEndMs_k__BackingField;
			uVar3 = Wardraft_Match_MatchNet.get_NowMs();
			method_01 = (ulong)uVar3;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_01 = func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			}
			iVar4 = Wardraft_Match_MatchDirector.Ms(180.0,method_01);
			bVar2 = iVar4 < (int)(iVar1 - uVar3);
		}
		else {
			bVar2 = false;
		}
		return bVar2;
	}

	[CompilerGenerated]
	public string get_MoveTarget()
	{
		return this._MoveTarget_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MoveTarget(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = &this._MoveTarget_k__BackingField;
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
	public int get_MoveRound()
	{
		return this._MoveRound_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MoveRound(int value)
	{
		this._MoveRound_k__BackingField = value;
		return;
	}

	public bool get_Moving()
	{
		if (this._MoveTarget_k__BackingField != null) {
			return 0 < this._MoveTarget_k__BackingField._stringLength;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_MoveSends()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._MoveSends_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MoveSends(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._MoveSends_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_MoveResendsSeen()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._MoveResendsSeen_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MoveResendsSeen(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._MoveResendsSeen_k__BackingField = value;
		return;
	}

	public bool MoveSentAgo(float seconds)
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_c *method_00;
		float fVar2;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		if (this._MoveTarget_k__BackingField != null) {
			if ((this._MoveTarget_k__BackingField._stringLength < 1) || (this.moveSentAt < 0.0)) {
				bVar1 = false;
			}
			else {
				method_00 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				fVar2 = Wardraft_Match_MatchDirector.get_Clock(method_00);
				bVar1 = seconds <= fVar2 - this.moveSentAt;
			}
			return bVar1;
		}
		ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
	}

	private void SetMove(string target, int round, string why)
	{
		bool bVar1;
		Il2CppObject *arg1;
		System_String_o *pSVar2;
		int iStack_44;

		bVar1 = System_String.op_Equality(this._MoveTarget_k__BackingField,target);
		if ((!bVar1) || (this._MoveRound_k__BackingField != round)) {
			pSVar2 = "";
			if (target != null) {
				pSVar2 = target;
			}
			this._MoveTarget_k__BackingField = pSVar2;
			func_0x026009b8(&this._MoveTarget_k__BackingField);
			this._MoveRound_k__BackingField = round;
			this.moveSentAt = -1.0;
			this.nextMoveSend = 0.0;
			pSVar2 = this._MoveTarget_k__BackingField;
			iStack_44 = round;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_44);
			pSVar2 = System_String.Format("[Match] Move record: this room moves to '{0}' (round {1}, {2}).",pSVar2,arg1,why);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
		}
		return;
	}

	private void ClearMove(string why)
	{
		Il2CppObject *arg1;
		System_String_o *pSVar1;
		int iStack_44;

		this.droppedTarget = 0x0;
		func_0x026009b8(&this.droppedTarget,0);
		pSVar1 = this._MoveTarget_k__BackingField;
		if (pSVar1 != null) {
			if (0 < pSVar1._stringLength) {
				iStack_44 = this._MoveRound_k__BackingField;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_44);
				pSVar1 = System_String.Format("[Match] Move record to '{0}' (round {1}) closed: {2}.",pSVar1,arg1,why);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar1);
				this._MoveTarget_k__BackingField = "";
				func_0x026009b8(&this._MoveTarget_k__BackingField);
				this._MoveRound_k__BackingField = 0;
				this.moveSentAt = -1.0;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void DropMove(string why)
	{
		int iVar1;
		System_String_o *pSVar2;

		pSVar2 = this._MoveTarget_k__BackingField;
		iVar1 = this._MoveRound_k__BackingField;
		Wardraft_Match_MatchDirector.ClearMove(this,why,method);
		this.droppedTarget = pSVar2;
		func_0x026009b8(&this.droppedTarget,pSVar2);
		this.droppedRound = iVar1;
		return;
	}

	private void SendMove(int target)
	{
		int iVar1;
		System_Byte_array *payload;
		Wardraft_Match_MatchDirector_c *method_00;
		float fVar2;

		if (this._MoveTarget_k__BackingField != null) {
			if (this._MoveTarget_k__BackingField._stringLength < 1) {
				return;
			}
			if (this.w != null) {
				Wardraft_Network_Items_NetWriter.Clear(this.w);
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Int(this.w,this._MoveRound_k__BackingField);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.ShortString(this.w,this._MoveTarget_k__BackingField);
						if (this.w != null) {
							payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
							Wardraft_Match_MatchNet.Send(0xd7,payload,target);
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Match_MatchDirector._MoveSends_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							method_00 = Wardraft_Match_MatchDirector_TypeInfo;
							Wardraft_Match_MatchDirector._MoveSends_k__BackingField = iVar1 + 1;
							if (0.0 <= this.moveSentAt) {
								return;
							}
							if ((method_00._2).cctor_finished == 0) {
								method_00 = func_0x02600b6c();
							}
							fVar2 = Wardraft_Match_MatchDirector.get_Clock(method_00);
							this.moveSentAt = fVar2;
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ResendMove()
	{
		int iVar1;
		bool bVar2;
		System_Byte_array *payload;
		Wardraft_Match_MatchDirector_c *pWVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		float fVar5;

		if (this._MoveTarget_k__BackingField == null) {
		LAB_027deba4:
			ThrowNullReferenceException();
		}
		if ((0 < this._MoveTarget_k__BackingField._stringLength) && (bVar2 = Wardraft_Match_MatchNet.get_Online(), bVar2)) {
			pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
			if (this.nextMoveSend <= fVar5) {
				pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
				pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar4 != null) {
					this.nextMoveSend = fVar5 + pWVar4.stateResendInterval;
					if (this._MoveTarget_k__BackingField != null) {
						if (this._MoveTarget_k__BackingField._stringLength < 1) {
							return;
						}
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.Clear(this.w);
							if (this.w != null) {
								Wardraft_Network_Items_NetWriter.Int(this.w,this._MoveRound_k__BackingField);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.ShortString(this.w,this._MoveTarget_k__BackingField);
									if (this.w != null) {
										payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
										Wardraft_Match_MatchNet.Send(0xd7,payload,0);
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar1 = Wardraft_Match_MatchDirector. _MoveSends_k__BackingField;
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
										Wardraft_Match_MatchDirector._MoveSends_k__BackingField = iVar1 + 1;
										if (0.0 <= this.moveSentAt) {
											return;
										}
										if ((pWVar3._2).cctor_finished == 0) {
											pWVar3 = func_0x02600b6c();
										}
										fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
										this.moveSentAt = fVar5;
										return;
									}
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
				goto LAB_027deba4;
			}
		}
		return;
	}

	private void OnMoveOrder(int sender, int round, string target)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_String_o *pSVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *pIVar6;
		Il2CppObject *arg2;
		MethodInfo *pMVar7;
		int iStack_44;
		int iStack_38;
		int iStack_34;

		pMVar7 = (ulong)(uint)round;
		iVar2 = Wardraft_Match_MatchNet.get_AuthorityActor();
		Wardraft_Match_MatchDirector.NoteAuthority(this,iVar2,pMVar7);
		iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
		iStack_34 = sender;
		if ((((iVar2 == sender) || (iVar3 == sender)) || ((sender != 0 && (this.previousAuthority == sender)))) || ((sender != 0 && (this.deputyActor == sender)))) {
			iStack_38 = round;
			if ((round == -1) || (this._MatchId_k__BackingField == round)) {
				pSVar4 = this._MoveTarget_k__BackingField;
				if ((((pSVar4._stringLength < 1) || (bVar1 = System_String.op_Equality(pSVar4,target), !bVar1)) || (this._MoveRound_k__BackingField != round)) && ((bVar1 = System_String.op_Equality(target,this.droppedTarget), !bVar1 || (this.droppedRound != round)))) {
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_38);
					pMVar7 = 0x0;
					pSVar4 = System_String.Format("[Match] Merge order from actor {0}: match {1} -> '{2}'.",pIVar5,pIVar6,target);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar4);
					iStack_44 = sender;
					pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_44);
					pSVar4 = System_String.Format("order of actor {0}",pIVar5);
					Wardraft_Match_MatchDirector.SetMove(this,target,round,pSVar4,pMVar7);
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Match_MatchDirector._MoveResendsSeen_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._MoveResendsSeen_k__BackingField = iVar2 + 1;
				return;
			}
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
			pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_38);
			iStack_44 = this._MatchId_k__BackingField;
			arg2 = func_0x02600b74(int_TypeInfo,&iStack_44);
			pSVar4 = System_String.Format("[Match] Merge order from actor {0} ignored: round {1}, ours {2}.",pIVar5,pIVar6,arg2);
		}
		else {
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
			iStack_38 = iVar2;
			pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_38);
			pSVar4 = System_String.Format("[Match] Merge order from actor {0} ignored: not the authority ({1}).",pIVar5,pIVar6);
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar4);
		return;
	}

	[CompilerGenerated]
	public int get_LateJoinsAllowed()
	{
		return this._LateJoinsAllowed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LateJoinsAllowed(int value)
	{
		this._LateJoinsAllowed_k__BackingField = value;
		return;
	}

	public static bool get_PubDraftZone()
	{
		bool bVar1;
		undefined1 uVar2;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 *puVar3;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		Wardraft_Match_IMatchTransport_o *pWVar7;

		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
				pWVar7 = Wardraft_Match_MatchNet.Transport;
				if (pWVar7 == null) {
					return false;
				}
				lVar4 = *(long *)pWVar7;
				uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar6 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar3 = (undefined8 *)(lVar4 + (long)*piVar6 * 0x10 + 0x138);
							goto LAB_027f3404;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_Match_IMatchTransport_TypeInfo,0);
		LAB_027f3404:
				uVar2 = (*(code *)*puVar3)(pWVar7,puVar3[1]);
				return (bool)uVar2;
			}
		}
		return false;
	}

	public float get_LobbyElapsed()
	{
		int iVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		float fVar3;

		fVar3 = 0.0;
		if ((this._Phase_k__BackingField == 0) && (this._PhaseEndMs_k__BackingField != 0)) {
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DzPubLobby_TypeInfo,method);
			}
			fVar3 = Wardraft_Match_DzPubLobby.get_Window();
			iVar1 = this._PhaseEndMs_k__BackingField;
			iVar2 = Wardraft_Match_MatchNet.get_NowMs();
			fVar3 = fVar3 + (float)(iVar1 - iVar2) / -1000.0;
		}
		return fVar3;
	}

	public int get_ConnectedCount()
	{
		bool bVar1;
		Wardraft_Match_MatchRoster_o *pWVar2;
		System_Collections_Generic_List_RosterEntry__o *__this_00;
		Wardraft_Match_RosterEntry_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar3;
		int index;

		pWVar2 = this.Roster;
		__this_00 = pWVar2.entries;
		if (__this_00 != null) {
			iVar3 = 0;
			index = 0;
			do {
				if (__this_00._size <= index) {
					return iVar3;
				}
				e =  System_Collections_Generic_List<object>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				method_00 = extraout_x1;
				if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo);
					method_00 = extraout_x1_00;
				}
				bVar1 = Wardraft_Match_MatchRoster.IsPresent(e,method_00);
				__this_00 = pWVar2.entries;
				iVar3 = iVar3 + (uint)bVar1;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public bool get_ReadyAllowed()
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Match_DzPubLobby_c *method_00;
		Wardraft_Match_MatchDirector_c *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_02;
		float fVar4;
		float fVar5;

		method_01 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_01);
		if ((bVar2) && (this._Phase_k__BackingField == 0)) {
			if (this._PhaseEndMs_k__BackingField != 0) {
				fVar5 = Wardraft_Match_MatchDirector.get_LobbyElapsed(this,method_02);
				if (this.Roster != null) {
					iVar3 = Wardraft_Match_MatchRoster.get_PresentCount(this.Roster);
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
					}
					iVar1 = Wardraft_Match_MatchDirector.Capacity;
					if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((iVar1 < 1) || (iVar3 < iVar1)) {
						method_00 = Wardraft_Match_DzPubLobby_TypeInfo;
						if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
							method_00 = func_0x02600b6c();
						}
						fVar4 = Wardraft_Match_DzPubLobby.get_ReadyAfter(method_00);
						if (fVar4 <= fVar5) {
							bVar2 = 1 < iVar3;
						}
						else {
							bVar2 = false;
						}
					}
					else {
						bVar2 = true;
					}
					return bVar2;
				}
				ThrowNullReferenceException();
			}
			bVar2 = false;
		}
		else {
			bVar2 = true;
		}
		return bVar2;
	}

	public bool get_RejoinWindowOpen()
	{
		int iVar1;
		ushort uVar2;
		bool bVar3;
		byte bVar4;
		int iVar5;
		Wardraft_Match_MatchDirector_c *method_00;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Match_RosterEntry_o *__this_00;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_RosterEntry__c *pSVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		System_Collections_Generic_List_RosterEntry__o *pSVar13;

		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
		if ((bVar3) && (this._Phase_k__BackingField == 2)) {
			iVar5 = Wardraft_Match_MatchNet.get_NowMs();
			iVar1 = this._MatchStartMs_k__BackingField;
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
			}
			bVar3 = Wardraft_Match_DzRejoin.WindowOpen(iVar5 - iVar1);
			if (bVar3) {
				pSVar9 = pSVar13.klass;
				uVar2._0_1_ = (pSVar9._2).rank;
				uVar2._1_1_ = (pSVar9._2).minimumAlignment;
				uVar11 = (ulong)uVar2;
				if (uVar11 != 0) {
					piVar12 = &((pSVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar6 = &(pSVar9.vtable)._0_Equals + *piVar12;
							goto LAB_027df1c8;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar13,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo, 0);
		LAB_027df1c8:
				plVar7 = (long *)(*pVVar6.methodPtr)(pSVar13,pVVar6.method);
				do {
					lVar10 = *plVar7;
					uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar12 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar8 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_027df238;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027df238:
					bVar4 = (*(code *)*puVar8)(plVar7,puVar8[1]);
					if ((bVar4 & 1) == 0) {
						bVar4 = 0;
						break;
					}
					lVar10 = *plVar7;
					uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar12 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar8 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_027df298;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027df298:
					__this_00 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				} while ((__this_00.rejoinable == false) || (bVar3 = Wardraft_Match_RosterEntry.get_Connected(__this_00), bVar3));
				if (plVar7 != (long *)0x0) {
					lVar10 = *plVar7;
					uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar11 != 0) {
						piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar12 + -2) == System_IDisposable_TypeInfo) {
								puVar8 = (undefined8 *)(lVar10 + (long)*piVar12 * 0x10 + 0x138);
								goto LAB_027df32c;
							}
							uVar11 = uVar11 - 1;
							piVar12 = piVar12 + 4;
						} while (uVar11 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_027df32c:
					(*(code *)*puVar8)(plVar7,puVar8[1]);
				}
				goto LAB_027df1a8;
			}
		}
		bVar4 = 0;
		LAB_027df1a8:
		return (bool)(bVar4 & 1);
	}

	[CompilerGenerated]
	public int get_PendingRejoinHp()
	{
		return this._PendingRejoinHp_k__BackingField;
	}

	[CompilerGenerated]
	public void set_PendingRejoinHp(int value)
	{
		this._PendingRejoinHp_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_RejoinRefused(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.RejoinRefused;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RejoinRefused,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_RejoinRefused(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.RejoinRefused;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.RejoinRefused,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public int get_RejoinsAllowed()
	{
		return this._RejoinsAllowed_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RejoinsAllowed(int value)
	{
		this._RejoinsAllowed_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_RejoinsRefused()
	{
		return this._RejoinsRefused_k__BackingField;
	}

	[CompilerGenerated]
	private void set_RejoinsRefused(int value)
	{
		this._RejoinsRefused_k__BackingField = value;
		return;
	}

	public bool IsEliminated(int uid)
	{
		bool bVar1;
		Wardraft_Match_RosterEntry_o *pWVar2;

		if (this.Roster != null) {
			pWVar2 = Wardraft_Match_MatchRoster.ByUid(this.Roster,uid);
			bVar1 = false;
			if (pWVar2 != null) {
				bVar1 = pWVar2.eliminated != false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	private float get_MatchLength()
	{
		long lVar1;
		bool bVar2;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		MethodInfo *extraout_x1;

		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar3 != null) {
			lVar1 = 0x1e0;
			if (!bVar2) {
				lVar1 = 0x24;
			}
			return *(float *)((long)&pWVar3.klass + lVar1);
		}
		ThrowNullReferenceException();
	}

	public bool get_Running()
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_c *pWVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Wardraft_Maps_MapDefinition_o *pWVar3;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar3 = Wardraft_Match_MatchDirector.TestMap;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			bVar1 = true;
		}
		else {
			pWVar2 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_ModeActive(pWVar2);
			if (bVar1) {
				pWVar3 = Wardraft_Maps_MapState._Current_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
				if ((bVar1) && (Wardraft_Maps_MapState.Pending == false)) {
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (Wardraft_Match_MatchDirector.SessionSwitching == false) {
						pWVar2 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar2 = func_0x02600b6c();
						}
						bVar1 = Wardraft_Match_MatchDirector.get_Rejoining(pWVar2);
						return !bVar1;
					}
				}
			}
			bVar1 = false;
		}
		return bVar1;
	}

	public static bool get_Rejoining()
	{
		undefined1 uVar1;
		System_Func_bool__o *pSVar2;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_Match_MatchDirector.SessionRejoining;
		if (pSVar2 != null) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar2 = Wardraft_Match_MatchDirector.SessionRejoining;
			}
			uVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
			return (bool)uVar1;
		}
		return false;
	}

	public static MapDefinition get_Map()
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_c *pWVar2;
		long lVar3;
		Wardraft_Maps_MapDefinition_o *x;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Match_MatchDirector.TestMap;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			lVar3 = 0x30;
			pWVar2 = Wardraft_Match_MatchDirector_TypeInfo;
		}
		else {
			lVar3 = 8;
			pWVar2 = Wardraft_Maps_MapState_TypeInfo;
		}
		return *(Wardraft_Maps_MapDefinition_o **) ((long)&pWVar2.static_fields._Instance_k__BackingField + lVar3);
	}

	private static float get_Clock()
	{
		float fVar1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		fVar1 = Wardraft_Match_MatchDirector.TestClock;
		if (fVar1 < 0.0) {
			if (pcRam0000000005e1b138 == (code *)0x0) {
				pcRam0000000005e1b138 = (code *)func_0x026009d0(&UNK_0116ccec /* constant table: int[] {1953066581, 1735279993, 778399337, 1701669204} */);
			}
			fVar1 = (float)(*pcRam0000000005e1b138)();
			return fVar1;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			fVar1 = Wardraft_Match_MatchDirector.TestClock;
		}
		return fVar1;
	}

	[CompilerGenerated]
	public MatchPhase get_Phase()
	{
		return this._Phase_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Phase(MatchPhase value)
	{
		this._Phase_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_PhaseEndMs()
	{
		return this._PhaseEndMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_PhaseEndMs(int value)
	{
		this._PhaseEndMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_MatchStartMs()
	{
		return this._MatchStartMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MatchStartMs(int value)
	{
		this._MatchStartMs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_MatchId()
	{
		return this._MatchId_k__BackingField;
	}

	[CompilerGenerated]
	private void set_MatchId(int value)
	{
		this._MatchId_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_WavesDone()
	{
		return this._WavesDone_k__BackingField;
	}

	[CompilerGenerated]
	private void set_WavesDone(int value)
	{
		this._WavesDone_k__BackingField = value;
		return;
	}

	public IReadOnlyDictionary<int, DropRecord> get_Drops()
	{
		return this.drops;
	}

	[CompilerGenerated]
	public int get_LocalUid()
	{
		return this._LocalUid_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalUid(int value)
	{
		this._LocalUid_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public void add_PhaseChanged(Action<MatchPhase, MatchPhase> value)
	{
		System_Action_MatchPhase__MatchPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_MatchPhase__MatchPhase__o *pSVar5;
		System_Action_MatchPhase__MatchPhase__o *a;

		a = this.PhaseChanged;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<MatchPhase,_MatchPhase>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.PhaseChanged,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_PhaseChanged(Action<MatchPhase, MatchPhase> value)
	{
		System_Action_MatchPhase__MatchPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_MatchPhase__MatchPhase__o *pSVar5;
		System_Action_MatchPhase__MatchPhase__o *source;

		source = this.PhaseChanged;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<MatchPhase,_MatchPhase>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 =  func_0x025c3720(&this.PhaseChanged,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_MatchReset(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.MatchReset;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.MatchReset,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_MatchReset(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.MatchReset;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.MatchReset,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_StateChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.StateChanged;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.StateChanged,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_StateChanged(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.StateChanged;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.StateChanged,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void add_DropAdded(Action<DropRecord> value)
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_DropRecord__o *a;

		a = this.DropAdded;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<DropRecord>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.DropAdded,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_DropAdded(Action<DropRecord> value)
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_DropRecord__o *source;

		source = this.DropAdded;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<DropRecord>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.DropAdded,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_DropChanged(Action<DropRecord> value)
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_DropRecord__o *a;

		a = this.DropChanged;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<DropRecord>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.DropChanged,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_DropChanged(Action<DropRecord> value)
	{
		System_Action_DropRecord__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_DropRecord__o *pSVar5;
		System_Action_DropRecord__o *source;

		source = this.DropChanged;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<DropRecord>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<DropRecord>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			pSVar5 = func_0x025c3720(&this.DropChanged,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void add_LobbyJoin(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *a;

		a = this.LobbyJoin;
		while ((pSVar2 = System_Delegate.Combine(a,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LobbyJoin,pSVar2,a);
			bVar1 = a == pSVar3;
			a = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	[CompilerGenerated]
	public void remove_LobbyJoin(Action value)
	{
		bool bVar1;
		System_Delegate_o *pSVar2;
		System_Action_o *pSVar3;
		System_Action_o *source;

		source = this.LobbyJoin;
		while ((pSVar2 = System_Delegate.Remove(source,value), pSVar2 == 0x0 || (pSVar2.klass == System_Action_TypeInfo))) {
			pSVar3 = func_0x025c3720(&this.LobbyJoin,pSVar2,source);
			bVar1 = source == pSVar3;
			source = pSVar3;
			if (bVar1) {
				return;
			}
		}
		ThrowInvalidCastException(pSVar2);
	}

	public bool get_IsAuthority()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		MethodInfo *method_00;
		undefined8 *puVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_Match_IMatchTransport_o *pWVar8;

		method_00 = 0x0;
		bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
		if (!bVar1) {
			return true;
		}
		pWVar8 = Wardraft_Match_MatchNet.Transport;
		if (pWVar8 != null) {
			lVar5 = *(long *)pWVar8;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 2) * 0x10 + 0x138);
						goto LAB_027f3704;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027f3704:
			iVar2 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
			pWVar8 = Wardraft_Match_MatchNet.Transport;
			if (pWVar8 != null) {
				lVar5 = *(long *)pWVar8;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar7 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar5 + (long)(*piVar7 + 1) * 0x10 + 0x138);
							goto LAB_027f3774;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar8,Wardraft_Match_IMatchTransport_TypeInfo,1);
		LAB_027f3774:
				iVar3 = (*(code *)*puVar4)(pWVar8,puVar4[1]);
				return iVar2 == iVar3;
			}
		}
		ThrowNullReferenceException();
	}

	public int get_NowMs()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_Match_IMatchTransport_o *pWVar6;
		float fVar7;
		double dVar8;
		double dVar9;
		double dStack_18;

		pWVar6 = Wardraft_Match_MatchNet.Transport;
		if (pWVar6 != null) {
			lVar3 = *(long *)pWVar6;
			uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
			if (uVar4 != 0) {
				piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar5 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 3) * 0x10 + 0x138);
						goto LAB_027fd65c;
					}
					uVar4 = uVar4 - 1;
					piVar5 = piVar5 + 4;
				} while (uVar4 != 0);
			}
			puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_Match_IMatchTransport_TypeInfo,3);
		LAB_027fd65c:
			iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
			return iVar1;
		}
		fVar7 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar9 = (double)(fVar7 * 1000.0);
		dVar8 = (double)func_0x05699b50(dVar9,&dStack_18);
		if (0.0 <= fVar7 * 1000.0) {
			if (dVar8 != 0.5) {
				dStack_18 = (double)(long)(dVar9 + 0.5);
				goto LAB_027fd6b0;
			}
			dVar8 = 1.0;
		}
		else {
			if (dVar8 != -0.5) {
				dStack_18 = (double)(long)(dVar9 + -0.5);
				goto LAB_027fd6b0;
			}
			dVar8 = -1.0;
		}
		if (((long)dStack_18 & 1U) != 0) {
			dStack_18 = dStack_18 + dVar8;
		}
		LAB_027fd6b0:
		iVar1 = -0x80000000;
		if (dStack_18 != INFINITY) {
			iVar1 = (int)dStack_18;
		}
		return iVar1;
	}

	public float get_SecondsLeft()
	{
		int iVar1;
		int iVar2;
		float fVar3;

		iVar1 = this._PhaseEndMs_k__BackingField;
		iVar2 = Wardraft_Match_MatchNet.get_NowMs();
		fVar3 = (float)(iVar1 - iVar2) / 1000.0;
		if (fVar3 <= 0.0) {
			fVar3 = 0.0;
		}
		return fVar3;
	}

	public RosterEntry get_LocalEntry()
	{
		int iVar1;
		Wardraft_Match_MatchRoster_o *pWVar2;
		System_Collections_Generic_List_RosterEntry__o *pSVar3;
		Il2CppObject *pIVar4;
		Wardraft_Match_RosterEntry_array *pWVar5;
		uint index;

		pWVar2 = this.Roster;
		iVar1 = this._LocalUid_k__BackingField;
		pSVar3 = pWVar2.entries;
		if (pSVar3 != null) {
			index = 0;
			do {
				if (pSVar3._size <= (int)index) {
					return 0x0;
				}
				pIVar4 = System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
				if (pIVar4 == null) break;
				if (*(int *)&pIVar4[1].klass == iVar1) {
					pSVar3 = pWVar2.entries;
					if (pSVar3 != null) {
						if ((uint)pSVar3._size <= index) {
							FUN_04b71db8(0,index,Method_System_Collections_Generic_List<RosterEntry>_get_Item__);
						}
						pWVar5 = pSVar3._items;
						return pWVar5[(int)index];
					}
					break;
				}
				pSVar3 = pWVar2.entries;
				index = index + 1;
			} while (pSVar3 != null);
		}
		ThrowNullReferenceException();
	}

	public bool get_LocalInMatch()
	{
		bool bVar1;
		Wardraft_Match_RosterEntry_o *pWVar2;

		pWVar2 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method);
		bVar1 = false;
		if (pWVar2 != null) {
			bVar1 = pWVar2.inMatch != false;
		}
		return bVar1;
	}

	public bool get_LocalReady()
	{
		bool bVar1;
		Wardraft_Match_RosterEntry_o *pWVar2;

		pWVar2 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method);
		bVar1 = false;
		if (pWVar2 != null) {
			bVar1 = pWVar2.ready != false;
		}
		return bVar1;
	}

	public bool get_DamageBlocked()
	{
		bool bVar1;

		bVar1 = Wardraft_Match_MatchDirector.get_Running(this,method);
		if (bVar1) {
			bVar1 = this._Phase_k__BackingField != 2;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public bool get_PhaseKnown()
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;

		bVar1 = Wardraft_Match_MatchNet.get_Online();
		if ((bVar1) && (this.stateKnown == false)) {
			bVar1 = Wardraft_Match_MatchNet.get_IsAuthority();
			method_01 = method_00;
			if ((bVar1) || (bVar1 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00), method_01 = extraout_x1, bVar1)) {
				bVar1 = Wardraft_Match_MatchDirector.get_Inheriting(this,method_01);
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

	public bool get_Inheriting()
	{
		bool bVar1;

		bVar1 = Wardraft_Match_MatchNet.get_Online();
		if ((bVar1) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1)) {
			bVar1 = this.stateKnown == false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public static int get_InheritAdoptions()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._InheritAdoptions_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_InheritAdoptions(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._InheritAdoptions_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_InheritFreshStarts()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._InheritFreshStarts_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_InheritFreshStarts(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._InheritFreshStarts_k__BackingField = value;
		return;
	}

	private static DeathmatchSettings get_S()
	{
		bool bVar1;
		Wardraft_Match_DeathmatchSettings_o *pWVar2;

		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_Resources.Load<object>("DeathmatchSettings",  Method_UnityEngine_Resources_Load<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		pWVar2 = Wardraft_Match_DeathmatchSettings.cached;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar2,null);
		if (bVar1) {
			pWVar2 =  UnityEngine_ScriptableObject.CreateInstance<object>( Method_UnityEngine_ScriptableObject_CreateInstance<DeathmatchSettings>__);
			Wardraft_Match_DeathmatchSettings.cached = pWVar2;
			func_0x026009b8(Wardraft_Match_DeathmatchSettings_TypeInfo.static_fields,pWVar2);
		}
		return Wardraft_Match_DeathmatchSettings.cached;
	}

	[CompilerGenerated]
	public static int get_AuthorityRequests()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._AuthorityRequests_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_AuthorityRequests(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._AuthorityRequests_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ForeignStatesIgnored()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._ForeignStatesIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ForeignStatesIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._ForeignStatesIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_StaleStatesIgnored()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._StaleStatesIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_StaleStatesIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._StaleStatesIgnored_k__BackingField = value;
		return;
	}

	private bool IsStaleState(MatchPhase phase, int start, int end = 0)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Match_MatchDirector_c *pWVar3;
		Wardraft_Match_MatchDirector_o *__this_00;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar4;
		int iStack_38;
		float fStack_34;

		method_01 = (ulong)(uint)end;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((((Wardraft_Match_MatchDirector.StaleStateGuard == false) || (start == 0)) || (this._MatchStartMs_k__BackingField == 0)) || ((iVar1 = start - this._MatchStartMs_k__BackingField, -0xfb < iVar1 && (((phase != 2 || (0xfa < iVar1)) || (1 < this._Phase_k__BackingField - 3)))))) {
		LAB_027e0790:
			pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			fVar4 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
			bVar2 = false;
			this.lastFreshStateAt = fVar4;
		}
		else {
			if (0.0 <= this.lastFreshStateAt) {
				pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				fVar4 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
				if (((7.0 < fVar4 - this.lastFreshStateAt) && (bVar2 = Wardraft_Match_MatchDirector.DeadState(__this_00,phase,end,method_01), !bVar2)) && (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00), !bVar2)) {
					pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar3 = func_0x02600b6c();
					}
					fStack_34 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
					fStack_34 = fStack_34 - this.lastFreshStateAt;
					arg0 = func_0x02600b74(float_TypeInfo,&fStack_34);
					iStack_38 = start;
					arg1 = func_0x02600b74(int_TypeInfo,&iStack_38);
					message = System_String.Format("[Match] B1 stale guard released: nothing but older-round states for {0:F0} s, taking the authority's round {1}.",arg0,arg1);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.LogWarning(message);
					goto LAB_027e0790;
				}
			}
			bVar2 = true;
		}
		return bVar2;
	}

	private void NoteAuthority(int authority)
	{
		int iVar1;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		int iStack_28;
		int iStack_24;

		if ((0 < authority) && (iVar1 = this.currentAuthority, iVar1 != authority)) {
			if (0 < iVar1) {
				this.previousAuthority = iVar1;
			}
			this.currentAuthority = authority;
			if (this.deputyActor != 0) {
				iStack_24 = authority;
				arg0 = func_0x02600b74(int_TypeInfo,&iStack_24);
				iStack_28 = this.deputyActor;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_28);
				message = System_String.Format("[Match] v61 master is now actor {0}: deputy actor {1} no longer needed.",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				this.deputyActor = 0;
			}
		}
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
		Wardraft_Match_MatchDirector_o *x;
		long lVar8;
		System_RuntimeTypeHandle_o handle;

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
		if (bVar2) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[MatchDirector]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<MatchDirector>__;
		plVar7 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<MatchDirector>__ + 0x38);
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
		uint uVar1;
		int iVar2;
		uint uVar3;
		System_Func_int__bool__o **ppSVar4;
		MethodInfo *pMVar5;
		System_Random_o *__this_00;
		System_Action_T1__T2__T3__o *__this_01;
		System_Action_int__MatchMessage__byte____o **ppSVar6;
		System_Func_bool__o **ppSVar7;
		UnityEngine_GameObject_o *pUVar8;
		System_Type_o *pSVar9;
		undefined8 uVar10;
		long lVar11;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar12;
		longlong *plVar13;
		long lVar14;
		System_Func_int__bool__o *pSVar15;
		Wardraft_Match_MatchDirector___c_o *pWVar16;
		System_Func_bool__o *pSVar17;
		System_RuntimeTypeHandle_o handle;

		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_<>c_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__218_0;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_<>c_TypeInfo,method);
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Awake>b__218_0__, 0x0);
			ppSVar4 = &Wardraft_Match_MatchDirector_<>c.__9__218_0;
			*ppSVar4 = pSVar15;
			func_0x026009b8(ppSVar4,pSVar15);
			method = extraout_x1_01;
		}
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchRoster_TypeInfo,method);
		}
		Wardraft_Match_MatchRoster.ActorPresent = pSVar15;
		func_0x026009b8(Wardraft_Match_MatchRoster_TypeInfo.static_fields,pSVar15);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchDirector._Instance_k__BackingField = this;
		pMVar5 =  func_0x026009b8(Wardraft_Match_MatchDirector_TypeInfo.static_fields,this);
		iVar2 = Wardraft_Match_MatchDirector.MakeUid(pMVar5);
		this._LocalUid_k__BackingField = iVar2;
		uVar3 = System_Environment.get_TickCount();
		uVar1 = this._LocalUid_k__BackingField;
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar1 ^ uVar3);
		this.rng = __this_00;
		func_0x026009b8(&this.rng,__this_00);
		__this_01 =  func_0x02600c80(System_Action<int,_MatchMessage,_byte[]>_TypeInfo);
		System_Action<int,_ByteEnum,_object>.ctor(__this_01,this, (longlong)Method_Wardraft_Match_MatchDirector_OnMessage__,null);
		ppSVar6 = &Wardraft_Match_MatchNet.Receiver;
		*ppSVar6 = __this_01;
		func_0x026009b8(ppSVar6,__this_01);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_MatchDirector_<>c.__9__219_0;
		if (pSVar17 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar17,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_0__, 0x0);
			ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__219_0;
			*ppSVar7 = pSVar17;
			func_0x026009b8(ppSVar7,pSVar17);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
		*ppSVar7 = pSVar17;
		func_0x026009b8(ppSVar7,pSVar17);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_MatchDirector_<>c.__9__219_1;
		if (pSVar17 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar17,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_1__, 0x0);
			ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__219_1;
			*ppSVar7 = pSVar17;
			func_0x026009b8(ppSVar7,pSVar17);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Combat_CombatNetwork.MeleeBlocked;
		*ppSVar7 = pSVar17;
		func_0x026009b8(ppSVar7,pSVar17);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_MatchDirector_<>c.__9__219_2;
		if (pSVar17 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar17,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_2__, 0x0);
			ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__219_2;
			*ppSVar7 = pSVar17;
			func_0x026009b8(ppSVar7,pSVar17);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Combat_CombatNetwork.LeaverAuthority;
		*ppSVar7 = pSVar17;
		func_0x026009b8(ppSVar7,pSVar17);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar17 = Wardraft_Match_MatchDirector_<>c.__9__219_3;
		if (pSVar17 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar17 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar17,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_3__, 0x0);
			ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__219_3;
			*ppSVar7 = pSVar17;
			func_0x026009b8(ppSVar7,pSVar17);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
		*ppSVar7 = pSVar17;
		func_0x026009b8(ppSVar7,pSVar17);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__219_4;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_4__, 0x0);
			ppSVar4 = &Wardraft_Match_MatchDirector_<>c.__9__219_4;
			*ppSVar4 = pSVar15;
			func_0x026009b8(ppSVar4,pSVar15);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_Match_MatchDirector.LeaverBodyPending;
		*ppSVar4 = pSVar15;
		func_0x026009b8(ppSVar4,pSVar15);
		pUVar8 = UnityEngine_Component.get_gameObject(this);
		if (pUVar8 != null) {
			UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<MatchLocalFlow>__);
			pUVar8 = UnityEngine_Component.get_gameObject(this);
			if (pUVar8 != null) {
				UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<SupplyDrops>__);
				pUVar8 = UnityEngine_Component.get_gameObject(this);
				pMVar5 = Method_UnityEngine_GameObject_AddComponent<WeaponSpawns>__;
				if (pUVar8 != null) {
					plVar13 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<WeaponSpawns>__ + 0x38);
					if (plVar13 == (longlong *)0x0) {
						func_0x02600a0c(&System_Type_TypeInfo);
						plVar13 = *(longlong **)(pMVar5 + 0x38);
						if (plVar13 == (longlong *)0x0) {
							func_0x025e3510(pMVar5);
							plVar13 = *(longlong **)(pMVar5 + 0x38);
						}
					}
					handle.value = *plVar13;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = System_Type.GetTypeFromHandle(handle);
					uVar10 = FUN_054637c4(pUVar8,pSVar9,0);
					lVar12 = *(long *)(*(long *)(pMVar5 + 0x38) + 8);
					if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
						lVar12 = func_0x025e34b4(lVar12);
					}
					lVar12 = func_0x02600b70(uVar10,lVar12);
					lVar14 = *(long *)(*(long *)(pMVar5 + 0x38) + 8);
					if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
						lVar14 = func_0x025e34b4(lVar14);
					}
					if ((lVar12 != 0) && (lVar11 = func_0x02600b70(lVar12,lVar14), lVar11 == 0)) {
						ThrowInvalidCastException(lVar12,lVar14);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Init(bool withComponents)
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		System_Random_o *__this_00;
		System_Action_T1__T2__T3__o *__this_01;
		System_Action_int__MatchMessage__byte____o **ppSVar5;
		System_Func_bool__o **ppSVar6;
		System_Func_int__bool__o **ppSVar7;
		UnityEngine_GameObject_o *pUVar8;
		System_Type_o *pSVar9;
		undefined8 uVar10;
		long lVar11;
		long lVar12;
		longlong *plVar13;
		long lVar14;
		System_Func_bool__o *pSVar15;
		System_Func_int__bool__o *__this_02;
		System_RuntimeTypeHandle_o handle;
		Wardraft_Match_MatchDirector___c_o *pWVar16;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchDirector._Instance_k__BackingField = this;
		pMVar4 =  func_0x026009b8(Wardraft_Match_MatchDirector_TypeInfo.static_fields,this);
		iVar2 = Wardraft_Match_MatchDirector.MakeUid(pMVar4);
		this._LocalUid_k__BackingField = iVar2;
		uVar3 = System_Environment.get_TickCount();
		uVar1 = this._LocalUid_k__BackingField;
		__this_00 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_00,uVar1 ^ uVar3);
		this.rng = __this_00;
		func_0x026009b8(&this.rng,__this_00);
		__this_01 =  func_0x02600c80(System_Action<int,_MatchMessage,_byte[]>_TypeInfo);
		System_Action<int,_ByteEnum,_object>.ctor(__this_01,this, (longlong)Method_Wardraft_Match_MatchDirector_OnMessage__,null);
		ppSVar5 = &Wardraft_Match_MatchNet.Receiver;
		*ppSVar5 = __this_01;
		func_0x026009b8(ppSVar5,__this_01);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__219_0;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_0__, 0x0);
			ppSVar6 = &Wardraft_Match_MatchDirector_<>c.__9__219_0;
			*ppSVar6 = pSVar15;
			func_0x026009b8(ppSVar6,pSVar15);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_CombatNetwork.LocalDamageBlocked;
		*ppSVar6 = pSVar15;
		func_0x026009b8(ppSVar6,pSVar15);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__219_1;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_1__, 0x0);
			ppSVar6 = &Wardraft_Match_MatchDirector_<>c.__9__219_1;
			*ppSVar6 = pSVar15;
			func_0x026009b8(ppSVar6,pSVar15);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_CombatNetwork.MeleeBlocked;
		*ppSVar6 = pSVar15;
		func_0x026009b8(ppSVar6,pSVar15);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__219_2;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_2__, 0x0);
			ppSVar6 = &Wardraft_Match_MatchDirector_<>c.__9__219_2;
			*ppSVar6 = pSVar15;
			func_0x026009b8(ppSVar6,pSVar15);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_CombatNetwork.LeaverAuthority;
		*ppSVar6 = pSVar15;
		func_0x026009b8(ppSVar6,pSVar15);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__219_3;
		if (pSVar15 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			pSVar15 = func_0x02600c80(System_Func<bool>_TypeInfo);
			System_Func<bool>.ctor(pSVar15,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_3__, 0x0);
			ppSVar6 = &Wardraft_Match_MatchDirector_<>c.__9__219_3;
			*ppSVar6 = pSVar15;
			func_0x026009b8(ppSVar6,pSVar15);
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &Wardraft_Combat_CombatNetwork.LeaverBodiesAllowed;
		*ppSVar6 = pSVar15;
		func_0x026009b8(ppSVar6,pSVar15);
		if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_02 = Wardraft_Match_MatchDirector_<>c.__9__219_4;
		if (__this_02 == null) {
			if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar16 = Wardraft_Match_MatchDirector_<>c.__9;
			__this_02 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_02,pWVar16, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<Init>b__219_4__, 0x0);
			ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__219_4;
			*ppSVar7 = __this_02;
			func_0x026009b8(ppSVar7,__this_02);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Match_MatchDirector.LeaverBodyPending;
		*ppSVar7 = __this_02;
		func_0x026009b8(ppSVar7,__this_02);
		if (!withComponents) {
			return;
		}
		pUVar8 = UnityEngine_Component.get_gameObject(this);
		if (pUVar8 != null) {
			UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<MatchLocalFlow>__);
			pUVar8 = UnityEngine_Component.get_gameObject(this);
			if (pUVar8 != null) {
				UnityEngine_GameObject.AddComponent<object>(pUVar8, Method_UnityEngine_GameObject_AddComponent<SupplyDrops>__);
				pUVar8 = UnityEngine_Component.get_gameObject(this);
				pMVar4 = Method_UnityEngine_GameObject_AddComponent<WeaponSpawns>__;
				if (pUVar8 != null) {
					plVar13 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<WeaponSpawns>__ + 0x38);
					if (plVar13 == (longlong *)0x0) {
						func_0x02600a0c(&System_Type_TypeInfo);
						plVar13 = *(longlong **)(pMVar4 + 0x38);
						if (plVar13 == (longlong *)0x0) {
							func_0x025e3510(pMVar4);
							plVar13 = *(longlong **)(pMVar4 + 0x38);
						}
					}
					handle.value = *plVar13;
					if ((System_Type_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar9 = System_Type.GetTypeFromHandle(handle);
					uVar10 = FUN_054637c4(pUVar8,pSVar9,0);
					lVar12 = *(long *)(*(long *)(pMVar4 + 0x38) + 8);
					if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
						lVar12 = func_0x025e34b4(lVar12);
					}
					lVar12 = func_0x02600b70(uVar10,lVar12);
					lVar14 = *(long *)(*(long *)(pMVar4 + 0x38) + 8);
					if ((*(byte *)(lVar14 + 0x135) & 1) == 0) {
						lVar14 = func_0x025e34b4(lVar14);
					}
					if ((lVar12 != 0) && (lVar11 = func_0x02600b70(lVar12,lVar14), lVar11 == 0)) {
						ThrowInvalidCastException(lVar12,lVar14);
					}
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void TestTick()
	{
		Wardraft_Match_SpawnSelector_o **ppWVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		uint uVar7;
		int iVar8;
		Wardraft_Match_MatchDirector_c *pWVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		MethodInfo *method_00;
		Wardraft_Match_SpawnSelector_o *pWVar12;
		Wardraft_Maps_MapDefinition_o *map;
		Wardraft_Match_PhysicsMapProbe_o *probe;
		System_Random_o *pSVar13;
		Wardraft_Match_RosterEntry_o *pWVar14;
		Il2CppObject *arg2;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *pMVar15;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		Il2CppObject *in_x2;
		byte bVar16;
		long lVar17;
		System_String_o *pSVar18;
		System_Collections_Generic_List_RosterEntry__o *collection;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		int iStack_5c;
		float fStack_58;
		float fStack_54;

		Wardraft_Match_MatchDirector.TickMemory(this,method);
		Wardraft_Match_MatchDirector.ServeGrants(this,method_01);
		pSVar18 = Wardraft_Player_PlayerIdentity.Override;
		bVar3 = System_String.IsNullOrEmpty(pSVar18);
		if (!bVar3) {
			pMVar15 = extraout_x1_00;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_01;
			}
			iVar6 = Wardraft_Match_MatchDirector.UidOf(pSVar18,pMVar15);
			if (iVar6 != this._LocalUid_k__BackingField) {
				this._LocalUid_k__BackingField = iVar6;
			}
		}
		fVar19 = UnityEngine_Time.get_realtimeSinceStartup();
		pMVar15 = extraout_x1_02;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar15 = extraout_x1_03;
		}
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		fVar20 = this.lastFrameReal;
		fVar22 = Wardraft_Match_MatchDirector.TestClock;
		this.lastFrameReal = fVar19;
		fVar23 = 0.0;
		if (0.0 <= fVar20) {
			fVar23 = fVar19 - fVar20;
		}
		bVar3 = Wardraft_Match_MatchDirector.get_Running(pWVar9,pMVar15);
		if (!bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_Rejoining(pWVar9);
			if (bVar3) {
				if (this.wasRunning == false) {
					return;
				}
				this.rejoinPending = true;
				return;
			}
			if ((this.wasRunning == false) && (this.rejoinPending == false)) {
				return;
			}
			this.wasRunning = false;
			this.wasOnline = false;
			this.helloAcked = false;
			this.spawns = 0x0;
			func_0x026009b8(&this.spawns,0);
			this.rejoinPending = false;
			if (this.lastSeen != null) {
				System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.Clear(this.lastSeen,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_Clear__);
				this._Phase_k__BackingField = 0;
				this._PhaseEndMs_k__BackingField = 0;
				this.stateKnown = false;
				this.currentAuthority = 0;
				this.previousAuthority = 0;
				Wardraft_Match_MatchDirector.EndInherit(this,method_09);
				this.stateFrom = 0;
				this.admissionAnsweredActor = 0;
				this._MatchStartMs_k__BackingField = 0;
				this.lastFreshStateAt = -1.0;
				this.deputyActor = 0;
				this.unconfirmedEndMs = 0;
				this.tickFailSince = -1.0;
				if (this.drops != null) {
					System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
					Wardraft_Match_MatchDirector.ClearMove(this,"a new session",in_x2);
					this._WavesDone_k__BackingField = 0;
					if (this.Roster != null) {
						collection = this.Roster.entries;
						__this_00 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_List<RosterEntry>__ctor__);
						if (__this_00 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(&stack0xffffffffffffffb8, __this_00,  Method_System_Collections_Generic_List<RosterEntry>_GetEnumerator__);
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffffb8,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_MoveNext__);
							System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffffb8,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_Dispose__);
							if (this.Roster != null) {
								Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		this.wasRunning = true;
		Wardraft_Match_MatchDirector.HookCombat(this,method_02);
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
		if (((bVar3) && (this._Phase_k__BackingField == 2)) && (fVar21 = UnityEngine_Time.get_unscaledTime(), this.nextRejoinSnap <= fVar21)) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextRejoinSnap = fVar21 + 0.5;
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_DzRejoin.Snapshot();
		}
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
		if (((bVar3) && (this._Phase_k__BackingField == 2)) && (fVar21 = UnityEngine_Time.get_unscaledTime(), this.nextSeen <= fVar21)) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextSeen = fVar21 + 0.25;
			Wardraft_Match_MatchDirector.RefreshSeen(this,0x0,in_x2);
		}
		bVar3 = Wardraft_Match_MatchNet.get_Online();
		if (this.wasOnline == bVar3) {
			if ((this.rejoinPending & bVar3) != 0) {
				this.rejoinPending = false;
				this.helloAcked = false;
				this.nextHello = 0.0;
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar21 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				this.lastAuthorityStateAt = fVar21;
				this.resumeRequestPending = false;
				this.stallSince = -1.0;
				this.authorityHoldUntil = -1.0;
				fStack_54 = (float)this._MatchId_k__BackingField;
				pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
				fStack_58 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
				pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_58);
				pSVar18 = System_String.Format("[Match] Back in the match after being between sessions: match {0} kept, asking authority {1} for the state.",pIVar10,pIVar11);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar18);
		LAB_027e1584:
				pMVar15 = Method_System_Array_Empty<byte>__;
				lVar17 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar17 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar17 = *(long *)(pMVar15 + 0x38);
				}
				lVar17 = *(long *)(lVar17 + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				if (*(int *)(lVar17 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar17 = *(long *)(*(long *)(pMVar15 + 0x38) + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				in_x2 = 0x0;
				Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar17 + 0xb8),0);
			}
		}
		else {
			this.wasOnline = bVar3;
			this.rejoinPending = false;
			Wardraft_Match_MatchDirector.ResetAll(this,method_03);
			this.helloAcked = false;
			this.nextHello = 0.0;
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar21 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			this.lastAuthorityStateAt = fVar21;
			this.resumeRequestPending = false;
			this.stallSince = -1.0;
			this.authorityHoldUntil = -1.0;
			if (bVar3) goto LAB_027e1584;
		}
		if (((fVar22 < 0.0 && 0.0 <= fVar20) && 2.0 < fVar19 - fVar20) && bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			this.authorityHoldUntil = fVar19 + 1.5;
			this.resumeRequestPending = true;
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(method_00);
			this.lastAuthorityStateAt = fVar19;
			this.stallSince = -1.0;
			fStack_54 = fVar23;
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_54);
			fStack_58 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
			in_x2 = func_0x02600b74(int_TypeInfo,&fStack_58);
			iStack_5c = Wardraft_Match_MatchNet.get_LocalActor();
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_5c);
			pSVar18 = System_String.Format("[Match] Back after {0:F1} s paused / frozen: authority {1}, me {2}; holding authority ticks 1.5 s, then asking for the state.",pIVar10,in_x2,pIVar11);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar18);
		}
		pWVar12 = this.spawns;
		if (pWVar12 == null) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			map = Wardraft_Match_MatchDirector.get_Map(pWVar9);
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
			}
			ppWVar1 = &this.spawns;
			probe = Wardraft_Match_PhysicsMapProbe.ForMap(map);
			pMVar15 = extraout_x1_04;
			if (probe != null) {
				pSVar13 = this.rng;
				if (pSVar13 == null) goto LAB_027e1b60;
				uVar7 = (*(pSVar13.klass.vtable)._5_Next.methodPtr) (pSVar13,(pSVar13.klass.vtable)._5_Next.method);
				in_x2 = (ulong)uVar7;
				pWVar12 =  func_0x02600c80(Wardraft_Match_SpawnSelector_TypeInfo);
				Wardraft_Match_SpawnSelector.ctor(pWVar12,probe,uVar7);
				*ppWVar1 = pWVar12;
				func_0x026009b8(ppWVar1,pWVar12);
				pMVar15 = extraout_x1_05;
			}
			pWVar12 = *ppWVar1;
			if (pWVar12 != null) goto LAB_027e178c;
		}
		else {
		LAB_027e178c:
			in_x2 = 0x0;
			uVar7 = this._Phase_k__BackingField & 0xfe;
			if (uVar7 != 2) {
				uVar7 = 8;
			}
			Wardraft_Match_SpawnSelector.Warm(pWVar12,uVar7);
			pMVar15 = extraout_x1_06;
		}
		pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(this,pMVar15);
		if (pWVar14 == null) {
		LAB_027e17e0:
			this.helloAcked = false;
		LAB_027e17e4:
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			if (this.nextHello <= fVar19) {
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				this.nextHello = fVar19 + 1.0;
				Wardraft_Match_MatchDirector.SendHello(this,0,in_x2);
			}
		}
		else {
			pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method_04);
			if (pWVar14 == null) {
		LAB_027e1b60:
				ThrowNullReferenceException();
			}
			iVar6 = pWVar14.actor;
			iVar8 = Wardraft_Match_MatchNet.get_LocalActor();
			if ((iVar6 != iVar8) || (bVar4 = Wardraft_Match_MatchDirector.get_AwaitingAdmission(this,method_05), bVar4)) goto LAB_027e17e0;
			if (this.helloAcked == false) goto LAB_027e17e4;
		}
		bVar4 = Wardraft_Match_MatchNet.get_IsAuthority();
		pMVar15 = extraout_x1_07;
		if (bVar3) {
			iVar6 = Wardraft_Match_MatchNet.get_AuthorityActor();
			Wardraft_Match_MatchDirector.NoteAuthority(this,iVar6,in_x2);
			pMVar15 = extraout_x1_08;
		}
		if (bVar4) {
			bVar16 = this.wasAuthority ^ 1;
		}
		else {
			bVar16 = 0;
		}
		if ((bVar16 & bVar3) != 0) {
			fStack_54 = (float)Wardraft_Match_MatchNet.get_LocalActor();
			pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
			iStack_5c = CONCAT31(iStack_5c._1_3_,this._Phase_k__BackingField);
			pIVar11 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_5c);
			iVar6 = this._PhaseEndMs_k__BackingField;
			iVar8 = Wardraft_Match_MatchNet.get_NowMs();
			fStack_58 = (float)(iVar6 - iVar8) / 1000.0;
			if (fStack_58 <= 0.0) {
				fStack_58 = 0.0;
			}
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_58);
			pSVar18 = System_String.Format("[Match] I am the match authority now (actor {0}): carrying on at {1}, {2:F0} s left.",pIVar10,pIVar11,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar18);
			this.dirty = true;
			this.stallSince = -1.0;
			pMVar15 = extraout_x1_09;
		}
		bVar2 = false;
		this.wasAuthority = bVar4;
		if ((bVar3) && (bVar4)) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			bVar2 = fVar19 < this.authorityHoldUntil;
			pMVar15 = extraout_x1_10;
		}
		if ((this.resumeRequestPending != false) && (!bVar2 || !bVar4)) {
			this.resumeRequestPending = false;
			if (bVar4) {
				bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar15);
				pMVar15 = extraout_x1_11;
				if (bVar5) goto LAB_027e1adc;
			}
			else {
				fStack_54 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
				pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
				pSVar18 = System_String.Format("[Match] After the pause: asking authority {0} for the state.",pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar18);
			}
			pMVar15 = Method_System_Array_Empty<byte>__;
			lVar17 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar17 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar17 = *(long *)(pMVar15 + 0x38);
			}
			lVar17 = *(long *)(lVar17 + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			if (*(int *)(lVar17 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar17 = *(long *)(*(long *)(pMVar15 + 0x38) + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar17 + 0xb8),0);
			pMVar15 = extraout_x1_12;
		}
		LAB_027e1adc:
		bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar15);
		pMVar15 = method_06;
		if ((!bVar5) && (0.0 <= this.inheritSince)) {
			Wardraft_Match_MatchDirector.EndInherit(this,method_06);
			pMVar15 = extraout_x1_13;
		}
		if (bVar4) {
			if ((!bVar2) && (bVar3 = Wardraft_Match_MatchDirector.InheritDone(this,pMVar15), bVar3)) {
				this.stateKnown = true;
				Wardraft_Match_MatchDirector.SafeAuthorityTick(this,method_07);
			}
		}
		else if (bVar3) {
			Wardraft_Match_MatchDirector.WatchAuthority(this,pMVar15);
			Wardraft_Match_MatchDirector.RoundClockReplica(this,method_08);
		}
		return;
	}

	public void TestWipe(int uid)
	{
		ulong *puVar1;
		ushort uVar2;
		ushort uVar3;
		char cVar4;
		bool bVar5;
		MethodInfo *method_00;
		int iVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Match_RosterEntry_o *e;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Collections_Generic_List_RosterEntry__c *pSVar8;
		ulong uVar9;
		int *piVar10;
		System_Collections_Generic_List_RosterEntry__o *pSVar11;
		Wardraft_Match_MatchRoster_o *__this_00;

		this._Phase_k__BackingField = 0;
		this._MatchId_k__BackingField = 0;
		this._WavesDone_k__BackingField = 0;
		this._PhaseEndMs_k__BackingField = 0;
		this._MatchStartMs_k__BackingField = 0;
		this.nextDropId = 1;
		this._LocalUid_k__BackingField = uid;
		if (this.drops != null) {
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
			if ((this.Roster != null) && (pSVar11 = this.Roster.entries, pSVar11 != null)) {
				pSVar8 = pSVar11.klass;
				uVar2._0_1_ = (pSVar8._2).rank;
				uVar2._1_1_ = (pSVar8._2).minimumAlignment;
				uVar9 = (ulong)uVar2;
				if (uVar9 != 0) {
					piVar10 = &((pSVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
							pVVar7 = &(pSVar8.vtable)._0_Equals + *piVar10;
							goto LAB_027e1cf4;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				method = 0x0;
				pVVar7 = (VirtualInvokeData *)func_0x025e35b8(pSVar11);
		LAB_027e1cf4:
				iVar6 = (*pVVar7.methodPtr)(pSVar11,pVVar7.method);
				method_00 = extraout_x1;
				while( true ) {
					iVar6 = iVar6 + -1;
					if (iVar6 < 0) {
						this.helloAcked = false;
						this.dirty = false;
						this.nextSync = 0.0;
						this.stateKnown = false;
						this.nextHeartbeat = 0.0;
						this.nextSend = 0.0;
						*(undefined8 *)((long)&this.nextSend + 1) = 0;
						this.nextAuthorityAsk = 0.0;
						this.authorityHoldUntil = -1.0;
						this.lastAuthorityStateAt = -1.0;
						this.stallSince = -1.0;
						this.resumeRequestPending = false;
						this.currentAuthority = 0;
						this.previousAuthority = 0;
						Wardraft_Match_MatchDirector.EndInherit(this,method_00);
						this.stateFrom = 0;
						this.admissionAnsweredActor = 0;
						this.deputyActor = 0;
						this.unconfirmedEndMs = 0;
						this.tickFailSince = -1.0;
						Wardraft_Match_MatchDirector.ClearMove(this,"test wipe",method);
						this.spawns = 0x0;
						if (iRam0000000006032b30 != 0) {
							puVar1 = (ulong *)(((ulong)&this.spawns >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
							do {
								cVar4 = '\x01';
								bVar5 = (bool)ExclusiveMonitorPass(puVar1,0x10);
								if (bVar5) {
									*puVar1 = *puVar1 | 1L << ((ulong)&this.spawns >> 0xc & 0x3f);
									cVar4 = ExclusiveMonitorsStatus();
								}
							} while (cVar4 != '\0');
						}
						return;
					}
					__this_00 = this.Roster;
					if ((__this_00 == null) || (pSVar11 = __this_00.entries, pSVar11 == null)) break;
					pSVar8 = pSVar11.klass;
					uVar3._0_1_ = (pSVar8._2).rank;
					uVar3._1_1_ = (pSVar8._2).minimumAlignment;
					uVar9 = (ulong)uVar3;
					if (uVar9 != 0) {
						piVar10 = &((pSVar8._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
								pVVar7 = &(pSVar8.vtable)._0_Equals + *piVar10;
								goto LAB_027e1d6c;
							}
							uVar9 = uVar9 - 1;
							piVar10 = piVar10 + 4;
						} while (uVar9 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar11, System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027e1d6c:
					e = (*pVVar7.methodPtr)(pSVar11,iVar6,pVVar7.method);
					method = 0x0;
					Wardraft_Match_MatchRoster.Remove(__this_00,e);
					method_00 = extraout_x1_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Match_MatchDirector_StaticFields *pWVar4;
		System_Action_T1__T2__T3__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Wardraft_Match_MatchDirector_o *x;
		System_Action_T1__T2__T3__o *pSVar5;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector._Instance_k__BackingField = 0x0;
			pWVar4 = Wardraft_Match_MatchDirector_TypeInfo.static_fields;
		}
		else {
			pSVar5 =  Wardraft_Match_MatchNet.Receiver;
			__this_00 =  func_0x02600c80(System_Action<int,_MatchMessage,_byte[]>_TypeInfo);
			System_Action<int,_ByteEnum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchDirector_OnMessage__,null);
			if (pSVar5 != __this_00) {
				return;
			}
			pWVar4 = (Wardraft_Match_MatchDirector_StaticFields *) &Wardraft_Match_MatchNet.Receiver;
			*(System_Action_int__MatchMessage__byte____o **)pWVar4 = 0x0;
		}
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

	private static int StableHash(string s)
	{
		ushort uVar1;
		int iVar2;
		int index;

		if (s._stringLength < 1) {
			iVar2 = 0x17;
		}
		else {
			index = 0;
			iVar2 = 0x17;
			do {
				uVar1 = System_String.get_Chars(s,index);
				index = index + 1;
				iVar2 = iVar2 * 0x1f + (uint)uVar1;
			} while (index < s._stringLength);
		}
		return iVar2;
	}

	public static int UidOf(string s)
	{
		ushort uVar1;
		int index;
		uint uVar2;

		if (s != null) {
			if (s._stringLength < 1) {
				uVar2 = 0x11c9dc5;
			}
			else {
				index = 0;
				uVar2 = 0x811c9dc5;
				do {
					uVar1 = System_String.get_Chars(s,index);
					index = index + 1;
					uVar2 = (uVar2 ^ uVar1) * 0x1000193;
				} while (index < s._stringLength);
				uVar2 = uVar2 & 0x7fffffff;
			}
			if (uVar2 == 0) {
				uVar2 = 1;
			}
			return uVar2;
		}
		ThrowNullReferenceException();
	}

	private static int MakeUid()
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		System_String_o *pSVar4;
		System_Random_o *this;

		iVar1 = UnityEngine_PlayerPrefs.GetInt("wd_uid",0);
		if (iVar1 != 0) {
			return iVar1;
		}
		uVar2 = System_Environment.get_TickCount();
		pSVar4 = UnityEngine_SystemInfo.get_deviceUniqueIdentifier();
		if (pSVar4 != null) {
			uVar3 = (*(pSVar4.klass.vtable)._2_GetHashCode.methodPtr) (pSVar4,(pSVar4.klass.vtable)._2_GetHashCode.method);
			this = func_0x02600c80(System_Random_TypeInfo);
			System_Random.ctor(this,uVar3 ^ uVar2);
			if (this != null) {
				iVar1 = (*(this.klass.vtable)._6_Next.methodPtr) (this,1,0x7fffffff,(this.klass.vtable)._6_Next.method);
				UnityEngine_PlayerPrefs.SetInt("wd_uid",iVar1);
				UnityEngine_PlayerPrefs.Save();
				return iVar1;
			}
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		Wardraft_Match_SpawnSelector_o **ppWVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		uint uVar7;
		int iVar8;
		Wardraft_Match_MatchDirector_c *pWVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *pIVar11;
		MethodInfo *method_00;
		Wardraft_Match_SpawnSelector_o *pWVar12;
		Wardraft_Maps_MapDefinition_o *map;
		Wardraft_Match_PhysicsMapProbe_o *probe;
		System_Random_o *pSVar13;
		Wardraft_Match_RosterEntry_o *pWVar14;
		Il2CppObject *arg2;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *pMVar15;
		MethodInfo *method_06;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		Il2CppObject *in_x2;
		byte bVar16;
		long lVar17;
		System_String_o *pSVar18;
		System_Collections_Generic_List_RosterEntry__o *collection;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		int iStack_5c;
		float fStack_58;
		float fStack_54;

		Wardraft_Match_MatchDirector.TickMemory(this,method);
		Wardraft_Match_MatchDirector.ServeGrants(this,method_01);
		pSVar18 = Wardraft_Player_PlayerIdentity.Override;
		bVar3 = System_String.IsNullOrEmpty(pSVar18);
		if (!bVar3) {
			pMVar15 = extraout_x1_00;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar15 = extraout_x1_01;
			}
			iVar6 = Wardraft_Match_MatchDirector.UidOf(pSVar18,pMVar15);
			if (iVar6 != this._LocalUid_k__BackingField) {
				this._LocalUid_k__BackingField = iVar6;
			}
		}
		fVar19 = UnityEngine_Time.get_realtimeSinceStartup();
		pMVar15 = extraout_x1_02;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar15 = extraout_x1_03;
		}
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		fVar20 = this.lastFrameReal;
		fVar22 = Wardraft_Match_MatchDirector.TestClock;
		this.lastFrameReal = fVar19;
		fVar23 = 0.0;
		if (0.0 <= fVar20) {
			fVar23 = fVar19 - fVar20;
		}
		bVar3 = Wardraft_Match_MatchDirector.get_Running(pWVar9,pMVar15);
		if (!bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_Rejoining(pWVar9);
			if (bVar3) {
				if (this.wasRunning == false) {
					return;
				}
				this.rejoinPending = true;
				return;
			}
			if ((this.wasRunning == false) && (this.rejoinPending == false)) {
				return;
			}
			this.wasRunning = false;
			this.wasOnline = false;
			this.helloAcked = false;
			this.spawns = 0x0;
			func_0x026009b8(&this.spawns,0);
			this.rejoinPending = false;
			if (this.lastSeen != null) {
				System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.Clear(this.lastSeen,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_Clear__);
				this._Phase_k__BackingField = 0;
				this._PhaseEndMs_k__BackingField = 0;
				this.stateKnown = false;
				this.currentAuthority = 0;
				this.previousAuthority = 0;
				Wardraft_Match_MatchDirector.EndInherit(this,method_09);
				this.stateFrom = 0;
				this.admissionAnsweredActor = 0;
				this._MatchStartMs_k__BackingField = 0;
				this.lastFreshStateAt = -1.0;
				this.deputyActor = 0;
				this.unconfirmedEndMs = 0;
				this.tickFailSince = -1.0;
				if (this.drops != null) {
					System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
					Wardraft_Match_MatchDirector.ClearMove(this,"a new session",in_x2);
					this._WavesDone_k__BackingField = 0;
					if (this.Roster != null) {
						collection = this.Roster.entries;
						__this_00 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(__this_00,collection,  Method_System_Collections_Generic_List<RosterEntry>__ctor__);
						if (__this_00 != null) {
							System_Collections_Generic_List<object>.GetEnumerator(&stack0xffffffffffffffb8, __this_00,  Method_System_Collections_Generic_List<RosterEntry>_GetEnumerator__);
							bVar3 = System_Collections_Generic_List_Enumerator<object>.MoveNext( &stack0xffffffffffffffb8,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_MoveNext__);
							System_Collections_Generic_List_Enumerator<object>.Dispose(&stack0xffffffffffffffb8,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_Dispose__);
							if (this.Roster != null) {
								Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		this.wasRunning = true;
		Wardraft_Match_MatchDirector.HookCombat(this,method_02);
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
		if (((bVar3) && (this._Phase_k__BackingField == 2)) && (fVar21 = UnityEngine_Time.get_unscaledTime(), this.nextRejoinSnap <= fVar21)) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextRejoinSnap = fVar21 + 0.5;
			if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_DzRejoin.Snapshot();
		}
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
		if (((bVar3) && (this._Phase_k__BackingField == 2)) && (fVar21 = UnityEngine_Time.get_unscaledTime(), this.nextSeen <= fVar21)) {
			fVar21 = UnityEngine_Time.get_unscaledTime();
			this.nextSeen = fVar21 + 0.25;
			Wardraft_Match_MatchDirector.RefreshSeen(this,0x0,in_x2);
		}
		bVar3 = Wardraft_Match_MatchNet.get_Online();
		if (this.wasOnline == bVar3) {
			if ((this.rejoinPending & bVar3) != 0) {
				this.rejoinPending = false;
				this.helloAcked = false;
				this.nextHello = 0.0;
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar21 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				this.lastAuthorityStateAt = fVar21;
				this.resumeRequestPending = false;
				this.stallSince = -1.0;
				this.authorityHoldUntil = -1.0;
				fStack_54 = (float)this._MatchId_k__BackingField;
				pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
				fStack_58 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
				pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_58);
				pSVar18 = System_String.Format("[Match] Back in the match after being between sessions: match {0} kept, asking authority {1} for the state.",pIVar10,pIVar11);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar18);
		LAB_027e1584:
				pMVar15 = Method_System_Array_Empty<byte>__;
				lVar17 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar17 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar17 = *(long *)(pMVar15 + 0x38);
				}
				lVar17 = *(long *)(lVar17 + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				if (*(int *)(lVar17 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar17 = *(long *)(*(long *)(pMVar15 + 0x38) + 0x10);
				if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
					lVar17 = func_0x025e34b4();
				}
				in_x2 = 0x0;
				Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar17 + 0xb8),0);
			}
		}
		else {
			this.wasOnline = bVar3;
			this.rejoinPending = false;
			Wardraft_Match_MatchDirector.ResetAll(this,method_03);
			this.helloAcked = false;
			this.nextHello = 0.0;
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar21 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			this.lastAuthorityStateAt = fVar21;
			this.resumeRequestPending = false;
			this.stallSince = -1.0;
			this.authorityHoldUntil = -1.0;
			if (bVar3) goto LAB_027e1584;
		}
		if (((fVar22 < 0.0 && 0.0 <= fVar20) && 2.0 < fVar19 - fVar20) && bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			this.authorityHoldUntil = fVar19 + 1.5;
			this.resumeRequestPending = true;
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(method_00);
			this.lastAuthorityStateAt = fVar19;
			this.stallSince = -1.0;
			fStack_54 = fVar23;
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_54);
			fStack_58 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
			in_x2 = func_0x02600b74(int_TypeInfo,&fStack_58);
			iStack_5c = Wardraft_Match_MatchNet.get_LocalActor();
			pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_5c);
			pSVar18 = System_String.Format("[Match] Back after {0:F1} s paused / frozen: authority {1}, me {2}; holding authority ticks 1.5 s, then asking for the state.",pIVar10,in_x2,pIVar11);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar18);
		}
		pWVar12 = this.spawns;
		if (pWVar12 == null) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			map = Wardraft_Match_MatchDirector.get_Map(pWVar9);
			if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
			}
			ppWVar1 = &this.spawns;
			probe = Wardraft_Match_PhysicsMapProbe.ForMap(map);
			pMVar15 = extraout_x1_04;
			if (probe != null) {
				pSVar13 = this.rng;
				if (pSVar13 == null) goto LAB_027e1b60;
				uVar7 = (*(pSVar13.klass.vtable)._5_Next.methodPtr) (pSVar13,(pSVar13.klass.vtable)._5_Next.method);
				in_x2 = (ulong)uVar7;
				pWVar12 =  func_0x02600c80(Wardraft_Match_SpawnSelector_TypeInfo);
				Wardraft_Match_SpawnSelector.ctor(pWVar12,probe,uVar7);
				*ppWVar1 = pWVar12;
				func_0x026009b8(ppWVar1,pWVar12);
				pMVar15 = extraout_x1_05;
			}
			pWVar12 = *ppWVar1;
			if (pWVar12 != null) goto LAB_027e178c;
		}
		else {
		LAB_027e178c:
			in_x2 = 0x0;
			uVar7 = this._Phase_k__BackingField & 0xfe;
			if (uVar7 != 2) {
				uVar7 = 8;
			}
			Wardraft_Match_SpawnSelector.Warm(pWVar12,uVar7);
			pMVar15 = extraout_x1_06;
		}
		pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(this,pMVar15);
		if (pWVar14 == null) {
		LAB_027e17e0:
			this.helloAcked = false;
		LAB_027e17e4:
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			if (this.nextHello <= fVar19) {
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				this.nextHello = fVar19 + 1.0;
				Wardraft_Match_MatchDirector.SendHello(this,0,in_x2);
			}
		}
		else {
			pWVar14 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method_04);
			if (pWVar14 == null) {
		LAB_027e1b60:
				ThrowNullReferenceException();
			}
			iVar6 = pWVar14.actor;
			iVar8 = Wardraft_Match_MatchNet.get_LocalActor();
			if ((iVar6 != iVar8) || (bVar4 = Wardraft_Match_MatchDirector.get_AwaitingAdmission(this,method_05), bVar4)) goto LAB_027e17e0;
			if (this.helloAcked == false) goto LAB_027e17e4;
		}
		bVar4 = Wardraft_Match_MatchNet.get_IsAuthority();
		pMVar15 = extraout_x1_07;
		if (bVar3) {
			iVar6 = Wardraft_Match_MatchNet.get_AuthorityActor();
			Wardraft_Match_MatchDirector.NoteAuthority(this,iVar6,in_x2);
			pMVar15 = extraout_x1_08;
		}
		if (bVar4) {
			bVar16 = this.wasAuthority ^ 1;
		}
		else {
			bVar16 = 0;
		}
		if ((bVar16 & bVar3) != 0) {
			fStack_54 = (float)Wardraft_Match_MatchNet.get_LocalActor();
			pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
			iStack_5c = CONCAT31(iStack_5c._1_3_,this._Phase_k__BackingField);
			pIVar11 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_5c);
			iVar6 = this._PhaseEndMs_k__BackingField;
			iVar8 = Wardraft_Match_MatchNet.get_NowMs();
			fStack_58 = (float)(iVar6 - iVar8) / 1000.0;
			if (fStack_58 <= 0.0) {
				fStack_58 = 0.0;
			}
			arg2 = func_0x02600b74(float_TypeInfo,&fStack_58);
			pSVar18 = System_String.Format("[Match] I am the match authority now (actor {0}): carrying on at {1}, {2:F0} s left.",pIVar10,pIVar11,arg2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar18);
			this.dirty = true;
			this.stallSince = -1.0;
			pMVar15 = extraout_x1_09;
		}
		bVar2 = false;
		this.wasAuthority = bVar4;
		if ((bVar3) && (bVar4)) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			bVar2 = fVar19 < this.authorityHoldUntil;
			pMVar15 = extraout_x1_10;
		}
		if ((this.resumeRequestPending != false) && (!bVar2 || !bVar4)) {
			this.resumeRequestPending = false;
			if (bVar4) {
				bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar15);
				pMVar15 = extraout_x1_11;
				if (bVar5) goto LAB_027e1adc;
			}
			else {
				fStack_54 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
				pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_54);
				pSVar18 = System_String.Format("[Match] After the pause: asking authority {0} for the state.",pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar18);
			}
			pMVar15 = Method_System_Array_Empty<byte>__;
			lVar17 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
			if (lVar17 == 0) {
				func_0x025e3510(Method_System_Array_Empty<byte>__);
				lVar17 = *(long *)(pMVar15 + 0x38);
			}
			lVar17 = *(long *)(lVar17 + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			if (*(int *)(lVar17 + 0xe0) == 0) {
				func_0x02600b6c();
			}
			lVar17 = *(long *)(*(long *)(pMVar15 + 0x38) + 0x10);
			if ((*(byte *)(lVar17 + 0x135) & 1) == 0) {
				lVar17 = func_0x025e34b4();
			}
			Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar17 + 0xb8),0);
			pMVar15 = extraout_x1_12;
		}
		LAB_027e1adc:
		bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar15);
		pMVar15 = method_06;
		if ((!bVar5) && (0.0 <= this.inheritSince)) {
			Wardraft_Match_MatchDirector.EndInherit(this,method_06);
			pMVar15 = extraout_x1_13;
		}
		if (bVar4) {
			if ((!bVar2) && (bVar3 = Wardraft_Match_MatchDirector.InheritDone(this,pMVar15), bVar3)) {
				this.stateKnown = true;
				Wardraft_Match_MatchDirector.SafeAuthorityTick(this,method_07);
			}
		}
		else if (bVar3) {
			Wardraft_Match_MatchDirector.WatchAuthority(this,pMVar15);
			Wardraft_Match_MatchDirector.RoundClockReplica(this,method_08);
		}
		return;
	}

	public bool get_AwaitingAdmission()
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_RosterEntry_o *pWVar4;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;

		bVar2 = Wardraft_Match_MatchNet.get_Online();
		if (((bVar2) && (bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar2)) && (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_01), !bVar2)) {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
			if (((bVar2) && (bVar2 = Wardraft_Match_MatchDirector.get_PhaseKnown(this,method_02), bVar2)) && ((this._Phase_k__BackingField & 0xfe) == 2)) {
				pWVar4 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method_03);
				if (pWVar4 == null) {
					return false;
				}
				iVar1 = pWVar4.actor;
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
				if ((iVar1 == iVar3) && (pWVar4.inMatch == false)) {
					iVar1 = this.admissionAnsweredActor;
					iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
					return iVar1 != iVar3;
				}
			}
		}
		return false;
	}

	private bool InheritDone()
	{
		int actor;
		bool bVar1;
		int iVar2;
		Wardraft_Match_DeathmatchSettings_o *pWVar3;
		undefined8 *puVar4;
		Wardraft_Match_MatchDirector_c *pWVar5;
		MethodInfo *method_00;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar7;
		System_Object_array *args;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar9;
		long lVar10;
		System_String_o **ppSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_int__o *__this_00;
		Wardraft_Match_IMatchTransport_o *pWVar14;
		int iVar15;
		int iVar16;
		int iVar17;
		float fVar18;
		float fVar19;
		float fStack_9c;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		undefined1 auStack_80 [16];
		Il2CppObject *pIStack_70;
		int iStack_58;
		int iStack_54;

		auStack_80._0_8_ = 0x0;
		auStack_80._8_4_ = 0;
		auStack_80._12_4_ = 0;
		pIStack_70 = 0x0;
		bVar1 = Wardraft_Match_MatchDirector.get_Inheriting(this,method);
		if (bVar1) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar3 == null) goto LAB_027e3d34;
			fVar19 = pWVar3.stateResendInterval;
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			__this_00 = this.actorScratch;
			pWVar14 = Wardraft_Match_MatchNet.Transport;
			if (pWVar14 == null) {
				if (__this_00 == null) goto LAB_027e3d34;
				__this_00._size = 0;
				__this_00._version = __this_00._version + 1;
			}
			else {
				lVar10 = *(long *)pWVar14;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar4 = (undefined8 *)(lVar10 + (long)(*piVar13 + 7) * 0x10 + 0x138);
							goto LAB_027e37dc;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar4 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,7);
		LAB_027e37dc:
				(*(code *)*puVar4)(pWVar14,__this_00,puVar4[1]);
				__this_00 = this.actorScratch;
				if (__this_00 == null) goto LAB_027e3d34;
			}
			if (fVar19 <= 0.5) {
				fVar19 = 0.5;
			}
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_98,__this_00, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_80._0_8_ = CONCAT44(SStack_98._list._4_4_,(int)SStack_98._list);
			auStack_80._8_4_ = SStack_98._index;
			auStack_80._12_4_ = SStack_98._version;
			pIStack_70 = SStack_98._current;
			iVar16 = 0;
			iVar17 = 0;
			iVar15 = 0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar1) {
				actor = (int)pIStack_70;
				if ((0 < (int)pIStack_70) && ((int)pIStack_70 != iVar2)) {
					iVar15 = iVar15 + 1;
					bVar1 = System_Collections_Generic_HashSet<int>.Contains(this.inheritAnswered,(int)pIStack_70,  Method_System_Collections_Generic_HashSet<int>_Contains__);
					if (!bVar1) {
						iVar17 = iVar17 + 1;
						bVar1 = Wardraft_Match_MatchNet.IsActive(actor);
						iVar16 = iVar16 + (uint)bVar1;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			if (0.0 <= this.inheritSince) {
				if (iVar17 == 0) {
					SStack_98._list._0_4_ = iVar15;
					pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_98);
					ppSVar11 = &"all {0} answered";
		LAB_027e3cf0:
					pMVar9 = 0x0;
					pSVar7 = System_String.Format(*ppSVar11,pIVar6);
		LAB_027e3d08:
					Wardraft_Match_MatchDirector.FinishInherit(this,pSVar7,pMVar9);
					goto LAB_027e3d10;
				}
				SStack_98._list._0_4_ = iVar17;
				if (iVar16 == 0) {
					pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					fVar18 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
					if (fVar19 <= fVar18 - this.inheritSince) {
						pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_98);
						ppSVar11 = &"{0} not answering are away / loading";
						goto LAB_027e3cf0;
					}
				}
				pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				fVar18 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
				if (fVar19 <= fVar18 - this.inheritAskAt) {
					if (2 < this.inheritAsks) {
						args = func_0x02600adc(object___TypeInfo,4);
						pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_98);
						if (args == null) {
		LAB_027e3d34:
							ThrowNullReferenceException();
						}
						if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) {
		LAB_027e3d40:
							uVar8 = func_0x02600cac();
							FUN_02600b5c(uVar8,0);
						}
						if ((int)args.Length == 0) {
		LAB_027e3d3c:
							ThrowIndexOutOfRangeException();
						}
						args[0] = pIVar6;
						func_0x026009b8(args.m_Items,pIVar6);
						iStack_54 = iVar16;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_54);
						if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027e3d40;
						if ((uint)args.Length < 2) goto LAB_027e3d3c;
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						iStack_58 = this.inheritAsks;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_58);
						if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027e3d40;
						if ((uint)args.Length < 3) goto LAB_027e3d3c;
						args[2] = pIVar6;
						func_0x026009b8(args.m_Items + 2,pIVar6);
						pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar5 = func_0x02600b6c();
						}
						fStack_9c = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
						fStack_9c = fStack_9c - this.inheritSince;
						pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_9c);
						if ((pIVar6 != null) && (lVar10 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027e3d40;
						if ((uint)args.Length < 4) goto LAB_027e3d3c;
						args[3] = pIVar6;
						func_0x026009b8(args.m_Items + 3,pIVar6);
						pMVar9 = 0x0;
						pSVar7 = System_String.Format("[Match] D11 {0} player(s) ({1} active) did not answer {2} state requests in {3:F1} s.",args);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar7);
						pSVar7 = "asks used up";
						goto LAB_027e3d08;
					}
					this.inheritAsks = this.inheritAsks + 1;
					pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
					this.inheritAskAt = fVar19;
					pMVar9 = Method_System_Array_Empty<byte>__;
					lVar10 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
					if (lVar10 == 0) {
						func_0x025e3510(Method_System_Array_Empty<byte>__);
						lVar10 = *(long *)(pMVar9 + 0x38);
					}
					lVar10 = *(long *)(lVar10 + 0x10);
					if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
						lVar10 = func_0x025e34b4();
					}
					if (*(int *)(lVar10 + 0xe0) == 0) {
						func_0x02600b6c();
					}
					lVar10 = *(long *)(*(long *)(pMVar9 + 0x38) + 0x10);
					if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
						lVar10 = func_0x025e34b4();
					}
					Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar10 + 0xb8),0);
				}
			}
			else {
				if (iVar15 == 0) goto LAB_027e3d10;
				pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
				this.inheritSince = fVar19;
				fVar19 = Wardraft_Match_MatchDirector.get_Clock(method_00);
				this.inheritAskAt = fVar19;
				this.inheritAsks = 1;
				this.inheritCopy = false;
				if (this.inheritAnswered == null) goto LAB_027e3d34;
				System_Collections_Generic_HashSet<int>.Clear(this.inheritAnswered, Method_System_Collections_Generic_HashSet<int>_Clear__);
				pMVar9 = Method_System_Array_Empty<byte>__;
				lVar10 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar10 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar10 = *(long *)(pMVar9 + 0x38);
				}
				lVar10 = *(long *)(lVar10 + 0x10);
				if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
					lVar10 = func_0x025e34b4();
				}
				if (*(int *)(lVar10 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar10 = *(long *)(*(long *)(pMVar9 + 0x38) + 0x10);
				if ((*(byte *)(lVar10 + 0x135) & 1) == 0) {
					lVar10 = func_0x025e34b4();
				}
				Wardraft_Match_MatchNet.Send(0xb7,**(undefined8 **)(lVar10 + 0xb8),0);
				SStack_98._list._0_4_ = iVar2;
				pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_98);
				iStack_54 = this.previousAuthority;
				arg1 = func_0x02600b74(int_TypeInfo,&iStack_54);
				iStack_58 = iVar15;
				arg2 = func_0x02600b74(int_TypeInfo,&iStack_58);
				pSVar7 = System_String.Format("[Match] D11 I am the match authority (actor {0}, previous {1}) without the round: holding, asking the {2} other player(s) for their copy.",pIVar6,arg1,arg2);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar7);
			}
			bVar1 = false;
		}
		else {
		LAB_027e3d10:
			bVar1 = true;
		}
		return bVar1;
	}

	private bool FinishInherit(string why)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		System_Object_array *args;
		long lVar4;
		Il2CppObject *pIVar5;
		System_String_o *message;
		undefined8 uVar6;
		MethodInfo *method_00;
		int iStack_40;
		float fStack_3c;
		byte abStack_38 [4];
		int iStack_34;

		bVar2 = this.inheritCopy;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			if (bVar2 == false) goto LAB_027e572c;
		LAB_027e56a8:
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Match_MatchDirector._InheritAdoptions_k__BackingField;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector._InheritAdoptions_k__BackingField = iVar1 + 1;
		}
		else {
			if (bVar2 != false) goto LAB_027e56a8;
		LAB_027e572c:
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Match_MatchDirector. _InheritFreshStarts_k__BackingField;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector._InheritFreshStarts_k__BackingField = iVar1 + 1;
		}
		if (this.inheritCopy == false) {
			message = System_String.Concat("[Match] D11 no live copy of the round in the room (",why,"): starting fresh.");
		LAB_027e59a4:
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Debug.Log(message);
			Wardraft_Match_MatchDirector.EndInherit(this,method_00);
			this.dirty = true;
			return true;
		}
		args = func_0x02600adc(object___TypeInfo,5);
		if ((why != null) && (lVar4 = func_0x02600b70(why,(((args.obj).klass)._1).element_class), lVar4 == 0)) {
		LAB_027e59f8:
			uVar6 = func_0x02600cac();
			FUN_02600b5c(uVar6,0);
		}
		if ((int)args.Length != 0) {
			args[0] = why;
			func_0x026009b8(args.m_Items,why);
			iStack_34 = this._MatchId_k__BackingField;
			pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_34);
			if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027e59f8;
			if (1 < (uint)args.Length) {
				args[1] = pIVar5;
				func_0x026009b8(args.m_Items + 1,pIVar5);
				abStack_38[0] = this._Phase_k__BackingField;
				pIVar5 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_38);
				if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027e59f8;
				if (2 < (uint)args.Length) {
					args[2] = pIVar5;
					func_0x026009b8(args.m_Items + 2,pIVar5);
					iVar1 = this._PhaseEndMs_k__BackingField;
					iVar3 = Wardraft_Match_MatchNet.get_NowMs();
					fStack_3c = (float)(iVar1 - iVar3) / 1000.0;
					if (fStack_3c <= 0.0) {
						fStack_3c = 0.0;
					}
					pIVar5 = func_0x02600b74(float_TypeInfo,&fStack_3c);
					if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027e59f8;
					if (3 < (uint)args.Length) {
						args[3] = pIVar5;
						func_0x026009b8(args.m_Items + 3,pIVar5);
						iStack_40 = this._MatchStartMs_k__BackingField;
						pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_40);
						if ((pIVar5 != null) && (lVar4 = func_0x02600b70(pIVar5,(((args.obj).klass)._1).element_class), lVar4 == 0)) goto LAB_027e59f8;
						if (4 < (uint)args.Length) {
							args[4] = pIVar5;
							func_0x026009b8(args.m_Items + 4,pIVar5);
							message = System_String.Format("[Match] D11 inherited round carried on ({0}): match {1} {2}, {3:F0} s left, start {4}.",args);
							goto LAB_027e59a4;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void EndInherit()
	{
		System_Collections_Generic_HashSet_int__o *pSVar1;
		System_Int32_array *array;
		MethodInfo *extraout_x1;

		pSVar1 = this.inheritAnswered;
		this.inheritSince = -1.0;
		this.inheritAsks = 0;
		this.inheritCopy = false;
		if (pSVar1 != null) {
			if (0 < pSVar1._lastIndex) {
				System_Array.Clear(pSVar1._slots,0,pSVar1._lastIndex);
				array = pSVar1._buckets;
				System_Array.Clear(array,0,(int)array.Length);
				pSVar1._count = 0;
				pSVar1._lastIndex = 0;
				pSVar1._freeList = -1;
			}
			pSVar1._version = pSVar1._version + 1;
			return;
		}
		ThrowNullReferenceException(0,method);
	}

	private void WatchAuthority()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_String_o *format;
		bool bVar3;
		int iVar4;
		int iVar5;
		float fVar6;
		Wardraft_Match_MatchDirector_c *pWVar7;
		undefined8 *puVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		System_Object_array *args;
		Il2CppObject *pIVar11;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		long lVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Match_IMatchTransport_o *pWVar16;
		float fVar17;
		System_Collections_Generic_List_int__o *pSVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		byte abStack_ac [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		undefined1 auStack_90 [16];
		Il2CppObject *pIStack_80;

		auStack_90._0_8_ = 0x0;
		auStack_90._8_4_ = 0;
		auStack_90._12_4_ = 0;
		pIStack_80 = 0x0;
		fVar21 = this.lastAuthorityStateAt;
		pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar7 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
		if (fVar21 < 0.0) {
			this.lastAuthorityStateAt = fVar19;
			return;
		}
		fVar19 = fVar19 - this.lastAuthorityStateAt;
		fVar21 = Wardraft_Match_MatchDirector.SilentAuthoritySeconds;
		if (this._PhaseEndMs_k__BackingField == 0) {
			iVar4 = 0;
		LAB_027e4700:
			bVar1 = false;
		}
		else {
			iVar4 = Wardraft_Match_MatchNet.get_NowMs();
			iVar4 = iVar4 - this._PhaseEndMs_k__BackingField;
			if (this._PhaseEndMs_k__BackingField == 0) goto LAB_027e4700;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.PastEndSeconds, Wardraft_Match_MatchDirector_TypeInfo);
			bVar1 = iVar5 < iVar4;
		}
		if (((fVar21 < fVar19) || (bVar1)) || (this.deputyActor != 0)) {
			if (this.stallSince < 0.0) {
				pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				fVar20 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
				this.stallSince = fVar20;
			}
			pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			fVar20 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
			if ((this.nextAuthorityAsk <= fVar20) && (Wardraft_Match_MatchNet.Transport != null)) {
				fVar20 = (float)Wardraft_Match_MatchNet.get_AuthorityActor();
				fVar6 = (float)Wardraft_Match_MatchNet.get_LocalActor();
				pWVar16 = Wardraft_Match_MatchNet.Transport;
				if (pWVar16 != null) {
					lVar13 = *(long *)pWVar16;
					pSVar18 = this.actorScratch;
					uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar14 != 0) {
						piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(Wardraft_Match_IMatchTransport_c **)(piVar15 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
								puVar8 = (undefined8 *)(lVar13 + (long)(*piVar15 + 7) * 0x10 + 0x138);
								goto LAB_027e4804;
							}
							uVar14 = uVar14 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar14 != 0);
					}
					puVar8 = (undefined8 *)func_0x025e35b8(pWVar16,Wardraft_Match_IMatchTransport_TypeInfo,7);
		LAB_027e4804:
					(*(code *)*puVar8)(pWVar16,pSVar18,puVar8[1]);
					if (this.actorScratch != null) {
						System_Collections_Generic_List<int>.GetEnumerator(&SStack_a8,this.actorScratch,  Method_System_Collections_Generic_List<int>_GetEnumerator__);
						auStack_90._0_8_ = CONCAT44(SStack_a8._list._4_4_,SStack_a8._list._0_4_);
						fVar17 = 0.0;
						auStack_90._8_4_ = SStack_a8._index;
						auStack_90._12_4_ = SStack_a8._version;
						pIStack_80 = SStack_a8._current;
						while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
							fVar17 = (float)((int)fVar17 + (uint)((int)pIStack_80._0_4_ < (int)fVar6 && (pIStack_80._0_4_ != fVar6 && (0 < (int)pIStack_80._0_4_ && pIStack_80._0_4_ != fVar20))));
						}
						System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_90,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
						pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar7 = func_0x02600b6c();
						}
						fVar6 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
						if (fVar6 - this.stallSince < Wardraft_Match_MatchDirector.AuthorityAskInterval * (float)(int)fVar17) {
							return;
						}
						pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar7 = func_0x02600b6c();
						}
						fVar6 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
						pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
						this.nextAuthorityAsk = fVar6 + Wardraft_Match_MatchDirector.AuthorityAskInterval;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
						}
						iVar5 = pWVar7.static_fields._AuthorityRequests_k__BackingField;
						if ((pWVar7._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
						}
						pWVar7.static_fields._AuthorityRequests_k__BackingField = iVar5 + 1;
						if (fVar19 <= fVar21) {
							abStack_ac[0] = this._Phase_k__BackingField;
							pIVar9 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_ac);
							SStack_a8._list._0_4_ = (float)iVar4 / 1000.0;
							pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_a8);
							pSVar10 = System_String.Format("{0} {1:F0} s past its end",pIVar9,pIVar11);
						}
						else {
							SStack_a8._list._0_4_ = fVar19;
							pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
							pSVar10 = System_String.Format("match authority silent {0:F0} s",pIVar9);
						}
						bVar3 = Wardraft_Match_MatchNet.RequestAuthority(pSVar10);
						args = func_0x02600adc(object___TypeInfo,6);
						SStack_a8._list._0_4_ = fVar20;
						pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_a8);
						if (args != null) {
							if ((pIVar9 != null) && (lVar13 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar13 == 0)) {
		LAB_027e4d30:
								uVar12 = func_0x02600cac();
								FUN_02600b5c(uVar12,0);
							}
							if ((int)args.Length != 0) {
								args[0] = pIVar9;
								func_0x026009b8(args.m_Items,pIVar9);
								format = "[Match] Authority actor {0} is silent ({1}{2}{3}): rank {4} asks to take over: {5}.";
								pSVar10 = "";
								if (fVar21 < fVar19) {
									SStack_a8._list._0_4_ = fVar19;
									pIVar9 = func_0x02600b74(float_TypeInfo,&SStack_a8);
									pSVar10 = System_String.Format("no state for {0:F1} s",pIVar9);
								}
								if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e4d30;
								if (1 < (uint)args.Length) {
									args[1] = pSVar10;
									func_0x026009b8(args.m_Items + 1,pSVar10);
									ppSVar2 = &"";
									if ((bool)(bVar1 & fVar21 < fVar19)) {
										ppSVar2 = &", ";
									}
									pSVar10 = *ppSVar2;
									if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e4d30;
									if (2 < (uint)args.Length) {
										args[2] = pSVar10;
										func_0x026009b8(args.m_Items + 2,pSVar10);
										pSVar10 = "";
										if (bVar1) {
											abStack_ac[0] = this._Phase_k__BackingField;
											pIVar9 =  func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_ac);
											SStack_a8._list._0_4_ = (float)iVar4 / 1000.0;
											pIVar11 = func_0x02600b74(float_TypeInfo,&SStack_a8);
											pSVar10 = System_String.Format("{0} {1:F1} s past its end",pIVar9,pIVar11);
										}
										if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e4d30;
										if (3 < (uint)args.Length) {
											args[3] = pSVar10;
											func_0x026009b8(args.m_Items + 3,pSVar10);
											SStack_a8._list._0_4_ = fVar17;
											pIVar9 = func_0x02600b74(int_TypeInfo,&SStack_a8);
											if ((pIVar9 != null) && (lVar13 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e4d30;
											if (4 < (uint)args.Length) {
												args[4] = pIVar9;
												func_0x026009b8(args.m_Items + 4,pIVar9);
												ppSVar2 = &"requested";
												if (!bVar3) {
													ppSVar2 = &"not possible here";
												}
												pSVar10 = *ppSVar2;
												if ((pSVar10 != null) && (lVar13 = func_0x02600b70(pSVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e4d30;
												if (5 < (uint)args.Length) {
													args[5] = pSVar10;
													func_0x026009b8(args.m_Items + 5,pSVar10);
													pSVar10 = System_String.Format(format,args);
													if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c(UnityEngine_Debug_TypeInfo);
													}
													UnityEngine_Debug.LogWarning(pSVar10);
													return;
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
				ThrowNullReferenceException();
			}
		}
		else {
			this.stallSince = -1.0;
		}
		return;
	}

	private void HookCombat()
	{
		Wardraft_Combat_CombatNetwork_o **ppWVar1;
		System_Action_int__c *pSVar2;
		bool bVar3;
		System_Action_KillInfo__o *pSVar4;
		System_Action_int__o *pSVar5;
		System_Delegate_o *pSVar6;
		long lVar7;
		System_Action_int__o *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_Combat_CombatNetwork_o *pWVar9;
		Wardraft_Combat_CombatNetwork_o *pWVar10;
		System_Action_int__o *a;

		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Combat_CombatNetwork_TypeInfo,method);
		}
		pWVar10 = this.hookedCombat;
		pWVar9 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
		if (pWVar9 != pWVar10) {
			if (pWVar10 != null) {
				pSVar4 = func_0x02600c80(System_Action<KillInfo>_TypeInfo);
				System_Action<KillInfo>.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchDirector_OnKilled__,null);
				Wardraft_Combat_CombatNetwork.remove_PlayerKilled(pWVar10,pSVar4);
				pWVar10 = this.hookedCombat;
				pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Match_MatchDirector_OnLeaverBodyGone__, 0x0);
				if (pWVar10 == null) goto LAB_027e2f8c;
				Wardraft_Combat_CombatNetwork.remove_LeaverBodyGone(pWVar10,pSVar5);
			}
			ppWVar1 = &this.hookedCombat;
			*ppWVar1 = pWVar9;
			func_0x026009b8(ppWVar1,pWVar9);
			pWVar9 = *ppWVar1;
			if (pWVar9 != null) {
				pSVar4 = func_0x02600c80(System_Action<KillInfo>_TypeInfo);
				System_Action<KillInfo>.ctor(pSVar4,this, (longlong)Method_Wardraft_Match_MatchDirector_OnKilled__,null);
				Wardraft_Combat_CombatNetwork.add_PlayerKilled(pWVar9,pSVar4);
				pWVar9 = this.hookedCombat;
				pSVar5 = func_0x02600c80(System_Action<int>_TypeInfo);
				System_Action<int>.ctor(pSVar5,this, (longlong)Method_Wardraft_Match_MatchDirector_OnLeaverBodyGone__, 0x0);
				if (pWVar9 != null) {
					a = pWVar9.LeaverBodyGone;
					do {
						pSVar6 = System_Delegate.Combine(a,pSVar5);
						pSVar2 = System_Action<int>_TypeInfo;
						if (pSVar6 == null) {
							lVar7 = 0;
						}
						else {
							lVar7 = func_0x02600b70(pSVar6,System_Action<int>_TypeInfo);
							if (lVar7 == 0) {
								ThrowInvalidCastException(pSVar6,pSVar2);
							}
						}
						pSVar8 = func_0x025c3720(&pWVar9.LeaverBodyGone,lVar7,a);
						bVar3 = a != pSVar8;
						a = pSVar8;
					} while (bVar3);
					return;
				}
		LAB_027e2f8c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnLeaverBodyGone(int actor)
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_RosterEntry_o *pWVar2;
		MethodInfo *method_01;
		System_Action_o *pSVar3;
		undefined1 auVar4 [16];
		int iStack_24;

		method_01 = (ulong)(uint)actor;
		__this_00 = this;
		iStack_24 = 0;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(__this_00,method_01);
		if ((bVar1) && (this._Phase_k__BackingField == 2)) {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
			if ((!bVar1) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1)) {
				if (this.leaverUid == null) {
		LAB_027e5b14:
					ThrowNullReferenceException();
				}
				bVar1 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.leaverUid,actor,&iStack_24,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
				if (bVar1) {
					if (this.Roster == null) goto LAB_027e5b14;
					pWVar2 = Wardraft_Match_MatchRoster.ByUid(this.Roster,iStack_24);
					if (pWVar2 != null) {
						pWVar2.deaths = pWVar2.deaths + 1;
						if (this.Roster == null) goto LAB_027e5b14;
						Wardraft_Match_MatchRoster.Changed(this.Roster);
						pSVar3 = this.StateChanged;
						this.dirty = true;
						if (pSVar3 != null) {
							(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
						}
					}
				}
			}
		}
		return;
	}

	private void OnKilled(KillInfo k)
	{
		int actor;
		bool bVar1;
		Wardraft_Match_RosterEntry_o *pWVar2;
		System_Action_o *pSVar3;
		undefined1 auVar4 [16];
		int iStack_24;

		auVar4._8_8_ = k;
		auVar4._0_8_ = this;
		iStack_24 = 0;
		bVar1 = Wardraft_Match_MatchDirector.get_Running(auVar4._0_8_,auVar4._8_8_);
		if (!bVar1) {
			return;
		}
		if (this._Phase_k__BackingField != 2) {
			return;
		}
		if (this.Roster == null) goto LAB_027e5c84;
		pWVar2 = Wardraft_Match_MatchRoster.ByActor(this.Roster,k.victim);
		if (pWVar2 == null) {
			if (this.leaverUid == null) goto LAB_027e5c84;
			bVar1 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.leaverUid,k.victim,&iStack_24,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
			if (bVar1) {
				if (this.Roster == null) goto LAB_027e5c84;
				pWVar2 = Wardraft_Match_MatchRoster.ByUid(this.Roster,iStack_24);
				if (pWVar2 != null) {
					if ((this.Roster == null) || (pWVar2 = Wardraft_Match_MatchRoster.ByUid(this.Roster,iStack_24), pWVar2 == null)) goto LAB_027e5c84;
					pWVar2.deaths = pWVar2.deaths + 1;
					if (((k.self & 1U) == 0) && ((actor = k.killer, actor != 0 && (actor != k.victim)))) {
						if (this.Roster == null) goto LAB_027e5c84;
						pWVar2 = Wardraft_Match_MatchRoster.ByActor(this.Roster,actor);
						if (pWVar2 != null) {
							pWVar2.kills = pWVar2.kills + 1;
						}
					}
					if (this.Roster == null) goto LAB_027e5c84;
					Wardraft_Match_MatchRoster.Changed(this.Roster);
					goto LAB_027e5c48;
				}
			}
		}
		if (this.Roster == null) {
		LAB_027e5c84:
			ThrowNullReferenceException();
		}
		Wardraft_Match_MatchRoster.RecordDeath(this.Roster,k.victim,k.killer,(bool)(k.self & 1));
		LAB_027e5c48:
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar1) {
			this.dirty = true;
		}
		pSVar3 = this.StateChanged;
		if (pSVar3 != null) {
			(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
		}
		return;
	}

	private void ResetAll()
	{
		bool bVar1;
		System_Collections_Generic_List_object__o *__this_00;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		System_Collections_Generic_List_RosterEntry__o *collection;
		System_Collections_Generic_List_Enumerator_T__o SStack_48;

		SStack_48._list = 0x0;
		SStack_48._index = 0;
		SStack_48._version = 0;
		SStack_48._current = 0x0;
		if (this.lastSeen != null) {
			System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.Clear(this.lastSeen,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_Clear__);
			this._Phase_k__BackingField = 0;
			this._PhaseEndMs_k__BackingField = 0;
			this.stateKnown = false;
			this.currentAuthority = 0;
			this.previousAuthority = 0;
			Wardraft_Match_MatchDirector.EndInherit(this,method_00);
			this.stateFrom = 0;
			this.admissionAnsweredActor = 0;
			this._MatchStartMs_k__BackingField = 0;
			this.lastFreshStateAt = -1.0;
			this.deputyActor = 0;
			this.unconfirmedEndMs = 0;
			this.tickFailSince = -1.0;
			if (this.drops != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
				Wardraft_Match_MatchDirector.ClearMove(this,"a new session",in_x2);
				this._WavesDone_k__BackingField = 0;
				if (this.Roster != null) {
					collection = this.Roster.entries;
					__this_00 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(__this_00,collection, Method_System_Collections_Generic_List<RosterEntry>__ctor__);
					if (__this_00 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_48,__this_00,  Method_System_Collections_Generic_List<RosterEntry>_GetEnumerator__);
						while( true ) {
							bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_MoveNext__);
							if (!bVar1) break;
							*(undefined4 *)((long)&SStack_48._current[1].klass + 4) = 0;
							*(undefined2 *)&SStack_48._current[2].monitor = 0;
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_48,  Method_System_Collections_Generic_List_Enumerator<RosterEntry>_Dispose__);
						if (this.Roster != null) {
							Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void AuthorityTick()
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		System_Byte_array *payload;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Match_RosterEntry_o *__this_00;
		Wardraft_Match_MatchDirector_c *pWVar9;
		Wardraft_Match_MatchDirector_c *extraout_x0;
		Wardraft_Match_DeathmatchSettings_o *pWVar10;
		byte phase;
		MethodInfo *method_00;
		MethodInfo *in_x2;
		MethodInfo *in_x3;
		System_Collections_Generic_List_RosterEntry__c *pSVar11;
		long lVar12;
		ulong uVar13;
		int *piVar14;
		System_Collections_Generic_List_RosterEntry__o *pSVar15;
		float fVar16;

		iVar3 = Wardraft_Match_MatchNet.get_NowMs();
		Wardraft_Match_MatchDirector.SyncConnected(this,iVar3,in_x2);
		if ((this.Roster != null) && (pSVar15 = this.Roster.entries, pSVar15 != null)) {
			pSVar11 = pSVar15.klass;
			uVar1._0_1_ = (pSVar11._2).rank;
			uVar1._1_1_ = (pSVar11._2).minimumAlignment;
			uVar13 = (ulong)uVar1;
			if (uVar13 != 0) {
				piVar14 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar6 = &(pSVar11.vtable)._0_Equals + *piVar14;
						goto LAB_027e5d74;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			in_x2 = 0x0;
			pVVar6 = (VirtualInvokeData *)func_0x025e35b8(pSVar15);
		LAB_027e5d74:
			plVar7 = (long *)(*pVVar6.methodPtr)(pSVar15,pVVar6.method);
			iVar5 = 0;
			iVar4 = 0;
			do {
				lVar12 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_027e5dfc;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				in_x2 = 0x0;
				puVar8 = (undefined8 *)func_0x025e35b8(plVar7);
		LAB_027e5dfc:
				uVar13 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar13 & 1) == 0) {
					if (plVar7 == (long *)0x0) goto LAB_027e5eec;
					lVar12 = *plVar7;
					uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
					if (uVar13 == 0) goto LAB_027e5ec4;
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					goto LAB_027e5eac;
				}
				lVar12 = *plVar7;
				uVar13 = (ulong)*(ushort *)(lVar12 + 0x12e);
				if (uVar13 != 0) {
					piVar14 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
							goto LAB_027e5e58;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				in_x2 = 0x0;
				puVar8 = (undefined8 *)func_0x025e35b8(plVar7);
		LAB_027e5e58:
				__this_00 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				bVar2 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				if (bVar2) {
					iVar4 = iVar4 + 1;
					iVar5 = iVar5 + (uint)__this_00.ready;
				}
			} while( true );
		}
		goto LAB_027e6298;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_027e5eac:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar12 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_027e5ee0;
			}
		}
		LAB_027e5ec4:
		in_x2 = 0x0;
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7);
		LAB_027e5ee0:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_027e5eec:
		pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch(pWVar9);
		if (bVar2) {
			Wardraft_Match_MatchDirector.DeathmatchTick(this,iVar3,in_x2);
		}
		else {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
			if ((bVar2) && (this._Phase_k__BackingField < 2)) {
				Wardraft_Match_MatchDirector.PubLobbyTick(this,iVar3,in_x2);
			}
			else {
				switch(this._Phase_k__BackingField) {
				case 0:
					if ((iVar5 == 1) && (iVar4 == 1)) {
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						fVar16 = pWVar10.allReadyCountdown;
					}
					else {
						if (iVar4 < 2) break;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						lVar12 = 0x20;
						if (iVar5 != iVar4) {
							lVar12 = 0x1c;
						}
						fVar16 = *(float *)((long)&pWVar10.klass + lVar12);
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar10 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
						}
					}
					iVar4 = Wardraft_Match_MatchDirector.Ms(fVar16,pWVar10);
					in_x2 = (ulong)(uint)(iVar4 + iVar3);
					phase = 1;
		code_r0x027e610c:
					Wardraft_Match_MatchDirector.SetPhase(this,phase,(int)in_x2,in_x3);
					break;
				case 1:
					if ((iVar5 == 0) && (iVar4 < 2)) {
						phase = 0;
						in_x2 = 0x0;
						goto code_r0x027e610c;
					}
					if ((0 < iVar4) && (iVar5 == iVar4)) {
						iVar4 = this._PhaseEndMs_k__BackingField;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						iVar5 = Wardraft_Match_MatchDirector.Ms(pWVar10.allReadyCountdown,pWVar10);
						if (iVar5 < iVar4 - iVar3) {
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
							if (pWVar10 == null) goto LAB_027e6298;
							iVar4 = Wardraft_Match_MatchDirector.Ms(pWVar10.allReadyCountdown,pWVar10);
							in_x2 = (ulong)(uint)(iVar4 + iVar3);
							Wardraft_Match_MatchDirector.SetPhase(this,1,iVar4 + iVar3,in_x3);
						}
					}
					if (-1 < iVar3 - this._PhaseEndMs_k__BackingField) {
		code_r0x027e6198:
						Wardraft_Match_MatchDirector.StartMatch(this,iVar3,in_x2);
					}
					break;
				case 2:
					Wardraft_Match_MatchDirector.TickWaves(this,iVar3,in_x2);
					Wardraft_Match_MatchDirector.ExpireRejoins(this,iVar3,in_x2);
					if (-1 < iVar3 - this._PhaseEndMs_k__BackingField) {
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						iVar4 = Wardraft_Match_MatchDirector.Ms(pWVar10.freeRoam,pWVar10);
						in_x2 = (ulong)(uint)(iVar4 + iVar3);
						phase = 3;
						goto code_r0x027e610c;
					}
					break;
				case 3:
					if (-1 < iVar3 - this._PhaseEndMs_k__BackingField) {
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						fVar16 = pWVar10.fadeToResults;
						pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
						if (pWVar10 == null) goto LAB_027e6298;
						iVar4 = Wardraft_Match_MatchDirector.Ms(fVar16 + pWVar10.resultsLength,pWVar10);
						in_x2 = (ulong)(uint)(iVar4 + iVar3);
						phase = 4;
						goto code_r0x027e610c;
					}
					break;
				case 4:
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar10 == null) goto LAB_027e6298;
					bVar2 = Wardraft_Match_MatchDirector.AllReadyOnResults(this,iVar3,pWVar10.resultsLength,in_x2);
					if (bVar2) goto code_r0x027e6198;
					if (-1 < iVar3 - this._PhaseEndMs_k__BackingField) {
						Wardraft_Match_MatchDirector.EndResults(this,method_00);
					}
				}
			}
		}
		if (this.dirty == false) {
		LAB_027e61cc:
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			if ((this.nextHeartbeat <= fVar16) && (bVar2 = Wardraft_Match_MatchNet.get_Online(), bVar2)) {
				Wardraft_Match_MatchDirector.SendState(this,0,in_x2);
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				goto LAB_027e624c;
			}
		}
		else {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			if (fVar16 < this.nextSend) goto LAB_027e61cc;
			Wardraft_Match_MatchDirector.SendState(this,0,in_x2);
			this.dirty = false;
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			this.nextSend = fVar16 + 0.1;
			pWVar9 = extraout_x0;
		LAB_027e624c:
			fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
			pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar10 == null) {
		LAB_027e6298:
				ThrowNullReferenceException();
			}
			this.nextHeartbeat = fVar16 + pWVar10.stateResendInterval;
		}
		if (this._MoveTarget_k__BackingField != null) {
			if ((0 < this._MoveTarget_k__BackingField._stringLength) && (bVar2 = Wardraft_Match_MatchNet.get_Online(), bVar2)) {
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				if (this.nextMoveSend <= fVar16) {
					pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar9 = func_0x02600b6c();
					}
					fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
					pWVar10 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar10 != null) {
						this.nextMoveSend = fVar16 + pWVar10.stateResendInterval;
						if (this._MoveTarget_k__BackingField != null) {
							if (this._MoveTarget_k__BackingField._stringLength < 1) {
								return;
							}
							if (this.w != null) {
								Wardraft_Network_Items_NetWriter.Clear(this.w);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.Int(this.w,this._MoveRound_k__BackingField);
									if (this.w != null) {
										Wardraft_Network_Items_NetWriter.ShortString(this.w,this._MoveTarget_k__BackingField);
										if (this.w != null) {
											payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
											Wardraft_Match_MatchNet.Send(0xd7,payload,0);
											if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											iVar3 = Wardraft_Match_MatchDirector. _MoveSends_k__BackingField;
											if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
											Wardraft_Match_MatchDirector._MoveSends_k__BackingField = iVar3 + 1;
											if (0.0 <= this.moveSentAt) {
												return;
											}
											if ((pWVar9._2).cctor_finished == 0) {
												pWVar9 = func_0x02600b6c();
											}
											fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
											this.moveSentAt = fVar16;
											return;
										}
									}
								}
							}
						}
						ThrowNullReferenceException();
					}
					goto LAB_027deba4;
				}
			}
			return;
		}
		LAB_027deba4:
		ThrowNullReferenceException();
	}

	private static int Ms(float s)
	{
		int iVar1;
		double dVar2;
		double dVar3;
		double dStack_28;

		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar3 = (double)(s * 1000.0);
		dVar2 = (double)func_0x05699b50(dVar3,&dStack_28);
		if (0.0 <= s * 1000.0) {
			if (dVar2 != 0.5) {
				dStack_28 = (double)(long)(dVar3 + 0.5);
				goto LAB_027de23c;
			}
			dVar2 = 1.0;
		}
		else {
			if (dVar2 != -0.5) {
				dStack_28 = (double)(long)(dVar3 + -0.5);
				goto LAB_027de23c;
			}
			dVar2 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar2;
		}
		LAB_027de23c:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	private void ExpireRejoins(int now)
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		bool bVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		undefined8 uVar8;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		System_Collections_Generic_List_RosterEntry__c *pSVar9;
		long lVar10;
		System_Action_o *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_RosterEntry__o *pSVar14;
		UnityEngine_ILogger_o *pUVar15;

		iVar1 = this._MatchStartMs_k__BackingField;
		if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = Wardraft_Match_DzRejoin.WindowOpen(now - iVar1);
		if (bVar4) {
			return;
		}
		if ((this.Roster != null) && (pSVar14 = this.Roster.entries, pSVar14 != null)) {
			pSVar9 = pSVar14.klass;
			uVar2._0_1_ = (pSVar9._2).rank;
			uVar2._1_1_ = (pSVar9._2).minimumAlignment;
			uVar12 = (ulong)uVar2;
			if (uVar12 != 0) {
				piVar13 = &((pSVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar5 = &(pSVar9.vtable)._0_Equals + *piVar13;
						goto LAB_027e9568;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e9568:
			plVar6 = (long *)(*pVVar5.methodPtr)(pSVar14,pVVar5.method);
			bVar4 = false;
			do {
				lVar10 = *plVar6;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_027e95dc;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e95dc:
				uVar12 = (*(code *)*puVar7)(plVar6,puVar7[1]);
				if ((uVar12 & 1) == 0) {
					if (plVar6 == (long *)0x0) goto LAB_027e96cc;
					lVar10 = *plVar6;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar12 == 0) goto LAB_027e96a4;
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					goto LAB_027e968c;
				}
				lVar10 = *plVar6;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_027e9638;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar7 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e9638:
				lVar10 = (*(code *)*puVar7)(plVar6,puVar7[1]);
				if (*(char *)(lVar10 + 0x2c) != '\0') {
					bVar4 = true;
					*(undefined1 *)(lVar10 + 0x2c) = 0;
				}
			} while( true );
		}
		goto LAB_027e9760;
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_027e968c:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_027e96c0;
			}
		}
		LAB_027e96a4:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_027e96c0:
		(*(code *)*puVar7)(plVar6,puVar7[1]);
		LAB_027e96cc:
		if (!bVar4) {
			return;
		}
		if (this.Roster != null) {
			Wardraft_Match_MatchRoster.Changed(this.Roster);
			pSVar11 = this.StateChanged;
			this.dirty = true;
			if (pSVar11 != null) {
				(*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = "[Match] 7:00: the DRAFT ZONE rejoin window is over.";
			uVar8 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar8 = extraout_x1_00;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar15 = UnityEngine_Debug.s_Logger;
			lVar10 = *(long *)pUVar15;
			uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar7 = (undefined8 *)(lVar10 + (long)(*piVar13 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(pUVar15,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar7)(pUVar15,3,pSVar3,puVar7[1]);
			return;
		}
		LAB_027e9760:
		ThrowNullReferenceException();
	}

	private void PubLobbyTick(int now)
	{
		System_String_o **ppSVar1;
		int iVar2;
		int capacity;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		Wardraft_Match_MatchDirector_c *method_00;
		long *plVar8;
		undefined8 *puVar9;
		Wardraft_Match_RosterEntry_o *__this_00;
		System_Object_array *args;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		Wardraft_Match_DeathmatchSettings_o *method_01;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		MethodInfo *pMVar13;
		System_Collections_Generic_List_RosterEntry__c *pSVar14;
		long lVar15;
		System_Action_o *pSVar16;
		ulong uVar17;
		int *piVar18;
		System_Collections_Generic_List_RosterEntry__o *pSVar19;
		System_String_o *pSVar20;
		int iVar21;
		float fVar22;
		float fVar23;
		int iStack_7c;
		int iStack_78;
		float fStack_74;
		int aiStack_68 [2];

		pMVar13 = (ulong)(uint)now;
		aiStack_68[0] = 0;
		aiStack_68[1] = 0;
		if (this._Phase_k__BackingField == 1) {
			if (now - this._PhaseEndMs_k__BackingField < 0) {
				return;
			}
			Wardraft_Match_MatchDirector.StartMatch(this,now,method);
			return;
		}
		if (this._PhaseEndMs_k__BackingField == 0) {
			if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			fVar22 = Wardraft_Match_DzPubLobby.get_Window();
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar6 = Wardraft_Match_MatchDirector.Ms(fVar22,method_00);
			Wardraft_Match_MatchDirector.SetPhase(this,0,iVar6 + now,in_x3);
			fStack_74 = Wardraft_Match_DzPubLobby.get_Window();
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_74);
			pSVar11 = System_String.Format("[Match] Pub DRAFT ZONE lobby window opens ({0:F0} s).",pIVar10);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar11);
			return;
		}
		fVar22 = Wardraft_Match_MatchDirector.get_LobbyElapsed(this,pMVar13);
		if ((this.Roster != null) && (pSVar19 = this.Roster.entries, pSVar19 != null)) {
			pSVar14 = pSVar19.klass;
			uVar3._0_1_ = (pSVar14._2).rank;
			uVar3._1_1_ = (pSVar14._2).minimumAlignment;
			uVar17 = (ulong)uVar3;
			if (uVar17 != 0) {
				piVar18 = &((pSVar14._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar7 = &(pSVar14.vtable)._0_Equals + *piVar18;
						goto LAB_027e7e5c;
					}
					uVar17 = uVar17 - 1;
					piVar18 = piVar18 + 4;
				} while (uVar17 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar19,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e7e5c:
			plVar8 = (long *)(*pVVar7.methodPtr)(pSVar19,pVVar7.method);
			iVar21 = 0;
			iVar6 = 0;
			do {
				lVar15 = *plVar8;
				uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
				if (uVar17 != 0) {
					piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
							goto LAB_027e7ed4;
						}
						uVar17 = uVar17 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar17 != 0);
				}
				puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e7ed4:
				uVar17 = (*(code *)*puVar9)(plVar8,puVar9[1]);
				if ((uVar17 & 1) == 0) {
					if (plVar8 == (long *)0x0) goto LAB_027e7fd0;
					lVar15 = *plVar8;
					uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar17 == 0) goto LAB_027e7fa8;
					piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					goto LAB_027e7f90;
				}
				lVar15 = *plVar8;
				uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
				if (uVar17 != 0) {
					piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar18 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
							goto LAB_027e7f30;
						}
						uVar17 = uVar17 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar17 != 0);
				}
				puVar9 = (undefined8 *) func_0x025e35b8(plVar8,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e7f30:
				__this_00 = (*(code *)*puVar9)(plVar8,puVar9[1]);
				bVar5 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				if (bVar5) {
					iVar6 = iVar6 + 1;
					iVar21 = iVar21 + (uint)__this_00.ready;
				}
			} while( true );
		}
		goto LAB_027e849c;
		while( true ) {
			uVar17 = uVar17 - 1;
			piVar18 = piVar18 + 4;
			if (uVar17 == 0) break;
		LAB_027e7f90:
			if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
				goto LAB_027e7fc4;
			}
		}
		LAB_027e7fa8:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_027e7fc4:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_027e7fd0:
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar2 = Wardraft_Match_MatchDirector.Capacity;
		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzPubLobby_TypeInfo);
		}
		bVar5 = Wardraft_Match_DzPubLobby.ReadyAllowed(fVar22,iVar6,iVar2);
		if ((0 < iVar21) && (!bVar5)) {
			if ((this.Roster != null) && (pSVar19 = this.Roster.entries, pSVar19 != null)) {
				pSVar14 = pSVar19.klass;
				uVar4._0_1_ = (pSVar14._2).rank;
				uVar4._1_1_ = (pSVar14._2).minimumAlignment;
				uVar17 = (ulong)uVar4;
				if (uVar17 != 0) {
					piVar18 = &((pSVar14._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar18 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar7 = &(pSVar14.vtable)._0_Equals + *piVar18;
							goto LAB_027e80a0;
						}
						uVar17 = uVar17 - 1;
						piVar18 = piVar18 + 4;
					} while (uVar17 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar19,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo, 0);
		LAB_027e80a0:
				plVar8 = (long *)(*pVVar7.methodPtr)(pSVar19,pVVar7.method);
				do {
					lVar15 = *plVar8;
					uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar18 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_027e8100;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e8100:
					uVar17 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					if ((uVar17 & 1) == 0) {
						if (plVar8 == (long *)0x0) goto LAB_027e81e0;
						lVar15 = *plVar8;
						uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
						if (uVar17 == 0) goto LAB_027e81b8;
						piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						goto LAB_027e81a0;
					}
					lVar15 = *plVar8;
					uVar17 = (ulong)*(ushort *)(lVar15 + 0x12e);
					if (uVar17 != 0) {
						piVar18 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar18 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
								goto LAB_027e815c;
							}
							uVar17 = uVar17 - 1;
							piVar18 = piVar18 + 4;
						} while (uVar17 != 0);
					}
					puVar9 = (undefined8 *) func_0x025e35b8(plVar8,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e815c:
					lVar15 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					*(undefined1 *)(lVar15 + 0x28) = 0;
				} while( true );
			}
			goto LAB_027e849c;
		}
		goto LAB_027e8224;
		while( true ) {
			uVar17 = uVar17 - 1;
			piVar18 = piVar18 + 4;
			if (uVar17 == 0) break;
		LAB_027e81a0:
			if (*(System_IDisposable_c **)(piVar18 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar15 + (long)*piVar18 * 0x10 + 0x138);
				goto LAB_027e81d4;
			}
		}
		LAB_027e81b8:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_027e81d4:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_027e81e0:
		if (this.Roster == null) goto LAB_027e849c;
		Wardraft_Match_MatchRoster.Changed(this.Roster);
		pSVar16 = this.StateChanged;
		this.dirty = true;
		if (pSVar16 != null) {
			(*(code *)pSVar16.invoke_impl)(pSVar16.method_code,pSVar16.method);
		}
		LAB_027e8224:
		Wardraft_Match_MatchDirector.CountPlayers(this,aiStack_68 + 1,aiStack_68,in_x3);
		iVar21 = aiStack_68[0];
		iVar2 = aiStack_68[1];
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		capacity = Wardraft_Match_MatchDirector.Capacity;
		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzPubLobby_TypeInfo);
		}
		pMVar13 = 0x0;
		bVar5 = Wardraft_Match_DzPubLobby.ShouldCount(fVar22,iVar2,iVar21,capacity);
		if (!bVar5) {
			return;
		}
		args = func_0x02600adc(object___TypeInfo,4);
		if ((Wardraft_Match_DzPubLobby_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_DzPubLobby_TypeInfo);
		}
		fVar23 = Wardraft_Match_DzPubLobby.get_Window();
		pSVar11 = "[Match] Pub DRAFT ZONE lobby: {0} at {1:F1} s, {2} player(s) playing ({3} connected): 3-2-1.";
		ppSVar1 = &"everyone ready";
		if (fVar23 <= fVar22) {
			ppSVar1 = &"window over";
		}
		if (args == null) {
		LAB_027e849c:
			ThrowNullReferenceException();
		}
		pSVar20 = *ppSVar1;
		if ((pSVar20 != null) && (lVar15 = func_0x02600b70(pSVar20,(((args.obj).klass)._1).element_class), lVar15 == 0)) {
		LAB_027e84ac:
			uVar12 = func_0x02600cac();
			FUN_02600b5c(uVar12,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pSVar20;
			func_0x026009b8(args.m_Items,pSVar20);
			fStack_74 = fVar22;
			pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_74);
			if ((pIVar10 != null) && (lVar15 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027e84ac;
			if (1 < (uint)args.Length) {
				args[1] = pIVar10;
				func_0x026009b8(args.m_Items + 1,pIVar10);
				iStack_78 = iVar2;
				pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_78);
				if ((pIVar10 != null) && (lVar15 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027e84ac;
				if (2 < (uint)args.Length) {
					args[2] = pIVar10;
					func_0x026009b8(args.m_Items + 2,pIVar10);
					iStack_7c = iVar6;
					pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_7c);
					if ((pIVar10 != null) && (lVar15 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027e84ac;
					if (3 < (uint)args.Length) {
						args[3] = pIVar10;
						func_0x026009b8(args.m_Items + 3,pIVar10);
						pSVar11 = System_String.Format(pSVar11,args);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar11);
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						method_01 = Wardraft_Match_DeathmatchSettings.Get();
						if (method_01 != null) {
							iVar6 = Wardraft_Match_MatchDirector.Ms(method_01.allReadyCountdown,method_01);
							Wardraft_Match_MatchDirector.SetPhase(this,1,iVar6 + now,pMVar13);
							return;
						}
						goto LAB_027e849c;
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void CountPlayers(out int playing, out int ready)
	{
		ushort uVar1;
		bool bVar2;
		VirtualInvokeData *pVVar3;
		long *plVar4;
		undefined8 *puVar5;
		Wardraft_Match_RosterEntry_o *__this_00;
		System_Collections_Generic_List_RosterEntry__c *pSVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Collections_Generic_List_RosterEntry__o *pSVar10;

		*playing = 0;
		*ready = 0;
		pSVar6 = pSVar10.klass;
		uVar1._0_1_ = (pSVar6._2).rank;
		uVar1._1_1_ = (pSVar6._2).minimumAlignment;
		uVar8 = (ulong)uVar1;
		if (uVar8 != 0) {
			piVar9 = &((pSVar6._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
					pVVar3 = &(pSVar6.vtable)._0_Equals + *piVar9;
					goto LAB_027ea3c8;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		pVVar3 = (VirtualInvokeData *) func_0x025e35b8(pSVar10,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027ea3c8:
		plVar4 = (long *)(*pVVar3.methodPtr)(pSVar10,pVVar3.method);
		do {
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_027ea440;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027ea440:
			uVar8 = (*(code *)*puVar5)(plVar4,puVar5[1]);
			if ((uVar8 & 1) == 0) {
				if (plVar4 == (long *)0x0) {
					return;
				}
				lVar7 = *plVar4;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 == 0) goto LAB_027ea52c;
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				break;
			}
			lVar7 = *plVar4;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_027ea49c;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar5 = (undefined8 *) func_0x025e35b8(plVar4,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027ea49c:
			__this_00 = (*(code *)*puVar5)(plVar4,puVar5[1]);
			bVar2 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
			if (((bVar2) && (bVar2 = Wardraft_Match_MatchNet.IsActive(__this_00.actor), bVar2)) && (*playing = *playing + 1, __this_00.ready != false)) {
				*ready = *ready + 1;
			}
		} while( true );
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
				goto LAB_027ea548;
			}
		}
		LAB_027ea52c:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar4,System_IDisposable_TypeInfo,0);
		LAB_027ea548:
		(*(code *)*puVar5)(plVar4,puVar5[1]);
		return;
	}

	private bool AllReadyOnResults(int now, float resultsLength)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		MethodInfo *in_x3;
		int aiStack_28 [2];

		aiStack_28[0] = 0;
		aiStack_28[1] = 0;
		Wardraft_Match_MatchDirector.CountPlayers(this,aiStack_28 + 1,aiStack_28,in_x3);
		if ((0 < aiStack_28[1]) && (aiStack_28[0] == aiStack_28[1])) {
			iVar1 = this._PhaseEndMs_k__BackingField;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar4 != null) {
				iVar2 = Wardraft_Match_MatchDirector.Ms(pWVar4.fadeToResults + resultsLength,pWVar4);
				pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar4 != null) {
					iVar3 = Wardraft_Match_MatchDirector.Ms(pWVar4.fadeToResults,pWVar4);
					return iVar3 <= (now - iVar1) + iVar2;
				}
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	private void DeathmatchTick(int now)
	{
		byte bVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		Wardraft_Match_DeathmatchSettings_o *pWVar8;
		Il2CppObject *pIVar9;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_String_o *pSVar12;
		VirtualInvokeData *pVVar13;
		long *plVar14;
		undefined8 *puVar15;
		Wardraft_Match_RosterEntry_o *__this_00;
		undefined8 extraout_x0;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 extraout_x1;
		MethodInfo *method_01;
		System_Action_MatchPhase__MatchPhase__o *pSVar16;
		System_Action_o *pSVar17;
		System_Collections_Generic_List_RosterEntry__c *pSVar18;
		long lVar19;
		ulong uVar20;
		int *piVar21;
		System_Collections_Generic_List_RosterEntry__o *pSVar22;
		float fVar23;
		undefined1 auVar24 [16];
		undefined1 auStack_54 [12];
		undefined4 uStack_48;
		float fStack_44;

		bVar1 = this._Phase_k__BackingField;
		if (1 < bVar1) {
			if (bVar1 - 2 < 2) {
				if (now - this._PhaseEndMs_k__BackingField < 0) {
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar8 != null) {
					fVar23 = pWVar8.fadeToResults;
					pWVar8 = Wardraft_Match_DeathmatchSettings.Get();
					if (pWVar8 != null) {
						iVar6 = Wardraft_Match_MatchDirector.Ms(fVar23 + pWVar8.dmResultsLength,pWVar8);
						iVar6 = iVar6 + now;
						fStack_44 = 0.0;
						bVar1 = this._Phase_k__BackingField;
						if (bVar1 == 4) {
							if (this._PhaseEndMs_k__BackingField == iVar6) {
								return;
							}
							this._Phase_k__BackingField = 4;
							this._PhaseEndMs_k__BackingField = iVar6;
							this.dirty = true;
						}
						else {
							this._Phase_k__BackingField = 4;
							this._PhaseEndMs_k__BackingField = iVar6;
							this.dirty = true;
							uStack_48 = CONCAT31(uStack_48._1_3_,bVar1);
							pIVar9 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&uStack_48);
							auStack_54[0] = 4;
							pIVar10 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,auStack_54);
							pSVar12 = "[Match] {0} -> {1} ({2})";
							pSVar11 = "no timer";
							if (iVar6 != 0) {
								iVar7 = Wardraft_Match_MatchNet.get_NowMs();
								fStack_44 = (float)(iVar6 - iVar7) / 1000.0;
								pSVar11 = System_Single.ToString(fStack_44,&fStack_44, "F0");
								pSVar11 = System_String.Concat(pSVar11," s");
							}
							pSVar12 = System_String.Format(pSVar12,pIVar9,pIVar10,pSVar11);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.Log(pSVar12);
							pSVar16 = this.PhaseChanged;
							if (pSVar16 != null) {
								(*(code *)pSVar16.invoke_impl)(pSVar16.method_code,bVar1,4,pSVar16.method);
							}
						}
						pSVar17 = this.StateChanged;
						if (pSVar17 != null) {
							(*(code *)pSVar17.invoke_impl)(pSVar17.method_code,pSVar17.method);
						}
						return;
					}
				}
		LAB_027e7c14:
				ThrowNullReferenceException();
			}
			if (bVar1 != 4) {
				return;
			}
			if (now - this._PhaseEndMs_k__BackingField < 0) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar8 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar8 == null) goto LAB_027e7c14;
				bVar5 = Wardraft_Match_MatchDirector.AllReadyOnResults(this,now,pWVar8.dmResultsLength,method);
				if (!bVar5) {
					return;
				}
			}
		}
		Wardraft_Match_MatchDirector.ClearMove(this,"a new round",method);
		this._MatchStartMs_k__BackingField = now;
		iVar6 = this._MatchId_k__BackingField + 1;
		this._MatchId_k__BackingField = iVar6;
		this._WavesDone_k__BackingField = 0;
		this.nextDropId = iVar6 * 1000 | 1;
		if (this.Roster != null) {
			Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
			if (this.Roster != null) {
				Wardraft_Match_MatchRoster.ResetScores(this.Roster);
				if ((this.Roster != null) && (pSVar22 = this.Roster.entries, pSVar22 != null)) {
					pSVar18 = pSVar22.klass;
					uVar2._0_1_ = (pSVar18._2).rank;
					uVar2._1_1_ = (pSVar18._2).minimumAlignment;
					uVar20 = (ulong)uVar2;
					if (uVar20 != 0) {
						piVar21 = &((pSVar18._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
								pVVar13 = &(pSVar18.vtable)._0_Equals + *piVar21;
								goto LAB_027e8998;
							}
							uVar20 = uVar20 - 1;
							piVar21 = piVar21 + 4;
						} while (uVar20 != 0);
					}
					pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar22, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e8998:
					plVar14 = (long *)(*pVVar13.methodPtr)(pSVar22,pVVar13.method);
					do {
						lVar19 = *plVar14;
						uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
						if (uVar20 != 0) {
							piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar21 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
									goto LAB_027e8a10;
								}
								uVar20 = uVar20 - 1;
								piVar21 = piVar21 + 4;
							} while (uVar20 != 0);
						}
						puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e8a10:
						uVar20 = (*(code *)*puVar15)(plVar14,puVar15[1]);
						if ((uVar20 & 1) == 0) {
							if (plVar14 == (long *)0x0) goto LAB_027e8ae4;
							lVar19 = *plVar14;
							uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
							if (uVar20 == 0) goto LAB_027e8abc;
							piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
							goto LAB_027e8aa4;
						}
						lVar19 = *plVar14;
						uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
						if (uVar20 != 0) {
							piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar21 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
									puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
									goto LAB_027e8a6c;
								}
								uVar20 = uVar20 - 1;
								piVar21 = piVar21 + 4;
							} while (uVar20 != 0);
						}
						puVar15 = (undefined8 *) func_0x025e35b8(plVar14, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e8a6c:
						lVar19 = (*(code *)*puVar15)(plVar14,puVar15[1]);
						*(undefined1 *)(lVar19 + 0x2a) = 0;
					} while( true );
				}
			}
		}
		goto LAB_027e8e48;
		while( true ) {
			uVar20 = uVar20 - 1;
			piVar21 = piVar21 + 4;
			if (uVar20 == 0) break;
		LAB_027e8aa4:
			if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
				puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
				goto LAB_027e8ad8;
			}
		}
		LAB_027e8abc:
		puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_IDisposable_TypeInfo,0);
		LAB_027e8ad8:
		(*(code *)*puVar15)(plVar14,puVar15[1]);
		LAB_027e8ae4:
		if ((this.Roster != null) && (pSVar22 = this.Roster.entries, pSVar22 != null)) {
			pSVar18 = pSVar22.klass;
			uVar3._0_1_ = (pSVar18._2).rank;
			uVar3._1_1_ = (pSVar18._2).minimumAlignment;
			uVar20 = (ulong)uVar3;
			if (uVar20 != 0) {
				piVar21 = &((pSVar18._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar13 = &(pSVar18.vtable)._0_Equals + *piVar21;
						goto LAB_027e8b44;
					}
					uVar20 = uVar20 - 1;
					piVar21 = piVar21 + 4;
				} while (uVar20 != 0);
			}
			pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar22,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e8b44:
			plVar14 = (long *)(*pVVar13.methodPtr)(pSVar22,pVVar13.method);
			do {
				lVar19 = *plVar14;
				uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
				if (uVar20 != 0) {
					piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar21 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
							goto LAB_027e8bb4;
						}
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
				puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e8bb4:
				uVar20 = (*(code *)*puVar15)(plVar14,puVar15[1]);
				if ((uVar20 & 1) == 0) {
					if (plVar14 == (long *)0x0) goto LAB_027e8cc0;
					lVar19 = *plVar14;
					uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
					if (uVar20 == 0) goto LAB_027e8c98;
					piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
					goto LAB_027e8c80;
				}
				lVar19 = *plVar14;
				uVar20 = (ulong)*(ushort *)(lVar19 + 0x12e);
				if (uVar20 != 0) {
					piVar21 = (int *)(*(long *)(lVar19 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar21 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
							goto LAB_027e8c10;
						}
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
				puVar15 = (undefined8 *) func_0x025e35b8(plVar14,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e8c10:
				__this_00 = (*(code *)*puVar15)(plVar14,puVar15[1]);
				bVar5 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				__this_00.inMatch = bVar5;
				__this_00.ready = false;
				bVar5 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				__this_00.rejoinable = false;
				__this_00.startedIn = bVar5;
				__this_00.rejoinHp = 0;
			} while( true );
		}
		goto LAB_027e8e48;
		while( true ) {
			uVar20 = uVar20 - 1;
			piVar21 = piVar21 + 4;
			if (uVar20 == 0) break;
		LAB_027e8c80:
			if (*(System_IDisposable_c **)(piVar21 + -2) == System_IDisposable_TypeInfo) {
				puVar15 = (undefined8 *)(lVar19 + (long)*piVar21 * 0x10 + 0x138);
				goto LAB_027e8cb4;
			}
		}
		LAB_027e8c98:
		puVar15 = (undefined8 *)func_0x025e35b8(plVar14,System_IDisposable_TypeInfo,0);
		LAB_027e8cb4:
		(*(code *)*puVar15)(plVar14,puVar15[1]);
		LAB_027e8cc0:
		if (this.drops != null) {
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
			fStack_44 = (float)this._MatchId_k__BackingField;
			pIVar9 = func_0x02600b74(int_TypeInfo,&fStack_44);
			if ((this.Roster != null) && (pSVar22 = this.Roster.entries, pSVar22 != null)) {
				pSVar18 = pSVar22.klass;
				uVar4._0_1_ = (pSVar18._2).rank;
				uVar4._1_1_ = (pSVar18._2).minimumAlignment;
				uVar20 = (ulong)uVar4;
				if (uVar20 != 0) {
					piVar21 = &((pSVar18._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar21 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
							pVVar13 = &(pSVar18.vtable)._0_Equals + *piVar21;
							goto LAB_027e8d7c;
						}
						uVar20 = uVar20 - 1;
						piVar21 = piVar21 + 4;
					} while (uVar20 != 0);
				}
				pVVar13 = (VirtualInvokeData *) func_0x025e35b8(pSVar22, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027e8d7c:
				uStack_48 = (*pVVar13.methodPtr)(pSVar22,pVVar13.method);
				pIVar10 = func_0x02600b74(int_TypeInfo,&uStack_48);
				method_01 = 0x0;
				pSVar12 = System_String.Format("[Match] Match {0} starts: {1} players.",pIVar9,pIVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				auVar24._8_8_ = extraout_x1;
				auVar24._0_8_ = extraout_x0;
				pSVar17 = this.MatchReset;
				if (pSVar17 != null) {
					auVar24 = (*(code *)pSVar17.invoke_impl)(pSVar17.method_code,pSVar17.method);
				}
				fVar23 = Wardraft_Match_MatchDirector.get_MatchLength(auVar24._0_8_,auVar24._8_8_);
				method_00 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				iVar6 = Wardraft_Match_MatchDirector.Ms(fVar23,method_00);
				Wardraft_Match_MatchDirector.SetPhase(this,2,iVar6 + now,method_01);
				return;
			}
		}
		LAB_027e8e48:
		ThrowNullReferenceException();
	}

	private void RefreshSeen(List<int> connected)
	{
		ushort uVar1;
		undefined4 uVar2;
		undefined1 uVar3;
		bool bVar4;
		VirtualInvokeData *pVVar5;
		long *plVar6;
		undefined8 *puVar7;
		Wardraft_Match_RosterEntry_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Combat_PlayerCombatState_o *x;
		System_Collections_Generic_List_RosterEntry__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		System_Collections_Generic_List_RosterEntry__o *pSVar12;
		Wardraft_Match_MatchDirector_SeenState_o value;

		pSVar8 = pSVar12.klass;
		uVar1._0_1_ = (pSVar8._2).rank;
		uVar1._1_1_ = (pSVar8._2).minimumAlignment;
		uVar10 = (ulong)uVar1;
		if (uVar10 != 0) {
			piVar11 = &((pSVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
					pVVar5 = &(pSVar8.vtable)._0_Equals + *piVar11;
					goto LAB_027e3088;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		pVVar5 = (VirtualInvokeData *) func_0x025e35b8(pSVar12,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e3088:
		plVar6 = (long *)(*pVVar5.methodPtr)(pSVar12,pVVar5.method);
		do {
			lVar9 = *plVar6;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
						goto LAB_027e3114;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e3114:
			uVar10 = (*(code *)*puVar7)(plVar6,puVar7[1]);
			if ((uVar10 & 1) == 0) {
				if (plVar6 == (long *)0x0) {
					return;
				}
				lVar9 = *plVar6;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 == 0) goto LAB_027e32e8;
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				break;
			}
			lVar9 = *plVar6;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
						puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
						goto LAB_027e3170;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			puVar7 = (undefined8 *) func_0x025e35b8(plVar6,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e3170:
			__this_00 = (*(code *)*puVar7)(plVar6,puVar7[1]);
			bVar4 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
			if ((bVar4) && ((connected == 0x0 || (bVar4 = System_Collections_Generic_List<int>.Contains(connected,__this_00.actor,  Method_System_Collections_Generic_List<int>_Contains__), bVar4)))) {
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == null) {
					x = 0x0;
				}
				else {
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					x = Wardraft_Combat_CombatNetwork.FindPlayer(__this_01,__this_00.actor);
				}
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar4) {
					uVar2 = x._Health_k__BackingField;
					uVar3 = x._IsDead_k__BackingField;
					value.dead = (bool)uVar3;
					value.hp = uVar2;
					value._5_3_ = 0;
					value.damagedAt = x._LastDamagedAt_k__BackingField;
					System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.set_Item(this.lastSeen,__this_00.actor,value,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_set_Item__);
				}
			}
		} while( true );
		while( true ) {
			uVar10 = uVar10 - 1;
			piVar11 = piVar11 + 4;
			if (uVar10 == 0) break;
			if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
				puVar7 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
				goto LAB_027e3304;
			}
		}
		LAB_027e32e8:
		puVar7 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_027e3304:
		(*(code *)*puVar7)(plVar6,puVar7[1]);
		return;
	}

	private void SyncConnected(int now)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		System_String_o *format;
		bool bVar5;
		bool bVar6;
		bool bVar7;
		int iVar8;
		uint uVar9;
		int iVar10;
		int iVar11;
		Wardraft_Match_MatchDirector_c *pWVar12;
		undefined8 *puVar13;
		VirtualInvokeData *pVVar14;
		long *plVar15;
		Wardraft_Match_RosterEntry_o *pWVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *arg1;
		Il2CppObject *arg2;
		System_String_o *pSVar18;
		Wardraft_Combat_CombatNetwork_o *__this_00;
		Wardraft_Combat_PlayerCombatState_o *x;
		Wardraft_Combat_CombatSettings_o *pWVar19;
		System_Object_array *args;
		undefined8 uVar20;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar21;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		long lVar22;
		System_Int32_array *pSVar23;
		System_Collections_Generic_List_RosterEntry__c *pSVar24;
		ulong uVar25;
		System_Func_int__bool__o *pSVar26;
		int *piVar27;
		Wardraft_Match_IMatchTransport_o *pWVar28;
		System_Collections_Generic_List_RosterEntry__o *pSVar29;
		System_String_o **ppSVar30;
		Wardraft_Match_MatchRoster_o *__this_01;
		System_Collections_Generic_List_int__o *pSVar31;
		float fVar32;
		float fVar33;
		double dVar34;
		double dVar35;
		undefined1 auVar36 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		int iStack_e4;
		undefined1 auStack_e0 [16];
		Il2CppObject *pIStack_d0;
		Wardraft_Match_MatchDirector_SeenState_o WStack_c0;
		Wardraft_Match_MatchDirector_SeenState_o WStack_b0;
		float fStack_98;
		float fStack_94;

		WStack_b0.damagedAt = 0.0;
		WStack_b0.hp = 0;
		WStack_b0.dead = false;
		WStack_b0._5_3_ = 0;
		fStack_94 = 0.0;
		WStack_c0.damagedAt = 0.0;
		WStack_c0.hp = 0;
		WStack_c0.dead = false;
		WStack_c0._5_3_ = 0;
		auStack_e0._0_8_ = 0x0;
		auStack_e0._8_4_ = 0;
		auStack_e0._12_4_ = 0;
		pIStack_d0 = 0x0;
		pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar12 = func_0x02600b6c();
		}
		fVar32 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
		if ((fVar32 < this.nextSync) && (this.dirty == false)) {
			return;
		}
		pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar12 = func_0x02600b6c();
		}
		fVar32 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
		this.nextSync = fVar32 + 0.25;
		if ((Wardraft_Match_MatchNet.Transport == null) || (bVar5 = Wardraft_Match_MatchNet.get_Online(), !bVar5)) {
			pSVar31 = this.actorScratch;
			if (pSVar31 == null) goto LAB_027e7728;
			pSVar31._size = 0;
			pSVar31._version = pSVar31._version + 1;
			iVar8 = Wardraft_Match_MatchNet.get_LocalActor();
			pMVar21 = Method_System_Collections_Generic_List<int>_Add__;
			pSVar23 = pSVar31._items;
			pSVar31._version = pSVar31._version + 1;
			if (pSVar23 == null) goto LAB_027e7728;
			uVar9 = pSVar31._size;
			if (uVar9 < (uint)pSVar23.Length) {
				pSVar31._size = uVar9 + 1;
				pSVar23[(int)uVar9] = iVar8;
			}
			else {
				method = *(MethodInfo **)(*(long *)(*(long *)(pMVar21 + 0x20) + 0xc0) + 0x70);
				System_Collections_Generic_List<int>.AddWithResize(pSVar31,iVar8,method);
			}
		}
		else {
			pWVar28 = Wardraft_Match_MatchNet.Transport;
			if (pWVar28 == null) goto LAB_027e7728;
			lVar22 = *(long *)pWVar28;
			pSVar31 = this.actorScratch;
			uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
			if (uVar25 != 0) {
				piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar27 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar13 = (undefined8 *)(lVar22 + (long)(*piVar27 + 7) * 0x10 + 0x138);
						goto LAB_027e66d0;
					}
					uVar25 = uVar25 - 1;
					piVar27 = piVar27 + 4;
				} while (uVar25 != 0);
			}
			puVar13 = (undefined8 *)func_0x025e35b8(pWVar28,Wardraft_Match_IMatchTransport_TypeInfo,7);
		LAB_027e66d0:
			method = puVar13[1];
			(*(code *)*puVar13)(pWVar28,pSVar31);
		}
		Wardraft_Match_MatchDirector.RefreshSeen(this,this.actorScratch,method);
		if ((this.Roster != null) && (pSVar29 = this.Roster.entries, pSVar29 != null)) {
			pSVar24 = pSVar29.klass;
			uVar1._0_1_ = (pSVar24._2).rank;
			uVar1._1_1_ = (pSVar24._2).minimumAlignment;
			uVar25 = (ulong)uVar1;
			if (uVar25 != 0) {
				piVar27 = &((pSVar24._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar14 = &(pSVar24.vtable)._0_Equals + *piVar27;
						goto LAB_027e6750;
					}
					uVar25 = uVar25 - 1;
					piVar27 = piVar27 + 4;
				} while (uVar25 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar29,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e6750:
			plVar15 = (long *)(*pVVar14.methodPtr)(pSVar29,pVVar14.method);
			do {
				lVar22 = *plVar15;
				uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar25 != 0) {
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar27 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
							goto LAB_027e67dc;
						}
						uVar25 = uVar25 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar25 != 0);
				}
				puVar13 = (undefined8 *)func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e67dc:
				uVar25 = (*(code *)*puVar13)(plVar15,puVar13[1]);
				if ((uVar25 & 1) == 0) {
					if (plVar15 == (long *)0x0) goto LAB_027e7264;
					lVar22 = *plVar15;
					uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
					if (uVar25 == 0) goto LAB_027e723c;
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					goto LAB_027e7224;
				}
				lVar22 = *plVar15;
				uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar25 != 0) {
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar27 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
							goto LAB_027e6838;
						}
						uVar25 = uVar25 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar25 != 0);
				}
				puVar13 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e6838:
				pWVar16 = (*(code *)*puVar13)(plVar15,puVar13[1]);
				bVar5 = Wardraft_Match_RosterEntry.get_Connected(pWVar16);
				if (bVar5) {
					bVar5 = System_Collections_Generic_List<int>.Contains(this.actorScratch,pWVar16.actor,  Method_System_Collections_Generic_List<int>_Contains__);
					if (!bVar5) {
						SStack_100._list._0_4_ = pWVar16.uid;
						pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
						fStack_98 = (float)pWVar16.actor;
						arg1 = func_0x02600b74(int_TypeInfo,&fStack_98);
						iStack_e4 = this.actorScratch._size;
						arg2 = func_0x02600b74(int_TypeInfo,&iStack_e4);
						in_x4 = 0x0;
						pSVar18 = System_String.Format("[Match] roster: uid {0} actor {1} is not in the session any more (authority, {2} actors seen): left",pIVar17,arg1,arg2);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Debug.Log(pSVar18);
						System_Collections_Generic_Dictionary<int,_int>.set_Item(this.leaverUid,pWVar16.actor,pWVar16.uid,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
						pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar12 = func_0x02600b6c();
						}
						bVar5 = Wardraft_Match_MatchDirector.get_IsDeathmatch(pWVar12);
						if ((((bVar5) || (this._Phase_k__BackingField != 2)) || (pWVar16.inMatch == false)) || (pWVar16.uid < 1)) {
		LAB_027e6f2c:
							pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								pWVar12 = func_0x02600b6c();
							}
							bVar5 = Wardraft_Match_MatchDirector.get_IsDeathmatch(pWVar12);
							if (((!bVar5) && (this._Phase_k__BackingField == 2)) && ((pWVar16.inMatch != false && (0 < pWVar16.uid)))) {
								bVar6 = System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.TryGetValue(this.lastSeen,pWVar16.actor,&WStack_c0,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_TryGetValue__);
								bVar5 = WStack_c0.dead;
								uVar25 = WStack_c0._0_8_ & 0x100000000;
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar26 = Wardraft_Match_MatchDirector.LeaverBodyPending;
								if (pSVar26 == null) {
									if (uVar25 == 0 || !bVar6) goto LAB_027e7014;
								}
								else {
									if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
										pSVar26 = Wardraft_Match_MatchDirector.LeaverBodyPending;
									}
									uVar9 = (*(code *)pSVar26.invoke_impl) (pSVar26.method_code,pWVar16.actor,pSVar26.method);
									if ((bVar5 & bVar6) == 0 && (uVar9 & 1) == 0) {
		LAB_027e7014:
										pWVar16.deaths = pWVar16.deaths + 1;
									}
								}
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
									pWVar16.eliminated = true;
								}
								pWVar16.inMatch = false;
								SStack_100._list._0_4_ = pWVar16.uid;
								pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
								if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								ppSVar30 = &" for this round";
								if (Wardraft_CargoPlane_Destinations.MatchPrivate != false) {
									ppSVar30 = &" (a code: may drop back in)";
								}
								pSVar18 = System_String.Format("[Match] uid {0} left the DRAFT ZONE round: eliminated{1}.",pIVar17,*ppSVar30);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								UnityEngine_Debug.Log(pSVar18);
							}
						}
						else {
							pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								pWVar12 = func_0x02600b6c();
							}
							bVar5 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar12);
							if (!bVar5) goto LAB_027e6f2c;
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if (Wardraft_Combat_CombatNetwork._Main_k__BackingField == null) {
								x = 0x0;
							}
							else {
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								__this_00 = Wardraft_Combat_CombatNetwork. _Main_k__BackingField;
								x = Wardraft_Combat_CombatNetwork.FindPlayer(__this_00,pWVar16.actor);
							}
							bVar5 = System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.TryGetValue(this.lastSeen,pWVar16.actor,&WStack_b0,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_TryGetValue__);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar6) {
								fVar33 = WStack_b0.damagedAt;
								if (!bVar5) {
									fVar33 = -1.0;
								}
								fVar32 = x._LastDamagedAt_k__BackingField;
								if (x._LastDamagedAt_k__BackingField <= fVar33) {
									fVar32 = fVar33;
								}
							}
							else {
								fVar32 = WStack_b0.damagedAt;
								if (!bVar5) {
									fVar32 = -1.0;
								}
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar6) {
								iVar8 = x._Health_k__BackingField;
							}
							else if (bVar5) {
								iVar8 = WStack_b0.hp;
							}
							else {
								pWVar19 = Wardraft_Combat_CombatSettings.Get();
								iVar8 = pWVar19.maxHealth;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar6 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar6) {
								bVar6 = x._IsDead_k__BackingField != false;
							}
							else if (bVar5) {
								bVar6 = (bool)(WStack_b0.dead & 1);
							}
							else {
								bVar6 = false;
							}
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar7 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar5 && bVar7) {
								iVar10 = x._Health_k__BackingField;
								pWVar19 = Wardraft_Combat_CombatSettings.Get();
								if (((pWVar19.maxHealth <= iVar10) && (WStack_b0.hp < x._Health_k__BackingField)) && (x._LastDamagedAt_k__BackingField < 0.0)) {
									bVar6 = (bool)(WStack_b0.dead & 1);
									iVar8 = WStack_b0.hp;
								}
							}
							if (0.0 <= fVar32) {
								fVar33 = UnityEngine_Time.get_unscaledTime();
								if ((System_Math_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								fVar32 = (fVar33 - fVar32) * 1000.0;
								dVar35 = (double)fVar32;
								dVar34 = (double)func_0x05699b50(dVar35,&SStack_100);
								if (0.0 <= fVar32) {
									if (dVar34 == 0.5) {
										dVar34 = (double)CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list) + 1.0;
										goto LAB_027e6cb8;
									}
									dVar35 = (double)(long)(dVar35 + 0.5);
								}
								else if (dVar34 == -0.5) {
									dVar34 = (double)CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list) + -1.0;
		LAB_027e6cb8:
									dVar35 = (double)CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list);
									if (((long)(double)CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list) & 1U) != 0) {
										dVar35 = dVar34;
									}
								}
								else {
									dVar35 = (double)(long)(dVar35 + -0.5);
								}
								iVar10 = -0x80000000;
								if (dVar35 != INFINITY) {
									iVar10 = (int)dVar35;
								}
							}
							else {
								iVar10 = -1;
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
							}
							pSVar26 = Wardraft_Match_MatchDirector.LeaverBodyPending;
							if (pSVar26 != null) {
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
									pSVar26 = Wardraft_Match_MatchDirector.LeaverBodyPending;
								}
								uVar25 = (*(code *)pSVar26.invoke_impl) (pSVar26.method_code,pWVar16.actor,pSVar26.method);
								if ((uVar25 & 1) != 0) goto LAB_027e6f2c;
							}
							bVar5 = pWVar16.startedIn;
							iVar11 = this._MatchStartMs_k__BackingField;
							if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = Wardraft_Match_DzRejoin.MayRejoin(bVar5 != false,now - iVar11,iVar10);
							if (!bVar5) goto LAB_027e6f2c;
							pWVar16.rejoinable = true;
							pWVar19 = Wardraft_Combat_CombatSettings.Get();
							iVar11 = pWVar19.maxHealth;
							if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
							}
							iVar8 = Wardraft_Match_DzRejoin.RejoinHealth(iVar8,bVar6,iVar11);
							pWVar16.rejoinHp = iVar8;
							pWVar16.inMatch = false;
							args = func_0x02600adc(object___TypeInfo,4);
							SStack_100._list._0_4_ = pWVar16.uid;
							pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
							args[0] = pIVar17;
							func_0x026009b8(args.m_Items,pIVar17);
							fStack_98 = (float)(now - this._MatchStartMs_k__BackingField) / 1000.0;
							pIVar17 = func_0x02600b74(float_TypeInfo,&fStack_98);
							args[1] = pIVar17;
							func_0x026009b8(args.m_Items + 1,pIVar17);
							format = "[Match] uid {0} left the pub DRAFT ZONE round CALMLY at {1:F0} s (last damage {2}): may REJOIN before 7:00 with {3} HP.";
							pSVar18 = "none";
							if (-1 < iVar10) {
								fStack_94 = (float)iVar10 / 1000.0;
								pSVar18 = System_Single.ToString(fStack_94,&fStack_94, "F1");
								pSVar18 = System_String.Concat(pSVar18," s ago");
							}
							args[2] = pSVar18;
							func_0x026009b8(args.m_Items + 2,pSVar18);
							SStack_100._list._0_4_ = pWVar16.rejoinHp;
							pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
							args[3] = pIVar17;
							func_0x026009b8(args.m_Items + 3,pIVar17);
							pSVar18 = System_String.Format(format,args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							UnityEngine_Debug.Log(pSVar18);
						}
						pWVar16.actor = 0;
						pWVar16.ready = false;
						Wardraft_Match_MatchRoster.Changed(this.Roster);
						this.dirty = true;
					}
				}
			} while( true );
		}
		goto LAB_027e7728;
		while( true ) {
			uVar25 = uVar25 - 1;
			piVar27 = piVar27 + 4;
			if (uVar25 == 0) break;
		LAB_027e7224:
			if (*(System_IDisposable_c **)(piVar27 + -2) == System_IDisposable_TypeInfo) {
				puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
				goto LAB_027e7258;
			}
		}
		LAB_027e723c:
		puVar13 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		LAB_027e7258:
		(*(code *)*puVar13)(plVar15,puVar13[1]);
		LAB_027e7264:
		if ((this.Roster != null) && (pSVar29 = this.Roster.entries, pSVar29 != null)) {
			pSVar24 = pSVar29.klass;
			uVar2._0_1_ = (pSVar24._2).rank;
			uVar2._1_1_ = (pSVar24._2).minimumAlignment;
			uVar25 = (ulong)uVar2;
			if (uVar25 != 0) {
				piVar27 = &((pSVar24._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar14 = &(pSVar24.vtable)._0_Equals + *piVar27;
						goto LAB_027e72d8;
					}
					uVar25 = uVar25 - 1;
					piVar27 = piVar27 + 4;
				} while (uVar25 != 0);
			}
			pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar29,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e72d8:
			plVar15 = (long *)(*pVVar14.methodPtr)(pSVar29,pVVar14.method);
			do {
				lVar22 = *plVar15;
				uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar25 != 0) {
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar27 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
							goto LAB_027e7354;
						}
						uVar25 = uVar25 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar25 != 0);
				}
				puVar13 = (undefined8 *)func_0x025e35b8(plVar15,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e7354:
				auVar36 = (*(code *)*puVar13)(plVar15,puVar13[1]);
				pMVar21 = auVar36._8_8_;
				if ((auVar36._0_8_ & 1) == 0) {
					if (plVar15 == (long *)0x0) goto LAB_027e74ac;
					lVar22 = *plVar15;
					uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
					if (uVar25 == 0) goto LAB_027e7484;
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					goto LAB_027e746c;
				}
				lVar22 = *plVar15;
				uVar25 = (ulong)*(ushort *)(lVar22 + 0x12e);
				if (uVar25 != 0) {
					piVar27 = (int *)(*(long *)(lVar22 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar27 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
							goto LAB_027e73b0;
						}
						uVar25 = uVar25 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar25 != 0);
				}
				puVar13 = (undefined8 *) func_0x025e35b8(plVar15,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e73b0:
				pWVar16 = (*(code *)*puVar13)(plVar15,puVar13[1]);
				bVar5 = Wardraft_Match_RosterEntry.get_Connected(pWVar16);
				if (bVar5) {
					pSVar18 = Wardraft_Match_MatchNet.NameOf(pWVar16.actor);
					bVar5 = System_String.IsNullOrEmpty(pSVar18);
					if ((!bVar5) && (bVar5 = System_String.op_Inequality(pSVar18,"PLAYER"), bVar5)) {
						ppSVar30 = &pWVar16.name;
						if ((pSVar18 != *ppSVar30) && (bVar5 = System_String.op_Inequality(pSVar18,*ppSVar30), bVar5)) {
							*ppSVar30 = pSVar18;
							func_0x026009b8(ppSVar30,pSVar18);
							Wardraft_Match_MatchRoster.Changed(this.Roster);
							this.dirty = true;
						}
					}
				}
			} while( true );
		}
		goto LAB_027e7728;
		while( true ) {
			uVar25 = uVar25 - 1;
			piVar27 = piVar27 + 4;
			if (uVar25 == 0) break;
		LAB_027e746c:
			if (*(System_IDisposable_c **)(piVar27 + -2) == System_IDisposable_TypeInfo) {
				puVar13 = (undefined8 *)(lVar22 + (long)*piVar27 * 0x10 + 0x138);
				goto LAB_027e74a0;
			}
		}
		LAB_027e7484:
		puVar13 = (undefined8 *)func_0x025e35b8(plVar15,System_IDisposable_TypeInfo,0);
		LAB_027e74a0:
		(*(code *)*puVar13)(plVar15,puVar13[1]);
		pMVar21 = extraout_x1;
		LAB_027e74ac:
		pWVar16 = Wardraft_Match_MatchDirector.get_LocalEntry(this,pMVar21);
		if (pWVar16 == null) {
		LAB_027e74e8:
			iVar10 = Wardraft_Match_MatchNet.get_LocalActor();
			iVar8 = this._LocalUid_k__BackingField;
			iVar11 = Wardraft_Match_MatchNet.get_LocalActor();
			pSVar18 = Wardraft_Match_MatchNet.NameOf(iVar11);
			Wardraft_Match_MatchDirector.OnHello(this,iVar10,iVar8,pSVar18,in_x4);
		}
		else {
			pWVar16 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method_00);
			if (pWVar16 == null) goto LAB_027e7728;
			iVar8 = pWVar16.actor;
			iVar10 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar8 != iVar10) goto LAB_027e74e8;
		}
		if (this.actorScratch != null) {
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_100,this.actorScratch, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_e0._0_8_ = CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list);
			auStack_e0._8_4_ = SStack_100._index;
			auStack_e0._12_4_ = SStack_100._version;
			pIStack_d0 = SStack_100._current;
			while (bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar5) {
				iVar8 = (int)pIStack_d0;
				pWVar16 = Wardraft_Match_MatchRoster.ByActor(this.Roster,(int)pIStack_d0);
				if (pWVar16 == null) {
					__this_01 = this.Roster;
					pSVar18 = Wardraft_Match_MatchNet.NameOf(iVar8);
					Wardraft_Match_MatchRoster.Join(__this_01,-iVar8,iVar8,pSVar18);
					this.dirty = true;
				}
			}
			System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_e0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
			if ((this.Roster != null) && (pSVar29 = this.Roster.entries, pSVar29 != null)) {
				pSVar24 = pSVar29.klass;
				uVar3._0_1_ = (pSVar24._2).rank;
				uVar3._1_1_ = (pSVar24._2).minimumAlignment;
				uVar25 = (ulong)uVar3;
				if (uVar25 != 0) {
					piVar27 = &((pSVar24._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
							pVVar14 = &(pSVar24.vtable)._0_Equals + *piVar27;
							goto LAB_027e762c;
						}
						uVar25 = uVar25 - 1;
						piVar27 = piVar27 + 4;
					} while (uVar25 != 0);
				}
				pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar29, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo,0);
		LAB_027e762c:
				iVar8 = (*pVVar14.methodPtr)(pSVar29,pVVar14.method);
				while( true ) {
					iVar8 = iVar8 + -1;
					if (iVar8 < 0) {
						return;
					}
					if ((this.Roster == null) || (pSVar29 = this.Roster.entries, pSVar29 == null)) break;
					pSVar24 = pSVar29.klass;
					uVar4._0_1_ = (pSVar24._2).rank;
					uVar4._1_1_ = (pSVar24._2).minimumAlignment;
					uVar25 = (ulong)uVar4;
					if (uVar25 != 0) {
						piVar27 = &((pSVar24._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar27 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo) {
								pVVar14 = &(pSVar24.vtable)._0_Equals + *piVar27;
								goto LAB_027e76a8;
							}
							uVar25 = uVar25 - 1;
							piVar27 = piVar27 + 4;
						} while (uVar25 != 0);
					}
					pVVar14 = (VirtualInvokeData *) func_0x025e35b8(pSVar29, System_Collections_Generic_IReadOnlyList<RosterEntry>_TypeInfo,0);
		LAB_027e76a8:
					pWVar16 =  (*pVVar14.methodPtr)(pSVar29,iVar8,pVVar14.method);
					if (pWVar16 == null) break;
					if ((pWVar16.uid < 0) && (bVar5 = Wardraft_Match_RosterEntry.get_Connected(pWVar16), !bVar5)) {
						if (this.Roster == null) break;
						Wardraft_Match_MatchRoster.Remove(this.Roster,pWVar16);
						this.dirty = true;
					}
				}
			}
		}
		LAB_027e7728:
		ThrowNullReferenceException();
	}

	private void RemoveEntry(RosterEntry e)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_MatchRoster_o *__this_00;
		MethodInfo *method_00;

		__this_00 = this.Roster;
		if (__this_00.entries != null) {
			bVar1 = System_Collections_Generic_List<object>.Remove(__this_00.entries, e,  Method_System_Collections_Generic_List<RosterEntry>_Remove__);
			if (bVar1) {
				__this_00.rankDirty = true;
				iVar2 = Wardraft_Match_MatchRoster.PresenceHash(__this_00,method_00);
				if (iVar2 == __this_00.lastPresence) {
					iVar2 = __this_00.version;
				}
				else {
					__this_00.lastPresence = iVar2;
					__this_00.rankDirty = true;
					iVar2 = __this_00.version + 1;
				}
				__this_00.version = iVar2 + 1;
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void SetPhase(MatchPhase phase, int endMs)
	{
		byte bVar1;
		int iVar2;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_Action_MatchPhase__MatchPhase__o *pSVar5;
		System_Action_o *pSVar6;
		byte abStack_54 [4];
		byte abStack_48 [4];
		float fStack_44;

		fStack_44 = 0.0;
		bVar1 = this._Phase_k__BackingField;
		if (bVar1 == phase) {
			if (this._PhaseEndMs_k__BackingField == endMs) {
				return;
			}
			this._Phase_k__BackingField = phase;
			this._PhaseEndMs_k__BackingField = endMs;
			this.dirty = true;
		}
		else {
			this._Phase_k__BackingField = phase;
			this._PhaseEndMs_k__BackingField = endMs;
			this.dirty = true;
			abStack_48[0] = bVar1;
			arg0 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_48);
			abStack_54[0] = phase;
			arg1 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_54);
			pSVar4 = "[Match] {0} -> {1} ({2})";
			pSVar3 = "no timer";
			if (endMs != 0) {
				iVar2 = Wardraft_Match_MatchNet.get_NowMs();
				fStack_44 = (float)(endMs - iVar2) / 1000.0;
				pSVar3 = System_Single.ToString(fStack_44,&fStack_44, "F0");
				pSVar3 = System_String.Concat(pSVar3," s");
			}
			pSVar4 = System_String.Format(pSVar4,arg0,arg1,pSVar3);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar4);
			pSVar5 = this.PhaseChanged;
			if (pSVar5 != null) {
				(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,bVar1,phase,pSVar5.method);
			}
		}
		pSVar6 = this.StateChanged;
		if (pSVar6 != null) {
			(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
		}
		return;
	}

	private void StartMatch(int now)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Match_RosterEntry_o *__this_00;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		undefined8 extraout_x0;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 extraout_x1;
		MethodInfo *method_01;
		System_Collections_Generic_List_RosterEntry__c *pSVar9;
		long lVar10;
		System_Action_o *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_RosterEntry__o *pSVar14;
		float s;
		undefined1 auVar15 [16];
		undefined4 uStack_48;
		int iStack_44;

		Wardraft_Match_MatchDirector.ClearMove(this,"a new round",method);
		this._MatchStartMs_k__BackingField = now;
		iVar5 = this._MatchId_k__BackingField + 1;
		this._MatchId_k__BackingField = iVar5;
		this._WavesDone_k__BackingField = 0;
		this.nextDropId = iVar5 * 1000 | 1;
		if (this.Roster != null) {
			Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
			if (this.Roster != null) {
				Wardraft_Match_MatchRoster.ResetScores(this.Roster);
				if ((this.Roster != null) && (pSVar14 = this.Roster.entries, pSVar14 != null)) {
					pSVar9 = pSVar14.klass;
					uVar1._0_1_ = (pSVar9._2).rank;
					uVar1._1_1_ = (pSVar9._2).minimumAlignment;
					uVar12 = (ulong)uVar1;
					if (uVar12 != 0) {
						piVar13 = &((pSVar9._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
								pVVar6 = &(pSVar9.vtable)._0_Equals + *piVar13;
								goto LAB_027e8998;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e8998:
					plVar7 = (long *)(*pVVar6.methodPtr)(pSVar14,pVVar6.method);
					do {
						lVar10 = *plVar7;
						uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar12 != 0) {
							piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
									goto LAB_027e8a10;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e8a10:
						uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
						if ((uVar12 & 1) == 0) {
							if (plVar7 == (long *)0x0) goto LAB_027e8ae4;
							lVar10 = *plVar7;
							uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
							if (uVar12 == 0) goto LAB_027e8abc;
							piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							goto LAB_027e8aa4;
						}
						lVar10 = *plVar7;
						uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar12 != 0) {
							piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
									puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
									goto LAB_027e8a6c;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						puVar8 = (undefined8 *) func_0x025e35b8(plVar7, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e8a6c:
						lVar10 = (*(code *)*puVar8)(plVar7,puVar8[1]);
						*(undefined1 *)(lVar10 + 0x2a) = 0;
					} while( true );
				}
			}
		}
		goto LAB_027e8e48;
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_027e8aa4:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_027e8ad8;
			}
		}
		LAB_027e8abc:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_027e8ad8:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_027e8ae4:
		if ((this.Roster != null) && (pSVar14 = this.Roster.entries, pSVar14 != null)) {
			pSVar9 = pSVar14.klass;
			uVar2._0_1_ = (pSVar9._2).rank;
			uVar2._1_1_ = (pSVar9._2).minimumAlignment;
			uVar12 = (ulong)uVar2;
			if (uVar12 != 0) {
				piVar13 = &((pSVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar6 = &(pSVar9.vtable)._0_Equals + *piVar13;
						goto LAB_027e8b44;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar14,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e8b44:
			plVar7 = (long *)(*pVVar6.methodPtr)(pSVar14,pVVar6.method);
			do {
				lVar10 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_027e8bb4;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e8bb4:
				uVar12 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				if ((uVar12 & 1) == 0) {
					if (plVar7 == (long *)0x0) goto LAB_027e8cc0;
					lVar10 = *plVar7;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
					if (uVar12 == 0) goto LAB_027e8c98;
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					goto LAB_027e8c80;
				}
				lVar10 = *plVar7;
				uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
							goto LAB_027e8c10;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				puVar8 = (undefined8 *) func_0x025e35b8(plVar7,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e8c10:
				__this_00 = (*(code *)*puVar8)(plVar7,puVar8[1]);
				bVar4 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				__this_00.inMatch = bVar4;
				__this_00.ready = false;
				bVar4 = Wardraft_Match_RosterEntry.get_Connected(__this_00);
				__this_00.rejoinable = false;
				__this_00.startedIn = bVar4;
				__this_00.rejoinHp = 0;
			} while( true );
		}
		goto LAB_027e8e48;
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_027e8c80:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x138);
				goto LAB_027e8cb4;
			}
		}
		LAB_027e8c98:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_027e8cb4:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_027e8cc0:
		if (this.drops != null) {
			System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
			iStack_44 = this._MatchId_k__BackingField;
			arg0 = func_0x02600b74(int_TypeInfo,&iStack_44);
			if ((this.Roster != null) && (pSVar14 = this.Roster.entries, pSVar14 != null)) {
				pSVar9 = pSVar14.klass;
				uVar3._0_1_ = (pSVar9._2).rank;
				uVar3._1_1_ = (pSVar9._2).minimumAlignment;
				uVar12 = (ulong)uVar3;
				if (uVar12 != 0) {
					piVar13 = &((pSVar9._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo) {
							pVVar6 = &(pSVar9.vtable)._0_Equals + *piVar13;
							goto LAB_027e8d7c;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyCollection<RosterEntry>_TypeInfo, 0);
		LAB_027e8d7c:
				uStack_48 = (*pVVar6.methodPtr)(pSVar14,pVVar6.method);
				arg1 = func_0x02600b74(int_TypeInfo,&uStack_48);
				method_01 = 0x0;
				message = System_String.Format("[Match] Match {0} starts: {1} players.",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				auVar15._8_8_ = extraout_x1;
				auVar15._0_8_ = extraout_x0;
				pSVar11 = this.MatchReset;
				if (pSVar11 != null) {
					auVar15 = (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
				}
				s = Wardraft_Match_MatchDirector.get_MatchLength(auVar15._0_8_,auVar15._8_8_);
				method_00 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				iVar5 = Wardraft_Match_MatchDirector.Ms(s,method_00);
				Wardraft_Match_MatchDirector.SetPhase(this,2,iVar5 + now,method_01);
				return;
			}
		}
		LAB_027e8e48:
		ThrowNullReferenceException();
	}

	private void EndResults()
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		VirtualInvokeData *pVVar8;
		long *plVar9;
		undefined8 *puVar10;
		Wardraft_Match_RosterEntry_o *pWVar11;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *method_01;
		byte phase;
		MethodInfo *in_x3;
		System_Collections_Generic_List_RosterEntry__c *pSVar12;
		long lVar13;
		System_Action_o *pSVar14;
		ulong uVar15;
		int *piVar16;
		System_Collections_Generic_List_RosterEntry__o *pSVar17;
		int iVar18;
		float s;

		if ((this.Roster != null) && (pSVar17 = this.Roster.entries, pSVar17 != null)) {
			pSVar12 = pSVar17.klass;
			uVar1._0_1_ = (pSVar12._2).rank;
			uVar1._1_1_ = (pSVar12._2).minimumAlignment;
			uVar15 = (ulong)uVar1;
			if (uVar15 != 0) {
				piVar16 = &((pSVar12._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
						pVVar8 = &(pSVar12.vtable)._0_Equals + *piVar16;
						goto LAB_027e99e8;
					}
					uVar15 = uVar15 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar15 != 0);
			}
			pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar17,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e99e8:
			plVar9 = (long *)(*pVVar8.methodPtr)(pSVar17,pVVar8.method);
			do {
				lVar13 = *plVar9;
				uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
				if (uVar15 != 0) {
					piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar16 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
							goto LAB_027e9a60;
						}
						uVar15 = uVar15 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar15 != 0);
				}
				puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e9a60:
				uVar15 = (*(code *)*puVar10)(plVar9,puVar10[1]);
				if ((uVar15 & 1) == 0) {
					if (plVar9 == (long *)0x0) goto LAB_027e9b54;
					lVar13 = *plVar9;
					uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar15 == 0) goto LAB_027e9b2c;
					piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
					goto LAB_027e9b14;
				}
				lVar13 = *plVar9;
				uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
				if (uVar15 != 0) {
					piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar16 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
							puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
							goto LAB_027e9abc;
						}
						uVar15 = uVar15 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar15 != 0);
				}
				puVar10 = (undefined8 *) func_0x025e35b8(plVar9,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo, 0);
		LAB_027e9abc:
				pWVar11 = (*(code *)*puVar10)(plVar9,puVar10[1]);
				bVar5 = pWVar11.ready;
				pWVar11.inMatch = false;
				bVar4 = Wardraft_Match_RosterEntry.get_Connected(pWVar11);
				pWVar11.ready = (bool)(bVar4 & bVar5);
			} while( true );
		}
		goto LAB_027ea008;
		while( true ) {
			uVar15 = uVar15 - 1;
			piVar16 = piVar16 + 4;
			if (uVar15 == 0) break;
		LAB_027e9b14:
			if (*(System_IDisposable_c **)(piVar16 + -2) == System_IDisposable_TypeInfo) {
				puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
				goto LAB_027e9b48;
			}
		}
		LAB_027e9b2c:
		puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_IDisposable_TypeInfo,0);
		LAB_027e9b48:
		(*(code *)*puVar10)(plVar9,puVar10[1]);
		LAB_027e9b54:
		if (this.Roster != null) {
			Wardraft_Match_MatchRoster.DropDisconnected(this.Roster);
			if (this.drops != null) {
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
				if ((this.Roster != null) && (pSVar17 = this.Roster.entries, pSVar17 != null)) {
					pSVar12 = pSVar17.klass;
					uVar2._0_1_ = (pSVar12._2).rank;
					uVar2._1_1_ = (pSVar12._2).minimumAlignment;
					uVar15 = (ulong)uVar2;
					if (uVar15 != 0) {
						piVar16 = &((pSVar12._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
								pVVar8 = &(pSVar12.vtable)._0_Equals + *piVar16;
								goto LAB_027e9bdc;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar17, System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_027e9bdc:
					plVar9 = (long *)(*pVVar8.methodPtr)(pSVar17,pVVar8.method);
					iVar18 = 0;
					iVar7 = 0;
					do {
						lVar13 = *plVar9;
						uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
						if (uVar15 != 0) {
							piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							do {
								if (*(System_Collections_IEnumerator_c **)(piVar16 + -2) == System_Collections_IEnumerator_TypeInfo) {
									puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
									goto LAB_027e9c4c;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e9c4c:
						uVar15 = (*(code *)*puVar10)(plVar9,puVar10[1]);
						if ((uVar15 & 1) == 0) {
							if (plVar9 == (long *)0x0) goto LAB_027e9d40;
							lVar13 = *plVar9;
							uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
							if (uVar15 == 0) goto LAB_027e9d18;
							piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							goto LAB_027e9d00;
						}
						lVar13 = *plVar9;
						uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
						if (uVar15 != 0) {
							piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar16 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
									puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
									goto LAB_027e9ca8;
								}
								uVar15 = uVar15 - 1;
								piVar16 = piVar16 + 4;
							} while (uVar15 != 0);
						}
						puVar10 = (undefined8 *) func_0x025e35b8(plVar9, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e9ca8:
						pWVar11 = (*(code *)*puVar10)(plVar9,puVar10[1]);
						bVar5 = Wardraft_Match_RosterEntry.get_Connected(pWVar11);
						if (bVar5) {
							iVar7 = iVar7 + 1;
							iVar18 = iVar18 + (uint)pWVar11.ready;
						}
					} while( true );
				}
			}
		}
		goto LAB_027ea008;
		while( true ) {
			uVar15 = uVar15 - 1;
			piVar16 = piVar16 + 4;
			if (uVar15 == 0) break;
		LAB_027e9d00:
			if (*(System_IDisposable_c **)(piVar16 + -2) == System_IDisposable_TypeInfo) {
				puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
				goto LAB_027e9d34;
			}
		}
		LAB_027e9d18:
		puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_IDisposable_TypeInfo,0);
		LAB_027e9d34:
		(*(code *)*puVar10)(plVar9,puVar10[1]);
		LAB_027e9d40:
		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar5 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
		if (bVar5) {
			if ((this.Roster != null) && (pSVar17 = this.Roster.entries, pSVar17 != null)) {
				pSVar12 = pSVar17.klass;
				uVar3._0_1_ = (pSVar12._2).rank;
				uVar3._1_1_ = (pSVar12._2).minimumAlignment;
				uVar15 = (ulong)uVar3;
				if (uVar15 != 0) {
					piVar16 = &((pSVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar16 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar8 = &(pSVar12.vtable)._0_Equals + *piVar16;
							goto LAB_027e9e3c;
						}
						uVar15 = uVar15 - 1;
						piVar16 = piVar16 + 4;
					} while (uVar15 != 0);
				}
				pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar17,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo, 0);
		LAB_027e9e3c:
				plVar9 = (long *)(*pVVar8.methodPtr)(pSVar17,pVVar8.method);
				do {
					lVar13 = *plVar9;
					uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar15 != 0) {
						piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar16 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
								goto LAB_027e9e9c;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e9e9c:
					uVar15 = (*(code *)*puVar10)(plVar9,puVar10[1]);
					if ((uVar15 & 1) == 0) {
						if (plVar9 == (long *)0x0) goto LAB_027e9f84;
						lVar13 = *plVar9;
						uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
						if (uVar15 == 0) goto LAB_027e9f4c;
						piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						goto LAB_027e9f34;
					}
					lVar13 = *plVar9;
					uVar15 = (ulong)*(ushort *)(lVar13 + 0x12e);
					if (uVar15 != 0) {
						piVar16 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar16 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
								goto LAB_027e9ef8;
							}
							uVar15 = uVar15 - 1;
							piVar16 = piVar16 + 4;
						} while (uVar15 != 0);
					}
					puVar10 = (undefined8 *) func_0x025e35b8(plVar9, System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_027e9ef8:
					lVar13 = (*(code *)*puVar10)(plVar9,puVar10[1]);
					*(undefined1 *)(lVar13 + 0x28) = 0;
				} while( true );
			}
			goto LAB_027ea008;
		}
		if (iVar7 < 2) goto LAB_027e9f84;
		iVar6 = Wardraft_Match_MatchNet.get_NowMs();
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		method_01 = Wardraft_Match_DeathmatchSettings.Get();
		if (method_01 == null) goto LAB_027ea008;
		lVar13 = 0x20;
		if (iVar18 != iVar7) {
			lVar13 = 0x1c;
		}
		s = *(float *)((long)&method_01.klass + lVar13);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_01 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		iVar7 = Wardraft_Match_MatchDirector.Ms(s,method_01);
		if (this == null) goto LAB_027ea008;
		iVar7 = iVar7 + iVar6;
		phase = 1;
		goto LAB_027e9f90;
		while( true ) {
			uVar15 = uVar15 - 1;
			piVar16 = piVar16 + 4;
			if (uVar15 == 0) break;
		LAB_027e9f34:
			if (*(System_IDisposable_c **)(piVar16 + -2) == System_IDisposable_TypeInfo) {
				puVar10 = (undefined8 *)(lVar13 + (long)*piVar16 * 0x10 + 0x138);
				goto LAB_027e9f68;
			}
		}
		LAB_027e9f4c:
		puVar10 = (undefined8 *)func_0x025e35b8(plVar9,System_IDisposable_TypeInfo,0);
		LAB_027e9f68:
		(*(code *)*puVar10)(plVar9,puVar10[1]);
		LAB_027e9f84:
		phase = 0;
		iVar7 = 0;
		LAB_027e9f90:
		Wardraft_Match_MatchDirector.SetPhase(this,phase,iVar7,in_x3);
		if (this.Roster != null) {
			Wardraft_Match_MatchRoster.Changed(this.Roster);
			pSVar14 = this.StateChanged;
			if (pSVar14 != null) {
				(*(code *)pSVar14.invoke_impl)(pSVar14.method_code,pSVar14.method);
				return;
			}
			return;
		}
		LAB_027ea008:
		ThrowNullReferenceException();
	}

	private void TickWaves(int now)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		Wardraft_Match_MatchDirector_c *pWVar5;
		Wardraft_Maps_MapDefinition_o *map;
		Wardraft_Match_PhysicsMapProbe_o *object;
		Wardraft_Match_DropPlanner_SpotTest_o *__this_00;
		System_Collections_Generic_List_DropRecord__o *__this_01;
		Il2CppObject *pIVar6;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *in_x3;
		MethodInfo *method_00;
		System_Action_DropRecord__o *pSVar7;
		int iVar8;
		float fVar9;
		System_Collections_Generic_List_Enumerator_T__o SStack_a8;
		Wardraft_Maps_PlayableArea_o WStack_90;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		int iStack_34;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		iVar8 = this._MatchStartMs_k__BackingField;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar4 != null) {
			iVar2 = Wardraft_Match_MatchDirector.Ms(pWVar4.firstDropAfter,pWVar4);
			pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar4 != null) {
				fVar9 = pWVar4.dropInterval;
				fVar9 = (float)((now - iVar8) - iVar2) / (fVar9 * 1000.0);
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar8 = -0x7fffffff;
				if ((float)(int)fVar9 != INFINITY) {
					iVar8 = (int)fVar9 + 1;
				}
				if (this._WavesDone_k__BackingField < iVar8) {
					iVar2 = this._PhaseEndMs_k__BackingField;
					pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					iVar3 = Wardraft_Match_MatchDirector.Ms(5.0,pWVar5);
					if (now - iVar2 < -iVar3) {
						this._WavesDone_k__BackingField = iVar8;
						this.dirty = true;
						pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar5 = func_0x02600b6c();
						}
						map = Wardraft_Match_MatchDirector.get_Map(pWVar5);
						if ((Wardraft_Match_PhysicsMapProbe_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Match_PhysicsMapProbe_TypeInfo);
						}
						object = Wardraft_Match_PhysicsMapProbe.ForMap(map);
						if (object != null) {
							Wardraft_Match_MatchDirector.CollectHeads(this,-1,this.headScratch,in_x3);
							iVar8 = this.nextDropId;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
							if ((pWVar4 != null) && (map != null)) {
								iVar2 = pWVar4.planesPerWave;
								WStack_90._8_8_ = *(undefined8 *)&(map.area).center.z;
								WStack_90.center.x = (map.area).center.x;
								WStack_90.center.y = (map.area).center.y;
								WStack_90.ceiling = (map.area).ceiling;
								WStack_90.tolerance = (map.area).tolerance;
								WStack_90._16_8_ = *(undefined8 *)&(map.area).size.y;
								__this_00 =  func_0x02600c80(Wardraft_Match_DropPlanner_SpotTest_TypeInfo);
								Wardraft_Match_DropPlanner_SpotTest.ctor(__this_00,object, (longlong)Method_Wardraft_Match_PhysicsMapProbe_DropSpot__);
								__this_01 = Wardraft_Match_DropPlanner.PlanWave(iVar8,iVar2,now,&WStack_90,__this_00,  this.headScratch,this.rng);
								iVar8 = this.nextDropId;
								pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
								if ((pWVar4 != null) && (this.nextDropId = pWVar4.planesPerWave + iVar8, __this_01 != null)) {
									System_Collections_Generic_List<object>.GetEnumerator(&SStack_a8,__this_01,  Method_System_Collections_Generic_List<DropRecord>_GetEnumerator__);
									SStack_70._index = SStack_a8._index;
									SStack_70._version = SStack_a8._version;
									SStack_70._current = SStack_a8._current;
									while( true ) {
										bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_MoveNext__);
										pIVar6 = SStack_70._current;
										if (!bVar1) {
											System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<DropRecord>_Dispose__);
											SStack_a8._list._0_4_ = this._WavesDone_k__BackingField;
											pIVar6 = func_0x02600b74(int_TypeInfo,&SStack_a8);
											iStack_34 = __this_01._size;
											arg1 = func_0x02600b74(int_TypeInfo,&iStack_34);
											message = System_String.Format("[Match] Supply wave {0}: {1} crates.",pIVar6,arg1);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(message);
											return;
										}
										if (SStack_70._current == null) break;
										method_00 = Method_System_Collections_Generic_Dictionary<int,_DropRecord>_set_Item__;
										System_Collections_Generic_Dictionary<int,_object>.set_Item(this.drops, *(int *)((long)SStack_70._current + 0x10),SStack_70._current,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_set_Item__);
										Wardraft_Match_MatchDirector.SendDrop(this,pIVar6,0,method_00);
										pSVar7 = this.DropAdded;
										if (pSVar7 != null) {
											(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pIVar6,pSVar7.method);
										}
									}
									ThrowNullReferenceException();
								}
							}
							goto LAB_027e93d0;
						}
					}
				}
				return;
			}
		}
		LAB_027e93d0:
		ThrowNullReferenceException();
	}

	public void MarkCrate(DropRecord d, bool itemsSpawned, int emptiedMs)
	{
		System_Byte_array *payload;
		System_Action_DropRecord__o *pSVar1;

		if (d == null) {
			return;
		}
		d.itemsSpawned = (bool)(d.itemsSpawned | itemsSpawned);
		if ((emptiedMs != 0) && (d.emptiedMs == 0)) {
			d.emptiedMs = emptiedMs;
		}
		if (this.w != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w != null) {
				Wardraft_Network_Items_NetWriter.Int(this.w,d.id);
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Bool(this.w,d.itemsSpawned);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Int(this.w,d.emptiedMs);
						if (this.w != null) {
							payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
							Wardraft_Match_MatchNet.Send(0xbc,payload,0);
							pSVar1 = this.DropChanged;
							if (pSVar1 == null) {
								return;
							}
							(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,d,pSVar1.method);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void ReportChuteHit(DropRecord d, Vector3 localDir)
	{
		bool bVar1;
		int iVar2;
		System_Byte_array *pSVar3;
		MethodInfo *method_00;
		undefined8 *puVar4;
		System_Action_DropRecord__o *pSVar5;
		Wardraft_Match_MatchNet_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Match_IMatchTransport_o *pWVar10;

		if (d == null) {
			return;
		}
		iVar2 = Wardraft_Match_MatchNet.get_NowMs();
		Wardraft_Match_DropRecord.AddHole(d,iVar2,localDir);
		pSVar5 = this.DropChanged;
		if (pSVar5 != null) {
			(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,d,pSVar5.method);
		}
		if (this.w != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w != null) {
				Wardraft_Network_Items_NetWriter.Int(this.w,d.id);
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Int(this.w,iVar2);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Direction(this.w,localDir);
						if (this.w != null) {
							pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
							method_00 = 0xbb;
							bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
							if (!bVar1) {
								return;
							}
							pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
							iVar2 = pWVar6._Sent_k__BackingField;
							if (cRam0000000005e099bf == '\0') {
								func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
								cRam0000000005e099bf = '\x01';
								pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
							}
							pWVar10 = pWVar6.Transport;
							pWVar6._Sent_k__BackingField = iVar2 + 1;
							lVar7 = *(long *)pWVar10;
							uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
							if (uVar8 != 0) {
								piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
								do {
									if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
										puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 6) * 0x10 + 0x138);
										goto LAB_027fd890;
									}
									uVar8 = uVar8 - 1;
									piVar9 = piVar9 + 4;
								} while (uVar8 != 0);
							}
							puVar4 = (undefined8 *) func_0x025e35b8(pWVar10,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
							(*(code *)*puVar4)(pWVar10,0xbb,pSVar3,0,puVar4[1]);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void RemoveDrop(int id)
	{
		bool bVar1;
		System_Action_o *pSVar2;

		if (this.drops != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_object>.Remove(this.drops,id,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Remove__);
			if ((bVar1) && (pSVar2 = this.StateChanged, pSVar2 != null)) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void CollectHeads(int except, List<Vector3> result)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_02;
		UnityEngine_Transform_o *pUVar4;
		Wardraft_Match_RosterEntry_o *pWVar5;
		UnityEngine_Vector3_array *pUVar6;
		UnityEngine_Vector3_o item;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_80;

		SStack_80._dictionary = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._currentValue = 0x0;
		if (result != null) {
			result._size = 0;
			result._version = result._version + 1;
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
			if (__this_01 != null) {
				__this_02 =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
				if (__this_02 == null) goto LAB_027eb55c;
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_98,__this_02,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
				SStack_80._index = SStack_98._index;
				SStack_80._version = SStack_98._version;
				SStack_80._dictionary = SStack_98._dictionary;
				SStack_80._currentValue = SStack_98._currentValue;
				while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), __this_00 = SStack_80._currentValue, bVar3) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar3 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar3) {
						if (((*(bool *)((long)__this_00 + 0x5c) == false) && (*(bool *)((long)__this_00 + 0x72) == false)) && (*(int *)((long)__this_00 + 0x50) != except)) {
							pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar3) {
								pWVar5 = Wardraft_Match_MatchRoster.ByActor(this.Roster,*(int *)((long)__this_00 + 0x50));
								if ((pWVar5 == null) || (pWVar5.inMatch != false)) {
									pUVar4 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
									item = UnityEngine_Transform.get_position(pUVar4);
									pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
									pUVar6 = result._items;
									result._version = result._version + 1;
									uVar1 = result._size;
									if (uVar1 < (uint)pUVar6.Length) {
										result._size = uVar1 + 1;
										pUVar6[(int)uVar1].x = item.x;
										pUVar6[(int)uVar1].y = item.y;
										pUVar6[(int)uVar1].z = item.z;
									}
									else {
										System_Collections_Generic_List<Vector3>.AddWithResize(result,item, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
			}
			return;
		}
		LAB_027eb55c:
		ThrowNullReferenceException();
	}

	public void CollectThreats(int except, List<Vector3> heads, List<Vector3> forwards)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppObject *__this_00;
		bool bVar3;
		bool bVar4;
		Wardraft_Match_MatchDirector_c *method_00;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		UnityEngine_Transform_o *pUVar5;
		Wardraft_Match_RosterEntry_o *pWVar6;
		UnityEngine_Vector3_array *pUVar7;
		Wardraft_Combat_CombatNetwork_o *__this_02;
		UnityEngine_Vector3_o UVar8;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_80;

		SStack_80._dictionary = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._currentValue = 0x0;
		if (heads != null) {
			heads._size = 0;
			heads._version = heads._version + 1;
			if (forwards != null) {
				forwards._size = 0;
				forwards._version = forwards._version + 1;
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				__this_02 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
				if (__this_02 != null) {
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar3 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
					if (bVar3) {
						if (this._Phase_k__BackingField == 2) {
							bVar3 = true;
						}
						else {
							bVar3 = this._Phase_k__BackingField == 3;
						}
					}
					else {
						bVar3 = false;
					}
					__this_01 =  Wardraft_Combat_CombatNetwork.get_Players(__this_02);
					if (__this_01 == null) goto LAB_027ebc5c;
					System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_98,__this_01,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
					SStack_80._index = SStack_98._index;
					SStack_80._version = SStack_98._version;
					SStack_80._dictionary = SStack_98._dictionary;
					SStack_80._currentValue = SStack_98._currentValue;
					while (bVar4 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__), __this_00 = SStack_80._currentValue, bVar4) {
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
						if (!bVar4) {
							if ((*(bool *)((long)__this_00 + 0x5c) == false) && (*(int *)((long)__this_00 + 0x50) != except)) {
								pUVar5 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar4 = UnityEngine_Object.op_Equality(pUVar5,null);
								if (((!bVar4) && (*(bool *)((long)__this_00 + 0x1c4) == false)) && ((bVar3 || (*(bool *)((long)__this_00 + 0x72) == false)))) {
									pWVar6 = Wardraft_Match_MatchRoster.ByActor(this.Roster,*(int *)((long)__this_00 + 0x50));
									if (((pWVar6 == null) || (bVar3)) || (pWVar6.inMatch != false)) {
										pUVar5 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
										UVar8 = UnityEngine_Transform.get_position(pUVar5);
										pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar7 = heads._items;
										heads._version = heads._version + 1;
										uVar1 = heads._size;
										if (uVar1 < (uint)pUVar7.Length) {
											heads._size = uVar1 + 1;
											pUVar7[(int)uVar1].x = UVar8.x;
											pUVar7[(int)uVar1].y = UVar8.y;
											pUVar7[(int)uVar1].z = UVar8.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(heads,UVar8, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
										pUVar5 = Wardraft_Combat_PlayerCombatState.get_Head(__this_00);
										UVar8 = UnityEngine_Transform.get_forward(pUVar5);
										pMVar2 = Method_System_Collections_Generic_List<Vector3>_Add__;
										pUVar7 = forwards._items;
										forwards._version = forwards._version + 1;
										uVar1 = forwards._size;
										if (uVar1 < (uint)pUVar7.Length) {
											forwards._size = uVar1 + 1;
											pUVar7[(int)uVar1].x = UVar8.x;
											pUVar7[(int)uVar1].y = UVar8.y;
											pUVar7[(int)uVar1].z = UVar8.z;
										}
										else {
											System_Collections_Generic_List<Vector3>.AddWithResize(forwards,UVar8, *(MethodInfo_35CCB3C **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
										}
									}
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_80,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
				}
				return;
			}
		}
		LAB_027ebc5c:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public bool get_HasGrant()
	{
		return this._HasGrant_k__BackingField;
	}

	[CompilerGenerated]
	private void set_HasGrant(bool value)
	{
		this._HasGrant_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public Vector3 get_GrantPosition()
	{
		return this._GrantPosition_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GrantPosition(Vector3 value)
	{
		(this._GrantPosition_k__BackingField).x = value.x;
		(this._GrantPosition_k__BackingField).y = value.y;
		(this._GrantPosition_k__BackingField).z = value.z;
		return;
	}

	[CompilerGenerated]
	public float get_GrantYaw()
	{
		return this._GrantYaw_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GrantYaw(float value)
	{
		this._GrantYaw_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public int get_GrantRefreshes()
	{
		return this._GrantRefreshes_k__BackingField;
	}

	[CompilerGenerated]
	private void set_GrantRefreshes(int value)
	{
		this._GrantRefreshes_k__BackingField = value;
		return;
	}

	public void RequestSpawn()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;
		System_Byte_array *data;
		MethodInfo *pMVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Byte_array *method_02;
		Wardraft_Match_MatchNet_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Action_int__MatchMessage__byte____o *pSVar10;
		Wardraft_Match_IMatchTransport_o *pWVar11;
		float fVar12;
		Wardraft_Network_Items_NetReader_o WStack_80;

		this._HasGrant_k__BackingField = false;
		this.spawnRequestId = this.spawnRequestId + 1;
		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		fVar12 = Wardraft_Match_MatchDirector.get_Clock(method_00);
		this.requestedAt = fVar12;
		if (this.w == null) {
		LAB_027ebe28:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(this.w);
		if (this.w == null) goto LAB_027ebe28;
		Wardraft_Network_Items_NetWriter.Int(this.w,this.spawnRequestId);
		if (this.w == null) goto LAB_027ebe28;
		data = Wardraft_Network_Items_NetWriter.ToArray(this.w);
		iVar3 = this.deputyActor;
		if (((iVar3 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar3 == iVar2) {
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
				method_02 = data;
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
				if ((WStack_80.failed == false) && ((bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1 || (bVar1 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_01), bVar1)))) {
					Wardraft_Match_MatchDirector.GrantSpawn(this,iVar3,iVar2,method_02);
				}
				return;
			}
			pWVar11 = Wardraft_Match_MatchNet.Transport;
			if (pWVar11 != null) {
				lVar7 = *(long *)pWVar11;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar8 = (*(code *)*puVar5)(pWVar11,iVar3,puVar5[1]);
				if ((uVar8 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar4);
		if (bVar1) {
			pSVar10 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar10 == null) {
				return;
			}
			iVar3 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
			(**(code **)(pSVar10 + 0x18)) (*(undefined8 *)(pSVar10 + 0x40),iVar3,0xb8,data,*(undefined8 *)(pSVar10 + 0x28));
			return;
		}
		pWVar11 = Wardraft_Match_MatchNet.Transport;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar3 = (*(code *)*puVar5)(pWVar11,puVar5[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar4);
		if (!bVar1) {
			return;
		}
		pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar2 = pWVar6._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar11 = pWVar6.Transport;
		pWVar6._Sent_k__BackingField = iVar2 + 1;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar5)(pWVar11,0xb8,data,iVar3,puVar5[1]);
		return;
	}

	public void RefreshSpawn()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;
		MethodInfo *pMVar4;
		System_Byte_array *data;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		System_Byte_array *method_02;
		Wardraft_Match_MatchNet_StaticFields *pWVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		System_Action_int__MatchMessage__byte____o *pSVar10;
		Wardraft_Match_IMatchTransport_o *pWVar11;
		float fVar12;
		Wardraft_Network_Items_NetReader_o WStack_80;

		if (this._HasGrant_k__BackingField == false) {
			this._HasGrant_k__BackingField = false;
			this.spawnRequestId = this.spawnRequestId + 1;
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			fVar12 = Wardraft_Match_MatchDirector.get_Clock(method_00);
			this.requestedAt = fVar12;
			if (this.w == null) {
		LAB_027ebe28:
				ThrowNullReferenceException();
			}
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w == null) goto LAB_027ebe28;
			Wardraft_Network_Items_NetWriter.Int(this.w,this.spawnRequestId);
			if (this.w == null) goto LAB_027ebe28;
			data = Wardraft_Network_Items_NetWriter.ToArray(this.w);
		}
		else {
			this.spawnRequestId = this.spawnRequestId + 1;
			if (this.w == null) {
		LAB_027ebff8:
				ThrowNullReferenceException();
			}
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w == null) goto LAB_027ebff8;
			Wardraft_Network_Items_NetWriter.Int(this.w,this.spawnRequestId);
			if (this.w == null) goto LAB_027ebff8;
			data = Wardraft_Network_Items_NetWriter.ToArray(this.w);
		}
		iVar3 = this.deputyActor;
		if (((iVar3 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar3 == iVar2) {
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
				method_02 = data;
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
				if ((WStack_80.failed == false) && ((bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1 || (bVar1 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_01), bVar1)))) {
					Wardraft_Match_MatchDirector.GrantSpawn(this,iVar3,iVar2,method_02);
				}
				return;
			}
			pWVar11 = Wardraft_Match_MatchNet.Transport;
			if (pWVar11 != null) {
				lVar7 = *(long *)pWVar11;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 != 0) {
					piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar8 = uVar8 - 1;
						piVar9 = piVar9 + 4;
					} while (uVar8 != 0);
				}
				puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar8 = (*(code *)*puVar5)(pWVar11,iVar3,puVar5[1]);
				if ((uVar8 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar4);
		if (bVar1) {
			pSVar10 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar10 == null) {
				return;
			}
			iVar3 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
			(**(code **)(pSVar10 + 0x18)) (*(undefined8 *)(pSVar10 + 0x40),iVar3,0xb8,data,*(undefined8 *)(pSVar10 + 0x28));
			return;
		}
		pWVar11 = Wardraft_Match_MatchNet.Transport;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar3 = (*(code *)*puVar5)(pWVar11,puVar5[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar4);
		if (!bVar1) {
			return;
		}
		pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar2 = pWVar6._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar6 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar11 = pWVar6.Transport;
		pWVar6._Sent_k__BackingField = iVar2 + 1;
		lVar7 = *(long *)pWVar11;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar5)(pWVar11,0xb8,data,iVar3,puVar5[1]);
		return;
	}

	public bool HasFreshGrant(float seconds)
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_c *method_00;
		MethodInfo *extraout_x1;
		float fVar2;

		if ((this._HasGrant_k__BackingField == false) || (this.requestedAt <= 0.0)) {
			bVar1 = false;
		}
		else {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			fVar2 = Wardraft_Match_MatchDirector.get_Clock(method_00);
			bVar1 = fVar2 - this.requestedAt < seconds;
		}
		return bVar1;
	}

	public void RetrySpawnIfStale()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Byte_array *data;
		MethodInfo *pMVar4;
		Wardraft_Match_MatchDirector_c *pWVar5;
		undefined8 *puVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Byte_array *method_01;
		Wardraft_Match_MatchNet_StaticFields *pWVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		System_Action_int__MatchMessage__byte____o *pSVar11;
		Wardraft_Match_IMatchTransport_o *pWVar12;
		float fVar13;
		Wardraft_Network_Items_NetReader_o WStack_80;

		if ((this._HasGrant_k__BackingField != false) || (this.requestedAt <= 0.0)) {
			return;
		}
		pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar5 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		fVar13 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
		if (fVar13 - this.requestedAt <= 1.5) {
			return;
		}
		this._HasGrant_k__BackingField = false;
		this.spawnRequestId = this.spawnRequestId + 1;
		pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		fVar13 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
		this.requestedAt = fVar13;
		if (this.w == null) {
		LAB_027ebe28:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(this.w);
		if (this.w == null) goto LAB_027ebe28;
		Wardraft_Network_Items_NetWriter.Int(this.w,this.spawnRequestId);
		if (this.w == null) goto LAB_027ebe28;
		data = Wardraft_Network_Items_NetWriter.ToArray(this.w);
		iVar3 = this.deputyActor;
		if (((iVar3 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar3 == iVar2) {
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
				method_01 = data;
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
				if ((WStack_80.failed == false) && ((bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar1 || (bVar1 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00), bVar1)))) {
					Wardraft_Match_MatchDirector.GrantSpawn(this,iVar3,iVar2,method_01);
				}
				return;
			}
			pWVar12 = Wardraft_Match_MatchNet.Transport;
			if (pWVar12 != null) {
				lVar8 = *(long *)pWVar12;
				uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
				if (uVar9 != 0) {
					piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar10 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar9 = uVar9 - 1;
						piVar10 = piVar10 + 4;
					} while (uVar9 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar9 = (*(code *)*puVar6)(pWVar12,iVar3,puVar6[1]);
				if ((uVar9 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar4);
		if (bVar1) {
			pSVar11 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar11 != null) {
				iVar3 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
				(**(code **)(pSVar11 + 0x18)) (*(undefined8 *)(pSVar11 + 0x40),iVar3,0xb8,data,*(undefined8 *)(pSVar11 + 0x28));
				return;
			}
			return;
		}
		pWVar12 = Wardraft_Match_MatchNet.Transport;
		lVar8 = *(long *)pWVar12;
		uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar9 != 0) {
			piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar10 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar3 = (*(code *)*puVar6)(pWVar12,puVar6[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar4 = 0xb8;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar4);
		if (!bVar1) {
			return;
		}
		pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar2 = pWVar7._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar12 = pWVar7.Transport;
		pWVar7._Sent_k__BackingField = iVar2 + 1;
		lVar8 = *(long *)pWVar12;
		uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar9 != 0) {
			piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar10 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar8 + (long)(*piVar10 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar9 = uVar9 - 1;
				piVar10 = piVar10 + 4;
			} while (uVar9 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar6)(pWVar12,0xb8,data,iVar3,puVar6[1]);
		return;
	}

	public bool PickSpawnLocally(out Vector3 pos, out float yaw)
	{
		ushort uVar1;
		float fVar2;
		int except;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_SpawnSelector_PickResult_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		VirtualInvokeData *pVVar4;
		MethodInfo *in_x4;
		MethodInfo *method_01;
		System_Collections_IEnumerator_c *pSVar5;
		ulong uVar6;
		int *piVar7;
		System_Collections_Generic_List_Vector3__o *forwards;
		System_Collections_Generic_List_Vector3__o *living;
		Wardraft_Match_SpawnSelector_o *__this_01;
		float fVar8;

		pos.z = 0.0;
		pos.x = 0.0;
		pos.y = 0.0;
		*yaw = 0.0;
		if (this.spawns == null) {
			return false;
		}
		except = Wardraft_Match_MatchNet.get_LocalActor();
		Wardraft_Match_MatchDirector.CollectThreats(this,except,this.headScratch,this.forwardScratch,in_x4);
		__this_01 = this.spawns;
		living = this.headScratch;
		forwards = this.forwardScratch;
		method_00 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		fVar8 = Wardraft_Match_MatchDirector.get_Clock(method_00);
		method_01 = 0x0;
		__this_00 =  func_0x02600c80(Wardraft_Match_SpawnSelector_PickResult_TypeInfo);
		Wardraft_Match_SpawnSelector_PickResult.ctor(__this_00);
		pSVar3 = Wardraft_Match_SpawnSelector.PickSteps(__this_01,living, forwards,fVar8, 0x0,__this_00,method_01);
		if (pSVar3 != null) {
			do {
				pSVar5 = pSVar3.klass;
				uVar1._0_1_ = (pSVar5._2).rank;
				uVar1._1_1_ = (pSVar5._2).minimumAlignment;
				uVar6 = (ulong)uVar1;
				if (uVar6 != 0) {
					piVar7 = &((pSVar5._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar7 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
							pVVar4 = pSVar5.vtable + *piVar7;
							goto LAB_02809c14;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02809c14:
				uVar6 = (*pVVar4.methodPtr)(pSVar3,pVVar4.method);
			} while ((uVar6 & 1) != 0);
			if (__this_00 != null) {
				fVar8 = (__this_00.spawn).x;
				fVar2 = (__this_00.spawn).y;
				pos.z = (__this_00.spawn).z;
				pos.x = fVar8;
				pos.y = fVar2;
				*yaw = __this_00.yaw;
				return __this_00.ok;
			}
		}
		ThrowNullReferenceException();
	}

	public SpawnSelector get_Spawns()
	{
		return this.spawns;
	}

	private void QueueGrant(int actor, int requestId)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		Wardraft_Match_MatchDirector_GrantJob_o *__this_00;
		System_Collections_Generic_Queue_MatchDirector_GrantJob__o *__this_01;
		System_Collections_Generic_Queue_Enumerator_T__o SStack_78;
		System_Collections_Generic_Queue_Enumerator_T__o SStack_60;

		SStack_60._q = 0x0;
		SStack_60._version = 0;
		SStack_60._index = 0;
		SStack_60._currentElement = 0x0;
		if (this.grantQueue != null) {
			System_Collections_Generic_Queue<object>.GetEnumerator(&SStack_78,this.grantQueue,  Method_System_Collections_Generic_Queue<MatchDirector_GrantJob>_GetEnumerator__);
			SStack_60._version = SStack_78._version;
			SStack_60._index = SStack_78._index;
			SStack_60._q = SStack_78._q;
			SStack_60._currentElement = SStack_78._currentElement;
			while (bVar1 = System_Collections_Generic_Queue_Enumerator<object>.MoveNext(&SStack_60,  Method_System_Collections_Generic_Queue_Enumerator<MatchDirector_GrantJob>_MoveNext__), bVar1) {
				pIVar2 = System_Collections_Generic_Queue_Enumerator<object>.get_Current(&SStack_60,  Method_System_Collections_Generic_Queue_Enumerator<MatchDirector_GrantJob>_get_Current__);
				if (*(int *)&pIVar2[1].klass == actor) {
					*(int *)((long)&pIVar2[1].klass + 4) = requestId;
					System_Collections_Generic_Queue_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Queue_Enumerator<MatchDirector_GrantJob>_Dispose__);
					return;
				}
			}
			System_Collections_Generic_Queue_Enumerator<object>.Dispose(&SStack_60,  Method_System_Collections_Generic_Queue_Enumerator<MatchDirector_GrantJob>_Dispose__);
			__this_01 = this.grantQueue;
			__this_00 =  func_0x02600c80(Wardraft_Match_MatchDirector_GrantJob_TypeInfo);
			Wardraft_Match_MatchDirector_GrantJob.ctor(__this_00);
			if (__this_00 != null) {
				__this_00.actor = actor;
				__this_00.requestId = requestId;
				if (__this_01 != null) {
					System_Collections_Generic_Queue<object>.Enqueue(__this_01,__this_00,  Method_System_Collections_Generic_Queue<MatchDirector_GrantJob>_Enqueue__);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ServeGrants()
	{
		Wardraft_Match_MatchDirector_GrantJob_o **ppWVar1;
		System_Collections_Generic_List_Vector3__o *forwards;
		int iVar2;
		ushort uVar3;
		UnityEngine_Vector3_o p;
		bool bVar4;
		System_Func_bool__o *__this_00;
		System_Diagnostics_Stopwatch_o *__this_01;
		System_Collections_Generic_List_Vector3__o *pSVar5;
		Wardraft_Match_SpawnSelector_PickResult_o *pWVar6;
		Wardraft_Match_MatchDirector_c *method_00;
		System_Collections_IEnumerator_o *pSVar7;
		VirtualInvokeData *pVVar8;
		System_Func_bool__o *method_01;
		Wardraft_Match_SpawnSelector_PickResult_o *in_x4;
		Wardraft_Match_MatchDirector_GrantJob_o *pWVar9;
		System_Collections_Generic_Queue_MatchDirector_GrantJob__o *__this_02;
		System_Collections_IEnumerator_c *pSVar10;
		Wardraft_Match_MatchDirector_StaticFields *pWVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_Vector3__o **ppSVar14;
		System_Collections_Generic_List_Vector3__o **ppSVar15;
		Wardraft_Match_SpawnSelector_o *__this_03;
		float now;
		double dVar16;
		double val2;
		System_TimeSpan_o SStack_88;
		UnityEngine_Vector3_o UStack_80;

		UStack_80.z = 0.0;
		SStack_88._ticks = 0;
		UStack_80.x = 0.0;
		UStack_80.y = 0.0;
		if (this.grantJob == null) {
			if (this.grantQueue == null) goto LAB_027e2b10;
			if (this.grantQueue._size == 0) {
				return;
			}
		}
		ppWVar1 = &this.grantJob;
		if (this.spawns == null) {
			if (this.grantQueue != null) {
				System_Collections_Generic_Queue<object>.Clear(this.grantQueue,  Method_System_Collections_Generic_Queue<MatchDirector_GrantJob>_Clear__);
				*ppWVar1 = 0x0;
				func_0x026009b8(ppWVar1,0);
				return;
			}
		}
		else if (this.grantWatch != null) {
			System_Diagnostics_Stopwatch.Restart(this.grantWatch);
			__this_00 = func_0x02600c80(System_Func<bool>_TypeInfo);
			method_01 = 0x0;
			System_Func<bool>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_MatchDirector_<ServeGrants>b__300_0__, 0x0);
			__this_01 = this.grantWatch;
			while (__this_01 != null) {
				SStack_88 = System_Diagnostics_Stopwatch.get_Elapsed(__this_01);
				if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(System_TimeSpan_TypeInfo);
				}
				dVar16 = System_TimeSpan.get_TotalMilliseconds(&SStack_88);
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((double)Wardraft_Match_MatchDirector.GrantBudgetMs <= dVar16) {
		LAB_027e2a64:
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (this.grantWatch != null) {
						dVar16 = Wardraft_Match_MatchDirector.GrantWorstSliceMs;
						SStack_88 = System_Diagnostics_Stopwatch.get_Elapsed(this.grantWatch);
						if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(System_TimeSpan_TypeInfo);
						}
						val2 = System_TimeSpan.get_TotalMilliseconds(&SStack_88);
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						dVar16 = System_Math.Max(dVar16,val2);
						Wardraft_Match_MatchDirector.GrantWorstSliceMs = dVar16;
						return;
					}
					break;
				}
				pWVar9 = *ppWVar1;
				if (pWVar9 == null) {
					__this_02 = this.grantQueue;
					if (__this_02 == null) break;
					if (__this_02._size == 0) goto LAB_027e2a64;
					pWVar9 =  System_Collections_Generic_Queue<object>.Dequeue(__this_02,  Method_System_Collections_Generic_Queue<MatchDirector_GrantJob>_Dequeue__);
					pSVar5 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(pSVar5,0x10, Method_System_Collections_Generic_List<Vector3>__ctor__);
					if (pWVar9 == null) break;
					ppSVar14 = &pWVar9.heads;
					*ppSVar14 = pSVar5;
					func_0x026009b8(ppSVar14,pSVar5);
					pSVar5 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
					System_Collections_Generic_List<Vector3>.ctor(pSVar5,0x10, Method_System_Collections_Generic_List<Vector3>__ctor__);
					ppSVar15 = &pWVar9.forwards;
					*ppSVar15 = pSVar5;
					func_0x026009b8(ppSVar15,pSVar5);
					Wardraft_Match_MatchDirector.CollectThreats(this,pWVar9.actor,*ppSVar14,*ppSVar15,in_x4);
					if (this.lastGrantOf == null) break;
					bVar4 = System_Collections_Generic_Dictionary<int,_Vector3>.TryGetValue(this.lastGrantOf,pWVar9.actor,&UStack_80,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_TryGetValue__);
					if (bVar4) {
						if (this.spawns == null) break;
						p.z = UStack_80.z;
						p.x = UStack_80.x;
						p.y = UStack_80.y;
						Wardraft_Match_SpawnSelector.Unreserve(this.spawns,p);
					}
					pWVar6 =  func_0x02600c80(Wardraft_Match_SpawnSelector_PickResult_TypeInfo);
					Wardraft_Match_SpawnSelector_PickResult.ctor(pWVar6);
					pWVar9.res = pWVar6;
					func_0x026009b8(&pWVar9.res,pWVar6);
					__this_03 = this.spawns;
					pSVar5 = pWVar9.heads;
					forwards = pWVar9.forwards;
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					now = Wardraft_Match_MatchDirector.get_Clock(method_00);
					if (__this_03 == null) break;
					in_x4 = pWVar9.res;
					method_01 = __this_00;
					pSVar7 = Wardraft_Match_SpawnSelector.PickSteps(__this_03,pSVar5, forwards,now,__this_00, in_x4);
					pWVar9.steps = pSVar7;
					func_0x026009b8();
					*ppWVar1 = pWVar9;
					func_0x026009b8(ppWVar1,pWVar9);
					pWVar9 = *ppWVar1;
				}
				pSVar7 = pWVar9.steps;
				pSVar10 = pSVar7.klass;
				uVar3._0_1_ = (pSVar10._2).rank;
				uVar3._1_1_ = (pSVar10._2).minimumAlignment;
				uVar12 = (ulong)uVar3;
				if (uVar12 != 0) {
					piVar13 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_IEnumerator_TypeInfo) {
							pVVar8 = pSVar10.vtable + *piVar13;
							goto LAB_027e28e4;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027e28e4:
				uVar12 = (*pVVar8.methodPtr)(pSVar7,pVVar8.method);
				pWVar9 = *ppWVar1;
				if ((uVar12 & 1) != 0) {
					if (pWVar9 != null) {
						pWVar9.frames = pWVar9.frames + 1;
						goto LAB_027e2a64;
					}
					break;
				}
				*ppWVar1 = 0x0;
				func_0x026009b8(ppWVar1,0);
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Match_MatchDirector_TypeInfo.static_fields;
				pWVar11.GrantsServed = pWVar11.GrantsServed + 1;
				if (pWVar9 == null) break;
				iVar2 = pWVar11.GrantFramesMax;
				if (iVar2 <= pWVar9.frames + 1) {
					iVar2 = pWVar9.frames + 1;
				}
				pWVar11.GrantFramesMax = iVar2;
				pWVar6 = pWVar9.res;
				if (pWVar6 == null) break;
				if (pWVar6.ok != false) {
					Wardraft_Match_MatchDirector.SendGrant(this,pWVar9.actor,pWVar9.requestId,pWVar6.spawn,pWVar6.yaw, method_01);
				}
				__this_01 = this.grantWatch;
			}
		}
		LAB_027e2b10:
		ThrowNullReferenceException();
	}

	private void SendGrant(int actor, int requestId, Vector3 pos, float yaw)
	{
		bool bVar1;
		int iVar2;
		System_Byte_array *pSVar3;
		MethodInfo *method_00;
		undefined8 *puVar4;
		Wardraft_Match_MatchNet_StaticFields *pWVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Match_IMatchTransport_o *pWVar9;

		if (this.lastGrantOf != null) {
			System_Collections_Generic_Dictionary<int,_Vector3>.set_Item(this.lastGrantOf,actor,pos,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_set_Item__);
			iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar2 == actor) {
				if (this.spawnRequestId == requestId) {
					if (this._HasGrant_k__BackingField != false) {
						this._GrantRefreshes_k__BackingField = this._GrantRefreshes_k__BackingField + 1;
					}
					(this._GrantPosition_k__BackingField).x = pos.x;
					(this._GrantPosition_k__BackingField).y = pos.y;
					(this._GrantPosition_k__BackingField).z = pos.z;
					this._HasGrant_k__BackingField = true;
					this._GrantYaw_k__BackingField = yaw;
				}
				return;
			}
			if (this.w != null) {
				Wardraft_Network_Items_NetWriter.Clear(this.w);
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Int(this.w,requestId);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Vector3(this.w,pos);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.Float(this.w,yaw);
							if (this.w != null) {
								pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
								method_00 = 0xb9;
								bVar1 = Wardraft_Match_MatchNet.get_Online(method_00);
								if (!bVar1) {
									return;
								}
								pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
								iVar2 = pWVar5._Sent_k__BackingField;
								if (cRam0000000005e099bf == '\0') {
									func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
									cRam0000000005e099bf = '\x01';
									pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
								}
								pWVar9 = pWVar5.Transport;
								pWVar5._Sent_k__BackingField = iVar2 + 1;
								lVar6 = *(long *)pWVar9;
								uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
								if (uVar7 != 0) {
									piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
									do {
										if (*(Wardraft_Match_IMatchTransport_c **)(piVar8 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
											puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 6) * 0x10 + 0x138);
											goto LAB_027fd890;
										}
										uVar7 = uVar7 - 1;
										piVar8 = piVar8 + 4;
									} while (uVar7 != 0);
								}
								puVar4 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
								(*(code *)*puVar4)(pWVar9,0xb9,pSVar3,actor,puVar4[1]);
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void GrantSpawn(int actor, int requestId)
	{
		bool bVar1;
		undefined8 uStack_50;
		System_Diagnostics_Stopwatch_o **ppSStack_48;
		undefined8 *puStack_40;
		undefined8 uStack_38;
		System_Diagnostics_Stopwatch_o *pSStack_28;

		uStack_38 = 0;
		if (this.spawns != null) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Match_MatchDirector.LegacySyncGrant == false) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Application.get_isPlaying();
				if (bVar1) {
					Wardraft_Match_MatchDirector.QueueGrant(this,actor,requestId,method);
					return;
				}
			}
			if ((System_Diagnostics_Stopwatch_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSStack_28 = System_Diagnostics_Stopwatch.StartNew();
			ppSStack_48 = &pSStack_28;
			puStack_40 = &uStack_38;
			uStack_50 = 0;
			Wardraft_Match_MatchDirector.GrantSpawnNow(this,actor,requestId,method);
			func_0x0228f9c4(&uStack_50);
		}
		return;
	}

	private void GrantSpawnNow(int actor, int requestId)
	{
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o v;
		UnityEngine_Vector3_o p;
		bool bVar1;
		int iVar2;
		Wardraft_Match_MatchDirector_c *method_00;
		System_Byte_array *payload;
		MethodInfo *in_x4;
		Wardraft_Match_SpawnSelector_o *__this_00;
		System_Collections_Generic_List_Vector3__o *living;
		System_Collections_Generic_List_Vector3__o *forwards;
		float now;
		UnityEngine_Vector3_o UStack_60;
		UnityEngine_Vector3_o UStack_50;
		float fStack_34;

		UStack_50.z = 0.0;
		UStack_50.x = 0.0;
		UStack_50.y = 0.0;
		UStack_60.z = 0.0;
		UStack_60.x = 0.0;
		UStack_60.y = 0.0;
		fStack_34 = 0.0;
		Wardraft_Match_MatchDirector.CollectThreats(this,actor,this.headScratch,this.forwardScratch,in_x4);
		if (this.lastGrantOf != null) {
			bVar1 = System_Collections_Generic_Dictionary<int,_Vector3>.TryGetValue(this.lastGrantOf,actor,&UStack_50,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_TryGetValue__);
			if (bVar1) {
				if (this.spawns == null) goto LAB_027ec91c;
				p.z = UStack_50.z;
				p.x = UStack_50.x;
				p.y = UStack_50.y;
				Wardraft_Match_SpawnSelector.Unreserve(this.spawns,p);
			}
			__this_00 = this.spawns;
			living = this.headScratch;
			forwards = this.forwardScratch;
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			now = Wardraft_Match_MatchDirector.get_Clock(method_00);
			if (__this_00 != null) {
				bVar1 = Wardraft_Match_SpawnSelector.Pick(__this_00,living, forwards,now,&UStack_60, &fStack_34);
				if (!bVar1) {
					return;
				}
				if (this.lastGrantOf != null) {
					value.z = UStack_60.z;
					value.x = UStack_60.x;
					value.y = UStack_60.y;
					System_Collections_Generic_Dictionary<int,_Vector3>.set_Item(this.lastGrantOf,actor,value,  Method_System_Collections_Generic_Dictionary<int,_Vector3>_set_Item__);
					iVar2 = Wardraft_Match_MatchNet.get_LocalActor();
					if (iVar2 == actor) {
						if (this.spawnRequestId != requestId) {
							return;
						}
						if (this._HasGrant_k__BackingField != false) {
							this._GrantRefreshes_k__BackingField = this._GrantRefreshes_k__BackingField + 1;
						}
						(this._GrantPosition_k__BackingField).x = UStack_60.x;
						(this._GrantPosition_k__BackingField).y = UStack_60.y;
						(this._GrantPosition_k__BackingField).z = UStack_60.z;
						this._HasGrant_k__BackingField = true;
						this._GrantYaw_k__BackingField = fStack_34;
						return;
					}
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Clear(this.w);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.Int(this.w,requestId);
							if (this.w != null) {
								v.z = UStack_60.z;
								v.x = UStack_60.x;
								v.y = UStack_60.y;
								Wardraft_Network_Items_NetWriter.Vector3(this.w,v);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.Float(this.w,fStack_34);
									if (this.w != null) {
										payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
										Wardraft_Match_MatchNet.Send(0xb9,payload,actor);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_027ec91c:
		ThrowNullReferenceException();
	}

	private void ApplyGrant(int requestId, Vector3 pos, float yaw)
	{
		if (this.spawnRequestId == requestId) {
			if (this._HasGrant_k__BackingField != false) {
				this._GrantRefreshes_k__BackingField = this._GrantRefreshes_k__BackingField + 1;
			}
			(this._GrantPosition_k__BackingField).x = pos.x;
			(this._GrantPosition_k__BackingField).y = pos.y;
			(this._GrantPosition_k__BackingField).z = pos.z;
			this._HasGrant_k__BackingField = true;
			this._GrantYaw_k__BackingField = yaw;
		}
		return;
	}

	public void SendMergeOrder(string target)
	{
		int iVar1;
		bool bVar2;
		System_Byte_array *payload;
		Wardraft_Match_MatchDirector_c *pWVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		MethodInfo *in_x4;
		float fVar5;

		iVar1 = this._MatchId_k__BackingField;
		bVar2 = System_String.IsNullOrEmpty(target);
		if (bVar2) {
			return;
		}
		Wardraft_Match_MatchDirector.SetMove(this,target,iVar1,"decided here",in_x4);
		pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
		pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar4 != null) {
			this.nextMoveSend = fVar5 + pWVar4.stateResendInterval;
			if (this._MoveTarget_k__BackingField != null) {
				if (this._MoveTarget_k__BackingField._stringLength < 1) {
					return;
				}
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.w);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Int(this.w,this._MoveRound_k__BackingField);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.ShortString(this.w,this._MoveTarget_k__BackingField);
							if (this.w != null) {
								payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
								Wardraft_Match_MatchNet.Send(0xd7,payload,0);
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar1 = Wardraft_Match_MatchDirector. _MoveSends_k__BackingField;
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
								Wardraft_Match_MatchDirector._MoveSends_k__BackingField = iVar1 + 1;
								if (0.0 <= this.moveSentAt) {
									return;
								}
								if ((pWVar3._2).cctor_finished == 0) {
									pWVar3 = func_0x02600b6c();
								}
								fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
								this.moveSentAt = fVar5;
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public void SendMergeOrder(string target, int roundId)
	{
		int iVar1;
		bool bVar2;
		System_Byte_array *payload;
		Wardraft_Match_MatchDirector_c *pWVar3;
		Wardraft_Match_DeathmatchSettings_o *pWVar4;
		MethodInfo *in_x4;
		float fVar5;

		bVar2 = System_String.IsNullOrEmpty(target);
		if (bVar2) {
			return;
		}
		Wardraft_Match_MatchDirector.SetMove(this,target,roundId,"decided here",in_x4);
		pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
		pWVar4 = Wardraft_Match_DeathmatchSettings.Get();
		if (pWVar4 != null) {
			this.nextMoveSend = fVar5 + pWVar4.stateResendInterval;
			if (this._MoveTarget_k__BackingField != null) {
				if (this._MoveTarget_k__BackingField._stringLength < 1) {
					return;
				}
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.w);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Int(this.w,this._MoveRound_k__BackingField);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.ShortString(this.w,this._MoveTarget_k__BackingField);
							if (this.w != null) {
								payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
								Wardraft_Match_MatchNet.Send(0xd7,payload,0);
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								iVar1 = Wardraft_Match_MatchDirector. _MoveSends_k__BackingField;
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
								Wardraft_Match_MatchDirector._MoveSends_k__BackingField = iVar1 + 1;
								if (0.0 <= this.moveSentAt) {
									return;
								}
								if ((pWVar3._2).cctor_finished == 0) {
									pWVar3 = func_0x02600b6c();
								}
								fVar5 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
								this.moveSentAt = fVar5;
								return;
							}
						}
					}
				}
			}
			ThrowNullReferenceException();
		}
		ThrowNullReferenceException();
	}

	public void SendMergedIn()
	{
		int iVar1;
		bool bVar2;
		MethodInfo *pMVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		long lVar6;
		Wardraft_Match_MatchNet_StaticFields *pWVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_Match_IMatchTransport_o *pWVar10;

		pMVar3 = Method_System_Array_Empty<byte>__;
		lVar6 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
		if (lVar6 == 0) {
			func_0x025e3510(Method_System_Array_Empty<byte>__,method);
			lVar6 = *(long *)(pMVar3 + 0x38);
		}
		lVar6 = *(long *)(lVar6 + 0x10);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4();
		}
		if (*(int *)(lVar6 + 0xe0) == 0) {
			func_0x02600b6c();
		}
		lVar6 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
		if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
			lVar6 = func_0x025e34b4();
		}
		pMVar3 = 0xd8;
		uVar5 = **(undefined8 **)(lVar6 + 0xb8);
		bVar2 = Wardraft_Match_MatchNet.get_Online(pMVar3);
		if (!bVar2) {
			return;
		}
		pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar1 = pWVar7._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar7 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar10 = pWVar7.Transport;
		pWVar7._Sent_k__BackingField = iVar1 + 1;
		lVar6 = *(long *)pWVar10;
		uVar8 = (ulong)*(ushort *)(lVar6 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar9 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar4 = (undefined8 *)(lVar6 + (long)(*piVar9 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pWVar10,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar4)(pWVar10,0xd8,uVar5,0,puVar4[1]);
		return;
	}

	[CompilerGenerated]
	public static void add_MergedInSeen(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *a;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		a = Wardraft_Match_MatchDirector.MergedInSeen;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_MatchDirector.MergedInSeen, lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_MergedInSeen(Action<int> value)
	{
		System_Action_int__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_int__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_int__o *source;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		source = Wardraft_Match_MatchDirector.MergedInSeen;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<int>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<int>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_Match_MatchDirector.MergedInSeen, lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public void SetLocalReady(bool ready)
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Match_RosterEntry_o *pWVar5;
		System_Byte_array *data;
		MethodInfo *pMVar6;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 *puVar7;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_Action_o *pSVar8;
		Wardraft_Match_MatchNet_StaticFields *pWVar9;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		System_Action_int__MatchMessage__byte____o *pSVar13;
		Wardraft_Match_IMatchTransport_o *pWVar14;
		Wardraft_Network_Items_NetReader_o WStack_80;

		if ((ready) && (bVar1 = Wardraft_Match_MatchDirector.get_ReadyAllowed(this,0x1), !bVar1)) {
			return;
		}
		if (this.w == null) {
		LAB_027dae44:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(this.w);
		if (this.w == null) goto LAB_027dae44;
		Wardraft_Network_Items_NetWriter.Bool(this.w,ready);
		pWVar5 = Wardraft_Match_MatchDirector.get_LocalEntry(this,method_01);
		if (pWVar5 != null) {
			pWVar5.ready = ready;
			if (this.Roster == null) goto LAB_027dae44;
			Wardraft_Match_MatchRoster.Changed(this.Roster);
			pSVar8 = this.StateChanged;
			if (pSVar8 != null) {
				(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
			}
		}
		if (this.w == null) goto LAB_027dae44;
		data = Wardraft_Network_Items_NetWriter.ToArray(this.w);
		iVar4 = this.deputyActor;
		if (((iVar4 != 0) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar1)) {
			iVar3 = Wardraft_Match_MatchNet.get_LocalActor();
			if (iVar4 == iVar3) {
				iVar4 = Wardraft_Match_MatchNet.get_LocalActor();
				WStack_80.data = 0x0;
				WStack_80.position = 0;
				WStack_80.failed = false;
				WStack_80._13_3_ = 0;
				Wardraft_Network_Items_NetReader.ctor(&WStack_80,data);
				bVar1 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
				if (WStack_80.failed != false) {
					return;
				}
				bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
				if ((!bVar2) && (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_02), !bVar2)) {
					return;
				}
				if (this.Roster == null) goto code_r0x027ee100;
				pWVar5 = Wardraft_Match_MatchRoster.ByActor(this.Roster,iVar4);
				if (pWVar5 == null) {
					return;
				}
				if (4 < this._Phase_k__BackingField) {
					return;
				}
				if ((1 << (ulong)(this._Phase_k__BackingField & 0x1f) & 0x13U) == 0) {
					return;
				}
				if (bVar1) {
					method_00 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 = func_0x02600b6c();
					}
					bVar2 = Wardraft_Match_MatchDirector.get_PubDraftZone(method_00);
					if (((!bVar2) || (this._Phase_k__BackingField != 0)) || (bVar2 = Wardraft_Match_MatchDirector.get_ReadyAllowed(this,method_03), bVar2)) goto code_r0x027ed0d0;
					pWVar5.ready = false;
				}
				else {
		code_r0x027ed0d0:
					pWVar5.ready = bVar1;
				}
				if (this.Roster != null) {
					Wardraft_Match_MatchRoster.Changed(this.Roster);
					pSVar8 = this.StateChanged;
					this.dirty = true;
					if (pSVar8 != null) {
						(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
					}
					return;
				}
		code_r0x027ee100:
				ThrowNullReferenceException();
			}
			pWVar14 = Wardraft_Match_MatchNet.Transport;
			if (pWVar14 != null) {
				lVar10 = *(long *)pWVar14;
				uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
				if (uVar11 != 0) {
					piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar12 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				puVar7 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar11 = (*(code *)*puVar7)(pWVar14,iVar4,puVar7[1]);
				if ((uVar11 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
		}
		pMVar6 = 0xb6;
		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar6);
		if (bVar1) {
			pSVar13 = Wardraft_Match_MatchNet.Receiver;
			if (pSVar13 != null) {
				iVar4 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
				(**(code **)(pSVar13 + 0x18)) (*(undefined8 *)(pSVar13 + 0x40),iVar4,0xb6,data,*(undefined8 *)(pSVar13 + 0x28));
				return;
			}
			return;
		}
		pWVar14 = Wardraft_Match_MatchNet.Transport;
		lVar10 = *(long *)pWVar14;
		uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
		if (uVar11 != 0) {
			piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar12 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 2) * 0x10 + 0x138);
					goto LAB_027fd9bc;
				}
				uVar11 = uVar11 - 1;
				piVar12 = piVar12 + 4;
			} while (uVar11 != 0);
		}
		puVar7 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
		iVar4 = (*(code *)*puVar7)(pWVar14,puVar7[1]);
		Wardraft_Match_MatchNet__Send:
		pMVar6 = 0xb6;
		bVar1 = Wardraft_Match_MatchNet.get_Online(pMVar6);
		if (!bVar1) {
			return;
		}
		pWVar9 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		iVar3 = pWVar9._Sent_k__BackingField;
		if (cRam0000000005e099bf == '\0') {
			func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
			cRam0000000005e099bf = '\x01';
			pWVar9 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		pWVar14 = pWVar9.Transport;
		pWVar9._Sent_k__BackingField = iVar3 + 1;
		lVar10 = *(long *)pWVar14;
		uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
		if (uVar11 != 0) {
			piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
			do {
				if (*(Wardraft_Match_IMatchTransport_c **)(piVar12 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
					puVar7 = (undefined8 *)(lVar10 + (long)(*piVar12 + 6) * 0x10 + 0x138);
					goto LAB_027fd890;
				}
				uVar11 = uVar11 - 1;
				piVar12 = piVar12 + 4;
			} while (uVar11 != 0);
		}
		puVar7 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
		(*(code *)*puVar7)(pWVar14,0xb6,data,iVar4,puVar7[1]);
		return;
	}

	private void SendHello(int target)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		float actor;
		int iVar6;
		int iVar7;
		int iVar8;
		System_String_o *pSVar9;
		MethodInfo *pMVar10;
		Wardraft_Match_RosterEntry_o *e;
		Wardraft_Match_RosterEntry_o *pWVar11;
		Wardraft_Match_MatchDirector_c *pWVar12;
		Wardraft_Combat_CombatSettings_o *pWVar13;
		System_Object_array *args;
		Il2CppObject *pIVar14;
		long lVar15;
		System_String_o *pSVar16;
		System_String_o *pSVar17;
		undefined8 *puVar18;
		Il2CppObject *pIVar19;
		Il2CppObject *pIVar20;
		Wardraft_CargoPlane_Destinations_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *method_01;
		System_Byte_array *pSVar21;
		undefined8 uVar22;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Action_o *pSVar23;
		int *piVar24;
		Wardraft_Match_MatchNet_StaticFields *pWVar25;
		ulong uVar26;
		Wardraft_Network_Items_NetWriter_o *__this_00;
		byte bVar27;
		Wardraft_Match_IMatchTransport_o *pWVar28;
		byte bVar29;
		float fVar30;
		undefined4 uVar31;
		double dVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		double dVar36;
		float fStack_90;
		float fStack_8c;
		Wardraft_Match_MatchDirector_SeenState_o WStack_88;
		int iStack_78;
		undefined4 uStack_74;

		if (this.w == null) {
		LAB_027e35e4:
			ThrowNullReferenceException();
		}
		Wardraft_Network_Items_NetWriter.Clear(this.w);
		if (this.w == null) goto LAB_027e35e4;
		Wardraft_Network_Items_NetWriter.Int(this.w,this._LocalUid_k__BackingField);
		__this_00 = this.w;
		iVar5 = Wardraft_Match_MatchNet.get_LocalActor();
		pSVar9 = Wardraft_Match_MatchNet.NameOf(iVar5);
		if (__this_00 == null) goto LAB_027e35e4;
		Wardraft_Network_Items_NetWriter.ShortString(__this_00,pSVar9);
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (!bVar3) {
			if (this.w != null) {
				pSVar21 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
				pMVar10 = 0xb5;
				bVar3 = Wardraft_Match_MatchNet.get_Online(pMVar10);
				if (!bVar3) {
					return;
				}
				pWVar25 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
				iVar5 = pWVar25._Sent_k__BackingField;
				if (cRam0000000005e099bf == '\0') {
					func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
					cRam0000000005e099bf = '\x01';
					pWVar25 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
				}
				pWVar28 = pWVar25.Transport;
				pWVar25._Sent_k__BackingField = iVar5 + 1;
				lVar15 = *(long *)pWVar28;
				uVar26 = (ulong)*(ushort *)(lVar15 + 0x12e);
				if (uVar26 != 0) {
					piVar24 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar24 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar18 = (undefined8 *)(lVar15 + (long)(*piVar24 + 6) * 0x10 + 0x138);
							goto LAB_027fd890;
						}
						uVar26 = uVar26 - 1;
						piVar24 = piVar24 + 4;
					} while (uVar26 != 0);
				}
				puVar18 = (undefined8 *)func_0x025e35b8(pWVar28,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
				(*(code *)*puVar18)(pWVar28,0xb5,pSVar21,target,puVar18[1]);
				return;
			}
			goto LAB_027e35e4;
		}
		actor = (float)Wardraft_Match_MatchNet.get_LocalActor();
		iVar5 = this._LocalUid_k__BackingField;
		iVar6 = Wardraft_Match_MatchNet.get_LocalActor();
		pSVar9 = Wardraft_Match_MatchNet.NameOf(iVar6);
		WStack_88.damagedAt = 0.0;
		WStack_88.hp = 0;
		WStack_88.dead = false;
		WStack_88._5_3_ = 0;
		if (this.Roster == null) goto LAB_027eb280;
		e = Wardraft_Match_MatchRoster.ByUid(this.Roster,-(int)actor);
		if (this.Roster == null) goto LAB_027eb280;
		pWVar11 = Wardraft_Match_MatchRoster.ByUid(this.Roster,iVar5);
		if (pWVar11 == null) {
			bVar29 = 1;
		}
		else {
			bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar11);
			bVar29 = ~bVar3 & 1;
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar3) {
			pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar12);
			if ((((((bVar3) && (pWVar11 != null)) && (this._Phase_k__BackingField == 2)) && ((bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar11), bVar3 && (fVar30 = (float)pWVar11.actor, 0 < (int)fVar30)))) && (fVar30 != actor)) && ((0 < iVar5 && (pWVar11.inMatch != false)))) {
				if (this.lastSeen == null) goto LAB_027eb280;
				bVar3 = System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.TryGetValue(this.lastSeen,(int)fVar30,&WStack_88,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_TryGetValue__);
				if ((!bVar3) || (WStack_88.damagedAt < 0.0)) {
					iVar6 = -1;
				}
				else {
					fVar30 = UnityEngine_Time.get_unscaledTime();
					fVar30 = fVar30 - WStack_88.damagedAt;
					fVar30 = fVar30 * 1000.0;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar36 = (double)fVar30;
					dVar32 = (double)func_0x05699b50(dVar36,&iStack_78);
					if (0.0 <= fVar30) {
						if (dVar32 == 0.5) {
							dVar32 = 1.0;
							goto LAB_027ea904;
						}
						dVar36 = (double)(long)(dVar36 + 0.5);
					}
					else if (dVar32 == -0.5) {
						dVar32 = -1.0;
		LAB_027ea904:
						dVar36 = (double)CONCAT44(uStack_74,iStack_78);
						if (((long)dVar36 & 1U) != 0) {
							dVar36 = dVar36 + dVar32;
						}
					}
					else {
						dVar36 = (double)(long)(dVar36 + -0.5);
					}
					iVar6 = -0x80000000;
					if (dVar36 != INFINITY) {
						iVar6 = (int)dVar36;
					}
				}
				bVar4 = pWVar11.startedIn;
				iVar7 = Wardraft_Match_MatchNet.get_NowMs();
				iVar8 = this._MatchStartMs_k__BackingField;
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
				}
				bVar4 = Wardraft_Match_DzRejoin.MayRejoin(bVar4 != false,iVar7 - iVar8,iVar6);
				pWVar11.inMatch = false;
				if (bVar4) {
					pWVar11.rejoinable = true;
					if (bVar3) {
						iVar6 = WStack_88.hp;
					}
					else {
						pWVar13 = Wardraft_Combat_CombatSettings.Get();
						if (pWVar13 == null) goto LAB_027eb280;
						iVar6 = pWVar13.maxHealth;
					}
					bVar2 = WStack_88.dead;
					pWVar13 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar13 == null) goto LAB_027eb280;
					iVar8 = pWVar13.maxHealth;
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
					}
					iVar6 = Wardraft_Match_DzRejoin.RejoinHealth(iVar6,(bool)(bVar2 & bVar3),iVar8);
					pWVar11.rejoinHp = iVar6;
				}
				else {
					if ((!bVar3) || ((WStack_88._0_8_ & 0x100000000) == 0)) {
						pWVar11.deaths = pWVar11.deaths + 1;
					}
					pWVar11.eliminated = true;
				}
				args = func_0x02600adc(object___TypeInfo,4);
				iStack_78 = iVar5;
				pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_78);
				if (args == null) goto LAB_027eb280;
				if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar15 == 0)) {
		LAB_027eb288:
					uVar22 = func_0x02600cac();
					FUN_02600b5c(uVar22,0);
				}
				if ((int)args.Length == 0) {
		LAB_027eb284:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar14;
				func_0x026009b8(args.m_Items,pIVar14);
				fStack_8c = (float)pWVar11.actor;
				pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 2) goto LAB_027eb284;
				args[1] = pIVar14;
				func_0x026009b8(args.m_Items + 1,pIVar14);
				fStack_90 = actor;
				pIVar14 = func_0x02600b74(int_TypeInfo,&fStack_90);
				if ((pIVar14 != null) && (lVar15 = func_0x02600b70(pIVar14,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 3) goto LAB_027eb284;
				args[2] = pIVar14;
				func_0x026009b8(args.m_Items + 2,pIVar14);
				pSVar17 = "[Match] uid {0} reconnected fast (actor {1} -> {2}): {3}.";
				pSVar16 = "was in a fight: eliminated";
				if (bVar4) {
					pSVar16 = System_Int32.ToString((int)pWVar11 + 0x30);
					pSVar16 = System_String.Concat("calm, may rejoin with ",pSVar16," HP");
				}
				if ((pSVar16 != null) && (lVar15 = func_0x02600b70(pSVar16,(((args.obj).klass)._1).element_class), lVar15 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 4) goto LAB_027eb284;
				args[3] = pSVar16;
				func_0x026009b8(args.m_Items + 3,pSVar16);
				pSVar17 = System_String.Format(pSVar17,args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar17);
			}
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if ((((pWVar11 != null) && (bVar3)) && (bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar11), bVar3)) && (((0 < pWVar11.actor && (0 < iVar5)) && (((float)pWVar11.actor != actor && ((bVar3 = Wardraft_Match_MatchNet.get_Online(), bVar3 && (pWVar28 = Wardraft_Match_MatchNet.Transport, pWVar28 != null)))))))) {
			lVar15 = *(long *)pWVar28;
			iVar6 = pWVar11.actor;
			uVar26 = (ulong)*(ushort *)(lVar15 + 0x12e);
			if (uVar26 != 0) {
				piVar24 = (int *)(*(long *)(lVar15 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar24 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar18 = (undefined8 *)(lVar15 + (long)(*piVar24 + 4) * 0x10 + 0x138);
						goto LAB_027eacc0;
					}
					uVar26 = uVar26 - 1;
					piVar24 = piVar24 + 4;
				} while (uVar26 != 0);
			}
			puVar18 = (undefined8 *)func_0x025e35b8(pWVar28,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027eacc0:
			uVar26 = (*(code *)*puVar18)(pWVar28,iVar6,puVar18[1]);
			if (((uVar26 & 1) != 0) && (fVar30 = UnityEngine_Time.get_unscaledTime(), 5.0 < fVar30 - this.lastCollisionLog)) {
				fVar30 = UnityEngine_Time.get_unscaledTime();
				this.lastCollisionLog = fVar30;
				iStack_78 = iVar5;
				pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_78);
				fStack_8c = actor;
				pIVar19 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				fStack_90 = (float)pWVar11.actor;
				pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_90);
				pSVar17 = System_String.Format("[Match] uid {0} claimed by actor {1} while actor {2} (still in the session) has it: id collision or a reconnect in progress",pIVar14,pIVar19,pIVar20);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar17);
			}
		}
		if (this.Roster == null) goto LAB_027eb280;
		pWVar11 = Wardraft_Match_MatchRoster.Join(this.Roster,iVar5,(int)actor,pSVar9);
		if ((e != null) && (e != pWVar11)) {
			if (e.inMatch != false) {
				if (pWVar11 == null) goto LAB_027eb280;
				pWVar11.inMatch = true;
			}
			if (e.startedIn == false) {
				if (pWVar11 == null) goto LAB_027eb280;
			}
			else {
				if (pWVar11 == null) goto LAB_027eb280;
				pWVar11.startedIn = true;
			}
			uVar31 = pWVar11.kills;
			uVar33 = pWVar11.deaths;
			uVar34 = e.kills;
			uVar35 = e.deaths;
			pWVar11.kills = uVar34 + uVar31;
			pWVar11.deaths = uVar35 + uVar33;
			if (this.Roster == null) goto LAB_027eb280;
			Wardraft_Match_MatchRoster.Remove(this.Roster,e);
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar3) {
			pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar12);
			if (((!bVar3) || ((this._Phase_k__BackingField & 0xfe) != 2)) || (fVar30 = (float)Wardraft_Match_MatchNet.get_LocalActor(), fVar30 == actor)) goto LAB_027eae68;
			if (pWVar11 == null) goto LAB_027eb280;
			if (pWVar11.inMatch != false) goto LAB_027eae68;
			pMVar10 = extraout_x1;
			if (((this._Phase_k__BackingField == 2) && (pWVar11.rejoinable != false)) && (pWVar11.eliminated == false)) {
				iVar8 = Wardraft_Match_MatchNet.get_NowMs();
				iVar6 = this._MatchStartMs_k__BackingField;
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
				}
				bVar3 = Wardraft_Match_DzRejoin.WindowOpen(iVar8 - iVar6);
				pMVar10 = extraout_x1_00;
				if (!bVar3) goto LAB_027eb034;
				piVar24 = &pWVar11.rejoinHp;
				bVar3 = true;
				bVar4 = true;
			}
			else {
		LAB_027eb034:
				bVar3 = Wardraft_Match_MatchDirector.get_LateJoinOpen(this,pMVar10);
				if (bVar3) {
					bVar27 = pWVar11.eliminated ^ 1;
				}
				else {
					bVar27 = 0;
				}
				pWVar13 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar13 == null) goto LAB_027eb280;
				bVar4 = bVar27 == 0;
				bVar3 = !bVar4;
				piVar24 = &pWVar13.maxHealth;
			}
			if (this.w == null) goto LAB_027eb280;
			iVar6 = *piVar24;
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w == null) goto LAB_027eb280;
			Wardraft_Network_Items_NetWriter.Bool(this.w,bVar3);
			if (0xfe < iVar6) {
				iVar6 = 0xff;
			}
			if (this.w == null) goto LAB_027eb280;
			Wardraft_Network_Items_NetWriter.Byte(this.w,(byte)iVar6 & ((byte)(iVar6 >> 0x1f) ^ 0xff));
			if (this.w == null) goto LAB_027eb280;
			pSVar21 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
			Wardraft_Match_MatchNet.Send(0xd5,pSVar21,(int)actor);
			if (bVar4) {
				if (!bVar3) {
					this._RejoinsRefused_k__BackingField = this._RejoinsRefused_k__BackingField + 1;
					iStack_78 = iVar5;
					pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_78);
					ppSVar1 = &"";
					if (pWVar11.eliminated != false) {
						ppSVar1 = &" (eliminated)";
					}
					pSVar17 = *ppSVar1;
					pSVar9 = "[Match] uid {0} refused: the pub DRAFT ZONE round is closed to new players{1}.";
					goto LAB_027eb248;
				}
				pWVar11.rejoinable = false;
				pWVar11.inMatch = true;
				this._RejoinsAllowed_k__BackingField = this._RejoinsAllowed_k__BackingField + 1;
				iStack_78 = iVar5;
				pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_78);
				fStack_8c = (float)pWVar11.rejoinHp;
				pIVar19 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				fStack_90 = (float)pWVar11.kills;
				pIVar20 = func_0x02600b74(int_TypeInfo,&fStack_90);
				pSVar9 = System_String.Format("[Match] uid {0} REJOINS the DRAFT ZONE round with {1} HP (kills {2} kept).",pIVar14,pIVar19,pIVar20);
			}
			else {
				pWVar11.rejoinable = false;
				pWVar11.inMatch = true;
				this._LateJoinsAllowed_k__BackingField = this._LateJoinsAllowed_k__BackingField + 1;
				iStack_78 = iVar5;
				pIVar14 = func_0x02600b74(int_TypeInfo,&iStack_78);
				iVar6 = this._PhaseEndMs_k__BackingField;
				iVar8 = Wardraft_Match_MatchNet.get_NowMs();
				fStack_8c = (float)(iVar6 - iVar8) / 1000.0;
				pSVar17 = func_0x02600b74(float_TypeInfo,&fStack_8c);
				pSVar9 = "[Match] uid {0} LATE-JOINS the pub DRAFT ZONE round ({1:F1} s left).";
		LAB_027eb248:
				pSVar9 = System_String.Format(pSVar9,pIVar14,pSVar17);
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar9);
		}
		else {
		LAB_027eae68:
			bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
			if (!bVar3) goto LAB_027eaf00;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._Phase_k__BackingField == 2) {
				if (pWVar11 == null) {
		LAB_027eb280:
					ThrowNullReferenceException();
				}
				if (pWVar11.eliminated == false) {
					bVar3 = Wardraft_CargoPlane_Destinations.MatchPrivate;
					method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
					}
					bVar4 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
					if (bVar4 || bVar3 != false) {
		LAB_027eaedc:
						pWVar11.inMatch = true;
					}
					else {
						pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar12 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar12);
						if (!bVar3) {
							iVar8 = Wardraft_Match_MatchNet.get_NowMs();
							iVar6 = this._MatchStartMs_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
							}
							method_01 = Wardraft_Match_DeathmatchSettings.Get();
							if (method_01 == null) goto LAB_027eb280;
							iVar7 = Wardraft_Match_MatchDirector.Ms(method_01.joinInProgressUntil,method_01);
							if (iVar8 - iVar6 < iVar7) goto LAB_027eaedc;
						}
					}
				}
			}
			else if (pWVar11 == null) goto LAB_027eb280;
			if (pWVar11.eliminated != false) {
				pWVar11.inMatch = false;
			}
		}
		this.dirty = true;
		LAB_027eaf00:
		if ((bVar29 != 0) && (pSVar23 = this.LobbyJoin, pSVar23 != null)) {
			(*(code *)pSVar23.invoke_impl)(pSVar23.method_code,pSVar23.method);
		}
		if (this._LocalUid_k__BackingField == iVar5) {
			this.helloAcked = true;
		}
		pSVar23 = this.StateChanged;
		if (pSVar23 != null) {
			(*(code *)pSVar23.invoke_impl)(pSVar23.method_code,pSVar23.method);
		}
		return;
	}

	private void OnHello(int actor, int uid, string name)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		Wardraft_Match_RosterEntry_o *e;
		Wardraft_Match_RosterEntry_o *pWVar8;
		Wardraft_Match_MatchDirector_c *pWVar9;
		Wardraft_Combat_CombatSettings_o *pWVar10;
		System_Object_array *args;
		Il2CppObject *pIVar11;
		long lVar12;
		System_String_o *pSVar13;
		System_String_o *pSVar14;
		undefined8 *puVar15;
		Il2CppObject *pIVar16;
		Il2CppObject *pIVar17;
		Wardraft_CargoPlane_Destinations_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *method_01;
		System_Byte_array *payload;
		undefined8 uVar18;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		System_Action_o *pSVar19;
		int *piVar20;
		ulong uVar21;
		byte bVar22;
		Wardraft_Match_IMatchTransport_o *pWVar23;
		byte bVar24;
		float fVar25;
		undefined4 uVar26;
		double dVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		double dVar31;
		int iStack_90;
		float fStack_8c;
		Wardraft_Match_MatchDirector_SeenState_o WStack_88;
		int iStack_78;
		undefined4 uStack_74;

		WStack_88.damagedAt = 0.0;
		WStack_88.hp = 0;
		WStack_88.dead = false;
		WStack_88._5_3_ = 0;
		if (this.Roster == null) goto LAB_027eb280;
		e = Wardraft_Match_MatchRoster.ByUid(this.Roster,-actor);
		if (this.Roster == null) goto LAB_027eb280;
		pWVar8 = Wardraft_Match_MatchRoster.ByUid(this.Roster,uid);
		if (pWVar8 == null) {
			bVar24 = 1;
		}
		else {
			bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar8);
			bVar24 = ~bVar3 & 1;
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
			if ((((((bVar3) && (pWVar8 != null)) && (this._Phase_k__BackingField == 2)) && ((bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar8), bVar3 && (iVar6 = pWVar8.actor, 0 < iVar6)))) && (iVar6 != actor)) && ((0 < uid && (pWVar8.inMatch != false)))) {
				if (this.lastSeen == null) goto LAB_027eb280;
				bVar3 = System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.TryGetValue(this.lastSeen,iVar6,&WStack_88,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_TryGetValue__);
				if ((!bVar3) || (WStack_88.damagedAt < 0.0)) {
					iVar6 = -1;
				}
				else {
					fVar25 = UnityEngine_Time.get_unscaledTime();
					fVar25 = fVar25 - WStack_88.damagedAt;
					fVar25 = fVar25 * 1000.0;
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					dVar31 = (double)fVar25;
					dVar27 = (double)func_0x05699b50(dVar31,&iStack_78);
					if (0.0 <= fVar25) {
						if (dVar27 == 0.5) {
							dVar27 = 1.0;
							goto LAB_027ea904;
						}
						dVar31 = (double)(long)(dVar31 + 0.5);
					}
					else if (dVar27 == -0.5) {
						dVar27 = -1.0;
		LAB_027ea904:
						dVar31 = (double)CONCAT44(uStack_74,iStack_78);
						if (((long)dVar31 & 1U) != 0) {
							dVar31 = dVar31 + dVar27;
						}
					}
					else {
						dVar31 = (double)(long)(dVar31 + -0.5);
					}
					iVar6 = -0x80000000;
					if (dVar31 != INFINITY) {
						iVar6 = (int)dVar31;
					}
				}
				bVar4 = pWVar8.startedIn;
				iVar5 = Wardraft_Match_MatchNet.get_NowMs();
				iVar7 = this._MatchStartMs_k__BackingField;
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
				}
				bVar4 = Wardraft_Match_DzRejoin.MayRejoin(bVar4 != false,iVar5 - iVar7,iVar6);
				pWVar8.inMatch = false;
				if (bVar4) {
					pWVar8.rejoinable = true;
					if (bVar3) {
						iVar6 = WStack_88.hp;
					}
					else {
						pWVar10 = Wardraft_Combat_CombatSettings.Get();
						if (pWVar10 == null) goto LAB_027eb280;
						iVar6 = pWVar10.maxHealth;
					}
					bVar2 = WStack_88.dead;
					pWVar10 = Wardraft_Combat_CombatSettings.Get();
					if (pWVar10 == null) goto LAB_027eb280;
					iVar7 = pWVar10.maxHealth;
					if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
					}
					iVar6 = Wardraft_Match_DzRejoin.RejoinHealth(iVar6,(bool)(bVar2 & bVar3),iVar7);
					pWVar8.rejoinHp = iVar6;
				}
				else {
					if ((!bVar3) || ((WStack_88._0_8_ & 0x100000000) == 0)) {
						pWVar8.deaths = pWVar8.deaths + 1;
					}
					pWVar8.eliminated = true;
				}
				args = func_0x02600adc(object___TypeInfo,4);
				iStack_78 = uid;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_78);
				if (args == null) goto LAB_027eb280;
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) {
		LAB_027eb288:
					uVar18 = func_0x02600cac();
					FUN_02600b5c(uVar18,0);
				}
				if ((int)args.Length == 0) {
		LAB_027eb284:
					ThrowIndexOutOfRangeException();
				}
				args[0] = pIVar11;
				func_0x026009b8(args.m_Items,pIVar11);
				fStack_8c = (float)pWVar8.actor;
				pIVar11 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 2) goto LAB_027eb284;
				args[1] = pIVar11;
				func_0x026009b8(args.m_Items + 1,pIVar11);
				iStack_90 = actor;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_90);
				if ((pIVar11 != null) && (lVar12 = func_0x02600b70(pIVar11,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 3) goto LAB_027eb284;
				args[2] = pIVar11;
				func_0x026009b8(args.m_Items + 2,pIVar11);
				pSVar14 = "[Match] uid {0} reconnected fast (actor {1} -> {2}): {3}.";
				pSVar13 = "was in a fight: eliminated";
				if (bVar4) {
					pSVar13 = System_Int32.ToString((int)pWVar8 + 0x30);
					pSVar13 = System_String.Concat("calm, may rejoin with ",pSVar13," HP");
				}
				if ((pSVar13 != null) && (lVar12 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar12 == 0)) goto LAB_027eb288;
				if ((uint)args.Length < 4) goto LAB_027eb284;
				args[3] = pSVar13;
				func_0x026009b8(args.m_Items + 3,pSVar13);
				pSVar14 = System_String.Format(pSVar14,args);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar14);
			}
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if ((((pWVar8 != null) && (bVar3)) && (bVar3 = Wardraft_Match_RosterEntry.get_Connected(pWVar8), bVar3)) && (((0 < pWVar8.actor && (0 < uid)) && ((pWVar8.actor != actor && ((bVar3 = Wardraft_Match_MatchNet.get_Online(), bVar3 && (pWVar23 = Wardraft_Match_MatchNet.Transport, pWVar23 != null)))))))) {
			lVar12 = *(long *)pWVar23;
			iVar6 = pWVar8.actor;
			uVar21 = (ulong)*(ushort *)(lVar12 + 0x12e);
			if (uVar21 != 0) {
				piVar20 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar20 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar15 = (undefined8 *)(lVar12 + (long)(*piVar20 + 4) * 0x10 + 0x138);
						goto LAB_027eacc0;
					}
					uVar21 = uVar21 - 1;
					piVar20 = piVar20 + 4;
				} while (uVar21 != 0);
			}
			puVar15 = (undefined8 *)func_0x025e35b8(pWVar23,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027eacc0:
			uVar21 = (*(code *)*puVar15)(pWVar23,iVar6,puVar15[1]);
			if (((uVar21 & 1) != 0) && (fVar25 = UnityEngine_Time.get_unscaledTime(), 5.0 < fVar25 - this.lastCollisionLog)) {
				fVar25 = UnityEngine_Time.get_unscaledTime();
				this.lastCollisionLog = fVar25;
				iStack_78 = uid;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_78);
				fStack_8c = (float)actor;
				pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				iStack_90 = pWVar8.actor;
				pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_90);
				pSVar14 = System_String.Format("[Match] uid {0} claimed by actor {1} while actor {2} (still in the session) has it: id collision or a reconnect in progress",pIVar11,pIVar16,pIVar17);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.LogWarning(pSVar14);
			}
		}
		if (this.Roster == null) goto LAB_027eb280;
		pWVar8 = Wardraft_Match_MatchRoster.Join(this.Roster,uid,actor,name);
		if ((e != null) && (e != pWVar8)) {
			if (e.inMatch != false) {
				if (pWVar8 == null) goto LAB_027eb280;
				pWVar8.inMatch = true;
			}
			if (e.startedIn == false) {
				if (pWVar8 == null) goto LAB_027eb280;
			}
			else {
				if (pWVar8 == null) goto LAB_027eb280;
				pWVar8.startedIn = true;
			}
			uVar26 = pWVar8.kills;
			uVar28 = pWVar8.deaths;
			uVar29 = e.kills;
			uVar30 = e.deaths;
			pWVar8.kills = uVar29 + uVar26;
			pWVar8.deaths = uVar30 + uVar28;
			if (this.Roster == null) goto LAB_027eb280;
			Wardraft_Match_MatchRoster.Remove(this.Roster,e);
		}
		bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar3) {
			pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
			if (((!bVar3) || ((this._Phase_k__BackingField & 0xfe) != 2)) || (iVar6 = Wardraft_Match_MatchNet.get_LocalActor(), iVar6 == actor)) goto LAB_027eae68;
			if (pWVar8 == null) goto LAB_027eb280;
			if (pWVar8.inMatch != false) goto LAB_027eae68;
			method_02 = extraout_x1;
			if (((this._Phase_k__BackingField == 2) && (pWVar8.rejoinable != false)) && (pWVar8.eliminated == false)) {
				iVar7 = Wardraft_Match_MatchNet.get_NowMs();
				iVar6 = this._MatchStartMs_k__BackingField;
				if ((Wardraft_Match_DzRejoin_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_DzRejoin_TypeInfo);
				}
				bVar3 = Wardraft_Match_DzRejoin.WindowOpen(iVar7 - iVar6);
				method_02 = extraout_x1_00;
				if (!bVar3) goto LAB_027eb034;
				piVar20 = &pWVar8.rejoinHp;
				bVar3 = true;
				bVar4 = true;
			}
			else {
		LAB_027eb034:
				bVar3 = Wardraft_Match_MatchDirector.get_LateJoinOpen(this,method_02);
				if (bVar3) {
					bVar22 = pWVar8.eliminated ^ 1;
				}
				else {
					bVar22 = 0;
				}
				pWVar10 = Wardraft_Combat_CombatSettings.Get();
				if (pWVar10 == null) goto LAB_027eb280;
				bVar4 = bVar22 == 0;
				bVar3 = !bVar4;
				piVar20 = &pWVar10.maxHealth;
			}
			if (this.w == null) goto LAB_027eb280;
			iVar6 = *piVar20;
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w == null) goto LAB_027eb280;
			Wardraft_Network_Items_NetWriter.Bool(this.w,bVar3);
			if (0xfe < iVar6) {
				iVar6 = 0xff;
			}
			if (this.w == null) goto LAB_027eb280;
			Wardraft_Network_Items_NetWriter.Byte(this.w,(byte)iVar6 & ((byte)(iVar6 >> 0x1f) ^ 0xff));
			if (this.w == null) goto LAB_027eb280;
			payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
			Wardraft_Match_MatchNet.Send(0xd5,payload,actor);
			if (bVar4) {
				if (!bVar3) {
					this._RejoinsRefused_k__BackingField = this._RejoinsRefused_k__BackingField + 1;
					iStack_78 = uid;
					pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_78);
					ppSVar1 = &"";
					if (pWVar8.eliminated != false) {
						ppSVar1 = &" (eliminated)";
					}
					pSVar13 = *ppSVar1;
					pSVar14 = "[Match] uid {0} refused: the pub DRAFT ZONE round is closed to new players{1}.";
					goto LAB_027eb248;
				}
				pWVar8.rejoinable = false;
				pWVar8.inMatch = true;
				this._RejoinsAllowed_k__BackingField = this._RejoinsAllowed_k__BackingField + 1;
				iStack_78 = uid;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_78);
				fStack_8c = (float)pWVar8.rejoinHp;
				pIVar16 = func_0x02600b74(int_TypeInfo,&fStack_8c);
				iStack_90 = pWVar8.kills;
				pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_90);
				pSVar14 = System_String.Format("[Match] uid {0} REJOINS the DRAFT ZONE round with {1} HP (kills {2} kept).",pIVar11,pIVar16,pIVar17);
			}
			else {
				pWVar8.rejoinable = false;
				pWVar8.inMatch = true;
				this._LateJoinsAllowed_k__BackingField = this._LateJoinsAllowed_k__BackingField + 1;
				iStack_78 = uid;
				pIVar11 = func_0x02600b74(int_TypeInfo,&iStack_78);
				iVar6 = this._PhaseEndMs_k__BackingField;
				iVar7 = Wardraft_Match_MatchNet.get_NowMs();
				fStack_8c = (float)(iVar6 - iVar7) / 1000.0;
				pSVar13 = func_0x02600b74(float_TypeInfo,&fStack_8c);
				pSVar14 = "[Match] uid {0} LATE-JOINS the pub DRAFT ZONE round ({1:F1} s left).";
		LAB_027eb248:
				pSVar14 = System_String.Format(pSVar14,pIVar11,pSVar13);
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar14);
		}
		else {
		LAB_027eae68:
			bVar3 = Wardraft_Match_MatchNet.get_IsAuthority();
			if (!bVar3) goto LAB_027eaf00;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (this._Phase_k__BackingField == 2) {
				if (pWVar8 == null) {
		LAB_027eb280:
					ThrowNullReferenceException();
				}
				if (pWVar8.eliminated == false) {
					bVar3 = Wardraft_CargoPlane_Destinations.MatchPrivate;
					method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						method_00 =  func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
					}
					bVar4 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
					if (bVar4 || bVar3 != false) {
		LAB_027eaedc:
						pWVar8.inMatch = true;
					}
					else {
						pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar9 = func_0x02600b6c();
						}
						bVar3 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar9);
						if (!bVar3) {
							iVar7 = Wardraft_Match_MatchNet.get_NowMs();
							iVar6 = this._MatchStartMs_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
							}
							method_01 = Wardraft_Match_DeathmatchSettings.Get();
							if (method_01 == null) goto LAB_027eb280;
							iVar5 = Wardraft_Match_MatchDirector.Ms(method_01.joinInProgressUntil,method_01);
							if (iVar7 - iVar6 < iVar5) goto LAB_027eaedc;
						}
					}
				}
			}
			else if (pWVar8 == null) goto LAB_027eb280;
			if (pWVar8.eliminated != false) {
				pWVar8.inMatch = false;
			}
		}
		this.dirty = true;
		LAB_027eaf00:
		if ((bVar24 != 0) && (pSVar19 = this.LobbyJoin, pSVar19 != null)) {
			(*(code *)pSVar19.invoke_impl)(pSVar19.method_code,pSVar19.method);
		}
		if (this._LocalUid_k__BackingField == uid) {
			this.helloAcked = true;
		}
		pSVar19 = this.StateChanged;
		if (pSVar19 != null) {
			(*(code *)pSVar19.invoke_impl)(pSVar19.method_code,pSVar19.method);
		}
		return;
	}

	private void SendState(int target)
	{
		int iVar1;
		bool bVar2;
		System_Byte_array *pSVar3;
		MethodInfo *method_00;
		undefined8 *puVar4;
		Wardraft_Match_MatchNet_StaticFields *pWVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Match_IMatchTransport_o *pWVar9;

		if (this.w != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (this.w != null) {
				Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchId_k__BackingField);
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Byte(this.w,this._Phase_k__BackingField);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Int(this.w,this._PhaseEndMs_k__BackingField);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchStartMs_k__BackingField);
							if (this.w != null) {
								Wardraft_Network_Items_NetWriter.UShort(this.w,(short)this._WavesDone_k__BackingField);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.Int(this.w,this.nextDropId);
									if (this.Roster != null) {
										Wardraft_Match_MatchRoster.Write(this.Roster,this.w);
										if (this.w != null) {
											pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
											method_00 = 0xb4;
											bVar2 = Wardraft_Match_MatchNet.get_Online(method_00);
											if (!bVar2) {
												return;
											}
											pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
											iVar1 = pWVar5._Sent_k__BackingField;
											if (cRam0000000005e099bf == '\0') {
												func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
												cRam0000000005e099bf = '\x01';
												pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
											}
											pWVar9 = pWVar5.Transport;
											pWVar5._Sent_k__BackingField = iVar1 + 1;
											lVar6 = *(long *)pWVar9;
											uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
											if (uVar7 != 0) {
												piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
												do {
													if (*(Wardraft_Match_IMatchTransport_c **)(piVar8 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
														puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 6) * 0x10 + 0x138);
														goto LAB_027fd890;
													}
													uVar7 = uVar7 - 1;
													piVar8 = piVar8 + 4;
												} while (uVar7 != 0);
											}
											puVar4 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
											(*(code *)*puVar4)(pWVar9,0xb4,pSVar3,target,puVar4[1]);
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
		ThrowNullReferenceException();
	}

	private void SendDrop(DropRecord d, int target)
	{
		int iVar1;
		bool bVar2;
		System_Byte_array *pSVar3;
		MethodInfo *method_00;
		undefined8 *puVar4;
		Wardraft_Match_MatchNet_StaticFields *pWVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_Match_IMatchTransport_o *pWVar9;

		if (this.w != null) {
			Wardraft_Network_Items_NetWriter.Clear(this.w);
			if (d != null) {
				Wardraft_Match_DropRecord.Write(d,this.w);
				if (this.w != null) {
					pSVar3 = Wardraft_Network_Items_NetWriter.ToArray(this.w);
					method_00 = 0xba;
					bVar2 = Wardraft_Match_MatchNet.get_Online(method_00);
					if (!bVar2) {
						return;
					}
					pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
					iVar1 = pWVar5._Sent_k__BackingField;
					if (cRam0000000005e099bf == '\0') {
						func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
						cRam0000000005e099bf = '\x01';
						pWVar5 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
					}
					pWVar9 = pWVar5.Transport;
					pWVar5._Sent_k__BackingField = iVar1 + 1;
					lVar6 = *(long *)pWVar9;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(Wardraft_Match_IMatchTransport_c **)(piVar8 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
								puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 6) * 0x10 + 0x138);
								goto LAB_027fd890;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar4 = (undefined8 *)func_0x025e35b8(pWVar9,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
					(*(code *)*puVar4)(pWVar9,0xba,pSVar3,target,puVar4[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnMessage(int sender, MatchMessage code, byte[] payload)
	{
		int iVar1;
		byte bVar2;
		byte bVar3;
		bool bVar4;
		bool bVar5;
		ushort uVar6;
		int iVar7;
		int iVar8;
		int start;
		int iVar9;
		Wardraft_Match_RosterEntry_o *pWVar10;
		Wardraft_Match_MatchDirector_c *pWVar11;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_String_o *pSVar12;
		Wardraft_Match_DropRecord_o *value;
		longlong lVar13;
		System_String_o *pSVar14;
		System_Object_array *pSVar15;
		Il2CppObject *pIVar16;
		long lVar17;
		Il2CppObject *arg1;
		undefined8 uVar18;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		Wardraft_Match_DropRecord_o *pWVar19;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar20;
		longlong lVar21;
		MethodInfo *pMVar22;
		System_Byte_array *method_05;
		System_Action_int__o *pSVar23;
		System_Action_DropRecord__o *pSVar24;
		System_Action_o *pSVar25;
		System_Action_MatchPhase__MatchPhase__o *pSVar26;
		code *pcVar27;
		System_Collections_Generic_List_Vector3__o *__this_01;
		float fVar28;
		UnityEngine_Vector3_o UVar29;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		int iStack_e4;
		byte abStack_e0 [4];
		int iStack_dc;
		int iStack_d8;
		byte abStack_d4 [4];
		Wardraft_Match_DropRecord_o *pWStack_d0;
		Wardraft_Match_DropRecord_o *pWStack_c8;
		undefined1 auStack_c0 [16];
		Il2CppObject *pIStack_b0;
		Wardraft_Match_DropRecord_o *pWStack_a0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		Wardraft_Network_Items_NetReader_o WStack_80;
		int iStack_68;
		uint uStack_64;

		method_05 = payload;
		pMVar20 = 0x0;
		WStack_80.data = 0x0;
		WStack_80.position = 0;
		WStack_80.failed = false;
		WStack_80._13_3_ = 0;
		SStack_98._dictionary = 0x0;
		SStack_98._index = 0;
		SStack_98._version = 0;
		SStack_98._currentValue = 0x0;
		uStack_64 = 0;
		pWStack_a0 = 0x0;
		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		pIStack_b0 = 0x0;
		pWStack_d0 = 0x0;
		pWStack_c8 = 0x0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_80,payload);
		if (0xd4 < code) {
			if (code == 0xd5) {
				bVar5 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
				bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
				uStack_64 = (uint)bVar3;
				if (WStack_80.failed != false) {
					return;
				}
				bVar4 = Wardraft_Match_MatchNet.get_Online();
				if ((bVar4) && (iVar8 = this.admissionAnsweredActor, iVar7 = Wardraft_Match_MatchNet.get_LocalActor(), iVar8 == iVar7)) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[Match] a repeated admission answer ignored (the first one counts).");
					return;
				}
				iVar8 = Wardraft_Match_MatchNet.get_LocalActor();
				this.admissionAnsweredActor = iVar8;
				this.helloAcked = true;
				pSVar12 = "[Match] Rejoin answer from the authority: ";
				pSVar14 = "REFUSED (round closed)";
				if (bVar5) {
					pSVar14 = System_Int32.ToString((int)&uStack_64);
					pSVar14 = System_String.Concat("back in with ",pSVar14," HP");
				}
				pSVar12 = System_String.Concat(pSVar12,pSVar14,".");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.LastPubOffer = false;
				if (bVar5) {
					if ((int)uStack_64 < 2) {
						uStack_64 = 1;
					}
					this._PendingRejoinHp_k__BackingField = uStack_64;
					return;
				}
				pSVar25 = this.RejoinRefused;
				this._PendingRejoinHp_k__BackingField = 0;
				if (pSVar25 == null) {
					return;
				}
				(*(code *)pSVar25.invoke_impl)(pSVar25.method_code,pSVar25.method);
				return;
			}
			if (code != 0xd7) {
				if (code != 0xd8) {
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar23 = Wardraft_Match_MatchDirector.MergedInSeen;
				if (pSVar23 == null) {
					return;
				}
				(*(code *)pSVar23.invoke_impl) (pSVar23.method_code,(ulong)(uint)sender,pSVar23.method);
				return;
			}
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			pSVar12 = Wardraft_Network_Items_NetReader.ShortString(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar5 = System_String.IsNullOrEmpty(pSVar12);
			if (bVar5) {
				return;
			}
			Wardraft_Match_MatchDirector.OnMoveOrder(this,sender,iVar8,pSVar12,method);
			return;
		}
		switch(code) {
		case 0xb4:
			bVar5 = Wardraft_Match_MatchNet.get_Online();
			if (bVar5) {
				iVar8 = Wardraft_Match_MatchNet.get_AuthorityActor();
				Wardraft_Match_MatchDirector.NoteAuthority(this,iVar8,pMVar20);
			}
			bVar5 = Wardraft_Match_MatchNet.get_IsAuthority();
			if ((bVar5) && (iVar8 = Wardraft_Match_MatchNet.get_LocalActor(), iVar8 != sender)) {
				bVar5 = Wardraft_Match_MatchDirector.InheritAdopts(this,sender,payload,method_05);
				if ((!bVar5) && (bVar5 = Wardraft_Match_MatchDirector.AuthorityAdoptsDeputy(this,sender,payload,method_05), !bVar5)) {
					this.dirty = true;
					Wardraft_Match_MatchDirector.OnForeignStateAsAuthority(this,sender,payload,method_05);
		code_r0x027ee0b0:
					Wardraft_Match_MatchDirector.NoteRoundSpoof(this,sender,payload,method_05);
					return;
				}
			}
			else {
				iVar8 = Wardraft_Match_MatchNet.get_AuthorityActor();
				bVar5 = Wardraft_Match_MatchNet.get_Online();
				if (((iVar8 == sender) || ((iVar8 < 1 || (!bVar5)))) || (iVar7 = Wardraft_Match_MatchNet.get_LocalActor(), iVar7 == sender)) {
					bVar5 = Wardraft_Match_MatchNet.get_Online();
					if (((iVar8 == sender) && (bVar5)) && (bVar5 = Wardraft_Match_MatchDirector.MasterStateAllowed(this,sender,payload,method_05), !bVar5)) {
						return;
					}
				}
				else {
					bVar5 = Wardraft_Match_MatchDirector.AcceptDeputyState(this,sender,payload,method_05);
					if (!bVar5) {
						if (this.previousAuthority == sender) {
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar7 = Wardraft_Match_MatchDirector. _ForeignStatesIgnored_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
							Wardraft_Match_MatchDirector. _ForeignStatesIgnored_k__BackingField = iVar7 + 1;
							fVar28 = Wardraft_Match_MatchDirector.get_Clock(pWVar11);
							if (5.0 < fVar28 - this.lastForeignLog) {
								pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									pWVar11 = func_0x02600b6c();
								}
								fVar28 = Wardraft_Match_MatchDirector.get_Clock(pWVar11);
								this.lastForeignLog = fVar28;
								SStack_100._list._0_4_ = sender;
								pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_100);
								iStack_68 = iVar8;
								arg1 = func_0x02600b74(int_TypeInfo,&iStack_68);
								method_05 = 0x0;
								pSVar12 = System_String.Format("[Match] State from the previous authority actor {0} ignored: the authority is actor {1}.",pIVar16,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar12);
							}
						}
						goto code_r0x027ee0b0;
					}
				}
			}
			pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar11 = func_0x02600b6c();
			}
			fVar28 = Wardraft_Match_MatchDirector.get_Clock(pWVar11);
			this.lastAuthorityStateAt = fVar28;
			this.stallSince = -1.0;
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
			iVar7 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			start = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			uVar6 = Wardraft_Network_Items_NetReader.UShort(&WStack_80);
			iVar9 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar5 = Wardraft_Match_MatchDirector.IsStaleState(this,bVar3,start,iVar7,method);
			if (bVar5) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar7 = Wardraft_Match_MatchDirector. _StaleStatesIgnored_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
				Wardraft_Match_MatchDirector._StaleStatesIgnored_k__BackingField = iVar7 + 1;
				fVar28 = Wardraft_Match_MatchDirector.get_Clock(pWVar11);
				if (fVar28 - this.lastStaleLog <= 2.0) {
					return;
				}
				pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar11 = func_0x02600b6c();
				}
				fVar28 = Wardraft_Match_MatchDirector.get_Clock(pWVar11);
				this.lastStaleLog = fVar28;
				pSVar15 = func_0x02600adc(object___TypeInfo,7);
				SStack_100._list._0_4_ = sender;
				pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_100);
				if (pSVar15 != null) {
					if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) {
		code_r0x027ee108:
						uVar18 = func_0x02600cac();
						FUN_02600b5c(uVar18,0);
					}
					if ((int)pSVar15.Length != 0) {
						pSVar15[0] = pIVar16;
						func_0x026009b8(pSVar15.m_Items,pIVar16);
						iStack_68 = iVar8;
						pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_68);
						if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
						if (1 < (uint)pSVar15.Length) {
							pSVar15[1] = pIVar16;
							func_0x026009b8(pSVar15.m_Items + 1,pIVar16);
							abStack_d4[0] = bVar3;
							pIVar16 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_d4);
							if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
							if (2 < (uint)pSVar15.Length) {
								pSVar15[2] = pIVar16;
								func_0x026009b8(pSVar15.m_Items + 2,pIVar16);
								iStack_d8 = start;
								pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_d8);
								if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
								if (3 < (uint)pSVar15.Length) {
									pSVar15[3] = pIVar16;
									func_0x026009b8(pSVar15.m_Items + 3,pIVar16);
									iStack_dc = this._MatchId_k__BackingField;
									pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_dc);
									if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
									if (4 < (uint)pSVar15.Length) {
										pSVar15[4] = pIVar16;
										func_0x026009b8(pSVar15.m_Items + 4,pIVar16);
										abStack_e0[0] = this._Phase_k__BackingField;
										pIVar16 =  func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_e0);
										if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
										if (5 < (uint)pSVar15.Length) {
											pSVar15[5] = pIVar16;
											func_0x026009b8(pSVar15.m_Items + 5,pIVar16);
											iStack_e4 = this._MatchStartMs_k__BackingField;
											pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_e4);
											if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
											if (6 < (uint)pSVar15.Length) {
												pSVar15[6] = pIVar16;
												func_0x026009b8(pSVar15.m_Items + 6,pIVar16);
												pSVar12 = System_String.Format("[Match] B1 stale state from actor {0} ignored: match {1} {2} start {3} (have match {4} {5} start {6}).",pSVar15);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogWarning(pSVar12);
												return;
											}
										}
									}
								}
							}
						}
					}
		code_r0x027ee104:
					ThrowIndexOutOfRangeException();
				}
				goto code_r0x027ee100;
			}
			bVar5 = false;
			if ((start != 0) && (this._MatchStartMs_k__BackingField != 0)) {
				bVar5 = (start - this._MatchStartMs_k__BackingField) + 0xfaU < 0x1f5;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			pMVar20 = 0x0;
			bVar5 = Wardraft_Match_MatchRoster.Read(this.Roster,&WStack_80,bVar5);
			if (!bVar5) {
				return;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			bVar5 = 0 < this.Roster._LastReadKept_k__BackingField;
			pMVar22 = (ulong)bVar5;
			Wardraft_Match_MatchDirector.NoteScoresBehind(this,sender,bVar5,pMVar20);
			iVar1 = this._MatchId_k__BackingField;
			this._MatchStartMs_k__BackingField = start;
			this._MatchId_k__BackingField = iVar8;
			this._WavesDone_k__BackingField = (uint)uVar6;
			this.nextDropId = iVar9;
			pMVar20 = extraout_x1_00;
			if ((bVar3 == 2) && (iVar8 != iVar1)) {
				if (this.drops == null) goto code_r0x027ee100;
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
				Wardraft_Match_MatchDirector.ClearMove(this,"a new round",pMVar22);
				SStack_100._list._0_4_ = this._MatchId_k__BackingField;
				pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_100);
				pSVar12 = System_String.Format("[Match] Match {0} started (from the authority).",pIVar16);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				pSVar25 = this.MatchReset;
				pMVar20 = extraout_x1_01;
				if (pSVar25 != null) {
					(*(code *)pSVar25.invoke_impl)(pSVar25.method_code,pSVar25.method);
					pMVar20 = extraout_x1_02;
				}
			}
			bVar2 = this._Phase_k__BackingField;
			this._Phase_k__BackingField = bVar3;
			this._PhaseEndMs_k__BackingField = iVar7;
			bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar20);
			lVar17 = 0xd8;
			if (!bVar5) {
				lVar17 = 200;
			}
			*(undefined1 *)((long)&this.klass + lVar17) = 1;
			bVar5 = Wardraft_Match_MatchNet.get_IsAuthority();
			pMVar20 = extraout_x1_03;
			if ((!bVar5) && (iVar7 = Wardraft_Match_MatchNet.get_AuthorityActor(), pMVar20 = extraout_x1_04, iVar7 == sender)) {
				this.stateFrom = sender;
			}
			if (bVar2 != bVar3) {
				pSVar15 = func_0x02600adc(object___TypeInfo,5);
				iStack_dc = CONCAT31(iStack_dc._1_3_,bVar2);
				pIVar16 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_dc);
				if (pSVar15 == null) goto code_r0x027ee100;
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
				if ((int)pSVar15.Length == 0) goto code_r0x027ee104;
				pSVar15[0] = pIVar16;
				func_0x026009b8(pSVar15.m_Items,pIVar16);
				iStack_e4 = CONCAT31(iStack_e4._1_3_,bVar3);
				pIVar16 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_e4);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar15.Length < 2) goto code_r0x027ee104;
				pSVar15[1] = pIVar16;
				func_0x026009b8(pSVar15.m_Items + 1,pIVar16);
				SStack_100._list._0_4_ = sender;
				pIVar16 = func_0x02600b74(int_TypeInfo,&SStack_100);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar15.Length < 3) goto code_r0x027ee104;
				pSVar15[2] = pIVar16;
				func_0x026009b8(pSVar15.m_Items + 2,pIVar16);
				iStack_68 = iVar8;
				pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_68);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar15.Length < 4) goto code_r0x027ee104;
				pSVar15[3] = pIVar16;
				func_0x026009b8(pSVar15.m_Items + 3,pIVar16);
				iStack_d8 = start;
				pIVar16 = func_0x02600b74(int_TypeInfo,&iStack_d8);
				if ((pIVar16 != null) && (lVar17 = func_0x02600b70(pIVar16,(((pSVar15.obj).klass)._1).element_class), lVar17 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar15.Length < 5) goto code_r0x027ee104;
				pSVar15[4] = pIVar16;
				func_0x026009b8(pSVar15.m_Items + 4,pIVar16);
				pSVar12 = System_String.Format("[Match] state {0} -> {1} from actor {2} (match {3}, start {4})",pSVar15);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				pSVar26 = this.PhaseChanged;
				pMVar20 = extraout_x1_05;
				if (pSVar26 != null) {
					(*(code *)pSVar26.invoke_impl)(pSVar26.method_code,bVar2,bVar3,pSVar26.method);
					pMVar20 = extraout_x1_06;
				}
			}
			pWVar10 = Wardraft_Match_MatchDirector.get_LocalEntry(this,pMVar20);
			if ((pWVar10 != null) && (iVar8 = pWVar10.actor, iVar7 = Wardraft_Match_MatchNet.get_LocalActor(), iVar8 == iVar7)) {
				this.helloAcked = true;
			}
			pSVar25 = this.StateChanged;
			goto joined_r0x027ed0f0;
		case 0xb5:
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			pSVar12 = Wardraft_Network_Items_NetReader.ShortString(&WStack_80);
			if (WStack_80.failed == false) {
				if (0.0 <= this.inheritSince) {
					if (this.inheritAnswered == null) goto code_r0x027ee100;
					System_Collections_Generic_HashSet<int>.Add(this.inheritAnswered,sender, Method_System_Collections_Generic_HashSet<int>_Add__);
				}
				Wardraft_Match_MatchDirector.OnHello(this,sender,iVar8,pSVar12,method);
			}
			break;
		case 0xb6:
			bVar5 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar4 = Wardraft_Match_MatchNet.get_IsAuthority();
			if ((!bVar4) && (bVar4 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_01), !bVar4))
			{
				return;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			pWVar10 = Wardraft_Match_MatchRoster.ByActor(this.Roster,sender);
			if (pWVar10 == null) {
				return;
			}
			if (4 < this._Phase_k__BackingField) {
				return;
			}
			if ((1 << (ulong)(this._Phase_k__BackingField & 0x1f) & 0x13U) == 0) {
				return;
			}
			if (bVar5) {
				pWVar11 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar11 = func_0x02600b6c();
				}
				bVar4 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar11);
				if (((!bVar4) || (this._Phase_k__BackingField != 0)) || (bVar4 = Wardraft_Match_MatchDirector.get_ReadyAllowed(this,method_02), bVar4)) goto code_r0x027ed0d0;
				pWVar10.ready = false;
			}
			else {
		code_r0x027ed0d0:
				pWVar10.ready = bVar5;
			}
			if (this.Roster == null) {
		code_r0x027ee100:
				ThrowNullReferenceException();
			}
			Wardraft_Match_MatchRoster.Changed(this.Roster);
			pSVar25 = this.StateChanged;
			this.dirty = true;
		joined_r0x027ed0f0:
			if (pSVar25 != null) {
				(*(code *)pSVar25.invoke_impl)(pSVar25.method_code,pSVar25.method);
			}
			break;
		case 0xb7:
			bVar5 = Wardraft_Match_MatchNet.get_Online();
			if (((((bVar5) && (bVar5 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar5)) && (bVar5 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_03), !bVar5)) && ((this.stateKnown != false && (iVar8 = Wardraft_Match_MatchNet.get_AuthorityActor(), iVar8 == sender)))) && (this.stateFrom != sender)) {
				Wardraft_Match_MatchDirector.SendState(this,sender,pMVar20);
			}
			Wardraft_Match_MatchDirector.SendHello(this,sender,pMVar20);
			bVar5 = Wardraft_Match_MatchNet.get_IsAuthority();
			pMVar22 = method_04;
			if (((bVar5) || (bVar5 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_04), pMVar22 = extraout_x1, bVar5)) && (bVar5 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar22), !bVar5))
			{
				Wardraft_Match_MatchDirector.SendState(this,sender,pMVar20);
				if ((this.drops == null) || (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_get_Values__), __this_00 == null)) goto code_r0x027ee100;
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_DropRecord>_GetEnumerator__);
				while (bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropRecord>_MoveNext__), bVar5) {
					pMVar20 = (ulong)(uint)sender;
					Wardraft_Match_MatchDirector.SendDrop(this,SStack_98._currentValue,sender, method_05);
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropRecord>_Dispose__);
				if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_WeaponSpawns.SendSnapshot(sender);
				Wardraft_Match_MatchDirector.SendMove(this,sender,pMVar20);
			}
			break;
		case 0xb8:
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if ((WStack_80.failed == false) && ((bVar5 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar5 || (bVar5 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00), bVar5)))) {
				Wardraft_Match_MatchDirector.GrantSpawn(this,sender,iVar8,method_05);
			}
			break;
		case 0xb9:
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			UVar29 = Wardraft_Network_Items_NetReader.Vector3(&WStack_80);
			fVar28 = Wardraft_Network_Items_NetReader.Float(&WStack_80);
			if ((WStack_80.failed == false) && (this.spawnRequestId == iVar8)) {
				if (this._HasGrant_k__BackingField != false) {
					this._GrantRefreshes_k__BackingField = this._GrantRefreshes_k__BackingField + 1;
				}
				(this._GrantPosition_k__BackingField).x = UVar29.x;
				(this._GrantPosition_k__BackingField).y = UVar29.y;
				(this._GrantPosition_k__BackingField).z = UVar29.z;
				this._HasGrant_k__BackingField = true;
				this._GrantYaw_k__BackingField = fVar28;
			}
			break;
		case 0xba:
			value = Wardraft_Match_DropRecord.Read(&WStack_80);
			if (value == null) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar5 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops, value.id,(Il2CppObject **)&pWStack_a0,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (bVar5) {
				if (value.holeMs == null) goto code_r0x027ee100;
				System_Collections_Generic_List<int>.GetEnumerator(&SStack_100,value.holeMs, Method_System_Collections_Generic_List<int>_GetEnumerator__);
				auStack_c0._0_8_ = CONCAT44(SStack_100._list._4_4_,(int)SStack_100._list);
				auStack_c0._8_4_ = SStack_100._index;
				auStack_c0._12_4_ = SStack_100._version;
				pIStack_b0 = SStack_100._current;
				while (bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), pIVar16 = pIStack_b0, bVar5) {
					iVar8 = (int)pIStack_b0;
					bVar5 = System_Collections_Generic_List<int>.Contains(pWStack_a0.holeMs,(int)pIStack_b0,  Method_System_Collections_Generic_List<int>_Contains__);
					pWVar19 = pWStack_a0;
					if (!bVar5) {
						__this_01 = value.holeAt;
						iVar7 = FUN_035f3f80(value.holeMs,(ulong)pIVar16 & 0xffffffff, Method_System_Collections_Generic_List<int>_IndexOf__);
						UVar29 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,iVar7,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
						Wardraft_Match_DropRecord.AddHole(pWVar19,iVar8,UVar29);
					}
				}
				System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				if (pWStack_a0 == null) goto code_r0x027ee100;
				pWStack_a0.itemsSpawned = (bool)(value.itemsSpawned | pWStack_a0.itemsSpawned);
				pWVar19 = pWStack_a0;
				if (pWStack_a0.emptiedMs == 0) {
					pWStack_a0.emptiedMs = value.emptiedMs;
				}
				goto code_r0x027ed664;
			}
			if (this.drops == null) goto code_r0x027ee100;
			System_Collections_Generic_Dictionary<int,_object>.set_Item(this.drops,value.id, value,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_set_Item__);
			pSVar24 = this.DropAdded;
			if (pSVar24 == null) {
				return;
			}
			pcVar27 = (code *)pSVar24.invoke_impl;
			lVar13 = pSVar24.method_code;
			lVar21 = pSVar24.method;
			goto code_r0x027ed678;
		case 0xbb:
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			iVar7 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			UVar29 = Wardraft_Network_Items_NetReader.Direction(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar5 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops,iVar8, (Il2CppObject **)&pWStack_c8,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (!bVar5) {
				return;
			}
			if (pWStack_c8 == null) goto code_r0x027ee100;
			Wardraft_Match_DropRecord.AddHole(pWStack_c8,iVar7,UVar29);
			pSVar24 = this.DropChanged;
			value = pWStack_c8;
			goto joined_r0x027ed334;
		case 0xbc:
			iVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			bVar5 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
			iVar7 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar4 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops,iVar8, (Il2CppObject **)&pWStack_d0,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (!bVar4) {
				return;
			}
			if (pWStack_d0 == null) goto code_r0x027ee100;
			pWStack_d0.itemsSpawned = (bool)(pWStack_d0.itemsSpawned | bVar5);
			pWVar19 = pWStack_d0;
			if (pWStack_d0.emptiedMs == 0) {
				pWStack_d0.emptiedMs = iVar7;
			}
		code_r0x027ed664:
			pSVar24 = this.DropChanged;
			value = pWVar19;
		joined_r0x027ed334:
			if (pSVar24 != null) {
				pcVar27 = (code *)pSVar24.invoke_impl;
				lVar13 = pSVar24.method_code;
				lVar21 = pSVar24.method;
		code_r0x027ed678:
				(*pcVar27)(lVar13,value,lVar21);
			}
			break;
		case 0xbd:
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_WeaponSpawns.OnStateMessage(payload);
		}
		return;
	}

	[CompilerGenerated]
	public static int get_LocalClockEnds()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._LocalClockEnds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LocalClockEnds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._LocalClockEnds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DeputyTakeovers()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._DeputyTakeovers_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DeputyTakeovers(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._DeputyTakeovers_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DeputyStepDowns()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._DeputyStepDowns_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DeputyStepDowns(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._DeputyStepDowns_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DeputyAdoptions()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._DeputyAdoptions_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DeputyAdoptions(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._DeputyAdoptions_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_RoundSpoofsIgnored()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._RoundSpoofsIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RoundSpoofsIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._RoundSpoofsIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_RoundSpoofFlags()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._RoundSpoofFlags_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RoundSpoofFlags(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._RoundSpoofFlags_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_TooFastIgnored()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._TooFastIgnored_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_TooFastIgnored(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._TooFastIgnored_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_AuthorityTickErrors()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._AuthorityTickErrors_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_AuthorityTickErrors(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._AuthorityTickErrors_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_AuthorityHandoffs()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._AuthorityHandoffs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_AuthorityHandoffs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._AuthorityHandoffs_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_RoundEndsSeen()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._RoundEndsSeen_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RoundEndsSeen(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._RoundEndsSeen_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_DoubleRoundEnds()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._DoubleRoundEnds_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_DoubleRoundEnds(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._DoubleRoundEnds_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LastRoundEndLateMs()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._LastRoundEndLateMs_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastRoundEndLateMs(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._LastRoundEndLateMs_k__BackingField = value;
		return;
	}

	public int get_DeputyActor()
	{
		return this.deputyActor;
	}

	public bool get_IsDeputy()
	{
		int iVar1;
		bool bVar2;
		int iVar3;

		bVar2 = false;
		if (this.deputyActor != 0) {
			bVar2 = Wardraft_Match_MatchNet.get_Online();
			if ((bVar2) && (iVar1 = this.deputyActor, iVar3 = Wardraft_Match_MatchNet.get_LocalActor(), iVar1 == iVar3)) {
				bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
				bVar2 = !bVar2;
			}
			else {
				bVar2 = false;
			}
		}
		return bVar2;
	}

	public bool get_ActsAsAuthority()
	{
		int iVar1;
		bool bVar2;
		int iVar3;

		bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
		if (bVar2) {
			return true;
		}
		bVar2 = false;
		if (this.deputyActor != 0) {
			bVar2 = Wardraft_Match_MatchNet.get_Online();
			if ((bVar2) && (iVar1 = this.deputyActor, iVar3 = Wardraft_Match_MatchNet.get_LocalActor(), iVar1 == iVar3)) {
				bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
				bVar2 = !bVar2;
			}
			else {
				bVar2 = false;
			}
		}
		return bVar2;
	}

	private bool PastEndBy(int now, float seconds)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;

		iVar1 = this._PhaseEndMs_k__BackingField;
		if ((iVar1 == 0) || (this._Phase_k__BackingField == 0)) {
			bVar2 = false;
		}
		else {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_Match_MatchDirector.Ms(seconds,method_00);
			bVar2 = iVar3 < now - iVar1;
		}
		return bVar2;
	}

	private bool DeadState(MatchPhase phase, int end)
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		MethodInfo *method_00;

		bVar1 = false;
		if ((phase != 0) && (end != 0)) {
			uVar2 = Wardraft_Match_MatchNet.get_NowMs();
			method_00 = (ulong)uVar2;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			}
			iVar3 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.LocalEndGraceSeconds, method_00);
			bVar1 = iVar3 < (int)(uVar2 - end);
		}
		return bVar1;
	}

	private bool InTakeoverWindow(int now)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		Wardraft_Match_MatchDirector_c *method_00;
		float s;

		if (this.deputyActor != 0) {
			return true;
		}
		iVar1 = this.unconfirmedEndMs;
		if (iVar1 != 0) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.LocalEndGraceSeconds, Wardraft_Match_MatchDirector_TypeInfo);
			if (iVar3 < now - iVar1) {
				return true;
			}
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		s = Wardraft_Match_MatchDirector.LocalEndGraceSeconds;
		iVar1 = this._PhaseEndMs_k__BackingField;
		if ((iVar1 == 0) || (this._Phase_k__BackingField == 0)) {
			bVar2 = false;
		}
		else {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_Match_MatchDirector.Ms(s,method_00);
			bVar2 = iVar3 < now - iVar1;
		}
		return bVar2;
	}

	private static bool PeekState(byte[] payload, out int mid, out MatchPhase phase, out int end, out int start)
	{
		byte bVar1;
		int iVar2;
		Wardraft_Network_Items_NetReader_o WStack_40;

		WStack_40.position = 0;
		WStack_40.failed = false;
		WStack_40._13_3_ = 0;
		WStack_40.data = 0x0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_40,payload);
		iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_40);
		*mid = iVar2;
		bVar1 = Wardraft_Network_Items_NetReader.Byte(&WStack_40);
		*phase = bVar1;
		iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_40);
		*end = iVar2;
		iVar2 = Wardraft_Network_Items_NetReader.Int(&WStack_40);
		*start = iVar2;
		return WStack_40.failed == false;
	}

	private bool Forward(MatchPhase phase, int start)
	{
		int iVar1;

		if ((this._MatchStartMs_k__BackingField != 0) && (iVar1 = start - this._MatchStartMs_k__BackingField, iVar1 < 0xfb)) {
			if (-0xfb < iVar1) {
				return this._Phase_k__BackingField < phase;
			}
			return false;
		}
		return true;
	}

	private void ConfirmEnd(MatchPhase phase, int start)
	{
		int iVar1;

		if ((this.unconfirmedEndMs != 0) && ((iVar1 = start - this.unconfirmedRoundStart, 0xfa < iVar1 || ((phase != 2 && (-0xfb < iVar1)))))) {
			this.unconfirmedEndMs = 0;
		}
		return;
	}

	private void LocalClockEnd(int now)
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		Wardraft_Match_MatchDirector_c *method_00;
		Wardraft_Match_DeathmatchSettings_o *pWVar5;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *message;
		undefined8 uVar8;
		MethodInfo *in_x3;
		byte phase;
		float fVar9;
		float fVar10;
		byte abStack_5c [4];
		int iStack_58;
		float fStack_54;
		int iStack_48;
		int iStack_44;

		iVar1 = this._PhaseEndMs_k__BackingField;
		if (iVar1 == 0) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.LocalEndGraceSeconds, Wardraft_Match_MatchDirector_TypeInfo);
		if (now - iVar1 < iVar3) {
			return;
		}
		iVar1 = this._PhaseEndMs_k__BackingField;
		iVar3 = this._MatchStartMs_k__BackingField;
		if (this._Phase_k__BackingField == 3) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar5 == null) goto LAB_027f1008;
			fVar10 = pWVar5.fadeToResults;
			pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar5 == null) goto LAB_027f1008;
			fVar9 = pWVar5.resultsLength;
		LAB_027f0d18:
			fVar10 = fVar10 + fVar9;
			phase = 4;
		}
		else {
			if (this._Phase_k__BackingField != 2) {
				return;
			}
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_MatchDirector.get_IsDeathmatch(method_00);
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			}
			pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
			if (pWVar5 == null) goto LAB_027f1008;
			if (bVar2) {
				fVar10 = pWVar5.fadeToResults;
				pWVar5 = Wardraft_Match_DeathmatchSettings.Get();
				if (pWVar5 == null) goto LAB_027f1008;
				fVar9 = pWVar5.dmResultsLength;
				goto LAB_027f0d18;
			}
			fVar10 = pWVar5.freeRoam;
			phase = 3;
		}
		iVar4 = Wardraft_Match_MatchDirector.Ms(fVar10,pWVar5);
		Wardraft_Match_MatchDirector.SetPhase(this,phase,iVar4 + iVar1,in_x3);
		if (this.unconfirmedEndMs == 0) {
			this.unconfirmedEndMs = iVar1;
			this.unconfirmedRoundStart = iVar3;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar4 = Wardraft_Match_MatchDirector._LocalClockEnds_k__BackingField;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchDirector._LocalClockEnds_k__BackingField = iVar4 + 1;
		args = func_0x02600adc(object___TypeInfo,5);
		iStack_44 = this._MatchId_k__BackingField;
		pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_44);
		if (args == null) {
		LAB_027f1008:
			ThrowNullReferenceException();
		}
		if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_027f0ffc:
			uVar8 = func_0x02600cac();
			FUN_02600b5c(uVar8,0);
		}
		if ((int)args.Length != 0) {
			args[0] = pIVar6;
			func_0x026009b8(args.m_Items,pIVar6);
			iStack_48 = iVar3;
			pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_48);
			if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027f0ffc;
			if (1 < (uint)args.Length) {
				args[1] = pIVar6;
				func_0x026009b8(args.m_Items + 1,pIVar6);
				fStack_54 = (float)(now - iVar1) / 1000.0;
				pIVar6 = func_0x02600b74(float_TypeInfo,&fStack_54);
				if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027f0ffc;
				if (2 < (uint)args.Length) {
					args[2] = pIVar6;
					func_0x026009b8(args.m_Items + 2,pIVar6);
					iStack_58 = Wardraft_Match_MatchNet.get_AuthorityActor();
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_58);
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027f0ffc;
					if (3 < (uint)args.Length) {
						args[3] = pIVar6;
						func_0x026009b8(args.m_Items + 3,pIVar6);
						abStack_5c[0] = this._Phase_k__BackingField;
						pIVar6 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_5c);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027f0ffc;
						if (4 < (uint)args.Length) {
							args[4] = pIVar6;
							func_0x026009b8(args.m_Items + 4,pIVar6);
							message = System_String.Format("[Match] v61 round clock: match {0} (start {1}) ended HERE {2:F1} s after its end with no word from authority actor {3}: {4}.",args);
							if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Debug_TypeInfo);
							}
							UnityEngine_Debug.LogWarning(message);
							return;
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private void RoundClockReplica()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		int now;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		undefined8 *puVar8;
		Wardraft_Match_MatchDirector_c *pWVar9;
		Il2CppObject *arg0;
		Il2CppObject *pIVar10;
		System_String_o *pSVar11;
		System_Object_array *args;
		undefined8 uVar12;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppObject *in_x2;
		long lVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_Match_IMatchTransport_o *pWVar16;
		System_Collections_Generic_List_int__o *pSVar17;
		int *piVar18;
		float fVar19;
		int iStack_a0;
		int iStack_9c;
		float fStack_98;
		byte abStack_94 [4];
		System_Collections_Generic_List_Enumerator_T__o SStack_90;
		float fStack_74;
		undefined1 auStack_70 [16];
		Il2CppObject *pIStack_60;

		auStack_70._0_8_ = 0x0;
		auStack_70._8_4_ = 0;
		auStack_70._12_4_ = 0;
		pIStack_60 = 0x0;
		now = Wardraft_Match_MatchNet.get_NowMs();
		piVar18 = &this.unconfirmedEndMs;
		if ((this.unconfirmedEndMs != 0) && (this._MatchStartMs_k__BackingField != this.unconfirmedRoundStart)) {
			*piVar18 = 0;
		}
		Wardraft_Match_MatchDirector.LocalClockEnd(this,now,in_x2);
		iVar4 = Wardraft_Match_MatchNet.get_LocalActor();
		iVar6 = this.deputyActor;
		method_00 = extraout_x1;
		if ((iVar6 != 0) && (iVar6 != iVar4)) {
			pWVar16 = Wardraft_Match_MatchNet.Transport;
			if (pWVar16 != null) {
				lVar13 = *(long *)pWVar16;
				uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
				if (uVar14 != 0) {
					piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar15 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar8 = (undefined8 *)(lVar13 + (long)(*piVar15 + 4) * 0x10 + 0x138);
							goto LAB_027e4f54;
						}
						uVar14 = uVar14 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar14 != 0);
				}
				puVar8 = (undefined8 *)func_0x025e35b8(pWVar16,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027e4f54:
				in_x2 = puVar8[1];
				uVar14 = (*(code *)*puVar8)(pWVar16,iVar6);
				if ((uVar14 & 1) != 0) {
					pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar9 = func_0x02600b6c();
					}
					fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
					method_00 = extraout_x1_00;
					if (fVar19 - this.deputySeenAt <= Wardraft_Match_MatchDirector.SilentAuthoritySeconds) goto LAB_027e5050;
				}
			}
			SStack_90._list._0_4_ = this.deputyActor;
			arg0 = func_0x02600b74(int_TypeInfo,&SStack_90);
			pIVar10 = arg0;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pIVar10 = func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
			}
			fStack_74 = Wardraft_Match_MatchDirector.get_Clock(pIVar10);
			fStack_74 = fStack_74 - this.deputySeenAt;
			in_x2 = func_0x02600b74(float_TypeInfo,&fStack_74);
			pSVar11 = System_String.Format("[Match] v61 deputy actor {0} left / silent {1:F1} s: the next one may stand in.",arg0,in_x2);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.LogWarning(pSVar11);
			this.deputyActor = 0;
			method_00 = extraout_x1_01;
		}
		LAB_027e5050:
		bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00);
		if (bVar2) {
			Wardraft_Match_MatchDirector.SafeAuthorityTick(this,method_01);
			return;
		}
		if (this.deputyActor != 0) {
			return;
		}
		if (Wardraft_Match_MatchNet.Transport == null) {
			return;
		}
		iVar6 = *piVar18;
		if (iVar6 == 0) {
		LAB_027e50e8:
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = Wardraft_Match_MatchDirector.PastEndBy(this,now, Wardraft_Match_MatchDirector.DeputyGraceSeconds, in_x2);
			if (!bVar2) {
				return;
			}
			bVar2 = true;
		}
		else {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar5 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.DeputyGraceSeconds, Wardraft_Match_MatchDirector_TypeInfo);
			if (now - iVar6 <= iVar5) goto LAB_027e50e8;
			bVar2 = false;
		}
		iVar6 = Wardraft_Match_MatchNet.get_AuthorityActor();
		pWVar16 = Wardraft_Match_MatchNet.Transport;
		if (pWVar16 != null) {
			lVar13 = *(long *)pWVar16;
			pSVar17 = this.candidateScratch;
			uVar14 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar14 != 0) {
				piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar15 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar8 = (undefined8 *)(lVar13 + (long)(*piVar15 + 7) * 0x10 + 0x138);
						goto LAB_027e5198;
					}
					uVar14 = uVar14 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar14 != 0);
			}
			puVar8 = (undefined8 *)func_0x025e35b8(pWVar16,Wardraft_Match_IMatchTransport_TypeInfo,7);
		LAB_027e5198:
			(*(code *)*puVar8)(pWVar16,pSVar17,puVar8[1]);
			if (this.candidateScratch != null) {
				System_Collections_Generic_List<int>.GetEnumerator(&SStack_90,this.candidateScratch, Method_System_Collections_Generic_List<int>_GetEnumerator__);
				auStack_70._0_8_ = CONCAT44(SStack_90._list._4_4_,(int)SStack_90._list);
				iVar5 = 0;
				auStack_70._8_4_ = SStack_90._index;
				auStack_70._12_4_ = SStack_90._version;
				pIStack_60 = SStack_90._current;
				while (bVar3 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_70,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar3) {
					iVar5 = iVar5 + (uint)((int)pIStack_60 < iVar4 && ((int)pIStack_60 != iVar4 && (0 < (int)pIStack_60 && (int)pIStack_60 != iVar6)));
				}
				System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_70,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				if (bVar2) {
					piVar18 = &this._PhaseEndMs_k__BackingField;
				}
				iVar1 = *piVar18;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar7 = Wardraft_Match_MatchDirector.Ms(Wardraft_Match_MatchDirector.DeputyGraceSeconds + Wardraft_Match_MatchDirector.DeputyStepSeconds * (float)iVar5,Wardraft_Match_MatchDirector_TypeInfo);
				if (now - iVar1 < iVar7) {
					return;
				}
				this.deputyActor = iVar4;
				pWVar9 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				fVar19 = Wardraft_Match_MatchDirector.get_Clock(pWVar9);
				this.deputySeenAt = fVar19;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar7 = Wardraft_Match_MatchDirector._DeputyTakeovers_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._DeputyTakeovers_k__BackingField = iVar7 + 1;
				this.dirty = true;
				this.nextSend = 0.0;
				this.nextHeartbeat = 0.0;
				this.nextSync = 0.0;
				args = func_0x02600adc(object___TypeInfo,6);
				SStack_90._list._0_4_ = iVar6;
				pIVar10 = func_0x02600b74(int_TypeInfo,&SStack_90);
				if (args != null) {
					if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0))
					{
		LAB_027e5574:
						uVar12 = func_0x02600cac();
						FUN_02600b5c(uVar12,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pIVar10;
						func_0x026009b8(args.m_Items,pIVar10);
						fStack_74 = (float)this._MatchId_k__BackingField;
						pIVar10 = func_0x02600b74(int_TypeInfo,&fStack_74);
						if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e5574;
						if (1 < (uint)args.Length) {
							args[1] = pIVar10;
							func_0x026009b8(args.m_Items + 1,pIVar10);
							abStack_94[0] = this._Phase_k__BackingField;
							pIVar10 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_94);
							if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e5574;
							if (2 < (uint)args.Length) {
								args[2] = pIVar10;
								func_0x026009b8(args.m_Items + 2,pIVar10);
								fStack_98 = (float)(now - iVar1) / 1000.0;
								pIVar10 = func_0x02600b74(float_TypeInfo,&fStack_98);
								if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e5574;
								if (3 < (uint)args.Length) {
									args[3] = pIVar10;
									func_0x026009b8(args.m_Items + 3,pIVar10);
									iStack_9c = iVar4;
									pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_9c);
									if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e5574;
									if (4 < (uint)args.Length) {
										args[4] = pIVar10;
										func_0x026009b8(args.m_Items + 4,pIVar10);
										iStack_a0 = iVar5;
										pIVar10 = func_0x02600b74(int_TypeInfo,&iStack_a0);
										if ((pIVar10 != null) && (lVar13 = func_0x02600b70(pIVar10,(((args.obj).klass)._1).element_class), lVar13 == 0)) goto LAB_027e5574;
										if (5 < (uint)args.Length) {
											args[5] = pIVar10;
											func_0x026009b8(args.m_Items + 5,pIVar10);
											pSVar11 = System_String.Format("[Match] v61 DEPUTY: authority actor {0} did not move match {1} on ({2}, {3:F1} s past its end): I (actor {4}, rank {5}) carry the round.",args);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.LogWarning(pSVar11);
											return;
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
		ThrowNullReferenceException();
	}

	private void SafeAuthorityTick()
	{
		bool bVar1;
		Wardraft_Match_MatchDirector_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		float fVar2;

		bVar1 = Wardraft_Match_MatchNet.get_IsAuthority();
		method_01 = extraout_x1;
		if ((bVar1) && (this.deputyActor != 0)) {
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			fVar2 = Wardraft_Match_MatchDirector.get_Clock(method_00);
			method_01 = extraout_x1_00;
			if (Wardraft_Match_MatchDirector.SilentAuthoritySeconds < fVar2 - this.deputySeenAt) {
				this.deputyActor = 0;
			}
		}
		Wardraft_Match_MatchDirector.AuthorityTick(this,method_01);
		this.tickFailSince = -1.0;
		return;
	}

	private bool AuthorityAdoptsDeputy(int sender, byte[] payload)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		undefined8 *puVar6;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Match_MatchDirector_c *pWVar7;
		System_Object_array *args;
		Il2CppObject *pIVar8;
		System_String_o *message;
		undefined8 uVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		long lVar10;
		ulong uVar11;
		int *piVar12;
		Wardraft_Match_IMatchTransport_o *pWVar13;
		float fVar14;
		float fStack_70;
		int iStack_6c;
		byte abStack_68 [4];
		int iStack_64;
		byte abStack_60 [4];
		int iStack_5c;
		int aiStack_58 [2];
		int iStack_48;
		byte abStack_44 [4];

		abStack_44[0] = 0;
		iStack_48 = 0;
		aiStack_58[0] = 0;
		aiStack_58[1] = 0;
		bVar3 = Wardraft_Match_MatchNet.get_Online();
		if (!bVar3) {
			return false;
		}
		if (Wardraft_Match_MatchNet.Transport == null) {
			return false;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = &iStack_48;
		bVar3 = Wardraft_Match_MatchDirector.PeekState(payload,aiStack_58,abStack_44,(int *)method_01,aiStack_58 + 1,in_x5);
		if (!bVar3) {
			return false;
		}
		pWVar13 = Wardraft_Match_MatchNet.Transport;
		if (pWVar13 != null) {
			lVar10 = *(long *)pWVar13;
			uVar11 = (ulong)*(ushort *)(lVar10 + 0x12e);
			if (uVar11 != 0) {
				piVar12 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar12 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar10 + (long)(*piVar12 + 4) * 0x10 + 0x138);
						goto LAB_027ee858;
					}
					uVar11 = uVar11 - 1;
					piVar12 = piVar12 + 4;
				} while (uVar11 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ee858:
			method_00 = puVar6[1];
			__this_00 = (*(code *)*puVar6)(pWVar13,sender);
			if (((ulong)__this_00 & 1) == 0) {
				return false;
			}
			iVar5 = this.deputyActor;
			if (iVar5 == 0) {
				iVar4 = Wardraft_Match_MatchNet.get_NowMs();
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
				}
				bVar3 = Wardraft_Match_MatchDirector.PastEndBy(this,iVar4, Wardraft_Match_MatchDirector.LocalEndGraceSeconds, method_00);
				__this_00 = (ulong)bVar3;
				if (!bVar3) {
					return false;
				}
			}
			else if (iVar5 != sender) {
				return false;
			}
			bVar2 = abStack_44[0];
			iVar4 = aiStack_58[1];
			if ((this._MatchStartMs_k__BackingField != 0) && (iVar1 = aiStack_58[1] - this._MatchStartMs_k__BackingField, iVar1 < 0xfb)) {
				if (iVar1 < -0xfa) {
					return false;
				}
				if (abStack_44[0] <= this._Phase_k__BackingField) {
					return false;
				}
			}
			bVar3 = Wardraft_Match_MatchDirector.DeadState(__this_00,abStack_44[0],iStack_48,method_01);
			if (bVar3) {
				return false;
			}
			if (iVar5 != 0) {
				pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				fVar14 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
				if (fVar14 - this.lastDeputyLog <= 5.0) goto LAB_027eebac;
			}
			pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar7 = func_0x02600b6c();
			}
			fVar14 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
			this.lastDeputyLog = fVar14;
			args = func_0x02600adc(object___TypeInfo,6);
			iStack_5c = sender;
			pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_5c);
			if (args != null) {
				if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) {
		LAB_027eec54:
					uVar9 = func_0x02600cac();
					FUN_02600b5c(uVar9,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar8;
					func_0x026009b8(args.m_Items,pIVar8);
					abStack_60[0] = bVar2;
					pIVar8 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_60);
					if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027eec54;
					if (1 < (uint)args.Length) {
						args[1] = pIVar8;
						func_0x026009b8(args.m_Items + 1,pIVar8);
						iStack_64 = iVar4;
						pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_64);
						if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027eec54;
						if (2 < (uint)args.Length) {
							args[2] = pIVar8;
							func_0x026009b8(args.m_Items + 2,pIVar8);
							abStack_68[0] = this._Phase_k__BackingField;
							pIVar8 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_68);
							if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027eec54;
							if (3 < (uint)args.Length) {
								args[3] = pIVar8;
								func_0x026009b8(args.m_Items + 3,pIVar8);
								iStack_6c = this._MatchStartMs_k__BackingField;
								pIVar8 = func_0x02600b74(int_TypeInfo,&iStack_6c);
								if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027eec54;
								if (4 < (uint)args.Length) {
									args[4] = pIVar8;
									func_0x026009b8(args.m_Items + 4,pIVar8);
									iVar5 = Wardraft_Match_MatchNet.get_NowMs();
									fStack_70 = (float)(iVar5 - this._PhaseEndMs_k__BackingField) / 1000.0;
									pIVar8 = func_0x02600b74(float_TypeInfo,&fStack_70);
									if ((pIVar8 != null) && (lVar10 = func_0x02600b70(pIVar8,(((args.obj).klass)._1).element_class), lVar10 == 0)) goto LAB_027eec54;
									if (5 < (uint)args.Length) {
										args[5] = pIVar8;
										func_0x026009b8(args.m_Items + 5,pIVar8);
										message = System_String.Format("[Match] v61 authority: adopting deputy actor {0}'s state ({1}, start {2}); mine was {3} start {4}, {5:F1} s past its end.",args);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.LogWarning(message);
		LAB_027eebac:
										this.deputyActor = sender;
										pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											pWVar7 = func_0x02600b6c();
										}
										fVar14 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
										this.deputySeenAt = fVar14;
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										iVar5 = Wardraft_Match_MatchDirector. _DeputyAdoptions_k__BackingField;
										if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c();
										}
										Wardraft_Match_MatchDirector. _DeputyAdoptions_k__BackingField = iVar5 + 1;
										this.dirty = true;
										return true;
									}
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	private bool InheritAdopts(int sender, byte[] payload)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		undefined8 *puVar6;
		System_Object_array *args;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		MethodInfo *in_x5;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Match_IMatchTransport_o *pWVar14;
		int iStack_54;
		byte abStack_50 [4];
		float fStack_4c;
		int aiStack_48 [2];
		int iStack_38;
		byte abStack_34 [4];

		pMVar10 = (ulong)(uint)sender;
		abStack_34[0] = 0;
		iStack_38 = 0;
		aiStack_48[0] = 0;
		aiStack_48[1] = 0;
		bVar3 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar10);
		if (((bVar3) && (0.0 <= this.inheritSince)) && (pWVar14 = Wardraft_Match_MatchNet.Transport, pWVar14 != null)) {
			lVar11 = *(long *)pWVar14;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)(*piVar13 + 4) * 0x10 + 0x138);
						goto LAB_027ee448;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ee448:
			uVar12 = (*(code *)*puVar6)(pWVar14,(ulong)(uint)sender,puVar6[1]);
			if ((uVar12 & 1) != 0) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar10 = &iStack_38;
				bVar3 = Wardraft_Match_MatchDirector.PeekState(payload,aiStack_48,abStack_34,(int *)pMVar10,aiStack_48 + 1,in_x5);
				bVar2 = abStack_34[0];
				iVar1 = iStack_38;
				if ((bVar3) && (bVar3 = Wardraft_Match_MatchDirector.DeadState(0x1,abStack_34[0],iStack_38,pMVar10), !bVar3)) {
					iVar5 = aiStack_48[1];
					iVar4 = Wardraft_Match_MatchNet.get_NowMs();
					if ((iVar5 - iVar4 < 0xfb) && (((this._MatchStartMs_k__BackingField == 0 || (iVar4 = iVar5 - this._MatchStartMs_k__BackingField, 0xfa < iVar4)) || ((-0xfb < iVar4 && (this._Phase_k__BackingField < bVar2)))))) {
						args = func_0x02600adc(object___TypeInfo,4);
						fStack_4c = (float)sender;
						pIVar7 = func_0x02600b74(int_TypeInfo,&fStack_4c);
						if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_027ee6d0:
							uVar9 = func_0x02600cac();
							FUN_02600b5c(uVar9,0);
						}
						if ((int)args.Length != 0) {
							args[0] = pIVar7;
							func_0x026009b8(args.m_Items,pIVar7);
							abStack_50[0] = bVar2;
							pIVar7 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_50);
							if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027ee6d0;
							if (1 < (uint)args.Length) {
								args[1] = pIVar7;
								func_0x026009b8(args.m_Items + 1,pIVar7);
								iStack_54 = iVar5;
								pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_54);
								if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027ee6d0;
								if (2 < (uint)args.Length) {
									args[2] = pIVar7;
									func_0x026009b8(args.m_Items + 2,pIVar7);
									pSVar8 = "[Match] D11 adopting actor {0}'s copy of the round ({1}, start {2}, {3:F0} s left).";
									if (iVar1 == 0) {
										fStack_4c = 0.0;
									}
									else {
										iVar5 = Wardraft_Match_MatchNet.get_NowMs();
										fStack_4c = (float)(iVar1 - iVar5) / 1000.0;
									}
									pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_4c);
									if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027ee6d0;
									if (3 < (uint)args.Length) {
										args[3] = pIVar7;
										func_0x026009b8(args.m_Items + 3,pIVar7);
										pSVar8 = System_String.Format(pSVar8,args);
										if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
											func_0x02600b6c(UnityEngine_Debug_TypeInfo);
										}
										UnityEngine_Debug.Log(pSVar8);
										return true;
									}
								}
							}
						}
						ThrowIndexOutOfRangeException();
					}
				}
			}
		}
		return false;
	}

	private bool AcceptDeputyState(int sender, byte[] payload)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		int now;
		int iVar4;
		Wardraft_Match_MatchDirector_c *pWVar5;
		undefined8 *puVar6;
		System_Object_array *args;
		Il2CppObject *pIVar7;
		System_String_o *pSVar8;
		undefined8 uVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x5;
		int iVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Match_IMatchTransport_o *pWVar14;
		System_String_o *pSVar15;
		float fVar16;
		float fStack_70;
		byte abStack_6c [4];
		int iStack_68;
		int iStack_64;
		undefined8 uStack_60;
		int iStack_58;
		MethodInfo aMStack_54 [4];

		aMStack_54[0] = (MethodInfo)0x0;
		iStack_58 = 0;
		uStack_60 = 0;
		if (Wardraft_Match_MatchNet.Transport == null) {
			return false;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = aMStack_54;
		method_01 = &uStack_60;
		bVar3 = Wardraft_Match_MatchDirector.PeekState(payload,(int *)((long)&uStack_60 + 4),(byte *)method_00,(int *)method_01, &iStack_58,in_x5);
		if (!bVar3) {
			return false;
		}
		now = Wardraft_Match_MatchNet.get_NowMs();
		iVar4 = Wardraft_Match_MatchNet.get_LocalActor();
		iVar10 = iStack_58;
		if ((this.deputyActor != 0) && (this.deputyActor == sender)) {
			bVar3 = Wardraft_Match_MatchDirector.RoundTooFast(this,sender,iStack_58,method_01);
			if (bVar3) {
				return false;
			}
			pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar5 = func_0x02600b6c();
			}
			fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
			this.deputySeenAt = fVar16;
			if (this.unconfirmedEndMs == 0) {
				return true;
			}
			iVar10 = iVar10 - this.unconfirmedRoundStart;
		LAB_027ef84c:
			if (iVar10 < 0xfb) {
				if (aMStack_54[0] == (MethodInfo)0x2) {
					return true;
				}
				if (iVar10 < -0xfa) {
					return true;
				}
			}
			this.unconfirmedEndMs = 0;
			return true;
		}
		bVar3 = Wardraft_Match_MatchDirector.InTakeoverWindow(this,now,method_00);
		if (!bVar3) {
			return false;
		}
		pWVar14 = Wardraft_Match_MatchNet.Transport;
		if (pWVar14 != null) {
			lVar11 = *(long *)pWVar14;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar13 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)(*piVar13 + 4) * 0x10 + 0x138);
						goto LAB_027ef8f0;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar14,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ef8f0:
			uVar12 = (*(code *)*puVar6)(pWVar14,sender,puVar6[1]);
			iVar10 = iStack_58;
			if ((uVar12 & 1) == 0) {
				return false;
			}
			if ((this.deputyActor != 0) && (this.deputyActor < sender)) {
				return false;
			}
			if ((this._MatchStartMs_k__BackingField != 0) && (iStack_58 - this._MatchStartMs_k__BackingField < -0xfa)) {
				return false;
			}
			bVar3 = Wardraft_Match_MatchDirector.RoundTooFast(this,sender,iStack_58,method_01);
			if (bVar3) {
				return false;
			}
			if (this.deputyActor == iVar4) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Match_MatchDirector._DeputyStepDowns_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._DeputyStepDowns_k__BackingField = iVar2 + 1;
			}
			args = func_0x02600adc(object___TypeInfo,5);
			iStack_64 = sender;
			pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_64);
			if (args != null) {
				if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) {
		LAB_027efc40:
					uVar9 = func_0x02600cac();
					FUN_02600b5c(uVar9,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar7;
					func_0x026009b8(args.m_Items,pIVar7);
					iStack_68 = Wardraft_Match_MatchNet.get_AuthorityActor();
					pIVar7 = func_0x02600b74(int_TypeInfo,&iStack_68);
					if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027efc40;
					if (1 < (uint)args.Length) {
						args[1] = pIVar7;
						func_0x026009b8(args.m_Items + 1,pIVar7);
						abStack_6c[0] = this._Phase_k__BackingField;
						pIVar7 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_6c);
						if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027efc40;
						if (2 < (uint)args.Length) {
							args[2] = pIVar7;
							func_0x026009b8(args.m_Items + 2,pIVar7);
							fStack_70 = (float)(now - this._PhaseEndMs_k__BackingField) / 1000.0;
							pIVar7 = func_0x02600b74(float_TypeInfo,&fStack_70);
							if ((pIVar7 != null) && (lVar11 = func_0x02600b70(pIVar7,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027efc40;
							if (3 < (uint)args.Length) {
								args[3] = pIVar7;
								func_0x026009b8(args.m_Items + 3,pIVar7);
								pSVar8 = "[Match] v61 deputy: actor {0} carries the round (authority actor {1} stuck; here {2} {3:F1} s past its end){4}.";
								ppSVar1 = &": I step down (lower actor)";
								if (this.deputyActor != iVar4) {
									ppSVar1 = &"";
								}
								pSVar15 = *ppSVar1;
								if ((pSVar15 != null) && (lVar11 = func_0x02600b70(pSVar15,(((args.obj).klass)._1).element_class), lVar11 == 0)) goto LAB_027efc40;
								if (4 < (uint)args.Length) {
									args[4] = pSVar15;
									func_0x026009b8(args.m_Items + 4,pSVar15);
									pSVar8 = System_String.Format(pSVar8,args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(pSVar8);
									this.deputyActor = sender;
									pWVar5 = Wardraft_Match_MatchDirector_TypeInfo;
									if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
										pWVar5 = func_0x02600b6c();
									}
									fVar16 = Wardraft_Match_MatchDirector.get_Clock(pWVar5);
									this.deputySeenAt = fVar16;
									if (this.unconfirmedEndMs == 0) {
										return true;
									}
									iVar10 = iVar10 - this.unconfirmedRoundStart;
									goto LAB_027ef84c;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	private bool MasterStateAllowed(int sender, byte[] payload)
	{
		int iVar1;
		int iVar2;
		byte bVar3;
		bool bVar4;
		int iVar5;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *message;
		undefined8 uVar8;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		int iStack_60;
		int iStack_5c;
		byte abStack_58 [4];
		int iStack_54;
		int aiStack_50 [2];
		int iStack_48;
		byte abStack_44 [4];

		abStack_44[0] = 0;
		iStack_48 = 0;
		aiStack_50[0] = 0;
		aiStack_50[1] = 0;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = &iStack_48;
		bVar4 = Wardraft_Match_MatchDirector.PeekState(payload,aiStack_50,abStack_44,(int *)method_00,aiStack_50 + 1,in_x5);
		if (bVar4) {
			iVar2 = aiStack_50[1];
			bVar4 = Wardraft_Match_MatchDirector.RoundTooFast(this,sender,aiStack_50[1],method_00);
			bVar3 = abStack_44[0];
			if (bVar4) {
				return false;
			}
			iVar1 = 1000;
			if (this._MatchStartMs_k__BackingField != 0) {
				iVar1 = iVar2 - this._MatchStartMs_k__BackingField;
			}
			bVar4 = Wardraft_Match_MatchDirector.DeadState(0x0,abStack_44[0],iStack_48,method_00);
			if ((!bVar4) && ((0xfa < iVar1 || ((-0xfb < iVar1 && (this._Phase_k__BackingField <= bVar3)))))) {
				if ((this.unconfirmedEndMs != 0) && ((iVar1 = iVar2 - this.unconfirmedRoundStart, 0xfa < iVar1 || ((bVar3 != 2 && (-0xfb < iVar1)))))) {
					this.unconfirmedEndMs = 0;
				}
				iVar1 = this.deputyActor;
				if (iVar1 != 0) {
					iVar5 = Wardraft_Match_MatchNet.get_LocalActor();
					if (iVar1 == iVar5) {
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Match_MatchDirector. _DeputyStepDowns_k__BackingField;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Match_MatchDirector._DeputyStepDowns_k__BackingField = iVar1 + 1;
					}
					args = func_0x02600adc(object___TypeInfo,4);
					iStack_54 = sender;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_54);
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_027effec:
						uVar8 = func_0x02600cac();
						FUN_02600b5c(uVar8,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pIVar6;
						func_0x026009b8(args.m_Items,pIVar6);
						abStack_58[0] = bVar3;
						pIVar6 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_58);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027effec;
						if (1 < (uint)args.Length) {
							args[1] = pIVar6;
							func_0x026009b8(args.m_Items + 1,pIVar6);
							iStack_5c = iVar2;
							pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_5c);
							if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027effec;
							if (2 < (uint)args.Length) {
								args[2] = pIVar6;
								func_0x026009b8(args.m_Items + 2,pIVar6);
								iStack_60 = this.deputyActor;
								pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_60);
								if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027effec;
								if (3 < (uint)args.Length) {
									args[3] = pIVar6;
									func_0x026009b8(args.m_Items + 3,pIVar6);
									message = System_String.Format("[Match] v61 the master (actor {0}) moves the round again ({1}, start {2}): deputy actor {3} steps down.",args);
									if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c(UnityEngine_Debug_TypeInfo);
									}
									UnityEngine_Debug.LogWarning(message);
									this.deputyActor = 0;
									return true;
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		return true;
	}

	private bool RoundTooFast(int sender, int start)
	{
		long lVar1;
		bool bVar2;
		Il2CppObject *pIVar3;
		Wardraft_Match_MatchDirector_c *pWVar4;
		Il2CppObject *arg1;
		System_String_o *detail;
		MethodInfo *in_x4;
		void *pvVar5;
		int iVar6;
		long lVar7;
		long lVar8;
		uint uVar9;
		uint uVar10;
		float *pfVar11;
		float fVar12;
		int iStack_50;
		float fStack_4c;
		Il2CppObject *pIStack_48;

		pIStack_48 = 0x0;
		if (this._MatchStartMs_k__BackingField == 0) {
			return false;
		}
		if (start - this._MatchStartMs_k__BackingField < 0xfb) {
			return false;
		}
		if (this.newRoundTimes != null) {
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.newRoundTimes,sender,&pIStack_48,  Method_System_Collections_Generic_Dictionary<int,_float[]>_TryGetValue__);
			if (!bVar2) {
				pIVar3 = func_0x02600adc(float___TypeInfo,3);
				System_Runtime_CompilerServices_RuntimeHelpers.InitializeArray(pIVar3, _Field_<PrivateImplementationDetails>_DD6DFD036D588321FCD10D32CBA47D659057F3F8DA5C7AD402B7A50049F7EB84);
				pIStack_48 = pIVar3;
				if (this.newRoundTimes == null) goto LAB_027f1364;
				System_Collections_Generic_Dictionary<int,_object>.set_Item(this.newRoundTimes, sender,pIVar3,  Method_System_Collections_Generic_Dictionary<int,_float[]>_set_Item__);
			}
			if (pIStack_48 != null) {
				pvVar5 = pIStack_48[1].monitor;
				if ((long)pvVar5 << 0x20 < 0x100000001) {
					uVar10 = 0;
				}
				else {
					lVar7 = 9;
					uVar9 = 0;
					do {
						if ((((ulong)pvVar5 & 0xffffffff) <= lVar7 - 8U) || ((uint)pvVar5 <= uVar9)) goto LAB_027f1360;
						lVar1 = lVar7 * 4;
						iVar6 = (int)lVar7;
						lVar8 = lVar7 + -7;
						lVar7 = lVar7 + 1;
						uVar10 = iVar6 - 8;
						if (*(float *)((long)&pIStack_48[2].klass + (long)(int)uVar9 * 4) <= *(float *)((long)&pIStack_48.klass + lVar1)) {
							uVar10 = uVar9;
						}
						uVar9 = uVar10;
					} while (lVar8 < (int)(uint)pvVar5);
				}
				pWVar4 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar4 = func_0x02600b6c();
				}
				fVar12 = Wardraft_Match_MatchDirector.get_Clock(pWVar4);
				pIVar3 = pIStack_48;
				if (pIStack_48 != null) {
					if (*(uint *)&pIStack_48[1].monitor <= uVar10) {
		LAB_027f1360:
						ThrowIndexOutOfRangeException();
					}
					pfVar11 = (float *)((long)&pIStack_48[2].klass + (long)(int)uVar10 * 4);
					uVar9 = (Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished;
					if (Wardraft_Match_MatchDirector.TooFastWindowSeconds <= fVar12 - *pfVar11) {
						pWVar4 = Wardraft_Match_MatchDirector_TypeInfo;
						if (uVar9 == 0) {
							pWVar4 = func_0x02600b6c();
						}
						fVar12 = Wardraft_Match_MatchDirector.get_Clock(pWVar4);
						if (*(uint *)&pIVar3[1].monitor <= uVar10) goto LAB_027f1360;
						bVar2 = false;
						*pfVar11 = fVar12;
					}
					else {
						if (uVar9 == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar6 = Wardraft_Match_MatchDirector. _TooFastIgnored_k__BackingField;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar4 = Wardraft_Match_MatchDirector_TypeInfo;
						Wardraft_Match_MatchDirector._TooFastIgnored_k__BackingField = iVar6 + 1;
						fVar12 = Wardraft_Match_MatchDirector.get_Clock(pWVar4);
						if (2.0 < fVar12 - this.lastSpoofLog) {
							pWVar4 = Wardraft_Match_MatchDirector_TypeInfo;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								pWVar4 = func_0x02600b6c();
							}
							fVar12 = Wardraft_Match_MatchDirector.get_Clock(pWVar4);
							this.lastSpoofLog = fVar12;
						}
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						fStack_4c = Wardraft_Match_MatchDirector.TooFastWindowSeconds;
						pIVar3 = func_0x02600b74(float_TypeInfo,&fStack_4c);
						iStack_50 = start;
						arg1 = func_0x02600b74(int_TypeInfo,&iStack_50);
						iVar6 = 0;
						detail = System_String.Format("4 new rounds within {0:F0} s (start {1})",pIVar3,arg1);
						Wardraft_Match_MatchDirector.FlagOnce(this,sender,detail,iVar6,in_x4);
						bVar2 = true;
					}
					return bVar2;
				}
			}
		}
		LAB_027f1364:
		ThrowNullReferenceException();
	}

	private void NoteRoundSpoof(int sender, byte[] payload)
	{
		System_String_o **ppSVar1;
		int iVar2;
		MethodInfo MVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Wardraft_Match_MatchDirector_c *pWVar7;
		System_Object_array *args;
		long lVar8;
		Il2CppObject *pIVar9;
		System_String_o *pSVar10;
		undefined8 uVar11;
		MethodInfo *pMVar12;
		int severity;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		int iVar13;
		System_String_o *pSVar14;
		float fVar15;
		float fStack_78;
		int iStack_74;
		MethodInfo aMStack_70 [4];
		int iStack_6c;
		int aiStack_68 [3];
		int iStack_5c;
		MethodInfo aMStack_58 [4];
		int iStack_54;

		iStack_54 = 0;
		aMStack_58[0] = (MethodInfo)0x0;
		stack0xffffffffffffffa0 = 0;
		aiStack_68[1] = 0;
		bVar4 = Wardraft_Match_MatchNet.get_Online();
		if ((!bVar4) || (iVar6 = Wardraft_Match_MatchNet.get_LocalActor(), iVar6 == sender)) {
			return;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar12 = aMStack_58;
		method_00 = &iStack_5c;
		bVar4 = Wardraft_Match_MatchDirector.PeekState(payload,&iStack_54,(byte *)pMVar12,aiStack_68 + 1,(int *)method_00,in_x5);
		if (!bVar4) {
			return;
		}
		if (this.deputyActor == sender) {
			return;
		}
		if (this.previousAuthority == sender) {
			return;
		}
		iVar6 = Wardraft_Match_MatchNet.get_NowMs();
		bVar4 = Wardraft_Match_MatchDirector.InTakeoverWindow(this,iVar6,pMVar12);
		MVar3 = aMStack_58[0];
		if (bVar4) {
			return;
		}
		iVar13 = this._MatchStartMs_k__BackingField;
		if (iVar13 == 0) {
			return;
		}
		iVar2 = iStack_5c;
		bVar4 = false;
		if (((aMStack_58[0] != (MethodInfo)0x2) && (this._Phase_k__BackingField == 2)) && ((iStack_5c - iVar13) + 0xfaU < 0x1f5)) {
			bVar4 = 2000 < this._PhaseEndMs_k__BackingField - iVar6;
		}
		if ((iStack_5c - iVar13 < 0xfb) && (!bVar4)) {
			return;
		}
		if (this.spoofRound != iVar13) {
			this.spoofRound = iVar13;
			if (this.spoofsOf == null) goto LAB_027ef6bc;
			System_Collections_Generic_Dictionary<int,_int>.Clear(this.spoofsOf, Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
			if (this.flaggedOf == null) goto LAB_027ef6bc;
			System_Collections_Generic_HashSet<int>.Clear(this.flaggedOf, Method_System_Collections_Generic_HashSet<int>_Clear__);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar13 = Wardraft_Match_MatchDirector._RoundSpoofsIgnored_k__BackingField;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchDirector._RoundSpoofsIgnored_k__BackingField = iVar13 + 1;
		if (this.spoofsOf != null) {
			bVar5 = System_Collections_Generic_Dictionary<int,_int>.TryGetValue(this.spoofsOf,sender,aiStack_68 + 2,  Method_System_Collections_Generic_Dictionary<int,_int>_TryGetValue__);
			iVar13 = 1;
			if (bVar5) {
				iVar13 = aiStack_68[2] + 1;
			}
			if (this.spoofsOf != null) {
				pMVar12 = Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__;
				System_Collections_Generic_Dictionary<int,_int>.set_Item(this.spoofsOf,sender,iVar13,  Method_System_Collections_Generic_Dictionary<int,_int>_set_Item__);
				severity = (int)pMVar12;
				pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				fVar15 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
				if (2.0 < fVar15 - this.lastSpoofLog) {
					pWVar7 = Wardraft_Match_MatchDirector_TypeInfo;
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						pWVar7 = func_0x02600b6c();
					}
					fVar15 = Wardraft_Match_MatchDirector.get_Clock(pWVar7);
					this.lastSpoofLog = fVar15;
				}
				if (iVar13 < 2) {
					return;
				}
				args = func_0x02600adc(object___TypeInfo,6);
				pSVar10 = "{0} State as a non-authority x{1} (match {2} {3} start {4}, {5:F0} s left)";
				ppSVar1 = &"new-round";
				if (bVar4) {
					ppSVar1 = &"early round-over";
				}
				if (args != null) {
					pSVar14 = *ppSVar1;
					if ((pSVar14 != null) && (lVar8 = func_0x02600b70(pSVar14,(((args.obj).klass)._1).element_class), lVar8 == 0)) {
		LAB_027ef6c4:
						uVar11 = func_0x02600cac();
						FUN_02600b5c(uVar11,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pSVar14;
						func_0x026009b8(args.m_Items,pSVar14);
						aiStack_68[0] = iVar13;
						pIVar9 = func_0x02600b74(int_TypeInfo,aiStack_68);
						if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_027ef6c4;
						if (1 < (uint)args.Length) {
							args[1] = pIVar9;
							func_0x026009b8(args.m_Items + 1,pIVar9);
							iStack_6c = iStack_54;
							pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_6c);
							if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_027ef6c4;
							if (2 < (uint)args.Length) {
								args[2] = pIVar9;
								func_0x026009b8(args.m_Items + 2,pIVar9);
								aMStack_70[0] = MVar3;
								pIVar9 =  func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,aMStack_70);
								if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_027ef6c4;
								if (3 < (uint)args.Length) {
									args[3] = pIVar9;
									func_0x026009b8(args.m_Items + 3,pIVar9);
									iStack_74 = iVar2;
									pIVar9 = func_0x02600b74(int_TypeInfo,&iStack_74);
									if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_027ef6c4;
									if (4 < (uint)args.Length) {
										args[4] = pIVar9;
										func_0x026009b8(args.m_Items + 4,pIVar9);
										fStack_78 = (float)(this._PhaseEndMs_k__BackingField - iVar6) / 1000.0;
										pIVar9 = func_0x02600b74(float_TypeInfo,&fStack_78);
										if ((pIVar9 != null) && (lVar8 = func_0x02600b70(pIVar9,(((args.obj).klass)._1).element_class), lVar8 == 0)) goto LAB_027ef6c4;
										if (5 < (uint)args.Length) {
											args[5] = pIVar9;
											func_0x026009b8(args.m_Items + 5,pIVar9);
											pSVar10 = System_String.Format(pSVar10,args);
											Wardraft_Match_MatchDirector.FlagOnce(this,sender,pSVar10,severity,method_00);
											return;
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
		LAB_027ef6bc:
		ThrowNullReferenceException();
	}

	private void FlagOnce(int sender, string detail, int severity)
	{
		int iVar1;
		bool bVar2;
		Wardraft_Match_RosterEntry_o *pWVar3;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o *pSVar6;
		undefined8 uVar7;
		System_String_o *pSVar8;
		int iStack_58;
		int iStack_54;
		int iStack_48;
		int iStack_44;

		if (this.spoofRound != this._MatchStartMs_k__BackingField) {
			this.spoofRound = this._MatchStartMs_k__BackingField;
			if (this.spoofsOf == null) goto LAB_027f1840;
			System_Collections_Generic_Dictionary<int,_int>.Clear(this.spoofsOf, Method_System_Collections_Generic_Dictionary<int,_int>_Clear__);
			if (this.flaggedOf == null) goto LAB_027f1840;
			System_Collections_Generic_HashSet<int>.Clear(this.flaggedOf, Method_System_Collections_Generic_HashSet<int>_Clear__);
		}
		if (this.flaggedOf != null) {
			bVar2 = System_Collections_Generic_HashSet<int>.Add(this.flaggedOf,sender, Method_System_Collections_Generic_HashSet<int>_Add__);
			if (!bVar2) {
				return;
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_Match_MatchDirector._RoundSpoofFlags_k__BackingField;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector._RoundSpoofFlags_k__BackingField = iVar1 + 1;
			if (this.Roster != null) {
				pWVar3 = Wardraft_Match_MatchRoster.ByActor(this.Roster,sender);
				args = func_0x02600adc(object___TypeInfo,8);
				iStack_44 = sender;
				pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_44);
				if (args != null) {
					if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_027f1844:
						uVar7 = func_0x02600cac();
						FUN_02600b5c(uVar7,0);
					}
					if ((int)args.Length != 0) {
						args[0] = pIVar4;
						func_0x026009b8(args.m_Items,pIVar4);
						pSVar6 = "actor {0} uid {1} name '{2}': {3} (seen by actor {4}, authority actor {5}, match {6} start {7})";
						if (pWVar3 == null) {
							iStack_44 = 0;
						}
						else {
							iStack_44 = pWVar3.uid;
						}
						pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_44);
						if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
						if (1 < (uint)args.Length) {
							args[1] = pIVar4;
							func_0x026009b8(args.m_Items + 1,pIVar4);
							if (pWVar3 == null) {
								pSVar8 = Wardraft_Match_MatchNet.NameOf(sender);
							}
							else {
								pSVar8 = pWVar3.name;
							}
							if ((pSVar8 != null) && (lVar5 = func_0x02600b70(pSVar8,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
							if (2 < (uint)args.Length) {
								args[2] = pSVar8;
								func_0x026009b8(args.m_Items + 2,pSVar8);
								if ((detail != null) && (lVar5 = func_0x02600b70(detail,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
								if (3 < (uint)args.Length) {
									args[3] = detail;
									func_0x026009b8(args.m_Items + 3,detail);
									iStack_44 = Wardraft_Match_MatchNet.get_LocalActor();
									pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_44);
									if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
									if (4 < (uint)args.Length) {
										args[4] = pIVar4;
										func_0x026009b8(args.m_Items + 4,pIVar4);
										iStack_48 = Wardraft_Match_MatchNet.get_AuthorityActor();
										pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_48);
										if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
										if (5 < (uint)args.Length) {
											args[5] = pIVar4;
											func_0x026009b8(args.m_Items + 5,pIVar4);
											iStack_54 = this._MatchId_k__BackingField;
											pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_54);
											if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
											if (6 < (uint)args.Length) {
												args[6] = pIVar4;
												func_0x026009b8(args.m_Items + 6,pIVar4);
												iStack_58 = this._MatchStartMs_k__BackingField;
												pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_58);
												if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) goto LAB_027f1844;
												if (7 < (uint)args.Length) {
													args[7] = pIVar4;
													func_0x026009b8(args.m_Items + 7,pIVar4);
													pSVar6 = System_String.Format(pSVar6,args);
													pSVar6 = System_String.Concat("OFFENDER ",pSVar6);
													if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
														func_0x02600b6c();
													}
													Wardraft_Hub_WardraftHubLink.Flag("round_spoof",pSVar6,1);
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
			}
		}
		LAB_027f1840:
		ThrowNullReferenceException();
	}

	private void SendToMatchAuthority(MatchMessage code, byte[] payload)
	{
		byte bVar1;
		bool bVar2;
		byte bVar3;
		bool bVar4;
		ushort uVar5;
		int iVar6;
		uint sender;
		uint uVar7;
		uint uVar8;
		int iVar9;
		int iVar10;
		Wardraft_Match_RosterEntry_o *pWVar11;
		Wardraft_Match_MatchDirector_c *pWVar12;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_00;
		System_String_o *pSVar13;
		Wardraft_Match_DropRecord_o *value;
		longlong lVar14;
		System_String_o *pSVar15;
		System_Object_array *pSVar16;
		Il2CppObject *pIVar17;
		Il2CppObject *arg1;
		undefined8 uVar18;
		MethodInfo *pMVar19;
		undefined8 *puVar20;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1;
		Wardraft_Match_DropRecord_o *pWVar21;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar22;
		longlong lVar23;
		System_Byte_array *method_05;
		MethodInfo *in_x4;
		System_Action_int__o *pSVar24;
		System_Action_DropRecord__o *pSVar25;
		System_Action_o *pSVar26;
		System_Action_MatchPhase__MatchPhase__o *pSVar27;
		Wardraft_Match_MatchNet_StaticFields *pWVar28;
		long lVar29;
		code *pcVar30;
		ulong uVar31;
		int *piVar32;
		System_Action_int__MatchMessage__byte____o *pSVar33;
		Wardraft_Match_IMatchTransport_o *pWVar34;
		System_Collections_Generic_List_Vector3__o *__this_01;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		System_Collections_Generic_List_Enumerator_T__o SStack_100;
		int iStack_e4;
		byte abStack_e0 [4];
		int iStack_dc;
		int iStack_d8;
		byte abStack_d4 [4];
		Wardraft_Match_DropRecord_o *pWStack_d0;
		Wardraft_Match_DropRecord_o *pWStack_c8;
		undefined1 auStack_c0 [16];
		Il2CppObject *pIStack_b0;
		Wardraft_Match_DropRecord_o *pWStack_a0;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_98;
		Wardraft_Network_Items_NetReader_o WStack_80;
		uint uStack_68;
		uint uStack_64;

		pMVar22 = (ulong)code;
		iVar10 = this.deputyActor;
		if (((iVar10 == 0) || (bVar2 = Wardraft_Match_MatchNet.get_Online(), !bVar2)) || (bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar2)) {
		LAB_027ebe90:
			pMVar19 = pMVar22;
			bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(pMVar19);
			if (bVar2) {
				pSVar33 = Wardraft_Match_MatchNet.Receiver;
				if (pSVar33 == null) {
					return;
				}
				iVar10 = Wardraft_Match_MatchNet.get_LocalActor(0x1);
				(**(code **)(pSVar33 + 0x18)) (*(undefined8 *)(pSVar33 + 0x40),iVar10,pMVar22,payload, *(undefined8 *)(pSVar33 + 0x28));
				return;
			}
			pWVar34 = Wardraft_Match_MatchNet.Transport;
			lVar29 = *(long *)pWVar34;
			uVar31 = (ulong)*(ushort *)(lVar29 + 0x12e);
			if (uVar31 != 0) {
				piVar32 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar32 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar20 = (undefined8 *)(lVar29 + (long)(*piVar32 + 2) * 0x10 + 0x138);
						goto LAB_027fd9bc;
					}
					uVar31 = uVar31 - 1;
					piVar32 = piVar32 + 4;
				} while (uVar31 != 0);
			}
			puVar20 = (undefined8 *)func_0x025e35b8(pWVar34,Wardraft_Match_IMatchTransport_TypeInfo,2);
		LAB_027fd9bc:
			iVar10 = (*(code *)*puVar20)(pWVar34,puVar20[1]);
		Wardraft_Match_MatchNet__Send:
			pMVar19 = pMVar22;
			bVar2 = Wardraft_Match_MatchNet.get_Online(pMVar19);
			if (!bVar2) {
				return;
			}
			pWVar28 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
			iVar6 = pWVar28._Sent_k__BackingField;
			if (cRam0000000005e099bf == '\0') {
				func_0x02600a0c(&Wardraft_Match_MatchNet_TypeInfo);
				cRam0000000005e099bf = '\x01';
				pWVar28 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
			}
			pWVar34 = pWVar28.Transport;
			pWVar28._Sent_k__BackingField = iVar6 + 1;
			lVar29 = *(long *)pWVar34;
			uVar31 = (ulong)*(ushort *)(lVar29 + 0x12e);
			if (uVar31 != 0) {
				piVar32 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
				do {
					if (*(Wardraft_Match_IMatchTransport_c **)(piVar32 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
						puVar20 = (undefined8 *)(lVar29 + (long)(*piVar32 + 6) * 0x10 + 0x138);
						goto LAB_027fd890;
					}
					uVar31 = uVar31 - 1;
					piVar32 = piVar32 + 4;
				} while (uVar31 != 0);
			}
			puVar20 = (undefined8 *)func_0x025e35b8(pWVar34,Wardraft_Match_IMatchTransport_TypeInfo,6);
		LAB_027fd890:
			(*(code *)*puVar20)(pWVar34,pMVar22,payload,iVar10,puVar20[1]);
			return;
		}
		iVar6 = Wardraft_Match_MatchNet.get_LocalActor();
		if (iVar10 != iVar6) {
			pWVar34 = Wardraft_Match_MatchNet.Transport;
			if (pWVar34 != null) {
				lVar29 = *(long *)pWVar34;
				uVar31 = (ulong)*(ushort *)(lVar29 + 0x12e);
				if (uVar31 != 0) {
					piVar32 = (int *)(*(long *)(lVar29 + 0xb0) + 8);
					do {
						if (*(Wardraft_Match_IMatchTransport_c **)(piVar32 + -2) == Wardraft_Match_IMatchTransport_TypeInfo) {
							puVar20 = (undefined8 *)(lVar29 + (long)(*piVar32 + 4) * 0x10 + 0x138);
							goto LAB_027ebf54;
						}
						uVar31 = uVar31 - 1;
						piVar32 = piVar32 + 4;
					} while (uVar31 != 0);
				}
				puVar20 = (undefined8 *)func_0x025e35b8(pWVar34,Wardraft_Match_IMatchTransport_TypeInfo,4);
		LAB_027ebf54:
				uVar31 = (*(code *)*puVar20)(pWVar34,iVar10,puVar20[1]);
				if ((uVar31 & 1) != 0) goto Wardraft_Match_MatchNet__Send;
			}
			goto LAB_027ebe90;
		}
		sender = Wardraft_Match_MatchNet.get_LocalActor();
		method_05 = payload;
		pMVar22 = 0x0;
		WStack_80.data = 0x0;
		WStack_80.position = 0;
		WStack_80.failed = false;
		WStack_80._13_3_ = 0;
		SStack_98._dictionary = 0x0;
		SStack_98._index = 0;
		SStack_98._version = 0;
		SStack_98._currentValue = 0x0;
		uStack_64 = 0;
		pWStack_a0 = 0x0;
		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_4_ = 0;
		auStack_c0._12_4_ = 0;
		pIStack_b0 = 0x0;
		pWStack_d0 = 0x0;
		pWStack_c8 = 0x0;
		Wardraft_Network_Items_NetReader.ctor(&WStack_80,payload);
		if (0xd4 < code) {
			if (code == 0xd5) {
				bVar2 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
				bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
				uStack_64 = (uint)bVar3;
				if (WStack_80.failed != false) {
					return;
				}
				bVar4 = Wardraft_Match_MatchNet.get_Online();
				if ((bVar4) && (iVar10 = this.admissionAnsweredActor, iVar6 = Wardraft_Match_MatchNet.get_LocalActor(), iVar10 == iVar6)) {
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.Log("[Match] a repeated admission answer ignored (the first one counts).");
					return;
				}
				iVar10 = Wardraft_Match_MatchNet.get_LocalActor();
				this.admissionAnsweredActor = iVar10;
				this.helloAcked = true;
				pSVar13 = "[Match] Rejoin answer from the authority: ";
				pSVar15 = "REFUSED (round closed)";
				if (bVar2) {
					pSVar15 = System_Int32.ToString((int)&uStack_64);
					pSVar15 = System_String.Concat("back in with ",pSVar15," HP");
				}
				pSVar13 = System_String.Concat(pSVar13,pSVar15,".");
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar13);
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.LastPubOffer = false;
				if (bVar2) {
					if ((int)uStack_64 < 2) {
						uStack_64 = 1;
					}
					this._PendingRejoinHp_k__BackingField = uStack_64;
					return;
				}
				pSVar26 = this.RejoinRefused;
				this._PendingRejoinHp_k__BackingField = 0;
				if (pSVar26 == null) {
					return;
				}
				(*(code *)pSVar26.invoke_impl)(pSVar26.method_code,pSVar26.method);
				return;
			}
			if (code != 0xd7) {
				if (code != 0xd8) {
					return;
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar24 = Wardraft_Match_MatchDirector.MergedInSeen;
				if (pSVar24 == null) {
					return;
				}
				(*(code *)pSVar24.invoke_impl) (pSVar24.method_code,(ulong)sender,pSVar24.method);
				return;
			}
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			pSVar13 = Wardraft_Network_Items_NetReader.ShortString(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar2 = System_String.IsNullOrEmpty(pSVar13);
			if (bVar2) {
				return;
			}
			Wardraft_Match_MatchDirector.OnMoveOrder(this,sender,iVar10,pSVar13,in_x4);
			return;
		}
		switch(code) {
		case 0xb4:
			bVar2 = Wardraft_Match_MatchNet.get_Online();
			if (bVar2) {
				iVar10 = Wardraft_Match_MatchNet.get_AuthorityActor();
				Wardraft_Match_MatchDirector.NoteAuthority(this,iVar10,pMVar22);
			}
			bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
			if ((bVar2) && (uVar8 = Wardraft_Match_MatchNet.get_LocalActor(), uVar8 != sender)) {
				bVar2 = Wardraft_Match_MatchDirector.InheritAdopts(this,sender,payload,method_05);
				if ((!bVar2) && (bVar2 = Wardraft_Match_MatchDirector.AuthorityAdoptsDeputy(this,sender,payload,method_05), !bVar2)) {
					this.dirty = true;
					Wardraft_Match_MatchDirector.OnForeignStateAsAuthority(this,sender,payload,method_05);
		code_r0x027ee0b0:
					Wardraft_Match_MatchDirector.NoteRoundSpoof(this,sender,payload,method_05);
					return;
				}
			}
			else {
				uVar8 = Wardraft_Match_MatchNet.get_AuthorityActor();
				bVar2 = Wardraft_Match_MatchNet.get_Online();
				if (((uVar8 == sender) || (((int)uVar8 < 1 || (!bVar2)))) || (uVar7 = Wardraft_Match_MatchNet.get_LocalActor(), uVar7 == sender)) {
					bVar2 = Wardraft_Match_MatchNet.get_Online();
					if (((uVar8 == sender) && (bVar2)) && (bVar2 = Wardraft_Match_MatchDirector.MasterStateAllowed(this,sender,payload,method_05), !bVar2)) {
						return;
					}
				}
				else {
					bVar2 = Wardraft_Match_MatchDirector.AcceptDeputyState(this,sender,payload,method_05);
					if (!bVar2) {
						if (this.previousAuthority == sender) {
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar10 = Wardraft_Match_MatchDirector. _ForeignStatesIgnored_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
							Wardraft_Match_MatchDirector. _ForeignStatesIgnored_k__BackingField = iVar10 + 1;
							fVar35 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
							if (5.0 < fVar35 - this.lastForeignLog) {
								pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									pWVar12 = func_0x02600b6c();
								}
								fVar35 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
								this.lastForeignLog = fVar35;
								SStack_100._list._0_4_ = sender;
								pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
								uStack_68 = uVar8;
								arg1 = func_0x02600b74(int_TypeInfo,&uStack_68);
								method_05 = 0x0;
								pSVar13 = System_String.Format("[Match] State from the previous authority actor {0} ignored: the authority is actor {1}.",pIVar17,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(pSVar13);
							}
						}
						goto code_r0x027ee0b0;
					}
				}
			}
			pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar12 = func_0x02600b6c();
			}
			fVar35 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
			this.lastAuthorityStateAt = fVar35;
			this.stallSince = -1.0;
			uVar8 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			bVar3 = Wardraft_Network_Items_NetReader.Byte(&WStack_80);
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			iVar6 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			uVar5 = Wardraft_Network_Items_NetReader.UShort(&WStack_80);
			iVar9 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar2 = Wardraft_Match_MatchDirector.IsStaleState(this,bVar3,iVar6,iVar10,in_x4);
			if (bVar2) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar10 = Wardraft_Match_MatchDirector. _StaleStatesIgnored_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
				Wardraft_Match_MatchDirector._StaleStatesIgnored_k__BackingField = iVar10 + 1;
				fVar35 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
				if (fVar35 - this.lastStaleLog <= 2.0) {
					return;
				}
				pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar12 = func_0x02600b6c();
				}
				fVar35 = Wardraft_Match_MatchDirector.get_Clock(pWVar12);
				this.lastStaleLog = fVar35;
				pSVar16 = func_0x02600adc(object___TypeInfo,7);
				SStack_100._list._0_4_ = sender;
				pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
				if (pSVar16 != null) {
					if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) {
		code_r0x027ee108:
						uVar18 = func_0x02600cac();
						FUN_02600b5c(uVar18,0);
					}
					if ((int)pSVar16.Length != 0) {
						pSVar16[0] = pIVar17;
						func_0x026009b8(pSVar16.m_Items,pIVar17);
						uStack_68 = uVar8;
						pIVar17 = func_0x02600b74(int_TypeInfo,&uStack_68);
						if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
						if (1 < (uint)pSVar16.Length) {
							pSVar16[1] = pIVar17;
							func_0x026009b8(pSVar16.m_Items + 1,pIVar17);
							abStack_d4[0] = bVar3;
							pIVar17 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_d4);
							if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
							if (2 < (uint)pSVar16.Length) {
								pSVar16[2] = pIVar17;
								func_0x026009b8(pSVar16.m_Items + 2,pIVar17);
								iStack_d8 = iVar6;
								pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_d8);
								if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
								if (3 < (uint)pSVar16.Length) {
									pSVar16[3] = pIVar17;
									func_0x026009b8(pSVar16.m_Items + 3,pIVar17);
									iStack_dc = this._MatchId_k__BackingField;
									pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_dc);
									if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
									if (4 < (uint)pSVar16.Length) {
										pSVar16[4] = pIVar17;
										func_0x026009b8(pSVar16.m_Items + 4,pIVar17);
										abStack_e0[0] = this._Phase_k__BackingField;
										pIVar17 =  func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_e0);
										if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
										if (5 < (uint)pSVar16.Length) {
											pSVar16[5] = pIVar17;
											func_0x026009b8(pSVar16.m_Items + 5,pIVar17);
											iStack_e4 = this._MatchStartMs_k__BackingField;
											pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_e4);
											if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
											if (6 < (uint)pSVar16.Length) {
												pSVar16[6] = pIVar17;
												func_0x026009b8(pSVar16.m_Items + 6,pIVar17);
												pSVar13 = System_String.Format("[Match] B1 stale state from actor {0} ignored: match {1} {2} start {3} (have match {4} {5} start {6}).",pSVar16);
												if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
													func_0x02600b6c(UnityEngine_Debug_TypeInfo);
												}
												UnityEngine_Debug.LogWarning(pSVar13);
												return;
											}
										}
									}
								}
							}
						}
					}
		code_r0x027ee104:
					ThrowIndexOutOfRangeException();
				}
				goto code_r0x027ee100;
			}
			bVar2 = false;
			if ((iVar6 != 0) && (this._MatchStartMs_k__BackingField != 0)) {
				bVar2 = (iVar6 - this._MatchStartMs_k__BackingField) + 0xfaU < 0x1f5;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			pMVar22 = 0x0;
			bVar2 = Wardraft_Match_MatchRoster.Read(this.Roster,&WStack_80,bVar2);
			if (!bVar2) {
				return;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			bVar2 = 0 < this.Roster._LastReadKept_k__BackingField;
			pMVar19 = (ulong)bVar2;
			Wardraft_Match_MatchDirector.NoteScoresBehind(this,sender,bVar2,pMVar22);
			uVar7 = this._MatchId_k__BackingField;
			this._MatchStartMs_k__BackingField = iVar6;
			this._MatchId_k__BackingField = uVar8;
			this._WavesDone_k__BackingField = (uint)uVar5;
			this.nextDropId = iVar9;
			pMVar22 = extraout_x1_00;
			if ((bVar3 == 2) && (uVar8 != uVar7)) {
				if (this.drops == null) goto code_r0x027ee100;
				System_Collections_Generic_Dictionary<int,_object>.Clear(this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_Clear__);
				Wardraft_Match_MatchDirector.ClearMove(this,"a new round",pMVar19);
				SStack_100._list._0_4_ = this._MatchId_k__BackingField;
				pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
				pSVar13 = System_String.Format("[Match] Match {0} started (from the authority).",pIVar17);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar13);
				pSVar26 = this.MatchReset;
				pMVar22 = extraout_x1_01;
				if (pSVar26 != null) {
					(*(code *)pSVar26.invoke_impl)(pSVar26.method_code,pSVar26.method);
					pMVar22 = extraout_x1_02;
				}
			}
			bVar1 = this._Phase_k__BackingField;
			this._Phase_k__BackingField = bVar3;
			this._PhaseEndMs_k__BackingField = iVar10;
			bVar2 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar22);
			lVar29 = 0xd8;
			if (!bVar2) {
				lVar29 = 200;
			}
			*(undefined1 *)((long)&this.klass + lVar29) = 1;
			bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
			pMVar22 = extraout_x1_03;
			if ((!bVar2) && (uVar7 = Wardraft_Match_MatchNet.get_AuthorityActor(), pMVar22 = extraout_x1_04, uVar7 == sender)) {
				this.stateFrom = sender;
			}
			if (bVar1 != bVar3) {
				pSVar16 = func_0x02600adc(object___TypeInfo,5);
				iStack_dc = CONCAT31(iStack_dc._1_3_,bVar1);
				pIVar17 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_dc);
				if (pSVar16 == null) goto code_r0x027ee100;
				if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
				if ((int)pSVar16.Length == 0) goto code_r0x027ee104;
				pSVar16[0] = pIVar17;
				func_0x026009b8(pSVar16.m_Items,pIVar17);
				iStack_e4 = CONCAT31(iStack_e4._1_3_,bVar3);
				pIVar17 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,&iStack_e4);
				if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar16.Length < 2) goto code_r0x027ee104;
				pSVar16[1] = pIVar17;
				func_0x026009b8(pSVar16.m_Items + 1,pIVar17);
				SStack_100._list._0_4_ = sender;
				pIVar17 = func_0x02600b74(int_TypeInfo,&SStack_100);
				if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar16.Length < 3) goto code_r0x027ee104;
				pSVar16[2] = pIVar17;
				func_0x026009b8(pSVar16.m_Items + 2,pIVar17);
				uStack_68 = uVar8;
				pIVar17 = func_0x02600b74(int_TypeInfo,&uStack_68);
				if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar16.Length < 4) goto code_r0x027ee104;
				pSVar16[3] = pIVar17;
				func_0x026009b8(pSVar16.m_Items + 3,pIVar17);
				iStack_d8 = iVar6;
				pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_d8);
				if ((pIVar17 != null) && (lVar29 = func_0x02600b70(pIVar17,(((pSVar16.obj).klass)._1).element_class), lVar29 == 0)) goto code_r0x027ee108;
				if ((uint)pSVar16.Length < 5) goto code_r0x027ee104;
				pSVar16[4] = pIVar17;
				func_0x026009b8(pSVar16.m_Items + 4,pIVar17);
				pSVar13 = System_String.Format("[Match] state {0} -> {1} from actor {2} (match {3}, start {4})",pSVar16);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar13);
				pSVar27 = this.PhaseChanged;
				pMVar22 = extraout_x1_05;
				if (pSVar27 != null) {
					(*(code *)pSVar27.invoke_impl)(pSVar27.method_code,bVar1,bVar3,pSVar27.method);
					pMVar22 = extraout_x1_06;
				}
			}
			pWVar11 = Wardraft_Match_MatchDirector.get_LocalEntry(this,pMVar22);
			if ((pWVar11 != null) && (iVar10 = pWVar11.actor, iVar6 = Wardraft_Match_MatchNet.get_LocalActor(), iVar10 == iVar6)) {
				this.helloAcked = true;
			}
			pSVar26 = this.StateChanged;
			goto joined_r0x027ed0f0;
		case 0xb5:
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			pSVar13 = Wardraft_Network_Items_NetReader.ShortString(&WStack_80);
			if (WStack_80.failed == false) {
				if (0.0 <= this.inheritSince) {
					if (this.inheritAnswered == null) goto code_r0x027ee100;
					System_Collections_Generic_HashSet<int>.Add(this.inheritAnswered,sender, Method_System_Collections_Generic_HashSet<int>_Add__);
				}
				Wardraft_Match_MatchDirector.OnHello(this,sender,iVar10,pSVar13,in_x4);
			}
			break;
		case 0xb6:
			bVar2 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			bVar4 = Wardraft_Match_MatchNet.get_IsAuthority();
			if ((!bVar4) && (bVar4 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_01), !bVar4))
			{
				return;
			}
			if (this.Roster == null) goto code_r0x027ee100;
			pWVar11 = Wardraft_Match_MatchRoster.ByActor(this.Roster,sender);
			if (pWVar11 == null) {
				return;
			}
			if (4 < this._Phase_k__BackingField) {
				return;
			}
			if ((1 << (ulong)(this._Phase_k__BackingField & 0x1f) & 0x13U) == 0) {
				return;
			}
			if (bVar2) {
				pWVar12 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar12 = func_0x02600b6c();
				}
				bVar4 = Wardraft_Match_MatchDirector.get_PubDraftZone(pWVar12);
				if (((!bVar4) || (this._Phase_k__BackingField != 0)) || (bVar4 = Wardraft_Match_MatchDirector.get_ReadyAllowed(this,method_02), bVar4)) goto code_r0x027ed0d0;
				pWVar11.ready = false;
			}
			else {
		code_r0x027ed0d0:
				pWVar11.ready = bVar2;
			}
			if (this.Roster == null) {
		code_r0x027ee100:
				ThrowNullReferenceException();
			}
			Wardraft_Match_MatchRoster.Changed(this.Roster);
			pSVar26 = this.StateChanged;
			this.dirty = true;
		joined_r0x027ed0f0:
			if (pSVar26 != null) {
				(*(code *)pSVar26.invoke_impl)(pSVar26.method_code,pSVar26.method);
			}
			break;
		case 0xb7:
			bVar2 = Wardraft_Match_MatchNet.get_Online();
			if (((((bVar2) && (bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(), !bVar2)) && (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_03), !bVar2)) && ((this.stateKnown != false && (uVar8 = Wardraft_Match_MatchNet.get_AuthorityActor(), uVar8 == sender)))) && (this.stateFrom != sender)) {
				Wardraft_Match_MatchDirector.SendState(this,sender,pMVar22);
			}
			Wardraft_Match_MatchDirector.SendHello(this,sender,pMVar22);
			bVar2 = Wardraft_Match_MatchNet.get_IsAuthority();
			pMVar19 = method_04;
			if (((bVar2) || (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_04), pMVar19 = extraout_x1, bVar2)) && (bVar2 = Wardraft_Match_MatchDirector.get_Inheriting(this,pMVar19), !bVar2))
			{
				Wardraft_Match_MatchDirector.SendState(this,sender,pMVar22);
				if ((this.drops == null) || (__this_00 = System_Collections_Generic_Dictionary<int,_object>.get_Values( this.drops,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_get_Values__), __this_00 == null)) goto code_r0x027ee100;
				System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_98,__this_00,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_DropRecord>_GetEnumerator__);
				while (bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropRecord>_MoveNext__), bVar2) {
					pMVar22 = (ulong)sender;
					Wardraft_Match_MatchDirector.SendDrop(this,SStack_98._currentValue,sender, method_05);
				}
				System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_98,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_DropRecord>_Dispose__);
				if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_WeaponSpawns.SendSnapshot(sender);
				Wardraft_Match_MatchDirector.SendMove(this,sender,pMVar22);
			}
			break;
		case 0xb8:
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if ((WStack_80.failed == false) && ((bVar2 = Wardraft_Match_MatchNet.get_IsAuthority(), bVar2 || (bVar2 = Wardraft_Match_MatchDirector.get_IsDeputy(this,method_00), bVar2)))) {
				Wardraft_Match_MatchDirector.GrantSpawn(this,sender,iVar10,method_05);
			}
			break;
		case 0xb9:
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			UVar36 = Wardraft_Network_Items_NetReader.Vector3(&WStack_80);
			fVar35 = Wardraft_Network_Items_NetReader.Float(&WStack_80);
			if ((WStack_80.failed == false) && (this.spawnRequestId == iVar10)) {
				if (this._HasGrant_k__BackingField != false) {
					this._GrantRefreshes_k__BackingField = this._GrantRefreshes_k__BackingField + 1;
				}
				(this._GrantPosition_k__BackingField).x = UVar36.x;
				(this._GrantPosition_k__BackingField).y = UVar36.y;
				(this._GrantPosition_k__BackingField).z = UVar36.z;
				this._HasGrant_k__BackingField = true;
				this._GrantYaw_k__BackingField = fVar35;
			}
			break;
		case 0xba:
			value = Wardraft_Match_DropRecord.Read(&WStack_80);
			if (value == null) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops, value.id,(Il2CppObject **)&pWStack_a0,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (bVar2) {
				if (value.holeMs == null) goto code_r0x027ee100;
				System_Collections_Generic_List<int>.GetEnumerator(&SStack_100,value.holeMs, Method_System_Collections_Generic_List<int>_GetEnumerator__);
				auStack_c0._0_8_ = CONCAT44(SStack_100._list._4_4_,(uint)SStack_100._list);
				auStack_c0._8_4_ = SStack_100._index;
				auStack_c0._12_4_ = SStack_100._version;
				pIStack_b0 = SStack_100._current;
				while (bVar2 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), pIVar17 = pIStack_b0, bVar2) {
					iVar10 = (int)pIStack_b0;
					bVar2 = System_Collections_Generic_List<int>.Contains(pWStack_a0.holeMs,(int)pIStack_b0,  Method_System_Collections_Generic_List<int>_Contains__);
					pWVar21 = pWStack_a0;
					if (!bVar2) {
						__this_01 = value.holeAt;
						iVar6 = FUN_035f3f80(value.holeMs,(ulong)pIVar17 & 0xffffffff, Method_System_Collections_Generic_List<int>_IndexOf__);
						UVar36 = System_Collections_Generic_List<Vector3>.get_Item(__this_01,iVar6,  Method_System_Collections_Generic_List<Vector3>_get_Item__);
						Wardraft_Match_DropRecord.AddHole(pWVar21,iVar10,UVar36);
					}
				}
				System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_c0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
				if (pWStack_a0 == null) goto code_r0x027ee100;
				pWStack_a0.itemsSpawned = (bool)(value.itemsSpawned | pWStack_a0.itemsSpawned);
				pWVar21 = pWStack_a0;
				if (pWStack_a0.emptiedMs == 0) {
					pWStack_a0.emptiedMs = value.emptiedMs;
				}
				goto code_r0x027ed664;
			}
			if (this.drops == null) goto code_r0x027ee100;
			System_Collections_Generic_Dictionary<int,_object>.set_Item(this.drops,value.id, value,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_set_Item__);
			pSVar25 = this.DropAdded;
			if (pSVar25 == null) {
				return;
			}
			pcVar30 = (code *)pSVar25.invoke_impl;
			lVar14 = pSVar25.method_code;
			lVar23 = pSVar25.method;
			goto code_r0x027ed678;
		case 0xbb:
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			iVar6 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			UVar36 = Wardraft_Network_Items_NetReader.Direction(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar2 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops,iVar10, (Il2CppObject **)&pWStack_c8,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (!bVar2) {
				return;
			}
			if (pWStack_c8 == null) goto code_r0x027ee100;
			Wardraft_Match_DropRecord.AddHole(pWStack_c8,iVar6,UVar36);
			pSVar25 = this.DropChanged;
			value = pWStack_c8;
			goto joined_r0x027ed334;
		case 0xbc:
			iVar10 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			bVar2 = Wardraft_Network_Items_NetReader.Bool(&WStack_80);
			iVar6 = Wardraft_Network_Items_NetReader.Int(&WStack_80);
			if (WStack_80.failed != false) {
				return;
			}
			if (this.drops == null) goto code_r0x027ee100;
			bVar4 = System_Collections_Generic_Dictionary<int,_object>.TryGetValue(this.drops,iVar10, (Il2CppObject **)&pWStack_d0,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_TryGetValue__);
			if (!bVar4) {
				return;
			}
			if (pWStack_d0 == null) goto code_r0x027ee100;
			pWStack_d0.itemsSpawned = (bool)(pWStack_d0.itemsSpawned | bVar2);
			pWVar21 = pWStack_d0;
			if (pWStack_d0.emptiedMs == 0) {
				pWStack_d0.emptiedMs = iVar6;
			}
		code_r0x027ed664:
			pSVar25 = this.DropChanged;
			value = pWVar21;
		joined_r0x027ed334:
			if (pSVar25 != null) {
				pcVar30 = (code *)pSVar25.invoke_impl;
				lVar14 = pSVar25.method_code;
				lVar23 = pSVar25.method;
		code_r0x027ed678:
				(*pcVar30)(lVar14,value,lVar23);
			}
			break;
		case 0xbd:
			if ((Wardraft_Match_WeaponSpawns_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_WeaponSpawns.OnStateMessage(payload);
		}
		return;
	}

	private void LateUpdate()
	{
		int iVar1;
		Wardraft_Match_MatchDirector_c *pWVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((((this.trackPhase == 2) && ((this._Phase_k__BackingField | 2) != 2)) && (this.trackStart != 0)) && (this._MatchStartMs_k__BackingField == this.trackStart)) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
				method = extraout_x1_00;
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			}
			iVar1 = Wardraft_Match_MatchDirector._RoundEndsSeen_k__BackingField;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Match_MatchDirector._RoundEndsSeen_k__BackingField = iVar1 + 1;
			iVar3 = Wardraft_Match_MatchNet.get_NowMs();
			iVar1 = this.trackEnd;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar2 = Wardraft_Match_MatchDirector_TypeInfo;
			Wardraft_Match_MatchDirector._LastRoundEndLateMs_k__BackingField = iVar3 - iVar1;
			if ((this.lastEndedStart != 0) && (this.lastEndedStart == this.trackStart)) {
				if ((pWVar2._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar1 = Wardraft_Match_MatchDirector._DoubleRoundEnds_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._DoubleRoundEnds_k__BackingField = iVar1 + 1;
			}
			this.lastEndedStart = this.trackStart;
		}
		this.trackPhase = this._Phase_k__BackingField;
		this.trackStart = this._MatchStartMs_k__BackingField;
		if (this._Phase_k__BackingField == 2) {
			this.trackEnd = this._PhaseEndMs_k__BackingField;
		}
		return;
	}

	public void TestSetPhase(MatchPhase p, float seconds)
	{
		byte bVar1;
		int iVar2;
		int iVar3;
		uint uVar4;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *method_00;
		System_Action_MatchPhase__MatchPhase__o *pSVar7;
		System_Action_o *pSVar8;
		byte abStack_54 [12];
		byte abStack_48 [4];
		float fStack_44;

		if ((p == 2) && (this._Phase_k__BackingField != 2)) {
			iVar3 = Wardraft_Match_MatchNet.get_NowMs();
			Wardraft_Match_MatchDirector.StartMatch(this,iVar3,method);
		}
		uVar4 = Wardraft_Match_MatchNet.get_NowMs();
		method_00 = (ulong)uVar4;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		iVar3 = Wardraft_Match_MatchDirector.Ms(seconds,method_00);
		iVar3 = iVar3 + uVar4;
		fStack_44 = 0.0;
		bVar1 = this._Phase_k__BackingField;
		if (bVar1 == p) {
			if (this._PhaseEndMs_k__BackingField == iVar3) {
				return;
			}
			this._Phase_k__BackingField = p;
			this._PhaseEndMs_k__BackingField = iVar3;
			this.dirty = true;
		}
		else {
			this._Phase_k__BackingField = p;
			this._PhaseEndMs_k__BackingField = iVar3;
			this.dirty = true;
			abStack_48[0] = bVar1;
			arg0 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_48);
			abStack_54[0] = p;
			arg1 = func_0x02600b74(Wardraft_Match_MatchPhase_TypeInfo,abStack_54);
			pSVar6 = "[Match] {0} -> {1} ({2})";
			pSVar5 = "no timer";
			if (iVar3 != 0) {
				iVar2 = Wardraft_Match_MatchNet.get_NowMs();
				fStack_44 = (float)(iVar3 - iVar2) / 1000.0;
				pSVar5 = System_Single.ToString(fStack_44,&fStack_44, "F0");
				pSVar5 = System_String.Concat(pSVar5," s");
			}
			pSVar6 = System_String.Format(pSVar6,arg0,arg1,pSVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar6);
			pSVar7 = this.PhaseChanged;
			if (pSVar7 != null) {
				(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,bVar1,p,pSVar7.method);
			}
		}
		pSVar8 = this.StateChanged;
		if (pSVar8 != null) {
			(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
		}
		return;
	}

	public void TestSetElapsed(float seconds)
	{
		uint uVar1;
		int iVar2;
		MethodInfo *method_00;
		System_Action_o *pSVar3;

		uVar1 = Wardraft_Match_MatchNet.get_NowMs();
		method_00 = (ulong)uVar1;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		iVar2 = Wardraft_Match_MatchDirector.Ms(seconds,method_00);
		pSVar3 = this.StateChanged;
		this._MatchStartMs_k__BackingField = uVar1 - iVar2;
		this.dirty = true;
		if (pSVar3 != null) {
			(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
			return;
		}
		return;
	}

	public void TestAddDrop(DropRecord d)
	{
		System_Action_DropRecord__o *pSVar1;

		if ((d != null) && (this.drops != null)) {
			System_Collections_Generic_Dictionary<int,_object>.set_Item(this.drops,d.id, d,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>_set_Item__);
			pSVar1 = this.DropAdded;
			if (pSVar1 != null) {
				(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,d,pSVar1.method);
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public static string[] LoadedNames()
	{
		System_String_o *pSVar1;
		System_String_array *pSVar2;
		undefined2 auStack_24 [2];

		if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = Wardraft_Loading_DeviceSetup.Text("PBMBCxcB6Pji+NTExsnQqqi9q6+CkYyLbXp1c2JJRVFJNCo8Ii8FHxcF7eLi+vLPxdDc2rSxuLKAhJ+Tkmptd39TVFxVUjAnMzcEVRIZFeH5/aqx1cLI2aeopKS/h4mB12lnYH1hSEJQVC8jIzAyFhYYFE3l/eT/18TA0sy5rraqiIaKjg==");
		if (pSVar1 != null) {
			auStack_24[0] = 0x7c;
			pSVar2 = FUN_049b33e4(pSVar1,auStack_24,1,0x7fffffff,0);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	public static string FindName(Stream s, string[] names)
	{
		System_Array_o SVar1;
		ushort uVar2;
		int iVar3;
		uint uVar4;
		System_Array_o *src;
		uint uVar5;
		int iVar6;
		System_Array_o *pSVar7;
		long lVar8;
		int iVar9;
		System_String_o *pSVar10;
		uint uVar11;
		uint uVar12;

		if (names != null) {
			uVar11 = (uint)names.Length;
			if ((int)uVar11 < 1) {
				iVar9 = 0;
			}
			else {
				uVar4 = 0;
				iVar3 = 1;
				do {
					if (names[(int)uVar4] == null) goto LAB_027f2010;
					iVar9 = names[(int)uVar4]._stringLength;
					uVar4 = uVar4 + 1;
					if (iVar9 <= iVar3) {
						iVar9 = iVar3;
					}
					iVar3 = iVar9;
				} while (uVar11 != uVar4);
				iVar9 = iVar9 + -1;
			}
			src = func_0x02600adc(byte___TypeInfo,0x8000);
			if ((src != null) && (s != null)) {
				iVar3 = (*(s.klass.vtable)._35_unknown.methodPtr) (s,src,0,*(undefined4 *)(src + 0x18),(s.klass.vtable)._35_unknown.method);
				if (0 < iVar3) {
					uVar4 = 0;
					do {
						iVar3 = iVar3 + uVar4;
						if ((int)uVar4 < iVar3) {
							lVar8 = (long)iVar3 - (long)(int)uVar4;
							pSVar7 = src + (long)(int)uVar4 + 0x20;
							do {
								if (*(uint *)(src + 0x18) <= uVar4) goto LAB_027f200c;
								if ((byte)*pSVar7 - 0x41 < 0x1a) {
									*pSVar7 = (System_Array_o)((char)*pSVar7 + 0x20);
								}
								pSVar7 = pSVar7 + 1;
								lVar8 = lVar8 + -1;
								uVar4 = uVar4 + 1;
							} while (lVar8 != 0);
						}
						if (0 < (int)uVar11) {
							uVar4 = 0;
							do {
								if ((uint)names.Length <= uVar4) goto LAB_027f200c;
								pSVar10 = names[(int)uVar4];
								if (pSVar10 == null) goto LAB_027f2010;
								uVar5 = uVar11;
								if (pSVar10._stringLength <= iVar3) {
									uVar12 = 0;
									do {
										if (*(uint *)(src + 0x18) <= uVar12) goto LAB_027f200c;
										SVar1 = src[(long)(int)uVar12 + 0x20];
										uVar2 = System_String.get_Chars(pSVar10,0);
										if ((byte)SVar1 == uVar2) {
											iVar6 = pSVar10._stringLength;
											lVar8 = 1;
											if (1 < iVar6) {
												do {
													uVar5 = uVar12 + (int)lVar8;
													if (*(uint *)(src + 0x18) <= uVar5) goto LAB_027f200c;
													SVar1 = src[(long)(int)uVar5 + 0x20];
													uVar2 = System_String.get_Chars(pSVar10,(int)lVar8);
													if ((byte)SVar1 != uVar2) {
														iVar6 = pSVar10._stringLength;
														break;
													}
													iVar6 = pSVar10._stringLength;
													lVar8 = lVar8 + 1;
												} while (lVar8 < iVar6);
											}
											uVar5 = uVar4;
											if ((int)lVar8 == iVar6) break;
										}
										uVar12 = uVar12 + 1;
										uVar5 = uVar11;
									} while ((int)(pSVar10._stringLength + uVar12) <= iVar3);
								}
								uVar11 = uVar5;
								uVar4 = uVar4 + 1;
							} while ((int)uVar4 < (int)uVar11);
						}
						if ((System_Math_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						uVar4 = System_Math.Min(iVar9,iVar3);
						System_Buffer.BlockCopy(src,iVar3 - uVar4,src,0,uVar4);
						iVar3 = (*(s.klass.vtable)._35_unknown.methodPtr) (s,src,uVar4,*(int *)(src + 0x18) - uVar4, (s.klass.vtable)._35_unknown.method);
					} while (0 < iVar3);
				}
				uVar4 = (uint)names.Length;
				if ((int)uVar11 < (int)uVar4) {
					if (uVar4 <= uVar11) {
		LAB_027f200c:
						ThrowIndexOutOfRangeException();
					}
					pSVar10 = names[(int)uVar11];
				}
				else {
					pSVar10 = 0x0;
				}
				return pSVar10;
			}
		}
		LAB_027f2010:
		ThrowNullReferenceException();
	}

	internal static string ReadLoaded()
	{
		int iVar1;
		ushort uVar2;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		System_IO_Stream_o *s;
		Wardraft_Match_MatchDirector_c *method_00;
		System_String_array *names;
		VirtualInvokeData *pVVar5;
		System_String_o *pSVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		MethodInfo *method_01;
		bool bVar9;
		System_IO_Stream_c *pSVar10;
		ulong uVar11;
		int *piVar12;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar9 = Wardraft_Match_MatchDirector.loadedKnown;
		func_0x02600a90();
		if (bVar9 == false) {
			if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Loading_DeviceSetup.Text("dREaABVS9+7+/4/Kz8XP");
			s = func_0x02600c80(System_IO_FileStream_TypeInfo);
			method_01 = 0x3;
			System_IO_FileStream.ctor(s,pSVar4,3,1,3,1);
			method_00 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			names = Wardraft_Match_MatchDirector.LoadedNames(method_00);
			pSVar4 = Wardraft_Match_MatchDirector.FindName(s,names,method_01);
			if (s != null) {
				pSVar10 = s.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar11 = (ulong)uVar2;
				if (uVar11 != 0) {
					piVar12 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar12 + -2)).interfaceType == System_IDisposable_TypeInfo) {
							pVVar5 = &(pSVar10.vtable)._0_Equals + *piVar12;
							goto LAB_027f21b8;
						}
						uVar11 = uVar11 - 1;
						piVar12 = piVar12 + 4;
					} while (uVar11 != 0);
				}
				pVVar5 = (VirtualInvokeData *)func_0x025e35b8(s,System_IDisposable_TypeInfo,0);
		LAB_027f21b8:
				(*pVVar5.methodPtr)(s,pVVar5.method);
			}
			if (pSVar4 != null) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				func_0x02600a90();
				Wardraft_Match_MatchDirector.loadedKnown = true;
				if ((Wardraft_Loading_DeviceSetup_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar6 = Wardraft_Loading_DeviceSetup.Text("Mw8CChUJ4e+y9M/Djp0=");
				pSVar3 = ")";
				pSVar8 = pSVar4;
				pSVar7 = ")";
				if (((((pSVar6 != null) && (pSVar6._stringLength != 0)) && (pSVar8 = pSVar6, pSVar4 != null)) && ((pSVar4._stringLength != 0 && (pSVar7 = pSVar4, ")" != null)))) && (")"._stringLength != 0)) {
					pSVar7 =  func_0x026167fc(pSVar4._stringLength + pSVar6._stringLength + ")"._stringLength);
					FUN_049b0c54(pSVar7,0,pSVar6);
					FUN_049b0c54(pSVar7,pSVar6._stringLength,pSVar4);
					FUN_049b0c54(pSVar7,pSVar4._stringLength + pSVar6._stringLength,pSVar3);
					return pSVar7;
				}
				if ((pSVar8 == null) || (pSVar8._stringLength == 0)) {
					bVar9 = true;
				}
				else {
					bVar9 = false;
				}
				if ((pSVar7 == null) || (pSVar7._stringLength == 0)) {
					pSVar7 = pSVar8;
					if (bVar9) {
						pSVar7 = string.Empty;
					}
				}
				else if (!bVar9) {
					iVar1 = pSVar8._stringLength;
					pSVar4 = func_0x026167fc(pSVar7._stringLength + iVar1);
					FUN_049b0c54(pSVar4,0,pSVar8);
					FUN_049b0c54(pSVar4,iVar1,pSVar7);
					pSVar7 = pSVar4;
				}
				return pSVar7;
			}
		}
		return 0x0;
	}

	private void TickMemory()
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
		Wardraft_Match_MatchDirector___c_o *object;
		float fVar16;
		float fVar17;

		ppSVar7 = (System_Func_string__o **)&this.memoryJob;
		if (this.memoryJob == null) {
			fVar16 = UnityEngine_Time.get_realtimeSinceStartup();
			fVar17 = this.nextMemory;
			if (fVar17 < 0.0) {
				pSVar8 = this.memoryRandom;
				if (pSVar8 == null) goto LAB_027e2534;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				fVar17 = fVar16 + 25.0 + (float)dVar4 * 60.0;
				this.nextMemory = fVar17;
			}
			if (fVar17 <= fVar16) {
				pSVar8 = this.memoryRandom;
				if (pSVar8 == null) goto LAB_027e2534;
				dVar4 = (double)(*(pSVar8.klass.vtable)._8_NextDouble.methodPtr) (pSVar8,(pSVar8.klass.vtable)._8_NextDouble.method);
				this.nextMemory = fVar16 + 50.0 + (float)dVar4 * 130.0;
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Backend_BackendBoot_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar14 = Wardraft_Backend_BackendBoot._Account_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
				}
				bVar5 = Wardraft_Match_MatchDirector.loadedKnown;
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
									goto LAB_027e2464;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pWVar14,Wardraft_Backend_IAccountService_TypeInfo,1);
		LAB_027e2464:
						uVar12 = (*pVVar9.methodPtr)(pWVar14,pVVar9.method);
						if ((uVar12 & 1) != 0) {
							if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pSVar15 = Wardraft_Match_MatchDirector_<>c.__9__419_0;
							if (pSVar15 == null) {
								if ((Wardraft_Match_MatchDirector_<>c_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								object = Wardraft_Match_MatchDirector_<>c.__9;
								pSVar15 = func_0x02600c80(System_Func<string>_TypeInfo);
								System_Func<object>.ctor(pSVar15,object, (longlong)Method_Wardraft_Match_MatchDirector_<>c_<TickMemory>b__419_0__, 0x0);
								ppSVar7 = &Wardraft_Match_MatchDirector_<>c.__9__419_0;
								*ppSVar7 = pSVar15;
							}
							else {
								if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar10 = System_Threading_Tasks_Task.Run<object>(pSVar15,  Method_System_Threading_Tasks_Task_Run<string>__);
								if (this == null) goto LAB_027e2534;
								*ppSVar7 = pSVar10;
							}
							goto code_r0x026009b8;
						}
					}
				}
			}
		}
		else {
			bVar5 = System_Threading_Tasks_Task.get_IsCompleted(this.memoryJob);
			if (bVar5) {
				if (*ppSVar7 == null) {
		LAB_027e2534:
					ThrowNullReferenceException();
				}
				iVar6 = System_Threading_Tasks_Task.get_Status(*ppSVar7);
				if (iVar6 == 5) {
					if (*ppSVar7 == null) goto LAB_027e2534;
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

	[CompilerGenerated]
	public static int get_ScoreCorrectionsSent()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._ScoreCorrectionsSent_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ScoreCorrectionsSent(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._ScoreCorrectionsSent_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ScoreValuesRaised()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._ScoreValuesRaised_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ScoreValuesRaised(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._ScoreValuesRaised_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_ScoreSpoofFlags()
	{
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Match_MatchDirector._ScoreSpoofFlags_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ScoreSpoofFlags(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
		}
		Wardraft_Match_MatchDirector._ScoreSpoofFlags_k__BackingField = value;
		return;
	}

	private bool SameRoundStart(int start)
	{
		if ((start != 0) && (this._MatchStartMs_k__BackingField != 0)) {
			return (start - this._MatchStartMs_k__BackingField) + 0xfaU < 0x1f5;
		}
		return false;
	}

	private void NoteScoresBehind(int sender, bool behind)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_MatchDirector_c *pWVar3;
		System_Byte_array *payload;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o *message;
		undefined8 uVar6;
		float fVar7;
		float fVar8;
		undefined4 uStack_44;
		int iStack_40;
		int iStack_3c;
		int iStack_38;
		int iStack_34;

		if (behind) {
			fVar8 = this.scoresBehindSince;
			pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			fVar7 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
			if (0.0 <= fVar8) {
				if (Wardraft_Match_MatchDirector.BehindBeforeCorrection <= fVar7 - this.scoresBehindSince) {
					if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if (((((Wardraft_Match_MatchRoster.MergeScores != false) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), 0 < sender)) && ((!bVar1 && (iVar2 = Wardraft_Match_MatchNet.get_LocalActor(), iVar2 != sender)))) && (iVar2 = Wardraft_Match_MatchNet.get_AuthorityActor(), iVar2 == sender)) {
						if (this.correctionAuthority == sender) {
							if (5 < this.correctionsToAuthority) {
								return;
							}
						}
						else {
							this.correctionAuthority = sender;
							this.correctionsToAuthority = 0;
						}
						pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							pWVar3 = func_0x02600b6c();
						}
						fVar8 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
						if (this.nextCorrectionAt <= fVar8) {
							pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								pWVar3 = func_0x02600b6c();
							}
							fVar8 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
							this.nextCorrectionAt = fVar8 + 3.0;
							this.correctionsToAuthority = this.correctionsToAuthority + 1;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar2 = Wardraft_Match_MatchDirector. _ScoreCorrectionsSent_k__BackingField;
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Match_MatchDirector. _ScoreCorrectionsSent_k__BackingField = iVar2 + 1;
							if (this.w != null) {
								Wardraft_Network_Items_NetWriter.Clear(this.w);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchId_k__BackingField);
									if (this.w != null) {
										Wardraft_Network_Items_NetWriter.Byte(this.w,this._Phase_k__BackingField);
										if (this.w != null) {
											Wardraft_Network_Items_NetWriter.Int(this.w,this._PhaseEndMs_k__BackingField);
											if (this.w != null) {
												Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchStartMs_k__BackingField);
												if (this.w != null) {
													Wardraft_Network_Items_NetWriter.UShort(this.w,(short)this._WavesDone_k__BackingField);
													if (this.w != null) {
														Wardraft_Network_Items_NetWriter.Int(this.w,this.nextDropId);
														if (this.Roster != null) {
															Wardraft_Match_MatchRoster.Write(this.Roster,this.w);
															if (this.w != null) {
																payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
																Wardraft_Match_MatchNet.Send(0xb4,payload,sender);
																args = func_0x02600adc(object___TypeInfo,5);
																iStack_34 = sender;
																pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_34);
																if (args != null) {
																	if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) {
		LAB_027f29ac:
																		uVar6 = func_0x02600cac();
																		FUN_02600b5c(uVar6,0);
																	}
																	if ((int)args.Length != 0) {
																		args[0] = pIVar4;
																		func_0x026009b8(args.m_Items,pIVar4);
																		iStack_38 = this._MatchId_k__BackingField;
																		pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_38);
																		if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																		if (1 < (uint)args.Length) {
																			args[1] = pIVar4;
																			func_0x026009b8(args.m_Items + 1,pIVar4);
																			iStack_3c = this._MatchStartMs_k__BackingField;
																			pIVar4 =  func_0x02600b74(int_TypeInfo,&iStack_3c);
																			if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																			if (2 < (uint)args.Length) {
																				args[2] = pIVar4;
																				func_0x026009b8(args.m_Items + 2,pIVar4);
																				iStack_40 = this.correctionsToAuthority;
																				pIVar4 =  func_0x02600b74(int_TypeInfo,&iStack_40);
																				if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																				if (3 < (uint)args.Length) {
																					args[3] = pIVar4;
																					func_0x026009b8(args.m_Items + 3,pIVar4);
																					uStack_44 = 6;
																					pIVar4 =  func_0x02600b74(int_TypeInfo,&uStack_44);
																					if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1) .element_class), lVar5 == 0)) goto LAB_027f29ac;
																					if (4 < (uint)args.Length) {
																						args[4] = pIVar4;
																						func_0x026009b8(args.m_Items + 4,pIVar4);
																						message = System_String.Format("[Match] (v61) authority actor {0} is behind our scores in round {1} (start {2}): correction {3}/{4} sent.",args);
																						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0)
																						{
																							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																						}
																						UnityEngine_Debug.Log(message);
																						return;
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
												}
											}
										}
									}
								}
							}
							ThrowNullReferenceException();
						}
					}
					return;
				}
			}
			else {
				this.scoresBehindSince = fVar7;
			}
		}
		else {
			this.scoresBehindSince = -1.0;
		}
		return;
	}

	private void SendScoreCorrection(int authority)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Match_MatchDirector_c *pWVar3;
		System_Byte_array *payload;
		System_Object_array *args;
		Il2CppObject *pIVar4;
		long lVar5;
		System_String_o *message;
		undefined8 uVar6;
		float fVar7;
		undefined4 uStack_44;
		int iStack_40;
		int iStack_3c;
		int iStack_38;
		int iStack_34;

		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (((((Wardraft_Match_MatchRoster.MergeScores != false) && (bVar1 = Wardraft_Match_MatchNet.get_Online(), bVar1)) && (bVar1 = Wardraft_Match_MatchNet.get_IsAuthority(), 0 < authority)) && ((!bVar1 && (iVar2 = Wardraft_Match_MatchNet.get_LocalActor(), iVar2 != authority)))) && (iVar2 = Wardraft_Match_MatchNet.get_AuthorityActor(), iVar2 == authority)) {
			if (this.correctionAuthority == authority) {
				if (5 < this.correctionsToAuthority) {
					return;
				}
			}
			else {
				this.correctionAuthority = authority;
				this.correctionsToAuthority = 0;
			}
			pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				pWVar3 = func_0x02600b6c();
			}
			fVar7 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
			if (this.nextCorrectionAt <= fVar7) {
				pWVar3 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				fVar7 = Wardraft_Match_MatchDirector.get_Clock(pWVar3);
				this.nextCorrectionAt = fVar7 + 3.0;
				this.correctionsToAuthority = this.correctionsToAuthority + 1;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Match_MatchDirector. _ScoreCorrectionsSent_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._ScoreCorrectionsSent_k__BackingField = iVar2 + 1;
				if (this.w != null) {
					Wardraft_Network_Items_NetWriter.Clear(this.w);
					if (this.w != null) {
						Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchId_k__BackingField);
						if (this.w != null) {
							Wardraft_Network_Items_NetWriter.Byte(this.w,this._Phase_k__BackingField);
							if (this.w != null) {
								Wardraft_Network_Items_NetWriter.Int(this.w,this._PhaseEndMs_k__BackingField);
								if (this.w != null) {
									Wardraft_Network_Items_NetWriter.Int(this.w,this._MatchStartMs_k__BackingField);
									if (this.w != null) {
										Wardraft_Network_Items_NetWriter.UShort(this.w,(short)this._WavesDone_k__BackingField);
										if (this.w != null) {
											Wardraft_Network_Items_NetWriter.Int(this.w,this.nextDropId);
											if (this.Roster != null) {
												Wardraft_Match_MatchRoster.Write(this.Roster,this.w);
												if (this.w != null) {
													payload = Wardraft_Network_Items_NetWriter.ToArray(this.w);
													Wardraft_Match_MatchNet.Send(0xb4,payload,authority);
													args = func_0x02600adc(object___TypeInfo,5);
													iStack_34 = authority;
													pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_34);
													if (args != null) {
														if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1).element_class), lVar5 == 0)) {
		LAB_027f29ac:
															uVar6 = func_0x02600cac();
															FUN_02600b5c(uVar6,0);
														}
														if ((int)args.Length != 0) {
															args[0] = pIVar4;
															func_0x026009b8(args.m_Items,pIVar4);
															iStack_38 = this._MatchId_k__BackingField;
															pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_38);
															if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
															if (1 < (uint)args.Length) {
																args[1] = pIVar4;
																func_0x026009b8(args.m_Items + 1,pIVar4);
																iStack_3c = this._MatchStartMs_k__BackingField;
																pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_3c);
																if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																if (2 < (uint)args.Length) {
																	args[2] = pIVar4;
																	func_0x026009b8(args.m_Items + 2,pIVar4);
																	iStack_40 = this.correctionsToAuthority;
																	pIVar4 = func_0x02600b74(int_TypeInfo,&iStack_40);
																	if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																	if (3 < (uint)args.Length) {
																		args[3] = pIVar4;
																		func_0x026009b8(args.m_Items + 3,pIVar4);
																		uStack_44 = 6;
																		pIVar4 = func_0x02600b74(int_TypeInfo,&uStack_44);
																		if ((pIVar4 != null) && (lVar5 = func_0x02600b70(pIVar4,(((args.obj).klass)._1). element_class), lVar5 == 0)) goto LAB_027f29ac;
																		if (4 < (uint)args.Length) {
																			args[4] = pIVar4;
																			func_0x026009b8(args.m_Items + 4,pIVar4);
																			message = System_String.Format("[Match] (v61) authority actor {0} is behind our scores in round {1} (start {2}): correction {3}/{4} sent.",args);
																			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
																				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
																			}
																			UnityEngine_Debug.Log(message);
																			return;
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
									}
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnForeignStateAsAuthority(int sender, byte[] payload)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		Wardraft_Match_MatchRoster_o *pWVar5;
		System_Object_array *args;
		Il2CppObject *pIVar6;
		long lVar7;
		System_String_o *pSVar8;
		Wardraft_Match_RosterEntry_o *pWVar9;
		Wardraft_Match_MatchDirector_c *method_00;
		undefined8 uVar10;
		System_Action_o *pSVar11;
		System_Collections_Generic_List_RosterEntry__o *pSVar12;
		System_String_o *pSVar13;
		float now;
		int iStack_64;
		int iStack_60;
		int iStack_5c;
		System_String_o *pSStack_58;
		Wardraft_Network_Items_NetReader_o WStack_50;

		WStack_50.data = 0x0;
		WStack_50.position = 0;
		WStack_50.failed = false;
		WStack_50._13_3_ = 0;
		pSStack_58 = 0x0;
		if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((payload != null) && (Wardraft_Match_MatchRoster.MergeScores != false)) {
			Wardraft_Network_Items_NetReader.ctor(&WStack_50,payload);
			Wardraft_Network_Items_NetReader.Int(&WStack_50);
			Wardraft_Network_Items_NetReader.Byte(&WStack_50);
			Wardraft_Network_Items_NetReader.Int(&WStack_50);
			iVar4 = Wardraft_Network_Items_NetReader.Int(&WStack_50);
			Wardraft_Network_Items_NetReader.UShort(&WStack_50);
			Wardraft_Network_Items_NetReader.Int(&WStack_50);
			if (WStack_50.failed != false) {
				return;
			}
			if (iVar4 == 0) {
				return;
			}
			if (this._MatchStartMs_k__BackingField == 0) {
				return;
			}
			if (500 < (iVar4 - this._MatchStartMs_k__BackingField) + 0xfaU) {
				return;
			}
			pSVar12 = this.foreignScratch;
			if ((Wardraft_Match_MatchRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = Wardraft_Match_MatchRoster.ReadList(&WStack_50,pSVar12);
			if (!bVar3) {
				return;
			}
			pWVar5 = this.Roster;
			if (this.previousAuthority == sender) {
				if (pWVar5 == null) goto LAB_027ef14c;
				iVar4 = Wardraft_Match_MatchRoster.MergeMax(pWVar5,this.foreignScratch);
			}
			else {
				if (pWVar5 == null) goto LAB_027ef14c;
				pWVar9 = Wardraft_Match_MatchRoster.ByActor(pWVar5,sender);
				if (pWVar9 == null) {
					return;
				}
				iVar4 = pWVar9.uid;
				if (iVar4 < 1) {
					return;
				}
				pWVar5 = this.Roster;
				iVar2 = this._MatchStartMs_k__BackingField;
				pSVar12 = this.foreignScratch;
				method_00 = Wardraft_Match_MatchDirector_TypeInfo;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					method_00 = func_0x02600b6c();
				}
				now = Wardraft_Match_MatchDirector.get_Clock(method_00);
				if (pWVar5 == null) goto LAB_027ef14c;
				iVar4 = Wardraft_Match_MatchRoster.AddReport(pWVar5,iVar4,iVar2,pSVar12,now,&pSStack_58);
				if (pSStack_58 != null) {
					iStack_5c = sender;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_5c);
					pSVar8 = pSStack_58;
					pSVar13 = System_String.Format("actor {0}: {1}",pIVar6,pSStack_58);
					if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
					}
					Wardraft_Match_MatchDirector.FlagScoreSpoof(pSVar13,1,pSVar8);
				}
			}
			if (0 < iVar4) {
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar2 = Wardraft_Match_MatchDirector. _ScoreValuesRaised_k__BackingField;
				if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Match_MatchDirector._ScoreValuesRaised_k__BackingField = iVar2 + iVar4;
				this.dirty = true;
				args = func_0x02600adc(object___TypeInfo,4);
				iStack_5c = iVar4;
				pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_5c);
				if (args == null) {
		LAB_027ef14c:
					ThrowNullReferenceException();
				}
				if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) {
		LAB_027ef150:
					uVar10 = func_0x02600cac();
					FUN_02600b5c(uVar10,0);
				}
				if ((int)args.Length != 0) {
					args[0] = pIVar6;
					func_0x026009b8(args.m_Items,pIVar6);
					iStack_60 = sender;
					pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_60);
					if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027ef150;
					if (1 < (uint)args.Length) {
						args[1] = pIVar6;
						func_0x026009b8(args.m_Items + 1,pIVar6);
						iStack_64 = this._MatchId_k__BackingField;
						pIVar6 = func_0x02600b74(int_TypeInfo,&iStack_64);
						if ((pIVar6 != null) && (lVar7 = func_0x02600b70(pIVar6,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027ef150;
						if (2 < (uint)args.Length) {
							args[2] = pIVar6;
							func_0x026009b8(args.m_Items + 2,pIVar6);
							pSVar8 = "[Match] (v61) {0} score value(s) raised from actor {1}'s copy of round {2} ({3}).";
							ppSVar1 = &"previous authority";
							if (this.previousAuthority != sender) {
								ppSVar1 = &"replica report, 2 reporters agree";
							}
							pSVar13 = *ppSVar1;
							if ((pSVar13 != null) && (lVar7 = func_0x02600b70(pSVar13,(((args.obj).klass)._1).element_class), lVar7 == 0)) goto LAB_027ef150;
							if (3 < (uint)args.Length) {
								args[3] = pSVar13;
								func_0x026009b8(args.m_Items + 3,pSVar13);
								pSVar8 = System_String.Format(pSVar8,args);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.Log(pSVar8);
								pSVar11 = this.StateChanged;
								if (pSVar11 == null) {
									return;
								}
								(*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
								return;
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return;
	}

	private static void FlagScoreSpoof(string detail, int severity)
	{
		int iVar1;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_Match_MatchDirector._ScoreSpoofFlags_k__BackingField;
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Match_MatchDirector._ScoreSpoofFlags_k__BackingField = iVar1 + 1;
		if ((Wardraft_Hub_WardraftHubLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Hub_WardraftHubLink.Flag("score_spoof",detail,severity);
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_int__int__o *pSVar1;
		Wardraft_Match_MatchRoster_o *__this_00;
		System_Collections_Generic_Dictionary_int__DropRecord__o *__this_01;
		System_Collections_Generic_HashSet_int__o *pSVar2;
		Wardraft_Network_Items_NetWriter_o *__this_02;
		System_Collections_Generic_List_int__o *pSVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_Dictionary_int__MatchDirector_SeenState__o *__this_03;
		System_Collections_Generic_Dictionary_int__Vector3__o *__this_04;
		System_Collections_Generic_Queue_MatchDirector_GrantJob__o *__this_05;
		System_Diagnostics_Stopwatch_o *__this_06;
		System_Collections_Generic_Dictionary_int__float____o *__this_07;
		System_Random_o *__this_08;
		System_Collections_Generic_List_RosterEntry__o *__this_09;
		undefined8 uVar5;

		this._MoveTarget_k__BackingField = "";
		func_0x026009b8();
		this.moveSentAt = -1.0;
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_int>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		this.leaverUid = pSVar1;
		func_0x026009b8(&this.leaverUid,pSVar1);
		__this_00 = func_0x02600c80(Wardraft_Match_MatchRoster_TypeInfo);
		Wardraft_Match_MatchRoster.ctor(__this_00);
		this.Roster = __this_00;
		func_0x026009b8(&this.Roster,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_DropRecord>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<int,_DropRecord>__ctor__);
		this.drops = __this_01;
		func_0x026009b8(&this.drops,__this_01);
		this.nextDropId = 1;
		this.inheritSince = -1.0;
		pSVar2 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar2,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.inheritAnswered = pSVar2;
		func_0x026009b8(&this.inheritAnswered,pSVar2);
		__this_02 =  func_0x02600c80(Wardraft_Network_Items_NetWriter_TypeInfo);
		Wardraft_Network_Items_NetWriter.ctor(__this_02);
		this.w = __this_02;
		func_0x026009b8(&this.w,__this_02);
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar3,Method_System_Collections_Generic_List<int>__ctor__);
		this.actorScratch = pSVar3;
		func_0x026009b8(&this.actorScratch,pSVar3);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar4,Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.headScratch = pSVar4;
		func_0x026009b8(&this.headScratch,pSVar4);
		uVar5 = NEON_fmov(0xbf800000,4);
		this.lastAuthorityStateAt = (float)(int)uVar5;
		this.stallSince = (float)(int)((ulong)uVar5 >> 0x20);
		this.authorityHoldUntil = (float)(int)uVar5;
		this.lastFrameReal = (float)(int)((ulong)uVar5 >> 0x20);
		this.lastForeignLog = -100.0;
		this.lastStaleLog = -100.0;
		this.lastFreshStateAt = -1.0;
		__this_03 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<int,_MatchDirector_SeenState>__ctor__);
		this.lastSeen = __this_03;
		func_0x026009b8(&this.lastSeen,__this_03);
		pSVar4 =  func_0x02600c80(System_Collections_Generic_List<Vector3>_TypeInfo);
		System_Collections_Generic_List<Vector3>.ctor(pSVar4,0x10, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.forwardScratch = pSVar4;
		func_0x026009b8(&this.forwardScratch,pSVar4);
		__this_04 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_Vector3>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_Vector3>.ctor(__this_04,  Method_System_Collections_Generic_Dictionary<int,_Vector3>__ctor__);
		this.lastGrantOf = __this_04;
		func_0x026009b8(&this.lastGrantOf,__this_04);
		this.requestedAt = -1.0;
		__this_05 =  func_0x02600c80(System_Collections_Generic_Queue<MatchDirector_GrantJob>_TypeInfo);
		System_Collections_Generic_Queue<object>.ctor(__this_05,  Method_System_Collections_Generic_Queue<MatchDirector_GrantJob>__ctor__);
		this.grantQueue = __this_05;
		func_0x026009b8(&this.grantQueue,__this_05);
		__this_06 =  func_0x02600c80(System_Diagnostics_Stopwatch_TypeInfo);
		System_Diagnostics_Stopwatch.ctor(__this_06);
		this.grantWatch = __this_06;
		func_0x026009b8(&this.grantWatch,__this_06);
		this.lastCollisionLog = -100.0;
		this.deputySeenAt = -1.0;
		this.tickFailSince = -1.0;
		this.lastTickErrorLog = -100.0;
		this.lastSpoofLog = -100.0;
		this.lastDeputyLog = -100.0;
		pSVar3 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar3,Method_System_Collections_Generic_List<int>__ctor__);
		this.candidateScratch = pSVar3;
		func_0x026009b8(&this.candidateScratch,pSVar3);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_int>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_int>.ctor(pSVar1, Method_System_Collections_Generic_Dictionary<int,_int>__ctor__);
		this.spoofsOf = pSVar1;
		func_0x026009b8(&this.spoofsOf,pSVar1);
		pSVar2 =  func_0x02600c80(System_Collections_Generic_HashSet<int>_TypeInfo);
		System_Collections_Generic_HashSet<int>.ctor(pSVar2,Method_System_Collections_Generic_HashSet<int>__ctor__);
		this.flaggedOf = pSVar2;
		func_0x026009b8(&this.flaggedOf,pSVar2);
		__this_07 =  func_0x02600c80(System_Collections_Generic_Dictionary<int,_float[]>_TypeInfo);
		System_Collections_Generic_Dictionary<int,_object>.ctor(__this_07,  Method_System_Collections_Generic_Dictionary<int,_float[]>__ctor__);
		this.newRoundTimes = __this_07;
		func_0x026009b8(&this.newRoundTimes,__this_07);
		__this_08 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_08);
		this.memoryRandom = __this_08;
		func_0x026009b8(&this.memoryRandom,__this_08);
		this.nextMemory = -1.0;
		__this_09 =  func_0x02600c80(System_Collections_Generic_List<RosterEntry>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_09, Method_System_Collections_Generic_List<RosterEntry>__ctor__);
		this.foreignScratch = __this_09;
		func_0x026009b8(&this.foreignScratch,__this_09);
		this.scoresBehindSince = -1.0;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	private static void .cctor()
	{
		Wardraft_Match_MatchDirector_StaticFields *pWVar1;

		pWVar1 = Wardraft_Match_MatchDirector_TypeInfo.static_fields;
		pWVar1.SilentAuthoritySeconds = 6.0;
		pWVar1.PastEndSeconds = 3.0;
		pWVar1.Capacity = 10;
		pWVar1.TestClock = -1.0;
		pWVar1.AuthorityAskInterval = 5.0;
		pWVar1.StaleStateGuard = true;
		pWVar1.GrantBudgetMs = 2.0;
		pWVar1.DeputyStepSeconds = 3.0;
		pWVar1.TooFastWindowSeconds = 20.0;
		pWVar1.LocalEndGraceSeconds = 1.0;
		pWVar1.DeputyGraceSeconds = 3.0;
		pWVar1.BehindBeforeCorrection = 2.5;
		return;
	}

	[CompilerGenerated]
	private bool <ServeGrants>b__300_0()
	{
		MethodInfo *extraout_x1;
		double dVar1;
		System_TimeSpan_o SStack_28;

		if (this.grantWatch != null) {
			SStack_28 = System_Diagnostics_Stopwatch.get_Elapsed(this.grantWatch);
			if ((System_TimeSpan_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(System_TimeSpan_TypeInfo);
			}
			dVar1 = System_TimeSpan.get_TotalMilliseconds(&SStack_28);
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			return (double)Wardraft_Match_MatchDirector.GrantBudgetMs <= dVar1;
		}
		ThrowNullReferenceException(0,method);
	}
}

