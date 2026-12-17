// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum PlaneParty.SignTint // TypeDefIndex: 306
{
	// Fields
	public int value__; // 0x0
	public const PlaneParty.SignTint Normal = 0;
	public const PlaneParty.SignTint Red = 1;
	public const PlaneParty.SignTint Green = 2;
}

// Namespace: Wardraft.CargoPlane
[DefaultExecutionOrder(-120)]
public sealed class PlaneParty : MonoBehaviour // TypeDefIndex: 307
{
	// Fields
	[CompilerGenerated]
	private static PlaneParty <Main>k__BackingField; // 0x0
	private int ownLeader; // 0x20
	private PartyMode ownMode; // 0x24
	private int version; // 0x28
	public readonly List<int> Members; // 0x30
	public static Func<string, int> UidToActor; // 0x8
	public static Func<int, string> ActorToUid; // 0x10
	private readonly List<int> scratch; // 0x38
	private bool wasMaster; // 0x40
	private bool wasOnline; // 0x41
	private float nextPoll; // 0x44
	private Leaderboard board; // 0x48
	public static string LastPickRefusal; // 0x18
	private bool autoOpened; // 0x50
	public const string NoModeSign = "NO GAME MODE SELECTED\nSELECT ONE ON THE TABLET TO JUMP";
	public const string ReconnectingLine = "RECONNECTING TO PARTY";
	public const string ReconnectingSign = "RECONNECTING TO PARTY\nPLEASE WAIT";
	[CompilerGenerated]
	private static PlaneParty.SignTint <RampInfoTint>k__BackingField; // 0x20
	private static PartyMode selSignMode; // 0x24
	private static string selSign; // 0x28
	private static string pubSignCode; // 0x30
	private static string pubSign; // 0x38
	private static PartyMode pubSignMode; // 0x40
	private string ownMatchSession; // 0x58
	private PartyMode ownMatchMode; // 0x60
	[CompilerGenerated]
	private int <FirstJumpMs>k__BackingField; // 0x64

	// Properties
	public static PlaneParty Main { get; set; }
	public static bool CodeMode { get; }
	public int LeaderActor { get; }
	public PartyMode Mode { get; }
	public int Version { get; }
	public static bool LocalIsLeader { get; }
	public static bool PartyPlaying { get; }
	public static bool PartyReconnecting { get; }
	public static PlaneParty.SignTint RampInfoTint { get; set; }
	public string MatchSession { get; }
	public PartyMode MatchMode { get; }
	public int FirstJumpMs { get; set; }

	// Methods

