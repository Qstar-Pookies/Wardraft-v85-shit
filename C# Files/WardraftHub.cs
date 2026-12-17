// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
public class WardraftHub.Verdict // TypeDefIndex: 2
{
	// Fields
	public string u; // 0x10
	public int ban; // 0x18
	public string[] deny; // 0x20

	// Properties
	public string Id { get; }
	public bool Banned { get; }
	public string[] Denied { get; }

	// Methods

	public string get_Id()
	{
		return this.u;
	}

	public bool get_Banned()
	{
		return this.ban != 0;
	}

	public string[] get_Denied()
	{
		return this.deny;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.PresenceBody // TypeDefIndex: 3
{
	// Fields
	public string ticket; // 0x10
	public string evt; // 0x18
	public string session; // 0x20
	public string region; // 0x28
	public string nickname; // 0x30
	public string version; // 0x38
	public string build; // 0x40
	public string editorKey; // 0x48
	public string editorName; // 0x50
	public int players; // 0x58
	public int vv; // 0x5C
	public string[] peers; // 0x60

	// Methods

	public void .ctor()
	{
		WardraftHub_c *method_00;
		System_String_array *pSVar1;
		MethodInfo *extraout_x1;

		this.vv = 1;
		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		pSVar1 = WardraftHub.Peers(method_00);
		this.peers = pSVar1;
		func_0x026009b8();
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.PresenceReply // TypeDefIndex: 4
{
	// Fields
	public bool ok; // 0x10
	public bool kick; // 0x11
	public string kickReason; // 0x18
	public int interval; // 0x20
	public int vv; // 0x24
	public WardraftHub.Verdict[] verdicts; // 0x28

	// Properties
	public WardraftHub.Verdict[] Applied { get; }

	// Methods

	public WardraftHub.Verdict[] get_Applied()
	{
		char cVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		WardraftHub_Verdict_array *pWVar4;
		Il2CppClass *pIVar5;

		pIVar3 = WardraftHub_Verdict___TypeInfo;
		if (this.vv < 1) {
			pWVar4 = 0x0;
		}
		else {
			pWVar4 = this.verdicts;
			if (pWVar4 == null) {
				func_0x02617288();
				func_0x0569a350(pIVar3);
				if (((byte)(pIVar3._2).field_0x6d >> 5 & 1) == 0) {
					pWVar4 = func_0x02639854();
					(pWVar4.obj).klass = pIVar3;
					(pWVar4.obj).monitor = (void *)0x0;
					do {
						cVar1 = '\x01';
						bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
						if (bVar2) {
							cVar1 = ExclusiveMonitorsStatus();
							_DAT_05e1f438 = _DAT_05e1f438 + 1;
						}
					} while (cVar1 != '\0');
					pWVar4.bounds = (Il2CppArrayBounds *)0x0;
					func_0x05699bf0(&pWVar4.bounds,0,0x10);
				}
				else {
					pIVar5 = (pIVar3._1).element_class;
					if (((int)(pIVar5._1).byval_arg.bits < 0) && (((ulong)(pIVar5._1).gc_desc & 3) == 1)) {
						pWVar4 = func_0x0263fc3c(0x20,pIVar3);
					}
					else if ((pIVar3._1).gc_desc == (void *)0x0) {
						pWVar4 = func_0x0263962c(0x20);
						(pWVar4.obj).klass = pIVar3;
						do {
							cVar1 = '\x01';
							bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
							if (bVar2) {
								cVar1 = ExclusiveMonitorsStatus();
								_DAT_05e1f438 = _DAT_05e1f438 + 1;
							}
						} while (cVar1 != '\0');
					}
					else {
						pWVar4 = func_0x02634498(0x20,pIVar3);
						do {
							cVar1 = '\x01';
							bVar2 = (bool)ExclusiveMonitorPass(&DAT_05e1f438,0x10);
							if (bVar2) {
								cVar1 = ExclusiveMonitorsStatus();
								_DAT_05e1f438 = _DAT_05e1f438 + 1;
							}
						} while (cVar1 != '\0');
					}
				}
				pWVar4.Length = 0;
				if (DAT_05e1ea38 < '\0') {
					func_0x025a0c78(pWVar4,pIVar3);
				}
				return pWVar4;
			}
		}
		return pWVar4;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.TicketBody // TypeDefIndex: 5
{
	// Fields
	public string ticket; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.ChallengeReply // TypeDefIndex: 6
{
	// Fields
	public bool ok; // 0x10
	public string nonce; // 0x18
	public string mode; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.VerifyBody // TypeDefIndex: 7
{
	// Fields
	public string ticket; // 0x10
	public string token; // 0x18
	public string tokenError; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.VerifyReply // TypeDefIndex: 8
{
	// Fields
	public bool ok; // 0x10
	public bool verified; // 0x11
	public bool retry; // 0x12
	public string reason; // 0x18
	public string mode; // 0x20
	public string error; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class WardraftHub.FlagBody // TypeDefIndex: 9
{
	// Fields
	public string ticket; // 0x10
	public string type; // 0x18
	public string details; // 0x20
	public int severity; // 0x28

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHub.<>c__DisplayClass43_0 // TypeDefIndex: 10
{
	// Fields
	public WardraftHub <>4__this; // 0x10
	public string evt; // 0x18
	public string sentFor; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Send>b__0(string text)
	{
		int iVar1;
		ushort uVar2;
		ushort uVar3;
		ushort uVar4;
		bool bVar5;
		System_String_o **ppSVar6;
		WardraftHub_PresenceReply_o *__this_00;
		WardraftHub_Verdict_array *pWVar7;
		WardraftHub_o *__this_01;
		long lVar8;
		Fusion_Simulation_o *pFVar9;
		VirtualInvokeData *pVVar10;
		Il2CppObject *pIVar11;
		Il2CppObject *arg1;
		System_String_o *pSVar12;
		System_String_o *str3;
		System_Collections_Generic_Dictionary_NetworkId__NetworkObjectMeta__o *pSVar13;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *pSVar14;
		undefined8 *puVar15;
		System_Action_NetworkRunner__o *pSVar16;
		long *plVar17;
		long lVar18;
		long lVar19;
		undefined8 uVar20;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		System_String_o *pSVar21;
		MethodInfo *method_00;
		Il2CppClass *pIVar22;
		MethodInfo *pMVar23;
		System_Action_WardraftHub_Verdict____o *pSVar24;
		Fusion_INetworkRunnerUpdater_c *pFVar25;
		Fusion_INetworkObjectProvider_c *pFVar26;
		Fusion_INetworkSceneManager_c *pFVar27;
		ulong uVar28;
		int *piVar29;
		Fusion_NetworkRunner_o *__this_02;
		Fusion_Simulation_o **ppFVar30;
		Fusion_INetworkRunnerUpdater_o *pFVar31;
		Fusion_LogStream_o *pFVar32;
		Fusion_INetworkObjectProvider_o *pFVar33;
		Fusion_INetworkSceneManager_o *pFVar34;
		System_Action_string__o *pSVar35;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined1 auStack_58 [4];
		undefined4 uStack_54;

		__this_00 =  UnityEngine_JsonUtility.FromJson<object>(text, Method_UnityEngine_JsonUtility_FromJson<WardraftHub_PresenceReply>__);
		if (__this_00 == null) {
			return;
		}
		if (__this_00.interval - 10U < 0x123) {
			if (this.__4__this == null) goto LAB_026ae358;
			this.__4__this.interval = (float)__this_00.interval;
		}
		bVar5 = System_String.op_Inequality(this.evt,"leave");
		if (bVar5) {
			if (this.__4__this == null) goto LAB_026ae358;
			bVar5 = System_String.op_Equality(this.sentFor,this.__4__this.session);
			if (bVar5) {
				iVar1 = __this_00.vv;
				pMVar23 = extraout_x1;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar23 = extraout_x1_00;
				}
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar23 = extraout_x1_02;
				}
				WardraftHub._ReplyVv_k__BackingField = iVar1;
				pWVar7 = WardraftHub_PresenceReply.get_Applied(__this_00,pMVar23);
				if (pWVar7 != null) {
					if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar24 = WardraftHub.VerdictsReceived;
					if (pSVar24 != null) {
						(*(code *)pSVar24.invoke_impl)(pSVar24.method_code,pWVar7,pSVar24.method);
					}
				}
			}
		}
		if (__this_00.kick == false) {
			return;
		}
		bVar5 = System_String.op_Inequality(this.evt,"leave");
		if (!bVar5) {
			return;
		}
		__this_01 = this.__4__this;
		if (__this_01 == null) {
		LAB_026ae358:
			ThrowNullReferenceException();
		}
		pSVar21 = __this_00.kickReason;
		bVar5 = System_String.IsNullOrEmpty(pSVar21);
		pSVar12 = "Removed by a moderator";
		if (!bVar5) {
			pSVar12 = pSVar21;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo);
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar6 = &WardraftHub._LastKickReason_k__BackingField;
		*ppSVar6 = pSVar12;
		func_0x026009b8(ppSVar6,pSVar12);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar23 = 0x0;
		pSVar21 = System_String.Concat("[WardraftHub] Kicked: ", WardraftHub._LastKickReason_k__BackingField);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar21);
		__this_02 = __this_01.runner;
		WardraftHub.StopBeat(__this_01,false,pMVar23);
		pSVar35 = WardraftHub.Kicked;
		if (pSVar35 != null) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar35 = WardraftHub.Kicked;
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar35 != null) {
				(*(code *)pSVar35.invoke_impl) (pSVar35.method_code, WardraftHub._LastKickReason_k__BackingField, pSVar35.method);
				return;
			}
			ThrowNullReferenceException();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar5 = UnityEngine_Object.op_Inequality(__this_02,null);
		if (!bVar5) {
			return;
		}
		bVar5 = Fusion_NetworkRunner.get_IsRunning(__this_02);
		if (!bVar5) {
			return;
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		lVar8 = func_0x02600c80(Fusion_NetworkRunner_<>c__DisplayClass380_0_TypeInfo);
		FUN_02da5968(lVar8,0);
		if (lVar8 == 0) goto LAB_02d8b8d8;
		*(undefined8 *)(lVar8 + 0x18) = __this_02;
		*(undefined1 *)(lVar8 + 0x10) = 1;
		func_0x026009b8((undefined8 *)(lVar8 + 0x18),__this_02);
		*(undefined4 *)(lVar8 + 0x20) = 0;
		if (__this_02._simulationPhase == 0) {
			*(undefined4 *)&(__this_02._deferredShutdownParams).DestroyGO = 0;
			(__this_02._deferredShutdownParams).ShutdownRequested = false;
			*(undefined3 *)&(__this_02._deferredShutdownParams).field_0x1 = 0;
			(__this_02._deferredShutdownParams).ShutdownReason = 0;
			FUN_02d8be70(__this_02);
			if (__this_02._simulationShutdown == 0) {
				__this_02._simulationShutdown = 1;
				lVar18 = FUN_02d95d58(__this_02);
				if (lVar18 != 0) {
					FUN_02d6d748(lVar18,*(undefined4 *)(lVar8 + 0x20),0);
					ppFVar30 = &__this_02._simulation;
					if (*ppFVar30 != null) {
						FUN_02dbaa24(*ppFVar30,0);
					}
					pFVar31 = __this_02._updater;
					if (pFVar31 != null) {
						pFVar25 = pFVar31.klass;
						uVar2._0_1_ = (pFVar25._2).rank;
						uVar2._1_1_ = (pFVar25._2).minimumAlignment;
						uVar28 = (ulong)uVar2;
						if (uVar28 != 0) {
							piVar29 = &((pFVar25._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Fusion_INetworkRunnerUpdater_TypeInfo) {
									pVVar10 = pFVar25.vtable + (*piVar29 + 1);
									goto LAB_02d8b200;
								}
								uVar28 = uVar28 - 1;
								piVar29 = piVar29 + 4;
							} while (uVar28 != 0);
						}
						pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pFVar31,Fusion_INetworkRunnerUpdater_TypeInfo,1);
		LAB_02d8b200:
						(*pVVar10.methodPtr)(pFVar31,__this_02,pVVar10.method);
					}
					if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FUN_02d92f98(__this_02);
					pFVar32 = Fusion_InternalLogStreams.LogInfo;
					if (pFVar32 != null) {
						pSVar21 = "[NotSetGameMode]";
						if (*(int *)&__this_02[1]._remoteDestroyQueue != 0) {
							SStack_b8._list =  CONCAT44(SStack_b8._list._4_4_,*(int *)&__this_02[1]._remoteDestroyQueue);
							pIVar11 = func_0x02600b74(Fusion_GameMode_TypeInfo,&SStack_b8);
							pSVar21 = System_String.Format("[{0}]",pIVar11);
						}
						if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						SStack_b8._list =  System_DateTime.get_UtcNow();
						pIVar11 = func_0x02600b74(System_DateTime_TypeInfo,&SStack_b8);
						uStack_54 = *(undefined4 *)(lVar8 + 0x20);
						arg1 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&uStack_54);
						pSVar12 = System_String.Format("at {0:O}: OnShutdown ShutdownReason={1}, ",pIVar11,arg1);
						auStack_58[0] = Fusion_NetworkRunner.get_HasGivenUpReconnecting(__this_02,method_00);
						pIVar11 = func_0x02600b74(bool_TypeInfo,auStack_58);
						str3 = System_String.Format("CloudGivenUp={0}, {1}",pIVar11, __this_02[1]._remoteCreateQueue);
						pSVar21 = System_String.Concat(pSVar21," [Shutdown] Runner shut down ",pSVar12,str3);
						(**(code **)(*(long *)pFVar32 + 0x188)) (pFVar32,__this_02,pSVar21,*(undefined8 *)(*(long *)pFVar32 + 400));
					}
					FUN_02da5bc4(lVar8,0);
					if ((*ppFVar30 != null) && (pSVar13 = (*ppFVar30)._metaLookup, pSVar13 != null))
					{
						source =  FUN_042b1e0c(pSVar13, Method_System_Collections_Generic_Dictionary<NetworkId,_NetworkObjectMeta>_get_Values__);
						pSVar14 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<NetworkObjectMeta>__);
						if (pSVar14 == null) goto LAB_02d8b8d8;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar14,  Method_System_Collections_Generic_List<NetworkObjectMeta>_GetEnumerator__);
						SStack_80._index = SStack_b8._index;
						SStack_80._version = SStack_b8._version;
						SStack_80._list = SStack_b8._list;
						SStack_80._current = SStack_b8._current;
						while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_MoveNext__), bVar5) {
							pIVar22 = SStack_80._current[0xf].klass;
							if ((pIVar22 != null) && ((*(byte *)&(pIVar22._1).parent >> 1 & 1) == 0))
							{
								FUN_02d8e3ec(__this_02,pIVar22,8);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_Dispose__);
					}
					pSVar14 =  func_0x02600c80(System_Collections_Generic_List<SimulationBehaviour>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar14, Method_System_Collections_Generic_List<SimulationBehaviour>__ctor__);
					if (__this_02._behaviourUpdater != null) {
						FUN_02d585d4(__this_02._behaviourUpdater,pSVar14,0);
					}
					if (pSVar14 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar14,  Method_System_Collections_Generic_List<SimulationBehaviour>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						while (bVar5 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_MoveNext__), bVar5) {
							plVar17 = (long *)func_0x02600b70(SStack_a0._current,Fusion_IDespawned_TypeInfo);
							if (plVar17 != (long *)0x0) {
								lVar18 = *plVar17;
								uVar28 = (ulong)*(ushort *)(lVar18 + 0x12e);
								if (uVar28 != 0) {
									piVar29 = (int *)(*(long *)(lVar18 + 0xb0) + 8);
									do {
										if (*(Fusion_IDespawned_c **)(piVar29 + -2) == Fusion_IDespawned_TypeInfo) {
											puVar15 = (undefined8 *)(lVar18 + (long)*piVar29 * 0x10 + 0x138);
											goto LAB_02d8b540;
										}
										uVar28 = uVar28 - 1;
										piVar29 = piVar29 + 4;
									} while (uVar28 != 0);
								}
								puVar15 = (undefined8 *)func_0x025e35b8(plVar17,Fusion_IDespawned_TypeInfo,0);
		LAB_02d8b540:
								(*(code *)*puVar15)(plVar17,__this_02,0,puVar15[1]);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_Dispose__);
						pFVar33 = __this_02._objectProvider;
						if (pFVar33 != null) {
							pFVar26 = pFVar33.klass;
							uVar3._0_1_ = (pFVar26._2).rank;
							uVar3._1_1_ = (pFVar26._2).minimumAlignment;
							uVar28 = (ulong)uVar3;
							if (uVar28 != 0) {
								piVar29 = &((pFVar26._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Fusion_INetworkObjectProvider_TypeInfo) {
										pVVar10 = pFVar26.vtable + (*piVar29 + 5);
										goto LAB_02d8b640;
									}
									uVar28 = uVar28 - 1;
									piVar29 = piVar29 + 4;
								} while (uVar28 != 0);
							}
							pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pFVar33,Fusion_INetworkObjectProvider_TypeInfo,5);
		LAB_02d8b640:
							(*pVVar10.methodPtr)(pFVar33,__this_02,pVVar10.method);
						}
						if (*ppFVar30 != null) {
							FUN_02dbabe0(*ppFVar30,0);
						}
						__this_02._simulation = 0x0;
						func_0x026009b8(ppFVar30,0);
						if (__this_02[1]._remoteCreateNestedQueue != null) {
							FUN_04376980(__this_02[1]._remoteCreateNestedQueue, Method_System_Collections_Generic_Dictionary<PlayerRef,_DisconnectInfo>_Clear__);
							pFVar34 = __this_02._sceneManager;
							if (pFVar34 != null) {
								pFVar27 = pFVar34.klass;
								uVar4._0_1_ = (pFVar27._2).rank;
								uVar4._1_1_ = (pFVar27._2).minimumAlignment;
								uVar28 = (ulong)uVar4;
								if (uVar28 != 0) {
									piVar29 = &((pFVar27._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar29 + -2)).interfaceType == Fusion_INetworkSceneManager_TypeInfo) {
											pVVar10 = pFVar27.vtable + (*piVar29 + 1);
											goto LAB_02d8b6ec;
										}
										uVar28 = uVar28 - 1;
										piVar29 = piVar29 + 4;
									} while (uVar28 != 0);
								}
								pVVar10 = (VirtualInvokeData *) func_0x025e35b8(pFVar34,Fusion_INetworkSceneManager_TypeInfo,1);
		LAB_02d8b6ec:
								(*pVVar10.methodPtr)(pFVar34,pVVar10.method);
							}
							__this_02._sceneManager = 0x0;
							func_0x026009b8(&__this_02._sceneManager,0);
							*(undefined4 *)&__this_02[1]._remoteDestroyQueue = 0;
							pSVar16 = func_0x02600c80(Fusion_SessionInfo_TypeInfo);
							FUN_02d3e2d8(pSVar16,0,0);
							__this_02[1]._onGameStartAction = pSVar16;
							func_0x026009b8(&__this_02[1]._onGameStartAction,pSVar16);
							plVar17 = (long *)func_0x02600adc(System_Threading_Tasks_Task___TypeInfo,1);
							lVar18 = FUN_02d95eb8(__this_02);
							if (plVar17 != (long *)0x0) {
								if ((lVar18 != 0) && (lVar19 = func_0x02600b70(lVar18,*(undefined8 *)(*plVar17 + 0x40)), lVar19 == 0)) {
									uVar20 = func_0x02600cac();
									FUN_02600b5c(uVar20,0);
								}
								if ((int)plVar17[3] != 0) {
									plVar17[4] = lVar18;
									func_0x026009b8(plVar17 + 4,lVar18);
									FUN_02da5970(lVar8,plVar17,0);
									return;
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
		LAB_02d8b8d8:
				ThrowNullReferenceException();
			}
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			FUN_02d92f98(__this_02);
		}
		else {
			bVar5 = *(bool *)(lVar8 + 0x10);
			pFVar9 = __this_02._simulation;
			*(undefined2 *)&(__this_02._deferredShutdownParams).field_0x1 = 0;
			(__this_02._deferredShutdownParams).field_0x3 = 0;
			(__this_02._deferredShutdownParams).ShutdownReason = 0;
			*(undefined2 *)&(__this_02._deferredShutdownParams).field_0x9 = 0;
			(__this_02._deferredShutdownParams).ShutdownRequested = true;
			(__this_02._deferredShutdownParams).DestroyGO = bVar5;
			(__this_02._deferredShutdownParams).field_0xb = 0;
			if (pFVar9 != null) {
				FUN_02dc268c(pFVar9,0);
			}
		}
		if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHub.<>c__DisplayClass50_0 // TypeDefIndex: 11
{
	// Fields
	public WardraftHub.ChallengeReply challenge; // 0x10
	public string tokenError; // 0x18
	public string token; // 0x20
	public bool finished; // 0x28
	public WardraftHub.VerifyReply verify; // 0x30

	// Methods

	public void .ctor()
	{
		return;
	}

	internal void <Integrity>b__0(string text)
	{
		WardraftHub_ChallengeReply_o *pWVar1;

		pWVar1 =  UnityEngine_JsonUtility.FromJson<object>(text, Method_UnityEngine_JsonUtility_FromJson<WardraftHub_ChallengeReply>__);
		this.challenge = pWVar1;
		func_0x026009b8(&this.challenge);
		return;
	}

	internal void <Integrity>b__1(Message<string> msg)
	{
		System_String_o *pSVar1;
		bool bVar2;
		long lVar3;
		System_String_o *pSVar4;

		if (msg != null) {
			bVar2 = Oculus_Platform_Message.get_IsError(msg);
			if (bVar2) {
				lVar3 = (*(msg.klass.vtable)._4_GetError.methodPtr) (msg,(msg.klass.vtable)._4_GetError.method);
				if (lVar3 == 0) {
					pSVar4 = 0x0;
				}
				else {
					pSVar4 = *(System_String_o **)(lVar3 + 0x18);
				}
				pSVar1 = "error";
				if (pSVar4 != null) {
					pSVar1 = pSVar4;
				}
				if (this == null) goto LAB_026ae578;
				this.tokenError = pSVar1;
			}
			else {
				this.token = msg.data;
			}
			func_0x026009b8();
			this.finished = true;
			return;
		}
		LAB_026ae578:
		ThrowNullReferenceException();
	}

	internal void <Integrity>b__2(string text)
	{
		WardraftHub_VerifyReply_o *pWVar1;

		pWVar1 =  UnityEngine_JsonUtility.FromJson<object>(text, Method_UnityEngine_JsonUtility_FromJson<WardraftHub_VerifyReply>__);
		this.verify = pWVar1;
		func_0x026009b8(&this.verify);
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHub.<Heartbeat>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 12
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WardraftHub <>4__this; // 0x20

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
		UnityEngine_WaitForSecondsRealtime_o *__this_00;
		System_String_o *a;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		MethodInfo *pMVar2;
		System_String_o **ppSVar3;
		WardraftHub_o *__this_01;
		Fusion_NetworkRunner_o *pFVar4;
		float time;

		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_026ae848;
			pFVar4 = __this_01.runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
			}
			pMVar2 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pFVar4,null);
			if (bVar1) goto LAB_026ae824;
			if (__this_01.runner == null) goto LAB_026ae848;
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_01.runner);
			if (!bVar1) goto LAB_026ae824;
			pFVar4 = __this_01.runner;
			pMVar2 = extraout_x1_00;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pMVar2 = extraout_x1_01;
			}
			a = WardraftHub.SessionName(pFVar4,pMVar2);
			ppSVar3 = &__this_01.session;
			in_x2 = 0x0;
			bVar1 = System_String.op_Inequality(a,*ppSVar3);
			if (bVar1) {
				*ppSVar3 = a;
				func_0x026009b8(ppSVar3,a);
			}
			ppSVar3 = &"beat";
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this.__1__state = -1;
			if (__this_01 == null) goto LAB_026ae848;
			ppSVar3 = &"join";
		}
		WardraftHub.Send(__this_01,*ppSVar3,in_x2);
		pFVar4 = __this_01.runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pMVar2 = 0x0;
		bVar1 = UnityEngine_Object.op_Inequality(pFVar4,null);
		if (bVar1) {
			if (__this_01.runner == null) {
		LAB_026ae848:
				ThrowNullReferenceException();
			}
			bVar1 = Fusion_NetworkRunner.get_IsRunning(__this_01.runner);
			if (bVar1) {
				time = __this_01.interval;
				__this_00 =  func_0x02600c80(UnityEngine_WaitForSecondsRealtime_TypeInfo);
				UnityEngine_WaitForSecondsRealtime.ctor(__this_00,time);
				this.__2__current = __this_00;
				func_0x026009b8(&this.__2__current,__this_00);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_026ae824:
		WardraftHub.StopBeat(__this_01,true,pMVar2);
		return false;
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
		uVar1 = func_0x02600a20(& Method_WardraftHub_<Heartbeat>d__29_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHub.<Integrity>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 13
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Action<bool> done; // 0x20
	public WardraftHub <>4__this; // 0x28
	private WardraftHub.<>c__DisplayClass50_0 <>8__1; // 0x30
	private float <until>5__2; // 0x38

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
		System_Nullable_bool__o SVar1;
		bool bVar2;
		WardraftHub_ChallengeReply_o **ppWVar3;
		WardraftHub_o *__this_00;
		WardraftHub___c__DisplayClass50_0_o *pWVar4;
		System_String_o *pSVar5;
		longlong lVar6;
		Il2CppObject *pIVar7;
		WardraftHub_c *pWVar8;
		Il2CppClass *pIVar9;
		System_Action_string__o *pSVar10;
		WardraftHub_o *__this_01;
		System_Collections_IEnumerator_o *pSVar11;
		System_String_o **ppSVar12;
		Oculus_Platform_Request_T__o *__this_02;
		Oculus_Platform_Message_Callback_T__o *__this_03;
		undefined1 uVar13;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		longlong lVar14;
		MethodInfo *in_x4;
		int iVar15;
		WardraftHub_VerifyReply_o *pWVar16;
		System_Action_bool__o *pSVar17;
		WardraftHub_ChallengeReply_o *pWVar18;
		code *pcVar19;
		WardraftHub___c__DisplayClass50_0_o **ppWVar20;
		WardraftHub_o *pWVar21;
		float fVar22;
		System_Nullable_bool__o aSStack_38 [2];
		System_Nullable_bool__o aSStack_34 [2];

		if (3 < (uint)this.__1__state) {
			return false;
		}
		pWVar21 = this.__4__this;
		switch(this.__1__state) {
		case 0:
			this.__1__state = -1;
			pWVar4 =  func_0x02600c80(WardraftHub_<>c__DisplayClass50_0_TypeInfo,method);
			System_Object.ctor(pWVar4);
			ppWVar20 = &this.__8__1;
			*ppWVar20 = pWVar4;
			func_0x026009b8(ppWVar20,pWVar4);
			pWVar8 = WardraftHub_TypeInfo;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				pWVar8 = func_0x02600b6c();
			}
			pIVar9 = WardraftHub.Ticket(pWVar8);
			if (pIVar9 != null) {
				if (*ppWVar20 != null) {
					ppWVar3 = &(*ppWVar20).challenge;
					*ppWVar3 = 0x0;
					func_0x026009b8(ppWVar3,0);
					pIVar7 = func_0x02600c80(WardraftHub_TicketBody_TypeInfo);
					System_Object.ctor(pIVar7);
					if (pIVar7 != null) {
						pIVar7[1].klass = pIVar9;
						func_0x026009b8(pIVar7 + 1,pIVar9);
						pSVar5 = UnityEngine_JsonUtility.ToJson(pIVar7);
						pWVar4 = *ppWVar20;
						pSVar10 = func_0x02600c80(System_Action<string>_TypeInfo);
						System_Action<object>.ctor(pSVar10,pWVar4, (longlong)Method_WardraftHub_<>c__DisplayClass50_0_<Integrity>b__0__, 0x0);
						if (pWVar21 != null) {
							pSVar11 = WardraftHub.Post(__this_00,"/api/game/integrity/challenge",pSVar5,pSVar10,in_x4);
							this.__2__current = pSVar11;
							func_0x026009b8(&this.__2__current,pSVar11);
							this.__1__state = 1;
							return true;
						}
					}
				}
				goto code_r0x026aefd0;
			}
			method_00 = extraout_x1_00;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				method_00 = extraout_x1_01;
			}
			WardraftHub.Log("integrity check skipped: no PlayFab session ticket (set WardraftHub.TicketProvider)",method_00);
			pSVar17 = this.done;
			if (pSVar17 == null) {
				return false;
			}
			pcVar19 = (code *)pSVar17.invoke_impl;
			lVar6 = pSVar17.method_code;
			lVar14 = pSVar17.method;
			uVar13 = 0;
			goto code_r0x026aed40;
		case 1:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x026aefd0;
			pWVar18 = this.__8__1.challenge;
			if ((pWVar18 != null) && (pWVar18.ok != false)) {
				bVar2 = System_String.op_Equality(pWVar18.mode,"off");
				if (!bVar2) {
					if (this.__8__1 == null) goto code_r0x026aefd0;
					ppSVar12 = &this.__8__1.token;
					*ppSVar12 = 0x0;
					func_0x026009b8(ppSVar12,0);
					if (this.__8__1 == null) goto code_r0x026aefd0;
					ppSVar12 = &this.__8__1.tokenError;
					*ppSVar12 = 0x0;
					func_0x026009b8(ppSVar12,0);
					pWVar4 = this.__8__1;
					if (pWVar4 == null) goto code_r0x026aefd0;
					pWVar4.finished = false;
					__this_02 = FUN_04c09e98(pWVar4.challenge.nonce,0);
					pWVar4 = this.__8__1;
					__this_03 =  func_0x02600c80(Oculus_Platform_Message_Callback<string>_TypeInfo);
					Oculus_Platform_Message_Callback<object>.ctor(__this_03,pWVar4, (longlong)Method_WardraftHub_<>c__DisplayClass50_0_<Integrity>b__1__, 0x0);
					Oculus_Platform_Request<object>.OnComplete(__this_02,__this_03, Method_Oculus_Platform_Request<string>_OnComplete__);
					fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
					this._until_5__2 = fVar22 + 10.0;
					goto code_r0x026aeae4;
				}
				aSStack_34[0].hasValue = false;
				aSStack_34[0].value = false;
				System_Nullable<bool>.ctor(aSStack_34,true,Method_System_Nullable<bool>__ctor__);
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar1 = aSStack_34[0];
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WardraftHub._IntegrityPassed_k__BackingField = SVar1;
			}
			break;
		case 2:
			this.__1__state = -1;
		code_r0x026aeae4:
			pWVar4 = this.__8__1;
			if (pWVar4 != null) {
				if (pWVar4.finished == false) {
					fVar22 = UnityEngine_Time.get_realtimeSinceStartup();
					if (fVar22 < this._until_5__2) {
						this.__2__current = 0x0;
						func_0x026009b8(&this.__2__current,0);
						iVar15 = 2;
						goto code_r0x026aee74;
					}
					pWVar4 = this.__8__1;
					if (pWVar4 == null) goto code_r0x026aefd0;
				}
				if (pWVar4.finished == false) {
					pWVar4.tokenError = "timeout";
					func_0x026009b8();
					pWVar4 = this.__8__1;
					if (pWVar4 == null) goto code_r0x026aefd0;
				}
				pWVar4.verify = 0x0;
				func_0x026009b8(&pWVar4.verify,0);
				pIVar7 = func_0x02600c80(WardraftHub_VerifyBody_TypeInfo);
				System_Object.ctor(pIVar7);
				pWVar8 = WardraftHub_TypeInfo;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					pWVar8 = func_0x02600b6c();
				}
				pIVar9 = WardraftHub.Ticket(pWVar8);
				if (pIVar7 != null) {
					pIVar7[1].klass = pIVar9;
					func_0x026009b8();
					if (this.__8__1 != null) {
						pIVar7[1].monitor = this.__8__1.token;
						func_0x026009b8();
						if (this.__8__1 != null) {
							pIVar7[2].klass = this.__8__1.tokenError;
							func_0x026009b8();
							pSVar5 = UnityEngine_JsonUtility.ToJson(pIVar7);
							pWVar4 = this.__8__1;
							pSVar10 = func_0x02600c80(System_Action<string>_TypeInfo);
							System_Action<object>.ctor(pSVar10,pWVar4, (longlong)Method_WardraftHub_<>c__DisplayClass50_0_<Integrity>b__2__, 0x0);
							if (pWVar21 != null) {
								pSVar11 = WardraftHub.Post(__this_01,"/api/game/integrity/verify",pSVar5,pSVar10,in_x4);
								this.__2__current = pSVar11;
								func_0x026009b8(&this.__2__current,pSVar11);
								iVar15 = 3;
		code_r0x026aee74:
								this.__1__state = iVar15;
								return true;
							}
						}
					}
				}
			}
		code_r0x026aefd0:
			ThrowNullReferenceException();
		case 3:
			this.__1__state = -1;
			if (this.__8__1 == null) goto code_r0x026aefd0;
			pWVar16 = this.__8__1.verify;
			if ((pWVar16 != null) && (pWVar16.ok != false)) {
				aSStack_38[0].hasValue = false;
				aSStack_38[0].value = false;
				System_Nullable<bool>.ctor(aSStack_38,pWVar16.verified, Method_System_Nullable<bool>__ctor__);
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				SVar1 = aSStack_38[0];
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				WardraftHub._IntegrityPassed_k__BackingField = SVar1;
				if ((this.__8__1 != null) && (pWVar16 = this.__8__1.verify, pWVar16 != null)) {
					if (pWVar16.verified == false) {
						pSVar5 = System_String.Concat("[WardraftHub] Integrity: ",pWVar16.reason);
						if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.LogWarning(pSVar5);
					}
					pSVar17 = this.done;
					if (pSVar17 == null) {
						return false;
					}
					if ((this.__8__1 != null) && (pWVar16 = this.__8__1.verify, pWVar16 != null)) {
						uVar13 = pWVar16.verified;
						pcVar19 = (code *)pSVar17.invoke_impl;
						lVar6 = pSVar17.method_code;
						lVar14 = pSVar17.method;
						goto code_r0x026aed40;
					}
				}
				goto code_r0x026aefd0;
			}
		}
		pSVar17 = this.done;
		if (pSVar17 == null) {
			return false;
		}
		pcVar19 = (code *)pSVar17.invoke_impl;
		lVar6 = pSVar17.method_code;
		lVar14 = pSVar17.method;
		uVar13 = 1;
		code_r0x026aed40:
		(*pcVar19)(lVar6,uVar13,lVar14);
		return false;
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
		uVar1 = func_0x02600a20(& Method_WardraftHub_<Integrity>d__50_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class WardraftHub.<Post>d__57 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string path; // 0x20
	public string json; // 0x28
	public Action<string> onOk; // 0x30
	private UnityWebRequest <req>5__2; // 0x38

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
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		UnityEngine_Networking_UnityWebRequest_c *pUVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_Networking_UnityWebRequest_o *pUVar6;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		pUVar6 = this._req_5__2;
		this.__1__state = -1;
		if (pUVar6 == null) {
			return;
		}
		pUVar3 = pUVar6.klass;
		uVar1._0_1_ = (pUVar3._2).rank;
		uVar1._1_1_ = (pUVar3._2).minimumAlignment;
		uVar4 = (ulong)uVar1;
		if (uVar4 != 0) {
			piVar5 = &((pUVar3._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar2 = &(pUVar3.vtable)._0_Equals + *piVar5;
					goto LAB_026af7fc;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		pVVar2 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,System_IDisposable_TypeInfo,0);
		LAB_026af7fc:
		(*pVVar2.methodPtr)(pUVar6,pVVar2.method);
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		System_String_o *pSVar2;
		UnityEngine_Networking_UnityWebRequest_o *pUVar3;
		System_Text_Encoding_o *pSVar4;
		System_Byte_array *data;
		UnityEngine_Networking_UploadHandler_o *value;
		UnityEngine_Networking_DownloadHandler_o *pUVar5;
		Il2CppObject *pIVar6;
		System_String_o *str2;
		System_String_array *values;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar7;
		MethodInfo *method_00;
		System_Action_string__o *pSVar8;
		longlong lStack_30;
		WardraftHub__Post_d__57_o *pWStack_28;

		pWStack_28 = this;
		lStack_30 = 0;
		if (this.__1__state == 1) {
			this.__1__state = -3;
			if (this._req_5__2 == null) {
				ThrowNullReferenceException(0,method);
			}
			iVar1 = UnityEngine_Networking_UnityWebRequest.get_result(this._req_5__2);
			if (iVar1 == 1) {
				pSVar2 = pWStack_28.path;
				pUVar5 = UnityEngine_Networking_UnityWebRequest.get_downloadHandler(pWStack_28._req_5__2);
				str2 = UnityEngine_Networking_DownloadHandler.get_text(pUVar5);
				pSVar2 = System_String.Concat(pSVar2," → ",str2);
				pMVar7 = extraout_x1_00;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_01;
				}
				WardraftHub.Log(pSVar2,pMVar7);
				pSVar8 = pWStack_28.onOk;
				pMVar7 = extraout_x1_02;
				if (pSVar8 != null) {
					pUVar5 = UnityEngine_Networking_UnityWebRequest.get_downloadHandler(pWStack_28._req_5__2);
					pSVar2 = UnityEngine_Networking_DownloadHandler.get_text(pUVar5);
					(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar2,pSVar8.method);
					pMVar7 = extraout_x1_03;
				}
				WardraftHub_<Post>d__57.<>m__Finally1(pWStack_28,pMVar7);
				pWStack_28._req_5__2 = 0x0;
				func_0x026009b8(&pWStack_28._req_5__2,0);
			}
			else {
				values = func_0x02600adc(string___TypeInfo,7);
				values[0] = pWStack_28.path;
				func_0x026009b8();
				values[1] = " failed: ";
				func_0x026009b8();
				lStack_30 = UnityEngine_Networking_UnityWebRequest.get_responseCode(pWStack_28._req_5__2);
				pSVar2 = System_Int64.ToString((longlong)&lStack_30);
				values[2] = pSVar2;
				func_0x026009b8();
				values[3] = " ";
				func_0x026009b8();
				pSVar2 = UnityEngine_Networking_UnityWebRequest.get_error(pWStack_28._req_5__2);
				values[4] = pSVar2;
				func_0x026009b8();
				values[5] = " ";
				func_0x026009b8();
				pUVar5 = UnityEngine_Networking_UnityWebRequest.get_downloadHandler(pWStack_28._req_5__2);
				pSVar2 = "";
				if (pUVar5 != null) {
					pUVar5 = UnityEngine_Networking_UnityWebRequest.get_downloadHandler(pWStack_28._req_5__2);
					pSVar2 = UnityEngine_Networking_DownloadHandler.get_text(pUVar5);
				}
				values[6] = pSVar2;
				func_0x026009b8();
				pSVar2 = System_String.Concat(values);
				pMVar7 = extraout_x1_04;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pMVar7 = extraout_x1_05;
				}
				WardraftHub.Log(pSVar2,pMVar7);
				WardraftHub_<Post>d__57.<>m__Finally1(pWStack_28,method_00);
			}
		}
		else if (this.__1__state == 0) {
			this.__1__state = -1;
			pSVar2 = System_String.Concat("https://wardraft.triplecgames.com",this.path);
			pUVar3 =  func_0x02600c80(UnityEngine_Networking_UnityWebRequest_TypeInfo);
			UnityEngine_Networking_UnityWebRequest.ctor(pUVar3,pSVar2,"POST");
			pWStack_28._req_5__2 = pUVar3;
			func_0x026009b8(&pWStack_28._req_5__2,pUVar3);
			pUVar3 = pWStack_28._req_5__2;
			pWStack_28.__1__state = -3;
			pSVar4 = System_Text_Encoding.get_UTF8();
			data =  (**(code **)(*(long *)pSVar4 + 600)) (pSVar4,pWStack_28.json,*(undefined8 *)(*(long *)pSVar4 + 0x260));
			value =  func_0x02600c80(UnityEngine_Networking_UploadHandlerRaw_TypeInfo);
			UnityEngine_Networking_UploadHandlerRaw.ctor(value,data);
			UnityEngine_Networking_UnityWebRequest.set_uploadHandler(pUVar3,value);
			pUVar3 = pWStack_28._req_5__2;
			pUVar5 =  func_0x02600c80(UnityEngine_Networking_DownloadHandlerBuffer_TypeInfo);
			UnityEngine_Networking_DownloadHandlerBuffer.ctor(pUVar5);
			UnityEngine_Networking_UnityWebRequest.set_downloadHandler(pUVar3,pUVar5);
			if (pWStack_28._req_5__2 != null) {
				UnityEngine_Networking_UnityWebRequest.SetRequestHeader(pWStack_28._req_5__2,"Content-Type","application/json");
				UnityEngine_Networking_UnityWebRequest.set_timeout(pWStack_28._req_5__2,0xc);
				if (pWStack_28._req_5__2 != null) {
					pIVar6 =  UnityEngine_Networking_UnityWebRequest.SendWebRequest(pWStack_28._req_5__2);
					pWStack_28.__2__current = pIVar6;
					func_0x026009b8();
					pWStack_28.__1__state = 1;
					return true;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException();
		}
		return false;
	}

	private void <>m__Finally1()
	{
		ushort uVar1;
		VirtualInvokeData *pVVar2;
		UnityEngine_Networking_UnityWebRequest_c *pUVar3;
		ulong uVar4;
		int *piVar5;
		UnityEngine_Networking_UnityWebRequest_o *pUVar6;

		pUVar6 = this._req_5__2;
		this.__1__state = -1;
		if (pUVar6 == null) {
			return;
		}
		pUVar3 = pUVar6.klass;
		uVar1._0_1_ = (pUVar3._2).rank;
		uVar1._1_1_ = (pUVar3._2).minimumAlignment;
		uVar4 = (ulong)uVar1;
		if (uVar4 != 0) {
			piVar5 = &((pUVar3._1).interfaceOffsets).offset;
			do {
				if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar5 + -2)).interfaceType == System_IDisposable_TypeInfo) {
					pVVar2 = &(pUVar3.vtable)._0_Equals + *piVar5;
					goto LAB_026af7fc;
				}
				uVar4 = uVar4 - 1;
				piVar5 = piVar5 + 4;
			} while (uVar4 != 0);
		}
		pVVar2 = (VirtualInvokeData *)func_0x025e35b8(pUVar6,System_IDisposable_TypeInfo,0);
		LAB_026af7fc:
		(*pVVar2.methodPtr)(pUVar6,pVVar2.method);
		return;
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
		uVar1 = func_0x02600a20(&Method_WardraftHub_<Post>d__57_System_Collections_IEnumerator_Reset__);
		FUN_02600b5c(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: 
public class WardraftHub : MonoBehaviour // TypeDefIndex: 15
{
	// Fields
	private const string BaseUrl = "https://wardraft.triplecgames.com";
	private const float DefaultInterval = 30;
	[CompilerGenerated]
	private static Action<string> Kicked; // 0x0
	[CompilerGenerated]
	private static string <LastKickReason>k__BackingField; // 0x8
	public static Func<string> NicknameProvider; // 0x10
	public static string BuildCode; // 0x18
	public static string NetworkVersion; // 0x20
	public static Func<string> TicketProvider; // 0x28
	public static string EditorKey; // 0x30
	public static bool Verbose; // 0x38
	[CompilerGenerated]
	private static Nullable<bool> <IntegrityPassed>k__BackingField; // 0x39
	private static WardraftHub instance; // 0x40
	private NetworkRunner runner; // 0x20
	private Coroutine beat; // 0x28
	private string session; // 0x30
	private float interval; // 0x38
	public static Func<string[]> PeersProvider; // 0x48
	[CompilerGenerated]
	private static Action<WardraftHub.Verdict[]> VerdictsReceived; // 0x50
	[CompilerGenerated]
	private static int <ReplyVv>k__BackingField; // 0x58
	private static readonly HashSet<string> logged; // 0x60

	// Properties
	public static string LastKickReason { get; set; }
	public static Nullable<bool> IntegrityPassed { get; set; }
	public static int ReplyVv { get; set; }

	// Methods

	[CompilerGenerated]
	public static void add_Kicked(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *a;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		a = WardraftHub.Kicked;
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
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 = func_0x025c3720(WardraftHub_TypeInfo.static_fields,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Kicked(Action<string> value)
	{
		System_Action_string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_string__o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_string__o *source;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		source = WardraftHub.Kicked;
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
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(WardraftHub_TypeInfo.static_fields,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static string get_LastKickReason()
	{
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return WardraftHub._LastKickReason_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_LastKickReason(string value)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *extraout_x1;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		ppSVar4 = &WardraftHub._LastKickReason_k__BackingField;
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
	public static Nullable<bool> get_IntegrityPassed()
	{
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return WardraftHub._IntegrityPassed_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_IntegrityPassed(Nullable<bool> value)
	{
		MethodInfo *extraout_x1;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		WardraftHub._IntegrityPassed_k__BackingField = value;
		return;
	}

	private static WardraftHub Ensure()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		WardraftHub_o **ppWVar2;
		WardraftHub_o *pWVar3;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar3 = WardraftHub.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pWVar3,null);
		if (bVar1) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
		}
		else {
			target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"WardraftHub");
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.DontDestroyOnLoad(target);
			pWVar3 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<WardraftHub>__);
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(WardraftHub_TypeInfo);
			}
			ppWVar2 = &WardraftHub.instance;
			*ppWVar2 = pWVar3;
			func_0x026009b8(ppWVar2,pWVar3);
		}
		return WardraftHub.instance;
	}

	public static void SessionStarted(NetworkRunner r)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		WardraftHub_o *pWVar5;
		System_String_o *pSVar6;
		Fusion_NetworkRunner_o **ppFVar7;
		System_String_o *pSVar8;
		undefined8 *puVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		undefined8 uVar10;
		undefined8 extraout_x1_02;
		undefined8 extraout_x1_03;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		UnityEngine_ILogger_o *pUVar14;

		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(r,null);
		pMVar4 = (ulong)bVar3;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			pMVar4 = func_0x02600b6c(WardraftHub_TypeInfo);
		}
		pSVar8 = "SessionStarted called with a null runner: ignored";
		if (!bVar3) {
			pWVar5 = WardraftHub.Ensure(pMVar4);
			pSVar6 = WardraftHub.SessionName(r,method_00);
			pSVar8 = "(no SessionInfo yet)";
			if (pSVar6 != null) {
				pSVar8 = pSVar6;
			}
			pSVar8 = System_String.Concat("SessionStarted: session ",pSVar8);
			pMVar4 = extraout_x1_00;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(WardraftHub_TypeInfo);
				pMVar4 = extraout_x1_01;
			}
			WardraftHub.Log(pSVar8,pMVar4);
			if (pWVar5 != null) {
				ppFVar7 = &pWVar5.runner;
				*ppFVar7 = r;
				if (iRam0000000006032b30 != 0) {
					puVar1 = (ulong *)(((ulong)ppFVar7 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar2 = '\x01';
						bVar3 = (bool)ExclusiveMonitorPass(puVar1,0x10);
						if (bVar3) {
							*puVar1 = *puVar1 | 1L << ((ulong)ppFVar7 >> 0xc & 0x3f);
							cVar2 = ExclusiveMonitorsStatus();
						}
					} while (cVar2 != '\0');
				}
				return;
			}
			ThrowNullReferenceException();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (WardraftHub.Verbose == false) {
			return;
		}
		pSVar8 = System_String.Concat("[WardraftHub] ",pSVar8);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar10 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar10 = extraout_x1_03;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar14 = UnityEngine_Debug.s_Logger;
		lVar11 = *(long *)pUVar14;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x12e);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar13 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar9 = (undefined8 *)(lVar11 + (long)(*piVar13 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar9 = (undefined8 *)func_0x025e35b8(pUVar14,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar9)(pUVar14,3,pSVar8,puVar9[1]);
		return;
	}

	public static void SessionEnded()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		WardraftHub_o *pWVar5;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			in_x1 = extraout_x1_00;
		}
		WardraftHub.Log("SessionEnded",in_x1);
		pWVar5 = WardraftHub.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_00 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pWVar5,null);
		if (!bVar3) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pWVar5 = WardraftHub.instance;
			ppSVar4 = (System_String_o **)&pWVar5.beat;
			if (*ppSVar4 == null) {
				if (pWVar5.session != null) {
					WardraftHub.Send(pWVar5,"leave",method_00);
				}
				ppSVar4 = &pWVar5.session;
				*ppSVar4 = 0x0;
			}
			else {
				UnityEngine_MonoBehaviour.StopCoroutine(pWVar5,*ppSVar4);
				pWVar5.beat = 0x0;
			}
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
		return;
	}

	public static void ReportNow()
	{
		uint uVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		Il2CppObject *this;
		WardraftHub_c *method_00;
		System_String_o *pSVar4;
		System_String_o *pSVar5;
		WardraftHub_PresenceBody_o *__this_00;
		System_Action_string__o *onOk;
		WardraftHub_o *__this_01;
		System_Collections_IEnumerator_o *pSVar6;
		System_Collections_Generic_HashSet_object__o *__this_02;
		undefined8 *puVar7;
		ulong uVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		MethodInfo *in_x4;
		System_Func_string__o *pSVar11;
		System_String_o **ppSVar12;
		System_Action_NetworkRunner__o *pSVar13;
		long lVar14;
		System_String_o **ppSVar15;
		int *piVar16;
		WardraftHub_o *pWVar17;
		Fusion_NetworkRunner_o *pFVar18;
		UnityEngine_ILogger_o *pUVar19;
		void **ppvVar20;
		Il2CppType *pIVar21;
		System_String_o *pSVar22;
		int iVar23;
		undefined1 auVar24 [16];

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = WardraftHub.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pWVar17,null);
		if (!bVar2) {
			return;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pWVar17 = WardraftHub.instance;
		if (pWVar17 == null) {
		LAB_026acda4:
			ThrowNullReferenceException();
		}
		pFVar18 = pWVar17.runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar18,null);
		if (!bVar2) {
			return;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar4 = "beat";
		pIVar3 = WardraftHub.instance;
		if (pIVar3 == null) goto LAB_026acda4;
		this = func_0x02600c80(WardraftHub_<>c__DisplayClass43_0_TypeInfo);
		System_Object.ctor(this);
		if (this == null) goto LAB_026ad29c;
		this[1].klass = pIVar3;
		func_0x026009b8(this + 1,pIVar3);
		ppvVar20 = &this[1].monitor;
		*ppvVar20 = pSVar4;
		func_0x026009b8(ppvVar20,pSVar4);
		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar4 = WardraftHub.Ticket(method_00);
		pIVar21 = &(pIVar3._1).this_arg;
		if (pIVar21.data == null) {
			pFVar18 = (pIVar3._1).byval_arg.data;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pFVar18,null);
			if (bVar2) {
				pFVar18 = (pIVar3._1).byval_arg.data;
				method_01 = extraout_x1;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				pSVar5 = WardraftHub.SessionName(pFVar18,method_01);
				pIVar21.data = pSVar5;
				func_0x026009b8(pIVar21,pSVar5);
			}
		}
		if (pSVar4 == null) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar12 = &"no-ticket";
			ppSVar15 = &"check-in skipped: no PlayFab session ticket (set WardraftHub.TicketProvider if the game uses its own PlayFab context; in the Editor add WardraftHubEditorKey.cs)";
		LAB_026acfb8:
			pSVar4 = *ppSVar12;
			pSVar5 = *ppSVar15;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_02 =  WardraftHub.logged;
			bVar2 = System_Collections_Generic_HashSet<object>.Add(__this_02,pSVar4, Method_System_Collections_Generic_HashSet<string>_Add__);
			if (!bVar2) {
				return;
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (WardraftHub.Verbose == false) {
				return;
			}
			pSVar4 = System_String.Concat("[WardraftHub] ",pSVar5);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar10 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar10 = extraout_x1_02;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar19 = UnityEngine_Debug.s_Logger;
			lVar14 = *(long *)pUVar19;
			uVar8 = (ulong)*(ushort *)(lVar14 + 0x12e);
			if (uVar8 != 0) {
				piVar16 = (int *)(*(long *)(lVar14 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar16 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar7 = (undefined8 *)(lVar14 + (long)(*piVar16 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar8 = uVar8 - 1;
					piVar16 = piVar16 + 4;
				} while (uVar8 != 0);
			}
			puVar7 = (undefined8 *)func_0x025e35b8(pUVar19,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar7)(pUVar19,3,pSVar4,puVar7[1]);
			return;
		}
		uVar1 = (WardraftHub_TypeInfo._2).cctor_finished;
		if (pIVar21.data == null) {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			ppSVar12 = &"no-session";
			ppSVar15 = &"check-in skipped: the runner has no SessionInfo yet";
			goto LAB_026acfb8;
		}
		if (uVar1 == 0) {
			func_0x02600b6c();
		}
		pSVar11 = WardraftHub.NicknameProvider;
		if (pSVar11 == null) {
			pSVar5 = 0x0;
		}
		else {
			pSVar5 =  (*(code *)pSVar11.invoke_impl)(pSVar11.method_code,pSVar11.method);
		}
		pFVar18 = (pIVar3._1).byval_arg.data;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar18,null);
		if (bVar2) {
			pFVar18 = (pIVar3._1).byval_arg.data;
			pSVar13 = pFVar18[1]._onGameStartAction;
			if ((pSVar13 == null) || ((char)pSVar13.delegate_trampoline == '\0')) goto LAB_026ad0e4;
			iVar23 = (int)pSVar13.method;
			pSVar22 = pSVar13.invoke_impl;
		}
		else {
		LAB_026ad0e4:
			pSVar22 = 0x0;
			iVar23 = -1;
		}
		auVar24 = func_0x02600c80(WardraftHub_PresenceBody_TypeInfo);
		__this_00 = auVar24._0_8_;
		WardraftHub_PresenceBody.ctor(__this_00,auVar24._8_8_);
		if (__this_00 != null) {
			__this_00.ticket = pSVar4;
			func_0x026009b8(&__this_00.ticket,pSVar4);
			__this_00.evt = *ppvVar20;
			func_0x026009b8();
			__this_00.session = pIVar21.data;
			func_0x026009b8();
			__this_00.region = pSVar22;
			func_0x026009b8(&__this_00.region,pSVar22);
			__this_00.nickname = pSVar5;
			func_0x026009b8(&__this_00.nickname,pSVar5);
			__this_00.editorKey = 0x0;
			func_0x026009b8(&__this_00.editorKey,0);
			__this_00.editorName = 0x0;
			func_0x026009b8(&__this_00.editorName,0);
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_00.version = WardraftHub.NetworkVersion;
			func_0x026009b8();
			bVar2 = System_String.IsNullOrEmpty(WardraftHub.BuildCode);
			if (bVar2) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = UnityEngine_Application.get_version();
			}
			else {
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar4 = WardraftHub.BuildCode;
			}
			__this_00.build = pSVar4;
			func_0x026009b8();
			__this_00.players = iVar23;
			this[2].klass = (pIVar3._1).this_arg.data;
			func_0x026009b8();
			pSVar4 = UnityEngine_JsonUtility.ToJson(__this_00);
			onOk = func_0x02600c80(System_Action<string>_TypeInfo);
			System_Action<object>.ctor(onOk,this, (longlong)Method_WardraftHub_<>c__DisplayClass43_0_<Send>b__0__, 0x0);
			pSVar6 = WardraftHub.Post(__this_01,"/api/game/presence",pSVar4,onOk,in_x4);
			if (pSVar6 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
				uVar9 = func_0x02600c80();
				uVar10 = func_0x02600a20(&"routine is null");
				FUN_04b526d4(uVar9,uVar10,0);
			}
			else {
				if (pcRam0000000005e1aed0 == (code *)0x0) {
					pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				uVar8 = (*pcRam0000000005e1aed0)(pIVar3);
				if ((uVar8 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(pIVar3,pSVar6);
					return;
				}
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar9 = func_0x02600c80();
				uVar10 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
				FUN_04aa56bc(uVar9,uVar10,0);
			}
			uVar10 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
			FUN_02600b5c(uVar9,uVar10);
		}
		LAB_026ad29c:
		ThrowNullReferenceException();
	}

	private static string SessionName(NetworkRunner r)
	{
		System_String_o *pSVar1;
		System_Action_NetworkRunner__o *pSVar2;

		if (r != null) {
			pSVar2 = r[1]._onGameStartAction;
			if ((pSVar2 == null) || ((char)pSVar2.delegate_trampoline == '\0')) {
				pSVar1 = 0x0;
			}
			else {
				pSVar1 = pSVar2.method_ptr;
			}
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WardraftHub.<Heartbeat>d__29))]
	private IEnumerator Heartbeat()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02600c80(WardraftHub_<Heartbeat>d__29_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x026009b8(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void StopBeat(bool sendLeave)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_String_o **ppSVar4;

		ppSVar4 = (System_String_o **)&this.beat;
		if (*ppSVar4 == null) {
			if ((sendLeave) && (this.session != null)) {
				WardraftHub.Send(this,"leave",method);
			}
			ppSVar4 = &this.session;
			*ppSVar4 = 0x0;
		}
		else {
			UnityEngine_MonoBehaviour.StopCoroutine(this,*ppSVar4);
			this.beat = 0x0;
		}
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

	private static string[] Peers()
	{
		System_String_array *pSVar1;
		System_Func_string____o *pSVar2;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = WardraftHub.PeersProvider;
		if (pSVar2 == null) {
			pSVar1 = 0x0;
		}
		else {
			pSVar1 =  (*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
		}
		return pSVar1;
	}

	[CompilerGenerated]
	public static void add_VerdictsReceived(Action<WardraftHub.Verdict[]> value)
	{
		System_Action_WardraftHub_Verdict____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WardraftHub_Verdict____o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_WardraftHub_Verdict____o *a;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		a = WardraftHub.VerdictsReceived;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<WardraftHub_Verdict[]>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WardraftHub_Verdict[]>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&WardraftHub.VerdictsReceived,lVar4,a);
			bVar2 = a != pSVar5;
			a = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_VerdictsReceived(Action<WardraftHub.Verdict[]> value)
	{
		System_Action_WardraftHub_Verdict____c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Action_WardraftHub_Verdict____o *pSVar5;
		MethodInfo *extraout_x1;
		System_Action_WardraftHub_Verdict____o *source;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		source = WardraftHub.VerdictsReceived;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<WardraftHub_Verdict[]>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x02600b70(pSVar3,System_Action<WardraftHub_Verdict[]>_TypeInfo);
				if (lVar4 == 0) {
					ThrowInvalidCastException(pSVar3,pSVar1);
				}
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar5 =  func_0x025c3720(&WardraftHub.VerdictsReceived,lVar4,source);
			bVar2 = source != pSVar5;
			source = pSVar5;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static int get_ReplyVv()
	{
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return WardraftHub._ReplyVv_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_ReplyVv(int value)
	{
		MethodInfo *extraout_x1;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		WardraftHub._ReplyVv_k__BackingField = value;
		return;
	}

	private void Send(string evt)
	{
		uint uVar1;
		bool bVar2;
		Il2CppObject *__this_00;
		WardraftHub_c *method_00;
		System_String_o *pSVar3;
		System_String_o *pSVar4;
		WardraftHub_PresenceBody_o *__this_01;
		System_Action_string__o *onOk;
		WardraftHub_o *__this_02;
		System_Collections_IEnumerator_o *pSVar5;
		System_Collections_Generic_HashSet_object__o *__this_03;
		undefined8 *puVar6;
		ulong uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		undefined8 extraout_x1_01;
		undefined8 extraout_x1_02;
		MethodInfo *in_x4;
		System_Func_string__o *pSVar10;
		System_String_o **ppSVar11;
		System_Action_NetworkRunner__o *pSVar12;
		long lVar13;
		System_String_o **ppSVar14;
		int *piVar15;
		UnityEngine_ILogger_o *pUVar16;
		void **ppvVar17;
		Fusion_NetworkRunner_o *pFVar18;
		System_String_o *pSVar19;
		int iVar20;
		undefined1 auVar21 [16];

		__this_00 = func_0x02600c80(WardraftHub_<>c__DisplayClass43_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 == null) goto LAB_026ad29c;
		__this_00[1].klass = this;
		func_0x026009b8(__this_00 + 1,this);
		ppvVar17 = &__this_00[1].monitor;
		*ppvVar17 = evt;
		func_0x026009b8(ppvVar17,evt);
		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pSVar3 = WardraftHub.Ticket(method_00);
		ppSVar11 = &this.session;
		if (*ppSVar11 == null) {
			pFVar18 = this.runner;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pFVar18,null);
			if (bVar2) {
				pFVar18 = this.runner;
				method_01 = extraout_x1;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					method_01 = extraout_x1_00;
				}
				pSVar4 = WardraftHub.SessionName(pFVar18,method_01);
				*ppSVar11 = pSVar4;
				func_0x026009b8(ppSVar11,pSVar4);
			}
		}
		if (pSVar3 == null) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			ppSVar11 = &"no-ticket";
			ppSVar14 = &"check-in skipped: no PlayFab session ticket (set WardraftHub.TicketProvider if the game uses its own PlayFab context; in the Editor add WardraftHubEditorKey.cs)";
		LAB_026acfb8:
			pSVar3 = *ppSVar11;
			pSVar4 = *ppSVar14;
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_03 =  WardraftHub.logged;
			bVar2 = System_Collections_Generic_HashSet<object>.Add(__this_03,pSVar3, Method_System_Collections_Generic_HashSet<string>_Add__);
			if (!bVar2) {
				return;
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (WardraftHub.Verbose == false) {
				return;
			}
			pSVar3 = System_String.Concat("[WardraftHub] ",pSVar4);
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c(UnityEngine_Debug_TypeInfo);
			}
			uVar9 = 0;
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				uVar9 = extraout_x1_02;
			}
			if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pUVar16 = UnityEngine_Debug.s_Logger;
			lVar13 = *(long *)pUVar16;
			uVar7 = (ulong)*(ushort *)(lVar13 + 0x12e);
			if (uVar7 != 0) {
				piVar15 = (int *)(*(long *)(lVar13 + 0xb0) + 8);
				do {
					if (*(UnityEngine_ILogger_c **)(piVar15 + -2) == UnityEngine_ILogger_TypeInfo) {
						puVar6 = (undefined8 *)(lVar13 + (long)(*piVar15 + 3) * 0x10 + 0x138);
						goto LAB_05438b74;
					}
					uVar7 = uVar7 - 1;
					piVar15 = piVar15 + 4;
				} while (uVar7 != 0);
			}
			puVar6 = (undefined8 *)func_0x025e35b8(pUVar16,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
			(*(code *)*puVar6)(pUVar16,3,pSVar3,puVar6[1]);
			return;
		}
		uVar1 = (WardraftHub_TypeInfo._2).cctor_finished;
		if (*ppSVar11 == null) {
			if (uVar1 == 0) {
				func_0x02600b6c();
			}
			ppSVar11 = &"no-session";
			ppSVar14 = &"check-in skipped: the runner has no SessionInfo yet";
			goto LAB_026acfb8;
		}
		if (uVar1 == 0) {
			func_0x02600b6c();
		}
		pSVar10 = WardraftHub.NicknameProvider;
		if (pSVar10 == null) {
			pSVar4 = 0x0;
		}
		else {
			pSVar4 =  (*(code *)pSVar10.invoke_impl)(pSVar10.method_code,pSVar10.method);
		}
		pFVar18 = this.runner;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar2 = UnityEngine_Object.op_Inequality(pFVar18,null);
		if (bVar2) {
			pSVar12 = this.runner[1]._onGameStartAction;
			if ((pSVar12 == null) || ((char)pSVar12.delegate_trampoline == '\0')) goto LAB_026ad0e4;
			iVar20 = (int)pSVar12.method;
			pSVar19 = pSVar12.invoke_impl;
		}
		else {
		LAB_026ad0e4:
			pSVar19 = 0x0;
			iVar20 = -1;
		}
		auVar21 = func_0x02600c80(WardraftHub_PresenceBody_TypeInfo);
		__this_01 = auVar21._0_8_;
		WardraftHub_PresenceBody.ctor(__this_01,auVar21._8_8_);
		if (__this_01 != null) {
			__this_01.ticket = pSVar3;
			func_0x026009b8(&__this_01.ticket,pSVar3);
			__this_01.evt = *ppvVar17;
			func_0x026009b8();
			__this_01.session = *ppSVar11;
			func_0x026009b8();
			__this_01.region = pSVar19;
			func_0x026009b8(&__this_01.region,pSVar19);
			__this_01.nickname = pSVar4;
			func_0x026009b8(&__this_01.nickname,pSVar4);
			__this_01.editorKey = 0x0;
			func_0x026009b8(&__this_01.editorKey,0);
			__this_01.editorName = 0x0;
			func_0x026009b8(&__this_01.editorName,0);
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			__this_01.version = WardraftHub.NetworkVersion;
			func_0x026009b8();
			bVar2 = System_String.IsNullOrEmpty(WardraftHub.BuildCode);
			if (bVar2) {
				if ((UnityEngine_Application_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = UnityEngine_Application.get_version();
			}
			else {
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				pSVar3 = WardraftHub.BuildCode;
			}
			__this_01.build = pSVar3;
			func_0x026009b8();
			__this_01.players = iVar20;
			__this_00[2].klass = this.session;
			func_0x026009b8();
			pSVar3 = UnityEngine_JsonUtility.ToJson(__this_01);
			onOk = func_0x02600c80(System_Action<string>_TypeInfo);
			System_Action<object>.ctor(onOk,__this_00, (longlong)Method_WardraftHub_<>c__DisplayClass43_0_<Send>b__0__, 0x0);
			pSVar5 = WardraftHub.Post(__this_02,"/api/game/presence",pSVar3,onOk,in_x4);
			if (pSVar5 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
				uVar8 = func_0x02600c80();
				uVar9 = func_0x02600a20(&"routine is null");
				FUN_04b526d4(uVar8,uVar9,0);
			}
			else {
				if (pcRam0000000005e1aed0 == (code *)0x0) {
					pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				uVar7 = (*pcRam0000000005e1aed0)(this);
				if ((uVar7 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(this,pSVar5);
					return;
				}
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar8 = func_0x02600c80();
				uVar9 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
				FUN_04aa56bc(uVar8,uVar9,0);
			}
			uVar9 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
			FUN_02600b5c(uVar8,uVar9);
		}
		LAB_026ad29c:
		ThrowNullReferenceException();
	}

	private void KickedByHub(string reason)
	{
		ushort uVar1;
		ushort uVar2;
		ushort uVar3;
		bool bVar4;
		System_String_o **ppSVar5;
		System_String_o *pSVar6;
		long lVar7;
		Fusion_Simulation_o *pFVar8;
		VirtualInvokeData *pVVar9;
		Il2CppObject *pIVar10;
		Il2CppObject *arg1;
		System_String_o *str2;
		System_String_o *str3;
		System_Collections_Generic_Dictionary_NetworkId__NetworkObjectMeta__o *pSVar11;
		System_Collections_Generic_IEnumerable_TSource__o *source;
		System_Collections_Generic_List_object__o *pSVar12;
		undefined8 *puVar13;
		System_Action_NetworkRunner__o *pSVar14;
		long *plVar15;
		long lVar16;
		long lVar17;
		undefined8 uVar18;
		MethodInfo *method_00;
		Il2CppClass *pIVar19;
		MethodInfo *method_01;
		Fusion_INetworkRunnerUpdater_c *pFVar20;
		Fusion_INetworkObjectProvider_c *pFVar21;
		Fusion_INetworkSceneManager_c *pFVar22;
		ulong uVar23;
		int *piVar24;
		Fusion_NetworkRunner_o *__this_00;
		Fusion_Simulation_o **ppFVar25;
		Fusion_INetworkRunnerUpdater_o *pFVar26;
		Fusion_LogStream_o *pFVar27;
		Fusion_INetworkObjectProvider_o *pFVar28;
		Fusion_INetworkSceneManager_o *pFVar29;
		System_Action_string__o *pSVar30;
		System_Collections_Generic_List_Enumerator_T__o SStack_b8;
		System_Collections_Generic_List_Enumerator_T__o SStack_a0;
		System_Collections_Generic_List_Enumerator_T__o SStack_80;
		undefined1 auStack_58 [4];
		undefined4 uStack_54;

		bVar4 = System_String.IsNullOrEmpty(reason);
		pSVar6 = "Removed by a moderator";
		if (!bVar4) {
			pSVar6 = reason;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo);
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		ppSVar5 = &WardraftHub._LastKickReason_k__BackingField;
		*ppSVar5 = pSVar6;
		func_0x026009b8(ppSVar5,pSVar6);
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		method_01 = 0x0;
		pSVar6 = System_String.Concat("[WardraftHub] Kicked: ", WardraftHub._LastKickReason_k__BackingField);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		UnityEngine_Debug.Log(pSVar6);
		__this_00 = this.runner;
		WardraftHub.StopBeat(this,false,method_01);
		pSVar30 = WardraftHub.Kicked;
		if (pSVar30 != null) {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar30 = WardraftHub.Kicked;
			}
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			if (pSVar30 != null) {
				(*(code *)pSVar30.invoke_impl) (pSVar30.method_code, WardraftHub._LastKickReason_k__BackingField, pSVar30.method);
				return;
			}
			ThrowNullReferenceException();
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(__this_00,null);
		if (!bVar4) {
			return;
		}
		bVar4 = Fusion_NetworkRunner.get_IsRunning(__this_00);
		if (!bVar4) {
			return;
		}
		SStack_80._list = 0x0;
		SStack_80._index = 0;
		SStack_80._version = 0;
		SStack_80._current = 0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0x0;
		lVar7 = func_0x02600c80(Fusion_NetworkRunner_<>c__DisplayClass380_0_TypeInfo);
		FUN_02da5968(lVar7,0);
		if (lVar7 == 0) goto LAB_02d8b8d8;
		*(undefined8 *)(lVar7 + 0x18) = __this_00;
		*(undefined1 *)(lVar7 + 0x10) = 1;
		func_0x026009b8((undefined8 *)(lVar7 + 0x18),__this_00);
		*(undefined4 *)(lVar7 + 0x20) = 0;
		if (__this_00._simulationPhase == 0) {
			*(undefined4 *)&(__this_00._deferredShutdownParams).DestroyGO = 0;
			(__this_00._deferredShutdownParams).ShutdownRequested = false;
			*(undefined3 *)&(__this_00._deferredShutdownParams).field_0x1 = 0;
			(__this_00._deferredShutdownParams).ShutdownReason = 0;
			FUN_02d8be70(__this_00);
			if (__this_00._simulationShutdown == 0) {
				__this_00._simulationShutdown = 1;
				lVar16 = FUN_02d95d58(__this_00);
				if (lVar16 != 0) {
					FUN_02d6d748(lVar16,*(undefined4 *)(lVar7 + 0x20),0);
					ppFVar25 = &__this_00._simulation;
					if (*ppFVar25 != null) {
						FUN_02dbaa24(*ppFVar25,0);
					}
					pFVar26 = __this_00._updater;
					if (pFVar26 != null) {
						pFVar20 = pFVar26.klass;
						uVar1._0_1_ = (pFVar20._2).rank;
						uVar1._1_1_ = (pFVar20._2).minimumAlignment;
						uVar23 = (ulong)uVar1;
						if (uVar23 != 0) {
							piVar24 = &((pFVar20._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkRunnerUpdater_TypeInfo) {
									pVVar9 = pFVar20.vtable + (*piVar24 + 1);
									goto LAB_02d8b200;
								}
								uVar23 = uVar23 - 1;
								piVar24 = piVar24 + 4;
							} while (uVar23 != 0);
						}
						pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pFVar26,Fusion_INetworkRunnerUpdater_TypeInfo,1);
		LAB_02d8b200:
						(*pVVar9.methodPtr)(pFVar26,__this_00,pVVar9.method);
					}
					if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					FUN_02d92f98(__this_00);
					pFVar27 = Fusion_InternalLogStreams.LogInfo;
					if (pFVar27 != null) {
						pSVar6 = "[NotSetGameMode]";
						if (*(int *)&__this_00[1]._remoteDestroyQueue != 0) {
							SStack_b8._list =  CONCAT44(SStack_b8._list._4_4_,*(int *)&__this_00[1]._remoteDestroyQueue);
							pIVar10 = func_0x02600b74(Fusion_GameMode_TypeInfo,&SStack_b8);
							pSVar6 = System_String.Format("[{0}]",pIVar10);
						}
						if ((System_DateTime_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						SStack_b8._list =  System_DateTime.get_UtcNow();
						pIVar10 = func_0x02600b74(System_DateTime_TypeInfo,&SStack_b8);
						uStack_54 = *(undefined4 *)(lVar7 + 0x20);
						arg1 = func_0x02600b74(Fusion_ShutdownReason_TypeInfo,&uStack_54);
						str2 = System_String.Format("at {0:O}: OnShutdown ShutdownReason={1}, ",pIVar10,arg1);
						auStack_58[0] = Fusion_NetworkRunner.get_HasGivenUpReconnecting(__this_00,method_00);
						pIVar10 = func_0x02600b74(bool_TypeInfo,auStack_58);
						str3 = System_String.Format("CloudGivenUp={0}, {1}",pIVar10, __this_00[1]._remoteCreateQueue);
						pSVar6 = System_String.Concat(pSVar6," [Shutdown] Runner shut down ",str2,str3);
						(**(code **)(*(long *)pFVar27 + 0x188)) (pFVar27,__this_00,pSVar6,*(undefined8 *)(*(long *)pFVar27 + 400));
					}
					FUN_02da5bc4(lVar7,0);
					if ((*ppFVar25 != null) && (pSVar11 = (*ppFVar25)._metaLookup, pSVar11 != null))
					{
						source =  FUN_042b1e0c(pSVar11, Method_System_Collections_Generic_Dictionary<NetworkId,_NetworkObjectMeta>_get_Values__);
						pSVar12 =  System_Linq_Enumerable.ToList<object>(source, Method_System_Linq_Enumerable_ToList<NetworkObjectMeta>__);
						if (pSVar12 == null) goto LAB_02d8b8d8;
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar12,  Method_System_Collections_Generic_List<NetworkObjectMeta>_GetEnumerator__);
						SStack_80._index = SStack_b8._index;
						SStack_80._version = SStack_b8._version;
						SStack_80._list = SStack_b8._list;
						SStack_80._current = SStack_b8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_MoveNext__), bVar4) {
							pIVar19 = SStack_80._current[0xf].klass;
							if ((pIVar19 != null) && ((*(byte *)&(pIVar19._1).parent >> 1 & 1) == 0))
							{
								FUN_02d8e3ec(__this_00,pIVar19,8);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_80,  Method_System_Collections_Generic_List_Enumerator<NetworkObjectMeta>_Dispose__);
					}
					pSVar12 =  func_0x02600c80(System_Collections_Generic_List<SimulationBehaviour>_TypeInfo);
					System_Collections_Generic_List<object>.ctor(pSVar12, Method_System_Collections_Generic_List<SimulationBehaviour>__ctor__);
					if (__this_00._behaviourUpdater != null) {
						FUN_02d585d4(__this_00._behaviourUpdater,pSVar12,0);
					}
					if (pSVar12 != null) {
						System_Collections_Generic_List<object>.GetEnumerator(&SStack_b8,pSVar12,  Method_System_Collections_Generic_List<SimulationBehaviour>_GetEnumerator__);
						SStack_a0._index = SStack_b8._index;
						SStack_a0._version = SStack_b8._version;
						SStack_a0._list = SStack_b8._list;
						SStack_a0._current = SStack_b8._current;
						while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_MoveNext__), bVar4) {
							plVar15 = (long *)func_0x02600b70(SStack_a0._current,Fusion_IDespawned_TypeInfo);
							if (plVar15 != (long *)0x0) {
								lVar16 = *plVar15;
								uVar23 = (ulong)*(ushort *)(lVar16 + 0x12e);
								if (uVar23 != 0) {
									piVar24 = (int *)(*(long *)(lVar16 + 0xb0) + 8);
									do {
										if (*(Fusion_IDespawned_c **)(piVar24 + -2) == Fusion_IDespawned_TypeInfo) {
											puVar13 = (undefined8 *)(lVar16 + (long)*piVar24 * 0x10 + 0x138);
											goto LAB_02d8b540;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								puVar13 = (undefined8 *)func_0x025e35b8(plVar15,Fusion_IDespawned_TypeInfo,0);
		LAB_02d8b540:
								(*(code *)*puVar13)(plVar15,__this_00,0,puVar13[1]);
							}
						}
						System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<SimulationBehaviour>_Dispose__);
						pFVar28 = __this_00._objectProvider;
						if (pFVar28 != null) {
							pFVar21 = pFVar28.klass;
							uVar2._0_1_ = (pFVar21._2).rank;
							uVar2._1_1_ = (pFVar21._2).minimumAlignment;
							uVar23 = (ulong)uVar2;
							if (uVar23 != 0) {
								piVar24 = &((pFVar21._1).interfaceOffsets).offset;
								do {
									if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkObjectProvider_TypeInfo) {
										pVVar9 = pFVar21.vtable + (*piVar24 + 5);
										goto LAB_02d8b640;
									}
									uVar23 = uVar23 - 1;
									piVar24 = piVar24 + 4;
								} while (uVar23 != 0);
							}
							pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pFVar28,Fusion_INetworkObjectProvider_TypeInfo,5);
		LAB_02d8b640:
							(*pVVar9.methodPtr)(pFVar28,__this_00,pVVar9.method);
						}
						if (*ppFVar25 != null) {
							FUN_02dbabe0(*ppFVar25,0);
						}
						__this_00._simulation = 0x0;
						func_0x026009b8(ppFVar25,0);
						if (__this_00[1]._remoteCreateNestedQueue != null) {
							FUN_04376980(__this_00[1]._remoteCreateNestedQueue, Method_System_Collections_Generic_Dictionary<PlayerRef,_DisconnectInfo>_Clear__);
							pFVar29 = __this_00._sceneManager;
							if (pFVar29 != null) {
								pFVar22 = pFVar29.klass;
								uVar3._0_1_ = (pFVar22._2).rank;
								uVar3._1_1_ = (pFVar22._2).minimumAlignment;
								uVar23 = (ulong)uVar3;
								if (uVar23 != 0) {
									piVar24 = &((pFVar22._1).interfaceOffsets).offset;
									do {
										if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar24 + -2)).interfaceType == Fusion_INetworkSceneManager_TypeInfo) {
											pVVar9 = pFVar22.vtable + (*piVar24 + 1);
											goto LAB_02d8b6ec;
										}
										uVar23 = uVar23 - 1;
										piVar24 = piVar24 + 4;
									} while (uVar23 != 0);
								}
								pVVar9 = (VirtualInvokeData *) func_0x025e35b8(pFVar29,Fusion_INetworkSceneManager_TypeInfo,1);
		LAB_02d8b6ec:
								(*pVVar9.methodPtr)(pFVar29,pVVar9.method);
							}
							__this_00._sceneManager = 0x0;
							func_0x026009b8(&__this_00._sceneManager,0);
							*(undefined4 *)&__this_00[1]._remoteDestroyQueue = 0;
							pSVar14 = func_0x02600c80(Fusion_SessionInfo_TypeInfo);
							FUN_02d3e2d8(pSVar14,0,0);
							__this_00[1]._onGameStartAction = pSVar14;
							func_0x026009b8(&__this_00[1]._onGameStartAction,pSVar14);
							plVar15 = (long *)func_0x02600adc(System_Threading_Tasks_Task___TypeInfo,1);
							lVar16 = FUN_02d95eb8(__this_00);
							if (plVar15 != (long *)0x0) {
								if ((lVar16 != 0) && (lVar17 = func_0x02600b70(lVar16,*(undefined8 *)(*plVar15 + 0x40)), lVar17 == 0)) {
									uVar18 = func_0x02600cac();
									FUN_02600b5c(uVar18,0);
								}
								if ((int)plVar15[3] != 0) {
									plVar15[4] = lVar16;
									func_0x026009b8(plVar15 + 4,lVar16);
									FUN_02da5970(lVar7,plVar15,0);
									return;
								}
								ThrowIndexOutOfRangeException();
							}
						}
					}
				}
		LAB_02d8b8d8:
				ThrowNullReferenceException();
			}
			if ((Fusion_NetworkRunner_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			FUN_02d92f98(__this_00);
		}
		else {
			bVar4 = *(bool *)(lVar7 + 0x10);
			pFVar8 = __this_00._simulation;
			*(undefined2 *)&(__this_00._deferredShutdownParams).field_0x1 = 0;
			(__this_00._deferredShutdownParams).field_0x3 = 0;
			(__this_00._deferredShutdownParams).ShutdownReason = 0;
			*(undefined2 *)&(__this_00._deferredShutdownParams).field_0x9 = 0;
			(__this_00._deferredShutdownParams).ShutdownRequested = true;
			(__this_00._deferredShutdownParams).DestroyGO = bVar4;
			(__this_00._deferredShutdownParams).field_0xb = 0;
			if (pFVar8 != null) {
				FUN_02dc268c(pFVar8,0);
			}
		}
		if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}

	public static void RunIntegrityCheck(Action<bool> done)
	{
		WardraftHub_c *method_00;
		WardraftHub_o *pWVar1;
		System_Collections_IEnumerator_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		MethodInfo *extraout_x1;
		MethodInfo *in_x2;
		WardraftHub_o *this;

		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		pWVar1 = WardraftHub.Ensure(method_00);
		this = WardraftHub.instance;
		if ((this != null) && (pSVar2 = WardraftHub.Integrity(this,done,in_x2), pWVar1 != null)) {
			if (pSVar2 == null) {
				func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"routine is null");
				FUN_04b526d4(uVar4,uVar5,0);
			}
			else {
				if (pcRam0000000005e1aed0 == (code *)0x0) {
					pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
				}
				uVar3 = (*pcRam0000000005e1aed0)(pWVar1);
				if ((uVar3 & 1) != 0) {
					if (pcRam0000000005e1aee0 == (code *)0x0) {
						pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
					}
					(*pcRam0000000005e1aee0)(pWVar1,pSVar2);
					return;
				}
				func_0x02600a20(&System_ArgumentException_TypeInfo);
				uVar4 = func_0x02600c80();
				uVar5 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
				FUN_04aa56bc(uVar4,uVar5,0);
			}
			uVar5 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
			FUN_02600b5c(uVar4,uVar5);
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(WardraftHub.<Integrity>d__50))]
	private IEnumerator Integrity(Action<bool> done)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 =  func_0x02600c80(WardraftHub_<Integrity>d__50_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		*(WardraftHub_o **)&__this_00[1].field_0x10 = this;
		func_0x026009b8(&__this_00[1].field_0x10,this);
		__this_00[1].monitor = done;
		func_0x026009b8(&__this_00[1].monitor,done);
		return __this_00;
	}

	public static void Flag(string type, string details, int severity = 1)
	{
		WardraftHub_c *method_00;
		Il2CppClass *pIVar1;
		Il2CppObject *this;
		System_String_o *json;
		System_String_o *pSVar2;
		WardraftHub_o *__this_00;
		System_Collections_IEnumerator_o *pSVar3;
		undefined8 *puVar4;
		ulong uVar5;
		undefined8 uVar6;
		undefined8 uVar7;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *in_x4;
		long lVar8;
		int *piVar9;
		UnityEngine_ILogger_o *pUVar10;

		method_00 = WardraftHub_TypeInfo;
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			method_00 = func_0x02600b6c();
		}
		pIVar1 = WardraftHub.Ticket(method_00);
		if (pIVar1 != null) {
			this = func_0x02600c80(WardraftHub_FlagBody_TypeInfo);
			System_Object.ctor(this);
			if (this != null) {
				this[1].klass = pIVar1;
				func_0x026009b8(this + 1,pIVar1);
				this[1].monitor = type;
				func_0x026009b8(&this[1].monitor,type);
				this[2].klass = details;
				func_0x026009b8(this + 2,details);
				if (2 < severity) {
					severity = 3;
				}
				if (severity < 2) {
					severity = 1;
				}
				*(int *)&this[2].monitor = severity;
				json = UnityEngine_JsonUtility.ToJson(this);
				pSVar2 = json;
				if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
					pSVar2 = func_0x02600b6c(WardraftHub_TypeInfo);
				}
				__this_00 = WardraftHub.Ensure(pSVar2);
				if ((WardraftHub.instance != null) && (pSVar3 = WardraftHub.Post(__this_00,"/api/game/flag",json, 0x0,in_x4), __this_00 != null)) {
					if (pSVar3 == null) {
						func_0x02600a20(&System_NullReferenceException_TypeInfo,0,0);
						uVar6 = func_0x02600c80();
						uVar7 = func_0x02600a20(&"routine is null");
						FUN_04b526d4(uVar6,uVar7,0);
					}
					else {
						if (pcRam0000000005e1aed0 == (code *)0x0) {
							pcRam0000000005e1aed0 = (code *)func_0x026009d0(&UNK_0116cc75 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
						}
						uVar5 = (*pcRam0000000005e1aed0)(__this_00);
						if ((uVar5 & 1) != 0) {
							if (pcRam0000000005e1aee0 == (code *)0x0) {
								pcRam0000000005e1aee0 = (code *)func_0x026009d0(&UNK_01178275 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam0000000005e1aee0)(__this_00,pSVar3);
							return;
						}
						func_0x02600a20(&System_ArgumentException_TypeInfo);
						uVar6 = func_0x02600c80();
						uVar7 = func_0x02600a20(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04aa56bc(uVar6,uVar7,0);
					}
					uVar7 = func_0x02600a20(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02600b5c(uVar6,uVar7);
				}
			}
			ThrowNullReferenceException();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar2 = "flag skipped: no PlayFab session ticket";
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (WardraftHub.Verbose == false) {
			return;
		}
		pSVar2 = System_String.Concat("[WardraftHub] ",pSVar2);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar7 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar7 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar10 = UnityEngine_Debug.s_Logger;
		lVar8 = *(long *)pUVar10;
		uVar5 = (ulong)*(ushort *)(lVar8 + 0x12e);
		if (uVar5 != 0) {
			piVar9 = (int *)(*(long *)(lVar8 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar9 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar4 = (undefined8 *)(lVar8 + (long)(*piVar9 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar5 = uVar5 - 1;
				piVar9 = piVar9 + 4;
			} while (uVar5 != 0);
		}
		puVar4 = (undefined8 *)func_0x025e35b8(pUVar10,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar4)(pUVar10,3,pSVar2,puVar4[1]);
		return;
	}

	private static string Ticket()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_o *value;
		System_Func_string__o *pSVar3;
		PlayFab_PlayFabAuthenticationContext_o *pPVar4;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar3 = WardraftHub.TicketProvider;
		if (pSVar3 == null) {
			value = 0x0;
		}
		else {
			if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
				pSVar3 = WardraftHub.TicketProvider;
			}
			value = (*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
		}
		bVar2 = System_String.IsNullOrEmpty(value);
		if (bVar2) {
			if ((PlayFab_PlayFabSettings_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pPVar4 = PlayFab_PlayFabSettings.staticPlayer;
			if (pPVar4 != null) {
				if ((PlayFab_PlayFabSettings_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
					pPVar4 = PlayFab_PlayFabSettings.staticPlayer;
				}
				value = pPVar4.ClientSessionTicket;
			}
		}
		bVar2 = System_String.IsNullOrEmpty(value);
		pSVar1 = 0x0;
		if (!bVar2) {
			pSVar1 = value;
		}
		return pSVar1;
	}

	private static void Log(string msg)
	{
		System_String_o *pSVar1;
		undefined8 *puVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		long lVar4;
		ulong uVar5;
		int *piVar6;
		UnityEngine_ILogger_o *pUVar7;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(WardraftHub_TypeInfo,method);
		}
		if (WardraftHub.Verbose == false) {
			return;
		}
		pSVar1 = System_String.Concat("[WardraftHub] ",msg);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar3 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar3 = extraout_x1_01;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar7 = UnityEngine_Debug.s_Logger;
		lVar4 = *(long *)pUVar7;
		uVar5 = (ulong)*(ushort *)(lVar4 + 0x12e);
		if (uVar5 != 0) {
			piVar6 = (int *)(*(long *)(lVar4 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar6 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar2 = (undefined8 *)(lVar4 + (long)(*piVar6 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar5 = uVar5 - 1;
				piVar6 = piVar6 + 4;
			} while (uVar5 != 0);
		}
		puVar2 = (undefined8 *)func_0x025e35b8(pUVar7,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar2)(pUVar7,3,pSVar1,puVar2[1]);
		return;
	}

	private static void LogOnce(string key, string msg)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_Collections_Generic_HashSet_object__o *this;
		undefined8 *puVar3;
		undefined8 uVar4;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		UnityEngine_ILogger_o *pUVar8;

		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		this =  WardraftHub.logged;
		bVar1 = System_Collections_Generic_HashSet<object>.Add(this,key, Method_System_Collections_Generic_HashSet<string>_Add__);
		if (!bVar1) {
			return;
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if ((WardraftHub_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (WardraftHub.Verbose == false) {
			return;
		}
		pSVar2 = System_String.Concat("[WardraftHub] ",msg);
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(UnityEngine_Debug_TypeInfo);
		}
		uVar4 = 0;
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
			uVar4 = extraout_x1_00;
		}
		if ((UnityEngine_Debug_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pUVar8 = UnityEngine_Debug.s_Logger;
		lVar5 = *(long *)pUVar8;
		uVar6 = (ulong)*(ushort *)(lVar5 + 0x12e);
		if (uVar6 != 0) {
			piVar7 = (int *)(*(long *)(lVar5 + 0xb0) + 8);
			do {
				if (*(UnityEngine_ILogger_c **)(piVar7 + -2) == UnityEngine_ILogger_TypeInfo) {
					puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 3) * 0x10 + 0x138);
					goto LAB_05438b74;
				}
				uVar6 = uVar6 - 1;
				piVar7 = piVar7 + 4;
			} while (uVar6 != 0);
		}
		puVar3 = (undefined8 *)func_0x025e35b8(pUVar8,UnityEngine_ILogger_TypeInfo,3);
		LAB_05438b74:
		(*(code *)*puVar3)(pUVar8,3,pSVar2,puVar3[1]);
		return;
	}

	[IteratorStateMachine(typeof(WardraftHub.<Post>d__57))]
	private IEnumerator Post(string path, string json, Action<string> onOk)
	{
		System_Collections_IEnumerator_o *__this_00;

		__this_00 = func_0x02600c80(WardraftHub_<Post>d__57_TypeInfo);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = path;
		func_0x026009b8(&__this_00[1].monitor,path);
		*(System_String_o **)&__this_00[1].field_0x10 = json;
		func_0x026009b8(&__this_00[1].field_0x10,json);
		__this_00[2].klass = onOk;
		func_0x026009b8(__this_00 + 2,onOk);
		return __this_00;
	}

	public void .ctor()
	{
		this.interval = 30.0;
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
		System_Collections_Generic_HashSet_object__o *this;
		System_Collections_Generic_HashSet_string__o **ppSVar4;
		WardraftHub_StaticFields *pWVar5;

		pWVar5 = WardraftHub_TypeInfo.static_fields;
		pWVar5.Verbose = false;
		pWVar5._ReplyVv_k__BackingField = -1;
		this =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<object>.ctor(this,Method_System_Collections_Generic_HashSet<string>__ctor__);
		ppSVar4 = &WardraftHub.logged;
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

