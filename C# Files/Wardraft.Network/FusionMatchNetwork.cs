// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Wardraft.Network
public class FusionMatchNetwork : MonoBehaviour, IMatchTransport, IMatchAuthorityRequest, IMatchAuthorityHandoff, IMatchPresence // TypeDefIndex: 406
{
	// Fields
	private static FusionMatchNetwork instance; // 0x0
	public static bool TestForceClosed; // 0x8

	// Properties
	private FusionSession Session { get; }
	public bool Online { get; }
	public int LocalActor { get; }
	public int MasterActor { get; }
	public int ServerTimeMs { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_FusionMatchNetwork_StaticFields *pWVar4;
		Wardraft_Network_FusionMatchNetwork_o *pWVar5;

		pWVar5 = Wardraft_Network_FusionMatchNetwork.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FusionMatchNetwork]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FusionMatchNetwork>__);
			Wardraft_Network_FusionMatchNetwork.instance = pWVar5;
			pWVar4 = Wardraft_Network_FusionMatchNetwork_TypeInfo.static_fields;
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

	private FusionSession get_Session()
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
		}
		return Wardraft_Network_FusionSession._Main_k__BackingField;
	}

	private void Awake()
	{
		System_Action_NetworkRunner__int__byte__byte____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_NetworkRunner__int__byte__byte____o *pSVar5;
		System_Delegate_o *b;
		System_Action_NetworkRunner__int__byte__byte____o *a;

		Wardraft_Match_MatchNet.Transport = this;
		func_0x026009b8(Wardraft_Match_MatchNet_TypeInfo.static_fields,this);
		b = func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo);
		System_Action<object,_int,_byte,_object>.ctor(b,this, (longlong)Method_Wardraft_Network_FusionMatchNetwork_OnReceived__, 0x0);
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
		System_Action_NetworkRunner__int__byte__byte____o *value;
		Wardraft_Match_MatchNet_StaticFields *pWVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		Wardraft_Network_FusionMatchNetwork_o *x;

		value =  func_0x02600c80(System_Action<NetworkRunner,_int,_byte,_byte[]>_TypeInfo,method);
		System_Action<object,_int,_byte,_object>.ctor(value,this, (longlong)Method_Wardraft_Network_FusionMatchNetwork_OnReceived__, 0x0);
		method_00 = extraout_x1_00;
		if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			method_00 = extraout_x1_01;
		}
		Wardraft_Network_FusionMessages.remove_Received(value,method_00);
		if ( Wardraft_Match_MatchNet.Transport == this) {
			Wardraft_Match_MatchNet.Transport = 0x0;
			pWVar4 = Wardraft_Match_MatchNet_TypeInfo.static_fields;
		}
		else {
			x = Wardraft_Network_FusionMatchNetwork.instance;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar3 = UnityEngine_Object.op_Equality(x,this);
			if (!bVar3) {
				return;
			}
			Wardraft_Network_FusionMatchNetwork.instance = 0x0;
			pWVar4 = (Wardraft_Match_MatchNet_StaticFields *) Wardraft_Network_FusionMatchNetwork_TypeInfo.static_fields;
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

	private void LateUpdate()
	{
		System_String_o **ppSVar1;
		byte bVar2;
		uint uVar3;
		bool bVar4;
		bool moving;
		bool joinable;
		bool bVar5;
		int iVar6;
		int iVar7;
		int iVar8;
		Wardraft_Network_FusionSession_o *__this_00;
		System_String_o *message;
		System_Collections_Generic_Dictionary_string__SessionProperty__o *customProperties;
		Il2CppObject *pIVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		System_Action_NetworkRunner__o *pSVar10;
		Wardraft_Match_MatchDirector_o *__this_01;
		Fusion_NetworkRunner_o *pFVar11;
		float fVar12;
		undefined1 auVar13 [16];

		auVar13._8_8_ = method;
		auVar13._0_8_ = this;
		__this_00 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar13._0_8_,auVar13._8_8_);
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Match_MatchDirector_TypeInfo);
		}
		if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_01 = Wardraft_Match_MatchDirector._Instance_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
			if (!bVar4) {
				if (__this_01 == null) goto LAB_0274b8d8;
				bVar4 = Wardraft_Match_MatchDirector.get_Running(__this_01);
				if (bVar4) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					iVar6 = Wardraft_CargoPlane_Destinations.get_Current();
					bVar4 = Wardraft_CargoPlane_Destinations.IsMatch(iVar6);
					if (bVar4) {
						if (__this_00 != null) {
							pFVar11 = __this_00._Runner_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = UnityEngine_Object.op_Inequality(pFVar11,null);
							if (bVar4) {
								if (__this_00._Runner_k__BackingField == null) goto LAB_0274b8d8;
								pSVar10 = __this_00._Runner_k__BackingField[1]._onGameStartAction;
								if (((pSVar10 != null) && ((char)pSVar10.delegate_trampoline != '\0')) && (iVar6 = *(int *)((long)&pSVar10.method + 4), 0 < iVar6)) {
									if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									Wardraft_Match_MatchDirector.Capacity = iVar6;
								}
							}
							if ((Wardraft_Match_MatchDirector_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar4 = Wardraft_Match_MatchDirector.get_PubDraftZone();
							if (((!bVar4) || ((__this_01._Phase_k__BackingField < 5 && ((1 << (ulong)(__this_01._Phase_k__BackingField & 0x1f) & 0x13U) != 0)))) || (bVar4 = Wardraft_Match_MatchDirector.get_RejoinWindowOpen(__this_01), bVar4)) {
								bVar4 = false;
							}
							else {
								bVar4 = Wardraft_Match_MatchDirector.get_LateJoinOpen(__this_01);
								bVar4 = !bVar4;
							}
							bVar5 = Wardraft_Network_FusionMatchNetwork.TestForceClosed;
							moving = Wardraft_Match_MatchDirector.get_Moving(__this_01);
							joinable = Wardraft_Match_MatchDirector.get_Joinable(__this_01);
							if ((Wardraft_Match_PubMergeRules_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c(Wardraft_Match_PubMergeRules_TypeInfo);
							}
							iVar6 = Wardraft_Match_PubMergeRules.JoinableValue(moving,joinable);
							bVar2 = __this_01._Phase_k__BackingField;
							bVar4 = (bool)(~(bVar4 | bVar5 != false) & 1);
							pFVar11 = __this_00._Runner_k__BackingField;
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar5 = UnityEngine_Object.op_Equality(pFVar11,null);
							if (!bVar5) {
								bVar5 = Fusion_NetworkRunner.get_IsRunning(pFVar11);
								if (((bVar5) && (bVar5 = Fusion_NetworkRunner.get_IsSinglePlayer(pFVar11), !bVar5)) && (__this_00._State_k__BackingField == 4)) {
									if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									iVar7 = Wardraft_CargoPlane_Destinations.get_Current();
									bVar5 = Wardraft_CargoPlane_Destinations.IsMatch(iVar7);
									if (bVar5) {
										iVar7 = Wardraft_Network_FusionSession.get_MasterActor(__this_00,method_00);
										iVar8 = Wardraft_Network_FusionSession.get_LocalActor(__this_00,method_01);
										if ((((iVar7 == iVar8) && (pSVar10 = pFVar11[1]._onGameStartAction, pSVar10 != null)) && (*(bool *)&pSVar10.delegate_trampoline != false)) && ((*(bool *)((long)&pSVar10.delegate_trampoline + 1) != false) != bVar4)) {
											Fusion_SessionInfo.set_IsOpen(pSVar10,bVar4);
											ppSVar1 = &"OPEN again";
											if (bVar4 == false) {
												ppSVar1 = &"CLOSED (3-2-1 / round: no late join)";
											}
											message = System_String.Concat("[Network] Match session ",*ppSVar1,".");
											if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
												func_0x02600b6c();
											}
											UnityEngine_Debug.Log(message);
										}
										fVar12 = UnityEngine_Time.get_unscaledTime();
										if (__this_00.nextPropCheck <= fVar12) {
											fVar12 = UnityEngine_Time.get_unscaledTime();
											__this_00.nextPropCheck = fVar12 + 0.5;
											iVar7 = Wardraft_Network_FusionSession.get_MasterActor(__this_00,method_02);
											iVar8 = Wardraft_Network_FusionSession.get_LocalActor(__this_00,method_03);
											if (((iVar7 == iVar8) && (pSVar10 = pFVar11[1]._onGameStartAction, pSVar10 != null)) && ((char)pSVar10.delegate_trampoline != '\0')) {
												uVar3 = *(int *)((long)&pSVar10.method + 4) - (int)pSVar10.method;
												uVar3 = uVar3 & ((int)uVar3 >> 0x1f ^ 0xffffffffU);
												if (((__this_00.shownJoinable != iVar6) || (uVar3 != __this_00.shownOpen)) || (__this_00.shownPhase != (uint)bVar2)) {
													__this_00.shownJoinable = iVar6;
													__this_00.shownOpen = uVar3;
													__this_00.shownPhase = (uint)bVar2;
													customProperties =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
													System_Collections_Generic_Dictionary<object,_object>.ctor( customProperties,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
													pIVar9 =  Fusion_SessionProperty.op_Implicit(iVar6);
													if (customProperties == null)
													{
														ThrowNullReferenceException();
													}
													System_Collections_Generic_Dictionary<object,_object>.Add( customProperties,"joinable",pIVar9,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
													pIVar9 =  Fusion_SessionProperty.op_Implicit(uVar3);
													System_Collections_Generic_Dictionary<object,_object>.Add( customProperties,"open",pIVar9,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
													pIVar9 =  Fusion_SessionProperty.op_Implicit((uint)bVar2);
													System_Collections_Generic_Dictionary<object,_object>.Add( customProperties,"phase",pIVar9,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
													Fusion_SessionInfo.UpdateCustomProperties(pSVar10,customProperties);
												}
											}
										}
									}
								}
							}
							return;
						}
		LAB_0274b8d8:
						ThrowNullReferenceException();
					}
				}
			}
		}
		return;
	}

	public bool get_Online()
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar3 [16];

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar3._0_8_,auVar3._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar1,method_00);
		x = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (pWVar2._Runner_k__BackingField == null) {
		LAB_02742fd8:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
			if (bVar1) {
				if (pWVar2._Runner_k__BackingField == null) goto LAB_02742fd8;
				bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
				if (!bVar1) {
					return pWVar2._State_k__BackingField == 4;
				}
			}
		}
		return false;
	}

	public int get_LocalActor()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Nullable_int__o SVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) {
		LAB_02745390:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) goto LAB_02745390;
		key = Fusion_NetworkRunner.get_LocalPlayer(pWVar2._Runner_k__BackingField);
		FStack_28 = key;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw < 1) {
			return 0;
		}
		if (pWVar2.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar2.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar3 = Fusion_NetworkRunner.GetPlayerActorId(pWVar2._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar3.value;
			if (iStack_24 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			iStack_24 = 0;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			if (iStack_24 < 2) {
				iStack_24 = 1;
			}
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar2._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar2._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar2.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar2.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar2.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar2.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public int get_MasterActor()
	{
		bool bVar1;
		Fusion_PlayerRef_o key;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Nullable_int__o SVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *pFVar4;
		undefined1 auVar5 [16];
		Fusion_PlayerRef_o FStack_28;
		int iStack_24;

		auVar5._8_8_ = method;
		auVar5._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return 0;
		}
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar1,method_00);
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
		if (bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) {
		LAB_027452e8:
			ThrowNullReferenceException();
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
		if (!bVar1) {
			return 0;
		}
		if (pWVar2._Runner_k__BackingField == null) goto LAB_027452e8;
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
		if (bVar1) {
			pFVar4 = pWVar2._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
			if (!bVar1) {
				return 0;
			}
			if (pWVar2._Runner_k__BackingField == null) {
		LAB_02745390:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(pWVar2._Runner_k__BackingField);
			if (!bVar1) {
				return 0;
			}
			if (pWVar2._Runner_k__BackingField == null) goto LAB_02745390;
			key = Fusion_NetworkRunner.get_LocalPlayer(pWVar2._Runner_k__BackingField);
		}
		else {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_027452e8;
			key = Fusion_NetworkRunner.GetMasterClient(pWVar2._Runner_k__BackingField);
		}
		FStack_28.Raw = key.Raw;
		iStack_24 = 0;
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw == 0) {
			return 0;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (key.Raw < 1) {
			return 0;
		}
		if (pWVar2.actors == null) goto LAB_0274d294;
		bVar1 = System_Collections_Generic_Dictionary<PlayerRef,_int>.TryGetValue(pWVar2.actors,key,&iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_TryGetValue__);
		if (bVar1) {
			return iStack_24;
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(pWVar2._Runner_k__BackingField);
			if (bVar1) goto LAB_0274d1ac;
			if (pWVar2._Runner_k__BackingField == null) goto LAB_0274d294;
			SVar3 = Fusion_NetworkRunner.GetPlayerActorId(pWVar2._Runner_k__BackingField,FStack_28);
			iStack_24 = SVar3.value;
			if (iStack_24 < 1) {
				return 0;
			}
		}
		else {
		LAB_0274d1ac:
			iStack_24 = 0;
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			iStack_24 = Fusion_PlayerRef.get_PlayerId(&FStack_28);
			if (iStack_24 < 2) {
				iStack_24 = 1;
			}
		}
		pFVar4 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (!bVar1) {
			return iStack_24;
		}
		if (pWVar2._Runner_k__BackingField != null) {
			bVar1 = Fusion_NetworkRunner.IsPlayerValid(pWVar2._Runner_k__BackingField,FStack_28);
			if (!bVar1) {
				return iStack_24;
			}
			if (pWVar2.departedRefs != null) {
				bVar1 = System_Collections_Generic_HashSet<PlayerRef>.Contains(pWVar2.departedRefs,FStack_28,  Method_System_Collections_Generic_HashSet<PlayerRef>_Contains__);
				if (bVar1) {
					return iStack_24;
				}
				if (pWVar2.actors != null) {
					System_Collections_Generic_Dictionary<PlayerRef,_int>.set_Item(pWVar2.actors,FStack_28,iStack_24,  Method_System_Collections_Generic_Dictionary<PlayerRef,_int>_set_Item__);
					return iStack_24;
				}
			}
		}
		LAB_0274d294:
		ThrowNullReferenceException();
	}

	public int get_ServerTimeMs()
	{
		int iVar1;
		bool bVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		Fusion_NetworkRunner_o *__this_00;
		Fusion_NetworkRunner_o *x;
		float fVar4;
		double dVar5;
		double dVar6;
		undefined1 auVar7 [16];
		double dStack_38;
		double in_stack_ffffffffffffffe8;

		auVar7._8_8_ = method;
		auVar7._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar2) {
			fVar4 = UnityEngine_Time.get_time();
			if ((System_Math_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			dVar6 = (double)(fVar4 * 1000.0);
			dVar5 = (double)func_0x05699b50(dVar6,&stack0xffffffffffffffe8);
			if (0.0 <= fVar4 * 1000.0) {
				if (dVar5 != 0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + 0.5);
					goto LAB_0274c0d0;
				}
				dVar5 = 1.0;
			}
			else {
				if (dVar5 != -0.5) {
					in_stack_ffffffffffffffe8 = (double)(long)(dVar6 + -0.5);
					goto LAB_0274c0d0;
				}
				dVar5 = -1.0;
			}
			if (((long)in_stack_ffffffffffffffe8 & 1U) != 0) {
				in_stack_ffffffffffffffe8 = in_stack_ffffffffffffffe8 + dVar5;
			}
		LAB_0274c0d0:
			iVar1 = -0x80000000;
			if (in_stack_ffffffffffffffe8 != INFINITY) {
				iVar1 = (int)in_stack_ffffffffffffffe8;
			}
			return iVar1;
		}
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar2,method_00);
		__this_00 = pWVar3._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar2) {
			bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (bVar2) {
				x = pWVar3.clockReadyRunner;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,__this_00);
				if (bVar2) {
					fVar4 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
					iVar1 = -0x80000000;
					if (fVar4 * 1000.0 != INFINITY) {
						iVar1 = (int)(fVar4 * 1000.0);
					}
					pWVar3.lastServerMs = iVar1;
					pWVar3.clockReadyRunner = __this_00;
					func_0x026009b8(&pWVar3.clockReadyRunner,__this_00);
					return pWVar3.lastServerMs;
				}
				fVar4 = Fusion_NetworkRunner.get_LocalRenderTime(__this_00);
				iVar1 = -0x80000000;
				if (fVar4 * 1000.0 != INFINITY) {
					iVar1 = (int)(fVar4 * 1000.0);
				}
				goto LAB_02748a70;
			}
		}
		fVar4 = UnityEngine_Time.get_time();
		if ((System_Math_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		dVar6 = (double)(fVar4 * 1000.0);
		dVar5 = (double)func_0x05699b50(dVar6,&dStack_38);
		if (0.0 <= fVar4 * 1000.0) {
			if (dVar5 == 0.5) {
				dVar5 = 1.0;
				goto LAB_02748a30;
			}
			dStack_38 = (double)(long)(dVar6 + 0.5);
		}
		else if (dVar5 == -0.5) {
			dVar5 = -1.0;
		LAB_02748a30:
			if (((long)dStack_38 & 1U) != 0) {
				dStack_38 = dStack_38 + dVar5;
			}
		}
		else {
			dStack_38 = (double)(long)(dVar6 + -0.5);
		}
		iVar1 = -0x80000000;
		if (dStack_38 != INFINITY) {
			iVar1 = (int)dStack_38;
		}
		LAB_02748a70:
		pWVar3.lastServerMs = iVar1;
		return iVar1;
	}

	public bool IsActorInRoom(int actor)
	{
		bool bVar1;
		Fusion_PlayerRef_o FVar2;
		Fusion_PlayerRef_o FVar3;
		Wardraft_Network_FusionSession_o *pWVar4;
		MethodInfo *method_00;
		MethodInfo *pMVar5;
		undefined1 auVar6 [16];

		pMVar5 = (ulong)(uint)actor;
		pWVar4 = Wardraft_Network_FusionMatchNetwork.get_Session(this,pMVar5);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar5 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pWVar4,null);
		if (bVar1) {
			pWVar4 = Wardraft_Network_FusionMatchNetwork.get_Session(0x1,method_00);
			if (pWVar4 != null) {
				if (actor < 1) {
					bVar1 = false;
				}
				else {
					FVar2 = Wardraft_Network_FusionSession.PlayerOf(pWVar4,actor,pMVar5);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar3 = Fusion_PlayerRef.get_None();
					bVar1 = FVar2.Raw != FVar3.Raw;
				}
				return bVar1;
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	public string PlayerName(int actor)
	{
		long lVar1;
		bool bVar2;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		Wardraft_Network_FusionSession_o *pWVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Fusion_NetworkObject_o *pFVar5;
		Fusion_NetworkRunner_o *exists;
		undefined1 auVar6 [16];
		Fusion_NetworkString__32__o FStack_d0;
		long lStack_48;

		method_00 = (ulong)(uint)actor;
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session(this,method_00);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar2) {
			return "";
		}
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar2,method_01);
		if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		__this_00 = Wardraft_Network_NetworkedPlayer.Find(actor);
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
		pFVar5 = __this_00._object;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar5,null);
		pSVar4 = "";
		if (bVar2) {
			pFVar5 = __this_00._object;
			if (pFVar5 == null) {
		LAB_0277d3d4:
				ThrowNullReferenceException();
			}
			exists = pFVar5._runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Implicit(exists);
			pSVar4 = "";
			if (bVar2) {
				if (pFVar5._runner == null) goto LAB_0277d3d4;
				auVar6 = func_0x026bdfb8(pFVar5._runner,pFVar5,0);
				pSVar4 = "";
				if ((auVar6._0_8_ & 1) != 0) {
					Wardraft_Network_NetworkedPlayer.get_NetName(&FStack_d0,__this_00,auVar6._8_8_);
					pSVar4 = Fusion_NetworkString<_32>.ToString(&FStack_d0, Method_Fusion_NetworkString<_32>_ToString__);
				}
			}
		}
		if (*(long *)(lVar1 + 0x28) != lStack_48) {
			FUN_05699c00();
		}
		return pSVar4;
	}

	public bool IsActorActive(int actor, float seconds)
	{
		bool bVar1;
		int iVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *extraout_x1;
		float fVar4;
		undefined1 auVar5 [16];
		float fStack_24;

		method_00 = (ulong)(uint)actor;
		method_01 = method_00;
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session(this,method_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (!bVar1) {
			return false;
		}
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar1,method_02);
		fStack_24 = 0.0;
		iVar2 = Wardraft_Network_FusionSession.get_LocalActor(pWVar3,method_00);
		if (iVar2 == actor) {
			bVar1 = true;
		}
		else {
			if (pWVar3.excluded == null) {
		LAB_0274c3a8:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_HashSet<int>.Contains(pWVar3.excluded,actor,  Method_System_Collections_Generic_HashSet<int>_Contains__);
			if (!bVar1) {
				if (pWVar3.headMovedAt == null) goto LAB_0274c3a8;
				bVar1 = System_Collections_Generic_Dictionary<int,_float>.TryGetValue(pWVar3.headMovedAt,actor,&fStack_24,  Method_System_Collections_Generic_Dictionary<int,_float>_TryGetValue__);
				if (bVar1) {
					fVar4 = UnityEngine_Time.get_realtimeSinceStartup();
					return fVar4 - fStack_24 <= seconds;
				}
			}
			bVar1 = false;
		}
		return bVar1;
	}

	public bool RequestAuthority(string why)
	{
		bool bVar1;
		Wardraft_Network_FusionSession_o *pWVar2;
		System_Object_array *args;
		System_String_o *pSVar3;
		long lVar4;
		Il2CppObject *pIVar5;
		undefined8 uVar6;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		Fusion_NetworkRunner_o *__this_00;
		undefined1 auVar7 [16];
		int iStack_28;
		int iStack_24;

		auVar7._8_8_ = why;
		auVar7._0_8_ = this;
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar7._0_8_,auVar7._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar2,null);
		if (!bVar1) {
			return false;
		}
		pWVar2 = Wardraft_Network_FusionMatchNetwork.get_Session((ulong)bVar1,method_00);
		__this_00 = pWVar2._Runner_k__BackingField;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar1) {
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_00);
			if (((((bVar1) && (bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_00), !bVar1)) && (pWVar2._State_k__BackingField == 4)) && ((pWVar2.userLeaving == false && (pWVar2.starting == false)))) && (bVar1 = Fusion_NetworkRunner.get_IsSharedModeMasterClient(__this_00), !bVar1)) {
				Fusion_NetworkRunner.RequestMasterClientReassign(__this_00);
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_Network_FusionSession.MasterRequests = Wardraft_Network_FusionSession.MasterRequests + 1;
				auVar7 = func_0x02600adc(object___TypeInfo,4);
				args = auVar7._0_8_;
				pSVar3 = Wardraft_Network_FusionSession.get_SessionName(pWVar2,auVar7._8_8_);
				args[0] = pSVar3;
				func_0x026009b8(args.m_Items,pSVar3);
				args[1] = why;
				func_0x026009b8(args.m_Items + 1,why);
				iStack_24 = Wardraft_Network_FusionSession.get_MasterActor(pWVar2,method_01);
				pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_24);
				args[2] = pIVar5;
				func_0x026009b8(args.m_Items + 2,pIVar5);
				iStack_28 = Wardraft_Network_FusionSession.get_LocalActor(pWVar2,method_02);
				pIVar5 = func_0x02600b74(int_TypeInfo,&iStack_28);
				if (3 < (uint)args.Length) {
					args[3] = pIVar5;
					func_0x026009b8(args.m_Items + 3,pIVar5);
					pSVar3 = System_String.Format("[Network] Asking to become the master client of '{0}' ({1}); master now actor {2}, me {3}.",args);
					if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					UnityEngine_Debug.LogWarning(pSVar3);
					return true;
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	public bool HandOffAuthority(string why)
	{
		bool bVar1;
		Fusion_PlayerRef_o player;
		Fusion_PlayerRef_o FVar2;
		Fusion_PlayerRef_o FVar3;
		int actor;
		Wardraft_Network_FusionSession_o *__this_00;
		System_Collections_Generic_IEnumerable_PlayerRef__o *pSVar4;
		undefined8 *puVar5;
		long *plVar6;
		Il2CppObject *arg1;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		long lVar7;
		ulong uVar8;
		int *piVar9;
		Fusion_NetworkRunner_o *__this_01;
		int iVar10;
		undefined1 auVar11 [16];
		int iStack_64;

		auVar11._8_8_ = why;
		auVar11._0_8_ = this;
		__this_00 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar11._0_8_,auVar11._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(__this_00,null);
		__this_01 = 0x0;
		if (bVar1) {
			__this_01 = __this_00._Runner_k__BackingField;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(__this_01,null);
		if (bVar1) {
			return false;
		}
		bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_01);
		if (!bVar1) {
			return false;
		}
		bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_01);
		if (bVar1) {
			return false;
		}
		bVar1 = Fusion_NetworkRunner.get_IsSharedModeMasterClient(__this_01);
		if (!bVar1) {
			return false;
		}
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		player = Fusion_PlayerRef.get_None();
		pSVar4 = Fusion_NetworkRunner.get_ActivePlayers(__this_01);
		lVar7 = *(long *)pSVar4;
		uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
		if (uVar8 != 0) {
			piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
			do {
				if (*(System_Collections_Generic_IEnumerable_PlayerRef__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerable<PlayerRef>_TypeInfo) {
					puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
					goto LAB_0274caec;
				}
				uVar8 = uVar8 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar8 != 0);
		}
		method_01 = 0x0;
		puVar5 = (undefined8 *)func_0x025e35b8(pSVar4);
		LAB_0274caec:
		plVar6 = (long *)(*(code *)*puVar5)(pSVar4,puVar5[1]);
		iVar10 = 0x7fffffff;
		do {
			lVar7 = *plVar6;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_IEnumerator_c **)(piVar9 + -2) == System_Collections_IEnumerator_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_0274cb68;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			method_01 = 0x0;
			puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_0274cb68:
			uVar8 = (*(code *)*puVar5)(plVar6,puVar5[1]);
			if ((uVar8 & 1) == 0) {
				if (plVar6 == (long *)0x0) goto LAB_0274ccbc;
				lVar7 = *plVar6;
				uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
				if (uVar8 == 0) goto LAB_0274cc94;
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				break;
			}
			lVar7 = *plVar6;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x12e);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
				do {
					if (*(System_Collections_Generic_IEnumerator_PlayerRef__c **)(piVar9 + -2) == System_Collections_Generic_IEnumerator<PlayerRef>_TypeInfo) {
						puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
						goto LAB_0274cbc4;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			method_01 = 0x0;
			puVar5 = (undefined8 *)func_0x025e35b8(plVar6);
		LAB_0274cbc4:
			FVar2.Raw = (*(code *)*puVar5)(plVar6,puVar5[1]);
			FVar3 = Fusion_NetworkRunner.get_LocalPlayer(__this_01);
			if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (FVar2.Raw != FVar3.Raw) {
				actor = Wardraft_Network_FusionSession.ActorOf(__this_00,FVar2,method_01);
				if ((0 < actor) && (actor < iVar10)) {
					method_00 = extraout_x1;
					if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
						method_00 = extraout_x1_00;
					}
					bVar1 = Wardraft_Network_FusionSession.IsExcludedActor(actor,method_00);
					if (!bVar1) {
						iVar10 = actor;
						player.Raw = FVar2.Raw;
					}
				}
			}
		} while( true );
		while( true ) {
			uVar8 = uVar8 - 1;
			piVar9 = piVar9 + 4;
			if (uVar8 == 0) break;
			if (*(System_IDisposable_c **)(piVar9 + -2) == System_IDisposable_TypeInfo) {
				puVar5 = (undefined8 *)(lVar7 + (long)*piVar9 * 0x10 + 0x138);
				goto LAB_0274ccb0;
			}
		}
		LAB_0274cc94:
		puVar5 = (undefined8 *)func_0x025e35b8(plVar6,System_IDisposable_TypeInfo,0);
		LAB_0274ccb0:
		(*(code *)*puVar5)(plVar6,puVar5[1]);
		LAB_0274ccbc:
		if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		FVar2 = Fusion_PlayerRef.get_None();
		if (player.Raw == FVar2.Raw) {
			return false;
		}
		Fusion_NetworkRunner.SetMasterClient(__this_01,player);
		iStack_64 = iVar10;
		arg1 = func_0x02600b74(int_TypeInfo,&iStack_64);
		message = System_String.Format("[Network] v61 match authority hand-off ({0}): master handed to actor {1}.",why,arg1);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Debug.LogWarning(message);
		return true;
	}

	public void GetActors(List<int> actors)
	{
		uint uVar1;
		bool bVar2;
		Fusion_PlayerRef_o player;
		int item;
		Wardraft_Network_FusionSession_o *__this_00;
		System_Collections_Generic_IEnumerable_PlayerRef__o *pSVar3;
		undefined8 *puVar4;
		long *plVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar6;
		MethodInfo *method_00;
		long lVar7;
		System_Int32_array *pSVar8;
		ulong uVar9;
		int *piVar10;
		Fusion_NetworkRunner_o *x;
		undefined1 auVar11 [16];

		auVar11._8_8_ = actors;
		auVar11._0_8_ = this;
		if (actors != null) {
			actors._size = 0;
			actors._version = actors._version + 1;
			__this_00 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar11._0_8_,auVar11._8_8_);
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
			if (bVar2) {
				return;
			}
			if (__this_00 != null) {
				x = __this_00._Runner_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
					return;
				}
				if (__this_00._Runner_k__BackingField != null) {
					bVar2 = Fusion_NetworkRunner.get_IsRunning(__this_00._Runner_k__BackingField);
					if (!bVar2) {
						return;
					}
					if ((__this_00._Runner_k__BackingField != null) && (pSVar3 = Fusion_NetworkRunner.get_ActivePlayers(__this_00._Runner_k__BackingField), pSVar3 != null)) {
						lVar7 = *(long *)pSVar3;
						uVar9 = (ulong)*(ushort *)(lVar7 + 0x12e);
						if (uVar9 != 0) {
							piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
							do {
								if (*(System_Collections_Generic_IEnumerable_PlayerRef__c **)(piVar10 + -2) == System_Collections_Generic_IEnumerable<PlayerRef>_TypeInfo) {
									puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
									goto LAB_0274d584;
								}
								uVar9 = uVar9 - 1;
								piVar10 = piVar10 + 4;
							} while (uVar9 != 0);
						}
						method_00 = 0x0;
						puVar4 = (undefined8 *)func_0x025e35b8(pSVar3);
		LAB_0274d584:
						plVar5 = (long *)(*(code *)*puVar4)(pSVar3,puVar4[1]);
						do {
							lVar7 = *plVar5;
							uVar9 = (ulong)*(ushort *)(lVar7 + 0x12e);
							if (uVar9 != 0) {
								piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar10 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
										goto LAB_0274d60c;
									}
									uVar9 = uVar9 - 1;
									piVar10 = piVar10 + 4;
								} while (uVar9 != 0);
							}
							method_00 = 0x0;
							puVar4 = (undefined8 *)func_0x025e35b8(plVar5);
		LAB_0274d60c:
							uVar9 = (*(code *)*puVar4)(plVar5,puVar4[1]);
							if ((uVar9 & 1) == 0) {
								if (plVar5 == (long *)0x0) {
									return;
								}
								lVar7 = *plVar5;
								uVar9 = (ulong)*(ushort *)(lVar7 + 0x12e);
								if (uVar9 == 0) goto LAB_0274d754;
								piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
								goto LAB_0274d73c;
							}
							lVar7 = *plVar5;
							uVar9 = (ulong)*(ushort *)(lVar7 + 0x12e);
							if (uVar9 != 0) {
								piVar10 = (int *)(*(long *)(lVar7 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_PlayerRef__c **)(piVar10 + -2) == System_Collections_Generic_IEnumerator<PlayerRef>_TypeInfo) {
										puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
										goto LAB_0274d668;
									}
									uVar9 = uVar9 - 1;
									piVar10 = piVar10 + 4;
								} while (uVar9 != 0);
							}
							method_00 = 0x0;
							puVar4 = (undefined8 *)func_0x025e35b8(plVar5);
		LAB_0274d668:
							player.Raw = (*(code *)*puVar4)(plVar5,puVar4[1]);
							item = Wardraft_Network_FusionSession.ActorOf(__this_00,player,method_00);
							if ((0 < item) && (method_00 = Method_System_Collections_Generic_List<int>_Contains__, bVar2 = System_Collections_Generic_List<int>.Contains(actors,item,  Method_System_Collections_Generic_List<int>_Contains__), !bVar2))
							{
								pMVar6 = extraout_x1;
								if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
									pMVar6 = extraout_x1_00;
								}
								bVar2 = Wardraft_Network_FusionSession.IsExcludedActor(item,pMVar6);
								pMVar6 = Method_System_Collections_Generic_List<int>_Add__;
								if (!bVar2) {
									pSVar8 = actors._items;
									actors._version = actors._version + 1;
									uVar1 = actors._size;
									if (uVar1 < (uint)pSVar8.Length) {
										actors._size = uVar1 + 1;
										pSVar8[(int)uVar1] = item;
									}
									else {
										method_00 = *(MethodInfo **)(*(long *)(*(long *)(pMVar6 + 0x20) + 0xc0) + 0x70);
										System_Collections_Generic_List<int>.AddWithResize(actors,item,method_00);
									}
								}
							}
						} while( true );
					}
				}
			}
		}
		ThrowNullReferenceException();
		while( true ) {
			uVar9 = uVar9 - 1;
			piVar10 = piVar10 + 4;
			if (uVar9 == 0) break;
		LAB_0274d73c:
			if (*(System_IDisposable_c **)(piVar10 + -2) == System_IDisposable_TypeInfo) {
				puVar4 = (undefined8 *)(lVar7 + (long)*piVar10 * 0x10 + 0x138);
				goto LAB_0274d770;
			}
		}
		LAB_0274d754:
		puVar4 = (undefined8 *)func_0x025e35b8(plVar5,System_IDisposable_TypeInfo,0);
		LAB_0274d770:
		(*(code *)*puVar4)(plVar5,puVar4[1]);
		return;
	}

	public void Send(MatchMessage code, byte[] payload, int targetActor)
	{
		int iVar1;
		ulonglong uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		Fusion_PlayerRef_o target;
		Fusion_PlayerRef_o FVar5;
		Wardraft_Network_FusionMessages_c *pWVar6;
		Il2CppObject *arg0;
		Il2CppObject *arg1;
		System_String_o *message;
		Wardraft_Network_FusionSession_o *__this_00;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		MethodInfo *pMVar8;
		MethodInfo *in_x5;
		long lVar9;
		System_Boolean_array *pSVar10;
		Fusion_NetworkRunner_o *__this_01;
		undefined1 auVar11 [16];
		Fusion_RpcInfo_o FStack_120;
		Fusion_RpcInfo_o FStack_100;
		Fusion_RpcInfo_o FStack_e0;
		Fusion_RpcInfo_o FStack_c0;
		Fusion_RpcInfo_o FStack_a0;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;
		undefined8 uStack_68;
		byte abStack_54 [12];

		pMVar7 = (ulong)code;
		pMVar8 = pMVar7;
		__this_00 = Wardraft_Network_FusionMatchNetwork.get_Session(this,pMVar8);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		pMVar8 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(__this_00,null);
		if (!bVar4) {
			bVar4 = Wardraft_Network_FusionSession.get_InOnlineSession(__this_00,method_00);
			if (bVar4) {
				if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				target = Fusion_PlayerRef.get_None();
				if (targetActor != 0) {
					target = Wardraft_Network_FusionSession.PlayerOf(__this_00,targetActor,pMVar8);
					if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c(Fusion_PlayerRef_TypeInfo);
					}
					FVar5 = Fusion_PlayerRef.get_None();
					if (target.Raw == FVar5.Raw) {
						return;
					}
				}
				__this_01 = __this_00._Runner_k__BackingField;
				if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pMVar8 = (ulong)(uint)target.Raw;
				uStack_78 = 0;
				uStack_80 = 0;
				uStack_68 = 0;
				uStack_70 = 0;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar4) {
					if (__this_01 == null) {
		LAB_02747df0:
						ThrowNullReferenceException();
					}
					bVar4 = Fusion_NetworkRunner.get_IsRunning(__this_01);
					if ((bVar4) && (bVar4 = Fusion_NetworkRunner.get_IsSinglePlayer(__this_01), pMVar3 = Method_System_Array_Empty<byte>__, !bVar4)) {
						if (payload == null) {
							lVar9 = *(long *)(Method_System_Array_Empty<byte>__ + 0x38);
							if (lVar9 == 0) {
								func_0x025e3510(Method_System_Array_Empty<byte>__);
								lVar9 = *(long *)(pMVar3 + 0x38);
							}
							lVar9 = *(long *)(lVar9 + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							if (*(int *)(lVar9 + 0xe0) == 0) {
								func_0x02600b6c();
							}
							lVar9 = *(long *)(*(long *)(pMVar3 + 0x38) + 0x10);
							if ((*(byte *)(lVar9 + 0x135) & 1) == 0) {
								lVar9 = func_0x025e34b4();
							}
							payload = **(undefined8 **)(lVar9 + 0xb8);
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar1 = Wardraft_Network_FusionMessages. _MessagesSent_k__BackingField;
						if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						Wardraft_Network_FusionMessages._MessagesSent_k__BackingField = iVar1 + 1;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						if (payload == null) goto LAB_02747df0;
						uVar2 = payload.Length;
						iVar1 = pWVar6.static_fields._BytesSent_k__BackingField;
						if ((pWVar6._2).cctor_finished == 0) {
							func_0x02600b6c();
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
						}
						pWVar6.static_fields._BytesSent_k__BackingField = iVar1 + (int)uVar2;
						if ((Fusion_PlayerRef_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						FVar5 = Fusion_PlayerRef.get_None();
						if ((int)payload.Length < 0x191) {
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_120.Channel = FStack_a0.Channel;
								FStack_120._12_4_ = FStack_a0._12_4_;
								FStack_120.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_120.Source.Raw = FStack_a0.Source.Raw;
								FStack_120.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_120._25_7_ = FStack_a0._25_7_;
								FStack_120._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcReliable(__this_01,code,payload,&FStack_120,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_100.Channel = FStack_a0.Channel;
								FStack_100._12_4_ = FStack_a0._12_4_;
								FStack_100.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_100.Source.Raw = FStack_a0.Source.Raw;
								FStack_100.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_100._25_7_ = FStack_a0._25_7_;
								FStack_100._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcReliableTo(__this_01,target,code,payload,&FStack_100,in_x5);
							}
						}
						else {
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							iVar1 = Wardraft_Network_FusionMessages. _LargeSent_k__BackingField;
							if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							pWVar6 = Wardraft_Network_FusionMessages_TypeInfo;
							pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
							Wardraft_Network_FusionMessages._LargeSent_k__BackingField = iVar1 + 1;
							if (pSVar10 == null) goto LAB_02747df0;
							if ((uint)pSVar10.Length <= (uint)code) {
		LAB_02747df4:
								ThrowIndexOutOfRangeException();
							}
							if (pMVar7[(long)pSVar10.m_Items] == (MethodInfo)0x0) {
								if ((pWVar6._2).cctor_finished == 0) {
									func_0x02600b6c();
									pSVar10 = Wardraft_Network_FusionMessages.largeNamed;
									if (pSVar10 == null) goto LAB_02747df0;
								}
								if ((uint)pSVar10.Length <= (uint)code) goto LAB_02747df4;
								pMVar7[(long)pSVar10.m_Items] = (MethodInfo)0x1;
								abStack_54[0] = code;
								arg0 = func_0x02600b74(byte_TypeInfo,abStack_54);
								FStack_a0.Tick.Raw = (int)payload.Length;
								arg1 = func_0x02600b74(int_TypeInfo,&FStack_a0);
								message = System_String.Format("[Net] message code {0} ({1} B) went on the large-data channel (not ordered with small messages).",arg0,arg1);
								if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c(UnityEngine_Debug_TypeInfo);
								}
								UnityEngine_Debug.LogWarning(message);
							}
							uStack_78 = 0;
							uStack_80 = 0;
							uStack_68 = 0;
							uStack_70 = 0;
							if (target.Raw == FVar5.Raw) {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_e0.Channel = FStack_a0.Channel;
								FStack_e0._12_4_ = FStack_a0._12_4_;
								FStack_e0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_e0.Source.Raw = FStack_a0.Source.Raw;
								FStack_e0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_e0._25_7_ = FStack_a0._25_7_;
								FStack_e0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLarge(__this_01,code,payload,&FStack_e0,pMVar8);
							}
							else {
								FStack_a0.Channel = 0;
								FStack_a0._12_4_ = 0;
								FStack_a0.Tick.Raw = 0;
								FStack_a0.Source.Raw = 0;
								FStack_a0.IsInvokeLocal = false;
								FStack_a0._25_7_ = 0;
								FStack_a0._validationResult = 0;
								if ((Wardraft_Network_FusionMessages_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								FStack_c0.Channel = FStack_a0.Channel;
								FStack_c0._12_4_ = FStack_a0._12_4_;
								FStack_c0.Tick.Raw = FStack_a0.Tick.Raw;
								FStack_c0.Source.Raw = FStack_a0.Source.Raw;
								FStack_c0.IsInvokeLocal = FStack_a0.IsInvokeLocal;
								FStack_c0._25_7_ = FStack_a0._25_7_;
								FStack_c0._validationResult = FStack_a0._validationResult;
								Wardraft_Network_FusionMessages.RpcLargeTo(__this_01,target,code,payload,&FStack_c0,in_x5);
							}
						}
					}
				}
				return;
			}
		}
		return;
	}

	private void OnReceived(NetworkRunner runner, int sender, byte code, byte[] payload)
	{
		uint uVar1;
		bool bVar2;
		Wardraft_Network_FusionSession_o *pWVar3;
		MethodInfo *method_00;
		System_Action_int__MatchMessage__byte____o *pSVar4;
		Fusion_NetworkRunner_o *y;
		undefined1 auVar5 [16];

		auVar5._8_8_ = runner;
		auVar5._0_8_ = this;
		pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session(auVar5._0_8_,auVar5._8_8_);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pWVar3,null);
		if (!bVar2) {
			pWVar3 = Wardraft_Network_FusionMatchNetwork.get_Session(0x0,method_00);
			y = pWVar3._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(runner,y);
			if ((!bVar2) && (((code + 0x4c & 0xff) < 10 || ((uVar1 = code - 0xd5, uVar1 < 4 && (uVar1 != 1)))))) {
				pSVar4 = Wardraft_Match_MatchNet.Receiver;
				if (pSVar4 != null) {
					(**(code **)(pSVar4 + 0x18)) (*(undefined8 *)(pSVar4 + 0x40),sender,code,payload,*(undefined8 *)(pSVar4 + 0x28));
					return;
				}
				return;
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

