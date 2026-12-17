// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public class HubVerdictLink : MonoBehaviour // TypeDefIndex: 440
{
	// Fields
	private static HubVerdictLink instance; // 0x0
	public const int MaxRelayBytes = 400;
	public static int RelaysSent; // 0x8
	public static int RelaysAccepted; // 0xC
	public static int RelaysRefused; // 0x10
	private int seenVersion; // 0x20
	private int seenMaster; // 0x24
	private int seenPlayers; // 0x28
	private int relayedVersion; // 0x2C
	private int seenReplyVv; // 0x30
	private bool relayDue; // 0x34
	private NetworkRunner seenRunner; // 0x38
	private readonly List<string> scratch; // 0x40
	private static readonly List<int> toExclude; // 0x18
	public const string TestActorPrefix = "actor:";

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_HubVerdictLink_StaticFields *pWVar4;
		Wardraft_Network_HubVerdictLink_o *pWVar5;

		if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar5 = Wardraft_Network_HubVerdictLink.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[HubVerdictLink]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<HubVerdictLink>__);
			if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(Wardraft_Network_HubVerdictLink_TypeInfo);
			}
			Wardraft_Network_HubVerdictLink.instance = pWVar5;
			pWVar4 = Wardraft_Network_HubVerdictLink_TypeInfo.static_fields;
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

	private void Awake()
	{
		System_Action_NetworkRunner__int__byte__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar5;
		System_Func_string____o *__this_00;
		System_Func_string____o **ppSVar6;
		System_Action_WardraftHub_Verdict____o *value;
		System_Func_string__o *__this_01;
		System_Func_string__o **ppSVar7;
		System_Func_int__bool__o *__this_02;
		System_Func_string__bool__o *pSVar8;
		System_Func_string__bool__o **ppSVar9;
		System_Delegate_o *b;
		MethodInfo *extraout_x1;
		System_Action_NetworkRunner__int__byte__byte____o *a;

		__this_00 = func_0x02600c80(System_Func<string[]>_TypeInfo,method);
		System_Func<object>.ctor(__this_00,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_Peers__,null);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &WardraftHub.PeersProvider;
		*ppSVar6 = __this_00;
		func_0x026009b8(ppSVar6,__this_00);
		value =  func_0x02600c80(System_Action<WardraftHub_Verdict[]>_TypeInfo);
		System_Action<object>.ctor(value,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_OnVerdicts__,null);
		WardraftHub.add_VerdictsReceived(value);
		__this_01 = func_0x02600c80(System_Func<string>_TypeInfo);
		System_Func<object>.ctor(__this_01,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_LocalId__,null);
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar7 = &Wardraft_Player_HubVerdicts.LocalId;
		*ppSVar7 = __this_01;
		func_0x026009b8(ppSVar7,__this_01);
		__this_02 = func_0x02600c80(System_Func<int,_bool>_TypeInfo);
		System_Func<int,_bool>.ctor(__this_02,0x0, (longlong)Method_Wardraft_Network_FusionSession_IsExcludedActor__, 0x0);
		if ((Wardraft_Combat_PlayerCombatState_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Combat_PlayerCombatState.ExcludedActor = __this_02;
		func_0x026009b8(Wardraft_Combat_PlayerCombatState_TypeInfo.static_fields,__this_02);
		pSVar8 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
		System_Func<object,_bool>.ctor(pSVar8,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_UidExcluded__, 0x0);
		ppSVar9 = &Wardraft_Voice_VoiceSpeakerSetup.UidExcluded;
		*ppSVar9 = pSVar8;
		func_0x026009b8(ppSVar9,pSVar8);
		pSVar8 = func_0x02600c80(System_Func<string,_bool>_TypeInfo);
		System_Func<object,_bool>.ctor(pSVar8,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_UidExcluded__, 0x0);
		if ((Wardraft_CargoPlane_Party_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar9 = &Wardraft_CargoPlane_Party.UidExcluded;
		*ppSVar9 = pSVar8;
		func_0x026009b8(ppSVar9,pSVar8);
		b = func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
		System_Action<object,_int,_byte,_object>.ctor(b,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_OnReceived__,null);
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		a = Wardraft_Network_FusionMessages.Received;
		do {
			pSVar3 = System_Delegate.Combine(a,b);
			pSVar1 = System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(Wardraft_Network_FusionMessages_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	private void OnDestroy()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Action_WardraftHub_Verdict____o *value;
		System_Action_NetworkRunner__int__byte__byte____o *value_00;
		Wardraft_Network_HubVerdictLink_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		Wardraft_Network_HubVerdictLink_o *x;

		value =  func_0x02600c80(System_Action<WardraftHub_Verdict[]>_TypeInfo,method);
		System_Action<object>.ctor(value,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_OnVerdicts__,null);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		WardraftHub.remove_VerdictsReceived(value);
		value_00 =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
		System_Action<object,_int,_byte,_object>.ctor(value_00,0x0, (longlong)Method_Wardraft_Network_HubVerdictLink_OnReceived__,null);
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Network_FusionMessages.remove_Received(value_00);
		if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		x = Wardraft_Network_HubVerdictLink.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,this);
		if (bVar3) {
			if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_HubVerdictLink.instance = 0x0;
			pWVar4 = Wardraft_Network_HubVerdictLink_TypeInfo.static_fields;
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
		return;
	}

	private static string LocalId()
	{
		ushort uVar1;
		bool bVar2;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		Wardraft_Network_NetworkedPlayer_o *this;
		System_String_o *pSVar7;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		int iVar12;
		int iVar13;

		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = Wardraft_Network_NetworkedPlayer.get_All();
		pSVar8 = pSVar3.klass;
		uVar1._0_1_ = (pSVar8._2).rank;
		uVar1._1_1_ = (pSVar8._2).minimumAlignment;
		uVar10 = (ulong)uVar1;
		if (uVar10 != 0) {
			piVar11 = &((pSVar8._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
					pVVar4 = pSVar8.vtable + *piVar11;
					goto LAB_02778360;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3,System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02778360:
		plVar5 = (long *)(*pVVar4.methodPtr)(pSVar3,pVVar4.method);
		do {
			do {
				lVar9 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_027783e0;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027783e0:
				uVar10 = (*(code *)*puVar6)(plVar5,puVar6[1]);
				if ((uVar10 & 1) == 0) {
					pSVar7 = 0x0;
					iVar13 = 5;
					iVar12 = 5;
					goto joined_r0x027784b0;
				}
				lVar9 = *plVar5;
				uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
					do {
						if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
							puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
							goto LAB_0277843c;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				puVar6 = (undefined8 *) func_0x025e35b8(plVar5, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_0277843c:
				this = (*(code *)*puVar6)(plVar5,puVar6[1]);
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(this,null);
			} while (!bVar2);
			bVar2 = Wardraft_Network_NetworkedPlayer.get_IsLocal(this);
		} while (!bVar2);
		pSVar7 = Wardraft_Network_NetworkedPlayer.get_VerifiedPlayFabId(this);
		iVar13 = 4;
		iVar12 = 4;
		joined_r0x027784b0:
		if (plVar5 != (long *)0x0) {
			lVar9 = *plVar5;
			uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
				do {
					if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
						puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
						goto LAB_02778500;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02778500:
			(*(code *)*puVar6)(plVar5,puVar6[1]);
			iVar12 = iVar13;
		}
		if ((iVar12 == 5) || (iVar12 == 0)) {
			pSVar7 = "";
		}
		return pSVar7;
	}

	public static string[] Peers()
	{
		int iVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_object__o *this;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *item;
		System_String_array *destinationArray;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar10;
		long lVar11;
		System_Object_array *pSVar12;
		ulong uVar13;
		int *piVar14;
		Wardraft_Network_FusionSession_o *__this_01;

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
		bVar5 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar5) {
			return 0x0;
		}
		if (__this_01 != null) {
			bVar5 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01);
			if (!bVar5) {
				return 0x0;
			}
			this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<object>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Network_NetworkedPlayer.get_All();
			if (pSVar6 != null) {
				pSVar10 = pSVar6.klass;
				uVar2._0_1_ = (pSVar10._2).rank;
				uVar2._1_1_ = (pSVar10._2).minimumAlignment;
				uVar13 = (ulong)uVar2;
				if (uVar13 != 0) {
					piVar14 = &((pSVar10._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar14 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
							pVVar7 = pSVar10.vtable + *piVar14;
							goto LAB_02778818;
						}
						uVar13 = uVar13 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar13 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar6, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02778818:
				plVar8 = (long *)(*pVVar7.methodPtr)(pSVar6,pVVar7.method);
				do {
					lVar11 = *plVar8;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar14 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar9 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_02778898;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02778898:
					uVar13 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					if ((uVar13 & 1) == 0) {
						if (plVar8 == (long *)0x0) goto LAB_02778a5c;
						lVar11 = *plVar8;
						uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
						if (uVar13 == 0) goto LAB_02778a34;
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						goto LAB_02778a1c;
					}
					lVar11 = *plVar8;
					uVar13 = (ulong)*(ushort *)(lVar11 + 0x12e);
					if (uVar13 != 0) {
						piVar14 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar14 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
								puVar9 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
								goto LAB_027788f4;
							}
							uVar13 = uVar13 - 1;
							piVar14 = piVar14 + 4;
						} while (uVar13 != 0);
					}
					puVar9 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_027788f4:
					__this_00 = (*(code *)*puVar9)(plVar8,puVar9[1]);
					if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = UnityEngine_Object.op_Equality(__this_00,null);
					if (!bVar5) {
						bVar5 = Wardraft_Network_NetworkedPlayer.get_IsLocal(__this_00);
						if (((!bVar5) && (0 < *(int *)&__this_00.writtenPf)) && (bVar5 = Wardraft_Network_FusionSession.IsActorInRoom(__this_01,*(int *)&__this_00.writtenPf), bVar5))
						{
							item = Wardraft_Network_NetworkedPlayer.get_VerifiedPlayFabId(__this_00);
							if (0 < item._stringLength) {
								bVar5 = System_Collections_Generic_List<object>.Contains(this,item,  Method_System_Collections_Generic_List<string>_Contains__);
								pMVar4 = Method_System_Collections_Generic_List<string>_Add__;
								if (!bVar5) {
									pSVar12 = this._items;
									this._version = this._version + 1;
									uVar3 = this._size;
									if (uVar3 < (uint)pSVar12.Length) {
										this._size = uVar3 + 1;
										pSVar12[(int)uVar3] = item;
										func_0x026009b8(pSVar12.m_Items + (int)uVar3,item);
									}
									else {
										System_Collections_Generic_List<object>.AddWithResize(this,item, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
									}
								}
							}
						}
					}
				} while( true );
			}
		}
		goto LAB_02778ac4;
		while( true ) {
			uVar13 = uVar13 - 1;
			piVar14 = piVar14 + 4;
			if (uVar13 == 0) break;
		LAB_02778a1c:
			if (*(System_IDisposable_c **)(piVar14 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar11 + (long)*piVar14 * 0x10 + 0x138);
				goto LAB_02778a50;
			}
		}
		LAB_02778a34:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_02778a50:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_02778a5c:
		pMVar4 = Method_System_Collections_Generic_List<string>_ToArray__;
		if (this != null) {
			if (this._size < 1) {
				return 0x0;
			}
			iVar1 = this._size;
			if (iVar1 == 0) {
				lVar11 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<string>_ToArray__ + 0x20) + 0xc0) + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				if (*(int *)(lVar11 + 0xe0) == 0) {
					func_0x02600b6c();
				}
				lVar11 = *(long *)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x10);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				destinationArray = **(undefined8 **)(lVar11 + 0xb8);
			}
			else {
				lVar11 = *(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<string>_ToArray__ + 0x20) + 0xc0) + 0x18);
				if ((*(byte *)(lVar11 + 0x135) & 1) == 0) {
					lVar11 = func_0x025e34b4();
				}
				destinationArray = func_0x02600adc(lVar11,iVar1);
				System_Array.Copy(this._items,0,destinationArray,0, this._size);
			}
			return destinationArray;
		}
		LAB_02778ac4:
		ThrowNullReferenceException();
	}

	private static void OnVerdicts(WardraftHub.Verdict[] verdicts)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_IList_HubVerdicts_Entry__o *list;
		MethodInfo *extraout_x1;
		ulong uVar4;
		long lVar5;
		WardraftHub_Verdict_o *this;
		ulong uVar6;
		System_String_o *pSStack_a8;
		undefined8 uStack_a0;
		System_String_array *pSStack_98;
		System_String_o *pSStack_90;
		bool bStack_88;
		undefined7 uStack_87;
		System_String_array *pSStack_80;
		Wardraft_Player_HubVerdicts_Entry_o WStack_70;

		pSStack_a8 = 0x0;
		uStack_a0._0_1_ = false;
		uStack_a0._1_7_ = 0;
		pSStack_98 = 0x0;
		list =  func_0x02600c80(System_Collections_Generic_List<HubVerdicts_Entry>_TypeInfo,method);
		System_Collections_Generic_List<HubVerdicts_Entry>.ctor(list, Method_System_Collections_Generic_List<HubVerdicts_Entry>__ctor__);
		if ((verdicts != null) && (0 < (int)verdicts.Length)) {
			uVar6 = 0;
			uVar4 = verdicts.Length & 0xffffffff;
			do {
				this = verdicts[uVar6];
				if (this != null) {
					uStack_a0 = 0;
					pSStack_98 = 0x0;
					pSStack_a8 = this.u;
					func_0x026009b8(&pSStack_a8);
					bVar3 = WardraftHub_Verdict.get_Banned(this);
					uStack_a0._0_1_ = bVar3;
					pSStack_98 = this.deny;
					func_0x026009b8(&pSStack_98);
					pMVar2 = Method_System_Collections_Generic_List<HubVerdicts_Entry>_Add__;
					if (list == null) {
		LAB_02778dc0:
						ThrowNullReferenceException();
					}
					bStack_88 = uStack_a0._0_1_;
					uStack_87 = uStack_a0._1_7_;
					pSStack_90 = pSStack_a8;
					pSStack_80 = pSStack_98;
					lVar5 = *(long *)&list.field_0x10;
					*(int *)((long)&list[1].klass + 4) = *(int *)((long)&list[1].klass + 4) + 1;
					if (lVar5 == 0) goto LAB_02778dc0;
					uVar1 = *(uint *)&list[1].klass;
					if (uVar1 < *(uint *)(lVar5 + 0x18)) {
						*(uint *)&list[1].klass = uVar1 + 1;
						lVar5 = lVar5 + (long)(int)uVar1 * 0x18;
						*(System_String_array **)(lVar5 + 0x30) = pSStack_98;
						*(undefined8 *)(lVar5 + 0x28) = uStack_a0;
						*(System_String_o **)(lVar5 + 0x20) = pSStack_a8;
						func_0x026009b8(lVar5 + 0x20,0);
					}
					else {
						WStack_70.ban = uStack_a0._0_1_;
						WStack_70._9_7_ = uStack_a0._1_7_;
						WStack_70.id = pSStack_a8;
						WStack_70.deny = pSStack_98;
						System_Collections_Generic_List<HubVerdicts_Entry>.AddWithResize(list,&WStack_70, *(MethodInfo_36113D8 **)(*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
					}
					uVar4 = (ulong)(uint)verdicts.Length;
				}
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar4);
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		Wardraft_Player_HubVerdicts.ApplyHub(list);
		return;
	}

	private static bool UidExcluded(string uid)
	{
		int actor;
		ushort uVar1;
		bool bVar2;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar3;
		VirtualInvokeData *pVVar4;
		long *plVar5;
		undefined8 *puVar6;
		Wardraft_Network_NetworkedPlayer_o *this;
		System_String_o *a;
		byte bVar7;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		byte bVar12;

		bVar2 = System_String.IsNullOrEmpty(uid);
		if (!bVar2) {
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (Wardraft_Network_FusionSession._ExcludedCount_k__BackingField != 0)
			{
				if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = Wardraft_Network_NetworkedPlayer.get_All();
				pSVar8 = pSVar3.klass;
				uVar1._0_1_ = (pSVar8._2).rank;
				uVar1._1_1_ = (pSVar8._2).minimumAlignment;
				uVar10 = (ulong)uVar1;
				if (uVar10 != 0) {
					piVar11 = &((pSVar8._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar11 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
							pVVar4 = pSVar8.vtable + *piVar11;
							goto LAB_02778f34;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				pVVar4 = (VirtualInvokeData *) func_0x025e35b8(pSVar3, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_02778f34:
				plVar5 = (long *)(*pVVar4.methodPtr)(pSVar3,pVVar4.method);
				bVar12 = 0;
				do {
					bVar7 = bVar12;
					do {
						do {
							do {
								lVar9 = *plVar5;
								uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
								if (uVar10 != 0) {
									piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
									do {
										if (*(System_Collections_IEnumerator_c **)(piVar11 + -2) == System_Collections_IEnumerator_TypeInfo) {
											puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
											goto LAB_02778fb4;
										}
										uVar10 = uVar10 - 1;
										piVar11 = piVar11 + 4;
									} while (uVar10 != 0);
								}
								puVar6 = (undefined8 *) func_0x025e35b8(plVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02778fb4:
								uVar10 = (*(code *)*puVar6)(plVar5,puVar6[1]);
								if ((uVar10 & 1) == 0) {
									bVar12 = 1;
									goto LAB_027790ac;
								}
								lVar9 = *plVar5;
								uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
								if (uVar10 != 0) {
									piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
									do {
										if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar11 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
											puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
											goto LAB_02779010;
										}
										uVar10 = uVar10 - 1;
										piVar11 = piVar11 + 4;
									} while (uVar10 != 0);
								}
								puVar6 = (undefined8 *) func_0x025e35b8(plVar5, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02779010:
								this = (*(code *)*puVar6)(plVar5,puVar6[1]);
								if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar2 = UnityEngine_Object.op_Equality(this,null);
							} while (bVar2);
						} while (*(int *)&this.writtenPf < 1);
						a = Wardraft_Network_NetworkedPlayer.get_Uid(this);
						bVar2 = System_String.op_Inequality(a,uid);
					} while (bVar2);
					actor = *(int *)&this.writtenPf;
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar2 = Wardraft_Network_FusionSession.IsExcludedActor(actor);
					bVar12 = 1;
				} while (bVar2);
				bVar12 = 0;
		LAB_027790ac:
				if (plVar5 != (long *)0x0) {
					lVar9 = *plVar5;
					uVar10 = (ulong)*(ushort *)(lVar9 + 0x12e);
					if (uVar10 != 0) {
						piVar11 = (int *)(*(long *)(lVar9 + 0xb0) + 8);
						do {
							if (*(System_IDisposable_c **)(piVar11 + -2) == System_IDisposable_TypeInfo) {
								puVar6 = (undefined8 *)(lVar9 + (long)*piVar11 * 0x10 + 0x138);
								goto LAB_02779104;
							}
							uVar10 = uVar10 - 1;
							piVar11 = piVar11 + 4;
						} while (uVar10 != 0);
					}
					puVar6 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_02779104:
					(*(code *)*puVar6)(plVar5,puVar6[1]);
				}
				return (bool)(bVar7 & bVar12);
			}
		}
		return false;
	}

	private void Update()
	{
		Il2CppObject *value;
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o target;
		System_Text_StringBuilder_o *__this_00;
		System_Text_Encoding_o *pSVar4;
		undefined8 uVar5;
		System_Byte_array *payload;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *in_x3;
		int iVar6;
		System_Action_NetworkRunner__o *pSVar7;
		Wardraft_Network_FusionSession_o *__this_01;
		Fusion_NetworkRunner_o *pFVar8;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_01 = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar1) {
		LAB_027794cc:
			this.seenMaster = 0;
			this.seenPlayers = -1;
			return;
		}
		if (__this_01 == null) {
		LAB_02779688:
			ThrowNullReferenceException();
		}
		bVar1 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01);
		if (!bVar1) goto LAB_027794cc;
		if (__this_01._Runner_k__BackingField != this.seenRunner) {
			this.seenRunner = __this_01._Runner_k__BackingField;
			func_0x026009b8();
			this.seenReplyVv = -1;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (WardraftHub._ReplyVv_k__BackingField != this.seenReplyVv) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iVar2 = WardraftHub._ReplyVv_k__BackingField;
			this.seenReplyVv = iVar2;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Player_HubVerdicts.SetHubState(iVar2);
		}
		iVar2 = Wardraft_Network_FusionSession.get_MasterActor(__this_01);
		iVar3 = Wardraft_Network_FusionSession.get_LocalActor(__this_01);
		if (iVar2 != this.seenMaster) {
			if (this.seenMaster != 0) {
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Player_HubVerdicts.DropRelay();
			}
			this.seenMaster = iVar2;
			this.relayDue = true;
			Wardraft_Network_FusionSession.CheckExcludedMaster(__this_01,"master changed");
		}
		pFVar8 = __this_01._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar8,null);
		if (bVar1) {
			if (__this_01._Runner_k__BackingField == null) goto LAB_02779688;
			pSVar7 = __this_01._Runner_k__BackingField[1]._onGameStartAction;
			iVar6 = 0;
			if (pSVar7 != null) {
				if ((char)pSVar7.delegate_trampoline == '\0') goto LAB_027794e8;
				iVar6 = (int)pSVar7.method;
			}
		}
		else {
		LAB_027794e8:
			iVar6 = 0;
		}
		if (iVar6 != this.seenPlayers) {
			if (this.seenPlayers < iVar6) {
				this.relayDue = true;
			}
			this.seenPlayers = iVar6;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (Wardraft_Player_HubVerdicts._Version_k__BackingField == this.seenVersion) {
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = Wardraft_Player_HubVerdicts.get_AnyBan();
			if (!bVar1) goto LAB_02779600;
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.seenVersion = Wardraft_Player_HubVerdicts._Version_k__BackingField;
		bVar1 = Wardraft_Player_HubVerdicts.get_AnyBan();
		if (bVar1) {
			if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_Network_HubVerdictLink.MapBans(__this_01,iVar2,iVar3,in_x3);
		}
		LAB_02779600:
		if ((iVar2 != iVar3) || (iVar3 < 1)) {
			return;
		}
		if (this.relayDue == false) {
			iVar2 = this.relayedVersion;
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (iVar2 == Wardraft_Player_HubVerdicts._Version_k__BackingField) {
				return;
			}
		}
		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		this.relayDue = false;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.relayedVersion = Wardraft_Player_HubVerdicts._Version_k__BackingField;
		Wardraft_Player_HubVerdicts.HubBans(this.scratch);
		if (this.scratch != null) {
			if (this.scratch._size == 0) {
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Player_HubVerdicts._HubState_k__BackingField != 1) {
					return;
				}
			}
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00);
			if (this.scratch != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.scratch,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				SStack_70._index = SStack_88._index;
				SStack_70._version = SStack_88._version;
				SStack_70._list = SStack_88._list;
				SStack_70._current = SStack_88._current;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), value = SStack_70._current, bVar1) {
					pSVar4 = System_Text_Encoding.get_UTF8();
					iVar2 = (**(code **)(*(long *)pSVar4 + 0x1e8)) (pSVar4,value,*(undefined8 *)(*(long *)pSVar4 + 0x1f0));
					iVar3 = System_Text_StringBuilder.get_Length(__this_00);
					if (400 < iVar2 + iVar3 + 1) break;
					iVar2 = System_Text_StringBuilder.get_Length(__this_00);
					if (0 < iVar2) {
						System_Text_StringBuilder.Append(__this_00,10);
					}
					System_Text_StringBuilder.Append(__this_00,value);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
				if (__this_01 != null) {
					pFVar8 = __this_01._Runner_k__BackingField;
					pSVar4 = System_Text_Encoding.get_UTF8();
					if ((__this_00 != null) && (uVar5 = (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method), pSVar4 != null)) {
						payload =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,uVar5,*(undefined8 *)(*(long *)pSVar4 + 0x260));
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
						}
						target = Fusion_PlayerRef.get_None();
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo);
						}
						Wardraft_Network_FusionMessages.Send(pFVar8,0xcd,payload,true,target);
						if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_HubVerdictLink.RelaysSent = Wardraft_Network_HubVerdictLink.RelaysSent + 1;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void MapBans(FusionSession s, int master, int me)
	{
		int actor;
		System_String_o **ppSVar1;
		ushort uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar6;
		VirtualInvokeData *pVVar7;
		long *plVar8;
		undefined8 *puVar9;
		Wardraft_Network_NetworkedPlayer_o *this;
		System_String_o *id;
		int iVar10;
		System_Collections_Generic_List_int__o *pSVar11;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar12;
		long lVar13;
		System_Int32_array *pSVar14;
		int *piVar15;
		ulong uVar16;
		System_Collections_Generic_List_Enumerator_T__o SStack_98;
		undefined1 auStack_80 [16];
		undefined8 uStack_70;

		auStack_80._0_8_ = 0x0;
		auStack_80._8_4_ = 0;
		auStack_80._12_4_ = 0;
		uStack_70._0_4_ = 0;
		uStack_70._4_4_ = 0;
		if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Network_HubVerdictLink.toExclude;
		if (pSVar11 != null) {
			pSVar11._size = 0;
			pSVar11._version = pSVar11._version + 1;
			if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar6 = Wardraft_Network_NetworkedPlayer.get_All();
			if (pSVar6 != null) {
				pSVar12 = pSVar6.klass;
				uVar2._0_1_ = (pSVar12._2).rank;
				uVar2._1_1_ = (pSVar12._2).minimumAlignment;
				uVar16 = (ulong)uVar2;
				if (uVar16 != 0) {
					piVar15 = &((pSVar12._1).interfaceOffsets).offset;
					do {
						if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
							pVVar7 = pSVar12.vtable + *piVar15;
							goto LAB_0277984c;
						}
						uVar16 = uVar16 - 1;
						piVar15 = piVar15 + 4;
					} while (uVar16 != 0);
				}
				pVVar7 = (VirtualInvokeData *) func_0x025e35b8(pSVar6, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo,0);
		LAB_0277984c:
				plVar8 = (long *)(*pVVar7.methodPtr)(pSVar6,pVVar7.method);
		LAB_02779888:
				do {
					do {
						do {
							lVar13 = *plVar8;
							uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
							if (uVar16 != 0) {
								piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar15 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar9 = (undefined8 *)(lVar13 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_027798d4;
									}
									uVar16 = uVar16 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar16 != 0);
							}
							puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_Collections_IEnumerator_TypeInfo,0);
		LAB_027798d4:
							uVar16 = (*(code *)*puVar9)(plVar8,puVar9[1]);
							if ((uVar16 & 1) == 0) {
								if (plVar8 == (long *)0x0) goto LAB_02779b90;
								lVar13 = *plVar8;
								uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
								if (uVar16 == 0) goto LAB_02779b68;
								piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
								goto LAB_02779b50;
							}
							lVar13 = *plVar8;
							uVar16 = (ulong)*(ushort *)(lVar13 + 0x12e);
							if (uVar16 != 0) {
								piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar15 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
										puVar9 = (undefined8 *)(lVar13 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_02779930;
									}
									uVar16 = uVar16 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar16 != 0);
							}
							puVar9 = (undefined8 *) func_0x025e35b8(plVar8, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02779930:
							this = (*(code *)*puVar9)(plVar8,puVar9[1]);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(this,null);
						} while (bVar5);
						bVar5 = Wardraft_Network_NetworkedPlayer.get_IsLocal(this);
					} while (((bVar5) || (iVar10 = *(int *)&this.writtenPf, iVar10 < 1)) || (iVar10 == me));
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Network_FusionSession.IsExcludedActor(iVar10);
				} while (bVar5);
				id = Wardraft_Network_NetworkedPlayer.get_VerifiedPlayFabId(this);
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar5 = Wardraft_Player_HubVerdicts.BannedByHub(id);
				if (bVar5) {
					if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar11 = Wardraft_Network_HubVerdictLink.toExclude;
					iVar10 = *(int *)&this.writtenPf;
					pSVar14 = pSVar11._items;
					pSVar11._version = pSVar11._version + 1;
					uVar3 = pSVar11._size;
					if ((uint)pSVar14.Length <= uVar3) {
						System_Collections_Generic_List<int>.AddWithResize(pSVar11,iVar10, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						goto LAB_02779888;
					}
					piVar15 = pSVar14.m_Items + (long)(int)uVar3 + -8;
				}
				else {
					if (*(int *)&this.writtenPf == master) goto LAB_02779888;
					if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar5 = Wardraft_Player_HubVerdicts.BannedByRelay(id);
					if (!bVar5) goto LAB_02779888;
					if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pMVar4 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar11 = Wardraft_Network_HubVerdictLink.toExclude;
					iVar10 = *(int *)&this.writtenPf;
					pSVar14 = pSVar11._items;
					pSVar11._version = pSVar11._version + 1;
					uVar3 = pSVar11._size;
					iVar10 = -iVar10;
					if ((uint)pSVar14.Length <= uVar3) {
						System_Collections_Generic_List<int>.AddWithResize(pSVar11,iVar10, *(MethodInfo_34F3304 **)(*(long *)(*(long *)(pMVar4 + 0x20) + 0xc0) + 0x70));
						goto LAB_02779888;
					}
					piVar15 = pSVar14.m_Items + (long)(int)uVar3 + -8;
				}
				pSVar11._size = uVar3 + 1;
				piVar15[8] = iVar10;
				goto LAB_02779888;
			}
		}
		goto LAB_02779ca4;
		while( true ) {
			uVar16 = uVar16 - 1;
			piVar15 = piVar15 + 4;
			if (uVar16 == 0) break;
		LAB_02779b50:
			if (*(System_IDisposable_c **)(piVar15 + -2) == System_IDisposable_TypeInfo) {
				puVar9 = (undefined8 *)(lVar13 + (long)*piVar15 * 0x10 + 0x138);
				goto LAB_02779b84;
			}
		}
		LAB_02779b68:
		puVar9 = (undefined8 *)func_0x025e35b8(plVar8,System_IDisposable_TypeInfo,0);
		LAB_02779b84:
		(*(code *)*puVar9)(plVar8,puVar9[1]);
		LAB_02779b90:
		if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar11 = Wardraft_Network_HubVerdictLink.toExclude;
		if (pSVar11 != null) {
			System_Collections_Generic_List<int>.GetEnumerator(&SStack_98,pSVar11, Method_System_Collections_Generic_List<int>_GetEnumerator__);
			auStack_80._8_4_ = SStack_98._index;
			auStack_80._12_4_ = SStack_98._version;
			auStack_80._0_8_ = SStack_98._list;
			uStack_70 = SStack_98._current;
			while( true ) {
				bVar5 = System_Collections_Generic_List_Enumerator<int>.MoveNext(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__);
				if (!bVar5) {
					System_Collections_Generic_List_Enumerator<int>.Dispose(auStack_80,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
					return;
				}
				iVar10 = (int)uStack_70;
				if ((System_Math_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (s == null) break;
				ppSVar1 = &"hub verdict (authority relay)";
				if (-1 < iVar10) {
					ppSVar1 = &"hub verdict";
				}
				actor = -iVar10;
				if (-1 < iVar10) {
					actor = iVar10;
				}
				Wardraft_Network_FusionSession.Exclude(s,actor,*ppSVar1);
			}
			ThrowNullReferenceException();
		}
		LAB_02779ca4:
		ThrowNullReferenceException();
	}

	private void SendRelay(FusionSession s)
	{
		Il2CppObject *value;
		bool bVar1;
		int iVar2;
		int iVar3;
		Fusion_PlayerRef_o target;
		System_Text_StringBuilder_o *__this_00;
		System_Text_Encoding_o *pSVar4;
		undefined8 uVar5;
		System_Byte_array *payload;
		Fusion_NetworkRunner_o *runner;
		System_Collections_Generic_List_Enumerator_T__o SStack_88;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;

		SStack_70._list = 0x0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._current = 0x0;
		this.relayDue = false;
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this.relayedVersion = Wardraft_Player_HubVerdicts._Version_k__BackingField;
		Wardraft_Player_HubVerdicts.HubBans(this.scratch);
		if (this.scratch != null) {
			if (this.scratch._size == 0) {
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if (Wardraft_Player_HubVerdicts._HubState_k__BackingField != 1) {
					return;
				}
			}
			__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
			System_Text_StringBuilder.ctor(__this_00);
			if (this.scratch != null) {
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_88,this.scratch,  Method_System_Collections_Generic_List<string>_GetEnumerator__);
				SStack_70._index = SStack_88._index;
				SStack_70._version = SStack_88._version;
				SStack_70._list = SStack_88._list;
				SStack_70._current = SStack_88._current;
				while (bVar1 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<string>_MoveNext__), value = SStack_70._current, bVar1) {
					pSVar4 = System_Text_Encoding.get_UTF8();
					iVar2 = (**(code **)(*(long *)pSVar4 + 0x1e8)) (pSVar4,value,*(undefined8 *)(*(long *)pSVar4 + 0x1f0));
					iVar3 = System_Text_StringBuilder.get_Length(__this_00);
					if (400 < iVar2 + iVar3 + 1) break;
					iVar2 = System_Text_StringBuilder.get_Length(__this_00);
					if (0 < iVar2) {
						System_Text_StringBuilder.Append(__this_00,10);
					}
					System_Text_StringBuilder.Append(__this_00,value);
				}
				System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_70,  Method_System_Collections_Generic_List_Enumerator<string>_Dispose__);
				if (s != null) {
					runner = s._Runner_k__BackingField;
					pSVar4 = System_Text_Encoding.get_UTF8();
					if ((__this_00 != null) && (uVar5 = (*(__this_00.klass.vtable)._3_ToString.methodPtr) (__this_00,(__this_00.klass.vtable)._3_ToString.method), pSVar4 != null)) {
						payload =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,uVar5,*(undefined8 *)(*(long *)pSVar4 + 0x260));
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
						}
						target = Fusion_PlayerRef.get_None();
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(Wardraft_Network_FusionMessages_TypeInfo);
						}
						Wardraft_Network_FusionMessages.Send(runner,0xcd,payload,true,target);
						if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						Wardraft_Network_HubVerdictLink.RelaysSent = Wardraft_Network_HubVerdictLink.RelaysSent + 1;
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void OnReceived(NetworkRunner runner, int sender, byte code, byte[] data)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_object__o *this;
		System_Text_Encoding_o *pSVar5;
		System_String_o *pSVar6;
		System_String_array *pSVar7;
		System_String_o *pSVar8;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_Object_array *pSVar9;
		Wardraft_Network_FusionSession_o *__this_01;
		uint uVar10;
		Fusion_NetworkRunner_o *x;

		if (code == 0xcd) {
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
			bVar3 = UnityEngine_Object.op_Equality(__this_01,null);
			if (!bVar3) {
				if (__this_01 == null) goto LAB_0277a62c;
				x = __this_01._Runner_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,runner);
				if ((!bVar3) && (bVar3 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_01), bVar3)) {
					if ((0 < sender) && ((((iVar4 = Wardraft_Network_FusionSession.get_MasterActor(__this_01), iVar4 == sender && (iVar4 = Wardraft_Network_FusionSession.get_LocalActor(__this_01), data != null)) && (iVar4 != sender)) && ((int)data.Length < 0x191)))) {
						this =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
						System_Collections_Generic_List<object>.ctor(this, Method_System_Collections_Generic_List<string>__ctor__);
						pSVar5 = System_Text_Encoding.get_UTF8();
						if (((pSVar5 != null) && (pSVar6 =  (**(code **)(*(long *)pSVar5 + 0x368)) (pSVar5,data,*(undefined8 *)(*(long *)pSVar5 + 0x370)), pSVar6 != null)) && (pSVar7 = System_String.Split(pSVar6,10,0), pSVar7 != null)) {
							uVar1 = (uint)pSVar7.Length;
							if (0 < (int)uVar1) {
								uVar10 = 0;
								do {
									if (pSVar7[(int)uVar10] == null) goto LAB_0277a62c;
									pSVar6 = System_String.Trim(pSVar7[(int)uVar10]);
									pSVar8 = Wardraft_Player_PlayerKeys.Verified(pSVar6);
									if (pSVar8 == null) goto LAB_0277a62c;
									if (0 < pSVar8._stringLength) {
										if (this == null) goto LAB_0277a62c;
										bVar3 = System_Collections_Generic_List<object>.Contains(this,pSVar6,  Method_System_Collections_Generic_List<string>_Contains__);
										pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
										if (!bVar3) {
											pSVar9 = this._items;
											this._version = this._version + 1;
											if (pSVar9 == null) goto LAB_0277a62c;
											uVar1 = this._size;
											if (uVar1 < (uint)pSVar9.Length) {
												this._size = uVar1 + 1;
												pSVar9[(int)uVar1] = pSVar6;
												func_0x026009b8(pSVar9.m_Items + (int)uVar1,pSVar6);
											}
											else {
												System_Collections_Generic_List<object>.AddWithResize(this,pSVar6, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar2 + 0x20) + 0xc0) + 0x70));
											}
										}
									}
									uVar1 = (uint)pSVar7.Length;
									uVar10 = uVar10 + 1;
								} while ((int)uVar10 < (int)uVar1);
							}
							if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							__this_00 = Wardraft_Network_NetworkedPlayer.Find(sender);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(UnityEngine_Object_TypeInfo);
							}
							bVar3 = UnityEngine_Object.op_Inequality(__this_00,null);
							if (bVar3) {
								if ((__this_00 == null) || (pSVar6 = Wardraft_Network_NetworkedPlayer.get_VerifiedPlayFabId(__this_00), this == null)) goto LAB_0277a62c;
								System_Collections_Generic_List<object>.Remove(this,pSVar6,  Method_System_Collections_Generic_List<string>_Remove__);
							}
							if ((Wardraft_Player_HubVerdicts_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar3 = Wardraft_Player_HubVerdicts.ApplyRelay(sender,this);
							if (!bVar3) {
								return;
							}
							if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							Wardraft_Network_HubVerdictLink.RelaysAccepted = Wardraft_Network_HubVerdictLink.RelaysAccepted + 1;
							return;
						}
		LAB_0277a62c:
						ThrowNullReferenceException();
					}
					if ((Wardraft_Network_HubVerdictLink_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					Wardraft_Network_HubVerdictLink.RelaysRefused = Wardraft_Network_HubVerdictLink.RelaysRefused + 1;
				}
			}
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__o *__this_00;
		MethodInfo *extraout_x1;

		this.seenVersion = -1;
		this.seenPlayers = -1;
		this.relayedVersion = -1;
		this.seenReplyVv = -1;
		__this_00 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<object>.ctor(__this_00, Method_System_Collections_Generic_List<string>__ctor__);
		this.scratch = __this_00;
		func_0x026009b8(&this.scratch,__this_00);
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
		System_Collections_Generic_List_int__o *this;
		System_Collections_Generic_List_int__o **ppSVar4;

		this =  func_0x02600c80(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(this,Method_System_Collections_Generic_List<int>__ctor__);
		ppSVar4 = &Wardraft_Network_HubVerdictLink.toExclude;
		*ppSVar4 = this;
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

