// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public static class PartyRules // TypeDefIndex: 276
{
	// Methods

	public static string Leader(IReadOnlyList<PartyMember> members, string recorded, int recordedOrder = 0, Func<string, bool> excluded)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		int iVar5;
		int iVar6;
		VirtualInvokeData *pVVar7;
		long lVar8;
		System_Collections_Generic_IReadOnlyList_PartyMember__c *pSVar9;
		ulong uVar10;
		int *piVar11;
		long lVar12;

		if (members != null) {
			pSVar9 = members.klass;
			uVar1._0_1_ = (pSVar9._2).rank;
			uVar1._1_1_ = (pSVar9._2).minimumAlignment;
			uVar10 = (ulong)uVar1;
			if (uVar10 != 0) {
				piVar11 = &((pSVar9._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo) {
						pVVar7 = pSVar9.vtable + *piVar11;
						goto LAB_02cb32fc;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pVVar7 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb32fc:
			iVar5 = (*pVVar7.methodPtr)(members,pVVar7.method);
			if (iVar5 != 0) {
				iVar5 = 0;
				lVar12 = 0;
				do {
					pSVar9 = members.klass;
					uVar2._0_1_ = (pSVar9._2).rank;
					uVar2._1_1_ = (pSVar9._2).minimumAlignment;
					uVar10 = (ulong)uVar2;
					if (uVar10 != 0) {
						piVar11 = &((pSVar9._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo)
							{
								pVVar7 = pSVar9.vtable + *piVar11;
								goto LAB_02cb3368;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb3368:
					iVar6 = (*pVVar7.methodPtr)(members,pVVar7.method);
					if (iVar6 <= iVar5) {
						if (lVar12 == 0) {
							return "";
						}
						return *(System_String_o **)(lVar12 + 0x10);
					}
					pSVar9 = members.klass;
					uVar3._0_1_ = (pSVar9._2).rank;
					uVar3._1_1_ = (pSVar9._2).minimumAlignment;
					uVar10 = (ulong)uVar3;
					if (uVar10 != 0) {
						piVar11 = &((pSVar9._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
								pVVar7 = pSVar9.vtable + *piVar11;
								goto LAB_02cb33c8;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					pVVar7 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo,0);
		LAB_02cb33c8:
					lVar8 = (*pVVar7.methodPtr)(members,iVar5,pVVar7.method);
					if (((lVar8 != 0) && (bVar4 = System_String.IsNullOrEmpty(*(System_String_o **)(lVar8 + 0x10)), !bVar4)) && ((excluded == 0x0 || (uVar10 = (*(code *)excluded.invoke_impl) (excluded.method_code,*(undefined8 *)(lVar8 + 0x10), excluded.method), (uVar10 & 1) == 0)))) {
						bVar4 = System_String.IsNullOrEmpty(recorded);
						if ((!bVar4) && (bVar4 = System_String.op_Equality(*(System_String_o **)(lVar8 + 0x10),recorded), bVar4)) {
							if (recordedOrder < 1) {
								return recorded;
							}
							if (*(int *)(lVar8 + 0x20) == recordedOrder) {
								return recorded;
							}
						}
						if ((lVar12 == 0) || (*(int *)(lVar8 + 0x20) < *(int *)(lVar12 + 0x20))) {
							lVar12 = lVar8;
						}
					}
					iVar5 = iVar5 + 1;
				} while( true );
			}
		}
		return "";
	}

	public static string StatusText(MemberStatus s, PartyMode mode)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		ppSVar2 = &"LOADING";
		switch(s) {
		case 1:
			ppSVar2 = &"IN PLANE";
			break;
		case 2:
			break;
		case 3:
			ppSVar1 = &"PLAYING DEATHMATCH";
			ppSVar2 = &"PLAYING DRAFT ZONE";
			goto code_r0x02cb35a8;
		case 4:
			ppSVar2 = &"DEAD";
			break;
		case 5:
			ppSVar2 = &"SPECTATING";
			break;
		case 6:
			ppSVar1 = &"IN LOBBY";
			ppSVar2 = &"DRAFT ZONE LOBBY";
		code_r0x02cb35a8:
			if (mode != 2) {
				ppSVar2 = ppSVar1;
			}
			break;
		default:
			ppSVar2 = &"";
		}
		return *ppSVar2;
	}

	public static string AfkSuccessor(IReadOnlyList<PartyMember> members, string leaderUid, string matchSession)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		long lVar6;
		System_Collections_Generic_IReadOnlyList_PartyMember__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;
		System_String_o **ppSVar11;
		long lVar12;

		if (members == null) {
			ppSVar11 = &"";
		}
		else {
			bVar3 = System_String.IsNullOrEmpty(matchSession);
			ppSVar11 = &"";
			if (!bVar3) {
				iVar10 = 0;
				lVar12 = 0;
				do {
					pSVar7 = members.klass;
					uVar1._0_1_ = (pSVar7._2).rank;
					uVar1._1_1_ = (pSVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar1;
					if (uVar8 != 0) {
						piVar9 = &((pSVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo)
							{
								pVVar5 = pSVar7.vtable + *piVar9;
								goto LAB_02cb369c;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb369c:
					iVar4 = (*pVVar5.methodPtr)(members,pVVar5.method);
					if (iVar4 <= iVar10) goto LAB_02cb3788;
					pSVar7 = members.klass;
					uVar2._0_1_ = (pSVar7._2).rank;
					uVar2._1_1_ = (pSVar7._2).minimumAlignment;
					uVar8 = (ulong)uVar2;
					if (uVar8 != 0) {
						piVar9 = &((pSVar7._1).interfaceOffsets).offset;
						do {
							if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
								pVVar5 = pSVar7.vtable + *piVar9;
								goto LAB_02cb36fc;
							}
							uVar8 = uVar8 - 1;
							piVar9 = piVar9 + 4;
						} while (uVar8 != 0);
					}
					pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo,0);
		LAB_02cb36fc:
					lVar6 = (*pVVar5.methodPtr)(members,iVar10,pVVar5.method);
					if ((((lVar6 != 0) && (bVar3 = System_String.IsNullOrEmpty(*(System_String_o **)(lVar6 + 0x10)), !bVar3)) && (bVar3 = System_String.op_Equality(*(System_String_o **)(lVar6 + 0x10),leaderUid), !bVar3)) && (((bVar3 = System_String.op_Inequality(*(System_String_o **)(lVar6 + 0x28),matchSession), !bVar3 && (*(byte *)(lVar6 + 0x24) - 3 < 4)) && ((lVar12 == 0 || (*(int *)(lVar6 + 0x20) < *(int *)(lVar12 + 0x20))))))) {
						lVar12 = lVar6;
					}
					iVar10 = iVar10 + 1;
				} while( true );
			}
		}
		LAB_02cb3794:
		return *ppSVar11;
		LAB_02cb3788:
		if (lVar12 != 0) {
			ppSVar11 = (System_String_o **)(lVar12 + 0x10);
		}
		goto LAB_02cb3794;
	}

	public static string ModeName(PartyMode m)
	{
		System_String_o **ppSVar1;
		System_String_o **ppSVar2;

		ppSVar1 = &"DEATHMATCH";
		if (m != 1) {
			ppSVar1 = &"";
		}
		ppSVar2 = &"DRAFT ZONE";
		if (m != 2) {
			ppSVar2 = ppSVar1;
		}
		return *ppSVar2;
	}

	public static bool PhaseRunning(byte phase)
	{
		return phase < 3;
	}

	public static bool OthersPlaying(IReadOnlyList<PartyMember> members, string localUid, string matchSession, out PartyMember inIt)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		Wardraft_CargoPlane_PartyMember_o *pWVar6;
		System_Collections_Generic_IReadOnlyList_PartyMember__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;

		*inIt = 0x0;
		func_0x026009b8(inIt,0);
		if ((members == null) || (bVar3 = System_String.IsNullOrEmpty(matchSession), bVar3)) {
			return false;
		}
		iVar10 = 0;
		do {
			pSVar7 = members.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_02cb38b0;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb38b0:
			iVar4 = (*pVVar5.methodPtr)(members,pVVar5.method);
			if (iVar4 <= iVar10) {
				return false;
			}
			pSVar7 = members.klass;
			uVar2._0_1_ = (pSVar7._2).rank;
			uVar2._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar2;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_02cb3910;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members,System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo, 0);
		LAB_02cb3910:
			pWVar6 =  (*pVVar5.methodPtr)(members,iVar10,pVVar5.method);
			if ((((pWVar6 != null) && (bVar3 = System_String.IsNullOrEmpty(pWVar6.uid), !bVar3)) && (bVar3 = System_String.op_Equality(pWVar6.uid,localUid), !bVar3)) && (bVar3 = System_String.op_Inequality(pWVar6.session,matchSession), !bVar3)) {
				if (pWVar6.status - 3 < 4) {
					if ((pWVar6.matchJoinable != false) && (pWVar6.matchPhase < 3)) goto LAB_02cb3998;
				}
				else if (pWVar6.status == 2) {
		LAB_02cb3998:
					*inIt = pWVar6;
					func_0x026009b8(inIt,pWVar6);
					return true;
				}
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}

	public static bool InMatchStatus(MemberStatus s)
	{
		return (byte)(s - 2) < 5;
	}

	public static bool CodeMatchRunning(IReadOnlyList<PartyMember> members, string localUid, string code, PartyMode preferMode, out PartyMode mode, out PartyMember inIt)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		byte bVar4;
		int iVar5;
		VirtualInvokeData *pVVar6;
		Wardraft_CargoPlane_PartyMember_o *pWVar7;
		MethodInfo *method_00;
		System_Collections_Generic_IReadOnlyList_PartyMember__c *pSVar8;
		ulong uVar9;
		int *piVar10;
		int iVar11;
		System_String_o *session;
		int iVar12;

		*mode = 0;
		*inIt = 0x0;
		func_0x026009b8(inIt,0);
		if ((members == null) || (bVar3 = System_String.IsNullOrEmpty(code), bVar3)) {
			return false;
		}
		iVar12 = 0;
		LAB_02cb3a78:
		iVar11 = 0;
		do {
			pSVar8 = members.klass;
			uVar1._0_1_ = (pSVar8._2).rank;
			uVar1._1_1_ = (pSVar8._2).minimumAlignment;
			uVar9 = (ulong)uVar1;
			if (uVar9 != 0) {
				piVar10 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo) {
						pVVar6 = pSVar8.vtable + *piVar10;
						goto LAB_02cb3adc;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb3adc:
			iVar5 = (*pVVar6.methodPtr)(members,pVVar6.method);
			if (iVar5 <= iVar11) break;
			pSVar8 = members.klass;
			uVar2._0_1_ = (pSVar8._2).rank;
			uVar2._1_1_ = (pSVar8._2).minimumAlignment;
			uVar9 = (ulong)uVar2;
			if (uVar9 != 0) {
				piVar10 = &((pSVar8._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar10 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
						pVVar6 = pSVar8.vtable + *piVar10;
						goto LAB_02cb3b3c;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pVVar6 = (VirtualInvokeData *) func_0x025e35b8(members,System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo, 0);
		LAB_02cb3b3c:
			pWVar7 =  (*pVVar6.methodPtr)(members,iVar11,pVVar6.method);
			if ((pWVar7 != null) && (bVar3 = System_String.IsNullOrEmpty(pWVar7.uid), !bVar3)) {
				method_00 = 0x0;
				bVar3 = System_String.op_Equality(pWVar7.uid,localUid);
				if ((!bVar3) && (pWVar7.status - 2 < 5)) {
					session = pWVar7.session;
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_CargoPlane_Destinations.CodeMatchModeOf(session,code,method_00);
					if ((bVar4 != 0) && ((preferMode == 0 || iVar12 != 0) || bVar4 == preferMode)) {
						*mode = bVar4;
						*inIt = pWVar7;
						func_0x026009b8(inIt,pWVar7);
						return true;
					}
				}
			}
			iVar11 = iVar11 + 1;
		} while( true );
		if (preferMode == 0) {
			return false;
		}
		iVar12 = iVar12 + 1;
		if (iVar12 == 2) {
			return false;
		}
		goto LAB_02cb3a78;
	}

	public static bool AnyoneIn(IReadOnlyList<PartyMember> members, string matchSession)
	{
		ushort uVar1;
		ushort uVar2;
		bool bVar3;
		int iVar4;
		VirtualInvokeData *pVVar5;
		long lVar6;
		System_Collections_Generic_IReadOnlyList_PartyMember__c *pSVar7;
		ulong uVar8;
		int *piVar9;
		int iVar10;

		if ((members == null) || (bVar3 = System_String.IsNullOrEmpty(matchSession), bVar3)) {
			return false;
		}
		iVar10 = 0;
		do {
			pSVar7 = members.klass;
			uVar1._0_1_ = (pSVar7._2).rank;
			uVar1._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar1;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_02cb3cf8;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members, System_Collections_Generic_IReadOnlyCollection<PartyMember>_TypeInfo,0);
		LAB_02cb3cf8:
			iVar4 = (*pVVar5.methodPtr)(members,pVVar5.method);
			if (iVar4 <= iVar10) {
				return false;
			}
			pSVar7 = members.klass;
			uVar2._0_1_ = (pSVar7._2).rank;
			uVar2._1_1_ = (pSVar7._2).minimumAlignment;
			uVar8 = (ulong)uVar2;
			if (uVar8 != 0) {
				piVar9 = &((pSVar7._1).interfaceOffsets).offset;
				do {
					if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar9 + -2)).interfaceType == System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo) {
						pVVar5 = pSVar7.vtable + *piVar9;
						goto LAB_02cb3d58;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			pVVar5 = (VirtualInvokeData *) func_0x025e35b8(members,System_Collections_Generic_IReadOnlyList<PartyMember>_TypeInfo, 0);
		LAB_02cb3d58:
			lVar6 = (*pVVar5.methodPtr)(members,iVar10,pVVar5.method);
			if ((((lVar6 != 0) && (bVar3 = System_String.op_Inequality(*(System_String_o **)(lVar6 + 0x28),matchSession), !bVar3)) && (*(char *)(lVar6 + 0x24) != '\x01')) && ((*(char *)(lVar6 + 0x24) == '\x02' || (*(byte *)(lVar6 + 0x38) < 3)))) {
				return true;
			}
			iVar10 = iVar10 + 1;
		} while( true );
	}
}

