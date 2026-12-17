// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private sealed class PartySelfTest.Fake.<>c__DisplayClass18_0 // TypeDefIndex: 1354
{
	// Fields
	public PartyMember m; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <PublishLocal>b__0(PartyMember y)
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

		pSVar4 = y.uid;
		pSVar9 = this.m.uid;
		if (pSVar4 == pSVar9) {
			return true;
		}
		if (pSVar4 != null) {
			if (pSVar9 == null) {
				return false;
			}
			if (pSVar4._stringLength != pSVar9._stringLength) {
				return false;
			}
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
}

// Namespace: 
[CompilerGenerated]
private sealed class PartySelfTest.Fake.<>c__DisplayClass20_0 // TypeDefIndex: 1355
{
	// Fields
	public string uid; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <OrderOf>b__0(PartyMember y)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = y.uid;
		pSVar8 = this.uid;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)pSVar10._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PartySelfTest.Fake.<>c__DisplayClass24_0 // TypeDefIndex: 1356
{
	// Fields
	public string uid; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Remove>b__0(PartyMember x)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = x.uid;
		pSVar8 = this.uid;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)pSVar10._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
private sealed class PartySelfTest.Fake : IPartyTransport // TypeDefIndex: 1357
{
	// Fields
	public readonly List<PartyMember> members; // 0x10
	public string L; // 0x18
	public string S; // 0x20
	public PartyMode M; // 0x28
	public PartyMode SM; // 0x29
	public int LO; // 0x2C
	public int nextOrder; // 0x30
	public string me; // 0x38
	public bool master; // 0x40
	public string code; // 0x48
	public int refused; // 0x50

	// Properties
	public bool Synced { get; }
	public string JoinedCode { get; }
	public bool IsChannelMaster { get; }

	// Methods

	public void Join(string c)
	{
		ulong *puVar1;
		System_String_o *pSVar2;
		char cVar3;
		bool bVar4;
		System_String_o **ppSVar5;

		pSVar2 = "";
		if (c != null) {
			pSVar2 = c;
		}
		if (this != null) {
			ppSVar5 = &this.code;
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
		ThrowNullReferenceException();
	}

	public bool get_Synced()
	{
		if (this.code != null) {
			return 0 < this.code._stringLength;
		}
		ThrowNullReferenceException();
	}

	public string get_JoinedCode()
	{
		return this.code;
	}

	public bool get_IsChannelMaster()
	{
		return this.master;
	}

	public void PublishLocal(PartyMember m)
	{
		System_String_o *pSVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		System_Predicate_object__o *__this_01;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		System_Collections_Generic_List_object__o *__this_02;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		System_Collections_Generic_List_PartyMember__o *pSVar12;
		byte bVar13;
		Il2CppObject *pIVar14;
		int iVar15;
		float fVar16;
		undefined1 auVar17 [16];

		__this_00 =  func_0x02600c80(Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass18_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 == null) {
		LAB_02abca38:
			ThrowNullReferenceException();
		}
		pIVar14 = __this_00 + 1;
		pIVar14.klass = m;
		func_0x026009b8(pIVar14,m);
		pSVar12 = this.members;
		__this_01 = func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
		System_Predicate<object>.ctor(__this_01,__this_00, (longlong) Method_Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass18_0_<PublishLocal>b__0__, 0x0);
		if (pSVar12 == null) goto LAB_02abca38;
		pWVar3 =  System_Collections_Generic_List<object>.Find(pSVar12, __this_01,  Method_System_Collections_Generic_List<PartyMember>_Find__);
		if (pWVar3 != null) {
			iVar15 = pWVar3.order;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,pIVar14.klass);
			pWVar3.order = iVar15;
		}
		pSVar12 = this.members;
		__this_02 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_02,pSVar12, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar15 = this.LO;
		bVar13 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar15;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar12 = pWVar6.static_fields.Members;
			if ((pSVar12 == null) || (__this_02 == null)) break;
			if (pSVar12._size <= __this_02._size) {
				if (__this_02._size < 1) goto LAB_02cb4f48;
				iVar15 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar12 = Wardraft_CargoPlane_Party.Members;
				if (pSVar12 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar12,pSVar12._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_CargoPlane_Party.Members;
			if (pSVar12 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar15,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_02,iVar15,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar15 = iVar15 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_02._size <= iVar15) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar12 = pWVar6.static_fields.Members;
			if (pSVar12 == null) goto LAB_02cb5434;
			if (pSVar12._size <= iVar15) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar12 = Wardraft_CargoPlane_Party.Members;
				}
				auVar17 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar17._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar17._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar12 == null) goto LAB_02cb5434;
				pWVar8 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar12._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar12._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar12,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar13) goto LAB_02cb5034;
			fVar16 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar16 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar13 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar13;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar15 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar15 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar15 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar15 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public void SetLeader(string expected, string leader, int order)
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		byte bVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		int iVar14;
		float fVar15;
		undefined1 auVar16 [16];

		pSVar5 = "";
		if (expected != null) {
			pSVar5 = expected;
		}
		bVar2 = System_String.op_Inequality(this.L,pSVar5);
		if (bVar2) {
			this.refused = this.refused + 1;
			return;
		}
		this.L = leader;
		func_0x026009b8(&this.L,leader);
		this.LO = order;
		pSVar13 = this.members;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,pSVar13, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar14 = this.LO;
		bVar12 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar14;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if ((pSVar13 == null) || (__this_00 == null)) break;
			if (pSVar13._size <= __this_00._size) {
				if (__this_00._size < 1) goto LAB_02cb4f48;
				iVar14 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar13 = Wardraft_CargoPlane_Party.Members;
				if (pSVar13 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar13,pSVar13._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_CargoPlane_Party.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar13,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar14 = iVar14 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_00._size <= iVar14) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			if (pSVar13._size <= iVar14) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar13 = Wardraft_CargoPlane_Party.Members;
				}
				auVar16 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar16._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar16._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar13 == null) goto LAB_02cb5434;
				pWVar8 = pSVar13._items;
				pSVar13._version = pSVar13._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar13._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar13._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar13,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar12) goto LAB_02cb5034;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar15 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar12 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar12;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar14 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar14 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar14 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public int OrderOf(string uid)
	{
		int iVar1;
		Il2CppObject *pIVar2;
		System_Predicate_object__o *__this_00;
		System_Collections_Generic_List_PartyMember__o *__this_01;

		pIVar2 =  func_0x02600c80(Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass20_0_TypeInfo);
		System_Object.ctor(pIVar2);
		if (pIVar2 != null) {
			pIVar2[1].klass = uid;
			func_0x026009b8(pIVar2 + 1,uid);
			__this_01 = this.members;
			__this_00 =  func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
			System_Predicate<object>.ctor(__this_00,pIVar2, (longlong) Method_Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass20_0_<OrderOf>b__0__, 0x0);
			if (__this_01 != null) {
				pIVar2 = System_Collections_Generic_List<object>.Find(__this_01, __this_00,  Method_System_Collections_Generic_List<PartyMember>_Find__);
				iVar1 = 0;
				if (pIVar2 != null) {
					iVar1 = *(int *)&pIVar2[2].klass;
				}
				return iVar1;
			}
		}
		ThrowNullReferenceException();
	}

	public void SetMode(string leader, PartyMode mode)
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		byte bVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		int iVar14;
		float fVar15;
		undefined1 auVar16 [16];

		bVar2 = System_String.op_Inequality(this.L,leader);
		if (bVar2) {
			this.refused = this.refused + 1;
			return;
		}
		this.M = mode;
		pSVar13 = this.members;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,pSVar13, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar14 = this.LO;
		bVar12 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar14;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if ((pSVar13 == null) || (__this_00 == null)) break;
			if (pSVar13._size <= __this_00._size) {
				if (__this_00._size < 1) goto LAB_02cb4f48;
				iVar14 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar13 = Wardraft_CargoPlane_Party.Members;
				if (pSVar13 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar13,pSVar13._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_CargoPlane_Party.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar13,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar14 = iVar14 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_00._size <= iVar14) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			if (pSVar13._size <= iVar14) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar13 = Wardraft_CargoPlane_Party.Members;
				}
				auVar16 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar16._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar16._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar13 == null) goto LAB_02cb5434;
				pWVar8 = pSVar13._items;
				pSVar13._version = pSVar13._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar13._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar13._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar13,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar12) goto LAB_02cb5034;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar15 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar12 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar12;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar14 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar14 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar14 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public void SetMatch(string expected, string session, PartyMode mode)
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		byte bVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		int iVar14;
		float fVar15;
		undefined1 auVar16 [16];

		pSVar5 = "";
		if (expected != null) {
			pSVar5 = expected;
		}
		bVar2 = System_String.op_Inequality(this.S,pSVar5);
		if (bVar2) {
			this.refused = this.refused + 1;
			return;
		}
		pSVar5 = "";
		if (session != null) {
			pSVar5 = session;
		}
		this.S = pSVar5;
		func_0x026009b8(&this.S);
		this.SM = mode;
		pSVar13 = this.members;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,pSVar13, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar14 = this.LO;
		bVar12 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar14;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if ((pSVar13 == null) || (__this_00 == null)) break;
			if (pSVar13._size <= __this_00._size) {
				if (__this_00._size < 1) goto LAB_02cb4f48;
				iVar14 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar13 = Wardraft_CargoPlane_Party.Members;
				if (pSVar13 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar13,pSVar13._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_CargoPlane_Party.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar13,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar14 = iVar14 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_00._size <= iVar14) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			if (pSVar13._size <= iVar14) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar13 = Wardraft_CargoPlane_Party.Members;
				}
				auVar16 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar16._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar16._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar13 == null) goto LAB_02cb5434;
				pWVar8 = pSVar13._items;
				pSVar13._version = pSVar13._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar13._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar13._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar13,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar12) goto LAB_02cb5034;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar15 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar12 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar12;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar14 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar14 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar14 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public PartyMember Add(string uid)
	{
		int iVar1;
		uint uVar2;
		Wardraft_CargoPlane_PartyMember_o *__this_00;
		System_String_o *pSVar3;
		System_Collections_Generic_List_PartyMember__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		Wardraft_CargoPlane_PartyMember_array *pWVar5;

		__this_00 =  func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
		Wardraft_CargoPlane_PartyMember.ctor(__this_00);
		if (__this_00 != null) {
			__this_00.uid = uid;
			func_0x026009b8(&__this_00.uid,uid);
			if (uid != null) {
				pSVar3 = System_String.ToUpperInvariant(uid);
				__this_00.name = pSVar3;
				func_0x026009b8(&__this_00.name,pSVar3);
				iVar1 = this.nextOrder;
				this.nextOrder = iVar1 + 1;
				__this_00.order = iVar1;
				__this_00.status = 1;
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				__this_01 = this.members;
				if (__this_01 != null) {
					pWVar5 = __this_01._items;
					__this_01._version = __this_01._version + 1;
					if (pWVar5 != null) {
						uVar2 = __this_01._size;
						if (uVar2 < (uint)pWVar5.Length) {
							__this_01._size = uVar2 + 1;
							pWVar5[(int)uVar2] = __this_00;
							func_0x026009b8(pWVar5.m_Items + (int)uVar2,__this_00);
							pMVar4 = extraout_x1;
						}
						else {
							System_Collections_Generic_List<object>.AddWithResize(__this_01, __this_00, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
							pMVar4 = extraout_x1_00;
						}
						Wardraft_Dev_PartySelfTest_Fake.Push(this,pMVar4);
						return __this_00;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Remove(string uid)
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Il2CppObject *__this_01;
		System_Predicate_object__o *__this_02;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		System_Collections_Generic_List_PartyMember__o *pSVar12;
		byte bVar13;
		int iVar14;
		float fVar15;
		undefined1 auVar16 [16];

		__this_01 =  func_0x02600c80(Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass24_0_TypeInfo);
		System_Object.ctor(__this_01);
		if (__this_01 == null) {
		LAB_02abcfe8:
			ThrowNullReferenceException();
		}
		__this_01[1].klass = uid;
		func_0x026009b8(__this_01 + 1,uid);
		pSVar12 = this.members;
		__this_02 = func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
		System_Predicate<object>.ctor(__this_02,__this_01, (longlong)Method_Wardraft_Dev_PartySelfTest_Fake_<>c__DisplayClass24_0_<Remove>b__0__, 0x0);
		if (pSVar12 == null) goto LAB_02abcfe8;
		System_Collections_Generic_List<object>.RemoveAll(pSVar12,__this_02,Method_System_Collections_Generic_List<PartyMember>_RemoveAll__);
		pSVar12 = this.members;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_00,pSVar12, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar14 = this.LO;
		bVar13 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar14;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar12 = pWVar6.static_fields.Members;
			if ((pSVar12 == null) || (__this_00 == null)) break;
			if (pSVar12._size <= __this_00._size) {
				if (__this_00._size < 1) goto LAB_02cb4f48;
				iVar14 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar12 = Wardraft_CargoPlane_Party.Members;
				if (pSVar12 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar12,pSVar12._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar12 = Wardraft_CargoPlane_Party.Members;
			if (pSVar12 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar12,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar14 = iVar14 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_00._size <= iVar14) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar12 = pWVar6.static_fields.Members;
			if (pSVar12 == null) goto LAB_02cb5434;
			if (pSVar12._size <= iVar14) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar12 = Wardraft_CargoPlane_Party.Members;
				}
				auVar16 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar16._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar16._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar12 == null) goto LAB_02cb5434;
				pWVar8 = pSVar12._items;
				pSVar12._version = pSVar12._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar12._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar12._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar12,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar13) goto LAB_02cb5034;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar15 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar13 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar13;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar14 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar14 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar14 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_00;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public void Push()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_Collections_Generic_List_object__o *__this_00;
		Wardraft_CargoPlane_PartyMember_o *pWVar3;
		Wardraft_CargoPlane_PartyMember_o *o;
		MethodInfo *pMVar4;
		MethodInfo *method_00;
		System_String_o *pSVar5;
		System_String_array *values;
		Wardraft_CargoPlane_Party_c *pWVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		uint uVar7;
		Wardraft_CargoPlane_PartyMember_array *pWVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_String_o *pSVar10;
		System_String_o **ppSVar11;
		byte bVar12;
		System_Collections_Generic_List_PartyMember__o *pSVar13;
		int iVar14;
		float fVar15;
		undefined1 auVar16 [16];

		pSVar13 = this.members;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00,pSVar13, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		iVar14 = this.LO;
		bVar12 = this.M;
		pSVar5 = this.L;
		pSVar10 = this.S;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		Wardraft_CargoPlane_Party._RecordedLeaderOrder_k__BackingField = iVar14;
		while( true ) {
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if ((pSVar13 == null) || (__this_00 == null)) break;
			if (pSVar13._size <= __this_00._size) {
				if (__this_00._size < 1) goto LAB_02cb4f48;
				iVar14 = 0;
				goto LAB_02cb4e34;
			}
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar13 = Wardraft_CargoPlane_Party.Members;
				if (pSVar13 == null) break;
			}
			System_Collections_Generic_List<object>.RemoveAt(pSVar13,pSVar13._size + -1, Method_System_Collections_Generic_List<PartyMember>_RemoveAt__);
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		goto LAB_02cb5434;
		while( true ) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar13 = Wardraft_CargoPlane_Party.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			pWVar3 =  System_Collections_Generic_List<object>.get_Item(pSVar13,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			pMVar4 = Method_System_Collections_Generic_List<PartyMember>_get_Item__;
			o =  System_Collections_Generic_List<object>.get_Item(__this_00,iVar14,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
			if (pWVar3 == null) goto LAB_02cb5434;
			Wardraft_CargoPlane_PartyMember.CopyFrom(pWVar3,o,pMVar4);
			iVar14 = iVar14 + 1;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			if (__this_00._size <= iVar14) break;
		LAB_02cb4e34:
			if ((pWVar6._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			}
			pSVar13 = pWVar6.static_fields.Members;
			if (pSVar13 == null) goto LAB_02cb5434;
			if (pSVar13._size <= iVar14) {
				if ((pWVar6._2).cctor_finished == 0) {
					func_0x02600b6c();
					pSVar13 = Wardraft_CargoPlane_Party.Members;
				}
				auVar16 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
				pWVar3 = auVar16._0_8_;
				Wardraft_CargoPlane_PartyMember.ctor(pWVar3,auVar16._8_8_);
				pMVar4 = Method_System_Collections_Generic_List<PartyMember>_Add__;
				if (pSVar13 == null) goto LAB_02cb5434;
				pWVar8 = pSVar13._items;
				pSVar13._version = pSVar13._version + 1;
				if (pWVar8 == null) goto LAB_02cb5434;
				uVar7 = pSVar13._size;
				if (uVar7 < (uint)pWVar8.Length) {
					pSVar13._size = uVar7 + 1;
					pWVar8[(int)uVar7] = pWVar3;
					func_0x026009b8(pWVar8.m_Items + (int)uVar7,pWVar3);
				}
				else {
					System_Collections_Generic_List<object>.AddWithResize(pSVar13,pWVar3, *(MethodInfo_3555838 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
				}
			}
		}
		LAB_02cb4f48:
		pSVar1 = "";
		if (pSVar5 != null) {
			pSVar1 = pSVar5;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
		*ppSVar11 = pSVar1;
		func_0x026009b8(ppSVar11,pSVar1);
		uVar7 = Wardraft_CargoPlane_Party.pendingPick;
		if ((int)uVar7 < 0) {
		LAB_02cb5034:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
			Wardraft_CargoPlane_Party.pendingPick = -1;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar7 = Wardraft_CargoPlane_Party.pendingPick;
			}
			if ((uVar7 & 0xff) == (uint)bVar12) goto LAB_02cb5034;
			fVar15 = UnityEngine_Time.get_unscaledTime();
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			if (2.5 <= fVar15 - pWVar9.pendingPickAt) goto LAB_02cb5034;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
			}
			bVar12 = (byte)pWVar9.pendingPick;
			pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
		}
		if ((pWVar6._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		if (uVar7 == 0) {
			func_0x02600b6c();
			uVar7 = (Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished;
		}
		Wardraft_CargoPlane_Party._Mode_k__BackingField = bVar12;
		pSVar5 = "";
		if (pSVar10 != null) {
			pSVar5 = pSVar10;
		}
		if (uVar7 == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar11 = &Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		*ppSVar11 = pSVar5;
		pMVar4 = func_0x026009b8(ppSVar11,pSVar5);
		Wardraft_CargoPlane_Party.RecomputeMatch(pMVar4);
		pSVar5 = Wardraft_CargoPlane_Party.get_LeaderUid(method_00);
		bVar2 = System_String.op_Inequality(pSVar5,Wardraft_CargoPlane_Party.lastLeader);
		if (!bVar2) {
		LAB_02cb538c:
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar14 = Wardraft_CargoPlane_Party._Version_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_Party._Version_k__BackingField = iVar14 + 1;
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.lastLeader;
		if (pSVar10 != null) {
			if (0 < pSVar10._stringLength) {
				if (pSVar5 == null) goto LAB_02cb5434;
				if (0 < pSVar5._stringLength) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar14 = Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_CargoPlane_Party._LeaderChanges_k__BackingField = iVar14 + 1;
				}
			}
			values = func_0x02600adc(string___TypeInfo,7);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = "[Party] leader of '";
					func_0x026009b8();
					pWVar6 = Wardraft_CargoPlane_Party_TypeInfo;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						pWVar6 = func_0x02600b6c();
					}
					pSVar10 = Wardraft_CargoPlane_Party.get_Code(pWVar6);
					if (1 < (uint)values.Length) {
						values[1] = pSVar10;
						func_0x026009b8(values.m_Items + 1,pSVar10);
						if (2 < (uint)values.Length) {
							values[2] = "': ";
							func_0x026009b8();
							pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,method_01);
							if (pWVar3 == null) {
								ppSVar11 = &"-";
							}
							else {
								pMVar4 = extraout_x1_00;
								if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar4 = extraout_x1_01;
								}
								pWVar3 = Wardraft_CargoPlane_Party.Find(pSVar5,pMVar4);
								if (pWVar3 == null) goto LAB_02cb5434;
								ppSVar11 = &pWVar3.name;
							}
							if (3 < (uint)values.Length) {
								values[3] = *ppSVar11;
								func_0x026009b8(values.m_Items + 3);
								if (4 < (uint)values.Length) {
									values[4] = " (";
									func_0x026009b8(values.m_Items + 4);
									if (5 < (uint)values.Length) {
										values[5] = pSVar5;
										func_0x026009b8(values.m_Items + 5,pSVar5);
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
											*ppSVar11 = pSVar5;
											func_0x026009b8(ppSVar11,pSVar5);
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

	public void .ctor()
	{
		System_Collections_Generic_List_PartyMember__o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		this.members = __this_00;
		func_0x026009b8(&this.members,__this_00);
		this.L = "";
		func_0x026009b8();
		this.S = "";
		func_0x026009b8();
		this.nextOrder = 1;
		this.master = true;
		this.code = "";
		func_0x026009b8();
		return;
	}
}

// Namespace: 
private sealed class PartySelfTest.FakePlane : IPlaneTransport // TypeDefIndex: 1358
{
	// Properties
	public bool Online { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }

	// Methods

	public bool get_Online()
	{
		return true;
	}

	public int get_LocalActor()
	{
		return 1;
	}

	public int get_MasterActor()
	{
		return 1;
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		float fVar2;
		double dVar3;
		double dVar4;
		double dStack_28;

		fVar2 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar4 = (double)(fVar2 * 1000.0);
		dVar3 = (double)func_0x05699b50(dVar4,&dStack_28);
		if (0.0 <= fVar2 * 1000.0) {
			if (dVar3 != 0.5) {
				dStack_28 = (double)(long)(dVar4 + 0.5);
				goto LAB_02abd21c;
			}
			dVar3 = 1.0;
		}
		else {
			if (dVar3 != -0.5) {
				dStack_28 = (double)(long)(dVar4 + -0.5);
				goto LAB_02abd21c;
			}
			dVar3 = -1.0;
		}
		if (((long)dStack_28 & 1U) != 0) {
			dStack_28 = dStack_28 + dVar3;
		}
		LAB_02abd21c:
		iVar1 = -0x80000000;
		if (dStack_28 != INFINITY) {
			iVar1 = (int)dStack_28;
		}
		return iVar1;
	}

	public void Send(PlaneEventCode code, byte[] payload, int targetActor)
	{
		return;
	}

	public void GetActors(List<int> into)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Int32_array *pSVar3;

		pMVar2 = Method_System_Collections_Generic_List<int>_Add__;
		if (into != null) {
			pSVar3 = into._items;
			into._size = 0;
			into._version = into._version + 2;
			if (pSVar3 != null) {
				if ((int)pSVar3.Length != 0) {
					into._size = 1;
					pSVar3[0] = 1;
					return;
				}
				uVar1 = into._size;
				FUN_035f38b4(into,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70) + 0x20) + 0xc0) + 0x78));
				pSVar3 = into._items;
				into._size = uVar1 + 1;
				if (pSVar3 != null) {
					if (uVar1 < (uint)pSVar3.Length) {
						pSVar3[(int)uVar1] = 1;
						return;
					}
					ThrowIndexOutOfRangeException();
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException(this);
	}

	public Transform RemoteHand(int actor, bool left)
	{
		return 0x0;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class PartySelfTest.<>c // TypeDefIndex: 1359
{
	// Fields
	public static readonly PartySelfTest.<>c <>9; // 0x0
	public static Predicate<PartyMember> <>9__18_0; // 0x8
	public static Predicate<PartyMember> <>9__18_1; // 0x10
	public static Func<string, bool> <>9__18_3; // 0x18

	// Methods

	private static void .cctor()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PartySelfTest___c_o *this;
		Wardraft_Dev_PartySelfTest___c_StaticFields *pWVar4;

		this =  func_0x02600c80(Wardraft_Dev_PartySelfTest_<>c_TypeInfo);
		System_Object.ctor(this);
		Wardraft_Dev_PartySelfTest_<>c.__9 = this;
		pWVar4 = Wardraft_Dev_PartySelfTest_<>c_TypeInfo.static_fields;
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

	internal bool <Test>b__18_0(PartyMember x)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (x == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = x.uid;
		if (pSVar4 == "cat") {
			return true;
		}
		if (pSVar4 != null) {
			if ("cat" == null) {
				return false;
			}
			if (pSVar4._stringLength != "cat"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"cat"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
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
		return false;
	}

	internal bool <Test>b__18_1(PartyMember x)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (x == null) {
			ThrowNullReferenceException(this);
		}
		pSVar4 = x.uid;
		if (pSVar4 == "dan") {
			return true;
		}
		if (pSVar4 != null) {
			if ("dan" == null) {
				return false;
			}
			if (pSVar4._stringLength != "dan"._stringLength) {
				return false;
			}
			puVar1 = &pSVar4._firstChar;
			puVar2 = &"dan"._firstChar;
			lVar9 = (long)pSVar4._stringLength << 1;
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
		return false;
	}

	internal bool <Test>b__18_3(string u)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		long lVar8;

		if (u == "zed") {
			return true;
		}
		if (u == null) {
			return false;
		}
		if ("zed" != null) {
			if (u._stringLength != "zed"._stringLength) {
				return false;
			}
			puVar1 = &u._firstChar;
			puVar2 = &"zed"._firstChar;
			lVar8 = (long)u._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar8,0);
				uVar5 = FUN_04b9ca60(lVar8,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar8 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar8,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar8) == *(long *)((long)puVar2 + lVar8);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PartySelfTest.<>c__DisplayClass18_0 // TypeDefIndex: 1360
{
	// Fields
	public string me; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Test>b__2(PartyMember x)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = x.uid;
		pSVar8 = this.me;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 != null) {
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)pSVar10._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Test>b__4(string u)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;

		bVar3 = System_String.op_Equality(u,"zed");
		if (bVar3) {
			return true;
		}
		pSVar8 = this.me;
		if (u == pSVar8) {
			return true;
		}
		if (u != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (u._stringLength != pSVar8._stringLength) {
				return false;
			}
			puVar1 = &u._firstChar;
			puVar2 = &pSVar8._firstChar;
			lVar9 = (long)u._stringLength << 1;
			if (puVar1 != puVar2) {
				lVar4 = FUN_04b9ca54(0,0,lVar9,0);
				uVar5 = FUN_04b9ca60(lVar9,0);
				uVar6 = FUN_04b9ca6c(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_04b9ca80(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_04b9ca6c(lVar9,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_04bab9fc(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_04b9ca78(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_04b9ca6c(uVar5,0);
				uVar7 = FUN_04b9ca6c(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_04b9ca78(lVar4,1,0);
						uVar6 = FUN_04b9ca6c(uVar5,0);
						uVar7 = FUN_04b9ca6c(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class PartySelfTest.<Test>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1361
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public PartySelfTest <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		byte bVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		Il2CppObject *pIVar6;
		System_Text_StringBuilder_o *pSVar7;
		System_Text_StringBuilder_o **ppSVar8;
		Wardraft_Dev_PartySelfTest_Fake_o *__this_00;
		Il2CppClass *pIVar9;
		System_String_o *pSVar10;
		System_Predicate_PartyMember__o **ppSVar11;
		Il2CppObject *pIVar12;
		Wardraft_CargoPlane_PartyMember_o *pWVar13;
		System_String_o *pSVar14;
		System_String_array *values;
		System_String_o *what;
		System_Func_string__bool__o **ppSVar15;
		System_Collections_Generic_List_object__o *pSVar16;
		System_Random_o *__this_01;
		Il2CppObject *pIVar17;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *pMVar18;
		MethodInfo *in_x4;
		MethodInfo *pMVar19;
		Wardraft_Dev_PartySelfTest_o *__this_02;
		int *piVar20;
		System_Collections_Generic_List_PartyMember__o *pSVar21;
		Wardraft_CargoPlane_PartyDriver_o *x;
		System_Predicate_object__o *pSVar22;
		System_Func_string__bool__o *pSVar23;
		Wardraft_CargoPlane_PlaneParty_o *pWVar24;
		System_String_o **ppSVar25;
		Wardraft_Dev_PartySelfTest___c_o *pWVar26;
		System_String_o **ppSVar27;
		int iVar28;
		void **ppvVar29;
		System_Func_string__bool__o *pSVar30;
		int iVar31;
		Wardraft_CargoPlane_IPlaneTransport_o *pWVar32;
		undefined1 auVar33 [16];
		int iStack_f4;
		int iStack_f0;
		undefined4 uStack_ec;
		undefined8 uStack_e8;
		Wardraft_CargoPlane_IPartyTransport_o **ppWStack_e0;
		System_String_o **ppSStack_d8;
		Wardraft_CargoPlane_PartyDriver_o **ppWStack_d0;
		undefined1 *puStack_c8;
		undefined4 uStack_b8;
		int iStack_ac;
		Wardraft_CargoPlane_PartyMember_o *pWStack_a8;
		System_String_o *pSStack_a0;
		System_String_o *pSStack_98;
		System_String_o *pSStack_90;
		System_String_o *pSStack_88;
		undefined1 auStack_7c [4];
		Wardraft_CargoPlane_PartyDriver_o *pWStack_78;
		System_String_o *pSStack_70;
		Wardraft_CargoPlane_IPartyTransport_o *pWStack_68;

		pSStack_70 = 0x0;
		pWStack_68 = 0x0;
		pWStack_78 = 0x0;
		pSStack_90 = 0x0;
		pSStack_88 = 0x0;
		pSStack_a0 = 0x0;
		pSStack_98 = 0x0;
		pWStack_a8 = 0x0;
		iStack_ac = 0;
		uStack_b8 = 0;
		if (this.__1__state != 0) {
			return false;
		}
		__this_02 = this.__4__this;
		this.__1__state = -1;
		pIVar6 =  func_0x02600c80(Wardraft_Dev_PartySelfTest_<>c__DisplayClass18_0_TypeInfo,method);
		System_Object.ctor(pIVar6);
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_PartySelfTest._Running_k__BackingField = true;
		if (__this_02 == null) goto LAB_02ac00f4;
		piVar20 = &__this_02.fails;
		*piVar20 = 0;
		pSVar7 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(pSVar7,"=== Party self-test (stable leader across plane / match, mode lock, late join) ===\n");
		ppSVar8 = &__this_02.r;
		*ppSVar8 = pSVar7;
		func_0x026009b8(ppSVar8,pSVar7);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWStack_68 = Wardraft_CargoPlane_Party.Transport;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSStack_70 = Wardraft_CargoPlane_Destinations.PartyCode;
		x = Wardraft_CargoPlane_PartyDriver._Instance_k__BackingField;
		pWStack_78 = x;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02ac00f4;
			auStack_7c[0] = UnityEngine_Behaviour.get_enabled(x);
		}
		else {
			auStack_7c[0] = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar18 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (x == null) goto LAB_02ac00f4;
			pMVar18 = 0x0;
			UnityEngine_Behaviour.set_enabled(x,false);
		}
		auVar33 = func_0x02600c80(Wardraft_Dev_PartySelfTest_Fake_TypeInfo);
		__this_00 = auVar33._0_8_;
		Wardraft_Dev_PartySelfTest_Fake.ctor(__this_00,auVar33._8_8_);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Party.Transport = __this_00;
		func_0x026009b8(Wardraft_CargoPlane_Party_TypeInfo.static_fields,__this_00);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.PartyCode = "PTEST";
		func_0x026009b8();
		if (__this_00 == null) goto LAB_02ac00f4;
		Wardraft_Dev_PartySelfTest_Fake.Join(__this_00,"PTEST",pMVar18);
		pIVar9 = Wardraft_CargoPlane_Party.get_LocalUid();
		if (pIVar6 == null) goto LAB_02ac00f4;
		pIVar17 = pIVar6 + 1;
		pIVar17.klass = pIVar9;
		func_0x026009b8(pIVar17,pIVar9);
		ppWStack_e0 = &pWStack_68;
		ppSStack_d8 = &pSStack_70;
		ppWStack_d0 = &pWStack_78;
		puStack_c8 = auStack_7c;
		uStack_e8 = 0;
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,pIVar17.klass,pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.get_Synced();
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
			bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
			if (!bVar1) goto LAB_02abdcf4;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
		}
		else {
		LAB_02abdcf4:
			bVar1 = false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("empty code joined: I lead it (",pSVar10,")");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		Wardraft_CargoPlane_Party.Maintain(0.0);
		ppSVar25 = &__this_00.L;
		bVar1 = System_String.op_Equality(*ppSVar25,pIVar17.klass);
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("the channel master records the leader (",*ppSVar25,")");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,"bob",pSVar10);
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,"cat",pSVar10);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar21 = Wardraft_CargoPlane_Party.Members;
			bVar1 = pSVar21._size == 3;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B and C joined: still me",pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.PickMode(1);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party._Mode_k__BackingField == 1;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"the leader picks DEATHMATCH",pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.HandOff("bob");
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
			bVar1 = System_String.op_Equality(pSVar10,"bob");
			if (!bVar1) goto LAB_02abdf7c;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
			bVar1 = (bool)(~bVar1 & 1);
		}
		else {
		LAB_02abdf7c:
			bVar1 = false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pSVar10 = System_String.Concat("hand-off to B: leader ",pSVar10);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		bVar1 = Wardraft_CargoPlane_Party.HandOff("cat");
		Wardraft_Dev_PartySelfTest.Check(__this_02,(bool)(~bVar1 & 1),"a non-leader can't hand off",pMVar18);
		iVar3 = __this_00.refused;
		bVar1 = Wardraft_CargoPlane_Party.PickMode(2);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party._Mode_k__BackingField == 1;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"a non-leader's pick: refused locally",pMVar18);
		Wardraft_Dev_PartySelfTest_Fake.SetMode(__this_00,pIVar17.klass,2,pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 1) {
			bVar1 = __this_00.refused == iVar3 + 1;
		}
		else {
			bVar1 = false;
		}
		pSVar10 = "a forged non-leader pick: refused by the compare-and-set";
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"a forged non-leader pick: refused by the compare-and-set",pMVar18);
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,"bob",pSVar10);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("the leader left: the longest-present member leads at once (",pSVar10,") before any re-record");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		Wardraft_CargoPlane_Party.Maintain(1.0);
		bVar1 = System_String.op_Equality(*ppSVar25,pIVar17.klass);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"the master re-records the leader",pMVar18);
		pSVar21 = __this_00.members;
		if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PartySelfTest_<>c_TypeInfo);
		}
		pSVar22 =  Wardraft_Dev_PartySelfTest_<>c.__9__18_0;
		if (pSVar22 == null) {
			if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_PartySelfTest_<>c_TypeInfo);
			}
			pWVar26 = Wardraft_Dev_PartySelfTest_<>c.__9;
			pSVar22 = func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
			pMVar18 = 0x0;
			System_Predicate<object>.ctor(pSVar22,pWVar26, (longlong)Method_Wardraft_Dev_PartySelfTest_<>c_<Test>b__18_0__, 0x0);
			ppSVar11 = &Wardraft_Dev_PartySelfTest_<>c.__9__18_0;
			*ppSVar11 = pSVar22;
			func_0x026009b8(ppSVar11,pSVar22);
		}
		pMVar19 = Method_System_Collections_Generic_List<PartyMember>_Find__;
		pIVar12 = System_Collections_Generic_List<object>.Find(pSVar21, pSVar22,  Method_System_Collections_Generic_List<PartyMember>_Find__);
		*(undefined1 *)((long)&pIVar12[2].klass + 4) = 3;
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,pIVar17.klass,pMVar19);
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_00);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,"cat");
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pSVar10 = System_String.Concat("leader left while the party is in a match: ",pSVar10);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,pIVar17.klass,pSVar10);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,"cat");
		if (bVar1) {
			pIVar9 = pIVar17.klass;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar13 = Wardraft_CargoPlane_Party.Find(pIVar9);
			iVar3 = pWVar13.order;
			pWVar13 = Wardraft_CargoPlane_Party.Find("cat");
			bVar1 = pWVar13.order < iVar3;
		}
		else {
			bVar1 = false;
		}
		pSVar10 = "rejoining: the newest member, cat still leads";
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"rejoining: the newest member, cat still leads",pMVar18);
		__this_00.master = false;
		__this_00.L = "cat";
		func_0x026009b8(ppSVar25);
		iVar3 = Wardraft_Dev_PartySelfTest_Fake.OrderOf(__this_00,"cat",pSVar10);
		__this_00.LO = iVar3;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_01);
		pIVar9 = pIVar17.klass;
		iVar3 = Wardraft_Dev_PartySelfTest_Fake.OrderOf(__this_00,pIVar9,pSVar10);
		Wardraft_Dev_PartySelfTest_Fake.SetLeader(__this_00,"cat",pIVar9,iVar3,in_x4);
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,"cat",pIVar9);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("hand-off then the old leader leaves: the new leader stays (",pSVar10,")");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		__this_00.master = true;
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,"dan",pSVar10);
		Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,"eve",pSVar10);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Destinations.CodeMatchName("PTEST",1);
		pSVar14 = Wardraft_CargoPlane_Destinations.CodeMatchName("PTEST",2);
		bVar1 = System_String.op_Equality(pSVar10,"DM_CODE_PTEST");
		if (bVar1) {
			bVar1 = System_String.op_Equality(pSVar14,"DZ_CODE_PTEST");
			if (bVar1) {
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = Wardraft_CargoPlane_Destinations.CodeMatchModeOf(pSVar10,"PTEST");
				if (bVar2 == 1) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_CargoPlane_Destinations.CodeMatchModeOf("DM_CODE_OTHER","PTEST");
					bVar1 = bVar2 == 0;
					goto LAB_02abe5ec;
				}
			}
			bVar1 = false;
		}
		else {
			bVar1 = false;
		}
		LAB_02abe5ec:
		values = func_0x02600adc(string___TypeInfo,5);
		values[0] = "the code's match names: ";
		func_0x026009b8();
		values[1] = pSVar10;
		func_0x026009b8(values.m_Items + 1,pSVar10);
		values[2] = " / ";
		func_0x026009b8();
		values[3] = pSVar14;
		func_0x026009b8(values.m_Items + 3,pSVar14);
		values[4] = "; another code's match is not ours";
		func_0x026009b8();
		what = System_String.Concat(values);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,what,pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar18 = 0x0;
		bVar1 = Wardraft_CargoPlane_Party.JoinableMatch(1,&pSStack_88,&pWStack_a8);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			bVar1 = System_String.op_Equality(pSStack_88,pSVar10);
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"nobody in the match: a jump CREATES the code's session (same name for everyone)",pMVar18);
		pMVar18 = 0x1;
		Wardraft_Dev_PartySelfTest_Fake.SetMatch(__this_00,"","DM_random_claim",1,in_x4);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = System_String.op_Equality(Wardraft_CargoPlane_Party. _MatchSession_k__BackingField,"");
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
			bVar1 = (bool)(~bVar1 & 1);
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"an old-style claim nobody is in: ignored",pMVar18);
		pSVar21 = __this_00.members;
		if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar22 =  Wardraft_Dev_PartySelfTest_<>c.__9__18_1;
		if (pSVar22 == null) {
			if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar26 = Wardraft_Dev_PartySelfTest_<>c.__9;
			pSVar22 = func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
			System_Predicate<object>.ctor(pSVar22,pWVar26, (longlong)Method_Wardraft_Dev_PartySelfTest_<>c_<Test>b__18_1__, 0x0);
			ppSVar11 = &Wardraft_Dev_PartySelfTest_<>c.__9__18_1;
			*ppSVar11 = pSVar22;
			func_0x026009b8(ppSVar11,pSVar22);
		}
		pIVar12 = System_Collections_Generic_List<object>.Find(pSVar21, pSVar22,  Method_System_Collections_Generic_List<PartyMember>_Find__);
		pIVar12[2].monitor = pSVar10;
		func_0x026009b8(&pIVar12[2].monitor,pSVar10);
		*(undefined2 *)((long)&pIVar12[2].klass + 4) = 0x103;
		*(undefined1 *)&pIVar12[3].klass = 1;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_02);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar18 = 0x0;
		bVar1 = Wardraft_CargoPlane_Party.JoinableMatch(1,&pSStack_90,&pWStack_a8);
		if (bVar1) {
			bVar1 = System_String.op_Equality(pSStack_90,pSVar10);
			if (bVar1) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
				if (!bVar1) goto joined_r0x02abea00;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar1 = System_String.op_Equality(Wardraft_CargoPlane_Party. _MatchSession_k__BackingField,pSVar10);
			}
			else {
		joined_r0x02abea00:
				bVar1 = false;
			}
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"a member plays the code's DEATHMATCH: a jump joins THAT session",pMVar18);
		*(undefined1 *)&pIVar12[3].monitor = 4;
		*(undefined1 *)&pIVar12[3].klass = 0;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_03);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Party.Maintain(50.0);
		Wardraft_CargoPlane_Party.Maintain(55.0);
		bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pMVar18 = 0x0;
			bVar1 = Wardraft_CargoPlane_Party.JoinableMatch(1,&pSStack_98,&pWStack_a8);
			if (bVar1) {
				bVar1 = System_String.op_Equality(pSStack_98,pSVar10);
				if (bVar1) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = System_String.op_Equality(Wardraft_CargoPlane_Party. _MatchSession_k__BackingField,pSVar10);
				}
				else {
					bVar1 = false;
				}
			}
			else {
				bVar1 = false;
			}
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"results screen with a member in it: STILL the code's match (no second match after the round ends)",pMVar18);
		*(undefined1 *)&pIVar12[3].monitor = 2;
		*(undefined1 *)((long)&pIVar12[2].klass + 4) = 4;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_04);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"a dead member in the match: still playing",pMVar18);
		pIVar12[2].monitor = pSVar14;
		func_0x026009b8(&pIVar12[2].monitor,pSVar14);
		*(undefined2 *)((long)&pIVar12[2].klass + 4) = 0x202;
		*(undefined1 *)&pIVar12[3].monitor = 0;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_05);
		bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_CargoPlane_Party._MatchMode_k__BackingField == 2) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar18 = 0x0;
				bVar1 = Wardraft_CargoPlane_Party.JoinableMatch(2,&pSStack_a0,&pWStack_a8);
				if (bVar1) {
					bVar1 = System_String.op_Equality(pSStack_a0,pSVar14);
				}
				else {
					bVar1 = false;
				}
			}
			else {
				bVar1 = false;
			}
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"a member jumping into the code's DRAFT ZONE: playing / joinable",pMVar18);
		pIVar12[2].monitor = "PLANE_PTEST";
		func_0x026009b8();
		*(undefined1 *)((long)&pIVar12[2].klass + 4) = 1;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_06);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_CargoPlane_Party. _MatchSession_k__BackingField,"");
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"nobody in a match: not playing (alone after a match = normal plane)",pMVar18);
		pSVar21 = __this_00.members;
		pSVar22 = func_0x02600c80(System_Predicate<PartyMember>_TypeInfo);
		pMVar18 = 0x0;
		System_Predicate<object>.ctor(pSVar22,pIVar6, (longlong)Method_Wardraft_Dev_PartySelfTest_<>c__DisplayClass18_0_<Test>b__2__, 0x0);
		pIVar12 = System_Collections_Generic_List<object>.Find(pSVar21, pSVar22,  Method_System_Collections_Generic_List<PartyMember>_Find__);
		ppvVar29 = &pIVar12[2].monitor;
		*ppvVar29 = pSVar10;
		func_0x026009b8(ppvVar29,pSVar10);
		*(undefined1 *)((long)&pIVar12[2].klass + 4) = 3;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_07);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.OthersPlaying(&pWStack_a8);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = System_String.op_Equality(Wardraft_CargoPlane_Party. _MatchSession_k__BackingField,pSVar10);
		}
		pSVar10 = "only me in the match: not 'others playing', my match = the code's match";
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"only me in the match: not 'others playing', my match = the code's match",pMVar18);
		*ppvVar29 = "PLANE_PTEST";
		func_0x026009b8(ppvVar29);
		*(undefined1 *)((long)&pIVar12[2].klass + 4) = 1;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_08);
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,"dan",pSVar10);
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,"eve",pSVar10);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar21 = Wardraft_CargoPlane_Party.Members;
			bVar1 = pSVar21._size == 1;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"everyone left but one: that one leads",pMVar18);
		pWVar32 = Wardraft_CargoPlane_PlaneEvents.Transport;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		iVar3 = Wardraft_CargoPlane_Destinations.get_Current();
		pIVar12 = func_0x02600c80(Wardraft_Dev_PartySelfTest_FakePlane_TypeInfo);
		System_Object.ctor(pIVar12);
		Wardraft_CargoPlane_PlaneEvents.Transport = pIVar12;
		func_0x026009b8(Wardraft_CargoPlane_PlaneEvents_TypeInfo.static_fields,pIVar12);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.set_Current(3);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_CodeMode();
		if (bVar1) {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting();
			if (bVar1) goto LAB_02abf0b4;
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_PlaneParty.RampInfo();
			bVar1 = System_String.op_Inequality(pSVar10,"RECONNECTING TO PARTY\nPLEASE WAIT");
		}
		else {
		LAB_02abf0b4:
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"C1: a synced code plane: no reconnect line",pMVar18);
		ppSVar27 = &__this_00.code;
		*ppSVar27 = "";
		func_0x026009b8(ppSVar27);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Party.Clear();
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_PlaneParty.RampInfo();
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting();
		if (bVar1) {
			bVar1 = System_String.op_Equality(pSVar10,"RECONNECTING TO PARTY\nPLEASE WAIT");
			if (bVar1) {
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_CargoPlane_PlaneParty._RampInfoTint_k__BackingField == 1) {
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
					if (bVar1) {
						bVar1 = false;
					}
					else {
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if (Wardraft_CargoPlane_Party._Mode_k__BackingField == 0) {
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar24 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Equality(pWVar24,null);
							if (bVar1) {
								bVar1 = true;
							}
							else {
								if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar24 = Wardraft_CargoPlane_PlaneParty. _Main_k__BackingField;
								bVar2 = Wardraft_CargoPlane_PlaneParty.get_Mode(pWVar24);
								bVar1 = bVar2 == 0;
							}
						}
						else {
							bVar1 = false;
						}
					}
					goto LAB_02abf238;
				}
			}
			bVar1 = false;
		}
		else {
			bVar1 = false;
		}
		LAB_02abf238:
		pSVar10 = System_String.Replace(pSVar10,"\n"," / ");
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("C1: channel dropped: the sign reads '",pSVar10,"' (red), nobody leads, no mode = the way out stays shut");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		*ppSVar27 = "PTEST";
		func_0x026009b8(ppSVar27);
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_09);
		if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_PlaneParty.get_PartyReconnecting();
		if (bVar1) {
		LAB_02abf33c:
			bVar1 = false;
		}
		else {
			if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_PlaneParty.RampInfo();
			bVar1 = System_String.op_Inequality(pSVar10,"RECONNECTING TO PARTY\nPLEASE WAIT");
			if (!bVar1) goto LAB_02abf33c;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
			bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		}
		pSVar10 = "C1: the channel is back: the line is gone, the leader is back";
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"C1: the channel is back: the line is gone, the leader is back",pMVar18);
		Wardraft_CargoPlane_PlaneEvents.Transport = pWVar32;
		func_0x026009b8(Wardraft_CargoPlane_PlaneEvents_TypeInfo.static_fields,pWVar32);
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_CargoPlane_Destinations.set_Current(iVar3);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar30 = Wardraft_CargoPlane_Party.UidExcluded;
		pWVar13 = Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,"zed",pSVar10);
		pWVar13.order = 0;
		__this_00.master = false;
		__this_00.L = "zed";
		func_0x026009b8(ppSVar25);
		__this_00.LO = 0;
		Wardraft_Dev_PartySelfTest_Fake.Push(__this_00,method_10);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar15 = &Wardraft_CargoPlane_Party.UidExcluded;
		*ppSVar15 = 0x0;
		func_0x026009b8(ppSVar15,0);
		Wardraft_CargoPlane_Party.Maintain(60.0);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,"zed");
		if (bVar1) {
			bVar1 = System_String.op_Equality(*ppSVar25,"zed");
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: no verdict: the recorded oldest member leads; a non-master never rewrites the record",pMVar18);
		if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PartySelfTest_<>c_TypeInfo);
		}
		pSVar23 = Wardraft_Dev_PartySelfTest_<>c.__9__18_3;
		if (pSVar23 == null) {
			if ((Wardraft_Dev_PartySelfTest_<>c_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Dev_PartySelfTest_<>c_TypeInfo);
			}
			pWVar26 = Wardraft_Dev_PartySelfTest_<>c.__9;
			pSVar23 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
			System_Func<object,_bool>.ctor(pSVar23,pWVar26, (longlong)Method_Wardraft_Dev_PartySelfTest_<>c_<Test>b__18_3__, 0x0);
			ppSVar15 = &Wardraft_Dev_PartySelfTest_<>c.__9__18_3;
			*ppSVar15 = pSVar23;
			func_0x026009b8(ppSVar15,pSVar23);
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar15 = &Wardraft_CargoPlane_Party.UidExcluded;
		*ppSVar15 = pSVar23;
		func_0x026009b8(ppSVar15,pSVar23);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		if (bVar1) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.get_LocalIsLeader();
			if (!bVar1) goto LAB_02abf5e4;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_CargoPlane_Party.IsLeader("zed");
			bVar1 = (bool)(~bVar1 & 1);
		}
		else {
		LAB_02abf5e4:
			bVar1 = false;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("B1: the recorded leader is banned here: skipped, the longest-present member left leads (",pSVar10,")");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		Wardraft_CargoPlane_Party.Maintain(61.0);
		pMVar18 = 0x0;
		bVar1 = System_String.op_Equality(*ppSVar25,pIVar17.klass);
		if (bVar1) {
			iVar3 = __this_00.LO;
			iVar4 = Wardraft_Dev_PartySelfTest_Fake.OrderOf(__this_00,pIVar17.klass,pMVar18);
			bVar1 = iVar3 == iVar4;
		}
		else {
			bVar1 = false;
		}
		pMVar18 = 0x0;
		pSVar10 = System_String.Concat("B1: not the channel master, but the new leader re-records the crown (",*ppSVar25,")");
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,pSVar10,pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = Wardraft_CargoPlane_Party.PickMode(2);
		if (bVar1) {
			bVar1 = __this_00.M == 2;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: the new leader's mode pick goes through",pMVar18);
		iVar3 = __this_00.refused;
		Wardraft_Dev_PartySelfTest_Fake.SetMode(__this_00,"zed",1,pMVar18);
		if (__this_00.M == 2) {
			bVar1 = __this_00.refused == iVar3 + 1;
		}
		else {
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: the banned member's pick: refused by the compare-and-set",pMVar18);
		pSVar21 = __this_00.members;
		pSVar16 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(pSVar16,pSVar21, Method_System_Collections_Generic_List<PartyMember>__ctor__);
		pMVar18 = 0x0;
		pMVar19 = 0x0;
		pSVar10 = Wardraft_CargoPlane_PartyRules.Leader(pSVar16, __this_00.L,__this_00.LO,null);
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: a machine that can't see the ban agrees (the record names the new leader)",pMVar18);
		pSVar23 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
		pMVar18 = 0x0;
		System_Func<object,_bool>.ctor(pSVar23,pIVar6, (longlong)Method_Wardraft_Dev_PartySelfTest_<>c__DisplayClass18_0_<Test>b__4__, 0x0);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar15 = &Wardraft_CargoPlane_Party.UidExcluded;
		*ppSVar15 = pSVar23;
		func_0x026009b8(ppSVar15,pSVar23);
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,"");
		pSVar10 = "B1: every member banned: nobody leads";
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: every member banned: nobody leads",pMVar18);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar15 = &Wardraft_CargoPlane_Party.UidExcluded;
		*ppSVar15 = pSVar30;
		func_0x026009b8(ppSVar15,pSVar30);
		__this_00.master = true;
		Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,"zed",pSVar10);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
		bVar1 = System_String.op_Equality(pSVar10,pIVar17.klass);
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"B1: the banned member gone: still me",pMVar18);
		__this_01 = func_0x02600c80(System_Random_TypeInfo);
		System_Random.ctor(__this_01,0x45e);
		iVar4 = 0;
		iVar28 = 0;
		iVar31 = 0;
		iVar3 = 0;
		do {
			iVar5 = (*(__this_01.klass.vtable)._7_Next.methodPtr) (__this_01,3,(__this_01.klass.vtable)._7_Next.method);
			if (iVar5 == 0) {
				if (__this_00.members._size < 10) {
					iStack_ac = iVar3;
					pSVar10 = System_Int32.ToString((int)&iStack_ac);
					pMVar18 = 0x0;
					pSVar10 = System_String.Concat("p",pSVar10);
					Wardraft_Dev_PartySelfTest_Fake.Add(__this_00,pSVar10,pMVar18);
					iVar3 = iVar3 + 1;
				}
			}
			else if (iVar5 == 1) {
				pSVar21 = __this_00.members;
				if (1 < pSVar21._size) {
					iVar5 = (*(__this_01.klass.vtable)._7_Next.methodPtr) (__this_01,pSVar21._size,(__this_01.klass.vtable)._7_Next.method);
					pIVar6 = System_Collections_Generic_List<object>.get_Item(pSVar21,iVar5,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
					pMVar18 = 0x0;
					bVar1 = System_String.op_Inequality(pIVar6[1].klass,pIVar17.klass);
					if (bVar1) {
						Wardraft_Dev_PartySelfTest_Fake.Remove(__this_00,pIVar6[1].klass,pMVar18);
					}
				}
			}
			else if (iVar5 == 2) {
				pSVar21 = __this_00.members;
				if (1 < pSVar21._size) {
					iVar5 = (*(__this_01.klass.vtable)._7_Next.methodPtr) (__this_01,pSVar21._size,(__this_01.klass.vtable)._7_Next.method);
					pIVar6 = System_Collections_Generic_List<object>.get_Item(pSVar21,iVar5,  Method_System_Collections_Generic_List<PartyMember>_get_Item__);
					Wardraft_Dev_PartySelfTest_Fake.SetLeader(__this_00,__this_00.L,pIVar6[1].klass, *(int *)&pIVar6[2].klass,pMVar19);
				}
			}
			iVar5 = (*(__this_01.klass.vtable)._7_Next.methodPtr) (__this_01,4,(__this_01.klass.vtable)._7_Next.method);
			if (iVar5 == 0) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party.Maintain((float)iVar31);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar10 = Wardraft_CargoPlane_Party.get_LeaderUid();
			bVar1 = System_String.IsNullOrEmpty(pSVar10);
			if (bVar1) {
				iVar4 = iVar4 + 1;
			}
			else {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pWVar13 = Wardraft_CargoPlane_Party.Find(pSVar10);
				if (pWVar13 == null) {
					iVar28 = iVar28 + 1;
				}
			}
			pSVar21 = __this_00.members;
			pSVar16 =  func_0x02600c80(System_Collections_Generic_List<PartyMember>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(pSVar16,pSVar21, Method_System_Collections_Generic_List<PartyMember>__ctor__);
			pMVar19 = 0x0;
			pSVar14 = Wardraft_CargoPlane_PartyRules.Leader(pSVar16, __this_00.L,__this_00.LO,null);
			bVar1 = System_String.op_Inequality(pSVar14,pSVar10);
			iVar31 = iVar31 + 1;
			iVar28 = iVar28 + (uint)bVar1;
		} while (iVar31 != 2000);
		uStack_ec = 2000;
		pIVar6 = func_0x02600b74(int_TypeInfo,&uStack_ec);
		iStack_f0 = iVar4;
		pIVar17 = func_0x02600b74(int_TypeInfo,&iStack_f0);
		iStack_f4 = iVar28;
		pIVar12 = func_0x02600b74(int_TypeInfo,&iStack_f4);
		pSVar10 = System_String.Format("{0} random joins / leaves / hand-offs: 0 leaderless moments ({1}), 0 disagreements / non-member leaders ({2})",pIVar6,pIVar17,pIVar12);
		Wardraft_Dev_PartySelfTest.Check(__this_02,iVar4 == 0 && iVar28 == 0,pSVar10,pIVar12);
		pSVar10 = Wardraft_CargoPlane_PartyRules.StatusText(3,2);
		bVar1 = System_String.op_Equality(pSVar10,"PLAYING DRAFT ZONE");
		if (bVar1) {
			pSVar10 = Wardraft_CargoPlane_PartyRules.StatusText(1,0);
			bVar1 = System_String.op_Equality(pSVar10,"IN PLANE");
			if (!bVar1) goto LAB_02abfcac;
			pSVar10 = Wardraft_CargoPlane_PartyRules.StatusText(4,1);
			bVar1 = System_String.op_Equality(pSVar10,"DEAD");
			if (bVar1) {
				pSVar10 = Wardraft_CargoPlane_PartyRules.StatusText(2,0);
				bVar1 = System_String.op_Equality(pSVar10,"LOADING");
			}
			else {
				bVar1 = false;
			}
		}
		else {
		LAB_02abfcac:
			bVar1 = false;
		}
		Wardraft_Dev_PartySelfTest.Check(__this_02,bVar1,"status texts",pIVar12);
		func_0x022928b8(&uStack_e8);
		iVar3 = *piVar20;
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Dev_PartySelfTest._Failures_k__BackingField = iVar3;
		pSVar7 = *ppSVar8;
		pSVar10 = "ALL PASSED";
		if (*piVar20 != 0) {
			pSVar10 = System_Int32.ToString((int)piVar20);
			pSVar10 = System_String.Concat(pSVar10," FAILED");
		}
		if (pSVar7 != null) {
			System_Text_StringBuilder.AppendLine(pSVar7,pSVar10);
			pSVar7 = *ppSVar8;
			if (pSVar7 != null) {
				pSVar10 =  (*(pSVar7.klass.vtable)._3_ToString.methodPtr) (pSVar7,(pSVar7.klass.vtable)._3_ToString.method);
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_Dev_PartySelfTest_TypeInfo);
				}
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PartySelfTest._LastReport_k__BackingField = pSVar10;
				func_0x026009b8(Wardraft_Dev_PartySelfTest_TypeInfo.static_fields,pSVar10);
				System_IO_Directory.CreateDirectory("Logs");
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				System_IO_File.WriteAllText("Logs/party_selftest.txt", Wardraft_Dev_PartySelfTest._LastReport_k__BackingField);
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar10 = Wardraft_Dev_PartySelfTest._LastReport_k__BackingField;
				if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Debug_TypeInfo);
				}
				UnityEngine_Debug.Log(pSVar10);
				if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Dev_PartySelfTest._Running_k__BackingField = false;
				return false;
			}
		}
		LAB_02ac00f4:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02600a20(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02600c80();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02600a20(& Method_Wardraft_Dev_PartySelfTest_<Test>d__18_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: Wardraft.Dev
public class PartySelfTest : MonoBehaviour // TypeDefIndex: 1362
{
	// Fields
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Running>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Failures>k__BackingField; // 0xC
	private StringBuilder r; // 0x20
	private int fails; // 0x28

	// Properties
	public static string LastReport { get; set; }
	public static bool Running { get; set; }
	public static int Failures { get; set; }

	// Methods

	[CompilerGenerated]
	public static string get_LastReport()
	{
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PartySelfTest._LastReport_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastReport(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_Dev_PartySelfTest_StaticFields *pWVar4;
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PartySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PartySelfTest._LastReport_k__BackingField = value;
		pWVar4 = Wardraft_Dev_PartySelfTest_TypeInfo.static_fields;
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
	public static bool get_Running()
	{
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PartySelfTest._Running_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Running(bool value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PartySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PartySelfTest._Running_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Failures()
	{
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return Wardraft_Dev_PartySelfTest._Failures_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Failures(int value)
	{
		MethodInfo *extraout_x1;

		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Dev_PartySelfTest_TypeInfo,method);
		}
		Wardraft_Dev_PartySelfTest._Failures_k__BackingField = value;
		return;
	}

	private void Check(bool ok, string what)
	{
		System_String_o **ppSVar1;
		System_String_o *value;
		System_Text_StringBuilder_o *__this_00;

		ppSVar1 = &"  PASS  ";
		if (!ok) {
			ppSVar1 = &"  FAIL  ";
		}
		__this_00 = this.r;
		value = System_String.Concat(*ppSVar1,what);
		if (__this_00 != null) {
			System_Text_StringBuilder.AppendLine(__this_00,value);
			if (!ok) {
				this.fails = this.fails + 1;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public void Run()
	{
		System_Collections_IEnumerator_o *pSVar1;
		ulong uVar2;
		undefined8 uVar3;
		undefined8 uVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;

		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_00;
		}
		if ((Wardraft_Dev_PartySelfTest_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method = extraout_x1_02;
		}
		if (Wardraft_Dev_PartySelfTest._Running_k__BackingField != false) {
			return;
		}
		pSVar1 = Wardraft_Dev_PartySelfTest.Test(this,method);
		if (pSVar1 == null) {
			func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"routine is null");
			FUN_04b526d4(uVar3,uVar4,0);
		}
		else {
			if (pcRam0000000005e1aed0 == (code *)0x0) {
				pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
			}
			uVar2 = (*pcRam0000000005e1aed0)(this);
			if ((uVar2 & 1) != 0) {
				if (pcRam0000000005e1aee0 == (code *)0x0) {
					pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				(*pcRam0000000005e1aee0)(this,pSVar1);
				return;
			}
			func_0x02600a20(&System_ArgumentException_TypeInfo);
			uVar3 = func_0x02600c80();
			uVar4 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
			FUN_04aa56bc(uVar3,uVar4,0);
		}
		uVar4 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
		FUN_02600b5c(uVar3,uVar4);
	}

	[IteratorStateMachine(typeof(PartySelfTest.<Test>d__18))]
	private IEnumerator Test()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(Wardraft_Dev_PartySelfTest_<Test>d__18_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	public void .ctor()
	{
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
		Wardraft_Dev_PartySelfTest_StaticFields *pWVar4;

		Wardraft_Dev_PartySelfTest._LastReport_k__BackingField = "";
		pWVar4 = Wardraft_Dev_PartySelfTest_TypeInfo.static_fields;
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
}

