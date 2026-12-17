// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Match
public sealed class ProfileStatsRecorder : MonoBehaviour // TypeDefIndex: 539
{
	// Fields
	private static ProfileStatsRecorder instance; // 0x0
	private MatchDirector hooked; // 0x20

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Match_ProfileStatsRecorder_StaticFields *pWVar4;
		Wardraft_Match_ProfileStatsRecorder_o *pWVar5;

		pWVar5 = Wardraft_Match_ProfileStatsRecorder.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[ProfileStats]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<ProfileStatsRecorder>__);
			Wardraft_Match_ProfileStatsRecorder.instance = pWVar5;
			pWVar4 = Wardraft_Match_ProfileStatsRecorder_TypeInfo.static_fields;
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
		System_Action_MatchPhase__MatchPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_MatchPhase__MatchPhase__o *pSVar5;
		System_Action_T1__T2__o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_Action_MatchPhase__MatchPhase__o **ppSVar7;
		Wardraft_Match_MatchDirector_o **ppWVar8;
		System_Action_MatchPhase__MatchPhase__o *a;
		Wardraft_Match_MatchDirector_o *pWVar9;
		Wardraft_Match_MatchDirector_o *pWVar10;

		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo,method);
			method = extraout_x1_02;
		}
		pWVar9 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		ppWVar8 = &this.hooked;
		pWVar10 = *ppWVar8;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar9,pWVar10);
		if (!bVar2) {
			pWVar10 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar10,null);
			if (bVar2) {
				pWVar10 = this.hooked;
				pSVar6 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				System_Action<ByteEnum,_ByteEnum>.ctor(pSVar6,this, (longlong)Method_Wardraft_Match_ProfileStatsRecorder_OnPhase__, 0x0);
				if (pWVar10 == null) goto LAB_02807d4c;
				Wardraft_Match_MatchDirector.remove_PhaseChanged(pWVar10,pSVar6);
			}
			*ppWVar8 = pWVar9;
			func_0x026009b8(ppWVar8,pWVar9);
			pWVar9 = *ppWVar8;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pWVar9,null);
			if (bVar2) {
				pWVar9 = this.hooked;
				pSVar6 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
				System_Action<ByteEnum,_ByteEnum>.ctor(pSVar6,this, (longlong)Method_Wardraft_Match_ProfileStatsRecorder_OnPhase__, 0x0);
				if (pWVar9 != null) {
					ppSVar7 = &pWVar9.PhaseChanged;
					a = *ppSVar7;
					do {
						pSVar3 = System_Delegate.Combine(a,pSVar6);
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
						pSVar5 = func_0x025c3720(ppSVar7,lVar4,a);
						bVar2 = a != pSVar5;
						a = pSVar5;
					} while (bVar2);
					return;
				}
		LAB_02807d4c:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void OnDestroy()
	{
		System_Action_MatchPhase__MatchPhase__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_MatchPhase__MatchPhase__o *pSVar5;
		System_Action_T1__T2__o *__this_00;
		MethodInfo *extraout_x1;
		System_Action_MatchPhase__MatchPhase__o **ppSVar6;
		Wardraft_Match_MatchDirector_o *pWVar7;
		System_Action_MatchPhase__MatchPhase__o *source;

		pWVar7 = this.hooked;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar7,null);
		if (bVar2) {
			pWVar7 = this.hooked;
			__this_00 =  func_0x02600c80(System_Action<MatchPhase,_MatchPhase>_TypeInfo);
			System_Action<ByteEnum,_ByteEnum>.ctor(__this_00,this, (longlong)Method_Wardraft_Match_ProfileStatsRecorder_OnPhase__, 0x0);
			ppSVar6 = &pWVar7.PhaseChanged;
			source = *ppSVar6;
			do {
				pSVar3 = System_Delegate.Remove(source,__this_00);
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
				pSVar5 = func_0x025c3720(ppSVar6,lVar4,source);
				bVar2 = source != pSVar5;
				source = pSVar5;
			} while (bVar2);
			return;
		}
		return;
	}

	private void OnPhase(MatchPhase from, MatchPhase to)
	{
		int iVar1;
		int iVar2;
		int kills;
		int deaths;
		int iVar3;
		ushort uVar4;
		bool bVar5;
		System_Collections_Generic_IReadOnlyList_RosterEntry__o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		MethodInfo *method_00;
		System_Collections_Generic_IReadOnlyList_RosterEntry__c *pSVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		Wardraft_Match_MatchDirector_o *x;

		if ((from == 2) && ((byte)(to - 3) < 2)) {
			x = this.hooked;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar5 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar5) {
				pSVar10 = pSVar6.klass;
				uVar4._0_1_ = (pSVar10._2).rank;
				uVar4._1_1_ = (pSVar10._2).minimumAlignment;
				uVar12 = (ulong)uVar4;
				if (uVar12 != 0) {
					piVar13 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar13 + -2)).interfaceType == System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo) {
							pVVar7 = pSVar10.vtable + *piVar13;
							goto LAB_02807f50;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar6,System_Collections_Generic_IEnumerable<RosterEntry>_TypeInfo,0);
		LAB_02807f50:
				plVar8 = (long *)(*pVVar7.methodPtr)(pSVar6,pVVar7.method);
				do {
					lVar11 = *plVar8;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar9 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_02807fc0;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02807fc0:
					uVar12 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					if ((uVar12 & 1) == 0) goto LAB_028080b4;
					lVar11 = *plVar8;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_RosterEntry__c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo) {
								puVar9 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_0280801c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar9 = (undefined8 *) func_0x025e35b8(plVar8,System_Collections_Generic_IEnumerator<RosterEntry>_TypeInfo,0);
		LAB_0280801c:
					lVar11 = (*(code *)*puVar9)(plVar8,puVar9[1]);
				} while (*(int *)(lVar11 + 0x10) != x._LocalUid_k__BackingField);
				kills = *(int *)(lVar11 + 0x20);
				if (((*(char *)(lVar11 + 0x29) != '\0') || (0 < kills)) || (0 < *(int *)(lVar11 + 0x24))) {
					iVar1 = x._MatchStartMs_k__BackingField;
					iVar2 = x._MatchId_k__BackingField;
					deaths = *(int *)(lVar11 + 0x24);
					iVar3 = *(int *)(lVar11 + 0x34);
					if ((Wardraft_Player_PlayerProfile_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Player_PlayerProfile.AddMatch(iVar1 + iVar2 * 0x1f,kills,deaths,iVar3 == 1);
				}
		LAB_028080b4:
				if (plVar8 != (long *)0x0) {
					lVar11 = *plVar8;
					uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
								puVar9 = (undefined8 *)(lVar11 + (long)*piVar13 * 0x10 + 0x138);
								goto LAB_0280810c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_0280810c:
					(*(code *)*puVar9)(plVar8,puVar9[1]);
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

