// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class Destinations // TypeDefIndex: 269
{
	// Fields
	public const int PlaneCapacity = 10;
	public const string CodeAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
	public const int CodeMaxLength = 12;
	private const string CodeKey = "WD_HomePlaneId";
	private static Nullable<Destination> current; // 0x0
	public const int MatchCapacity = 10;
	public static string MatchSession; // 0x8
	public static int MatchPartySize; // 0x10
	public static bool MatchPrivate; // 0x14
	public static string PartyCode; // 0x18
	public static Func<Destination, int, Task<string>> MatchFinder; // 0x20
	public const string CodeMatchPrefixDm = "DM_CODE_";
	public const string CodeMatchPrefixDz = "DZ_CODE_";
	public static string PubTarget; // 0x28
	public static PartyMode PubTargetMode; // 0x30
	public static string PubTargetCode; // 0x38
	public static string CurrentPubCode; // 0x40
	public static string LastPubSession; // 0x48
	public static string LastPubCode; // 0x50
	public static PartyMode LastPubMode; // 0x58
	public static bool LastPubOffer; // 0x59
	public static float RejoinDeadline; // 0x5C
	public static Func<string, string, Task<PubInfo>> PubProbe; // 0x60
	public static bool ForceOffline; // 0x68
	public static bool NetFallbackOffline; // 0x69
	public static bool QuietSwitch; // 0x6A
	public static bool Connecting; // 0x6B
	public static string SwitchLabel; // 0x70
	private static string homeCode; // 0x78
	public static string JoinCode; // 0x80
	public static JoinError LastJoinError; // 0x88
	public static float LastJoinErrorTime; // 0x8C
	private static string pubLabelCode; // 0x90
	private static string pubLabel; // 0x98
	private static string pubModeCode; // 0xA0
	private static string pubModeLabel; // 0xA8
	private static PartyMode pubModeMode; // 0xB0
	private static string labelPart; // 0xB8
	private static string label; // 0xC0
	private static bool labelInCode; // 0xC8
	public static Func<int> PlayerCount; // 0xD0
	public static Func<bool> Online; // 0xD8
	public static Func<Destination, Task<bool>> Switcher; // 0xE0
	public static int TestMatchCapacity; // 0xE8

	// Properties
	public static Destination Current { get; set; }
	public static bool InPlane { get; }
	public static bool InDeathmatch { get; }
	public static string ReturnCode { get; set; }
	public static string PlanePubCode { get; }
	public static bool RejoinOfferValid { get; }
	public static bool Switching { get; }
	public static string HomeId { get; }
	public static string PlaneId { get; }
	public static string CurrentCode { get; }
	public static string PlaneLabel { get; }

	// Methods

	public static Destination get_Current()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar2;
		System_Nullable_Int32Enum__o SStack_18;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Destinations.current).hasValue == false) {
			method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			iVar1 = Wardraft_CargoPlane_Destinations.Initial(method_00);
			SStack_18.hasValue = false;
			SStack_18._1_3_ = 0;
			SStack_18.value = 0;
			System_Nullable<Int32Enum>.ctor(&SStack_18,iVar1,Method_System_Nullable<Destination>__ctor__);
			pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			(pWVar2.current).hasValue = SStack_18.hasValue;
			*(undefined3 *)&(pWVar2.current).field_0x1 = SStack_18._1_3_;
			(pWVar2.current).value = SStack_18.value;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar1 = System_Nullable<Int32Enum>.get_Value( Wardraft_CargoPlane_Destinations_TypeInfo.static_fields, Method_System_Nullable<Destination>_get_Value__);
		return iVar1;
	}

	public static void set_Current(Destination value)
	{
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar1;
		System_Nullable_Int32Enum__o SStack_28;

		SStack_28.hasValue = false;
		SStack_28._1_3_ = 0;
		SStack_28.value = 0;
		System_Nullable<Int32Enum>.ctor(&SStack_28,value,Method_System_Nullable<Destination>__ctor__);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		(pWVar1.current).hasValue = SStack_28.hasValue;
		*(undefined3 *)&(pWVar1.current).field_0x1 = SStack_28._1_3_;
		(pWVar1.current).value = SStack_28.value;
		return;
	}

	public static bool IsPlane(Destination d)
	{
		return d != 2 && d != 4;
	}

	public static bool get_InPlane()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;

		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		return iVar1 != 2 && iVar1 != 4;
	}

	public static bool IsMatch(Destination d)
	{
		return d == 2 || d == 4;
	}

	public static bool get_InDeathmatch()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;

		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		return iVar1 == 4;
	}

	public static string get_ReturnCode()
	{
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Destinations.PartyCode;
	}

	public static void set_ReturnCode(string value)
	{
		ulong *puVar1;
		System_String_o *pSVar2;
		char cVar3;
		bool bVar4;
		System_String_o **ppSVar5;
		MethodInfo *extraout_x1;

		pSVar2 = "";
		if (value != null) {
			pSVar2 = value;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		ppSVar5 = &Wardraft_CargoPlane_Destinations.PartyCode;
		*ppSVar5 = pSVar2;
		if (iRam0000000006032b30 != 0) {
			puVar1 = (ulong *)(((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
			do {
				cVar3 = '\x01';
				bVar4 = (bool)ExclusiveMonitorPass(puVar1,0x10);
				if (bVar4) {
					*puVar1 = *puVar1 | 1L << ((ulong)ppSVar5 >> 0xc & 0x3f);
					cVar3 = ExclusiveMonitorsStatus();
				}
			} while (cVar3 != '\0');
		}
		return;
	}

	public static void LeaveParty()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_CargoPlane_Destinations.PartyCode;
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

	public static Destination MatchOf(PartyMode m)
	{
		uint uVar1;

		uVar1 = (uint)m;
		if (uVar1 != 2) {
			uVar1 = 4;
		}
		return uVar1;
	}

	public static int ModeValue(Destination d)
	{
		if (d != 2) {
			d = (int)(d == 4);
		}
		return d;
	}

	public static string NewMatchName(Destination d)
	{
		System_String_o *this;
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		System_Guid_o SStack_40;

		pSVar1 = "DZ_";
		pSVar2 = "DM_";
		SStack_40 = System_Guid.NewGuid();
		this = System_Guid.ToString(&SStack_40,"N");
		if (this != null) {
			if (d != 4) {
				pSVar2 = pSVar1;
			}
			pSVar1 = System_String.Substring(this,0,0xc);
			pSVar2 = System_String.Concat(pSVar2,pSVar1);
			return pSVar2;
		}
		ThrowNullReferenceException();
	}

	public static string CodeMatchName(string code, Destination d)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;

		bVar3 = System_String.IsNullOrEmpty(code);
		if (!bVar3) {
			ppSVar1 = &"DM_CODE_";
			if (d != 4) {
				ppSVar1 = &"DZ_CODE_";
			}
			pSVar4 = *ppSVar1;
			if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if ((code == null) || (code._stringLength == 0)) {
				code = pSVar4;
				if (bVar3) {
					code = string.Empty;
				}
			}
			else if (!bVar3) {
				iVar2 = pSVar4._stringLength;
				pSVar5 = func_0x026167fc(code._stringLength + iVar2);
				FUN_049b0c54(pSVar5,0,pSVar4);
				FUN_049b0c54(pSVar5,iVar2,code);
				code = pSVar5;
			}
			return code;
		}
		return 0x0;
	}

	public static string CodeMatchName(string code, PartyMode m)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_o *pSVar5;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (m != 2) {
			m = 4;
		}
		bVar3 = System_String.IsNullOrEmpty(code);
		if (!bVar3) {
			ppSVar1 = &"DM_CODE_";
			if (m != 4) {
				ppSVar1 = &"DZ_CODE_";
			}
			pSVar4 = *ppSVar1;
			if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
				bVar3 = true;
			}
			else {
				bVar3 = false;
			}
			if ((code == null) || (code._stringLength == 0)) {
				code = pSVar4;
				if (bVar3) {
					code = string.Empty;
				}
			}
			else if (!bVar3) {
				iVar2 = pSVar4._stringLength;
				pSVar5 = func_0x026167fc(code._stringLength + iVar2);
				FUN_049b0c54(pSVar5,0,pSVar4);
				FUN_049b0c54(pSVar5,iVar2,code);
				code = pSVar5;
			}
			return code;
		}
		return 0x0;
	}

	public static PartyMode CodeMatchModeOf(string session, string code)
	{
		bool bVar1;

		bVar1 = System_String.IsNullOrEmpty(session);
		if ((!bVar1) && (bVar1 = System_String.IsNullOrEmpty(code), !bVar1)) {
			if ((session._stringLength == code._stringLength + "DM_CODE_"._stringLength) && (bVar1 = System_String.EndsWith(session,code,4), bVar1)) {
				bVar1 = System_String.StartsWith(session,"DM_CODE_",4);
				if (bVar1) {
					return 1;
				}
				bVar1 = System_String.StartsWith(session,"DZ_CODE_",4);
				if (bVar1) {
					return 2;
				}
			}
		}
		return 0;
	}

	public static bool IsCodeMatchName(string session)
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		long lVar6;
		ulong uVar7;
		long lVar8;
		ulong uVar9;
		ushort *puVar10;
		ushort *puVar11;

		bVar3 = System_String.IsNullOrEmpty(session);
		if (bVar3) {
			return false;
		}
		bVar3 = System_String.StartsWith(session,"DM_CODE_",4);
		pSVar2 = "DZ_CODE_";
		if (!bVar3) {
			if (pSVar2 == null) {
				func_0x02600a20(&System_ArgumentNullException_TypeInfo);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"value");
				FUN_04a9ebd0(uVar4,uVar5,0);
				uVar5 = func_0x02600a20(&Method_System_String_StartsWith__);
				FUN_02600b5c(uVar4,uVar5);
			}
			if (session != pSVar2) {
				iVar1 = pSVar2._stringLength;
				if (iVar1 != 0) {
					if (iVar1 <= session._stringLength) {
						puVar11 = &session._firstChar;
						puVar10 = &pSVar2._firstChar;
						if (*puVar11 == *puVar10) {
							if (iVar1 == 1) {
								return true;
							}
							if (puVar11 != puVar10) {
								lVar6 = FUN_04b9ca54(0,0,(long)iVar1 << 1,0);
								uVar4 = FUN_04b9ca60((long)iVar1 << 1,0);
								uVar7 = FUN_04b9ca6c(uVar4,0);
								if (7 < uVar7) {
									lVar8 = FUN_04b9ca80(uVar4,8,0);
									while( true ) {
										uVar7 = FUN_04b9ca6c(lVar8,0);
										uVar9 = FUN_04b9ca6c(lVar6,0);
										if (uVar7 <= uVar9) {
											return *(long *)((long)puVar11 + lVar8) == *(long *)((long)puVar10 + lVar8);
										}
										uVar7 = FUN_04bab9fc(*(undefined8 *)((long)puVar11 + lVar6), *(undefined8 *)((long)puVar10 + lVar6),0);
										if ((uVar7 & 1) != 0) break;
										lVar6 = FUN_04b9ca78(lVar6,8,0);
									}
									return false;
								}
								uVar7 = FUN_04b9ca6c(uVar4,0);
								uVar9 = FUN_04b9ca6c(lVar6,0);
								if (uVar9 < uVar7) {
									do {
										bVar3 = *(char *)((long)puVar11 + lVar6) == *(char *)((long)puVar10 + lVar6);
										if (!bVar3) {
											return bVar3;
										}
										lVar6 = FUN_04b9ca78(lVar6,1,0);
										uVar7 = FUN_04b9ca6c(uVar4,0);
										uVar9 = FUN_04b9ca6c(lVar6,0);
									} while (uVar9 < uVar7);
									return bVar3;
								}
							}
							return true;
						}
					}
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public static void ClearPubTarget()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_CargoPlane_Destinations.PubTarget;
		*ppSVar4 = 0x0;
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

	public static string get_PlanePubCode()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_String_o *pSVar2;
		System_String_o *pSVar3;

		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		pSVar2 = "";
		if (iVar1 == 0) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_CargoPlane_Destinations.PubTargetCode;
			pSVar2 = "";
			if (pSVar3 != null) {
				pSVar2 = pSVar3;
			}
		}
		return pSVar2;
	}

	public static void ClearPubState()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar4 = &Wardraft_CargoPlane_Destinations.CurrentPubCode;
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

	public static bool get_RejoinOfferValid()
	{
		bool bVar1;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar2;
		float fVar3;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar2.LastPubOffer != false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			if (pWVar2.LastPubMode == 2) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				bVar1 = System_String.IsNullOrEmpty(pWVar2.LastPubSession);
				if (!bVar1) {
					fVar3 = UnityEngine_Time.get_realtimeSinceStartup();
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					return fVar3 < Wardraft_CargoPlane_Destinations.RejoinDeadline;
				}
			}
		}
		return false;
	}

	public static bool get_Switching()
	{
		bool bVar1;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar2;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar2.Connecting == false) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar2 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			bVar1 = System_String.IsNullOrEmpty(pWVar2.SwitchLabel);
			bVar1 = !bVar1;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public static Destination ReturnDestination()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.PartyCode);
		if (!bVar1) {
			method_00 = extraout_x1;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_00;
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_02;
			}
			bVar1 = Wardraft_CargoPlane_Destinations.IsValidCode(Wardraft_CargoPlane_Destinations.PartyCode,method_00);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Destinations.JoinCode = Wardraft_CargoPlane_Destinations.PartyCode;
				func_0x026009b8();
				return 3;
			}
		}
		return 0;
	}

	public static string get_HomeId()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		System_Guid_o SStack_30;

		SStack_30 = (System_Guid_o)ZEXT816(0);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.homeCode);
		if (bVar1) {
			pSVar2 = UnityEngine_PlayerPrefs.GetString("WD_HomePlaneId","");
			bVar1 = System_String.IsNullOrEmpty(pSVar2);
			if (bVar1) {
				SStack_30 = System_Guid.NewGuid();
				pSVar2 = System_Guid.ToString(&SStack_30,"N");
				pSVar2 = System_String.Substring(pSVar2,0,0x10);
				UnityEngine_PlayerPrefs.SetString("WD_HomePlaneId",pSVar2);
				UnityEngine_PlayerPrefs.Save();
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_CargoPlane_Destinations.homeCode;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
		}
		else if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Destinations.homeCode;
	}

	public static string get_PlaneId()
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;
		System_Guid_o SStack_30;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		SStack_30 = (System_Guid_o)ZEXT816(0);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.homeCode);
		if (bVar1) {
			pSVar2 = UnityEngine_PlayerPrefs.GetString("WD_HomePlaneId","");
			bVar1 = System_String.IsNullOrEmpty(pSVar2);
			if (bVar1) {
				SStack_30 = System_Guid.NewGuid();
				pSVar2 = System_Guid.ToString(&SStack_30,"N");
				pSVar2 = System_String.Substring(pSVar2,0,0x10);
				UnityEngine_PlayerPrefs.SetString("WD_HomePlaneId",pSVar2);
				UnityEngine_PlayerPrefs.Save();
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_CargoPlane_Destinations.homeCode;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
		}
		else if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_CargoPlane_Destinations.homeCode;
	}

	public static string get_CurrentCode()
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_String_o **ppSVar2;

		method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		iVar1 = Wardraft_CargoPlane_Destinations.get_Current(method_00);
		if (iVar1 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar2 = &Wardraft_CargoPlane_Destinations.JoinCode;
		}
		else {
			ppSVar2 = &"";
		}
		return *ppSVar2;
	}

	public static bool IsValidCode(string c)
	{
		bool bVar1;
		ushort value;
		int iVar2;
		int index;

		bVar1 = System_String.IsNullOrEmpty(c);
		if (bVar1) {
			return false;
		}
		if (c != null) {
			if (0xc < c._stringLength) {
				return false;
			}
			if (c._stringLength < 1) {
				return true;
			}
			index = 0;
			while (value = System_String.get_Chars(c,index), "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789" != null) {
				iVar2 = System_String.IndexOf("ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789",value);
				bVar1 = (bool)((byte)~(byte)((uint)iVar2 >> 0x18) >> 7);
				if (iVar2 < 0) {
					return bVar1;
				}
				index = index + 1;
				if (c._stringLength <= index) {
					return bVar1;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static string get_PlaneLabel()
	{
		bool bVar1;
		uint uVar2;
		int iVar3;
		MethodInfo *pMVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		System_String_o *str1;
		System_String_o **ppSVar7;
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar8;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.SwitchLabel);
		pMVar4 = (ulong)bVar1;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pMVar4 = func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		if (!bVar1) {
			return Wardraft_CargoPlane_Destinations.SwitchLabel;
		}
		if (Wardraft_CargoPlane_Destinations.Connecting != false) {
			ppSVar7 = &"CONNECTING";
		LAB_02caf90c:
			return *ppSVar7;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pMVar4 = func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		uVar2 = Wardraft_CargoPlane_Destinations.get_Current(pMVar4);
		pMVar4 = (ulong)uVar2;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pMVar4 = func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		if ((uVar2 == 4) || (uVar2 == 2)) {
			bVar1 = System_String.IsNullOrEmpty(Wardraft_CargoPlane_Destinations.CurrentPubCode);
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if (!bVar1) {
				pSVar5 = Wardraft_CargoPlane_Destinations.CurrentPubCode;
				bVar1 = System_String.IsNullOrEmpty(pSVar5);
				if (bVar1) {
					ppSVar7 = &"";
				}
				else {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Destinations. pubLabelCode);
					if (bVar1) {
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						ppSVar7 = &Wardraft_CargoPlane_Destinations.pubLabelCode;
						*ppSVar7 = pSVar5;
						func_0x026009b8(ppSVar7,pSVar5);
						pSVar5 = System_String.Concat("PUB: ",pSVar5);
						ppSVar7 = &Wardraft_CargoPlane_Destinations.pubLabel;
						*ppSVar7 = pSVar5;
						func_0x026009b8(ppSVar7,pSVar5);
					}
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					ppSVar7 = &Wardraft_CargoPlane_Destinations.pubLabel;
				}
				return *ppSVar7;
			}
			if (Wardraft_CargoPlane_Destinations.MatchPrivate == false) {
				ppSVar7 = &"PUBLIC MATCH";
			}
			else {
				ppSVar7 = &"PRIVATE MATCH";
			}
			goto LAB_02caf90c;
		}
		iVar3 = Wardraft_CargoPlane_Destinations.get_Current(pMVar4);
		bVar1 = iVar3 == 3;
		if (bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			pSVar5 = Wardraft_CargoPlane_Destinations.JoinCode;
		}
		else {
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = Wardraft_Player_PlayerProfile.get_Name();
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		if (pWVar8.labelInCode == bVar1) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
				pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
			}
			if (pSVar5 == pWVar8.labelPart) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
				}
				if (pWVar8.label != null) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished != 0) {
						return pWVar8.label;
					}
					func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
					goto LAB_02cafb18;
				}
			}
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		pWVar8 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		ppSVar7 = &pWVar8.labelPart;
		*ppSVar7 = pSVar5;
		pWVar8.labelInCode = bVar1;
		func_0x026009b8(ppSVar7,pSVar5);
		if (iVar3 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = "PLANE ";
			str1 = Wardraft_CargoPlane_Destinations.JoinCode;
		LAB_02cafae8:
			pSVar6 = System_String.Concat(pSVar5,str1);
		}
		else {
			str1 = "'S PLANE";
			pSVar6 = "YOUR PLANE";
			if (0 < pSVar5._stringLength) goto LAB_02cafae8;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_CargoPlane_Destinations.label;
		*ppSVar7 = pSVar6;
		func_0x026009b8(ppSVar7,pSVar6);
		LAB_02cafb18:
		return Wardraft_CargoPlane_Destinations.label;
	}

	public static string PubLabel(string code)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o **ppSVar3;

		bVar1 = System_String.IsNullOrEmpty(code);
		if (bVar1) {
			ppSVar3 = &"";
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Inequality(code,Wardraft_CargoPlane_Destinations.pubLabelCode);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				ppSVar3 = &Wardraft_CargoPlane_Destinations.pubLabelCode;
				*ppSVar3 = code;
				func_0x026009b8(ppSVar3,code);
				pSVar2 = System_String.Concat("PUB: ",code);
				ppSVar3 = &Wardraft_CargoPlane_Destinations.pubLabel;
				*ppSVar3 = pSVar2;
				func_0x026009b8(ppSVar3,pSVar2);
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_CargoPlane_Destinations.pubLabel;
		}
		return *ppSVar3;
	}

	public static string PubLabel(string code, PartyMode mode)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *method_00;
		System_String_o **ppSVar3;

		bVar1 = System_String.IsNullOrEmpty(code);
		if (bVar1) {
			ppSVar3 = &"";
			goto LAB_02cafe2c;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.op_Inequality(code,Wardraft_CargoPlane_Destinations.pubModeCode);
		if (bVar1) {
		LAB_02cafd5c:
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			ppSVar3 = &Wardraft_CargoPlane_Destinations.pubModeCode;
			*ppSVar3 = code;
			func_0x026009b8(ppSVar3,code);
			Wardraft_CargoPlane_Destinations.pubModeMode = mode;
			pSVar2 = Wardraft_CargoPlane_PartyRules.ModeName(mode,method_00);
			bVar1 = System_String.IsNullOrEmpty(pSVar2);
			if (bVar1) {
				pSVar2 = System_String.Concat("PUB: ",code);
			}
			else {
				pSVar2 = System_String.Concat("PUB: ",code,"  -  ",pSVar2);
			}
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar3 = &Wardraft_CargoPlane_Destinations.pubModeLabel;
			*ppSVar3 = pSVar2;
			func_0x026009b8(ppSVar3,pSVar2);
		}
		else {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
			}
			if (Wardraft_CargoPlane_Destinations.pubModeMode != mode) goto LAB_02cafd5c;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo);
		}
		ppSVar3 = &Wardraft_CargoPlane_Destinations.pubModeLabel;
		LAB_02cafe2c:
		return *ppSVar3;
	}

	public static string SessionNameOf(Destination d)
	{
		int iVar1;
		Wardraft_CargoPlane_Destinations_c *method_00;
		System_String_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_String_o *pSVar4;
		bool bVar5;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((d != 2) && (d != 4)) {
			method_00 = Wardraft_CargoPlane_Destinations_TypeInfo;
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				method_00 =  func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			}
			if (d == 3) {
				pSVar4 = Wardraft_CargoPlane_Destinations.JoinCode;
				pSVar2 = "PLANE_";
			}
			else {
				pSVar4 = Wardraft_CargoPlane_Destinations.get_HomeId(method_00);
				pSVar2 = "HOME_";
			}
			if ((pSVar2 == null) || (pSVar2._stringLength == 0)) {
				bVar5 = true;
			}
			else {
				bVar5 = false;
			}
			if ((pSVar4 == null) || (pSVar4._stringLength == 0)) {
				pSVar4 = pSVar2;
				if (bVar5) {
					pSVar4 = string.Empty;
				}
			}
			else if (!bVar5) {
				iVar1 = pSVar2._stringLength;
				pSVar3 = func_0x026167fc(pSVar4._stringLength + iVar1);
				FUN_049b0c54(pSVar3,0,pSVar2);
				FUN_049b0c54(pSVar3,iVar1,pSVar4);
				pSVar4 = pSVar3;
			}
			return pSVar4;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		return Wardraft_CargoPlane_Destinations.MatchSession;
	}

	public static bool MayCreate(Destination d)
	{
		return true;
	}

	public static int CapacityOf(Destination d, int draftZoneLimit)
	{
		int iVar1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((d == 4) || (d == 2)) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar1 = Wardraft_CargoPlane_Destinations.TestMatchCapacity;
			if (0 < iVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished != 0) {
					return iVar1;
				}
				func_0x02600b6c();
				return Wardraft_CargoPlane_Destinations.TestMatchCapacity;
			}
		}
		return 10;
	}

	public static string QueueOf(Destination d, string draftZoneQueue)
	{
		System_String_o **ppSVar1;

		if (d != 2) {
			if (d == 4) {
				ppSVar1 = &"Deathmatch";
			}
			else {
				ppSVar1 = &"Plane";
			}
			draftZoneQueue = *ppSVar1;
		}
		return draftZoneQueue;
	}

	public static MapId MapOf(Destination d)
	{
		MethodInfo *extraout_x1;
		int iVar1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar1 = 1;
		if (d != 4 && d != 2) {
			iVar1 = 2;
		}
		return iVar1;
	}

	private static Destination Initial()
	{
		bool bVar1;
		int iVar2;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.PartyCode = "";
		func_0x026009b8();
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Debug.get_isDebugBuild();
		if ((bVar1) && (bVar1 = Wardraft_Maps_StartMapSettings.LaunchFlagIsWinter(), bVar1)) {
			iVar2 = 2;
		}
		else {
			iVar2 = 0;
		}
		return iVar2;
	}

	public static void ResetToStart()
	{
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar1;

		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		(pWVar1.current).hasValue = false;
		*(undefined3 *)&(pWVar1.current).field_0x1 = 0;
		(pWVar1.current).value = 0;
		return;
	}

	private static void .cctor()
	{
		Wardraft_CargoPlane_Destinations_StaticFields *pWVar1;

		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		pWVar1.MatchPartySize = 1;
		pWVar1.PartyCode = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Destinations.PubTargetCode = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Destinations.CurrentPubCode = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Destinations.LastPubSession = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Destinations.LastPubCode = "";
		func_0x026009b8();
		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		pWVar1.RejoinDeadline = -1.0;
		pWVar1.SwitchLabel = "";
		func_0x026009b8();
		Wardraft_CargoPlane_Destinations.JoinCode = "";
		func_0x026009b8();
		pWVar1 = Wardraft_CargoPlane_Destinations_TypeInfo.static_fields;
		pWVar1.LastJoinError = 0;
		pWVar1.LastJoinErrorTime = -100.0;
		return;
	}
}

