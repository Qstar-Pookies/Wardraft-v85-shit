// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class FusionCodeRoster.Listener : INetworkRunnerCallbacks, IPublicFacingInterface // TypeDefIndex: 399
{
	// Fields
	public List<SessionInfo> List; // 0x10

	// Methods

	public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		System_Collections_Generic_List_SessionInfo__o *__this_00;
		Fusion_NetworkRunner_o *extraout_x1;
		System_Collections_Generic_List_SessionInfo__o **ppSVar4;

		__this_00 =  func_0x02600c80(System_Collections_Generic_List<SessionInfo>_TypeInfo,runner);
		System_Collections_Generic_List<object>.ctor(__this_00, sessionList, Method_System_Collections_Generic_List<SessionInfo>__ctor__);
		ppSVar4 = &this.List;
		*ppSVar4 = __this_00;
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

	public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
	{
		return;
	}

	public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
	{
		return;
	}

	public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
	{
		return;
	}

	public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
	{
		return;
	}

	public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
	{
		return;
	}

	public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
	{
		return;
	}

	public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
	{
		return;
	}

	public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
	{
		return;
	}

	public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data)
	{
		return;
	}

	public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
	{
		return;
	}

	public void OnInput(NetworkRunner runner, NetworkInput input)
	{
		return;
	}

	public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
	{
		return;
	}

	public void OnConnectedToServer(NetworkRunner runner)
	{
		return;
	}

	public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
	{
		return;
	}

	public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
	{
		return;
	}

	public void OnSceneLoadDone(NetworkRunner runner)
	{
		return;
	}

	public void OnSceneLoadStart(NetworkRunner runner)
	{
		return;
	}

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct FusionCodeRoster.<Poll>d__23 : IAsyncStateMachine // TypeDefIndex: 400
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public FusionCodeRoster <>4__this; // 0x20
	public string code; // 0x28
	private FusionSession <m>5__2; // 0x30
	private GameObject <go>5__3; // 0x38
	private NetworkRunner <lobby>5__4; // 0x40
	private object <>7__wrap4; // 0x48
	private int <>7__wrap5; // 0x50
	private FusionCodeRoster.Listener <listener>5__7; // 0x58
	private FusionAppSettings <settings>5__8; // 0x60
	private float <until>5__9; // 0x68
	private TaskAwaiter <>u__1; // 0x70
	private TaskAwaiter<StartGameResult> <>u__2; // 0x78
	private YieldAwaitable.YieldAwaiter <>u__3; // 0x80

	// Methods

	private void MoveNext()
	{
		byte bVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		Photon_Realtime_AuthenticationValues_o *authentication;
		System_Threading_Tasks_Task_StartGameResult__o *__this_00;
		Fusion_StartGameResult_o *__this_01;
		UnityEngine_GameObject_o *__this_02;
		Fusion_INetworkRunnerCallbacks_array *callbacks;
		long lVar6;
		Fusion_Photon_Realtime_PhotonAppSettings_o *pFVar7;
		Fusion_Photon_Realtime_FusionAppSettings_o *pFVar8;
		Wardraft_Network_ConnectReady_c *pWVar9;
		System_Runtime_ExceptionServices_ExceptionDispatchInfo_o *__this_03;
		System_Threading_Tasks_Task_o *pSVar10;
		System_Collections_Generic_HashSet_object__o *__this_04;
		System_String_o *pSVar11;
		System_Collections_Generic_List_SessionInfo__o *__this_05;
		System_String_array *pSVar12;
		undefined8 uVar13;
		Wardraft_Network_FusionCodeRoster_Listener_o *pWVar14;
		System_String_o *pSVar15;
		System_Collections_Generic_List_string__o *pSVar16;
		System_String_array *pSVar17;
		Wardraft_Network_FusionCodeRoster_StaticFields *pWVar18;
		Wardraft_Network_FusionSession_o *x;
		UnityEngine_GameObject_o **ppUVar19;
		Fusion_NetworkRunner_o **ppFVar20;
		System_String_o **ppSVar21;
		Fusion_NetworkRunner_o *pFVar22;
		UnityEngine_Object_o *pUVar23;
		Il2CppObject **ppIVar24;
		Wardraft_CargoPlane_PlaneParty_o *x_00;
		Wardraft_Network_FusionCodeRoster_Listener_o **ppWVar25;
		System_Exception_o *source;
		uint uVar26;
		Wardraft_Network_FusionCodeRoster_o *pWVar27;
		uint uVar28;
		float fVar29;
		undefined1 auVar30 [16];
		System_Collections_Generic_List_Enumerator_T__o SStack_e0;
		Il2CppObject *pIStack_c8;
		System_Collections_Generic_List_Enumerator_T__o SStack_c0;
		System_Collections_Generic_List_Enumerator_int__o SStack_a0;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_80 [8];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_78 [8];
		System_Runtime_CompilerServices_TaskAwaiter_object__o SStack_70;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_68;

		auVar30._8_8_ = method;
		auVar30._0_8_ = this;
		SStack_70.m_task = 0x0;
		SStack_68.m_task = 0x0;
		aSStack_78[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_80[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		SStack_a0._list = 0x0;
		SStack_a0._index = 0;
		SStack_a0._version = 0;
		SStack_a0._current = 0;
		SStack_a0._20_4_ = 0;
		SStack_c0._list = 0x0;
		SStack_c0._index = 0;
		SStack_c0._version = 0;
		SStack_c0._current = 0x0;
		pIStack_c8 = 0x0;
		uVar28 = this.__1__state;
		pWVar27 = this.__4__this;
		if (uVar28 < 3) {
		LAB_02745880:
			if (uVar28 == 0) {
				SStack_68.m_task = (this.__u__1).m_task;
				uVar28 = 0xffffffff;
				(this.__u__1).m_task = 0x0;
				this.__1__state = -1;
		LAB_027458e0:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
				if ((Wardraft_Backend_OnlineGate_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = Wardraft_Backend_OnlineGate.get_Allowed();
				if (!bVar4) goto LAB_0274601c;
				pFVar22 = this._lobby_5__4;
				pSVar11 = this._m_5__2.AppId;
				if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				authentication = Wardraft_Network_PhotonAuth.For(pSVar11,"FUSION_AUTH code roster");
				__this_00 = Fusion_NetworkRunner.JoinSessionLobby(pFVar22,2,0x0,authentication,this._settings_5__8, (System_Threading_CancellationToken_o)0x0,true);
				SStack_70.m_task =  System_Threading_Tasks_Task<object>.GetAwaiter(__this_00,  Method_System_Threading_Tasks_Task<StartGameResult>_GetAwaiter__);
				bVar4 = System_Runtime_CompilerServices_TaskAwaiter<object>.get_IsCompleted(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<StartGameResult>_get_IsCompleted__);
				if (!bVar4) {
					this.__1__state = 1;
					(this.__u__2).m_task = SStack_70.m_task;
					func_0x026009b8(&this.__u__2,0);
					if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<object>,_FusionCodeRoster_<Poll>d__23>(&this.__t__builder,&SStack_70,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<StartGameResult>,_FusionCodeRoster_<Poll>d__23>__);
					return;
				}
		LAB_027459a8:
				__this_01 =  System_Runtime_CompilerServices_TaskAwaiter<object>.GetResult(&SStack_70,  Method_System_Runtime_CompilerServices_TaskAwaiter<StartGameResult>_GetResult__);
				bVar4 = Fusion_StartGameResult.get_Ok(__this_01);
				if (!bVar4) {
					SStack_e0._current._0_4_ = __this_01._ShutdownReason_k__BackingField;
					SStack_e0._list = Fusion_ShutdownReason_TypeInfo;
					SStack_e0._index = -1;
					SStack_e0._version = -1;
					pSVar11 = System_Enum.ToString(&SStack_e0);
					if ((Wardraft_Network_PhotonAuth_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = Wardraft_Network_PhotonAuth.IsAuthRefusal(pSVar11);
					if (bVar4) {
						pWVar9 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							pWVar9 = func_0x02600b6c();
						}
						Wardraft_Network_ConnectReady.Refused(pWVar9);
					}
				}
				bVar4 = Fusion_StartGameResult.get_Ok(__this_01);
				if (!bVar4) goto LAB_0274601c;
				fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
				this._until_5__9 = fVar29 + 3.0;
				while( true ) {
					ppWVar25 = &this._listener_5__7;
					pWVar14 = *ppWVar25;
					if (pWVar14.List != null) break;
					fVar29 = UnityEngine_Time.get_realtimeSinceStartup();
					if (this._until_5__9 <= fVar29) {
						pWVar14 = *ppWVar25;
						break;
					}
					if ((System_Threading_Tasks_Task_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					aSStack_80[0] = System_Threading_Tasks_Task.Yield();
					aSStack_78[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_80);
					if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					bVar4 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_78);
					if (!bVar4) {
						this.__1__state = 2;
						this.__u__3 = aSStack_78[0];
						if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionCodeRoster_<Poll>d__23>(&this.__t__builder,aSStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FusionCodeRoster_<Poll>d__23>__);
						return;
					}
		LAB_02745f10:
					if ((System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo._2). cctor_finished == 0) {
						func_0x02600b6c();
					}
					System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_78);
				}
				if (pWVar14.List == null) goto LAB_0274601c;
				if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				iVar5 = Wardraft_CargoPlane_Destinations.get_Current();
				pSVar11 = "";
				if (iVar5 == 3) {
					if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar15 = Wardraft_CargoPlane_Destinations.JoinCode;
					pSVar11 = "";
					if (pSVar15 != null) {
						pSVar11 = pSVar15;
					}
				}
				bVar4 = System_String.op_Inequality(pSVar11,this.code);
				if (bVar4) goto LAB_0274601c;
				pSVar16 = pWVar27.names;
				iVar5 = pSVar16._size;
				pSVar16._size = 0;
				pSVar16._version = pSVar16._version + 1;
				if (0 < iVar5) {
					System_Array.Clear(pSVar16._items,0,iVar5);
				}
				__this_04 =  func_0x02600c80(System_Collections_Generic_HashSet<string>_TypeInfo);
				System_Collections_Generic_HashSet<object>.ctor(__this_04, Method_System_Collections_Generic_HashSet<string>__ctor__);
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_CargoPlane_PlaneParty_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				x_00 = Wardraft_CargoPlane_PlaneParty._Main_k__BackingField;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c(UnityEngine_Object_TypeInfo);
				}
				bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
				if (bVar4) {
					System_Collections_Generic_List<int>.GetEnumerator(&SStack_e0,x_00.Members, Method_System_Collections_Generic_List<int>_GetEnumerator__);
					SStack_a0._20_4_ = SStack_e0._current._4_4_;
					SStack_a0._current = (int)SStack_e0._current;
					SStack_a0._index = SStack_e0._index;
					SStack_a0._version = SStack_e0._version;
					SStack_a0._list = SStack_e0._list;
					while (bVar4 = System_Collections_Generic_List_Enumerator<int>.MoveNext(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<int>_MoveNext__), bVar4) {
						iVar5 = SStack_a0._current;
						if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						pSVar11 = Wardraft_Combat_PlayerNames.Of(iVar5);
						System_Collections_Generic_HashSet<object>.Add(__this_04,pSVar11, Method_System_Collections_Generic_HashSet<string>_Add__);
					}
					if ((int)uVar28 < 0) {
						System_Collections_Generic_List_Enumerator<int>.Dispose(&SStack_a0,  Method_System_Collections_Generic_List_Enumerator<int>_Dispose__);
					}
				}
				__this_05 = (*ppWVar25).List;
				System_Collections_Generic_List<object>.GetEnumerator(&SStack_e0,__this_05,  Method_System_Collections_Generic_List<SessionInfo>_GetEnumerator__);
				SStack_c0._current = CONCAT44(SStack_e0._current._4_4_,(int)SStack_e0._current);
				SStack_c0._index = SStack_e0._index;
				SStack_c0._version = SStack_e0._version;
				SStack_c0._list = SStack_e0._list;
				while (bVar4 = System_Collections_Generic_List_Enumerator<object>.MoveNext(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_MoveNext__), bVar4) {
					if ((((SStack_c0._current != null) && (*(char *)&SStack_c0._current[3].klass != '\0')) && (SStack_c0._current[2].klass != null)) && (bVar4 = System_Collections_ObjectModel_ReadOnlyDictionary<object,_object>.TryGetValue( SStack_c0._current[2].klass,"party", &pIStack_c8,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_SessionProperty>_TryGetValue__), bVar4)) {
						bVar4 = Fusion_SessionProperty.get_IsString(pIStack_c8);
						if (bVar4) {
							pSVar11 = Fusion_SessionProperty.op_Implicit(pIStack_c8);
							bVar4 = System_String.IsNullOrEmpty(pSVar11);
							if (!bVar4) {
								pSVar12 = System_String.Split(pSVar11,10,0);
								uVar2 = (uint)pSVar12.Length;
								if (0 < (int)uVar2) {
									uVar26 = 0;
									do {
										pSVar11 = pSVar12[(int)uVar26];
										iVar5 = System_String.IndexOf(pSVar11,9);
										if (0 < iVar5) {
											pSVar15 = System_String.Substring(pSVar11,0,iVar5);
											bVar4 = System_String.op_Inequality(pSVar15,this.code);
											if (!bVar4) {
												pSVar11 = System_String.Substring(pSVar11,iVar5 + 1);
												if (pSVar11._stringLength != 0) {
													bVar4 = System_Collections_Generic_HashSet<object>.Contains(__this_04,pSVar11,  Method_System_Collections_Generic_HashSet<string>_Contains__);
													if (!bVar4) {
														bVar4 = System_Collections_Generic_List<object>.Contains( pWVar27.names,pSVar11,  Method_System_Collections_Generic_List<string>_Contains__);
														pMVar3 = Method_System_Collections_Generic_List<string>_Add__;
														if (!bVar4) {
															pSVar16 = pWVar27.names;
															pSVar17 = pSVar16._items;
															pSVar16._version = pSVar16._version + 1;
															uVar2 = pSVar16._size;
															if (uVar2 < (uint)pSVar17.Length) {
																pSVar16._size = uVar2 + 1;
																pSVar17[(int)uVar2] = pSVar11;
																func_0x026009b8(pSVar17.m_Items + (int)uVar2,pSVar11);
															}
															else {
																System_Collections_Generic_List<object>.AddWithResize(pSVar16, pSVar11, *(MethodInfo_3555838 **) (*(long *)(*(long *)(pMVar3 + 0x20) + 0xc0) + 0x70));
															}
														}
													}
												}
											}
										}
										uVar2 = (uint)pSVar12.Length;
										uVar26 = uVar26 + 1;
									} while ((int)uVar26 < (int)uVar2);
								}
							}
						}
					}
				}
				if ((int)uVar28 < 0) {
					System_Collections_Generic_List_Enumerator<object>.Dispose(&SStack_c0,  Method_System_Collections_Generic_List_Enumerator<SessionInfo>_Dispose__);
				}
				pWVar18 = Wardraft_Network_FusionCodeRoster_TypeInfo.static_fields;
				iVar5 = pWVar18._Polls_k__BackingField;
				if (cRam0000000005e09519 == '\0') {
					func_0x02600a0c(&Wardraft_Network_FusionCodeRoster_TypeInfo);
					cRam0000000005e09519 = '\x01';
					pWVar18 = Wardraft_Network_FusionCodeRoster_TypeInfo.static_fields;
				}
				pWVar18._Polls_k__BackingField = iVar5 + 1;
				pSVar11 = this.code;
				pSVar16 = pWVar27.names;
				if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				Wardraft_CargoPlane_CodeRoster.Set(pSVar11,pSVar16);
				*ppWVar25 = 0x0;
				func_0x026009b8(ppWVar25,0);
				this._settings_5__8 = 0x0;
				func_0x026009b8(&this._settings_5__8,0);
			}
			else {
				if (uVar28 == 1) {
					SStack_70.m_task = (this.__u__2).m_task;
					uVar28 = 0xffffffff;
					(this.__u__2).m_task = 0x0;
					this.__1__state = -1;
					goto LAB_027459a8;
				}
				if (uVar28 == 2) {
					aSStack_78[0] = this.__u__3;
					uVar28 = 0xffffffff;
					this.__u__3 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
					this.__1__state = -1;
					goto LAB_02745f10;
				}
				x = this._m_5__2;
				if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				bVar4 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar4) {
					bVar4 = System_String.IsNullOrEmpty(this._m_5__2.AppId);
					if (!bVar4) {
						__this_02 = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(__this_02,"[Fusion Lobby: code roster]");
						ppUVar19 = &this._go_5__3;
						*ppUVar19 = __this_02;
						func_0x026009b8(ppUVar19,__this_02);
						pUVar23 = *ppUVar19;
						if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						UnityEngine_Object.DontDestroyOnLoad(pUVar23);
						pFVar22 =  UnityEngine_GameObject.AddComponent<object>(*ppUVar19,  Method_UnityEngine_GameObject_AddComponent<NetworkRunner>__);
						ppFVar20 = &this._lobby_5__4;
						*ppFVar20 = pFVar22;
						func_0x026009b8(ppFVar20);
						pWVar14 =  func_0x02600c80(Wardraft_Network_FusionCodeRoster_Listener_TypeInfo);
						System_Object.ctor(pWVar14);
						ppWVar25 = &this._listener_5__7;
						*ppWVar25 = pWVar14;
						func_0x026009b8(ppWVar25,pWVar14);
						pFVar22 = *ppFVar20;
						callbacks =  func_0x02600adc(Fusion_INetworkRunnerCallbacks___TypeInfo,1);
						pWVar14 = *ppWVar25;
						callbacks[0] = pWVar14;
						func_0x026009b8(callbacks.m_Items,pWVar14);
						Fusion_NetworkRunner.AddCallbacks(pFVar22,callbacks);
						pFVar7 = Fusion_Photon_Realtime_PhotonAppSettings.get_Global();
						pFVar8 = Fusion_Photon_Realtime_FusionAppSettings.GetCopy(*(Fusion_Photon_Realtime_FusionAppSettings_o **)(pFVar7 + 0x20));
						this._settings_5__8 = pFVar8;
						func_0x026009b8();
						this._settings_5__8.AppIdFusion = this._m_5__2.AppId;
						func_0x026009b8();
						this._settings_5__8.AppIdVoice = this._m_5__2.VoiceAppId;
						func_0x026009b8();
						this._settings_5__8.FixedRegion = this._m_5__2.Region;
						func_0x026009b8();
						pFVar8 = this._settings_5__8;
						ppSVar21 = &pFVar8.AppVersion;
						*ppSVar21 = "63";
						func_0x026009b8(ppSVar21);
						pWVar9 = Wardraft_Network_ConnectReady_TypeInfo;
						if ((Wardraft_Network_ConnectReady_TypeInfo._2).cctor_finished == 0) {
							pWVar9 = func_0x02600b6c();
						}
						pSVar10 = Wardraft_Network_ConnectReady.WaitAsync(pWVar9);
						SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar10);
						bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
						if (!bVar4) {
							this.__1__state = 0;
							(this.__u__1).m_task = SStack_68.m_task;
							func_0x026009b8(&this.__u__1,0);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionCodeRoster_<Poll>d__23>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionCodeRoster_<Poll>d__23>__);
							return;
						}
						goto LAB_027458e0;
					}
				}
		LAB_0274601c:
				this.__7__wrap5 = 1;
			}
			pFVar22 = this._lobby_5__4;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			bVar4 = UnityEngine_Object.op_Inequality(pFVar22,null);
			if (!bVar4) goto LAB_02746074;
			if (uVar28 == 3) goto LAB_02746054;
			pSVar10 = Fusion_NetworkRunner.Shutdown(this._lobby_5__4,true,0,false);
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(pSVar10);
			bVar4 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar4) {
				this.__1__state = 3;
				(this.__u__1).m_task = SStack_68.m_task;
				func_0x026009b8(&this.__u__1,0);
				if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0)
				{
					func_0x02600b6c();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FusionCodeRoster_<Poll>d__23>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FusionCodeRoster_<Poll>d__23>__);
				return;
			}
		}
		else {
			if (uVar28 != 3) {
				if (pWVar27 == null) {
					ThrowNullReferenceException(auVar30._0_8_,auVar30._8_8_);
				}
				pWVar27.polling = true;
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
					func_0x02600b6c();
				}
				this._m_5__2 = Wardraft_Network_FusionSession._Main_k__BackingField;
				func_0x026009b8();
				this._go_5__3 = 0x0;
				func_0x026009b8(&this._go_5__3,0);
				this._lobby_5__4 = 0x0;
				func_0x026009b8(&this._lobby_5__4,0);
				this.__7__wrap4 = 0x0;
				func_0x026009b8(&this.__7__wrap4,0);
				this.__7__wrap5 = 0;
				goto LAB_02745880;
			}
		LAB_02746054:
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
		LAB_02746074:
		ppUVar19 = &this._go_5__3;
		pUVar23 = *ppUVar19;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar4 = UnityEngine_Object.op_Inequality(pUVar23,null);
		if (bVar4) {
			pUVar23 = *ppUVar19;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			UnityEngine_Object.Destroy(pUVar23);
		}
		pWVar27.polling = false;
		ppIVar24 = &this.__7__wrap4;
		source = *ppIVar24;
		if (source == null) {
			if (this.__7__wrap5 != 1) {
				*ppIVar24 = 0x0;
				func_0x026009b8(ppIVar24,0);
			}
			this.__1__state = -2;
			this._m_5__2 = 0x0;
			func_0x026009b8(&this._m_5__2,0);
			this._go_5__3 = 0x0;
			func_0x026009b8(ppUVar19,0);
			this._lobby_5__4 = 0x0;
			func_0x026009b8(&this._lobby_5__4,0);
			if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
			return;
		}
		bVar1 = (System_Exception_TypeInfo._2).naturalAligment;
		if ((bVar1 <= (source.klass._2).naturalAligment) && ((source.klass._2).typeHierarchy[(ulong)bVar1 - 1] == System_Exception_TypeInfo)) {
			__this_03 = System_Runtime_ExceptionServices_ExceptionDispatchInfo.Capture(source);
			System_Runtime_ExceptionServices_ExceptionDispatchInfo.Throw(__this_03);
		}
		uVar13 = func_0x02600a20(&Method_Wardraft_Network_FusionCodeRoster_<Poll>d__23_MoveNext__);
		FUN_02600b5c(source,uVar13);
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		ulong *puVar2;
		char cVar3;
		bool bVar4;
		undefined8 uVar5;
		undefined8 uVar6;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		pSVar1 = &this.__t__builder;
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo._2). cctor_finished == 0) {
			func_0x02600b6c();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam0000000006032b30 != 0) {
					puVar2 = (ulong *)(((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x5e66b08);
					do {
						cVar3 = '\x01';
						bVar4 = (bool)ExclusiveMonitorPass(puVar2,0x10);
						if (bVar4) {
							*puVar2 = *puVar2 | 1L << ((ulong)pSVar1 >> 0xc & 0x3f);
							cVar3 = ExclusiveMonitorsStatus();
						}
					} while (cVar3 != '\0');
				}
				return;
			}
			uVar6 = func_0x02600a20(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_04b938c4(uVar6,0);
			func_0x02600a20(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02600c80();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar6 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02600b5c(__this_00,uVar6);
		}
		func_0x02600a20(&System_ArgumentNullException_TypeInfo,0,0);
		uVar6 = func_0x02600c80();
		uVar5 = func_0x02600a20(&"stateMachine");
		FUN_04a9ebd0(uVar6,uVar5,0);
		uVar5 = func_0x02600a20(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02600b5c(uVar6,uVar5);
	}
}

// Namespace: Wardraft.Network
public sealed class FusionCodeRoster : MonoBehaviour // TypeDefIndex: 401
{
	// Fields
	private static FusionCodeRoster instance; // 0x0
	public const string PropertyKey = "party";
	private const float PublishEvery = 2;
	private const float PollEvery = 12;
	private float nextPublish; // 0x20
	private float nextPoll; // 0x24
	private string published; // 0x28
	private bool polling; // 0x30
	private bool polledThisCode; // 0x31
	private string lastCode; // 0x38
	private readonly StringBuilder sb; // 0x40
	private readonly List<string> names; // 0x48
	[CompilerGenerated]
	private static int <Polls>k__BackingField; // 0x8
	[CompilerGenerated]
	private static int <Publishes>k__BackingField; // 0xC

	// Properties
	public static int Polls { get; set; }
	public static int Publishes { get; set; }

	// Methods

	[CompilerGenerated]
	public static int get_Polls()
	{
		return Wardraft_Network_FusionCodeRoster._Polls_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Polls(int value)
	{
		Wardraft_Network_FusionCodeRoster._Polls_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public static int get_Publishes()
	{
		return Wardraft_Network_FusionCodeRoster._Publishes_k__BackingField;
	}

	[CompilerGenerated]
	private static void set_Publishes(int value)
	{
		Wardraft_Network_FusionCodeRoster._Publishes_k__BackingField = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Install()
	{
		ulong *puVar1;
		char cVar2;
		bool bVar3;
		UnityEngine_Object_o *target;
		Wardraft_Network_FusionCodeRoster_StaticFields *pWVar4;
		Wardraft_Network_FusionCodeRoster_o *pWVar5;

		pWVar5 = Wardraft_Network_FusionCodeRoster.instance;
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pWVar5,null);
		if (bVar3) {
			return;
		}
		target = func_0x02600c80(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"[FusionCodeRoster]");
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pWVar5 =  UnityEngine_GameObject.AddComponent<object>(target,  Method_UnityEngine_GameObject_AddComponent<FusionCodeRoster>__);
			Wardraft_Network_FusionCodeRoster.instance = pWVar5;
			pWVar4 = Wardraft_Network_FusionCodeRoster_TypeInfo.static_fields;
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
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		System_String_o *pSVar3;
		System_String_o *a;
		Wardraft_Network_FusionSession_o *s;
		System_String_o **ppSVar4;
		Fusion_NetworkRunner_o *x;
		float fVar5;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_d0;
		int aiStack_b8 [2];
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b0;
		Wardraft_Network_FusionCodeRoster_o *pWStack_98;
		System_String_o *apSStack_90 [8];

		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if ((Wardraft_Network_FusionSession_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_Network_FusionSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		s = Wardraft_Network_FusionSession._Main_k__BackingField;
		if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c(Wardraft_CargoPlane_Destinations_TypeInfo,method);
		}
		iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
		a = "";
		if (iVar2 == 3) {
			if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			pSVar3 = Wardraft_CargoPlane_Destinations.JoinCode;
			a = "";
			if (pSVar3 != null) {
				a = pSVar3;
			}
		}
		ppSVar4 = &this.lastCode;
		bVar1 = System_String.op_Inequality(a,*ppSVar4);
		if (bVar1) {
			*ppSVar4 = a;
			func_0x026009b8(ppSVar4,a);
			if ((Wardraft_CargoPlane_CodeRoster_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			Wardraft_CargoPlane_CodeRoster.Clear();
			this.nextPoll = 0.0;
			this.polledThisCode = false;
		}
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		bVar1 = UnityEngine_Object.op_Equality(s,null);
		if (!bVar1) {
			if (s == null) {
		LAB_027449e4:
				ThrowNullReferenceException();
			}
			x = s._Runner_k__BackingField;
			if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
				func_0x02600b6c();
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar1) {
				if (s._Runner_k__BackingField == null) goto LAB_027449e4;
				bVar1 = Fusion_NetworkRunner.get_IsRunning(s._Runner_k__BackingField);
				if (bVar1) {
					if (s._Runner_k__BackingField == null) goto LAB_027449e4;
					bVar1 = Fusion_NetworkRunner.get_IsSinglePlayer(s._Runner_k__BackingField);
					if (!bVar1) {
						fVar5 = UnityEngine_Time.get_unscaledTime();
						if ((Wardraft_CargoPlane_Destinations_TypeInfo._2).cctor_finished == 0) {
							func_0x02600b6c();
						}
						iVar2 = Wardraft_CargoPlane_Destinations.get_Current();
						bVar1 = Wardraft_CargoPlane_Destinations.IsMatch(iVar2);
						if (bVar1) {
							if (this.nextPublish <= fVar5) {
								this.nextPublish = fVar5 + 2.0;
								Wardraft_Network_FusionCodeRoster.Publish(this,s,method_00);
							}
						}
						else {
							this.published = 0x0;
							func_0x026009b8(&this.published,0);
						}
						if (a == null) goto LAB_027449e4;
						if (((0 < a._stringLength) && (this.polling == false)) && (this.nextPoll <= fVar5))
						{
							if (this.polledThisCode != false) {
								if ((Wardraft_CargoPlane_TabletDevice_TypeInfo._2).cctor_finished == 0) {
									func_0x02600b6c();
								}
								bVar1 = Wardraft_CargoPlane_TabletDevice.get_CodePageShown();
								if (!bVar1) {
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if ((Wardraft_Match_Leaderboard_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									if (Wardraft_Match_Leaderboard. _PlaneBoardOpen_k__BackingField == false) {
										return;
									}
								}
							}
							this.nextPoll = fVar5 + 12.0;
							this.polledThisCode = true;
							func_0x05699bf0(aiStack_b8,0,0x88);
							if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_d0);
							SStack_b0.m_builder.m_coreState.m_defaultContextAction = SStack_d0.m_builder.m_coreState.m_defaultContextAction;
							SStack_b0.m_builder.m_coreState.m_stateMachine = SStack_d0.m_builder.m_coreState.m_stateMachine;
							SStack_b0.m_builder.m_task = SStack_d0.m_builder.m_task;
							func_0x026009b8(&SStack_b0,0);
							pWStack_98 = this;
							func_0x026009b8(&pWStack_98,this);
							apSStack_90[0] = a;
							func_0x026009b8(apSStack_90,a);
							aiStack_b8[0] = -1;
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionCodeRoster_<Poll>d__23>(&SStack_b0,aiStack_b8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionCodeRoster_<Poll>d__23>__);
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(&SStack_b0);
							return;
						}
					}
				}
			}
		}
		return;
	}

	private void Publish(FusionSession s)
	{
		ushort uVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__o *pSVar5;
		VirtualInvokeData *pVVar6;
		long *plVar7;
		undefined8 *puVar8;
		Wardraft_Network_NetworkedPlayer_o *__this_00;
		System_String_o *pSVar9;
		System_String_o *__this_01;
		System_Text_StringBuilder_o *pSVar10;
		System_Collections_Generic_Dictionary_string__SessionProperty__o *customProperties;
		Il2CppObject *value;
		Wardraft_Network_FusionSession_o *extraout_x1;
		Wardraft_Network_FusionSession_o *method_00;
		MethodInfo *method_01;
		System_Collections_Generic_IEnumerable_NetworkedPlayer__c *pSVar11;
		long lVar12;
		Wardraft_Network_FusionCodeRoster_StaticFields *pWVar13;
		ulong uVar14;
		int *piVar15;
		System_String_o **ppSVar16;
		System_Action_NetworkRunner__o *__this_02;
		Fusion_NetworkRunner_o *pFVar17;

		method_00 = s;
		if (s != null) {
			pFVar17 = s._Runner_k__BackingField;
			iVar3 = Wardraft_Network_FusionSession.get_MasterActor(s,method_00);
			iVar4 = Wardraft_Network_FusionSession.get_LocalActor(s,method_01);
			if (iVar3 != iVar4) {
				return;
			}
			if (pFVar17 != null) {
				if (pFVar17[1]._onGameStartAction == null) {
					return;
				}
				if ((char)(pFVar17[1]._onGameStartAction).delegate_trampoline == '\0') {
					return;
				}
				if (this.sb != null) {
					System_Text_StringBuilder.Clear(this.sb);
					if ((Wardraft_Network_NetworkedPlayer_TypeInfo._2).cctor_finished == 0) {
						func_0x02600b6c();
					}
					pSVar5 = Wardraft_Network_NetworkedPlayer.get_All();
					if (pSVar5 != null) {
						pSVar11 = pSVar5.klass;
						uVar1._0_1_ = (pSVar11._2).rank;
						uVar1._1_1_ = (pSVar11._2).minimumAlignment;
						uVar14 = (ulong)uVar1;
						if (uVar14 != 0) {
							piVar15 = &((pSVar11._1).interfaceOffsets).offset;
							do {
								if (((Il2CppRuntimeInterfaceOffsetPair *)(piVar15 + -2)).interfaceType == System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo) {
									pVVar6 = pSVar11.vtable + *piVar15;
									goto LAB_02744b60;
								}
								uVar14 = uVar14 - 1;
								piVar15 = piVar15 + 4;
							} while (uVar14 != 0);
						}
						pVVar6 = (VirtualInvokeData *) func_0x025e35b8(pSVar5, System_Collections_Generic_IEnumerable<NetworkedPlayer>_TypeInfo, 0);
		LAB_02744b60:
						plVar7 = (long *)(*pVVar6.methodPtr)(pSVar5,pVVar6.method);
						do {
							lVar12 = *plVar7;
							uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar14 != 0) {
								piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(System_Collections_IEnumerator_c **)(piVar15 + -2) == System_Collections_IEnumerator_TypeInfo) {
										puVar8 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_02744be0;
									}
									uVar14 = uVar14 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar14 != 0);
							}
							puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02744be0:
							uVar14 = (*(code *)*puVar8)(plVar7,puVar8[1]);
							if ((uVar14 & 1) == 0) {
								if (plVar7 == (long *)0x0) goto LAB_02744db8;
								lVar12 = *plVar7;
								uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
								if (uVar14 == 0) goto LAB_02744d90;
								piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								goto LAB_02744d78;
							}
							lVar12 = *plVar7;
							uVar14 = (ulong)*(ushort *)(lVar12 + 0x12e);
							if (uVar14 != 0) {
								piVar15 = (int *)(*(long *)(lVar12 + 0xb0) + 8);
								do {
									if (*(System_Collections_Generic_IEnumerator_NetworkedPlayer__c **)(piVar15 + -2) == System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo) {
										puVar8 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
										goto LAB_02744c3c;
									}
									uVar14 = uVar14 - 1;
									piVar15 = piVar15 + 4;
								} while (uVar14 != 0);
							}
							puVar8 = (undefined8 *) func_0x025e35b8(plVar7, System_Collections_Generic_IEnumerator<NetworkedPlayer>_TypeInfo,0);
		LAB_02744c3c:
							__this_00 = (*(code *)*puVar8)(plVar7,puVar8[1]);
							if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
								func_0x02600b6c();
							}
							bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
							if (!bVar2) {
								pSVar9 = Wardraft_Network_NetworkedPlayer.get_PartyCode(__this_00);
								bVar2 = System_String.IsNullOrEmpty(pSVar9);
								if (!bVar2) {
									iVar3 = *(int *)&__this_00.writtenPf;
									if ((Wardraft_Combat_PlayerNames_TypeInfo._2).cctor_finished == 0) {
										func_0x02600b6c();
									}
									__this_01 = Wardraft_Combat_PlayerNames.Of(iVar3);
									iVar3 = System_Text_StringBuilder.get_Length(this.sb);
									if (0 < iVar3) {
										System_Text_StringBuilder.Append(this.sb,10);
									}
									pSVar10 = System_Text_StringBuilder.Append(this.sb,pSVar9);
									pSVar10 = System_Text_StringBuilder.Append(pSVar10,9);
									pSVar9 = System_String.Replace(__this_01,9,0x20);
									pSVar9 = System_String.Replace(pSVar9,10,0x20);
									System_Text_StringBuilder.Append(pSVar10,pSVar9);
								}
							}
						} while( true );
					}
				}
			}
		}
		goto LAB_02744fec;
		while( true ) {
			uVar14 = uVar14 - 1;
			piVar15 = piVar15 + 4;
			if (uVar14 == 0) break;
		LAB_02744d78:
			if (*(System_IDisposable_c **)(piVar15 + -2) == System_IDisposable_TypeInfo) {
				puVar8 = (undefined8 *)(lVar12 + (long)*piVar15 * 0x10 + 0x138);
				goto LAB_02744dac;
			}
		}
		LAB_02744d90:
		puVar8 = (undefined8 *)func_0x025e35b8(plVar7,System_IDisposable_TypeInfo,0);
		LAB_02744dac:
		(*(code *)*puVar8)(plVar7,puVar8[1]);
		LAB_02744db8:
		pSVar10 = this.sb;
		if (pSVar10 != null) {
			pSVar9 =  (*(pSVar10.klass.vtable)._3_ToString.methodPtr) (pSVar10,(pSVar10.klass.vtable)._3_ToString.method);
			ppSVar16 = &this.published;
			bVar2 = System_String.op_Equality(pSVar9,*ppSVar16);
			if (bVar2) {
				return;
			}
			*ppSVar16 = pSVar9;
			func_0x026009b8(ppSVar16,pSVar9);
			__this_02 = pFVar17[1]._onGameStartAction;
			customProperties =  func_0x02600c80(System_Collections_Generic_Dictionary<string,_SessionProperty>_TypeInfo);
			System_Collections_Generic_Dictionary<object,_object>.ctor(customProperties,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>__ctor__);
			value = Fusion_SessionProperty.op_Implicit(pSVar9);
			if (customProperties != null)
			{
				System_Collections_Generic_Dictionary<object,_object>.Add(customProperties, "party",value,  Method_System_Collections_Generic_Dictionary<string,_SessionProperty>_Add__);
				if (__this_02 != null) {
					Fusion_SessionInfo.UpdateCustomProperties(__this_02,customProperties);
					pWVar13 = Wardraft_Network_FusionCodeRoster_TypeInfo.static_fields;
					iVar3 = pWVar13._Publishes_k__BackingField;
					if (cRam0000000005e09517 == '\0') {
						func_0x02600a0c(&Wardraft_Network_FusionCodeRoster_TypeInfo);
						cRam0000000005e09517 = '\x01';
						pWVar13 = Wardraft_Network_FusionCodeRoster_TypeInfo.static_fields;
					}
					pWVar13._Publishes_k__BackingField = iVar3 + 1;
					return;
				}
				ThrowNullReferenceException();
			}
			ThrowNullReferenceException();
		}
		LAB_02744fec:
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(FusionCodeRoster.<Poll>d__23))]
	private Task Poll(string code)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *__this_00;
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_d0;
		Wardraft_Network_FusionCodeRoster__Poll_d__23_o WStack_b8;

		func_0x05699bf0(&WStack_b8,0,0x88);
		if ((System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_d0);
		__this_00 = &WStack_b8.__t__builder;
		WStack_b8.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_d0.m_builder.m_coreState.m_defaultContextAction;
		WStack_b8.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_d0.m_builder.m_coreState.m_stateMachine;
		WStack_b8.__t__builder.m_builder.m_task = SStack_d0.m_builder.m_task;
		func_0x026009b8(__this_00,0);
		WStack_b8.__4__this = this;
		func_0x026009b8(&WStack_b8.__4__this,this);
		WStack_b8.code = code;
		func_0x026009b8(&WStack_b8.code,code);
		WStack_b8.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FusionCodeRoster_<Poll>d__23>(__this_00,&WStack_b8,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_Start<FusionCodeRoster_<Poll>d__23>__);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(__this_00);
		return pSVar1;
	}

	public void .ctor()
	{
		System_Text_StringBuilder_o *__this_00;
		System_Collections_Generic_List_string__o *__this_01;

		this.lastCode = "";
		func_0x026009b8();
		__this_00 = func_0x02600c80(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(__this_00,0x100);
		this.sb = __this_00;
		func_0x026009b8(&this.sb,__this_00);
		__this_01 =  func_0x02600c80(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<object>.ctor(__this_01,0x10, Method_System_Collections_Generic_List<string>__ctor__);
		this.names = __this_01;
		func_0x026009b8(&this.names,__this_01);
		if ((UnityEngine_Object_TypeInfo._2).cctor_finished == 0) {
			func_0x02600b6c();
		}
		return;
	}
}