	[CompilerGenerated]
	public static PlaneParty get_Main()
	{
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Main(PlaneParty value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneParty._Main_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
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

	public static bool get_CodeMode()
	{
		bool bVar1;
		int iVar2;

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.get_InCode();
		if ((bVar1) && (bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(), bVar1)) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
			bVar1 = iVar2 == 3;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	public int get_LeaderActor()
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		System_Func_string__int__o *pSVar4;

		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_Synced();
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_CargoPlane_Party.get_LeaderUid();
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = Wardraft_CargoPlane_PlaneParty.UidToActor;
				if (pSVar4 != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						pSVar4 = Wardraft_CargoPlane_PlaneParty.UidToActor;
					}
					iVar2 = (*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar3,pSVar4.method);
					return iVar2;
				}
				return 0;
			}
			iVar2 = 0;
		}
		else {
			iVar2 = this.ownLeader;
		}
		return iVar2;
	}

	public PartyMode get_Mode()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *extraout_x1;
		byte *pbVar2;
		Wardraft_CargoPlane_PartyMember_o *pWStack_28;

		pWStack_28 = 0x0;
		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_28);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				if (Wardraft_CargoPlane_Party._MatchMode_k__BackingField != 0) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pbVar2 = &Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
					goto LAB_02cc8da4;
				}
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pbVar2 = &Wardraft_CargoPlane_Party._Mode_k__BackingField;
		}
		else {
			pbVar2 = &this.ownMode;
		}
		LAB_02cc8da4:
		return *pbVar2;
	}

	public int get_Version()
	{
		int iVar1;
		bool bVar2;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *extraout_x1;
		int iVar3;

		iVar1 = this.version;
		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar2) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Party._Version_k__BackingField;
		}
		else {
			iVar3 = 0;
		}
		return iVar3 + iVar1 * 0x1eef;
	}

	public static bool get_LocalIsLeader()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		Wardraft_CargoPlane_Party_c *pWVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		undefined8 *puVar9;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *method_01;
		long lVar10;
		undefined8 uVar11;
		ulong uVar12;
		ulong uVar13;
		long lVar14;
		int *piVar15;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar16;
		Wardraft_CargoPlane_PlaneParty_o *pWVar17;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pWVar17,null);
		if ((bVar3) || (bVar3 = Wardraft_CargoPlane_PlaneEvents.get_Online(), !bVar3)) {
			return true;
		}
		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar3) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				pWVar6 = func_0x02600b6c();
			}
			bVar3 = Wardraft_CargoPlane_Party.get_Synced(pWVar6);
			if (!bVar3) {
				return false;
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				pWVar6 = func_0x02600b6c();
			}
			pSVar7 = Wardraft_CargoPlane_Party.get_LeaderUid(pWVar6);
			pSVar8 = Wardraft_Player_PlayerIdentity.get_Uid();
			if (pSVar7 == pSVar8) {
				return true;
			}
			if (pSVar7 == null) {
				return false;
			}
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar7._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar7._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar14 = (long)pSVar7._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar10 = FUN_04b9ca54(0,0,lVar14,0);
				uVar11 = FUN_04b9ca60(lVar14,0);
				uVar12 = FUN_04b9ca6c(uVar11,0);
				if (7 < uVar12) {
					lVar14 = FUN_04b9ca80(uVar11,8,0);
					while( true ) {
						uVar12 = FUN_04b9ca6c(lVar14,0);
						uVar13 = FUN_04b9ca6c(lVar10,0);
						if (uVar12 <= uVar13) {
							return *(long *)((long)puVar1 + lVar14) == *(long *)((long)puVar2 + lVar14);
						}
						uVar12 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar10), *(undefined8 *)((long)puVar2 + lVar10),0);
						if ((uVar12 & 1) != 0) break;
						lVar10 = FUN_04b9ca78(lVar10,8,0);
					}
					return false;
				}
				uVar12 = FUN_04b9ca6c(uVar11,0);
				uVar13 = FUN_04b9ca6c(lVar10,0);
				if (uVar13 < uVar12) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar10) == *(char *)((long)puVar2 + lVar10);
						if (!bVar3) {
							return bVar3;
						}
						lVar10 = FUN_04b9ca78(lVar10,1,0);
						uVar12 = FUN_04b9ca6c(uVar11,0);
						uVar13 = FUN_04b9ca6c(lVar10,0);
					} while (uVar13 < uVar12);
					return bVar3;
				}
			}
			return true;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if (pWVar17 != null) {
			iVar4 = pWVar17.ownLeader;
			iVar5 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
			if (iVar4 == iVar5) {
				return true;
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar17 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
			if (pWVar17 != null) {
				if (pWVar17.ownLeader != 0) {
					return false;
				}
				method_01 = 0x0;
				bVar3 = Wardraft_CargoPlane_PlaneEvents.get_Online(method_01);
				if (!bVar3) {
					return true;
				}
				pWVar16 = Wardraft_CargoPlane_PlaneEvents.Transport;
				if (pWVar16 != null) {
					lVar14 = *(long *)pWVar16;
					uVar12 = (ulong)*(ushort *)(lVar14 + 0x12e);
					if (uVar12 != 0) {
						piVar15 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
								puVar9 = (undefined8 *)(lVar14 + (long)(*piVar15 + 2) * 0x10 + 0x138);
								goto LAB_02cbc754;
							}
							uVar12 = uVar12 - 1;
							piVar15 = piVar15 + 4;
						} while (uVar12 != 0);
					}
					puVar9 = (undefined8 *) func_0x025e35b8(pWVar16,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,2);
		LAB_02cbc754:
					iVar4 = (*(code *)*puVar9)(pWVar16,puVar9[1]);
					pWVar16 = Wardraft_CargoPlane_PlaneEvents.Transport;
					if (pWVar16 != null) {
						lVar14 = *(long *)pWVar16;
						uVar12 = (ulong)*(ushort *)(lVar14 + 0x12e);
						if (uVar12 != 0) {
							piVar15 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
									puVar9 = (undefined8 *)(lVar14 + (long)(*piVar15 + 1) * 0x10 + 0x138);
									goto LAB_02cbc7c4;
								}
								uVar12 = uVar12 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar12 != 0);
						}
						puVar9 = (undefined8 *) func_0x025e35b8(pWVar16,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,1);
		LAB_02cbc7c4:
						iVar5 = (*(code *)*puVar9)(pWVar16,puVar9[1]);
						return iVar4 == iVar5;
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public static bool IsLeaderActor(int actor)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		System_String_o *uid;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *method_01;
		Wardraft_CargoPlane_PlaneParty_o *pWVar3;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pWVar3,null);
		if ((bVar1) || (bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(), !bVar1)) {
			bVar1 = true;
		}
		else {
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Party.get_Synced();
				if (!bVar1) {
					return false;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				uid = Wardraft_CargoPlane_Party.get_LeaderUid();
				method_01 = extraout_x1_03;
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
					method_01 = extraout_x1_04;
				}
				iVar2 = Wardraft_CargoPlane_PlaneParty.ActorOfUid(uid,method_01);
			}
			else {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar3 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
				iVar2 = pWVar3.ownLeader;
			}
			bVar1 = iVar2 == actor;
		}
		return bVar1;
	}

	private static int ActorOfUid(string uid)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_Func_string__int__o *pSVar2;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		pSVar2 = Wardraft_CargoPlane_PlaneParty.UidToActor;
		if (pSVar2 != null) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
				pSVar2 = Wardraft_CargoPlane_PlaneParty.UidToActor;
			}
			iVar1 = (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,uid,pSVar2.method);
			return iVar1;
		}
		return 0;
	}

	private void OnEnable()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneParty._Main_k__BackingField = this;
		pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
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

	private void OnDisable()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_T1__T2__T3__o *__this_00;
		System_Action_int__o *pSVar4;
		System_Action_o *__this_01;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar5;
		System_Func_int__bool__o *__this_02;
		MethodInfo *extraout_x1;
		Wardraft_CargoPlane_PlaneParty_o *x;
		Wardraft_Match_LaserPointer_o *x_00;
		System_Func_int__bool__o *d1;
		Wardraft_Match_Leaderboard_o *x_01;

		__this_00 =  func_0x02600c80(System_Action<int,_PlaneEventCode,_byte[]>_TypeInfo,method);
		System_Action<int,_ByteEnum,_object>.ctor(__this_00,this, (longlong)Method_Wardraft_CargoPlane_PlaneParty_OnReceived__,null);
		Wardraft_CargoPlane_PlaneEvents.remove_Received(__this_00);
		pSVar4 = func_0x02600c80(System_Action<int>_TypeInfo);
		System_Action<int>.ctor(pSVar4,this, (longlong)Method_Wardraft_CargoPlane_PlaneParty_OnJoined__,null);
		Wardraft_CargoPlane_PlaneEvents.remove_PlayerJoined(pSVar4);
		pSVar4 = func_0x02600c80(System_Action<int>_TypeInfo);
		System_Action<int>.ctor(pSVar4,this,(longlong)Method_Wardraft_CargoPlane_PlaneParty_OnLeft__, 0x0);
		Wardraft_CargoPlane_PlaneEvents.remove_PlayerLeft(pSVar4);
		__this_01 = func_0x02600c80(System_Action_TypeInfo);
		System_Action.ctor(__this_01,this, (longlong)Method_Wardraft_CargoPlane_PlaneParty_OnNewSession__);
		Wardraft_CargoPlane_PlaneEvents.remove_NewSession(__this_01);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneParty._Main_k__BackingField = 0x0;
			pWVar5 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
		}
		else {
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_LaserPointer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x_00 = Wardraft_Match_LaserPointer._Shared_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar3 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar3) {
				x_01 = this.board;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x_01,null);
				if (bVar3) {
					System_Collections_Generic_List<object>.Remove(x_00.Panels, this.board,  Method_System_Collections_Generic_List<ILaserPanel>_Remove__);
				}
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			d1 = Wardraft_Match_Leaderboard.Crown;
			__this_02 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
			System_Func<int,_bool>.ctor(__this_02,this, (longlong)Method_Wardraft_CargoPlane_PlaneParty_IsCrowned__,null);
			bVar3 = System_Delegate.op_Equality(d1,__this_02);
			if (!bVar3) {
				return;
			}
			if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = (Wardraft_CargoPlane_PlaneParty_StaticFields *) &Wardraft_Match_Leaderboard.Crown;
			*(System_Func_int__bool__o **)pWVar5 = 0x0;
		}
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)pWVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar2 = '\x01';
				bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar3) {
					*puVar1 = *puVar1 | 1L << ((ulong)pWVar5 >> 0xc & 0x3f);
					cVar2 = ExclusiveMonitorsStatus();
				}
			} while (cVar2 != '\0');
		}
		return;
	}

	private bool IsCrowned(int actor)
	{
		int iVar1;

		if (0 < actor) {
			iVar1 = Wardraft_CargoPlane_PlaneParty.get_LeaderActor(this,(ulong)(uint)actor);
			return iVar1 == actor;
		}
		return false;
	}

	public void Pick(PartyMode mode)
	{
		byte bVar1;
		bool bVar2;
		int iVar3;
		Wardraft_CargoPlane_Party_c *pWVar4;
		Il2CppObject *pIVar5;
		Il2CppObject *arg1;
		System_String_o *pSVar6;
		undefined8 *puVar7;
		Wardraft_CargoPlane_PlaneParty_c *pWVar8;
		MethodInfo *pMVar9;
		long lVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar14;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar15;
		float fVar16;
		int aiStack_44 [3];

		pIVar5 = (ulong)mode;
		pWVar8 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			pWVar8 = func_0x02600b6c();
		}
		bVar2 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(pWVar8);
		if (!bVar2) {
			return;
		}
		pWVar8 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			pWVar8 = func_0x02600b6c();
		}
		bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar8);
		if (bVar2) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				pWVar4 = func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_Party.get_LocalIsLeader(pWVar4);
			if (bVar2) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_Party.Transport != null) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_Party.ModeLocked(mode,&stack0xffffffffffffffdc,method);
					if (bVar2) {
						pIVar5 =  func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,&stack0xffffffffffffffd8);
						arg1 =  func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,&stack0xffffffffffffffcc);
						pSVar6 = System_String.Format("[Party] mode pick {0} refused: the party plays {1}",pIVar5,arg1);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(pSVar6);
					}
					else {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_CargoPlane_Party.pendingPick = (uint)mode;
						fVar16 = UnityEngine_Time.get_unscaledTime();
						pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
						Wardraft_CargoPlane_Party.pendingPickAt = fVar16;
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
						}
						if ((uint)pWVar4.static_fields._Mode_k__BackingField != (uint)mode) {
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
							Wardraft_CargoPlane_Party._Mode_k__BackingField = mode;
							Wardraft_CargoPlane_Party.RecomputeMatch(pWVar4);
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar3 = Wardraft_CargoPlane_Party._Version_k__BackingField;
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
							Wardraft_CargoPlane_Party._Version_k__BackingField = iVar3 + 1;
						}
						if ((pWVar4._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar4 = Wardraft_CargoPlane_Party_TypeInfo;
						}
						pWVar14 = pWVar4.static_fields.Transport;
						pSVar6 = Wardraft_Player_PlayerIdentity.get_Uid();
						lVar10 = *(long *)pWVar14;
						uVar12 = (ulong)*(ushort *)(lVar10 + 0x12e);
						if (uVar12 != 0) {
							piVar13 = (int *)(*(long *)(lVar10 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar13 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
									puVar7 = (undefined8 *)(lVar10 + (long)(*piVar13 + 6) * 0x10 + 0x138);
									goto LAB_02cb5f10;
								}
								uVar12 = uVar12 - 1;
								piVar13 = piVar13 + 4;
							} while (uVar12 != 0);
						}
						puVar7 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPartyTransport_TypeInfo,6);
		LAB_02cb5f10:
						(*(code *)*puVar7)(pWVar14,pSVar6,pIVar5,puVar7[1]);
					}
				}
			}
			return;
		}
		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (!bVar2) {
			this.ownMode = mode;
			this.version = this.version + 1;
			lVar10 = func_0x02600adc(byte___TypeInfo,1);
			*(byte *)(lVar10 + 0x20) = mode;
			pWVar8 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar8 = func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_PlaneParty.MasterActor(pWVar8);
			pMVar9 = 0xc2;
			bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar9);
			pMVar9 = Method_System_Array_Empty<byte>__;
			if (!bVar2) {
				return;
			}
			pWVar15 = Wardraft_CargoPlane_PlaneEvents.Transport;
			if (lVar10 == 0) {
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
				lVar10 = **(long **)(lVar10 + 0xb8);
			}
			lVar11 = *(long *)pWVar15;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar13 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
						puVar7 = (undefined8 *)(lVar11 + (long)(*piVar13 + 4) * 0x10 + 0x138);
						goto LAB_02cbd2d8;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(pWVar15,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
			(*(code *)*puVar7)(pWVar15,0xc2,lVar10,iVar3,puVar7[1]);
			return;
		}
		iVar3 = this.ownLeader;
		if (iVar3 == 0) {
			iVar3 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
		}
		if (this.ownLeader == iVar3) {
			bVar1 = this.ownMode;
			this.ownLeader = iVar3;
			this.ownMode = mode;
			if (bVar1 == mode) goto LAB_02ccee34;
		}
		else {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Combat_PlayerNames.Of(iVar3);
			aiStack_44[0] = iVar3;
			pIVar5 = func_0x02600b74(int_TypeInfo,aiStack_44);
			pSVar6 = System_String.Format("[Plane] Plane leader: {0} (#{1}).",pSVar6,pIVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar6);
			this.ownLeader = iVar3;
			this.ownMode = mode;
		}
		this.version = this.version + 1;
		LAB_02ccee34:
		Wardraft_CargoPlane_PlaneParty.Broadcast(this,0,pIVar5);
		return;
	}

	public bool TryPick(PartyMode mode, out string why)
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *pWVar2;
		MethodInfo *method_00;
		System_String_o **ppSVar3;
		System_String_o *pSVar4;
		byte abStack_34 [4];

		method_00 = why;
		abStack_34[0] = 0;
		*why = "";
		func_0x026009b8(why,"");
		pWVar2 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			pWVar2 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_LocalIsLeader(pWVar2);
		if (bVar1) {
			pWVar2 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar2 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar2);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar1 = Wardraft_CargoPlane_Party.ModeLocked(mode,abStack_34);
				if (bVar1) {
					ppSVar3 = &"YOUR PARTY IS IN A MATCH - THEY MUST COME BACK FIRST";
					goto LAB_02ccf024;
				}
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneParty.LastPickRefusal = "";
			func_0x026009b8();
			Wardraft_CargoPlane_PlaneParty.Pick(this,mode,method_00);
			bVar1 = true;
		}
		else {
			ppSVar3 = &"ONLY THE LEADER PICKS THE MODE";
		LAB_02ccf024:
			*why = *ppSVar3;
			func_0x026009b8(why,*ppSVar3);
			pSVar4 = *why;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_CargoPlane_PlaneParty.LastPickRefusal;
			*ppSVar3 = pSVar4;
			func_0x026009b8(ppSVar3,pSVar4);
			bVar1 = false;
		}
		return bVar1;
	}

	private static int MasterActor()
	{
		int iVar1;
		undefined8 *puVar2;
		long lVar3;
		ulong uVar4;
		int *piVar5;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar6;

		pWVar6 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if (pWVar6 == null) {
			return 0;
		}
		lVar3 = *(long *)pWVar6;
		uVar4 = (ulong)*(ushort *)(lVar3 + 0x12e);
		if (uVar4 != 0) {
			piVar5 = (int *)(*(long *)(lVar3 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar5 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
					puVar2 = (undefined8 *)(lVar3 + (long)(*piVar5 + 2) * 0x10 + 0x138);
					goto LAB_02ccef0c;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pWVar6,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,2);
		LAB_02ccef0c:
		iVar1 = (*(code *)*puVar2)(pWVar6,puVar2[1]);
		return iVar1;
	}

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		byte bVar3;
		int iVar4;
		undefined8 *puVar5;
		Wardraft_CargoPlane_RampDoor_c *method_00;
		System_String_o *pSVar6;
		Wardraft_CargoPlane_PlaneParty_c *method_01;
		System_Text_Encoding_o *pSVar7;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_01;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Wardraft_CargoPlane_RampDoor_o *pWVar12;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar13;
		float fVar14;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if ((this.wasOnline != bVar1) && (this.wasOnline = bVar1, !bVar1)) {
			iVar4 = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
			this.ownLeader = iVar4;
			this.version = this.version + 1;
		}
		if (this.wasMaster != bVar2) {
			this.wasMaster = bVar2;
			this.nextPoll = 0.0;
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (bVar2) {
				pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
				method_00 = Wardraft_CargoPlane_RampDoor_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
				}
				bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
				if (bVar1) {
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pWVar12,null);
					if (bVar1) {
						if (pWVar12 == null) goto LAB_02ccf360;
						if (pWVar12.open == false) {
							bVar1 = false;
						}
						else {
							if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar1 = Wardraft_CargoPlane_Party.get_Synced();
							if (bVar1) {
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pSVar6 = Wardraft_CargoPlane_Party.get_LeaderUid();
								pMVar8 = extraout_x1;
								if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
									pMVar8 = extraout_x1_00;
								}
								iVar4 = Wardraft_CargoPlane_PlaneParty.ActorOfUid(pSVar6,pMVar8);
								bVar1 = iVar4 == 0;
							}
							else {
								bVar1 = false;
							}
						}
					}
					else {
						bVar1 = false;
					}
				}
				else {
					bVar1 = false;
				}
				if (this == null) {
		LAB_02ccf360:
					ThrowNullReferenceException();
				}
			}
			else {
				bVar1 = false;
			}
			this.autoOpened = bVar1;
		}
		fVar14 = UnityEngine_Time.get_unscaledTime();
		if (fVar14 < this.nextPoll) {
			return;
		}
		fVar14 = UnityEngine_Time.get_unscaledTime();
		this.nextPoll = fVar14 + 0.5;
		Wardraft_CargoPlane_PlaneParty.RefreshMembers(this,method_02);
		if (!bVar2) {
			return;
		}
		method_01 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_01 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_01);
		if (bVar1) {
			Wardraft_CargoPlane_PlaneParty.AutoRamp(this,method_03);
		}
		else {
			Wardraft_CargoPlane_PlaneParty.Validate(this,method_03);
		}
		bVar1 = System_String.IsNullOrEmpty(this.ownMatchSession);
		if ((!bVar1) || (this._FirstJumpMs_k__BackingField != 0)) {
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar12 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pWVar12,null);
			pMVar8 = method_04;
			if (bVar1) {
				if ((pWVar12.open == false) && (bVar1 = Wardraft_CargoPlane_RampDoor.get_Moving(pWVar12,method_04), pMVar8 = extraout_x1_01, !bVar1)) goto LAB_02ccf850;
			}
			bVar3 = Wardraft_CargoPlane_PlaneParty.get_Mode(this,pMVar8);
			if (bVar3 == 0) {
		LAB_02ccf850:
				this.ownMatchSession = "";
				func_0x026009b8(&this.ownMatchSession);
				this.ownMatchMode = 0;
				this._FirstJumpMs_k__BackingField = 0;
				this.version = this.version + 1;
				bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
				if (!bVar1) {
					return;
				}
				pSVar7 = System_Text_Encoding.get_ASCII();
				if (pSVar7 != null) {
					pSVar6 = "";
					if (this.ownMatchSession != null) {
						pSVar6 = this.ownMatchSession;
					}
					__this_00 =  (**(code **)(*(long *)pSVar7 + 600)) (pSVar7,pSVar6,*(undefined8 *)(*(long *)pSVar7 + 0x260));
					if ((__this_00 != null) && (array =  func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
						array[0x20] = (System_Array_o)this.ownMatchMode;
						__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
						if (__this_01 != null) {
							System_Array.CopyTo(__this_01,array,1);
							System_Array.CopyTo(__this_00,array,5);
							pMVar8 = 0xc5;
							bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar8);
							pMVar8 = Method_System_Array_Empty<byte>__;
							if (!bVar1) {
								return;
							}
							pWVar13 = Wardraft_CargoPlane_PlaneEvents.Transport;
							if (array == null) {
								lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
								if (lVar9 == 0) {
									func_0x025e3510(Method_System_Array_Empty<byte>__);
									lVar9 = *(long *)(pMVar8 + 0x38);
								}
								lVar9 = *(long *)(lVar9 + 0x10);
								if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
									lVar9 = func_0x025e34b4();
								}
								if (*(int *)(lVar9 + 0xe0) == 0) {
									func_0x02600b6c();
								}
								lVar9 = *(long *)(*(long *)(pMVar8 + 0x38) + 0x10);
								if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
									lVar9 = func_0x025e34b4();
								}
								array = **(undefined8 **)(lVar9 + 0xb8);
							}
							lVar9 = *(long *)pWVar13;
							uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
							if (uVar10 != 0) {
								piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
								do {
									if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
										puVar5 = (undefined8 *)(lVar9 + (long)(*piVar11 + 4) * 0x10 + 0x138);
										goto LAB_02cbd2d8;
									}
									uVar10 = uVar10 - 1;
									piVar11 = piVar11 + 4;
								} while (uVar10 != 0);
							}
							puVar5 = (undefined8 *) func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
							(*(code *)*puVar5)(pWVar13,0xc5,array,0,puVar5[1]);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void AutoRamp()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Wardraft_CargoPlane_RampDoor_o *__this_00;
		Wardraft_CargoPlane_PartyMember_o *pWStack_28;

		pWStack_28 = 0x0;
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_RampDoor_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_Synced();
			if (!bVar1) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_28);
			method_00 = extraout_x1_03;
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_04;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_00 = extraout_x1_06;
				}
				if (Wardraft_CargoPlane_Party._MatchMode_k__BackingField != 0) {
					if (__this_00 != null) {
						if (__this_00.open != false) {
							return;
						}
						bVar1 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_00,method_00);
						if (bVar1) {
							return;
						}
						Wardraft_CargoPlane_RampDoor.AutoSet(__this_00,true,method_01);
						this.autoOpened = true;
						return;
					}
					goto LAB_02ccf654;
				}
			}
			if (this.autoOpened != false) {
				if (__this_00 == null) {
		LAB_02ccf654:
					ThrowNullReferenceException();
				}
				bVar1 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_00,method_00);
				if (!bVar1) {
					Wardraft_CargoPlane_RampDoor.AutoSet(__this_00,false,method_01);
					this.autoOpened = false;
				}
			}
		}
		return;
	}

	public static bool get_PartyPlaying()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		Wardraft_CargoPlane_PartyMember_o *pWStack_18;

		pWStack_18 = 0x0;
		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_18);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				return Wardraft_CargoPlane_Party._MatchMode_k__BackingField != 0;
			}
		}
		return false;
	}

	public static string RampInfo()
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		Wardraft_CargoPlane_PlaneParty_c *pWVar4;
		Wardraft_CargoPlane_RampDoor_c *method_00;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *pMVar7;
		System_String_o **ppSVar8;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar9;
		System_String_o *pSVar10;
		Wardraft_CargoPlane_RampDoor_o *x;
		Wardraft_CargoPlane_PlaneParty_o *pWVar11;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField = 0;
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar4);
		if (!bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_Destinations.get_Current();
			if (iVar3 == 0) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PubTarget);
				if (!bVar1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Destinations.PubTargetCode;
					bVar2 = Wardraft_CargoPlane_Destinations.PubTargetMode;
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = System_String.op_Equality(pSVar10,Wardraft_CargoPlane_PlaneParty. pubSignCode);
					if (bVar1) {
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
						}
						pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
						if (pWVar9.pubSignMode == bVar2) {
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
								pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
							}
							if (pWVar9.pubSign != null) {
								if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
								}
								goto LAB_02ccfca4;
							}
						}
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
					}
					ppSVar8 = &Wardraft_CargoPlane_PlaneParty.pubSignCode;
					*ppSVar8 = pSVar10;
					func_0x026009b8(ppSVar8,pSVar10);
					Wardraft_CargoPlane_PlaneParty.pubSignMode = bVar2;
					bVar1 = System_String.IsNullOrEmpty(pSVar10);
					pSVar5 = "PUB";
					if (!bVar1) {
						pSVar5 = System_String.Concat("PUB: ",pSVar10);
					}
					pSVar10 = Wardraft_CargoPlane_PartyRules.ModeName(bVar2);
					pSVar10 = System_String.Concat(pSVar5,"  -  ",pSVar10,"\nJUMP TO JOIN");
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
					}
					ppSVar8 = &Wardraft_CargoPlane_PlaneParty.pubSign;
					*ppSVar8 = pSVar10;
					func_0x026009b8(ppSVar8,pSVar10);
		LAB_02ccfca4:
					return Wardraft_CargoPlane_PlaneParty.pubSign;
				}
			}
		}
		pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			pWVar4 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting(pWVar4);
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField = 1;
			ppSVar8 = &"RECONNECTING TO PARTY\nPLEASE WAIT";
		}
		else {
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			x = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			method_00 = Wardraft_CargoPlane_RampDoor_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_PartyPlaying(method_00);
			if (bVar1) {
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (x == null) goto code_r0x02cca520;
					bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
					if (((bVar1) || (x.confirmed != false)) && (x.open != false)) {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar5 = Wardraft_CargoPlane_PartyRules.ModeName(Wardraft_CargoPlane_Party. _MatchMode_k__BackingField);
						pSVar10 = "\nYOUR PARTY IS PLAYING  -  JUMP TO JOIN";
						if ((pSVar5 == null) || (pSVar5._stringLength == 0)) {
							bVar1 = true;
						}
						else {
							bVar1 = false;
						}
						if ((pSVar10 == null) || (pSVar10._stringLength == 0)) {
							pSVar10 = pSVar5;
							if (bVar1) {
								pSVar10 = string.Empty;
							}
						}
						else if (!bVar1) {
							iVar3 = pSVar5._stringLength;
							pSVar6 = func_0x026167fc(pSVar10._stringLength + iVar3);
							FUN_049b0c54(pSVar6,0,pSVar5);
							FUN_049b0c54(pSVar6,iVar3,pSVar10);
							pSVar10 = pSVar6;
						}
						return pSVar10;
					}
				}
			}
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (bVar1) {
				if (x == null) goto code_r0x02cca520;
				if (x.open != false) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pWVar11 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(pWVar11,null);
					if (!bVar1) {
						pMVar7 = extraout_x1;
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_00;
						}
						if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
							pMVar7 = extraout_x1_02;
						}
						pWVar11 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
						if (pWVar11 == null) {
		code_r0x02cca520:
							ThrowNullReferenceException();
						}
						bVar2 = Wardraft_CargoPlane_PlaneParty.get_Mode(pWVar11,pMVar7);
						if (bVar2 != 0) {
							pMVar7 = extraout_x1_03;
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar7 = extraout_x1_04;
							}
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
								pMVar7 = extraout_x1_06;
							}
							pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
							Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField = 2;
							if ((pWVar4._2).cctor_finished == 0) {
								func_0x02600b6c();
								pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
								pMVar7 = extraout_x1_08;
							}
							pWVar11 = pWVar4.static_fields._Main_k__BackingField;
							if (pWVar11 == null) goto code_r0x02cca520;
							bVar2 = Wardraft_CargoPlane_PlaneParty.get_Mode(pWVar11,pMVar7);
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
							if (pWVar9.selSign != null) {
								if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
								}
								if (pWVar9.selSignMode == bVar2) {
									if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									goto LAB_02ccfe60;
								}
							}
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_CargoPlane_PlaneParty.selSignMode = bVar2;
							pSVar10 = Wardraft_CargoPlane_PartyRules.ModeName(bVar2);
							pSVar10 = System_String.Concat(pSVar10," SELECTED\nJUMP WHEN READY");
							ppSVar8 = &Wardraft_CargoPlane_PlaneParty.selSign;
							*ppSVar8 = pSVar10;
							func_0x026009b8(ppSVar8,pSVar10);
		LAB_02ccfe60:
							return Wardraft_CargoPlane_PlaneParty.selSign;
						}
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField = 1;
					ppSVar8 = &"NO GAME MODE SELECTED\nSELECT ONE ON THE TABLET TO JUMP";
					goto code_r0x02cca50c;
				}
			}
			ppSVar8 = &"";
		}
		code_r0x02cca50c:
		return *ppSVar8;
	}

	public static bool get_PartyReconnecting()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *method_00;

		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_Synced();
			bVar1 = !bVar1;
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	[CompilerGenerated]
	public static PlaneParty.SignTint get_RampInfoTint()
	{
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_RampInfoTint(PlaneParty.SignTint value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField = value;
		return;
	}

	public static string ModeSelectedSign(PartyMode mode)
	{
		System_String_o *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar2;
		System_String_o **ppSVar3;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
			method = extraout_x1_00;
		}
		pWVar2 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
		if (pWVar2.selSign != null) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
				pWVar2 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
				method = extraout_x1_01;
			}
			if (pWVar2.selSignMode == mode) {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
				}
				goto LAB_02ccfe60;
			}
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		Wardraft_CargoPlane_PlaneParty.selSignMode = mode;
		pSVar1 = Wardraft_CargoPlane_PartyRules.ModeName(mode);
		pSVar1 = System_String.Concat(pSVar1," SELECTED\nJUMP WHEN READY");
		ppSVar3 = &Wardraft_CargoPlane_PlaneParty.selSign;
		*ppSVar3 = pSVar1;
		func_0x026009b8(ppSVar3,pSVar1);
		LAB_02ccfe60:
		return Wardraft_CargoPlane_PlaneParty.selSign;
	}

	private static string PubSign(string code, PartyMode mode)
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_String_o *str2;
		System_String_o *pSVar3;
		Wardraft_CargoPlane_PlaneParty_StaticFields *pWVar4;

		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.op_Equality(code,Wardraft_CargoPlane_PlaneParty.pubSignCode);
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
			}
			pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
			if (pWVar4.pubSignMode == mode) {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
					pWVar4 = Wardraft_CargoPlane_PlaneParty_TypeInfo.static_fields;
				}
				if (pWVar4.pubSign != null) {
					if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
					}
					goto LAB_02ccfca4;
				}
			}
		}
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
		}
		ppSVar2 = &Wardraft_CargoPlane_PlaneParty.pubSignCode;
		*ppSVar2 = code;
		func_0x026009b8(ppSVar2,code);
		Wardraft_CargoPlane_PlaneParty.pubSignMode = mode;
		bVar1 = System_String.IsNullOrEmpty(code);
		pSVar3 = "PUB";
		if (!bVar1) {
			pSVar3 = System_String.Concat("PUB: ",code);
		}
		str2 = Wardraft_CargoPlane_PartyRules.ModeName(mode);
		pSVar3 = System_String.Concat(pSVar3,"  -  ",str2,"\nJUMP TO JOIN");
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo);
		}
		ppSVar2 = &Wardraft_CargoPlane_PlaneParty.pubSign;
		*ppSVar2 = pSVar3;
		func_0x026009b8(ppSVar2,pSVar3);
		LAB_02ccfca4:
		return Wardraft_CargoPlane_PlaneParty.pubSign;
	}

	public string get_MatchSession()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *extraout_x1;
		System_String_o **ppSVar2;

		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
		}
		else {
			ppSVar2 = &this.ownMatchSession;
		}
		return *ppSVar2;
	}

	public PartyMode get_MatchMode()
	{
		bool bVar1;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		MethodInfo *extraout_x1;
		byte *pbVar2;

		method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			method_00 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneParty_TypeInfo,method);
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pbVar2 = &Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
		}
		else {
			pbVar2 = &this.ownMatchMode;
		}
		return *pbVar2;
	}

	[CompilerGenerated]
	public int get_FirstJumpMs()
	{
		return this._FirstJumpMs_k__BackingField;
	}

	[CompilerGenerated]
	private void set_FirstJumpMs(int value)
	{
		this._FirstJumpMs_k__BackingField = value;
		return;
	}

	private void OnNewSession()
	{
		bool bVar1;
		System_Collections_Generic_List_int__o *pSVar2;

		this.ownLeader = 0;
		this.ownMode = 0;
		this.ownMatchSession = "";
		func_0x026009b8(&this.ownMatchSession);
		pSVar2 = this.Members;
		this.ownMatchMode = 0;
		this._FirstJumpMs_k__BackingField = 0;
		if (pSVar2 != null) {
			pSVar2._size = 0;
			pSVar2._version = pSVar2._version + 1;
			this.wasMaster = false;
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			this.wasOnline = bVar1;
			this.nextPoll = 0.0;
			this.version = this.version + 1;
			return;
		}
		ThrowNullReferenceException();
	}

	public void ClaimMatch(PartyMode mode, string session)
	{
		bool bVar1;
		int iVar2;
		undefined8 *puVar3;
		MethodInfo *pMVar4;
		Wardraft_CargoPlane_PlaneParty_c *pWVar5;
		Il2CppObject *arg0;
		System_Text_Encoding_o *pSVar6;
		System_Array_o *pSVar7;
		System_Array_o *array;
		System_Byte_array *__this_00;
		MethodInfo *pMVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		System_String_o *pSVar12;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar13;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar14;
		byte abStack_44 [12];

		bVar1 = System_String.IsNullOrEmpty(session);
		if (bVar1) {
			return;
		}
		pWVar5 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			pWVar5 = func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar5);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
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
					pWVar14 = Wardraft_CargoPlane_Party.Transport;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					lVar9 = *(long *)pWVar14;
					pSVar12 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
								puVar3 = (undefined8 *)(lVar9 + (long)(*piVar11 + 7) * 0x10 + 0x138);
								goto LAB_02cb62fc;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					puVar3 = (undefined8 *) func_0x025e35b8(pWVar14,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb62fc:
					(*(code *)*puVar3)(pWVar14,pSVar12,session,mode,puVar3[1]);
					return;
				}
			}
			return;
		}
		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (bVar1) {
			bVar1 = System_String.IsNullOrEmpty(this.ownMatchSession);
			if ((bVar1) || (this.ownMatchMode != mode)) {
				this.ownMatchSession = session;
				func_0x026009b8(&this.ownMatchSession,session);
				this.ownMatchMode = mode;
				this.version = this.version + 1;
				abStack_44[0] = mode;
				arg0 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_44);
				pSVar12 = System_String.Format("[Plane] Party match: {0} '{1}'.",arg0,session);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar12);
				Wardraft_CargoPlane_PlaneParty.BroadcastMatch(this,0,session);
				return;
			}
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if (!bVar1) {
				return;
			}
			pSVar6 = System_Text_Encoding.get_ASCII();
			if (pSVar6 != null) {
				pSVar12 = "";
				if (this.ownMatchSession != null) {
					pSVar12 = this.ownMatchSession;
				}
				pSVar7 =  (**(code **)(*(long *)pSVar6 + 600)) (pSVar6,pSVar12,*(undefined8 *)(*(long *)pSVar6 + 0x260));
				if ((pSVar7 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(pSVar7 + 0x18) + 5), array != null)) {
					array[0x20] = (System_Array_o)this.ownMatchMode;
					__this_00 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
					if (__this_00 != null) {
						System_Array.CopyTo(__this_00,array,1);
						System_Array.CopyTo(pSVar7,array,5);
						iVar2 = 0;
						pMVar8 = 0xc5;
						goto Wardraft_CargoPlane_PlaneEvents__Send;
					}
				}
			}
			ThrowNullReferenceException();
		}
		pSVar6 = System_Text_Encoding.get_ASCII();
		if (pSVar6 != null) {
			pSVar7 =  (**(code **)(*(long *)pSVar6 + 600)) (pSVar6,session,*(undefined8 *)(*(long *)pSVar6 + 0x260));
			if ((pSVar7 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(pSVar7 + 0x18) + 1), array != null)) {
				array[0x20] = (System_Array_o)mode;
				System_Array.CopyTo(pSVar7,array,1);
				pWVar5 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					pWVar5 = func_0x02600b6c();
				}
				iVar2 = Wardraft_CargoPlane_PlaneParty.MasterActor(pWVar5);
				pMVar8 = 0xc4;
		Wardraft_CargoPlane_PlaneEvents__Send:
				pMVar4 = pMVar8;
				bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
				pMVar4 = Method_System_Array_Empty<byte>__;
				if (!bVar1) {
					return;
				}
				pWVar13 = Wardraft_CargoPlane_PlaneEvents.Transport;
				if (array == null) {
					lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
					if (lVar9 == 0) {
						func_0x025e3510(Method_System_Array_Empty<byte>__);
						lVar9 = *(long *)(pMVar4 + 0x38);
					}
					lVar9 = *(long *)(lVar9 + 0x10);
					if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
						lVar9 = func_0x025e34b4();
					}
					if (*(int *)(lVar9 + 0xe0) == 0) {
						func_0x02600b6c();
					}
					lVar9 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
					if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
						lVar9 = func_0x025e34b4();
					}
					array = **(undefined8 **)(lVar9 + 0xb8);
				}
				lVar9 = *(long *)pWVar13;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar11 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
							puVar3 = (undefined8 *)(lVar9 + (long)(*piVar11 + 4) * 0x10 + 0x138);
							goto LAB_02cbd2d8;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar3 = (undefined8 *)func_0x025e35b8(pWVar13,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
				(*(code *)*puVar3)(pWVar13,pMVar8,array,iVar2,puVar3[1]);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void ReportJump()
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		MethodInfo *pMVar4;
		undefined8 *puVar5;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		System_Text_Encoding_o *pSVar6;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar7;
		long lVar8;
		ulong uVar9;
		int *piVar10;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar11;

		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (!bVar2) {
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar3 = Wardraft_CargoPlane_PlaneParty.MasterActor(method_00);
			pMVar7 = 0xc6;
			array = 0x0;
		Wardraft_CargoPlane_PlaneEvents__Send:
			pMVar4 = pMVar7;
			bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
			pMVar4 = Method_System_Array_Empty<byte>__;
			if (!bVar2) {
				return;
			}
			pWVar11 = Wardraft_CargoPlane_PlaneEvents.Transport;
			if (array == null) {
				lVar8 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
				if (lVar8 == 0) {
					func_0x025e3510(Method_System_Array_Empty<byte>__);
					lVar8 = *(long *)(pMVar4 + 0x38);
				}
				lVar8 = *(long *)(lVar8 + 0x10);
				if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
					lVar8 = func_0x025e34b4();
				}
				if (*(int *)(lVar8 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar8 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
				if ((*(byte *)(lVar8 + 0x135) & 1) == 0) {
					lVar8 = func_0x025e34b4();
				}
				array = **(undefined8 **)(lVar8 + 0xb8);
			}
			lVar8 = *(long *)pWVar11;
			uVar9 = (ulong)*(ushort *)(lVar8 + 0x12e);
			if (uVar9 != 0) {
				piVar10 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar10 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
						puVar5 = (undefined8 *)(lVar8 + (long)(*piVar10 + 4) * 0x10 + 0x138);
						goto LAB_02cbd2d8;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			puVar5 = (undefined8 *)func_0x025e35b8(pWVar11,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
			(*(code *)*puVar5)(pWVar11,pMVar7,array,iVar3,puVar5[1]);
			return;
		}
		if (this._FirstJumpMs_k__BackingField != 0) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		if (iVar3 == 0) {
			iVar3 = 1;
		}
		this._FirstJumpMs_k__BackingField = iVar3;
		this.version = this.version + 1;
		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		if (!bVar2) {
			return;
		}
		pSVar6 = System_Text_Encoding.get_ASCII();
		if (pSVar6 != null) {
			pSVar1 = "";
			if (this.ownMatchSession != null) {
				pSVar1 = this.ownMatchSession;
			}
			__this_00 =  (**(code **)(*(long *)pSVar6 + 600)) (pSVar6,pSVar1,*(undefined8 *)(*(long *)pSVar6 + 0x260));
			if ((__this_00 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
				array[0x20] = (System_Array_o)this.ownMatchMode;
				__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
				if (__this_01 != null) {
					System_Array.CopyTo(__this_01,array,1);
					System_Array.CopyTo(__this_00,array,5);
					iVar3 = 0;
					pMVar7 = 0xc5;
					goto Wardraft_CargoPlane_PlaneEvents__Send;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnClaim(PartyMode mode, string session)
	{
		bool bVar1;
		undefined8 *puVar2;
		Il2CppObject *arg0;
		System_String_o *pSVar3;
		System_Text_Encoding_o *pSVar4;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar9;
		byte abStack_44 [4];

		bVar1 = System_String.IsNullOrEmpty(this.ownMatchSession);
		if ((bVar1) || (this.ownMatchMode != mode)) {
			this.ownMatchSession = session;
			func_0x026009b8(&this.ownMatchSession,session);
			this.ownMatchMode = mode;
			this.version = this.version + 1;
			abStack_44[0] = mode;
			arg0 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,abStack_44);
			pSVar3 = System_String.Format("[Plane] Party match: {0} '{1}'.",arg0,session);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar3);
			Wardraft_CargoPlane_PlaneParty.BroadcastMatch(this,0,session);
			return;
		}
		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		if (!bVar1) {
			return;
		}
		pSVar4 = System_Text_Encoding.get_ASCII();
		if (pSVar4 != null) {
			pSVar3 = "";
			if (this.ownMatchSession != null) {
				pSVar3 = this.ownMatchSession;
			}
			__this_00 =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,pSVar3,*(undefined8 *)(*(long *)pSVar4 + 0x260));
			if ((__this_00 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
				array[0x20] = (System_Array_o)this.ownMatchMode;
				__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
				if (__this_01 != null) {
					System_Array.CopyTo(__this_01,array,1);
					System_Array.CopyTo(__this_00,array,5);
					pMVar5 = 0xc5;
					bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar5);
					pMVar5 = Method_System_Array_Empty<byte>__;
					if (!bVar1) {
						return;
					}
					pWVar9 = Wardraft_CargoPlane_PlaneEvents.Transport;
					if (array == null) {
						lVar6 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
						if (lVar6 == 0) {
							func_0x025e3510(Method_System_Array_Empty<byte>__);
							lVar6 = *(long *)(pMVar5 + 0x38);
						}
						lVar6 = *(long *)(lVar6 + 0x10);
						if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
							lVar6 = func_0x025e34b4();
						}
						if (*(int *)(lVar6 + 0xe0) == 0) {
							func_0x02600b6c();
						}
						lVar6 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
						if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
							lVar6 = func_0x025e34b4();
						}
						array = **(undefined8 **)(lVar6 + 0xb8);
					}
					lVar6 = *(long *)pWVar9;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar8 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
								puVar2 = (undefined8 *)(lVar6 + (long)(*piVar8 + 4) * 0x10 + 0x138);
								goto LAB_02cbd2d8;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar2 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
					(*(code *)*puVar2)(pWVar9,0xc5,array,0,puVar2[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void OnJumped()
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		undefined8 *puVar4;
		System_Text_Encoding_o *pSVar5;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar10;

		if (this._FirstJumpMs_k__BackingField != 0) {
			return;
		}
		iVar3 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
		if (iVar3 == 0) {
			iVar3 = 1;
		}
		this._FirstJumpMs_k__BackingField = iVar3;
		this.version = this.version + 1;
		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		if (!bVar2) {
			return;
		}
		pSVar5 = System_Text_Encoding.get_ASCII();
		if (pSVar5 != null) {
			pSVar1 = "";
			if (this.ownMatchSession != null) {
				pSVar1 = this.ownMatchSession;
			}
			__this_00 =  (**(code **)(*(long *)pSVar5 + 600)) (pSVar5,pSVar1,*(undefined8 *)(*(long *)pSVar5 + 0x260));
			if ((__this_00 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
				array[0x20] = (System_Array_o)this.ownMatchMode;
				__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
				if (__this_01 != null) {
					System_Array.CopyTo(__this_01,array,1);
					System_Array.CopyTo(__this_00,array,5);
					pMVar6 = 0xc5;
					bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar6);
					pMVar6 = Method_System_Array_Empty<byte>__;
					if (!bVar2) {
						return;
					}
					pWVar10 = Wardraft_CargoPlane_PlaneEvents.Transport;
					if (array == null) {
						lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
						if (lVar7 == 0) {
							func_0x025e3510(Method_System_Array_Empty<byte>__);
							lVar7 = *(long *)(pMVar6 + 0x38);
						}
						lVar7 = *(long *)(lVar7 + 0x10);
						if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
							lVar7 = func_0x025e34b4();
						}
						if (*(int *)(lVar7 + 0xe0) == 0) {
							func_0x02600b6c();
						}
						lVar7 = *(long *)(*(long *)(pMVar6 + 0x38) + 0x10);
						if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
							lVar7 = func_0x025e34b4();
						}
						array = **(undefined8 **)(lVar7 + 0xb8);
					}
					lVar7 = *(long *)pWVar10;
					uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
					if (uVar8 != 0) {
						piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar9 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
								puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
								goto LAB_02cbd2d8;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					puVar4 = (undefined8 *) func_0x025e35b8(pWVar10,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
					(*(code *)*puVar4)(pWVar10,0xc5,array,0,puVar4[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void ValidateMatch()
	{
		System_String_o *pSVar1;
		bool bVar2;
		byte bVar3;
		undefined8 *puVar4;
		System_Text_Encoding_o *pSVar5;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar6;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar10;
		Wardraft_CargoPlane_RampDoor_o *__this_02;

		bVar2 = System_String.IsNullOrEmpty(this.ownMatchSession);
		if ((!bVar2) || (this._FirstJumpMs_k__BackingField != 0)) {
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_RampDoor_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 = Wardraft_CargoPlane_RampDoor._Main_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(__this_02,null);
			pMVar6 = method_00;
			if (bVar2) {
				if ((__this_02.open == false) && (bVar2 = Wardraft_CargoPlane_RampDoor.get_Moving(__this_02,method_00), pMVar6 = extraout_x1, !bVar2)) goto LAB_02ccf850;
			}
			bVar3 = Wardraft_CargoPlane_PlaneParty.get_Mode(this,pMVar6);
			if (bVar3 == 0) {
		LAB_02ccf850:
				this.ownMatchSession = "";
				func_0x026009b8(&this.ownMatchSession);
				this.ownMatchMode = 0;
				this._FirstJumpMs_k__BackingField = 0;
				this.version = this.version + 1;
				bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
				if (!bVar2) {
					return;
				}
				pSVar5 = System_Text_Encoding.get_ASCII();
				if (pSVar5 != null) {
					pSVar1 = "";
					if (this.ownMatchSession != null) {
						pSVar1 = this.ownMatchSession;
					}
					__this_00 =  (**(code **)(*(long *)pSVar5 + 600)) (pSVar5,pSVar1,*(undefined8 *)(*(long *)pSVar5 + 0x260));
					if ((__this_00 != null) && (array =  func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
						array[0x20] = (System_Array_o)this.ownMatchMode;
						__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
						if (__this_01 != null) {
							System_Array.CopyTo(__this_01,array,1);
							System_Array.CopyTo(__this_00,array,5);
							pMVar6 = 0xc5;
							bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar6);
							pMVar6 = Method_System_Array_Empty<byte>__;
							if (!bVar2) {
								return;
							}
							pWVar10 = Wardraft_CargoPlane_PlaneEvents.Transport;
							if (array == null) {
								lVar7 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
								if (lVar7 == 0) {
									func_0x025e3510(Method_System_Array_Empty<byte>__);
									lVar7 = *(long *)(pMVar6 + 0x38);
								}
								lVar7 = *(long *)(lVar7 + 0x10);
								if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
									lVar7 = func_0x025e34b4();
								}
								if (*(int *)(lVar7 + 0xe0) == 0) {
									func_0x02600b6c();
								}
								lVar7 = *(long *)(*(long *)(pMVar6 + 0x38) + 0x10);
								if ((*(byte *)(lVar7 + 0x135) & 1) == 0) {
									lVar7 = func_0x025e34b4();
								}
								array = **(undefined8 **)(lVar7 + 0xb8);
							}
							lVar7 = *(long *)pWVar10;
							uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
							if (uVar8 != 0) {
								piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
								do {
									if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar9 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
										puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 4) * 0x10 + 0x138);
										goto LAB_02cbd2d8;
									}
									uVar8 = uVar8 - 1;
									piVar9 = piVar9 + 4;
								} while (uVar8 != 0);
							}
							puVar4 = (undefined8 *) func_0x025e35b8(pWVar10,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
							(*(code *)*puVar4)(pWVar10,0xc5,array,0,puVar4[1]);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void BroadcastMatch(int target)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined8 *puVar3;
		System_Text_Encoding_o *pSVar4;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar5;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar9;

		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		if (!bVar2) {
			return;
		}
		pSVar4 = System_Text_Encoding.get_ASCII();
		if (pSVar4 != null) {
			pSVar1 = "";
			if (this.ownMatchSession != null) {
				pSVar1 = this.ownMatchSession;
			}
			__this_00 =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,pSVar1,*(undefined8 *)(*(long *)pSVar4 + 0x260));
			if ((__this_00 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
				array[0x20] = (System_Array_o)this.ownMatchMode;
				__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
				if (__this_01 != null) {
					System_Array.CopyTo(__this_01,array,1);
					System_Array.CopyTo(__this_00,array,5);
					pMVar5 = 0xc5;
					bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar5);
					pMVar5 = Method_System_Array_Empty<byte>__;
					if (!bVar2) {
						return;
					}
					pWVar9 = Wardraft_CargoPlane_PlaneEvents.Transport;
					if (array == null) {
						lVar6 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
						if (lVar6 == 0) {
							func_0x025e3510(Method_System_Array_Empty<byte>__);
							lVar6 = *(long *)(pMVar5 + 0x38);
						}
						lVar6 = *(long *)(lVar6 + 0x10);
						if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
							lVar6 = func_0x025e34b4();
						}
						if (*(int *)(lVar6 + 0xe0) == 0) {
							func_0x02600b6c();
						}
						lVar6 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
						if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
							lVar6 = func_0x025e34b4();
						}
						array = **(undefined8 **)(lVar6 + 0xb8);
					}
					lVar6 = *(long *)pWVar9;
					uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
						do {
							if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar8 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
								puVar3 = (undefined8 *)(lVar6 + (long)(*piVar8 + 4) * 0x10 + 0x138);
								goto LAB_02cbd2d8;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar3 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
					(*(code *)*puVar3)(pWVar9,0xc5,array,target,puVar3[1]);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void RefreshMembers()
	{
		int iVar1;
		int iVar2;
		System_Collections_Generic_List_int__o *__this_00;
		System_Collections_Generic_List_int__o *__this_01;
		int index;

		Wardraft_CargoPlane_PlaneEvents.Actors(this.scratch);
		__this_00 = this.scratch;
		if ((__this_00 != null) && (__this_01 = this.Members, __this_01 != null)) {
			if (__this_00._size != __this_01._size) {
		LAB_02ccf444:
				__this_01._size = 0;
				__this_01._version = __this_01._version + 1;
				System_Collections_Generic_List<int>.AddRange(__this_01,this.scratch, Method_System_Collections_Generic_List<int>_AddRange__);
				this.version = this.version + 1;
				return;
			}
			index = 0;
			do {
				if (__this_00._size <= index) {
					return;
				}
				iVar1 = System_Collections_Generic_List<int>.get_Item(__this_00,index,  Method_System_Collections_Generic_List<int>_get_Item__);
				if (this.Members == null) break;
				iVar2 = System_Collections_Generic_List<int>.get_Item(this.Members,index,  Method_System_Collections_Generic_List<int>_get_Item__);
				if (iVar1 != iVar2) {
					__this_01 = this.Members;
					if (__this_01 != null) goto LAB_02ccf444;
					break;
				}
				__this_00 = this.scratch;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private void Validate()
	{
		byte bVar1;
		byte bVar2;
		bool bVar3;
		int item;
		System_String_o *pSVar4;
		System_Collections_Generic_List_int__o *__this_00;
		Il2CppObject *arg1;
		int aiStack_44 [3];

		item = this.ownLeader;
		if (item == 0) {
		LAB_02ccf6c4:
			__this_00 = this.Members;
			if (__this_00 == null) {
		LAB_02ccf72c:
				ThrowNullReferenceException();
			}
			if (__this_00._size < 1) {
				item = Wardraft_CargoPlane_PlaneEvents.get_LocalActor();
			}
			else {
				item = System_Collections_Generic_List<int>.get_Item(__this_00,0, Method_System_Collections_Generic_List<int>_get_Item__);
			}
		}
		else {
			if (this.Members == null) goto LAB_02ccf72c;
			bVar3 = System_Collections_Generic_List<int>.Contains(this.Members,item, Method_System_Collections_Generic_List<int>_Contains__);
			if (!bVar3) goto LAB_02ccf6c4;
		}
		if (item == this.ownLeader) {
			return;
		}
		bVar2 = this.ownMode;
		arg1 = (ulong)bVar2;
		if (this.ownLeader == item) {
			bVar1 = this.ownMode;
			this.ownLeader = item;
			this.ownMode = bVar2;
			if (bVar1 == bVar2) goto LAB_02ccee34;
		}
		else {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_Combat_PlayerNames.Of(item);
			aiStack_44[0] = item;
			arg1 = func_0x02600b74(int_TypeInfo,aiStack_44);
			pSVar4 = System_String.Format("[Plane] Plane leader: {0} (#{1}).",pSVar4,arg1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar4);
			this.ownLeader = item;
			this.ownMode = bVar2;
		}
		this.version = this.version + 1;
		LAB_02ccee34:
		Wardraft_CargoPlane_PlaneParty.Broadcast(this,0,arg1);
		return;
	}

	private void SetRecord(int leader, PartyMode mode)
	{
		byte bVar1;
		System_String_o *pSVar2;
		Il2CppObject *arg1;
		int iStack_44;

		arg1 = (ulong)mode;
		if (this.ownLeader == leader) {
			bVar1 = this.ownMode;
			this.ownLeader = leader;
			this.ownMode = mode;
			if (bVar1 == mode) goto LAB_02ccee34;
		}
		else {
			if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar2 = Wardraft_Combat_PlayerNames.Of(leader);
			iStack_44 = leader;
			arg1 = func_0x02600b74(int_TypeInfo,&iStack_44);
			pSVar2 = System_String.Format("[Plane] Plane leader: {0} (#{1}).",pSVar2,arg1);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			UnityEngine_Debug.Log(pSVar2);
			this.ownLeader = leader;
			this.ownMode = mode;
		}
		this.version = this.version + 1;
		LAB_02ccee34:
		Wardraft_CargoPlane_PlaneParty.Broadcast(this,0,arg1);
		return;
	}

	private void Broadcast(int target)
	{
		bool bVar1;
		undefined8 *puVar2;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		System_Array_o *array;
		System_Byte_array *pSVar3;
		MethodInfo *pMVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar8;

		bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
		if (bVar1) {
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
			if (!bVar1) {
				array = func_0x02600adc(byte___TypeInfo,9);
				pSVar3 = System_BitConverter.GetBytes(this.ownLeader);
				if ((pSVar3 != null) && (System_Array.CopyTo(pSVar3,array,0), array != null)) {
					array[0x24] = (System_Array_o)this.ownMode;
					pSVar3 = System_BitConverter.GetBytes(this.version);
					if (pSVar3 != null) {
						System_Array.CopyTo(pSVar3,array,5);
						pMVar4 = 0xc1;
						bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar4);
						pMVar4 = Method_System_Array_Empty<byte>__;
						if (!bVar1) {
							return;
						}
						pWVar8 = Wardraft_CargoPlane_PlaneEvents.Transport;
						if (array == null) {
							lVar5 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar5 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar5 = *(long *)(pMVar4 + 0x38);
							}
							lVar5 = *(long *)(lVar5 + 0x10);
							if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
								lVar5 = func_0x025e34b4();
							}
							if (*(int *)(lVar5 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar5 = *(long *)(*(long *)(pMVar4 + 0x38) + 0x10);
							if ((*(byte *)(lVar5 + 0x135) & 1) == 0) {
								lVar5 = func_0x025e34b4();
							}
							array = **(undefined8 **)(lVar5 + 0xb8);
						}
						lVar5 = *(long *)pWVar8;
						uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
						if (uVar6 != 0) {
							piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar7 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
									puVar2 = (undefined8 *)(lVar5 + (long)(*piVar7 + 4) * 0x10 + 0x138);
									goto LAB_02cbd2d8;
								}
								uVar6 = uVar6 - 1;
								piVar7 = piVar7 + 4;
							} while (uVar6 != 0);
						}
						puVar2 = (undefined8 *) func_0x025e35b8(pWVar8,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
						(*(code *)*puVar2)(pWVar8,0xc1,array,target,puVar2[1]);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnJoined(int actor)
	{
		System_String_o *pSVar1;
		bool bVar2;
		undefined8 *puVar3;
		System_Text_Encoding_o *pSVar4;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *__this_01;
		MethodInfo *pMVar5;
		Wardraft_CargoPlane_PlaneParty_c *method_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar9;

		bVar2 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
		if (bVar2) {
			this.nextPoll = 0.0;
			method_00 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar2 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(method_00);
			if ((!bVar2) && (this.ownLeader != 0)) {
				Wardraft_CargoPlane_PlaneParty.Broadcast(this,actor,method);
			}
			if ((this._FirstJumpMs_k__BackingField != 0) || (bVar2 = System_String.IsNullOrEmpty(this.ownMatchSession), !bVar2)) {
				bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online();
				if (!bVar2) {
					return;
				}
				pSVar4 = System_Text_Encoding.get_ASCII();
				if (pSVar4 != null) {
					pSVar1 = "";
					if (this.ownMatchSession != null) {
						pSVar1 = this.ownMatchSession;
					}
					__this_00 =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,pSVar1,*(undefined8 *)(*(long *)pSVar4 + 0x260));
					if ((__this_00 != null) && (array =  func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
						array[0x20] = (System_Array_o)this.ownMatchMode;
						__this_01 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
						if (__this_01 != null) {
							System_Array.CopyTo(__this_01,array,1);
							System_Array.CopyTo(__this_00,array,5);
							pMVar5 = 0xc5;
							bVar2 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar5);
							pMVar5 = Method_System_Array_Empty<byte>__;
							if (!bVar2) {
								return;
							}
							pWVar9 = Wardraft_CargoPlane_PlaneEvents.Transport;
							if (array == null) {
								lVar6 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
								if (lVar6 == 0) {
									func_0x025e3510(Method_System_Array_Empty<byte>__);
									lVar6 = *(long *)(pMVar5 + 0x38);
								}
								lVar6 = *(long *)(lVar6 + 0x10);
								if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
									lVar6 = func_0x025e34b4();
								}
								if (*(int *)(lVar6 + 0xe0) == 0) {
									func_0x02600b6c();
								}
								lVar6 = *(long *)(*(long *)(pMVar5 + 0x38) + 0x10);
								if ((*(byte *)(lVar6 + 0x135) & 1) == 0) {
									lVar6 = func_0x025e34b4();
								}
								array = **(undefined8 **)(lVar6 + 0xb8);
							}
							lVar6 = *(long *)pWVar9;
							uVar7 = (ulong)*(ushort *)(lVar6 + 0x12e);
							if (uVar7 != 0) {
								piVar8 = (int *)(*(long *)(lVar6 + 0xb0) + 8);
								do {
									if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar8 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
										puVar3 = (undefined8 *)(lVar6 + (long)(*piVar8 + 4) * 0x10 + 0x138);
										goto LAB_02cbd2d8;
									}
									uVar7 = uVar7 - 1;
									piVar8 = piVar8 + 4;
								} while (uVar7 != 0);
							}
							puVar3 = (undefined8 *) func_0x025e35b8(pWVar9,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
							(*(code *)*puVar3)(pWVar9,0xc5,array,actor,puVar3[1]);
							return;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnLeft(int actor)
	{
		this.nextPoll = 0.0;
		return;
	}

	private void OnReceived(int sender, PlaneEventCode code, byte[] payload)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *pMVar3;
		undefined8 *puVar4;
		Il2CppObject *pIVar5;
		System_String_o *message;
		System_Text_Encoding_o *pSVar6;
		System_Array_o *__this_00;
		System_Array_o *array;
		System_Byte_array *pSVar7;
		MethodInfo *pMVar8;
		Wardraft_CargoPlane_PlaneParty_c *pWVar9;
		System_String_o *pSVar10;
		uint uVar11;
		long lVar12;
		byte bVar13;
		ulong uVar14;
		int *piVar15;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar16;
		int aiStack_44 [3];

		switch(code) {
		case 0xc1:
			pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar9);
			if ((((payload != null) && (!bVar1)) && (4 < (int)payload.Length)) && (bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster(), !bVar1)) {
				iVar2 = System_BitConverter.ToInt32(payload,0);
				if ((uint)payload.Length < 5) {
		code_r0x02cd0988:
					ThrowIndexOutOfRangeException();
				}
				bVar13 = payload[4];
				if (1 < bVar13) {
					bVar13 = 2;
				}
				if ((iVar2 != this.ownLeader) || (this.ownMode != bVar13)) {
					this.ownMode = bVar13;
					this.ownLeader = iVar2;
					this.version = this.version + 1;
				}
			}
			break;
		case 0xc2:
			pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar9);
			if (bVar1) {
				return;
			}
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
			if (payload == null) {
				return;
			}
			if (!bVar1) {
				return;
			}
			if ((int)payload.Length < 1) {
				return;
			}
			if (this.ownLeader == sender) {
				uVar11 = (uint)payload[0];
				if (1 < uVar11) {
					uVar11 = 2;
				}
				pIVar5 = (ulong)uVar11;
				if (this.ownLeader == sender) {
					bVar13 = this.ownMode;
					this.ownLeader = sender;
					this.ownMode = (byte)uVar11;
					if (bVar13 == uVar11) goto LAB_02ccee34;
				}
				else {
					if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar10 = Wardraft_Combat_PlayerNames.Of(sender);
					aiStack_44[0] = sender;
					pIVar5 = func_0x02600b74(int_TypeInfo,aiStack_44);
					pSVar10 = System_String.Format("[Plane] Plane leader: {0} (#{1}).",pSVar10,pIVar5);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(UnityEngine_Debug_TypeInfo);
					}
					UnityEngine_Debug.Log(pSVar10);
					this.ownLeader = sender;
					this.ownMode = (byte)uVar11;
				}
				this.version = this.version + 1;
		LAB_02ccee34:
				Wardraft_CargoPlane_PlaneParty.Broadcast(this,0,pIVar5);
				return;
			}
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if (!bVar1) {
				return;
			}
			pWVar9 = Wardraft_CargoPlane_PlaneParty_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				pWVar9 = func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode(pWVar9);
			if (bVar1) {
				return;
			}
			array = func_0x02600adc(byte___TypeInfo,9);
			pSVar7 = System_BitConverter.GetBytes(this.ownLeader);
			if ((pSVar7 == null) || (System_Array.CopyTo(pSVar7,array,0), array == null)) {
		LAB_02cd05e4:
				ThrowNullReferenceException();
			}
			array[0x24] = (System_Array_o)this.ownMode;
			pSVar7 = System_BitConverter.GetBytes(this.version);
			if (pSVar7 == null) goto LAB_02cd05e4;
			System_Array.CopyTo(pSVar7,array,5);
			pMVar8 = 0xc1;
			goto Wardraft_CargoPlane_PlaneEvents__Send;
		case 0xc4:
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
			if (payload == null) {
				return;
			}
			if (!bVar1) {
				return;
			}
			if ((int)payload.Length < 2) {
				return;
			}
			bVar13 = payload[0];
			pSVar6 = System_Text_Encoding.get_ASCII();
			if (pSVar6 == null) {
		code_r0x02cd0984:
				ThrowNullReferenceException();
			}
			if (1 < bVar13) {
				bVar13 = 2;
			}
			pSVar10 =  (**(code **)(*(long *)pSVar6 + 0x378)) (pSVar6,payload,1,(int)payload.Length + -1, *(undefined8 *)(*(long *)pSVar6 + 0x380));
			bVar1 = System_String.IsNullOrEmpty(this.ownMatchSession);
			if ((bVar1) || (this.ownMatchMode != bVar13)) {
				this.ownMatchSession = pSVar10;
				func_0x026009b8(&this.ownMatchSession,pSVar10);
				this.ownMatchMode = bVar13;
				this.version = this.version + 1;
				aiStack_44[0] = CONCAT31(aiStack_44[0]._1_3_,bVar13);
				pIVar5 = func_0x02600b74(Wardraft_CargoPlane_PartyMode_TypeInfo,aiStack_44);
				message = System_String.Format("[Plane] Party match: {0} '{1}'.",pIVar5,pSVar10);
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(message);
				Wardraft_CargoPlane_PlaneParty.BroadcastMatch(this,0,pSVar10);
				return;
			}
			goto code_r0x02cd03bc;
		case 0xc5:
			if (((payload != null) && (4 < (int)payload.Length)) && (bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster(), !bVar1)) {
				if ((int)payload.Length == 0) goto code_r0x02cd0988;
				bVar13 = payload[0];
				if (1 < bVar13) {
					bVar13 = 2;
				}
				this.ownMatchMode = bVar13;
				iVar2 = System_BitConverter.ToInt32(payload,1);
				this._FirstJumpMs_k__BackingField = iVar2;
				pSVar10 = "";
				if (5 < (int)payload.Length) {
					pSVar6 = System_Text_Encoding.get_ASCII();
					if (pSVar6 == null) goto code_r0x02cd0984;
					pSVar10 =  (**(code **)(*(long *)pSVar6 + 0x378)) (pSVar6,payload,5,(int)payload.Length + -5, *(undefined8 *)(*(long *)pSVar6 + 0x380));
				}
				this.ownMatchSession = pSVar10;
				func_0x026009b8(&this.ownMatchSession);
				this.version = this.version + 1;
			}
			break;
		case 0xc6:
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_IsMaster();
			if (!bVar1) {
				return;
			}
			if (this._FirstJumpMs_k__BackingField != 0) {
				return;
			}
			iVar2 = Wardraft_CargoPlane_PlaneEvents.get_NowMs();
			if (iVar2 == 0) {
				iVar2 = 1;
			}
			this._FirstJumpMs_k__BackingField = iVar2;
			this.version = this.version + 1;
		code_r0x02cd03bc:
			bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online();
			if (!bVar1) {
				return;
			}
			pSVar6 = System_Text_Encoding.get_ASCII();
			if (pSVar6 != null) {
				pSVar10 = "";
				if (this.ownMatchSession != null) {
					pSVar10 = this.ownMatchSession;
				}
				__this_00 =  (**(code **)(*(long *)pSVar6 + 600)) (pSVar6,pSVar10,*(undefined8 *)(*(long *)pSVar6 + 0x260));
				if ((__this_00 != null) && (array = func_0x02600adc(byte___TypeInfo,*(int *)(__this_00 + 0x18) + 5), array != null)) {
					array[0x20] = (System_Array_o)this.ownMatchMode;
					pSVar7 = System_BitConverter.GetBytes(this._FirstJumpMs_k__BackingField);
					if (pSVar7 != null) {
						System_Array.CopyTo(pSVar7,array,1);
						System_Array.CopyTo(__this_00,array,5);
						sender = 0;
						pMVar8 = 0xc5;
		Wardraft_CargoPlane_PlaneEvents__Send:
						pMVar3 = pMVar8;
						bVar1 = Wardraft_CargoPlane_PlaneEvents.get_Online(pMVar3);
						pMVar3 = Method_System_Array_Empty<byte>__;
						if (!bVar1) {
							return;
						}
						pWVar16 = Wardraft_CargoPlane_PlaneEvents.Transport;
						if (array == null) {
							lVar12 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar12 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar12 = *(long *)(pMVar3 + 0x38);
							}
							lVar12 = *(long *)(lVar12 + 0x10);
							if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
								lVar12 = func_0x025e34b4();
							}
							if (*(int *)(lVar12 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar12 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar12 + 0x135) & 1) == 0) {
								lVar12 = func_0x025e34b4();
							}
							array = **(undefined8 **)(lVar12 + 0xb8);
						}
						lVar12 = *(long *)pWVar16;
						uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
						if (uVar14 != 0) {
							piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
							do {
								if (*(Wardraft_CargoPlane_IPlaneTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPlaneTransport_TypeInfo) {
									puVar4 = (undefined8 *)(lVar12 + (long)(*piVar15 + 4) * 0x10 + 0x138);
									goto LAB_02cbd2d8;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						puVar4 = (undefined8 *) func_0x025e35b8(pWVar16,Wardraft_CargoPlane_IPlaneTransport_TypeInfo,4);
		LAB_02cbd2d8:
						(*(code *)*puVar4)(pWVar16,pMVar8,array,sender,puVar4[1]);
						return;
					}
				}
			}
			ThrowNullReferenceException();
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_int__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo,method);
		System_Collections_Generic_List<int>.ctor(pSVar1,10,Method_System_Collections_Generic_List<int>__ctor__);
		this.Members = pSVar1;
		func_0x026009b8(&this.Members,pSVar1);
		pSVar1 =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(pSVar1,10,Method_System_Collections_Generic_List<int>__ctor__);
		this.scratch = pSVar1;
		func_0x026009b8(&this.scratch,pSVar1);
		this.ownMatchSession = "";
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
		System_String_o **ppSVar4;

		ppSVar4 = &Wardraft_CargoPlane_PlaneParty.LastPickRefusal;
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

