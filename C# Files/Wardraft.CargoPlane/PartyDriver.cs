// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.CargoPlane
public sealed class PartyDriver : MonoBehaviour // TypeDefIndex: 279
{
	// Fields
	[CompilerGenerated]
	private static PartyDriver <Instance>k__BackingField; // 0x0
	public static Func<string> SessionName; // 0x8
	public static Func<bool> Offline; // 0x10
	[CompilerGenerated]
	private static int <Publishes>k__BackingField; // 0x18
	private readonly PartyMember mine; // 0x20
	private readonly PartyMember sent; // 0x28
	private bool sentAny; // 0x30
	private float nextTick; // 0x34
	private string joined; // 0x38

	// Properties
	public static PartyDriver Instance { get; set; }
	public static int Publishes { get; set; }

	// Methods

	[CompilerGenerated]
	public static PartyDriver get_Instance()
	{
		return Wardraft_CargoPlane_PartyDriver._Instance_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Instance(PartyDriver value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		Wardraft_CargoPlane_PartyDriver_StaticFields *pWVar4;

		Wardraft_CargoPlane_PartyDriver._Instance_k__BackingField = value;
		pWVar4 = Wardraft_CargoPlane_PartyDriver_TypeInfo.static_fields;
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
	public static int get_Publishes()
	{
		return Wardraft_CargoPlane_PartyDriver._Publishes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Publishes(int value)
	{
		Wardraft_CargoPlane_PartyDriver._Publishes_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_CargoPlane_PartyDriver_StaticFields *pWVar4;
		Wardraft_CargoPlane_PartyDriver_o *pWVar5;

		pWVar5 = Wardraft_CargoPlane_PartyDriver._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[PartyDriver]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<PartyDriver>__);
			Wardraft_CargoPlane_PartyDriver._Instance_k__BackingField = pWVar5;
			pWVar4 = Wardraft_CargoPlane_PartyDriver_TypeInfo.static_fields;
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

	private void Update()
	{
		int iVar1;
		byte bVar2;
		bool bVar3;
		System_String_o *pSVar4;
		ulong uVar5;
		undefined8 *puVar6;
		Wardraft_CargoPlane_Party_c *pWVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar8;
		Wardraft_CargoPlane_Party_StaticFields *pWVar9;
		System_Func_bool__o *pSVar10;
		long lVar11;
		Wardraft_CargoPlane_PartyDriver_StaticFields *pWVar12;
		float *pfVar13;
		System_String_o *pSVar14;
		int *piVar15;
		Wardraft_CargoPlane_PartyMember_o *pWVar16;
		Wardraft_CargoPlane_IPartyTransport_o *pWVar17;
		System_Func_string__bool__o *pSVar18;
		float fVar19;
		float fVar20;
		undefined1 auVar21 [16];
		undefined1 auVar22 [16];

		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo,method);
			method = extraout_x1_01;
		}
		pWVar17 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar17 == null) {
			return;
		}
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		pSVar14 = Wardraft_CargoPlane_Destinations.PartyCode;
		pSVar10 = Wardraft_CargoPlane_PartyDriver.Offline;
		pSVar4 = "";
		if (pSVar14 != null) {
			pSVar4 = pSVar14;
		}
		pSVar14 = pSVar4;
		if ((pSVar10 != null) && (uVar5 = (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pSVar10.method), pSVar14 = "", (uVar5 & 1) == 0)) {
			pSVar14 = pSVar4;
		}
		pMVar8 = 0x0;
		bVar3 = System_String.op_Inequality(pSVar14,this.joined);
		if (bVar3) {
			this.joined = pSVar14;
			func_0x026009b8(&this.joined,pSVar14);
			this.sentAny = false;
			lVar11 = *(long *)pWVar17;
			uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar5 != 0) {
				piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)*piVar15 * 0x10 + 0x138);
						goto LAB_02cb70b0;
					}
					uVar5 = uVar5 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar5 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPartyTransport_TypeInfo,0);
		LAB_02cb70b0:
			pMVar8 = puVar6[1];
			(*(code *)*puVar6)(pWVar17,pSVar14);
			if (pSVar14 == null) goto LAB_02cb72c4;
			if (pSVar14._stringLength == 0) {
				pWVar7 = Wardraft_CargoPlane_Party_TypeInfo;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					pWVar7 = func_0x02600b6c();
				}
				Wardraft_CargoPlane_Party.Clear(pWVar7);
			}
		}
		else if (pSVar14 == null) goto LAB_02cb72c4;
		if (pSVar14._stringLength == 0) {
			return;
		}
		fVar20 = UnityEngine_Time.get_unscaledTime();
		if (fVar20 < this.nextTick) {
			return;
		}
		fVar20 = UnityEngine_Time.get_unscaledTime();
		this.nextTick = fVar20 + 0.25;
		lVar11 = *(long *)pWVar17;
		uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar5 != 0) {
			piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar11 + (long)(*piVar15 + 1) * 0x10 + 0x138);
					goto LAB_02cb7168;
				}
				uVar5 = uVar5 - 1;
				piVar15 = piVar15 + 4;
			} while (uVar5 != 0);
		}
		pMVar8 = 0x1;
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar17);
		LAB_02cb7168:
		auVar22 = (*(code *)*puVar6)(pWVar17,puVar6[1]);
		if ((auVar22._0_8_ & 1) == 0) {
			this.sentAny = false;
			return;
		}
		Wardraft_CargoPlane_PartyDriver.Fill(this.mine,auVar22._8_8_);
		if (this.sentAny == false) {
		LAB_02cb719c:
			if (this.sent == null) {
		LAB_02cb72c4:
				ThrowNullReferenceException();
			}
			Wardraft_CargoPlane_PartyMember.CopyFrom(this.sent,this.mine,pMVar8);
			this.sentAny = true;
			lVar11 = *(long *)pWVar17;
			pWVar16 = this.mine;
			uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar5 != 0) {
				piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)(*piVar15 + 4) * 0x10 + 0x138);
						goto LAB_02cb7224;
					}
					uVar5 = uVar5 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar5 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPartyTransport_TypeInfo,4);
		LAB_02cb7224:
			(*(code *)*puVar6)(pWVar17,pWVar16,puVar6[1]);
			pWVar12 = Wardraft_CargoPlane_PartyDriver_TypeInfo.static_fields;
			iVar1 = pWVar12._Publishes_k__BackingField;
			if (cRam0000000005e0b7b0 == '\0') {
				func_0x02600a0c(&Wardraft_CargoPlane_PartyDriver_TypeInfo);
				cRam0000000005e0b7b0 = '\x01';
				pWVar12 = Wardraft_CargoPlane_PartyDriver_TypeInfo.static_fields;
			}
			pWVar12._Publishes_k__BackingField = iVar1 + 1;
		}
		else {
			if (this.mine == null) goto LAB_02cb72c4;
			bVar3 = Wardraft_CargoPlane_PartyMember.SamePublished(this.mine,this.sent,pMVar8);
			if (!bVar3) goto LAB_02cb719c;
		}
		fVar20 = UnityEngine_Time.get_unscaledTime();
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar7 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar7 = func_0x02600b6c();
		}
		bVar3 = Wardraft_CargoPlane_Party.get_Synced(pWVar7);
		if (!bVar3) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		if (pWVar9.Transport == null) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
		}
		if (pWVar9.Members == null) goto LAB_02cb6b80;
		if (pWVar9.Members._size == 0) {
			return;
		}
		pWVar7 = Wardraft_CargoPlane_Party_TypeInfo;
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			pWVar7 = func_0x02600b6c();
		}
		pSVar4 = Wardraft_CargoPlane_Party.get_LeaderUid(pWVar7);
		pWVar17 = Wardraft_CargoPlane_Party.Transport;
		if (pWVar17 == null) goto LAB_02cb6b80;
		lVar11 = *(long *)pWVar17;
		uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar5 != 0) {
			piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
					puVar6 = (undefined8 *)(lVar11 + (long)(*piVar15 + 3) * 0x10 + 0x138);
					goto LAB_02cb6648;
				}
				uVar5 = uVar5 - 1;
				piVar15 = piVar15 + 4;
			} while (uVar5 != 0);
		}
		puVar6 = (undefined8 *)func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPartyTransport_TypeInfo,3);
		LAB_02cb6648:
		auVar22 = (*(code *)*puVar6)(pWVar17,puVar6[1]);
		pMVar8 = auVar22._8_8_;
		if ((auVar22._0_8_ & 1) == 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar14 = Wardraft_Player_PlayerIdentity.get_Uid();
			bVar3 = System_String.op_Equality(pSVar4,pSVar14);
			if (!bVar3) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar18 = Wardraft_CargoPlane_Party.UidExcluded;
			if (pSVar18 == null) {
				return;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar18 = Wardraft_CargoPlane_Party.UidExcluded;
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar18 == null) goto LAB_02cb6b80;
			auVar21 = (*(code *)pSVar18.invoke_impl) (pSVar18.method_code, Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField,pSVar18.method);
			pMVar8 = auVar21._8_8_;
			if ((auVar21._0_8_ & 1) == 0) {
				return;
			}
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			pMVar8 = extraout_x1;
		}
		pWVar16 = Wardraft_CargoPlane_Party.Find(pSVar4,pMVar8);
		if (pWVar16 != null) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Inequality(pSVar4,Wardraft_CargoPlane_Party. _RecordedLeader_k__BackingField);
			if (!bVar3) {
				iVar1 = pWVar16.order;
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
			pWVar17 = Wardraft_CargoPlane_Party.Transport;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pWVar17 == null) goto LAB_02cb6b80;
			lVar11 = *(long *)pWVar17;
			iVar1 = pWVar16.order;
			pSVar14 = Wardraft_CargoPlane_Party._RecordedLeader_k__BackingField;
			uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
			if (uVar5 != 0) {
				piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
				do {
					if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
						puVar6 = (undefined8 *)(lVar11 + (long)(*piVar15 + 5) * 0x10 + 0x138);
						goto LAB_02cb6894;
					}
					uVar5 = uVar5 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar5 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPartyTransport_TypeInfo,5);
		LAB_02cb6894:
			(*(code *)*puVar6)(pWVar17,pSVar14,pSVar4,iVar1,puVar6[1]);
		}
		LAB_02cb68ac:
		if ((auVar22._0_8_ & 1) == 0) {
			return;
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
		}
		pSVar4 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
		if (pSVar4 == null) {
		LAB_02cb6b80:
			ThrowNullReferenceException();
		}
		if (pSVar4._stringLength != 0) {
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
			}
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar4 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
			if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = System_String.op_Equality(pSVar4,Wardraft_CargoPlane_Party. _MatchSession_k__BackingField);
			if (!bVar3) {
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
					pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					fVar19 = pWVar9.orphanSince;
					if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
						pWVar9 = Wardraft_CargoPlane_Party_TypeInfo.static_fields;
					}
					pfVar13 = &pWVar9.orphanSince;
				}
				else {
					pfVar13 = &Wardraft_CargoPlane_Party.orphanSince;
					fVar19 = *pfVar13;
				}
				if (fVar19 < 0.0) {
					*pfVar13 = fVar20;
					return;
				}
				if (fVar20 - *pfVar13 <= 4.0) {
					return;
				}
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pWVar17 = Wardraft_CargoPlane_Party.Transport;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar4 = Wardraft_CargoPlane_Party._RecordedMatch_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				pSVar14 = Wardraft_CargoPlane_Party._MatchSession_k__BackingField;
				if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(Wardraft_CargoPlane_Party_TypeInfo);
				}
				if (pWVar17 == null) goto LAB_02cb6b80;
				lVar11 = *(long *)pWVar17;
				bVar2 = Wardraft_CargoPlane_Party._MatchMode_k__BackingField;
				uVar5 = (ulong)*(ushort *)(lVar11 + 0x12e);
				if (uVar5 != 0) {
					piVar15 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
					do {
						if (*(Wardraft_CargoPlane_IPartyTransport_c **)(piVar15 + -2) == Wardraft_CargoPlane_IPartyTransport_TypeInfo) {
							puVar6 = (undefined8 *)(lVar11 + (long)(*piVar15 + 7) * 0x10 + 0x138);
							goto LAB_02cb6b3c;
						}
						uVar5 = uVar5 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar5 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(pWVar17,Wardraft_CargoPlane_IPartyTransport_TypeInfo,7);
		LAB_02cb6b3c:
				(*(code *)*puVar6)(pWVar17,pSVar4,pSVar14,bVar2,puVar6[1]);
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

	public static void Fill(PartyMember m)
	{
		undefined4 uVar1;
		ushort uVar2;
		ushort uVar3;
		Il2CppObject *x;
		byte bVar4;
		bool bVar5;
		int iVar6;
		System_String_o *pSVar7;
		System_String_o *pSVar8;
		Wardraft_CargoPlane_PlaneFlow_c *method_00;
		Wardraft_CargoPlane_Destinations_c *pWVar9;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *this;
		VirtualInvokeData *pVVar10;
		MethodInfo *method_01;
		System_Func_string__o *pSVar11;
		Wardraft_Combat_ICombatTransport_c *pWVar12;
		ulong uVar13;
		int *piVar14;
		System_String_o **ppSVar15;
		Wardraft_Match_MatchDirector_o *__this_00;
		Wardraft_Combat_CombatNetwork_o *__this_01;
		Wardraft_Combat_ICombatTransport_o *pWVar16;
		float fVar17;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_88;
		System_Collections_Generic_Dictionary_ValueCollection_Enumerator_TKey__TValue__o SStack_70;

		SStack_70._dictionary = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._currentValue = 0x0;
		pSVar7 = Wardraft_Player_PlayerIdentity.get_Uid();
		if (m == null) goto LAB_02cb7890;
		m.uid = pSVar7;
		func_0x026009b8();
		if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar7 = Wardraft_Player_PlayerProfile.get_Name();
		if (pSVar7 == null) goto LAB_02cb7890;
		if (pSVar7._stringLength < 1) {
			pSVar7 = UnityEngine_PlayerPrefs.GetString("Username","PLAYER");
		}
		else {
			if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar7 = Wardraft_Player_PlayerProfile.get_Name();
		}
		m.name = pSVar7;
		func_0x026009b8();
		pSVar11 = Wardraft_CargoPlane_PartyDriver.SessionName;
		pSVar7 = "";
		if ((pSVar11 != null) && (pSVar8 =  (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method), pSVar7 = "", pSVar8 != null)) {
			pSVar7 = pSVar8;
		}
		ppSVar15 = &m.session;
		*ppSVar15 = pSVar7;
		func_0x026009b8(ppSVar15);
		bVar4 = Wardraft_CargoPlane_PartyDriver.LocalStatus(&m.mode,method_01);
		m.status = bVar4;
		if (bVar4 == 2) {
			method_00 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				method_00 = func_0x02600b6c();
			}
			bVar5 = Wardraft_CargoPlane_PlaneFlow.get_Jumping(method_00);
			if (bVar5) {
		LAB_02cb7508:
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar8 = Wardraft_CargoPlane_Destinations.MatchSession;
				pSVar7 = "";
				if (pSVar8 != null) {
					pSVar7 = pSVar8;
				}
			}
			else {
				pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					pWVar9 = func_0x02600b6c();
				}
				iVar6 = Wardraft_CargoPlane_Destinations.get_Current(pWVar9);
				if ((iVar6 == 2) || (pSVar7 = "", iVar6 == 4)) goto LAB_02cb7508;
			}
			*ppSVar15 = pSVar7;
			func_0x026009b8(ppSVar15);
		}
		m.matchJoinable = false;
		m.matchAlive = 0;
		m.matchPhase = 0;
		m.matchSecondsLeft = 0;
		pWVar9 = Wardraft_CargoPlane_Destinations_TypeInfo;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			pWVar9 = func_0x02600b6c();
		}
		bVar5 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar9);
		if (!bVar5) {
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar5 = UnityEngine_Object.op_Inequality(__this_00,null);
			if (bVar5) {
				if (__this_00 == null) {
		LAB_02cb7890:
					ThrowNullReferenceException();
				}
				bVar5 = Wardraft_Match_MatchDirector.get_Running(__this_00);
				if (bVar5) {
					bVar5 = Wardraft_Match_MatchDirector.get_Joinable(__this_00);
					m.matchJoinable = bVar5;
					m.matchPhase = __this_00._Phase_k__BackingField;
					fVar17 = Wardraft_Match_MatchDirector.get_SecondsLeft(__this_00);
					if ((System_Math_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar6 = -0x80000000;
					if ((float)(int)fVar17 != INFINITY) {
						iVar6 = (int)fVar17;
					}
					m.matchSecondsLeft = iVar6;
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					__this_01 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
					if (__this_01 == null) {
						iVar6 = 0;
					}
					else {
						this =  Wardraft_Combat_CombatNetwork.get_Players(__this_01);
						if (this == null) goto LAB_02cb7890;
						System_Collections_Generic_Dictionary_ValueCollection<int,_object>.GetEnumerator(&SStack_88,this,  Method_System_Collections_Generic_Dictionary_ValueCollection<int,_PlayerCombatState>_GetEnumerator__);
						SStack_70._index = SStack_88._index;
						SStack_70._version = SStack_88._version;
						SStack_70._dictionary = SStack_88._dictionary;
						SStack_70._currentValue = SStack_88._currentValue;
						iVar6 = 0;
		LAB_02cb7720:
						bVar5 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_MoveNext__);
						x = SStack_70._currentValue;
						if (bVar5) {
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Inequality(x,null);
							if (bVar5) {
								if ((*(char *)((long)&(((long)x + 0x48)).m_CachedPtr + 4) == '\0') && (*(char *)((long)&(((long)x + 0x60)).m_CachedPtr + 2) == '\0')) {
									pWVar16 = __this_01._Transport_k__BackingField;
									if (pWVar16 != null) {
										pWVar12 = pWVar16.klass;
										uVar2._0_1_ = (pWVar12._2).rank;
										uVar2._1_1_ = (pWVar12._2).minimumAlignment;
										uVar13 = (ulong)uVar2;
										if (uVar13 != 0) {
											piVar14 = &((pWVar12._1).interfaceOffsets).offset;
											do {
												if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
													pVVar10 = pWVar12.vtable + *piVar14;
													goto LAB_02cb77c0;
												}
												uVar13 = uVar13 - 1;
												piVar14 = piVar14 + 4;
											} while (uVar13 != 0);
										}
										pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Combat_ICombatTransport_TypeInfo,0);
		LAB_02cb77c0:
										uVar13 = (*pVVar10.methodPtr)(pWVar16,pVVar10.method);
										if ((uVar13 & 1) != 0) {
											pWVar16 = __this_01._Transport_k__BackingField;
											pWVar12 = pWVar16.klass;
											uVar1 = *(undefined4 *)&(((long)x + 0x48)).monitor;
											uVar3._0_1_ = (pWVar12._2).rank;
											uVar3._1_1_ = (pWVar12._2).minimumAlignment;
											uVar13 = (ulong)uVar3;
											if (uVar13 != 0) {
												piVar14 = &((pWVar12._1).interfaceOffsets).offset;
												do {
													if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == Wardraft_Combat_ICombatTransport_TypeInfo) {
														pVVar10 = pWVar12.vtable + (*piVar14 + 2);
														goto LAB_02cb782c;
													}
													uVar13 = uVar13 - 1;
													piVar14 = piVar14 + 4;
												} while (uVar13 != 0);
											}
											pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pWVar16,Wardraft_Combat_ICombatTransport_TypeInfo,2);
		LAB_02cb782c:
											uVar13 = (*pVVar10.methodPtr)(pWVar16,uVar1,pVVar10.method);
											if ((uVar13 & 1) == 0) goto LAB_02cb7720;
										}
									}
									iVar6 = iVar6 + 1;
								}
							}
							goto LAB_02cb7720;
						}
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_object>.Dispose(&SStack_70,  Method_System_Collections_Generic_Dictionary_ValueCollection_Enumerator<int,_PlayerCombatState>_Dispose__);
					}
					m.matchAlive = iVar6;
				}
			}
		}
		return;
	}

	private static MemberStatus LocalStatus(out PartyMode mode)
	{
		bool bVar1;
		int iVar2;
		Wardraft_CargoPlane_PlaneFlow_c *pWVar3;
		Wardraft_CargoPlane_Destinations_c *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		byte bVar5;
		Wardraft_Maps_MapState_StaticFields *pWVar6;
		Wardraft_Match_MatchDirector_o *this;
		Wardraft_Maps_MapDefinition_o *x;
		Wardraft_Combat_CombatNetwork_o *pWVar7;

		*mode = 0;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (Wardraft_CargoPlane_Destinations.Connecting == false) {
			pWVar3 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
			if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
				pWVar3 =  func_0x02600b6c(Wardraft_CargoPlane_PlaneFlow_TypeInfo,method);
			}
			bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Jumping(pWVar3);
			if (!bVar1) {
				pWVar3 = Wardraft_CargoPlane_PlaneFlow_TypeInfo;
				if ((Wardraft_CargoPlane_PlaneFlow_TypeInfo._2).cctor_finished == 0) {
					pWVar3 = func_0x02600b6c();
				}
				bVar1 = Wardraft_CargoPlane_PlaneFlow.get_Busy(pWVar3);
				if ((!bVar1) && (pWVar6 = Wardraft_Maps_MapState_TypeInfo.static_fields, pWVar6.Pending == false)) {
					if (cRam0000000005e09714 == '\0') {
						func_0x02600a0c(&Wardraft_Maps_MapState_TypeInfo);
						cRam0000000005e09714 = '\x01';
						pWVar6 = Wardraft_Maps_MapState_TypeInfo.static_fields;
					}
					x = pWVar6._Current_k__BackingField;
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (!bVar1) {
						pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							pWVar4 = func_0x02600b6c();
						}
						bVar1 = Wardraft_CargoPlane_Destinations.get_InPlane(pWVar4);
						if (bVar1) {
							return 1;
						}
						pWVar4 = Wardraft_CargoPlane_Destinations_TypeInfo;
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							pWVar4 = func_0x02600b6c();
						}
						iVar2 = Wardraft_CargoPlane_Destinations.get_Current(pWVar4);
						bVar5 = 1;
						if (iVar2 == 2) {
							bVar5 = 2;
						}
						*mode = bVar5;
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						this = Wardraft_Match_MatchDirector._Instance_k__BackingField;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Equality(this,null);
						if (!bVar1) {
							bVar1 = Wardraft_Match_MatchDirector.get_Running(this);
							if (bVar1) {
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								if ((Wardraft_Combat_CombatNetwork_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								pWVar7 = Wardraft_Combat_CombatNetwork._Main_k__BackingField;
								bVar1 = Wardraft_Match_MatchDirector.get_LocalInMatch(this);
								if (bVar1) {
									if ((pWVar7 != null) && (pWVar7._LocalDead_k__BackingField != false)) {
										return 4;
									}
									return 3;
								}
								if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_Match_MatchDirector.get_IsDeathmatch();
								if (bVar1) {
									return 5;
								}
								return 6;
							}
						}
					}
				}
			}
		}
		return 2;
	}

	public void .ctor()
	{
		Wardraft_CargoPlane_PartyMember_o *pWVar1;
		MethodInfo *extraout_x1;
		undefined1 auVar2 [16];

		auVar2 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo,method);
		pWVar1 = auVar2._0_8_;
		Wardraft_CargoPlane_PartyMember.ctor(pWVar1,auVar2._8_8_);
		this.mine = pWVar1;
		func_0x026009b8(&this.mine,pWVar1);
		auVar2 = func_0x02600c80(Wardraft_CargoPlane_PartyMember_TypeInfo);
		pWVar1 = auVar2._0_8_;
		Wardraft_CargoPlane_PartyMember.ctor(pWVar1,auVar2._8_8_);
		this.sent = pWVar1;
		func_0x026009b8(&this.sent,pWVar1);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

