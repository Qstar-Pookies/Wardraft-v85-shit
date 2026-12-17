// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class Party // TypeDefIndex: 278
{
	// Fields
	public static IPartyTransport Transport; // 0x0
	public static readonly List<PartyMember> Members; // 0x8
	[CompilerGenerated]
	private static string <RecordedLeader>k__BackingField; // 0x10
	[CompilerGenerated]
	private static int <RecordedLeaderOrder>k__BackingField; // 0x18
	[CompilerGenerated]
	private static PartyMode <Mode>k__BackingField; // 0x1C
	[CompilerGenerated]
	private static string <MatchSession>k__BackingField; // 0x20
	[CompilerGenerated]
	private static PartyMode <MatchMode>k__BackingField; // 0x28
	[CompilerGenerated]
	private static string <RecordedMatch>k__BackingField; // 0x30
	private static bool othersIn; // 0x38
	private static PartyMember othersInMember; // 0x40
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x48
	[CompilerGenerated]
	private static int <LeaderChanges>k__BackingField; // 0x4C
	private static string lastLeader; // 0x50
	public static Func<string, bool> UidExcluded; // 0x58
	public const string ModeLockedText = "YOUR PARTY IS IN A MATCH - THEY MUST COME BACK FIRST";
	[CompilerGenerated]
	private static Action<string> CodeFull; // 0x60
	private static int pendingPick; // 0x68
	private static float pendingPickAt; // 0x6C
	private static float orphanSince; // 0x70
	public const float OrphanMatchSeconds = 4;

	// Properties
	public static string RecordedLeader { get; set; }
	public static int RecordedLeaderOrder { get; set; }
	public static PartyMode Mode { get; set; }
	public static string MatchSession { get; set; }
	public static PartyMode MatchMode { get; set; }
	public static string RecordedMatch { get; set; }
	public static int Version { get; set; }
	public static int LeaderChanges { get; set; }
	public static string Code { get; }
	public static bool InCode { get; }
	public static bool Synced { get; }
	public static string LocalUid { get; }
	public static string LeaderUid { get; }
	public static bool LocalIsLeader { get; }
	public static PartyMember Leader { get; }

	// Methods

	[CompilerGenerated]
	public static string get_RecordedLeader()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RecordedLeader(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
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
	public static int get_RecordedLeaderOrder()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RecordedLeaderOrder(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static PartyMode get_Mode()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._Mode_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Mode(PartyMode value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_MatchSession()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MatchSession(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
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
	public static PartyMode get_MatchMode()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_MatchMode(PartyMode value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		Wardraft_CargoPlane_Party._MatchMode_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static string get_RecordedMatch()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RecordedMatch(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		ppSVar4 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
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

	private static void RecomputeMatch()
	{
		bool bVar1;
		byte bVar2;
		Wardraft_CargoPlane_Party_c *pWVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		Wardraft_CargoPlane_Party_StaticFields *pWVar6;
		Wardraft_CargoPlane_PartyMember_o *pWVar7;
		MethodInfo *method_00;
		System_String_o *method_01;
		MethodInfo *in_x6;
		System_String_o **ppSVar8;
		System_Collections_Generic_List_PartyMember__o *members;
		Wardraft_CargoPlane_PartyMember_o *pWStack_40;
		byte abStack_34 [4];

		abStack_34[0] = 0;
		pWStack_40 = 0x0;
		pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar3 = func_0x02600b6c();
		}
		pSVar4 = Wardraft_CargoPlane_Party.get_Code(pWVar3);
		members = Wardraft_CargoPlane_Party.Members;
		pSVar5 = Wardraft_Player_PlayerIdentity.get_Uid();
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = pSVar4;
		bVar1 = Wardraft_CargoPlane_PartyRules.CodeMatchRunning(members,pSVar5, pSVar4,Wardraft_CargoPlane_Party._Mode_k__BackingField,abStack_34,&pWStack_40,in_x6);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		if (bVar1) {
			pWVar6.othersIn = true;
			pWVar6.othersInMember = pWStack_40;
			func_0x026009b8();
			bVar2 = abStack_34[0];
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._MatchMode_k__BackingField = bVar2;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_CargoPlane_Destinations.CodeMatchName(pSVar4,bVar2,method_01);
		}
		else {
			pWVar6.othersInMember = 0x0;
			pWVar6.othersIn = false;
			func_0x026009b8(&pWVar6.othersInMember,0);
			pSVar5 = Wardraft_Player_PlayerIdentity.get_Uid();
			pWVar7 = Wardraft_CargoPlane_Party.Find(pSVar5,method_00);
			if ((pWVar7 == null) || (4 < pWVar7.status - 2)) {
				bVar2 = 0;
			}
			else {
				pSVar5 = pWVar7.session;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Destinations.CodeMatchModeOf(pSVar5,pSVar4,method_01);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party._MatchMode_k__BackingField = bVar2;
			if (bVar2 == 0) {
				ppSVar8 = &"";
			}
			else {
				ppSVar8 = &pWVar7.session;
			}
			pSVar4 = *ppSVar8;
			if ((pWVar3._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar8 = &Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
		*ppSVar8 = pSVar4;
		func_0x026009b8(ppSVar8,pSVar4);
		return;
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._Version_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		Wardraft_CargoPlane_Party._Version_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_LeaderChanges()
	{
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LeaderChanges(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = value;
		return;
	}

	public static string get_Code()
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = Wardraft_CargoPlane_Destinations.PartyCode;
		pSVar1 = "";
		if (pSVar2 != null) {
			pSVar1 = pSVar2;
		}
		return pSVar1;
	}

	public static bool get_InCode()
	{
		bool bVar1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PartyCode);
		return (bool)(~bVar1 & 1);
	}

	public static bool get_Synced()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *method_00;
		undefined8 *puVar4;
		System_String_o *method_01;
		System_String_o *pSVar5;
		long lVar6;
		undefined8 uVar7;
		ulong uVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar12;

		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Party.get_InCode(method_00);
		if (!bVar3) {
			return false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar12 == null) {
			return false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar12 = Wardraft_CargoPlane_Party.Transport;
			if (pWVar12 == null) goto LAB_02cb49e0;
		}
		lVar9 = *(long *)pWVar12;
		uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
		if (uVar10 != 0) {
			piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
					puVar4 = (undefined8 *)(lVar9 + (long)(*piVar11 + 1) * 0x10 + 0x138);
					goto LAB_02cb4924;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_CargoPlane_IPartyTransport_TypeInfo,1);
		LAB_02cb4924:
		uVar10 = (*(code *)*puVar4)(pWVar12,puVar4[1]);
		if ((uVar10 & 1) == 0) {
			return false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar12 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar12 != null) {
			lVar9 = *(long *)pWVar12;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar4 = (undefined8 *)(lVar9 + (long)(*piVar11 + 2) * 0x10 + 0x138);
						goto LAB_02cb49b4;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			puVar4 = (undefined8 *)func_0x025e35b8(pWVar12,Wardraft_CargoPlane_IPartyTransport_TypeInfo,2);
		LAB_02cb49b4:
			method_01 = (*(code *)*puVar4)(pWVar12,puVar4[1]);
			pSVar5 = Wardraft_CargoPlane_Party.get_Code(method_01);
			if (method_01 == pSVar5) {
				return true;
			}
			if (method_01 == null) {
				return false;
			}
			if (pSVar5 == null) {
				return false;
			}
			if (method_01._stringLength == pSVar5._stringLength) {
				puVar1 = &method_01._firstChar;
				puVar2 = &pSVar5._firstChar;
				lVar9 = (long)method_01._stringLength << 1;
				if (puVar1 != puVar2) {
					lVar6 = FUN_04b9ca54(0,0,lVar9,0);
					uVar7 = FUN_04b9ca60(lVar9,0);
					uVar10 = FUN_04b9ca6c(uVar7,0);
					if (7 < uVar10) {
						lVar9 = FUN_04b9ca80(uVar7,8,0);
						while( true ) {
							uVar10 = FUN_04b9ca6c(lVar9,0);
							uVar8 = FUN_04b9ca6c(lVar6,0);
							if (uVar10 <= uVar8) {
								return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
							}
							uVar10 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar6), *(undefined8 *)((long)puVar2 + lVar6),0);
							if ((uVar10 & 1) != 0) break;
							lVar6 = FUN_04b9ca78(lVar6,8,0);
						}
						return false;
					}
					uVar10 = FUN_04b9ca6c(uVar7,0);
					uVar8 = FUN_04b9ca6c(lVar6,0);
					if (uVar8 < uVar10) {
						do {
							bVar3 = *(char *)((long)puVar1 + lVar6) == *(char *)((long)puVar2 + lVar6);
							if (!bVar3) {
								return bVar3;
							}
							lVar6 = FUN_04b9ca78(lVar6,1,0);
							uVar10 = FUN_04b9ca6c(uVar7,0);
							uVar8 = FUN_04b9ca6c(lVar6,0);
						} while (uVar8 < uVar10);
						return bVar3;
					}
				}
				return true;
			}
			return false;
		}
		LAB_02cb49e0:
		ThrowNullReferenceException();
	}

	public static string get_LocalUid()
	{
		bool bVar1;
		System_String_o *pSVar2;
		Wardraft_Player_PlayerIdentity_StaticFields *pWVar3;
		System_Guid_o SStack_30;

		SStack_30 = (System_Guid_o)ZEXT816(0);
		bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.Override);
		if (bVar1) {
			bVar1 = System_String.IsNullOrEmpty(Wardraft_Player_PlayerIdentity.uid);
			if (bVar1) {
				pSVar2 = UnityEngine_PlayerPrefs.GetString("wd_puid","");
				bVar1 = System_String.IsNullOrEmpty(pSVar2);
				if (bVar1) {
					SStack_30 = System_Guid.NewGuid();
					pSVar2 = System_Guid.ToString(&SStack_30,"N");
					pSVar2 = System_String.Substring(pSVar2,0,0x10);
					UnityEngine_PlayerPrefs.SetString("wd_puid",pSVar2);
					UnityEngine_PlayerPrefs.Save();
				}
				Wardraft_Player_PlayerIdentity.uid = pSVar2;
				func_0x026009b8(Wardraft_Player_PlayerIdentity_TypeInfo.static_fields,pSVar2);
			}
			pWVar3 = Wardraft_Player_PlayerIdentity_TypeInfo.static_fields;
		}
		else {
			pWVar3 = (Wardraft_Player_PlayerIdentity_StaticFields *) &Wardraft_Player_PlayerIdentity.Override;
		}
		return pWVar3.uid;
	}

	public static string get_LeaderUid()
	{
		int iVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		int iVar6;
		int iVar7;
		VirtualInvokeData *pVVar8;
		long lVar9;
		Wardraft_CargoPlane_Party_c *method_00;
		System_Func_string__bool__o *pSVar10;
		System_Collections_Generic_List_PartyMember__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_List_PartyMember__o *pSVar14;
		System_String_o *value;
		long lVar15;

		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar5 = Wardraft_CargoPlane_Party.get_Synced(method_00);
		if (!bVar5) {
			return "";
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar14 = Wardraft_CargoPlane_Party.Members;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		value = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField;
		pSVar10 = Wardraft_CargoPlane_Party.UidExcluded;
		if (pSVar14 != null) {
			pSVar11 = pSVar14.klass;
			uVar2._0_1_ = (pSVar11._2).rank;
			uVar2._1_1_ = (pSVar11._2).minimumAlignment;
			uVar12 = (ulong)uVar2;
			if (uVar12 != 0) {
				piVar13 = &((pSVar11._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo) {
						pVVar8 = &(pSVar11.vtable)._0_Equals + *piVar13;
						goto LAB_02cb32fc;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb32fc:
			iVar6 = (*pVVar8.methodPtr)(pSVar14,pVVar8.method);
			if (iVar6 != 0) {
				iVar6 = 0;
				lVar15 = 0;
				do {
					pSVar11 = pSVar14.klass;
					uVar3._0_1_ = (pSVar11._2).rank;
					uVar3._1_1_ = (pSVar11._2).minimumAlignment;
					uVar12 = (ulong)uVar3;
					if (uVar12 != 0) {
						piVar13 = &((pSVar11._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo)
							{
								pVVar8 = &(pSVar11.vtable)._0_Equals + *piVar13;
								goto LAB_02cb3368;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb3368:
					iVar7 = (*pVVar8.methodPtr)(pSVar14,pVVar8.method);
					if (iVar7 <= iVar6) {
						if (lVar15 == 0) {
							return "";
						}
						return *(System_String_o **)(lVar15 + 0x10);
					}
					pSVar11 = pSVar14.klass;
					uVar4._0_1_ = (pSVar11._2).rank;
					uVar4._1_1_ = (pSVar11._2).minimumAlignment;
					uVar12 = (ulong)uVar4;
					if (uVar12 != 0) {
						piVar13 = &((pSVar11._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
								pVVar8 = &(pSVar11.vtable)._0_Equals + *piVar13;
								goto LAB_02cb33c8;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pVVar8 = (VirtualInvokeData *) func_0x025e35b8(pSVar14, System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo,0);
		LAB_02cb33c8:
					lVar9 = (*pVVar8.methodPtr)(pSVar14,iVar6,pVVar8.method);
					if (((lVar9 != 0) && (bVar5 = System_String.IsNullOrEmpty(*(System_String_o **)(lVar9 + 0x10)), !bVar5)) && ((pSVar10 == 0x0 || (uVar12 = (*(code *)pSVar10.invoke_impl) (pSVar10.method_code,*(undefined8 *)(lVar9 + 0x10),pSVar10.method), (uVar12 & 1) == 0)))) {
						bVar5 = System_String.IsNullOrEmpty(value);
						if ((!bVar5) && (bVar5 = System_String.op_Equality(*(System_String_o **)(lVar9 + 0x10),value), bVar5)) {
							if (iVar1 < 1) {
								return value;
							}
							if (*(int *)(lVar9 + 0x20) == iVar1) {
								return value;
							}
						}
						if ((lVar15 == 0) || (*(int *)(lVar9 + 0x20) < *(int *)(lVar15 + 0x20))) {
							lVar15 = lVar9;
						}
					}
					iVar6 = iVar6 + 1;
				} while( true );
			}
		}
		return "";
	}

	public static bool get_LocalIsLeader()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		long lVar7;
		undefined8 uVar8;
		ulong uVar9;
		ulong uVar10;
		long lVar11;

		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Party.get_Synced(pWVar4);
		if (!bVar3) {
			return false;
		}
		pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(pWVar4);
		pSVar6 = Wardraft_Player_PlayerIdentity.get_Uid();
		if (pSVar5 == pSVar6) {
			return true;
		}
		if (pSVar5 == null) {
			return false;
		}
		if (pSVar6 != null) {
			if (pSVar5._stringLength != pSVar6._stringLength) {
				return false;
			}
			puVar1 = &pSVar5._firstChar;
			puVar2 = &pSVar6._firstChar;
			lVar11 = (long)pSVar5._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar7 = FUN_04b9ca54(0,0,lVar11,0);
				uVar8 = FUN_04b9ca60(lVar11,0);
				uVar9 = FUN_04b9ca6c(uVar8,0);
				if (7 < uVar9) {
					lVar11 = FUN_04b9ca80(uVar8,8,0);
					while( true ) {
						uVar9 = FUN_04b9ca6c(lVar11,0);
						uVar10 = FUN_04b9ca6c(lVar7,0);
						if (uVar9 <= uVar10) {
							return *(long *)((long)puVar1 + lVar11) == *(long *)((long)puVar2 + lVar11);
						}
						uVar9 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar7), *(undefined8 *)((long)puVar2 + lVar7),0);
						if ((uVar9 & 1) != 0) break;
						lVar7 = FUN_04b9ca78(lVar7,8,0);
					}
					return false;
				}
				uVar9 = FUN_04b9ca6c(uVar8,0);
				uVar10 = FUN_04b9ca6c(lVar7,0);
				if (uVar10 < uVar9) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar7) == *(char *)((long)puVar2 + lVar7);
						if (!bVar3) {
							return bVar3;
						}
						lVar7 = FUN_04b9ca78(lVar7,1,0);
						uVar9 = FUN_04b9ca6c(uVar8,0);
						uVar10 = FUN_04b9ca6c(lVar7,0);
					} while (uVar10 < uVar9);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	public static bool IsLeader(string uid)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *method_00;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		bVar3 = System_String.IsNullOrEmpty(uid);
		if (bVar3) {
			return false;
		}
		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar4 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		if (uid != pSVar4) {
			if (uid == null) {
				return false;
			}
			if (pSVar4 == null) {
				return false;
			}
			if (uid._stringLength != pSVar4._stringLength) {
				return false;
			}
			puVar1 = &uid._firstChar;
			puVar2 = &pSVar4._firstChar;
			lVar9 = (long)uid._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar5 = FUN_04b9ca54(0,0,lVar9,0);
				uVar6 = FUN_04b9ca60(lVar9,0);
				uVar7 = FUN_04b9ca6c(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_04b9ca80(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_04b9ca6c(lVar9,0);
						uVar8 = FUN_04b9ca6c(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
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
		return true;
	}

	public static PartyMember Find(string uid)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_Collections_Generic_List_PartyMember__o *pSVar3;
		Wardraft_CargoPlane_PartyMember_array *pWVar4;
		uint index;

		bVar1 = System_String.IsNullOrEmpty(uid);
		if (bVar1) {
			return 0x0;
		}
		index = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_CargoPlane_Party.Members;
			if (pSVar3 == null) goto LAB_02cb4668;
			if (pSVar3._size <= (int)index) {
				return 0x0;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = Wardraft_CargoPlane_Party.Members;
				if (pSVar3 == null) goto LAB_02cb4668;
			}
			pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pIVar2 == null) goto LAB_02cb4668;
			bVar1 = System_String.op_Equality(pIVar2[1].klass,uid);
			if (bVar1) break;
			index = index + 1;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_Party.Members;
		if (pSVar3 != null) {
			if ((uint)pSVar3._size <= index) {
				FUN_04b71db8(0,index,Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			}
			pWVar4 = pSVar3._items;
			return pWVar4[(int)index];
		}
		LAB_02cb4668:
		ThrowNullReferenceException();
	}

	public static PartyMember get_Leader()
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		Wardraft_CargoPlane_Party_c *method_00;
		System_String_o *value;
		System_Collections_Generic_List_PartyMember__o *pSVar3;
		Wardraft_CargoPlane_PartyMember_array *pWVar4;
		uint index;

		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		value = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar1 = System_String.IsNullOrEmpty(value);
		if (bVar1) {
			return 0x0;
		}
		index = 0;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_CargoPlane_Party.Members;
			if (pSVar3 == null) goto LAB_02cb4668;
			if (pSVar3._size <= (int)index) {
				return 0x0;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = Wardraft_CargoPlane_Party.Members;
				if (pSVar3 == null) goto LAB_02cb4668;
			}
			pIVar2 = System_Collections_Generic_List<object>.get_Item(pSVar3,index,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pIVar2 == null) goto LAB_02cb4668;
			bVar1 = System_String.op_Equality(pIVar2[1].klass,value);
			if (bVar1) break;
			index = index + 1;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_Party.Members;
		if (pSVar3 != null) {
			if ((uint)pSVar3._size <= index) {
				FUN_04b71db8(0,index,Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			}
			pWVar4 = pSVar3._items;
			return pWVar4[(int)index];
		}
		LAB_02cb4668:
		ThrowNullReferenceException();
	}

	public static void SetState(List<PartyMember> members, string recordedLeader, int recordedOrder, PartyMode mode, string matchSession, PartyMode matchMode)
	{
		bool bVar1;
		Wardraft_CargoPlane_PartyMember_o *pWVar2;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar3;
		MethodInfo *method_00;
		System_String_o *pSVar4;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar5;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar6;
		System_Collections_Generic_List_PartyMember__o *pSVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		int iVar12;
		float fVar13;
		undefined1 auVar14 [16];

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = recordedOrder;
		while( true ) {
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar7 = pWVar5.static_fields.Members;
			if ((pSVar7 == null) || (members == null)) break;
			if (pSVar7._size <= members._size) {
				if (members._size < 1) goto LAB_02cb4f48;
				iVar12 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar7 = Wardraft_CargoPlane_Party.Members;
				if (pSVar7 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar7,pSVar7._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Party.Members;
			if (pSVar7 == null) goto LAB_02cb5434;
			pWVar2 =  System_Collections_Generic_List<object>.get_Item(pSVar7,iVar12,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar3 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(members,iVar12,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar2 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar2,o,pMVar3);
			iVar12 = iVar12 + 1;
			pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
			if (members._size <= iVar12) break;
		LAB_02cb4e34:
			if ((pWVar5._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar7 = pWVar5.static_fields.Members;
			if (pSVar7 == null) goto LAB_02cb5434;
			if (pSVar7._size <= iVar12) {
				if ((pWVar5._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar7 = Wardraft_CargoPlane_Party.Members;
				}
				auVar14 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar2 = auVar14._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar2,auVar14._8_8_);
				pMVar3 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar7 == null) goto LAB_02cb5434;
				pWVar8 = pSVar7._items;
				pSVar7._version = pSVar7._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar6 = pSVar7._size;
				if (uVar6 < (uint)pWVar8.Length) {
					pSVar7._size = uVar6 + 1;
					pWVar8[(int)uVar6] = pWVar2;
					func_0x026009b8(pWVar8.m_Items + (int)uVar6,pWVar2);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar7,pWVar2, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar4 = "";
		if (recordedLeader != null) {
			pSVar4 = recordedLeader;
		}
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar4;
		func_0x026009b8(ppSVar11,pSVar4);
		uVar6 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar6 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar6 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar6 & 0xff) == (uint)mode) goto LAB_02cb5034;
			fVar13 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar13 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			mode = (byte)pWVar9.pendingPick;
			pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar5._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar6 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar6 == 0) {
			func_0x02600b6c();
			uVar6 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = mode;
		pSVar4 = "";
		if (matchSession != null) {
			pSVar4 = matchSession;
		}
		if (uVar6 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar4;
		pMVar3 = func_0x026009b8(ppSVar11,pSVar4);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar3);
		pSVar4 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar1 = System_String.op_Inequality(pSVar4,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar1) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar12 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar12 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar4 == null) goto LAB_02cb5434;
				if (0 < pSVar4._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar12 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar12 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar5 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar5 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar5);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar2 = Wardraft_CargoPlane_Party.Find(pSVar4,method_01);
							if (pWVar2 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar3 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar3 = extraout_x1_00;
								}
								pWVar2 = Wardraft_CargoPlane_Party.Find(pSVar4,pMVar3);
								if (pWVar2 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar2.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar4;
										func_0x026009b8(values.m_Items + 5,pSVar4);
										if (6 < (uint)values.Length) {
											values[6] = ")";
											func_0x026009b8();
											pSVar10 = System_String.Concat(values);
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c(UnityEngine_Debug_TypeInfo);
											}
											UnityEngine_Debug.Log(pSVar10);
											if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											ppSVar11 = &Wardraft_CargoPlane_Party.lastLeader;
											*ppSVar11 = pSVar4;
											func_0x026009b8(ppSVar11,pSVar4);
											goto LAB_02cb538c;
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
		LAB_02cb5434:
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		int iVar1;
		System_String_o **ppSVar2;
		Wardraft_CargoPlane_Party_c *pWVar3;
		Wardraft_CargoPlane_Party_StaticFields *pWVar4;
		Wardraft_CargoPlane_PartyMember_o **ppWVar5;
		System_Collections_Generic_List_PartyMember__o *pSVar6;
		System_String_o *pSVar7;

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

	public static bool ModeLocked(PartyMode wanted, out PartyMode playing)
	{
		bool bVar1;
		bool bVar2;
		Wardraft_CargoPlane_Party_c *method_00;
		System_String_o *localUid;
		System_String_o *code;
		MethodInfo *in_x6;
		System_Collections_Generic_List_PartyMember__o *members;
		Wardraft_CargoPlane_PartyMember_o *pWStack_28;

		pWStack_28 = 0x0;
		*playing = 0;
		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.get_Synced(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			members = Wardraft_CargoPlane_Party.Members;
			localUid = Wardraft_Player_PlayerIdentity.get_Uid();
			code = Wardraft_CargoPlane_Party.get_Code(localUid);
			bVar2 = Wardraft_CargoPlane_PartyRules.CodeMatchRunning(members,localUid, code,0,playing,&pWStack_28,in_x6);
			bVar1 = false;
			if (bVar2) {
				bVar1 = *playing != wanted;
			}
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public static void add_CodeFull(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		a = Wardraft_CargoPlane_Party.CodeFull;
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
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_Party.CodeFull,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_CodeFull(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		source = Wardraft_CargoPlane_Party.CodeFull;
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
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&Wardraft_CargoPlane_Party.CodeFull,lVar4, source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	public static void RaiseCodeFull(string code)
	{
		MethodInfo *extraout_x1;
		System_Action_string__o *pSVar1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		pSVar1 = Wardraft_CargoPlane_Party.CodeFull;
		if (pSVar1 != null) {
			(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,code,pSVar1.method);
		}
		return;
	}

	public static bool PickMode(PartyMode mode)
	{
		int iVar1;
		bool bVar2;
		Wardraft_CargoPlane_Party_c *pWVar3;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *pSVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar9;
		float fVar10;
		byte abStack_34 [4];
		byte abStack_28 [4];
		byte abStack_24 [4];

		abStack_24[0] = 0;
		pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar3 =  func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_Party.get_LocalIsLeader(pWVar3);
		if (bVar2) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Party.Transport != null) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Party.ModeLocked(mode,abStack_24,in_x2);
				if (!bVar2) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party.pendingPick = (uint)mode;
					fVar10 = UnityEngine_Time.get_unscaledTime();
					pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
					Wardraft_CargoPlane_Party.pendingPickAt = fVar10;
					if ((pWVar3._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
					}
					if (pWVar3.static_fields._Mode_k__BackingField != mode) {
						if ((pWVar3._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
						Wardraft_CargoPlane_Party._Mode_k__BackingField = mode;
						Wardraft_CargoPlane_Party.RecomputeMatch(pWVar3);
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_CargoPlane_Party._Version_k__BackingField;
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
						Wardraft_CargoPlane_Party._Version_k__BackingField = iVar1 + 1;
					}
					if ((pWVar3._2).cctor_finished == 0) {
						func_0x02600b6c();
						pWVar3 = Wardraft_CargoPlane_Party_TypeInfo;
					}
					pWVar9 = pWVar3.static_fields.Transport;
					pSVar4 = Wardraft_Player_PlayerIdentity.get_Uid();
					lVar6 = *(long *)pWVar9;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar8 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
								puVar5 = (undefined8 *)(lVar6 + (long)(*piVar8 + 6) * 0x10 + 0x138);
								goto LAB_02cb5f10;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar5 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_CargoPlane_IPartyTransport_TypeInfo,6);
		LAB_02cb5f10:
					(*(code *)*puVar5)(pWVar9,pSVar4,mode,puVar5[1]);
					return true;
				}
				abStack_28[0] = mode;
				arg0 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_28);
				abStack_34[0] = abStack_24[0];
				arg1 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_34);
				pSVar4 = System_String.Format("[Party] mode pick {0} refused: the party plays {1}",arg0,arg1);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar4);
			}
		}
		return false;
	}

	public static bool HandOff(string uid)
	{
		int iVar1;
		bool bVar2;
		Wardraft_CargoPlane_Party_c *method_00;
		System_String_o *pSVar3;
		Wardraft_CargoPlane_PartyMember_o *pWVar4;
		undefined8 *puVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar10;

		method_00 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_Party.get_LocalIsLeader(method_00);
		if (bVar2) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Party.Transport != null) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Player_PlayerIdentity.get_Uid();
				bVar2 = System_String.op_Equality(uid,pSVar3);
				if (!bVar2) {
					pMVar6 = extraout_x1_00;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar6 = extraout_x1_01;
					}
					pWVar4 = Wardraft_CargoPlane_Party.Find(uid,pMVar6);
					if (pWVar4 == null) {
						return false;
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar3 = Wardraft_Player_PlayerIdentity.get_Uid();
					pSVar3 = System_String.Concat("[Party] ",pSVar3," hands the lead to ",uid);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar3);
					pWVar10 = Wardraft_CargoPlane_Party.Transport;
					pMVar6 = extraout_x1_02;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pMVar6 = extraout_x1_04;
					}
					pSVar3 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
					pWVar4 = Wardraft_CargoPlane_Party.Find(uid,pMVar6);
					lVar7 = *(long *)pWVar10;
					iVar1 = pWVar4.order;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar9 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
								puVar5 = (undefined8 *)(lVar7 + (long)(*piVar9 + 5) * 0x10 + 0x138);
								goto LAB_02cb6148;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					puVar5 = (undefined8 *) func_0x025e35b8(pWVar10,Wardraft_CargoPlane_IPartyTransport_TypeInfo,5);
		LAB_02cb6148:
					(*(code *)*puVar5)(pWVar10,pSVar3,uid,iVar1,puVar5[1]);
					return true;
				}
			}
		}
		return false;
	}

	public static void ClaimMatch(string expected, string session, PartyMode mode)
	{
		bool bVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		System_String_o *pSVar6;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar7;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party.Transport != null) && (bVar1 = System_String.IsNullOrEmpty(session), !bVar1)) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(session,Wardraft_CargoPlane_Party. _RecordedMatch_k__BackingField);
			if (!bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar7 = Wardraft_CargoPlane_Party.Transport;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				lVar3 = *(long *)pWVar7;
				pSVar6 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
				uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
				if (uVar4 != 0) {
					piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar5 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
							puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 7) * 0x10 + 0x138);
							goto LAB_02cb62fc;
						}
						uVar4 = uVar4 - 1;
						piVar5 = piVar5 + 4;
					} while (uVar4 != 0);
				}
				puVar2 = (undefined8 *)func_0x025e35b8(pWVar7,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb62fc:
				(*(code *)*puVar2)(pWVar7,pSVar6,session,mode,puVar2[1]);
				return;
			}
		}
		return;
	}

	public static bool JoinableMatch(PartyMode mode, out string session, out PartyMember inIt)
	{
		bool bVar1;
		Wardraft_CargoPlane_Party_c *pWVar2;
		System_String_o *pSVar3;
		System_String_o *code;
		MethodInfo *method_00;
		MethodInfo *in_x6;
		System_Collections_Generic_List_PartyMember__o *members;
		byte abStack_34 [4];

		method_00 = inIt;
		abStack_34[0] = 0;
		pWVar2 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		pSVar3 = Wardraft_CargoPlane_Party.get_Code(pWVar2);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		pSVar3 = Wardraft_CargoPlane_Destinations.CodeMatchName(pSVar3,mode,method_00);
		*session = pSVar3;
		func_0x026009b8(session,pSVar3);
		*inIt = 0x0;
		func_0x026009b8(inIt,0);
		bVar1 = System_String.IsNullOrEmpty(*session);
		if (!bVar1) {
			pWVar2 = Wardraft_CargoPlane_Party_TypeInfo;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_Synced(pWVar2);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				members = Wardraft_CargoPlane_Party.Members;
				pSVar3 = Wardraft_Player_PlayerIdentity.get_Uid();
				code = Wardraft_CargoPlane_Party.get_Code(pSVar3);
				bVar1 = Wardraft_CargoPlane_PartyRules.CodeMatchRunning(members,pSVar3, code,mode,abStack_34,inIt,in_x6);
				if (bVar1) {
					return abStack_34[0] == mode;
				}
			}
		}
		return false;
	}

	public static void TestAgeClaim()
	{
		return;
	}

	public static bool OthersPlaying(out PartyMember inIt)
	{
		bool bVar1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
		}
		*inIt = Wardraft_CargoPlane_Party.othersInMember;
		method_00 = func_0x026009b8(inIt);
		bVar1 = Wardraft_CargoPlane_Party.get_Synced(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.othersIn != false;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public static void Maintain(float now)
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		System_String_o *pSVar5;
		undefined8 *puVar6;
		Wardraft_CargoPlane_PartyMember_o *pWVar7;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_Party_StaticFields *pWVar8;
		long lVar9;
		ulong uVar10;
		float *pfVar11;
		int *piVar12;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar13;
		System_Func_string__bool__o *pSVar14;
		System_String_o *pSVar15;
		float fVar16;
		undefined1 auVar17 [16];
		undefined1 auVar18 [16];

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
		auVar17 = (*(code *)*puVar6)(pWVar13,puVar6[1]);
		method_00 = auVar17._8_8_;
		if ((auVar17._0_8_ & 1) == 0) {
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
			auVar18 = (*(code *)pSVar14.invoke_impl) (pSVar14.method_code, Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField,pSVar14.method);
			method_00 = auVar18._8_8_;
			if ((auVar18._0_8_ & 1) == 0) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1;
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
		if ((auVar17._0_8_ & 1) == 0) {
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
					fVar16 = pWVar8.orphanSince;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
						pWVar8 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					}
					pfVar11 = &pWVar8.orphanSince;
				}
				else {
					pfVar11 = &Wardraft_CargoPlane_Party.orphanSince;
					fVar16 = *pfVar11;
				}
				if (fVar16 < 0.0) {
					*pfVar11 = now;
					return;
				}
				if (now - *pfVar11 <= 4.0) {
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

	private static void .cctor()
	{
		System_Collections_Generic_List_PartyMember__o *this;
		System_Collections_Generic_List_PartyMember__o **ppSVar1;
		Wardraft_CargoPlane_Party_StaticFields *pWVar2;

		this =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(this,10, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		ppSVar1 = &Wardraft_CargoPlane_Party.Members;
		*ppSVar1 = this;
		func_0x026009b8(ppSVar1,this);
		Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Party._MatchSession_k__BackingField = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Party.lastLeader = "";
		func_0x026009b8();
		pWVar2 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		pWVar2.pendingPick = -1;
		pWVar2.orphanSince = -1.0;
		return;
	}
}

